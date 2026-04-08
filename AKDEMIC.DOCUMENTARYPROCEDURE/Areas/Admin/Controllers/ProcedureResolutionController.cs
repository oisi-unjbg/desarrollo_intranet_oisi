using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.ProcedureViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Implementations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/tramites/resoluciones")]
    public class ProcedureResolutionController : Controller
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISelect2Service _select2Service;

        private readonly IProcedureResolutionService _procedureResolutionService;

        public ProcedureResolutionController(
            IDataTablesService dataTablesService,
            ISelect2Service select2Service,
            IProcedureResolutionService procedureResolutionService
        )
        {
            _dataTablesService = dataTablesService;
            _select2Service = select2Service;
            _procedureResolutionService = procedureResolutionService;
        }

        /// <summary>
        /// Método para obtener el listado de resoluciones asociadas al trámite
        /// </summary>
        /// <param name="pid">Identificador del trámite</param>
        /// <returns>Retorna un Ok</returns>
        [Route("tramites/{pid}/get")]
        public async Task<IActionResult> GetProcedureResolutionsByProcedure(Guid pid)
        {
            var result = await _procedureResolutionService.GetProcedureResolutionsByProcedure(pid);

            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el listado de resoluaciones asociadas al trámite para ser usado en tablas
        /// </summary>
        /// <param name="pid">Identificador del trámite</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Retorna un OK</returns>
        [Route("tramites/{pid}/datatable/get")]
        public async Task<IActionResult> GetProcedureResolutionsDatatableByProcedure(Guid pid, string searchValue, string userId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _procedureResolutionService.GetProcedureResolutionsDatatableByProcedure(sentParameters, pid, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Método para crear una resolución al trámite
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la nueva resolución</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [Route("crear/post")]
        [HttpPost]
        public async Task<IActionResult> CreateProcedureResolution(ProcedureResolutionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var procedureResolution = new ProcedureResolution
            {
                DependencyId = model.DependencyId,
                ProcedureId = model.ProcedureId,
                PresentationTerm = model.PresentationTerm,
                ResolutionTerm = model.ResolutionTerm,
                ResolutionType = model.ResolutionType
            };

            await _procedureResolutionService.Insert(procedureResolution);

            return Ok();
        }

        /// <summary>
        /// Método para editar una resolución asociada al trámite
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados de la resolución</param>
        /// <returns>Retorna un OK o BadRequest</returns>
        [Route("editar/post")]
        [HttpPost]
        public async Task<IActionResult> UpdateProcedureResolution(ProcedureResolutionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var procedureResolution = await _procedureResolutionService.Get(model.Id);
            procedureResolution.DependencyId = model.DependencyId;
            procedureResolution.PresentationTerm = model.PresentationTerm;
            procedureResolution.ResolutionTerm = model.ResolutionTerm;
            procedureResolution.ResolutionType = model.ResolutionType;

            await _procedureResolutionService.Update(procedureResolution);

            return Ok();
        }

        /// <summary>
        /// Método para eliminar la resolución asociada al trámite
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la resolución a elminar</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [Route("eliminar/post")]
        [HttpPost]
        public async Task<IActionResult> DeleteProcedureResolution(ProcedureResolutionViewModel model)
        {
            var procedureResolution = await _procedureResolutionService.Get(model.Id);

            await _procedureResolutionService.Delete(procedureResolution);

            return Ok();
        }
    }
}
