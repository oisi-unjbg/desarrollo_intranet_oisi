using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.SaleViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ECONOMICMANAGEMENT.Services.ElectronicIssuance;
using AKDEMIC.ECONOMICMANAGEMENT.Services.Sunat;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.CASHIER)]
    [Area("Cashier")]
    [Route("venta-rapida")]
    public class SaleController : BaseController
    {
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private readonly IElectronicIssuanceService _electronicIssuanceService;
        private readonly ISunatService _sunatService;
        private readonly IPettyCashService _pettyCashService;
        private readonly ISerialNumberService _serialNumberService;
        private readonly IInvoiceService _invoiceService;
        private readonly IConceptService _conceptService;
        private readonly IExternalUserService _externalUserService;
        private readonly IPaymentService _paymentService;
        public SaleController(UserManager<ApplicationUser> userManager,
            IPettyCashService pettyCashService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IElectronicIssuanceService electronicIssuanceService,
            ISunatService sunatService,
            ISerialNumberService serialNumberService,
            IInvoiceService invoiceService,
            IConceptService conceptService,
            IExternalUserService externalUserService,
            IConfigurationService configurationService,
            IPaymentService paymentService,
            IDataTablesService dataTablesService) : base(userManager, dataTablesService, configurationService)
        {
            _pettyCashService = pettyCashService;
            _dinkConverter = dinkConverter;
            _serialNumberService = serialNumberService;
            _viewRenderService = viewRenderService;
            _electronicIssuanceService = electronicIssuanceService;
            _sunatService = sunatService;
            _invoiceService = invoiceService;
            _conceptService = conceptService;
            _externalUserService = externalUserService;
            _paymentService = paymentService;
        }
        /// <summary>
        /// Vista general de ventas a usuarios externos a la universidad
        /// </summary>
        /// <returns>Vista inicial</returns>
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            var hasPettyCash = await _pettyCashService.HasPettyCash(userId);

            if (!hasPettyCash)
            {
                ErrorToastMessage("No cuenta con una caja abierta");
                return RedirectToAction("Index", "PettyCash", new { area = "Cashier" });
            }
            return View();
        }
        /// <summary>
        /// Método para consultar la información del contribuyente con la Sunat a través de su RUC
        /// </summary>
        /// <param name="ruc">Número RUC</param>
        /// <returns>Objeto con datos del contribuyente</returns>
        [HttpGet("consulta-por-ruc")]
        public async Task<IActionResult> QuerySunat([FromQuery] string ruc)
        {
            try
            {
                var result = _sunatService.GetResponse(ruc);

                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest("No se ha completado la consulta, intentar de nuevo.");
            }
        }
        /// <summary>
        /// Retorna el número de serie según el tipo de comprobante elegido, boleta o factura.
        /// </summary>
        /// <param name="type">Tipo de comprobante</param>
        /// <returns>Texto con el número de serie</returns>
        [HttpGet("serie/get")]
        public async Task<IActionResult> GetUserSerialNumber(byte type)
        {
            var userId = GetUserId();
            var serialNumber = await _serialNumberService.GetUserSerialNumbersByUserIdAndDocumentType(userId, type);

            if (serialNumber == null) return BadRequest("No posee un nro. de serie relacionado");

            var invoices = await _invoiceService.GetBySerie(serialNumber.Series);

            var nextNumber = 1;

            if (invoices != null && invoices.Count > 0)
            {
                nextNumber = invoices.Max(x => x.Number) + 1;
            }

            return Ok($"{serialNumber.Series} - {nextNumber:00000000}");
        }
        /// <summary>
        /// Retorna la lista de conceptos disponibles para el usuario cajero
        /// </summary>
        /// <param name="term">Término a filtrar</param>
        /// <returns>Objeto con lista de conceptos</returns>
        [HttpGet("conceptos")]
        public async Task<IActionResult> GetUserConcepts(string term)
        {
            var userId = GetUserId();
            var result = await _conceptService.GetUserConcepts(userId, term);

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de clientes registrados en el sistema
        /// </summary>
        /// <param name="term">Término a buscar</param>
        /// <param name="typeOfMovement">Tipo de documento</param>
        /// <returns>Objeto con lista de clientes</returns>
        [HttpGet("clientes")]
        public async Task<IActionResult> GetClients(string term, byte typeOfMovement = ConstantHelpers.DOCUMENT_TYPES.DNI)
        {
            if (typeOfMovement == ConstantHelpers.Treasury.DocumentType.BILL)
            {
                var users = await _externalUserService.GetExternalUsersByTermSelect2(term, ConstantHelpers.DOCUMENT_TYPES.RUC);
                var result = new
                {
                    items = users
                };

                return Ok(result);
            }
            else
            {
                var users = await _externalUserService.GetExternalUsersByTermSelect2(term, ConstantHelpers.DOCUMENT_TYPES.DNI);
                var result = new
                {
                    items = users
                };

                return Ok(result);
            }
        }
        /// <summary>
        /// Retorna el detalle del concepto indicado
        /// </summary>
        /// <param name="id">Id del concepto</param>
        /// <returns>Objeto con la descripción y precio del concepto</returns>
        [HttpGet("conceptos/detalle/{id}")]
        public async Task<IActionResult> GetConceptDetail(Guid id)
        {
            var concept = await _conceptService.GetConcept(id);

            var result = new
            {
                description = concept.Description,
                amount = concept.Amount
            };

            return Ok(result);
        }
        /// <summary>
        /// Método usado para registrar un nuevo cliente en el sistema
        /// </summary>
        /// <param name="model">Modelo con los datos del cliente</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("clientes/registrar")]
        public async Task<IActionResult> CreateClient(ClientViewModel model)
        {
            var externalUser = new ExternalUser
            {
                DocumentType = model.IdentificationDocumentType,
                DocumentNumber = model.IdentificationDocumentNumber,
                Address = model.Address,
                PhoneNumber = model.ContactPhone,
                Email = model.ContactEmail
            };

            if (model.IdentificationDocumentType == ConstantHelpers.DOCUMENT_TYPES.RUC)
            {
                if (string.IsNullOrEmpty(model.BusinessName))
                {
                    return BadRequest("Debe ingresar nombre de la razón social");
                }
                externalUser.BusinessName = model.BusinessName;
                externalUser.Name = model.BusinessName;
            }
            else
            {
                if (string.IsNullOrEmpty(model.Name))
                {
                    return BadRequest("Debe ingresar el nombre del cliente");
                }
                externalUser.Name = model.Name;
                externalUser.PaternalSurname = model.PatSurname;
                externalUser.MaternalSurname = model.MatSurname;
            }

            await _externalUserService.Insert(externalUser);

            return Ok();
        }
        /// <summary>
        /// Método para registrar el nuevo comprobante con los conceptos y pagos del cliente
        /// </summary>
        /// <param name="model">Modelo con los datos del comprobante</param>
        /// <returns>Id del recibo generado</returns>
        [HttpPost("registrar")]
        public async Task<IActionResult> Create(SaleViewModel model)
        {
            try
            {

                var userId = GetUserId();
                var pettyCash = await _pettyCashService.GetUserPettyCashWithSerialNumber(userId);

                var serialNumber = await _serialNumberService.GetUserSerialNumbersByUserIdAndDocumentType(userId, model.DocumentType);

                if (serialNumber == null) return BadRequest("No posee un nro. de serie relacionado");

                var invoices = await _invoiceService.GetBySerie(serialNumber.Series);

                var nextNumber = 1;

                if (invoices != null && invoices.Count > 0)
                {
                    nextNumber = invoices.Max(x => x.Number) + 1;
                }

                var details = JsonConvert.DeserializeObject<IEnumerable<SaleDetailViewModel>>(model.Details).ToList();
                if (details.Count == 0) return BadRequest("Debe indicar por lo menos un concepto");

                var externalUser = await _externalUserService.Get(model.ClientId);

                var totalAmount = details.Sum(up => up.UnitaryPrice * (decimal)up.Quantity);
                var subtotal = totalAmount / (1.00M + CORE.Helpers.ConstantHelpers.Treasury.IGV);
                var igv = totalAmount - subtotal;

                var invoice = new ENTITIES.Models.Intranet.Invoice
                {
                    DocumentType = model.DocumentType,
                    Series = serialNumber.Series,
                    Number = nextNumber,
                    PettyCashId = pettyCash.Id,
                    ClientName = externalUser.FullName,
                    Dni = externalUser.DocumentNumber,
                    TotalAmount = totalAmount,
                    IgvAmount = igv,
                    Subtotal = subtotal,
                    Date = DateTime.UtcNow,
                    ExternalUserId = externalUser.Id,
                    PaymentType = model.PaymentType,
                    Voucher = model.Voucher,
                    Comment = model.Comment,
                    Canceled = true
                };

                Payment phantomPayment = null;
                if (model.PaymentType == CORE.Helpers.ConstantHelpers.Treasury.Invoice.PaymentType.VOUCHER)
                {
                    if (model.VoucherAmount != invoice.TotalAmount) return BadRequest("El monto del voucher no coincide con el monto a pagar");
                    phantomPayment = await _paymentService.GetPhantomPaymentByVoucher(model.Voucher, CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.VoucherDate));

                    if (phantomPayment != null)
                    {
                        if (phantomPayment.WasBankPaymentUsed) return BadRequest("El nro. de voucher ingresado ya está enlazado a otro pago");
                        if (phantomPayment.Total != model.VoucherAmount) return BadRequest("El monto del voucher ingresado no coincide con el registrado");

                        await _paymentService.Delete(phantomPayment);
                    }
                }

                var payments = new List<Payment>();
                foreach (var item in details)
                {
                    var total = item.UnitaryPrice * (decimal)item.Quantity;
                    var sub = total / (1.00M + CORE.Helpers.ConstantHelpers.Treasury.IGV);
                    var igvAmount = total - sub;

                    var payment = new Payment
                    {
                        Quantity = Convert.ToDecimal(item.Quantity),
                        Description = item.Name,
                        EntityId = item.ProductId,
                        ConceptId = item.ProductId,
                        Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT,
                        IssueDate = DateTime.UtcNow,
                        Status = CORE.Helpers.ConstantHelpers.PAYMENT.STATUS.PAID,
                        OperationType = ConstantHelpers.PAYMENT.OperationType.PETTY_CASH,
                        Invoice = invoice,
                        PaymentDate = invoice.Date,

                        SubTotal = sub,
                        IgvAmount = igvAmount,
                        Discount = 0.00M,
                        Total = total,
                    };

                    if (phantomPayment != null)
                    {
                        payment.PaymentDate = phantomPayment.PaymentDate;
                        payment.OperationCodeB = phantomPayment.OperationCodeB;
                        payment.CurrentAccountId = phantomPayment.CurrentAccountId;
                        payment.BankAgentCode = phantomPayment.BankAgentCode;
                        payment.BankCashierCode = phantomPayment.BankCashierCode;
                        payment.BankCondition = phantomPayment.BankCondition;
                    }

                    payments.Add(payment);
                }

                await _invoiceService.AddAsync(invoice);
                await _paymentService.AddRangeAsync(payments);

                ///////////////////////////////////////////////////

                invoice.SunatStatus = (byte)ConstantHelpers.Efact.DocumentStatus.PENDING_TO_SEND;
                await _invoiceService.Update(invoice);

                return Ok(invoice.Id);
            }
            catch (Exception)
            {
                return BadRequest("Ha ocurrido un error interno.");
            }
        }
        /// <summary>
        /// Retorna la lista de conceptos disponibles en formato para Datatables
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con lista de conceptos</returns>
        [HttpGet("conceptos/get")]
        public async Task<IActionResult> GetAllUserConcepts(string search)
        {
            var userId = GetUserId();

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _conceptService.GetConectpsDatatable(sentParameters, userId, search);

            return Ok(result);
        }
        /// <summary>
        /// Vista del formato PDF con los datos del recibo
        /// </summary>
        /// <param name="id">Id del recibo</param>
        /// <returns>Vista del documento PDF</returns>
        [HttpGet("test/pdf/{id}")]
        public async Task<IActionResult> Pdf(Guid id)
        {
            var user = _userManager.GetUserName(User);

            var datainvoice = await _invoiceService.GetInvoiceList(id);
            var invoice = datainvoice
              .Select(i => new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.InvoiceViewModel
              {
                  User = user,
                  //Number = i.Number,
                  FullName = i.ClientName,
                  Igv = i.IgvAmount,
                  SubTotal = i.Subtotal,
                  TotalAmount = i.TotalAmount,
                  Date = $"{i.Date:dd/MM/yyyy}"
              }).First();

            var datainoviceDetail = await _paymentService.GetInvoiceDetailList(id);
            invoice.Details = datainoviceDetail
             .Select(x => new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.InvoiceDetailViewModel
             {
                 Concept = x.Description,
                 Amount = x.Total
             }).ToList();

            return View(invoice);
        }
        /// <summary>
        /// Método para generar el comprobante de venta en formato PDF
        /// </summary>
        /// <param name="id">Id del recibo</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("recibo/imprimir")]
        public async Task<IActionResult> GeneratePdf(Guid id)
        {
            var user = _userManager.GetUserName(User);
            var userData = await _userManager.GetUserAsync(User);
            var dataInvoice = await _invoiceService.GetInvoiceList(id);
            var invoice = dataInvoice
               .Select(i => new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.InvoiceViewModel
               {
                   User = user,
                   UserFullName = userData.FullName,
                   Number = $"{i.Series} - {i.Number:00000000}",
                   Address = i.ExternalUserId.HasValue ? i.ExternalUser.Address : "",
                   Title = i.DocumentType == ConstantHelpers.Treasury.DocumentType.TICKET ? "RECIBO DE PAGO" : "FACTURA ELECTRÓNICA",
                   FullName = i.ClientName,
                   Igv = i.IgvAmount,
                   SubTotal = i.Subtotal,
                   Ruc = i.ExternalUserId.HasValue ? i.ExternalUser.DocumentNumber : "",
                   TotalAmount = i.TotalAmount,
                   Date = $"{i.Date:dd/MM/yyyy}",
                   AmountAsWords = NumberToText(i.TotalAmount)
               }).First();

            var institutionName = await GetConfigurationValue(ConstantHelpers.Configuration.General.INSTITUTION_NAME);
            var institutionRuc = await GetConfigurationValue(ConstantHelpers.Configuration.General.INSTITUTION_RUC);
            var institutionAddress = await GetConfigurationValue(ConstantHelpers.Configuration.General.INSTITUTION_ADDRESS);

            invoice.InstitutionName = institutionName;
            invoice.InstitutionRuc = institutionRuc;
            invoice.InstitutionAddress = institutionAddress;

            var invoiceDataDetail = await _paymentService.GetInvoiceDetailList(id);
            invoice.Details = invoiceDataDetail
             .Select(x => new ECONOMICMANAGEMENT.ViewModels.TemplateViewModels.InvoiceDetailViewModel
             {
                 Quantity = x.Quantity,
                 Concept = x.Description,
                 UnitaryAmount = Math.Round(x.Total / x.Quantity, 2, MidpointRounding.AwayFromZero),
                 Amount = x.Total,
                 Exonerated = !x.Concept.IsTaxed ? x.SubTotal : 0M,
             }).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Grayscale,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.Number9Envelope,
                Margins = new DinkToPdf.MarginSettings { Top = 0, Bottom = 0, Left = 0, Right = 0 },
                DocumentTitle = $"Recibo Nro {invoice.Number}"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/Ticket.cshtml", invoice);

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
    }
}

