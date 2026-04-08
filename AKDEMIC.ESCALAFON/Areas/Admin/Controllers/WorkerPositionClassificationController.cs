using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.WorkerPositionClassificationViewModels;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.CORE.Services;

namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/clasificacion-cargos")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin)]
    public class WorkerPositionClassificationController : BaseController
    {
        private readonly IStringLocalizer<WorkerPositionClassificationController> _localizer;
        private readonly IWorkerPositionClassificationService _workerPositionClassificationService;
        private readonly IDataTablesService _dataTablesService;

        public WorkerPositionClassificationController(IStringLocalizer<WorkerPositionClassificationController> localizer, 
            IWorkerPositionClassificationService workerPositionClassificationService,
            IDataTablesService dataTablesService,
            IStringLocalizer<SharedResource> sharedLocalizer) :
            base(dataTablesService, sharedLocalizer)
        {
            _localizer = localizer;
            _workerPositionClassificationService = workerPositionClassificationService;
            _dataTablesService = dataTablesService;
        }

        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene la informacion de las Clasificaciones de cargos
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="status">Estado de las Clasificaciones de cargo</param>
        /// <returns>Devuelve un objeto con la informacion de las clasificaciones de cargo para mostrar en la tabla</returns>
        [HttpGet("listar")]
        public async Task<IActionResult> GetUserPositionClassifications(string search, int? status)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _workerPositionClassificationService.GetWorkerPositionClassificationDatatable(parameters, status, search);
            return Ok(result);
        }

        /// <summary>
        /// Crea un nuevo clasificacion de cargo
        /// </summary>
        /// <param name="viewModel">Modelo para la creacion del uevo clasificacion de cargo</param>
        /// <returns></returns>
        [HttpPost("crear")]
        public async Task<IActionResult> Add(WorkerPositionClassificationViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            if (await _workerPositionClassificationService.AnyByName(viewModel.Name))
                return BadRequest(GetNameRegisteredInfoMessage());

            var workerPositionClassification = new WorkerPositionClassification
            {
                Name = viewModel.Name,
                Status = viewModel.Status
            };

            await _workerPositionClassificationService.Insert(workerPositionClassification);
            return Ok();
        }

        /// <summary>
        /// Edita la clasificacion de cargo
        /// </summary>
        /// <param name="viewModel">Modelo que contiene los parametros a editar</param>
        /// <returns></returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(WorkerPositionClassificationViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            if (await _workerPositionClassificationService.AnyByName(viewModel.Name, viewModel.Id))
                return BadRequest(GetNameRegisteredInfoMessage());

            var workerPositionClassification = await _workerPositionClassificationService.Get(viewModel.Id);

            if (workerPositionClassification == null)
                return BadRequest(GetRecordNotFoundMessage());

            workerPositionClassification.Name = viewModel.Name;
            workerPositionClassification.Status = viewModel.Status;

            await _workerPositionClassificationService.Update(workerPositionClassification);
            return Ok();
        }

        /// <summary>
        /// Obtiene el detalle de la clasificacion de cargo
        /// </summary>
        /// <param name="id">Identificador de la clasificacion de cargo</param>
        /// <returns></returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var workerPositionClassification = await _workerPositionClassificationService.Get(id);

            if (workerPositionClassification == null)
                return BadRequest(GetRecordNotFoundMessage());

            var viewModel = new WorkerPositionClassificationViewModel
            {
                Id = workerPositionClassification.Id,
                Name = workerPositionClassification.Name,
                Status = workerPositionClassification.Status
            };

            return Ok(viewModel);
        }

        /// <summary>
        /// Elimina la clasificacion de cargo
        /// </summary>
        /// <param name="id">Identificador de la clasificacion de cargo</param>
        /// <returns></returns>
        [HttpPost("{id}/eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var workerPositionClassification = await _workerPositionClassificationService.Get(id);

            if (workerPositionClassification == null)
                return BadRequest(GetRecordNotFoundMessage());

            await _workerPositionClassificationService.Delete(workerPositionClassification);
            return Ok();
        }
    }
}
