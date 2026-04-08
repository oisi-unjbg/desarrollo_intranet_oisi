using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.ResolutiveActs;
using AKDEMIC.RESOLUTIVEACTS.Areas.Admin.ViewModels.ResolutionCategory;
using AKDEMIC.RESOLUTIVEACTS.Controllers;
using AKDEMIC.SERVICE.Services.ResolutiveActs.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.RESOLUTIVEACTS.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.RESOLUTIVE_ACTS_ADMIN)]
    [Area("Admin")]
    [Route("admin/categoria-resolucion")]
    public class ResolutionCategoryController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IResolutionCategoryService _resolutionCategory;
        private readonly IDocumentService _documentService;

        public ResolutionCategoryController(IDataTablesService dataTablesService, IResolutionCategoryService resolutionCategory,
            IDocumentService documentService)
        {
            _dataTablesService = dataTablesService;
            _resolutionCategory = resolutionCategory;
            _documentService = documentService;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get")]
        public async Task<IActionResult> GetSorters(string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _resolutionCategory.GetResolutionCategoryDatatable(parameters, search);
            return Ok(result);
        }

        [HttpPost("nuevo")]
        public async Task<IActionResult> Add(ResolutionCategoryViewModel model)
        {
            if (await _resolutionCategory.AnyByName(model.Name))
                return BadRequest($"Ya se encuentra registrado una categoria con el nombre '{model.Name}'");

            await _resolutionCategory.Insert(new ResolutionCategory
            {
                Name = model.Name
            });

            return Ok();
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var sorter = await _resolutionCategory.Get(id);
            return Ok(sorter);
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(ResolutionCategoryViewModel model)
        {
            if (await _resolutionCategory.AnyByName(model.Name, model.Id))
                return BadRequest($"Ya se encuentra registrado una categoria con el nombre '{model.Name}'");

            var entity = await _resolutionCategory.Get(model.Id.Value);
            entity.Name = model.Name;
            await _resolutionCategory.Update(entity);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (await _documentService.AnyByResolutionCategoryId(id))
                return BadRequest("Error al eliminar. Existen documentos asociados a este dato.");

            var entity = await _resolutionCategory.Get(id);
            await _resolutionCategory.Delete(entity);
            return Ok();
        }
    }
}
