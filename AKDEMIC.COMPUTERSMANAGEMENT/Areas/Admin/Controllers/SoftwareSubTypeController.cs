using System;
using System.Threading.Tasks;
using AKDEMIC.COMPUTERSMANAGEMENT.Areas.Admin.Models.SoftwareSubType;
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
    [Route("admin/gestion-de-subtipos-de-software")]
    public class SoftwareSubTypeController : BaseController
    {
        private readonly ISoftwareTypeService _softwareTypeService;
        private readonly ISoftwareSubTypeService _softwareSubTypeService;

        public SoftwareSubTypeController(
            IDataTablesService dataTablesService,
            ISoftwareTypeService softwareTypeService,
            ISoftwareSubTypeService softwareSubTypeService
        ) : base(dataTablesService)
        {
            _softwareTypeService = softwareTypeService;
            _softwareSubTypeService = softwareSubTypeService;
        }

        [HttpGet("{id}")]
        public IActionResult Index(Guid id)
        {
            ViewBag.Id = id;
            return View();
        }

        [HttpGet("{id}/datatable/get")]
        public async Task<IActionResult> GetSoftwareSubTypes(Guid id, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _softwareSubTypeService.GetSoftwareSubTypeDatatable(sentParameters, id, searchValue);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> AddSoftwareSubType(SoftwareSubTypeViewModel viewModel)
        {
            var softwareType = await _softwareTypeService.Get(viewModel.TypeId);

            if (softwareType == null) return BadRequest();

            var softwareSubType = new SoftwareSubType
            {
                Name = viewModel.Name,
                TypeId = viewModel.TypeId
            };

            await _softwareSubTypeService.Insert(softwareSubType);

            return Ok();
        }

        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> GetSoftwareTypeDetail(Guid id)
        {
            var softwareSubType = await _softwareSubTypeService.Get(id);
            return Ok(softwareSubType);
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateSoftwareType(SoftwareSubTypeViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var softwareSubType = await _softwareSubTypeService.Get(viewModel.Id);

            softwareSubType.Name = viewModel.Name;

            await _softwareSubTypeService.Update(softwareSubType);

            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> DeleteSoftwareType(Guid id)
        {
            var softwareSubType = await _softwareSubTypeService.Get(id);
            await _softwareSubTypeService.Delete(softwareSubType);
            return Ok();
        }
    }
}