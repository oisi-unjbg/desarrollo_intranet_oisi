// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.Intranet.Implementations;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.JOBEXCHANGE.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR + "," + ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("Report")]
    [Route("reporte/seguimiento-alumno-evaluacion")]
    public class StudentEmployeeSurveyController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IAnswerByUserService _answerByUserService;
        private readonly ISurveyItemService _surveyItemService;
        private readonly IEmployeeSurveyService _employeeSurveyService;

        public StudentEmployeeSurveyController(
            IDataTablesService dataTablesService,
            IAnswerByUserService answerByUserService,
            ISurveyItemService surveyItemService,
            IEmployeeSurveyService employeeSurveyService
        )
        {
            _dataTablesService = dataTablesService;
            _answerByUserService = answerByUserService;
            _surveyItemService = surveyItemService;
            _employeeSurveyService = employeeSurveyService;
        }

        public IActionResult Index()
        {
            var CareerId = Guid.Empty;
            var FacultyId = Guid.Empty;
            ViewBag.CareerId = CareerId;
            ViewBag.FacultyId = FacultyId;

            return View();
        }

        [HttpGet("encuesta/alumnos")]
        public async Task<IActionResult> GetStudents(Guid surveyId, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _employeeSurveyService.GetUserEmployeeSurveyDatatable(sentParameters, false, surveyId, searchValue);

            return Ok(result);
        }

        [HttpGet("encuesta/preguntas/{surveyId}")]
        public async Task<IActionResult> GetNumberQuestions(Guid surveyId)
        {
            var result = await _surveyItemService.GetSurveyItemTemplate(surveyId, false);
            return PartialView("Partials/_ReportGetNumberQuestions", result);
        }

        [HttpGet("encuesta/pregunta/{questionId}/respuestas")]
        public async Task<IActionResult> GetStudentAnswersUserByQuestionTable(Guid questionId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _answerByUserService.GetAnswersFromTextQuesitonDataTable(sentParameters, questionId, false);

            return Ok(result);
        }


    }
}
