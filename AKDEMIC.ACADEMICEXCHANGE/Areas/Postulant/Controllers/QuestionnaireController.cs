using AKDEMIC.ACADEMICEXCHANGE.Areas.Postulant.Models.Questionnaire;
using AKDEMIC.ACADEMICEXCHANGE.Controllers;
using AKDEMIC.ACADEMICEXCHANGE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.AcademicExchange;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.AcademicExchange.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Postulant.Controllers
{
    [Route("postulante/formulario")]
    [Area("Postulant")]
    [Authorize]
    [DisableRequestSizeLimit]
    public class QuestionnaireController : BaseController
    {
        private readonly IQuestionnaireService _questionnaireService;
        private readonly IQuestionnaireQuestionService _questionnaireQuestionService;
        private readonly IQuestionnaireSectionService _questionnaireSectionService;
        private readonly IQuestionnaireAnswerByUserService _questionnaireAnswerByUserService;
        private readonly IAcademicAgreementService _academicAgreementService;
        private readonly IPostulationService _postulationService;
        private readonly IScholarshipService _scholarshipService;
        private readonly IPostulationFileService _postulationFileService;
        private readonly IStudentService _studentService;
        private readonly IConfigurationService _configurationService;
        private readonly IAcademicSummariesService _academicSummariesService;

        public QuestionnaireController(
            UserManager<ApplicationUser> userManager,
            IConfigurationService configurationService,
            IAcademicSummariesService academicSummariesService,
            IQuestionnaireService questionnaireService,
            IQuestionnaireSectionService questionnaireSectionService,
            IAcademicAgreementService academicAgreementService,
            IQuestionnaireAnswerByUserService questionnaireAnswerByUserService,
            IPostulationService postulationService,
            IQuestionnaireQuestionService questionnaireQuestonService,
            IScholarshipService scholarshipService,
            ICloudStorageService cloudStorageService,
            IPostulationFileService postulationFileService,
            IStudentService studentService) : base(userManager,cloudStorageService)
        {
            _questionnaireQuestionService = questionnaireQuestonService;
            _academicSummariesService = academicSummariesService;
            _configurationService = configurationService;
            _questionnaireService = questionnaireService;
            _questionnaireSectionService = questionnaireSectionService;
            _academicAgreementService = academicAgreementService;
            _questionnaireAnswerByUserService = questionnaireAnswerByUserService;
            _postulationService = postulationService;
            _scholarshipService = scholarshipService;
            _postulationFileService = postulationFileService;
            _studentService = studentService;
        }

        [HttpGet("{scholarshipId}")]
        public async Task<IActionResult> Index(Guid scholarshipId)
        {
            var scholarship = await _scholarshipService.Get(scholarshipId);
            if(scholarship.Target != ConstantHelpers.SCHOLARSHIPTARGET.ADMINISTRATIVE)
            {
                var target = ConstantHelpers.SCHOLARSHIPTARGET.VALUES[scholarship.Target];
                if (!User.IsInRole(target)) return View("AccessDenied");
            }
            else
            {
                if(User.IsInRole(ConstantHelpers.ROLES.STUDENTS) || User.IsInRole(ConstantHelpers.ROLES.TEACHERS))
                    return View("AccessDenied");
            }

            var userId = _userManager.GetUserId(User);
            var questionnaire = await _questionnaireService.GetByScholarshipId(scholarshipId);
            var postulation = await _postulationService.GetByUserIdAndScholarshipId(scholarshipId, userId);

            ViewBag.HasPostulated = postulation is null ? false : true;
            ViewBag.IsCompleted = postulation is null ? false : postulation.IsCompleted;
            ViewBag.IsObserved = postulation != null ? ((postulation.State == ConstantHelpers.SCHOLARSHIP.POSTULATION.States.OBSERVED && postulation.CanEdit) ? true : false):false;
            ViewBag.ScholarshipId = scholarshipId;
            ViewBag.QuestionnaireId = questionnaire.Id;
            return View();
        }

        [HttpGet("get/{scholarshipId}")]
        public async Task<IActionResult> Get(Guid scholarshipId)
        {
            var user = await _userManager.GetUserAsync(User);
            var postulation = await _postulationService.GetByUserIdAndScholarshipId(scholarshipId, user.Id);

            if(postulation is null)
            {
                var questionnaire = await _questionnaireService.GetByScholarshipId(scholarshipId);
                var sections = await _questionnaireSectionService.GetDetailsByQuestionnaireId(questionnaire.Id);
                var model = sections
                    .Select(x => new SectionViewModel
                    {
                        Id = x.Id,
                        Title = x.Title,
                        QuestionnaireId = x.QuestionnaireId,
                        Questions = x.QuestionnaireQuestions.Select(y => new QuestionViewModel
                        {
                            Id = y.Id,
                            Description = y.Description,
                            DescriptionType = y.DescriptionType,
                            Type = y.Type,
                            DefaultTextValue = QuestionnaireHelper.GetQuestionDefaultValue(_configurationService, _studentService, _academicSummariesService, user, x.Title, y.Description),
                            QuestionnaireSectionId = y.QuestionnaireSectionId,
                            Answers = y.QuestionnaireAnswers.Select(z => new AnswerViewModel
                            {
                                Id = z.Id,
                                Description = z.Description
                            })
                            .ToList()
                        })
                       .ToList()
                    })
                   .ToList();

                return PartialView("Partials/_Questionnaire", model);
            }
            else
            {
                var questionnarieByUser = await _postulationService.GetQuestionnaireByPostulationId(postulation.Id);

                var questionnaireResolution = new QuestionnaireResolutionViewModel
                {
                    IsObserved = (postulation.State == ConstantHelpers.SCHOLARSHIP.POSTULATION.States.OBSERVED && postulation.CanEdit),
                    QuestionnaireId = questionnarieByUser.Questionnaire.Id,
                    Sections = questionnarieByUser.Questionnaire.QuestionnaireSections
                                                .Select(y => new SectionResolutionViewModel
                                                {
                                                    Id = y.Id,
                                                    Title = y.Title,
                                                    Questions = y.QuestionnaireQuestions
                                                        .Select(z => new QuestionResolutionViewModel
                                                        {
                                                            Id = z.Id,
                                                            Description = z.Description,
                                                            Type = z.Type,
                                                            Disabled = !string.IsNullOrEmpty(QuestionnaireHelper.GetQuestionDefaultValue(_configurationService,_studentService, _academicSummariesService,user,y.Title,z.Description)),
                                                            Response = z.QuestionnaireAnswerByUsers
                                                                       .Where(a => a.PostulationId == questionnarieByUser.Id)
                                                                       .Select(a => a.AnswerDescription).FirstOrDefault(),
                                                            Answers = z.QuestionnaireAnswers
                                                                        .Select(a => new AnswerResolutionViewModel
                                                                        {
                                                                            Id = a.Id,
                                                                            Description = a.Description,
                                                                            Selected = a.QuestionnaireAnswerByUsers
                                                                                        .Where(au => au.QuestionnaireAnswerId == a.Id && au.PostulationId == questionnarieByUser.Id)
                                                                                        .FirstOrDefault() == null ? false : true
                                                                        }).ToList()
                                                        }).ToList()
                                                }).ToList()
                };

                if (questionnaireResolution == null) return PartialView();

                return PartialView("Partials/_QuestionnaireAnswers", questionnaireResolution);
            }
        }

        [HttpPost("enviar")]
        public async Task<IActionResult> SendAnswers(QuestionnaireResolutionViewModel model)
        {
            var userId = _userManager.GetUserId(User);
            var questionnaire = await _questionnaireService.Get(model.QuestionnaireId);
            var user = await _userManager.GetUserAsync(User);

            bool wasAnsweredByuser = await _postulationService.WasAnsweredByuser(model.QuestionnaireId, userId);

            if (wasAnsweredByuser) return BadRequest("El formulario ya fue enviado con anterioridad");

            var postulation = new Postulation
            {
                QuestionnaireId = model.QuestionnaireId,
                UserId = userId,
                ScholarshipId = questionnaire.ScholarshipId
            };

            var questionnaireByUserId = await _postulationService.InsertAndReturnId(postulation);

            var answers = new List<QuestionnaireAnswerByUser>();

            foreach (var item in model.Sections)
            {
                foreach (var question in item.Questions)
                {
                    var getqueston = await _questionnaireQuestionService.Get(question.Id);
                    var section = await _questionnaireSectionService.Get(item.Id);

                    var textdefault = QuestionnaireHelper.GetQuestionDefaultValue(_configurationService, _studentService, _academicSummariesService, user, section.Title, getqueston.Description);

                    if (question.Type == ConstantHelpers.QUESTIONNAIRE.TEXT_QUESTION)
                    {
                        var answerUser = new QuestionnaireAnswerByUser
                        {
                            AnswerDescription = string.IsNullOrEmpty(textdefault) ? question.Description : textdefault,
                            QuestionnaireQuestionId = question.Id,
                            PostulationId = questionnaireByUserId,
                        };
                        answers.Add(answerUser);
                    }
                    else if (question.Type == ConstantHelpers.QUESTIONNAIRE.ESCALE_SELECTION_QUESTION)
                    {
                        if (question.Description != null)
                        {
                            var answerUser = new QuestionnaireAnswerByUser
                            {
                                AnswerDescription = question.Description ?? "",
                                QuestionnaireQuestionId = question.Id,
                                PostulationId = questionnaireByUserId
                            };
                            answers.Add(answerUser);

                        }
                    }
                    else
                    {
                        if (question.Selection != null)
                        {
                            foreach (var selection in question.Selection)
                            {
                                var answerUser = new QuestionnaireAnswerByUser
                                {
                                    QuestionnaireQuestionId = question.Id,
                                    QuestionnaireAnswerId = selection,
                                    PostulationId = questionnaireByUserId
                                };
                                answers.Add(answerUser);
                            }
                        }
                    }
                }
            }

            await _questionnaireAnswerByUserService.InsertRange(answers);

            return Ok();
        }

        [HttpPost("actualizar-formulario")]
        public async Task<IActionResult> UpdateQuestionnaire(QuestionnaireResolutionViewModel model)
        {
            var userId = _userManager.GetUserId(User);
            var questionnaire = await _questionnaireService.Get(model.QuestionnaireId);
            var user = await _userManager.GetUserAsync(User);
            var postulation = await _postulationService.GetByUserIdAndQuestionnaireId(userId, model.QuestionnaireId);
            if (postulation is null) return BadRequest("Error al encontrar la ficha de postulación");

            var answers = new List<QuestionnaireAnswerByUser>();

            foreach (var item in model.Sections)
            {
                foreach (var question in item.Questions)
                {
                    var getqueston = await _questionnaireQuestionService.Get(question.Id);
                    var section = await _questionnaireSectionService.Get(item.Id);

                    var textdefault = QuestionnaireHelper.GetQuestionDefaultValue(_configurationService, _studentService, _academicSummariesService, user, section.Title, getqueston.Description);

                    if (question.Type == ConstantHelpers.QUESTIONNAIRE.TEXT_QUESTION)
                    {
                        var answerUser = new QuestionnaireAnswerByUser
                        {
                            AnswerDescription = string.IsNullOrEmpty(textdefault) ? question.Description : textdefault,
                            QuestionnaireQuestionId = question.Id,
                            PostulationId = postulation.Id,
                        };
                        answers.Add(answerUser);
                    }
                    else if (question.Type == ConstantHelpers.QUESTIONNAIRE.ESCALE_SELECTION_QUESTION)
                    {
                        if (question.Description != null)
                        {
                            var answerUser = new QuestionnaireAnswerByUser
                            {
                                AnswerDescription = question.Description ?? "",
                                QuestionnaireQuestionId = question.Id,
                                PostulationId = postulation.Id
                            };
                            answers.Add(answerUser);

                        }
                    }
                    else
                    {
                        if (question.Selection != null)
                        {
                            foreach (var selection in question.Selection)
                            {
                                var answerUser = new QuestionnaireAnswerByUser
                                {
                                    QuestionnaireQuestionId = question.Id,
                                    QuestionnaireAnswerId = selection,
                                    PostulationId = postulation.Id
                                };
                                answers.Add(answerUser);
                            }
                        }
                    }
                }
            }

            postulation.CanEdit = false;
            postulation.HasUserResponse = true;
            var oldAnswers = await _questionnaireAnswerByUserService.GetAllByPostulationId(postulation.Id);
            await _questionnaireAnswerByUserService.DeleteRange(oldAnswers);
            await _questionnaireAnswerByUserService.InsertRange(answers);
            await _postulationService.Update(postulation);
            return Ok();
        }

        [HttpPost("enviar-archivos")]
        public async Task<IActionResult> SendRequirements(ScholarshipViewModel model)
        {
            var userId = _userManager.GetUserId(User);
            var postulation = await _postulationService.GetByUserIdAndScholarshipId(model.ScholarshipId, userId);
            var files = new List<PostulationFile>();

            foreach (var file in model.Files)
            {
                int MaxContentLength = 1024 * 1024 * 50; //Max 50 MB file
                if (file.File.FileWrapper.Length > MaxContentLength)
                    return BadRequest("El tamaño del archivo no puede ser mayor a 50MB.");

                var extension = Path.GetExtension(file.Name).ToLower();
                var url = await _cloudStorageService.UploadFile(file.File.FileWrapper.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.SCHOLARSHIPS_FILES,
                    extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ACADEMIC_EXCHANGE);

                files.Add(new PostulationFile
                {
                    UrlFile = url
                });
            }

            postulation.PostulationFiles = files;
            postulation.IsCompleted = true;
            postulation.CreatedAt = DateTime.UtcNow;
            await _postulationService.Update(postulation);

            return Ok();
        }

        [HttpPost("actualizar-archivos")]
        public async Task<IActionResult> UpdateRequirements(ScholarshipViewModel model)
        {
            var userId = _userManager.GetUserId(User);
            var postulation = await _postulationService.GetByUserIdAndScholarshipId(model.ScholarshipId, userId);
            if (postulation is null) return BadRequest("Error al encontrar la postulación enviada con anterioridad.");

            var files = await _postulationFileService.GetAllByPostulationId(postulation.Id);

            foreach (var file in model.Files)
            {
                switch (file.ToDo)
                {
                    case 1:
                        var extension = Path.GetExtension(file.Name).ToLower();
                        var url = await _cloudStorageService.UploadFile(file.File.FileWrapper.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.SCHOLARSHIPS_FILES, 
                            extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ACADEMIC_EXCHANGE);

                        await _postulationFileService.Insert(new PostulationFile
                        {
                            PostulationId = postulation.Id,
                            UrlFile = url
                        });

                        break;

                    case 3:
                        var deleteFile = await _postulationFileService.Get(file.Id.Value);
                        await _postulationFileService.Delete(deleteFile);
                        break;

                    default:
                        break;
                }
            }

            return Ok();
        }

        [HttpGet("get-archivos")]
        public async Task<IActionResult> GetRequirements(Guid scholarshipId)
        {
            var userId = _userManager.GetUserId(User);
            var postulation = await _postulationService.GetByUserIdAndScholarshipId(scholarshipId, userId);
            var files = await _postulationFileService.GetAllByPostulationId(postulation.Id);
            var result = files.Select(x => new
            {
                x.Id,
                x.UrlFile
            }).ToArray();

            return Ok(result);
        }
    }
}
