using AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.Questionnaire;
using AKDEMIC.ACADEMICEXCHANGE.Controllers;
using AKDEMIC.ACADEMICEXCHANGE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.AcademicExchange;
using AKDEMIC.SERVICE.Services.AcademicExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin/formulario")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_EXCHANGE_ADMIN)]
    public class QuestionnaireController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IQuestionnaireService _questionnaireService;
        private readonly IQuestionnaireSectionService _questionnaireSectionService;
        private readonly IAcademicAgreementService _academicAgreementService;
        private readonly IQuestionnaireQuestionService _questionnaireQuestionService;
        private readonly IQuestionnaireAnswerService _questionnaireAnswerService;
        private readonly IPostulationService _postulationService;
        private readonly IScholarshipService _scholarshipService;

        public QuestionnaireController(IDataTablesService dataTablesService, IQuestionnaireService questionnaireService,
            IQuestionnaireSectionService questionnaireSectionService, IAcademicAgreementService academicAgreementService,
            IQuestionnaireQuestionService questionnaireQuestionService, IQuestionnaireAnswerService questionnaireAnswerService,
            IPostulationService postulationService,
            IScholarshipService scholarshipService)
        {
            _dataTablesService = dataTablesService;
            _questionnaireService = questionnaireService;
            _questionnaireSectionService = questionnaireSectionService;
            _academicAgreementService = academicAgreementService;
            _questionnaireQuestionService = questionnaireQuestionService;
            _questionnaireAnswerService = questionnaireAnswerService;
            _postulationService = postulationService;
            _scholarshipService = scholarshipService;
        }

        [HttpGet("{scholarshipId}/{scholarshipAction}")]
        public async Task<IActionResult> Edit(Guid scholarshipId,string scholarshipAction)
        {
            var scholarship = await _scholarshipService.Get(scholarshipId);
            var hasPostulants = await _scholarshipService.HasPostulants(scholarshipId);
            var questionnaire = await _questionnaireService.GetByScholarshipId(scholarshipId);
            ViewBag.ReturnedAction = scholarshipAction;

            var model = new QuestionnaireViewModel
            {
                Id = questionnaire.Id,
                ScholarshipId = scholarshipId,
                ScholarshipName = scholarship.Name,
                CanEdit = !hasPostulants,
                TargetName = ConstantHelpers.SCHOLARSHIPTARGET.VALUES[scholarship.Target]
            };

            return View(model);
        }

        #region -- Sections --

        [HttpGet("get-secciones/{questionnaireId}/{actionName}")]
        public async Task<IActionResult> GetSections(Guid questionnaireId,string actionName)
        {
            var sections = await _questionnaireSectionService.GetDetailsByQuestionnaireId(questionnaireId);
            var questionnaire = await _questionnaireService.Get(questionnaireId);
            var hasPostulants = await _scholarshipService.HasPostulants(questionnaire.ScholarshipId);

            var model = sections.Select(x => new SectionViewModel
            {
                Action = actionName,
                Id = x.Id,
                Title = x.Title,
                IsStatic = x.IsStatic,
                CanEdit = !hasPostulants,
                Questions = x.QuestionnaireQuestions.Select(y => new QuestionViewModel
                {
                    Id = y.Id,
                    CanEdit = !hasPostulants,
                    Description = y.Description,
                    Type = y.Type,
                    IsStatic = y.IsStatic,
                    Answers = y.QuestionnaireAnswers.Select(z => new AnswerViewModel
                    {
                        Description = z.Description
                    })
                    .ToList()
                })
                .ToList()
            })
            .ToList();

            return PartialView("Partials/_SectionListPartial", model);
        }

        [HttpPost("agregar-seccion")]
        public async Task<IActionResult> NewSection(SectionViewModel model)
        {
            if (await _questionnaireSectionService.AnyByTitle(model.QuestionnaireId.Value, model.Title))
                return BadRequest($"Ya existe una sección ccon el nombre '{model.Title}'");

            await _questionnaireSectionService.Insert(new QuestionnaireSection
            {
                QuestionnaireId = model.QuestionnaireId.Value,
                Title = model.Title.ToUpper(),
                IsStatic = false
            });
            return Ok();
        }

        [HttpPost("eliminar-seccion")]
        public async Task<IActionResult> DeleteSection(Guid id)
        {
            var section = await _questionnaireSectionService.Get(id);
            var questions = await _questionnaireQuestionService.GetAllBySectionId(id);
            var answers = await _questionnaireAnswerService.GetAllBySectionId(id);
            await _questionnaireAnswerService.DeleteRange(answers);
            await _questionnaireQuestionService.DeleteRange(questions);
            await _questionnaireSectionService.Delete(section);
            return Ok();
        }

        #endregion

        #region -- Questions --

        [HttpPost("nueva-pregunta")]
        public async Task<IActionResult> NewQuestion(QuestionViewModel model)
        {
            var questionnaireSection = await _questionnaireSectionService.Get(model.QuestionnaireSectionId.Value);
            if (questionnaireSection == null)
                return BadRequest("Error al encontrar la sección.");

            if (await _questionnaireQuestionService.AnyByDescription(questionnaireSection.Id, model.Description))
                return BadRequest($"Ya existe una pregunta con la descripción '{model.Description}'");

            var question = new QuestionnaireQuestion
            {
                Type = model.Type,
                DescriptionType = ConstantHelpers.INPUT_TYPE.NONE,
                Description = model.Description,
                QuestionnaireSectionId = model.QuestionnaireSectionId.Value,
                QuestionnaireAnswers = model.Answers?.Select(y => new QuestionnaireAnswer
                {
                    Description = y.Description
                }).ToArray()
            };

            if (model.Type == ConstantHelpers.QUESTIONNAIRE.TEXT_QUESTION)
                question.DescriptionType = model.DescriptionType ?? ConstantHelpers.INPUT_TYPE.TEXT;

            await _questionnaireQuestionService.Insert(question);

            return Ok();
        }

        [HttpPost("eliminar-pregunta")]
        public async Task<IActionResult> DeleteQuestion(Guid id)
        {
            var question = await _questionnaireQuestionService.Get(id);
            var answers = await _questionnaireAnswerService.GetAllByQuestionId(id);
            await _questionnaireAnswerService.DeleteRange(answers);
            await _questionnaireQuestionService.Delete(question);
            return Ok();
        }

        [HttpGet("get-pregunta")]
        public async Task<IActionResult> GetQuestion(Guid id)
        {
            var question = await _questionnaireQuestionService.Get(id);
            var answers = await _questionnaireAnswerService.GetAllByQuestionId(id);
            var result = new QuestionViewModel
            {
                Description = question.Description,
                DescriptionType = question.DescriptionType,
                Id = question.Id,
                Type = question.Type,
                Answers = answers is null ? null : answers.Select(x => new AnswerViewModel
                {
                    Description = x.Description
                }).ToArray()
            };

            return Ok(result);
        }

        [HttpPost("actualizar-pregunta")]
        public async Task<IActionResult> UpdateQuestion(QuestionViewModel model)
        {
            var question = await _questionnaireQuestionService.Get(model.Id.Value);

            if (question == null)
                return BadRequest("Error al encontrar la pregunta.");

            if (await _questionnaireQuestionService.AnyByDescription(question.QuestionnaireSectionId, model.Description,model.Id))
                return BadRequest($"Ya existe una pregunta, en la sección seleccionada, con la descripción '{model.Description}'.");

            var answers = await _questionnaireAnswerService.GetAllByQuestionId(model.Id.Value);
            question.Description = model.Description;
            question.Type = model.Type;
            question.DescriptionType = ConstantHelpers.INPUT_TYPE.NONE;

            if (model.Type == ConstantHelpers.QUESTIONNAIRE.TEXT_QUESTION)
                question.DescriptionType = model.DescriptionType ?? ConstantHelpers.INPUT_TYPE.TEXT;

            await _questionnaireAnswerService.DeleteRange(answers);

            if(model.Answers != null)
            {
                question.QuestionnaireAnswers = model.Answers.Select(x => new QuestionnaireAnswer
                {
                    Description = x.Description
                }).ToArray();
            }

            await _questionnaireQuestionService.Update(question);

            return Ok();
        }

        #endregion
    }
}
