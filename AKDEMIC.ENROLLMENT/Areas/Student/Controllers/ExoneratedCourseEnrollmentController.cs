// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Student.Models;
using AKDEMIC.ENROLLMENT.Areas.Student.Models.ExoneratedCourseEnrollmentViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.ENROLLMENT.Areas.Student.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.STUDENTS)]
    [Area("Student")]
    [Route("matricula-exonerados")]
    public class ExoneratedCourseEnrollmentController : BaseController
    {
        private readonly AkdemicContext _context;
        private readonly IPaymentService _paymentService;
        private readonly IStudentService _studentService;
        private readonly IAcademicHistoryService _academicHistoryService;
        private readonly IExtraordinaryEvaluationStudentService _extraordinaryEvaluationStudentService;
        private readonly IAcademicSummariesService _academicSummariesService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IEnrollmentConceptService _enrollmentConceptService;
        private readonly IStudentSectionService _studentSectionService;

        public ExoneratedCourseEnrollmentController(
            AkdemicContext context,
            IConfigurationService configurationService,
            UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            ITermService termService,
            IPaymentService paymentService,
            IStudentService studentService,
            IAcademicHistoryService academicHistoryService,
            IExtraordinaryEvaluationStudentService extraordinaryEvaluationStudentService,
            IAcademicSummariesService academicSummariesService,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            IConverter dinkConverter,
            IEnrollmentConceptService enrollmentConceptService,
            IStudentSectionService studentSectionService)
            : base(userManager, dataTablesService, termService, configurationService)
        {
            _context = context;
            _paymentService = paymentService;
            _studentService = studentService;
            _academicHistoryService = academicHistoryService;
            _extraordinaryEvaluationStudentService = extraordinaryEvaluationStudentService;
            _academicSummariesService = academicSummariesService;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
            _dinkConverter = dinkConverter;
            _enrollmentConceptService = enrollmentConceptService;
            _studentSectionService = studentSectionService;
        }

        public async Task<IActionResult> Index()
        {
            var term = await GetActiveTerm();
            if (term == null) return View("Error", new EnrollmentErrowViewModel { Message = $"No se encuentra dentro del periodo de matrícula." });

            var userId = _userManager.GetUserId(User);
            var student = await _context.Students
                .Where(x => x.UserId == userId)
                .Select(x => new
                {
                    x.Id,
                    x.User.FullName,
                    x.User.UserName,
                    x.CareerId,
                    Career = x.Career.Name,
                    x.CurrentAcademicYear,
                    x.UserId,
                    Curriculum = x.Curriculum.Code,
                    x.CurriculumId,
                    CareerCode = x.Career.Code,
                    x.AcademicProgramId
                }).FirstOrDefaultAsync();
            var enrollmentTurn = await _context.EnrollmentTurns.Where(x => x.StudentId == student.Id && x.TermId == term.Id).AsNoTracking().FirstOrDefaultAsync();

            #region Access Validations

            var lastSummary = await _context.AcademicSummaries
                .Where(x => x.StudentId == student.Id && x.CareerId == student.CareerId)
                .OrderByDescending(x => x.Term.Year)
                .ThenByDescending(x => x.Term.Number)
                .Select(x => new
                {
                    x.WeightedAverageGrade,
                    Term = x.Term.Name
                }).FirstOrDefaultAsync();

            if (lastSummary != null)
            {
                var minAverageGrade = decimal.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.EXONERATED_COURSE_ENROLLMENT_AVERAGE_GRADE));
                if (minAverageGrade > lastSummary.WeightedAverageGrade)
                    return View("Error", new EnrollmentErrowViewModel
                    {
                        Message = $"Su último promedio ponderado semestral obtenido es menor al requerido para la matrícula de cursos exonerados",
                        HasPendingPayments = true
                    });
            }

            //Si esta fuera de rango error
            var configStartDate = await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.EXONERATED_COURSE_ENROLLMENT_START_DATE);
            var configEndDate = await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.EXONERATED_COURSE_ENROLLMENT_END_DATE);

            if (string.IsNullOrEmpty(configStartDate) || string.IsNullOrEmpty(configEndDate))
                return View("Error", new EnrollmentErrowViewModel
                {
                    Message = $"No se encuentra dentro del periodo de matrícula {term.Name}.",
                });

            var initDate = ConvertHelpers.DatepickerToUtcDateTime(configStartDate);
            var endDate = ConvertHelpers.DatepickerToUtcDateTime(configEndDate).AddDays(1).AddTicks(-1);
            if (!(DateTime.UtcNow >= initDate && DateTime.UtcNow <= endDate))
            {
                return View("Error", new EnrollmentErrowViewModel
                {
                    Message = $"No se encuentra dentro del periodo de matrícula {term.Name}.",
                });
            }

            var enrollmentPaymentMethod = byte.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));
            var paymentsPaid = await _paymentService.WereProceduresPaid(userId);

            if (enrollmentPaymentMethod == 1) //Pago previo a matricula
            {
                if (!paymentsPaid)
                    return View("Error", new EnrollmentErrowViewModel
                    {
                        Message = $"Debe realizar el pago correspondiente de matrícula antes de ingresar al sistema a matricularse.",
                        HasPendingPayments = true
                    });
            }

            var otherPaymentsPaid = await _paymentService.WereOtherProceduresPaid(userId);
            if (!otherPaymentsPaid)
                return View("Error", new EnrollmentErrowViewModel
                {
                    Message = $"Presenta una deuda. Debe realizar el pago correspondiente antes de ingresar al sistema a matricularse.",
                    HasPendingPayments = true
                });

            if (enrollmentTurn == null)
            {
                if (await _context.AdminEnrollments.AnyAsync(x => x.StudentId == student.Id && x.TermId == term.Id && x.WasApplied))
                    return RedirectToAction("Information", "Enrollment", new { area = "Student" });

                return View("Error", new EnrollmentErrowViewModel
                {
                    Message = $"No presenta un turno para la matricula del periodo {term.Name}."
                });
            }

            if (!enrollmentTurn.IsOnline)
            {
                var errorMessage = $"No cuenta con acceso a la matrícula online. Por favor consulte el calendario académico. Por último, comuníquese con el coordinador de su escuela.";

                return View("Error", new EnrollmentErrowViewModel
                {
                    Message = errorMessage
                });
            }

            if (DateTime.UtcNow < enrollmentTurn.Time)
            {
                var turnTime = enrollmentTurn.Time;
                turnTime = DateTime.SpecifyKind(turnTime, DateTimeKind.Utc);
                return View("Error",
                    new EnrollmentErrowViewModel
                    {
                        Message = $"Usted podrá acceder a la matrícula {term.Name} a partir del día ",
                        Time = turnTime.ToDefaultTimeZone().ToString("o")
                    });
            }

            var enabledPreEnrollmentSurvey = Guid.TryParse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.PRE_ENROLLMENT_SURVEY), out var preEnrollmentSurvey);
            if (enabledPreEnrollmentSurvey)
            {
                var surveyUser = await _context.SurveyUsers.Where(x => x.SurveyId == preEnrollmentSurvey && x.UserId == student.UserId).FirstOrDefaultAsync();
                if (surveyUser is null)
                {
                    surveyUser = new ENTITIES.Models.Intranet.SurveyUser
                    {
                        UserId = student.UserId,
                        SurveyId = preEnrollmentSurvey,
                        IsGraduated = false
                    };

                    await _context.SurveyUsers.AddAsync(surveyUser);
                    await _context.SaveChangesAsync();
                }

                if (!surveyUser.DateTime.HasValue)
                {
                    var url = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Intranet), "encuestas", "responder", $"{surveyUser.Id}");
                    return Redirect(url);
                }

            }

            #endregion

            var model = new EnrollmentViewModel
            {
                Id = student.Id,
                FullName = student.FullName,
                StudentCode = student.UserName,
                CareerId = student.CareerId,
                Career = student.Career,
                Term = term.Name,
                AcademicYear = student.CurrentAcademicYear,
                CurriculumId = student.CurriculumId,
                Curriculum = student.Curriculum,
                UserId = student.UserId
            };

            var academicYearDispersion = await GetIntConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ACADEMIC_YEAR_DISPERSION);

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

            var enrolledCourses = await _context.StudentSections
                .Where(x => x.StudentId == model.Id && x.Section.CourseTerm.TermId == term.Id)
                .Select(x => x.Section.CourseTerm.CourseId)
                .ToListAsync();

            var academicYearCooursesQry = _context.AcademicYearCourses
                .Where(x => x.CurriculumId == model.CurriculumId && x.IsExonerable)
                .AsNoTracking();

            var allAcademicYearCooursesQry = _context.AcademicYearCourses
                .Where(x => x.CurriculumId == model.CurriculumId)
                .AsNoTracking();

            academicYearCooursesQry = academicYearCooursesQry.Where(x => !x.Course.AcademicProgramId.HasValue || x.Course.AcademicProgramId == student.AcademicProgramId || x.Course.AcademicProgram.Code == "00");
            allAcademicYearCooursesQry = allAcademicYearCooursesQry.Where(x => !x.Course.AcademicProgramId.HasValue || x.Course.AcademicProgramId == student.AcademicProgramId || x.Course.AcademicProgram.Code == "00");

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

            var allAcademicYearCourses = await allAcademicYearCooursesQry
                .Select(x => new
                {
                    x.CourseId,
                    x.Course.Credits
                }).ToListAsync();

            var approvedCredits = allAcademicYearCourses.Where(x => academicHistories.Any(y => y.CourseId == x.CourseId && y.Approved)).Sum(x => x.Credits);

            var academicHistoriesHash = academicHistories.Select(x => x.CourseId).ToList();

            var query = academicYearCourses
                .Where(x => !academicHistoriesHash.Contains(x.CourseId)
                && !enrolledCourses.Contains(x.CourseId));

            if (!enrollmentTurn.SpecialEnrollment)
                query = query.Where(x => x.AcademicYear <= model.AcademicYear + academicYearDispersion);

            query = query
                    .Where(x => x.PreRequisites.Where(x => !x.IsOptional).All(p => academicHistories.Any(h => h.CourseId == p.CourseId && h.Approved))
                    && (!x.PreRequisites.Where(p => p.IsOptional).Any() || x.PreRequisites.Where(x => x.IsOptional).Any(p => academicHistories.Any(h => h.CourseId == p.CourseId && h.Approved)))
                    && x.RequiredCredits <= approvedCredits);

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
                    AcademicProgram = a.AcademicProgramId.HasValue ? a.AcademicProgramName : "--",
                    Curriculum = a.curriculum
                }).ToList();

            model.AvailableCourses = model.AvailableCourses.OrderBy(x => x.AcademicYear).ToList();

            model.IsConfirmed = await _context.ExtraordinaryEvaluationStudents
                .Where(x => x.StudentId == student.Id && x.ExtraordinaryEvaluation.TermId == term.Id)
                .AnyAsync();

            model.IsReceived = enrollmentTurn.IsReceived;
            model.MaxCredits = enrollmentTurn.CreditsLimit;

            var exoneratedCoursePendingPayments = await _context.Payments.AnyAsync(x => x.UserId == userId
                                && x.Type == ConstantHelpers.PAYMENT.TYPES.EXONERATED_COURSE_ENROLLMENT
                                && x.Status == ConstantHelpers.PAYMENT.STATUS.PENDING
                                && x.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE);

            if (model.IsConfirmed)
                model.WereProceduresPaid = !exoneratedCoursePendingPayments;
            ViewData["paymentMethod"] = enrollmentPaymentMethod;

            return View(model);
        }

        /// <summary>
        /// Retorna los cursos exonerados registrados por el estudiante
        /// </summary>
        /// <returns>Lista de cursos exonerados</returns>
        [HttpGet("cursos")]
        public async Task<IActionResult> GetStudentExoneratedCourses()
        {
            var userId = _userManager.GetUserId(User);
            var studentId = await _context.Students
                .Where(x => x.UserId == userId)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();

            var result = await _extraordinaryEvaluationStudentService.GetStudentCurrentEvaluationsClientSideDatatable(studentId, null);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de deudas de matrícula del estudiante
        /// </summary>
        /// <returns>Lista de deudas</returns>
        [HttpGet("pagos")]
        public async Task<IActionResult> GetStudentProcedures()
        {
            var term = await GetActiveTerm();
            var userId = _userManager.GetUserId(User);
            var studentId = await _context.Students
                .Where(x => x.UserId == userId)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();

            var payments = await _context.ExtraordinaryEvaluationStudents
                .Where(x => x.StudentId == studentId && x.ExtraordinaryEvaluation.TermId == term.Id && x.PaymentId.HasValue)
                .Select(x => new
                {
                    procedureId = x.PaymentId,
                    name = x.Payment.Description,
                    cost = x.Payment.Total
                }).ToListAsync();

            return Ok(payments);
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> CreateEvaluationStudent(Guid courseId)
        {
            var term = await GetActiveTerm();
            var userId = _userManager.GetUserId(User);
            var student = await _context.Students
                .Where(x => x.UserId == userId)
                .Select(x => new
                {
                    x.Id,
                    x.CareerId,
                    x.AdmissionTypeId
                })
                .FirstOrDefaultAsync();

            var currentEnrolledCourses = await _context.ExtraordinaryEvaluationStudents
                .Where(x => x.StudentId == student.Id && x.ExtraordinaryEvaluation.TermId == term.Id)
                .CountAsync();
            if (currentEnrolledCourses >= 3)
                return BadRequest("Solo puede matricularse en un máximo de 3 cursos.");

            var evaluation = await _context.ExtraordinaryEvaluations
                .FirstOrDefaultAsync(x => x.TermId == term.Id && x.CourseId == courseId
                && x.Type == ConstantHelpers.Intranet.ExtraordinaryEvaluation.EXONERATED);

            if (evaluation == null)
            {
                evaluation = new ExtraordinaryEvaluation
                {
                    Type = ConstantHelpers.Intranet.ExtraordinaryEvaluation.EXONERATED,
                    CourseId = courseId,
                    Resolution = null,
                    TermId = term.Id,
                    TeacherId = null
                };
                await _context.ExtraordinaryEvaluations.AddAsync(evaluation);
                await _context.SaveChangesAsync();
            }

            if (await _context.ExtraordinaryEvaluationStudents.Where(x => x.StudentId == student.Id && x.ExtraordinaryEvaluationId == evaluation.Id).AnyAsync())
                return BadRequest("Ya se encuentra matriculado en el curso seleccionado.");

            var entity = new ExtraordinaryEvaluationStudent
            {
                ExtraordinaryEvaluationId = evaluation.Id,
                Status = ConstantHelpers.Intranet.ExtraordinaryEvaluationStudent.PENDING,
                StudentId = student.Id
            };

            var exoneratedCourseConceptId = Guid.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.EXONERATED_COURSE_CONCEPT));

            var enrollmentConcepts = await _enrollmentConceptService.GetByTypeIncludeConcept(ConstantHelpers.EnrollmentConcept.Type.EXONERATED_COURSE_CONCEPT);
            var enrollmentConcept = enrollmentConcepts
                .OrderByDescending(x => x.CareerId)
                .ThenByDescending(x => x.AdmissionTypeId)
                .FirstOrDefault(x => (!x.CareerId.HasValue || x.CareerId == student.CareerId)
                && (!x.AdmissionTypeId.HasValue || x.AdmissionTypeId == student.AdmissionTypeId));
            if (enrollmentConcept != null) exoneratedCourseConceptId = enrollmentConcept.ConceptId;

            var exoneratedCourseConcept = await _context.Concepts.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == exoneratedCourseConceptId);

            var exoneratedCourseConceptCost = exoneratedCourseConcept.Amount;
            var exoneratedCourseConceptSubTotal = exoneratedCourseConceptCost;
            var exoneratedCourseConceptIgvAmount = 0.00M;
            if (exoneratedCourseConcept.IsTaxed)
            {
                exoneratedCourseConceptSubTotal = exoneratedCourseConceptCost / (1.00M + ConstantHelpers.Treasury.IGV);
                exoneratedCourseConceptIgvAmount = exoneratedCourseConceptCost - exoneratedCourseConceptSubTotal;
            }

            var payment = new Payment
            {
                Description = exoneratedCourseConcept.Description,
                SubTotal = exoneratedCourseConceptSubTotal,
                IgvAmount = exoneratedCourseConceptIgvAmount,
                Discount = 0.00M,
                Total = exoneratedCourseConceptCost,
                EntityId = null,
                Type = ConstantHelpers.PAYMENT.TYPES.EXONERATED_COURSE_ENROLLMENT,
                UserId = userId,
                ConceptId = exoneratedCourseConceptId,
                TermId = term.Id,
                CurrentAccountId = exoneratedCourseConcept.CurrentAccountId
            };

            entity.Payment = payment;

            await _context.Payments.AddAsync(payment);
            await _context.ExtraordinaryEvaluationStudents.AddAsync(entity);
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> DeleteEvaluationStudent(Guid evaluationId)
        {
            var term = await GetActiveTerm();
            var userId = _userManager.GetUserId(User);
            var studentId = await _context.Students
                .Where(x => x.UserId == userId)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();

            var evaluation = await _context.ExtraordinaryEvaluationStudents
                .FirstOrDefaultAsync(x => x.Id == evaluationId);

            if (evaluation.StudentId != studentId)
                return BadRequest("No puede eliminar un registro que no le pertenece.");

            if (evaluation.Status != ConstantHelpers.Intranet.ExtraordinaryEvaluationStudent.PENDING)
                return BadRequest("Solo puede eliminar una evaluación pendiente.");

            _context.ExtraordinaryEvaluationStudents.Remove(evaluation);

            if (evaluation.PaymentId.HasValue)
            {
                var payment = await _context.Payments.FirstOrDefaultAsync(x => x.Id == evaluation.PaymentId);
                if (payment.Status != ConstantHelpers.PAYMENT.STATUS.PAID)
                    _context.Payments.Remove(payment);
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("proforma")]
        public async Task<IActionResult> ProformaReport()
        {
            var term = await GetActiveTerm();
            var userId = _userManager.GetUserId(User);

            var student = await _studentService.GetStudentByUser(userId);

            var title = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PROFORMA_TITLE_TEXT);
            var footer = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PROFORMA_FOOTER_TEXT);
            var summerTryCounts = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.SUMMER_COURSE_COUNTS_TRY));

            var academicHistories = await _academicHistoryService.GetByStudentId(student.Id);

            var hashQry = academicHistories.AsQueryable();
            hashQry = hashQry
                    .Where(x => x.Type != ConstantHelpers.AcademicHistory.Types.EXTRAORDINARY_EVALUATION
                    && x.Type != ConstantHelpers.AcademicHistory.Types.REEVALUATION
                    && x.Type != ConstantHelpers.AcademicHistory.Types.DEFERRED);

            if (!summerTryCounts)
                hashQry = hashQry.Where(x => !x.Term.IsSummer);

            var academicHistoryTries = hashQry.Select(x => x.CourseId).ToList();

            var model = new ProformaViewModel
            {
                StudentName = student.User.FullName,
                StudentCode = student.User.UserName,
                SchoolName = student.Career.Name,
                Semester = term.Name,
                TitleText = title,
                FooterText = footer,
                PrintingDate = DateTime.Now.ToString("dd/MM/yyyy"),
                Procedures = new List<ProformaProcedureViewModel>(),
            };

            model.Courses = await _context.ExtraordinaryEvaluationStudents
                .Where(x => x.StudentId == student.Id && x.ExtraordinaryEvaluation.TermId == term.Id)
                .Select(x => new ProformaCourseViewModel
                {
                    Cicle = x.ExtraordinaryEvaluation.Course.AcademicYearCourses.Where(y => y.CurriculumId == student.CurriculumId).Select(y => y.AcademicYear).FirstOrDefault(),
                    Credits = x.ExtraordinaryEvaluation.Course.Credits,
                    CourseCode = x.ExtraordinaryEvaluation.Course.Code,
                    CourseName = x.ExtraordinaryEvaluation.Course.Name,
                    Section = "EXONERADO",
                })
                .ToListAsync();

            model.Courses.ForEach(x =>
            {
                x.Times = academicHistoryTries.Where(y => y == x.CourseId).Count() + 1;
            });

            model.Courses = model.Courses.OrderBy(x => x.Cicle).ThenBy(x => x.CourseCode).ToList();

            var payments = await _context.Payments
                .Where(x => x.TermId == term.Id && x.UserId == userId && x.Type == CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.EXONERATED_COURSE_ENROLLMENT)
                 .Select(x => new
                 {
                     procedureId = x.ConceptId,
                     name = x.Description,
                     cost = x.Total
                 }).ToListAsync();

            var result = payments
                .Select(x => new ProformaProcedureViewModel
                {
                    Name = x.name,
                    Cost = x.cost
                }).ToList();

            model.Procedures.AddRange(result);

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                DPI = 290,
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 }
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Student/Views/ExoneratedCourseEnrollment/Proforma.cshtml", model);
            var cssPtah = Path.Combine(_hostingEnvironment.WebRootPath, @"css/pages/pdf/enrollmentreport.css");

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = cssPtah },
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "Proforma Matricula.pdf");
        }

        /// <summary>
        /// Genera la ficha de matrícula del estudiante en formato PDF
        /// </summary>
        /// <returns>Documento PDF</returns>
        [HttpGet("ficha")]
        public async Task<IActionResult> EnrollmentReport()
        {
            var userId = _userManager.GetUserId(User);

            var enrollmentPaymentMethod = byte.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));
            var paymentsPaid = await _paymentService.WereProceduresPaid(userId);
            if (!paymentsPaid)
            {
                ErrorToastMessage("Debe realizar el pago correspondiente primero");
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            var student = await _studentService.GetStudentByUser(userId);

            var urlAbsolute = Url.GenerateLink(nameof(Admin.Controllers.EnrollmentController.DetailStudentCourses), "Enrollment", Request.Scheme, new { studentId = student.Id, area = "Admin" });

            var template = await _studentSectionService.GetEnrollmentReportTemplate(student.Id, qrUrl: urlAbsolute, includeExtraordinaryEvaluations: true, isExtraordinaryReport: true);
            template.Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var orientation = DinkToPdf.Orientation.Portrait;
            if (ConstantHelpers.GENERAL.Institution.Value == ConstantHelpers.Institution.UNJBG)
                orientation = DinkToPdf.Orientation.Portrait;

            var margin = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 15, Right = 15 };
            if (ConstantHelpers.GENERAL.Institution.Value == ConstantHelpers.Institution.UNJBG)
                margin = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = orientation,
                PaperSize = DinkToPdf.PaperKind.Letter,
                Margins = margin,
                DPI = 290
            };

            DinkToPdf.ObjectSettings objectSettings;

            if (ConstantHelpers.GENERAL.Institution.Value == ConstantHelpers.Institution.UNJBG)
            {
                template.PrintingDate = DateTime.UtcNow.ToDefaultTimeZone().ToString("dddd, dd MMMM yyyy", new CultureInfo("es-PE"));
                var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Pdf/EnrollmentReportUNJBG.cshtml", template);

                objectSettings = new DinkToPdf.ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    WebSettings = { DefaultEncoding = "utf-8" }
                };
            }
            else
            {
                var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Pdf/EnrollmentReport.cshtml", template);
                var cssPtah = Path.Combine(_hostingEnvironment.WebRootPath, @"css/pages/pdf/enrollmentreport.css");

                objectSettings = new DinkToPdf.ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = cssPtah }
                };
            }

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "Ficha Matricula.pdf");
        }
    }
}
