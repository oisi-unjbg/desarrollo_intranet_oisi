using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.ProcurementsOffice.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.PROCUREMENTS_UNIT+","+CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("ProcurementsOffice")]
    [Route("oficinaadquisicion/ordenes")]
    public class OrderController : Controller
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IOrderService _orderService;

        public OrderController(
            IDataTablesService dataTablesService,
            IOrderService orderService
        )
        {
            _dataTablesService = dataTablesService;
            _orderService = orderService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [Route("proveedores/{sid}/get")]
        public async Task<IActionResult> GetOrdersBySupplier(string searchValue, Guid sid)
        {
            var result = await _orderService.GetOrdersBySupplier(sid, searchValue);

            return Ok(result);
        }

        [Route("proveedores/{sid}/datatable/get")]
        public async Task<IActionResult> GetOrdersDatatableBySupplier(string searchValue, Guid sid)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _orderService.GetOrdersDatatableBySupplier(sentParameters, sid, searchValue);

            return Ok(result);
        }
    }
}