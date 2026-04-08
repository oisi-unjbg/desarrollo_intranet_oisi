using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.BudgetOffice.ViewModels.BudgetFrameworkViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.BudgetOffice.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.BUDGET_OFFICE)]
    [Area("BudgetOffice")]
    [Route("oficina-presupuesto/marco-presupuestal")]
    public class BudgetFrameworkController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IDependencyService _dependencyService;
        private readonly ISelect2Service _select2Service;
        private readonly IBudgetFrameworkService _budgetFramweworkService;

        public BudgetFrameworkController(IDataTablesService dataTablesService,
            IDependencyService dependencyService,
            ISelect2Service select2Service,
            IBudgetFrameworkService budgetFramweworkService)
        {
            _dataTablesService = dataTablesService;
            _dependencyService = dependencyService;
            _select2Service = select2Service;
            _budgetFramweworkService = budgetFramweworkService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("getCostCenter")]
        public async Task<IActionResult> GetCostCenterSelect2(string search)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _dependencyService.GetDependenciesSelect2(requestParameters, search);
            return Ok(result);
        }

        [HttpGet("getDatatable")]
        public async Task<IActionResult> GetBudgetFramework()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _budgetFramweworkService.GetBudgetFrameworkDatatable(sentParameters);
            return Ok(result);
        }

        [HttpPost("register")]
        public async Task<IActionResult> AddBudgetFramework(BudgetFrameworkViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();

            var dependency = await _dependencyService.Get(Guid.Parse(model.CostCenter));


            var budgetFramework = new BudgetFramework
            {
                Budget = model.Budget,
                DependencyId = dependency.Id,
                Year = model.Year
            };
            
            await _budgetFramweworkService.InsertBudgetFramework(budgetFramework);

            return Ok();
        }
     }
}