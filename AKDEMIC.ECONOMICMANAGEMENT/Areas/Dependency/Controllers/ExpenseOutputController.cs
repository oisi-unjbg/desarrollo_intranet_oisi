using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Dependency.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.DEPENDENCY + "," + CORE.Helpers.ConstantHelpers.ROLES.COST_CENTER)]
    [Area("Dependency")]
    [Route("dependencia/salida-gastos")]
    public class ExpenseOutputController : BaseController
    {
        private readonly IUserDependencyService _userDependencyService;
        private readonly IExpenseOutputService _expenseOutputService;
        public ExpenseOutputController(UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IUserDependencyService userDependencyService,
            IExpenseOutputService expenseOutputService) : base(userManager, dataTablesService)
        {
            _userDependencyService = userDependencyService;
            _expenseOutputService = expenseOutputService;
        }
        /// <summary>
        /// Vista inicial de la gestión de gastos de la dependencia
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de gastos registrados de la dependencia
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con lista de salida de gastos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var paginationParameter = GetDataTablePaginationParameter();

            var userId = _userManager.GetUserId(User);

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _expenseOutputService.GetExpenseOutPutsDatatables(sentParameters, userId, search);

            return Ok(result);
        }
    }
}
