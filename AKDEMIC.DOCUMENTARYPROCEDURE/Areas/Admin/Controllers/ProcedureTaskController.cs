// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.ProcedureTaskViewModels;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/tramites/tareas")]
    public class ProcedureTaskController : Controller
    {
        private readonly IProcedureService _procedureService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IProcedureTaskService _procedureTaskService;

        public ProcedureTaskController(
            IProcedureService procedureService,
            IDataTablesService dataTablesService,
            IProcedureTaskService procedureTaskService

            )
        {
            _procedureService = procedureService;
            _dataTablesService = dataTablesService;
            _procedureTaskService = procedureTaskService;
        }

        [HttpGet("get-datatable")]
        public async Task<IActionResult> GetDatatable(Guid procedureId, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _procedureTaskService.GetDatatable(parameters, procedureId, search);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(ProcedureTaskViewModel model)
        {
            var procedure = await _procedureService.Get(model.ProcedureId);
            var procedureTasks = await _procedureTaskService.GetProcedureTasks(model.ProcedureId);

            var entity = new ProcedureTask
            {
                Description = model.Description,
                ProcedureId = model.ProcedureId,
                Type = ConstantHelpers.PROCEDURE_TASK.TYPE.DESCRIPTION
            };

            if (procedure.Score == ConstantHelpers.PROCEDURES.SCORE.AUTOMATIC)
            {
                if (!model.Type.HasValue)
                    return BadRequest("Debe seleccionar el tipo de tarea");

                entity.Type = model.Type.Value;

                if (procedureTasks.Any())
                    return BadRequest("Solo se puede crear una tarea automática.");

                if (model.Type == ConstantHelpers.PROCEDURE_TASK.TYPE.ACTIVITY)
                {
                    if (!model.ActivityType.HasValue)
                        return BadRequest("Es obligatorio ingresar la actividad automática a realizar.");

                    entity.ActivityType = model.ActivityType;
                }

                if (model.Type == ConstantHelpers.PROCEDURE_TASK.TYPE.RECORD_HISTORY)
                {
                    if (!model.RecordHistoryType.HasValue)
                        return BadRequest("Es obligatorio ingresar el documento automático a generar.");

                    entity.RecordHistoryType = model.RecordHistoryType;
                }
            }
            else if (procedure.Score == ConstantHelpers.PROCEDURES.SCORE.SEMIAUTOMATIC)
            {
                if (!model.Type.HasValue)
                    return BadRequest("Debe seleccionar el tipo de tarea");

                entity.Type = model.Type.Value;

                if (procedureTasks.Any(x => x.Type != ConstantHelpers.PROCEDURE_TASK.TYPE.DESCRIPTION) && model.Type != ConstantHelpers.PROCEDURE_TASK.TYPE.DESCRIPTION)
                    return BadRequest("Solo se puede crear una tarea automática.");

                if (model.Type == ConstantHelpers.PROCEDURE_TASK.TYPE.ACTIVITY)
                {
                    if (!model.ActivityType.HasValue)
                        return BadRequest("Es obligatorio ingresar la actividad automática a realizar.");

                    entity.ActivityType = model.ActivityType;
                }

                if (model.Type == ConstantHelpers.PROCEDURE_TASK.TYPE.RECORD_HISTORY)
                {
                    if (!model.RecordHistoryType.HasValue)
                        return BadRequest("Es obligatorio ingresar el documento automático a generar.");

                    entity.RecordHistoryType = model.RecordHistoryType;
                }
            }

            await _procedureTaskService.Insert(entity);
            return Ok();
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(ProcedureTaskViewModel model)
        {
            var entity = await _procedureTaskService.Get(model.Id.Value);
            var procedure = await _procedureService.Get(model.ProcedureId);

            entity.Type = ConstantHelpers.PROCEDURE_TASK.TYPE.DESCRIPTION;
            entity.RecordHistoryType = null;
            entity.ActivityType = null;
            entity.Description = model.Description;

            var procedureTasks = await _procedureTaskService.GetProcedureTasks(model.ProcedureId);

            if (procedure.Score == ConstantHelpers.PROCEDURES.SCORE.AUTOMATIC)
            {
                if (!model.Type.HasValue)
                    return BadRequest("Debe seleccionar el tipo de tarea");

                entity.Type = model.Type.Value;

                if (procedureTasks.Where(x => x.Id != model.Id).Any())
                    return BadRequest("Solo se puede crear una tarea automática.");

                if (model.Type == ConstantHelpers.PROCEDURE_TASK.TYPE.ACTIVITY)
                {
                    if (!model.ActivityType.HasValue)
                        return BadRequest("Es obligatorio ingresar la actividad automática a realizar.");

                    entity.ActivityType = model.ActivityType;
                }

                if (model.Type == ConstantHelpers.PROCEDURE_TASK.TYPE.RECORD_HISTORY)
                {
                    if (!model.RecordHistoryType.HasValue)
                        return BadRequest("Es obligatorio ingresar el documento automático a generar.");

                    entity.RecordHistoryType = model.RecordHistoryType;
                }
            }
            else if (procedure.Score == ConstantHelpers.PROCEDURES.SCORE.SEMIAUTOMATIC)
            {
                if (!model.Type.HasValue)
                    return BadRequest("Debe seleccionar el tipo de tarea");

                entity.Type = model.Type.Value;

                if (procedureTasks.Where(x => x.Id != model.Id).Any(x => x.Type != ConstantHelpers.PROCEDURE_TASK.TYPE.DESCRIPTION && model.Type != ConstantHelpers.PROCEDURE_TASK.TYPE.DESCRIPTION))
                    return BadRequest("Solo se puede crear una tarea automática.");

                if (model.Type == ConstantHelpers.PROCEDURE_TASK.TYPE.ACTIVITY)
                {
                    if (!model.ActivityType.HasValue)
                        return BadRequest("Es obligatorio ingresar la actividad automática a realizar.");

                    entity.ActivityType = model.ActivityType;
                }

                if (model.Type == ConstantHelpers.PROCEDURE_TASK.TYPE.RECORD_HISTORY)
                {
                    if (!model.RecordHistoryType.HasValue)
                        return BadRequest("Es obligatorio ingresar el documento automático a generar.");

                    entity.RecordHistoryType = model.RecordHistoryType;
                }
            }

            await _procedureTaskService.Update(entity);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _procedureTaskService.Get(id);
            await _procedureTaskService.Delete(entity);
            return Ok();
        }

    }
}
