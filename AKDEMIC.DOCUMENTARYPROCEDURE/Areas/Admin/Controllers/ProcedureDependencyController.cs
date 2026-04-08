using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.ProcedureViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/tramites/dependencias")]
    public class ProcedureDependencyController : Controller
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISelect2Service _select2Service;

        private readonly IProcedureDependencyService _procedureDependencyService;

        public ProcedureDependencyController(
            IDataTablesService dataTablesService,
            ISelect2Service select2Service,
            IProcedureDependencyService procedureDependencyService
        )
        {
            _dataTablesService = dataTablesService;
            _select2Service = select2Service;
            _procedureDependencyService = procedureDependencyService;
        }

        /// <summary>
        /// Obtiene el listado de dependencias asociadas al trámite
        /// </summary>
        /// <param name="pid">Identificador del trámite</param>
        /// <returns>Retorna un OK</returns>
        [Route("tramites/{pid}/get")]
        public async Task<IActionResult> GetProcedureDependenciesByProcedure(Guid pid)
        {
            var result = await _procedureDependencyService.GetProcedureDependenciesByProcedure(pid);

            return Ok(result);
        }

        /// <summary>
        /// Método para asignar una dependencia al trámite
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la dependencia a asociar</param>
        /// <returns>Retorna un Ok</returns>
        [Route("crear/post")]
        [HttpPost]
        public async Task<IActionResult> CreateProcedureDependency(ProcedureDependencyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            if (await _procedureDependencyService.AnyDependencyByProcedureDependecy(model.ProcedureId, model.DependencyId))
                return BadRequest("La dependencia ya se encuentra asociada al trámite.");

            var procedureDependency = new ProcedureDependency
            {
                DependencyId = model.DependencyId,
                ProcedureId = model.ProcedureId
            };

            await _procedureDependencyService.Insert(procedureDependency);

            return Ok();
        }

        /// <summary>
        /// Método para editar la dependencia del trámite
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la dependencia actualizados</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [Route("editar/post")]
        [HttpPost]
        public async Task<IActionResult> UpdateProcedureDependency(ProcedureDependencyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var procedureDependency = await _procedureDependencyService.Get(model.Id);
            procedureDependency.DependencyId = model.DependencyId;

            await _procedureDependencyService.Update(procedureDependency);

            return Ok();
        }

        /// <summary>
        /// Método para eliminar la dependencia asociada al trámite
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la dependencia a eliminar</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [Route("eliminar/post")]
        [HttpPost]
        public async Task<IActionResult> DeleteProcedureDependency(ProcedureDependencyViewModel model)
        {
            var procedureDependency = await _procedureDependencyService.Get(model.Id);

            await _procedureDependencyService.Delete(procedureDependency);

            return Ok();
        }
    }
}
