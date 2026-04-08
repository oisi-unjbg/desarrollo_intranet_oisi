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
using AKDEMIC.ENROLLMENT.Controllers;
//using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.NonEnrolledStudentViewModels;

namespace AKDEMIC.ENROLLMENT.Areas.Report.Controllers
{
    [Authorize(Roles =
        CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," +
        CORE.Helpers.ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        CORE.Helpers.ConstantHelpers.ROLES.ADMINISTRATIVE_ASSISTANT + "," +
        CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        CORE.Helpers.ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_RECORD + "," + CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR_GENERAL + "," + CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.VICERRECTOR)]
    [Area("Report")]
    [Route("reporte/alumnos-no-matriculados")]
    public class NonEnrolledStudentController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly ICareerService _careerService;
        private readonly IFacultyService _facultyService;
        private readonly IConfigurationService _configurationService;

        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public NonEnrolledStudentController(IDataTablesService dataTablesService,
            IStudentService studentService,
            ICareerService careerService,
            IFacultyService facultyService,
            ITermService termService,
            IConfigurationService configurationService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            IOptions<CloudStorageCredentials> storageCredentials) : base(dataTablesService)
        {
            _studentService = studentService;
            _careerService = careerService;
            _facultyService = facultyService;
            _configurationService = configurationService;

            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
            _storageCredentials = storageCredentials;
        }
        /// <summary>
        /// Retorna la vista inicial del reporte de estudiantes no matriculados en el periodo actual
        /// </summary>
        /// <returns>Vista del reporte de estudiantes no matriculados</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de estudiantes no matriculados en el periodo actual
        /// </summary>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="search">Término a filtrar en códigos o nombres</param>
        /// <param name="year">Ciclo académico</param>
        /// <param name="excludeLastYear">Excluye alumnos del último ciclo según sus escuelas</param>
        /// <returns>Objeto con la lista de estudiantes</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid faculty, Guid career, string search, int? year, bool excludeLastYear)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetNonEnrolledStudentDatatable(sentParameters, faculty, career, search, User, year, excludeLastYear);
            return Ok(result);
        }

        /// <summary>
        /// Genera el reporte de estudiantes no matriculados en formato Excel
        /// </summary>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="search">Término a filtrar en códigos o nombres</param>
        /// <param name="year">Ciclo académico</param>
        /// <param name="excludeLastYear">Excluye alumnos del último ciclo según sus escuelas</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("reporte-excel")]
        public async Task<IActionResult> DownloadExcelReport(Guid faculty, Guid career, string search, int? year, bool excludeLastYear)
        {
            var students = await _studentService.GetNonEnrolledStudentData(faculty, career, search, User, year, excludeLastYear);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Nombre completo");
            dt.Columns.Add("Facultad");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Plan");
            dt.Columns.Add("Ciclo");
            dt.Columns.Add("Modalidad");

            foreach (var item in students.OrderBy(x => x.Career).ThenBy(x => x.FullName).ToList())
            {
                var modality = item.HasDirectedCourse ? "DIRIGIDO"
                    : CORE.Helpers.ConstantHelpers.Student.COURSE_ATTEMPTS.NAMES.ContainsKey(item.Try)
                    ? CORE.Helpers.ConstantHelpers.Student.COURSE_ATTEMPTS.NAMES[item.Try] : "REGULAR";

                dt.Rows.Add(item.UserName, item.FullName, item.Faculty, item.Career, item.Curriculum, item.AcademicYear, modality);
            }

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Reporte de Estudiantes No Matriculados.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Estudiantes No Matriculados", null, 7);
                //ws.AddHeaderToWorkSheet("Listado de Estudiantes Matriculados", img, 7);
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Genera el reporte de estudiantes no matriculados en formato PDF
        /// </summary>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="search">Término a filtrar en códigos o nombres</param>
        /// <param name="year">Ciclo académico</param>
        /// <param name="excludeLastYear">Excluye alumnos del último ciclo según sus escuelas</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte-pdf")]
        public async Task<IActionResult> DownloadPdfReport(Guid faculty, Guid career, string search, int? year, bool excludeLastYear)
        {
            var students = await _studentService.GetNonEnrolledStudentData(faculty, career, search, User, year, excludeLastYear);

            var careerName = "-";
            if (career != Guid.Empty)
                careerName = (await _careerService.Get(career)).Name;

            var facultyName = "-";
            if (faculty != Guid.Empty)
                facultyName = (await _facultyService.Get(faculty)).Name;

            var model = new ReportPdfViewModel
            {
                Faculty = facultyName,
                Career = careerName,
                Students = students
                    .Select(x => new ReportPdfDetailViewModel
                    {
                        Code = x.UserName,
                        AcademicYear = x.AcademicYear,
                        Career = x.Career,
                        FullName = x.FullName,
                        Curriculum = x.Curriculum,
                        Faculty = x.Faculty,
                        Modality = x.HasDirectedCourse ? "DIRIGIDO"
                        : CORE.Helpers.ConstantHelpers.Student.COURSE_ATTEMPTS.NAMES.ContainsKey(x.Try)
                        ? CORE.Helpers.ConstantHelpers.Student.COURSE_ATTEMPTS.NAMES[x.Try] : "REGULAR"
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
                DocumentTitle = $"REPORTE DE ESTUDIANTES NO MATRICULADOS"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/NonEnrolledStudent/ReportPdf.cshtml", model);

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

            return File(fileByte, "application/pdf", "Reporte No Matriculados.pdf");
        }
    }
}
