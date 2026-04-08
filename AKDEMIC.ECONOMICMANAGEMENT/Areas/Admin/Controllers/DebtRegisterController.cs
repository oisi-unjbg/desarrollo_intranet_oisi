using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.DebtRegisterViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/registro-de-deudas")]
    public class DebtRegisterController : BaseController
    {
        private readonly IDebtService _debtService;

        public DebtRegisterController(IDataTablesService dataTablesService,
            IDebtService debtService) : base(dataTablesService)
        {
            _debtService = debtService;
        }
        /// <summary>
        /// Vista principal del registro de deudas
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de deudas registradas
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de deudas</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetDebts(string search)
        {
            //return Ok(await _debtService.GetAllDebts());
            var sentparameters = _dataTablesService.GetSentParameters();
            var result = await _debtService.GetDataDatatable(sentparameters, search);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la información de la deuda indicada
        /// </summary>
        /// <param name="id">Id de la deuda</param>
        /// <returns>Objeto con información de la deuda</returns>
        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetDebt(Guid id)
        {
            var model = await _debtService.GetDebtById(id);

            return Ok(model);
        }
        /// <summary>
        /// Método para registrar la nueva deuda en el sistema
        /// </summary>
        /// <param name="model">Modelo con los datos dela nueva deuda</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("add")]
        public async Task<IActionResult> AddDebt(AddDebtViewModel model)
        {
            var debt = new Debt
            {
                DocumentType = model.DocumentType,
                Amount = model.Amount,
                Commentary = model.Commentary,
                Concept = model.Concept,
                DocumentNumber = model.DocumentNumber,
                DocumentSerie = model.DocumentSerie
            };

            await _debtService.InsertDebt(debt);

            return Ok();
        }
        /// <summary>
        /// Módelo para actualizar la información de una deuda
        /// </summary>
        /// <param name="model">Modelo con los datos actualizados</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("edit")]
        public async Task<IActionResult> EditDebt(AddDebtViewModel model)
        {
            var debt = await _debtService.GetDebtById(model.Id);

            debt.DocumentType = model.DocumentType;
            debt.Amount = model.Amount;
            debt.Commentary = model.Commentary;
            debt.Concept = model.Concept;
            debt.DocumentNumber = model.DocumentNumber;
            debt.DocumentSerie = model.DocumentSerie;

            await _debtService.UpdateDebt(debt);

            return Ok();
        }
        /// <summary>
        /// Metodo para eliminar una deuda del sistema
        /// </summary>
        /// <param name="id">Id de la deuda</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> DeleteDebt(Guid id)
        {
            var debt = await _debtService.GetDebtById(id);

            await _debtService.DeleteDebt(debt);

            return Ok();
        }
    }
}
