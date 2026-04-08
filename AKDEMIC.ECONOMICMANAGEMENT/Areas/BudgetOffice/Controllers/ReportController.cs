using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.BudgetOffice.ViewModels.ReportViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.BudgetOffice.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.BUDGET_OFFICE+","+CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("BudgetOffice")]
    [Route("oficina-presupuesto/reportes")]
    public class ReportController : BaseController
    {
        private readonly IRequirementService _requirementService;
        private readonly IDependencyService _dependencyService;
        private IHostingEnvironment _hostingEnvironment;
        private readonly IViewRenderService _viewRenderService;
        public IConverter _dinkConverter { get; }
        public ReportController(
            IDataTablesService dataTablesService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IConfigurationService configurationService,
            IRequirementService requirementService,
            IDependencyService dependencyService,
            IHostingEnvironment hostingEnvironment
        ) : base(dataTablesService,configurationService)
        {
            _requirementService = requirementService;
            _dependencyService = dependencyService;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
        }

        #region Punto 3
        //Como oficina de presupuesto, poder visualizar el monto total utilizado en ordenes, por tipo y area de dependecia.
        [HttpGet("ordenes-por-tipo")]
        public IActionResult CostByOrderAndDependency()
        {
            return View();
        }

        [HttpGet("ordenes-por-tipo/list")]
        public async Task<IActionResult> GetCostByOrderAndDependency(Guid? centerId = null, int? type = null, string startDate = null, string endDate = null)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate);

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _requirementService.GetRequirementReportByDependencyAndOrderTypeDatatable(sentParameters, centerId, type, start, end);

            return Ok(result);
        }
        [HttpGet("obtener-dependencias")]
        public async Task<IActionResult> GetDependencies()
        {
            var data = await _dependencyService.GetCostCenterSelect();

            return Ok(data);
        }
        [HttpGet("ordenes-por-tipo/chartjs/data")]
        public async Task<IActionResult> CostByOrderAndDependencyChart(Guid? centerId = null, int? type = null, string startDate = null, string endDate = null)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate);

            var result = await _requirementService.GetRequirementReportByDependencyAndOrderTypeChart(centerId, type, start, end);
            return Ok(result);
        }
        #endregion

        #region Punto5
        //Como oficina de presupuesto, poder visualizar el monto total utilizado por escuela o oficina por fuente de financiamiento.
        [HttpGet("ordenes-por-fuente-de-financiamiento")]
        public IActionResult CostByFundingSourceAndDependency()
        {
            return View();
        }

        [HttpGet("ordenes-por-fuente-de-financiamiento/list")]
        public async Task<IActionResult> GetCostByFundingSourceAndDependency()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _requirementService.GetRequirementReportByFundingSourceAndDependencyDatatable(sentParameters);

            return Ok(result);
        }

        [HttpGet("ordenes-por-fuente-de-financiamiento/chartjs/data")]
        public async Task<IActionResult> CostByFundingSourceAndDependencyChart()
        {
            var result = await _requirementService.GetRequirementReportByFundingSourceAndDependencyChart();
            return Ok(result);
        }
        #endregion

        #region Punto6
        //Como oficina de presupuesto, poder visualizar el saldo en base a la recaudación de cada centro de costo, por sus ingresos de tesoreria y las ordenes efectuadas
        [HttpGet("saldo-por-centro-de-costo")]
        public IActionResult BalanceByCostOfCenter()
        {
            return View();
        }

        [HttpGet("saldo-por-centro-de-costo/list")]
        public async Task<IActionResult> GetBalanceByCostOfCenter()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _dependencyService.GetReportBalanceByCostOfCenterDatatable(sentParameters);

            return Ok(result);
        }
        [HttpGet("saldo-por-centro-de-costo/get-excel")]
        public async Task<IActionResult> GetBalanceByCostOfCenterExcel()
        {
            var result = await _dependencyService.GetReportBalanceByCostOfCenter();

            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();
            var model = new BalanceByCostOfCenterViewModel()
            {
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month].ToLower(),
                Year = $"{normalizedDate.Year}",
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js\lib\jsbarcode\JsBarcode.all.min.js"),
                Result = result.Select(x => new BalanceByCostOfCentereEntityViewModel
                {
                    Id = x.Id,
                    Code = x.Code,
                    Available = x.Available,
                    Balance = x.Balance,
                    Dependency = x.Dependency
                }).OrderBy(x => x.Dependency).ToList()
            };

            var dt = new System.Data.DataTable
            {
                TableName = "Saldo presupuestal por CC"
            };

            dt.Columns.Add("Codigo");
            dt.Columns.Add("Centro de Costo");
            dt.Columns.Add("Saldo");
            dt.Columns.Add("Saldo disponible");

            foreach (var item in model.Result)
            {
                dt.Rows.Add(item.Code, item.Dependency, item.Balance, item.Available);
            }

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            var fileName = $"Saldo presupuestal por CC.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Saldo presupuestal por CC", null);

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }

        }

        [HttpGet("saldo-por-centro-de-costo/get-pdf")]
        public async Task<IActionResult> GetBalanceByCostOfCenterPdf()
        {
            var result = await _dependencyService.GetReportBalanceByCostOfCenter();

            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();

            var model = new BalanceByCostOfCenterViewModel()
            {
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month].ToLower(),
                Year = $"{normalizedDate.Year}",
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js\lib\jsbarcode\JsBarcode.all.min.js"),
                Result = result.Select(x => new BalanceByCostOfCentereEntityViewModel
                {
                    Id = x.Id,
                    Code = x.Code,
                    Available = x.Available,
                    Balance = x.Balance,
                    Dependency = x.Dependency
                }).OrderBy(x => x.Dependency).ToList()
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"SALDO PRESUPUESTAL POR CENTRO DE COSTO"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/BudgetOffice/Views/Report/Pdf/BalanceByCostOfCenterPdf.cshtml", model);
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

            return File(fileByte, "application/pdf", "Reporte_irregulares.pdf");
        }
        #endregion

        #region Punto10
        //Como oficina de presupuesto, poder visualizar los ingresos de los centro de costo
        [HttpGet("ingresos-por-centro-de-costo")]
        public IActionResult IncomeByCostOfCenter()
        {
            return View();
        }

        [HttpGet("ingresos-por-centro-de-costo/list")]
        public async Task<IActionResult> GetIncomeByCostOfCenter(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _dependencyService.GetReportIncomeByCostOfCenterDatatable(sentParameters, searchValue);

            return Ok(result);
        }
        #endregion

    }
}
