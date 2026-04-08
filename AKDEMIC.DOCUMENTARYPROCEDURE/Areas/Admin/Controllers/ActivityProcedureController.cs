using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.ActivityViewModels;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/tareas")]
    public class ActivityProcedureController : Controller
    {
        private readonly IActivityProcedureService _activityProcedureService;
        private readonly IDataTablesService _dataTablesService;
        public ActivityProcedureController(
            IActivityProcedureService activityProcedureService,
            IDataTablesService dataTablesService)
        {
            _activityProcedureService = activityProcedureService;
            _dataTablesService = dataTablesService;
        }

        /// <summary>
        /// Vista principal donde se gestionan las tareas
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene el listado de tareas para ser usado en tablas
        /// </summary>
        /// <param name="search">Texto de búsqueda</param>
        /// <returns>Retorna un objeto que contiene la información de las tareas</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll(string search = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _activityProcedureService.GetActivityProcedureDatatable(sentParameters, search);
            return Ok(result);
        }

        /// <summary>
        /// Método para obtener la información de las tareas
        /// </summary>
        /// <param name="id">Identificador de la tarea</param>
        /// <returns>Retorna un Ok con la información de la tarea</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> Get(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"No se encontró la tarea");
            var activityProcedure = await _activityProcedureService.GetActivityProcedureById(id);
            return Ok(activityProcedure);
        }

        /// <summary>
        /// Método para crear una tarea
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la nueva tarea</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> Create(ActivityViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
           
            var activityProcedure = new ActivityProcedure
            {
                Description = model.Description
            };
            await _activityProcedureService.InsertActivityProcedure(activityProcedure);
            return Ok();
        }

        /// <summary>
        /// Método para editar una tarea
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados de la tarea</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> Edit(ActivityViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!model.Id.HasValue || model.Id == Guid.Empty)
                return BadRequest($"No se encontró la tarea");

            var activityProcedure = await _activityProcedureService.GetActivityProcedureById(model.Id.Value);

            activityProcedure.Description = model.Description;
            await _activityProcedureService.UpdateActivityProcedure(activityProcedure);
            return Ok();
        }

        /// <summary>
        /// Método para eliminar la tarea
        /// </summary>
        /// <param name="id">Identificador de la tarea</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"No se encontró la tarea");

            var activityProcedure = await _activityProcedureService.GetActivityProcedureById(id);

            await _activityProcedureService.DeleteActivityProcedure(activityProcedure);
            return Ok();
        }
    }
}
