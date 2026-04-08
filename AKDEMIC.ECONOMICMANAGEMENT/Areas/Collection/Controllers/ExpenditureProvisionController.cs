using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Collection.ViewModels.ExpenditureProvisionViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Collection.Controllers
{
    [Authorize]
    [Area("Collection")]
    [Route("recaudacion/provision-gastos")]
    public class ExpenditureProvisionController : BaseController
    {
        private readonly IExpenditureProvisionService _expenditureProvisionService;
        public ExpenditureProvisionController(UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IExpenditureProvisionService expenditureProvisionService) : base(userManager, dataTablesService)
        {
            _expenditureProvisionService = expenditureProvisionService;
        }
        /// <summary>
        /// Vista inicial de provisión de gastos para recaudador
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de provisiones de gasto registradas
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con lista de provisiones</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _expenditureProvisionService.GetExpenditureProvisionDatatable(sentParameters, search);

            return Ok(result);
        }
        /// <summary>
        /// Método apra registrar una nueva provisión de gasto
        /// </summary>
        /// <param name="model">Modelo de la provisión de gasto</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> Create(CreateViewModel model)
        {
            var expenditure = new ExpenditureProvision
            {
                Concept = model.Concept,
                Amount = model.Amount,
                DependencyId = model.DependencyId,
                Status = ConstantHelpers.ExpenditureProvision.Status.PENDING
            };

            await _expenditureProvisionService.InsertExpenditureProvision(expenditure);

            return Ok();
        }
    }
}
