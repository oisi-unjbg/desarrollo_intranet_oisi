// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Report.Controllers
{
    [Authorize(Roles = 
        ConstantHelpers.ROLES.SUPERADMIN + "," + 
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.ADMINISTRATIVE_ASSISTANT + "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.VICERRECTOR)]
    [Area("Report")]
    [Route("reporte/matriculados-actualmente")]
    public class EnrolledStudentTermController : BaseController
    {
        private readonly IStudentService _studentService;

        public EnrolledStudentTermController(
            UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            ITermService termService,
            IConfigurationService configurationService,
            IStudentService studentService
        ) : base(userManager, dataTablesService, termService, configurationService)
        {
            _studentService = studentService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDataTable()
        {
            var term = await GetActiveTerm();
            if (term == null)
                return BadRequest("No existe un periodo activo actualmente");

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetCurrentEnrolledStudentDatatable(sentParameters, term.Id);

            return Ok(result);
        }
    }
}
