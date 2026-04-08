using AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Models.SoftwareType;
using AKDEMIC.COMPUTERSMANAGEMENT.Controllers;
using AKDEMIC.COMPUTERSMANAGEMENT.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.ComputersManagement;
using AKDEMIC.SERVICE.Services.ComputerManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.COMPUTER_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/gestion-de-tipos-de-software")]
    public class SoftwareTypeController : BaseController
    {
        private readonly ISoftwareTypeService _softwareTypeService;

        public SoftwareTypeController(
            IDataTablesService dataTablesService,
            ISoftwareTypeService softwareTypeService
        ) : base(dataTablesService)
        {
            _softwareTypeService = softwareTypeService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetSoftwareTypes(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _softwareTypeService.GetSoftwareTypeDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> AddSoftwareType(SoftwareTypeViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var softwareType = new SoftwareType
            {
                Name = viewModel.Name
            };

            await _softwareTypeService.Insert(softwareType);

            return Ok();
        }

        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> GetSoftwareTypeDetail(Guid id)
        {
            var softwareType = await _softwareTypeService.Get(id);
            return Ok(softwareType);
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateSoftwareType(SoftwareTypeViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var softwareType = await _softwareTypeService.Get(viewModel.Id);

            softwareType.Name = viewModel.Name;

            await _softwareTypeService.Update(softwareType);

            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> DeleteSoftwareType(Guid id)
        {
            var softwareType = await _softwareTypeService.Get(id);
            await _softwareTypeService.Delete(softwareType);
            return Ok();
        }

    }
}
