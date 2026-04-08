using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ESCALAFON.Areas.SystemReport.ViewModels.LicenseReport;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.Controllers
{
    [Area("SystemReport")]
    [Route("reportes/licencias")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin + "," + ConstantHelpers.ROLES.DEAN + "," + ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR+","+Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + Helpers.ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class LicenseReportController : BaseController
    {
        private readonly IFacultyService _facultyService;
        private readonly IScaleLicenseAuthorizationService _scaleLicenseAuthorizationService;

        private readonly IConverter _dinkConverter;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IViewRenderService _viewRenderService;

        public LicenseReportController(
            IDataTablesService dataTablesService,
            IFacultyService facultyService,
            IScaleLicenseAuthorizationService scaleLicenseAuthorizationService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment environment
        ) :base(dataTablesService)
        {
            _scaleLicenseAuthorizationService = scaleLicenseAuthorizationService;
            _facultyService = facultyService;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
        }

        /// <summary>
        /// Genera la vista inicial del reporte de licencias
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene una lista con las licencias generadas en el sistema
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _scaleLicenseAuthorizationService.GetLicensesDatatable(sentParameters, searchValue,User);
            return Ok(result);
        }

        /// <summary>
        /// Genera un reporte en pdf
        /// </summary>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <returns>Retorna un archivo PDF</returns>
        [HttpGet("descargar/reporte")]
        public async Task<IActionResult> DownloadPDF(Guid? facultyId)
        {
            if (facultyId == null) return BadRequest();
            var faculty = await _facultyService.Get(facultyId.Value);

            if (faculty == null) return BadRequest();

            var licensesTeachers = await _scaleLicenseAuthorizationService.GetLicenseRecordReport(facultyId.Value);

            var viewModel = new LicenseReportPdfViewModel
            {
                Faculty = faculty.Name,
                ImagePathLogo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images\themes\{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
            };

            viewModel.Teachers = licensesTeachers
                .Select(x => new TeacherLicenseViewModel
                {
                    Name = x.Name,
                    PaternalSurname = x.PaternalSurname,
                    MaternalSurname = x.MaternalSurname,
                    FullName = x.FullName,
                    Dni = x.Dni,
                    Address = x.Address,
                    PhoneNumber = x.PhoneNumber,
                    Licenses = x.Licenses
                        .Select(y => new LicenseRecordViewModel
                        {
                            ResolutionNumber = y.ResolutionNumber,
                            Reason = y.Reason,
                            Vigency = $"{y.BeginDate} al {y.EndDate}",
                            Observation = y.Observation
                        }).ToList()
                }).ToList();

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/SystemReport/Views/LicenseReport/ReportPdf.cshtml", viewModel);


            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8"},
                FooterSettings = {
                        FontName = "Arial",
                        FontSize = 9,
                        Line = false,
                        Left = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                        Center = "",
                        Right = "Pag: [page]/[toPage]"
                }
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "reporte_licencias.pdf");
        }


    }
}
