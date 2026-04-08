using AKDEMIC.ACADEMICEXCHANGE.Helpers;
using AKDEMIC.ACADEMICEXCHANGE.ViewModels.ScholarshipViewModels;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.AcademicExchange;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.AcademicExchange.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AKDEMIC.ACADEMICEXCHANGE.Controllers
{
    [AllowAnonymous]
    [Route("publicaciones")]
    [DisableRequestSizeLimit]
    public class PublicationController : BaseController
    {
        private readonly IQuestionnaireSectionService _questionnaireSectionService;
        private readonly IScholarshipFileService _scholarshipFileService;
        private readonly IScholarshipService _scholarshipService;
        private readonly IQuestionnaireQuestionService _questionnaireQuestionService;
        private readonly IQuestionnaireService _questionnaireService;
        private readonly IQuestionnaireAnswerByUserService _questionnaireAnswerByUserService;
        private readonly IPostulationService _postulationService;
        private readonly ICareerService _careerService;
        private readonly ITermService _termService;

        public PublicationController(UserManager<ApplicationUser> userManager, ICloudStorageService cloudStorageService,
            IQuestionnaireService questionnaireService,
            IQuestionnaireSectionService questionnaireSectionService,
            IScholarshipFileService scholarshipFileService,
            IScholarshipService scholarshipService,
            IQuestionnaireQuestionService questionnaireQuestionService,
            IPostulationService postulationService,
            ICareerService careerService,
            ITermService termService,
            IQuestionnaireAnswerByUserService questionnaireAnswerByUserService) : base(userManager, cloudStorageService)
        {
            _questionnaireService = questionnaireService;
            _questionnaireSectionService = questionnaireSectionService;
            _scholarshipFileService = scholarshipFileService;
            _scholarshipService = scholarshipService;
            _questionnaireQuestionService = questionnaireQuestionService;
            _postulationService = postulationService;
            _careerService = careerService;
            _questionnaireAnswerByUserService = questionnaireAnswerByUserService;
            _termService = termService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("")]
        public IActionResult Guest()
        {
            return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetGuest(int? page)
        {
            if (page == null)
                page = 0;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("es-ES");
            ViewBag.Page = page;

            var list = await _scholarshipService.GetAll();

            ViewBag.Total = list.Count();
            //ViewBag.Total = await _context.CulturalActivities.Where(x => x.Date > DateTime.UtcNow.ToDefaultTimeZone()).CountAsync();

            List<ScholarshipViewModel> viewModel = list
                .Select(x => new ScholarshipViewModel
                {
                    Id = x.Id,
                    StartDate = x.StartDate.ToLocalDateFormat(),
                    EndDate = x.EndDate.ToLocalDateFormat(),
                    Name = x.Name,
                    Term = (_termService.Get(x.TermId).Result).Name,
                    Requirements = x.Requirements,
                    Target = ConstantHelpers.SCHOLARSHIPTARGET.VALUES[x.Target],
                    UrlBanner = x.BannerUrl
                }).Skip(5 * page.Value).Take(5).ToList();
            return PartialView(viewModel);
            //await _publicationService.Get
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetGuestPublications(Guid id)
        {
            var entity = await _scholarshipService.Get(id);
            var files = await _scholarshipFileService.GetAllByScholarshipId(id);
            var model = new ScholarshipViewModel
            {
                Id = entity.Id,
                EndDate = entity.EndDate.ToLocalDateFormat(),
                StartDate = entity.StartDate.ToLocalDateFormat(),
                Name = entity.Name,
                Term = (_termService.Get(entity.TermId).Result).Name,
                Programs = ConstantHelpers.PROGRAMS.VALUES[entity.Program],
                UrlBanner = entity.BannerUrl,
                Requirements = entity.Requirements,
                Target = ConstantHelpers.SCHOLARSHIPTARGET.VALUES[entity.Target],
                Files = files.Select(x => new ScholarshipFileViewModel
                {
                    Id = x.Id,
                    Name = x.Name,
                    UrlFile = x.UrlFile
                }).ToList()
            };

            return View("GuestPublications", model);
        }

        [HttpGet("formulario/{id}/preguntas")]
        public async Task<IActionResult> GetQuestionnaries(Guid id)
        {
            var questionnarie = await _questionnaireSectionService.GetQuestionnaireDetailsByAcademicAgreementId(id);

            var model = questionnarie.Select(x => new SectionVm
            {
                Id = x.Id,
                QuestionnaireId = x.QuestionnaireId,
                Title = x.Title,
                Questions = x.QuestionnaireQuestions.Select(y => new QuestionVm
                {
                    Description = y.Description,
                    DescriptionType = y.DescriptionType,
                    Id = y.Id,
                    Type = y.Type,
                    QuestionnaireSectionId = y.QuestionnaireSectionId,
                    Answers = y.QuestionnaireAnswers.Select(z => new AnswersVm
                    {
                        Id = z.Id,
                        Description = z.Description
                    }).ToList()
                }).ToList(),
            }).ToList();

            return PartialView("_Questionaries", model);
        }

        [HttpGet("responder/{scholarshipId}")]
        public async Task<IActionResult> RespondQuestionnaire(Guid scholarshipId)
        {
            var scholarship = await _scholarshipService.Get(scholarshipId);
            var questionnaire = await _questionnaireService.GetByScholarshipId(scholarshipId);

            var model = new RespondQuestionnaireViewModel
            {
                QuestionnaireId = questionnaire.Id,
                ScholarshipId = scholarship.Id,
                ScholarshipName = scholarship.Name
            };

            return View(model);
        }

        [HttpGet("get-requisitos")]
        public async Task<IActionResult> GetRequirements(Guid scholarshipId)
        {
            var files = await _scholarshipFileService.GetAllByScholarshipId(scholarshipId);
            return Ok(files);
        }

        [HttpPost("enviar-cuestionario")]
        public async Task<IActionResult> SendAnswers(QuestionnaireResolutionViewModel model)
        {
            var scholarship = await _scholarshipService.Get(model.ScholarshipId);

            var postulation = new Postulation
            {
                QuestionnaireId = model.QuestionnaireId,
                ScholarshipId = scholarship.Id
            };

            var postulationInformation = new PostulationInformation();

            await _postulationService.Add(postulation);

            var questionnaireQuestionDNI = new QuestionnaireQuestion();
            var questionnaireQuestionNAME = new QuestionnaireQuestion();
            var questionnaireQuestionLASTNAME = new QuestionnaireQuestion();
            var questionnaireQuestionEMAIL = new QuestionnaireQuestion();
            var questionnaireQuestionCAREERAPPLY = new QuestionnaireQuestion();

            if (scholarship.Target == ConstantHelpers.SCHOLARSHIPTARGET.STUDENT)
            {
                questionnaireQuestionDNI = await _questionnaireQuestionService.GetByDescriptionAndSectionTitle(ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.PERSONAL_INFORMATION_SECTION.DNI, ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.SECTIONS.PERSONAL_INFORMATION, model.ScholarshipId);
                questionnaireQuestionNAME = await _questionnaireQuestionService.GetByDescriptionAndSectionTitle(ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.PERSONAL_INFORMATION_SECTION.NAMES, ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.SECTIONS.PERSONAL_INFORMATION, model.ScholarshipId);
                questionnaireQuestionLASTNAME = await _questionnaireQuestionService.GetByDescriptionAndSectionTitle(ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.PERSONAL_INFORMATION_SECTION.SURNAMES, ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.SECTIONS.PERSONAL_INFORMATION, model.ScholarshipId);
                questionnaireQuestionEMAIL = await _questionnaireQuestionService.GetByDescriptionAndSectionTitle(ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.PERSONAL_INFORMATION_SECTION.EMAIL, ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.SECTIONS.PERSONAL_INFORMATION, model.ScholarshipId);
                questionnaireQuestionCAREERAPPLY = await _questionnaireQuestionService.GetByDescriptionAndSectionTitle(ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.ACADEMIC_DATA_SECTION.CAREER_APPLY, ConstantHelpers.QUESTIONNAIRE.QUESTIONS.STUDENT.SECTIONS.ACADEMIC_DATA, model.ScholarshipId);
            }

            if (scholarship.Target == ConstantHelpers.SCHOLARSHIPTARGET.ADMINISTRATIVE || scholarship.Target == ConstantHelpers.SCHOLARSHIPTARGET.TEACHER)
            {
                questionnaireQuestionDNI = await _questionnaireQuestionService.GetByDescriptionAndSectionTitle(ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.PERSONAL_INFORMATION_SECTION.DNI, ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.SECTIONS.PERSONAL_INFORMATION, model.ScholarshipId);
                questionnaireQuestionNAME = await _questionnaireQuestionService.GetByDescriptionAndSectionTitle(ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.PERSONAL_INFORMATION_SECTION.NAMES, ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.SECTIONS.PERSONAL_INFORMATION, model.ScholarshipId);
                questionnaireQuestionLASTNAME = await _questionnaireQuestionService.GetByDescriptionAndSectionTitle(ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.PERSONAL_INFORMATION_SECTION.SURNAMES, ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.SECTIONS.PERSONAL_INFORMATION, model.ScholarshipId);
                questionnaireQuestionEMAIL = await _questionnaireQuestionService.GetByDescriptionAndSectionTitle(ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.PERSONAL_INFORMATION_SECTION.EMAIL, ConstantHelpers.QUESTIONNAIRE.QUESTIONS.TEACHER_ADMINISTRATIVE.SECTIONS.PERSONAL_INFORMATION, model.ScholarshipId);
            }

            var answers = new List<QuestionnaireAnswerByUser>();
            foreach (var item in model.Sections)
            {
                foreach (var question in item.Questions)
                {

                    if (question.Id == questionnaireQuestionDNI.Id)
                        postulationInformation.DNI = question.Description;

                    if (question.Id == questionnaireQuestionEMAIL.Id)
                        postulationInformation.Email = question.Description;

                    if (question.Id == questionnaireQuestionNAME.Id)
                        postulationInformation.FullName = question.Description;

                    if (question.Id == questionnaireQuestionLASTNAME.Id)
                        postulationInformation.FullName += $" {question.Description}";

                    if (scholarship.Target == ConstantHelpers.SCHOLARSHIPTARGET.STUDENT && question.Id == questionnaireQuestionCAREERAPPLY.Id)
                    {
                        postulationInformation.CareerApplyId = Guid.Parse(question.Description);
                        var careerApply = await _careerService.Get(postulationInformation.CareerApplyId.Value);
                        question.Description = careerApply.Name;
                    }

                    if (question.Type == ConstantHelpers.QUESTIONNAIRE.TEXT_QUESTION)
                    {
                        var answerUser = new QuestionnaireAnswerByUser
                        {
                            AnswerDescription = question.Description ?? "",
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

            postulation.PostulationInformation = postulationInformation;
            postulation.PostulationFiles = files;
            postulation.IsCompleted = true;
            postulation.CreatedAt = DateTime.UtcNow;
            await _postulationService.Insert(postulation);
            await _questionnaireAnswerByUserService.InsertRange(answers);

            return Ok();
        }
    }
}