using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.ViewModels.DailyIncome;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.INCOMES+ "," + CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("Report")]
    [Route("reportes/libro-diario")]
    public class DailyIncomeController : BaseController
    {
        private readonly IConverter _converter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IConceptService _conceptService;
        private readonly IPaymentService _paymentService;
        private readonly IExpenseService _expenseService;
        private readonly IExpenditureProvisionService _expenditureProvisionService;
        private readonly IBalanceTransferService _balanceTransferService;
        private readonly IIncomeService _incomeService;
        public DailyIncomeController(IIncomeService incomeService,
            IConceptService conceptService,
            IPaymentService paymentService,
            IExpenseService expenseService,
            IConverter converter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            IExpenditureProvisionService expenditureProvisionService,
            IBalanceTransferService balanceTransferService) : base()
        {
            _converter = converter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _incomeService = incomeService;
            _conceptService = conceptService;
            _paymentService = paymentService;
            _expenseService = expenseService;
            _expenditureProvisionService = expenditureProvisionService;
            _balanceTransferService = balanceTransferService;
        }
        /// <summary>
        /// Vista del reporte de libro diario de ingresos, egresos y transferencias
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de movimientos (ingresos, egresos, etc) del rango de fechas indicado
        /// </summary>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <param name="dependencyId">Id de la dependencia</param>
        /// <returns>Objeto con lista de movimientos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string startDate, string endDate, Guid? dependencyId)
        {
            if (string.IsNullOrEmpty(startDate) || string.IsNullOrEmpty(endDate))
            {
                return BadRequest("Debe ingresar un rango de fechas válido");
            }
            var startDatetime = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(startDate).Date;
            var endDatetime = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(endDate).Date;//.AddHours(23).AddMinutes(59).AddSeconds(59);

            var result = await _incomeService.GetDailyIncomeDatatableClientSide(startDatetime, endDatetime, dependencyId);
            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte PDF del libro diario
        /// </summary>
        /// <param name="startDate">Fecha inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <param name="dependencyId">Id de la dependencia</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("get/pdf")]
        public async Task<IActionResult> PrintPdfDataTable(string startDate, string endDate, Guid? dependencyId)
        {
            var startDatetime = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(startDate).Date;
            var endDatetime = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(endDate).Date;
            var data = await _incomeService.GetDailyIncomeDatatableClientSide(startDatetime, endDatetime, dependencyId);

            var model = new DailyIncomePdfViewModel();

            model.StartDate = "MES DE " + ConstantHelpers.MONTHS.VALUES[startDatetime.Month].ToUpper() + " " + startDatetime.Year;
            model.EndDate = "del " + startDatetime.Day + " DE " + ConstantHelpers.MONTHS.VALUES[startDatetime.Month].ToUpper() + " " + startDatetime.Year;

            model.List = data.Data
                .Select(x =>
                new DailyIncomeViewModel
                {
                    date = x.date,
                    siaf = x.siaf,
                    invoice = x.invoice,
                    document = x.document,
                    order = x.order,
                    concept = x.concept,
                    month = x.month,
                    provision = x.provision,
                    income = x.income,
                    expense = x.expense
                })
                .ToList();

            var globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Margins = new MarginSettings
                {
                    Bottom = 10,
                    Left = 10,
                    Right = 10,
                    Top = 10,
                },
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4
            };

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Report/Views/DailyIncome/Pdf/DailyIncome.cshtml", model);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/views/pdf/pdf.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                WebSettings = { DefaultEncoding = "UTF-8", UserStyleSheet = userStyleSheet }
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _converter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Libro-diario.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }
    }
}
