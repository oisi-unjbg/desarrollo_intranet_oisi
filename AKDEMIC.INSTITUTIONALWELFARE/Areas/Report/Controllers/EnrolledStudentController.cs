// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using System;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SPORT)]
    [Area("Report")]
    [Route("reporte/matricula-alumnos")]
    public class EnrolledStudentController : BaseController
    {
        private readonly IStudentService _studentService;

        public EnrolledStudentController(
            IDataTablesService dataTablesService,
            IStudentService studentService
        ) : base(dataTablesService)
        {
            _studentService = studentService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("alumnos/get")]
        public async Task<IActionResult> GetStudents(Guid term, Guid faculty, Guid career, Guid? campus, int year, int? type, int? cycle, string search)
        {
            if (term == Guid.Empty)
            {
                term = (await GetActiveTermId()).Value;
            }
            var userId = _userManager.GetUserId(User);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetStudentDatatableEnrolledStudent(sentParameters, User, userId, term, faculty, career, year, type, null, cycle, campus, search);

            return Ok(result);
        }
    }
}
