using System;
using System.Threading.Tasks;
using AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Models.EquipmentType;
using AKDEMIC.COMPUTERSMANAGEMENT.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.ComputersManagement;
using AKDEMIC.SERVICE.Services.ComputerManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.COMPUTER_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/gestion-de-tipo-de-equipos")]
    public class EquipmentTypeController : BaseController
    {
        private readonly IEquipmentTypeService _equipmentTypeService;

        public EquipmentTypeController(
            IDataTablesService dataTablesService,
            IEquipmentTypeService equipmentTypeService
        ) :base(dataTablesService)
        {
            _equipmentTypeService = equipmentTypeService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetEquipmentTypes(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _equipmentTypeService.GetEquipmentTypeDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> AddEquipmentType(EquipmentTypeViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var equipmentType = new EquipmentType
            {
                Name = viewModel.Name
            };

            await _equipmentTypeService.Insert(equipmentType);

            return Ok();
        }

        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> GetEquipmentTypeDetail(Guid id)
        {
            var equipmentType = await _equipmentTypeService.Get(id);
            return Ok(equipmentType);
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateEquipmentType(EquipmentTypeViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var equipmentType = await _equipmentTypeService.Get(viewModel.Id);

            equipmentType.Name = viewModel.Name;

            await _equipmentTypeService.Update(equipmentType);

            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> DeleteEquipmentType(Guid id)
        {
            var equipmentType = await _equipmentTypeService.Get(id);
            await _equipmentTypeService.Delete(equipmentType);
            return Ok();
        }
    }
}