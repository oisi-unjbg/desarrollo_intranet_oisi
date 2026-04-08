// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using System;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.JOBEXCHANGE.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.CORE.Services;

namespace AKDEMIC.JOBEXCHANGE.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR + "," + ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("Report")]
    [Route("reporte/estudiantes-curriculums")]
    public class StudentCurriculumVitaeController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly IDataTablesService _dataTablesService;

        public StudentCurriculumVitaeController(
            IDataTablesService dataTablesService,
            IStudentService studentService
        )
        {
            _dataTablesService = dataTablesService;
            _studentService = studentService;
        }
        public IActionResult Index()
        {

            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<ActionResult> GetDatatable(Guid? careerId = null, string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetJobExchangeReportStudentCurriculumVitaeDatatable(sentParameters, careerId, searchValue, User);
            return Ok(result);
        }
    }
}
