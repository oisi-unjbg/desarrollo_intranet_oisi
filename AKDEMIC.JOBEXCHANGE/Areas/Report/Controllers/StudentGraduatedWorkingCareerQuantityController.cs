// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace AKDEMIC.JOBEXCHANGE.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR + "," + ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("Report")]
    [Route("reporte/cantidad-egresados-laborando-por-escuela")]
    public class StudentGraduatedWorkingCareerQuantityController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly IDataTablesService _dataTablesService;
        public StudentGraduatedWorkingCareerQuantityController(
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
        public async Task<IActionResult> GetChart(string studentStatus = null, string careers = null)
        {

            var selectedCareers = new List<Guid>();
            if (!string.IsNullOrEmpty(careers))
            {
                selectedCareers = JsonConvert.DeserializeObject<List<Guid>>(careers);

                if (selectedCareers.Contains(Guid.Empty))
                    selectedCareers = null;
            }

            var selectedStudentStatus = new List<int>();
            if (!string.IsNullOrEmpty(studentStatus))
            {
                selectedStudentStatus = JsonConvert.DeserializeObject<List<int>>(studentStatus);
                if (selectedStudentStatus.Contains(-1))
                    selectedStudentStatus = null;
            }

            var result = await _studentService.GetJobExchangeStudentGraduatedWorkingCareerQuantityChartData(selectedStudentStatus, selectedCareers, User);
            return Ok(result);
        }

        [HttpGet("datatable")]
        public async Task<IActionResult> GetDatatable(string studentStatus = null, string careers = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var selectedCareers = new List<Guid>();
            if (!string.IsNullOrEmpty(careers))
            {
                selectedCareers = JsonConvert.DeserializeObject<List<Guid>>(careers);

                if (selectedCareers.Contains(Guid.Empty))
                    selectedCareers = null;
            }

            var selectedStudentStatus = new List<int>();
            if (!string.IsNullOrEmpty(careers))
            {
                selectedStudentStatus = JsonConvert.DeserializeObject<List<int>>(studentStatus);
                if (selectedStudentStatus.Contains(-1))
                    selectedStudentStatus = null;
            }

            var result = await _studentService.GetJobExchangeStudentGraduatedWorkingCareerQuantityDatatable(sentParameters, selectedStudentStatus, selectedCareers, User);
            return Ok(result);
        }
    }
}
