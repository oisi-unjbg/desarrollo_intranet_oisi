// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.JOBEXCHANGE.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR + "," + ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("Report")]
    [Route("reporte/cantidad-egresados-bachiller-titulado")]
    public class StudentGraduatedQuantityController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly IDataTablesService _dataTablesService;
        public StudentGraduatedQuantityController(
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
        public async Task<IActionResult> GetChart()
        {
            var result = await _studentService.GetJobExchangeStudentGraduatedQuantityChartData(User);
            return Ok(result);
        }

        [HttpGet("datatable")]
        public async Task<IActionResult> GetDatatable()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetJobExchangeStudentGraduatedQuantityDatatable(sentParameters, User);
            return Ok(result);
        }
    }
}
