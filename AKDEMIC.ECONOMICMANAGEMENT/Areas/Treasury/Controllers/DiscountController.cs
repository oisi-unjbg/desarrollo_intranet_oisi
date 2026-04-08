using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.DiscountViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.TREASURY + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.EXONERATE_PAYMENT)]
    [Area("Treasury")]
    [Route("tesoreria/descuento-pagos")]
    public class DiscountController : BaseController
    {
        private readonly IPaymentService _paymentService;

        public DiscountController(UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IPaymentService paymentService) : base(userManager, dataTablesService)
        {
            _paymentService = paymentService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("deudas/get")]
        public async Task<IActionResult> GetPendingPayments(string code)
        {
            var data = await _paymentService.GetPendingPayments(code);

            data = data.Where(x => !x.IsPartialPayment).ToList();

            var result = data.Select(x => new
            {
                id = x.Id,
                type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[x.Type],
                concept = x.IsPartialPayment ? $"{x.Description} - Pago Parcial" : x.Description,
                totalamount = x.IsPartialPayment ? (x.Total - x.Payments.Sum(y => y.Total) * 1.00M) : x.Total * 1.00M,
                discount = x.Discount,
                isPartialPayment = x.IsPartialPayment,
                issueDate = x.IssueDate.ToDefaultTimeZone().ToShortDateString(),
                isConcept = x.ConceptId.HasValue
            }).ToList();

            return Ok(result);
        }

        [HttpPost("aplicar-descuento")]
        public async Task<IActionResult> ApplyDiscount(DiscountViewModel model)
        {
            var payment = await _paymentService.Get(model.PaymentId);

            if (payment == null)
                return BadRequest("Deuda no encontrada");

            if (payment.Discount != 0)
                return BadRequest("Ya se aplicó un descuento al pago");

            if (payment.IsPartialPayment)
                return BadRequest("No se puede aplicar descuento a un pago parcial");

            var discount = 0.0M;
            if (model.DiscountType == 1)
                discount = model.Discount;
            else if (model.DiscountType == 2)
                discount = payment.Total * model.Discount / 100.0M;

            var total = payment.Total;
            var subtotal = payment.Total;
            var igv = 0.0M;

            total -= discount;

            if (payment.IgvAmount != 0) //aplica impuesto
            {
                subtotal = discount + total / (1.00M + ConstantHelpers.Treasury.IGV);
                igv = total + discount - subtotal;
            }

            payment.Total = total;
            payment.SubTotal = subtotal;
            payment.IgvAmount = igv;
            payment.Discount = discount;

            await _paymentService.Update(payment);
            return Ok();
        }
    }
}
