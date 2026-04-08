// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using System;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Identity;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;

namespace AKDEMIC.JOBEXCHANGE.Areas.Student.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.STUDENTS)]
    [Area("Student")]
    [Route("estudiante/encuesta-laboral-egresados")]
    public class StudentGraduatedStaticSurveyController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IStudentGraduatedSurveyService _studentGraduatedSurveyService;

        public StudentGraduatedStaticSurveyController(
            IDataTablesService dataTablesService,
            IStudentGraduatedSurveyService studentGraduatedSurveyService,
            IStudentService studentService,
            UserManager<ApplicationUser> userManager
        ) : base(userManager)
        {
            _dataTablesService = dataTablesService;
            _studentService = studentService;
            _studentGraduatedSurveyService = studentGraduatedSurveyService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<ActionResult> GetDatatable(Guid? termId = null, string searchValue = null)
        {
            string userId = _userManager.GetUserId(User);
            var student = await _studentService.GetStudentByUser(userId);

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentGraduatedSurveyService.GetStudentGraduatedSurveyDatatable(sentParameters, student.Id, termId, searchValue);
            return Ok(result);
        }
    }
}
