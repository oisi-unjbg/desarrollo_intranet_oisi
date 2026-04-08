using System;
using System.Threading.Tasks;
using AKDEMIC.CAFETERIA.Controllers;
using AKDEMIC.CAFETERIA.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.CAFETERIA.Areas.Provider
{
    [Authorize(Roles = ConstantHelpers.ROLES.CAFETERIA_PROVIDER)]
    [Area("Provider")]
    [Route("proveedor/solicitudes-de-insumos")]
    public class SupplyOrderController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISupplyOrderService _supplyOrderService;
        private readonly ISupplyOrderDetailService _supplyOrderDetailService;
        private readonly IProviderService _providerService;

        public SupplyOrderController(IDataTablesService dataTablesService,
            ISupplyOrderService supplyOrderService,
            IProviderService providerService,
            ISupplyOrderDetailService supplyOrderDetailService,
            UserManager<ApplicationUser> userManager) : base(userManager)
        {
            _dataTablesService = dataTablesService;
            _supplyOrderService = supplyOrderService;
            _supplyOrderDetailService = supplyOrderDetailService;
            _providerService = providerService;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet("obtener-solicitudes-de-insumos")]
        public async Task<IActionResult> GetSupplyOrders(string searchValue)
        {
            var userId = _userManager.GetUserId(User);
            var provider = await _providerService.GetProviderByUserId(userId);
            var sentParameters = _dataTablesService.GetSentParameters();
            return Ok(await _supplyOrderService.GetSupplyOrderDatatable(sentParameters, provider.Id, searchValue));
        }
        [HttpGet("obtener-detalle-de-insumos/{supplyOrderId}/{turnId}")]
        public async Task<IActionResult> GetSupplyOrderDetails(Guid supplyOrderId, byte turnId, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            return Ok(await _supplyOrderDetailService.GetSupplyOrderDetailDatatable(sentParameters, supplyOrderId, turnId, searchValue));
        }
    }
}
