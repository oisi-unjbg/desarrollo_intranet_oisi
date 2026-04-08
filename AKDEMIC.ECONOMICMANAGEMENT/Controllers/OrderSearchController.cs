using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Controllers
{
    [AllowAnonymous]
    [Route("seguimiento-ordenes")]
    public class OrderSearchController : BaseController
    {
        private readonly IUserRequirementService _userRequirementService;
        private readonly IOrderService _orderService;
        private readonly IExpenseService _expenseService;
        private readonly IOrderChangeFileService _orderChangeFileService;

        public OrderSearchController(
            UserManager<ApplicationUser> userManager,
            IOrderService orderService,
            IUserRequirementService userRequirementService,
            IOrderChangeFileService orderChangeFileService,
            IExpenseService expenseService,
            IDataTablesService dataTablesService) : base(userManager, dataTablesService)
        {
            _userRequirementService = userRequirementService;
            _orderService = orderService;
            _orderChangeFileService = orderChangeFileService;
            _expenseService = expenseService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("obtener-datos")]
        public async Task<IActionResult> ObtainDate(string searchValueSupplier, string searchValueOrderCode, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _orderService.GetObtainDateDatatable(sentParameters, searchValueSupplier, searchValueOrderCode, searchValue);
            return Ok(result);
        }

        [HttpGet("detalle-orden/buscar")]
        public async Task<IActionResult> OrderDetail(string supplierRuc, int orderNumber)
        {
            var result = await _userRequirementService.GetFirstUserRequirementOrderDetail(supplierRuc, orderNumber);
            if (result == null) return BadRequest("No se encontró la orden con la información proporcionada");
            return Ok(result);
        }

        [HttpGet("archivos-de-cambios/list")]
        public async Task<IActionResult> GetChangedFilesList(Guid userRequirementId)
        {
            var order = await _orderService.GetByUserRequirementOn(userRequirementId);
            if (order == null)
                return BadRequest();
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _orderChangeFileService.GetOrderChangeFilesByOrderDatatable(sentParameters, order.Id);
            return Ok(result);
        }

        [HttpGet("gastos/get")]
        public async Task<IActionResult> GetExpenses(Guid userRequirementId)
        {
            var order = await _orderService.GetByUserRequirementOn(userRequirementId);
            if (order == null)
                return BadRequest();
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _expenseService.GetOrderExpensesDatatable(sentParameters, order.Id);
            return Ok(result);
        }
    }
}
