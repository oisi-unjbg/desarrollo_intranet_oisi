// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Extensions;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.ENROLLMENT.Areas.Report.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," +
        ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_RECORD + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.DEAN + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR_GENERAL + "," + ConstantHelpers.ROLES.VICERRECTOR)]
    [Area("Report")]
    [Route("reporte/alumnos-aptos")]
    public class SuitableStudentController : Controller
    {
        private readonly IStudentService _studentService;
        private readonly AkdemicContext _context;

        public SuitableStudentController(IStudentService studentService,
            AkdemicContext context)
        {
            _studentService = studentService;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("alumnos-activos")]
        public async Task<IActionResult> GetStudents(Guid? facultyId, Guid? careerId, Guid? programId, int? year)
        {
            var result = await _studentService.GetSuitableStudentsReportDatatable(facultyId, careerId, programId, year, User);
            return Ok(result);
        }

        [HttpGet("alumnos-sancionados")]
        public async Task<IActionResult> SanctionedStudents(Guid? facultyId, Guid? careerId, Guid? programId, int? year)
        {
            var result = await _studentService.GetSanctionedStudentsReportDatatable(facultyId, careerId, programId, year, User);
            return Ok(result);
        }
    }
}
