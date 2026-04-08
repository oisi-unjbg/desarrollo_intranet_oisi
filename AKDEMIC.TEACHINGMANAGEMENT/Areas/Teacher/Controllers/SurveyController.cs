using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TEACHERS)]
    [Area("Teacher")]
    [Route("teacher/encuestas")]
    public class SurveyController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISurveyUserService _surveyUserService;
        private readonly IAnswerByUserService _answerByUserService;

        public SurveyController(
            IDataTablesService dataTablesService,
            IUserService userService,
            ISurveyUserService surveyUserService,
            IAnswerByUserService answerByUserService,
            UserManager<ApplicationUser> userManager
        ) : base(userManager, userService)
        {
            _dataTablesService = dataTablesService;
            _surveyUserService = surveyUserService;
            _answerByUserService = answerByUserService;
        }

        /// <summary>
        /// Vista principal donde se encuentran las encuestas
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene el listado de encuestas generales
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("generales/listar")]
        public async Task<IActionResult> GetGeneralSurvey()
        {
            string userId = _userManager.GetUserId(User);
            DataTablesStructs.SentParameters sentParameters = _dataTablesService.GetSentParameters();
            int type = ConstantHelpers.TYPE_SURVEY.GENERAL;
            int system = ConstantHelpers.Solution.TeachingManagement;
            DataTablesStructs.ReturnedData<object> result = await _surveyUserService.GetSurveysByUserDatatable(sentParameters, userId, null, null, type, system);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene los detalles de la encuestas
        /// </summary>
        /// <param name="id">Identificador de la encuesta</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("generales/{id}")]
        public async Task<IActionResult> AnswerGeneralSurvey(Guid id)
        {
            SurveyUser surveyUser = await _surveyUserService.GetIncludeFirstLevel(id);
            bool sended = false;
            if (surveyUser.DateTime.HasValue)
            {
                sended = true;
            }

            ViewBag.Sended = sended;
            ViewBag.SurveyUserId = id;
            return View();
        }
    }
}
