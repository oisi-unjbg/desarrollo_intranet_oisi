using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Collection.ViewModels.ExpenditureProvisionViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Dependency.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.COST_CENTER + "," + CORE.Helpers.ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.COLLECTION)]
    [Area("Dependency")]
    [Route("dependencia/provision-gastos")]
    public class ExpenditureProvisionController : BaseController
    {
        private readonly IExpenditureProvisionService _expenditureProvisionService;
        private readonly IDependencyService _dependencyService;
        private readonly IIncomeService _incomeService;
        private readonly IBalanceTransferService _balanceTransferService;

        public ExpenditureProvisionController(UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService, IIncomeService incomeService, IBalanceTransferService balanceTransferService,
            IExpenditureProvisionService expenditureProvisionService, IDependencyService dependencyService) : base(userManager, dataTablesService)
        {
            _expenditureProvisionService = expenditureProvisionService;
            _dependencyService = dependencyService;
            _incomeService = incomeService;
            _balanceTransferService = balanceTransferService;
        }
        /// <summary>
        /// Vista de provisión de gastos de la dependencia
        /// </summary>
        /// <returns>Vista inicia</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de provisiones de gasto de la dependencia
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de provisiones de gasto</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {

            var userId = _userManager.GetUserId(User);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _expenditureProvisionService.GetExpenditureProvisionDatatableDependency(userId, sentParameters, search);

            return Ok(result);
        }
        /// <summary>
        /// Método para registrar una nuevo provisión de gastos de la dependencia
        /// </summary>
        /// <param name="model">Modelo con datos de la provisión de gastos</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> Create(CreateViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Revise la información ingresada");

            var availableAmount = await _dependencyService.GetAvailableAmount(model.DependencyId);
            if (model.Amount > availableAmount)
                return BadRequest("No cuenta con el saldo disponible suficiente");

            var expenditure = new ExpenditureProvision
            {
                Concept = model.Concept,
                Amount = model.Amount,
                DependencyId = model.DependencyId,
                Status = CORE.Helpers.ConstantHelpers.ExpenditureProvision.Status.PENDING,
                Code = model.Code,
                Order = model.Order,
                ReferenceDocument = model.ReferenceDocument,
                Date = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(model.Date),
            };

            await _expenditureProvisionService.InsertExpenditureProvision(expenditure);

            return Ok();
        }
    }
}
