using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.PREUNIVERSITARY.Areas.Report.ViewModels.PostulantViewModels;
using AKDEMIC.PREUNIVERSITARY.Controllers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Preuniversitary.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.PREUNIVERSITARY_ADMIN)]
    [Area("Report")]
    [Route("reporte/postulantes-inscritos")]
    public class PostulantController : BaseController
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;

        private readonly IConfigurationService _configurationService;
        private readonly IDataTablesService _datatableService;
        private readonly IPreuniversitaryPostulantService _preuniversitaryPostulantService;
        private readonly IPreuniversitaryTermService _preuniversitaryTermService;

        public PostulantController(
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            IDataTablesService datatableService,
            IConfigurationService configurationService,
            IPreuniversitaryPostulantService preuniversitaryPostulantService,
            IPreuniversitaryTermService preuniversitaryTermService)
        {
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;

            _configurationService = configurationService;

            _preuniversitaryPostulantService = preuniversitaryPostulantService;
            _datatableService = datatableService;
            _preuniversitaryTermService = preuniversitaryTermService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid termId, string search)
        {
            var parameters = _datatableService.GetSentParameters();
            var result = await _preuniversitaryPostulantService.GetPostulantsReportDatatable(parameters, termId, search);
            return Ok(result);
        }

        [HttpGet("reporte-excel")]
        public async Task<IActionResult> ExcelReport(Guid termId, string search)
        {
            var data = await _preuniversitaryPostulantService.GetPostulantsReportData(termId, search);
            var term = await _preuniversitaryTermService.Get(termId);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Documento");
            dt.Columns.Add("Código Inscripción");
            dt.Columns.Add("Código Web");
            dt.Columns.Add("Apellido Paterno");
            dt.Columns.Add("Apellido Materno");
            dt.Columns.Add("Nombres");
            dt.Columns.Add("Periodo de Postulación");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("¿Es Ingresante?");

            foreach (var item in data.OrderBy(x => x.Career).ThenBy(x => x.FullName).ToList())
                dt.Rows.Add(item.Document, item.Code, item.WebCode, item.PaternalSurname, item.MaternalSurname, item.Name, item.Term, item.Career, item.IsPaid);

            dt.AcceptChanges();

            var fileName = $"Reporte de Postulantes Inscritos CEPRE {term.Name}.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Listado de Postulantes Inscritos CEPRE {term.Name}", null, 9);
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }


        [HttpGet("reporte-pdf")]
        public async Task<IActionResult> PdfReport(Guid termId, string search)
        {
            var postulants = await _preuniversitaryPostulantService.GetPostulantsReportData(termId, search);
            var term = await _preuniversitaryTermService.Get(termId);

            var model = new PdfReportViewModel
            {
                Term = term.Name,
                Postulants = postulants
                .Select(x => new PdfReportPostulantViewModel
                {
                    Code = x.Code,
                    Document = x.Document,
                    Name = x.Name,
                    PaternalSurname = x.PaternalSurname,
                    MaternalSurname = x.MaternalSurname,
                    Career = x.Career,
                    WebCode = x.WebCode,
                    IsPaid = x.IsPaid,
                })
                .OrderBy(x => x.Career).ThenBy(x => x.Name)
                .ToList()
            };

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
                DocumentTitle = $"REPORTE DE MATRICULADOS POR CICLO ESPECIFICO"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/Postulant/PdfReport.cshtml", model);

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

            return File(fileByte, "application/pdf", "Reporte de Postulantes CEPRE.pdf");
        }
    }
}
