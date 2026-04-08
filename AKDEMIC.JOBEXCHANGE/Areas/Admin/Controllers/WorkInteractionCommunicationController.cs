using System.Threading.Tasks;
using System;
using AKDEMIC.CORE.Services;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.WorkInteractionCommunicationViewModels;
using AKDEMIC.ENTITIES.Models.JobExchange;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN)]
    [Area("Admin")]
    [Route("admin/medio-de-interaccion-laboral")]
    public class WorkInteractionCommunicationController : BaseController
    {
        private readonly IWorkInteractionCommunicationService _workInteractionCommunicationService;
        private readonly IDataTablesService _dataTablesService;
        public WorkInteractionCommunicationController(
            IDataTablesService dataTablesService,
            IWorkInteractionCommunicationService workInteractionCommunicationService
        ) : base()
        {
            _workInteractionCommunicationService = workInteractionCommunicationService;
            _dataTablesService = dataTablesService;
        }

        public IActionResult Index() => View();

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _workInteractionCommunicationService.GetAllDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Get(Guid id)
        {
            var workInteraction = await _workInteractionCommunicationService.Get(id);

            if (workInteraction == null) return BadRequest();

            var result = new
            {
                workInteraction.Id,
                workInteraction.Name,
                workInteraction.Description,
                workInteraction.Link,
                workInteraction.CareerId
            };

            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(WorkInteractionCommunicationViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            if (await _workInteractionCommunicationService.AnyByCareer(viewModel.CareerId))
                return BadRequest("Ya existe un registro con esta Escuela Profesional");

            var workInteractionCommunication = new WorkInteractionCommunication
            {
                CreationDate = DateTime.UtcNow,
                Name = viewModel.Name,
                Description = viewModel.Description,
                Link = viewModel.Link,
                CareerId = viewModel.CareerId,
            };

            await _workInteractionCommunicationService.Insert(workInteractionCommunication);

            return Ok();
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(WorkInteractionCommunicationEditViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            if (await _workInteractionCommunicationService.AnyByCareer(viewModel.CareerId,viewModel.Id))
                return BadRequest("Ya existe un registro con esta Escuela Profesional");

            var workInteraction = await _workInteractionCommunicationService.Get(viewModel.Id);

            workInteraction.Name = viewModel.Name;
            workInteraction.Description = viewModel.Description;
            workInteraction.Link = viewModel.Link;
            workInteraction.CareerId = viewModel.CareerId;


            await _workInteractionCommunicationService.Update(workInteraction);

            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var workInteraction = await _workInteractionCommunicationService.Get(id);
            if (workInteraction == null) return BadRequest("No se encontró el Medio de Comunicación de Interacción Laboral");

            await _workInteractionCommunicationService.Delete(workInteraction);
            return Ok();
        }
    }
}
