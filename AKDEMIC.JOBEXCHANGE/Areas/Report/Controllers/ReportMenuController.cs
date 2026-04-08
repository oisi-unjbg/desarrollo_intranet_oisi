// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using AKDEMIC.JOBEXCHANGE.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.JOBEXCHANGE.Areas.Report.Controllers
{
    [Authorize]
    [Area("Report")]
    [Route("reporte/menu")]
    public class ReportMenuController : BaseController
    {
        [HttpGet("empresas")]
        public IActionResult Company() => View();

        [HttpGet("estudiantes")]
        public IActionResult Student() => View();

        [HttpGet("egresados")]
        public IActionResult Graduated() => View();

        [HttpGet("ofertas-laborales")]
        public IActionResult JobOffer() => View();
    }
}
