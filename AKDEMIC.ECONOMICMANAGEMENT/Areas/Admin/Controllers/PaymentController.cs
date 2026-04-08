using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.TREASURY_OPERATOR)]
    [Area("Admin")]
    [Route("admin/estado-pagos")]
    public class PaymentController : BaseController
    {
        private readonly IPaymentService _paymentService;
        public PaymentController(
            IPaymentService paymentService,
            IDataTablesService dataTablesService) : base(dataTablesService)
        {
            _paymentService = paymentService;
        }
        /// <summary>
        /// Vista de administrador para ver los pagos pendientes de todos los usuarios
        /// </summary>
        /// <returns>Vista principal de pagos</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de pagos en el sistema filtrados por estado o término
        /// </summary>
        /// <param name="status">Estado del pago</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de pagos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetPayments(byte? status, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _paymentService.GetDatatablePayment(sentParameters, status, false, search);
            return Ok(result);
        }
        /// <summary>
        /// Vista donde se muestran los pagos con conceptos en estado pendiente
        /// </summary>
        /// <returns>Vista de pagos con conceptos pendientes</returns>
        [HttpGet("pendientes")]
        public IActionResult PendingPayments()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de conceptos relacionados a pagos y con estado pendiente
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>objeto con la lista de conceptos</returns>
        //[HttpGet("pendientes/get")]
        //public async Task<IActionResult> GetPendingPayments(string search)
        //{
        //    var sentParameters = _dataTablesService.GetSentParameters();

        //    var result = await _paymentConcetStatusService.GetPendingPaymentConceptDatatable(sentParameters, search);

        //    return Ok(result);
        //}
        /// <summary>
        /// Método para actualizar el estado del concepto relacionado al pago
        /// </summary>
        /// <param name="id">Id del concepto de pago</param>
        /// <returns>Código de estado HTTP</returns>
        //[HttpPost("pendientes/actualizar/{id}")]
        //public async Task<IActionResult> UpdatePayments(Guid id)
        //{
        //    var paymentconcept = await _paymentConcetStatusService.Get(id);
        //    paymentconcept.Status = ConstantHelpers.PAYMENT.CONCEPTSTATUS.APPROVED;

        //    return Ok();
        //}
    }
}
