using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.ExpenseOutputViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY)]
    [Area("Treasury")]
    [Route("tesoreria/salida-gastos")]
    public class ExpenseOutputController : BaseController
    {
        private readonly IExpenseOutputService _expenseOutputService;
        public ExpenseOutputController(UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IExpenseOutputService expenseOutputService) : base(userManager, dataTablesService)
        {
            _expenseOutputService = expenseOutputService;
        }
        /// <summary>
        /// Vista para gestionar la salida de gastos de los usuarios
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de salidas de gastos
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de salida de gastos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _expenseOutputService.GetExpenseOutPutsTesoDatatables(sentParameters, search);
            return Ok(result);
        }

        /// <summary>
        /// Método para registrar una nueva salida de gasto
        /// </summary>
        /// <param name="model">Modelo con datos de la nueva salida de gasto</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("registrar")]
        public async Task<IActionResult> Create(ExpenseOutputViewModel model)
        {
            var expense = new ExpenseOutput
            {
                Description = model.Description,
                UserId = model.UserId,
                Amount = model.Amount,
                DependencyId = model.DependencyId
            };

            await _expenseOutputService.InsertExpenseOutput(expense);

            return Ok();
        }
        /// <summary>
        /// Método para marcar el gasto como rendido
        /// </summary>
        /// <param name="id">Id de la salida de gasto</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("rendicion")]
        public async Task<IActionResult> ExpenseReport(Guid id)
        {
            var expense = await _expenseOutputService.GetExpenseOutputById(id);

            expense.ExpenseReport = true;

            await _expenseOutputService.UpdateExpenseOutput(expense);

            return Ok();
        }
    }
}
