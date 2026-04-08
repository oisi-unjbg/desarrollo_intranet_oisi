using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.BalanceTransferViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.INCOMES)]
    [Area("Treasury")]
    [Route("tesoreria/transferencias")]
    public class BalanceTransferController : BaseController
    {
        private readonly IConfigurationService _configurationService;
        private readonly IBalanceTransferService _balanceTransferService;
        private readonly IDependencyService _dependencyService;

        public BalanceTransferController(UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IBalanceTransferService balanceTransferService,
            IConfigurationService configurationService,
            IDependencyService dependencyService) : base(userManager, dataTablesService)
        {
            _balanceTransferService = balanceTransferService;
            _configurationService = configurationService;
            _dependencyService = dependencyService;
        }
        /// <summary>
        /// Vista principal de la gestión de transferencias de balance entre centros de costo
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de transferencias de balance entre centros de costo registradas
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de transferencias</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _balanceTransferService.GetBalanceTransferDatatable(sentParameters, search);

            return Ok(result);
        }

        /// <summary>
        /// Método para registrar una nueva transferencia de balance entre dos centros de costos
        /// </summary>
        /// <param name="model">Modelo con los parámetros de la nueva transferencia</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("registrar")]
        public async Task<IActionResult> Create(BalanceTransferViewModel model)
        {
            var date = ConvertHelpers.DatepickerToUtcDateTime(model.Date);

            var transfer = new BalanceTransfer
            {
                Amount = model.Amount,
                Date = date
            };

            if (model.Type == 2)
            {
                var cutDependency = await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.EconomicManagement.CUT_DEPENDENCY);
                if (string.IsNullOrEmpty(cutDependency)) return BadRequest("No hay un centro de costo CUT asignado");

                transfer.FromDependencyId = Guid.Parse(cutDependency);
                transfer.ToDependencyId = Guid.Parse(cutDependency);

                transfer.ReferenceDocument = model.ReferenceDocument;
                transfer.IsCutTransfer = true;
                transfer.Order = model.Order;
                transfer.Concept = model.Concept;
                transfer.CutType = model.CutType;
            }
            else
            {
                var availableAmount = await _dependencyService.GetAvailableAmount(model.FromId);
                if (model.Amount > availableAmount)
                    return BadRequest("No cuenta con el saldo disponible suficiente");

                transfer.FromDependencyId = model.FromId;
                transfer.ToDependencyId = model.ToId;
            }

            await _balanceTransferService.InsertBalanceTransfer(transfer);

            return Ok();
        }
        /// <summary>
        /// Método para actualizar los datos de una transferencia de balances entre centros de costo
        /// </summary>
        /// <param name="model">Modelo con los datos actualizados del balance</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(BalanceTransferViewModel model)
        {
            var transfer = await _balanceTransferService.GetBalanceTransferById(model.Id);

            transfer.Amount = model.Amount;
            transfer.FromDependencyId = model.FromId;

            if (transfer.IsCutTransfer)
            {
                transfer.ToDependencyId = model.FromId;
                transfer.ReferenceDocument = model.ReferenceDocument;
                transfer.Order = model.Order;
                transfer.Concept = model.Concept;

                var result = DateTime.TryParse(model.Date, out var date);
                if (!result) return BadRequest();
                transfer.Date = date;
            }
            else
            {
                transfer.ToDependencyId = model.ToId;
            }

            await _balanceTransferService.UpdateBalanceTransfer(transfer);

            return Ok();
        }
        /// <summary>
        /// Método para eliminar un balance
        /// </summary>
        /// <param name="id">Id de la transferencia de balance</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _balanceTransferService.DeleteById(id);
            return Ok();
        }
    }
}
