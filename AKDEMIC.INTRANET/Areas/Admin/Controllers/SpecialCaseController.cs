// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System.Linq;
using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.INTRANET.Controllers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Primitives;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Intranet;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.INTRANET.Areas.Admin.Models.SpecialCaseViewModels;
using System.IO;
using AKDEMIC.ENTITIES.Models.Enrollment;
using System.Management.Automation.Runspaces;
using DinkToPdf;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;

namespace AKDEMIC.INTRANET.Areas.Admin.Controllers
{
    [Authorize(Roles =
     ConstantHelpers.ROLES.SUPERADMIN
    )]
    [Area("Admin")]
    [Route("admin/casos-especiales")]
    public class SpecialCaseController : BaseController
    {
        private readonly AkdemicContext _context;
        private readonly IActionContextAccessor _accessor;
        private readonly IAcademicSummariesService _academicSummariesService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly IDataTablesService _dataTablesService;
        private readonly ICloudStorageService _cloudStorageService;
        private readonly IConfigurationService _configurationService;
        private readonly ICourseUnitService _courseUnitService;
        private readonly IUserService _userService;
        private readonly IEvaluationService _evaluationService;
        private readonly IConfigurationService _configurationService1;

        public SpecialCaseController(
            AkdemicContext context,
            IActionContextAccessor accessor,
            IAcademicSummariesService academicSummariesService,
            IStudentSectionService studentSectionService,
            IDataTablesService dataTablesService,
            ICloudStorageService cloudStorageService,
            IConfigurationService configurationService,
            ICourseUnitService courseUnitService,
            IUserService userService,
            IEvaluationService evaluationService,
            IConfigurationService configurationService1
            )
        {
            _context = context;
            _accessor = accessor;
            _academicSummariesService = academicSummariesService;
            _studentSectionService = studentSectionService;
            _dataTablesService = dataTablesService;
            _cloudStorageService = cloudStorageService;
            _configurationService = configurationService;
            _courseUnitService = courseUnitService;
            _userService = userService;
            _evaluationService = evaluationService;
            _configurationService1 = configurationService1;
        }

        public async Task<IActionResult> Index()
        {
            return await ValidateIPConfiguration();
        }

        #region Actualizar nota de estudiantes 

        [HttpGet("actualizar-nota-estudiante")]
        public async Task<IActionResult> UpdateStudentGrade()
        {
            return await ValidateIPConfiguration();
        }

        [HttpGet("actualizar-nota-estudiante/get-courses-datatable")]
        public async Task<IActionResult> CourseStudentDatatable(Guid termId, Guid studentId, byte type)
        {
            var parameters = _dataTablesService.GetSentParameters();

            var query = _context.AcademicHistories.Where(x => x.TermId == termId && x.StudentId == studentId && x.Type == type && !x.Validated).AsNoTracking();

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .Skip(parameters.PagingFirstRecord)
                .Take(parameters.RecordsPerDraw)
                .Select(x => new
                {
                    x.Id,
                    CourseCode = x.Course.Code,
                    CourseName = x.Course.Name,
                    Section = x.Section.Code,
                    isRegular = x.Type == ConstantHelpers.AcademicHistory.Types.REGULAR,
                    Grade = x.Grade
                })
                .ToListAsync();

            var recordsTotal = data.Count;

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }

        [HttpGet("actualizar-nota-estudiante/get-notas-datatable")]
        public async Task<IActionResult> GradesDatatable(Guid academicHistoryId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var academicHistory = await _context.AcademicHistories.Where(x => x.Id == academicHistoryId).FirstOrDefaultAsync();

            var query = _context.Grades.Where(x => x.StudentSection.SectionId == academicHistory.SectionId && x.StudentSection.StudentId == academicHistory.StudentId)
                .AsNoTracking();

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderBy(x => x.Evaluation.CourseUnit.Number)
                .ThenBy(x => x.Evaluation.Week)
               .Skip(parameters.PagingFirstRecord)
               .Take(parameters.RecordsPerDraw)
               .Select(x => new
               {
                   x.StudentSection.Student.User.FullName,
                   x.StudentSection.Student.User.UserName,
                   x.Id,
                   x.Evaluation.Name,
                   x.Value
               })
               .ToListAsync();

            int recordsTotal = data.Count;

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }

