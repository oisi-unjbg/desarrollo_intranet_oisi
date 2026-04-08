using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.WorkerLaborRegimeViewModels;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.CORE.Services;

namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/regimenes-laborales")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin)]
    public class WorkerLaborRegimeController : BaseController
    {
        private readonly IStringLocalizer<WorkerLaborRegimeController> _localizer;
        private readonly IWorkerLaborRegimeService _workerLaborRegimeService;
        private readonly IDataTablesService _dataTablesService;

        public WorkerLaborRegimeController(IStringLocalizer<WorkerLaborRegimeController> localizer,
            IWorkerLaborRegimeService workerLaborRegimeService,
            IDataTablesService dataTablesService,
            IStringLocalizer<SharedResource> sharedLocalizer) :
            base(dataTablesService, sharedLocalizer)
        {
            _localizer = localizer;
            _workerLaborRegimeService = workerLaborRegimeService;
            _dataTablesService = dataTablesService;
        }

        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene los regimenes laborales en base a los filtros
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="status">Estado del Regimen Laboral</param>
        /// <returns>Devuelve un objeto con los datos de los regimenes laborales para llenar la tabla</returns>
        [HttpGet("listar")]
        public async Task<IActionResult> GetLaborRegimes(string search, int status)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _workerLaborRegimeService.GetWorkerLaborRegimeDatatable(parameters, status, search);
            return Ok(result);
        }

        /// <summary>
        /// Crea un nuevo regimen Laboral
        /// </summary>
        /// <param name="viewModel">Model del nuevo regimen laboral</param>
        /// <returns></returns>
        [HttpPost("crear")]
        public async Task<IActionResult> Add(WorkerLaborRegimeViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            string regimen = viewModel.Name.Trim();

            if (await _workerLaborRegimeService.AnyByName(regimen))
                return BadRequest(GetNameRegisteredInfoMessage());

            var workerLaborRegime = new WorkerLaborRegime
            {
                Name = regimen,
                Status = viewModel.Status,
                LegalRegulation = viewModel.LegalRegulation,
                PublicationDateRegulation = ConvertHelpers.DatepickerToUtcDateTime(viewModel.PublicationDateRegulation)
            };

            await _workerLaborRegimeService.Insert(workerLaborRegime);
            return Ok();
        }

        /// <summary>
        /// Edita el regimen laboral
        /// </summary>
        /// <param name="viewModel">Model que contiene los cambios para el regimen laboral</param>
        /// <returns></returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(WorkerLaborRegimeViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            string regimen = viewModel.Name.Trim();

            if (await _workerLaborRegimeService.AnyByName(regimen, viewModel.Id))
                return BadRequest(GetNameRegisteredInfoMessage());

            var workerLaborRegime = await _workerLaborRegimeService.Get(viewModel.Id);

            if (workerLaborRegime == null)
                return BadRequest(GetRecordNotFoundMessage());

            workerLaborRegime.Name = regimen;
            workerLaborRegime.Status = viewModel.Status;
            workerLaborRegime.LegalRegulation = viewModel.LegalRegulation;
            workerLaborRegime.PublicationDateRegulation = ConvertHelpers.DatepickerToUtcDateTime(viewModel.PublicationDateRegulation);

            await _workerLaborRegimeService.Update(workerLaborRegime);
            return Ok();
        }

        /// <summary>
        /// Obtiene el detalle del regimen laboral
        /// </summary>
        /// <param name="id">Identificador del regimen laboral</param>
        /// <returns></returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var workerLaborRegime = await _workerLaborRegimeService.Get(id);

            if (workerLaborRegime == null)
                return BadRequest(GetRecordNotFoundMessage());

            var viewModel = new WorkerLaborRegimeViewModel
            {
                Id = workerLaborRegime.Id,
                Name = workerLaborRegime.Name,
                Status = workerLaborRegime.Status,
                LegalRegulation = workerLaborRegime.LegalRegulation,
                PublicationDateRegulation = workerLaborRegime.PublicationDateRegulation.ToLocalDateFormat()
            };

            return Ok(viewModel);
        }

        /// <summary>
        /// Elimina el regimen laboral
        /// </summary>
        /// <param name="id">Identificador del regimen laboral</param>
        /// <returns></returns>
        [HttpPost("{id}/eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _workerLaborRegimeService.TryDelete(id);

            if (!result.Item1)
                return BadRequest(result.Item1);

            return Ok();
        }
    }
}
