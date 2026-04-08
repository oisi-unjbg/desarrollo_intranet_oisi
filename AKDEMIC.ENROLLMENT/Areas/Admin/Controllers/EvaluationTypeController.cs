using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.EvaluationTypeViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.CORE.Services;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/tipos-evaluaciones")]
    public class EvaluationTypeController : BaseController
    {
        private readonly IEvaluationTypeService _evaluationTypeService;
        private readonly ITermService _termService;

        public EvaluationTypeController(
            IDataTablesService dataTablesService, 
            IEvaluationTypeService evaluationTypeService,
            ITermService termService
            ) : base(dataTablesService)
        {
            _evaluationTypeService = evaluationTypeService;
            _termService = termService;
        }
        /// <summary>
        /// Vista inicial de la gestion de tipos de evaluaciones
        /// </summary>
        /// <returns></returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de tipos de evaluaciones
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de tipos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _evaluationTypeService.GetDataDatatable(sentParameters, search);
            return Ok(result);
        }
        /// <summary>
        /// Método para insertar un nuevo tipo de evaluación
        /// </summary>
        /// <param name="model">Parámetros del nuevo tipo de evaluación</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> Create(EvaluationTypeViewModel model)
        {

            var evaluationType = new EvaluationType
            {
                Name = model.Name,
                Enabled = model.Enabled
            };

            await _evaluationTypeService.Insert(evaluationType);

            return Ok();
        }
        /// <summary>
        /// Método para actualizar la información de un tipo de evaluación
        /// </summary>
        /// <param name="model">Parámetros del tipo de evaluación</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> Edit(EvaluationTypeViewModel model)
        {
            var evaluationType = await _evaluationTypeService.Get(model.Id);
            var term = await _termService.GetActiveTerm();

            evaluationType.Name = model.Name;
            evaluationType.Enabled = model.Enabled;

            if(!evaluationType.Enabled)
            {
                if(await _evaluationTypeService.AnyEvaluation(evaluationType.Id, term.Id))
                {
                    return BadRequest("El tipo de evaluación se encuentra asociada a evaluaciones del periodo actual.");
                }
            }

            await _evaluationTypeService.Update(evaluationType);

            return Ok();
        }
        /// <summary>
        /// Método para eliminar un tipo de evaluación
        /// </summary>
        /// <param name="id">Id del tipo de evaluación</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var evaluationType = await _evaluationTypeService.Get(id);

            if (await _evaluationTypeService.AnyEvaluation(id))
                return BadRequest("Se encontraron evaluaciones asociadas al tipo de evaluación seleccionado.");

            await _evaluationTypeService.Delete(evaluationType);

            return Ok();
        }
    }
}
