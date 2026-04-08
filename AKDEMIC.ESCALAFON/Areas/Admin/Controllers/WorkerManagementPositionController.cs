using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.WorkerManagementPositionViewModels;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/cargos-directivos")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin)]
    public class WorkerManagementPositionController : BaseController
    {
        private readonly IStringLocalizer<WorkerManagementPositionController> _localizer;
        private readonly IWorkerManagementPositionService _workerManagementPositionService;
        private readonly IDataTablesService _dataTablesService;

        public WorkerManagementPositionController(IStringLocalizer<WorkerManagementPositionController> localizer,
            IWorkerManagementPositionService workerManagementPositionService,
            IDataTablesService dataTablesService,
            IStringLocalizer<SharedResource> sharedLocalizer) :
            base(dataTablesService, sharedLocalizer)
        {
            _localizer = localizer;
            _workerManagementPositionService = workerManagementPositionService;
            _dataTablesService = dataTablesService;
        }

        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene los cargos directivos
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="status">Estado del cargo directivo</param>
        /// <returns></returns>
        [HttpGet("listar")]
        public async Task<IActionResult> GetUserManagementPositions(string search, int? status)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _workerManagementPositionService.GetWorkerManagementPositionDatatable(parameters, status, search);
            return Ok(result);
        }

        /// <summary>
        /// Agrega un nuevo cargo directivo
        /// </summary>
        /// <param name="viewModel">Model para crear el nuevo cargo directivo</param>
        /// <returns></returns>
        [HttpPost("crear")]
        public async Task<IActionResult> Add(WorkerManagementPositionViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            if (await _workerManagementPositionService.AnyByCode(viewModel.Code))
                return BadRequest(GetCodeRegisteredInfoMessage());

            if (await _workerManagementPositionService.AnyByName(viewModel.Name, viewModel.Dependency))
                return BadRequest(GetNameRegisteredInfoMessage());

            var workerManagementPosition = new WorkerManagementPosition
            {
                DependencyId = viewModel.Dependency,
                Code = viewModel.Code,
                Name = viewModel.Name,
                Status = viewModel.Status
            };

            await _workerManagementPositionService.Insert(workerManagementPosition);
            return Ok();
        }

        /// <summary>
        /// Edita el cargo directivo
        /// </summary>
        /// <param name="viewModel">Modelo con los parametros del cargo directivo a cambiar</param>
        /// <returns></returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(WorkerManagementPositionViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            if (await _workerManagementPositionService.AnyByCode(viewModel.Code, viewModel.Id))
                return BadRequest(GetCodeRegisteredInfoMessage());

            if (await _workerManagementPositionService.AnyByName(viewModel.Name, viewModel.Dependency, viewModel.Id))
                return BadRequest(GetNameRegisteredInfoMessage());

            var workerManagementPosition = await _workerManagementPositionService.Get(viewModel.Id);

            if (workerManagementPosition == null)
                return BadRequest(GetRecordNotFoundMessage());

            workerManagementPosition.DependencyId = viewModel.Dependency;
            workerManagementPosition.Code = viewModel.Code;
            workerManagementPosition.Name = viewModel.Name;
            workerManagementPosition.Status = viewModel.Status;

            await _workerManagementPositionService.Update(workerManagementPosition);

            return Ok();
        }

        /// <summary>
        /// Obtiene el detalle del cargo directivo
        /// </summary>
        /// <param name="id">Identificador del cargo directivo</param>
        /// <returns></returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var workerManagementPosition = await _workerManagementPositionService.Get(id);

            if (workerManagementPosition == null)
                return BadRequest(GetRecordNotFoundMessage());

            var viewModel = new WorkerManagementPositionViewModel
            {
                Id = workerManagementPosition.Id,
                Dependency = workerManagementPosition.DependencyId,
                Code = workerManagementPosition.Code,
                Name = workerManagementPosition.Name,
                Status = workerManagementPosition.Status
            };

            return Ok(viewModel);
        }

        /// <summary>
        /// Elimina el cargo directivo
        /// </summary>
        /// <param name="id">Identificador del cargo directivo</param>
        /// <returns></returns>
        [HttpPost("{id}/eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var workerManagementPosition = await _workerManagementPositionService.Get(id);

            if (workerManagementPosition == null)
                return BadRequest(GetRecordNotFoundMessage());

            await _workerManagementPositionService.Delete(workerManagementPosition);

            return Ok();
        }
    }
}
