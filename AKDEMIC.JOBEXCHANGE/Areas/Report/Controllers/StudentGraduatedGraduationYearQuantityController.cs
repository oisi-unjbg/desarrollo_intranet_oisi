// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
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
    [Route("reporte/cantidad-egresados-por-rango-de-fechas")]
    public class StudentGraduatedGraduationYearQuantityController : BaseController
    {

        private readonly IStudentService _studentService;
        private readonly IDataTablesService _dataTablesService;
        public StudentGraduatedGraduationYearQuantityController(
            IStudentService studentService,
            IDataTablesService dataTablesService
        )
        {
            _studentService = studentService;
            _dataTablesService = dataTablesService;
        }

        public IActionResult Index()
        {
            return View();
        }


        [HttpGet("chart")]
        public async Task<IActionResult> GetChart(int? startYear = null, int? endYear = null)
        {
            var result = await _studentService.GetJobExchangeStudentGraduatedGraduationYearQuantityChartData(startYear, endYear, User);
            return Ok(result);
        }

        [HttpGet("datatable")]
        public async Task<IActionResult> GetDatatable(int? startYear = null, int? endYear = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var result = await _studentService.GetJobExchangeStudentGraduatedGraduationYearQuantityDatatable(sentParameters, startYear, endYear, User);
            return Ok(result);
        }
    }
}
