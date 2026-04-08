using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
//using AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PaymentViewModel;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PettyCashViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.CASHIER)]
    [Area("Cashier")]
    [Route("caja")]
    public class PettyCashController : BaseController
    {
        private readonly IPettyCashService _pettyCashService;
        private readonly IInvoiceService _invoiceService;
        private readonly IInvoiceDetailsService _invoiceDetailsService;
        private readonly IPaymentService _paymentService;
        private readonly IIncomeService _incomeService;
        private readonly IConceptService _conceptService;
        private readonly IConfigurationService _configurationService;

        public PettyCashController(UserManager<ApplicationUser> userManager,
            IPettyCashService pettyCashService,
            IDataTablesService dataTablesService,
            IInvoiceService invoiceService,
            IInvoiceDetailsService invoiceDetailsService,
            IPaymentService paymentService,
            IIncomeService incomeService,
            IConceptService conceptService,
            IConfigurationService configurationService) : base(userManager, dataTablesService)
        {
            _pettyCashService = pettyCashService;
            _invoiceService = invoiceService;
            _invoiceDetailsService = invoiceDetailsService;
            _paymentService = paymentService;
            _incomeService = incomeService;
            _conceptService = conceptService;
            _configurationService = configurationService;
        }
        /// <summary>
        /// Vista principal de la caja chica del cajero. En caso de no contar con caja apertura será redirigido a la vista de nueva caja chica
        /// </summary>
        /// <returns>Vista inicial</returns>
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();

            var pettyCash = await _pettyCashService.GetUserPettyCashWithSerialNumber(userId);

            if (pettyCash == null) return View("NewPettyCash");

            var canEditTicket = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.EconomicManagement.CAN_EDIT_TICKET));

            var model = new PettyCashViewModel
            {
                Id = pettyCash.Id,
                //SerialNumber = pettyCash.SerialNumber.Number.ToString().PadLeft(3, '0'),
                InitialAmount = pettyCash.InitialAmount,
                Date = pettyCash.InitialDate.ToDefaultTimeZone(),
                Invoices = await _pettyCashService.GetInvoiceCount(pettyCash.Id),
                CanEditTicket = canEditTicket
            };

            return View(model);
        }
        /// <summary>
        /// Método para registrar una nueva caja chica
        /// </summary>
        /// <param name="model">Modelo con datos de la nueva caja chica</param>
        /// <returns>Redirige a la vista inicial</returns>
        [HttpPost("registrar")]
        public async Task<IActionResult> Create(NewPettyCashViewModel model)
        {
            var userId = _userManager.GetUserId(User);
            if (await _pettyCashService.HasPettyCash(userId))
            {
                WarningToastMessage("Existe una caja abierta.", "Caja");
            }
            else
            {
                if (!ModelState.IsValid) return View("NewPettyCash");

                var pettyCashModel = new PettyCash
                {
                    InitialAmount = model.InitialAmount,
                    //SerialNumberId = model.SerialId,
                    UserId = userId,
                    InitialDate = DateTime.UtcNow
                };

                await _pettyCashService.InsertPettyCash(pettyCashModel);
            }

            return RedirectToAction("Index");
        }
        /// <summary>
        /// Retorna la lista de recibos registrados en la caja chica del usuario
        /// </summary>
        /// <returns>Objeto con lista de recibos</returns>
        [HttpGet("recibos/get")]
        public async Task<IActionResult> GetInvoices()
        {
            var userId = _userManager.GetUserId(User);
            var data = await _pettyCashService.GetCurrentPettyCashInvoices(userId);

            var result = data.Select(x => new
            {
                type = x.DocumentType,
                number = x.Number,
                client = x.ClientName,
                amount = x.TotalAmount,
                state = x.Annulled,
                id = x.Id
            }).ToList();

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de deudas relacionadas a la boleta
        /// </summary>
        /// <param name="id">Id de la boleta</param>
        /// <returns>Objeto con lista de deudas</returns>
        [HttpGet("recibos/{id}/get")]
        public async Task<IActionResult> GetInvoices(Guid id, string searchValue = null)
        {
            //var userId = GetUserId();
            //var pettyCash = await _pettyCashService.GetPettyCash(id);
            //if (pettyCash == null || userId != pettyCash.UserId) return BadRequest("Usuario inválido");

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _pettyCashService.GetInvoiceDatatable(sentParameters, id, searchValue);

            return Ok(result);
        }
        /// <summary>
        /// Vista donde se muestra una simulación del cierre de caja con los totales obtenidos
        /// </summary>
        /// <param name="declaredAmount">Monto declarado por el cajero</param>
        /// <returns>Vista del simulador de cierre</returns>
        [HttpGet("simular-cierre/{declaredAmount}")]
        public async Task<IActionResult> Simulator(decimal declaredAmount)
        {
            var userId = GetUserId();

            var pettyCash = await _pettyCashService.GetUserPettyCash(userId);
            if (pettyCash == null) return RedirectToAction("Index");

            var model = new ClosedPettyCashViewModel
            {
                Id = pettyCash.Id,
                InitialAmount = pettyCash.InitialAmount,
                AmountCollected = await _pettyCashService.GetTotalAmount(pettyCash.Id),
                DeclaredAmount = declaredAmount * 1.00M
            };

            return View(model);
        }
        /// <summary>
        /// Método para cerrar la caja chica oficialmente y no se permitirán mas cambios
        /// </summary>
        /// <param name="declaredAmount">Monto declarado</param>
        /// <returns>Redirige a la vista de detalle de la caja</returns>
        [HttpPost("cierre")]
        public async Task<IActionResult> ClosePettyCash(decimal declaredAmount)
        {
            var userId = GetUserId();

            var pettyCash = await _pettyCashService.GetUserPettyCash(userId);
            if (pettyCash == null) return RedirectToAction("Index");

            pettyCash.Closed = true;
            pettyCash.AmountCollected = await _pettyCashService.GetTotalAmount(pettyCash.Id);
            pettyCash.DeclaredAmount = declaredAmount * 1.00M;

            await _pettyCashService.Update(pettyCash);

            return RedirectToAction("Detail", new { id = pettyCash.Id });
        }
        /// <summary>
        /// Vista de detalle de la caja chica
        /// </summary>
        /// <param name="id">Id de la caja chica</param>
        /// <returns>Vista de detalle</returns>
        [HttpGet("detalle/{id}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var userId = GetUserId();
            var pettyCash = await _pettyCashService.GetPettyCash(id);

            if (pettyCash == null || userId != pettyCash.UserId) return RedirectToAction("Index");

            var model = new ClosedPettyCashViewModel
            {
                Id = pettyCash.Id,
                InitialAmount = pettyCash.InitialAmount,
                AmountCollected = pettyCash.AmountCollected,
                DeclaredAmount = pettyCash.DeclaredAmount
            };

            return View(model);
        }
        /// <summary>
        /// Retorna el detalle del recibo seleccionado
        /// </summary>
        /// <param name="id">Id del recibo</param>
        /// <returns>Objeto con la lista de detalles</returns>
        [HttpGet("recibo/{id}/detalle")]
        public async Task<IActionResult> GetInvoiceDetails(Guid id)
        {
            var data = await _invoiceDetailsService.GetByInvoice(id);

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
        /// Método para anular un recibo previamente cancelado
        /// </summary>
        /// <param name="id">Id del recibo</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("recibo/anular")]
        public async Task<IActionResult> CancelInvoice(Guid id, string observation)
        {
            var result = await _invoiceService.AnnulInvoice(id, observation);
            if (!result.Item1) return BadRequest(result.Item2);

            var payments = await _paymentService.GetPaymentListByInvoiceId(id);
            if (payments.Any(x => x.Type == ConstantHelpers.PAYMENT.TYPES.POSTGRADE_DATABASE))
                foreach (var item in payments)
                {
                    var requestContent = new StringContent(string.Empty, Encoding.UTF8, "application/json");

                    using (var httpClient = new HttpClient())
                    {
                        using (var response = await httpClient.PutAsync($"{Helpers.ConstantHelpers.Postgrade.ApiUrl}/api/PaymentApi/anular-pago/{item.EntityId}", requestContent))
                        {
                            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                                return BadRequest("Ocurrió un problema con el servicio");

                            var apiResponse = await response.Content.ReadAsStringAsync();
                            var result2 = JsonConvert.DeserializeObject<ViewModels.PaymentViewModel.ResultModel>(apiResponse);
                            if (!result2.Result) return BadRequest("Ocurrió un problema realizando el pago");
                        }
                    }

                    await _paymentService.Delete(item);

                }

            return Ok();
        }
        /// <summary>
        /// Vista de edición de un recibo
        /// </summary>
        /// <param name="id">Id del recibo</param>
        /// <returns>Vista de edición de recibo</returns>
        [HttpGet("recibo/{id}/editar")]
        public async Task<IActionResult> EditInvoice(Guid id)
        {
            var invoice = await _invoiceService.GetInclude(id);

            var model = new EditInvoiceViewModel
            {
                InvoiceId = invoice.Id,
                Invoice = $"{invoice.Series}-{invoice.Number:00000000}",
                ClientName = invoice.ExternalUserId.HasValue ? invoice.ExternalUser.FullName : !string.IsNullOrEmpty(invoice.UserId) ? invoice.User.FullName : invoice.ClientName,
                Comment = invoice.Comment,
                Date = invoice.Date.ToLocalDateFormat(),
                SaleType = CORE.Helpers.ConstantHelpers.Treasury.DocumentType.NAMES[invoice.DocumentType],
                Subtotal = invoice.Subtotal,
                Igv = invoice.IgvAmount,
                Total = invoice.TotalAmount
            };

            var payments = await _paymentService.GetPaymentListByInvoiceId(id);

            model.Details = payments
                .Select(x => new InvoiceDetailViewModel
                {
                    PaymentId = x.Id,
                    ConceptId = x.ConceptId.HasValue ? x.ConceptId.Value : Guid.Empty,
                    Concept = x.ConceptId.HasValue ? $"{x.Concept.AccountingPlan.Code} - {x.Description}" : x.Description,
                    Amount = x.Total,
                    CurrentAccount = x.CurrentAccount.Name,
                    Quantity = x.Quantity
                }).ToList();

            return View(model);
        }
        /// <summary>
        /// Método para guardar las modificaciones del recibo
        /// </summary>
        /// <param name="id">Id del recibo</param>
        /// <param name="model">Modelo con los datos actualizados</param>
        /// <returns>Id del recibo</returns>
        [HttpPost("recibo/editar")]
        public async Task<IActionResult> EditInvoice(EditInvoiceViewModel model)
        {
            var userId = GetUserId();
            var pettyCash = await _pettyCashService.GetUserPettyCashWithSerialNumber(userId);

            var invoice = await _invoiceService.GetInvoice(model.InvoiceId);
            invoice.Comment = model.Comment;

            var payments = await _paymentService.GetPaymentListByInvoiceId(model.InvoiceId);

            var oldIncomes = await _incomeService.GetByInvoiceId(model.InvoiceId);
            await _incomeService.DeleteRange(oldIncomes);

            var oldDetails = await _invoiceDetailsService.GetByInvoice(model.InvoiceId);
            await _invoiceDetailsService.DeleteRange(oldDetails);

            var incomes = new List<Income>();
            var invoiceDetails = new List<InvoiceDetail>();

            foreach (var item in payments)
            {
                var detailModel = model.Details.FirstOrDefault(x => x.PaymentId == item.Id);
                if (detailModel != null) item.ConceptId = detailModel.ConceptId;

                if (!item.ConceptId.HasValue) continue;

                var concept = await _conceptService.GetWithIncludes(item.ConceptId.Value);
                item.Description = concept.Description;

                invoiceDetails.Add(new InvoiceDetail
                {
                    Code = concept != null ? concept.Code : "",
                    Description = item.Description,
                    InvoiceId = model.InvoiceId,
                    Quantity = item.Quantity,
                    Total = item.Total,
                    SubTotal = item.SubTotal,
                    IgvAmount = item.IgvAmount,
                    ConceptId = item.ConceptId,
                    CurrentAccountId = item.CurrentAccountId
                });

                //validar si es un pago de banco, en ese caso ya tiene income
                if (!string.IsNullOrEmpty(item.OperationCodeB)) continue;

                if (!concept.IsDividedAmount)
                {
                    //Si no se divide entonces el monto es completo 100%
                    incomes.Add(new Income
                    {
                        PaymentId = item.Id,
                        DependencyId = concept.DependencyId,
                        Date = invoice.Date,
                        Amount = item.Total,
                        Invoice = $"{invoice.Series} - {invoice.Number:00000000}",
                        Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                        Description = item.Description,
                        CurrentAccountId = item.CurrentAccountId
                    });

                }
                else
                {
                    //Por cada division de concepto creamos un income
                    foreach (var conceptDistributionDetail in concept.ConceptDistribution.ConceptDistributionDetails)
                    {
                        if (conceptDistributionDetail.IsUnit) continue;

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

            await _incomeService.InsertRange(incomes);
            await _invoiceDetailsService.InsertRange(invoiceDetails);

            return Ok(invoice.Id);
        }
    }
}
