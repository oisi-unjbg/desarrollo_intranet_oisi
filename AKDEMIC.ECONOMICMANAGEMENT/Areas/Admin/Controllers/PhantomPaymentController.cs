using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/pagos-por-asociar")]
    public class PhantomPaymentController : BaseController
    {
        //private readonly AppCustomSettings _appConfig;
        private readonly IConceptService _conceptService;
        private readonly IUserService _userService;
        private readonly IPaymentService _paymentService;
        private readonly IIncomeService _incomeService;
        private readonly IConfigurationService _configurationService;
        private readonly ISelect2Service _select2Service;


        public PhantomPaymentController(UserManager<ApplicationUser> userManager,
            IConceptService conceptService,
            IUserService userService,
            IPaymentService paymentService, IIncomeService incomeService,
            IConfigurationService configurationService,
            IDataTablesService dataTablesService,
            ISelect2Service select2Service
            ) : base(userManager, dataTablesService)
        {
            _select2Service = select2Service;
            _conceptService = conceptService;
            _userService = userService;
            _paymentService = paymentService;
            _incomeService = incomeService;
            _configurationService = configurationService;
        }
        /// <summary>
        /// Vista principal de la gestión de pagos no relacionados
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de pagos cargados por batch de bancos y no relacionados a usuarios
        /// </summary>
        /// <param name="searchValue">Término a filtrar</param>
        /// <returns>Objeto con la lista de pagos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetPhantomPayments(string searchValue)
        {
            var sentParamters = _dataTablesService.GetSentParameters();
            var result = await _paymentService.GetPhantomPaymentsDataTable(sentParamters, searchValue);

            return Ok(result);
        }
        /// <summary>
        /// Método para actualizar el pago y relacionarlo a un usuario
        /// </summary>
        /// <param name="id">Id del pago</param>
        /// <param name="uid">Id del usuario</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar-pago/{id}/{uid}")]
        public async Task<IActionResult> EditPayment(Guid id, string uid)
        {
            var payment = await _paymentService.Get(id);
            payment.UserId = uid;
            payment.ExternalUserId = null;
            await _paymentService.Update(payment);
            return Ok();
        }
        /// <summary>
        /// Retorna la lista de usuarios en formato para elementos Select2
        /// </summary>
        /// <param name="searchValue">Término a filtrar</param>
        /// <returns>Objeto con la lista de usuarios</returns>
        [HttpGet("users/get")]
        public async Task<IActionResult> GetUsersSelect2(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var users = await _userService.GetUsersByRoleNameSelect2(requestParameters, searchValue: searchValue);
            return Ok(users);
        }
    }
}
