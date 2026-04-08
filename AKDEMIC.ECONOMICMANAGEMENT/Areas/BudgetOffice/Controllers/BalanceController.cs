using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.BudgetOffice.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.BUDGET_OFFICE)]
    [Area("BudgetOffice")]
    [Route("oficina-presupuesto/saldo")]
    public class BalanceController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IBudgetBalanceService _budgetFramweworkService;

        public BalanceController(IDataTablesService dataTablesService,
            IBudgetBalanceService budgetFramweworkService)
        {
            _dataTablesService = dataTablesService;
            _budgetFramweworkService = budgetFramweworkService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("getDatatable")]
        public async Task<IActionResult> GetBudgetFramework()
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var result = await _budgetFramweworkService.GetBudgetBalanceDatatable(sentParameters);

            return Ok(result);
        }
    }
}
