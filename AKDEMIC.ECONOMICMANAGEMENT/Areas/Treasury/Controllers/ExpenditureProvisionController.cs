using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.CASHIER + "," + CORE.Helpers.ConstantHelpers.ROLES.INCOMES)]
    [Area("Treasury")]
    [Route("tesoreria/provision-gastos")]
    public class ExpenditureProvisionController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IExpenseOutputService _expenseOutputService;
        private readonly IExpenditureProvisionService _expenditureProvisionService;
        public ExpenditureProvisionController(UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IUserService userService,
            IExpenseOutputService expenseOutputService,
            IExpenditureProvisionService expenditureProvisionService) : base(userManager, dataTablesService)
        {
            _userService = userService;
            _expenseOutputService = expenseOutputService;
            _expenditureProvisionService = expenditureProvisionService;
        }
        /// <summary>
        /// Vista de provisión de gastos para tesorero donde se podrán aceptar o rechazar las solicitudes
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de solicitudes de provisión de gastos
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de provisiones</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _expenditureProvisionService.GetExpenditureProvisionDatatableProvision(sentParameters, search);

            return Ok(result);
        }
        /// <summary>
        /// Método para aprobar la solicitud de provisión
        /// </summary>
        /// <param name="id">Id de la provisión de gastos</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("aprobar")]
        public async Task<IActionResult> Approve(Guid id)
        {
            var expenditure = await _expenditureProvisionService.GetExpenditureProvisionById(id);
            expenditure.Status = ConstantHelpers.ExpenditureProvision.Status.ACCEPTED;

            var expense = new ExpenseOutput
            {
                Description = expenditure.Concept,
                Amount = expenditure.Amount,
                DependencyId = expenditure.DependencyId
            };

            await _expenseOutputService.InsertExpenseOutput(expense);
            return Ok();
        }
        /// <summary>
        /// Método para rechazar la solicitud de provisión de gastos
        /// </summary>
        /// <param name="id">Id de la provisión de gastos</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("rechazar")]
        public async Task<IActionResult> Deny(Guid id)
        {
            var expenditure = await _expenditureProvisionService.GetExpenditureProvisionById(id);

            expenditure.Status = ConstantHelpers.ExpenditureProvision.Status.DENIED;

            await _expenditureProvisionService.UpdateExpenditureProvision(expenditure);

            return Ok();
        }
        /// <summary>
        /// Método para cambiar el estado de la solicitud al indicado
        /// </summary>
        /// <param name="id">Id de la provisión de gastos</param>
        /// <param name="approved">Flag de aprobado o rechazado</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("estado")]
        public async Task<IActionResult> ChangeStatus(Guid id, bool approved)
        {
            var expenditure = await _expenditureProvisionService.GetExpenditureProvisionById(id);

            if (expenditure.Status != ConstantHelpers.ExpenditureProvision.Status.PENDING)
                return BadRequest("La solicitud ya fue procesada");

            expenditure.Status = approved ? ConstantHelpers.ExpenditureProvision.Status.ACCEPTED : ConstantHelpers.ExpenditureProvision.Status.DENIED;

            if (approved)
            {
                var expense = new ExpenseOutput
                {
                    Description = expenditure.Concept,
                    Amount = expenditure.Amount,
                    DependencyId = expenditure.DependencyId
                };

                await _expenseOutputService.InsertExpenseOutput(expense);
            }

            await _expenditureProvisionService.UpdateExpenditureProvision(expenditure);

            return Ok();
        }
    }
}
