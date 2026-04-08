// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.JOBEXCHANGE.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Implementations;

namespace AKDEMIC.JOBEXCHANGE.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR + "," + ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("Report")]
    [Route("reporte/habilidades-por-alumno-laborando")]
    public class StudentAbilityController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IStudentAbilityService _studentAbilityService;

        public StudentAbilityController(
            IDataTablesService dataTablesService,
            IStudentAbilityService studentAbilityService
        )
        {
            _dataTablesService = dataTablesService;
            _studentAbilityService = studentAbilityService;
        }

        public IActionResult Index()
        {
            return View();
        }


        [HttpGet("chart")]
        public async Task<IActionResult> GetChart()
        {
            var result = await _studentAbilityService.GetJobExchangeStudentAbilityReportChart(User);

            return Ok(result);
        }

        [HttpGet("datatable")]
        public async Task<IActionResult> GetDatatable()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentAbilityService.GetJobExchangeStudentAbilityReportDatatable(sentParameters, User);
            return Ok(result);
        }

    }
}
