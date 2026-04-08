using System;
using System.Threading.Tasks;
using AKDEMIC.CAFETERIA.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.CAFETERIA.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.CAFETERIA_ADMIN + "," + ConstantHelpers.ROLES.CAFETERIA_WAREHOUSE)]
    [Route("stock-de-insumos")]
    public class CafeteriaStockController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ICafeteriaStockService _cafeteriaStockService;
        private readonly IProviderService _providerService;
        public CafeteriaStockController(IDataTablesService dataTablesService, IProviderService providerService, ICafeteriaStockService cafeteriaStockService) : base()
        {
            _dataTablesService = dataTablesService;
            _cafeteriaStockService = cafeteriaStockService;
            _providerService = providerService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("obtener-stock")]
        public async Task<IActionResult> GetStock(string searchValue, Guid? providerId, byte turnTypeId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _cafeteriaStockService.GetStock(sentParameters,providerId, turnTypeId, searchValue);

            return Ok(result);
        }
        [HttpGet("obtener-proveedores")]
        public async Task<IActionResult> GetProviders()
        {
            return Ok(await _providerService.GetSelectProviders());

        }
    }
}