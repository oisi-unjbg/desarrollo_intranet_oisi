using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.ViewModels.ConceptIncome;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + CORE.Helpers.ConstantHelpers.ROLES.CASHIER + "," + CORE.Helpers.ConstantHelpers.ROLES.PROCUREMENTS_UNIT)]
    [Area("Report")]
    [Route("reportes/conceptos-ingresos")]
    public class ConceptIncomeController : BaseController
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IViewRenderService _viewRenderService;
        private readonly IUserService _userService;
        private readonly IConverter _converter;
        private readonly IPaymentService _paymentService;

        public ConceptIncomeController(UserManager<ApplicationUser> userManager,
             IDataTablesService dataTablesService,
             IWebHostEnvironment webHostEnvironment,
             IViewRenderService viewRenderService,
             IUserService userService,
             IConverter converter,
             IPaymentService paymentService) : base(userManager, dataTablesService)
        {
            _webHostEnvironment = webHostEnvironment;
            _viewRenderService = viewRenderService;
            _userService = userService;
            _converter = converter;
            _paymentService = paymentService;
        }

        /// <summary>
        /// Vista del reporte de ingresos totales por concepto
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Retorna la lista de conceptos con los ingresos obtenidos en el rango de fechas indicado
        /// </summary>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de conceptos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string startDate, string endDate, string search)
        {
            DateTime? start = null;
            DateTime? end = null;

            string? userId = null;
            if (User.IsInRole(ConstantHelpers.ROLES.CASHIER) && !User.IsInRole(ConstantHelpers.ROLES.TREASURY))
                userId = _userManager.GetUserId(User);

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _paymentService.GetConceptIncomePaymentDatatableReport(sentParameters, search, start, end, userId);


            return Ok(result);
        }

        /// <summary>
        /// Retorna el monto total obtenido de los ingresos en el rango de fechas indicado
        /// </summary>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Texto con monto total</returns>
        [HttpGet("get/total")]
        public async Task<IActionResult> GetTotalAmount(string startDate, string endDate, string search)
        {
            DateTime? start = null;
            DateTime? end = null;

            string userId = null;
            if (User.IsInRole(ConstantHelpers.ROLES.CASHIER) && !User.IsInRole(ConstantHelpers.ROLES.TREASURY))
                userId = _userManager.GetUserId(User);

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var result = await _paymentService.GetConceptIncomePaymentDatatableReportTotalAmount(search, start, end, userId);

            return Ok($"S/. {result:F2}");
        }

        [HttpGet("detallado")]
        public IActionResult Detailed()
            => View();

        [HttpGet("get-detallado")]
        public async Task<IActionResult> GetDetailedDatatable(string startDate, string endDate, string cashierId)
        {
            var parameters = _dataTablesService.GetSentParameters();

            if (cashierId == "0")
                cashierId = string.Empty;

            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var result = await _paymentService.GetPaymentsDetailedByCashierDatatable(parameters, start, end, cashierId);
            return Ok(result);
        }

        [HttpGet("detallado/pdf")]
        public async Task<IActionResult> GetDetailedPDF(string startDate, string endDate, string cashierId)
        {
            var cashier = await _userService.Get(cashierId);

            if (cashierId == "0") 
                cashierId = string.Empty;

            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);
            var payments = await _paymentService.GetPaymentsDetailedByCashierTemplate(start, end, cashierId);

            var dateRange = string.Empty;
            if (start.HasValue)
            {
                if (start == end)
                    dateRange = start.ToLocalDateFormat();
                else dateRange = $"{start.ToLocalDateFormat()} AL {end.ToLocalDateFormat()}";
            }

            var model = new DetailedPdfViewModel
            {
                Img = Path.Combine(_webHostEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                CashierUserName = cashier?.UserName ?? "Todos",
                Payments = payments,
                DateRange = dateRange
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"VENTAS MENSUALES - DETALLE POR COMPROBANTE"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/ConceptIncome/DetailedPDF.cshtml", model);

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
                        Right = "Pag: [page]/[toPage]"
                }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _converter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }
    }
}
