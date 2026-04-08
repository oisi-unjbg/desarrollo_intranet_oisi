using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.ResolutiveActs;
using AKDEMIC.RESOLUTIVEACTS.Areas.Admin.ViewModels.Sorter;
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
    [Route("admin/clasificadores")]
    public class SorterController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISorterService _sorterService;
        private readonly IDocumentService _documentService;

        public SorterController(IDataTablesService dataTablesService, ISorterService sorterService, IDocumentService documentService) : base()
        {
            _dataTablesService = dataTablesService;
            _sorterService = sorterService;
            _documentService = documentService;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get")]
        public async Task<IActionResult> GetSorters(string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _sorterService.GetSorterDatatable(parameters, search);
            return Ok(result);
        }

        [HttpPost("nuevo")]
        public async Task<IActionResult> Add(SorterViewModel model)
        {
            if (await _sorterService.AnyByName(model.Name))
                return BadRequest($"Ya se encuentra registrado un clasificador con el nombre '{model.Name}'");

            await _sorterService.Insert(new Sorter
            {
                Name = model.Name
            });

            return Ok();
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var sorter = await _sorterService.Get(id);
            return Ok(sorter);
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(SorterViewModel model)
        {
            if(await _sorterService.AnyByName(model.Name,model.Id))
                return BadRequest($"Ya se encuentra registrado un clasificador con el nombre '{model.Name}'");

            var sorter = await _sorterService.Get(model.Id.Value);
            sorter.Name = model.Name;
            await _sorterService.Update(sorter);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (await _documentService.AnyBySorterId(id))
                return BadRequest("Error al eliminar. Existen documentos asociados a este dato.");

            var sorter = await _sorterService.Get(id);
            await _sorterService.Delete(sorter);
            return Ok();
        }

    }
}
