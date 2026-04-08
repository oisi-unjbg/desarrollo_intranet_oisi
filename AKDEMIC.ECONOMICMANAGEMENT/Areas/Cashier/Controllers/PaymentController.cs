using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PaymentViewModel;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Extensions;
using AKDEMIC.ECONOMICMANAGEMENT.ViewModels.ApiModels;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using DocumentFormat.OpenXml.Drawing.Charts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.CASHIER + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN)]
    [Area("Cashier")]
    [Route("pagos")]
    public class PaymentController : BaseController
    {
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly ITextSharpService _pdfSharpService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IWebHostEnvironment _hostingEnvironment;

        private readonly IStudentSectionService _studentSectionService;
        private readonly IDependencyService _dependencyService;
        private readonly IRecordHistoryService _recordHistoryService;
        private readonly IInternalProcedureService _internalProcedureService;
        private readonly IRecordsConceptService _recordsConceptService;
        private readonly IPaymentService _paymentService;
        private readonly IUserProcedureService _userProcedureService;
        private readonly IPettyCashService _pettyCashService;
        private readonly IInvoiceService _invoiceService;
        private readonly IInvoiceDetailsService _invoiceDetailsService;
        private readonly IProcedureDependencyService _procedureDependencyService;
        private readonly IProcedureService _procedureService;
        private readonly IConceptService _conceptService;
        private readonly IProcedureRequirementService _procedureRequirementService;
        private readonly IEnrollmentTurnService _enrollmentTurnService;
        private readonly ITermService _termService;
        private readonly IDocumentTypeService _documentTypeService;
        private readonly ISerialNumberService _serialNumberService;
        private readonly ICareerService _careerService;
        private readonly IInvoiceVoucherService _invoiceVoucherService;
        private readonly IUserService _userService;
        private readonly IIncomeService _incomeService;
        private readonly IEmailSender _emailSender;
        private readonly IStudentService _studentService;
        private readonly IAcademicHistoryService _academicHistoryService;
        private readonly IEnrollmentConceptService _enrollmentConceptService;
        private readonly ISelect2Service _select2Service;
        private readonly ISubstituteExamService _substituteExamService;
        private readonly IDisapprovedCourseConceptService _disapprovedCourseConceptService;
        private readonly ICurrentAccountService _currentAccountService;
        private readonly IStudentUserProcedureService _studentUserProcedureService;
        private readonly IGradeCorrectionService _gradeCorrectionService;
        private readonly ICareerEnrollmentShiftService _careerEnrollmentShiftService;
        private readonly IAcademicSummariesService _academicSummariesService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly IEnrollmentFeeService _enrollmentFeeService;
        private readonly IExternalUserService _externalUserService;
        private readonly IConceptGroupService _conceptGroupService;
        private readonly IConceptGroupDetailService _conceptGroupDetailService;

        public PaymentController(
            UserManager<ApplicationUser> userManager,
            IRecordsConceptService recordsConceptService,
            IPaymentService paymentService, IUserProcedureService userProcedureService,
            IPettyCashService pettyCashService, IInvoiceService invoiceService, IInvoiceDetailsService invoiceDetailsService, IProcedureDependencyService procedureDependencyService,
            IConverter dinkConverter, IViewRenderService viewRenderService, IEmailSender emailSender, IWebHostEnvironment environment,
            IDataTablesService dataTablesService,
            IProcedureService procedureService,
            IConceptService conceptService,
            IProcedureRequirementService procedureRequirementService,
            IEnrollmentTurnService enrollmentTurnService,
            ITermService termService,
            IDocumentTypeService documentTypeService,
            IEnrollmentConceptService enrollmentConceptService,
            ISerialNumberService serialNumberService,
            ICareerService careerService, ISubstituteExamService substituteExamService,
            IInvoiceVoucherService invoiceVoucherService,
            IStudentSectionService studentSectionService,
            IDependencyService dependencyService,
            IRecordHistoryService recordHistoryService,
            IInternalProcedureService internalProcedureService,
            ICurrentAccountService currentAccountService,
            IStudentUserProcedureService studentUserProcedureService,
            ITextSharpService textSharpService,
            IUserService userService, IConfigurationService configurationService, IStudentService studentService, IAcademicHistoryService academicHistoryService,
            IIncomeService incomeService, ISelect2Service select2Service, IDisapprovedCourseConceptService disapprovedCourseConceptService,
            IGradeCorrectionService gradeCorrectionService,
            ICareerEnrollmentShiftService careerEnrollmentShiftService,
            IAcademicSummariesService academicSummariesService,
            IAcademicYearCourseService academicYearCourseService,
            IExternalUserService externalUserService,
            IConceptGroupService conceptGroupService,
            IConceptGroupDetailService conceptGroupDetailService,
            IOptions<CloudStorageCredentials> storageCredentials) : base(userManager, dataTablesService, configurationService)
        {
            _recordsConceptService = recordsConceptService;
            _paymentService = paymentService;
            _userProcedureService = userProcedureService;
            _pettyCashService = pettyCashService;
            _invoiceService = invoiceService;
            _invoiceDetailsService = invoiceDetailsService;
            _procedureDependencyService = procedureDependencyService;
            _hostingEnvironment = environment;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _emailSender = emailSender;
            _procedureService = procedureService;
            _conceptService = conceptService;
            _procedureRequirementService = procedureRequirementService;
            _enrollmentTurnService = enrollmentTurnService;
            _termService = termService;
            _documentTypeService = documentTypeService;
            _serialNumberService = serialNumberService;
            _careerService = careerService;
            _invoiceVoucherService = invoiceVoucherService;
            _userService = userService;
            _incomeService = incomeService;
            _studentService = studentService;
            _academicHistoryService = academicHistoryService;
            _select2Service = select2Service;
            _enrollmentConceptService = enrollmentConceptService;
            _studentSectionService = studentSectionService;
            _dependencyService = dependencyService;
            _recordHistoryService = recordHistoryService;
            _internalProcedureService = internalProcedureService;
            _disapprovedCourseConceptService = disapprovedCourseConceptService;
            _substituteExamService = substituteExamService;
            _currentAccountService = currentAccountService;
            _studentUserProcedureService = studentUserProcedureService;
            _gradeCorrectionService = gradeCorrectionService;
            _careerEnrollmentShiftService = careerEnrollmentShiftService;
            _pdfSharpService = textSharpService;
            _storageCredentials = storageCredentials;
            _academicSummariesService = academicSummariesService;
            _academicYearCourseService = academicYearCourseService;
            _externalUserService = externalUserService;
            _conceptGroupService = conceptGroupService;
            _conceptGroupDetailService = conceptGroupDetailService;
        }
        /// <summary>
        /// Vista inicial del módulo de pagos del sistema
        /// </summary>
        /// <returns>Vista inicial</returns>
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            var hasPettyCash = await _pettyCashService.HasPettyCash(userId);
            ViewBag.HasPettyCash = hasPettyCash;
            if (!hasPettyCash)
            {
                ErrorToastMessage("No cuenta con una caja abierta");
                return RedirectToAction("Index", "PettyCash", new { area = "Cashier" });
            }

            //var isIntegrated = bool.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.General.INTEGRATED_SYSTEM));
            var useProcedures = bool.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.EconomicManagement.ASSOCIATE_PROCEDURE_CONCEPT));

            var enrollmentPaymentMethod = byte.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));
            var multiplePayments = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.MULTIPLE_PAYMENTS));


            ViewData["UseProcedures"] = useProcedures;
            ViewData["PaymentMethod"] = enrollmentPaymentMethod;
            ViewData["MultiplePayments"] = multiplePayments;

            //if (isIntegrated)
            return View();
            //else
            //    return View("Payment");
        }
        /// <summary>
        /// Método para buscar usuarios del sistema en base a un término ingresado
        /// </summary>
        /// <param name="term">Término a filtrar</param>
        /// <returns>Objeto con la lista de usuarios</returns>
        [HttpGet("buscar")]
        public async Task<IActionResult> Search(string term, int db = 1)
        {
            var sentParameters = _select2Service.GetRequestParameters();

            if (db == 2)
            {
                using (var httpClient = new HttpClient())
                {
                    //using (var response = await httpClient.GetAsync($"http://localhost:50975/api/UserApi/select/obtener-usuarios/{code}"))
                    using (var response = await httpClient.GetAsync($"{Helpers.ConstantHelpers.Postgrade.ApiUrl}/api/UserApi/select/obtener-usuarios?search={term}"))
                    {
                        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                            return BadRequest("El usuario no existe");

                        var apiResponse = await response.Content.ReadAsStringAsync();
                        var modelResult = JsonConvert.DeserializeObject<List<SelectModel>>(apiResponse);
                        return Ok(new { items = modelResult });
                    }
                }
            }

            var result = await _userService.GetUsersTreasurySelect2(sentParameters, term);
            return Ok(new { items = result });
        }
        /// <summary>
        /// Método para validar el código de usuario ingresado y mostrar su información
        /// </summary>
        /// <param name="code">Código de usuario</param>
        /// <returns>Objeto con información del usuario</returns>
        [HttpGet("usuario/{code}/valida")]
        public async Task<IActionResult> GetUserInfo(string code, int db = 1)
        {
            if (db == 2)
            {
                var information = new InformationModel();
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Helpers.ConstantHelpers.Postgrade.ApiUrl}/api/PaymentApi/valida-usuario/{code}"))
                    {
                        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                            return BadRequest("El usuario no existe");

                        var apiResponse = await response.Content.ReadAsStringAsync();
                        information = JsonConvert.DeserializeObject<InformationModel>(apiResponse);
                    }
                }

                return Ok(new
                {
                    code = information.Code,
                    name = information.Name,
                    dni = information.Document,
                    type = 1,
                    hasDebts = information.HasDebts
                });
            }

            var user = await _userManager.FindByNameAsync(code);
            if (user == null) return BadRequest("El usuario no existe");

            var roles = await _userManager.GetRolesAsync(user);
            var debts = await _paymentService.GetPendingPayments(code);
            var hasPendingDebts = debts.Any();

            return Ok(new
            {
                code = user.NormalizedUserName,
                name = user.FullName,
                dni = user.Dni,
                isStudent = roles.Any(y => y == ConstantHelpers.ROLES.STUDENTS),
                type = 1,
                hasDebts = hasPendingDebts
            });
        }
        /// <summary>
        /// Retorna la lista de deudas pendientes del usuario ingresado
        /// </summary>
        /// <param name="code">Código de usuario</param>
        /// <returns>Lista de deudas pendientes</returns>
        [HttpGet("usuario/{code}/get")]
        public async Task<IActionResult> GetPendingPayments(string code, int db = 1)
        {
            if (db == 2)
            {
                var payments = new List<PaymentModel>();
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Helpers.ConstantHelpers.Postgrade.ApiUrl}/api/PaymentApi/deudas-pendientes/{code}"))
                    {
                        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                            return BadRequest();

                        var apiResponse = await response.Content.ReadAsStringAsync();
                        payments = JsonConvert.DeserializeObject<List<PaymentModel>>(apiResponse);
                    }
                }

                var apiResult = payments
                    .OrderBy(x => x.IssueDate)
                    .Select(x => new
                    {
                        id = x.Id,
                        type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[x.Type],
                        concept = x.Description,
                        totalamount = x.Total,
                        discount = 0.00M,
                        isPartialPayment = false,
                        issueDate = x.IssueDate.ToDefaultTimeZone().ToShortDateString(),
                        isConcept = ConstantHelpers.PAYMENT.TYPES.CONCEPT == x.Type,
                        term = x.Term
                    }).ToList();

                return Ok(apiResult);
            }

            var data = await _paymentService.GetPendingPayments(code);

            var result = data
                .OrderBy(x => x.IssueDate)
                .Select(x => new
                {
                    id = x.Id,
                    type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[x.Type],
                    concept = x.IsPartialPayment ? $"{x.Description} - Pago Parcial" : x.Description,
                    totalamount = x.IsPartialPayment ? (x.Total - x.Payments.Sum(y => y.Total) * 1.00M) : x.Total * 1.00M,
                    discount = x.Discount,
                    isPartialPayment = x.IsPartialPayment,
                    issueDate = x.IssueDate.ToDefaultTimeZone().ToShortDateString(),
                    isConcept = ConstantHelpers.PAYMENT.TYPES.CONCEPT == x.Type,// || ConstantHelpers.PAYMENT.TYPES.PROCEDURE == x.Type
                    term = x.TermId.HasValue ? x.Term.Name : "-"
                }).ToList();

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de trámites que puede realizar el usuario indicado
        /// </summary>
        /// <param name="code">Código de usuario</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de trámites</returns>
        [HttpGet("usuario/{code}/tramites/get")]
        public async Task<IActionResult> GetUserProcedures(string code, string search)
        {
            var sentParamaters = _dataTablesService.GetSentParameters();
            var result = await _procedureService.GetUserProceduresDatatable(sentParamaters, code, search);

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de conceptos disponibles en el sistema
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de conceptos</returns>
        [HttpGet("conceptos/get")]
        public async Task<IActionResult> GetConcepts(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _conceptService.GetConceptDatatable(sentParameters, User, search);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de agrupaciones disponibles en el sistema
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de agrupaciones</returns>
        [HttpGet("agrupaciones/get")]
        public async Task<IActionResult> GetConceptGroups(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _conceptGroupService.GetConceptGroupsDatatable(sentParameters, User, search);
            return Ok(result);
        }

        [HttpPost("usuario/{code}/agrupacion/registrar")]
        public async Task<IActionResult> CreatePayments(string code, Guid groupId)
        {
            var user = await _userManager.FindByNameAsync(code);
            var details = await _conceptGroupDetailService.GetAllWithDataByGroupId(groupId);

            var term = await _termService.GetActiveTerm();

            var payments = new List<Payment>();
            foreach (var item in details)
            {
                var total = item.Concept.Amount;
                var subtotal = total;
                var igvAmount = 0.00M;

                if (item.Concept.IsTaxed)
                {
                    subtotal = total / (1.00M + CORE.Helpers.ConstantHelpers.Treasury.IGV);
                    igvAmount = total - subtotal;
                }

                var payment = new Payment
                {
                    Description = item.Concept.Description,
                    EntityId = item.Concept.Id,
                    Type = ConstantHelpers.PAYMENT.TYPES.CONCEPT,
                    UserId = user.Id,
                    SubTotal = subtotal,
                    IgvAmount = igvAmount,
                    Discount = 0.00M,
                    Total = total,
                    ConceptId = item.Concept.Id,
                    TermId = term?.Id
                };

                payments.Add(payment);
            }

            await _paymentService.InsertRange(payments);
            return Ok();
        }

        /// <summary>
        /// Método para eliminar una deuda del usuario
        /// </summary>
        /// <param name="id">Id del pago</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("usuario/tramites/eliminar")]
        public async Task<IActionResult> DeletePayment(Guid id)
        {
            var payment = await _paymentService.Get(id);
            await _paymentService.Delete(payment);
            return Ok();
        }
        /// <summary>
        /// Método usado para registrar un nuevo trámite de usuarioo
        /// </summary>
        /// <param name="code">Código de usuario</param>
        /// <param name="procedureId">Id del trámite</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("usuario/{code}/tramites/registrar")]
        public async Task<IActionResult> CreateUserProcedure(string code, Guid procedureId)
        {
            var procedureAmount = await _procedureRequirementService.GetProcedureAmount(procedureId);

            var user = await _userManager.FindByNameAsync(code);
            var term = await _termService.GetActiveTerm();
            var procedure = await _procedureService.Get(procedureId);
            var procedureDependency = await _procedureDependencyService.FirstProcedureDependencyByProcedure(procedureId);

            var userProcedure = new UserProcedure
            {
                UserId = user.Id,
                ProcedureId = procedureId,
                /*SubTotal = procedureAmount * 1.00M,
                Discount = 0,
                Total = procedureAmount * 1.00M,*/
                TermId = term.Id,
                DependencyId = procedureDependency?.DependencyId
            };

            await _userProcedureService.Insert(userProcedure);

            var total = procedureAmount;
            var subtotal = total / (1.00M + CORE.Helpers.ConstantHelpers.Treasury.IGV);
            var igvAmount = total - subtotal;

            var payment = new Payment
            {
                Description = procedure.Name,
                EntityId = userProcedure.Id,
                Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.PROCEDURE,
                UserId = user.Id,
                SubTotal = subtotal,
                IgvAmount = igvAmount,
                Discount = 0.00M,
                Total = total,
                TermId = term?.Id
            };
            await _paymentService.Insert(payment);

            userProcedure.PaymentId = payment.Id;
            await _userProcedureService.Update(userProcedure);

            return Ok();
        }
        /// <summary>
        /// Método para registrar una nueva deuda del usuario
        /// </summary>
        /// <param name="code">Código de usuario</param>
        /// <param name="conceptId">Id del concepto</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("usuario/{code}/conceptos/registrar")]
        public async Task<IActionResult> CreatePayment(string code, Guid conceptId)
        {
            var user = await _userManager.FindByNameAsync(code);
            var concept = await _conceptService.GetConcept(conceptId);

            var total = concept.Amount;
            var subtotal = total;
            var igvAmount = 0.00M;

            if (concept.IsTaxed)
            {
                subtotal = total / (1.00M + CORE.Helpers.ConstantHelpers.Treasury.IGV);
                igvAmount = total - subtotal;
            }

            var term = await _termService.GetActiveTerm();

            var payment = new Payment
            {
                Description = concept.Description,
                EntityId = concept.Id,
                Type = ConstantHelpers.PAYMENT.TYPES.CONCEPT,
                UserId = user.Id,
                SubTotal = subtotal,
                IgvAmount = igvAmount,
                Discount = 0.00M,
                Total = total,
                ConceptId = concept.Id,
                TermId = term?.Id
            };

            await _paymentService.Insert(payment);

            return Ok(payment.Id);
        }
        /// <summary>
        /// Retorna la vista de cancelación de las deudas seleccionadas y una vista previa del recibo que se generará
        /// </summary>
        /// <param name="model">Modelo con las deudas a pagar</param>
        /// <returns>Vista previa del comprobante</returns>
        [HttpPost("crear/recibo")]
        public async Task<IActionResult> Create(NewInvoiceViewModel model)
        {
            var userId = GetUserId();
            var pettyCash = await _pettyCashService.GetUserPettyCashWithSerialNumber(userId);
            if (pettyCash == null) return RedirectToAction("Index", "PettyCash", new { area = "Cashier" });

            var serialNumber = await _serialNumberService.GetUserSerialNumbersByUserIdAndDocumentType(userId, CORE.Helpers.ConstantHelpers.Treasury.DocumentType.INTERNAL_TICKET);
            if (serialNumber == null)
            {
                ErrorToastMessage("No posee número de serie relacionado");
                return RedirectToAction("Index", "PettyCash", new { area = "Cashier" });
            }

            var previewModel = new InvoiceViewModel
            {
                Date = $"{DateTime.UtcNow.ToDefaultTimeZone():dd/MM/yyyy}",
                PaymentType = ConstantHelpers.Treasury.Invoice.PaymentType.CASH,
                Canceled = false,
                Voucher = null,
                Comment = null,
                Database = model.Database
            };

            var details = new List<InvoiceDetailViewModel>();

            if (model.Database == 2)
            {
                var information = new InformationModel();
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Helpers.ConstantHelpers.Postgrade.ApiUrl}/api/PaymentApi/valida-usuario/{model.UserName}"))
                    {
                        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                            return BadRequest("El usuario no existe");

                        var apiResponse = await response.Content.ReadAsStringAsync();
                        information = JsonConvert.DeserializeObject<InformationModel>(apiResponse);
                    }
                }
                previewModel.FullName = information.Name;
                previewModel.Document = information.Document;
                previewModel.Username = information.Code;

                var uri = new UriBuilder($"{Helpers.ConstantHelpers.Postgrade.ApiUrl}/api/PaymentApi/obtener-deudas");
                var query = HttpUtility.ParseQueryString(uri.Query);
                query["ids"] = string.Join(',', model.Payments.Select(x => x.ToString()));
                uri.Query = query.ToString();
                var url = uri.ToString();

                var results = new List<PaymentModel>();
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync(url))
                    {
                        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                            return BadRequest();

                        var apiResponse = await response.Content.ReadAsStringAsync();
                        results = JsonConvert.DeserializeObject<List<PaymentModel>>(apiResponse);
                    }
                }

                details = results.Select(x => new InvoiceDetailViewModel
                {
                    Id = x.Id,
                    Quantity = x.Quantity,
                    Description = x.Description,
                    Total = x.Total,

                    AccountingPlan = "---",
                    Classifier = "---",
                    CurrentAccount = "---",
                    CurrentAccountId = Guid.Empty,

                    IsTaxed = x.IsTaxed,
                    IsFixedAmount = true
                }).ToList();

                previewModel.Total = results.Sum(x => x.Total);
                previewModel.Subtotal = results.Sum(x => x.SubTotal);
                previewModel.IgvAmount = results.Sum(x => x.Igv);
                previewModel.Discount = results.Sum(up => up.Discount);
                previewModel.HasPartialPayment = false;
            }
            else
            {
                var user = await _userManager.FindByNameAsync(model.UserName);
                previewModel.FullName = user.FullName;
                previewModel.Document = user.Document;
                previewModel.Username = user.UserName;

                var payments = await _paymentService.GetPaymentByListPaymentGuid(model.Payments);
                details = payments
                   .Select(i => new InvoiceDetailViewModel
                   {
                       Id = i.Id,
                       Description = i.Description,
                       Quantity = i.Quantity,
                       Total = i.IsPartialPayment ? i.Total - i.Payments.Sum(p => p.Total) : i.Total,

                       AccountingPlan = i.ConceptId != null ? $"{i.Concept.AccountingPlan.Code} - {i.Concept.AccountingPlan.Name}" : "---",
                       Classifier = i.ConceptId != null ? i.Concept.Code : "---",
                       CurrentAccount = i.ConceptId != null ? i.Concept.CurrentAccount.Name : "---",
                       CurrentAccountId = i.ConceptId != null ? i.Concept.CurrentAccountId : Guid.Empty,

                       IsTaxed = i.ConceptId != null ? i.Concept.IsTaxed : true,
                       IsFixedAmount = i.ConceptId != null && i.Discount == 0 ? i.Concept.IsFixedAmount : true,
                   }).ToList();

                previewModel.Total = details.Sum(x => x.Total);
                previewModel.Subtotal = payments.Sum(x => x.SubTotal - x.Payments.Sum(y => y.SubTotal));
                previewModel.IgvAmount = payments.Sum(x => x.IgvAmount - x.Payments.Sum(y => y.IgvAmount));
                previewModel.Discount = payments.Sum(up => up.Discount);

                if (payments.Count == 1)
                {
                    var partialPaymentconfiguration = await _configurationService.GetByKey(ConstantHelpers.Configuration.EconomicManagement.PARTIAL_PAYMENT);
                    if (partialPaymentconfiguration == null || payments.Any(x => x.Discount != 0))
                        previewModel.HasPartialPayment = false;
                    else
                        previewModel.HasPartialPayment = bool.Parse(partialPaymentconfiguration.Value);
                }
                else
                {
                    previewModel.HasPartialPayment = false;
                }
            }

            var invoices = await _invoiceService.GetBySerie(serialNumber.Series);
            var nextNumber = 1;
            if (invoices != null && invoices.Count > 0)
                nextNumber = invoices.Max(x => x.Number) + 1;

            previewModel.Number = $"{serialNumber.Series} - {nextNumber:00000000}";
            previewModel.InvoiceDetails = details;

            var currentAccounts = await _currentAccountService.GetAll();
            previewModel.CurrentAccounts = currentAccounts
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                }).ToList();

            return View("PreviewInvoice", previewModel);
        }

        /// <summary>
        /// Vista del detalle de un recibo generado
        /// </summary>
        /// <param name="id">Id del recibo</param>
        /// <returns>Vista de detalle</returns>
        [HttpGet("recibo/{id}")]
        public async Task<IActionResult> Invoice(Guid id)
        {
            var invoice = await _invoiceService.GetInvoice(id);
            var multiplePayments = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.MULTIPLE_PAYMENTS));
            ViewData["MultiplePayments"] = multiplePayments;

            var model = new InvoiceViewModel
            {
                Id = invoice.Id,
                Number = $"{invoice.Series} - {invoice.Number:00000000}",
                FullName = invoice.ClientName,
                Subtotal = invoice.Subtotal,
                IgvAmount = invoice.IgvAmount,
                Discount = invoice.Descount,
                Total = invoice.TotalAmount,
                Date = $"{invoice.Date:dd/MM/yyyy}",
                Document = invoice.Dni,
                PaymentType = invoice.PaymentType,
                Canceled = invoice.Canceled,
                Voucher = invoice.Voucher,
                Comment = invoice.Comment
            };

            var data = await _paymentService.GetPaymentListByInvoiceId(id);
            var details = data
               .Select(i => new InvoiceDetailViewModel
               {
                   Description = i.Description,
                   Total = i.Total,
                   Quantity = i.Quantity,
                   AccountingPlan = i.ConceptId != null ? $"{i.Concept.AccountingPlan.Code} - {i.Concept.AccountingPlan.Name}" : "---",
                   Classifier = i.ConceptId != null ? i.Concept.Code : "---",
                   CurrentAccount = i.CurrentAccountId.HasValue ? i.CurrentAccount.Name : i.ConceptId != null ? i.Concept.CurrentAccount.Name : "---",
               }).ToList();

            var isEnrollment = data.Any(x => x.Type == ConstantHelpers.PAYMENT.TYPES.ENROLLMENT || x.Type == ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT || x.Type == ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT_PROCESSED);
            ViewData["IsEnrollment"] = isEnrollment;

            model.InvoiceDetails = details;
            return View("Invoice2", model);
        }
        /// <summary>
        /// Retorna la lista de conceptos pagados en el recibo indicado
        /// </summary>
        /// <param name="id">Id del recibo</param>
        /// <returns>Lista de conceptos</returns>
        [HttpGet("recibo/{id}/detalle")]
        public async Task<IActionResult> GetInvoiceDetails(Guid id)
        {
            var data = await _paymentService.GetInvoiceDetailList(id);
            var result = data
                .Select(i => new
                {
                    id = i.Id,
                    concept = i.Description,
                    cost = i.Total
                }).ToList();

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de vouchers de banco relacionados al recibo
        /// </summary>
        /// <param name="id">Id del recibo</param>
        /// <returns>Objeto con la lista de vouchers</returns>
        [HttpGet("recibo/{id}/vouchers")]
        public async Task<IActionResult> GetInvoiceVouchers(Guid id)
        {
            var result = await _invoiceVoucherService.GetInvoiceVoucher(id);

            return Ok(result);
        }
        /// <summary>
        /// Método para generar el comprobante de pago y actualizar el estado de las deudas pagadas
        /// </summary>
        /// <param name="model">Modelo con los datos del recibo</param>
        /// <returns>Redirige a la vista de detalle del recibo</returns>
        [HttpPost("recibo")]
        public async Task<IActionResult> CancelInvoice(PostInvoiceViewModel model)
        {
            var userId = GetUserId();
            var pettyCash = await _pettyCashService.GetUserPettyCashWithSerialNumber(userId);
            if (pettyCash == null)
            {
                ErrorToastMessage("No posee una caja abierta");
                return BadRequest(new
                {
                    isLink = true,
                    url = "/caja"
                });
            }
            var serialNumber = await _serialNumberService.GetUserSerialNumbersByUserIdAndDocumentType(userId, ConstantHelpers.Treasury.DocumentType.INTERNAL_TICKET);
            if (serialNumber == null)
            {
                ErrorToastMessage("No posee número de serie relacionado");
                return BadRequest(new
                {
                    isLink = true,
                    url = "/caja"
                });
            }

            var dt = (DateTime?)null;
            if (!string.IsNullOrEmpty(model.VoucherDate))
                dt = ConvertHelpers.DatepickerToUtcDateTime(model.VoucherDate);

            var invoices = await _invoiceService.GetBySerie(serialNumber.Series);
            var nextNumber = 1;
            if (invoices != null && invoices.Count > 0) nextNumber = invoices.Max(x => x.Number) + 1;

            var invoice = new Invoice
            {
                PettyCashId = pettyCash.Id,
                Series = serialNumber.Series,
                Date = DateTime.UtcNow,
                Number = nextNumber,
                PaymentType = model.PaymentType,
                Canceled = true,
                Voucher = model?.Voucher,
                VoucherDate = dt,
                VoucherAmount = model.VoucherAmount,
                Comment = model.Comment
            };

            var phantomPayment = (Payment)null;
            if (model.PaymentType == ConstantHelpers.Treasury.Invoice.PaymentType.VOUCHER)
            {
                if ((model.IsPartialPayment && model.VoucherAmount != model.TotalAmount)
                    || model.VoucherAmount != model.PaymentDetails.Sum(x => x.Total))
                {
                    ErrorToastMessage("El monto del voucher no coincide con el monto a pagar");
                    return BadRequest(new
                    {
                        isLink = true,
                        url = "/pagos"
                    });
                }

                phantomPayment = await _paymentService.GetPhantomPaymentByVoucher(model.Voucher, ConvertHelpers.DatepickerToUtcDateTime(model.VoucherDate));

                if (phantomPayment != null)
                {
                    if (phantomPayment.WasBankPaymentUsed)
                    {
                        ErrorToastMessage("El nro. de voucher ingresado ya está enlazado a otro pago");
                        return BadRequest(new
                        {
                            isLink = true,
                            url = "/pagos"
                        });
                    }

                    if (phantomPayment.Total != model.VoucherAmount)
                    {
                        ErrorToastMessage("El monto del voucher ingresado no coincide con el registrado");
                        return BadRequest(new
                        {
                            isLink = true,
                            url = "/pagos"
                        });
                    }

                    _paymentService.Remove(phantomPayment);
                }
            }

            var isEnrollment = false;
            var invoiceDetails = new List<InvoiceDetail>();
            var incomes = new List<Income>();

            var totalAmount = 0.0M;
            var subtotal = 0.0M;
            var igvAmount = 0.0M;
            var discount = 0.0M;

            await _invoiceService.AddAsync(invoice);

            if (model.Database == 2)
            {
                var information = new InformationModel();
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync($"{Helpers.ConstantHelpers.Postgrade.ApiUrl}/api/PaymentApi/valida-usuario/{model.Username}"))
                    {
                        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                            return BadRequest("El usuario no existe");

                        var apiResponse = await response.Content.ReadAsStringAsync();
                        information = JsonConvert.DeserializeObject<InformationModel>(apiResponse);
                    }
                }

                var externalUser = await _externalUserService.GetByDni(information.Document);
                if (externalUser == null)
                {
                    externalUser = new ExternalUser
                    {
                        DocumentNumber = information.Document,
                        DocumentType = ConstantHelpers.DOCUMENT_TYPES.DNI,
                        Name = string.IsNullOrEmpty(information.Name) ? information.Document : information.Name,
                        FullName = string.IsNullOrEmpty(information.Name) ? information.Document : information.Name
                    };
                    await _externalUserService.Add(externalUser);
                }

                invoice.ExternalUserId = externalUser.Id;
                invoice.Dni = information.Document;
                invoice.ClientName = string.IsNullOrEmpty(information.Name) ? information.Document : information.Name;

                var uri = new UriBuilder($"{Helpers.ConstantHelpers.Postgrade.ApiUrl}/api/PaymentApi/obtener-deudas");
                var query = HttpUtility.ParseQueryString(uri.Query);
                query["ids"] = string.Join(',', model.Payments.Select(x => x.ToString()));
                uri.Query = query.ToString();
                var url = uri.ToString();

                var apiPayments = new List<PaymentModel>();
                using (var httpClient = new HttpClient())
                {
                    using (var response = await httpClient.GetAsync(url))
                    {
                        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                            return BadRequest();

                        var apiResponse = await response.Content.ReadAsStringAsync();
                        apiPayments = JsonConvert.DeserializeObject<List<PaymentModel>>(apiResponse);
                    }
                }

                var payments = new List<Payment>();

                var concepts = await _conceptService.GetAllWithIncludes();

                foreach (var apiPayment in apiPayments)
                {
                    var concept = concepts.FirstOrDefault(x => x.Code == apiPayment.ConceptCode);

                    var payment = new Payment
                    {
                        Type = ConstantHelpers.PAYMENT.TYPES.POSTGRADE_DATABASE,
                        Description = apiPayment.Description,
                        Total = apiPayment.Total,
                        SubTotal = apiPayment.SubTotal,
                        IgvAmount = apiPayment.Igv,
                        Discount = apiPayment.Discount,
                        Quantity = apiPayment.Quantity,
                        IssueDate = apiPayment.IssueDate,
                        InvoiceId = invoice.Id,
                        PaymentDate = invoice.Date,
                        Status = ConstantHelpers.PAYMENT.STATUS.PAID,
                        OperationType = ConstantHelpers.PAYMENT.OperationType.PETTY_CASH,
                        ExternalUserId = externalUser.Id,
                        ConceptId = concept != null ? concept.Id : (Guid?)null,
                        CurrentAccountId = concept != null ? concept.CurrentAccountId : (Guid?)null,
                        EntityId = apiPayment.Id
                    };

                    var detail = model.PaymentDetails.FirstOrDefault(x => x.Id == apiPayment.Id);
                    if (detail != null)
                        payment.CurrentAccountId = detail.CurrentAccountId;

                    if (phantomPayment != null)
                    {
                        payment.PaymentDate = phantomPayment.PaymentDate;
                        payment.OperationCodeB = phantomPayment.OperationCodeB;
                        payment.CurrentAccountId = phantomPayment.CurrentAccountId;
                        payment.BankAgentCode = phantomPayment.BankAgentCode;
                        payment.BankCashierCode = phantomPayment.BankCashierCode;
                        payment.BankCondition = phantomPayment.BankCondition;
                        payment.WasBankPaymentUsed = true;
                    }

                    invoiceDetails.Add(new InvoiceDetail
                    {
                        ConceptId = payment.ConceptId,
                        Code = payment.ConceptId.HasValue ? payment.Concept.Code : "",
                        Description = payment.Description,
                        InvoiceId = invoice.Id,
                        Quantity = payment.Quantity,
                        Total = payment.Total,
                        SubTotal = payment.SubTotal,
                        IgvAmount = payment.IgvAmount,
                        CurrentAccountId = payment.CurrentAccountId
                    });

                    await _paymentService.AddAsync(payment);

                    if (payment.ConceptId.HasValue)
                    {
                        if (!concept.IsDividedAmount)
                        {
                            //Si no se divide entonces el monto es completo 100%
                            incomes.Add(new Income
                            {
                                PaymentId = payment.Id,
                                DependencyId = concept.DependencyId,
                                Date = DateTime.UtcNow,
                                Amount = payment.Total,
                                Invoice = $"{invoice.Series} - {invoice.Number.ToString().PadLeft(ConstantHelpers.Treasury.Invoice.CORRELATIVE_PADLEFT, '0')}",
                                Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                                Description = $"{payment.Description}",
                                CurrentAccountId = payment.CurrentAccountId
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
                                        PaymentId = payment.Id,
                                        DependencyId = concept.DependencyId,
                                        Date = DateTime.UtcNow,
                                        Amount = payment.Total * conceptDistributionDetail.Weight / 100.0M,
                                        Invoice = $"{invoice.Series} - {invoice.Number:00000000}",
                                        Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                        Description = $"{payment.Description}",
                                        CurrentAccountId = payment.CurrentAccountId
                                    });
                                }
                                else
                                {
                                    incomes.Add(new Income
                                    {
                                        PaymentId = payment.Id,
                                        DependencyId = conceptDistributionDetail.DependencyId.Value,
                                        Date = DateTime.UtcNow,
                                        Amount = payment.Total * conceptDistributionDetail.Weight / 100.0M,
                                        Invoice = $"{invoice.Series} - {invoice.Number:00000000}",
                                        Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                        Description = model.IsPartialPayment ? $"{payment.Description} - Pago Parcial - ( {concept.ConceptDistribution.Name} )" : $"{payment.Description} ( {concept.ConceptDistribution.Name} )",
                                        CurrentAccountId = payment.CurrentAccountId
                                    });
                                }
                            }
                        }
                    }

                    totalAmount += payment.Total;
                    subtotal += payment.SubTotal;
                    igvAmount += payment.IgvAmount;
                    discount += payment.Discount;

                    //payments.Add(payment);

                    var apiModel = new PayDebtModel
                    {
                        Id = apiPayment.Id,
                        Observation = model.PaymentType == ConstantHelpers.Treasury.Invoice.PaymentType.VOUCHER
                        ? $"{invoice.InvoiceNumber}, RECIBO {model.Voucher} FECHA {model.VoucherDate}"
                        : $"{invoice.InvoiceNumber}",
                        PaymentDate = invoice.Date,
                        Receipt = invoice.InvoiceNumber
                    };

                    var apiModelJson = JsonConvert.SerializeObject(apiModel);
                    var requestContent = new StringContent(apiModelJson, Encoding.UTF8, "application/json");
                    //var requestContent = new StringContent(string.Empty, Encoding.UTF8, "application/json");

                    using (var httpClient = new HttpClient())
                    {
                        //using (var response = await httpClient.PutAsync($"{Helpers.ConstantHelpers.Postgrade.ApiUrl}/api/PaymentApi/pagar-deuda/{apiPayment.Id}", requestContent))
                        using (var response = await httpClient.PutAsync($"{Helpers.ConstantHelpers.Postgrade.ApiUrl}/api/PaymentApi/pagar-deuda", requestContent))
                        {
                            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                                return BadRequest("Ocurrió un problema con el servicio");

                            var apiResponse = await response.Content.ReadAsStringAsync();
                            var result = JsonConvert.DeserializeObject<ResultModel>(apiResponse);
                            if (!result.Result) return BadRequest("Ocurrió un problema realizando el pago");
                        }
                    }
                }

                invoice.PdfTemplate = ConstantHelpers.Treasury.Invoice.PdfTemplate.TICKET;
            }
            else
            {
                var user = await _userManager.FindByNameAsync(model.Username);
                var payments = await _paymentService.GetPaymentByListPaymentGuid(model.Payments);

                if (payments.Any(x => x.InvoiceId.HasValue))
                {
                    ErrorToastMessage("No se puede realizar el pago de una deuda ya pagada");
                    return BadRequest(new
                    {
                        isLink = true,
                        url = "/pagos"
                    });
                }

                if (payments.Count != 1 && model.IsPartialPayment)
                {
                    ErrorToastMessage("Los pagos parciales están disponibles solo para un solo pago");
                    return BadRequest(new
                    {
                        isLink = true,
                        url = "/pagos"
                    });
                }

                invoice.UserId = user.Id;
                invoice.Dni = user.Document ?? user.Dni;
                invoice.ClientName = user.FullName;


                if (model.IsPartialPayment)
                {
                    //pagos parciales son de un solo pago
                    var parentPayment = payments.FirstOrDefault();
                    parentPayment.IsPartialPayment = true;

                    //Registro del Pago Hijo
                    var childPayment = new Payment
                    {
                        ParentPaymentId = parentPayment.Id,

                        ConceptId = parentPayment.ConceptId,
                        Description = $"{parentPayment.Description} - Pago Parcial",
                        PaymentDate = DateTime.UtcNow,
                        EntityId = parentPayment.EntityId,
                        UserId = parentPayment.UserId,
                        Quantity = parentPayment.Quantity,
                        Type = parentPayment.Type,
                        IsPartialPayment = true,
                        Status = ConstantHelpers.PAYMENT.STATUS.PAID,
                        OperationType = ConstantHelpers.PAYMENT.OperationType.PETTY_CASH,
                        CurrentAccountId = parentPayment.CurrentAccountId,

                        InvoiceId = invoice.Id
                    };

                    var detail = model.PaymentDetails.FirstOrDefault(x => x.Id == parentPayment.Id);
                    if (detail != null) childPayment.CurrentAccountId = detail.CurrentAccountId;

                    childPayment.Total = model.TotalAmount;
                    if (!parentPayment.ConceptId.HasValue || parentPayment.Concept.IsTaxed)
                        childPayment.SubTotal = Math.Round(childPayment.Total / (1.00M + ConstantHelpers.PAYMENT.IGV), 2, MidpointRounding.AwayFromZero);
                    else
                        childPayment.SubTotal = childPayment.Total;
                    childPayment.IgvAmount = childPayment.Total - childPayment.SubTotal;

                    if (phantomPayment != null)
                    {
                        childPayment.PaymentDate = phantomPayment.PaymentDate;
                        childPayment.OperationCodeB = phantomPayment.OperationCodeB;
                        childPayment.CurrentAccountId = phantomPayment.CurrentAccountId;
                        childPayment.BankAgentCode = phantomPayment.BankAgentCode;
                        childPayment.BankCashierCode = phantomPayment.BankCashierCode;
                        childPayment.BankCondition = phantomPayment.BankCondition;
                        childPayment.WasBankPaymentUsed = true;
                    }

                    await _paymentService.AddAsync(childPayment);

                    var partialPayments = parentPayment.Payments.Sum(x => x.Total) + childPayment.Total;
                    if (partialPayments >= parentPayment.Total)
                    {
                        parentPayment.Status = ConstantHelpers.PAYMENT.STATUS.PAID;
                        parentPayment.PaymentDate = invoice.Date;
                    }

                    invoiceDetails.Add(new InvoiceDetail
                    {
                        ConceptId = parentPayment.ConceptId,
                        Code = parentPayment.ConceptId.HasValue ? parentPayment.Concept.Code : "",
                        Description = parentPayment.Description,
                        InvoiceId = invoice.Id,
                        Quantity = parentPayment.Quantity,
                        Total = childPayment.Total,
                        SubTotal = childPayment.SubTotal,
                        IgvAmount = childPayment.IgvAmount,
                        CurrentAccountId = childPayment.CurrentAccountId
                    });

                    if (childPayment.ConceptId.HasValue && string.IsNullOrEmpty(childPayment.OperationCodeB))
                    {
                        var concept = await _conceptService.GetWithIncludes(childPayment.ConceptId ?? Guid.Empty);
                        if (concept != null)
                        {
                            if (!concept.IsDividedAmount)
                            {
                                //Si no se divide entonces el monto es completo 100%
                                incomes.Add(new Income
                                {
                                    PaymentId = childPayment.Id,
                                    DependencyId = concept.DependencyId,
                                    Date = DateTime.UtcNow,
                                    Amount = childPayment.Total,
                                    Invoice = $"{invoice.Series} - {invoice.Number.ToString().PadLeft(ConstantHelpers.Treasury.Invoice.CORRELATIVE_PADLEFT, '0')}",
                                    Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                                    Description = $"{childPayment.Description}",
                                    CurrentAccountId = childPayment.CurrentAccountId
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
                                            PaymentId = childPayment.Id,
                                            DependencyId = concept.DependencyId,
                                            Date = DateTime.UtcNow,
                                            Amount = childPayment.Total * conceptDistributionDetail.Weight / 100.0M,
                                            Invoice = $"{invoice.Series} - {invoice.Number:00000000}",
                                            Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                            Description = $"{childPayment.Description}",
                                            CurrentAccountId = childPayment.CurrentAccountId
                                        });
                                    }
                                    else
                                    {
                                        incomes.Add(new Income
                                        {
                                            PaymentId = childPayment.Id,
                                            DependencyId = conceptDistributionDetail.DependencyId.Value,
                                            Date = DateTime.UtcNow,
                                            Amount = childPayment.Total * conceptDistributionDetail.Weight / 100.0M,
                                            Invoice = $"{invoice.Series} - {invoice.Number:00000000}",
                                            Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                            Description = $"{childPayment.Description} ({concept.ConceptDistribution.Name})",
                                            CurrentAccountId = childPayment.CurrentAccountId
                                        });
                                    }
                                }
                            }
                        }
                    }

                    totalAmount = childPayment.Total;
                    subtotal = childPayment.SubTotal;
                }
                else
                {
                    foreach (var payment in payments)
                    {
                        if (payment.IsPartialPayment)
                        {
                            payment.InvoiceId = null;

                            //Registro del pago hijo
                            var childPayment = new Payment
                            {
                                InvoiceId = invoice.Id,
                                PaymentDate = invoice.Date,

                                ConceptId = payment.ConceptId,
                                Description = $"{payment.Description} - Pago Parcial",
                                Discount = 0.00M,
                                EntityId = payment.EntityId,
                                UserId = payment.UserId,
                                ParentPaymentId = payment.Id,
                                Quantity = payment.Quantity,
                                Type = payment.Type,
                                IsPartialPayment = true,
                                Status = ConstantHelpers.PAYMENT.STATUS.PAID,
                                OperationType = ConstantHelpers.PAYMENT.OperationType.PETTY_CASH,
                                CurrentAccountId = payment.CurrentAccountId
                            };

                            var detail = model.PaymentDetails.FirstOrDefault(x => x.Id == payment.Id);
                            if (detail != null)
                            {
                                childPayment.CurrentAccountId = detail.CurrentAccountId;
                                childPayment.Total = detail.Total;

                                if (!payment.ConceptId.HasValue || payment.Concept.IsTaxed)
                                {
                                    childPayment.SubTotal = Math.Round(detail.Total / (1.00M + ConstantHelpers.PAYMENT.IGV), 2, MidpointRounding.AwayFromZero);
                                    childPayment.IgvAmount = childPayment.Total - childPayment.SubTotal;
                                }
                                else
                                {
                                    childPayment.SubTotal = childPayment.Total;
                                    childPayment.IgvAmount = 0;
                                }
                            }

                            if (phantomPayment != null)
                            {
                                childPayment.PaymentDate = phantomPayment.PaymentDate;
                                childPayment.OperationCodeB = phantomPayment.OperationCodeB;
                                childPayment.CurrentAccountId = phantomPayment.CurrentAccountId;
                                childPayment.BankAgentCode = phantomPayment.BankAgentCode;
                                childPayment.BankCashierCode = phantomPayment.BankCashierCode;
                                childPayment.BankCondition = phantomPayment.BankCondition;
                                childPayment.WasBankPaymentUsed = true;
                            }

                            await _paymentService.AddAsync(childPayment);

                            var partialPayments = payment.Payments.Sum(x => x.Total);// + childPayment.Total;
                            if (partialPayments >= payment.Total)
                            {
                                payment.Status = ConstantHelpers.PAYMENT.STATUS.PAID;
                                payment.PaymentDate = invoice.Date;
                            }

                            invoiceDetails.Add(new InvoiceDetail
                            {
                                ConceptId = childPayment.ConceptId,
                                Code = payment.ConceptId.HasValue ? payment.Concept.Code : "",
                                Description = childPayment.Description,
                                InvoiceId = invoice.Id,
                                Quantity = childPayment.Quantity,
                                Total = childPayment.Total,
                                SubTotal = childPayment.SubTotal,
                                IgvAmount = childPayment.IgvAmount,
                                CurrentAccountId = childPayment.CurrentAccountId
                            });

                            totalAmount += childPayment.Total;
                            subtotal += childPayment.SubTotal;
                            discount += childPayment.Discount;

                            //si tiene concepto relacionado y no fue un pago por batch de banco
                            if (childPayment.ConceptId.HasValue && string.IsNullOrEmpty(childPayment.OperationCodeB))
                            {
                                var concept = await _conceptService.GetWithIncludes(childPayment.ConceptId ?? Guid.Empty);
                                if (concept == null) continue;

                                if (!concept.IsDividedAmount)
                                {
                                    //Si no se divide entonces el monto es completo 100%
                                    incomes.Add(new Income
                                    {
                                        PaymentId = childPayment.Id,
                                        DependencyId = concept.DependencyId,
                                        Date = DateTime.UtcNow,
                                        Amount = childPayment.Total,
                                        Invoice = $"{invoice.Series} - {invoice.Number.ToString().PadLeft(ConstantHelpers.Treasury.Invoice.CORRELATIVE_PADLEFT, '0')}",
                                        Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                                        Description = $"{childPayment.Description}",
                                        CurrentAccountId = childPayment.CurrentAccountId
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
                                                PaymentId = childPayment.Id,
                                                DependencyId = concept.DependencyId,
                                                Date = DateTime.UtcNow,
                                                Amount = childPayment.Total * conceptDistributionDetail.Weight / 100.0M,
                                                Invoice = $"{invoice.Series} - {invoice.Number:00000000}",
                                                Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                                Description = $"{childPayment.Description}",
                                                CurrentAccountId = childPayment.CurrentAccountId
                                            });
                                        }
                                        else
                                        {
                                            incomes.Add(new Income
                                            {
                                                PaymentId = childPayment.Id,
                                                DependencyId = conceptDistributionDetail.DependencyId.Value,
                                                Date = DateTime.UtcNow,
                                                Amount = childPayment.Total * conceptDistributionDetail.Weight / 100.0M,
                                                Invoice = $"{invoice.Series} - {invoice.Number:00000000}",
                                                Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                                Description = $"{childPayment.Description} ({concept.ConceptDistribution.Name})",
                                                CurrentAccountId = childPayment.CurrentAccountId
                                            });
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            payment.InvoiceId = invoice.Id;
                            payment.PaymentDate = invoice.Date;
                            payment.Status = ConstantHelpers.PAYMENT.STATUS.PAID;
                            payment.OperationType = ConstantHelpers.PAYMENT.OperationType.PETTY_CASH;

                            var detail = model.PaymentDetails.FirstOrDefault(x => x.Id == payment.Id);
                            if (detail != null)
                            {
                                payment.CurrentAccountId = detail.CurrentAccountId;
                                payment.Total = detail.Total;

                                if (!payment.ConceptId.HasValue || payment.Concept.IsTaxed)
                                {
                                    payment.SubTotal = payment.Discount + Math.Round(detail.Total / (1.00M + ConstantHelpers.PAYMENT.IGV), 2, MidpointRounding.AwayFromZero);
                                    payment.IgvAmount = payment.Total + payment.Discount - payment.SubTotal;
                                }
                                else
                                {
                                    payment.SubTotal = payment.Discount + payment.Total;
                                    payment.IgvAmount = 0;
                                }
                            }

                            if (phantomPayment != null)
                            {
                                payment.PaymentDate = phantomPayment.PaymentDate;
                                payment.OperationCodeB = phantomPayment.OperationCodeB;
                                payment.CurrentAccountId = phantomPayment.CurrentAccountId;
                                payment.BankAgentCode = phantomPayment.BankAgentCode;
                                payment.BankCashierCode = phantomPayment.BankCashierCode;
                                payment.BankCondition = phantomPayment.BankCondition;
                                payment.WasBankPaymentUsed = true;
                            }

                            invoiceDetails.Add(new InvoiceDetail
                            {
                                ConceptId = payment.ConceptId,
                                Code = payment.ConceptId.HasValue ? payment.Concept.Code : "",
                                Description = payment.Description,
                                InvoiceId = invoice.Id,
                                Quantity = payment.Quantity,
                                Total = payment.Total,
                                SubTotal = payment.SubTotal,
                                IgvAmount = payment.IgvAmount,
                                CurrentAccountId = payment.CurrentAccountId
                            });

                            totalAmount += payment.Total;
                            subtotal += payment.SubTotal;
                            igvAmount += payment.IgvAmount;
                            discount += payment.Discount;

                            //si tiene concepto relacionado y no fue un pago por batch de banco
                            if (payment.ConceptId.HasValue && string.IsNullOrEmpty(payment.OperationCodeB))
                            {
                                var concept = await _conceptService.GetWithIncludes(payment.ConceptId ?? Guid.Empty);
                                if (concept == null) continue;

                                if (!concept.IsDividedAmount)
                                {
                                    //Si no se divide entonces el monto es completo 100%
                                    incomes.Add(new Income
                                    {
                                        PaymentId = payment.Id,
                                        DependencyId = concept.DependencyId,
                                        Date = DateTime.UtcNow,
                                        Amount = payment.Total,
                                        Invoice = $"{invoice.Series} - {invoice.Number.ToString().PadLeft(ConstantHelpers.Treasury.Invoice.CORRELATIVE_PADLEFT, '0')}",
                                        Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                                        Description = $"{payment.Description}",
                                        CurrentAccountId = payment.CurrentAccountId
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
                                                PaymentId = payment.Id,
                                                DependencyId = concept.DependencyId,
                                                Date = DateTime.UtcNow,
                                                Amount = payment.Total * conceptDistributionDetail.Weight / 100.0M,
                                                Invoice = $"{invoice.Series} - {invoice.Number:00000000}",
                                                Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                                Description = $"{payment.Description}",
                                                CurrentAccountId = payment.CurrentAccountId
                                            });
                                        }
                                        else
                                        {
                                            incomes.Add(new Income
                                            {
                                                PaymentId = payment.Id,
                                                DependencyId = conceptDistributionDetail.DependencyId.Value,
                                                Date = DateTime.UtcNow,
                                                Amount = payment.Total * conceptDistributionDetail.Weight / 100.0M,
                                                Invoice = $"{invoice.Series} - {invoice.Number:00000000}",
                                                Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                                                Description = model.IsPartialPayment ? $"{payment.Description} - Pago Parcial - ( {concept.ConceptDistribution.Name} )" : $"{payment.Description} ( {concept.ConceptDistribution.Name} )",
                                                CurrentAccountId = payment.CurrentAccountId
                                            });
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                //se revisa informacion relacionada a los pagos
                foreach (var payment in payments)
                {
                    if (payment.EntityId.HasValue)
                    {
                        var gradeCorrection = await _gradeCorrectionService.Get(payment.EntityId.Value);
                        if (gradeCorrection != null)
                        {
                            gradeCorrection.ToPay = false;
                            await _gradeCorrectionService.Update(gradeCorrection);
                        }
                    }

                    if (payment.Type == ConstantHelpers.PAYMENT.TYPES.ENROLLMENT
                          || payment.Type == ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT
                          || payment.Type == ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT_PROCESSED)
                        isEnrollment = true;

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

                    //if (payment.Type == CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT)
                    //{
                    //    if (payment.ConceptId.HasValue)
                    //    {
                    //        var procedure = await _procedureService.GetProcedureByConceptId(payment.ConceptId.Value);
                    //        if (procedure != null)
                    //        {

                    //            var term = await _termService.GetActiveTerm();
                    //            var procedureDependency = await _procedureDependencyService.FirstProcedureDependencyByProcedure(procedure.Id);

                    //            var userProcedure = new UserProcedure
                    //            {
                    //                UserId = user.Id,
                    //                ProcedureId = procedure.Id,
                    //                TermId = term != null ? term.Id : payment.TermId,
                    //                DependencyId = procedureDependency?.DependencyId,
                    //                Status = ConstantHelpers.USER_PROCEDURES.STATUS.REQUESTED,
                    //                PaymentId = payment.Id
                    //            };

                    //            await _userProcedureService.Insert(userProcedure);

                    //            payment.EntityId = userProcedure.Id;
                    //            payment.WasBankPaymentUsed = true;
                    //        }

                    //    }
                    //}
                }
                invoice.PdfTemplate = ConstantHelpers.Treasury.Invoice.PdfTemplate.TICKET;
            }

            invoice.TotalAmount = totalAmount;
            invoice.Subtotal = subtotal;
            invoice.Descount = discount;
            invoice.IgvAmount = igvAmount;

            await _incomeService.InsertRange(incomes);
            await _invoiceDetailsService.InsertRange(invoiceDetails);

            ViewData["IsEnrollment"] = isEnrollment;

            return Ok(invoice.Id);
        }
        /// <summary>
        /// Genera el recibo en formato PDF
        /// </summary>
        /// <param name="id">Id del recibo</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("recibo/imprimir")]
        public async Task<IActionResult> GeneratePdf(Guid id)
        {
            var dataInvoice = await _invoiceService.GetInvoiceList(id);
            var invoice = dataInvoice
                .Where(i => i.Id == id)
                .Select(i => new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.InvoiceViewModel
                {
                    Number = $"{i.Series} - {i.Number:00000000}",
                    FullName = i.ClientName,
                    TotalAmount = i.TotalAmount,
                    Date = $"{i.Date:dd/MM/yyyy}"
                }).First();

            var dataInvoiceDetail = await _paymentService.GetInvoiceDetailList(id);
            invoice.Details = dataInvoiceDetail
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

            return File(fileByte, "application/pdf");
        }
        /// <summary>
        /// Genera el recibo en el formato PDF para comprobantes de un solo concepto pagado
        /// </summary>
        /// <param name="id">Id del recibo</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("recibo/imprimir2")]
        public async Task<IActionResult> GeneratePdf2(Guid id)
        {
            var money = new MoneyExtensions();
            var userId = _userManager.GetUserId(User);
            var nameAndLastName = await _userService.GetNameComplete(userId);

            var dataPayment = await _paymentService.GetPaymentWithDataById(id);
            var query = dataPayment
                .Select(x => new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.Format.Invoice2ViewModel
                {
                    SerieNumber = x.Invoice != null ? $"{x.Invoice.Series}-{x.Invoice.Number:00000000}" : "",
                    Date = x.Invoice != null ? $"{x.Invoice.Date:yyyy-MM-dd}" : "",
                    AccountingPlan = x.Concept != null ? x.Concept.AccountingPlan.Code : "",
                    CtaCte = x.CurrentAccountId.HasValue ? x.CurrentAccount.Name : x.Concept != null ? x.Concept.CurrentAccount.Name : "",
                    TotalAmount = x.Invoice != null ? $"S/. {x.Invoice.TotalAmount}" : "",
                    //ClassName = x.Concept != null ? $"[{x.Concept.Dependency.Name}]" : "",
                    ClassName = x.Concept != null ? $"[{x.Concept.AccountingPlan.Code}] {x.Concept.AccountingPlan.Name}" : "",
                    PayDescription = x.Invoice != null ? $"{x.Description} {x.Invoice.Comment}" : x.Description,
                    TotaAmountWrite = money.Convert(x.Invoice.TotalAmount.ToString(), true, "SOLES"),
                    DateTimeWrite = GeneralHelpers.GetInstitutionLocation() + ", " + x.Invoice.Date.ToString("dddd dd MMMM yyyy", new CultureInfo("es-PE")),
                    UserNameAndLastName = nameAndLastName,
                    Logo = Path.Combine(_hostingEnvironment.WebRootPath, $"images/themes/{GeneralHelpers.GetTheme()}/logo.png"),
                    ClientName = x.Invoice.ClientName,
                    IsAnulled = x.Invoice != null ? x.Invoice.Annulled : false,
                }).FirstOrDefault();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 0, Bottom = 0, Left = 0, Right = 0 },
                DocumentTitle = $"Recibo Nro {query.SerieNumber}"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/Invoice2.cshtml", query);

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

            return File(fileByte, "application/pdf");
        }
        /// <summary>
        /// Genera el reporte en Excel de los conceptos pagados en el recibo
        /// </summary>
        /// <param name="id">Id del recibo</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("detalle/{id}/excel")]
        public async Task<IActionResult> Excel(Guid id)
        {
            var money = new MoneyExtensions();
            var userId = _userManager.GetUserId(User);
            var nameAndLastName = await _userService.GetNameComplete(userId);

            var dataPayment = await _paymentService.GetPaymentWithDataById(id);
            var query = dataPayment
                            .Select(x => new
                            {
                                SerieNumber = x.Invoice != null ? $"{x.Invoice.Series} - {x.Invoice.Number:00000000}" : "",
                                Date = x.Invoice != null ? $"{x.Invoice.Date:dd-MM-yyyy}" : "",
                                CtaCte = x.Concept != null ? x.Concept.Classifier.Code : "",
                                TotalAmount = x.Invoice != null ? $"S/. {x.Invoice.TotalAmount}" : "",
                                ClassName = x.Concept != null ? $"[{x.Concept.Classifier.Name}]" : "",
                                PayDescription = x.Description,
                                UserNameAndLastName = nameAndLastName
                            }).FirstOrDefault();

            var dt = new System.Data.DataTable();

            dt.TableName = "Reporte de Pagos";

            dt.Columns.Add("Serie");
            dt.Columns.Add("Fecha");
            dt.Columns.Add("Cta.Cte");
            dt.Columns.Add("Monto Total");
            dt.Columns.Add("Clasificador");
            dt.Columns.Add("Descripción de Pago");
            dt.Columns.Add("Tesorero");


            dt.Rows.Add(query.SerieNumber, query.Date, query.CtaCte, query.TotalAmount, query.ClassName, query.PayDescription, query.UserNameAndLastName);

            dt.AcceptChanges();

            string fileName = "Pagos Realizados.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Método para generar las deudas de matrícula según corresponda al estudiante
        /// </summary>
        /// <param name="code">Código de usuario</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("usuario/generar-matricula")]
        public async Task<IActionResult> GenerateEnrollment(string code)
        {
            var student = await _studentService.GetStudentByUserName(code);
            if (student == null) return BadRequest("El usuario indicado no es un alumno");

            #region Crea pagos matricula
            //Validar si esta activa la modalidad de pago previo a matricularse
            var enrollmentPaymentMethod = byte.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));

            if (enrollmentPaymentMethod == 3)
                await _paymentService.UpdateStudentEnrollmentPayments(student.Id);

            #endregion

            return Ok();
        }
        /// <summary>
        /// Genera la boleta de pago en formato PDF para comprobantes con múltiples conceptos pagados
        /// </summary>
        /// <param name="id">Id del recibo</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("recibo/imprimir3")]
        public async Task<IActionResult> GeneratePdf3(Guid id)
        {
            var money = new MoneyExtensions();

            var dataInvoice = await _invoiceService.GetInclude(id);
            var dataInvoiceDetail = await _paymentService.GetInvoiceDetailList(id);

            ApplicationUser userClient = null;

            if (dataInvoiceDetail.Count > 0)
            {
                var userId = dataInvoiceDetail.FirstOrDefault().UserId;
                userClient = await _userManager.FindByIdAsync(userId);
            }
            else if (!string.IsNullOrEmpty(dataInvoice.UserId))
            {
                userClient = await _userService.Get(dataInvoice.UserId);
            }
            else
            {
                var usersByDni = await _userService.GetAllByDni(dataInvoice.Dni);

                userClient = usersByDni.Any(x => string.IsNullOrEmpty(x.RelationId)) ?
                    usersByDni.Where(x => string.IsNullOrEmpty(x.RelationId)).FirstOrDefault() :
                    usersByDni.FirstOrDefault();
            }

            var student = await _studentService.GetStudentByUser(userClient?.Id);
            var user = await _userService.GetUserByClaim(User);

            var invoice = new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.InvoiceViewModel
            {
                Number = $"{dataInvoice.Series} - {dataInvoice.Number:00000000}",
                FullName = dataInvoice.ClientName,
                TotalAmount = dataInvoice.TotalAmount,
                DateTime = dataInvoice.Date.ToDefaultTimeZone(),
                AmountAsWords = money.Convert(dataInvoice.TotalAmount.ToString(), true),
                Username = userClient?.UserName,
                UserGenerate = user.UserName,
                IsAnulled = dataInvoice.Annulled
            };

            if (student != null)
            {
                var career = await _careerService.Get(student.CareerId);
                invoice.Career = career.Name;
            }

            if (dataInvoiceDetail.Count > 0)
            {
                invoice.Details = dataInvoiceDetail
                    .Select(x => new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.InvoiceDetailViewModel
                    {
                        Concept = $"{x.Description} {dataInvoice.Comment}",
                        Code = x.ConceptId.HasValue ? x.Concept.Code : "",
                        Quantity = 1,
                        UnitaryAmount = x.Total,
                        Amount = x.Total
                    }).ToList();
            }
            else
            {
                var invoiceDetails = await _invoiceDetailsService.GetByInvoice(id);

                invoice.Details = invoiceDetails
                    .Select(x => new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.InvoiceDetailViewModel
                    {
                        Concept = x.Description + " " + dataInvoice.Comment,
                        Code = x.Code,
                        Quantity = 1,
                        UnitaryAmount = x.Total,
                        Amount = x.Total
                    }).ToList();
            }

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A5,
                Margins = new DinkToPdf.MarginSettings { Top = 0, Bottom = 0, Left = 0, Right = 0 },
                DocumentTitle = $"Recibo Nro {invoice.Number}"
            };

            //return View("/Views/Templates/Invoice3.cshtml", invoice);
            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/Invoice3.cshtml", invoice);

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

            return File(fileByte, "application/pdf");
        }
        /// <summary>
        /// Método para generar el recibo de pago en formato PDF variando el diseño según el tipo de documento 
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Documento PDF</returns>
        [HttpGet("recibo/generar-pdf")]
        public async Task<IActionResult> GeneratePdfTemplate(Guid id)
        {
            var money = new MoneyExtensions();
            var dataInvoice = await _invoiceService.GetInclude(id);

            if (dataInvoice.PdfTemplate == ConstantHelpers.Treasury.Invoice.PdfTemplate.UNIQUE_CONCEPT)
            {
                var userId = _userManager.GetUserId(User);
                var nameAndLastName = await _userService.GetNameComplete(userId);

                var dataPayment = await _paymentService.GetPaymentWithDataById(id);
                var includeSignature = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.INCLUDE_SIGNATURE_IN_DOCOUMENTS));
                var signatureFile = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.SIGNATURE_FILE);

                var model = new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.Format.Invoice2ViewModel();

                if (dataPayment.Any())
                {
                    model = dataPayment
                   .Select(x => new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.Format.Invoice2ViewModel
                   {
                       SerieNumber = x.Invoice != null ? $"{x.Invoice.Series}-{x.Invoice.Number:00000000}" : "",
                       Date = x.Invoice != null ? $"{x.Invoice.Date:yyyy-MM-dd}" : "",
                       AccountingPlan = x.Concept != null ? x.Concept.AccountingPlan.Code : "",
                       CtaCte = x.CurrentAccountId.HasValue ? x.CurrentAccount.Name : x.Concept != null ? x.Concept.CurrentAccount.Name : "",
                       TotalAmount = x.Invoice != null ? $"S/. {x.Invoice.TotalAmount}" : "",
                       ClassName = x.Concept != null ? $"[{x.Concept.AccountingPlan.Code}] {x.Concept.AccountingPlan.Name}" : "",
                       PayDescription = x.Invoice != null ? $"{x.Description} {x.Invoice.Comment}" : x.Description,
                       TotaAmountWrite = money.Convert(x.Invoice.TotalAmount.ToString(), true, "SOLES"),
                       DateTimeWrite = GeneralHelpers.GetInstitutionLocation() + ", " + x.Invoice.Date.ToString("dddd dd MMMM yyyy", new CultureInfo("es-PE")),
                       UserNameAndLastName = nameAndLastName,
                       Logo = Path.Combine(_hostingEnvironment.WebRootPath, $"images/themes/{GeneralHelpers.GetTheme()}/logo.png"),
                       ClientName = x.Invoice.ClientName,
                       IsAnulled = dataInvoice.Annulled
                   }).FirstOrDefault();
                }
                else
                {
                    var invoiceDetails = await _invoiceDetailsService.GetByInvoice(id);

                    model = invoiceDetails
                        .Select(x => new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.Format.Invoice2ViewModel
                        {
                            SerieNumber = x.Invoice != null ? $"{x.Invoice.Series}-{x.Invoice.Number:00000000}" : "",
                            Date = x.Invoice != null ? $"{x.Invoice.Date:yyyy-MM-dd}" : "",
                            AccountingPlan = x.ConceptId.HasValue ? x.Concept.AccountingPlan.Code : "",
                            CtaCte = x.CurrentAccountId.HasValue ? x.CurrentAccount.Name : x.ConceptId.HasValue ? x.Concept.CurrentAccount.Name : "",
                            TotalAmount = x.Invoice != null ? $"S/. {x.Invoice.TotalAmount}" : "",
                            ClassName = x.Concept != null ? $"[{x.Concept.AccountingPlan.Code}] {x.Concept.AccountingPlan.Name}" : "",
                            PayDescription = x.Invoice != null ? $"{x.Description} {x.Invoice.Comment}" : x.Description,
                            TotaAmountWrite = money.Convert(x.Invoice.TotalAmount.ToString(), true, "SOLES"),
                            DateTimeWrite = GeneralHelpers.GetInstitutionLocation() + ", " + x.Invoice.Date.ToString("dddd dd MMMM yyyy", new CultureInfo("es-PE")),
                            UserNameAndLastName = nameAndLastName,
                            Logo = Path.Combine(_hostingEnvironment.WebRootPath, $"images/themes/{GeneralHelpers.GetTheme()}/logo.png"),
                            ClientName = x.Invoice.ClientName,
                            IsAnulled = dataInvoice.Annulled
                        }).FirstOrDefault();
                }

                if (includeSignature && !string.IsNullOrEmpty(signatureFile))
                {
                    model.SignatureFile = Url.Action(nameof(HomeController.DownloadFile), "Home", new { area = "", path = signatureFile });

                    using (var mem = new MemoryStream())
                    {
                        var storage = new CloudStorageService(_storageCredentials);
                        await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.TREASURY_DOCUMENTS, signatureFile);
                        var extension = Path.GetExtension(signatureFile);

                        model.SignatureFile = $"data:image/{extension};base64,{Convert.ToBase64String(mem.ToArray())}";
                    }
                }

                var globalSettings = new DinkToPdf.GlobalSettings
                {
                    ColorMode = DinkToPdf.ColorMode.Color,
                    Orientation = DinkToPdf.Orientation.Portrait,
                    PaperSize = DinkToPdf.PaperKind.A5,
                    Margins = new DinkToPdf.MarginSettings { Top = 0, Bottom = 0, Left = 0, Right = 0 },
                    DocumentTitle = $"Recibo Nro {model.SerieNumber}"
                };

                var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/Invoice2.cshtml", model);
                //return View("/Views/Templates/Invoice2.cshtml", model);

                var objectSettings = new DinkToPdf.ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    WebSettings = { DefaultEncoding = "utf-8" }
                };

                var pdf = new DinkToPdf.HtmlToPdfDocument()
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };

                var fileByte = _dinkConverter.Convert(pdf);

                return File(fileByte, "application/pdf");
            }
            else if (dataInvoice.PdfTemplate == ConstantHelpers.Treasury.Invoice.PdfTemplate.TICKET)
            {
                var allowDependencySelection = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.ALLOW_DEPENDENCY_SELECTION_ON_SALE));

                var user = _userManager.GetUserName(User);
                var userData = await _userManager.GetUserAsync(User);
                var invoice = new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.InvoiceViewModel
                {
                    User = user,
                    UserFullName = userData.Name,
                    Number = $"{dataInvoice.Series} - {dataInvoice.Number:00000000}",
                    Address = dataInvoice.ExternalUserId.HasValue ? dataInvoice.ExternalUser.Address
                    : !string.IsNullOrEmpty(dataInvoice.UserId) ? dataInvoice.User.Address : "",
                    DocumentType = dataInvoice.DocumentType == ConstantHelpers.Treasury.DocumentType.INTERNAL_TICKET || dataInvoice.DocumentType == ConstantHelpers.Treasury.DocumentType.TICKET
                    ? "RECIBO DE PAGO" : "FACTURA ELECTRÓNICA",
                    FullName = dataInvoice.ClientName,
                    Igv = dataInvoice.IgvAmount,
                    SubTotal = dataInvoice.Subtotal,
                    Discount = dataInvoice.Descount,
                    TotalAmount = dataInvoice.TotalAmount,
                    Ruc = dataInvoice.ExternalUserId.HasValue ? dataInvoice.ExternalUser.DocumentNumber
                    : !string.IsNullOrEmpty(dataInvoice.UserId) ? dataInvoice.User.Document : "",
                    Date = $"{dataInvoice.Date.ToDefaultTimeZone():dd/MM/yyyy}",
                    Time = $"{dataInvoice.Date.ToDefaultTimeZone():HH\\:mm}",
                    AmountAsWords = NumberToText(dataInvoice.TotalAmount),
                    IsAnulled = dataInvoice.Annulled,
                    Comment = dataInvoice.Comment
                };

                var institutionName = await GetConfigurationValue(ConstantHelpers.Configuration.General.INSTITUTION_NAME);
                var institutionRuc = await GetConfigurationValue(ConstantHelpers.Configuration.General.INSTITUTION_RUC);
                var institutionAddress = await GetConfigurationValue(ConstantHelpers.Configuration.General.INSTITUTION_ADDRESS);
                var ticketHeader = await GetConfigurationValue(ConstantHelpers.Configuration.EconomicManagement.TICKET_HEADER);
                var ticketFontSize = int.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.EconomicManagement.TICKET_FONT_SIZE));

                invoice.InstitutionName = institutionName;
                invoice.InstitutionRuc = institutionRuc;
                invoice.InstitutionAddress = institutionAddress;
                invoice.Title = ticketHeader;
                invoice.FontSize = ticketFontSize;

                if (dataInvoice.DocumentType == ConstantHelpers.Treasury.DocumentType.INTERNAL_TICKET)
                {
                    var internalTicketTitle = await GetConfigurationValue(ConstantHelpers.Configuration.EconomicManagement.INTERNAL_TICKET_TITLE);
                    invoice.DocumentType = internalTicketTitle;
                }

                var invoiceDetails = await _invoiceDetailsService.GetByInvoice(id);
                invoice.Details = invoiceDetails
                    .Select(x => new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.InvoiceDetailViewModel
                    {
                        Quantity = x.Quantity,
                        Concept = $"{x.Description} {dataInvoice.Comment}",
                        UnitaryAmount = Math.Round(x.Total / x.Quantity, 2, MidpointRounding.AwayFromZero),
                        Amount = x.Total,
                        Exonerated = x.ConceptId.HasValue && !x.Concept.IsTaxed ? x.SubTotal : 0M,
                    }).ToList();

                var invoicePayments = await _paymentService.GetPaymentsByIdList(id);
                if (/*allowDependencySelection && */invoicePayments.Any() && invoicePayments.FirstOrDefault().Incomes.Any())
                {
                    var income = invoicePayments.FirstOrDefault().Incomes.FirstOrDefault();
                    var dependency = await _dependencyService.Get(income.DependencyId);

                    invoice.Dependency = dependency.Name;
                }

                var globalSettings = new DinkToPdf.GlobalSettings
                {
                    ColorMode = DinkToPdf.ColorMode.Grayscale,
                    Orientation = DinkToPdf.Orientation.Portrait,
                    PaperSize = DinkToPdf.PaperKind.Number9Envelope,
                    Margins = new DinkToPdf.MarginSettings { Top = 0, Bottom = 0, Left = 0, Right = 0 },
                    DocumentTitle = $"Recibo Nro {invoice.Number}recibo"
                };

                var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/Ticket.cshtml", invoice);

                var objectSettings = new DinkToPdf.ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    WebSettings = { DefaultEncoding = "utf-8" }
                };

                var pdf = new DinkToPdf.HtmlToPdfDocument()
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };

                var fileByte = _dinkConverter.Convert(pdf);
                if (dataInvoice.Annulled)
                    _pdfSharpService.AddWatermarkToAllPages(ref fileByte, "ANULADO", 90, 65);

                return File(fileByte, "application/pdf");
            }
            else
            {
                var dataInvoiceDetail = await _paymentService.GetInvoiceDetailList(id);

                ApplicationUser userClient = null;

                if (dataInvoiceDetail.Count > 0)
                {
                    var userId = dataInvoiceDetail.FirstOrDefault().UserId;
                    userClient = await _userManager.FindByIdAsync(userId);
                }
                else if (!string.IsNullOrEmpty(dataInvoice.UserId))
                {
                    userClient = await _userService.Get(dataInvoice.UserId);
                }
                else
                {
                    var usersByDni = await _userService.GetAllByDni(dataInvoice.Dni);

                    userClient = usersByDni.Any(x => string.IsNullOrEmpty(x.RelationId)) ?
                        usersByDni.Where(x => string.IsNullOrEmpty(x.RelationId)).FirstOrDefault() :
                        usersByDni.FirstOrDefault();
                }

                var student = await _studentService.GetStudentByUser(userClient?.Id);
                var user = await _userService.GetUserByClaim(User);

                var invoice = new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.InvoiceViewModel
                {
                    Number = $"{dataInvoice.Series}-{dataInvoice.Number:00000000}",
                    FullName = dataInvoice.ClientName,
                    TotalAmount = dataInvoice.TotalAmount,
                    Discount = dataInvoice.Descount,
                    DateTime = dataInvoice.Date.ToDefaultTimeZone(),
                    AmountAsWords = money.Convert(dataInvoice.TotalAmount.ToString(), true),
                    Username = userClient?.UserName,
                    UserGenerate = user.UserName,
                    IsAnulled = dataInvoice.Annulled
                };

                if (student != null)
                {
                    var career = await _careerService.Get(student.CareerId);
                    invoice.Career = career.Name;
                }

                if (dataInvoiceDetail.Count > 0)
                {
                    invoice.Details = dataInvoiceDetail
                        .Select(x => new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.InvoiceDetailViewModel
                        {
                            Concept = x.Description + " " + dataInvoice.Comment,
                            Code = x.Concept.Code,
                            Quantity = x.Quantity,
                            UnitaryAmount = x.Total / x.Quantity,
                            Amount = x.Total
                        }).ToList();
                }
                else
                {
                    var invoiceDetails = await _invoiceDetailsService.GetByInvoice(id);

                    invoice.Details = invoiceDetails
                        .Select(x => new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.InvoiceDetailViewModel
                        {
                            Concept = x.Description + " " + dataInvoice.Comment,
                            Code = x.Code,
                            Quantity = x.Quantity,
                            UnitaryAmount = x.Total / x.Quantity,
                            Amount = x.Total
                        }).ToList();
                }

                var globalSettings = new DinkToPdf.GlobalSettings
                {
                    ColorMode = DinkToPdf.ColorMode.Color,
                    Orientation = DinkToPdf.Orientation.Portrait,
                    PaperSize = DinkToPdf.PaperKind.A5,
                    Margins = new DinkToPdf.MarginSettings { Top = 0, Bottom = 0, Left = 0, Right = 0 },
                    DocumentTitle = $"Recibo Nro {invoice.Number}"
                };

                var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/Invoice3.cshtml", invoice);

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

                return File(fileByte, "application/pdf");
            }
        }
        /// <summary>
        /// Genera la constancia de no adeudo del usuario
        /// </summary>
        /// <param name="code">Código de usuario</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("imprimir/constancia-no-deudas")]
        public async Task<IActionResult> PrintProofNoDebt(string code)
        {
            var user = await _userManager.FindByNameAsync(code);
            var student = await _studentService.GetStudentByUser(user.Id);

            var debts = await _paymentService.GetPendingPayments(code);
            var hasPendingDebts = debts.Any();
            if (hasPendingDebts) return BadRequest();
            if (student == null) return BadRequest();

            var model = new ProofNoDebtViewModel
            {
                UserName = user.UserName,
                FullName = user.FullName,
                Sex = user.Sex,
                Image = Path.Combine(_hostingEnvironment.WebRootPath, $"images/themes/{GeneralHelpers.GetTheme()}/logo-report.png"),
                SubHeader = "OFICINA DE TESORERIA",
                Date = DateTime.UtcNow.ToDefaultTimeZone().ToString("dddd, dd MMMM yyyy", new CultureInfo("es-PE")),
                University = new UniversityInformation
                {
                    Address = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.INSTITUTION_ADDRESS),
                    PhoneNumber = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.INSTITUTION_PHONENUMBER),
                    Campus = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.IntranetManagement.DOCUMENT_MAIN_CAMPUS),
                    HeaderOffice = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.IntranetManagement.DOCUMENT_MAIN_OFFICE),
                    Office = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.IntranetManagement.DOCUMENT_OFFICE),
                    Sender = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.IntranetManagement.DOCUMENT_SENDER),
                    WebSite = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.INSTITUTION_WEBSITE),
                },
                Career = student.Career.Name,
                Faculty = student.Career.Faculty.Name,
                Location = CORE.Helpers.GeneralHelpers.GetInstitutionLocation()
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                DocumentTitle = $"{user.UserName} - Constancia de no adeudo",
                DPI = 290
            };

            //return View("/Views/Templates/Invoice3.cshtml", invoice);
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Cashier/Views/Payment/ProofNoDebtPdf.cshtml", model);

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

            var filename = $"{globalSettings.DocumentTitle}.pdf";
            return File(fileByte, "application/pdf", filename);
        }
    }
}
