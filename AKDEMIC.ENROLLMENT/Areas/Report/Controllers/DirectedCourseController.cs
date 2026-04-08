using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.DirectedCourseViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Model;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ENROLLMENT.Areas.Report.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.ADMINISTRATIVE_ASSISTANT + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_RECORD + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.DEAN + "," + ConstantHelpers.ROLES.VICERRECTOR)]
    [Area("Report")]
    [Route("reporte/cursos-dirigidos")]
    public class DirectedCourseController : BaseController
    {
        private readonly IFacultyService _facultyService;
        private readonly IDirectedCourseService _directedCourseService;
        private readonly IDirectedCourseStudentService _directedCourseStudentService;
        private readonly IAcademicHistoryService _academicHistoryService;
        private readonly ITermService _termService;
        private readonly ICareerService _careerService;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IConfigurationService _configurationService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public DirectedCourseController(IDataTablesService dataTablesService,
            IFacultyService facultyService,
            IDirectedCourseService directedCourseService,
            IDirectedCourseStudentService directedCourseStudentService,
            ITermService termService,
            IAcademicHistoryService academicHistoryService,
            ICareerService careerService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            IConfigurationService configurationService,
            IOptions<CloudStorageCredentials> storageCredentials) : base(dataTablesService)
        {
            _facultyService = facultyService;
            _directedCourseService = directedCourseService;
            _directedCourseStudentService = directedCourseStudentService;
            _termService = termService;
            _careerService = careerService;
            _academicHistoryService = academicHistoryService;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _configurationService = configurationService;
            _storageCredentials = storageCredentials;
        }
        /// <summary>
        /// Vista inicial del reporte de matriculados en cursos dirigidos
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de estudiantes matriculados en cursos dirigidos según los filtros del usuario
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="courseId">Id del curso dirigido</param>
        /// <param name="search">Término a filtrar en los estudiantes</param>
        /// <returns></returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetStudents(Guid? termId, Guid? careerId, Guid? facultyId, Guid? courseId, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _directedCourseService.GetDataDatatable(sentParameters, termId, careerId, facultyId, courseId, search, User);
            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte de estudiantes matriculados en cursos dirigidos en formato Excel
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="courseId">Id del curso dirigido</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("reporte-excel")]
        public async Task<IActionResult> DownloadExcelReport(Guid? termId, Guid? careerId, Guid? facultyId, Guid? courseId)
        {
            var students = await _directedCourseService.GetDirectedCoursesDataReport(termId, careerId, facultyId, courseId, string.Empty, User);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Periodo");
            dt.Columns.Add("Código");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Curso");
            dt.Columns.Add("Nombre completo");
            dt.Columns.Add("Docente");

            foreach (var item in students)
                dt.Rows.Add(item.Term, item.Code, item.Career, item.Course, item.Name, item.Teacher);

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            var fileName = $"Reporte de Estudiantes Matriculados Cursos Dirigidos.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Estudiantes Matriculados Cursos Dirigidos", null);
                //ws.AddHeaderToWorkSheet("Listado de Estudiantes Matriculados Cursos Dirigidos", img);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Genera el reporte de estudiantes matriculados en cursos dirigidos en formato PDF
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="courseId">Id del curso dirigido</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte-pdf")]
        public async Task<IActionResult> DownloadPdfReport(Guid? termId, Guid? careerId, Guid? facultyId, Guid? courseId)
        {
            var term = new Term();
            var faculty = new Faculty();
            var career = new Career();
            if (termId.HasValue && termId != null) term = await _termService.Get(termId.Value);

            if (facultyId.HasValue && facultyId != null)
                faculty = await _facultyService.Get(facultyId.Value);
            if (careerId.HasValue && careerId != null)
                career = await _careerService.Get(careerId.Value);

            var students = await _directedCourseService.GetDirectedCoursesDataReport(termId, careerId, facultyId, courseId, string.Empty, User);

            var model = new ReportPdfViewModel
            {
                Faculty = faculty is null ? "Todas" : faculty.Name,
                Career = career is null ? "Todas" : career.Name,
                Term = term.Name ?? "Todos",
                Students = new List<ReportPdFDetailViewModel>()
            };

            var logoConfiguration = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_LOGO_PATH);
            if (!string.IsNullOrEmpty(logoConfiguration))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION, logoConfiguration);

                    var extension = Path.GetExtension(logoConfiguration);
                    extension = extension.Replace(".", "");
                    model.Logo = $"data:image/{extension};base64,{Convert.ToBase64String(mem.ToArray())}";
                }
            }
            else
                model.Logo = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            model.SubheaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUBHEADER_TEXT);
            model.HeaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_HEADER_TEXT);
            model.SuperiorText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUPERIOR_TEXT);


            foreach (var student in students)
            {
                model.Students.Add(new ReportPdFDetailViewModel
                {
                    Code = student.Code,
                    Name = student.Name,
                    Career = student.Career,
                    Course = student.Course,
                    Teacher = student.Teacher,
                    Term = student.Term
                });
            }

            model.Students = model.Students.OrderBy(x => x.Name).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE DE MATRICULADOS CURSOS DIRIGIDOS"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/DirectedCourse/Pdf/ReportEnrolledPdf.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "Reporte_matriculados_cursos_dirigidos.pdf");
        }
        /// <summary>
        /// Genera el reporte resumen de matriculados en cursos dirigidos, lista todos los alumnos que al menos tengan un curso dirigido
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="courseId">Id del curso dirigido</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte-resumen-pdf")]
        public async Task<IActionResult> DownloadPdfSummaryReport(Guid? termId, Guid? careerId, Guid? facultyId, Guid? courseId)
        {
            var term = new Term();
            var faculty = new Faculty();
            var career = new Career();
            if (termId.HasValue && termId != null) term = await _termService.Get(termId.Value);

            if (facultyId.HasValue && facultyId != null)
                faculty = await _facultyService.Get(facultyId.Value);
            if (careerId.HasValue && careerId != null)
                career = await _careerService.Get(careerId.Value);

            var students = await _directedCourseService.GetDirectedCoursesDataReport(termId, careerId, facultyId, courseId, string.Empty, User);

            var model = new ReportPdfViewModel
            {
                Faculty = faculty is null ? "Todas" : faculty.Name,
                Career = career is null ? "Todas" : career.Name,
                Term = term.Name ?? "Todos",
                Students = new List<ReportPdFDetailViewModel>()
            };

            var logoConfiguration = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_LOGO_PATH);
            if (!string.IsNullOrEmpty(logoConfiguration))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION, logoConfiguration);

                    var extension = Path.GetExtension(logoConfiguration);
                    extension = extension.Replace(".", "");
                    model.Logo = $"data:image/{extension};base64,{Convert.ToBase64String(mem.ToArray())}";
                }
            }
            else
                model.Logo = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            model.SubheaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUBHEADER_TEXT);
            model.HeaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_HEADER_TEXT);
            model.SuperiorText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUPERIOR_TEXT);

            foreach (var student in students)
            {
                if (model.Students.Any(x => x.Code == student.Code)) continue;

                model.Students.Add(new ReportPdFDetailViewModel
                {
                    Code = student.Code,
                    Name = student.Name,
                    Document = student.Document
                });
            }

            model.Students = model.Students.OrderBy(x => x.Name).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"Reporte - Estudiantes Cursos Dirigidos"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/DirectedCourse/Pdf/SummaryReportPdf.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "Reporte - Estudiantes Cursos Dirigidos.pdf");
        }
    }
}
