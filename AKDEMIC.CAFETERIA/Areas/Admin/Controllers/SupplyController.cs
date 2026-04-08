using AKDEMIC.CAFETERIA.Areas.Admin.Models.Supply;
using AKDEMIC.CAFETERIA.Controllers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/insumos")]
    [Authorize(Roles = AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.CAFETERIA_ADMIN)]
    public class SupplyController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISupplyService _supplyService;
        private readonly ICafeteriaStockService _cafeteriaStockService;
        private readonly ISupplyPackageService _supplyPackageService;
        private readonly IUnitMeasurementService _unitMeasurementService;

        public SupplyController(
            IDataTablesService dataTablesService,
            ISupplyService supplyService, 
            IUnitMeasurementService unitMeasurementService,
            ICafeteriaStockService cafeteriaStockService,
            ISupplyPackageService supplyPackageService
            )
        {
            _dataTablesService = dataTablesService;
            _supplyService = supplyService;
            _unitMeasurementService = unitMeasurementService;
            _cafeteriaStockService = cafeteriaStockService;
            _supplyPackageService = supplyPackageService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("registrar-insumo")]
        public IActionResult AddSupply()
        {            
            return View();
        }

        [HttpGet("editar-insumo/{id}")]
        public async Task<IActionResult> EditSupply(Guid id)
        {
            var supply = await _supplyService.Get(id);
            var model = new SupplyViewModel()
            {                
                ClassifierCode = supply.ClassifierCode,
                //CoinType = supply.CoinType,
                CostPrice = supply.CostPrice,
                Description = supply.Description,
                Discount = supply.Discount,
                ExternalCode = supply.ExternalCode,
                HighYear = supply.HighYear.ToLocalDateFormat(),
                Id = supply.UnitMeasurementId,
                LowYear = supply.LowYear.ToLocalDateFormat(),
                Name = supply.Name,
                SellingPrice = supply.SellingPrice,
                UnitMeasurementId = supply.UnitMeasurementId,
                Utility = supply.Utility,
                Year = supply.Year,
                SupplyPackageId = supply.SupplyPackageId
            };
            return View(model);
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetSupplies(string search = null)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _supplyService.GetSuppliesDataTable(parameters, search);
            return Ok(result);
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Add(SupplyViewModel model)
        {         
            var newSupply = new Supply
            {
                Name = model.Name,                
                ClassifierCode = model.ClassifierCode,                
                CostPrice = model.CostPrice,
                Description = model.Description,
                Discount = model.Discount,
                ExternalCode = model.ExternalCode,                
                SellingPrice = model.SellingPrice,
                Utility = model.Utility,
                Year = model.Year,                
                UnitMeasurementId = model.UnitMeasurementId,
                SupplyPackageId = model.SupplyPackageId
            };
            if (!String.IsNullOrEmpty(model.HighYear))
            {
                newSupply.HighYear = ConvertHelpers.DatepickerToUtcDateTime(model.HighYear);
            }
            if (!String.IsNullOrEmpty(model.LowYear))
            {
                newSupply.LowYear = ConvertHelpers.DatepickerToUtcDateTime(model.LowYear);
            }

            await _supplyService.Insert(newSupply);

            //var newStock = new CafeteriaStock
            //{
            //    Supply = newSupply
            //};
            //await _cafeteriaStockService.Insert(newStock);
            SuccessToastMessage();
            return Ok();
        }

        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {      
            var qry = await _supplyService.Get(id);
            return Ok(qry);
            //return View("AddEdit", model);
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(SupplyViewModel model)
        {
            var editing = await _supplyService.Get(model.Id);
            editing.Name = model.Name;            
            editing.ClassifierCode = model.ClassifierCode;
            //editing.CoinType = model.CoinType;
            editing.CostPrice = model.CostPrice;
            editing.Description = model.Description;
            editing.Discount = model.Discount;
            editing.ExternalCode = model.ExternalCode;
            editing.HighYear = ConvertHelpers.DatepickerToUtcDateTime(model.HighYear);
            editing.LowYear = ConvertHelpers.DatepickerToUtcDateTime(model.LowYear);
            editing.SellingPrice = model.SellingPrice;
            editing.Utility = model.Utility;
            editing.Year = model.Year;
            editing.UnitMeasurementId = model.UnitMeasurementId;
            editing.SupplyPackageId = model.SupplyPackageId;
            await _supplyService.Update(editing);

            SuccessToastMessage();            
            return Ok();
        }

        [HttpPost("eliminar/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            //var cafeteriaStock =  await _cafeteriaStockService.GetStockBySupplyId(id);
            try
            {
                //await _cafeteriaStockService.DeleteById(cafeteriaStock.Id);
                await _supplyService.DeleteById(id);
                return Ok();
            }
            catch (Exception)
            {
                return BadRequest("No se puede eliminar el insumo seleccionado porque contiene data relacionada");
            }
            
      
        }

        [HttpGet("obtener-unidades-medida")]
        public async Task<IActionResult> GetUnitMeasrumenteSelect()
        {
            var result = await _unitMeasurementService.GetUnitMeasurementSelect();
            return Ok(result);
        }

        [HttpGet("obtener-paquetes")]
        public async Task<IActionResult> GetSupplyPackageSelect()
        {
            var result = await _supplyPackageService.GetSupplyPackageSelect();
            return Ok(result);
        }


    }
}