using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.WorkerLaborCategoryViewModels;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/categorias-personal")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin)]
    public class WorkerLaborCategoryController : BaseController
    {
        private readonly IStringLocalizer<WorkerLaborCategoryController> _localizer;
        private readonly IDataTablesService _datatableService;
        private readonly IWorkerLaborCategoryService _workerLaborCategoryService;

        public WorkerLaborCategoryController(IStringLocalizer<WorkerLaborCategoryController> localizer, 
            IDataTablesService datatableService,
            IWorkerLaborCategoryService workerLaborCategoryService,
            IStringLocalizer<SharedResource> sharedLocalizer) :
            base(sharedLocalizer,datatableService)
        {
            _localizer = localizer;
            _datatableService = datatableService;
            _workerLaborCategoryService = workerLaborCategoryService;
        }

        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene la informacion de la Categoria laboral
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="status">Estado de la Categoria Laboral</param>
        /// <returns></returns>
        [HttpGet("listar")]
        public async Task<IActionResult> GetUserCategories(string search, int? status)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _workerLaborCategoryService.GetWorkerLaborCategoryDatatable(parameters, status, search);
            return Ok(result);
        }

        /// <summary>
        /// Crea una nueva categoria laboral
        /// </summary>
        /// <param name="viewModel">Modelo de la categoria laboral</param>
        /// <returns></returns>
        [HttpPost("crear")]
        public async Task<IActionResult> Add(WorkerLaborCategoryViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            if (viewModel.WorkerLaborRegimenId == null)
                return BadRequest("Debe seleccionar un Regimen Laboral");

            var trimName = viewModel.Name.Trim();

            if (await _workerLaborCategoryService.AnyByName(trimName, viewModel.WorkerLaborRegimenId))
                return BadRequest(GetNameRegisteredInfoMessage());

            var workerLaborCategory = new WorkerLaborCategory
            {
                Name = trimName,
                Status = viewModel.Status,
                WorkerLaborRegimeId = viewModel.WorkerLaborRegimenId
            };

            await _workerLaborCategoryService.Insert(workerLaborCategory);

            return Ok();
        }

        /// <summary>
        /// Edita la categoria Laboral
        /// </summary>
        /// <param name="viewModel">Modelo con los parametros de la categoria laboral</param>
        /// <returns></returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(WorkerLaborCategoryViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            if (viewModel.WorkerLaborRegimenId == null)
                return BadRequest("Debe seleccionar un Regimen Laboral");

            var trimName = viewModel.Name.Trim();

            if (await _workerLaborCategoryService.AnyByName(trimName, viewModel.WorkerLaborRegimenId, viewModel.Id))
                return BadRequest(GetNameRegisteredInfoMessage());

            var workerLaborCategory = await _workerLaborCategoryService.Get(viewModel.Id);

            if (workerLaborCategory == null)
                return BadRequest(GetRecordNotFoundMessage());

            workerLaborCategory.Name = trimName;
            workerLaborCategory.Status = viewModel.Status;
            workerLaborCategory.WorkerLaborRegimeId = viewModel.WorkerLaborRegimenId;

            await _workerLaborCategoryService.Update(workerLaborCategory);
            return Ok();
        }

        /// <summary>
        /// Detalle de la categoria laboral
        /// </summary>
        /// <param name="id">Identificador de la categoria laboral</param>
        /// <returns></returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var workerLaborCategory = await _workerLaborCategoryService.Get(id);

            if (workerLaborCategory == null)
                return BadRequest(GetRecordNotFoundMessage());

            var viewModel = new WorkerLaborCategoryViewModel
            {
                Id = workerLaborCategory.Id,
                Name = workerLaborCategory.Name,
                Status = workerLaborCategory.Status,
                WorkerLaborRegimenId = workerLaborCategory.WorkerLaborRegimeId
            };

            return Ok(viewModel);
        }

        /// <summary>
        /// Elimina la categoria laboral
        /// </summary>
        /// <param name="id">Identificador de la categoria laboral</param>
        /// <returns></returns>
        [HttpPost("{id}/eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var workerLaborCategory = await _workerLaborCategoryService.Get(id);

            if (workerLaborCategory == null)
                return BadRequest(GetRecordNotFoundMessage());

            await _workerLaborCategoryService.Delete(workerLaborCategory);
            return Ok();
        }
    }
}
