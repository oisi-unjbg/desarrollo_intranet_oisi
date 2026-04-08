// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Linq;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.ViewModels.BankPayment;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Student.ViewModels.IziPayViewModels;
using Newtonsoft.Json.Serialization;
using System.Net.Http;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using IdentityModel.Client;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Student.ViewModels.PaymentViewModels;
using System.Web;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.SERVICE.Services.EconomicManagement.Implementations;
using Microsoft.VisualBasic;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;
using static AKDEMIC.CORE.Helpers.ConstantHelpers.Configuration;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.ECONOMICMANAGEMENT.ViewModels.ContasoftApiModels;
using Microsoft.Extensions.Caching.Memory;
using System.Net.Http.Headers;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Student.Controllers
{
    [Authorize]
    [Area("Student")]
    [Route("usuario/deudas-pendientes")]
    public class PaymentController : BaseController
    {
        private readonly IInvoiceService _invoiceService;
        private readonly IPaymentService _paymentService;
        private readonly IConceptService _conceptService;
        private readonly IGradeCorrectionService _gradeCorrectionService;
        private readonly IUserProcedureService _userProcedureService;
        private readonly IProcedureService _procedureService;
        private readonly IStudentUserProcedureService _studentUserProcedureService;
        private readonly IStudentService _studentService;

        private readonly IMemoryCache _memoryCache;

        private readonly IConfigurationService _configurationService;
        private readonly AkdemicContext _context;

        public PaymentController(UserManager<ApplicationUser> userManager, IDataTablesService dataTablesService,
            AkdemicContext context,
            IInvoiceService invoiceService,
            IPaymentService paymentService,
            IConceptService conceptService,
            IGradeCorrectionService gradeCorrectionService,
            IUserProcedureService userProcedureService,
            IProcedureService procedureService,
            IStudentUserProcedureService studentUserProcedureService,
            IStudentService studentService,
            IConfigurationService configurationService,
            IMemoryCache memoryCache) : base(userManager, dataTablesService)
        {
            _context = context;
            _invoiceService = invoiceService;
            _paymentService = paymentService;
            _configurationService = configurationService;
            _conceptService = conceptService;
            _gradeCorrectionService = gradeCorrectionService;
            _userProcedureService = userProcedureService;
            _procedureService = procedureService;
            _studentUserProcedureService = studentUserProcedureService;
            _studentService = studentService;
            _memoryCache = memoryCache;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> GetPendingPayments()
        {
            var userId = GetUserId();
            var result = await _paymentService.GetOutstandingDebts(userId);
            return Ok(result);
        }

        [HttpPost("realizar-pago")]
        public async Task<IActionResult> PaymentRequest(Guid[] payments)
        {
            if (payments.Count() == 0)
            {
                ErrorToastMessage(message: "Debe seleccionar por lo menos una deuda");
                return RedirectToAction("Index");
            }
            var user = await _userManager.GetUserAsync(User);

            var dbPayments = await _paymentService.GetdbPayments(payments);

            if (!dbPayments.All(x => x.UserId == user.Id))
            {
                ErrorToastMessage(message: "Las deudas no coinciden con el usuario");
                return RedirectToAction("Index");
            }

            if (dbPayments.Any(x => x.Status != ConstantHelpers.PAYMENT.STATUS.PENDING))
            {
                return RedirectToAction("Index");
            }

            var cardPaymentHeader = new CardPaymentHeader
            {
                UserId = user.Id,
                TotalAmount = dbPayments.Sum(x => x.Total),
                Currency = "PEN",
                Status = ConstantHelpers.IziPay.Status.RUNNING,
            };

            await _context.CardPaymentHeaders.AddAsync(cardPaymentHeader);

            var details = new List<CardPaymentDetail>();
            var detailViewModels = new List<PaymentRequestDetailViewModel>();
            foreach (var item in dbPayments)
            {
                var detail = new CardPaymentDetail
                {
                    PaymentId = item.Id,
                    CardPaymentHeaderId = cardPaymentHeader.Id
                };
                details.Add(detail);

                var viewModel = new PaymentRequestDetailViewModel
                {
                    Description = item.Description,
                    Igv = item.IgvAmount,
                    SubTotal = item.SubTotal,
                    Total = item.Total
                };
                detailViewModels.Add(viewModel);
            }

            await _context.CardPaymentDetails.AddRangeAsync(details);
            await _context.SaveChangesAsync();

            var model = new PaymentRequestViewModel
            {
                HeaderId = cardPaymentHeader.Id,
                Total = cardPaymentHeader.TotalAmount,
                Details = detailViewModels
            };

            model.FormToken = await GetFormToken(cardPaymentHeader.Id.ToString(), Convert.ToInt32(cardPaymentHeader.TotalAmount * 100), cardPaymentHeader.Currency, user.Email);

            return View(model);
        }

        [HttpPost("confirmar-pago")]
        public async Task<IActionResult> PaymentResponse()
        {
            var answer = HttpUtility.HtmlDecode(Request.Form["kr-answer"]);
            var response = JsonConvert.DeserializeObject<IziPayResponseModel>(answer);

            if (response == null || response.OrderStatus != ConstantHelpers.IziPay.Status.PAID)
            {
                ErrorToastMessage("Ocurrió un problema al realizar el pago");
                return RedirectToAction("Index");
            }

            var checkHash = CheckHMACSHA256();
            if (!checkHash)
            {
                ErrorToastMessage("Ocurrió un problema al realizar el pago");
                return RedirectToAction("Index");
            }

            var cardPaymentHeaderId = new Guid(response.OrderDetails.OrderId);
            var cardPaymentHeader = await _context.CardPaymentHeaders.FindAsync(cardPaymentHeaderId);
            if (cardPaymentHeader == null)
            {
                ErrorToastMessage("Ocurrió un problema al realizar el pago");
                return RedirectToAction("Index");
            }

            cardPaymentHeader.Status = response.OrderStatus;
            cardPaymentHeader.CardNumber = response.Transactions.FirstOrDefault().TransactionDetails.CardDetails.Pan;
            cardPaymentHeader.CardBrand = response.Transactions.FirstOrDefault().TransactionDetails.CardDetails.EffectiveBrand;
            cardPaymentHeader.TransactionId = response.Transactions.FirstOrDefault().Uuid;
            cardPaymentHeader.TransactionDate = response.ServerDate.ToUtcDateTime();

            var ticketSeries = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.CONTASOFT_TICKET_SERIES);

            var invoices = await _invoiceService.GetBySerie(ticketSeries);
            var nextNumber = 1;
            if (invoices != null && invoices.Count > 0) nextNumber = invoices.Max(x => x.Number) + 1;

            var invoice = new Invoice
            {
                PettyCashId = null,
                Series = ticketSeries,
                Date = cardPaymentHeader.TransactionDate.Value,
                Number = nextNumber,
                PaymentType = ConstantHelpers.Treasury.Invoice.PaymentType.BANK,
                Canceled = true,
                Voucher = null,
                VoucherDate = null,
                VoucherAmount = 0,
                Comment = string.Empty,
                PdfTemplate = ConstantHelpers.Treasury.Invoice.PdfTemplate.CONTASOFT
            };

            var user = await _userManager.FindByIdAsync(cardPaymentHeader.UserId);

            invoice.UserId = user.Id;
            invoice.Dni = user.Dni ?? user.Document;
            invoice.ClientName = user.FullName;

            await _context.Invoices.AddAsync(invoice);

            cardPaymentHeader.InvoiceId = invoice.Id;

            var payments = await _context.Payments
                .Where(x => x.CardPaymentDetails.Any(y => y.CardPaymentHeaderId == cardPaymentHeader.Id))
                .Include(x => x.Concept)
                .ToListAsync();

            //var payments = await _context.CardPaymentDetails
            //    .Where(x => x.CardPaymentHeaderId == cardPaymentHeader.Id)
            //    .Select(x => x.Payment)
            //    .ToListAsync();

            var invoiceDetails = new List<InvoiceDetail>();
            var incomes = new List<Income>();

            foreach (var item in payments)
            {
                item.InvoiceId = invoice.Id;
                item.PaymentDate = cardPaymentHeader.TransactionDate;
                item.Status = ConstantHelpers.PAYMENT.STATUS.PAID;
                item.OperationType = ConstantHelpers.PAYMENT.OperationType.WEB;

                invoiceDetails.Add(new InvoiceDetail
                {
                    ConceptId = item.ConceptId,
                    Code = item.ConceptId.HasValue ? item.Concept.Code : "",
                    Description = item.Description,
                    InvoiceId = invoice.Id,
                    Quantity = item.Quantity,
                    Total = item.Total,
                    SubTotal = item.SubTotal,
                    IgvAmount = item.IgvAmount,
                    CurrentAccountId = item.CurrentAccountId
                });

                if (item.ConceptId.HasValue)
                {
                    var concept = await _conceptService.GetWithIncludes(item.ConceptId ?? Guid.Empty);
                    if (concept != null)
                    {
                        if (!concept.IsDividedAmount)
                        {
                            //Si no se divide entonces el monto es completo 100%
                            incomes.Add(new Income
                            {
                                PaymentId = item.Id,
                                DependencyId = concept.DependencyId,
                                Date = invoice.Date,
                                Amount = item.Total,
                                Invoice = $"{invoice.Series} - {invoice.Number.ToString().PadLeft(ConstantHelpers.Treasury.Invoice.CORRELATIVE_PADLEFT, '0')}",
                                Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                                Description = $"{item.Description}",
                                CurrentAccountId = item.CurrentAccountId
                            });
                        }
                        else
                        {
                            //Por cada division de concepto creamos un income
                            foreach (var conceptDistributionDetail in concept.ConceptDistribution.ConceptDistributionDetails)
                            {
                                if (conceptDistributionDetail.IsUnit)
                                {
                                    incomes.Add(new Income
                                    {
                                        PaymentId = item.Id,
                                        DependencyId = concept.DependencyId,
                                        Date = invoice.Date,
                                        Amount = item.Total * conceptDistributionDetail.Weight / 100.0M,
                                        Invoice = $"{invoice.Series} - {invoice.Number:00000000}",
                                        Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                                        Description = $"{item.Description}",
                                        CurrentAccountId = item.CurrentAccountId
                                    });
                                }
                                else
                                {
                                    incomes.Add(new Income
                                    {
                                        PaymentId = item.Id,
                                        DependencyId = conceptDistributionDetail.DependencyId.Value,
                                        Date = invoice.Date,
                                        Amount = item.Total * conceptDistributionDetail.Weight / 100.0M,
                                        Invoice = $"{invoice.Series} - {invoice.Number:00000000}",
                                        Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                                        Description = $"{item.Description} ( {concept.ConceptDistribution.Name} )",
                                        CurrentAccountId = item.CurrentAccountId
                                    });
                                }
                            }
                        }
                    }
                }

                if (item.EntityId.HasValue)
                {
                    var gradeCorrection = await _gradeCorrectionService.Get(item.EntityId.Value);
                    if (gradeCorrection != null)
                    {
                        gradeCorrection.ToPay = false;
                        await _gradeCorrectionService.Update(gradeCorrection);
                    }
                }

                if (item.Type == ConstantHelpers.PAYMENT.TYPES.PROCEDURE)
                {
                    var userProcedure = await _userProcedureService.Get(item.EntityId.Value);

                    if (userProcedure != null)
                    {
                        var procedure = await _procedureService.Get(userProcedure.ProcedureId);

                        if (userProcedure.StudentUserProcedureId.HasValue && procedure.Score == ConstantHelpers.PROCEDURES.SCORE.AUTOMATIC)
                        {
                            var studentUserProcedure = await _studentUserProcedureService.Get(userProcedure.StudentUserProcedureId.Value);

                            var result = await _studentService.ExecuteProcedureActivity(User, userProcedure, studentUserProcedure);
                        }

                        if (procedure.Score == ConstantHelpers.PROCEDURES.SCORE.SEMIAUTOMATIC)
                        {
                            if (userProcedure.Status == ConstantHelpers.USER_PROCEDURES.STATUS.PENDING_PAYMENT)
                                userProcedure.Status = ConstantHelpers.USER_PROCEDURES.STATUS.REQUESTED;

                        }
                        else
                        {
                            if (userProcedure.Status == ConstantHelpers.USER_PROCEDURES.STATUS.PENDING_PAYMENT)
                                userProcedure.Status = ConstantHelpers.USER_PROCEDURES.STATUS.FINALIZED;
                        }
                    }

                    item.WasBankPaymentUsed = true;
                }
            }

            invoice.TotalAmount = payments.Sum(x => x.Total);
            invoice.Subtotal = payments.Sum(x => x.SubTotal);
            invoice.Descount = payments.Sum(x => x.Discount);
            invoice.IgvAmount = payments.Sum(x => x.IgvAmount);

            await _context.Incomes.AddRangeAsync(incomes);
            await _context.InvoiceDetails.AddRangeAsync(invoiceDetails);

            await _context.SaveChangesAsync();

            try
            {
                string accessToken;
                if (!_memoryCache.TryGetValue(Helpers.ConstantHelpers.Contasoft.CACHE_KEY, out accessToken))
                    accessToken = await GetContasoftToken();

                var apiModel = new
                {
                    numDocCliente = user.UserName,
                    fecha = invoice.Date.ToLocalDateFormat(),
                    hora = invoice.Date.ToLocalTimeFormat(),
                    serieDoc = invoice.Series,
                    numDoc = invoice.Number.ToString(),
                    detalles = payments
                        .Select(x => new
                        {
                            _idAkdemic = x.Id.ToString(),
                            _idProductoPresentacion = x.Concept.ContasoftConceptId,
                            precio = x.Total,
                            cantidad = x.Quantity
                        })
                        .ToList()
                };

                var apiModelJson = JsonConvert.SerializeObject(apiModel);
                var requestContent = new StringContent(apiModelJson, Encoding.UTF8, "application/json");

                using (var httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                    using (var apiresponse = await httpClient.PostAsync($"{Helpers.ConstantHelpers.Contasoft.API_URL}/api/v5/facturaciones/nuevo-akdemic", requestContent))
                    {
                        if (apiresponse.StatusCode == HttpStatusCode.NotFound
                            || apiresponse.StatusCode == HttpStatusCode.BadRequest)
                        {
                            var content = await apiresponse.Content.ReadAsStringAsync();
                            invoice.Comment = null;
                        }
                        else
                        {
                            var content = await apiresponse.Content.ReadAsStringAsync();
                            //var result = JsonConvert.DeserializeObject<CreateInvoiceResponse>(content);
                            //invoice.Comment = result.Archivo;
                            //var result = JsonConvert.DeserializeObject<string>(content);
                            invoice.Comment = content;
                        }
                    }
                }
            }
            catch (Exception)
            {
                invoice.Comment = null;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Success", new { id = cardPaymentHeader.Id });
        }


        [HttpGet("pago-exitoso")]
        public async Task<IActionResult> Success(Guid id)
        {
            var header = await _context.CardPaymentHeaders
                .Where(x => x.Id == id)
                .Include(x => x.Invoice)
                .FirstOrDefaultAsync();

            if (header == null)
                return RedirectToAction("Index");

            var model = new SuccessViewModel
            {
                Total = header.TotalAmount,
                CreditCard = $"{header.CardBrand} {header.CardNumber}",
                Date = header.TransactionDate.ToLocalDateFormat(),
                Time = header.TransactionDate.ToLocalTimeFormat(),
                TransactionId = header.TransactionId,
                FileLink = header.InvoiceId.HasValue ? header.Invoice.Comment : string.Empty
            };

            return View(model);
        }

        private const string ApiUrl = "https://api.micuentaweb.pe";
        private const string IziPayUser = "69693358";
        //private const string IziPayPassword = "testpassword_z1I7wPIKvzpEecp8xgpFWE9hM0tmptGhdDEUCsBr0nTPe";
        private const string IziPayPassword = "prodpassword_R3kpb5v3IWDiurdTBgyKrs9gz3JrfOpfeVS5gCjBSULyR";
        //private const string IziPayHashKey = "8sRgvHo95NvxzoPkm9q1xiHHYZDhmp8kbzK8Oo24ZxEy0";
        private const string IziPayHashKey = "4WTEpcmOtgUNHbZr6IQr93MMWQhqU96EIZkWLIUKQQTm6";

        private async Task<string> GetFormToken(string orderId, int amount, string currency, string userEmail)
        {
            var apiModel = new CreatePaymentRequestModel
            {
                Amount = amount,
                Currency = currency,
                OrderId = orderId,
                Customer = new CustomerRequestModel
                {
                    Email = userEmail
                }
            };

            var apiModelJson = JsonConvert.SerializeObject(apiModel, new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
                NullValueHandling = NullValueHandling.Ignore // ignore null values
            });

            var requestContent = new StringContent(apiModelJson, Encoding.UTF8, "application/json");

            using (var httpClient = new HttpClient())
            {
                httpClient.SetBasicAuthentication(IziPayUser, IziPayPassword);

                using (var response = await httpClient.PostAsync($"{ApiUrl}/api-payment/V4/Charge/CreatePayment", requestContent))
                {
                    if (response.StatusCode == HttpStatusCode.NotFound)
                        return "Ocurrió un problema con el servicio";

                    var apiResponse = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<CreatePaymentResponseModel>(apiResponse);
                    if (result.Answer == null) return "Ocurrió un problema realizando el pago";

                    return result.Answer.FormToken;
                }
            }
        }

        private bool CheckHMACSHA256()
        {
            var rawAnswer = Request.Form["kr-answer"];
            var rawAnswerHash = Request.Form["kr-hash"];

            var hashKeyByte = new UTF8Encoding().GetBytes(IziPayHashKey);
            var rawAnswerByte = new UTF8Encoding().GetBytes(rawAnswer);
            var calculatedHashByte = new HMACSHA256(hashKeyByte).ComputeHash(rawAnswerByte);
            var calculatedHash = BitConverter.ToString(calculatedHashByte).Replace("-", "").ToLower();

            return calculatedHash == rawAnswerHash;
        }

        private async Task<string> GetContasoftToken()
        {
            var accessToken = string.Empty;

            var authModel = new
            {
                username = Helpers.ConstantHelpers.Contasoft.Credentials.USERNAME,
                contrasena = Helpers.ConstantHelpers.Contasoft.Credentials.PASSWORD,
                anio = Helpers.ConstantHelpers.Contasoft.Credentials.YEAR,
            };

            var apiModelJson = JsonConvert.SerializeObject(authModel);
            var requestContent = new StringContent(apiModelJson, Encoding.UTF8, "application/json");
            using (var httpClient = new HttpClient())
            {
                using (var response = await httpClient.PostAsync($"{Helpers.ConstantHelpers.Contasoft.API_URL}/api/v5/auth/login", requestContent))
                {
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                        //return BadRequest("Ocurrió un problema con el servicio");
                        return string.Empty;

                    var apiResponse = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<AuthResponse>(apiResponse);
                    if (string.IsNullOrEmpty(result.AccessToken))
                        return string.Empty;

                    accessToken = result.AccessToken;

                    _memoryCache.GetOrCreate(Helpers.ConstantHelpers.Contasoft.CACHE_KEY, entry =>
                    {
                        entry.SlidingExpiration = new TimeSpan(0, 30, 0);
                        entry.AbsoluteExpiration = DateTime.UtcNow.AddMinutes(60);
                        return accessToken;
                    });
                }
            }

            return accessToken;
        }
    }
}
