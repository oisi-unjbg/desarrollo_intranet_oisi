using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Postulant.ViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ECONOMICMANAGEMENT.Services.VisaNet;
using AKDEMIC.ECONOMICMANAGEMENT.Services.VisaNet.Models;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Student.Controllers
{
    [Authorize]
    [Area("Student")]
    [Route("deudas")]
    public class DebtController : BaseController
    {
        public IConverter _dinkConverter { get; }
        private IWebHostEnvironment _currentEnvironment { get; set; }
        private readonly IViewRenderService _viewRenderService;
        private readonly IVisaNetPaymentService _visaNetPaymentService;
        private readonly IPaymentService _paymentService;
        private readonly IInvoiceService _invoiceService;
        private readonly AkdemicContext _context;
        public DebtController(
            UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IVisaNetPaymentService visaNetPaymentService,
            IPaymentService paymentService,
            AkdemicContext context,
            IWebHostEnvironment currentEnvironment,
            IInvoiceService invoiceService) : base(userManager , dataTablesService)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _visaNetPaymentService = visaNetPaymentService;
            _paymentService = paymentService;
            _invoiceService = invoiceService;
            _context = context;
            _currentEnvironment = currentEnvironment;
        }

        [HttpGet("pendientes")]
        public IActionResult Outstanding()
        {
            //HttpContext.Session.SetString("pymtns", "verrrrrrrrrrrrrrrrrrrr");
            return View();
        }


        [HttpGet("pendientes/get")]
        public async Task<IActionResult> GetOutstandingDebts()
        {
            var userId = GetUserId();

            var result = await _paymentService.GetOutstandingDebts(userId);

            return Ok(result);
        }

        [HttpPost("visa/confirmacion-de-pago")]
        public async Task<IActionResult> VisaConfirmPayment(Guid[] payments)
        {
            int purchaseNumber = (await _context.CardPaymentHeaders.CountAsync()) + 1;
            var model = new ConfirmationPaymentViewModel
            {
                PurchaseNumber = purchaseNumber,
                Payments = new List<PaymentDetailViewModel>()
            };


            var paymentssss = JsonConvert.SerializeObject(payments);
            HttpContext.Session.SetString("pymtns", paymentssss);

            var totalAmount = 0M;

            var dbPayments = await _paymentService.GetdbPayments(payments);


            foreach (var item in dbPayments)
            {
                totalAmount += item.Total;
                var paymentDetailViewModel = new PaymentDetailViewModel
                {
                    Description = item.Description,
                    Igv = item.IgvAmount,
                    SubTotal = item.SubTotal,
                    Total = item.Total
                };
                model.Payments.Add(paymentDetailViewModel);
            }

            string merchantId = ConstantHelpers.Institution.VisaMerchant[ConstantHelpers.GENERAL.Institution.Value];
            string uriBase;
            string scriptBase;
            string visaCredentials;
            if (_currentEnvironment.IsDevelopment())
            {
                //Desarrollo
                uriBase = ConstantHelpers.VISA.API[ConstantHelpers.VISA.DEVELOPMENT];
                scriptBase = ConstantHelpers.VISA.SCRIPT[ConstantHelpers.VISA.DEVELOPMENT];
                visaCredentials = ConstantHelpers.Institution.VisaTestCredentials[ConstantHelpers.GENERAL.Institution.Value];
            }
            else
            {
                //Produccion
                uriBase = ConstantHelpers.VISA.API[ConstantHelpers.VISA.PRODUCTION];
                scriptBase = ConstantHelpers.VISA.SCRIPT[ConstantHelpers.VISA.PRODUCTION];
                visaCredentials = ConstantHelpers.Institution.VisaCredentials[ConstantHelpers.GENERAL.Institution.Value];
                //uriBase = ConstantHelpers.VISA.API[ConstantHelpers.VISA.DEVELOPMENT];
                //scriptBase = ConstantHelpers.VISA.SCRIPT[ConstantHelpers.VISA.DEVELOPMENT];
                //visaCredentials = ConstantHelpers.Institution.VisaTestCredentials[ConstantHelpers.GENERAL.Institution.Value];
            }


            var token = await _visaNetPaymentService.GetSecurityToken($"{totalAmount:F}", merchantId, uriBase, visaCredentials);
            HttpContext.Session.SetString("mainTok", token.MainKey);

            var utcNow = DateTime.UtcNow;
            var expirationDateUtc = DateTimeOffset.FromUnixTimeMilliseconds(long.Parse(token.ExpirationTime));
            var expirationMinutes = (int)expirationDateUtc.Subtract(utcNow).TotalMinutes;


            ViewBag.GeneratedToken = token.SessionKey;
            ViewBag.ExpirationTime = expirationMinutes;
            ViewBag.TotalAmount = totalAmount;
            ViewBag.PurchaseNumber = purchaseNumber;
            ViewBag.MerchantId = merchantId;
            ViewBag.ScriptBase = scriptBase;
            HttpContext.Session.SetString("purchaseNumber", $"{purchaseNumber}");

            var userId = _userManager.GetUserId(User);
            var cardPaymentHeader = new CardPaymentHeader
            {
                //PurchaseNumber = purchaseNumber,
                TotalAmount = totalAmount,
                //State = ConstantHelpers.VISA.States.NotConfirmed,
                UserId = userId
            };

            await _context.CardPaymentHeaders.AddAsync(cardPaymentHeader);
            await _context.SaveChangesAsync();

            return View(model);
        }

        [HttpPost("consolidado-de-pago")]
        public async Task<IActionResult> EndPayment(string transactionToken)
        {
            var userId = _userManager.GetUserId(User);
            var UtcNow = DateTime.UtcNow;
            var gPayments = JsonConvert.DeserializeObject<Guid[]>(HttpContext.Session.GetString("pymtns"));

            var totalAmount = 0M;

            var dbPayments = await _paymentService.GetdbPayments(gPayments);

            string merchantId = ConstantHelpers.Institution.VisaMerchant[ConstantHelpers.GENERAL.Institution.Value];
            string uriBase;
            if (_currentEnvironment.IsDevelopment())
            {
                //Desarrollo
                uriBase = ConstantHelpers.VISA.API[ConstantHelpers.VISA.DEVELOPMENT];
            }
            else
            {
                //Produccion
                //uriBase = ConstantHelpers.VISA.API[ConstantHelpers.VISA.PRODUCTION];
                uriBase = ConstantHelpers.VISA.API[ConstantHelpers.VISA.DEVELOPMENT];
            }

            foreach (var item in dbPayments)
            {
                totalAmount += item.Total;
            }
            int purchaseNumber = int.Parse(HttpContext.Session.GetString("purchaseNumber"));
            //TODO estado no pagado traer
            var cardPaymentHeader = await _context.CardPaymentHeaders
                    //.Where(x => x.PurchaseNumber == purchaseNumber && x.UserId == userId && x.State == ConstantHelpers.VISA.States.NotConfirmed)
                    .FirstOrDefaultAsync();

            if (cardPaymentHeader == null)
            {
                return Redirect("/deudas/pendientes");
            }

            var response = await _visaNetPaymentService.SendVisaBill(HttpContext.Session.GetString("mainTok"), $"{totalAmount:F}", transactionToken, purchaseNumber, merchantId, uriBase);

            var model = new Postulant.ViewModels.EndPaymentViewModel
            {
                ActionDescription = "",
                OperationStatus = "",
                NumberOfOperation = 0,
                CreditDebitCardNumber = "",
                Currency = "",
                DateOfPayment = UtcNow,
                TotalAmount = 0,
                ProductDescription = ""
            };
            //Si es correcto
            if (response.Succesful)
            {
                //TODO Actualizar estado
                //cardPaymentHeader.State = ConstantHelpers.VISA.States.Confirmed;

                foreach (var item in dbPayments)
                {
                    item.Status = ConstantHelpers.PAYMENT.STATUS.PAID;
                    item.OperationType = ConstantHelpers.PAYMENT.OperationType.WEB;
                    item.PaymentDate = DateTime.UtcNow;

                    var detail = new CardPaymentDetail
                    {
                        PaymentId = item.Id,
                        CardPaymentHeaderId = cardPaymentHeader.Id
                    };
                    await _context.CardPaymentDetails.AddAsync(detail);
                }

                try
                {
                    var data = JsonConvert.DeserializeObject<VisaSuccessfullResponseModel>(response.Response);

                    model.ActionDescription = data.DataMap.ACTION_DESCRIPTION;
                    model.OperationStatus = data.DataMap.STATUS;
                    model.NumberOfOperation = int.Parse(data.Order.purchaseNumber);
                    model.CreditDebitCardNumber = data.DataMap.CARD;
                    model.Currency = data.Order.currency;
                    model.DateOfPayment = UtcNow;
                    model.TotalAmount = totalAmount;
                    model.ProductDescription = "Pagos Múltiples";

                    cardPaymentHeader.Currency = data.Order.currency;
                    //cardPaymentHeader.PurchaseNumber = int.Parse(data.Order.purchaseNumber);
                    //cardPaymentHeader.TraceNumber = data.DataMap.TRACE_NUMBER;
                    //cardPaymentHeader.TokenId = data.Order.tokenId;
                    cardPaymentHeader.TransactionId = data.DataMap.TRANSACTION_ID;

                    return View(model);
                }
                catch (Exception e)
                {
                    model.ActionDescription = "No se ha podido mostrar los campos";
                    return View(model);
                }
                finally
                {
                    await _context.SaveChangesAsync();
                }

            }
            else
            {
                var errorModel = new ErrorPaymentViewModel();
                try
                {

                    var data = JsonConvert.DeserializeObject<VisaErrorReponseModel>(response.Response);

                    errorModel.ActionDescription = data.Data.ACTION_DESCRIPTION;
                    errorModel.Brand = data.Data.BRAND;
                    errorModel.Card = data.Data.CARD;
                    errorModel.TotalAmount = decimal.Parse(data.Data.AMOUNT);
                    errorModel.EciCode = data.Data.ECI;
                    errorModel.EciDescription = data.Data.ECI_DESCRIPTION;
                    errorModel.TraceNumber = data.Data.TRACE_NUMBER;
                    errorModel.NumberOfOperation = purchaseNumber;
                    errorModel.ProductDescription = string.Join("; ", dbPayments.Select(x => x.Description).ToList());

                    return View("/Areas/Student/Views/Debt/ErrorPayment.cshtml", errorModel);

                }
                catch (Exception e)
                {
                    model.ActionDescription = "No se ha obtenido respuesta de VisaNET";
                    return View("/Areas/Student/Views/Debt/ErrorPayment.cshtml", errorModel);
                }
            }
        }





        [HttpGet("pagadas")]
        public IActionResult Payed()
        {
            return View();
        }

        [HttpGet("pagadas/datatable/get")]
        public async Task<IActionResult> GetPayedDatatable(string searchValue)
        {
            var userId = GetUserId();
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _paymentService.GetPaymentByUserDatatable(sentParameters, userId, ConstantHelpers.PAYMENT.STATUS.PAID, searchValue);
            return Ok(result);
        }

        [HttpGet("pagadas/{id}/detalle")]
        public async Task<IActionResult> PayedDebtDetail(Guid id)
        {
            var result = await _paymentService.GetPayedDebtDetail(id);
            return Ok(result);
        }







        [HttpGet("recibo/imprimir")]
        public async Task<IActionResult> GeneratePdf(Guid id)
        {
            var invoice = (await _invoiceService.GetInvoiceList(id))
                .Select(i => new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.InvoiceViewModel
                {
                    Number = $"{i.Series} - {i.Number:00000000}",
                    FullName = i.ClientName,
                    TotalAmount = i.TotalAmount,
                    Date = $"{i.Date:dd/MM/yyyy}"
                }).First();

            invoice.Details = (await _paymentService.GetInvoiceDetailList(id))
             .Select(x => new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.InvoiceDetailViewModel
             {
                 Concept = x.Description,
                 Amount = x.Total
             }).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A5,
                Margins = new DinkToPdf.MarginSettings { Top = 0, Bottom = 0, Left = 0, Right = 0 },
                DocumentTitle = $"Recibo Nro {invoice.Number}"
            };


            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/Invoice.cshtml", invoice);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                //HeaderSettings = { FontName = "Arial", FontSize = 9, Right = "Page [page] of [toPage]", Line = true },
                //FooterSettings = { FontName = "Arial", FontSize = 9, Line = true, Center = "Report Feeder" }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            return File(fileByte, "application/pdf", $"Recibo Nro {invoice.Number}.pdf");
        }
    }
}
