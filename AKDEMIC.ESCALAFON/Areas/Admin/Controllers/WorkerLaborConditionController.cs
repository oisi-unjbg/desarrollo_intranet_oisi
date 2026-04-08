using System;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.WorkerLaborConditionViewModels;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.CORE.Services;

namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/condiciones-laborales")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin)]
    public class WorkerLaborConditionController : BaseController
    {
        private readonly IStringLocalizer<WorkerLaborConditionController> _localizer;
        private readonly IWorkerLaborConditionService _workerLaborConditionService;

        public WorkerLaborConditionController(
            IStringLocalizer<WorkerLaborConditionController> localizer,
            IWorkerLaborConditionService workerLaborConditionService,
            IDataTablesService dataTablesService,
            IStringLocalizer<SharedResource> sharedLocalizer) :
            base(dataTablesService, sharedLocalizer)
        {
            _localizer = localizer;
            _workerLaborConditionService = workerLaborConditionService;
        }

        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene una tabla con las condiciones laborales
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="status">Estado de la condicion laboral</param>
        /// <returns>Devuelve un objeto filtrado de las condiciones laborales para mostrar en la tabla</returns>
        [HttpGet("listar")]
        public async Task<IActionResult> GetUserLaborConditions(string search, int? status)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _workerLaborConditionService.GetWorkerLaborConditionDataTable(parameters, status, search);
            return Ok(result);
        }

        /// <summary>
        /// Crea una condicion laboral
        /// </summary>
        /// <param name="viewModel">Model que contiene la condicion laboral</param>
        /// <returns></returns>
        [HttpPost("crear")]
        public async Task<IActionResult> Add(WorkerLaborConditionViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            if (viewModel.WorkerLaborRegimenId == null)
                return BadRequest("Debe Seleccionar un Regimen Laboral");

            string trimName = viewModel.Name.Trim();

            if (await _workerLaborConditionService.AnyByName(trimName, viewModel.WorkerLaborRegimenId)) return BadRequest(GetNameRegisteredInfoMessage());

            var workerLaborCondition = new WorkerLaborCondition
            {
                Name = trimName,
                Status = viewModel.Status,
                WorkerLaborRegimeId = viewModel.WorkerLaborRegimenId
            };

            await _workerLaborConditionService.Insert(workerLaborCondition);
            return Ok();
        }

        /// <summary>
        /// Edita la condición laboral
        /// </summary>
        /// <param name="viewModel">Modelo de la condicion laboral a editar</param>
        /// <returns></returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(WorkerLaborConditionViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            if (viewModel.WorkerLaborRegimenId == null)
                return BadRequest("Debe Seleccionar un Regimen Laboral");

            string trimName = viewModel.Name.Trim();

            if (await _workerLaborConditionService.AnyByName(trimName, viewModel.WorkerLaborRegimenId, viewModel.Id))
                return BadRequest(GetNameRegisteredInfoMessage());

            var workerLaborCondition = await _workerLaborConditionService.Get(viewModel.Id);

            if (workerLaborCondition == null)
                return BadRequest(GetRecordNotFoundMessage());

            workerLaborCondition.Name = trimName;
            workerLaborCondition.Status = viewModel.Status;
            workerLaborCondition.WorkerLaborRegimeId = viewModel.WorkerLaborRegimenId;

            await _workerLaborConditionService.Update(workerLaborCondition);
            return Ok();
        }

        /// <summary>
        /// Obtiene el detalle de la condicion laboral
        /// </summary>
        /// <param name="id">Identificador de la condicion laboral</param>
        /// <returns></returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var workerLaborCondition = await _workerLaborConditionService.Get(id);

            if (workerLaborCondition == null)
                return BadRequest(GetRecordNotFoundMessage());

            var viewModel = new
            {
                Id = workerLaborCondition.Id,
                Name = workerLaborCondition.Name,
                Status = workerLaborCondition.Status,
                WorkerLaborRegimenId = workerLaborCondition.WorkerLaborRegimeId
            };

            return Ok(viewModel);
        }

        /// <summary>
        /// Elimina la condicion laboral
        /// </summary>
        /// <param name="id">Identificador de la codicion laboral</param>
        /// <returns></returns>
        [HttpPost("{id}/eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var workerLaborCondition = await _workerLaborConditionService.Get(id);

            if (workerLaborCondition == null)
                return BadRequest(GetRecordNotFoundMessage());

            await _workerLaborConditionService.Delete(workerLaborCondition);
            return Ok();
        }
    }
}
