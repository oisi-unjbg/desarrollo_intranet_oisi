using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.INCOMES + "," + CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("Report")]
    [Route("reportes/deudas")]
    public class DebtController : BaseController
    {
        private readonly IPaymentService _paymentService;

        public DebtController(
            IDataTablesService dataTablesService,
            IPaymentService paymentService
        ) : base(dataTablesService)
        {
            _paymentService = paymentService;
        }
        /// <summary>
        /// Vista del reporte de deudas pagadas parcialmente y pendientes
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Retorna la lista de pagos realizados parcialmente
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con lista de pagos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _paymentService.GetPartialPaymentDatatable(sentParameters, search);

            return Ok(result);
        }
        /// <summary>
        /// Retorna la información del pago y todos los pagos parciales realizados
        /// </summary>
        /// <param name="id">Id de la deuda</param>
        /// <returns></returns>
        [HttpGet("{id}/information/get")]
        public async Task<IActionResult> GetPaymentInfo(Guid id)
        {
            var data = await _paymentService.GetWithIncludes(id);
            if (data == null) return BadRequest("Sucedio un Error");
            var result = new
            {
                description = data.Description,
                totalParent = data.Total,
                childPayment = data.Payments
                        .Select(x => new
                        {
                            date = x.PaymentDate.ToLocalDateFormat(),
                            total = x.Total
                        }).ToList()
            };
            return Ok(result);
        }
    }
}
