using AKDEMIC.INSTITUTIONALWELFARE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.InstitutionalWelfareSurveyViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using AKDEMIC.ENTITIES.Models.InstitutionalWelfare;
using System.Collections.Generic;
using AKDEMIC.CORE.Structs;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.CodeAnalysis.CSharp;
using static AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.InstittutionalRecordReportViewModels.InstitutionalRecordReportViewModel;
using System.IO;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Hosting;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.Extensions.Options;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Interfaces;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin/ficha-evaluacion")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE + "," + ConstantHelpers.ROLES.ADMIN_SOCIAL_WORKER)]
    public class InstitutionalWelfareSurveyController : BaseController
    {
        private readonly IConverter _dinkConverter;
        private readonly IStudentService _studentService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;

        //private readonly IQuestionnaireService _questionnaireService;
        private readonly IInstitutionalWelfareRecordService _recordService;
        private readonly IInstitutionalWelfareSectionService _recordSectionService;
        private readonly IInstitutionalWelfareQuestionService _recordQuestionService;
        private readonly IInstitutionalWelfareAnswerService _recordAnswerService;
        private readonly IInstitutionalRecordCategorizationByStudentService _institutionalRecordCategorizationByStudentService;
        private readonly IInstitutionalWelfareAnswerByStudentService _recordAnswerByStudentService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly ISelect2Service _select2Service;

        private readonly ITermService _termService;
        private readonly ICategorizationLevelService _categorizationLevelService;
        private readonly ICategorizationLevelHeaderService _categorizationLevelHeaderService;

        private readonly ICafeteriaStudentManagmentRepository _cafeteriaStudentManagmentRepository;
        public InstitutionalWelfareSurveyController(
            IStudentService studentService,
            ISelect2Service select2Service,
            IDataTablesService dataTablesService,
            ITermService termService,
            ICategorizationLevelService categorizationLevelService,
            ICategorizationLevelHeaderService categorizationLevelHeaderService,
            IInstitutionalWelfareRecordService recordService,
            IWebHostEnvironment hostingEnvironment,
            IInstitutionalWelfareSectionService recordSectionService,
            IInstitutionalWelfareQuestionService recordQuestionService,
            IInstitutionalWelfareAnswerService recordAnswerService, IViewRenderService viewRenderService,
            IConverter dinkConverter,
            AkdemicContext context,
            IInstitutionalRecordCategorizationByStudentService institutionalRecordCategorizationByStudentService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IInstitutionalWelfareAnswerByStudentService recordAnswerByStudentService,
            ICafeteriaStudentManagmentRepository cafeteriaStudentManagmentRepository
            ) : base(context, dataTablesService)
        {
            _studentService = studentService;
            _select2Service = select2Service;
            _termService = termService;
            _categorizationLevelService = categorizationLevelService;
            _categorizationLevelHeaderService = categorizationLevelHeaderService;
            _recordService = recordService;
            _recordSectionService = recordSectionService;
            _recordQuestionService = recordQuestionService;
            _recordAnswerService = recordAnswerService;
            _institutionalRecordCategorizationByStudentService = institutionalRecordCategorizationByStudentService;
            _recordAnswerByStudentService = recordAnswerByStudentService;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
            _storageCredentials = storageCredentials;
            _cafeteriaStudentManagmentRepository = cafeteriaStudentManagmentRepository;
        }

        #region -- Ficha de evaluacion socioeconomica --

        /// <summary>
        /// Obtiene la página inicial de la ficha de evaluacion
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene el detalle registro de la encuesta
        /// </summary>
        /// <param name="id">Identificador del registro de la encuesta</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var questionnaire = await _recordService.Get(id);

            var model = new QuestionnaireViewModel
            {
                Id = questionnaire.Id,
                CanEdit = questionnaire.IsActive,
                TargetName = questionnaire.Name,
                CategorizationLevelHeaderId = questionnaire.CategorizationLevelHeaderId
            };

            return View(model);
        }

        /// <summary>
        /// Edita el detalle registro de la encuesta
        /// </summary>
        /// <param name="model">Modelo que contiene el registro de la encuesta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar/{id}")]
        public async Task<IActionResult> EditRecord(QuestionnaireViewModel model)
        {
            var currentTerm = await _termService.GetActiveTerm();
            var record = await _recordService.Get(model.Id);
            if (await _recordService.ExistRecordWithTerm(currentTerm.Id))
            {
                if (model.CanEdit)
                {
                    return BadRequest($"Ya se evaluó una ficha de evaluación activa para el periodo actual");
                }
                else
                {

                    if (await _recordService.HaveAnswerStudents(record.Id))
                    {
                        return BadRequest($"La ficha de evaluación ya no puede editarse");
                    }
                    else
                    {
                        record.Name = model.TargetName;
                        record.CategorizationLevelHeaderId = model.CategorizationLevelHeaderId;
                        await _recordService.Update(record);
                        return Ok();
                    }
                }
            }
            else
            {
                if (model.CanEdit)
                {
                    var list = await _recordService.GetAll();
                    foreach (var item in list)
                    {
                        item.IsActive = false;
                    }
                }
                record.IsActive = model.CanEdit;
                record.Name = model.TargetName;
                record.CategorizationLevelHeaderId = model.CategorizationLevelHeaderId;
                await _recordService.Update(record);

                return Ok();
            }
        }

        /// <summary>
        /// Obtiene una lista de los registros de las encuestas de bienestar
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetRecords(string search)
        {
            var sentparameters = _dataTablesService.GetSentParameters();
            var result = await _recordService.GetInstitutionalWelfareRecordDatatable(sentparameters, search);
            return Ok(result);
        }

        /// <summary>
        /// Crea un nuevo registro de la encuesta de bienestar
        /// </summary>
        /// <param name="model">Modelo contiene el registro de la encuesta de bienestar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> CreateRecord(RecordViewModel model)
        {

            var currentTerm = await _termService.GetActiveTerm();
            var insert = new InstitutionalWelfareRecord()
            {
                IsActive = await _recordService.ExistRecordWithTerm(currentTerm.Id) ? false : true,
                Name = model.Name,
                CategorizationLevelHeaderId = model.CategorizationLevelHeaderId
            };

            await _recordService.Insert(insert);
            return Ok(insert.Id);
        }

        /// <summary>
        /// Elimina la ficha del registro de la encuesta de bienestar
        /// </summary>
        /// <param name="id">Identificador del registro de la encuesta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar-ficha/{id}")]
        public async Task<IActionResult> DeleteRecord(Guid id)
        {
            var record = await _recordService.Get(id);
            if (await _recordService.HaveAnswerStudents(record.Id))
            {
                return BadRequest($"No se puede eliminar, existe data relacionada");
            }
            var sections = await _recordSectionService.GetDetailsByRecordId(id);
            var questions = await _recordQuestionService.GetAllBySectionId(id);
            var answers = await _recordAnswerService.GetAllBySectionId(id);
            await _recordAnswerService.DeleteRange(answers);
            await _recordQuestionService.DeleteRange(questions);
            await _recordSectionService.DeleteRange(sections);
            await _recordService.Delete(record);
            return Ok();
        }

        /// <summary>
        /// Obtiene la vista de listado de estudiantes del registro de la encuesta de bienestar
        /// </summary>
        /// <param name="recordId">Identificador del registro de la encuesta</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{recordId}/listados-de-estudiantes")]
        public IActionResult StudentListDetail(Guid recordId)
        {
            return View(recordId);
        }

        /// <summary>
        /// Obtiene el listado de estudiante y el detalle para el registro de la encuesta, por estudiante y periodo académico
        /// </summary>
        /// <param name="recordId">Identificador del registro de la encuesta para bienestar</param>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{recordId}/{studentId}/{termId}/listados-de-estudiantes/detalle")]
        public async Task<IActionResult> StudentListDetailScore(Guid recordId, Guid studentId, Guid termId)
        {
            ViewData.Add("RecordId", recordId);
            var sections = await _recordSectionService.GetDetailsByRecordId(recordId);
            var questionnaire = await _recordService.Get(recordId);

            var model = sections.Select(x => new SectionViewModel
            {
                Id = x.Id,
                Title = x.Title,
                MaxScore = x.MaxScore,
                CanEdit = questionnaire.IsActive,
                Questions = x.InstitutionalWelfareQuestions.Select(y => new QuestionViewModel
                {
                    Id = y.Id,
                    CanEdit = questionnaire.IsActive,
                    Description = y.Description,
                    Type = y.Type,
                    Score = y.Score,
                    AnswerDirectly = _context.InstitutionalWelfareAnswerByStudents.Where(
                            o => o.InstitutionalWelfareQuestionId == y.Id && o.StudentId == studentId && o.TermId == termId).FirstOrDefault() != null ?
                             _context.InstitutionalWelfareAnswerByStudents.Where(
                            o => o.InstitutionalWelfareQuestionId == y.Id && o.StudentId == studentId && o.TermId == termId).FirstOrDefault().AnswerDescription : null,
                    Answers = y.InstitutionalWelfareAnswers.Select(z => new AnswerViewModel
                    {
                        Id = z.Id,
                        Score = z.Score,
                        Description = z.Description,
                        SelectedAnswer = y.Type == ConstantHelpers.QUESTIONNAIRE.TEXT_QUESTION ? null : _context.InstitutionalWelfareAnswerByStudents.Where(
                            o => o.InstitutionalWelfareAnswerId == z.Id && o.StudentId == studentId && o.TermId == termId).FirstOrDefault() != null ?
                             _context.InstitutionalWelfareAnswerByStudents.Where(
                            o => o.InstitutionalWelfareAnswerId == z.Id && o.StudentId == studentId && o.TermId == termId).FirstOrDefault().InstitutionalWelfareAnswerId : null
                    })
                    .ToList()
                })
                .ToList()
            })
            .ToList();
            return View(model);
        }

        /// <summary>
        /// Obtiene la vista de calificacion de los estudiantes
        /// </summary>
        /// <param name="recordId">Identificador de la encuesta de bienestar</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{recordId}/calificacion-estudiantes")]
        public IActionResult StudentListCalification(Guid recordId)
        {
            return View(recordId);
        }

        /// <summary>
        /// Obtiene la calificacion segun encuesta, estudiante y periodo académico
        /// </summary>
        /// <param name="recordId">Identificador de la encuesta</param>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{recordId}/{studentId}/{termId}/calificacion")]
        public async Task<IActionResult> Calification(Guid recordId, Guid studentId, Guid termId)
        {
            ViewData.Add("RecordId", recordId);
            ViewData.Add("StudentId", studentId);
            var list = await _recordService.StudentTextAnswersByRecord(recordId, studentId, termId);
            return View(list);
        }
        #endregion

        #region -- Sections --
        /// <summary>
        /// Obtiene las secciones de la encuesta especificada
        /// </summary>
        /// <param name="recordId">Identificador de la encuesta de bienestar</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("get-secciones/{recordId}")]
        public async Task<IActionResult> GetSections(Guid recordId)
        {
            var sections = await _recordSectionService.GetDetailsByRecordId(recordId);
            var questionnaire = await _recordService.Get(recordId);

            var model = sections.Select(x => new SectionViewModel
            {
                Id = x.Id,
                Title = x.Title,
                MaxScore = x.MaxScore,
                CanEdit = questionnaire.IsActive,
                Questions = x.InstitutionalWelfareQuestions.Select(y => new QuestionViewModel
                {
                    Id = y.Id,
                    CanEdit = questionnaire.IsActive,
                    Description = y.Description,
                    Type = y.Type,
                    Score = y.Score,
                    Answers = y.InstitutionalWelfareAnswers.Select(z => new AnswerViewModel
                    {
                        Id = z.Id,
                        Score = z.Score,
                        Description = z.Description
                    })
                    .ToList()
                })
                .ToList()
            })
            .ToList();
            return PartialView("Partials/_SectionListPartial", model);
        }

        /// <summary>
        /// Agrega una nueva seccion para la encuesta
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros de la seccion</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("agregar-seccion")]
        public async Task<IActionResult> NewSection(SectionViewModel model)
        {
            if (await _recordService.HaveAnswerStudents(model.RecordId.Value))
            {
                return BadRequest($"La ficha de evaluación ya no puede editarse");
            }
            if (await _recordSectionService.AnyByTitle(model.RecordId.Value, model.Title))
                return BadRequest($"Ya existe una sección con el nombre '{model.Title}'");


            await _recordSectionService.Insert(new InstitutionalWelfareSection
            {
                InstitutionalWelfareRecordId = model.RecordId.Value,
                Title = model.Title.ToUpper(),
                MaxScore = model.MaxScore
            });
            return Ok();
        }

        /// <summary>
        /// Obtiene la sección del registro de la encuesta de bienestar
        /// </summary>
        /// <param name="id">Identificador de la sección</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("get-seccion")]
        public async Task<IActionResult> GetSection(Guid id)
        {
            var entity = await _recordSectionService.Get(id);
            var result = new
            {
                entity.Title,
                entity.MaxScore
            };

            return Ok(result);
        }

        /// <summary>
        /// Edita la sección especificada de la encuesta de bienestar
        /// </summary>
        /// <param name="model">Modelo que contiene la sección</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar-seccion")]
        public async Task<IActionResult> EditSection(SectionViewModel model)
        {
            var entity = await _recordSectionService.Get(model.Id.Value);

            if (await _recordService.HaveAnswerStudents(entity.InstitutionalWelfareRecordId))
            {
                return BadRequest($"La ficha de evaluación ya no puede editarse");
            }

            if (await _recordSectionService.AnyByTitle(entity.InstitutionalWelfareRecordId, model.Title, model.Id))
                return BadRequest($"Ya existe una sección con el nombre '{model.Title}'");

            entity.Title = model.Title.ToUpper();
            entity.MaxScore = model.MaxScore;

            await _recordSectionService.Update(entity);
            return Ok();
        }

        /// <summary>
        /// Elimina una sección especificada de la encuesta de bienestar
        /// </summary>
        /// <param name="id">Identificador de la sección</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar-seccion")]
        public async Task<IActionResult> DeleteSection(Guid id)
        {
            var section = await _recordSectionService.GetWithIncludes(id);
            if (await _recordService.HaveAnswerStudents(section.InstitutionalWelfareRecordId))
            {
                return BadRequest($"La ficha de evaluación ya no puede editarse");
            }
            var questions = await _recordQuestionService.GetAllBySectionId(id);
            var answers = await _recordAnswerService.GetAllBySectionId(id);
            await _recordAnswerService.DeleteRange(answers);
            await _recordQuestionService.DeleteRange(questions);
            await _recordSectionService.Delete(section);
            return Ok();
        }

        #endregion

        #region -- Questions --

        /// <summary>
        /// Crea una nueva pregunta para la encuesta de bienestar
        /// </summary>
        /// <param name="model">Modelo que contiene la nueva pregunta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("nueva-pregunta")]
        public async Task<IActionResult> NewQuestion(QuestionViewModel model)
        {
            var questionnaireSection = await _recordSectionService.Get(model.InstitutionalWelfareSectionId.Value);
            if (await _recordService.HaveAnswerStudents(questionnaireSection.InstitutionalWelfareRecordId))
            {
                return BadRequest($"La ficha de evaluación ya no puede editarse");
            }
            var questionnairequestions = await _recordQuestionService.GetAllBySectionId(model.InstitutionalWelfareSectionId.Value);
            if (questionnaireSection == null)
                return BadRequest("Error al encontrar la sección.");

            if (await _recordQuestionService.AnyByDescription(questionnaireSection.Id, model.Description))
                return BadRequest($"Ya existe una pregunta con la descripción '{model.Description}'");

            var sumQuestions = questionnairequestions.Sum(x => x.Score);
            if ((model.Score + sumQuestions) > questionnaireSection.MaxScore)
                return BadRequest($"El puntaje de las preguntas excede el de la sección ({questionnaireSection.MaxScore} pts.)");


            var sumAnswers = model.Answers?.Sum(x => x.Score);
            if (model.Type == AKDEMIC.INSTITUTIONALWELFARE.Helpers.ConstantHelpers.QUESTIONNAIRE.UNIQUE_SELECTION_QUESTION)
            {
                if (!model.Answers.Any(x => x.Score == model.Score))
                {
                    return BadRequest($"El puntaje de almenos una respuesta debe tener el puntaje máximo ({model.Score} pts.)");
                }
                if (model.Answers.Any(x => x.Score > model.Score))
                {
                    return BadRequest($"El puntaje de las respuestas excede el de la pregunta ({model.Score} pts.)");
                }
            }
            else
            {
                if (sumAnswers > model.Score)
                    return BadRequest($"El puntaje de las respuestas excede el de la pregunta ({model.Score} pts.)");
            }


            var question = new InstitutionalWelfareQuestion
            {
                Type = model.Type,
                DescriptionType = ConstantHelpers.INPUT_TYPE.NONE,
                Description = model.Description,
                InstitutionalWelfareSectionId = model.InstitutionalWelfareSectionId.Value,
                Score = model.Score,
                InstitutionalWelfareAnswers = model.Answers?.Select(y => new InstitutionalWelfareAnswer
                {
                    Description = y.Description,
                    Score = y.Score
                }).ToArray()
            };

            if (model.Type == ConstantHelpers.QUESTIONNAIRE.TEXT_QUESTION)
                question.DescriptionType = model.DescriptionType ?? ConstantHelpers.INPUT_TYPE.TEXT;

            await _recordQuestionService.Insert(question);

            return Ok();
        }

        /// <summary>
        /// Elimina una pregunta en especifico
        /// </summary>
        /// <param name="id">Identificador de la pregunta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar-pregunta")]
        public async Task<IActionResult> DeleteQuestion(Guid id)
        {
            var question = await _recordQuestionService.GetWithIncludes(id);
            if (await _recordService.HaveAnswerStudents(question.InstitutionalWelfareSection.InstitutionalWelfareRecordId))
            {
                return BadRequest($"La ficha de evaluación ya no puede editarse");
            }
            var answers = await _recordAnswerService.GetAllByQuestionId(id);
            await _recordAnswerService.DeleteRange(answers);
            await _recordQuestionService.Delete(question);
            return Ok();
        }

        /// <summary>
        /// Obtiene una pregunta en especifico
        /// </summary>
        /// <param name="id">Identificador de la pregunta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("get-pregunta")]
        public async Task<IActionResult> GetQuestion(Guid id)
        {
            var question = await _recordQuestionService.Get(id);
            var answers = await _recordAnswerService.GetAllByQuestionId(id);
            var result = new QuestionViewModel
            {
                Score = question.Score,
                Description = question.Description,
                DescriptionType = question.DescriptionType,
                Id = question.Id,
                Type = question.Type,
                Answers = answers is null ? null : answers.Select(x => new AnswerViewModel
                {
                    Description = x.Description,
                    Score = x.Score
                }).ToList()
            };

            return Ok(result);
        }

        /// <summary>
        /// Actualiza una pregunta especificada de la encuesta de bienestar
        /// </summary>
        /// <param name="model">Modelo que contiene la pregunta con los parametros a actualizar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("actualizar-pregunta")]
        public async Task<IActionResult> UpdateQuestion(QuestionViewModel model)
        {
            var question = await _recordQuestionService.GetWithIncludes(model.Id.Value);
            if (await _recordService.HaveAnswerStudents(question.InstitutionalWelfareSection.InstitutionalWelfareRecordId))
            {
                return BadRequest($"La ficha de evaluación ya no puede editarse");
            }

            var questionnaireSection = await _recordSectionService.Get(question.InstitutionalWelfareSectionId);

            if (question == null)
                return BadRequest("Error al encontrar la pregunta.");

            if (await _recordQuestionService.AnyByDescription(question.InstitutionalWelfareSectionId, model.Description, model.Id))
                return BadRequest($"Ya existe una pregunta, en la sección seleccionada, con la descripción '{model.Description}'.");

            var questionnairequestions = await _recordQuestionService.GetAllBySectionId(question.InstitutionalWelfareSectionId);

            var sumQuestions = questionnairequestions.Where(x=>x.Id != question.Id).Sum(x => x.Score);
            if ((model.Score + sumQuestions) > questionnaireSection.MaxScore)
                return BadRequest($"El puntaje de las preguntas excede el de la sección ({questionnaireSection.MaxScore} pts.)");

            var sumAnswers = model.Answers?.Sum(x => x.Score);
            if (model.Type == AKDEMIC.INSTITUTIONALWELFARE.Helpers.ConstantHelpers.QUESTIONNAIRE.UNIQUE_SELECTION_QUESTION)
            {
                if (!model.Answers.Any(x => x.Score == model.Score))
                {
                    return BadRequest($"El puntaje de almenos una respuesta debe tener el puntaje máximo ({model.Score} pts.)");
                }
                if (model.Answers.Any(x => x.Score > model.Score))
                {
                    return BadRequest($"El puntaje de las respuestas excede el de la pregunta ({model.Score} pts.)");
                }
            }
            else
            {
                if (sumAnswers > model.Score)
                    return BadRequest($"El puntaje de las respuestas excede el de la pregunta ({model.Score} pts.)");
            }

            var answers = await _recordAnswerService.GetAllByQuestionId(model.Id.Value);
            question.Description = model.Description;
            question.Type = model.Type;
            question.Score = model.Score;
            question.DescriptionType = ConstantHelpers.INPUT_TYPE.NONE;

            if (model.Type == ConstantHelpers.QUESTIONNAIRE.TEXT_QUESTION)
                question.DescriptionType = model.DescriptionType ?? ConstantHelpers.INPUT_TYPE.TEXT;

            await _recordAnswerService.DeleteRange(answers);

            if (model.Answers != null)
            {
                question.InstitutionalWelfareAnswers = model.Answers.Select(x => new InstitutionalWelfareAnswer
                {
                    Description = x.Description,
                    Score = x.Score
                }).ToArray();
            }

            await _recordQuestionService.Update(question);

            return Ok();
        }

        #endregion

        #region -- Responder ficha --
        /// <summary>
        /// Obtiene la vista para llenar la evaluacion
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("llenar-evaluacion")]
        public IActionResult ReplySurvey()
        {
           return View();
        }

        /// <summary>
        /// Obtiene las secciones y preguntas a resolver de la evaluacion para el estudiante
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("llenar-evaluacion/get")]
        public async Task<IActionResult> GetRecordForEvaluation(Guid studentId)
        {
            var term = await _termService.GetActiveTerm();
            var record = await _recordService.GetActive();


            if (record != null)
            {
                bool wasAnsweredByuser = await _recordAnswerByStudentService.ExistAnswerByStudent(record.Id, studentId, term.Id);
                var sections = await _recordSectionService.GetDetailsByRecordId(record.Id);
                var model = sections
                    .Select(x => new SectionViewModel
                    {
                        Id = x.Id,
                        Title = x.Title,
                        CanActive = wasAnsweredByuser,
                        RecordId = x.InstitutionalWelfareRecordId,
                        Questions = x.InstitutionalWelfareQuestions.Select(y => new QuestionViewModel
                        {
                            Id = y.Id,
                            Description = y.Description,
                            DescriptionType = y.DescriptionType,
                            Type = y.Type,
                            InstitutionalWelfareSectionId = y.InstitutionalWelfareSectionId,
                            Answers = y.InstitutionalWelfareAnswers.Select(z => new AnswerViewModel
                            {
                                Id = z.Id,
                                Description = z.Description
                            })
                            .ToList()
                        })
                       .ToList()
                    })
                   .ToList();

                return PartialView("Partials/_Record", model);
            } 
            else
            {
                return PartialView("Partials/_Record", new List<SectionViewModel>());
            }

        }

        /// <summary>
        /// Guarda las respuestas del estudiante en la encuesta de bienestar
        /// </summary>
        /// <param name="model">Modelo que contiene las respuestas de la encuesta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("llenar-evaluacion/post")]
        public async Task<IActionResult> SendAnswers(RecordReplyViewModel model)
        {
            var hasAnyTextQuestion = false;
            var term = await _termService.GetActiveTerm();
            var record = await _recordService.GetActive();

            bool wasAnsweredByuser = await _recordAnswerByStudentService.ExistAnswerByStudent(record.Id, model.StudentId, term.Id);

            if (wasAnsweredByuser) return BadRequest("El estudiante ya fue evaluado");
       
            var answers = new List<InstitutionalWelfareAnswerByStudent>();
            var scores = new List<int>();          


            if (model.Sections == null)
            {
                return BadRequest("No se encontró datos por guardar");
            }
            if (model.Sections.Count == 0)
            {
                return BadRequest("No se encontró datos por guardar");
            }
            foreach (var item in model.Sections)
            {
                var section = await _recordSectionService.Get(item.Id);
                hasAnyTextQuestion = !item.Questions.Any(x => x.Type == ConstantHelpers.QUESTIONNAIRE.TEXT_QUESTION);
                foreach (var question in item.Questions)
                {
                    var getqueston = await _recordQuestionService.Get(question.Id);

                    if (question.Type == ConstantHelpers.QUESTIONNAIRE.TEXT_QUESTION)
                    {
                        var answerUser = new InstitutionalWelfareAnswerByStudent
                        {
                            AnswerDescription = question.Description,
                            InstitutionalWelfareQuestionId = question.Id,
                            StudentId = model.StudentId,
                            TermId = term.Id
                        };                      
                        answers.Add(answerUser);
                    }
                    else
                    {
                        if (question.Selection != null)
                        {
                            foreach (var selection in question.Selection)
                            {
                                var getanswer = await _recordAnswerService.Get(selection);
                                var answerUser = new InstitutionalWelfareAnswerByStudent
                                {
                                    InstitutionalWelfareQuestionId = question.Id,
                                    InstitutionalWelfareAnswerId = selection,
                                    StudentId = model.StudentId,
                                    TermId = term.Id
                                };
                                scores.Add(getanswer.Score);
                                answers.Add(answerUser);
                            }
                        }
                    }
                }
            }

            var sum = scores.Sum(x => x);

            CategorizationLevel currentConfigurationLevel = null;
            foreach (var item in record.CategorizationLevelHeader.CategorizationLevels)
            {
                if (item.Min <= sum && sum <= item.Max)
                {
                    currentConfigurationLevel = item;
                    break;
                }
            }
            if (currentConfigurationLevel == null)
            {
                return BadRequest("No se encontró una categoría para el puntaje total obtenido");
            }

            

            var institutionalRecordCategorizationByStudent = new InstitutionalRecordCategorizationByStudent
            {
                CategorizationLevelId = currentConfigurationLevel.Id,
                InstitutionalWelfareRecordId = record.Id,
                StudentId = model.StudentId,
                StudentScore = sum,
                TermId = term.Id,
                IsEvaluated = hasAnyTextQuestion

            };
            if (model.SisfohConstancy != null)
            {
                var documentFile = model.SisfohConstancy;

                if (documentFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC)
                {
                    return BadRequest($"El tamaño del archivo '{documentFile.FileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024}MB");
                }

                if (!documentFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
                {
                    return BadRequest($"El contenido del archivo '{documentFile.FileName}' es inválido");
                }

                var cloudStorageService = new CloudStorageService(_storageCredentials);
                try
                {
                    var uploadFilePath = await cloudStorageService.UploadFile(documentFile.OpenReadStream(),
                        ConstantHelpers.CONTAINER_NAMES.SISFOH_DOCUMENTS, Path.GetExtension(documentFile.FileName),
                        ConstantHelpers.FileStorage.SystemFolder.INSTITUTIONALWELFARE);
                    institutionalRecordCategorizationByStudent.SisfohConstancy = uploadFilePath;
                }
                catch (Exception)
                {
                    return BadRequest($"Hubo un problema al subir el archivo '{documentFile.FileName}'");
                }
            }

            institutionalRecordCategorizationByStudent.SisfohClasification = model.SisfohClasification;

            await _institutionalRecordCategorizationByStudentService.Insert(institutionalRecordCategorizationByStudent);
            await _recordAnswerByStudentService.InsertRange(answers);

            return Ok();
        }

        #endregion

        /// <summary>
        /// Obtiene la lista de alumnos
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("alumnosv2/get")]
        public async Task<IActionResult> GetStudentsv2(string searchValue)
        {
            Select2Structs.RequestParameters requestParameters = _select2Service.GetRequestParameters();
            Select2Structs.ResponseParameters result = await _studentService.GetStudentSelect2(requestParameters, (x) => new Select2Structs.Result
            {
                Id = x.Id,
                Text = $"{x.User.UserName} - {x.User.FullName}"
            }, null, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la informacion del estudiante
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("informacion-alumno")]
        public async Task<IActionResult> GetStudentInformation(Guid studentId)
        {
            var student = await _studentService.GetWithData(studentId);
            var result = new
            {
                Career = student.Career.Name,
                Email = student.User.Email,
                Dni = student.User.Dni,
                FullName = student.User.FullName
            };
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de los niveles de categorización
        /// </summary>
        /// <returns>Retorna una lista con formato para el select</returns>
        [HttpGet("nivel-de-categorias")]
        public async Task<IActionResult> GetCategorizationLevelHeaderSelect2()
        {
            var result = await _categorizationLevelHeaderService.GetCategorizationLevelHeaderSelect2();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de estudiantes segun la encuesta de bienestar
        /// </summary>
        /// <param name="recordId">Identificador de la encuesta</param>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="toEvaluate">Indicador de evaluación</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("listado-estudiantes-detalle")]
        public async Task<IActionResult> GetStudentListDetail(Guid recordId, string search, Guid termId ,bool toEvaluate = false)
        {
            var sentparameters = _dataTablesService.GetSentParameters();
            var result = await _recordService.GetStudentDetailDatatable(sentparameters, recordId, termId, toEvaluate, search);
            return Ok(result);
        }

        [HttpGet("listados-de-estudiantes-comedor")]
        public IActionResult StudentListCafeteria()
        {
            return View();
        }

        [HttpGet("listado-estudiantes-comedor-dt")]
        public async Task<IActionResult> GetStudentListCafeteria(string search)
        {
            var term = await _recordService.FirstOrDefaultActiveTerm();
            var sentparameters = _dataTablesService.GetSentParameters();
            var result = await _recordService.GetStudentCafeteriaBenefitDatatable(sentparameters, term.Id, search);
            return Ok(result);
        }

        [HttpPost("gestion-estudiantes-comedor/{id}")]
        public async Task<IActionResult> EnableStudentCafeteriaBenefit(Guid id)
        {
            var record = await _institutionalRecordCategorizationByStudentService.Get(id);
            var exist = await _cafeteriaStudentManagmentRepository.ExistInstitutionalStudent(id);

            if (record == null || exist)
            {
                return BadRequest("Ocurrio un error con su consulta");
            }



            if (!record.EnableCafeteria)
            {
                record.EnableCafeteria = true;
            }
            else
            {
                record.EnableCafeteria = false;
            }

            await _institutionalRecordCategorizationByStudentService.Update(record);

            return Ok();
        }

        /// <summary>
        /// Evalua las preguntas de la encuesta de bienestar
        /// </summary>
        /// <param name="model">Modelo que contiene las preguntas y sus parametros</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        /// 

        [HttpPost("evaluar-preguntas-texto")]
        public async Task<IActionResult> EvaluateTextQuestions(QuestionToEvaluateViewModel model)
        {

            var sum = model.ListRendered.Sum(x => x.Score);
            var record = await _recordService.GetWithIncludes(model.RecordId);
            CategorizationLevel currentConfigurationLevel = null;
            var lstInstitutionalWelfareAnswerByStudent = new List<InstitutionalWelfareAnswerByStudent>();
            foreach (var item in model.ListRendered)
            {
                var entity = await _recordAnswerByStudentService.Get(item.Id);
                entity.Score = item.Score;          
                lstInstitutionalWelfareAnswerByStudent.Add(entity);
            }

            foreach (var item in record.CategorizationLevelHeader.CategorizationLevels)
            {
                if (item.Min <= sum && sum <= item.Max)
                {
                    currentConfigurationLevel = item;
                    break;
                }
            }
            if (currentConfigurationLevel == null)
            {
                return BadRequest("No se encontró una categoría para el puntaje total obtenido");
            }

            var institutionalRecordCategorizationByStudent = await _institutionalRecordCategorizationByStudentService.GetByStudentAndRecord(model.RecordId, model.StudentId);
            institutionalRecordCategorizationByStudent.CategorizationLevelId = currentConfigurationLevel.Id;
            institutionalRecordCategorizationByStudent.StudentScore += sum;
            institutionalRecordCategorizationByStudent.IsEvaluated = true;
            //record.IsEvaluated = true;
            await _institutionalRecordCategorizationByStudentService.Update(institutionalRecordCategorizationByStudent);
            return Ok();
        }

        /// <summary>
        /// Descarga la ficha socioeconomica del estudiante
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <param name="recordId">Identificador de la encuesta</param>
        /// <returns>Retorna un reporte en formato PDF</returns>
        [HttpGet("descargar-pdf/{recordId}/{studentId}")]
        public async Task<IActionResult> DownloadPDF(Guid studentId, Guid recordId)
        {
            try
            {
                var sections = await _recordSectionService.GetInstitutionalWelfareSectionsByRecordId(recordId);
                var student = await _studentService.GetWithIncludes(studentId);
                var result = new InstitutionalWelfareReport {
                    FullName = student.User.FullName,
                    User = student.User.UserName,
                    Faculty = student.Career.Name,
                    ProfessionalSchool = student.Career.Faculty.Name,
                    Sections = sections
                        .Select(y => new ReportSeccionViewModel
                        {                         
                            Title = y.Title,
                            Reportes = y.InstitutionalWelfareQuestions
                                .Select(y => new ReportByQuestionViewModel
                                {
                                    Name = y.Description,
                                    Type = y.Type,
                                    Alternatives = y.InstitutionalWelfareAnswers
                                        .Select(z => new AlternativeViewModel
                                        {
                                            Description = z.Description,
                                            Count = 0
                                        }).ToList(),
                                    //Answers = y.Type == ConstantHelpers.SURVEY.TEXT_QUESTION ?
                                    //    y.InstitutionalWelfareAnswerByStudents
                                    //    .Where(z => students.Any(s => s.UserId == z.SurveyUser.UserId))
                                    //    .Select(z => z.Description).ToList() :
                                    //    y.AnswerByUsers
                                    //    .Where(z => students.Any(s => s.UserId == z.SurveyUser.UserId))
                                    //    .Select(z => z.Answer.Description).ToList()
                                    AnswerDirectly = y.Type == AKDEMIC.INSTITUTIONALWELFARE.Helpers.ConstantHelpers.INPUT_TYPE.TEXT ?
                                    y.InstitutionalWelfareAnswerByStudents.Where(c => c.StudentId == studentId).Select(z => z.AnswerDescription).FirstOrDefault()
                                    : y.InstitutionalWelfareAnswerByStudents.Where(c => c.StudentId == studentId).Select(z => z.InstitutionalWelfareAnswer.Description).FirstOrDefault(),
                                    Answers = y.Type == AKDEMIC.INSTITUTIONALWELFARE.Helpers.ConstantHelpers.INPUT_TYPE.TEXT ?
                                    y.InstitutionalWelfareAnswerByStudents.Where(c => c.StudentId == studentId).Select(z => z.AnswerDescription).ToList()
                                    : y.InstitutionalWelfareAnswerByStudents.Where(c => c.StudentId == studentId).Select(z => z.InstitutionalWelfareAnswer.Description).ToList()
                                }).ToList()
                        }).ToList()

                };


                var viewToString = await _viewRenderService.RenderToStringAsync($"/Areas/Admin/Views/InstitutionalWelfareSurvey/Report/reportStudentAnswers.cshtml", result);


                //var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/admin/diplomaReport.css");

                var objectSettings = new DinkToPdf.ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    WebSettings = { DefaultEncoding = "utf-8"
                    //, UserStyleSheet = cssPath
                    },
                    FooterSettings = { 
                        FontName ="Arial",
                        FontSize = 9,
                        Center = "Página [page]/[toPage]"                   
                    }

                };

                var globalSettings = new DinkToPdf.GlobalSettings();


                globalSettings.ColorMode = DinkToPdf.ColorMode.Color;
                globalSettings.Orientation = DinkToPdf.Orientation.Portrait;
                globalSettings.PaperSize = DinkToPdf.PaperKind.A4;
                globalSettings.Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 };
               

                var pdf = new DinkToPdf.HtmlToPdfDocument
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };

                var fileByte = _dinkConverter.Convert(pdf);

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                return File(fileByte, "application/pdf", "ficha_socioeconomica.pdf");
            }
            catch (Exception e)
            {
                return BadRequest("No se pudo descargar el archivo");
            }
        }

        /// <summary>
        /// Descarga el detalle de la ficha socioeconomica en PDF
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <param name="recordId">Identificador de la encuesta</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un archivo PDF</returns>
        [HttpGet("descargar-pdf-detalle/{recordId}/{studentId}/{termId}")]
        public async Task<IActionResult> DownloadPDFDetail(Guid studentId, Guid recordId, Guid termId)
        {
            try
            {
                var term = await _termService.Get(termId);
                var record = await _recordService.GetWithIncludes(recordId);
                var sections = await _recordSectionService.GetInstitutionalWelfareSectionsByRecordId(recordId);               
                var student = await _studentService.GetWithIncludes(studentId);
                var recategorization = await _institutionalRecordCategorizationByStudentService.GetByStudentAndRecord(record.Id, studentId);
                var result = new InstitutionalWelfareReport
                {
                    FullName = student.User.FullName,
                    User = student.User.UserName,
                    Faculty = student.Career.Name,
                    ProfessionalSchool = student.Career.Faculty.Name,
                    TermName = term.Name,
                    RecategorizationName = recategorization.CategorizationLevel.Name,
                    Sections = sections
                        .Select(y => new ReportSeccionViewModel
                        {
                            Title = y.Title,
                            Reportes = y.InstitutionalWelfareQuestions
                                .Select(y => new ReportByQuestionViewModel
                                {
                                    Name = y.Description,
                                    Type = y.Type,
                                    Alternatives = y.InstitutionalWelfareAnswers
                                        .Select(z => new AlternativeViewModel
                                        {
                                            Description = z.Description,
                                            Count = 0
                                        }).ToList(),
                                    QuestionScore = y.Score,
                                    Score = y.Type == AKDEMIC.INSTITUTIONALWELFARE.Helpers.ConstantHelpers.INPUT_TYPE.TEXT ? y.InstitutionalWelfareAnswerByStudents.Where(c => c.StudentId == studentId && c.TermId == termId).Select(z=>z.Score).FirstOrDefault() :
                                    y.InstitutionalWelfareAnswerByStudents.Where(c => c.StudentId == studentId && c.TermId == termId).Select(z => z.InstitutionalWelfareAnswer.Score).FirstOrDefault()
                                    ,
                                    AnswerDirectly = y.Type == AKDEMIC.INSTITUTIONALWELFARE.Helpers.ConstantHelpers.INPUT_TYPE.TEXT ?
                                    y.InstitutionalWelfareAnswerByStudents.Where(c => c.StudentId == studentId && c.TermId == termId).Select(z => z.AnswerDescription).FirstOrDefault()
                                    : y.InstitutionalWelfareAnswerByStudents.Where(c => c.StudentId == studentId && c.TermId == termId).Select(z => z.InstitutionalWelfareAnswer.Description).FirstOrDefault(),
                                }).ToList()
                        }).ToList()
                };


                var viewToString = await _viewRenderService.RenderToStringAsync($"/Areas/Admin/Views/InstitutionalWelfareSurvey/Report/reportStudentAnswersScore.cshtml", result);


                //var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/admin/diplomaReport.css");

                var objectSettings = new DinkToPdf.ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    WebSettings = { DefaultEncoding = "utf-8"
                    //, UserStyleSheet = cssPath
                    },
                    FooterSettings = {
                        FontName ="Arial",
                        FontSize = 9,
                        Center = "Página [page]/[toPage]"
                    }

                };

                var globalSettings = new DinkToPdf.GlobalSettings();


                globalSettings.ColorMode = DinkToPdf.ColorMode.Color;
                globalSettings.Orientation = DinkToPdf.Orientation.Portrait;
                globalSettings.PaperSize = DinkToPdf.PaperKind.A4;
                globalSettings.Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 };


                var pdf = new DinkToPdf.HtmlToPdfDocument
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };

                var fileByte = _dinkConverter.Convert(pdf);

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                return File(fileByte, "application/pdf", "ficha_socioeconomica.pdf");
            }
            catch (Exception e)
            {
                return BadRequest("No se pudo descargar el archivo");
            }
        }

    }
}
