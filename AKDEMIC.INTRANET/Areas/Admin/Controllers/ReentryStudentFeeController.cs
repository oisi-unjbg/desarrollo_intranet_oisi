// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.INTRANET.Controllers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INTRANET.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INTRANET_ADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/escala-reingresantes")]
    public class ReentryStudentFeeController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly IStudentScaleService _studentScaleService;
        private readonly IEnrollmentFeeService _enrollmentFeeService;
        private readonly IEnrollmentFeeTermService _enrollmentFeeTermService;

        public ReentryStudentFeeController(IDataTablesService dataTablesService,
            IStudentService studentService,
            IStudentScaleService studentScaleService,
            IEnrollmentFeeService enrollmentFeeService,
            IEnrollmentFeeTermService enrollmentFeeTermService) : base(dataTablesService)
        {
            _studentService = studentService;
            _studentScaleService = studentScaleService;
            _enrollmentFeeService = enrollmentFeeService;
            _enrollmentFeeTermService = enrollmentFeeTermService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid termId, Guid? careerId = null)
        {
            var sentParameters = GetSentParameters();
            var result = await _studentService.GetReentryProcedureStudentsDatatable(sentParameters, termId, careerId);
            return Ok(result);
        }

        [HttpGet("get-escalas-periodo")]
        public async Task<IActionResult> GetEnrollmentFeeTermsSelect(Guid termId, Guid? careerId = null)
        {
            var result = await _enrollmentFeeTermService.GetStudentScalesByTermSelect(termId, careerId);
            return Ok(new
            {
                items = result
            });
        }

        [HttpGet("get-pensiones")]
        public async Task<IActionResult> GetEnrollmentFeesSelect(Guid enrollmentFeeTermId)
        {
            var result = await _enrollmentFeeService.GetAllByEnrollmentFeeTermSelect2Data(enrollmentFeeTermId);
            return Ok(new
            {
                items = result
            });
        }

        [HttpPost("actualiza-pension")]
        public async Task<IActionResult> UpdateStudentFee(Guid studentId, Guid enrollmentFeeId)
        {
            var student = await _studentService.Get(studentId);
            if (student == null) return BadRequest("Estudiante no encontrado");

            student.EnrollmentFeeId = enrollmentFeeId;
            await _studentService.Update(student);

            return Ok();
        }
    }
}
