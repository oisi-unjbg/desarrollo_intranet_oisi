using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PostulantPaymentViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using System.Collections.Generic;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.CASHIER)]
    [Area("Cashier")]
    [Route("pago-postulante")]
    public class PostulantPaymentController : BaseController
    {
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private readonly AkdemicContext _context;
        private readonly IPettyCashService _pettyCashService;
        private readonly IInvoiceService _invoiceService;
        private readonly IAdmissionTypeService _admissionTypeService;
        private readonly IApplicationTermService _applicationTermService;
        private readonly IPostulantService _postulantService;
        private readonly ISerialNumberService _serialNumberService;
        private readonly ITermService _termService;
        private readonly IAdmissionTypeDescountService _admissionTypeDescountService;
        private readonly IPaymentService _paymentService;
        private readonly IUserProcedureService _userProcedureService;
        private readonly ICurrentAccountService _currentAccountService;
        private readonly IConfigurationService _configurationService;
        private readonly IAccountingPlanService _accountingPlanService;
        private readonly IConceptService _conceptService;
        private readonly IIncomeService _incomeService;
        private readonly IInvoiceDetailsService _invoiceDetailsService;

        private readonly ISelect2Service _select2Service;

        public PostulantPaymentController(
            UserManager<ApplicationUser> userManager, IConverter dinkConverter,
            IViewRenderService viewRenderService,
            AkdemicContext context,
            IPettyCashService pettyCashService,
            IInvoiceService invoiceService,
            IAdmissionTypeService admissionTypeService,
            IApplicationTermService applicationTermService,
            IPostulantService postulantService,
            ISerialNumberService serialNumberService,
            ITermService termService,
            IAdmissionTypeDescountService admissionTypeDescountService,
            IPaymentService paymentService,
            IUserProcedureService userProcedureService,
            ISelect2Service select2Service,
            ICurrentAccountService currentAccountService,
            IConfigurationService configurationService,
            IAccountingPlanService accountingPlanService,
            IConceptService conceptService,
            IIncomeService incomeService,
            IInvoiceDetailsService invoiceDetailsService) : base(userManager)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _context = context;
            _pettyCashService = pettyCashService;
            _invoiceService = invoiceService;
            _admissionTypeService = admissionTypeService;
            _applicationTermService = applicationTermService;
            _postulantService = postulantService;
            _serialNumberService = serialNumberService;
            _termService = termService;
            _admissionTypeDescountService = admissionTypeDescountService;
            _paymentService = paymentService;
            _userProcedureService = userProcedureService;
            _select2Service = select2Service;
            _currentAccountService = currentAccountService;
            _configurationService = configurationService;
            _accountingPlanService = accountingPlanService;
            _conceptService = conceptService;
            _incomeService = incomeService;
            _invoiceDetailsService = invoiceDetailsService;
        }
        /// <summary>
        /// Vista principal de la gestión de pagos de admisión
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

            var prePayment = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.AdmissionManagement.PAYMENT_BANK));

            var data = await _applicationTermService.GetActiveTerm();
            if (data == null) return View((object)"");

            var applicationTerm = data.Name;

            if (prePayment)
            {
                var currentAccounts = await _currentAccountService.GetAll();
                var accounts = currentAccounts
                    .Select(x => new SelectListItem
                    {
                        Value = x.Id.ToString(),
                        Text = x.Name
                    }).ToList();

                var model = new PrePaymentViewModel
                {
                    Accounts = accounts
                };

                return View("IndexPrePayment", model);
            }
            else
            {
                return View((object)applicationTerm);
            }
        }

        /// <summary>
        /// Obtiene los periodos de aplicación activo
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("periodos-admision/get")]
        public async Task<IActionResult> GetActiveAdmissionTerms()
        {
            var applicationTerms = await _applicationTermService.GetAllApplicationTermsWithData();

            var result = applicationTerms
                .Where(x => x.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE)
                .Select(x => new
                {
                    id = x.Id,
                    text = $"{x.Term.Name} - {x.Name}"
                })
                .ToList();

            var active = applicationTerms.FirstOrDefault(x => x.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE);

            return Ok(new { items = result, selected = (active?.Id.ToString()) });
        }

        /// <summary>
        /// Método para validar la existencia del postulante por su código de inscripción
        /// </summary>
        /// <param name="code">Código de postulante</param>
        /// <returns>Objeto con datos del postulante</returns>
        [HttpGet("postulante/{code}/valida")]
        public async Task<IActionResult> GetUserInfo(string code, Guid? applicationTerm = null)
        {
            //var applicationTerm = await _applicationTermService.GetActiveTerm();
            //var postulant = await _postulantService.GetPostulantByCode(code);
            var postulant = await _postulantService.GetPostulantByDocument(code, applicationTerm);

            if (postulant == null) return BadRequest($"No se encontró al postulante con documento {code}.");

            return Ok(new
            {
                id = postulant.Id,
                code = postulant.Code,
                name = postulant.FullName,
                dni = postulant.Document,
                type = postulant.DocumentType
            });
        }
        /// <summary>
        /// Retorna la lista de deudas que posee el postulante para su postulación
        /// </summary>
        /// <param name="postulantId">Id del postulante</param>
        /// <returns>Objeto con la lista de deudas</returns>
        [HttpGet("postulante/{postulantId}/pagos/get")]
        public async Task<IActionResult> GetPendingPayments(Guid postulantId)
        {
            var data = await _paymentService.GetPostulantPayments(postulantId);

            var result = data.Select(x => new
            {
                id = x.Id,
                type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[x.Type],
                concept = x.IsPartialPayment ? $"{x.Description} - Pago Parcial" : x.Description,
                totalamount = x.IsPartialPayment ? (x.Total - x.Payments.Sum(y => y.Total) * 1.00M) : x.Total * 1.00M,
                discount = x.Discount,
                isPartialPayment = x.IsPartialPayment,
                issueDate = x.IssueDate.ToShortDateString(),
                isConcept = ConstantHelpers.PAYMENT.TYPES.CONCEPT == x.Type,
                wasPaid = x.Status == CORE.Helpers.ConstantHelpers.PAYMENT.STATUS.PAID
            }).ToList();

            return Ok(result);
        }
        /// <summary>
        /// Vista previa del comprobante a ser generado con los montos totales a pagar
        /// </summary>
        /// <param name="model">Modelo con deudas a pagar</param>
        /// <returns>Vista de pago previo</returns>
        [HttpPost("crear/recibo")]
        public async Task<IActionResult> Create(PostulantInvoiceViewModel model)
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

            var postulant = await _postulantService.GetPostulantById(model.PostulantId);
            var payments = await _paymentService.GetPaymentByListPaymentGuid(model.Payments);

            var invoices = await _invoiceService.GetBySerie(serialNumber.Series);
            var nextNumber = 1;
            if (invoices != null && invoices.Count > 0) nextNumber = invoices.Max(x => x.Number) + 1;

            var details = payments
               .Select(i => new InvoiceDetailViewModel
               {
                   Id = i.Id,
                   Description = i.Description,
                   UnitPrice = i.IsPartialPayment ? Math.Round((i.Total - i.Payments.Sum(p => p.Total)) / i.Quantity, 2, MidpointRounding.AwayFromZero) : Math.Round(i.Total / i.Quantity, 2, MidpointRounding.AwayFromZero),
                   Quantity = i.Quantity,
                   AccountingPlan = i.ConceptId != null ? $"{i.Concept.AccountingPlan.Code} - {i.Concept.AccountingPlan.Name}" : "---",
                   Classifier = i.ConceptId != null ? i.Concept.Code : "---",
                   CurrentAccount = i.ConceptId != null ? i.Concept.CurrentAccount.Name : "---",
                   CurrentAccountId = i.ConceptId != null ? i.Concept.CurrentAccountId : Guid.Empty,
                   IsTaxed = i.ConceptId != null ? i.Concept.IsTaxed : true,
                   IsFixedAmount = i.ConceptId != null ? i.Concept.IsFixedAmount : true,
               }).ToList();

            var totalAmount = details.Sum(up => up.UnitPrice * up.Quantity);
            var totalTaxedAmount = details.Where(x => x.IsTaxed).Sum(up => up.UnitPrice * up.Quantity);
            var subtotal = (totalTaxedAmount / (1.00M + ConstantHelpers.Treasury.IGV)) + details.Where(x => !x.IsTaxed).Sum(up => up.UnitPrice * up.Quantity);
            var igv = totalAmount - subtotal;

            var discount = payments.Sum(up => up.Discount);

            var invoice = new Invoice
            {
                PettyCashId = pettyCash.Id,
                ClientName = postulant.FullName,
                Dni = postulant.Document,
                Series = serialNumber.Series,
                Date = DateTime.UtcNow,
                Number = nextNumber,
                Subtotal = subtotal,
                IgvAmount = igv,
                Descount = discount,
                TotalAmount = totalAmount,
                PdfTemplate = ConstantHelpers.Treasury.Invoice.PdfTemplate.TICKET
            };

            //if (!payments.Any(x => x.Type == ConstantHelpers.PAYMENT.TYPES.ENROLLMENT || x.Type == ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT || x.Type == ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT_PROCESSED)
            //    && payments.Count == 1) 
            //    invoice.PdfTemplate = ConstantHelpers.Treasury.Invoice.PdfTemplate.UNIQUE_CONCEPT;

            var previewModel = new InvoiceViewModel
            {
                Number = $"{invoice.Series} - {invoice.Number:00000000}",
                FullName = invoice.ClientName,
                Subtotal = invoice.Subtotal,
                IgvAmount = invoice.IgvAmount,
                Total = invoice.TotalAmount,
                Date = $"{invoice.Date:dd/MM/yyyy}",
                Dni = invoice.Dni,
                PaymentType = invoice.PaymentType,
                Canceled = invoice.Canceled,
                Voucher = invoice.Voucher,
                Comment = invoice.Comment,
                PostulantId = postulant.Id,
            };

            previewModel.InvoiceDetails = details;

            if (payments.Count == 1)
            {
                var partialPaymentconfiguration = await _configurationService.GetByKey(ConstantHelpers.Configuration.EconomicManagement.PARTIAL_PAYMENT);
                if (partialPaymentconfiguration == null)
                    previewModel.HasPartialPayment = false;
                else
                    previewModel.HasPartialPayment = bool.Parse(partialPaymentconfiguration.Value);
            }
            else
            {
                previewModel.HasPartialPayment = false;
            }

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
        /// Retorna la vista de detalle del recibo previamente generado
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
                Total = invoice.TotalAmount,
                Date = $"{invoice.Date:dd/MM/yyyy}",
                Dni = invoice.Dni,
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
                   UnitPrice = Math.Round(i.Total / i.Quantity, 2, MidpointRounding.AwayFromZero),
                   Quantity = i.Quantity,
                   AccountingPlan = i.ConceptId != null ? $"{i.Concept.AccountingPlan.Code} - {i.Concept.AccountingPlan.Name}" : "---",
                   Classifier = i.ConceptId != null ? i.Concept.Code : "---",
                   CurrentAccount = i.CurrentAccountId.HasValue ? i.CurrentAccount.Name : i.ConceptId != null ? i.Concept.CurrentAccount.Name : "---",
               }).ToList();

            var isEnrollment = data.Any(x => x.Type == ConstantHelpers.PAYMENT.TYPES.ENROLLMENT || x.Type == ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT || x.Type == ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT_PROCESSED);
            ViewData["IsEnrollment"] = isEnrollment;

            model.InvoiceDetails = details;
            return View(model);
        }
        /// <summary>
        /// Genera el comprobante de pago en formato PDF
        /// </summary>
        /// <param name="id">Id del recibo</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("recibo/imprimir")]
        public async Task<IActionResult> GeneratePdf(Guid id)
        {
            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A5,
                Margins = new DinkToPdf.MarginSettings { Top = 0, Bottom = 0, Left = 0, Right = 0 },
                DocumentTitle = $"Recibo Nro a"
            };


            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/Invoice.cshtml", null);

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
        /// Método para cancelar el recibo con las deudas indicadas. Se registran los ingresos y se redirige a la vista de detalle del recibo
        /// </summary>
        /// <param name="model">Modelo del recibo a generar</param>
        /// <returns>Redirecciona a la vista del detalle</returns>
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
                Comment = model.Comment,
                PdfTemplate = CORE.Helpers.ConstantHelpers.Treasury.Invoice.PdfTemplate.TICKET
            };
            await _invoiceService.AddAsync(invoice);

            var phantomPayment = (Payment)null;
            if (model.PaymentType == ConstantHelpers.Treasury.Invoice.PaymentType.VOUCHER)
            {
                if ((model.IsPartialPayment && model.VoucherAmount != model.TotalAmount)
                    || model.VoucherAmount != model.PaymentDetails.Sum(x => x.UnitPrice))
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

            var totalAmount = 0.0M;
            var subtotal = 0.0M;
            var igvAmount = 0.0M;
            var discount = 0.0M;

            var invoiceDetails = new List<InvoiceDetail>();
            var incomes = new List<Income>();

            var payments = await _paymentService.GetPaymentByListPaymentGuid(model.Payments);

            if (payments.Any(x => x.InvoiceId.HasValue))
            {
                ErrorToastMessage("No se puede realizar el pago de una deuda ya pagada");
                return BadRequest(new
                {
                    isLink = true,
                    url = "/pago-postulante"
                });
            }

            if (payments.Count != 1 && model.IsPartialPayment)
            {
                ErrorToastMessage("Los pagos parciales están disponibles solo para un solo pago");
                return BadRequest(new
                {
                    isLink = true,
                    url = "/pago-postulante"
                });
            }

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

                        //Registro del Pago Hijo
                        var childPayment = new Payment
                        {
                            InvoiceId = invoice.Id,
                            PaymentDate = invoice.Date,

                            ConceptId = payment.ConceptId,
                            Description = $"{payment.Description} - Pago Parcial",
                            Discount = 0.00M,
                            EntityId = payment.EntityId,
                            UserId = payment.UserId,
                            ExternalUserId = payment.ExternalUserId,
                            ParentPaymentId = payment.Id,
                            Quantity = payment.Quantity,
                            Type = payment.Type,
                            IsPartialPayment = true,
                            Status = ConstantHelpers.PAYMENT.STATUS.PAID,
                            OperationType = ConstantHelpers.PAYMENT.OperationType.PETTY_CASH,
                            CurrentAccountId = payment.CurrentAccountId
                            //SubTotal = subtotalAmountPartial,
                            //Total = totalAmountPartial,
                        };

                        var detail = model.PaymentDetails.FirstOrDefault(x => x.Id == payment.Id);
                        if (detail != null)
                        {
                            childPayment.CurrentAccountId = detail.CurrentAccountId;
                            childPayment.Total = detail.UnitPrice;

                            if (!payment.ConceptId.HasValue || payment.Concept.IsTaxed)
                            {
                                childPayment.SubTotal = Math.Round(detail.UnitPrice / (1.00M + ConstantHelpers.PAYMENT.IGV), 2, MidpointRounding.AwayFromZero);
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
                        payment.Status = CORE.Helpers.ConstantHelpers.PAYMENT.STATUS.PAID;
                        payment.OperationType = ConstantHelpers.PAYMENT.OperationType.PETTY_CASH;

                        var detail = model.PaymentDetails.FirstOrDefault(x => x.Id == payment.Id);
                        if (detail != null)
                        {
                            payment.CurrentAccountId = detail.CurrentAccountId;
                            payment.Total = detail.UnitPrice;

                            if (!payment.ConceptId.HasValue || payment.Concept.IsTaxed)
                            {
                                payment.SubTotal = payment.Discount + Math.Round(detail.UnitPrice / (1.00M + ConstantHelpers.PAYMENT.IGV), 2, MidpointRounding.AwayFromZero);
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

            invoice.TotalAmount = totalAmount;
            invoice.Subtotal = subtotal;
            invoice.Descount = discount;
            invoice.IgvAmount = igvAmount;
            invoice.ExternalUserId = payments.First().ExternalUserId;

            var postulant = await _postulantService.GetPostulantById(model.PostulantId);
            invoice.ClientName = postulant.FullName;
            invoice.Dni = postulant.Document;

            await _incomeService.InsertRange(incomes);
            await _invoiceDetailsService.InsertRange(invoiceDetails);

            var postulantPayments = await _paymentService.GetPostulantPayments(model.PostulantId);
            if (postulantPayments.All(x => x.Status == CORE.Helpers.ConstantHelpers.PAYMENT.STATUS.PAID))
            {
                postulant.PaidAdmission = true;
                await _postulantService.UpdatePostulant(postulant);
            }

            //return RedirectToAction("Invoice", new { id = invoice.Id });
            return Ok(invoice.Id);
        }
        /// <summary>
        /// Retorna la lista de conceptos relacionados a la inscripción de un postulante según su modalidad de admisión y su tipo de escuela secundaria
        /// </summary>
        /// <param name="applicationTermId">Id del proceso de admisión</param>
        /// <param name="admissionTypeId">Id de la modalidad de admisión</param>
        /// <param name="schoolType">Tipo de escuela</param>
        /// <returns>Objeto con lista de conceptos</returns>
        [HttpGet("get-concepto-pago-previo-postulante/{applicationTermId}/{admissionTypeId}/{schoolType}")]
        public async Task<IActionResult> GetConceptToPostulantPayment(Guid applicationTermId, Guid admissionTypeId, byte schoolType)
        {
            var admissionType = await _admissionTypeService.GetAdmissionTypeById(admissionTypeId);

            if (schoolType == 1)
            {
                if (!admissionType.PublicSchoolConceptId.HasValue)
                    return BadRequest("La modalidad no tiene un concepto relacionado para Colegio Público.");
            }
            else if (schoolType == 2)
            {
                if (!admissionType.PrivateSchoolConceptId.HasValue)
                    return BadRequest("La modalidad no tiene un concepto relacionado para Colegio Público.");
            }
            else
            {
                return BadRequest("No se encontró el tipo de escuela seleccionado.");
            }

            var concept = schoolType == 1 ? await _conceptService.GetConcept(admissionType.PublicSchoolConceptId.Value) : await _conceptService.GetConcept(admissionType.PrivateSchoolConceptId.Value);

            if (concept is null)
                return BadRequest("No se encontró el concepto.");

            var accountingPlan = await _accountingPlanService.Get(concept.AccountingPlanId);

            var result = new
            {
                concept.Id,
                text = accountingPlan is null ? $"{concept.Description}" : $"{accountingPlan.Code} - {concept.Description}",
                price = concept.Amount,
                concept.IsTaxed,
                accountingPlan = accountingPlan.Code,
                concept.IsFixedAmount,
                accountId = concept.CurrentAccountId,
                concept.CurrentAccountId
            };

            return Ok(result);
        }
        /// <summary>
        /// Método para procesar el pago de conceptos relacionados a la postulación
        /// </summary>
        /// <param name="model">Modelo con datos del postulante y conceptos</param>
        /// <returns>Id del recibo generado</returns>
        [HttpPost("pago-previo-procesar")]
        public async Task<IActionResult> ProcessPrePayment(PrePaymentViewModel model)
        {
            var userId = GetUserId();
            //var pettyCash = await _pettyCashService.GetUserPettyCashWithSerialNumber(userId);
            var pettyCashId = await _context.PettyCash
                .Where(x => x.UserId == userId && !x.Closed)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();

            if (pettyCashId == Guid.Empty) return BadRequest("No cuenta con una caja abierta");

            //var serialNumber = await _serialNumberService.GetUserSerialNumbersByUserIdAndDocumentType(userId, CORE.Helpers.ConstantHelpers.Treasury.DocumentType.INTERNAL_TICKET);
            var serialNumber = await _context.SerialNumbers
                .Where(x => x.UserId == userId
                && x.DocumentType == CORE.Helpers.ConstantHelpers.Treasury.DocumentType.INTERNAL_TICKET)
                .Select(x => x.Series)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(serialNumber)) return BadRequest("No posee un nro. de serie relacionado");

            var details = JsonConvert.DeserializeObject<IEnumerable<PrePaymentItemViewModel>>(model.Details).ToList();
            if (details.Count == 0) return BadRequest("Debe indicar por lo menos un concepto");

            var invoices = await _invoiceService.GetBySerie(serialNumber);
            var nextNumber = 1;
            if (invoices != null && invoices.Count > 0) nextNumber = invoices.Max(x => x.Number) + 1;

            var date = DateTime.UtcNow;
            if (!string.IsNullOrEmpty(model.Date))
                date = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.Date).AddTicks(DateTime.UtcNow.ToDefaultTimeZone().TimeOfDay.Ticks);

            var invoice = new Invoice
            {
                DocumentType = CORE.Helpers.ConstantHelpers.Treasury.DocumentType.INTERNAL_TICKET,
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

            //if (details.Count == 1) invoice.PdfTemplate = CORE.Helpers.ConstantHelpers.Treasury.Invoice.PdfTemplate.UNIQUE_CONCEPT;

            //Client

            var externalUser = await _context.ExternalUsers.Where(x => x.DocumentNumber == model.Client.Document).FirstOrDefaultAsync();

            if (externalUser == null)
            {
                if (model.Client.DocumentType == ConstantHelpers.DOCUMENT_TYPES.DNI && model.Client.Document.Length != 8)
                    return BadRequest("El DNI debe contener 8 caracteres");

                if (model.Client.DocumentType == ConstantHelpers.DOCUMENT_TYPES.RUC && model.Client.Document.Length != 11)
                    return BadRequest("El RUC debe contener 11 caracteres");

                externalUser = new ExternalUser
                {
                    DocumentType = model.Client.DocumentType,
                    DocumentNumber = model.Client.Document,
                    Name = model.Client.Name,
                    PaternalSurname = model.Client.PaternalSurname,
                    MaternalSurname = model.Client.MaternalSurname,
                    BusinessName = model.Client.DocumentType == ConstantHelpers.DOCUMENT_TYPES.RUC
                        ? $"{model.Client.Name} {model.Client.PaternalSurname} {model.Client.MaternalSurname}" : null,
                    Address = model.Address,
                };
                externalUser.FullName = externalUser.PaternalSurname == null && externalUser.MaternalSurname == null ? $"{externalUser.Name}" : externalUser.MaternalSurname == null ? $"{externalUser.PaternalSurname}, {externalUser.Name}" : externalUser.PaternalSurname == null ? $"{externalUser.MaternalSurname}, {externalUser.Name}" : $"{externalUser.PaternalSurname} {externalUser.MaternalSurname}, {externalUser.Name}";
                await _context.ExternalUsers.AddAsync(externalUser);
            }
            else
            {
                externalUser.Address = model.Address;
                externalUser.Name = model.Client.Name;
                externalUser.PaternalSurname = model.Client.PaternalSurname;
                externalUser.MaternalSurname = model.Client.MaternalSurname;
                externalUser.FullName = externalUser.PaternalSurname == null && externalUser.MaternalSurname == null ? $"{externalUser.Name}" : externalUser.MaternalSurname == null ? $"{externalUser.PaternalSurname}, {externalUser.Name}" : externalUser.PaternalSurname == null ? $"{externalUser.MaternalSurname}, {externalUser.Name}" : $"{externalUser.PaternalSurname} {externalUser.MaternalSurname}, {externalUser.Name}";
                externalUser.BusinessName = model.Client.DocumentType == ConstantHelpers.DOCUMENT_TYPES.RUC ? model.Client.Name : null;
            }

            invoice.ExternalUserId = externalUser.Id;
            invoice.ClientName = externalUser.FullName;
            invoice.Dni = model.Client.Document;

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

                payment.ExternalUserId = invoice.ExternalUserId;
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
                        DependencyId = concept.DependencyId,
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
                            DependencyId = conceptDistributionDetail.DependencyId.Value,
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
    }
}
