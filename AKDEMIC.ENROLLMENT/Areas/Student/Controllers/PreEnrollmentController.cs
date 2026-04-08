using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Student.Models;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Student.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.STUDENTS)]
    [Area("Student")]
    [Route("cursos-habiles")]
    public class PreEnrollmentController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly IAcademicHistoryService _academicHistoryService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly IElectiveCourseService _electiveCourseService;
        private readonly IClassScheduleService _classScheduleService;
        private readonly ITmpEnrollmentService _tmpEnrollmentService;
        private readonly ISectionService _sectionService;
        private readonly IEnrollmentTurnService _enrollmentTurnService;
        private readonly IAcademicSummariesService _academicSummariesService;
        private readonly AkdemicContext _context;

        public PreEnrollmentController(
            AkdemicContext context, UserManager<ApplicationUser> userManager,
            IStudentService studentService,
            IAcademicHistoryService academicHistoryService,
            IAcademicYearCourseService academicYearCourseService,
            IElectiveCourseService electiveCourseService,
            IClassScheduleService classScheduleService,
            ITmpEnrollmentService tmpEnrollmentService,
            ITermService termService, IConfigurationService configurationService,
            ISectionService sectionService, IDataTablesService dataTablesService,
            IEnrollmentTurnService enrollmentTurnService,
            IAcademicSummariesService academicSummariesService) : base(userManager, dataTablesService, termService, configurationService)
        {
            _context = context;
            _studentService = studentService;
            _academicHistoryService = academicHistoryService;
            _academicYearCourseService = academicYearCourseService;
            _electiveCourseService = electiveCourseService;
            _classScheduleService = classScheduleService;
            _tmpEnrollmentService = tmpEnrollmentService;
            _sectionService = sectionService;
            _enrollmentTurnService = enrollmentTurnService;
            _academicSummariesService = academicSummariesService;
        }
        /// <summary>
        /// Vista de cursos hábiles del estudiante. Se mostrará en el periodo de pre-matrícula
        /// </summary>
        /// <returns>Index del controlador</returns>
        public async Task<IActionResult> Index()
        {
            var error = await ValidateAcess();
            if (error != null) return View("Error", error);

            var irregularDissaprovedCoursesLimit = await GetIntConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.IRREGULAR_DISAPPROVED_COURSES_LIMIT);
            var academicYearDispersion = await GetIntConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ACADEMIC_YEAR_DISPERSION);

            var term = await GetActiveTerm();
            var userId = _userManager.GetUserId(User);

            var student = await _studentService.GetStudentWithDataByUserId(userId);

            if (student.Status == ConstantHelpers.Student.States.SANCTIONED)
            {
                error = new EnrollmentErrowViewModel
                {
                    Message = "No cuenta con acceso a la matrícula en línea."
                };
                return View("Error", error);
            }

            var enrollmentTurn = await _enrollmentTurnService.GetByStudentIdAndTerm(student.Id, term.Id);

            if (enrollmentTurn == null)
            {
                return View("Error", new EnrollmentErrowViewModel
                {
                    Message = $"No presenta un turno para la matricula del periodo {term.Name}."
                });
            }

            var summaries = await _academicSummariesService.GetAllByStudent(student.Id);

            var model = new EnrollmentViewModel
            {
                Id = student.Id,
                FullName = student.User.FullName,
                StudentCode = student.User.UserName,
                CareerId = student.CareerId,
                Career = student.Career.Name,
                Term = term.Name,
                AcademicYear = student.CurrentAcademicYear,
                WeightedGrade = summaries.Any() ?
                        summaries
                            .Select(x => new
                            {
                                term = x.Term.Name,
                                weightedAverageGrade = x.WeightedAverageGrade
                            })
                            .OrderByDescending(x => x.term)
                            .FirstOrDefault()
                            .weightedAverageGrade : -1,
                CurriculumId = student.CurriculumId,
                MaxCredits = enrollmentTurn != null ? enrollmentTurn.CreditsLimit : await _enrollmentTurnService.GetStudentCreditsWithoutTurn(student.Id)
            };

            //var academicHistories = await _academicHistoryService.GetAcademicHistoriesByStudent(model.Id);

            //model.AvailableCourses = (await _academicYearCourseService.GetWithDataByCurriculumIdAndAcademic(model.CurriculumId, model.AcademicYear, academicYearDispersion, academicHistories))
            //                                .Select(a => new CourseViewModel
            //                                {
            //                                    Id = a.Course.Id,
            //                                    Code = a.Course.Code,
            //                                    Name = a.Course.Name,
            //                                    Credits = a.Course.Credits,
            //                                    AcademicYear = a.AcademicYear,
            //                                    Time = academicHistories.Count(x => x.CourseId == a.CourseId && x.Term.Number != "A") + 1
            //                                }).ToList();

            //var electiveCourses = (await _electiveCourseService.GetWithDataByCareerIdAndAcadmic(model.CareerId, model.AcademicYear, academicYearDispersion))
            //    .Select(ec => new CourseViewModel
            //    {
            //        Id = ec.CourseId,
            //        Code = ec.Course.Code,
            //        Name = ec.Course.Name,
            //        Credits = ec.Course.Credits,
            //        AcademicYear = ec.AcademicYearNumber,
            //        Time = academicHistories.Count(x => x.CourseId == ec.CourseId && x.Term.Number != "A") + 1,
            //        IsElective = true
            //    })
            //    .ToList();
            //model.AvailableCourses.AddRange(electiveCourses);

            //model.AvailableCourses = model.AvailableCourses.OrderBy(x => x.AcademicYear).ToList();
            var academicHistories = await _context.AcademicHistories
                .Where(x => x.StudentId == model.Id && !x.Withdraw)
                .Select(x => new
                {
                    x.CourseId,
                    x.Approved,
                    TermNumber = x.Term.Number,
                    TermIsSummer = x.Term.IsSummer,
                    x.Type
                }).ToListAsync();

            var academicYearCooursesQry = _context.AcademicYearCourses
                .Where(x => x.CurriculumId == model.CurriculumId)
                .AsNoTracking();

            academicYearCooursesQry = academicYearCooursesQry.Where(x => !x.Course.AcademicProgramId.HasValue || x.Course.AcademicProgramId == student.AcademicProgramId || x.Course.AcademicProgram.Code == "00");

            var academicYearCourses = await academicYearCooursesQry
                .Select(x => new
                {
                    x.CourseId,
                    x.AcademicYear,
                    x.Course.AcademicProgramId,
                    AcademicProgramCode = x.Course.AcademicProgramId.HasValue ? x.Course.AcademicProgram.Code : "--",
                    AcademicProgramName = x.Course.AcademicProgramId.HasValue ? x.Course.AcademicProgram.Name : "--",
                    PreRequisites = x.PreRequisites
                        .Select(x => new
                        {
                            x.CourseId,
                            x.Course.Code,
                            x.IsOptional
                        }).ToList(),
                    CourseCode = x.Course.Code,
                    CourseName = x.Course.Name,
                    x.Course.Credits,
                    x.IsElective,
                    x.RequiredCredits,
                    curriculum = x.Curriculum.Code,
                    HasSections = x.Course.CourseTerms.Any(y => y.TermId == term.Id)
                }).ToListAsync();

            var approvedCredits = academicYearCourses.Where(x => academicHistories.Any(y => y.CourseId == x.CourseId && y.Approved)).Sum(x => x.Credits);

            var query = academicYearCourses
                .Where(x => !academicHistories.Any(ah => ah.CourseId == x.CourseId && ah.Approved));

            if (!enrollmentTurn.SpecialEnrollment)
                query = query.Where(x => x.AcademicYear <= model.AcademicYear + academicYearDispersion);

            var parallelCoursesLimit = await _context.CareerParallelCourses
                    .Where(x => x.CareerId == student.CareerId && x.AcademicYear == student.CurrentAcademicYear && x.AppliesForStudents)
                    .FirstOrDefaultAsync();

            if (parallelCoursesLimit != null)
            {
                query = query.Where(x =>
                ((x.PreRequisites.Where(p => !p.IsOptional).All(p => academicHistories.Any(h => h.CourseId == p.CourseId && h.Approved))
                && (!x.PreRequisites.Where(p => p.IsOptional).Any() || x.PreRequisites.Where(p => p.IsOptional).Any(p => academicHistories.Any(h => h.CourseId == p.CourseId && h.Approved))))
                || x.AcademicYear <= parallelCoursesLimit.AcademicYear)
                && x.RequiredCredits <= approvedCredits);
            }
            else query = query
                    .Where(x => x.PreRequisites.Where(x => !x.IsOptional).All(p => academicHistories.Any(h => h.CourseId == p.CourseId && h.Approved))
                    && (!x.PreRequisites.Where(p => p.IsOptional).Any() || x.PreRequisites.Where(x => x.IsOptional).Any(p => academicHistories.Any(h => h.CourseId == p.CourseId && h.Approved)))
                    && x.RequiredCredits <= approvedCredits);

            var tmpEnrollments = await _tmpEnrollmentService.GetCoursesIdByStudentAndTermId(model.Id, term.Id);

            var academicHistoriesHash = new List<Guid>();

            academicHistoriesHash = academicHistories
                    .Where(x => x.Type != ConstantHelpers.AcademicHistory.Types.EXTRAORDINARY_EVALUATION
                    && x.Type != ConstantHelpers.AcademicHistory.Types.REEVALUATION
                    && x.Type != ConstantHelpers.AcademicHistory.Types.DEFERRED)
                    .Select(x => x.CourseId).ToList();

            model.AvailableCourses = query
                .Select(a => new CourseViewModel
                {
                    Id = a.CourseId,
                    Code = a.CourseCode,
                    Name = a.CourseName,
                    Credits = a.Credits,
                    AcademicYear = a.AcademicYear,
                    Time = academicHistoriesHash.Count(ah => a.CourseId == ah) + 1,
                    HasSections = a.HasSections, // si tiene courseterm = tiene secciones creadas
                    IsElective = a.IsElective,
                    IsSelected = tmpEnrollments.Any(x => x == a.CourseId),
                    AcademicProgram = a.AcademicProgramId.HasValue ? a.AcademicProgramName : "--",
                    Curriculum = a.curriculum
                }).ToList();

            if (term.IsSummer)
            {
                var coursesToRemove = model.AvailableCourses.Where(x => x.AcademicYear >= model.AcademicYear && x.Time == 1).ToList();
                foreach (var item in coursesToRemove)
                {
                    model.AvailableCourses.Remove(item);
                }
            }

            if (model.AvailableCourses.Where(x => x.Time > 1).Count() > irregularDissaprovedCoursesLimit)
            {
                foreach (var item in model.AvailableCourses.Where(x => x.Time == 1).ToList())
                {
                    model.AvailableCourses.Remove(item);
                }
            }

            if (model.AvailableCourses.Any(x => x.Time >= 4))
            {
                if (term.IsSummer)
                {
                    model.AvailableCourses.Clear();
                }
                else
                {
                    model.AvailableCourses = model.AvailableCourses.Where(x => x.Time >= 4).ToList();
                }
            }

            model.AvailableCourses = model.AvailableCourses.Where(x => x.HasSections).ToList();
            model.AvailableCourses = model.AvailableCourses.OrderBy(x => x.AcademicYear).ToList();

            return View(model);
        }

        /// <summary>
        /// Retorna el horario del alumno en formato FullCalendar
        /// </summary>
        /// <returns>Horario del estudiante</returns>
        [HttpGet("alumno/horario")]
        public async Task<IActionResult> GetStudentSchedule()
        {
            var term = await GetActiveTerm();
            var userId = _userManager.GetUserId(User);

            var result = await _classScheduleService.GetAllWithData(term.Id, userId);

            return Ok(result);
        }

        /// <summary>
        /// Retorna los cursos seleccionados por el estudiante para su matrícula
        /// </summary>
        /// <returns>Lista de cursos seleccionados</returns>
        [HttpGet("alumno/cursos")]
        public async Task<IActionResult> GetStudentCourses()
        {
            var term = await GetActiveTerm();
            var userId = _userManager.GetUserId(User);

            var result = await _tmpEnrollmentService.GetAllWithData(userId, term.Id);

            return Ok(result);
        }

        /// <summary>
        /// Retorna las secciones disponibles del curso seleccionado en el periodo activo, valida cruces con el horario del estudiante
        /// </summary>
        /// <param name="id">Id del curso</param>
        /// <returns>Lista de secciones</returns>
        [HttpGet("curso/secciones/{id}")]
        public async Task<IActionResult> GetCourseSections(Guid id)
        {
            var term = await GetActiveTerm();
            var userId = _userManager.GetUserId(User);
            var sentParameters = _dataTablesService.GetSentParameters();

            //var studentSchedules = await _classScheduleService.GetStudentSchedulesWithData(term.Id, userId);
            //var result = await _sectionService.GetCourseSectionDatatable(sentParameters, studentSchedules, term.Id, id);

            var student = await _studentService.GetStudentByUser(userId);
            var result = await _sectionService.GetStudentAvailableSectionsDatatable(sentParameters, student.Id, id, term.Id);
            return Ok(result);
        }

        /// <summary>
        /// Metodo para registrar la matrícula temporal del estudiante en la seccion indicada
        /// </summary>
        /// <param name="id">Id de la seccion</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("alumno/seccion/asignar")]
        public async Task<IActionResult> CreateTmpEnrollment(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest("Debe seleccionar una sección");
            var userId = _userManager.GetUserId(User);
            var student = await _studentService.GetStudentByUser(userId);

            var tmpEnrollment = new TmpEnrollment
            {
                SectionId = id,
                StudentId = student.Id,
                IsAdminRectification = false
            };

            var result = await _tmpEnrollmentService.Insert(tmpEnrollment);

            if (!result.Item1)
                return BadRequest(result.Item2);

            return Ok();
        }
        /// <summary>
        /// Metodo utilizado para eliminar la seccion relacionada al estudiante
        /// </summary>
        /// <param name="id">Id de la relación entre estudiante y sección</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("alumno/seccion/eliminar")]
        public async Task<IActionResult> DeleteStudentSection(Guid id)
        {
            var error = await ValidateAcess();
            if (error != null) return BadRequest(error.Message);

            var userId = _userManager.GetUserId(User);
            var studentSection = await _tmpEnrollmentService.GetStudentSection(id, userId);


            if (studentSection == null) return BadRequest();

            await _tmpEnrollmentService.DeleteById(studentSection.Id);

            return Ok();
        }

        #region Helpers
        /// <summary>
        /// Valida el acceso al sistema de matricula del estudiante, cumpliendo con las fechas establecidas 
        /// </summary>
        /// <returns>Errores encontrados en su acceso</returns>
        private async Task<EnrollmentErrowViewModel> ValidateAcess()
        {
            var term = await GetActiveTerm();
            var error = new EnrollmentErrowViewModel();

            if (term == null)
            {
                error.Message = $"No se encuentra dentro del periodo de matrícula.";
                return error;
            }

            if (term.PreEnrollmentStartDate > DateTime.UtcNow || DateTime.UtcNow > term.PreEnrollmentEndDate)
            {
                error.Message = $"No se encuentra dentro de las fechas para visualizar cursos hábiles.";
                return error;
            }

            return null;
        }
        #endregion
    }
}
