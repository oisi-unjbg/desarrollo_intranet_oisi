using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/gestor-de-deudas")]
    public class DebtManagementController : BaseController
    {
        private readonly IConceptService _conceptService;
        private readonly IPaymentService _paymentService;
        private readonly ISelect2Service _select2Service;

        public DebtManagementController(
            IUserService userService,
            IConceptService conceptService,
            IDataTablesService dataTablesService,
            IPaymentService paymentService,
            ISelect2Service select2Service
        ) : base(userService, dataTablesService)
        {
            _conceptService = conceptService;
            _paymentService = paymentService;
            _select2Service = select2Service;
        }
        /// <summary>
        /// Retorna la vista inicial de la gestión de deudas
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la información usuario según el código de usuario ingresado
        /// </summary>
        /// <param name="code">Código de usuario</param>
        /// <returns>Objeto con la información de usuario</returns>
        [HttpGet("usuario/{code}/valida")]
        public async Task<IActionResult> GetUserInfo(string code)
        {
            var user = await _userService.GetByUserName(code);

            if (user == null) return BadRequest("El usuario no existe");

            var result = new
            {
                code = user.NormalizedUserName,
                name = user.FullName,
                dni = user.Dni,
                type = 1
            };
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista completa de conceptos disponibles en el sistema
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de conceptos</returns>
        [HttpGet("conceptos/get")]
        public async Task<IActionResult> GetConcepts(string search = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _conceptService.GetAllConceptsDatatable(sentParameters, search);
            return Ok(result);
        }

        /// <summary>
        /// Retorna la lista de deudas pendientes del usuario
        /// </summary>
        /// <param name="code">Código de usuario</param>
        /// <returns>Objeto con la lista de deudas</returns>
        [HttpGet("usuario/{code}/get")]
        public async Task<IActionResult> GetPendingPayments(string code)
        {
            var data = await _paymentService.GetPendingPayments(code);

            var result = data.Select(x => new
            {
                id = x.Id,
                type = ConstantHelpers.PAYMENT.TYPES.DESCRIPTION.ContainsKey(x.Type) ? ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[x.Type] : "",
                concept = x.IsPartialPayment ? $"{x.Description} - Pago Parcial" : x.Description,
                totalamount = x.IsPartialPayment ? (x.Total - x.Payments.Sum(y => y.Total) * 1.00M) : x.Total * 1.00M,
                discount = x.Discount,
                isPartialPayment = x.IsPartialPayment,
                issueDate = x.IssueDate.ToShortDateString(),
                isConcept = ConstantHelpers.PAYMENT.TYPES.CONCEPT == x.Type
            }).ToList();

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de usuarios que contengan el término buscado en su documento o nombre completo
        /// </summary>
        /// <param name="term">Término a buscar</param>
        /// <returns>Objeto con la lista de usuarios</returns>
        [HttpGet("buscar")]
        public async Task<IActionResult> Search(string term)
        {
            var sentParameters = _select2Service.GetRequestParameters();
            var result = await _userService.GetUsersTreasurySelect2(sentParameters, term);
            return Ok(new { items = result });
        }
        /// <summary>
        /// Método para eliminar la deuda de un usuario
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
        /// Método para registrar una nueva deuda del usuario
        /// </summary>
        /// <param name="code">Código de usuario</param>
        /// <param name="conceptId">Id del concepto</param>
        /// <param name="description">Descripción del pago</param>
        /// <returns></returns>
        [HttpPost("usuario/{code}/conceptos/registrar")]
        public async Task<IActionResult> CreatePayment(string code, Guid conceptId, string description)
        {
            if (string.IsNullOrEmpty(description)) return BadRequest("Debe especificar una descripción");

            var user = await _userService.GetByUserName(code);
            var concept = await _conceptService.GetConcept(conceptId);

            var total = concept.Amount;
            var subtotal = total;
            var igvAmount = 0.00M;

            if (concept.IsTaxed)
            {
                subtotal = total / (1.00M + CORE.Helpers.ConstantHelpers.Treasury.IGV);
                igvAmount = total - subtotal;
            }

            var payment = new Payment
            {
                Description = description,
                EntityId = concept.Id,
                Type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.CONCEPT,
                UserId = user.Id,
                SubTotal = subtotal,
                IgvAmount = igvAmount,
                Discount = 0.00M,
                Total = total,
                ConceptId = concept.Id
            };

            await _paymentService.Insert(payment);

            return Ok(payment.Id);
        }

    }
}
