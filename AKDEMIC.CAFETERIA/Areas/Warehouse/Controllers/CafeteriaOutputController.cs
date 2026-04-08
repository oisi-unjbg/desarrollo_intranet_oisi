    using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AKDEMIC.CAFETERIA.Areas.Admin.Models.CafeteriaServiceSchedule;
using AKDEMIC.CAFETERIA.Controllers;
using AKDEMIC.CAFETERIA.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.CAFETERIA.Areas.Warehouse.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.CAFETERIA_WAREHOUSE)]
    [Area("Warehouse")]
    [Route("almacen/registro-de-salidas")]
    public class CafeteriaOutputController : BaseController
    {

        private readonly ICafeteriaStockService _cafeteriaStockService;
        private readonly IKardexService _kardexService;
        private readonly IDataTablesService _dataTablesService;

        public CafeteriaOutputController(IDataTablesService dataTablesService,
            ICafeteriaStockService cafeteriaStockService,
            IKardexService kardexService
            ) :base()
        {
            _dataTablesService = dataTablesService;
            _cafeteriaStockService = cafeteriaStockService;
            _kardexService = kardexService;

        }

        public IActionResult Index()
        {
            return View();
        }

        //[HttpGet("obtener-semana-activa")]
        //public async Task<IActionResult> GetActiveWeekly(string searchValue)
        //{
        //    var sentParameters = _dataTablesService.GetSentParameters();
        //    var result = await _cafeteriaServiceScheduleService.GetCafeteriaServiceTermScheduleDataTable(sentParameters, searchValue);
        //    return Ok(result);
        //}

        [HttpGet("dias-activos/{weekId}")]
        public IActionResult GetDaysByWeek(Guid weekId)
        {
            return View(weekId);
        }

        //[HttpGet("obtener-dias-activos")]
        //public async Task<IActionResult> GetDays(string searchValue, Guid weekId)
        //{
        //    var sentParameters = _dataTablesService.GetSentParameters();
        //    var result = await _cafeteriaServiceScheduleService.GetDayByWeekGroupBy(sentParameters, weekId, searchValue);
        //    return Ok(result);
        //}

        //[HttpGet("obtener-turnos-activos")]
        //public async Task<IActionResult> GetTurns(string searchValue, Guid weekId, int dayOfWeek)
        //{
        //    var sentParameters = _dataTablesService.GetSentParameters();
        //    var result = await _cafeteriaServiceScheduleService.GetTurnsByWeeklyScheduleDatatable(sentParameters, weekId, dayOfWeek, searchValue);
        //    return Ok(result);
        //}

        //[HttpGet("registrar/{MenuPlateId}")]
        //public async Task< IActionResult> RegisterOutPut(Guid MenuPlateId)
        //{
        //    ViewBag.Turn = await _cafeteriaServiceScheduleService.GetTurnByMenuPlate(MenuPlateId);
        //    var menuPlateSupplyList = await _cafeteriaServiceScheduleService.GetMenuPlateByWeeklySchedule(MenuPlateId);
        //    return View(menuPlateSupplyList);
        //}

        [HttpPost("registrar-salidas-de-insumos")]
        public async Task<IActionResult> RegisterOutPutsBySupply(OutPutBySupplyModel model)
        {
            var listKardex = new List<CafeteriaKardex>();
            if (model.OutPutBySupplyDetails!= null)
            {
                if (model.OutPutBySupplyDetails.Count<=0)
                {
                    return BadRequest("Hubo un problema en el servidor");
                }
                else
                {
                    foreach (var item in model.OutPutBySupplyDetails)
                    {
                        var stockSupply_rest = await _cafeteriaStockService.GetStockByProviderSupplyIdAndTurn(item.ProviderSupplyId, model.TurnType);
                        var stockSupply_rest_Sum = await _cafeteriaStockService.GetStockByProviderSupplySum(item.ProviderSupplyId, model.TurnType);
                        if (stockSupply_rest_Sum - item.Quantity < 0)
                        {
                            return BadRequest("La cantidad ingresada sobrepasa la cantidad que se tiene en stock para el insumo de " + stockSupply_rest.ProviderSupply.Supply.Name);
                        }
                        stockSupply_rest.Quantity -= item.Quantity;
                        var kardex = new CafeteriaKardex();
                        kardex.Quantity = item.Quantity;
                        kardex.Type = 2;
                        kardex.ProviderSupplyId = item.ProviderSupplyId;
                        listKardex.Add(kardex);

                        //var stockSupply_restSum = await _cafeteriaStockService.GetStockByProviderSupplySum(item.ProviderSupplyId, model.TurnType);
                        //var stock
                        //if (stockSupply_restSum - item.Quantity < 0)
                        //{
                        //    return BadRequest("Asegurar que la cantidad ingresada no sobrepase el stock");
                        //}
                        //stockSupply_restSum -= item.Quantity;
                        //var kardex = new CafeteriaKardex();
                        //kardex.Quantity = item.Quantity;
                        //kardex.Type = 2;
                        //kardex.ProviderSupplyId = item.ProviderSupplyId;
                        //listKardex.Add(kardex);
                    }
                    await _kardexService.AddRange(listKardex);
                    await _kardexService.UpdateRange(listKardex);
                    return Ok();
                }
            }
            else
            {
                return BadRequest("Hubo un problema en el servidor");
            }
        }

    }
}