        [HttpPost("actualizar-nota-estudiante/actualizar")]
        public async Task<IActionResult> UpdateStudentGradePost(UpdateGradeViewModel model)
        {
            var confi_ip_address = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.IntranetManagement.IP_ADDRESS_UPDATE_STUDENT_GRADE);

            var iPAddress = GetRequestIP();

            if (iPAddress.Trim() != confi_ip_address.Trim())
            {
                return BadRequest("No tiene acceso a actualizar esta información.");
            }

            var grade = await _context.Grades.Where(x => x.Id == model.Id).FirstOrDefaultAsync();
            var evaluation = await _context.Evaluations.Where(x => x.Id == grade.EvaluationId).FirstOrDefaultAsync();
            var studentSection = await _context.StudentSections.Where(x => x.Id == grade.StudentSectionId)
                .Select(x => new
                {
                    x.StudentId,
                    x.FinalGrade,
                    Course = $"{x.Section.CourseTerm.Course.Code} - {x.Section.CourseTerm.Course.Name}"
                })
                .FirstOrDefaultAsync();

            var entity = new SpecialCaseChange
            {
                StudentId = studentSection.StudentId,
                IP = iPAddress,
                Type = ConstantHelpers.SPECIAL_CHANGE_TYPE.CHANGE_GRADE,
                Summary = $"Curso '{studentSection.Course}' | Evaluación '{evaluation.Name}' con nota {grade.Value} se actualizó a {model.Grade}."
            };

            if (model.Resolution != null)
            {
                entity.File = await _cloudStorageService.UploadFile(
                    model.Resolution.OpenReadStream(),
                    ConstantHelpers.CONTAINER_NAMES.STUDENT_OBSERVATION,
                    Path.GetExtension(model.Resolution.FileName)
                    );
            }

            grade.Value = model.Grade;

            await _context.SpecialCaseChanges.AddAsync(entity);
            await _context.SaveChangesAsync();

            await _studentSectionService.RecalculateFinalGrade(grade.StudentSectionId);
            await _academicSummariesService.ReCreateStudentAcademicSummaries(studentSection.StudentId);
            return Ok();
        }

        [HttpPost("actualizar-nota-estudiante/actualizar-historial-academico")]
        public async Task<IActionResult> UpdateAcademicHistory(UpdateGradeViewModel model)
        {
            var confi_ip_address = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.IntranetManagement.IP_ADDRESS_UPDATE_STUDENT_GRADE);

            var iPAddress = GetRequestIP();

            if (iPAddress.Trim() != confi_ip_address.Trim())
            {
                return BadRequest("No tiene acceso a actualizar esta información.");
            }

            var academicHistory = await _context.AcademicHistories.Where(x => x.Id == model.AcademicHistoryId).FirstOrDefaultAsync();
            var term = await _context.Terms.Where(x => x.Id == academicHistory.TermId).FirstOrDefaultAsync();

            var course = await _context.Courses.Where(x => x.Id == academicHistory.CourseId).FirstOrDefaultAsync();

            var entity = new SpecialCaseChange
            {
                StudentId = academicHistory.StudentId,
                IP = iPAddress,
                Type = ConstantHelpers.SPECIAL_CHANGE_TYPE.CHANGE_ACADEMIC_HISTORY,
                Summary = $"Curso '{course.FullName}' con nota {academicHistory.Grade} se actualizó a {model.Grade}."
            };

            if (model.Resolution != null)
            {
                entity.File = await _cloudStorageService.UploadFile(
                    model.Resolution.OpenReadStream(),
                    ConstantHelpers.CONTAINER_NAMES.STUDENT_OBSERVATION,
                    Path.GetExtension(model.Resolution.FileName)
                    );
            }

            academicHistory.Grade = (int)model.Grade;
            academicHistory.Approved = term.MinGrade <= academicHistory.Grade;

            if (academicHistory.Type == ConstantHelpers.AcademicHistory.Types.DEFERRED)
            {
                var deferredExamStudent = await _context.DeferredExamStudents
                    .Where(x => x.StudentId == academicHistory.StudentId && x.DeferredExam.Section.CourseTerm.CourseId == academicHistory.CourseId && x.DeferredExam.Section.CourseTerm.TermId == academicHistory.TermId)
                    .FirstOrDefaultAsync();

                if (deferredExamStudent != null)
                {
                    deferredExamStudent.Grade = (int)model.Grade;
                }
            }

