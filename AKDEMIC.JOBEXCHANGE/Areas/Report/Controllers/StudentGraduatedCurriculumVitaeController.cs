// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using System;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace AKDEMIC.JOBEXCHANGE.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR + "," + ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("Report")]
    [Route("reporte/egresados-curriculums")]
    public class StudentGraduatedCurriculumVitaeController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly IDataTablesService _dataTablesService;

        public StudentGraduatedCurriculumVitaeController(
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
        public async Task<ActionResult> GetDatatable(Guid? careerId = null, int state = -1, string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetJobExchangeReportStudentGraduatedCurriculumVitaeDatatable(sentParameters, careerId, state, searchValue, User);
            return Ok(result);
        }
    }
}
