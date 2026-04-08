// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/tramites/procesos-admision")]
    public class ProcedureAdmissionTypeController : Controller
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IProcedureAdmissionTypeService _procedureAdmissionTypeService;

        public ProcedureAdmissionTypeController(
            IDataTablesService dataTablesService,
            IProcedureAdmissionTypeService procedureAdmissionTypeService
            )
        {
            _dataTablesService = dataTablesService;
            _procedureAdmissionTypeService = procedureAdmissionTypeService;
        }

        [HttpGet("get-asignar-datatable")]
        public async Task<IActionResult> GetProcedureAdmissionTypesToAssingDatatable(Guid procedureId, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _procedureAdmissionTypeService.GetProcedureAdmissionTypeToAssignDatatable(parameters, procedureId, search);
            return Ok(result);
        }

        [HttpPost("agregar-eliminar")]
        public async Task<IActionResult> AddRemove(Guid procedureId, Guid admissionTypeId)
        {
            var entity = await _procedureAdmissionTypeService.Get(procedureId, admissionTypeId);

            if (entity != null)
            {
                await _procedureAdmissionTypeService.Delete(entity);
            }
            else
            {
                entity = new ProcedureAdmissionType
                {
                    ProcedureId = procedureId,
                    AdmissionTypeId = admissionTypeId
                };

                await _procedureAdmissionTypeService.Insert(entity);
            }

            return Ok();
        }
    }
}
