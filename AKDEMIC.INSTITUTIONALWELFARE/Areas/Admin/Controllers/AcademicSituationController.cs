using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.INSTITUTIONALWELFARE.Helpers;
using AKDEMIC.INSTITUTIONALWELFARE.ViewModels.AcademicSummaryViewModels;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.GENERAL_ACADEMIC_DIRECTORATE + "," + ConstantHelpers.ROLES.INTRANET_ADMIN + "," + ConstantHelpers.ROLES.DEGREES_AND_TITLES + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_RECORD + "," + ConstantHelpers.ROLES.ACADEMIC_RECORD_STAFF)]
    [Area("Admin")]
    [Route("admin/situacion-academica")]
    public class AcademicSituationController : BaseController
    {
        private readonly AppCustomSettings _appConfig;
        private readonly ITextSharpService _pdfSharpService;
        private readonly IStudentService _studentService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly IAcademicHistoryService _academicHistoryService;
        private readonly ICurriculumService _curriculumService;
        private readonly IAcademicSummariesService _academicSummariesService;

        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private readonly AkdemicContext _context;
        private IWebHostEnvironment _hostingEnvironment;

        public AcademicSituationController(
            IOptions<AppCustomSettings> optionsAccessor,
            IUserService userService,
            ITermService termService,
            ITextSharpService pdfSharpService,
            IStudentService studentService,
            IStudentSectionService studentSectionService,
            IAcademicYearCourseService academicYearCourseService,
            IAcademicSummariesService academicSummariesService,
            IAcademicHistoryService academicHistoryService,
            ICurriculumService curriculumService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            AkdemicContext context,
            IWebHostEnvironment environment,
            IDataTablesService dataTablesService) : base(termService, userService, dataTablesService)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _context = context;
            _hostingEnvironment = environment;
            _pdfSharpService = pdfSharpService;
            _studentService = studentService;
            _academicHistoryService = academicHistoryService;
            _curriculumService = curriculumService;
            _studentSectionService = studentSectionService;
            _academicYearCourseService = academicYearCourseService;
            _academicSummariesService = academicSummariesService;

            if (optionsAccessor == null) throw new ArgumentNullException(nameof(optionsAccessor));
            _appConfig = optionsAccessor.Value;
        }

        /// <summary>
        /// Obtiene la vista inicial para la situacion academica
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la vista del historial de la situacion academica del estudiannte
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{id}/historial")]
        public IActionResult AcademicSummary(Guid id)
        {
            return View(id);
        }

        /// <summary>
        /// Obtiene la vista de la situacion academic del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{id}/situacion")]
        public IActionResult CurriculumProgress(Guid id)
        {
            return View(id);
        }

        /// <summary>
        /// Obtiene la lista de estudiantes con su situacion academica segunn los firos
        /// </summary>
        /// <param name="tid">Identificador del periodo académico</param>
        /// <param name="fid">Identificador de la facultad</param>
        /// <param name="cid">Idetnificador de la Escuela profesional</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <param name="academicOrder">Orden Academico</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetStudents(Guid tid, Guid fid, Guid cid, string searchValue, int? academicOrder = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetStudentDatatableAcademicSituation(sentParameters, tid, fid, cid, searchValue, academicOrder, User);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene un reporte de notas en formato PDF
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un archivo PDF</returns>
        [Route("{id}/historial/reporte")]
        public async Task<IActionResult> RecordReport(Guid id)
        {
            var bytess = await this.GetFunction<AcademicSituationController, byte[]>(_appConfig.AcademicSituationRecordReport, id);
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(bytess, "application/pdf", "Reporte de Notas.pdf");
        }

        /// <summary>
        /// Obtiene un reporte de la Situacion academica del alumno en formato excel
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="careerId">Identificador de la Esceual Profesional</param>
        /// <param name="academicOrder">Ordern Académico</param>
        /// <returns>Retorna un reporte en archivo Excel</returns>
        [Route("reporte-excel")]
        public async Task<IActionResult> DownloadExcelReport(Guid? termId, Guid? facultyId, Guid? careerId, int? academicOrder = null)
        {
            var data = await _studentService.GetStudentAcademicSituationExcelTemplate(termId, facultyId, careerId, academicOrder, User);
            var dt = new DataTable
            {
                TableName = "Reporte de Situación Academica"
            };

            dt.Columns.Add("Alumno");
            dt.Columns.Add("Dni");
            dt.Columns.Add("Carrera");
            dt.Columns.Add("Facultad");
            dt.Columns.Add("Orden de Mérito");
            dt.Columns.Add("Promedio Ponderado");
            dt.Columns.Add("Clasificación");
            dt.Columns.Add("Creditos Aprobados");

            foreach (var student in data)
                dt.Rows.Add(student.Name, student.Dni,
                    student.Career,
                    student.Faculty,
                    student.LastOrder,
                    student.AprrovedCredits,
                    student.LastOrder,
                    student.LastMeritOrder);

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
            var fileName = $"Reporte de Situación Academica.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Alumnos", img);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }

        }

        #region PRIVATES
        /// <summary>
        /// Formato 1 de situación académica
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Arreglo de bytes</returns>
        private async Task<byte[]> StandardFormat(Guid id)
        {
            var student = await _studentService.GetStudentWithCareerAndUser(id);
            if (id == Guid.Empty)
            {
                var userId = GetUserId();
                student = await _studentService.GetStudentByUser(userId);
            }

            var model = new RecordReportViewModel();
            model.ImagePath = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            string viewToString = "";
            string cssPath = "";

            var terms = (await _termService.GetTermsByStudentSections(student.Id)).OrderBy(x => x.Name).ToList();
            var currentTerm = await GetActiveTerm();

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
                                           CourseName = x.Section.CourseTerm.Course.FullName,
                                           Credits = x.Section.CourseTerm.Course.Credits,
                                           Try = x.Try,
                                           NotDisapproved = x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.DISAPPROVED,
                                           FinalGrade = x.Status == CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.IN_PROCESS ? "-" : (x.Status == CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN ? "Retirado" : x.FinalGrade.ToString()),
                                           AcademicYear = await _academicYearCourseService.GetLevelByCourseAndCurriculum(x.Section.CourseTerm.CourseId, student.CurriculumId)
                                               ?? await _academicYearCourseService.GetLevelByCourseAndCurriculum(x.Section.CourseTerm.CourseId) ?? 0
                                       }).ToList()
                                       : (await _academicHistoryService.GetAcademicHistoriesByStudent(student.Id, t.Id, false))
                                       .Select(async x => new StudentSectionsViewModel
                                       {
                                           CourseName = x.Course.FullName,
                                           Credits = x.Course.Credits,
                                           Try = x.Try,
                                           NotDisapproved = x.Approved,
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


            model.FacultyName = student.Career.Faculty.Name;
            model.CareerName = student.Career.Name;
            model.StudentCode = student.User.UserName;
            model.StudentFullName = student.User.FullName;
            model.StudentDni = student.User.Dni;
            model.CurrentTerm = currentTerm?.Name;
            model.Terms = studentTerms.ToList();

            viewToString = await _viewRenderService.RenderToStringAsync("/Views/Shared/Components/AcademicSummaryReport/Default.cshtml", model);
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
                    Left = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                    Center = "",
                    Right = "Pág: [page]/[toPage]"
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

            var fileByte = _dinkConverter.Convert(pdf);

            if (!User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_RECORD_STAFF) && !User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_RECORD))
            {
                _pdfSharpService.AddWatermarkToAllPages(ref fileByte, "Solo Lectura", 130);
            }
            //return View("~/Views/Shared/Components/AcademicSummaryReport/ReportUNJBG.cshtml",model);
            return fileByte;
        }

        /// <summary>
        /// Formato 2 de situación académica
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Arreglo de bytes</returns>
        private async Task<byte[]> ReportFormat1(Guid id)
        {
            var student = await _studentService.GetStudentWithCareerAndUser(id);
            if (id == Guid.Empty)
            {
                var userId = GetUserId();
                student = await _studentService.GetStudentByUser(userId);
            }

            var model = new RecordReportViewModel();
            model.ImagePath = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            string viewToString = "";
            string cssPath = "";
            string footer = "";

            var academicYearCourses = await _academicYearCourseService.GetWithHistoriesByCurriculumAndStudent(student.CurriculumId, student.Id);
            var academicYears = academicYearCourses
                .GroupBy(x => x.AcademicYear)
                .ToList();
            var curriculum = await _curriculumService.Get(student.CurriculumId);

            model.FacultyName = student.Career.Faculty.Name;
            model.CareerName = student.Career.Name;
            model.StudentCode = student.User.UserName;
            model.StudentFullName = student.User.FullName;
            model.StudentDni = student.User.Dni;
            model.Regime = ConstantHelpers.CURRENT_COMPUTERS_TYPES.VALUES.ContainsKey(curriculum.RegimeType)
                ? ConstantHelpers.CURRICULUM.REGIME_TYPE.VALUES[curriculum.RegimeType] : "-";
            model.CurriculumCode = curriculum != null ? curriculum.Code : "-";
            model.Modality = "PRESENCIAL";
            model.AcademicYears = academicYears.Select(x => new StudentAcademicYearViewModel
            {
                AcademicYearName = ConstantHelpers.ACADEMIC_YEAR.TEXT[x.Key].ToUpper(),
                Courses = x.Select(c => new StudentCourseViewModel
                {
                    CourseName = c.Course.Name,
                    CourseCode = c.Course.Code,
                    Credits = c.Course.Credits,
                    ActType = "FINAL",
                    AcademicHistories = c.Course.AcademicHistories?
                    .OrderBy(y => y.Term.Name)
                    .Select(ah => new AcademicHistoryViewModel
                    {
                        FinalGrade = ah.Grade,
                        TermName = ah.Term.Name,
                        IsValidated = ah.Validated,
                        Approbed = ah.Approved,
                        Withdraw = ah.Withdraw,
                        FinalGradeDateTime = c.Course.EvaluationReports.Select(er => er.CreatedAt).FirstOrDefault()
                    }).ToList()
                }).ToList()
            }).ToList();

            viewToString = await _viewRenderService.RenderToStringAsync("/Views/Shared/Components/AcademicSummaryReport/ReportUNJBG.cshtml", model);
            cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css/pages/pdf/unjbg/academicsummaryreportpdf.css");


            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = cssPath },
                FooterSettings = new DinkToPdf.FooterSettings
                {
                    FontName = "Arial",
                    FontSize = 8,
                    Line = true,
                    Left = $"Fecha de Impresion : {DateTime.UtcNow.ToLocalDateFormat()} a las {DateTime.UtcNow.ToLocalTimeFormat()}",
                    Right = "Pág [page]",
                    Spacing = -5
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

            var fileByte = _dinkConverter.Convert(pdf);
            if (!User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_RECORD_STAFF) && !User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_RECORD))
            {
                _pdfSharpService.AddWatermarkToAllPages(ref fileByte, "Solo Lectura", 130);
            }

            //return View("~/Views/Shared/Components/AcademicSummaryReport/ReportUNJBG.cshtml",model);
            return fileByte;
        }
        #endregion
    }
}
