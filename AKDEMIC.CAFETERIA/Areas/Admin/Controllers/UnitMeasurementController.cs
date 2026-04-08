using System;
using System.Threading.Tasks;
using AKDEMIC.CAFETERIA.Areas.Admin.Models.UnitMeasurment;
using AKDEMIC.CAFETERIA.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.CAFETERIA_ADMIN)]
    [Area("Admin")]
    [Route("admin/unidades-de-medida")]

    public class UnitMeasurementController : Controller
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IUnitMeasurementService _unitMeasurementService;

        public UnitMeasurementController(
        IDataTablesService dataTablesService            
        , IUnitMeasurementService unitMeasurementService
    ) : base()
        {
            _dataTablesService = dataTablesService;
            _unitMeasurementService = unitMeasurementService;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet("obtener-unidades-de-medida")]
        public async Task<IActionResult> GetUnitMeasurements(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _unitMeasurementService.GetUnitMeasurementDatatable(sentParameters, searchValue);

            return Ok(result);
        }

        [HttpPost("guardar-unidad-de-medida")]
        public async Task<IActionResult> SaveUnitMeasurement(UnitMeasurementViewModel model)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest("Hubo un problema al momento de agregar la unidad de medida");
            }
            var newAbility = new UnitMeasurement
            {
                Description = model.Description
            };
            await _unitMeasurementService.Insert(newAbility);
            return Ok();
        }
        [HttpPost("eliminar-unidad-de-medida/{id}")]
        public async Task<IActionResult> DeleteUnitMeasurement(Guid id)
        {
            if (id == null)
            {
                return BadRequest("La unidad de medida seleccionada no existe");
            }
            var ability = await _unitMeasurementService.Get(id);
            await _unitMeasurementService.Delete(ability);
            return Ok();
        }

        [HttpGet("obtener-unidad-de-medida/{id}")]
        public async Task<IActionResult> GetUnitMeasurement(Guid id)
        {
            if (id == null)
            {
                return BadRequest("La unidad de medida seleccionada no existe");
            }
            var ability = await _unitMeasurementService.Get(id);
            return Ok(ability);
        }

        [HttpPost("editar-unidad-de-medida")]
        public async Task<IActionResult> EditUnitMeasurement(UnitMeasurementViewModel model)
        {
            var ability = await _unitMeasurementService.Get(model.Id);
            ability.Description = model.Description;
            await _unitMeasurementService.Update(ability);
            return Ok();
        }
    }
}