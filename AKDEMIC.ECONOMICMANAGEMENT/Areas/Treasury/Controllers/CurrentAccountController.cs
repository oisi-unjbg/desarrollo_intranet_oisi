using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.CurrentAccountViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF)]
    [Area("Treasury")]
    [Route("tesoreria/cuentas-corrientes")]
    public class CurrentAccountController : BaseController
    {
        private readonly ICurrentAccountService _currentAccountService;

        public CurrentAccountController(IDataTablesService dataTablesService, ICurrentAccountService currentAccountService) : base(dataTablesService)
        {
            _currentAccountService = currentAccountService;
        }
        /// <summary>
        /// Vista de la gestión de cuentas corrientes
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de cuentas corrientes existentes
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de cuentas corrientes</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _currentAccountService.GetCurrentAccountsDatatable(sentParameters, search);
            return Ok(result);
        }
        /// <summary>
        /// Método para crear una nueva cuenta corriente
        /// </summary>
        /// <param name="model">Modelo con los datos de la nueva cuenta corriente</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> Create(CurrentAccountViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Debe completar los campos requeridos");

            var entity = new CurrentAccount
            {
                Name = model.Name
            };

            await _currentAccountService.Insert(entity);
            return Ok();
        }
        /// <summary>
        /// Método para actualizar la información de una cuenta corriente
        /// </summary>
        /// <param name="model">Modelo con los datos actualizados</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(CurrentAccountViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Debe completar los campos requeridos");

            var entity = await _currentAccountService.Get(model.Id);

            if (entity == null)
                return BadRequest("No se encontró el plan contable seleccionado.");

            entity.Name = model.Name;

            await _currentAccountService.Update(entity);
            return Ok();
        }
        /// <summary>
        /// Método para eliminar una cuenta corriente
        /// </summary>
        /// <param name="id">Id de la cuenta corriente</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _currentAccountService.DeleteById(id);
            return Ok();
        }
    }
}