            await _context.SpecialCaseChanges.AddAsync(entity);
            await _context.SaveChangesAsync();
            await _academicSummariesService.ReCreateStudentAcademicSummaries(academicHistory.StudentId);
            return Ok();
        }

        #endregion

        #region Retiro de Curso

        [HttpGet("retiro-curso")]
        public async Task<IActionResult> CourseWithdrawal()
        {
            return await ValidateIPConfiguration();
        }

        [HttpGet("retiro-curso/get-secciones-datatable")]
        public async Task<IActionResult> GetSectionsWithdrawalDatatable(Guid studentId, Guid termId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var query = _context.StudentSections.Where(x => x.StudentId == studentId && x.Section.CourseTerm.TermId == termId).AsNoTracking();

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .Skip(parameters.PagingFirstRecord)
                .Take(parameters.RecordsPerDraw)
                .Select(x => new
                {
                    x.Id,
                    x.Section.Code,
                    CourseCode = x.Section.CourseTerm.Course.Code,
                    CourseName = x.Section.CourseTerm.Course.Name,
                    StatusText = ConstantHelpers.STUDENT_SECTION_STATES.VALUES[x.Status]
                })
                .ToListAsync();

            int recordsTotal = data.Count;

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }

        [HttpPost("retiro-curso/retirar")]
        public async Task<IActionResult> CourseWithdrawalPost(CourseWithdrawalViewModel model)
        {
            var studentSection = await _context.StudentSections.Where(x => x.Id == model.StudentSectionId).FirstOrDefaultAsync();
            var term = await _context.Sections.Where(x => x.Id == studentSection.SectionId).Select(x => x.CourseTerm.Term).FirstOrDefaultAsync();
            var user = await _userService.GetUserByClaim(User);

            var iPAddress = GetRequestIP();

            if (studentSection == null)
                return BadRequest("No se encontró la matrícula.");

            var academicHistory = await _context.AcademicHistories
                .Where(x => x.StudentId == studentSection.StudentId && x.SectionId == studentSection.SectionId && x.Type == ConstantHelpers.AcademicHistory.Types.REGULAR)
                .FirstOrDefaultAsync();

            if (studentSection.Status == ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN)
                return BadRequest("Ya no se encuentra matriculado en el curso.");

            studentSection.Status = ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN;

            if (academicHistory != null)
            {
                academicHistory.Withdraw = true;
                academicHistory.Approved = false;
            }

            var observation = new StudentObservation
            {
                Observation = "Retiro de asignatura",
                StudentId = studentSection.StudentId,
                Type = ConstantHelpers.OBSERVATION_TYPES.OBSERVATION,
                UserId = user.Id,
                TermId = term != null ? term.Id : (Guid?)null
            };

            var data = await _context.Sections.Where(x => x.Id == studentSection.SectionId)
                .Select(x => new
                {
                    Course = $"{x.CourseTerm.Course.Code} - {x.CourseTerm.Course.Name}",
                    x.Code
                })
                .FirstOrDefaultAsync();

            var entity = new SpecialCaseChange
            {
                StudentId = studentSection.StudentId,
                IP = iPAddress,
                Type = ConstantHelpers.SPECIAL_CHANGE_TYPE.WITHDRAWAL,
                Summary = $"Se retiro del Curso '{data.Course}' | Sección {data.Code}"
            };

            await _context.SpecialCaseChanges.AddAsync(entity);
            await _context.SaveChangesAsync();
            return Ok();
        }

        #endregion

        #region Reserva de Matriculas

        [HttpGet("reserva-matricula")]
        public async Task<IActionResult> EnrollmentReservation()
        {
            return await ValidateIPConfiguration();
        }

        [HttpPost("reserva-matricula")]
        public async Task<IActionResult> EnrollmentReservationPost(Guid studentId, Guid termId)
        {
            var user = await _userService.GetUserByClaim(User);
            var term = await _context.Terms.Where(x => x.Id == termId).FirstOrDefaultAsync();
            var student = await _context.Students.Where(x => x.Id == studentId).FirstOrDefaultAsync();
            var iPAddress = GetRequestIP();

            var years = int.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.RESERVATION_TIME_LIMIT));
            var isRenewable = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.RESERVATION_RENEWABLE_PER_SEMESTER));

            var studentSections = await _context.StudentSections.Where(x => x.StudentId == student.Id && x.Section.CourseTerm.TermId == term.Id).ToListAsync();

            if (!studentSections.Any())
                return BadRequest("No se encontraron matriculas.");

            var academicHistories = await _context.AcademicHistories.Where(x => x.StudentId == student.Id && x.Section.CourseTerm.TermId == term.Id && x.Type == ConstantHelpers.AcademicHistory.Types.REGULAR).ToListAsync();
            var academicSummary = await _context.AcademicSummaries.Where(x => x.StudentId == student.Id && x.TermId == term.Id).FirstOrDefaultAsync();


            //if (academicSummary != null && academicSummary.MeritOrder != 0)
            //    return BadRequest("Se encontraron méritos asignados.");

            if (isRenewable)
            {
                var prevReservations = await _context.EnrollmentReservations
                    .Where(x => x.StudentId == student.Id)
                    .ToListAsync();

                if (prevReservations.Count() * 0.5 >= years)
                    return BadRequest($"El estudiante no puede registrar más reservas de matrícula. Llegó al límite de {years} años.");
            }

            var turn = await _context.EnrollmentTurns.FirstOrDefaultAsync(x => x.StudentId == student.Id && x.TermId == term.Id);
            if (turn != null) turn.IsOnline = false;

            if (studentSections.Any())
            {
                try
                {
                    var studentSectionIds = studentSections.Select(x => x.Id).ToHashSet();

                    var otherQualifications = await _context.OtherQualificationStudents
                        .Where(x => studentSectionIds.Contains(x.StudentSectionId))
                        .ToListAsync();
                    _context.OtherQualificationStudents.RemoveRange(otherQualifications);

                    var temporalGrades = await _context.TemporalGrades
                    .Where(x => studentSectionIds.Contains(x.StudentSectionId))
                    .ToListAsync();
                    _context.TemporalGrades.RemoveRange(temporalGrades);

                    var grades = await _context.Grades
                        .Where(x => studentSectionIds.Contains(x.StudentSectionId))
                        .ToListAsync();
                    _context.Grades.RemoveRange(grades);

                    var gradeCorrections = await _context.GradeCorrections.Where(x => studentSectionIds.Contains(x.Grade.StudentSectionId)).ToListAsync();
                    _context.GradeCorrections.RemoveRange(gradeCorrections);

                    _context.StudentSections.RemoveRange(studentSections);

                    _context.AcademicHistories.RemoveRange(academicHistories);

                    if (academicSummary != null) _context.AcademicSummaries.Remove(academicSummary);

                    await _context.SaveChangesAsync();
                }
                catch (Exception)
                {
                    return BadRequest("El estudiante ya posee información relacionada de sus clases");
                }
            }

            var expirationDate = term.EndDate;

            var reservation = new EnrollmentReservation
            {
                TermId = term.Id,
                ExpirationDate = expirationDate,
                StudentId = student.Id,
                Receipt = null,
                Observation = "",
                //FileURL = string.IsNullOrEmpty(fileUrl) ? null : fileUrl
            };

            var entity = new SpecialCaseChange
            {
                StudentId = student.Id,
                IP = iPAddress,
                Type = ConstantHelpers.SPECIAL_CHANGE_TYPE.ENROLLMENT_RESERVATION,
                Summary = $"Reserva matricula periodo {term.Name}"
            };

            await _context.SpecialCaseChanges.AddAsync(entity);
            await _context.EnrollmentReservations.AddAsync(reservation);
            await _context.SaveChangesAsync();
            return Ok();
        }

        #endregion

        #region 

        [HttpGet("gestion-cursos")]
        public async Task<IActionResult> CourseManagement()
        {
            return await ValidateIPConfiguration();
        }

        [HttpGet("gestion-cursos/curso/{courseId}/periodo/{termId}")]
        public async Task<IActionResult> CourseTermManagement(Guid courseId, Guid termId)
        {
            var courseTerm = await _context.CourseTerms.Where(x => x.CourseId == courseId && x.TermId == termId).FirstOrDefaultAsync();
            return View();
        }

        [HttpPost("gestion-cursos/curso/{courseId}/periodo/{termId}/unidades")]
        public async Task<IActionResult> GetCourseUnits(Guid courseId, Guid termId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var query = _context.CourseUnits.Where(x => x.CourseSyllabus.TermId == termId && x.CourseSyllabus.CourseId == courseId).AsNoTracking();

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .Skip(parameters.PagingFirstRecord)
                .Take(parameters.RecordsPerDraw)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Number
                })
                .ToListAsync();

            var recordsTotal = data.Count;

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }

        [HttpPost("gestion-cursos/unidades/crear")]
        public async Task<IActionResult> CreateCourseUnit(CourseUnitViewModel model)
        {
            var courseSyllabus = await _context.CourseSyllabus.Where(x => x.Id == model.CourseSyllabusId).FirstOrDefaultAsync();

            var unit = new CourseUnit
            {
                Name = model.Name,
                WeekNumberStart = model.WeekStart,
                WeekNumberEnd = model.WeekEnd,
                CourseSyllabusId = courseSyllabus.Id
            };

            if (model.EquivalentUnits)
            {
                var units = await _context.CourseUnits.Where(x => x.CourseSyllabusId == unit.CourseSyllabusId && x.Id != unit.Id).ToListAsync();
                units.ForEach(x => x.AcademicProgressPercentage = 0);
                unit.AcademicProgressPercentage = 0;
            }
            else
            {
                var currentAcademicProgesPercentage = await _courseUnitService.GetTotalAcademicProgressPercentage(unit.CourseSyllabusId, model.Id.Value);
                if (model.AcademicProgressPercentage > (100 - currentAcademicProgesPercentage))
                    return BadRequest("El porcentaje total de las unidades no debe pasar el 100%");

                unit.AcademicProgressPercentage = model.AcademicProgressPercentage;
            }

            var anotherUnit = await _courseUnitService.GetInDateRangeBySyllabus(model.WeekStart, model.WeekEnd, model.CourseSyllabusId);

            if (anotherUnit != null)
                return BadRequest($"La unidad se cruza con la unidad \"{anotherUnit.Name}\".");

            if (anotherUnit != null)
                return BadRequest($"La unidad se cruza con la unidad \"{anotherUnit.Name}\".");

            await _courseUnitService.InsertAsync(unit);
            await _studentSectionService.RecalculateFinalGradeByCourseSyllabusId(unit.CourseSyllabusId);
            await UpdateUnitNumbers(unit.CourseSyllabusId);
            return Ok();
        }

        [HttpPost("gestion-cursos/unidades/editar")]
        public async Task<IActionResult> UpdateCourseUnit(CourseUnitViewModel model)
        {
            var unit = await _context.CourseUnits.Where(x => x.Id == model.Id).FirstOrDefaultAsync();

            if (model.EquivalentUnits)
            {
                var units = await _context.CourseUnits.Where(x => x.CourseSyllabusId == unit.CourseSyllabusId && x.Id != unit.Id).ToListAsync();
                units.ForEach(x => x.AcademicProgressPercentage = 0);
                unit.AcademicProgressPercentage = 0;
            }
            else
            {
                var currentAcademicProgesPercentage = await _courseUnitService.GetTotalAcademicProgressPercentage(unit.CourseSyllabusId, model.Id.Value);
                if (model.AcademicProgressPercentage > (100 - currentAcademicProgesPercentage))
                    return BadRequest("El porcentaje total de las unidades no debe pasar el 100%");

                unit.AcademicProgressPercentage = model.AcademicProgressPercentage;
            }

            unit.Name = model.Name;
            unit.WeekNumberStart = model.WeekStart;
            unit.WeekNumberEnd = model.WeekEnd;

            var anotherUnit = await _courseUnitService.GetInDateRangeBySyllabus(model.WeekStart, model.WeekEnd, model.CourseSyllabusId, model.Id);
            if (anotherUnit != null)
                return BadRequest($"La unidad se cruza con la unidad \"{anotherUnit.Name}\".");

            await _courseUnitService.UpdateAsync(unit);
            await _studentSectionService.RecalculateFinalGradeByCourseSyllabusId(unit.CourseSyllabusId);
            await UpdateUnitNumbers(unit.CourseSyllabusId);
            return Ok();

        }

        [HttpPost("gestion-cursos/unidades/eliminar/{courseUnitId}")]
        public async Task<IActionResult> RemoveUnitSave(Guid courseUnitId)
        {
            try
            {
                var courseUnit = await _courseUnitService.GetAsync(courseUnitId);

                if (courseUnit == null)
                    return BadRequest($"No se pudo encontrar la unidad con el id '{courseUnitId}'.");

                var courseSyllabus = await _context.CourseSyllabus.Where(x => x.Id == courseUnit.CourseSyllabusId).FirstOrDefaultAsync();

                await _courseUnitService.DeleteUnitWithData(courseUnitId);

                return Ok();
            }
            catch (Exception)
            {
                return BadRequest("La unidad tienen información relacionada.");
            }
        }

        [HttpGet("gestion-cursos/curso/{courseId}/periodo/{termId}/evaluaciones")]
        public async Task<IActionResult> GetEvaluations(Guid courseId, Guid termId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _evaluationService.GetEvaluationsDatatable(parameters, termId, courseId);
            return Ok(result);
        }

        #endregion

        private async Task<IActionResult> ValidateIPConfiguration()
        {
            var confi_ip_address = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.IntranetManagement.IP_ADDRESS_UPDATE_STUDENT_GRADE);

            if (string.IsNullOrEmpty(confi_ip_address))
            {
                ErrorToastMessage("No se configuró la dirección IP.");
                return RedirectToAction("Index", "Home");
            }

            var iPAddress = GetRequestIP();

            if (iPAddress.Trim() != confi_ip_address.Trim())
            {
                ErrorToastMessage($"{iPAddress} no tiene acceso a esta vista.");
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        private async Task UpdateUnitNumbers(Guid courseSyllabusId)
        {
            //Correguir numero de unidad
            var currentCourseUnits = await _courseUnitService.GetAllBySyllabusId2(courseSyllabusId);
            var courseUnits = await _courseUnitService.GetAllBySyllabusId2(courseSyllabusId);
            var totalUnits = currentCourseUnits.Count();

            var indexUnit = 1;

            var unitsOrder = courseUnits.ToList();

            if (courseUnits.All(x => x.WeekNumberStart != 0))
            {
                unitsOrder = unitsOrder.OrderBy(x => x.WeekNumberStart).ToList();
            }
            else
            {
                unitsOrder = unitsOrder.OrderBy(x => x.Name).ToList();
            }


            foreach (var item in unitsOrder)
            {
                if (item.Number != indexUnit)
                    item.Number = (byte)indexUnit;

                indexUnit++;
            }

            await _courseUnitService.UpdateRangeAsync(unitsOrder);
        }


        #region IP Request

        private string GetRequestIP(bool tryUseXForwardHeader = true)
        {
            string ip = null;

            // todo support new "Forwarded" header (2014) https://en.wikipedia.org/wiki/X-Forwarded-For

            // X-Forwarded-For (csv list):  Using the First entry in the list seems to work
            // for 99% of cases however it has been suggested that a better (although tedious)
            // approach might be to read each IP from right to left and use the first public IP.
            // http://stackoverflow.com/a/43554000/538763
            //
            if (tryUseXForwardHeader)
            {
                var csvList = GetHeaderValueAs<string>("X-Forwarded-For");
                ip = SplitCsv(csvList).FirstOrDefault();
            }

            // RemoteIpAddress is always null in DNX RC1 Update1 (bug).
            if (string.IsNullOrWhiteSpace(ip) && _accessor.ActionContext.HttpContext?.Connection?.RemoteIpAddress != null)
                ip = _accessor.ActionContext.HttpContext.Connection.RemoteIpAddress.ToString();

            if (string.IsNullOrWhiteSpace(ip))
                ip = GetHeaderValueAs<string>("REMOTE_ADDR");

            // _httpContextAccessor.HttpContext?.Request?.Host this is the local host.

            if (string.IsNullOrWhiteSpace(ip))
                throw new Exception("Unable to determine caller's IP.");

            return ip;
        }

        private T GetHeaderValueAs<T>(string headerName)
        {
            StringValues values;

            if (_accessor.ActionContext.HttpContext?.Request?.Headers?.TryGetValue(headerName, out values) ?? false)
            {
                string rawValues = values.ToString();   // writes out as Csv when there are multiple.

                if (!string.IsNullOrWhiteSpace(rawValues))
                    return (T)Convert.ChangeType(values.ToString(), typeof(T));
            }
            return default(T);
        }

        private static List<string> SplitCsv(string csvList, bool nullOrWhitespaceInputReturnsNull = false)
        {
            if (string.IsNullOrWhiteSpace(csvList))
                return nullOrWhitespaceInputReturnsNull ? null : new List<string>();

            return csvList
                .TrimEnd(',')
                .Split(',')
                .AsEnumerable<string>()
                .Select(s => s.Trim())
                .ToList();
        }

        #endregion
    }
}
