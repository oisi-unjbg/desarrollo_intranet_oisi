using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.INTRANET.Controllers;
using AKDEMIC.INTRANET.Helpers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using System.IO;
using AKDEMIC.INTRANET.ViewModels.AcademicSummaryViewModels;
using System.Collections.Generic;
using Microsoft.AspNetCore.Hosting;
using AKDEMIC.CORE.Services;
using System;
using AKDEMIC.CORE.Extensions;
using DinkToPdf.Contracts;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.INTRANET.Areas.Admin.Models.EnrollmentReservationViewModels;
using AKDEMIC.INTRANET.Areas.Student.Models.CurriculumProgressViewModels;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using DocumentFormat.OpenXml.Office2010.Excel;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;

namespace AKDEMIC.INTRANET.Areas.Student.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.STUDENTS)]
    [Area("Student")]
    [Route("alumno/progreso")]
    public class CurriculumProgressController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly IConverter _converter;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IViewRenderService _viewRenderService;
        private readonly IAcademicSummariesService _academicSummariesService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly IAcademicHistoryService _academicHistoryService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly ITermService _termService;
        private readonly ICampusService _campusService;
        private readonly AkdemicContext _context;
        private readonly IConfigurationService _configurationService;
        private readonly IExtracurricularActivityStudentService _extracurricularActivityStudentService;
        private readonly IEnrollmentReservationService _enrollmentReservationService;

        public CurriculumProgressController(IUserService userService,
            IStudentService studentService,
            IConverter converter,
            IWebHostEnvironment hostingEnvironment,
            IViewRenderService viewRenderService,
            IAcademicSummariesService academicSummariesService,
            IAcademicHistoryService academicHistoryService,
            IStudentSectionService studentSectionService,
            ITermService termService,
            ICampusService campusService,
            AkdemicContext context,
            IConfigurationService configurationService,
            IExtracurricularActivityStudentService extracurricularActivityStudentService,
            IAcademicYearCourseService academicYearCourseService,
            IEnrollmentReservationService enrollmentReservationService) : base(userService)
        {
            _studentService = studentService;
            _converter = converter;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _academicSummariesService = academicSummariesService;
            _academicYearCourseService = academicYearCourseService;
            _academicHistoryService = academicHistoryService;
            _studentSectionService = studentSectionService;
            _termService = termService;
            _campusService = campusService;
            _context = context;
            _configurationService = configurationService;
            _extracurricularActivityStudentService = extracurricularActivityStudentService;
            _enrollmentReservationService = enrollmentReservationService;
        }

        /// <summary>
        /// Vista donde se muestra el progreso del alumno logueado
        /// </summary>
        /// <returns>Vista principal del controlador</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene los cursos de la malla curricular del alumno logueado
        /// </summary>
        /// <param name="aid">Año académico</param>
        /// <returns>Listado de cursos</returns>
        [Route("nivel/{aid}/get")]
        public async Task<IActionResult> GetAcademicYearDetail(byte? aid)
        {
            if (!aid.HasValue)
                return BadRequest($"No se pudo encontrar el año académico.");

            var userId = _userService.GetUserIdByClaim(User);
            var student = await _studentService.GetStudentByUser(userId);

            var result = (await _academicYearCourseService.GetAcademicYearDetailByStudentIdAndAcademicYearId(student.Id, aid.Value));

            return Ok(result);
        }

        /// <summary>
        /// Obtiene los cursos electivos del alumno logueado
        /// </summary>
        /// <returns>Listado de cursos electivos</returns>
        [Route("electivos/get")]
        public async Task<IActionResult> GetAcademicSituationElective()
        {
            var userId = _userService.GetUserIdByClaim(User);
            var student = await _studentService.GetStudentByUser(userId);

            var result = await _academicYearCourseService.GetAcademicSituationElectiveByStudentId(student.Id);
            return Ok(result);
        }

        [HttpGet("record-academico")]
        public async Task<IActionResult> AcademicRecord()
        {
            var userId = _userService.GetUserIdByClaim(User);
            var student = await _studentService.GetStudentByUser(userId);

            var model = new RecordReportViewModel();
            model.ImagePath = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            string viewToString = "";
            string cssPath = "";

            var terms = (await _termService.GetTermsByStudentSectionsAndAcademicHistories(student.Id)).OrderBy(x => x.Name).ToList();
            terms = terms.Where(x => x.Status == ConstantHelpers.TERM_STATES.FINISHED).ToList();
            var currentTerm = await _termService.GetActiveTerm();

            var evaluationReportDateConfi = Convert.ToByte(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.IntranetManagement.EVALUATION_REPORT_FORMAT_DATE));

            var studentTerms = new List<StudentTermReportViewModel>();

            foreach (var t in terms)
            {
                var ac = await _academicSummariesService.GetByStudentAndTerm(student.Id, t.Id); // Si es activo será NULL

                var studentTerm = new StudentTermReportViewModel
                {
                    CareerName = ac?.Career.Name ?? student.Career.Name,
                    TermName = ac?.Term.Name ?? t.Name,
                    StudentSections = (await Task.WhenAll(t.Status == ConstantHelpers.TERM_STATES.ACTIVE
                                       ? (await _studentSectionService.GetAll(student.Id, t.Id))
                                       .Select(async x => new StudentSectionsViewModel
                                       {
                                           CourseCode = x.Section.CourseTerm.Course.Code,
                                           CourseName = x.Section.CourseTerm.Course.Name,
                                           Credits = x.Section.CourseTerm.Course.Credits,
                                           Try = x.Try,
                                           NotDisapproved = x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.DISAPPROVED,
                                           FinalGrade = x.Status == CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.IN_PROCESS ? "-" : (x.Status == CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN ? "Retirado" : x.FinalGrade.ToString()),
                                           AcademicYear = await _academicYearCourseService.GetLevelByCourseAndCurriculum(x.Section.CourseTerm.CourseId, student.CurriculumId)
                                               ?? await _academicYearCourseService.GetLevelByCourseAndCurriculum(x.Section.CourseTerm.CourseId) ?? 0
                                       }).ToList()
                                       : (await _academicHistoryService.GetAcademicHistoriesByStudent(student.Id, t.Id, null, true))
                                       .Select(async x => new StudentSectionsViewModel
                                       {
                                           CourseCode = x.Course.Code,
                                           CourseName = x.Course.Name,
                                           Credits = x.Course.Credits,
                                           Try = x.Try,
                                           NotDisapproved = x.Approved,
                                           Type = x.Type,
                                           Date = evaluationReportDateConfi == ConstantHelpers.Intranet.EvaluationReportConfigurationFormatDate.CreatedAt ? x.EvaluationReport?.CreatedAt.ToLocalDateFormat() : evaluationReportDateConfi == ConstantHelpers.Intranet.EvaluationReportConfigurationFormatDate.ReceptionDate ? x.EvaluationReport?.ReceptionDate.ToLocalDateFormat() : evaluationReportDateConfi == ConstantHelpers.Intranet.EvaluationReportConfigurationFormatDate.LastGradePublished ? x.EvaluationReport?.LastGradePublishedDate.ToLocalDateFormat() : string.Empty,
                                           //Date = x.EvaluationReport?.ReceptionDate?.ToLocalDateFormat(),
                                           FinalGrade = x.Withdraw ? "Retirado" : x.Grade.ToString(),
                                           AcademicYear = await _academicYearCourseService.GetLevelByCourseAndCurriculum(x.CourseId, student.CurriculumId)
                                               ?? await _academicYearCourseService.GetLevelByCourseAndCurriculum(x.CourseId) ?? 0
                                       }).ToList())).ToList(),
                    AcademicSummary = new SummaryViewModel()
                    {
                        TotalCredits = (ac?.TotalCredits
                           ?? await _studentSectionService.GetTotalCreditsByStudentAndTerm(student.Id, t.Id)).ToString("0.0"),
                        ApprovedCredits = ac?.ApprovedCredits ?? 0,
                        WeightedFinalGrade = !ac?.TermHasFinished ?? true ? "-" : Math.Round(ac.WeightedAverageGrade, 2).ToString(),
                        CumulativeWeightedFinalGrade = !ac?.TermHasFinished ?? true ? "-" : Math.Round(ac.WeightedAverageCumulative, 2).ToString(),
                        Order = !ac?.TermHasFinished ?? true ? "-" : ac.MeritOrder.ToString(),
                        MeritOrder = !ac?.TermHasFinished ?? true ? "-" : ac.MeritOrder >= 0 ? CORE.Helpers.ConstantHelpers.ACADEMIC_ORDER.VALUES[ac.MeritType] : "",
                        Observations = !ac?.TermHasFinished ?? true ? "---" : string.IsNullOrEmpty(ac.Observations) ? "---" : ac.Observations,
                        StudentAcademicYear = ac?.StudentAcademicYear ?? student.CurrentAcademicYear
                    }
                };

                studentTerms.Add(studentTerm);
            }

            var specialEvaluationsActiveTerms = await _context.AcademicHistories.Where(x => x.StudentId == student.Id && x.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE
                    && (x.Type == ConstantHelpers.AcademicHistory.Types.EXTRAORDINARY_EVALUATION || x.Type == ConstantHelpers.AcademicHistory.Types.SPECIAL || x.Type == ConstantHelpers.AcademicHistory.Types.REEVALUATION || x.Type == ConstantHelpers.AcademicHistory.Types.CONVALIDATION)
                )
                .Select(x => new StudentSectionsViewModel
                {
                    CourseCode = x.Course.Code,
                    CourseName = x.Course.Name,
                    Credits = x.Course.Credits,
                    Try = x.Try,
                    NotDisapproved = x.Approved,
                    Type = x.Type,
                    Date = evaluationReportDateConfi == ConstantHelpers.Intranet.EvaluationReportConfigurationFormatDate.CreatedAt ? x.EvaluationReport.CreatedAt.ToLocalDateFormat() : evaluationReportDateConfi == ConstantHelpers.Intranet.EvaluationReportConfigurationFormatDate.ReceptionDate ? x.EvaluationReport.ReceptionDate.ToLocalDateFormat() : evaluationReportDateConfi == ConstantHelpers.Intranet.EvaluationReportConfigurationFormatDate.LastGradePublished ? x.EvaluationReport.LastGradePublishedDate.ToLocalDateFormat() : string.Empty,
                    //Date = x.EvaluationReport?.ReceptionDate?.ToLocalDateFormat(),
                    FinalGrade = x.Withdraw ? "Retirado" : x.Grade.ToString(),
                    AcademicYear = _context.AcademicYearCourses.Where(y => y.CourseId == x.CourseId && y.CurriculumId == x.Student.CurriculumId).Select(y => y.AcademicYear).FirstOrDefault()
                })
                    .ToListAsync();

            if (specialEvaluationsActiveTerms.Any())
            {
                var studentTerm = new StudentTermReportViewModel
                {
                    CareerName = student.Career.Name,
                    TermName = currentTerm.Name,
                    StudentSections = specialEvaluationsActiveTerms,
                    AcademicSummary = new SummaryViewModel()
                };

                studentTerms.Add(studentTerm);
            }

            model.StudentCurriculum = student.Curriculum.Code;
            model.FacultyName = student.Career.Faculty.Name;
            model.CareerName = student.Career.Name;
            model.StudentCode = student.User.UserName;
            model.StudentFullName = student.User.FullName;
            model.StudentDni = student.User.Dni;
            model.CurrentTerm = currentTerm?.Name;
            model.Terms = studentTerms.ToList();

            viewToString = await _viewRenderService.RenderToStringAsync("/Views/Shared/Components/AcademicSummaryReport/StudentDefault.cshtml", model);
            cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css/pages/pdf/evaluationreport.css");
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = cssPath },
                FooterSettings = {
                    FontName = "Arial",
                    FontSize = 9,
                    Line = false,
                    Right = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                    Center = "Página [page] de [toPage]"
                }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = new DinkToPdf.GlobalSettings
                {
                    ColorMode = DinkToPdf.ColorMode.Color,
                    Orientation = DinkToPdf.Orientation.Portrait,
                    PaperSize = DinkToPdf.PaperKind.A4,
                    Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 }
                },
                Objects = { objectSettings }
            };

            var fileByte = _converter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", "Reporte de Notas.pdf");
        }

        [HttpGet("reservas-matricula/get")]
        public async Task<IActionResult> GetEnrollmentReservations()
        {
            var userId = _userService.GetUserIdByClaim(User);
            var student = await _studentService.GetStudentByUser(userId);
            var data = await _enrollmentReservationService.GetEnrollmentReservationsByStudent(student.Id);

            var result = data
                .Select(x => new
                {
                    startDate = x.CreatedAt.ToLocalDateFormat(),
                    endDate = x.ExpirationDate.ToLocalDateFormat(),
                    term = x.Term.Name,
                    file = x.FileURL
                })
                .ToList();

            return Ok(result);
        }

        [HttpGet("record-academico-periodo-pdf")]
        public async Task<IActionResult> AcademicRecordByTermPDF()
        {
            var userId = _userService.GetUserIdByClaim(User);
            var student = await _studentService.GetStudentByUser(userId);
            var result = await _academicYearCourseService.GetAcademicHistoryV2Courses(student.Id);

            //var terms = result
            //    .GroupBy(x => x.Term)
            //    .Select(x => new AcademicRecordStudentTermViewModel
            //    {
            //        Term = x.Key,
            //        AcademicHistories = x.Select(y => new AcademicRecordV2HistoryPdfViewModel
            //        {
            //            CourseCode = y.Code,
            //            CourseName = y.Course,
            //            Term = x.Key,
            //            Grade = y.Grade,
            //            Date = y.EvaluationReportDate,
            //            Credits = y.Credits,
            //            AcademicHistoryType = y.Type,
            //            Observation = y.Observations,
            //            Try = y.Try
            //        }).ToList()
            //    })
            //    .ToList();

            var terms = result.GroupBy(x => x.Term).ToList();

            var model = new AcademicRecordPdfViewModel
            {
                ImagePathLogo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png"),
                Career = student.Career.Name,
                UserName = student.User.UserName,
                FullName = student.User.FullName,
                Curriculum = student.Curriculum.Code,
                Faculty = student.Career.Faculty.Name,
                Terms = new List<AcademicRecordStudentTermViewModel>(),
                ExtracurricularAreas = new List<AcademicRecordV2ExtracurricularAreaViewModel>()
            };

            if (student.CampusId.HasValue)
            {
                var studentCampus = await _campusService.Get(student.CampusId.Value);
                model.Campus = studentCampus.Name;
            }

            var acumulativeGradexCredit = 0m;
            var acumulativeCredits = 0M;
            var sumApprovedCredits = 0M;

            foreach (var item in terms)
            {
                var credits = item.Sum(x => x.Credits);
                var gradeXCredit = item.Sum(x => x.Credits * x.Grade);

                var approvedCredits = item.Where(x => x.Approved).Sum(x => x.Credits);

                acumulativeCredits += credits;
                acumulativeGradexCredit += gradeXCredit;
                sumApprovedCredits += approvedCredits;

                var entity = new AcademicRecordStudentTermViewModel
                {
                    Term = item.Key,
                    AccumulatedAverageFormula = $"{acumulativeGradexCredit}/{acumulativeCredits}",
                    AccumulatedAverage = Math.Round(acumulativeGradexCredit / acumulativeCredits, 3, MidpointRounding.AwayFromZero),

                    SemesterAverage = Math.Round(gradeXCredit / credits, 3, MidpointRounding.AwayFromZero),
                    SemesterAverageFormula = $"{gradeXCredit}/{credits}",

                    AcademicHistories = item.Select(ayc => new AcademicRecordV2HistoryPdfViewModel
                    {
                        CourseCode = ayc.Code,
                        CourseName = ayc.Course,
                        Credits = ayc.Credits,
                        Term = ayc.Term,
                        Grade = ayc.Grade,
                        Observation = ayc.Type != ConstantHelpers.AcademicHistory.Types.REGULAR && !string.IsNullOrEmpty(ayc.AcademicObservations) ? ayc.AcademicObservations : ConstantHelpers.AcademicHistory.Types.VALUES[ayc.Type],
                        Date = ayc.EvaluationReportDate.ToLocalDateFormat(),
                        Try = ayc.Try,
                        AcademicHistoryType = ayc.Type
                    })
                    .ToList()
                };

                model.Terms.Add(entity);
            }

            var extracurricularActivitiesStudent = await _extracurricularActivityStudentService.GetAllByStudent(student.Id);
            var areas = extracurricularActivitiesStudent.GroupBy(x => x.ExtracurricularActivity.ExtracurricularAreaId).ToList();
            foreach (var item in areas)
            {
                model.ExtracurricularAreas.Add(new AcademicRecordV2ExtracurricularAreaViewModel
                {
                    Name = item.Select(x => x.ExtracurricularActivity.ExtracurricularArea.Name).FirstOrDefault(),
                    Activities = item.Select(x => new AcademicRecordv2ExtracurricularActivityViewModel
                    {
                        Code = x.ExtracurricularActivity.Code,
                        Name = x.ExtracurricularActivity.Name,
                        Credits = x.ExtracurricularActivity.Credits,
                        Term = x.Term.Name,
                        Try = 1,
                        Grade = x.Grade,
                        Date = x.EvaluationReportDate.ToLocalDateFormat(),
                        Type = "Reconocimiento"
                    }).ToList()
                });

                sumApprovedCredits += item.Where(x => x.Grade.HasValue && x.Grade >= x.Term.MinGrade).Sum(x => x.ExtracurricularActivity.Credits);
            }

            model.TotalApprovedCredits = sumApprovedCredits;

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Student/Views/CurriculumProgress/Pdf/AcademicRecordPdf.cshtml", model);
            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
            };
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8",
                },
                PagesCount = true,
                FooterSettings = {
                    FontName = "Arial",
                    FontSize = 8,
                    Right = "Pág. [page]",
                    Left =$"Fecha de Impresión: {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                    Line = true
                },
                //FooterSettings = { FontName = "Arial", FontSize = 9, Line = true, Center = "Report Footer" }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _converter.Convert(pdf);

            //HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf");
        }
    }
}
