// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Report.Controllers
{
    [Authorize]
    [Area("Report")]
    [Route("reportes")]
    public class TeachingManagementReportController : BaseController
    {
        public TeachingManagementReportController() { }

        [HttpGet("asistencia")]
        public IActionResult TeachingAssistance()
        {
            return View();
        }


        [HttpGet("asistencia-clases")]
        public IActionResult ClassAttendance()
        {
            return View();
        }

        [HttpGet("carga-academica")]
        public IActionResult AcademicCharge()
        {
            return View();
        }

        [HttpGet("aula-virtual")]
        public IActionResult LaurassiaReport()
        {
            return View();
        }
    }
}
