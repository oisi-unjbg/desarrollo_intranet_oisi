using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Academic.ViewModels.AcademicSummary;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ENROLLMENT.Areas.Academic.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," +
        ConstantHelpers.ROLES.REPORT_QUERIES + "," +
        ConstantHelpers.ROLES.ACADEMIC_RECORD)]
    [Area("Academic")]
    [Route("academico/resumen-academico")]
    public class AcademicSummaryController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly ITermService _termService;
        private readonly IUserService _userService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly IDataTablesService _dataTablesService;
        private readonly ICareerService _careerService;

        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IConfigurationService _configurationService;

        public AcademicSummaryController(
            IStudentService studentService,
            ITermService termService,
            IUserService userService,
            IStudentSectionService studentSectionService,
            IDataTablesService dataTablesService,

            ICareerService careerService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            IOptions<CloudStorageCredentials> storageCredentials,
            IConfigurationService configurationService
            ) : base()
        {
            _studentService = studentService;
            _termService = termService;
            _userService = userService;
            _studentSectionService = studentSectionService;
            _dataTablesService = dataTablesService;
            _careerService = careerService;

            _configurationService = configurationService;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
            _storageCredentials = storageCredentials;
        }
        /// <summary>
        /// Retorna la vista inicial del controlador
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de estudiantes y su resumen académico según los filtros del usuario
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="unbetean">Flag de mostrar solo invictos</param>
        /// <param name="search">Término a buscar en códigos y nombres de estudiantes</param>
        /// <returns>Lista de estudiantes filtrada</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetStudents(Guid? termId, Guid? careerId, bool? unbetean, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetStudentsAcademicSummaryDatatable(parameters, User, termId.Value, careerId, unbetean, search);

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de cursos matriculados de un estudiante en un periodo específico
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="studentId">Id del estudiante</param>
        /// <returns>Lista de cursos matriculados</returns>
        [HttpGet("get-matriculas")]
        public async Task<IActionResult> GetStudentSections(Guid termId, Guid studentId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentSectionService.GetCoursesReportCardDatatable(sentParameters, studentId, termId);

            return Ok(result);
        }

        /// <summary>
        /// Genera el reporte Excel del resumen académico de estudiantes
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="unbetean">Flag de mostrar solo invictos</param>
        /// <param name="search">Término a buscar en códigos y nombres de estudiantes</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("reporte-excel")]
        public async Task<IActionResult> DownloadExcelReport(Guid termId, Guid? careerId, bool? unbetean, string search)
        {
            var students = await _studentService.GetStudentsAcademicSummaryData(User, termId, careerId, unbetean, search);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Nombre completo");
            dt.Columns.Add("Escuela profesional");
            dt.Columns.Add("Ciclo");
            dt.Columns.Add("Créditos matriculados");
            dt.Columns.Add("Créditos aprobados");
            dt.Columns.Add("Estado");

            foreach (var item in students.OrderBy(x => x.Career).ThenBy(x => x.FullName).ToList())
                dt.Rows.Add(item.Code, item.FullName, item.Career, item.AcademicYear, item.TotalCredits, item.ApprovedCredits, item.ApprovedCredits == item.TotalCredits ? "Invicto" : "No invicto");

            dt.AcceptChanges();

            var fileName = $"Reporte de Resumen Academico.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Resumen Académico de Estudiantes Matriculados", null, 7);
                //ws.AddHeaderToWorkSheet("Listado de Estudiantes Matriculados", img, 14);

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Genera el reporte en formato PDF del resumen academico de estudiantes matriculados
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="unbetean">Flag de mostrar solo invictos</param>
        /// <param name="search">Término a buscar en códigos y nombres de estudiantes</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte-pdf")]
        public async Task<IActionResult> DownloadPdfReport(Guid termId, Guid? careerId, bool? unbetean, string search)
        {
            var students = await _studentService.GetStudentsAcademicSummaryData(User, termId, careerId, unbetean, search);

            var career = "-";
            if (careerId.HasValue && careerId != Guid.Empty)
                career = (await _careerService.Get(careerId.Value)).Name;

            var model = new ReportPdfViewModel
            {
                Career = career,
                Term = (await _termService.Get(termId)).Name,
                Students = students
                    .Select(x => new ReportPdfDetailViewModel
                    {
                        Code = x.Code,
                        AcademicYear = x.AcademicYear,
                        ApprovedCredits = x.ApprovedCredits,
                        Career = x.Career,
                        Faculty = x.Faculty,
                        FullName = x.FullName,
                        TotalCredits = x.TotalCredits
                    }).ToList()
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

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE DE RESUMEN ACADÉMICO"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Academic/Views/AcademicSummary/ReportPdf.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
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
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "Reporte Resumen Academico.pdf");
        }

    }
}
