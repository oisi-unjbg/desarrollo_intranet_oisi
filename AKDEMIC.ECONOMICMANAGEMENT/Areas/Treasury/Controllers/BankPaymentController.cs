using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Extensions;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.CASHIER)]
    [Area("Treasury")]
    [Route("tesoreria/ingresos-banco")]
    public class BankPaymentController : BaseController
    {
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConceptService _conceptService;
        private readonly IPaymentService _paymentService;
        private readonly IConfigurationService _configurationService;
        private readonly IPettyCashService _pettyCashService;
        private readonly ISerialNumberService _serialNumberService;
        private readonly IInvoiceService _invoiceService;
        private readonly IUserService _userService;


        public BankPaymentController(
            UserManager<ApplicationUser> userManager,
          IConceptService conceptService,
          IConverter dinkConverter,
          IViewRenderService viewRenderService,
          IPaymentService paymentService,
          IConfigurationService configurationService,
          IWebHostEnvironment hostingEnvironment,
          IPettyCashService pettyCashService,
          ISerialNumberService serialNumberService,
          IInvoiceService invoiceService,
          IUserService userService) : base(userManager)
        {
            _hostingEnvironment = hostingEnvironment;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _conceptService = conceptService;
            _paymentService = paymentService;
            _configurationService = configurationService;
            _pettyCashService = pettyCashService;
            _serialNumberService = serialNumberService;
            _invoiceService = invoiceService;
            _userService = userService;
        }
        /// <summary>
        /// Vista de la gestión de ingresos procesados del banco
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de conceptos y sus ingresos totales por dia
        /// </summary>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <returns>Objeto con la lista de conceptos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> ProcessedData(string startDate, string endDate, Guid formatId)
        {
            if (!string.IsNullOrEmpty(startDate))
            {
                var start = ConvertHelpers.DatepickerToDatetime(startDate);
                startDate = $"{start:yyyyMMdd}";
            }

            if (!string.IsNullOrEmpty(endDate))
            {
                var end = ConvertHelpers.DatepickerToDatetime(endDate);
                endDate = $"{end:yyyyMMdd}";
            }

            var payments = await _paymentService.GetAllBankPaymentsTreasuryDatatable(formatId, startDate, endDate);
            return Ok(payments);
        }
        /// <summary>
        /// Genera el comprobante en formato PDF de los ingresos totales por concepto en el día
        /// </summary>
        /// <param name="id">Id del concepto</param>
        /// <param name="date">Fecha a generar</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("comprobante")]
        public async Task<IActionResult> DownloadConceptInvoicePdf(Guid id, string date, Guid formatId)
        {
            var userId = _userManager.GetUserId(User);

            var concept = await _conceptService.GetWithIncludes(id);
            var payments = await _paymentService.GetAllBankPaymentsByDateRange(formatId, date, date, id);

            var invoice = (ENTITIES.Models.Intranet.Invoice)null;

            if (payments.Any(x => !x.InvoiceId.HasValue))
            {
                var pettyCash = await _pettyCashService.GetUserPettyCashWithSerialNumber(userId);
                if (pettyCash == null) return RedirectToAction("Index", "PettyCash", new { area = "Cashier" });

                var serialNumber = await _serialNumberService.GetUserSerialNumbersByUserIdAndDocumentType(userId, ConstantHelpers.Treasury.DocumentType.INTERNAL_TICKET);
                if (serialNumber == null)
                {
                    ErrorToastMessage("No posee número de serie relacionado");
                    return RedirectToAction("Index", "PettyCash", new { area = "Cashier" });
                }

                var invoices = await _invoiceService.GetBySerie(serialNumber.Series);
                var nextNumber = 1;
                if (invoices != null && invoices.Count > 0) nextNumber = invoices.Max(x => x.Number) + 1;

                invoice = new ENTITIES.Models.Intranet.Invoice
                {
                    PettyCashId = pettyCash.Id,
                    ClientName = "BANCO DE LA NACIÓN",
                    Dni = "-",
                    UserId = null,
                    Series = serialNumber.Series,
                    Number = nextNumber,
                    Date = DateTime.UtcNow,
                    Subtotal = payments.Sum(x => x.SubTotal),
                    IgvAmount = payments.Sum(x => x.IgvAmount),
                    Descount = payments.Sum(x => x.Discount),
                    TotalAmount = payments.Sum(x => x.Total),
                    Canceled = true,
                    PdfTemplate = ConstantHelpers.Treasury.Invoice.PdfTemplate.UNIQUE_CONCEPT
                };

                await _invoiceService.AddAsync(invoice);

                foreach (var item in payments)
                {
                    item.Invoice = invoice;
                }

                await _paymentService.SaveChangesPayment();
            }
            else
            {
                var invoiceId = payments.Where(x => x.InvoiceId.HasValue).Select(x => x.InvoiceId.Value).FirstOrDefault();
                invoice = await _invoiceService.GetInvoice(invoiceId);
            }

            var start = DateTime.ParseExact(date, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);

            var userFullname = await _userService.GetNameComplete(userId);
            var money = new MoneyExtensions();

            var currentAccount = payments.Select(x => x.CurrentAccount).FirstOrDefault();

            var model = new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.Format.Invoice2ViewModel
            {
                SerieNumber = $"{invoice.Series}-{invoice.Number:00000000}",
                Date = $"{start:dd-MM-yyyy}",
                AccountingPlan = concept.AccountingPlan.Code,
                CtaCte = currentAccount != null ? currentAccount.Name : concept.CurrentAccount.Name,
                TotalAmount = $"S/. {payments.Sum(x => x.Total)}",
                ClassName = $"[{concept.AccountingPlan.Code}] {concept.AccountingPlan.Name}",
                PayDescription = concept.Description,
                TotaAmountWrite = money.Convert(payments.Sum(x => x.Total).ToString(), true, "SOLES"),
                DateTimeWrite = start.Date.ToString("dddd, dd MMMM yyyy", new CultureInfo("es-PE")),
                UserNameAndLastName = userFullname,
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo.png"),
                ClientName = "BANCO DE LA NACIÓN",
                IsAnulled = false
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 0, Bottom = 0, Left = 0, Right = 0 },
                DocumentTitle = $"Comprobante Pago Banco - {concept.Code}{date}"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/Invoice2.cshtml", model);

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
            var filename = $"{globalSettings.DocumentTitle}.pdf";

            return File(fileByte, "application/pdf", filename);
        }
    }
}
