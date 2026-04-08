using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.WorkerCapPositionViewModels;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;

namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/cargos-cap")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin)]
    public class WorkerCapPositionController : BaseController
    {
        private readonly IStringLocalizer<WorkerCapPositionController> _localizer;
        private readonly IWorkerCapPositionService _workerCapPositionService;

        public WorkerCapPositionController(IStringLocalizer<WorkerCapPositionController> localizer, 
            IDataTablesService dataTablesService,
            IWorkerCapPositionService workerCapPositionService,
            IStringLocalizer<SharedResource> sharedLocalizer) :
            base(dataTablesService,sharedLocalizer)
        {
            _localizer = localizer;
            _workerCapPositionService = workerCapPositionService;
        }

        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene la tabla con la informacion de los Cargos CAP
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="status">Estado del cargo CAP</param>
        /// <returns>Devuelve un modelo para poblar la tabla de los cargos cap</returns>
        [HttpGet("listar")]
        public async Task<IActionResult> GetUserCapPositions(string search, int? status)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _workerCapPositionService.GetWorkerCapPositionDataTable(parameters, status, search);
            return Ok(result);
        }

        /// <summary>
        /// Crea un nuevo Cargo Cap
        /// </summary>
        /// <param name="viewModel">Model para el nuevo Cargo Cap</param>
        /// <returns></returns>
        [HttpPost("crear")]
        public async Task<IActionResult> Add(WorkerCapPositionViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            if (await _workerCapPositionService.AnyByCode(viewModel.Code))
                return BadRequest(GetCodeRegisteredInfoMessage());

            if (await _workerCapPositionService.AnyByName(viewModel.Name))
                return BadRequest(GetNameRegisteredInfoMessage());

            var entity = new WorkerCapPosition
            {
                Code = viewModel.Code,
                Name = viewModel.Name,
                Status = viewModel.Status
            };

            await _workerCapPositionService.Insert(entity);
            return Ok();
        }

        /// <summary>
        /// Edita un cargo Cap
        /// </summary>
        /// <param name="viewModel">Modelo con los parametros a editar en el Cargo Cap</param>
        /// <returns></returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(WorkerCapPositionViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            if (await _workerCapPositionService.AnyByCode(viewModel.Code, viewModel.Id))
                return BadRequest(GetCodeRegisteredInfoMessage());

            if (await _workerCapPositionService.AnyByName(viewModel.Name, viewModel.Id))
                return BadRequest(GetNameRegisteredInfoMessage());

            var entity = await _workerCapPositionService.Get(viewModel.Id);

            if (entity == null)
                return BadRequest(GetRecordNotFoundMessage());

            entity.Code = viewModel.Code;
            entity.Name = viewModel.Name;
            entity.Status = viewModel.Status;

            await _workerCapPositionService.Update(entity);
            return Ok();
        }

        /// <summary>
        /// Obtiene el detalle de un cargo cap
        /// </summary>
        /// <param name="id">Identificador del Cargo Cap</param>
        /// <returns></returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var workerCapPosition = await _workerCapPositionService.Get(id);

            if (workerCapPosition == null)
                return BadRequest(GetRecordNotFoundMessage());

            var viewModel = new WorkerCapPositionViewModel
            {
                Id = workerCapPosition.Id,
                Code = workerCapPosition.Code,
                Name = workerCapPosition.Name,
                Status = workerCapPosition.Status
            };

            return Ok(viewModel);
        }

        /// <summary>
        /// Elimina el cargo Cap
        /// </summary>
        /// <param name="id">Identificador del cargo cap</param>
        /// <returns></returns>
        [HttpPost("{id}/eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var workerCapPosition = await _workerCapPositionService.Get(id);

            if (workerCapPosition == null)
                return BadRequest(GetRecordNotFoundMessage());

            await _workerCapPositionService.Delete(workerCapPosition);
            return Ok();
        }
    }
}
