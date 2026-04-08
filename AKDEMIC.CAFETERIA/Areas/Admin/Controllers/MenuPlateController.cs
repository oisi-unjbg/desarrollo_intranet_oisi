using AKDEMIC.CAFETERIA.Areas.Admin.Models.MenuPlate;
using AKDEMIC.CAFETERIA.Controllers;
using AKDEMIC.CAFETERIA.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.CAFETERIA_ADMIN)]
    [Area("Admin")]
    [Route("admin/menu")]
    public class MenuPlateController : BaseController
    {
        private readonly ISelect2Service _select2Service;
        private readonly IDataTablesService _dataTablesService;
        private readonly IMenuPlateService _menuPlateService;
        private readonly ISupplyService _supplyService;

        public MenuPlateController(
            ISelect2Service select2Service,
            IDataTablesService dataTablesService,
            IMenuPlateService menuPlateService,
            ISupplyService supplyService
            )
        {
            _select2Service = select2Service;
            _dataTablesService = dataTablesService;
            _menuPlateService = menuPlateService;
            _supplyService = supplyService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("insumos/{id}")]
        public IActionResult MenuSupplies(Guid id)
        {
            ViewBag.MenuId = id;
            return View();
        }

        [HttpGet("listar")]
        public async Task<IActionResult> GetMenu(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _menuPlateService.GetMenuDatatable(sentParameters, searchValue);

            return Ok(result);
        }

        [HttpGet("insumos/{id}/listar")]
        public async Task<IActionResult> GetMenuSupplies(Guid id, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _menuPlateService.GetMenuSuppliesDatatable(sentParameters, id, searchValue);

            return Ok(result);
        }

        [HttpPost("agregarMenu")]
        public async Task<IActionResult> SaveMenu(MenuPlate menu)
        {
            var id = await _menuPlateService.InsertAndReturnId(menu);
            return Ok(new { id = id });
        }

        [HttpGet("insumos/obtener")]
        public async Task<IActionResult> GetSupplies(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var users = await _supplyService.GetSuppliesSelect2(requestParameters, (searchValue ?? requestParameters.SearchTerm) ?? "");

            return Ok(users);
        }

        [HttpPost("insumos/{id}/agregar")]
        public async Task<IActionResult> AddSupplyToMenu(Guid id, MenuPlateSupplyViewModel model)
        {
            //revisar cafeteriaStockId
           await _menuPlateService.AddSupply(new MenuPlateSupply { MenuPlateId = id, Quantity = model.Quantity, ProviderSupplyId = model.ProviderSupplyId });

            return Ok();
        }

        [HttpPost("insumos/{id}/eliminar/{supplyId}")]
        public async Task<IActionResult> AddSupplyToMenu(Guid id,Guid supplyId)
        {
            await _menuPlateService.DeleteSupplyById(supplyId);

            return Ok();
        }
    }
}