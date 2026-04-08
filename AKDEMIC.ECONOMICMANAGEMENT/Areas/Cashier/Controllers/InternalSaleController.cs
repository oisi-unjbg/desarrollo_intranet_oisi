using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.InternalSaleViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.CASHIER)]
    [Area("Cashier")]
    [Route("venta-interna")]
    public class InternalSaleController : BaseController
    {
        private readonly IPaymentService _paymentService;
        private readonly IPettyCashService _pettyCashService;
        private readonly IInvoiceService _invoiceService;
        private readonly IInvoiceDetailsService _invoiceDetailsService;
        private readonly ISerialNumberService _serialNumberService;
        private readonly IUserService _userService;
        private readonly IConceptService _conceptService;
        private readonly IIncomeService _incomeService;
        private readonly ICurrentAccountService _currentAccountService;
        private readonly IConfigurationService _configurationService;
        private readonly IExternalUserService _externalUserService;
        private readonly ITermService _termService;
        private readonly AkdemicContext _context;

        public InternalSaleController(AkdemicContext context,
            UserManager<ApplicationUser> userManager,
            IPaymentService paymentService,
            IPettyCashService pettyCashService,
            IInvoiceService invoiceService,
            ISerialNumberService serialNumberService,
            IUserService userService,
            IConceptService conceptService,
            IIncomeService incomeService,
            ICurrentAccountService currentAccountService,
            IDataTablesService dataTablesService,
            IConfigurationService configurationService,
            IExternalUserService externalUserService,
            IInvoiceDetailsService invoiceDetailsService,
            ITermService termService) : base(userManager, dataTablesService)
        {
            _paymentService = paymentService;
            _pettyCashService = pettyCashService;
            _invoiceService = invoiceService;
            _userService = userService;
            _serialNumberService = serialNumberService;
            _conceptService = conceptService;
            _incomeService = incomeService;
            _externalUserService = externalUserService;
            _currentAccountService = currentAccountService;
            _invoiceDetailsService = invoiceDetailsService;
            _configurationService = configurationService;
            _context = context;
            _termService = termService;
        }
        /// <summary>
        /// Vista principal para la venta interna. Se verifica que el cajero tenga caja chica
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
            var currentAccounts = await _currentAccountService.GetAll();
            var accounts = currentAccounts
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                }).ToList();

            var documentType = int.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.INTERNAL_SALE_DOCUMENT_TYPE));
            var allowDependencySelection = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.ALLOW_DEPENDENCY_SELECTION_ON_SALE));

            var model = new SaleViewModel
            {
                Accounts = accounts,
                DocumentType = documentType,
                AllowDependencySelection = allowDependencySelection,
            };

            return View(model);
        }
        /// <summary>
        /// Método para registrar la venta interna con los datos brindados por el usuario
        /// </summary>
        /// <param name="model">Modelo con la venta</param>
        /// <returns>Id del comprobante generado</returns>
        [HttpPost("venta")]
        public async Task<IActionResult> Sale(SaleViewModel model)
        {
            var term = await _termService.GetActiveTerm();
            var userId = GetUserId();
            //var pettyCash = await _pettyCashService.GetUserPettyCashWithSerialNumber(userId);
            var pettyCashId = await _context.PettyCash
                .Where(x => x.UserId == userId && !x.Closed)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();
            if (pettyCashId == Guid.Empty) return BadRequest("No cuenta con una caja abierta");

            var documentType = int.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.INTERNAL_SALE_DOCUMENT_TYPE));

            var serialNumber = await _context.SerialNumbers
                .Where(x => x.UserId == userId
                && x.DocumentType == documentType)
                .Select(x => x.Series)
                .FirstOrDefaultAsync();
            if (string.IsNullOrEmpty(serialNumber)) return BadRequest("No posee un nro. de serie relacionado");

            var details = JsonConvert.DeserializeObject<IEnumerable<PaymentViewModel>>(model.Details).ToList();
            if (details.Count == 0) return BadRequest("Debe indicar por lo menos un concepto");

            var invoices = await _invoiceService.GetBySerie(serialNumber);
            var nextNumber = 1;
            if (invoices != null && invoices.Count > 0) nextNumber = invoices.Max(x => x.Number) + 1;

            var date = DateTime.UtcNow;
            if (!string.IsNullOrEmpty(model.Date))
            {
                date = CORE.Helpers.ConvertHelpers.DatepickerToDatetime(model.Date);
                var localTime = DateTime.UtcNow.ToDefaultTimeZone();
                date = date + localTime.TimeOfDay;
                date = date.ToUtcDateTime();
            }

            var invoice = new Invoice
            {
                DocumentType = (byte)documentType,
                Series = serialNumber,
                Number = nextNumber,
                PettyCashId = pettyCashId,
                Date = date,
                PaymentType = model.PaymentType,
                Voucher = model.Voucher,
                Comment = model.Comment,
                Canceled = true,
                PdfTemplate = CORE.Helpers.ConstantHelpers.Treasury.Invoice.PdfTemplate.TICKET
            };

            if (model.UserType == 2)
            {
                var externalUser = await _externalUserService.Get(model.ExternalUserId);

                invoice.ExternalUserId = externalUser.Id;
                invoice.ClientName = externalUser.FullName;
                invoice.Dni = externalUser.DocumentNumber;
            }
            else
            {
                var user = await _userService.Get(model.UserId);

                invoice.UserId = user.Id;
                invoice.ClientName = user.FullName;
                invoice.Dni = !string.IsNullOrEmpty(user.Document) ? user.Document : !string.IsNullOrEmpty(user.Dni) ? user.Dni : "";
                invoice.ExternalUserId = null;
            }

            Payment phantomPayment = null;
            if (model.PaymentType == CORE.Helpers.ConstantHelpers.Treasury.Invoice.PaymentType.VOUCHER)
            {
                if (model.VoucherAmount != invoice.TotalAmount) return BadRequest("El monto del voucher no coincide con el monto a pagar");
                phantomPayment = await _paymentService.GetPhantomPaymentByVoucher(model.Voucher, CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.VoucherDate));

                if (phantomPayment != null)
                {
                    if (phantomPayment.WasBankPaymentUsed) return BadRequest("El nro. de voucher ingresado ya está enlazado a otro pago");
                    if (phantomPayment.Total != model.VoucherAmount) return BadRequest("El monto del voucher ingresado no coincide con el registrado");

                    //await _paymentService.Delete(phantomPayment);
                    _context.Payments.Remove(phantomPayment);
                }
            }

            var incomes = new List<Income>();
            var payments = new List<Payment>();
            var invoiceDetails = new List<InvoiceDetail>();

            var allowDependencySelection = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.EconomicManagement.ALLOW_DEPENDENCY_SELECTION_ON_SALE));

            foreach (var item in details)
            {
                var concept = await _context.Concepts
                    .Where(x => x.Id == item.ProductId)
                    .Select(x => new
                    {
                        x.Id,
                        x.IsTaxed,
                        x.Code,
                        x.Description,
                        x.IsDividedAmount,
                        x.DependencyId,
                        ConceptDistributionName = x.ConceptDistribution.Name,
                        ConceptDistribution = x.ConceptDistribution.ConceptDistributionDetails
                            .Select(y => new
                            {
                                y.IsUnit,
                                y.DependencyId,
                                y.Weight
                            }).ToList()
                    }).FirstOrDefaultAsync();

                var total = item.UnitaryPrice * item.Quantity;
                var sub = total;
                var igvAmount = 0.0M;

                if (concept.IsTaxed)
                {
                    sub = total / (1.00M + CORE.Helpers.ConstantHelpers.Treasury.IGV);
                    igvAmount = total - sub;
                }

                item.Name = concept.Description;

                var payment = new Payment
                {
                    Quantity = Convert.ToDecimal(item.Quantity),
                    Description = item.Name,
                    EntityId = item.ProductId,
                    ConceptId = item.ProductId,
                    Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT,
                    IssueDate = invoice.Date,
                    Status = CORE.Helpers.ConstantHelpers.PAYMENT.STATUS.PAID,
                    OperationType = ConstantHelpers.PAYMENT.OperationType.PETTY_CASH,
                    Invoice = invoice,
                    PaymentDate = invoice.Date,
                    SubTotal = sub,
                    IgvAmount = igvAmount,
                    Discount = 0.00M,
                    Total = total,
                    CurrentAccountId = item.Account,
                    TermId = term != null ? term.Id : (Guid?)null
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

                if (model.UserType == 2) payment.ExternalUserId = invoice.ExternalUserId;
                else payment.UserId = invoice.UserId;

                payments.Add(payment);

                invoiceDetails.Add(new InvoiceDetail
                {
                    Code = concept != null ? concept.Code : "",
                    Description = item.Name,
                    Invoice = invoice,
                    Quantity = item.Quantity,
                    Total = total,
                    SubTotal = sub,
                    IgvAmount = igvAmount,
                    ConceptId = item.ProductId,
                    CurrentAccountId = item.Account
                });

                if (concept == null || phantomPayment != null) continue;

                if (!concept.IsDividedAmount)
                {
                    //Si no se divide entonces el monto es completo 100%
                    incomes.Add(new Income
                    {
                        Payment = payment,
                        DependencyId = allowDependencySelection && model.DependencyId.HasValue && model.DependencyId != Guid.Empty
                        ? model.DependencyId.Value : concept.DependencyId,
                        Date = invoice.Date,
                        Amount = total,
                        Invoice = $"{invoice.Series} - {invoice.Number:00000000}",
                        Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                        Description = item.Name,
                        CurrentAccountId = item.Account
                    });

                }
                else
                {
                    //Por cada division de concepto creamos un income
                    foreach (var conceptDistributionDetail in concept.ConceptDistribution)
                    {
                        if (conceptDistributionDetail.IsUnit) continue;

                        incomes.Add(new Income
                        {
                            Payment = payment,
                            //DependencyId = conceptDistributionDetail.DependencyId.Value,
                            DependencyId = allowDependencySelection && model.DependencyId.HasValue && model.DependencyId != Guid.Empty
                        ? model.DependencyId.Value : conceptDistributionDetail.DependencyId.Value,
                            Date = invoice.Date,
                            Amount = total * conceptDistributionDetail.Weight / 100.0M,
                            Invoice = $"{invoice.Series} - {invoice.Number:00000000}",
                            Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                            Description = $"{item.Name} ( {concept.ConceptDistributionName} )",
                            CurrentAccountId = item.Account
                        });
                    }
                }
            }

            invoice.TotalAmount = payments.Sum(up => up.Total);
            invoice.Subtotal = payments.Sum(up => up.SubTotal);
            invoice.IgvAmount = payments.Sum(up => up.IgvAmount);

            await _context.Invoices.AddAsync(invoice);
            await _context.Payments.AddRangeAsync(payments);
            await _context.Incomes.AddRangeAsync(incomes);
            await _context.InvoiceDetails.AddRangeAsync(invoiceDetails);

            await _context.SaveChangesAsync();

            return Ok(invoice.Id);
        }
        /// <summary>
        /// Retorna la lista de conceptos activos en el sistema y disponibles para el cajero según sus centros de costo
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de conceptos</returns>
        [HttpGet("conceptos/get")]
        public async Task<IActionResult> GetConcepts(string search)
        {
            var userId = GetUserId();

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _conceptService.GetConectpsDatatable(sentParameters, userId, search);

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de clientes registrados en el sistema
        /// </summary>
        /// <param name="term">Término a filtrar</param>
        /// <returns>Objeto con la lista de clientes</returns>
        [HttpGet("clientes/get")]
        public async Task<IActionResult> GetClients(string term)
        {
            var clients = await _externalUserService.GetExternalUsersByTermSelect2(term);

            var result = new
            {
                items = clients
            };

            return Ok(result);
        }
        /// <summary>
        /// Método para registrar un nuevo cliente
        /// </summary>
        /// <param name="model">Modelo con la información del cliente</param>
        /// <returns>Objeto con los datos del cliente registrado</returns>
        [HttpPost("clientes/registrar")]
        public async Task<IActionResult> CreateClient(ClientViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Debe completar los campos requeridos");

            if (model.DocumentType == ConstantHelpers.DOCUMENT_TYPES.DNI && model.DocumentNumber.Length != 8)
                return BadRequest("El DNI debe contener 8 caracteres");

            if (model.DocumentType == ConstantHelpers.DOCUMENT_TYPES.RUC && model.DocumentNumber.Length != 11)
                return BadRequest("El RUC debe contener 11 caracteres");

            if (await _externalUserService.AnyExternalUserByDni(model.DocumentNumber))
                return BadRequest($"El documento {model.DocumentNumber} ya se encuentra registrado.");

            var externalUser = new ExternalUser
            {
                DocumentType = model.DocumentType,
                DocumentNumber = model.DocumentNumber,
                Name = model.Name.ToUpper(),
                //PaternalSurname = string.IsNullOrEmpty(model.PaternalSurname) ? null : model.PaternalSurname.ToUpper(),
                //MaternalSurname = string.IsNullOrEmpty(model.MaternalSurname) ? null : model.MaternalSurname.ToUpper(),
                Email = model.Email,
                PhoneNumber = model.Phonenumber,
                Address = model.Address
            };

            if (model.DocumentType == ConstantHelpers.DOCUMENT_TYPES.RUC)
            {
                externalUser.BusinessName = model.Name.ToUpper();
                externalUser.FullName = model.Name.ToUpper();
                externalUser.IsPublicSector = model.IsPublicSector;
            }
            else
            {
                externalUser.PaternalSurname = string.IsNullOrEmpty(model.PaternalSurname) ? null : model.PaternalSurname.ToUpper();
                externalUser.MaternalSurname = string.IsNullOrEmpty(model.MaternalSurname) ? null : model.MaternalSurname.ToUpper();
                externalUser.FullName = $"{(string.IsNullOrEmpty(model.PaternalSurname) ? "" : $"{model.PaternalSurname} ")}{(string.IsNullOrEmpty(model.MaternalSurname) ? "" : $"{model.MaternalSurname}")} {(string.IsNullOrEmpty(model.Name) ? "" : $"{model.Name}")}";
                externalUser.IsPublicSector = false;
            }

            await _externalUserService.Insert(externalUser);

            var data = new
            {
                id = externalUser.Id,
                name = $"{externalUser.DocumentNumber} - {(!string.IsNullOrEmpty(externalUser.BusinessName) ? externalUser.BusinessName : externalUser.FullName)}"
            };

            return Ok(data);
        }

        [HttpGet("clientes/get-cliente")]
        public async Task<IActionResult> GetClient(Guid id)
        {
            var client = await _externalUserService.Get(id);
            if (client == null)
                return BadRequest("Usuario externo no existe");

            var result = new
            {
                id = client.Id,
                documentType = client.DocumentType,
                document = client.DocumentNumber,
                name = client.Name,
                paternalSurname = client.PaternalSurname,
                maternalSurname = client.MaternalSurname,
                email = client.Email,
                phoneNumber = client.PhoneNumber,
                address = client.Address,
                isPublicSector = client.IsPublicSector
            };

            return Ok(result);
        }

        [HttpPost("clientes/actualizar")]
        public async Task<IActionResult> EditClient(ClientViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Debe completar los campos requeridos");

            if (model.DocumentType == ConstantHelpers.DOCUMENT_TYPES.DNI && model.DocumentNumber.Length != 8)
                return BadRequest("El DNI debe contener 8 caracteres");

            if (model.DocumentType == ConstantHelpers.DOCUMENT_TYPES.RUC && model.DocumentNumber.Length != 11)
                return BadRequest("El RUC debe contener 11 caracteres");

            if (await _externalUserService.IsDniDuplicated(model.DocumentNumber, model.Id))
                return BadRequest($"El documento {model.DocumentNumber} ya se encuentra registrado.");

            var externalUser = await _externalUserService.Get(model.Id);

            externalUser.DocumentType = model.DocumentType;
            externalUser.DocumentNumber = model.DocumentNumber;
            externalUser.Name = model.Name.ToUpper();
            externalUser.Email = model.Email;
            externalUser.PhoneNumber = model.Phonenumber;
            externalUser.Address = model.Address;

            if (model.DocumentType == ConstantHelpers.DOCUMENT_TYPES.RUC)
            {
                externalUser.PaternalSurname = string.Empty;
                externalUser.MaternalSurname = string.Empty;
                externalUser.BusinessName = model.Name.ToUpper();
                externalUser.FullName = model.Name.ToUpper();
                externalUser.IsPublicSector = model.IsPublicSector;
            }
            else
            {
                externalUser.PaternalSurname = string.IsNullOrEmpty(model.PaternalSurname) ? null : model.PaternalSurname.ToUpper();
                externalUser.MaternalSurname = string.IsNullOrEmpty(model.MaternalSurname) ? null : model.MaternalSurname.ToUpper();
                externalUser.BusinessName = null;
                externalUser.FullName = $"{(string.IsNullOrEmpty(model.PaternalSurname) ? "" : $"{model.PaternalSurname} ")}{(string.IsNullOrEmpty(model.MaternalSurname) ? "" : $"{model.MaternalSurname}")} {(string.IsNullOrEmpty(model.Name) ? "" : $"{model.Name}")}";
                externalUser.IsPublicSector = false;
            }

            await _externalUserService.Update(externalUser);

            var data = new
            {
                id = externalUser.Id,
                name = $"{externalUser.DocumentNumber} - {(!string.IsNullOrEmpty(externalUser.BusinessName) ? externalUser.BusinessName : externalUser.FullName)}"
            };

            return Ok(data);
        }
    }
}
