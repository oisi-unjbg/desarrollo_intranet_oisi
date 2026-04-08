using System;
using System.Threading.Tasks;
using AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Models.HardwareType;
using AKDEMIC.COMPUTERSMANAGEMENT.Controllers;
using AKDEMIC.COMPUTERSMANAGEMENT.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.ComputersManagement;
using AKDEMIC.SERVICE.Services.ComputerManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.COMPUTER_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/gestion-de-hardware")]
    public class HardwareTypeController : BaseController
    {
        private readonly IHardwareTypeService _hardwareTypeService;

        public HardwareTypeController(
            IDataTablesService dataTablesService,
            IHardwareTypeService hardwareTypeService
        ) : base(dataTablesService)
        {
            _hardwareTypeService = hardwareTypeService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetHardwareTypes(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _hardwareTypeService.GetHardwareTypeDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> AddHardwareType(HardwareTypeViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var hardwareType = new HardwareType
            {
                Name = viewModel.Name
            };

            await _hardwareTypeService.Insert(hardwareType);

            return Ok();
        }

        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> GetHardwareTypeDetail(Guid id)
        {
            var hardwareType = await _hardwareTypeService.Get(id);
            return Ok(hardwareType);
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateHardwareType(HardwareTypeViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var hardwareType = await _hardwareTypeService.Get(viewModel.Id);

            hardwareType.Name = viewModel.Name;

            await _hardwareTypeService.Update(hardwareType);

            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> DeleteHardwareType(Guid id)
        {
            var hardwareType = await _hardwareTypeService.Get(id);
            await _hardwareTypeService.Delete(hardwareType);
            return Ok();
        }
    }
}