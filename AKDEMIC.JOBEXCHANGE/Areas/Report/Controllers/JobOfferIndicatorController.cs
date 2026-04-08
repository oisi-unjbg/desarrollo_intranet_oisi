// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace AKDEMIC.JOBEXCHANGE.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR + "," + ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("Report")]
    [Route("reporte/indicador-postulantes-contratados")]
    public class JobOfferIndicatorController : BaseController
    {
        private readonly ICompanyService _companyService;

        public JobOfferIndicatorController(
            ICompanyService companyService
        )
        {
            _companyService = companyService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("get-data")]
        public async Task<IActionResult> GetData(Guid? companyId = null)
        {
            var result = await _companyService.GetJobExchangeJobOfferIndicatorReport(companyId, User);
            return Ok(result);
        }
    }
}
