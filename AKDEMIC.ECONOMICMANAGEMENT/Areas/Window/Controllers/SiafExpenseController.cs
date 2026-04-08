using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Window.ViewModels.SiafExpenseViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Window.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPPLY_OFFICE + "," + CORE.Helpers.ConstantHelpers.ROLES.WINDOW + "," + CORE.Helpers.ConstantHelpers.ROLES.RECEIPT_ORDERS)]
    [Area("Window")]
    [Route("ventanilla/egresos-siaf")]
    public class SiafExpenseController : BaseController
    {
        private readonly ISiafExpenseService _siafExpenseService;
        private readonly IRoleService _roleService;

        public SiafExpenseController(UserManager<ApplicationUser> userManager,
            ISiafExpenseService siafExpenseService, IDataTablesService dataTablesService, IRoleService roleService) : base(userManager, dataTablesService)
        {
            _siafExpenseService = siafExpenseService;
            _roleService = roleService;
        }
        /// <summary>
        /// Vista inicial del reporte de egresos siaf
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de egresos siaf
        /// </summary>
        /// <param name="status">Estado del egreso</param>
        /// <returns>Objeto con la lista de egresos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(byte status)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _siafExpenseService.GetSiafExpenseDatatable(sentParameters, status);
            return Ok(result);
        }
        /// <summary>
        /// Método para actualizar el estado del egreso a Recibido
        /// </summary>
        /// <param name="id">Id del egreso</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("recibido")]
        public async Task<IActionResult> Received(Guid id)
        {
            var expense = await _siafExpenseService.GetSiafExpenseById(id);

            expense.Received = true;

            await _siafExpenseService.UpdateSiafExpense(expense);

            return Ok();
        }
        /// <summary>
        /// Retorna los roles de Jefe de Tesoreria y Contador con sus identificadores
        /// </summary>
        /// <returns>Objeto con roles</returns>
        [HttpGet("roles/get")]
        public async Task<IActionResult> GetRoles()
        {
            var rolesToSearch = new List<string>
            {
                CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF,
                CORE.Helpers.ConstantHelpers.ROLES.GENERAL_COUNTER
            };

            var data = await _roleService.GetAllByName(rolesToSearch);
            var roles = data.Select(x => new
            {
                id = x.Id,
                text = x.Name
            }).ToList();

            var result = new
            {
                items = roles
            };

            return Ok(result);
        }
        /// <summary>
        /// Método para derivar el egreso a otro rol
        /// </summary>
        /// <param name="model">Modelo con datos de la derivación</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("derivar")]
        public async Task<IActionResult> Derive(DeriveViewModel model)
        {
            var expense = await _siafExpenseService.GetSiafExpenseById(model.Id);

            expense.RoleId = model.RoleId;

            await _siafExpenseService.UpdateSiafExpense(expense);

            return Ok();
        }
        /// <summary>
        /// Método para actualizar las observaciones del egreso
        /// </summary>
        /// <param name="model">Modelo con datos del egreso siaf</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("observaciones")]
        public async Task<IActionResult> Observations(ObservationsViewModel model)
        {
            var expense = await _siafExpenseService.GetSiafExpenseById(model.Id);

            expense.Observations = model.Observations;

            await _siafExpenseService.UpdateSiafExpense(expense);

            return Ok();
        }
    }
}
