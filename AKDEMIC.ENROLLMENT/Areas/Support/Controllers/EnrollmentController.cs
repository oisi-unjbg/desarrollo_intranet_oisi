using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENROLLMENT.Areas.Student.Models;
using AKDEMIC.ENROLLMENT.Areas.Support.Models.EnrollmentViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.ENROLLMENT.Areas.Support.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_SUPPORT)]
    [Area("Support")]
    [Route("soporte/matricula")]
    public class EnrollmentController : BaseController
    {
        private readonly IConfigurationService _configurationService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly IStudentObservationService _studentObservationService;
        private readonly ITermService _termService;
        private readonly ISectionService _sectionService;
        private readonly IClassScheduleService _classScheduleService;
        private readonly IStudentService _studentService;
        private readonly AkdemicContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public EnrollmentController(
            IDataTablesService dataTablesService,
            IConfigurationService configurationService,
            IAcademicYearCourseService academicYearCourseService,
            IStudentObservationService studentObservationService,
            ITermService termService,
            ISectionService sectionService,
            IClassScheduleService classScheduleService,
            IStudentService studentService,
            AkdemicContext context,
            UserManager<ApplicationUser> userManager
            ) : base(dataTablesService)
        {
            _context = context;
            _configurationService = configurationService;
            _academicYearCourseService = academicYearCourseService;
            _studentObservationService = studentObservationService;
            _userManager = userManager;
            _termService = termService;
            _sectionService = sectionService;
            _classScheduleService = classScheduleService;
            _studentService = studentService;
        }
        /// <summary>
        /// Vista inicial de Soporte de Matrícula
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista completa de estudiantes con turno de matrícula filtrada segun parámetros del usuario
        /// </summary>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="type">Estado del estudiante</param>
        /// <param name="academicYear">Ciclo del estudiante</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Lista de estudiantes</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetStudents(Guid facultyId, Guid careerId, int? type, int? academicYear, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);

            Expression<Func<ENTITIES.Models.Generals.Student, dynamic>> orderByPredicate = null;

            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = (x) => x.Career.Faculty.Name;
                    break;
                case "1":
                    orderByPredicate = (x) => x.Career.Name;
                    break;
                case "2":
                    orderByPredicate = (x) => x.User.UserName;
                    break;
                case "3":
                    orderByPredicate = (x) => x.User.FullName;
                    break;
                case "4":
                    //if (term.Status == ConstantHelpers.TERM_STATES.FINISHED) orderByPredicate = (x) => !x.AcademicSummaries.Where(y => y.TermId == termId).Any() ? x.CurrentAcademicYear : x.AcademicSummaries.Where(y => y.TermId == termId).Max(y => y.StudentAcademicYear);
                    //else orderByPredicate = (x) => x.CurrentAcademicYear;
                    break;
                case "5":
                    //orderByPredicate = (x) => x.StudentSections.Where(ss => ss.Section.CourseTerm.TermId == termId).Sum(ss => ss.Section.CourseTerm.Course.Credits);
                    break;
                default:
                    break;
            }

            var query = _context.Students
                .Where(x => x.Status != ConstantHelpers.Student.States.GRADUATED
                && x.Status != ConstantHelpers.Student.States.BACHELOR
                && x.Status != ConstantHelpers.Student.States.QUALIFIED)
                .AsNoTracking();

            if (facultyId != Guid.Empty) query = query.Where(x => x.Career.FacultyId == facultyId);
            if (careerId != Guid.Empty) query = query.Where(x => x.CareerId == careerId);
            if (type.HasValue && type != -1) query = query.Where(x => x.Status == type);
            if (academicYear.HasValue) query = query.Where(x => x.CurrentAcademicYear == academicYear);


            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.User.UserName.ToUpper().Contains(search.ToUpper()) || x.User.FullName.ToUpper().Contains(search.ToUpper()));

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .Select(s => new
                {
                    career = s.Career.Name,
                    code = s.User.UserName,
                    name = s.User.FullName,
                    curriculum = s.Curriculum.Code,
                    academicYear = s.CurrentAcademicYear,
                    enrolled = s.StudentSections.Any(y => y.Section.CourseTerm.TermId == term.Id),
                    turn = s.EnrollmentTurns.Any(y => y.TermId == term.Id)
                    ? s.EnrollmentTurns.Any(y => y.TermId == term.Id && y.IsOnline) ? 1 : 0
                    : -1,
                    availableCredits = s.EnrollmentTurns.Where(y => y.TermId == term.Id).Select(y => y.CreditsLimit).FirstOrDefault(),
                    enrolledCredits = s.StudentSections.Where(y => y.Section.CourseTerm.TermId == term.Id).Sum(y => y.Section.CourseTerm.Course.Credits),
                    phone = s.User.PhoneNumber,
                    email = s.User.Email,
                    //status = s.Status,
                    status = ConstantHelpers.Student.States.VALUES[s.Status],
                    lastTerm = s.AcademicSummaries.Any()
                    ? s.AcademicSummaries.OrderByDescending(x => x.Term.Year).OrderByDescending(x => x.Term.Number).Select(x => x.Term.Name).FirstOrDefault()
                    : "-",
                    id = s.Id
                }).ToListAsync();

            //var data2 = data
            //    .Select(x => new
            //    {
            //        status = ConstantHelpers.Student.States.VALUES[x.status]
            //    });

            var recordsTotal = data.Count;

            var result = new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,// recordsTotal,
                RecordsTotal = recordsFiltered
            };

            return Ok(result);
        }
        /// <summary>
        /// Retorna la vista de matrícula en línea, similar a la vista de estudiante
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <returns>Vista de matrícula del estudiante</returns>
        [HttpGet("detalle/{studentId}")]
        public async Task<IActionResult> Detail(Guid studentId)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            var student = await _context.Students
              .Where(x => x.Id == studentId)
              .Select(x => new
              {
                  x.Id,
                  x.UserId,
                  x.User.FullName,
                  x.User.UserName,
                  x.CareerId,
                  Career = x.Career.Name,
                  CareerCode = x.Career.Code,
                  x.CurrentAcademicYear,
                  x.CurriculumId,
                  Curriculum = x.Curriculum.Code,
                  x.AcademicProgramId
              }).FirstOrDefaultAsync();

            var model = new EnrollmentViewModel
            {
                Id = student.Id,
                FullName = student.FullName,
                StudentCode = student.UserName,
                CareerId = student.CareerId,
                Career = student.Career,
                Term = "-",
                AcademicYear = student.CurrentAcademicYear,
                CurriculumId = student.CurriculumId,
                Curriculum = student.Curriculum,
                UserId = student.UserId
            };

            var enrollmentPaymentMethod = byte.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));
            ViewData["paymentMethod"] = enrollmentPaymentMethod;

            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            if (term == null)
            {
                model.ErrorMessage = $"No se encuentra dentro del periodo de matrícula.";
                return View(model);
            }

            model.Term = term.Name;
            var enrollmentTurn = await _context.EnrollmentTurns
                .Where(x => x.StudentId == student.Id && x.TermId == term.Id)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            #region Access Validations

            if ((term.EnrollmentStartDate > DateTime.UtcNow || DateTime.UtcNow > term.EnrollmentEndDate)
                && (term.ComplementaryEnrollmentStartDate > DateTime.UtcNow || DateTime.UtcNow > term.ComplementaryEnrollmentEndDate))
            {
                model.ErrorMessage = $"No se encuentra dentro del periodo de matrícula {term.Name}.";
                return View(model);
            }

            var hasPendingPayments = await _context.Payments.AnyAsync(x => x.UserId == student.UserId
                && (x.Type == CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.ENROLLMENT || x.Type == CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT)
                && x.Status == CORE.Helpers.ConstantHelpers.PAYMENT.STATUS.PENDING);

            if (enrollmentPaymentMethod == 1) //Pago previo a matricula
            {
                if (hasPendingPayments)
                {
                    model.ErrorMessage = $"Debe realizar el pago correspondiente de matrícula antes de ingresar al sistema a matricularse.";
                    return View(model);
                }
            }

            var hasOtherPayments = await _context.Payments.AnyAsync(x => x.UserId == student.UserId
                && (x.Type != CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.ENROLLMENT && x.Type != CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT)
                && x.Status == CORE.Helpers.ConstantHelpers.PAYMENT.STATUS.PENDING);

            if (hasOtherPayments)
            {
                model.ErrorMessage = $"Presenta una deuda. Debe realizar el pago correspondiente antes de ingresar al sistema a matricularse.";
                return View(model);
            }

            if (enrollmentTurn == null)
            {
                model.ErrorMessage = $"No presenta un turno para la matricula del periodo {term.Name}.";
                return View(model);
            }

            if (!enrollmentTurn.IsOnline)
            {
                var errorMessage = $"No cuenta con acceso a la matrícula online. Por favor consulte el calendario académico. Por último, comuníquese con el coordinador de su escuela.";
                model.ErrorMessage = errorMessage;
                return View(model);
            }

            if (DateTime.UtcNow < enrollmentTurn.Time)
            {
                var turnTime = enrollmentTurn.Time;
                turnTime = DateTime.SpecifyKind(turnTime, DateTimeKind.Utc);


                model.ErrorMessage = $"Usted podrá acceder a la matrícula {term.Name} a partir del día";
                return View(model);
            }

            #endregion

            var irregularDissaprovedCoursesLimit = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.IRREGULAR_DISAPPROVED_COURSES_LIMIT));
            var academicYearDispersion = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ACADEMIC_YEAR_DISPERSION));
            var summerTryCounts = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.SUMMER_COURSE_COUNTS_TRY));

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

            var tmpEnrollments = await _context.TmpEnrollments
                .Where(x => x.Section.CourseTerm.TermId == term.Id && x.StudentId == student.Id)
                .Select(x => x.Section.CourseTerm.CourseId)
                .ToListAsync();

            var hashQry = academicHistories.AsQueryable();
            hashQry = hashQry
                    .Where(x => x.Type != ConstantHelpers.AcademicHistory.Types.EXTRAORDINARY_EVALUATION
                    && x.Type != ConstantHelpers.AcademicHistory.Types.REEVALUATION
                    && x.Type != ConstantHelpers.AcademicHistory.Types.DEFERRED);

            if (!summerTryCounts)
                hashQry = hashQry.Where(x => !x.TermIsSummer);

            var academicHistoriesHash = hashQry.Select(x => x.CourseId).ToList();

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

            {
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
            }

            model.AvailableCourses = model.AvailableCourses.Where(x => x.HasSections).ToList();

            model.AvailableCourses = model.AvailableCourses.OrderBy(x => x.AcademicYear).ToList();
            model.IsConfirmed = enrollmentTurn.IsConfirmed;
            model.IsReceived = enrollmentTurn.IsReceived;
            model.MaxCredits = enrollmentTurn.CreditsLimit;

            if (model.IsConfirmed) model.WereProceduresPaid = !hasPendingPayments;

            model.HasDirectedCourses = await _context.DirectedCourseStudents.AnyAsync(x => x.StudentId == student.Id && x.DirectedCourse.TermId == term.Id)
               || await _context.ExtraordinaryEvaluationStudents.AnyAsync(x => x.StudentId == student.Id && x.ExtraordinaryEvaluation.TermId == term.Id);

            var time = stopwatch.Elapsed.ToString();
            return View(model);
        }

        /// <summary>
        /// Retorna las secciones disponibles del curso seleccionado en el periodo activo, valida cruces con el horario del estudiante
        /// </summary>
        /// <param name="studentId">Id del curso</param>
        /// <param name="courseId">Id del curso</param>
        /// <returns>Lista de horarios de un curso</returns>
        [HttpGet("detalle/{studentId}/curso/secciones/{courseId}")]
        public async Task<IActionResult> GetCourseSections(Guid studentId, Guid courseId)
        {
            var term = await _termService.GetActiveTerm();
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _sectionService.GetStudentAvailableSectionsDatatable(sentParameters, studentId, courseId, term.Id);

            return Ok(result);
        }

        /// <summary>
        /// Retorna el historial académico del estudiante de su plan actual
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Historial de notas</returns>
        [HttpGet("detalle/{id}/historial/cursos")]
        public async Task<IActionResult> GetCurriculumCourses(Guid id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _academicYearCourseService.GetEnrollmentCurriculumCoursesDatatable(sentParameters, id);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de cursos electivos de su plan y sus notas correspondientes
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Lista de cursos electivos</returns>
        [HttpGet("detalle/{id}/historial/electivos")]
        public async Task<IActionResult> GetCurriculumElectives(Guid id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _academicYearCourseService.GetCurriculumElectivesDatatable(sentParameters, id);

            return Ok(result);
        }
        /// <summary>
        /// Método para validar la razón por la que el curso no está habilitado para el estudiante en el periodo actual
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <param name="courseId">Id del curso</param>
        /// <returns>Mensaje del motivo</returns>
        [HttpGet("detalle/{id}/historial/validar")]
        public async Task<IActionResult> ValidatePendingCourse(Guid id, Guid courseId)
        {
            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            if (term == null) return BadRequest("No se encuentra dentro del periodo de matrícula.");

            var student = await _context.Students
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    x.Id,
                    x.CurriculumId,
                    CareerCode = x.Career.Code,
                    x.CurrentAcademicYear,
                    x.CareerId,
                    x.User.UserName
                }).FirstOrDefaultAsync();

            var academicYearCourse = await _context.AcademicYearCourses
                .Where(x => x.CurriculumId == student.CurriculumId && x.CourseId == courseId)
                .Select(x => new
                {
                    x.Course.Code,
                    x.Course.Name,
                    x.AcademicYear,
                    PreRequisites = x.PreRequisites
                        .Select(x => new
                        {
                            x.CourseId,
                            x.Course.Code,
                            x.IsOptional
                        }).ToList(),
                    x.RequiredCredits,
                    HasSections = x.Course.CourseTerms.Any(y => y.TermId == term.Id)
                }).FirstOrDefaultAsync();

            if (await _context.AcademicHistories.AnyAsync(x => x.StudentId == student.Id && x.CourseId == courseId && x.Approved))
                return Ok($"El estudiante ya aprobó el cursos {academicYearCourse.Code}-{academicYearCourse.Name}");

            var academicYearDispersion = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ACADEMIC_YEAR_DISPERSION));

            var enrollmentTurn = await _context.EnrollmentTurns.FirstOrDefaultAsync(x => x.StudentId == student.Id && x.TermId == term.Id);
            if (enrollmentTurn == null || !enrollmentTurn.SpecialEnrollment)
                if (academicYearCourse.AcademicYear > student.CurrentAcademicYear + academicYearDispersion)
                    return BadRequest($"No puede matricularse en el curso {academicYearCourse.Code}-{academicYearCourse.Name} debido a una dispersión de ciclos.");

            var academicHistories = await _context.AcademicHistories
             .Where(x => x.StudentId == student.Id && x.Course.AcademicYearCourses.Any(y => y.CurriculumId == student.CurriculumId))
             .Select(x => new
             {
                 x.CourseId,
                 x.Approved,
                 x.Course.Credits,
                 TermYear = x.Term.Year,
                 TermNumber = x.Term.Number,
                 TermIsSummer = x.Term.IsSummer,
                 x.Type,
                 x.Grade
             }).ToListAsync();

            var approvedCourses = academicHistories.Where(x => x.Approved).Select(x => x.CourseId).ToHashSet();
            var approvedCredits = academicHistories.Where(x => x.Approved).Sum(x => x.Credits);

            var parallelCoursesLimit = await _context.CareerParallelCourses
                    .Where(x => x.CareerId == student.CareerId && x.AcademicYear == student.CurrentAcademicYear && x.AppliesForStudents)
                    .FirstOrDefaultAsync();

            if (academicYearCourse.RequiredCredits > approvedCredits)
                return BadRequest($"El estudiante debe contar con {academicYearCourse.RequiredCredits} créditos aprobados para llevar el curso {academicYearCourse.Code}-{academicYearCourse.Name}");

            if (parallelCoursesLimit != null)
            {
                if (((academicYearCourse.PreRequisites.Where(x => !x.IsOptional).All(x => approvedCourses.Contains(x.CourseId))
                    && (!academicYearCourse.PreRequisites.Any(x => x.IsOptional) || academicYearCourse.PreRequisites.Where(x => x.IsOptional).Any(x => approvedCourses.Contains(x.CourseId))))
                    || academicYearCourse.AcademicYear <= parallelCoursesLimit.AcademicYear) && academicYearCourse.RequiredCredits <= approvedCredits)
                {

                }
                else
                {
                    var requisites = academicYearCourse.PreRequisites
                        .Where(x => !x.IsOptional && !approvedCourses.Contains(x.CourseId))
                        .Select(x => x.Code)
                        .OrderBy(x => x)
                        .ToList();

                    if (requisites.Count > 0)
                    {
                        var requisitesText = string.Join(", ", requisites);
                        return BadRequest($"Debe aprobar todos los cursos obligatorios requeridos para llevar el curso {academicYearCourse.Code}-{academicYearCourse.Name}. Cursos pendientes: {requisitesText}");
                    }

                    if (academicYearCourse.PreRequisites.Any(x => x.IsOptional) && !academicYearCourse.PreRequisites.Where(x => x.IsOptional).Any(x => approvedCourses.Contains(x.CourseId)))
                    {
                        var electives = academicYearCourse.PreRequisites
                            .Where(x => x.IsOptional && !approvedCourses.Contains(x.CourseId))
                            .Select(x => x.Code)
                            .OrderBy(x => x)
                            .ToList();

                        var electiveText = string.Join(", ", electives);
                        return BadRequest($"Debe aprobar uno de los cursos electivos requeridos para llevar el curso {academicYearCourse.Code}-{academicYearCourse.Name}. Cursos electivos: {electiveText}");
                    }

                    return BadRequest($"No cumple con los requisitos para llevar el curso {academicYearCourse.Code}-{academicYearCourse.Name}");
                }
            }
            else
            {
                if (academicYearCourse.PreRequisites.Where(x => !x.IsOptional).All(x => approvedCourses.Contains(x.CourseId))
                   && (!academicYearCourse.PreRequisites.Any(x => x.IsOptional) || academicYearCourse.PreRequisites.Where(x => x.IsOptional).Any(x => approvedCourses.Contains(x.CourseId)))
                   && academicYearCourse.RequiredCredits <= approvedCredits)
                {

                }
                else
                {
                    var requisites = academicYearCourse.PreRequisites
                        .Where(x => !x.IsOptional && !approvedCourses.Contains(x.CourseId))
                        .Select(x => x.Code)
                        .OrderBy(x => x)
                        .ToList();

                    if (requisites.Count > 0)
                    {
                        var requisitesText = string.Join(", ", requisites);
                        return BadRequest($"Debe aprobar todos los cursos obligatorios requeridos para llevar el curso {academicYearCourse.Code}-{academicYearCourse.Name}. Cursos pendientes: {requisitesText}");
                    }

                    if (academicYearCourse.PreRequisites.Any(x => x.IsOptional) && !academicYearCourse.PreRequisites.Where(x => x.IsOptional).Any(x => approvedCourses.Contains(x.CourseId)))
                    {
                        var electives = academicYearCourse.PreRequisites
                            .Where(x => x.IsOptional && !approvedCourses.Contains(x.CourseId))
                            .Select(x => x.Code)
                            .OrderBy(x => x)
                            .ToList();

                        var electiveText = string.Join(", ", electives);
                        return BadRequest($"Debe aprobar uno de los cursos electivos requeridos para llevar el curso {academicYearCourse.Code}-{academicYearCourse.Name}. Cursos electivos: {electiveText}");
                    }

                    return BadRequest($"No cumple con los requisitos para llevar el curso {academicYearCourse.Code}-{academicYearCourse.Name}");
                }
            }

            var irregularDisapprovedCoursesLimit = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.IRREGULAR_DISAPPROVED_COURSES_LIMIT));
            var summerTryCounts = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.SUMMER_COURSE_COUNTS_TRY));

            var hashQry = academicHistories.AsQueryable();
            hashQry = hashQry
                    .Where(x => x.Type != ConstantHelpers.AcademicHistory.Types.EXTRAORDINARY_EVALUATION
                    && x.Type != ConstantHelpers.AcademicHistory.Types.REEVALUATION
                    && x.Type != ConstantHelpers.AcademicHistory.Types.DEFERRED);

            if (!summerTryCounts)
                hashQry = hashQry.Where(x => !x.TermIsSummer);

            academicHistories = hashQry.ToList();

            var courseTry = academicHistories.Where(x => x.CourseId == courseId).Count() + 1;

            if (term.IsSummer)
            {
                if (academicYearCourse.AcademicYear >= student.CurrentAcademicYear && courseTry == 1)
                    return BadRequest($"No puede llevar un curso por primera vez de un ciclo superior o igual al estudiante en verano. Curso {academicYearCourse.Code}-{academicYearCourse.Name}");
            }

            var disapprovedCourses = academicHistories
                .GroupBy(x => x.CourseId)
                .Select(x => new
                {
                    x.Key,
                    Approved = x.Any(y => y.Approved),
                    Try = x.Count() + 1
                }).Where(x => !x.Approved).ToList();

            if (courseTry == 1 && disapprovedCourses.Count > irregularDisapprovedCoursesLimit)
                return BadRequest($"Excede el máximo de cursos desaprobados por lo que esta obligado a llevar esos cursos primero");

            {
                if (disapprovedCourses.Any(x => x.Try >= 4))
                {
                    if (term.IsSummer)
                        return BadRequest($"Tiene un curso desaprobado por 3ra o más vez. No puede matricularse en un periodo de verano.");
                    else
                    {
                        if (courseTry < 4)
                            return BadRequest($"Solo podrá matricularse en los cursos desaprobados por 3ra o más vez.");
                    }
                }
            }

            if (!academicYearCourse.HasSections)
                return BadRequest($"El curso {academicYearCourse.Code}-{academicYearCourse.Name} no cuenta con secciones habilitadas para este periodo");

            return Ok($"El estudiante está habilitado para llevar el curso {academicYearCourse.Code}-{academicYearCourse.Name}");
        }
        /// <summary>
        /// Retorna la lista de cursos del plan anterior por lo que convalidó un curso el alumno
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <param name="courseId">Id del curso</param>
        /// <returns>Lista de cursos convalidados</returns>
        [HttpGet("detalle/{id}/historial/equivalencia")]
        public async Task<IActionResult> GetCurriculumCourseEquivalences(Guid id, Guid courseId)
        {
            var result = await _academicYearCourseService.GetCourseEquivalences(id, courseId);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de observaciones relacionadas al estudiante
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <returns>Lista de observaciones</returns>
        [HttpGet("observaciones/get")]
        public async Task<IActionResult> GetObservations(Guid studentId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            Expression<Func<StudentObservation, dynamic>> orderByPredicate = null;

            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.Observation);
                    break;
                case "1":
                    orderByPredicate = ((x) => x.User.UserName);
                    break;
                case "2":
                    orderByPredicate = ((x) => x.CreatedAt);
                    break;
                default:
                    orderByPredicate = ((x) => x.CreatedAt);
                    break;
            }

            var query = _context.StudentObservations
                .Where(x => x.StudentId == studentId && x.Type == ConstantHelpers.OBSERVATION_TYPES.ACADEMICYEAR_UPDATE)
                .AsNoTracking();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    id = x.Id,
                    observation = x.Observation,
                    user = string.IsNullOrEmpty(x.UserId) ? "---" : x.User.UserName,
                    date = x.CreatedAt.ToLocalDateTimeFormat(),
                    type = ConstantHelpers.OBSERVATION_TYPES.VALUES[x.Type]
                }).ToListAsync();

            var recordsTotal = data.Count;

            var result = new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsTotal,
                RecordsTotal = recordsTotal
            };

            return Ok(result);
        }
        /// <summary>
        /// Método para actualizar el ciclo actual del estudiante de forma manual
        /// </summary>
        /// <param name="model">Parámetros del estudiante y ciclo</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("actualizar-ciclo")]
        public async Task<IActionResult> UpdateAcademicYear(StudentViewModel model)
        {
            var student = await _context.Students.FindAsync(model.StudentId);

            if (student.CurrentAcademicYear != model.AcademicYear)
            {
                var term = await _termService.GetActiveTerm();
                var observation = new StudentObservation
                {
                    StudentId = model.StudentId,
                    Observation = $"Cambio del ciclo de estudiante. Previo: {student.CurrentAcademicYear}. Nuevo: {model.AcademicYear}",
                    UserId = _userManager.GetUserId(User),
                    Type = ConstantHelpers.OBSERVATION_TYPES.ACADEMICYEAR_UPDATE,
                    TermId = term != null ? term.Id : (Guid?)null
                };
                await _context.StudentObservations.AddAsync(observation);

                student.CurrentAcademicYear = model.AcademicYear;
                await _context.SaveChangesAsync();
            }
            return Ok();
        }
    }
}
