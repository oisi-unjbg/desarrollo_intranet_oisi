using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.InvestigationParticipationTypeViewModels;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/investigacion-tipo-de-participacion")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin)]
    public class InvestigationParticipationTypeController : BaseController
    {
        private readonly IInvestigationParticipationTypeService _investigationParticipationTypeService;

        public InvestigationParticipationTypeController(
            IDataTablesService dataTablesService,
            IInvestigationParticipationTypeService investigationParticipationTypeService
        ) :base(dataTablesService)
        {
            _investigationParticipationTypeService = investigationParticipationTypeService;
        }

        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene la tabla de tipo de participacion en proyectos de investigacion
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Devuelve un objeto con la informacion para mostrar en la tabla</returns>
        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _investigationParticipationTypeService.GetAllParticipationTypeDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Agrega un tipo de participacion en proyectos de investigacion
        /// </summary>
        /// <param name="viewModel">Model que contiene el nuevo tipo de participacion</param>
        /// <returns>Devuelve un ok o BadRequest</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> Add(InvestigationParticipationTypeViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            string trimName = viewModel.Name.Trim();

            if (await _investigationParticipationTypeService.AnyByName(trimName)) return BadRequest("El nombre del Tipo de Participación ya existe");

            var investigationParticipationType = new InvestigationParticipationType
            {
                Name = trimName
            };

            await _investigationParticipationTypeService.Insert(investigationParticipationType);

            return Ok();
        }

        /// <summary>
        /// Obtiene el detalle de un tipo de participacion
        /// </summary>
        /// <param name="id">Identificador del tipo de participacion</param>
        /// <returns>Devuelve un ok o badrequest</returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Get(Guid id)
        {
            var investigationParticipationType = await _investigationParticipationTypeService.Get(id);

            if (investigationParticipationType == null) return BadRequest("No se encontró el tipo de participacion");

            var result = new
            {
                investigationParticipationType.Id,
                investigationParticipationType.Name
            };

            return Ok(result);
        }

        /// <summary>
        /// Actualiza un tipo de participacion
        /// </summary>
        /// <param name="viewModel">Model con los parametros a modificar del tipo de participación</param>
        /// <returns>Devuelve un ok o BadRquest</returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(InvestigationParticipationTypeViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            string trimName = viewModel.Name.Trim();

            if (await _investigationParticipationTypeService.AnyByName(trimName,viewModel.Id)) return BadRequest("El nombre del Tipo de Participación ya existe");

            var investigationParticipationType = await _investigationParticipationTypeService.Get(viewModel.Id);

            investigationParticipationType.Name = trimName;

            await _investigationParticipationTypeService.Update(investigationParticipationType);

            return Ok();
        }

        /// <summary>
        /// Elimina un tipo de participacion
        /// </summary>
        /// <param name="id">Identificador del tipo de participacion</param>
        /// <returns>Devuelve un ok o badrequest</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var investigationParticipationType = await _investigationParticipationTypeService.Get(id);
            if (investigationParticipationType == null) return BadRequest("No se encontró el tipo de participación"); 
            await _investigationParticipationTypeService.Delete(investigationParticipationType);
            return Ok();
        }
    }
}
