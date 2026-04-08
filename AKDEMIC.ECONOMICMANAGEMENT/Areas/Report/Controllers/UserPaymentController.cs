using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY)]
    [Area("Report")]
    [Route("reportes/pagos-usuario")]
    public class UserPaymentController : BaseController
    {
        private readonly IPaymentService _paymentService;
        private readonly IExternalUserService _externalUserService;

        public UserPaymentController(UserManager<ApplicationUser> userManager,
            IPaymentService paymentService,
            IExternalUserService externalUserService) : base(userManager)
        {
            _paymentService = paymentService;
            _externalUserService = externalUserService;
        }

        public IActionResult Index() => View();

        [HttpGet("{code}/valida")]
        public async Task<IActionResult> GetUserInfo(string code, byte type)
        {
            if (type == 2) //usuario externo
            {
                var externalUser = await _externalUserService.GetByDni(code);
                if (externalUser == null) return BadRequest("El usuario externo no existe");

                return Ok(new
                {
                    code = externalUser.DocumentNumber,
                    name = externalUser.FullName,
                    dni = externalUser.DocumentNumber,
                    type = 1
                });
            }

            var user = await _userManager.FindByNameAsync(code);
            if (user == null) return BadRequest("El usuario no existe");

            return Ok(new
            {
                code = user.NormalizedUserName,
                name = user.FullName,
                dni = user.Document,
                type = 1
            });
        }

        [HttpGet("pagos/get")]
        public async Task<IActionResult> GetUserPayments(string code, byte type)
        {
            var payments = new List<Payment>();

            if (type == 2)
            {
                var externalUser = await _externalUserService.GetByDni(code);
                payments = await _paymentService.GetPaymentsByClientId(externalUser.Id, null);
            }
            else
            {
                var user = await _userManager.FindByNameAsync(code);
                payments = await _paymentService.GetPaymentsByUser(user.Id, null, null);
            }


            var result = payments
                .OrderBy(x => x.IssueDate)
                .Select(x => new
                {
                    id = x.Id,
                    type = ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[x.Type],
                    concept = x.IsPartialPayment ? $"{x.Description} - Pago Parcial" : x.Description,
                    total = x.IsPartialPayment ? (x.Total - x.Payments.Sum(y => y.Total) * 1.00M) : x.Total * 1.00M,
                    discount = x.Discount,
                    isPartialPayment = x.IsPartialPayment,
                    issueDate = x.IssueDate.ToLocalDateFormat(),
                    isConcept = ConstantHelpers.PAYMENT.TYPES.CONCEPT == x.Type,
                    paymentDate = x.PaymentDate.HasValue ? x.PaymentDate.ToLocalDateFormat() : "-",
                    term = x.TermId.HasValue ? x.Term.Name : "-",
                    invoice = x.IsBankPayment ? x.OperationCodeB : x.InvoiceId.HasValue ? $"{x.Invoice.Series}-{x.Invoice.Number:00000000}" : "-",
                    x.Status,
                    voucher = x.InvoiceId.HasValue ? x.Invoice.Voucher : "-",
                    voucherDate = x.InvoiceId.HasValue && x.Invoice.VoucherDate.HasValue ? x.Invoice.VoucherDate.ToLocalDateFormat() : "-",
                }).ToList();

            return Ok(result);
        }
    }
}
