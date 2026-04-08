// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeachingLoadSubTypeViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/subtipos-carga")]
    public class TeachingLoadSubTypeController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ITeachingLoadSubTypeService _teachingLoadSubTypeService;
        private readonly INonTeachingLoadService _nonTeachingLoadService;

        public TeachingLoadSubTypeController(
            IDataTablesService dataTablesService,
            ITeachingLoadSubTypeService teachingLoadSubTypeService,
            INonTeachingLoadService nonTeachingLoadService
            )
        {
            _dataTablesService = dataTablesService;
            _teachingLoadSubTypeService = teachingLoadSubTypeService;
            _nonTeachingLoadService = nonTeachingLoadService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> GetDatatable(Guid? teachingTypeId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _teachingLoadSubTypeService.GetTeachingLoadSubTypeDatatable(parameters, teachingTypeId);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(TeachingLoadSubTypeViewModel model)
        {
            var entity = new TeachingLoadSubType
            {
                Name = model.Name,
                TeachingLoadTypeId = model.TeachingLoadTypeId,
                FixedTime = model.FixedTime,
                MaxHours = model.MaxHours,
                Enabled = true
            };

            if (!model.FixedTime)
            {
                if (model.MinHours > model.MaxHours)
                    return BadRequest("El rango de horas mínimas y máximas es incorrecto.");

                entity.MinHours = model.MinHours;
            }

            await _teachingLoadSubTypeService.Insert(entity);
            return Ok();
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(TeachingLoadSubTypeViewModel model)
        {
            var entity = await _teachingLoadSubTypeService.Get(model.Id.Value);
            entity.Name = model.Name;
            entity.TeachingLoadTypeId = model.TeachingLoadTypeId;
            entity.MaxHours = model.MaxHours;
            entity.FixedTime = model.FixedTime;
            entity.Enabled = model.Enabled;
            entity.MinHours = null;

            if (!model.FixedTime)
            {
                if (model.MinHours > model.MaxHours)
                    return BadRequest("El rango de horas mínimas y máximas es incorrecto.");

                entity.MinHours = model.MinHours;
            }

            await _teachingLoadSubTypeService.Update(entity);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _teachingLoadSubTypeService.Get(id);

            if (await _nonTeachingLoadService.AnyByTeachingLoadType(null, entity.Id))
                return BadRequest("Se encontraron registros asociados al sub tupo de carga.");

            await _teachingLoadSubTypeService.Delete(entity);
            return Ok();
        }
    }
}
