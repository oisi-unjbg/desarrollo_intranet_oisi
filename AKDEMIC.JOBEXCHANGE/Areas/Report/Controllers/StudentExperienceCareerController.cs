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
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;

namespace AKDEMIC.JOBEXCHANGE.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR + "," + ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("Report")]
    [Route("reporte/alumnos-laborando-por-escuela")]
    public class StudentExperienceCareerController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IStudentExperienceService _studentExperienceService;

        public StudentExperienceCareerController(
            IDataTablesService dataTablesService,
            IStudentExperienceService studentExperienceService
        )
        {
            _dataTablesService = dataTablesService;
            _studentExperienceService = studentExperienceService;
        }

        public IActionResult Index()
        {
            return View();
        }


        [HttpGet("chart")]
        public async Task<IActionResult> GetChart(string careers = null)
        {
            var selectedCareers = new List<Guid>();
            if (!string.IsNullOrEmpty(careers))
            {
                selectedCareers = JsonConvert.DeserializeObject<List<Guid>>(careers);

                if (selectedCareers.Contains(Guid.Empty))
                    selectedCareers = null;
            }

            var result = await _studentExperienceService.GetJobExchangeStudentExperienceCareerReportChart(selectedCareers, User);

            return Ok(result);
        }

        [HttpGet("datatable")]
        public async Task<IActionResult> GetDatatable(string careers = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var selectedCareers = new List<Guid>();
            if (!string.IsNullOrEmpty(careers))
            {
                selectedCareers = JsonConvert.DeserializeObject<List<Guid>>(careers);

                if (selectedCareers.Contains(Guid.Empty))
                    selectedCareers = null;
            }

            var result = await _studentExperienceService.GetJobExchangeStudentExperienceCareerReportDatatable(sentParameters, selectedCareers, User);
            return Ok(result);
        }
    }
}
