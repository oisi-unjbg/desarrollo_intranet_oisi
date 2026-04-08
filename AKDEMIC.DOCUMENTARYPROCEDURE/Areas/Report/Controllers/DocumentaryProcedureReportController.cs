// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Report.Controllers
{
    [Authorize]
    [Area("Report")]
    [Route("reportes")]
    public class DocumentaryProcedureReportController : Controller
    {
        private readonly IConfigurationService _configurationService;

        public DocumentaryProcedureReportController(
            IConfigurationService configurationService
            )
        {
            _configurationService = configurationService;
        }



        [HttpGet("generales")]
        public IActionResult General()
            => View();


        [HttpGet("internos")]
        public IActionResult Internal()
        {
            return View();
        }

        [HttpGet("externos")]
        public IActionResult External()
        {
            return View();
        }

        [HttpGet("academicos")]
        public IActionResult Academic()
        {
            return View();
        }
    }
}
