// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN)]
    [Area("Admin")]
    [Route("admin/dedicacion-docente")]
    public class DedicationController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ITeacherDedicationService _teacherDedicationService;

        public DedicationController(
            IDataTablesService dataTablesService,
            ITeacherDedicationService teacherDedicationService
            )
        {
            _dataTablesService = dataTablesService;
            _teacherDedicationService = teacherDedicationService;
        }

        public IActionResult Index() => View();

        [HttpGet("get-datatable")]
        public async Task<IActionResult> GetDatatable(Guid termId, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _teacherDedicationService.GetTeacherDedicationReportDatatable(parameters, termId, search);
            return Ok(result);
        }
    }
}
