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
using AKDEMIC.SERVICE.Services.Generals.Interfaces;

namespace AKDEMIC.JOBEXCHANGE.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR + "," + ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("Report")]
    [Route("reporte/egresados-por-escuela")]
    public class StudentGraduatedCareerQuantityController : BaseController
    {

        private readonly ICareerService _careerService;
        private readonly IDataTablesService _dataTablesService;

        public StudentGraduatedCareerQuantityController(
            ICareerService careerService,
            IDataTablesService dataTablesService
        ) : base()
        {
            _careerService = careerService;
            _dataTablesService = dataTablesService;
        }
        public IActionResult Index()
        {
            return View();
        }


        [HttpGet("datatable")]
        public async Task<IActionResult> GetDatatable(Guid? careerId = null, int? searchStartYear = null, int? searchEndYear = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _careerService.GetJobExchangeStudentGraduatedCareerQuantityReportDatatable(sentParameters, careerId, searchStartYear, searchEndYear, User);
            return Ok(result);
        }
    }
}
