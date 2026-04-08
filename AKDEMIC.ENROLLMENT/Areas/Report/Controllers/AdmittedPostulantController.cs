using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.AdmittedPostulantViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Report.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.ADMINISTRATIVE_ASSISTANT + "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.DEAN + "," + ConstantHelpers.ROLES.ACADEMIC_RECORD + "," + ConstantHelpers.ROLES.VICERRECTOR)]
    [Area("Report")]
    [Route("reporte/alumnos-ingresantes")]
    public class AdmittedPostulantController : BaseController
    {
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly ITermService _termService;
        private readonly IStudentService _studentService;
        private readonly IFacultyService _facultyService;
        private readonly ICareerService _careerService;

        public AdmittedPostulantController(IDataTablesService dataTablesService, IViewRenderService viewRenderService,
            IConverter dinkConverter, IWebHostEnvironment hostingEnvironment, ITermService termService, IStudentService studentService,
            IFacultyService facultyService, ICareerService careerService) : base(dataTablesService)
        {
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _hostingEnvironment = hostingEnvironment;
            _termService = termService;
            _studentService = studentService;

            _facultyService = facultyService;
            _careerService = careerService;
        }
        /// <summary>
        /// Retorna la vista inicial del reporte de estudiantes ingresantes
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de nuevos estudiantes según los filtros del usuario
        /// </summary>
        /// <param name="termId">Id del periodo de ingreso</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="academicProgramId">Id del programa académico</param>
        /// <param name="enrolled">Indica si solo mostrará matriculados</param>
        /// <returns>Lista de alumnos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid termId, Guid facultyId, Guid careerId, Guid academicProgramId, byte enrolled)
        {
            if (termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null) await _termService.GetLastTerm();
                termId = term.Id;
            }

            var showEnrolled = (bool?)null;
            if (enrolled == 1) showEnrolled = true;
            if (enrolled == 2) showEnrolled = false;

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetStudentsByAdmissionTermReportDatatable(sentParameters, termId, facultyId, careerId, academicProgramId, User, showEnrolled);
            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte PDF con la lista de ingresantes
        /// </summary>
        /// <param name="termId">Id del periodo de ingreso</param>
        /// <param name="facultyId">Idd de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="academicProgramId">Id del programa académico</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte/pdf")]
        public async Task<IActionResult> PdfReport(Guid termId, Guid facultyId, Guid careerId, Guid academicProgramId)
        {
            if (termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null) await _termService.GetLastTerm();
                termId = term.Id;
            }

            var students = await _studentService.GetStudentsByAdmissionTermPdfData(termId, facultyId, careerId, academicProgramId, User);

            var model = new PdfReportViewModel();
            model.Logo = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            if (facultyId != Guid.Empty) model.Faculty = (await _facultyService.Get(facultyId)).Name;
            else model.Faculty = "Mostrar Todas";

            if (careerId != Guid.Empty) model.Career = (await _careerService.Get(careerId)).Name;
            else model.Career = "Mostrar Todas";

            model.Term = (await _termService.Get(termId)).Name;

            model.Students = students
                .Select(x => new StudentReportViewModel
                {
                    Code = x.User.UserName,
                    Name = x.User.FullName,
                    Document = x.User.Dni,
                    AdmissionType = x.AdmissionType.Name
                }).ToList();

            //return View(model);

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                DocumentTitle = $"Reporte Ingresantes",
                DPI = 300
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/AdmittedPostulant/PdfReport.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);
            var filename = $"{globalSettings.DocumentTitle}.pdf";

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", filename);
        }
        /// <summary>
        /// Genera el reporte de ingresantes en formato Excel
        /// </summary>
        /// <param name="termId">Id del periodo de ingreso</param>
        /// <param name="facultyId">Idd de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="academicProgramId">Id del programa académico</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("reporte/excel")]
        public async Task<IActionResult> DownloadExcelReport(Guid termId, Guid facultyId, Guid careerId, Guid academicProgramId)
        {
            if (termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null) term = await _termService.GetLastTerm();
                termId = term.Id;
            }

            var students = await _studentService.GetStudentsByAdmissionTermPdfData(termId, facultyId, careerId, academicProgramId, User);

            var title = "Todos";

            if (facultyId != Guid.Empty) title = (await _facultyService.Get(facultyId)).Name;
            if (careerId != Guid.Empty) title = (await _careerService.Get(careerId)).Name;

            title += $" - {(await _termService.Get(termId)).Name}";

            var dt = new DataTable
            {
                TableName = "Estudiantes Ingresantes"
            };

            dt.Columns.Add("N°");
            dt.Columns.Add("CÓDIGO");
            dt.Columns.Add("APELLIDOS Y NOMBRES");
            dt.Columns.Add("MOD. INGRESO");
            dt.Columns.Add("¿MATRICULADO?");
            dt.Columns.Add("ESCUELA PROFESIONAL");
            dt.Columns.Add("PROGRAMA");
            dt.Columns.Add("FEC. INGRESO");
            dt.Columns.Add("UBIGEO NACIMIENTO");
            dt.Columns.Add("UBIGEO DE DOMICILIO");

            var count = 1;
            foreach (var item in students)
                dt.Rows.Add(
                    count++,
                    item.User.UserName,
                    item.User.FullName,
                    item.AdmissionType.Name,
                    item.StudentSections.Any() ? "Si" : "No",
                    item.Career.Name,
                    item.AcademicProgram.Name,
                    item.AdmissionDate.ToLocalDateFormat(),
                    item.StudentInformation.PlaceOriginDistrict.Name,
                    $"{item.User.Department.Name}-{item.User.Province.Name}-{item.User.District.Name}"
                    );


            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            var fileName = $"Estudiantes Ingresantes - {title}.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"REPORTE ESTUDIANTES INGRESANTES {title.ToUpper()}", null, 10);
                //ws.AddHeaderToWorkSheet($"REPORTE ESTUDIANTES INGRESANTES {title.ToUpper()}", img);

                ws.Columns().AdjustToContents();
                ws.Rows().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
