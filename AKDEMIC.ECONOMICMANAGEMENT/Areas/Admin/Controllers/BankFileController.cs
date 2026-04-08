using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.BankFileViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Extensions;
using AKDEMIC.ECONOMICMANAGEMENT.Hubs;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Payroll;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.ENTITIES.Models.Portal;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PaymentViewModel;
using System.Net.Http;
using Newtonsoft.Json;
using AKDEMIC.ECONOMICMANAGEMENT.ViewModels.ApiModels;
using System.Text;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{
    //[AllowAnonymous]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.BANK_COLLECTION)]
    [Area("Admin")]
    [Route("admin/carga-banco")]
    public class BankFileController : BaseController
    {
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly AppCustomSettings _appConfig;
        private readonly IConceptService _conceptService;
        private readonly IUserService _userService;
        private readonly IUserProcedureService _userProcedureService;
        private readonly IProcedureService _procedureService;
        private readonly ICareerEnrollmentShiftService _careerEnrollmentShiftService;
        private readonly IPaymentService _paymentService;
        private readonly IIncomeService _incomeService;
        private readonly IStudentUserProcedureService _studentUserProcedureService;
        private readonly IEnrollmentTurnService _enrollmentTurnService;
        private readonly IConfigurationService _configurationService;
        private readonly ICurrentAccountService _currentAccountService;
        private readonly IHubContext<ProgressHub> _progressHubContext;
        private readonly IBankTemporalPaymentService _bankTemporalPaymentService;
        private readonly IEntityLoadFormatService _entityLoadFormatService;
        private readonly IStudentService _studentService;
        private readonly IExternalUserService _externalUserService;
        private readonly ITermService _termService;

        private readonly AkdemicContext _context;

        //public static int Progress;

        [TempData]
        public int Progress { get; set; } = 0;

        public BankFileController(AkdemicContext context, UserManager<ApplicationUser> userManager,
            IConceptService conceptService, IConverter dinkConverter, IViewRenderService viewRenderService,
            IOptions<AppCustomSettings> optionsAccessor, IBankTemporalPaymentService bankTemporalPaymentService,
            IHubContext<ProgressHub> progressHubContext,
            IUserService userService,
            IUserProcedureService userProcedureService,
            IProcedureService procedureService,
            ICareerEnrollmentShiftService careerEnrollmentShiftService,
            IPaymentService paymentService, IIncomeService incomeService,
            IStudentUserProcedureService studentUserProcedureService,
            IEnrollmentTurnService enrollmentTurnService,
            IConfigurationService configurationService, IEntityLoadFormatService entityLoadFormatService,
            IExternalUserService externalUserService, ITermService termService,
            IWebHostEnvironment hostingEnvironment, ICurrentAccountService currentAccountService, IStudentService studentService) : base(userManager)
        {
            _hostingEnvironment = hostingEnvironment;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _conceptService = conceptService;
            _userService = userService;
            _userProcedureService = userProcedureService;
            _procedureService = procedureService;
            _careerEnrollmentShiftService = careerEnrollmentShiftService;
            _paymentService = paymentService;
            _incomeService = incomeService;
            _studentUserProcedureService = studentUserProcedureService;
            _enrollmentTurnService = enrollmentTurnService;
            _configurationService = configurationService;
            _entityLoadFormatService = entityLoadFormatService;
            if (optionsAccessor == null) throw new ArgumentNullException(nameof(optionsAccessor));
            _appConfig = optionsAccessor.Value;
            _currentAccountService = currentAccountService;
            _progressHubContext = progressHubContext;
            _bankTemporalPaymentService = bankTemporalPaymentService;
            _studentService = studentService;
            _externalUserService = externalUserService;
            _context = context;
            _termService = termService;
        }
        /// <summary>
        /// Vista inicial de la carga de archivos de banco
        /// </summary>
        /// <returns>Vista inicial</returns>
        public async Task<IActionResult> Index()
        {
            //var lastBankBatchDate = await _paymentService.GetLastBankBatchDate();
            var date = "";
            //if (lastBankBatchDate.HasValue) date = $"Última fecha: {GetStringDatetimeRange(lastBankBatchDate.Value.ToDefaultTimeZone().Date, lastBankBatchDate.Value.ToDefaultTimeZone().Date)}";

            ViewData["LastDate"] = date;
            return View();
        }

        [HttpGet("ultima-fecha")]
        public async Task<IActionResult> GetLastDate(Guid formatId)
        {
            var lastBankBatchDate = await _paymentService.GetLastBankBatchDate(formatId);
            var date = "";
            if (lastBankBatchDate.HasValue) date = $"Última fecha: {GetStringDatetimeRange(lastBankBatchDate.Value.ToDefaultTimeZone().Date, lastBankBatchDate.Value.ToDefaultTimeZone().Date)}";

            return Ok(date);
        }

        /// <summary>
        /// Método que retorna el avance de la carga de archivos en tiempo real al usuario
        /// </summary>
        /// <returns>Texto con el % avanzado</returns>
        [HttpPost("progreso")]
        public ActionResult GetProgressBarStatus()
        {
            var data = TempData.Peek("Progress");

            if (data != null)
            {
                var progress = (int)TempData.Peek("Progress");
                return this.Content(progress.ToString());
            }
            else return this.Content("0");
        }
        /// <summary>
        /// Método para cargar la lista de documentos del banco y verificar cuales son válidos
        /// </summary>
        /// <param name="clientId">Id único de la transacción del usuario</param>
        /// <param name="files">LLista de archivos</param>
        /// <returns>Objeto con la lista de pagos cargados, inválidos y errores adicionales</returns>
        [HttpPost("cargar/{clientId}")]
        public async Task<IActionResult> LoadBatch(string clientId, List<IFormFile> files, Guid formatId)
        {
            Progress = 0;
            //var userid = _userManager.GetUserId(User);
            //await _progressHubContext.Clients.User(userid).SendAsync("initProgressBar", Progress);
            await _progressHubContext.Clients.Client(clientId).SendAsync("initProgressBar", Progress);
            //await _progressHubContext.Clients.All.SendAsync("initProgressBar", Progress);

            //if (ConstantHelpers.GENERAL.DATABASES.DATABASE == ConstantHelpers.DATABASES.SQL) await _bankTemporalPaymentService.BatchDeleteAsync();
            //else 
            await _bankTemporalPaymentService.DeleteAll();

            //var result = await this.GetFunction<BankFileController, LoadBatchViewModel>(_appConfig.PaymentMethod, files, clientId);
            var result = await LoadBatchMethodStandard(files, clientId, formatId);

            var pagedList = result.ValidPayments;
            var filterRecords = result.ValidPayments.Count;
            var data1 = GetDataTablePaginationObject(filterRecords, pagedList);

            var error = "";
            if (result.ProcessedDates.Any())
            {
                error = "Fechas procesadas anteriormente: " + Environment.NewLine;
                foreach (var item in result.ProcessedDates.OrderBy(x => x.Date).ToList())
                {
                    error = error + $"- {item:dd/MM/yyyy}{Environment.NewLine}";
                }
            }

            if (result.InvalidExcelFormat)
            {
                error = "Formato Excel inválido. Solo se admite .xlsx " + Environment.NewLine;
            }

            if (result.ValidPayments.Count == 0 && result.InvalidPayments.Count == 0)
            {
                error = "No se encontraron pagos a procesar en los archivos " + Environment.NewLine;
            }

            var data2 = GetDataTablePaginationObject(result.InvalidPayments.Count, result.InvalidPayments);

            var data = new
            {
                error = error,
                item1 = data1,
                item2 = data2
            };

            Progress = 100;

            //ProgressHub.SendMessage("initializing and preparing", Progress);
            await _progressHubContext.Clients.Client(clientId).SendAsync("completed", Progress);

            return Ok(data);
        }
        /// <summary>
        /// Método para procesar los documentos previamente validados
        /// </summary>
        /// <returns>Link al reporte de documentos cargados</returns>
        [HttpPost("procesar")]
        public async Task<IActionResult> ProcessBatch()
        {
            var payments = new List<Payment>();
            var incomes = new List<Income>();
            var paymentsToValidate = new List<PaymentToValidate>();

            var temporalPayments = await _bankTemporalPaymentService.GetAll();
            if (temporalPayments.Count() == 0) return BadRequest("No hay pagos por procesar");

            //var externalUsers = await _context.ExternalUsers
            //    .Select(x => new
            //    {
            //        x.Id,
            //        x.DocumentNumber
            //    }).ToListAsync();

            var formatId = temporalPayments.FirstOrDefault().EntityLoadFormatId;
            var format = await _entityLoadFormatService.Get(formatId.Value);

            var documents = temporalPayments.Where(x => x.IsValid
            || (!x.IsValid && !x.ConceptId.HasValue && string.IsNullOrEmpty(x.UserId))).ToList();

            var dummieConceptIdText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.BANK_FILE_DUMMIE_CONCEPT);
            if (documents.Any(x => !x.IsValid) && string.IsNullOrEmpty(dummieConceptIdText))
                return BadRequest("No existe un concepto para asociar los pagos inválidos");

            var dummieConceptId = Guid.Empty;
            if (!string.IsNullOrEmpty(dummieConceptIdText))
                dummieConceptId = Guid.Parse(dummieConceptIdText);

            if (format.IsPostgraduateFormat)
            {
                if (documents.Count > 0)
                {
                    var transactionConceptId = format.TransactionConceptId;
                    var institutionTransactionConceptFee = format.TransactionFee;

                    var enrollmentPaymentMethod = int.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));
                    var feeTotalAmount = institutionTransactionConceptFee;
                    var feeSubtotalAmount = feeTotalAmount;

                    var concepts = await _conceptService.GetAllWithIncludes();
                    var enrollmentConcepts = await _conceptService.GetEnrollmentRelatedConcepts();
                    var enrollmentConceptsHash = enrollmentConcepts.Select(x => x.Id).ToHashSet();
                    var term = await _termService.GetActiveTerm();

                    if (transactionConceptId.HasValue && transactionConceptId != Guid.Empty
                        && !concepts.Any(x => x.Id == transactionConceptId))
                        return BadRequest("Concepto relacionado al pago por transacción no encontrado. Revisar configuración.");


                    var allPendingPayments = new List<PaymentModel>();

                    using (var httpClient = new HttpClient())
                    {
                        using (var response = await httpClient.GetAsync($"{Helpers.ConstantHelpers.Postgrade.ApiUrl}/api/PaymentApi/deudas-pendientes"))
                        {
                            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                                return BadRequest("Ocurrió un problema al usar el servicio");

                            var apiResponse = await response.Content.ReadAsStringAsync();
                            allPendingPayments = JsonConvert.DeserializeObject<List<PaymentModel>>(apiResponse);
                        }
                    }

                    foreach (var item in documents)
                    {
                        var concept = concepts.FirstOrDefault(x => x.Id == item.ConceptId);
                        if (!item.ConceptId.HasValue)
                            concept = concepts.FirstOrDefault(x => x.Id == dummieConceptId);

                        var date = DateTime.ParseExact(item.Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                        if (item.Time != null)
                        {
                            var time = TimeSpan.ParseExact(item.Time, "hhmmss", CultureInfo.InvariantCulture);
                            date = date.Add(time);
                        }

                        date = date.ToUtcDateTime();

                        var total = item.Amount - feeTotalAmount;
                        var subtotal = total;
                        var igvAmount = 0.0M;

                        if (concept.IsTaxed)
                        {
                            subtotal = total / (1.00M + ConstantHelpers.Treasury.IGV);
                            igvAmount = total - subtotal;
                        }

                        Payment payment = null;

                        if (allPendingPayments.Any(y => y.Username == item.UserCode && y.ConceptId == concept.Id && y.Total == total))
                        {
                            //PAGAR DEUDA EXISTENTE EN POSGRADO
                            var pendingPayment = allPendingPayments
                                .Where(x => x.Username == item.UserCode && x.ConceptId == concept.Id && x.Total == total)
                                .OrderByDescending(x => x.IssueDate)
                                .FirstOrDefault();

                            var paymentPost = new PaymentPostModel
                            {
                                BankAgentCode = item.BankAgentCode,
                                BankCashierCode = item.BankCashierCode,
                                BankCondition = item.BankCondition,
                                ConceptId = concept.Id,
                                EntityId = payment.Id,
                                Date = date,
                                Description = item.Description,
                                IgvAmount = payment.IgvAmount,
                                SubTotal = payment.SubTotal,
                                Total = payment.Total,
                                Quantity = payment.Quantity,
                                OperationCodeB = item.SecuenceCode,
                                UserName = item.UserCode
                            };

                            var apiModel = new PayDebtModel
                            {
                                Id = pendingPayment.Id,
                                Observation = $"{item.SecuenceCode}, RECIBO {item.SecuenceCode} FECHA {date.ToLocalDateFormat()}",
                                PaymentDate = date,
                                Receipt = item.SecuenceCode
                            };

                            var apiModelJson = JsonConvert.SerializeObject(apiModel);
                            var requestContent = new StringContent(apiModelJson, Encoding.UTF8, "application/json");


                            using (var httpClient = new HttpClient())
                            {
                                using (var response = await httpClient.PutAsync($"{Helpers.ConstantHelpers.Postgrade.ApiUrl}/api/PaymentApi/pagar-deuda", requestContent))
                                //using (var response = await httpClient.PutAsync($"{Helpers.ConstantHelpers.Postgrade.ApiUrl}/api/PaymentApi/pagar-deuda/{pendingPayment.Id}", requestContent))
                                {
                                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                                        return BadRequest("Ocurrió un problema con el servicio");

                                    var apiResponse = await response.Content.ReadAsStringAsync();
                                    var result = JsonConvert.DeserializeObject<ResultModel>(apiResponse);
                                    if (!result.Result) return BadRequest("Ocurrió un problema realizando el pago");
                                }
                            }

                            payment = new Payment
                            {
                                Id = Guid.NewGuid(),
                                Description = concept.Description,
                                Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT,
                                Discount = 0.00M,
                                EntityId = concept.Id,
                                ConceptId = concept.Id,
                                InvoiceId = null,
                                IssueDate = date,
                                PaymentDate = date,
                                SubTotal = subtotal,
                                IgvAmount = igvAmount,
                                Total = total,
                                LateCharge = 0.00M,
                                Quantity = 1,
                                Status = CORE.Helpers.ConstantHelpers.PAYMENT.STATUS.PAID,
                                OperationType = ConstantHelpers.PAYMENT.OperationType.BANK,
                                IsBankPayment = true,
                                OperationCodeB = item.SecuenceCode,
                                CurrentAccountId = item.CurrentAccountId,
                                BankAgentCode = item.BankAgentCode,
                                BankCashierCode = item.BankCashierCode,
                                BankCondition = item.BankCondition,
                                TermId = term != null ? term.Id : (Guid?)null,
                                EntityLoadFormatId = item.EntityLoadFormatId,
                                ExternalUserId = item.ExternalUserId,
                                WasBankPaymentUsed = true
                            };
                        }
                        //else if (enrollmentPaymentMethod == 2 && enrollmentConceptsHash.Contains(concept.Id) && allPendingPayments.Any(y => y.UserId == item.UserId && y.ConceptId == concept.Id))
                        else
                        {
                            var paymentToValidate = new PaymentToValidate
                            {
                                Amount = item.Amount,
                                BankAgentCode = item.BankAgentCode,
                                BankCashierCode = item.BankCashierCode,
                                BankCondition = item.BankCondition,
                                Code = item.Code,
                                ConceptId = item.ConceptId,
                                CurrentAccountId = item.CurrentAccountId,
                                Date = date,
                                Description = item.Description,
                                SecuenceCode = item.SecuenceCode,
                                EntityLoadFormatId = item.EntityLoadFormatId,
                                ExternalUserId = item.ExternalUserId
                            };

                            paymentsToValidate.Add(paymentToValidate);
                        }
                        //else
                        //{
                        //    //GENERAR DEUDA PAGADA EN POSGRADO
                        //    var model = new PaymentPostModel
                        //    {
                        //        BankAgentCode = item.BankAgentCode,
                        //        BankCashierCode = item.BankCashierCode,
                        //        BankCondition = item.BankCondition,
                        //        ConceptId = concept.Id,
                        //        EntityId = payment.Id,
                        //        Date = date,
                        //        Description = item.Description,
                        //        IgvAmount = payment.IgvAmount,
                        //        SubTotal = payment.SubTotal,
                        //        Total = payment.Total,
                        //        Quantity = payment.Quantity,
                        //        OperationCodeB = item.SecuenceCode,
                        //        UserName = item.UserCode,
                        //        CurrentAccount = item.CurrentAccountName
                        //    };

                        //    var modelJson = JsonConvert.SerializeObject(model);
                        //    var requestContent = new StringContent(modelJson, Encoding.UTF8, "application/json");
                        //    using (var httpClient = new HttpClient())
                        //    {
                        //        using (var response = await httpClient.PostAsync($"{PostgraduateApiUrl}/api/PaymentApi/registrar/pago", requestContent))
                        //        {
                        //            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                        //                return BadRequest("Ocurrió un problema con el servicio");

                        //            var apiResponse = await response.Content.ReadAsStringAsync();
                        //            var result = JsonConvert.DeserializeObject<ResultModel>(apiResponse);
                        //            if (!result.Result) return BadRequest("Ocurrió un problema realizando el pago");
                        //        }
                        //    }
                        //}

                        if (payment != null)
                        {
                            if (!concept.IsDividedAmount)
                            {
                                //Si no se divide entonces el monto es completo 100%
                                incomes.Add(new Income
                                {
                                    Payment = payment,
                                    DependencyId = concept.DependencyId,
                                    Date = date,
                                    Amount = total,
                                    Invoice = item.SecuenceCode,
                                    Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                                    Description = concept.Description,
                                    IsBankPayment = true,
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
                                            Payment = payment,
                                            DependencyId = concept.DependencyId,
                                            Date = date,
                                            Amount = total * conceptDistributionDetail.Weight / 100.0M,
                                            Invoice = item.SecuenceCode,
                                            Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                            Description = $"{concept.Description}",
                                            IsBankPayment = true,
                                            CurrentAccountId = item.CurrentAccountId
                                        });
                                    }
                                    else
                                    {
                                        incomes.Add(new Income
                                        {
                                            Payment = payment,
                                            DependencyId = conceptDistributionDetail.DependencyId.Value,
                                            Date = date,
                                            Amount = total * conceptDistributionDetail.Weight / 100.0M,
                                            Invoice = item.SecuenceCode,
                                            Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                            Description = $"{concept.Description} ( {concept.ConceptDistribution.Name} )",
                                            IsBankPayment = true,
                                            CurrentAccountId = item.CurrentAccountId
                                        });
                                    }
                                }
                            }

                            payments.Add(payment);
                        }
                    }

                    if (transactionConceptId.HasValue && transactionConceptId != Guid.Empty)
                    {
                        var transactionConcept = concepts.FirstOrDefault(x => x.Id == transactionConceptId);

                        var documentsProcessed = payments
                            .Select(x => new
                            {
                                Date = x.PaymentDate.ToLocalDateFormat(),
                                x.Total
                            }).ToList();

                        var days = documentsProcessed
                            .GroupBy(x => x.Date)
                            .Select(x => new
                            {
                                Date = x.Key,
                                Count = x.Count()
                            }).ToList();

                        foreach (var item in days)
                        {
                            var date = DateTime.ParseExact(item.Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                            date = date.ToUtcDateTime();

                            var total = feeTotalAmount * item.Count;
                            var subtotal = feeSubtotalAmount * item.Count;
                            var igvAmount = total - subtotal;

                            var payment = new Payment
                            {
                                Description = transactionConcept.Description,
                                Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT,
                                Discount = 0.00M,
                                EntityId = transactionConcept.Id,
                                ConceptId = transactionConcept.Id,
                                InvoiceId = null,
                                IssueDate = date,
                                PaymentDate = date,
                                SubTotal = subtotal,
                                IgvAmount = igvAmount,
                                Total = total,
                                LateCharge = 0.00M,
                                Quantity = 1,
                                Status = CORE.Helpers.ConstantHelpers.PAYMENT.STATUS.PAID,
                                OperationType = ConstantHelpers.PAYMENT.OperationType.BANK,
                                IsBankPayment = true,
                                CurrentAccountId = transactionConcept.CurrentAccountId,
                                TermId = term != null ? term.Id : (Guid?)null,
                                EntityLoadFormatId = formatId
                            };
                            payments.Add(payment);

                            if (!transactionConcept.IsDividedAmount)
                            {
                                //Si no se divide entonces el monto es completo 100%
                                incomes.Add(new Income
                                {
                                    Payment = payment,
                                    DependencyId = transactionConcept.DependencyId,
                                    Date = DateTime.UtcNow,
                                    Amount = total,
                                    Invoice = $"BATCH",
                                    Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                                    Description = transactionConcept.Description,
                                    CurrentAccountId = transactionConcept.CurrentAccountId,
                                    IsBankPayment = true
                                });
                            }
                            else
                            {
                                //Por cada division de concepto creamos un income
                                foreach (var conceptDistributionDetail in transactionConcept.ConceptDistribution.ConceptDistributionDetails)
                                {
                                    if (conceptDistributionDetail.IsUnit)
                                    {
                                        incomes.Add(new Income
                                        {
                                            Payment = payment,
                                            DependencyId = transactionConcept.DependencyId,
                                            Date = DateTime.UtcNow,
                                            Amount = total * conceptDistributionDetail.Weight / 100.0M,
                                            Invoice = $"BATCH",
                                            Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                            Description = $"{transactionConcept.Description}",
                                            CurrentAccountId = transactionConcept.CurrentAccountId,
                                            IsBankPayment = true
                                        });
                                    }
                                    else
                                    {
                                        incomes.Add(new Income
                                        {
                                            Payment = payment,
                                            DependencyId = conceptDistributionDetail.DependencyId.Value,
                                            Date = DateTime.UtcNow,
                                            Amount = total * conceptDistributionDetail.Weight / 100.0M,
                                            Invoice = $"BATCH",
                                            Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                            Description = $"{transactionConcept.Description} ( {transactionConcept.ConceptDistribution.Name} )",
                                            CurrentAccountId = transactionConcept.CurrentAccountId,
                                            IsBankPayment = true
                                        });
                                    }
                                }
                            }
                        }
                    }
                }

                //var invalidPayments = temporalPayments.Where(x => !x.IsValid && !x.ConceptId.HasValue && x.ExternalUserId.HasValue).ToList();

                //foreach (var item in invalidPayments)
                //{
                //    var date = DateTime.ParseExact(item.Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                //    if (!string.IsNullOrEmpty(item.Time))
                //    {
                //        var time = TimeSpan.ParseExact(item.Time, "hhmmss", CultureInfo.InvariantCulture);
                //        date = date.Add(time);
                //    }
                //    date = date.ToUtcDateTime();

                //    //GENERAR PAGO A VALIDAR EN POSGRADO
                //    //var paymentToValidate = new PaymentToValidateModel
                //    //{
                //    //    BankAgentCode = item.BankAgentCode,
                //    //    BankCashierCode = item.BankCashierCode,
                //    //    BankCondition = item.BankCondition,
                //    //    SecuenceCode = item.SecuenceCode,
                //    //    Date = date,
                //    //    Code = item.Code,
                //    //    Description = item.Description,
                //    //    Amount = item.Amount,
                //    //    ConceptId = item.ConceptId,
                //    //    UserName = item.UserCode
                //    //};

                //    //var modelJson = JsonConvert.SerializeObject(paymentToValidate);
                //    //var requestContent = new StringContent(modelJson, Encoding.UTF8, "application/json");
                //    //using (var httpClient = new HttpClient())
                //    //{
                //    //    using (var response = await httpClient.PostAsync($"{PostgraduateApiUrl}/api/PaymentApi/registrar/por-validar", requestContent))
                //    //    {
                //    //        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                //    //            return BadRequest("Ocurrió un problema con el servicio");

                //    //        var apiResponse = await response.Content.ReadAsStringAsync();
                //    //        var result = JsonConvert.DeserializeObject<ResultModel>(apiResponse);
                //    //        if (!result.Result) return BadRequest("Ocurrió un problema realizando el pago");
                //    //    }
                //    //}

                //    var payment = new PaymentToValidate
                //    {
                //        Amount = item.Amount,
                //        BankAgentCode = item.BankAgentCode,
                //        BankCashierCode = item.BankCashierCode,
                //        BankCondition = item.BankCondition,
                //        Code = item.Code,
                //        //Concept = item.Concept,
                //        ConceptId = item.ConceptId,
                //        CurrentAccountId = item.CurrentAccountId,
                //        Date = date,
                //        Description = item.Description,
                //        SecuenceCode = item.SecuenceCode,
                //        EntityLoadFormatId = item.EntityLoadFormatId,
                //        ExternalUserId = item.ExternalUserId
                //    };

                //    paymentsToValidate.Add(payment);
                //}

                if (documents.Count == 0/* && invalidPayments.Count == 0*/)
                    return BadRequest("No hay documentos válidos por procesar");

                await _paymentService.AddRangeAsync(payments);
                await _context.PaymentToValidates.AddRangeAsync(paymentsToValidate);
                await _incomeService.InsertRange(incomes);
            }
            else
            {
                var transactionConceptId = format.TransactionConceptId;
                var institutionTransactionConceptFee = format.TransactionFee;
                var feeTotalAmount = institutionTransactionConceptFee;
                //var feeSubtotalAmount = feeTotalAmount;
                //var feeIgvAmount = 0.0M;

                var concepts = await _conceptService.GetAllWithIncludes();
                var term = await _termService.GetActiveTerm();

                if (transactionConceptId.HasValue && transactionConceptId != Guid.Empty
                    && !concepts.Any(x => x.Id == transactionConceptId))
                    return BadRequest("Concepto relacionado al pago por transacción no encontrado. Revisar configuración.");

                if (documents.Count > 0)
                {
                    var enrollmentPaymentMethod = int.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));
                    var enrollmentConcepts = await _conceptService.GetEnrollmentRelatedConcepts();
                    var enrollmentConceptsHash = enrollmentConcepts.Select(x => x.Id).ToHashSet();

                    //if (transactionConceptId.HasValue && transactionConceptId != Guid.Empty)
                    //{
                    //    var transactionConcept = concepts.FirstOrDefault(x => x.Id == transactionConceptId);
                    //    feeTotalAmount += transactionConcept.Amount;
                    //    if (transactionConcept.IsTaxed)
                    //    {
                    //        var transactionConceptSubtotal = transactionConcept.Amount / (1.00M + ConstantHelpers.Treasury.IGV);
                    //        var transactionConceptIgv = transactionConcept.Amount - transactionConceptSubtotal;

                    //        feeSubtotalAmount += transactionConceptSubtotal;
                    //        feeIgvAmount += transactionConceptIgv;
                    //    }
                    //    else
                    //        feeSubtotalAmount += transactionConcept.Amount;

                    //    var days = documents
                    //        .GroupBy(x => x.Date)
                    //        .Select(x => new
                    //        {
                    //            Date = x.Key,
                    //            Count = x.Count()
                    //        }).ToList();

                    //    foreach (var item in days)
                    //    {
                    //        var date = DateTime.ParseExact(item.Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //        date = date.ToUtcDateTime();

                    //        var total = feeTotalAmount * item.Count;
                    //        var subtotal = feeSubtotalAmount * item.Count;
                    //        var igvAmount = total - subtotal;

                    //        var payment = new Payment
                    //        {
                    //            Description = transactionConcept.Description,
                    //            Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT,
                    //            Discount = 0.00M,
                    //            EntityId = transactionConcept.Id,
                    //            ConceptId = transactionConcept.Id,
                    //            InvoiceId = null,
                    //            IssueDate = date,
                    //            PaymentDate = date,
                    //            SubTotal = subtotal,
                    //            IgvAmount = igvAmount,
                    //            Total = total,
                    //            LateCharge = 0.00M,
                    //            Quantity = 1,
                    //            Status = CORE.Helpers.ConstantHelpers.PAYMENT.STATUS.PAID,
                    //            IsBankPayment = true,
                    //            CurrentAccountId = transactionConcept.CurrentAccountId,
                    //            TermId = term != null ? term.Id : (Guid?)null
                    //        };
                    //        payments.Add(payment);

                    //        if (!transactionConcept.IsDividedAmount)
                    //        {
                    //            //Si no se divide entonces el monto es completo 100%
                    //            incomes.Add(new Income
                    //            {
                    //                Payment = payment,
                    //                DependencyId = transactionConcept.DependencyId,
                    //                Date = DateTime.UtcNow,
                    //                Amount = total,
                    //                Invoice = $"BATCH",
                    //                Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                    //                Description = transactionConcept.Description,
                    //                CurrentAccountId = transactionConcept.CurrentAccountId,
                    //                IsBankPayment = true
                    //            });
                    //        }
                    //        else
                    //        {
                    //            //Por cada division de concepto creamos un income
                    //            foreach (var conceptDistributionDetail in transactionConcept.ConceptDistribution.ConceptDistributionDetails)
                    //            {
                    //                if (conceptDistributionDetail.IsUnit)
                    //                {
                    //                    incomes.Add(new Income
                    //                    {
                    //                        Payment = payment,
                    //                        DependencyId = transactionConcept.DependencyId,
                    //                        Date = DateTime.UtcNow,
                    //                        Amount = total * conceptDistributionDetail.Weight / 100.0M,
                    //                        Invoice = $"BATCH",
                    //                        Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                    //                        Description = $"{transactionConcept.Description}",
                    //                        CurrentAccountId = transactionConcept.CurrentAccountId,
                    //                        IsBankPayment = true
                    //                    });
                    //                }
                    //                else
                    //                {
                    //                    incomes.Add(new Income
                    //                    {
                    //                        Payment = payment,
                    //                        DependencyId = conceptDistributionDetail.DependencyId.Value,
                    //                        Date = DateTime.UtcNow,
                    //                        Amount = total * conceptDistributionDetail.Weight / 100.0M,
                    //                        Invoice = $"BATCH",
                    //                        Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                    //                        Description = $"{transactionConcept.Description} ( {transactionConcept.ConceptDistribution.Name} )",
                    //                        CurrentAccountId = transactionConcept.CurrentAccountId,
                    //                        IsBankPayment = true
                    //                    });
                    //                }
                    //            }
                    //        }
                    //    }
                    //}

                    var allPendingPayments = await _context.Payments
                        .Where(x => x.Status == ConstantHelpers.PAYMENT.STATUS.PENDING && !string.IsNullOrEmpty(x.UserId))
                        .ToListAsync();

                    foreach (var item in documents)
                    {
                        var concept = concepts.FirstOrDefault(x => x.Id == item.ConceptId);
                        if (!item.ConceptId.HasValue)
                            concept = concepts.FirstOrDefault(x => x.Id == dummieConceptId);

                        var date = DateTime.ParseExact(item.Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                        if (item.Time != null)
                        {
                            var time = TimeSpan.ParseExact(item.Time, "hhmmss", CultureInfo.InvariantCulture);
                            date = date.Add(time);
                        }

                        date = date.ToUtcDateTime();

                        var total = item.Amount - feeTotalAmount;
                        var subtotal = total;
                        var igvAmount = 0.0M;

                        if (concept.IsTaxed)
                        {
                            subtotal = total / (1.00M + ConstantHelpers.Treasury.IGV);
                            igvAmount = total - subtotal;
                        }

                        Payment payment = null;

                        if (allPendingPayments.Any(y => y.UserId == item.UserId && y.ConceptId == concept.Id && y.Total == total))
                        {
                            payment = allPendingPayments
                                .Where(x => x.UserId == item.UserId && x.ConceptId == concept.Id && x.Total == total)
                                .OrderByDescending(x => x.IssueDate)
                                .FirstOrDefault();

                            payment.Status = ConstantHelpers.PAYMENT.STATUS.PAID;
                            payment.PaymentDate = date;
                            payment.OperationType = ConstantHelpers.PAYMENT.OperationType.BANK;
                            payment.IsBankPayment = true;
                            payment.OperationCodeB = item.SecuenceCode;
                            payment.CurrentAccountId = item.CurrentAccountId;
                            payment.BankAgentCode = item.BankAgentCode;
                            payment.BankCashierCode = item.BankCashierCode;
                            payment.BankCondition = item.BankCondition;
                            payment.EntityLoadFormatId = item.EntityLoadFormatId;

                            if (payment.Type == ConstantHelpers.PAYMENT.TYPES.PROCEDURE)
                            {
                                var userProcedure = await _userProcedureService.Get(payment.EntityId.Value);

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

                                payment.WasBankPaymentUsed = true;
                            }

                        }
                        else if (enrollmentPaymentMethod == 2 && enrollmentConceptsHash.Contains(concept.Id) && allPendingPayments.Any(y => y.UserId == item.UserId && y.ConceptId == concept.Id))
                        {
                            var paymentToValidate = new PaymentToValidate
                            {
                                Amount = item.Amount,
                                BankAgentCode = item.BankAgentCode,
                                BankCashierCode = item.BankCashierCode,
                                BankCondition = item.BankCondition,
                                Code = item.Code,
                                ConceptId = item.ConceptId,
                                CurrentAccountId = item.CurrentAccountId,
                                Date = date,
                                Description = item.Description,
                                SecuenceCode = item.SecuenceCode,
                                UserId = item.UserId,
                                EntityLoadFormatId = item.EntityLoadFormatId
                            };

                            paymentsToValidate.Add(paymentToValidate);
                        }
                        else
                        {
                            payment = new Payment
                            {
                                Description = concept.Description,
                                Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT,
                                Discount = 0.00M,
                                EntityId = concept.Id,
                                ConceptId = concept.Id,
                                InvoiceId = null,
                                IssueDate = date,
                                PaymentDate = date,
                                SubTotal = subtotal,
                                IgvAmount = igvAmount,
                                Total = total,
                                LateCharge = 0.00M,
                                Quantity = 1,
                                Status = CORE.Helpers.ConstantHelpers.PAYMENT.STATUS.PAID,
                                OperationType = ConstantHelpers.PAYMENT.OperationType.BANK,
                                IsBankPayment = true,
                                OperationCodeB = item.SecuenceCode,
                                CurrentAccountId = item.CurrentAccountId,
                                BankAgentCode = item.BankAgentCode,
                                BankCashierCode = item.BankCashierCode,
                                BankCondition = item.BankCondition,
                                TermId = term != null ? term.Id : (Guid?)null,
                                EntityLoadFormatId = item.EntityLoadFormatId
                            };

                            if (!string.IsNullOrEmpty(item.UserId))
                                payment.UserId = item.UserId;

                            //if (item.IsValid && item.ExternalUserId.HasValue && item.ExternalUserId != Guid.Empty)
                            if (item.ExternalUserId.HasValue && item.ExternalUserId != Guid.Empty)
                                payment.ExternalUserId = item.ExternalUserId.Value;
                        }

                        if (payment != null)
                        {
                            if (!concept.IsDividedAmount)
                            {
                                //Si no se divide entonces el monto es completo 100%
                                incomes.Add(new Income
                                {
                                    Payment = payment,
                                    DependencyId = concept.DependencyId,
                                    Date = date,
                                    Amount = total,
                                    Invoice = item.SecuenceCode,
                                    Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                                    Description = concept.Description,
                                    IsBankPayment = true,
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
                                            Payment = payment,
                                            DependencyId = concept.DependencyId,
                                            Date = date,
                                            Amount = total * conceptDistributionDetail.Weight / 100.0M,
                                            Invoice = item.SecuenceCode,
                                            Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                            Description = $"{concept.Description}",
                                            IsBankPayment = true,
                                            CurrentAccountId = item.CurrentAccountId
                                        });
                                    }
                                    else
                                    {
                                        incomes.Add(new Income
                                        {
                                            Payment = payment,
                                            DependencyId = conceptDistributionDetail.DependencyId.Value,
                                            Date = date,
                                            Amount = total * conceptDistributionDetail.Weight / 100.0M,
                                            Invoice = item.SecuenceCode,
                                            Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                            Description = $"{concept.Description} ( {concept.ConceptDistribution.Name} )",
                                            IsBankPayment = true,
                                            CurrentAccountId = item.CurrentAccountId
                                        });
                                    }
                                }
                            }

                            payments.Add(payment);
                        }
                    }
                }

                var invalidPayments = temporalPayments.Where(x => !x.IsValid).ToList();
                invalidPayments = invalidPayments.Where(x => !x.ConceptId.HasValue && !string.IsNullOrEmpty(x.UserId)).ToList();

                foreach (var item in invalidPayments)
                {
                    var date = DateTime.ParseExact(item.Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    if (!string.IsNullOrEmpty(item.Time))
                    {
                        var time = TimeSpan.ParseExact(item.Time, "hhmmss", CultureInfo.InvariantCulture);
                        date = date.Add(time);
                    }
                    date = date.ToUtcDateTime();

                    var payment = new PaymentToValidate
                    {
                        Amount = item.Amount - feeTotalAmount,
                        BankAgentCode = item.BankAgentCode,
                        BankCashierCode = item.BankCashierCode,
                        BankCondition = item.BankCondition,
                        Code = item.Code,
                        //Concept = item.Concept,
                        ConceptId = item.ConceptId,
                        CurrentAccountId = item.CurrentAccountId,
                        Date = date,
                        Description = item.Description,
                        SecuenceCode = item.SecuenceCode,
                        UserId = item.UserId,
                        EntityLoadFormatId = item.EntityLoadFormatId
                    };

                    paymentsToValidate.Add(payment);
                }

                if (transactionConceptId.HasValue && transactionConceptId != Guid.Empty)
                {
                    var transactionConcept = concepts.FirstOrDefault(x => x.Id == transactionConceptId);

                    var documentsProcessed = payments
                        .Select(x => new
                        {
                            Date = x.PaymentDate.ToLocalDateFormat(),
                            x.Total
                        }).ToList();

                    var invalidDoculemtsProcessed = paymentsToValidate
                        .Select(x => new
                        {
                            Date = x.Date.ToLocalDateFormat(),
                            Total = x.Amount
                        }).ToList();

                    documentsProcessed.AddRange(invalidDoculemtsProcessed);

                    var days = documentsProcessed
                        .GroupBy(x => x.Date)
                        .Select(x => new
                        {
                            Date = x.Key,
                            Count = x.Count()
                        }).ToList();

                    foreach (var item in days)
                    {
                        var date = DateTime.ParseExact(item.Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                        date = date.ToUtcDateTime();

                        var total = feeTotalAmount * item.Count;
                        var subtotal = total;
                        var igvAmount = 0.0M;

                        if (transactionConcept.IsTaxed)
                        {
                            subtotal = total / (1.00M + ConstantHelpers.Treasury.IGV);
                            igvAmount = total - subtotal;
                        }

                        var payment = new Payment
                        {
                            Description = transactionConcept.Description,
                            Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT,
                            Discount = 0.00M,
                            EntityId = transactionConcept.Id,
                            ConceptId = transactionConcept.Id,
                            InvoiceId = null,
                            IssueDate = date,
                            PaymentDate = date,
                            SubTotal = subtotal,
                            IgvAmount = igvAmount,
                            Total = total,
                            LateCharge = 0.00M,
                            Quantity = 1,
                            Status = CORE.Helpers.ConstantHelpers.PAYMENT.STATUS.PAID,
                            OperationType = ConstantHelpers.PAYMENT.OperationType.BANK,
                            IsBankPayment = true,
                            CurrentAccountId = transactionConcept.CurrentAccountId,
                            TermId = term != null ? term.Id : (Guid?)null,
                            EntityLoadFormatId = formatId
                        };
                        payments.Add(payment);

                        if (!transactionConcept.IsDividedAmount)
                        {
                            //Si no se divide entonces el monto es completo 100%
                            incomes.Add(new Income
                            {
                                Payment = payment,
                                DependencyId = transactionConcept.DependencyId,
                                Date = DateTime.UtcNow,
                                Amount = total,
                                Invoice = $"BATCH",
                                Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                                Description = transactionConcept.Description,
                                CurrentAccountId = transactionConcept.CurrentAccountId,
                                IsBankPayment = true
                            });
                        }
                        else
                        {
                            //Por cada division de concepto creamos un income
                            foreach (var conceptDistributionDetail in transactionConcept.ConceptDistribution.ConceptDistributionDetails)
                            {
                                if (conceptDistributionDetail.IsUnit)
                                {
                                    incomes.Add(new Income
                                    {
                                        Payment = payment,
                                        DependencyId = transactionConcept.DependencyId,
                                        Date = DateTime.UtcNow,
                                        Amount = total * conceptDistributionDetail.Weight / 100.0M,
                                        Invoice = $"BATCH",
                                        Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                        Description = $"{transactionConcept.Description}",
                                        CurrentAccountId = transactionConcept.CurrentAccountId,
                                        IsBankPayment = true
                                    });
                                }
                                else
                                {
                                    incomes.Add(new Income
                                    {
                                        Payment = payment,
                                        DependencyId = conceptDistributionDetail.DependencyId.Value,
                                        Date = DateTime.UtcNow,
                                        Amount = total * conceptDistributionDetail.Weight / 100.0M,
                                        Invoice = $"BATCH",
                                        Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                        Description = $"{transactionConcept.Description} ( {transactionConcept.ConceptDistribution.Name} )",
                                        CurrentAccountId = transactionConcept.CurrentAccountId,
                                        IsBankPayment = true
                                    });
                                }
                            }
                        }
                    }
                }

                if (documents.Count == 0 && invalidPayments.Count == 0)
                    return BadRequest("No hay documentos válidos por procesar");

                await _paymentService.AddRangeAsync(payments.Where(x => x.Id == Guid.Empty).ToList());
                await _context.PaymentToValidates.AddRangeAsync(paymentsToValidate);
                await _incomeService.InsertRange(incomes);

                await _paymentService.ValidateUsedPayments(payments);
            }

            await _bankTemporalPaymentService.DeleteRange(temporalPayments);
            var paymentStartDates = payments.Select(x => x.IssueDate).ToList();
            paymentStartDates.AddRange(paymentsToValidate.Select(y => y.Date).ToList());

            var paymentEndDates = payments.Select(x => x.PaymentDate.Value).ToList();
            paymentEndDates.AddRange(paymentsToValidate.Select(y => y.Date).ToList());

            var startDate = paymentStartDates.OrderBy(x => x).FirstOrDefault().ToDefaultTimeZone();
            var endDate = paymentEndDates.OrderBy(x => x).LastOrDefault().ToDefaultTimeZone();

            var urlAction = Url.Action("ProcessedData", new { formatId = formatId, startDate = $"{startDate:yyyyMMdd}", endDate = $"{endDate:yyyyMMdd}" });
            return Ok(urlAction);
        }

        /// <summary>
        /// Método para procesar los documentos invalidos que puedan ser pagos pendientes de relación
        /// </summary>
        /// <returns>Link al reporte de documentos cargados</returns>
        [HttpPost("procesar-invalidos")]
        public async Task<IActionResult> ProcessInvalidPayments()
        {
            var paymentsToValidate = new List<PaymentToValidate>();
            var invalidPayments = await _bankTemporalPaymentService.GetAllInvalidPayments();
            if (invalidPayments.Count() == 0) return BadRequest("No hay pagos inválidos");

            invalidPayments = invalidPayments.Where(x => !x.ConceptId.HasValue && !string.IsNullOrEmpty(x.UserId)).ToList();

            //var transactionConceptId = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.TRANSACTION_FEE_CONCEPT);
            //var institutionTransactionConceptFee = decimal.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.INSTITUTION_TRANSACTION_FEE));
            //var feeTotalAmount = institutionTransactionConceptFee;
            //var feeSubtotalAmount = feeTotalAmount;
            //var feeIgvAmount = 0.0M;

            //if (!string.IsNullOrEmpty(transactionConceptId))
            //{
            //    var transactionConcept = concepts.FirstOrDefault(x => x.Id == Guid.Parse(transactionConceptId));
            //    feeTotalAmount += transactionConcept.Amount;
            //    if (transactionConcept.IsTaxed)
            //    {
            //        var transactionConceptSubtotal = transactionConcept.Amount / (1.00M + ConstantHelpers.Treasury.IGV);
            //        var transactionConceptIgv = transactionConcept.Amount - transactionConceptSubtotal;

            //        feeSubtotalAmount += transactionConceptSubtotal;
            //        feeIgvAmount += transactionConceptIgv;
            //    }
            //    else
            //        feeSubtotalAmount += transactionConcept.Amount;

            //    var days = documents
            //        .GroupBy(x => x.Date)
            //        .Select(x => new
            //        {
            //            Date = x.Key,
            //            Count = x.Count()
            //        }).ToList();

            //    foreach (var item in days)
            //    {
            //        var date = DateTime.ParseExact(item.Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            //        date = date.ToUtcDateTime();

            //        var total = feeTotalAmount * item.Count;
            //        var subtotal = feeSubtotalAmount * item.Count;
            //        var igvAmount = total - subtotal;

            //        var payment = new Payment
            //        {
            //            Description = transactionConcept.Description,
            //            Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT,
            //            Discount = 0.00M,
            //            EntityId = transactionConcept.Id,
            //            ConceptId = transactionConcept.Id,
            //            InvoiceId = null,
            //            IssueDate = date,
            //            PaymentDate = date,
            //            SubTotal = subtotal,
            //            IgvAmount = igvAmount,
            //            Total = total,
            //            LateCharge = 0.00M,
            //            Quantity = 1,
            //            Status = CORE.Helpers.ConstantHelpers.PAYMENT.STATUS.PAID,
            //            IsBankPayment = true,
            //            CurrentAccountId = transactionConcept.CurrentAccountId,
            //            TermId = term != null ? term.Id : (Guid?)null
            //        };
            //        payments.Add(payment);

            //        if (!transactionConcept.IsDividedAmount)
            //        {
            //            //Si no se divide entonces el monto es completo 100%
            //            incomes.Add(new Income
            //            {
            //                Payment = payment,
            //                DependencyId = transactionConcept.DependencyId,
            //                Date = DateTime.UtcNow,
            //                Amount = total,
            //                Invoice = $"BATCH",
            //                Type = ConstantHelpers.Treasury.Income.Type.INCOME,
            //                Description = transactionConcept.Description,
            //                CurrentAccountId = transactionConcept.CurrentAccountId,
            //                IsBankPayment = true
            //            });
            //        }
            //        else
            //        {
            //            //Por cada division de concepto creamos un income
            //            foreach (var conceptDistributionDetail in transactionConcept.ConceptDistribution.ConceptDistributionDetails)
            //            {
            //                if (conceptDistributionDetail.IsUnit)
            //                {
            //                    incomes.Add(new Income
            //                    {
            //                        Payment = payment,
            //                        DependencyId = transactionConcept.DependencyId,
            //                        Date = DateTime.UtcNow,
            //                        Amount = total * conceptDistributionDetail.Weight / 100.0M,
            //                        Invoice = $"BATCH",
            //                        Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
            //                        Description = $"{transactionConcept.Description}",
            //                        CurrentAccountId = transactionConcept.CurrentAccountId,
            //                        IsBankPayment = true
            //                    });
            //                }
            //                else
            //                {
            //                    incomes.Add(new Income
            //                    {
            //                        Payment = payment,
            //                        DependencyId = conceptDistributionDetail.DependencyId.Value,
            //                        Date = DateTime.UtcNow,
            //                        Amount = total * conceptDistributionDetail.Weight / 100.0M,
            //                        Invoice = $"BATCH",
            //                        Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
            //                        Description = $"{transactionConcept.Description} ( {transactionConcept.ConceptDistribution.Name} )",
            //                        CurrentAccountId = transactionConcept.CurrentAccountId,
            //                        IsBankPayment = true
            //                    });
            //                }
            //            }
            //        }
            //    }
            //}

            foreach (var item in invalidPayments)
            {
                var date = DateTime.ParseExact(item.Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                if (!string.IsNullOrEmpty(item.Time))
                {
                    var time = TimeSpan.ParseExact(item.Time, "hhmmss", CultureInfo.InvariantCulture);
                    date = date.Add(time);
                }
                date = date.ToUtcDateTime();

                var payment = new PaymentToValidate
                {
                    Amount = item.Amount,
                    BankAgentCode = item.BankAgentCode,
                    BankCashierCode = item.BankCashierCode,
                    BankCondition = item.BankCondition,
                    Code = item.Code,
                    //Concept = item.Concept,
                    ConceptId = item.ConceptId,
                    CurrentAccountId = item.CurrentAccountId,
                    Date = date,
                    Description = item.Description,
                    SecuenceCode = item.SecuenceCode,
                    UserId = item.UserId,
                    EntityLoadFormatId = item.EntityLoadFormatId
                };

                paymentsToValidate.Add(payment);
            }

            await _context.PaymentToValidates.AddRangeAsync(paymentsToValidate);
            await _context.SaveChangesAsync();
            await _bankTemporalPaymentService.DeleteRange(invalidPayments);

            invalidPayments = await _bankTemporalPaymentService.GetAllInvalidPayments();
            var data = GetDataTablePaginationObject(invalidPayments.Count, invalidPayments);

            return Ok(data);
        }

        /// <summary>
        /// Retorna la lista de formatos de carga de batch del banco
        /// </summary>
        /// <returns>Objeto con la lista de formatos</returns>
        [HttpGet("obtener-formatos-carga")]
        public async Task<IActionResult> GetEntityLoadFormats()
        {
            var result = await _entityLoadFormatService.EntityLoadSelect2(true);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la vista del reporte de documentos procesados en un rango de fechas
        /// </summary>
        /// <param name="startDate">Fecha dde inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <returns>Vista del reporte</returns>
        [HttpGet("reporte-procesado/{formatId}/{startDate}/{endDate}")]
        public async Task<IActionResult> ProcessedData(Guid formatId, string startDate, string endDate)
        {
            var payments = await _paymentService.GetAllBankPaymentsByDateRange(formatId, startDate, endDate);
            var format = await _entityLoadFormatService.Get(formatId);
            var transactionConceptId = format.TransactionConceptId;

            var concepts = payments
                .GroupBy(x => new { x.ConceptId, x.Concept.Description })
                .Select(x => new ConceptViewModel
                {
                    Id = x.Key.ConceptId.Value,
                    Code = x.Key.ConceptId.Value != transactionConceptId ? !string.IsNullOrEmpty(x.FirstOrDefault().Concept.BankCode) ? x.FirstOrDefault().Concept.BankCode.PadLeft(8, '0') : "" : "",
                    Concept = x.Key.Description,
                    Transactions = x.Key.ConceptId.Value == transactionConceptId ? 0 : x.Count(),
                    TotalAmount = x.Sum(y => y.Total),
                    IsBankTransactionConcept = x.Key.ConceptId.Value == transactionConceptId
                }).OrderBy(x => x.IsBankTransactionConcept).ThenBy(x => x.Code).ToList();


            var start = DateTime.ParseExact(startDate, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture).ToUtcDateTime();
            var end = DateTime.ParseExact(endDate, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);
            end = end.AddDays(1).AddTicks(-1).ToUtcDateTime();
            var paymentsToValidate = await _context.PaymentToValidates
                .Where(x => x.EntityLoadFormatId == formatId && start <= x.Date && x.Date <= end)
                .ToListAsync();
            if (paymentsToValidate.Count > 0)
            {
                var otherPayment = new ConceptViewModel
                {
                    Id = Guid.Empty,
                    Code = "---",
                    Concept = "OTROS PAGOS",
                    Transactions = paymentsToValidate.Count,
                    TotalAmount = paymentsToValidate.Sum(y => y.Amount),
                    IsBankTransactionConcept = false
                };

                concepts.Add(otherPayment);
            }

            start = DateTime.ParseExact(startDate, "yyyyMMdd", CultureInfo.InvariantCulture);
            end = DateTime.ParseExact(endDate, "yyyyMMdd", CultureInfo.InvariantCulture);

            var model = new ProcessedDataViewModel
            {
                StartDate = $"{start:dd/MM/yyyy}",
                StartDateDatetime = start,
                EndDate = $"{end:dd/MM/yyyy}",
                EndDateDateTime = end,
                TotalTransactions = concepts.Sum(x => x.Transactions),
                TotalAmount = concepts.Sum(x => x.TotalAmount),
                Concepts = concepts,
                StartDateString = startDate,
                EndDateString = endDate,
                EntityFormatId = formatId
            };

            return View(model);
        }
        /// <summary>
        /// Genera el reporte de documentos procesados en formato PDF
        /// </summary>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte-general-pdf/{formatId}/{startDate}/{endDate}")]
        public async Task<IActionResult> DownloadGeneralInvoiceReportPdf(Guid formatId, string startDate, string endDate)
        {
            var payments = await _paymentService.GetAllBankPaymentsByDateRange(formatId, startDate, endDate);
            var format = await _entityLoadFormatService.Get(formatId);
            var transactionConceptId = format.TransactionConceptId;

            var start = DateTime.ParseExact(startDate, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);
            var end = DateTime.ParseExact(endDate, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);

            var date = GetStringDatetimeRange(start, end);

            var concepts = payments
                .Where(x => x.ConceptId.HasValue)
                .GroupBy(x => x.ConceptId)
                .Select(x => new GeneralReportConceptViewModel
                {
                    Code = x.Key != transactionConceptId ? x.FirstOrDefault().Concept.BankCode.PadLeft(8, '0') : "",
                    Name = x.FirstOrDefault().Concept.Description,
                    Transactions = x.Key.Value == transactionConceptId ? 0 : x.Count(),
                    Amount = x.Sum(y => y.Total),
                    IsTransactionConcept = x.Key.Value == transactionConceptId
                }).OrderBy(x => x.IsTransactionConcept).ThenBy(x => x.Code).ToList();

            var paymentsToValidate = await _context.PaymentToValidates
             .Where(x => x.EntityLoadFormatId == formatId && start <= x.Date && x.Date <= end)
             .ToListAsync();
            if (paymentsToValidate.Count > 0)
            {
                var otherPayment = new GeneralReportConceptViewModel
                {
                    Code = "---",
                    Name = "OTROS PAGOS",
                    Transactions = paymentsToValidate.Count,
                    Amount = paymentsToValidate.Sum(y => y.Amount),
                    IsTransactionConcept = false
                };

                concepts.Add(otherPayment);
            }

            var model = new GeneralReportViewModel
            {
                DateRange = date,
                CurrentAccount = payments.Any(x => x.Id != transactionConceptId) && payments.FirstOrDefault(x => x.Id != transactionConceptId).CurrentAccountId.HasValue
                ? payments.FirstOrDefault(x => x.Id != transactionConceptId).CurrentAccount.Name : "---",
                TotalTransactions = concepts.Sum(x => x.Transactions),
                TotalAmount = concepts.Sum(x => x.Amount),
                Concepts = concepts
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                DocumentTitle = startDate == endDate ? $"Pagos Realizados en Banco - {startDate}" : $"Pagos Realizados en Banco - {startDate} - {endDate}"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/BankFile/GeneralReportPdf.cshtml", model);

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
        /// <summary>
        /// Genera el reporte detallado de ingresos del banco de un concepto en el rango de fechas en formato Excel
        /// </summary>
        /// <param name="id">Id del concepto</param>
        /// <param name="startDate">Fecha inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("reporte-excel")]
        public async Task<IActionResult> DownloadConceptDetailExcel(Guid id, Guid formatId, string startDate, string endDate)
        {
            var concept = await _conceptService.GetWithIncludes(id);

            var payments = await _paymentService.GetAllBankPaymentsByDateRange(formatId, startDate, endDate, id);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("secuencia");
            dt.Columns.Add("des_pag");
            dt.Columns.Add("num_doc");
            dt.Columns.Add("imp_pag");
            dt.Columns.Add("fch_pag");
            dt.Columns.Add("hra_pag");
            dt.Columns.Add("cod_caj");
            dt.Columns.Add("cod_age");
            dt.Columns.Add("con_pag");
            dt.Columns.Add("nom_cli");
            dt.Columns.Add("cuenta");

            foreach (var item in payments)
            {
                var document = "";
                var name = "";

                if (!string.IsNullOrEmpty(item.UserId))
                {
                    document = string.IsNullOrEmpty(item.User.Document) ? "" : item.User.Document.PadLeft(15, '0');
                    name = item.User.FullName;
                }
                if (item.ExternalUserId.HasValue && item.ExternalUserId != Guid.Empty)
                {
                    document = string.IsNullOrEmpty(item.ExternalUser.DocumentNumber) ? "" : item.ExternalUser.DocumentNumber.PadLeft(15, '0');
                    name = item.ExternalUser.FullName;
                }

                dt.Rows.Add(
                 item.OperationCodeB,
                 item.Concept.Description,
                 document,
                 item.Total,
                 $"{item.PaymentDate.ToDefaultTimeZone():yyyy-MM-dd}",
                 $"{item.PaymentDate.ToDefaultTimeZone():HHmmss}",
                 item.BankCashierCode,
                 item.BankAgentCode,
                 item.BankCondition,
                 name,
                 item.CurrentAccountId.HasValue ? item.CurrentAccount.Name.Replace("-", "") : ""
                 );
            }


            dt.AcceptChanges();

            var fileName = $"{concept.Code} - Detalle de pagos - {startDate}{endDate}.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Genera el reporte detallado de ingresos del banco de un concepto en formato PDF
        /// </summary>
        /// <param name="id">Id del concepto</param>
        /// <param name="startDate">Fecha inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <returns></returns>
        [HttpGet("reporte-pdf")]
        public async Task<IActionResult> DownloadConceptInvoicePdf(Guid id, Guid formatId, string startDate, string endDate)
        {
            var concept = await _conceptService.GetWithIncludes(id);

            var payments = await _paymentService.GetAllBankPaymentsByDateRange(formatId, startDate, endDate, id);
            var start = DateTime.ParseExact(startDate, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);
            var end = DateTime.ParseExact(endDate, "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);

            var userId = _userManager.GetUserId(User);
            var userFullname = await _userService.GetNameComplete(userId);
            var money = new MoneyExtensions();

            var model = new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.Format.Invoice2ViewModel
            {
                SerieNumber = "...................",
                Date = start != end ? $"{start:dd/MM/yyyy} - {end:dd/MM/yyyy}" : $"{start:dd/MM/yyyy}",
                AccountingPlan = concept.AccountingPlan.Name,
                CtaCte = concept.CurrentAccount.Name,
                TotalAmount = $"S/. {payments.Sum(x => x.Total)}",

                ClassName = $"[{concept.Dependency.Name}]",

                PayDescription = concept.Description,

                TotaAmountWrite = money.Convert(payments.Sum(x => x.Total).ToString(), true, "SOLES"),

                DateTimeWrite = start.Date.ToString("dddd, dd MMMM yyyy", new CultureInfo("es-PE")),
                UserNameAndLastName = userFullname,
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $"images/themes/{GeneralHelpers.GetTheme()}/logo.png"),
                ClientName = "BANCO DE LA NACIÓN"
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 0, Bottom = 0, Left = 0, Right = 0 },
                DocumentTitle = startDate == endDate ? $"Comprobante Pago Banco - {concept.Code} - {startDate}" : $"Comprobante Pago Banco - {concept.Code} - {startDate}{endDate}"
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

        #region PRIVATE
        /// <summary>
        /// Método privado para generar el texto a mostrar en rangos de fechas
        /// </summary>
        /// <param name="start">Fecha inicio</param>
        /// <param name="end">Fecha fin</param>
        /// <returns>Cadena de texto</returns>
        private string GetStringDatetimeRange(DateTime start, DateTime end)
        {
            var date = "";

            if (start.Date == end.Date)
                date = $"{start.Date.Day.ToString().PadLeft(2, '0')} de {ConstantHelpers.MONTHS.VALUES[start.Date.Month]} de {start.Date.Year}";
            else if (start.Date.Month == end.Date.Month && start.Date.Year == end.Date.Year)
                date = $"{start.Date.Day.ToString().PadLeft(2, '0')} al {end.Date.Day.ToString().PadLeft(2, '0')} de {ConstantHelpers.MONTHS.VALUES[start.Date.Month]} de {start.Date.Year}";
            else if (start.Date.Year == end.Date.Year)
                date = $"{start.Date.Day.ToString().PadLeft(2, '0')} de {ConstantHelpers.MONTHS.VALUES[start.Date.Month]} al {end.Date.Day.ToString().PadLeft(2, '0')} de {ConstantHelpers.MONTHS.VALUES[end.Date.Month]} de {start.Date.Year}";
            else
                date = $"{start.Date.Day.ToString().PadLeft(2, '0')} de {ConstantHelpers.MONTHS.VALUES[start.Date.Month]} de {start.Date.Year} al {end.Date.Day.ToString().PadLeft(2, '0')} de {ConstantHelpers.MONTHS.VALUES[end.Date.Month]} de {end.Date.Year}";

            return date;
        }
        /// <summary>
        /// Método privado para procesar los archivos cargados
        /// </summary>
        /// <param name="files">Lista de documentos</param>
        /// <param name="clientId">Id del cliente</param>
        /// <returns>Módeio con la lista de pagos procesados, invalidos y errores</returns>
        //private async Task<LoadBatchViewModel> LoadBatchMethod1(List<IFormFile> files, string clientId)
        //{
        //    var list = new List<BankTemporalPayment>();
        //    foreach (var file in files)
        //    {
        //        using (var reader = new StreamReader(file.OpenReadStream()))
        //        {
        //            while (reader.Peek() >= 0)
        //            {
        //                //result.AppendLine(await reader.ReadLineAsync());

        //                var line = await reader.ReadLineAsync();

        //                var uniEje = line.Substring(0, 3);
        //                var codAlu = line.Substring(3, 15); //usado
        //                var secuen = line.Substring(18, 7);
        //                var tipDoc = line.Substring(25, 2);
        //                var situac = line.Substring(27, 8);
        //                var concep = line.Substring(35, 8); //usado
        //                var tipPer = line.Substring(43, 2);
        //                var sede = line.Substring(45, 2);
        //                var numDoc = line.Substring(47, 15);
        //                var impPag1 = line.Substring(62, 13);
        //                var impPag2 = line.Substring(75, 2);
        //                var tipPag = line.Substring(77, 1);
        //                var forPag = line.Substring(78, 1);
        //                var fecPag = line.Substring(79, 8); //usado
        //                var horPag = line.Substring(87, 6);
        //                var codCaj = line.Substring(93, 4);
        //                var codAge = line.Substring(97, 4);
        //                var numChe = line.Substring(101, 8);
        //                var codBan = line.Substring(109, 3);
        //                var condic = line.Substring(112, 1);
        //                var fecEnv = line.Substring(113, 8);
        //                var nombre = line.Substring(121, 35); //addslashes()
        //                var cuenta = line.Substring(156, 10);

        //                var concept = await _conceptService.GetConceptIncludeLoadByConcept(concep.TrimStart(new char[] { '0' }));

        //                var user = await _userService.GetByUserName(codAlu.Replace(" ", string.Empty));

        //                if (concept == null /*|| user == null*/) continue;

        //                var date = DateTime.ParseExact(fecPag, "yyyyMMdd", CultureInfo.InvariantCulture);

        //                var impt1 = Decimal.TryParse(impPag1, out decimal resultImpt1);
        //                var impt2 = Decimal.TryParse(impPag2, out decimal resultImpt2);

        //                //var total = concept.Amount;
        //                var total = resultImpt1 + resultImpt2;
        //                var subtotal = total / (1.00M + CORE.Helpers.ConstantHelpers.Treasury.IGV);
        //                var igvAmount = total - subtotal;

        //                var payment = new BankTemporalPayment
        //                {
        //                    ConceptId = concept.Id,
        //                    CurrentAccountName = concept.Classifier.Code,
        //                    Code = concept.Code,
        //                    Description = concept.Description,
        //                    UserId = user.Id ?? "",
        //                    UserCode = user.UserName ?? "",
        //                    UserFullName = user?.FullName ?? "",
        //                    Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT],
        //                    Date = $"{date:dd/MM/yyyy}",
        //                    Amount = total,
        //                    SecuenceCode = secuen,
        //                };

        //                list.Add(payment);

        //            }
        //        }
        //    }

        //    var result = new LoadBatchViewModel
        //    {
        //        ProcessedDates = new List<DateTime>(),
        //        ValidPayments = list,
        //        InvalidPayments = new List<PaymentViewModel>()
        //    };

        //    return result;
        //}

        /// <summary>
        /// Método privado para procesar los archivos cargados en el formato estandar
        /// </summary>
        /// <param name="files">Lista de documentos</param>
        /// <param name="clientId">Id del cliente</param>
        /// <returns>Módeio con la lista de pagos procesados, invalidos y errores</returns>
        //private async Task<LoadBatchViewModel> LoadBatchMethodStandard(List<IFormFile> files, string clientId)
        //{
        //    var batchFormat = await _entityLoadFormatService.GetActive();

        //    var concepts = await _context.Concepts
        //        .Select(x => new
        //        {
        //            x.Id,
        //            x.BankCode,
        //            x.Description,
        //            x.CurrentAccountId
        //        }).ToListAsync();

        //    var currentAccounts = await _currentAccountService.GetAll();
        //    var dates = await _paymentService.GetAllBankPaymentDates();
        //    var entityCode = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.ENTITY_CODE);

        //    var list = new List<BankTemporalPayment>();
        //    var invalidList = new List<PaymentViewModel>();
        //    var invalidDates = new List<DateTime>();

        //    var totalBytes = files.Sum(x => x.Length);
        //    var totalReadBytes = 0;

        //    var users = await _context.Users
        //        .Select(x => new
        //        {
        //            x.Id,
        //            x.UserName,
        //            x.Document,
        //            x.FullName,
        //            x.Dni
        //        }).ToListAsync();

        //    var students = await _context.Students
        //        .Select(x => new
        //        {
        //            x.User.Id,
        //            x.User.UserName,
        //            x.User.Document,
        //            x.User.FullName,
        //            x.User.Dni
        //        }).ToListAsync();

        //    var externalUsers = await _context.ExternalUsers
        //        .Select(x => new
        //        {
        //            x.Id,
        //            x.DocumentNumber
        //        }).ToListAsync();

        //    foreach (var file in files)
        //    {
        //        var fileBytes = file.Length;

        //        using (var reader = new StreamReader(file.OpenReadStream()))
        //        {
        //            var readerBytes = reader.BaseStream.Length;

        //            while (reader.Peek() >= 0)
        //            {
        //                var line = await reader.ReadLineAsync();

        //                //var uniEje = line.Substring(0, 3);
        //                var codAlu = line.Substring(batchFormat.UserNameStartIndex - 1, batchFormat.UserNameLength); //usado
        //                var secuen = line.Substring(batchFormat.SecuenceCodeStartIndex - 1, batchFormat.SecuenceCodeLength); //usado
        //                //var tipDoc = line.Substring(25, 2);
        //                //var situac = line.Substring(27, 8);

        //                var conceptBankCode = "";
        //                if (batchFormat.ConceptBankCodeStartIndex.HasValue && batchFormat.ConceptBankCodeLength.HasValue
        //                    && batchFormat.ConceptBankCodeLength > 0)
        //                {
        //                    conceptBankCode = line.Substring(batchFormat.ConceptBankCodeStartIndex.Value - 1, batchFormat.ConceptBankCodeLength.Value); //usado
        //                }
        //                //var tipPer = line.Substring(43, 2);
        //                //var sede = line.Substring(45, 2);
        //                var numDoc = line.Substring(batchFormat.ClientDocumentStartIndex - 1, batchFormat.ClientDocumentLength); //usado

        //                var total = 0.00M;
        //                if (batchFormat.IsAmountSeparated)
        //                {
        //                    var impPag1 = line.Substring(batchFormat.IntegerPartAmountStartIndex - 1, batchFormat.IntegerPartAmountLength); //usado
        //                    var impPag2 = line.Substring(batchFormat.DecimalPartAmountStartIndex - 1, batchFormat.DecimalPartAmountLength); //usado
        //                    var stringamount = $"{impPag1}.{impPag2}";
        //                    var impt1 = decimal.TryParse(stringamount, out decimal resultImpt1);
        //                    if (impt1) total += resultImpt1;
        //                }
        //                else
        //                {
        //                    var impPag = line.Substring(batchFormat.TotalAmountStartIndex - 1, batchFormat.TotalAmountLength);
        //                    var impt1 = decimal.TryParse(impPag, out decimal resultImpt1);
        //                    if (impt1) total += (resultImpt1 / 100M);
        //                }
        //                //var tipPag = line.Substring(77, 1);
        //                //var forPag = line.Substring(78, 1);
        //                var fecPag = line.Substring(batchFormat.DateStartIndex - 1, batchFormat.DateLength); //usado
        //                var horPag = line.Substring(batchFormat.TimeStartIndex - 1, batchFormat.TimeLength); //usado

        //                var codCaj = batchFormat.CashierCodeStartIndex.HasValue && batchFormat.CashierCodeLength > 0
        //                    ? line.Substring(batchFormat.CashierCodeStartIndex.Value - 1, batchFormat.CashierCodeLength.Value)
        //                    : ""; //usado
        //                var codAge = batchFormat.AgentCodeStartIndex.HasValue && batchFormat.AgentCodeLength > 0
        //                    ? line.Substring(batchFormat.AgentCodeStartIndex.Value - 1, batchFormat.AgentCodeLength.Value)
        //                    : ""; //usado
        //                //var numChe = line.Substring(101, 8);
        //                //var codBan = line.Substring(109, 3);
        //                var condic = batchFormat.BankConditionStartIndex.HasValue && batchFormat.BankConditionLength > 0
        //                    ? line.Substring(batchFormat.BankConditionStartIndex.Value - 1, batchFormat.BankConditionLength.Value)
        //                    : ""; //usado
        //                //var fecEnv = line.Substring(113, 8);
        //                var nombre = line.Substring(batchFormat.ClientNameStartIndex - 1, batchFormat.ClientNameLength); //usado//addslashes()

        //                var cuenta = batchFormat.CurrentAccountStartIndex.HasValue && batchFormat.CurrentAccountLength > 0
        //                    ? line.Substring(batchFormat.CurrentAccountStartIndex.Value - 1, batchFormat.CurrentAccountLength.Value)
        //                    : "";//usado

        //                var date = DateTime.ParseExact(fecPag, "yyyyMMdd", CultureInfo.InvariantCulture);
        //                var time = TimeSpan.MinValue;

        //                if (horPag != "0" && !string.IsNullOrEmpty(horPag))
        //                {
        //                    time = TimeSpan.ParseExact(horPag, "hhmmss", CultureInfo.InvariantCulture);
        //                }

        //                //var impt1 = decimal.TryParse(impPag1, out decimal resultImpt1);
        //                //var impt2 = decimal.TryParse(impPag2, out decimal resultImpt2);

        //                if (dates.Any(x => x == date.Date))
        //                {
        //                    if (!invalidDates.Contains(date.Date)) invalidDates.Add(date.Date);
        //                    continue;
        //                }

        //                if (batchFormat.EntityCodeStartIndex.HasValue && batchFormat.EntityCodeLength > 0 && !string.IsNullOrEmpty(entityCode))
        //                {
        //                    var code = line.Substring(batchFormat.EntityCodeStartIndex.Value - 1, batchFormat.EntityCodeLength.Value);
        //                    if (code.ToUpper() != entityCode.ToUpper())
        //                    {
        //                        var invalidpayment = new PaymentViewModel
        //                        {
        //                            ConceptId = Guid.Empty,
        //                            CurrentId = Guid.Empty,
        //                            CurrentAccount = cuenta.ToUpper(),
        //                            Code = conceptBankCode.TrimStart(new char[] { '0' }),
        //                            Description = "COD. DE ENTIDAD INCORRECTO",
        //                            UserId = "",
        //                            UserCode = "",
        //                            User = "",
        //                            Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT],
        //                            Date = $"{date:dd/MM/yyyy}",
        //                            Amount = total,
        //                            SecuenceCode = secuen,
        //                            Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
        //                            BankAgentCode = codAge,
        //                            BankCashierCode = codCaj,
        //                            BankCondition = condic
        //                        };
        //                        invalidList.Add(invalidpayment);
        //                        continue;
        //                    }
        //                }

        //                var concept = concepts.FirstOrDefault(x => x.BankCode != null && x.BankCode.TrimStart(new char[] { '0' }) == conceptBankCode.TrimStart(new char[] { '0' }));
        //                if (concept == null)
        //                {
        //                    var invalidpayment = new PaymentViewModel
        //                    {
        //                        ConceptId = Guid.Empty,
        //                        CurrentId = Guid.Empty,
        //                        CurrentAccount = cuenta.ToUpper(),
        //                        Code = conceptBankCode.TrimStart(new char[] { '0' }),
        //                        Description = "COD. BANCO DEL CONCEPTO NO ENCONTRADO",
        //                        UserId = "",
        //                        UserCode = "",
        //                        User = "",
        //                        Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT],
        //                        Date = $"{date:dd/MM/yyyy}",
        //                        Amount = total,
        //                        SecuenceCode = secuen,
        //                        Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
        //                        BankAgentCode = codAge,
        //                        BankCashierCode = codCaj,
        //                        BankCondition = condic
        //                    };
        //                    invalidList.Add(invalidpayment);
        //                    continue;
        //                }

        //                var currentAccount = currentAccounts.FirstOrDefault(x => x.Name.Replace("-", "").ToUpper() == cuenta.ToUpper());
        //                if (currentAccount == null)
        //                {
        //                    currentAccount = currentAccounts.FirstOrDefault(x => x.Id == concept.CurrentAccountId);
        //                    //var invalidpayment = new PaymentViewModel
        //                    //{
        //                    //    ConceptId = concept.Id,
        //                    //    CurrentId = Guid.Empty,
        //                    //    CurrentAccount = cuenta.ToUpper(),
        //                    //    Code = concept.Code,
        //                    //    Description = $"{concept.Description} | CTA.CTE. {cuenta} NO ENCONTRADA",
        //                    //    UserId = "",
        //                    //    UserCode = "",
        //                    //    User = "",
        //                    //    Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT],
        //                    //    Date = $"{date:dd/MM/yyyy}",
        //                    //    Amount = total,
        //                    //    SecuenceCode = secuen,
        //                    //    Time = $"{time:hhmmss}",
        //                    //    BankAgentCode = codAge,
        //                    //    BankCashierCode = codCaj,
        //                    //    BankCondition = condic
        //                    //};
        //                    //invalidList.Add(invalidpayment);
        //                    //continue;
        //                }

        //                var payment = new BankTemporalPayment
        //                {
        //                    ConceptId = concept.Id,
        //                    CurrentAccountId = currentAccount.Id,
        //                    CurrentAccountName = currentAccount.Name,
        //                    Code = concept.BankCode,
        //                    Description = concept.Description,
        //                    UserId = "",
        //                    UserCode = "",
        //                    UserFullName = "",
        //                    Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT],
        //                    Date = $"{date:dd/MM/yyyy}",
        //                    Amount = total,
        //                    SecuenceCode = secuen,
        //                    Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
        //                    BankAgentCode = codAge,
        //                    BankCashierCode = codCaj,
        //                    BankCondition = condic
        //                };

        //                var userCode = codAlu.Replace(" ", string.Empty);

        //                if (batchFormat.UserIdentifier == ConstantHelpers.Treasury.EntityLoadFormat.UserIdentifier.USERNAME)
        //                {
        //                    //user = await _userService.GetByUserNameWithoutSpecialChars(codAlu.Replace(" ", string.Empty));
        //                    userCode = userCode.Replace(".", string.Empty).Replace("-", string.Empty).Replace("_", string.Empty);

        //                    var user = users
        //                      .Where(x => x.UserName.Replace(".", string.Empty).Replace("-", string.Empty).Replace("_", string.Empty) == userCode)
        //                      .FirstOrDefault();

        //                    if (user != null)
        //                    {
        //                        payment.UserId = user.Id;
        //                        payment.UserCode = user.UserName;
        //                        payment.UserFullName = user.FullName;
        //                    }
        //                }
        //                else if (batchFormat.UserIdentifier == ConstantHelpers.Treasury.EntityLoadFormat.UserIdentifier.DOCUMENT)
        //                {
        //                    //user = await _studentService.BankBatchUserByDocument(codAlu.Replace(" ", string.Empty), batchFormat.UserNameLength);
        //                    var paddedDocument = userCode.PadLeft(batchFormat.UserNameLength, '0');
        //                    var sqlPad = new string('0', batchFormat.UserNameLength);

        //                    var user = students
        //                           .Where(x => (sqlPad + x.Dni).EndsWith(paddedDocument)
        //                                   || x.Dni == userCode
        //                                   || (sqlPad + x.Document).EndsWith(paddedDocument)
        //                                   || x.Document == userCode
        //                           )
        //                           .FirstOrDefault();

        //                    if (user != null)
        //                    {
        //                        payment.UserId = user.Id;
        //                        payment.UserCode = user.UserName;
        //                        payment.UserFullName = user.FullName;
        //                    }
        //                }
        //                else
        //                {
        //                    //user = await _userService.GetByUserNameWithoutSpecialChars(codAlu.Replace(" ", string.Empty));
        //                    //if (user == null) user = await _studentService.BankBatchUserByDocument(codAlu.Replace(" ", string.Empty), batchFormat.UserNameLength);

        //                    userCode = userCode.Replace(".", string.Empty).Replace("-", string.Empty).Replace("_", string.Empty);
        //                    var user = users
        //                      .Where(x => x.UserName.Replace(".", string.Empty).Replace("-", string.Empty).Replace("_", string.Empty) == userCode)
        //                      .FirstOrDefault();

        //                    if (user != null)
        //                    {
        //                        payment.UserId = user.Id;
        //                        payment.UserCode = user.UserName;
        //                        payment.UserFullName = user.FullName;
        //                    }
        //                    else
        //                    {
        //                        var paddedDocument = userCode.PadLeft(batchFormat.UserNameLength, '0');
        //                        var sqlPad = new string('0', batchFormat.UserNameLength);

        //                        var student = students
        //                               .Where(x => (sqlPad + x.Dni).EndsWith(paddedDocument)
        //                                       || x.Dni == userCode
        //                                       || (sqlPad + x.Document).EndsWith(paddedDocument)
        //                                       || x.Document == userCode
        //                               )
        //                               .FirstOrDefault();

        //                        if (student != null)
        //                        {
        //                            payment.UserId = user.Id;
        //                            payment.UserCode = user.UserName;
        //                            payment.UserFullName = user.FullName;
        //                        }
        //                    }
        //                }

        //                if (string.IsNullOrEmpty(payment.UserId))
        //                {
        //                    numDoc = numDoc.Substring(7);

        //                    var externalUser = externalUsers.FirstOrDefault(x => x.DocumentNumber == numDoc);

        //                    if (externalUser == null)
        //                    {
        //                        var newExternalUser = new ExternalUser
        //                        {
        //                            DocumentNumber = numDoc,
        //                            DocumentType = ConstantHelpers.DOCUMENT_TYPES.DNI,
        //                            Name = nombre,
        //                            FullName = nombre
        //                        };
        //                        await _externalUserService.Insert(newExternalUser);

        //                        externalUser = new
        //                        {
        //                            newExternalUser.Id,
        //                            newExternalUser.DocumentNumber
        //                        };

        //                        externalUsers.Add(externalUser);
        //                    }

        //                    payment.ExternalUserId = externalUser.Id;
        //                    payment.UserCode = numDoc;
        //                    payment.UserFullName = nombre;
        //                }

        //                list.Add(payment);

        //                totalReadBytes += System.Text.Encoding.UTF8.GetByteCount(line);

        //                Progress = (int)(totalReadBytes / (float)totalBytes * 100.0);
        //                await _progressHubContext.Clients.Client(clientId).SendAsync("updateProgressBar", Progress);
        //            }
        //        }
        //    }

        //    if (ConstantHelpers.GENERAL.DATABASES.DATABASE == ConstantHelpers.DATABASES.SQL) await _bankTemporalPaymentService.BulkInsertAsync(list);
        //    else await _bankTemporalPaymentService.InsertRange(list);

        //    var result = new LoadBatchViewModel
        //    {
        //        ProcessedDates = invalidDates,
        //        ValidPayments = list,
        //        InvalidPayments = invalidList
        //    };

        //    return result;
        //}

        private async Task<LoadBatchViewModel> LoadBatchMethodStandard(List<IFormFile> files, string clientId, Guid formatId)
        {
            var batchFormat = await _entityLoadFormatService.Get(formatId);

            if (batchFormat.IsPostgraduateFormat)//IF IS POSGRADE
            {
                return await LoadBatchMethodOtherDatabase(files, clientId, formatId);
            }
            var concepts = await _context.Concepts
                .Select(x => new
                {
                    x.Id,
                    x.BankCode,
                    x.Description,
                    x.CurrentAccountId
                }).ToListAsync();

            var currentAccounts = await _currentAccountService.GetAll();
            var dates = await _paymentService.GetAllBankPaymentDates(formatId);

            var entityCode = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.ENTITY_CODE);

            var list = new List<BankTemporalPayment>();
            var invalidList = new List<BankTemporalPayment>();
            var invalidDates = new List<DateTime>();

            var totalBytes = files.Sum(x => x.Length);
            var totalReadBytes = 0;

            var invalidExcelFormat = false;

            var users = await _context.Users
                .Select(x => new
                {
                    x.Id,
                    x.UserName,
                    x.Document,
                    x.FullName,
                    x.Dni
                }).ToListAsync();

            var students = await _context.Students
                .Select(x => new
                {
                    x.User.Id,
                    x.User.UserName,
                    x.User.Document,
                    x.User.FullName,
                    x.User.Dni
                }).ToListAsync();

            var externalUsers = await _context.ExternalUsers
                .Select(x => new
                {
                    x.Id,
                    x.DocumentNumber
                }).ToListAsync();

            foreach (var file in files)
            {
                var fileBytes = file.Length;
                if (batchFormat.DocumentType == ConstantHelpers.Treasury.EntityLoadFormat.DocumentType.TXT)
                {
                    using (var reader = new StreamReader(file.OpenReadStream()))
                    {
                        var readerBytes = reader.BaseStream.Length;

                        while (reader.Peek() >= 0)
                        {
                            var line = await reader.ReadLineAsync();

                            //var uniEje = line.Substring(0, 3);
                            var codAlu = line.Truncate(batchFormat.UserNameStartIndex - 1, batchFormat.UserNameLength); //usado
                            var secuen = line.Truncate(batchFormat.SecuenceCodeStartIndex - 1, batchFormat.SecuenceCodeLength); //usado
                            //var tipDoc = line.Substring(25, 2);
                            //var situac = line.Substring(27, 8);
                            var conceptBankCode = "";
                            if (batchFormat.ConceptBankCodeStartIndex.HasValue && batchFormat.ConceptBankCodeLength > 0)
                                conceptBankCode = line.Truncate(batchFormat.ConceptBankCodeStartIndex.Value - 1, batchFormat.ConceptBankCodeLength.Value); //usado

                            //if (ConstantHelpers.GENERAL.Institution.Value == ConstantHelpers.Institution.UNCP)
                            //{
                            //    if (conceptBankCode.TrimStart(new char[] { '0' }) != "56"
                            //        && conceptBankCode.TrimStart(new char[] { '0' }) != "57"
                            //        && conceptBankCode.TrimStart(new char[] { '0' }) != "343")
                            //    {
                            //        continue;
                            //    }
                            //}

                            //var tipPer = line.Substring(43, 2);
                            //var sede = line.Substring(45, 2);
                            var numDoc = line.Truncate(batchFormat.ClientDocumentStartIndex - 1, batchFormat.ClientDocumentLength); //usado

                            var total = 0.00M;
                            if (batchFormat.IsAmountSeparated)
                            {
                                var impPag1 = line.Truncate(batchFormat.IntegerPartAmountStartIndex - 1, batchFormat.IntegerPartAmountLength); //usado
                                var impPag2 = line.Truncate(batchFormat.DecimalPartAmountStartIndex - 1, batchFormat.DecimalPartAmountLength); //usado
                                var stringamount = $"{impPag1}.{impPag2}";
                                var impt1 = decimal.TryParse(stringamount, out decimal resultImpt1);
                                if (impt1) total += resultImpt1;
                            }
                            else
                            {
                                var impPag = line.Truncate(batchFormat.TotalAmountStartIndex - 1, batchFormat.TotalAmountLength);
                                var impt1 = decimal.TryParse(impPag, out decimal resultImpt1);
                                if (impt1) total += (resultImpt1 / 100M);
                            }
                            //var tipPag = line.Substring(77, 1);
                            //var forPag = line.Substring(78, 1);
                            var fecPag = line.Truncate(batchFormat.DateStartIndex - 1, batchFormat.DateLength); //usado
                            var horPag = line.Truncate(batchFormat.TimeStartIndex - 1, batchFormat.TimeLength); //usado
                            var codCaj = batchFormat.CashierCodeStartIndex.HasValue && batchFormat.CashierCodeLength > 0
                                ? line.Truncate(batchFormat.CashierCodeStartIndex.Value - 1, batchFormat.CashierCodeLength.Value)
                                : ""; //usado
                            var codAge = batchFormat.AgentCodeStartIndex.HasValue && batchFormat.AgentCodeLength > 0
                                ? line.Truncate(batchFormat.AgentCodeStartIndex.Value - 1, batchFormat.AgentCodeLength.Value)
                                : ""; //usado
                                      //var numChe = line.Substring(101, 8);
                                      //var codBan = line.Substring(109, 3);
                            var condic = batchFormat.BankConditionStartIndex.HasValue && batchFormat.BankConditionLength > 0
                                ? line.Truncate(batchFormat.BankConditionStartIndex.Value - 1, batchFormat.BankConditionLength.Value)
                                : ""; //usado
                                      //var fecEnv = line.Substring(113, 8);
                            var nombre = line.Truncate(batchFormat.ClientNameStartIndex - 1, batchFormat.ClientNameLength); //usado//addslashes()
                            var cuenta = batchFormat.CurrentAccountStartIndex.HasValue && batchFormat.CurrentAccountLength > 0
                                ? line.Truncate(batchFormat.CurrentAccountStartIndex.Value - 1, batchFormat.CurrentAccountLength.Value)
                                : "";//usado
                            var currentAccount = currentAccounts.FirstOrDefault(x => x.Name.Replace("-", "").ToUpper() == cuenta.ToUpper());

                            var date = DateTime.ParseExact(fecPag, "yyyyMMdd", CultureInfo.InvariantCulture);
                            var time = TimeSpan.MinValue;

                            if (horPag != "0" && !string.IsNullOrEmpty(horPag))
                            {
                                time = TimeSpan.ParseExact(horPag, "hhmmss", CultureInfo.InvariantCulture);
                            }

                            if (dates.Any(x => x == date.Date))
                            {
                                if (!invalidDates.Contains(date.Date)) invalidDates.Add(date.Date);
                                continue;
                            }

                            //if (currentPayments.Any(x => x == secuen))
                            //{
                            //    continue;
                            //}

                            if (batchFormat.EntityCodeStartIndex.HasValue && batchFormat.EntityCodeLength > 0 && !string.IsNullOrEmpty(entityCode))
                            {
                                var code = line.Truncate(batchFormat.EntityCodeStartIndex.Value - 1, batchFormat.EntityCodeLength.Value);
                                if (code.ToUpper() != entityCode.ToUpper())
                                {
                                    var invalidpayment = new BankTemporalPayment
                                    {
                                        ConceptId = null,
                                        CurrentAccountId = currentAccount != null ? currentAccount.Id : (Guid?)null,
                                        CurrentAccountName = currentAccount != null ? currentAccount.Name : "",
                                        Code = conceptBankCode.TrimStart(new char[] { '0' }),
                                        Description = "COD. DE ENTIDAD INCORRECTO",
                                        UserId = null,
                                        UserCode = "",
                                        UserFullName = "",
                                        ExternalUserId = null,
                                        Type = ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                                        Date = $"{date:dd/MM/yyyy}",
                                        Amount = total,
                                        SecuenceCode = secuen,
                                        Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
                                        BankAgentCode = codAge,
                                        BankCashierCode = codCaj,
                                        BankCondition = condic,
                                        IsValid = false,
                                        EntityLoadFormatId = formatId
                                    };
                                    invalidList.Add(invalidpayment);
                                    continue;
                                }
                            }

                            var userCode = codAlu.Replace(" ", string.Empty);

                            string userId = null;
                            var userName = "";
                            var userFullName = "";
                            var externalUserId = (Guid?)null;

                            if (batchFormat.UserIdentifier == ConstantHelpers.Treasury.EntityLoadFormat.UserIdentifier.USERNAME)
                            {
                                //user = await _userService.GetByUserNameWithoutSpecialChars(codAlu.Replace(" ", string.Empty));
                                userCode = userCode.Replace(".", string.Empty).Replace("-", string.Empty).Replace("_", string.Empty);

                                var user = users
                                  .Where(x => x.UserName.Replace(".", string.Empty).Replace("-", string.Empty).Replace("_", string.Empty) == userCode)
                                  .FirstOrDefault();

                                if (user != null)
                                {
                                    userId = user.Id;
                                    userName = user.UserName;
                                    userFullName = user.FullName;
                                }
                            }
                            else if (batchFormat.UserIdentifier == ConstantHelpers.Treasury.EntityLoadFormat.UserIdentifier.DOCUMENT)
                            {
                                //user = await _studentService.BankBatchUserByDocument(codAlu.Replace(" ", string.Empty), batchFormat.UserNameLength);
                                var paddedDocument = userCode.PadLeft(batchFormat.UserNameLength, '0');
                                var sqlPad = new string('0', batchFormat.UserNameLength);

                                var user = students
                                       .Where(x => (sqlPad + x.Dni).EndsWith(paddedDocument)
                                               || x.Dni == userCode
                                               || (sqlPad + x.Document).EndsWith(paddedDocument)
                                               || x.Document == userCode
                                       )
                                       .FirstOrDefault();

                                if (user != null)
                                {
                                    userId = user.Id;
                                    userName = user.UserName;
                                    userFullName = user.FullName;
                                }
                            }
                            else
                            {
                                //user = await _userService.GetByUserNameWithoutSpecialChars(codAlu.Replace(" ", string.Empty));
                                //if (user == null) user = await _studentService.BankBatchUserByDocument(codAlu.Replace(" ", string.Empty), batchFormat.UserNameLength);

                                userCode = userCode.Replace(".", string.Empty).Replace("-", string.Empty).Replace("_", string.Empty);
                                var user = users
                                  .Where(x => x.UserName.Replace(".", string.Empty).Replace("-", string.Empty).Replace("_", string.Empty) == userCode)
                                  .FirstOrDefault();

                                if (user != null)
                                {
                                    userId = user.Id;
                                    userName = user.UserName;
                                    userFullName = user.FullName;
                                }
                                else
                                {
                                    var paddedDocument = userCode.PadLeft(batchFormat.UserNameLength, '0');
                                    var sqlPad = new string('0', batchFormat.UserNameLength);

                                    var student = students
                                           .Where(x => (sqlPad + x.Dni).EndsWith(paddedDocument)
                                                   || x.Dni == userCode
                                                   || (sqlPad + x.Document).EndsWith(paddedDocument)
                                                   || x.Document == userCode
                                           )
                                           .FirstOrDefault();

                                    if (student != null)
                                    {
                                        userId = user.Id;
                                        userName = user.UserName;
                                        userFullName = user.FullName;
                                    }
                                }
                            }

                            if (string.IsNullOrEmpty(userId))
                            {
                                var externalUser = externalUsers.FirstOrDefault(x => x.DocumentNumber == numDoc);

                                if (externalUser == null)
                                {
                                    var newExternalUser = new ExternalUser
                                    {
                                        DocumentNumber = numDoc,
                                        DocumentType = ConstantHelpers.DOCUMENT_TYPES.DNI,
                                        Name = nombre,
                                        FullName = nombre
                                    };
                                    await _externalUserService.Insert(newExternalUser);

                                    externalUser = new
                                    {
                                        newExternalUser.Id,
                                        newExternalUser.DocumentNumber
                                    };

                                    externalUsers.Add(externalUser);
                                }

                                externalUserId = externalUser.Id;
                                userName = numDoc;
                                userFullName = nombre;
                            }

                            if (!string.IsNullOrEmpty(conceptBankCode))
                            {
                                var concept = concepts.FirstOrDefault(x => x.BankCode != null && x.BankCode.TrimStart(new char[] { '0' }) == conceptBankCode.TrimStart(new char[] { '0' }));

                                if (concept == null)
                                {
                                    var invalidpayment = new BankTemporalPayment
                                    {
                                        ConceptId = null,
                                        CurrentAccountId = currentAccount != null ? currentAccount.Id : (Guid?)null,
                                        CurrentAccountName = currentAccount != null ? currentAccount.Name : "",
                                        Code = conceptBankCode.TrimStart(new char[] { '0' }),
                                        Description = "COD. BANCO DEL CONCEPTO NO ENCONTRADO",
                                        UserId = userId,
                                        UserCode = userName,
                                        UserFullName = userFullName,
                                        ExternalUserId = externalUserId,
                                        Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                                        Date = $"{date:dd/MM/yyyy}",
                                        Amount = total,
                                        SecuenceCode = secuen,
                                        Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
                                        BankAgentCode = codAge,
                                        BankCashierCode = codCaj,
                                        BankCondition = condic,
                                        IsValid = false,
                                        EntityLoadFormatId = formatId
                                    };
                                    invalidList.Add(invalidpayment);
                                    continue;
                                }

                                if (currentAccount == null)
                                    currentAccount = currentAccounts.FirstOrDefault(x => x.Id == concept.CurrentAccountId);

                                var payment = new BankTemporalPayment
                                {
                                    ConceptId = concept.Id,
                                    CurrentAccountId = currentAccount != null ? currentAccount.Id : (Guid?)null,
                                    CurrentAccountName = currentAccount != null ? currentAccount.Name : "",
                                    Code = concept.BankCode,
                                    Description = concept.Description,
                                    UserId = userId,
                                    UserCode = userName,
                                    UserFullName = userFullName,
                                    ExternalUserId = externalUserId,
                                    Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                                    Date = $"{date:dd/MM/yyyy}",
                                    Amount = total,
                                    SecuenceCode = secuen,
                                    Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
                                    BankAgentCode = codAge,
                                    BankCashierCode = codCaj,
                                    BankCondition = condic,
                                    IsValid = true,
                                    EntityLoadFormatId = formatId
                                };

                                list.Add(payment);
                            }
                            else
                            {
                                var invalidpayment = new BankTemporalPayment
                                {
                                    ConceptId = null,
                                    CurrentAccountId = currentAccount != null ? currentAccount.Id : (Guid?)null,
                                    CurrentAccountName = currentAccount != null ? currentAccount.Name : "",
                                    Code = "",
                                    Description = "NO POSEE CÓDIGO DE BANCO DE CONCEPTO",
                                    UserId = userId,
                                    UserCode = userName,
                                    UserFullName = userFullName,
                                    ExternalUserId = externalUserId,
                                    Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                                    Date = $"{date:dd/MM/yyyy}",
                                    Amount = total,
                                    SecuenceCode = secuen,
                                    Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
                                    BankAgentCode = codAge,
                                    BankCashierCode = codCaj,
                                    BankCondition = condic,
                                    IsValid = false,
                                    EntityLoadFormatId = formatId
                                };
                                invalidList.Add(invalidpayment);
                            }

                            totalReadBytes += System.Text.Encoding.UTF8.GetByteCount(line);

                            Progress = (int)(totalReadBytes / (float)totalBytes * 100.0);
                            await _progressHubContext.Clients.Client(clientId).SendAsync("updateProgressBar", Progress);
                        }
                    }
                }
                else if (batchFormat.DocumentType == ConstantHelpers.Treasury.EntityLoadFormat.DocumentType.EXCEL)
                {
                    var extension = Path.GetExtension(file.FileName);
                    if (extension != ".xlsx")
                    {
                        invalidExcelFormat = true;
                        continue;
                    }

                    using (var spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
                    {
                        var workbookPart = spreadsheetDocument.WorkbookPart;

                        foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                        {
                            if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart)) continue;

                            foreach (var row in wsPart.Worksheet.Descendants<Row>())
                            {
                                var cells = row.Elements<Cell>();
                                if (!cells.Any())
                                    continue;

                                // Obtiene la referencia de celda en base a los índices de fila y columna
                                var codAlu = OpenXmlHelpers.Excel.GetCellValue(cells.FirstOrDefault(x => x.CellReference == GetCellReference(batchFormat.UserNameStartIndex, (int)row.RowIndex.Value)));
                                var secuen = OpenXmlHelpers.Excel.GetCellValue(cells.FirstOrDefault(x => x.CellReference == GetCellReference(batchFormat.SecuenceCodeStartIndex, (int)row.RowIndex.Value)));
                                var conceptBankCode = "";
                                if (batchFormat.ConceptBankCodeStartIndex.HasValue)
                                    conceptBankCode = OpenXmlHelpers.Excel.GetCellValue(cells.FirstOrDefault(x => x.CellReference == GetCellReference(batchFormat.ConceptBankCodeStartIndex.Value, (int)row.RowIndex.Value)));
                                var numDoc = OpenXmlHelpers.Excel.GetCellValue(cells.FirstOrDefault(x => x.CellReference == GetCellReference(batchFormat.ClientDocumentStartIndex, (int)row.RowIndex.Value)));

                                var total = 0.00M;
                                if (batchFormat.IsAmountSeparated)
                                {
                                    var impPag1 = OpenXmlHelpers.Excel.GetCellValue(cells.FirstOrDefault(x => x.CellReference == GetCellReference(batchFormat.IntegerPartAmountStartIndex, (int)row.RowIndex.Value)));
                                    var impPag2 = OpenXmlHelpers.Excel.GetCellValue(cells.FirstOrDefault(x => x.CellReference == GetCellReference(batchFormat.DecimalPartAmountStartIndex, (int)row.RowIndex.Value)));
                                    var stringamount = $"{impPag1}.{impPag2}";
                                    var impt1 = decimal.TryParse(stringamount, out decimal resultImpt1);
                                    if (impt1) total += resultImpt1;
                                }
                                else
                                {
                                    var impPag = OpenXmlHelpers.Excel.GetCellValue(cells.FirstOrDefault(x => x.CellReference == GetCellReference(batchFormat.TotalAmountStartIndex, (int)row.RowIndex.Value)));
                                    var impt1 = decimal.TryParse(impPag, out decimal resultImpt1);
                                    //if (impt1) total += (resultImpt1 / 100M); //esto solo aplicaria en txt donde la parte entera y decimal no estan separadas por punto
                                    if (impt1)
                                        total = resultImpt1;
                                }

                                var fecPag = OpenXmlHelpers.Excel.GetCellValue(cells.FirstOrDefault(x => x.CellReference == GetCellReference(batchFormat.DateStartIndex, (int)row.RowIndex.Value)));
                                var date = DateTime.MinValue;
                                if (!string.IsNullOrEmpty(fecPag) && fecPag != "NULL" && fecPag != "00/00/0000")
                                {
                                    try
                                    {
                                        var dateIsNumber = int.TryParse(fecPag, out int n);
                                        if (dateIsNumber) date = DateTime.FromOADate(int.Parse(fecPag));
                                        else date = DateTime.ParseExact(fecPag, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                                    }
                                    catch (Exception)
                                    {
                                        try
                                        {
                                            date = DateTime.ParseExact(fecPag, "yyyyMMdd", CultureInfo.InvariantCulture);
                                        }
                                        catch (Exception)
                                        {
                                            var invalidpayment = new BankTemporalPayment
                                            {
                                                ConceptId = null,
                                                CurrentAccountId = null,
                                                CurrentAccountName = "",
                                                Code = "",
                                                Description = "FORMATO DE FECHA INVÁLIDO",
                                                UserId = null,
                                                UserCode = "",
                                                UserFullName = "",
                                                ExternalUserId = null,
                                                Type = ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                                                Date = fecPag,
                                                Amount = total,
                                                SecuenceCode = secuen,
                                                Time = null,
                                                BankAgentCode = null,
                                                BankCashierCode = null,
                                                BankCondition = null,
                                                IsValid = false,
                                                EntityLoadFormatId = formatId
                                            };
                                            invalidList.Add(invalidpayment);
                                            continue;
                                        }
                                    }
                                }

                                var time = TimeSpan.MinValue;
                                var horPag = OpenXmlHelpers.Excel.GetCellValue(cells.FirstOrDefault(x => x.CellReference == GetCellReference(batchFormat.TimeStartIndex, (int)row.RowIndex.Value)));
                                if (horPag != "0" && !string.IsNullOrEmpty(horPag))
                                {
                                    //time = TimeSpan.ParseExact(horPag, "hhmmss", CultureInfo.InvariantCulture);
                                    var isFormatedTime = TimeSpan.TryParseExact(horPag, "hhmmss", null, out time);
                                    if (!isFormatedTime)
                                    {
                                        isFormatedTime = TimeSpan.TryParseExact(horPag, "g", CultureInfo.InvariantCulture, out time);

                                        if (!isFormatedTime)
                                        {
                                            try
                                            {
                                                var oADate = DateTime.FromOADate(double.Parse(horPag));
                                                time = oADate.TimeOfDay;
                                            }
                                            catch (Exception)
                                            {
                                                var invalidpayment = new BankTemporalPayment
                                                {
                                                    ConceptId = null,
                                                    CurrentAccountId = null,
                                                    CurrentAccountName = "",
                                                    Code = "",
                                                    Description = "FORMATO DE HORA INVÁLIDO",
                                                    UserId = null,
                                                    UserCode = "",
                                                    UserFullName = "",
                                                    ExternalUserId = null,
                                                    Type = ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                                                    Date = $"{date:dd/MM/yyyy}",
                                                    Amount = total,
                                                    SecuenceCode = secuen,
                                                    Time = null,
                                                    BankAgentCode = null,
                                                    BankCashierCode = null,
                                                    BankCondition = null,
                                                    IsValid = false,
                                                    EntityLoadFormatId = formatId
                                                };
                                                invalidList.Add(invalidpayment);
                                                continue;
                                            }
                                        }
                                    }
                                }

                                var codCaj = batchFormat.CashierCodeStartIndex >= 0
                                    ? OpenXmlHelpers.Excel.GetCellValue(cells.FirstOrDefault(x => x.CellReference == GetCellReference(batchFormat.CashierCodeStartIndex.Value, (int)row.RowIndex.Value)))
                                    : "";
                                var codAge = batchFormat.AgentCodeStartIndex >= 0
                                    ? OpenXmlHelpers.Excel.GetCellValue(cells.FirstOrDefault(x => x.CellReference == GetCellReference(batchFormat.AgentCodeStartIndex.Value, (int)row.RowIndex.Value)))
                                    : "";
                                var condic = batchFormat.BankConditionStartIndex >= 0
                                    ? OpenXmlHelpers.Excel.GetCellValue(cells.FirstOrDefault(x => x.CellReference == GetCellReference(batchFormat.BankConditionStartIndex.Value, (int)row.RowIndex.Value)))
                                    : "";
                                var nombre = OpenXmlHelpers.Excel.GetCellValue(cells.FirstOrDefault(x => x.CellReference == GetCellReference(batchFormat.ClientNameStartIndex, (int)row.RowIndex.Value)));
                                var cuenta = batchFormat.CurrentAccountStartIndex >= 0
                                    ? OpenXmlHelpers.Excel.GetCellValue(cells.FirstOrDefault(x => x.CellReference == GetCellReference(batchFormat.CurrentAccountStartIndex.Value, (int)row.RowIndex.Value)))
                                    : "";
                                var currentAccount = currentAccounts.FirstOrDefault(x => x.Name.Replace("-", "").ToUpper() == cuenta.ToUpper());

                                if (dates.Any(x => x == date.Date))
                                {
                                    if (!invalidDates.Contains(date.Date)) invalidDates.Add(date.Date);
                                    continue;
                                }

                                //if (currentPayments.Any(x => x == secuen))
                                //{
                                //    continue;
                                //}

                                if (batchFormat.EntityCodeStartIndex.HasValue && batchFormat.EntityCodeStartIndex >= 0 && !string.IsNullOrEmpty(entityCode))
                                {
                                    var code = OpenXmlHelpers.Excel.GetCellValue(cells.FirstOrDefault(x => x.CellReference == GetCellReference(batchFormat.EntityCodeStartIndex.Value, (int)row.RowIndex.Value)));

                                    if (code.ToUpper() != entityCode.ToUpper())
                                    {
                                        var invalidpayment = new BankTemporalPayment
                                        {
                                            ConceptId = null,
                                            CurrentAccountId = currentAccount != null ? currentAccount.Id : (Guid?)null,
                                            CurrentAccountName = currentAccount != null ? currentAccount.Name : "",
                                            Code = conceptBankCode.TrimStart(new char[] { '0' }),
                                            Description = "COD. DE ENTIDAD INCORRECTO",
                                            UserId = null,
                                            UserCode = "",
                                            UserFullName = "",
                                            ExternalUserId = null,
                                            Type = ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                                            Date = $"{date:dd/MM/yyyy}",
                                            Amount = total,
                                            SecuenceCode = secuen,
                                            Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
                                            BankAgentCode = codAge,
                                            BankCashierCode = codCaj,
                                            BankCondition = condic,
                                            IsValid = false,
                                            EntityLoadFormatId = formatId
                                        };
                                        invalidList.Add(invalidpayment);
                                        continue;
                                    }
                                }

                                var userCode = codAlu.Replace(" ", string.Empty);

                                string userId = null;
                                var userName = "";
                                var userFullName = "";
                                var externalUserId = (Guid?)null;

                                if (batchFormat.UserIdentifier == ConstantHelpers.Treasury.EntityLoadFormat.UserIdentifier.USERNAME)
                                {
                                    userCode = userCode.Replace(".", string.Empty).Replace("-", string.Empty).Replace("_", string.Empty);
                                    var user = users
                                      .Where(x => x.UserName.Replace(".", string.Empty).Replace("-", string.Empty).Replace("_", string.Empty) == userCode)
                                      .FirstOrDefault();

                                    if (user != null)
                                    {
                                        userId = user.Id;
                                        userName = user.UserName;
                                        userFullName = user.FullName;
                                    }
                                }
                                else if (batchFormat.UserIdentifier == ConstantHelpers.Treasury.EntityLoadFormat.UserIdentifier.DOCUMENT)
                                {
                                    var paddedDocument = userCode.PadLeft(batchFormat.UserNameLength, '0');
                                    var sqlPad = new string('0', batchFormat.UserNameLength);
                                    var user = students
                                           .Where(x => (sqlPad + x.Dni).EndsWith(paddedDocument)
                                                   || x.Dni == userCode
                                                   || (sqlPad + x.Document).EndsWith(paddedDocument)
                                                   || x.Document == userCode
                                           )
                                           .FirstOrDefault();

                                    if (user != null)
                                    {
                                        userId = user.Id;
                                        userName = user.UserName;
                                        userFullName = user.FullName;
                                    }
                                }
                                else
                                {
                                    userCode = userCode.Replace(".", string.Empty).Replace("-", string.Empty).Replace("_", string.Empty);
                                    var user = users
                                      .Where(x => x.UserName.Replace(".", string.Empty).Replace("-", string.Empty).Replace("_", string.Empty) == userCode)
                                      .FirstOrDefault();

                                    if (user != null)
                                    {
                                        userId = user.Id;
                                        userName = user.UserName;
                                        userFullName = user.FullName;
                                    }
                                    else
                                    {
                                        var paddedDocument = userCode.PadLeft(batchFormat.UserNameLength, '0');
                                        var sqlPad = new string('0', batchFormat.UserNameLength);

                                        var student = students
                                               .Where(x => (sqlPad + x.Dni).EndsWith(paddedDocument)
                                                       || x.Dni == userCode
                                                       || (sqlPad + x.Document).EndsWith(paddedDocument)
                                                       || x.Document == userCode
                                               )
                                               .FirstOrDefault();

                                        if (student != null)
                                        {
                                            userId = user.Id;
                                            userName = user.UserName;
                                            userFullName = user.FullName;
                                        }
                                    }
                                }

                                if (string.IsNullOrEmpty(userId))
                                {
                                    //numDoc = numDoc.Substring(7);

                                    var externalUser = externalUsers.FirstOrDefault(x => x.DocumentNumber == numDoc);

                                    if (externalUser == null)
                                    {
                                        var newExternalUser = new ExternalUser
                                        {
                                            DocumentNumber = numDoc,
                                            DocumentType = ConstantHelpers.DOCUMENT_TYPES.DNI,
                                            Name = nombre,
                                            FullName = nombre
                                        };
                                        await _externalUserService.Insert(newExternalUser);

                                        externalUser = new
                                        {
                                            newExternalUser.Id,
                                            newExternalUser.DocumentNumber
                                        };

                                        externalUsers.Add(externalUser);
                                    }

                                    externalUserId = externalUser.Id;
                                    userName = numDoc;
                                    userFullName = nombre;
                                }

                                if (!string.IsNullOrEmpty(conceptBankCode))
                                {
                                    var concept = concepts.FirstOrDefault(x => x.BankCode != null && x.BankCode.TrimStart(new char[] { '0' }) == conceptBankCode.TrimStart(new char[] { '0' }));
                                    if (concept == null)
                                    {
                                        var invalidpayment = new BankTemporalPayment
                                        {
                                            ConceptId = null,
                                            CurrentAccountId = currentAccount != null ? currentAccount.Id : (Guid?)null,
                                            CurrentAccountName = currentAccount != null ? currentAccount.Name : "",
                                            Code = conceptBankCode.TrimStart(new char[] { '0' }),
                                            Description = "COD. BANCO DEL CONCEPTO NO ENCONTRADO",
                                            UserId = userId,
                                            UserCode = userName,
                                            UserFullName = userFullName,
                                            ExternalUserId = externalUserId,
                                            Type = ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                                            Date = $"{date:dd/MM/yyyy}",
                                            Amount = total,
                                            SecuenceCode = secuen,
                                            Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
                                            BankAgentCode = codAge,
                                            BankCashierCode = codCaj,
                                            BankCondition = condic,
                                            IsValid = false,
                                            EntityLoadFormatId = formatId
                                        };
                                        invalidList.Add(invalidpayment);
                                        continue;
                                    }

                                    if (currentAccount == null)
                                        currentAccount = currentAccounts.FirstOrDefault(x => x.Id == concept.CurrentAccountId);

                                    var payment = new BankTemporalPayment
                                    {
                                        ConceptId = concept.Id,
                                        CurrentAccountId = currentAccount.Id,
                                        CurrentAccountName = currentAccount.Name,
                                        Code = concept.BankCode,
                                        Description = concept.Description,
                                        UserId = userId,
                                        UserCode = userName,
                                        UserFullName = userFullName,
                                        ExternalUserId = externalUserId,
                                        Type = ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                                        Date = $"{date:dd/MM/yyyy}",
                                        Amount = total,
                                        SecuenceCode = secuen,
                                        Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
                                        BankAgentCode = codAge,
                                        BankCashierCode = codCaj,
                                        BankCondition = condic,
                                        IsValid = true,
                                        EntityLoadFormatId = formatId
                                    };

                                    list.Add(payment);
                                }
                                else
                                {
                                    var invalidpayment = new BankTemporalPayment
                                    {
                                        ConceptId = null,
                                        CurrentAccountId = currentAccount != null ? currentAccount.Id : (Guid?)null,
                                        CurrentAccountName = currentAccount != null ? currentAccount.Name : "",
                                        Code = "",
                                        Description = "NO POSEE CÓDIGO DE BANCO DE CONCEPTO",
                                        UserId = userId,
                                        UserCode = userName,
                                        UserFullName = userFullName,
                                        ExternalUserId = externalUserId,
                                        Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                                        Date = $"{date:dd/MM/yyyy}",
                                        Amount = total,
                                        SecuenceCode = secuen,
                                        Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
                                        BankAgentCode = codAge,
                                        BankCashierCode = codCaj,
                                        BankCondition = condic,
                                        IsValid = false,
                                        EntityLoadFormatId = formatId
                                    };
                                    invalidList.Add(invalidpayment);
                                }
                            }
                        }
                    }

                    //using (var workbook = new XLWorkbook(file.OpenReadStream()))
                    //{
                    //    foreach (var worksheet in workbook.Worksheets)
                    //    {
                    //        foreach (var row in worksheet.Rows())
                    //        {
                    //            if (row.CellCount() == 0)
                    //                continue;

                    //            var codAlu = row.Cell(batchFormat.UserNameStartIndex + 1).Value.ToString();
                    //            var secuen = row.Cell(batchFormat.SecuenceCodeStartIndex + 1).Value.ToString();
                    //            var conceptBankCode = "";
                    //            if (batchFormat.ConceptBankCodeStartIndex.HasValue)
                    //                conceptBankCode = row.Cell(batchFormat.ConceptBankCodeStartIndex.Value + 1).Value.ToString();
                    //            var numDoc = row.Cell(batchFormat.ClientDocumentStartIndex + 1).Value.ToString();

                    //            var total = 0.00M;
                    //            if (batchFormat.IsAmountSeparated)
                    //            {
                    //                var impPag1 = row.Cell(batchFormat.IntegerPartAmountStartIndex + 1).Value.ToString();
                    //                var impPag2 = row.Cell(batchFormat.DecimalPartAmountStartIndex + 1).Value.ToString();
                    //                var stringamount = $"{impPag1}.{impPag2}";
                    //                var impt1 = decimal.TryParse(stringamount, out decimal resultImpt1);
                    //                if (impt1) total += resultImpt1;
                    //            }
                    //            else
                    //            {
                    //                var impPag = row.Cell(batchFormat.TotalAmountStartIndex + 1).Value.ToString();
                    //                var impt1 = decimal.TryParse(impPag, out decimal resultImpt1);
                    //                //if (impt1) total += (resultImpt1 / 100M); //esto solo aplicaria en txt donde la parte entera y decimal no estan separadas por punto
                    //                if (impt1)
                    //                    total = resultImpt1;
                    //            }

                    //            var fecPag = row.Cell(batchFormat.DateStartIndex + 1).Value.ToString();
                    //            var date = DateTime.MinValue;
                    //            if (!string.IsNullOrEmpty(fecPag) && fecPag != "NULL" && fecPag != "00/00/0000")
                    //            {
                    //                try
                    //                {
                    //                    date = row.Cell(batchFormat.DateStartIndex + 1).GetDateTime();
                    //                }
                    //                catch (Exception)
                    //                {

                    //                    try
                    //                    {
                    //                        var dateIsNumber = int.TryParse(fecPag, out int n);
                    //                        if (dateIsNumber) date = DateTime.FromOADate(int.Parse(fecPag));
                    //                        else date = DateTime.ParseExact(fecPag, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    //                    }
                    //                    catch (Exception)
                    //                    {
                    //                        try
                    //                        {
                    //                            date = DateTime.ParseExact(fecPag, "yyyyMMdd", CultureInfo.InvariantCulture);
                    //                        }
                    //                        catch (Exception)
                    //                        {
                    //                            var invalidpayment = new BankTemporalPayment
                    //                            {
                    //                                ConceptId = null,
                    //                                CurrentAccountId = null,
                    //                                CurrentAccountName = "",
                    //                                Code = "",
                    //                                Description = "FORMATO DE FECHA INVÁLIDO",
                    //                                UserId = null,
                    //                                UserCode = "",
                    //                                UserFullName = "",
                    //                                ExternalUserId = null,
                    //                                Type = ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                    //                                Date = fecPag,
                    //                                Amount = total,
                    //                                SecuenceCode = secuen,
                    //                                Time = null,
                    //                                BankAgentCode = null,
                    //                                BankCashierCode = null,
                    //                                BankCondition = null,
                    //                                IsValid = false,
                    //                                EntityLoadFormatId = formatId
                    //                            };
                    //                            invalidList.Add(invalidpayment);
                    //                            continue;
                    //                        }
                    //                    }
                    //                }

                    //            }

                    //            var time = TimeSpan.MinValue;
                    //            var horPag = row.Cell(batchFormat.TimeStartIndex + 1).Value.ToString();
                    //            if (horPag != "0" && !string.IsNullOrEmpty(horPag))
                    //            {
                    //                try
                    //                {
                    //                    time = row.Cell(batchFormat.TimeStartIndex + 1).GetTimeSpan();
                    //                }
                    //                catch (Exception)
                    //                {
                    //                    //time = TimeSpan.ParseExact(horPag, "hhmmss", CultureInfo.InvariantCulture);
                    //                    var isFormatedTime = TimeSpan.TryParseExact(horPag, "hhmmss", null, out time);
                    //                    if (!isFormatedTime)
                    //                    {
                    //                        isFormatedTime = TimeSpan.TryParseExact(horPag, "g", CultureInfo.InvariantCulture, out time);

                    //                        if (!isFormatedTime)
                    //                        {
                    //                            try
                    //                            {
                    //                                var oADate = DateTime.FromOADate(double.Parse(horPag));
                    //                                time = oADate.TimeOfDay;
                    //                            }
                    //                            catch (Exception)
                    //                            {
                    //                                var invalidpayment = new BankTemporalPayment
                    //                                {
                    //                                    ConceptId = null,
                    //                                    CurrentAccountId = null,
                    //                                    CurrentAccountName = "",
                    //                                    Code = "",
                    //                                    Description = "FORMATO DE HORA INVÁLIDO",
                    //                                    UserId = null,
                    //                                    UserCode = "",
                    //                                    UserFullName = "",
                    //                                    ExternalUserId = null,
                    //                                    Type = ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                    //                                    Date = $"{date:dd/MM/yyyy}",
                    //                                    Amount = total,
                    //                                    SecuenceCode = secuen,
                    //                                    Time = null,
                    //                                    BankAgentCode = null,
                    //                                    BankCashierCode = null,
                    //                                    BankCondition = null,
                    //                                    IsValid = false,
                    //                                    EntityLoadFormatId = formatId
                    //                                };
                    //                                invalidList.Add(invalidpayment);
                    //                                continue;
                    //                            }
                    //                        }
                    //                    }
                    //                }
                    //            }

                    //            var codCaj = batchFormat.CashierCodeStartIndex >= 0
                    //                ? row.Cell(batchFormat.CashierCodeStartIndex.Value + 1).Value.ToString()
                    //                : "";
                    //            var codAge = batchFormat.AgentCodeStartIndex >= 0
                    //                ? row.Cell(batchFormat.AgentCodeStartIndex.Value + 1).Value.ToString()
                    //                : "";
                    //            var condic = batchFormat.BankConditionStartIndex >= 0
                    //                ? row.Cell(batchFormat.BankConditionStartIndex.Value + 1).Value.ToString()
                    //                : "";
                    //            var nombre = row.Cell(batchFormat.ClientNameStartIndex + 1).Value.ToString();
                    //            var cuenta = batchFormat.CurrentAccountStartIndex >= 0
                    //                ? row.Cell(batchFormat.CurrentAccountStartIndex.Value + 1).Value.ToString()
                    //                : "";
                    //            var currentAccount = currentAccounts.FirstOrDefault(x => x.Name.Replace("-", "").ToUpper() == cuenta.ToUpper());

                    //            if (dates.Any(x => x == date.Date))
                    //            {
                    //                if (!invalidDates.Contains(date.Date)) invalidDates.Add(date.Date);
                    //                continue;
                    //            }

                    //            //if (currentPayments.Any(x => x == secuen))
                    //            //{
                    //            //    continue;
                    //            //}

                    //            if (batchFormat.EntityCodeStartIndex.HasValue && batchFormat.EntityCodeStartIndex >= 0 && !string.IsNullOrEmpty(entityCode))
                    //            {
                    //                var code = row.Cell(batchFormat.EntityCodeStartIndex.Value + 1).Value.ToString();
                    //                if (code.ToUpper() != entityCode.ToUpper())
                    //                {
                    //                    var invalidpayment = new BankTemporalPayment
                    //                    {
                    //                        ConceptId = null,
                    //                        CurrentAccountId = currentAccount != null ? currentAccount.Id : (Guid?)null,
                    //                        CurrentAccountName = currentAccount != null ? currentAccount.Name : "",
                    //                        Code = conceptBankCode.TrimStart(new char[] { '0' }),
                    //                        Description = "COD. DE ENTIDAD INCORRECTO",
                    //                        UserId = null,
                    //                        UserCode = "",
                    //                        UserFullName = "",
                    //                        ExternalUserId = null,
                    //                        Type = ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                    //                        Date = $"{date:dd/MM/yyyy}",
                    //                        Amount = total,
                    //                        SecuenceCode = secuen,
                    //                        Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
                    //                        BankAgentCode = codAge,
                    //                        BankCashierCode = codCaj,
                    //                        BankCondition = condic,
                    //                        IsValid = false,
                    //                        EntityLoadFormatId = formatId
                    //                    };
                    //                    invalidList.Add(invalidpayment);
                    //                    continue;
                    //                }
                    //            }

                    //            var userCode = codAlu.Replace(" ", string.Empty);

                    //            string userId = null;
                    //            var userName = "";
                    //            var userFullName = "";
                    //            var externalUserId = (Guid?)null;

                    //            if (batchFormat.UserIdentifier == ConstantHelpers.Treasury.EntityLoadFormat.UserIdentifier.USERNAME)
                    //            {
                    //                userCode = userCode.Replace(".", string.Empty).Replace("-", string.Empty).Replace("_", string.Empty);
                    //                var user = users
                    //                  .Where(x => x.UserName.Replace(".", string.Empty).Replace("-", string.Empty).Replace("_", string.Empty) == userCode)
                    //                  .FirstOrDefault();

                    //                if (user != null)
                    //                {
                    //                    userId = user.Id;
                    //                    userName = user.UserName;
                    //                    userFullName = user.FullName;
                    //                }
                    //            }
                    //            else if (batchFormat.UserIdentifier == ConstantHelpers.Treasury.EntityLoadFormat.UserIdentifier.DOCUMENT)
                    //            {
                    //                var paddedDocument = userCode.PadLeft(batchFormat.UserNameLength, '0');
                    //                var sqlPad = new string('0', batchFormat.UserNameLength);
                    //                var user = students
                    //                       .Where(x => (sqlPad + x.Dni).EndsWith(paddedDocument)
                    //                               || x.Dni == userCode
                    //                               || (sqlPad + x.Document).EndsWith(paddedDocument)
                    //                               || x.Document == userCode
                    //                       )
                    //                       .FirstOrDefault();

                    //                if (user != null)
                    //                {
                    //                    userId = user.Id;
                    //                    userName = user.UserName;
                    //                    userFullName = user.FullName;
                    //                }
                    //            }
                    //            else
                    //            {
                    //                userCode = userCode.Replace(".", string.Empty).Replace("-", string.Empty).Replace("_", string.Empty);
                    //                var user = users
                    //                  .Where(x => x.UserName.Replace(".", string.Empty).Replace("-", string.Empty).Replace("_", string.Empty) == userCode)
                    //                  .FirstOrDefault();

                    //                if (user != null)
                    //                {
                    //                    userId = user.Id;
                    //                    userName = user.UserName;
                    //                    userFullName = user.FullName;
                    //                }
                    //                else
                    //                {
                    //                    var paddedDocument = userCode.PadLeft(batchFormat.UserNameLength, '0');
                    //                    var sqlPad = new string('0', batchFormat.UserNameLength);

                    //                    var student = students
                    //                           .Where(x => (sqlPad + x.Dni).EndsWith(paddedDocument)
                    //                                   || x.Dni == userCode
                    //                                   || (sqlPad + x.Document).EndsWith(paddedDocument)
                    //                                   || x.Document == userCode
                    //                           )
                    //                           .FirstOrDefault();

                    //                    if (student != null)
                    //                    {
                    //                        userId = user.Id;
                    //                        userName = user.UserName;
                    //                        userFullName = user.FullName;
                    //                    }
                    //                }
                    //            }

                    //            if (string.IsNullOrEmpty(userId))
                    //            {
                    //                //numDoc = numDoc.Substring(7);

                    //                var externalUser = externalUsers.FirstOrDefault(x => x.DocumentNumber == numDoc);

                    //                if (externalUser == null)
                    //                {
                    //                    var newExternalUser = new ExternalUser
                    //                    {
                    //                        DocumentNumber = numDoc,
                    //                        DocumentType = ConstantHelpers.DOCUMENT_TYPES.DNI,
                    //                        Name = nombre,
                    //                        FullName = nombre
                    //                    };
                    //                    await _externalUserService.Insert(newExternalUser);

                    //                    externalUser = new
                    //                    {
                    //                        newExternalUser.Id,
                    //                        newExternalUser.DocumentNumber
                    //                    };

                    //                    externalUsers.Add(externalUser);
                    //                }

                    //                externalUserId = externalUser.Id;
                    //                userName = numDoc;
                    //                userFullName = nombre;
                    //            }

                    //            if (!string.IsNullOrEmpty(conceptBankCode))
                    //            {
                    //                var concept = concepts.FirstOrDefault(x => x.BankCode != null && x.BankCode.TrimStart(new char[] { '0' }) == conceptBankCode.TrimStart(new char[] { '0' }));
                    //                if (concept == null)
                    //                {
                    //                    var invalidpayment = new BankTemporalPayment
                    //                    {
                    //                        ConceptId = null,
                    //                        CurrentAccountId = currentAccount != null ? currentAccount.Id : (Guid?)null,
                    //                        CurrentAccountName = currentAccount != null ? currentAccount.Name : "",
                    //                        Code = conceptBankCode.TrimStart(new char[] { '0' }),
                    //                        Description = "COD. BANCO DEL CONCEPTO NO ENCONTRADO",
                    //                        UserId = userId,
                    //                        UserCode = userName,
                    //                        UserFullName = userFullName,
                    //                        ExternalUserId = externalUserId,
                    //                        Type = ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                    //                        Date = $"{date:dd/MM/yyyy}",
                    //                        Amount = total,
                    //                        SecuenceCode = secuen,
                    //                        Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
                    //                        BankAgentCode = codAge,
                    //                        BankCashierCode = codCaj,
                    //                        BankCondition = condic,
                    //                        IsValid = false,
                    //                        EntityLoadFormatId = formatId
                    //                    };
                    //                    invalidList.Add(invalidpayment);
                    //                    continue;
                    //                }

                    //                if (currentAccount == null)
                    //                    currentAccount = currentAccounts.FirstOrDefault(x => x.Id == concept.CurrentAccountId);

                    //                var payment = new BankTemporalPayment
                    //                {
                    //                    ConceptId = concept.Id,
                    //                    CurrentAccountId = currentAccount.Id,
                    //                    CurrentAccountName = currentAccount.Name,
                    //                    Code = concept.BankCode,
                    //                    Description = concept.Description,
                    //                    UserId = userId,
                    //                    UserCode = userName,
                    //                    UserFullName = userFullName,
                    //                    ExternalUserId = externalUserId,
                    //                    Type = ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                    //                    Date = $"{date:dd/MM/yyyy}",
                    //                    Amount = total,
                    //                    SecuenceCode = secuen,
                    //                    Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
                    //                    BankAgentCode = codAge,
                    //                    BankCashierCode = codCaj,
                    //                    BankCondition = condic,
                    //                    IsValid = true,
                    //                    EntityLoadFormatId = formatId
                    //                };

                    //                list.Add(payment);
                    //            }
                    //            else
                    //            {
                    //                var invalidpayment = new BankTemporalPayment
                    //                {
                    //                    ConceptId = null,
                    //                    CurrentAccountId = currentAccount != null ? currentAccount.Id : (Guid?)null,
                    //                    CurrentAccountName = currentAccount != null ? currentAccount.Name : "",
                    //                    Code = "",
                    //                    Description = "NO POSEE CÓDIGO DE BANCO DE CONCEPTO",
                    //                    UserId = userId,
                    //                    UserCode = userName,
                    //                    UserFullName = userFullName,
                    //                    ExternalUserId = externalUserId,
                    //                    Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                    //                    Date = $"{date:dd/MM/yyyy}",
                    //                    Amount = total,
                    //                    SecuenceCode = secuen,
                    //                    Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
                    //                    BankAgentCode = codAge,
                    //                    BankCashierCode = codCaj,
                    //                    BankCondition = condic,
                    //                    IsValid = false,
                    //                    EntityLoadFormatId = formatId
                    //                };
                    //                invalidList.Add(invalidpayment);
                    //            }
                    //        }
                    //    }
                    //}

                    totalReadBytes += (int)fileBytes;

                    Progress = (int)(totalReadBytes / (float)totalBytes * 100.0);
                    await _progressHubContext.Clients.Client(clientId).SendAsync("updateProgressBar", Progress);
                }
            }

            await _bankTemporalPaymentService.InsertRange(list);
            await _bankTemporalPaymentService.InsertRange(invalidList);

            var result = new LoadBatchViewModel
            {
                ProcessedDates = invalidDates,
                ValidPayments = list,
                InvalidPayments = invalidList,
                InvalidExcelFormat = invalidExcelFormat
            };

            return result;
        }

        private async Task<LoadBatchViewModel> LoadBatchMethodOtherDatabase(List<IFormFile> files, string clientId, Guid formatId)
        {
            var batchFormat = await _entityLoadFormatService.Get(formatId);
            var entityCode = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.ENTITY_CODE);

            var currentAccounts = await _currentAccountService.GetAll();
            var dates = await _paymentService.GetAllBankPaymentDates(formatId);

            var externalUsers = await _context.ExternalUsers
                .Select(x => new
                {
                    x.Id,
                    x.DocumentNumber
                }).ToListAsync();

            var list = new List<BankTemporalPayment>();
            var invalidList = new List<BankTemporalPayment>();
            var invalidDates = new List<DateTime>();
            var invalidExcelFormat = false;

            //var concepts = new List<ConceptModel>();
            //using (var httpClient = new HttpClient())
            //{
            //    using (var response = await httpClient.GetAsync($"{PostgraduateApiUrl}/api/PaymentApi/conceptos"))
            //    {
            //        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            //            return new LoadBatchViewModel
            //            {
            //                ProcessedDates = invalidDates,
            //                ValidPayments = list,
            //                InvalidPayments = invalidList,
            //                InvalidExcelFormat = invalidExcelFormat
            //            };

            //        var apiResponse = await response.Content.ReadAsStringAsync();
            //        concepts = JsonConvert.DeserializeObject<List<ConceptModel>>(apiResponse);
            //    }
            //}

            var totalBytes = files.Sum(x => x.Length);
            var totalReadBytes = 0;

            foreach (var file in files)
            {
                var fileBytes = file.Length;
                if (batchFormat.DocumentType == ConstantHelpers.Treasury.EntityLoadFormat.DocumentType.TXT)
                {
                    using (var reader = new StreamReader(file.OpenReadStream()))
                    {
                        var readerBytes = reader.BaseStream.Length;

                        while (reader.Peek() >= 0)
                        {
                            var line = await reader.ReadLineAsync();

                            //var uniEje = line.Substring(0, 3);
                            var codAlu = line.Substring(batchFormat.UserNameStartIndex - 1, batchFormat.UserNameLength); //usado
                            var secuen = line.Substring(batchFormat.SecuenceCodeStartIndex - 1, batchFormat.SecuenceCodeLength); //usado
                            //var tipDoc = line.Substring(25, 2);
                            //var situac = line.Substring(27, 8);
                            var conceptBankCode = "";
                            if (batchFormat.ConceptBankCodeStartIndex.HasValue && batchFormat.ConceptBankCodeLength > 0)
                                conceptBankCode = line.Substring(batchFormat.ConceptBankCodeStartIndex.Value - 1, batchFormat.ConceptBankCodeLength.Value); //usado

                            //var tipPer = line.Substring(43, 2);
                            //var sede = line.Substring(45, 2);
                            var numDoc = line.Substring(batchFormat.ClientDocumentStartIndex - 1, batchFormat.ClientDocumentLength); //usado

                            var total = 0.00M;
                            if (batchFormat.IsAmountSeparated)
                            {
                                var impPag1 = line.Substring(batchFormat.IntegerPartAmountStartIndex - 1, batchFormat.IntegerPartAmountLength); //usado
                                var impPag2 = line.Substring(batchFormat.DecimalPartAmountStartIndex - 1, batchFormat.DecimalPartAmountLength); //usado
                                var stringamount = $"{impPag1}.{impPag2}";
                                var impt1 = decimal.TryParse(stringamount, out decimal resultImpt1);
                                if (impt1) total += resultImpt1;
                            }
                            else
                            {
                                var impPag = line.Substring(batchFormat.TotalAmountStartIndex - 1, batchFormat.TotalAmountLength);
                                var impt1 = decimal.TryParse(impPag, out decimal resultImpt1);
                                if (impt1) total += (resultImpt1 / 100M);
                            }
                            //var tipPag = line.Substring(77, 1);
                            //var forPag = line.Substring(78, 1);
                            var fecPag = line.Substring(batchFormat.DateStartIndex - 1, batchFormat.DateLength); //usado
                            var horPag = line.Substring(batchFormat.TimeStartIndex - 1, batchFormat.TimeLength); //usado
                            var codCaj = batchFormat.CashierCodeStartIndex.HasValue && batchFormat.CashierCodeLength > 0
                                ? line.Substring(batchFormat.CashierCodeStartIndex.Value - 1, batchFormat.CashierCodeLength.Value)
                                : ""; //usado
                            var codAge = batchFormat.AgentCodeStartIndex.HasValue && batchFormat.AgentCodeLength > 0
                                ? line.Substring(batchFormat.AgentCodeStartIndex.Value - 1, batchFormat.AgentCodeLength.Value)
                                : ""; //usado
                                      //var numChe = line.Substring(101, 8);
                                      //var codBan = line.Substring(109, 3);
                            var condic = batchFormat.BankConditionStartIndex.HasValue && batchFormat.BankConditionLength > 0
                                ? line.Substring(batchFormat.BankConditionStartIndex.Value - 1, batchFormat.BankConditionLength.Value)
                                : ""; //usado
                                      //var fecEnv = line.Substring(113, 8);
                            var nombre = line.Substring(batchFormat.ClientNameStartIndex - 1, batchFormat.ClientNameLength); //usado//addslashes()

                            var cuenta = batchFormat.CurrentAccountStartIndex.HasValue && batchFormat.CurrentAccountLength > 0
                                ? line.Substring(batchFormat.CurrentAccountStartIndex.Value - 1, batchFormat.CurrentAccountLength.Value)
                                : "";//usado
                            var currentAccount = currentAccounts.FirstOrDefault(x => x.Name.Replace("-", "").ToUpper() == cuenta.ToUpper());

                            var date = DateTime.ParseExact(fecPag, "yyyyMMdd", CultureInfo.InvariantCulture);
                            var time = TimeSpan.MinValue;

                            if (horPag != "0" && !string.IsNullOrEmpty(horPag))
                            {
                                time = TimeSpan.ParseExact(horPag, "hhmmss", CultureInfo.InvariantCulture);
                            }

                            if (dates.Any(x => x == date.Date))
                            {
                                if (!invalidDates.Contains(date.Date)) invalidDates.Add(date.Date);
                                continue;
                            }

                            if (batchFormat.EntityCodeStartIndex.HasValue && batchFormat.EntityCodeLength > 0 && !string.IsNullOrEmpty(entityCode))
                            {
                                var code = line.Substring(batchFormat.EntityCodeStartIndex.Value - 1, batchFormat.EntityCodeLength.Value);
                                if (code.ToUpper() != entityCode.ToUpper())
                                {
                                    var invalidpayment = new BankTemporalPayment
                                    {
                                        ConceptId = null,
                                        CurrentAccountId = currentAccount != null ? currentAccount.Id : (Guid?)null,
                                        CurrentAccountName = currentAccount != null ? currentAccount.Name : "",
                                        Code = conceptBankCode.TrimStart(new char[] { '0' }),
                                        Description = "COD. DE ENTIDAD INCORRECTO",
                                        UserId = null,
                                        UserCode = "",
                                        UserFullName = "",
                                        ExternalUserId = null,
                                        Type = ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                                        Date = $"{date:dd/MM/yyyy}",
                                        Amount = total,
                                        SecuenceCode = secuen,
                                        Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
                                        BankAgentCode = codAge,
                                        BankCashierCode = codCaj,
                                        BankCondition = condic,
                                        IsValid = false,
                                        EntityLoadFormatId = formatId
                                    };
                                    invalidList.Add(invalidpayment);
                                    continue;
                                }
                            }

                            var userCode = codAlu.Replace(" ", string.Empty);

                            string userId = null;
                            var userName = "";
                            var userFullName = "";
                            var externalUserId = (Guid?)null;

                            if (string.IsNullOrEmpty(userId))
                            {
                                var externalUser = externalUsers.FirstOrDefault(x => x.DocumentNumber == numDoc);

                                if (externalUser == null)
                                {
                                    var newExternalUser = new ExternalUser
                                    {
                                        DocumentNumber = numDoc,
                                        DocumentType = ConstantHelpers.DOCUMENT_TYPES.DNI,
                                        Name = nombre,
                                        FullName = nombre
                                    };
                                    await _externalUserService.Insert(newExternalUser);

                                    externalUser = new
                                    {
                                        newExternalUser.Id,
                                        newExternalUser.DocumentNumber
                                    };

                                    externalUsers.Add(externalUser);
                                }

                                externalUserId = externalUser.Id;
                                userName = numDoc;
                                userFullName = nombre;
                            }

                            if (!string.IsNullOrEmpty(conceptBankCode))
                            {
                                //var concept = concepts.FirstOrDefault(x => x.BankCode != null && x.BankCode.TrimStart(new char[] { '0' }) == conceptBankCode.TrimStart(new char[] { '0' }));

                                //if (concept == null)
                                //{
                                var invalidpayment = new BankTemporalPayment
                                {
                                    ConceptId = null,
                                    CurrentAccountId = currentAccount != null ? currentAccount.Id : (Guid?)null,
                                    CurrentAccountName = currentAccount != null ? currentAccount.Name : "",
                                    Code = conceptBankCode.TrimStart(new char[] { '0' }),
                                    Description = "COD. BANCO DEL CONCEPTO NO ENCONTRADO",
                                    UserId = userId,
                                    UserCode = userName,
                                    UserFullName = userFullName,
                                    ExternalUserId = externalUserId,
                                    Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                                    Date = $"{date:dd/MM/yyyy}",
                                    Amount = total,
                                    SecuenceCode = secuen,
                                    Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
                                    BankAgentCode = codAge,
                                    BankCashierCode = codCaj,
                                    BankCondition = condic,
                                    IsValid = false,
                                    EntityLoadFormatId = formatId
                                };
                                invalidList.Add(invalidpayment);
                                continue;
                                //}

                                ////if (currentAccount == null)
                                ////    currentAccount = currentAccounts.FirstOrDefault(x => x.Id == concept.CurrentAccountId);

                                //var payment = new BankTemporalPayment
                                //{
                                //    //ConceptId = concept.Id,
                                //    ConceptId = null,
                                //    CurrentAccountId = currentAccount != null ? currentAccount.Id : (Guid?)null,
                                //    CurrentAccountName = currentAccount != null ? currentAccount.Name : "",
                                //    Code = concept.BankCode,
                                //    Description = concept.Description,
                                //    UserId = userId,
                                //    UserCode = userName,
                                //    UserFullName = userFullName,
                                //    ExternalUserId = externalUserId,
                                //    Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                                //    Date = $"{date:dd/MM/yyyy}",
                                //    Amount = total,
                                //    SecuenceCode = secuen,
                                //    Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
                                //    BankAgentCode = codAge,
                                //    BankCashierCode = codCaj,
                                //    BankCondition = condic,
                                //    IsValid = true,
                                //    EntityLoadFormatId = formatId
                                //};

                                //list.Add(payment);
                            }
                            else
                            {
                                var invalidpayment = new BankTemporalPayment
                                {
                                    ConceptId = null,
                                    CurrentAccountId = currentAccount != null ? currentAccount.Id : (Guid?)null,
                                    CurrentAccountName = currentAccount != null ? currentAccount.Name : "",
                                    Code = "",
                                    Description = "NO POSEE CÓDIGO DE BANCO DE CONCEPTO",
                                    UserId = userId,
                                    UserCode = userName,
                                    UserFullName = userFullName,
                                    ExternalUserId = externalUserId,
                                    Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                                    Date = $"{date:dd/MM/yyyy}",
                                    Amount = total,
                                    SecuenceCode = secuen,
                                    Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
                                    BankAgentCode = codAge,
                                    BankCashierCode = codCaj,
                                    BankCondition = condic,
                                    IsValid = false,
                                    EntityLoadFormatId = formatId
                                };
                                invalidList.Add(invalidpayment);
                            }

                            totalReadBytes += System.Text.Encoding.UTF8.GetByteCount(line);

                            Progress = (int)(totalReadBytes / (float)totalBytes * 100.0);
                            await _progressHubContext.Clients.Client(clientId).SendAsync("updateProgressBar", Progress);
                        }
                    }
                }
                else if (batchFormat.DocumentType == ConstantHelpers.Treasury.EntityLoadFormat.DocumentType.EXCEL)
                {
                    var extension = Path.GetExtension(file.FileName);
                    if (extension != ".xlsx")
                    {
                        invalidExcelFormat = true;
                        continue;
                    }

                    using (var spreadsheetDocument = SpreadsheetDocument.Open(file.OpenReadStream(), false))
                    {
                        var workbookPart = spreadsheetDocument.WorkbookPart;

                        foreach (var s in workbookPart.Workbook.Descendants<Sheet>())
                        {
                            if (!(workbookPart.GetPartById(s.Id) is WorksheetPart wsPart)) continue;

                            foreach (var row in wsPart.Worksheet.Descendants<Row>())
                            {
                                var cells = row.Elements<Cell>();
                                if (!cells.Any())
                                    continue;

                                var codAlu = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(batchFormat.UserNameStartIndex));
                                var secuen = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(batchFormat.SecuenceCodeStartIndex));
                                var conceptBankCode = "";
                                if (batchFormat.ConceptBankCodeStartIndex.HasValue)
                                    conceptBankCode = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(batchFormat.ConceptBankCodeStartIndex.Value));
                                var numDoc = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(batchFormat.ClientDocumentStartIndex));

                                var total = 0.00M;
                                if (batchFormat.IsAmountSeparated)
                                {
                                    var impPag1 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(batchFormat.IntegerPartAmountStartIndex));
                                    var impPag2 = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(batchFormat.DecimalPartAmountStartIndex));
                                    var stringamount = $"{impPag1}.{impPag2}";
                                    var impt1 = decimal.TryParse(stringamount, out decimal resultImpt1);
                                    if (impt1) total += resultImpt1;
                                }
                                else
                                {
                                    var impPag = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(batchFormat.TotalAmountStartIndex));
                                    var impt1 = decimal.TryParse(impPag, out decimal resultImpt1);
                                    //if (impt1) total += (resultImpt1 / 100M); //esto solo aplicaria en txt donde la parte entera y decimal no estan separadas por punto
                                    if (impt1)
                                        total = resultImpt1;
                                }

                                var fecPag = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(batchFormat.DateStartIndex));
                                var date = DateTime.UtcNow;
                                if (!string.IsNullOrEmpty(fecPag) && fecPag != "NULL" && fecPag != "00/00/0000")
                                {
                                    var dateIsNumber = int.TryParse(fecPag, out int n);
                                    if (dateIsNumber) date = DateTime.FromOADate(int.Parse(fecPag));
                                    else date = DateTime.ParseExact(fecPag, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                                }
                                //var date = DateTime.ParseExact(fecPag, "yyyyMMdd", CultureInfo.InvariantCulture);

                                var time = TimeSpan.MinValue;
                                var horPag = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(batchFormat.TimeStartIndex));
                                if (horPag != "0" && !string.IsNullOrEmpty(horPag))
                                {
                                    //time = TimeSpan.ParseExact(horPag, "hhmmss", CultureInfo.InvariantCulture);
                                    var isFormatedTime = TimeSpan.TryParseExact(horPag, "hhmmss", null, out time);
                                    if (!isFormatedTime)
                                    {
                                        isFormatedTime = TimeSpan.TryParseExact(horPag, "g", CultureInfo.InvariantCulture, out time);

                                        if (!isFormatedTime)
                                        {
                                            try
                                            {
                                                var oADate = DateTime.FromOADate(double.Parse(horPag));
                                                time = oADate.TimeOfDay;
                                            }
                                            catch (Exception)
                                            {
                                                var invalidpayment = new BankTemporalPayment
                                                {
                                                    ConceptId = null,
                                                    CurrentAccountId = null,
                                                    CurrentAccountName = "",
                                                    Code = "",
                                                    Description = "FORMATO DE HORA INVÁLIDO",
                                                    UserId = null,
                                                    UserCode = "",
                                                    UserFullName = "",
                                                    ExternalUserId = null,
                                                    Type = ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                                                    Date = $"{date:dd/MM/yyyy}",
                                                    Amount = total,
                                                    SecuenceCode = secuen,
                                                    Time = null,
                                                    BankAgentCode = null,
                                                    BankCashierCode = null,
                                                    BankCondition = null,
                                                    IsValid = false,
                                                    EntityLoadFormatId = formatId
                                                };
                                                invalidList.Add(invalidpayment);
                                                continue;
                                            }
                                        }
                                    }
                                }

                                var codCaj = batchFormat.CashierCodeStartIndex >= 0
                                    ? OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(batchFormat.CashierCodeStartIndex.Value))
                                    : "";
                                var codAge = batchFormat.AgentCodeStartIndex >= 0
                                    ? OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(batchFormat.AgentCodeStartIndex.Value))
                                    : "";
                                var condic = batchFormat.BankConditionStartIndex >= 0
                                    ? OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(batchFormat.BankConditionStartIndex.Value))
                                    : "";
                                var nombre = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(batchFormat.ClientNameStartIndex)); //usado//addslashes()
                                var cuenta = batchFormat.CurrentAccountStartIndex >= 0
                                    ? OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(batchFormat.CurrentAccountStartIndex.Value))
                                    : "";
                                var currentAccount = currentAccounts.FirstOrDefault(x => x.Name.Replace("-", "").ToUpper() == cuenta.ToUpper());

                                if (dates.Any(x => x == date.Date))
                                {
                                    if (!invalidDates.Contains(date.Date)) invalidDates.Add(date.Date);
                                    continue;
                                }

                                //if (currentPayments.Any(x => x == secuen))
                                //{
                                //    continue;
                                //}

                                if (batchFormat.EntityCodeStartIndex.HasValue && batchFormat.EntityCodeStartIndex >= 0 && !string.IsNullOrEmpty(entityCode))
                                {
                                    var code = OpenXmlHelpers.Excel.GetCellValue(cells.ElementAt(batchFormat.EntityCodeStartIndex.Value));
                                    if (code.ToUpper() != entityCode.ToUpper())
                                    {
                                        var invalidpayment = new BankTemporalPayment
                                        {
                                            ConceptId = null,
                                            CurrentAccountId = currentAccount != null ? currentAccount.Id : (Guid?)null,
                                            CurrentAccountName = currentAccount != null ? currentAccount.Name : "",
                                            Code = conceptBankCode.TrimStart(new char[] { '0' }),
                                            Description = "COD. DE ENTIDAD INCORRECTO",
                                            UserId = null,
                                            UserCode = "",
                                            UserFullName = "",
                                            ExternalUserId = null,
                                            Type = ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                                            Date = $"{date:dd/MM/yyyy}",
                                            Amount = total,
                                            SecuenceCode = secuen,
                                            Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
                                            BankAgentCode = codAge,
                                            BankCashierCode = codCaj,
                                            BankCondition = condic,
                                            IsValid = false,
                                            EntityLoadFormatId = formatId
                                        };
                                        invalidList.Add(invalidpayment);
                                        continue;
                                    }
                                }

                                //var userCode = codAlu.Replace(" ", string.Empty);

                                var externalUser = externalUsers.FirstOrDefault(x => x.DocumentNumber == numDoc);
                                if (externalUser == null)
                                {
                                    var newExternalUser = new ExternalUser
                                    {
                                        DocumentNumber = numDoc,
                                        DocumentType = ConstantHelpers.DOCUMENT_TYPES.DNI,
                                        Name = nombre,
                                        FullName = nombre
                                    };
                                    await _externalUserService.Insert(newExternalUser);

                                    externalUser = new
                                    {
                                        newExternalUser.Id,
                                        newExternalUser.DocumentNumber
                                    };

                                    externalUsers.Add(externalUser);
                                }

                                var externalUserId = externalUser.Id;
                                var userName = numDoc;
                                var userFullName = nombre;

                                if (!string.IsNullOrEmpty(conceptBankCode))
                                {
                                    //var concept = concepts.FirstOrDefault(x => x.BankCode != null && x.BankCode.TrimStart(new char[] { '0' }) == conceptBankCode.TrimStart(new char[] { '0' }));
                                    //if (concept == null)
                                    //{
                                    var invalidpayment = new BankTemporalPayment
                                    {
                                        ConceptId = null,
                                        CurrentAccountId = currentAccount != null ? currentAccount.Id : (Guid?)null,
                                        CurrentAccountName = currentAccount != null ? currentAccount.Name : "",
                                        Code = conceptBankCode.TrimStart(new char[] { '0' }),
                                        Description = "COD. BANCO DEL CONCEPTO NO ENCONTRADO",
                                        UserId = null,
                                        UserCode = userName,
                                        UserFullName = userFullName,
                                        ExternalUserId = externalUserId,
                                        Type = ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                                        Date = $"{date:dd/MM/yyyy}",
                                        Amount = total,
                                        SecuenceCode = secuen,
                                        Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
                                        BankAgentCode = codAge,
                                        BankCashierCode = codCaj,
                                        BankCondition = condic,
                                        IsValid = false,
                                        EntityLoadFormatId = formatId
                                    };
                                    invalidList.Add(invalidpayment);
                                    continue;
                                    //}

                                    ////if (currentAccount == null)
                                    ////    currentAccount = currentAccounts.FirstOrDefault(x => x.Id == concept.CurrentAccountId);

                                    //var payment = new BankTemporalPayment
                                    //{
                                    //    //ConceptId = concept.Id,
                                    //    ConceptId = null,
                                    //    CurrentAccountId = currentAccount != null ? currentAccount.Id : (Guid?)null,
                                    //    CurrentAccountName = currentAccount != null ? currentAccount.Name : "",
                                    //    Code = concept.BankCode,
                                    //    Description = concept.Description,
                                    //    UserId = null,
                                    //    UserCode = userName,
                                    //    UserFullName = userFullName,
                                    //    ExternalUserId = externalUserId,
                                    //    Type = ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                                    //    Date = $"{date:dd/MM/yyyy}",
                                    //    Amount = total,
                                    //    SecuenceCode = secuen,
                                    //    Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
                                    //    BankAgentCode = codAge,
                                    //    BankCashierCode = codCaj,
                                    //    BankCondition = condic,
                                    //    IsValid = true,
                                    //    EntityLoadFormatId = formatId
                                    //};

                                    //list.Add(payment);
                                }
                                else
                                {
                                    var invalidpayment = new BankTemporalPayment
                                    {
                                        ConceptId = null,
                                        CurrentAccountId = currentAccount != null ? currentAccount.Id : (Guid?)null,
                                        CurrentAccountName = currentAccount != null ? currentAccount.Name : "",
                                        Code = "",
                                        Description = "NO POSEE CÓDIGO DE BANCO DE CONCEPTO",
                                        UserId = null,
                                        UserCode = userName,
                                        UserFullName = userFullName,
                                        ExternalUserId = externalUserId,
                                        Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT],
                                        Date = $"{date:dd/MM/yyyy}",
                                        Amount = total,
                                        SecuenceCode = secuen,
                                        Time = time == TimeSpan.MinValue ? null : $"{time:hhmmss}",
                                        BankAgentCode = codAge,
                                        BankCashierCode = codCaj,
                                        BankCondition = condic,
                                        IsValid = false,
                                        EntityLoadFormatId = formatId
                                    };
                                    invalidList.Add(invalidpayment);
                                }
                            }
                        }
                    }

                    totalReadBytes += (int)fileBytes;

                    Progress = (int)(totalReadBytes / (float)totalBytes * 100.0);
                    await _progressHubContext.Clients.Client(clientId).SendAsync("updateProgressBar", Progress);
                }
            }

            await _bankTemporalPaymentService.InsertRange(list);
            await _bankTemporalPaymentService.InsertRange(invalidList);

            var result = new LoadBatchViewModel
            {
                ProcessedDates = invalidDates,
                ValidPayments = list,
                InvalidPayments = invalidList,
                InvalidExcelFormat = invalidExcelFormat
            };

            return result;
        }

        private static string GetCellReference(int columnIndex, int rowIndex)
        {
            // Convertir la columna en una referencia de celda basada en el índice de columna
            string columnName = GetColumnName(columnIndex);
            // Crear la referencia de celda en base a la columna y el índice de fila
            return columnName + rowIndex.ToString();
        }

        // Método para obtener el nombre de la columna en base a su índice
        private static string GetColumnName(int columnIndex)
        {
            // Inicializar las variables necesarias
            var dividend = columnIndex + 1;
            var columnName = string.Empty;
            int modulo;

            // Mientras el índice de columna sea mayor a 0, calcular su letra correspondiente
            while (dividend > 0)
            {
                modulo = (dividend - 1) % 26;
                columnName = Convert.ToChar(65 + modulo).ToString() + columnName;
                dividend = (int)((dividend - modulo) / 26);
            }

            // Devolver el nombre de la columna
            return columnName;
        }

        #endregion
    }
}
