using System;
using System.Linq;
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
    [Route("admin/tramites/requisitos")]
    public class ProcedureRequirementController : Controller
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISelect2Service _select2Service;

        private readonly IProcedureRequirementService _procedureRequirementService;

        public ProcedureRequirementController(
            IDataTablesService dataTablesService,
            ISelect2Service select2Service,
            IProcedureRequirementService procedureRequirementService
        )
        {
            _dataTablesService = dataTablesService;
            _select2Service = select2Service;
            _procedureRequirementService = procedureRequirementService;
        }

        /// <summary>
        /// Obtiene el listado de requisitos del trámite
        /// </summary>
        /// <param name="pid">Identificador del trámite</param>
        /// <returns>Retorna un Ok</returns>
        [Route("tramites/{pid}/get")]
        public async Task<IActionResult> GetProcedureRequirementsByProcedure(Guid pid)
        {
            var result = await _procedureRequirementService.GetProcedureRequirementsByProcedure(pid);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de requisitos del trámite
        /// </summary>
        /// <param name="pid">Identificador del trámite</param>
        /// <returns>Retorna un Ok</returns>
        [Route("tramites/{pid}/get-requisitos-usuario")]
        public async Task<IActionResult> GetProcedureRequirementsUserByProcedure(Guid pid)
        {
            var result = await _procedureRequirementService.GetProcedureRequirementsByProcedure(pid);
            result = result.Where(x => x.Type != ConstantHelpers.PROCEDURE_REQUIREMENTS.TYPE.SYSTEM_VALIDATION).ToList();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de requisitos del trámite
        /// </summary>
        /// <param name="pid">Identificador del trámite</param>
        /// <returns>Retorna un Ok</returns>
        [Route("tramites/{pid}/get-requisitos-validaciones-sistema")]
        public async Task<IActionResult> GetProcedureRequirementsSystemValidationByProcedure(Guid pid)
        {
            var result = await _procedureRequirementService.GetProcedureRequirementsByProcedure(pid);
            result = result.Where(x => x.Type == ConstantHelpers.PROCEDURE_REQUIREMENTS.TYPE.SYSTEM_VALIDATION).ToList();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de requisitos del trámite para ser usado en tablas
        /// </summary>
        /// <param name="pid">Identificador del trámite</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <param name="userId">Identificador del usuario</param>
        /// <returns>Retorna un Ok</returns>
        [Route("tramites/{pid}/datatable/get")]
        public async Task<IActionResult> GetProcedureRequirementsDatatableByProcedure(Guid pid, string searchValue, string userId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _procedureRequirementService.GetProcedureRequirementsDatatableByProcedure(sentParameters, pid, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Mëtodo para crear un requisito al trámite
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del nuevo requisito</param>
        /// <returns>Retorna un OK o BadRequest</returns>
        [Route("crear/post")]
        [HttpPost]
        public async Task<IActionResult> CreateProcedureRequirement(ProcedureRequirementViewModel model)
        {
            try
            {
                var requirements = await _procedureRequirementService.GetProcedureRequirementsByProcedure(model.ProcedureId);

                var code = $"REQ{(requirements.Where(x=>x.Type != ConstantHelpers.PROCEDURE_REQUIREMENTS.TYPE.SYSTEM_VALIDATION).ToList().Count() + 1):000}";

                var procedureRequirement = new ProcedureRequirement
                {
                    ProcedureId = model.ProcedureId,
                    Code = code,
                    Cost = model.Cost,
                    Name = model.Name,
                    Type = model.Type
                };

                if (model.Type == ConstantHelpers.PROCEDURE_REQUIREMENTS.TYPE.SYSTEM_VALIDATION)
                {
                    if (requirements.Any(y => y.SystemValidationType == model.SystemValidationType))
                        return BadRequest($"La validación de sistema '{ConstantHelpers.PROCEDURE_REQUIREMENTS.SYSTEM_VALIDATION_TYPE.VALUES[model.SystemValidationType.Value]}' ya se encuentra registrada.");

                    procedureRequirement.Name = ConstantHelpers.PROCEDURE_REQUIREMENTS.SYSTEM_VALIDATION_TYPE.VALUES[model.SystemValidationType.Value];
                    procedureRequirement.Code = $"REQ-VALI-SISTEMA-{(requirements.Where(x => x.Type == ConstantHelpers.PROCEDURE_REQUIREMENTS.TYPE.SYSTEM_VALIDATION).ToList().Count() + 1):000}";
                    procedureRequirement.SystemValidationType = model.SystemValidationType;
                }

                await _procedureRequirementService.Insert(procedureRequirement);

                return Ok();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }

        }

        /// <summary>
        /// Método para actualizar el requisito del trámite
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del requisito actualizado</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [Route("editar/post")]
        [HttpPost]
        public async Task<IActionResult> UpdateProcedureRequirement(ProcedureRequirementViewModel model)
        {
            var procedureRequirement = await _procedureRequirementService.Get(model.Id);

            var requirements = await _procedureRequirementService.GetProcedureRequirementsByProcedure(procedureRequirement.ProcedureId);

            procedureRequirement.Cost = model.Cost;
            procedureRequirement.Type = model.Type;
            procedureRequirement.Name = model.Name;
            procedureRequirement.SystemValidationType = null;

            if (model.Type == ConstantHelpers.PROCEDURE_REQUIREMENTS.TYPE.SYSTEM_VALIDATION)
            {
                if (requirements.Any(y => y.Id != procedureRequirement.Id && y.SystemValidationType == model.SystemValidationType))
                    return BadRequest($"La validación de sistema '{ConstantHelpers.PROCEDURE_REQUIREMENTS.SYSTEM_VALIDATION_TYPE.VALUES[model.SystemValidationType.Value]}' ya se encuentra registrada.");

                procedureRequirement.Name = ConstantHelpers.PROCEDURE_REQUIREMENTS.SYSTEM_VALIDATION_TYPE.VALUES[model.SystemValidationType.Value];
                procedureRequirement.SystemValidationType = model.SystemValidationType;
            }

            await _procedureRequirementService.Update(procedureRequirement);

            return Ok();
        }

        /// <summary>
        /// Método para eliminar un requerimiento asociado al trámite
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del requisito al eliminar</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [Route("eliminar/post")]
        [HttpPost]
        public async Task<IActionResult> DeleteProcedureRequirement(ProcedureRequirementViewModel model)
        {
            var procedureRequirement = await _procedureRequirementService.Get(model.Id);

            await _procedureRequirementService.Delete(procedureRequirement);

            return Ok();
        }
    }
}
