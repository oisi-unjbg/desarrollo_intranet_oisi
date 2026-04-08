using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.ReportViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Templates.Survey;

namespace AKDEMIC.JOBEXCHANGE.Areas.Company.Controllers
{
    [Area("Company")]
    [Route("empresa/encuestas-alumnos")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.ENTERPRISE)]
    public class SurveyManagementController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISurveyUserService _surveyUserService;
        private readonly IAnswerByUserService _answerByUserService;
        private readonly IEmployeeSurveyService _employeeSurveyService;

        public SurveyManagementController(
            IDataTablesService dataTablesService,
            ISurveyUserService surveyUserService,
            IAnswerByUserService answerByUserService,
            IEmployeeSurveyService employeeSurveyService,
            UserManager<ApplicationUser> _userManager
        ) : base(_userManager)
        {
            _dataTablesService = dataTablesService;
            _surveyUserService = surveyUserService;
            _answerByUserService = answerByUserService;
            _employeeSurveyService = employeeSurveyService;
        }

        /// <summary>
        /// Obtiene la vista inicial de las encuestas de practicantes
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene una lista de encuestas pendientes
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <param name="surveyType">Tipo de encuesta</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("pendientes/get")]
        public async Task<IActionResult> GetSurveys(string searchValue,int surveyType = 0)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return BadRequest("Sucedio un error");
            var result = await _surveyUserService.GetSurveyByCompanyJobExchangeDatatable(sentParameters,user.Id,surveyType,searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista de detalel de encuesta-alumno
        /// </summary>
        /// <param name="surveyUserId">Identificador de encuesta-alumno</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("encuestas/{surveyUserId}/detalle")]
        public async Task<IActionResult> SurvyDetail(Guid surveyUserId)
        {
            var surveyUser = await _surveyUserService.GetIncludeFirstLevel(surveyUserId);
            bool sended = false;
            if (surveyUser.DateTime.HasValue)
                sended = true;

            ViewBag.Sended = sended;
            ViewBag.SurveyUserId = surveyUserId;
            return View();
        }

        /// <summary>
        /// Obtiene las preguntas y respuestas, para responder en una encuesta-alumno
        /// </summary>
        /// <param name="surveyUserId">Identificador de encuesta-alumno</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("encuestas/{surveyUserId}/preguntas")]
        public async Task<IActionResult> _Questions(Guid surveyUserId)
        {
            var surveyUser = await _surveyUserService.GetSurveyUserTemplate(surveyUserId);

            return PartialView(surveyUser);
        }

        /// <summary>
        /// Envia las respuestas que marcamos en la encuesta
        /// </summary>
        /// <param name="model">Modelo que contiene la informacion de la encuesta con sus respuestas</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("encuestas/send")]
        public async Task<IActionResult> SendAnswers(SurveyUserTemplate model)
        {
            var surveyUser = await _surveyUserService.GetIncludeFirstLevel(model.SurveyUserId);

            if (surveyUser == null) return BadRequest("La encuesta no se encuentra disponible");
            if (surveyUser.DateTime != null || surveyUser.AnswerByUsers.Count() > 0) return BadRequest("La encuesta ya fue resulta con anterioridad");

            var answersByUser = new List<AnswerByUser>();
            foreach (var item in model.SurveyItems)
            {
                foreach (var question in item.Questions)
                {
                    if (question.Type == ConstantHelpers.SURVEY.TEXT_QUESTION)
                    {
                        var answerUser = new AnswerByUser
                        {
                            Description = question.Description ?? "",
                            SurveyUserId = model.SurveyUserId,
                            QuestionId = question.Id
                        };
                        answersByUser.Add(answerUser);
                    }
                    else
                    {
                        if (question.Selection != null)
                        {
                            foreach (var selection in question.Selection)
                            {
                                var answerUser = new AnswerByUser
                                {
                                    SurveyUserId = model.SurveyUserId,
                                    QuestionId = question.Id,
                                    AnswerId = selection
                                };
                                answersByUser.Add(answerUser);
                            }
                        }
                    }
                }
            }
            surveyUser.DateTime = DateTime.Now;
            await _answerByUserService.AddRange(answersByUser);
            await _surveyUserService.Update(surveyUser);

            return Ok();
        }
    }
}
