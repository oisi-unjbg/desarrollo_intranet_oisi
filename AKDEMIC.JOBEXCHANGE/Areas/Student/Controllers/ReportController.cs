using AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.ReportViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using Microsoft.Extensions.Options;
using System.IO;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Templates.Survey;
using ClosedXML.Excel;
using System.Data;
using AKDEMIC.SERVICE.Services.Generals.Implementations;

namespace AKDEMIC.JOBEXCHANGE.Areas.Student.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.STUDENTS)]
    [Area("Student")]
    [Route("alumno/informes")]
    public class ReportController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IStudentService _studentService;
        private readonly ISurveyUserService _surveyUserService;
        private readonly IEmployeeSurveyService _employeeSurveyService;
        private readonly IAnswerByUserService _answerByUserService;
        private readonly IInternshipRequestService _internshipRequestService;
        private readonly IStudentExperienceService _studentExperienceService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public ReportController(
            IDataTablesService dataTablesService,
            IStudentService studentService,
            IUserService userService,
            ISurveyUserService surveyUserService,
            IEmployeeSurveyService employeeSurveyService,
            IStudentExperienceService studentExperienceService,
            IAnswerByUserService answerByUserService,
            IInternshipRequestService internshipRequestService,
            IOptions<CloudStorageCredentials> storageCredentials,
            UserManager<ApplicationUser> userManager
        ) : base(userManager, userService)
        {
            _dataTablesService = dataTablesService;
            _studentService = studentService;
            _surveyUserService = surveyUserService;
            _employeeSurveyService = employeeSurveyService;
            _answerByUserService = answerByUserService;
            _internshipRequestService = internshipRequestService;
            _studentExperienceService = studentExperienceService;
            _storageCredentials = storageCredentials;
        }

        /// <summary>
        /// Obtiene la vista inicial de solicitud de convalidacion de practicas
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("solicitud-de-convalidacion-de-practicas")]
        public IActionResult Practicioner() => View();

        /// <summary>
        /// Obtiene un excel con el template de subida de institutos en excel
        /// </summary>
        /// <returns></returns>
        [HttpGet("solicitud-de-convalidacion-de-practicas/reporte-excel")]
        public async Task<IActionResult> GetExcelReport()
        {
            var userId = _userManager.GetUserId(User);
            var student = await _studentService.GetStudentByUser(userId);

            var dt = new DataTable();

            dt.TableName = "Solicitudes";

            dt.Columns.Add("Solicitante");
            dt.Columns.Add("Tipo de Convalidación");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Empresa");
            dt.Columns.Add("Fecha Inicio");
            dt.Columns.Add("Fecha Fin");
            dt.Columns.Add("Estado");

            var data = await _internshipRequestService.GetInternshipRequestStudentData(student.Id);

            foreach (var item in data)
            {
                dt.Rows.Add(item.StudentFullName, item.ConvalidationType, item.CareerName, item.CompanyName, item.StartDate, item.EndDate, item.StatusText);
            }

            dt.AcceptChanges();

            string fileName = "solicitudesdeconvalidacion.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Obtiene la vista inicial de creacion de solicitud 
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("creacion-de-solicitud")]
        public IActionResult AddInternshipRequest() => View();

        /// <summary>
        /// Obtiene la vista de reporte de jefe directo
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("reporte-jefe-directo")]
        public IActionResult EmployeerReport() => View();

        /// <summary>
        /// Obtiene una vista parcial de una lista de las encuestas de jefe directo
        /// </summary>
        /// <param name="companyId">Identificador de Empresa</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("reporte-jefe-directo/lista")]
        public async Task<IActionResult> _EmployeerReportList(string companyId)
        {
            string userId = _userManager.GetUserId(User);

            var query = await _employeeSurveyService.GetAllTemplateByUser(userId, companyId);

            var model = query
                    .Select(x => new EmployeerReportViewModel
                    {
                        Id = x.Id,
                        Status = x.Status,
                        CreatedAt = x.CreatedAt,
                        Company = x.Company,
                        Image = x.Image,
                        Sector = x.Sector,
                        Position = x.Position
                    }).ToList();

            return PartialView(model);
        }

        /// <summary>
        /// Retorna la vista inicial del detalle de jefe directo
        /// </summary>
        /// <param name="id">Identificador de la encuesta-usuario</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("reporte-jefe-directo/detalle/{id}")]
        public IActionResult EmployeerReportDetail(Guid id)
        {
            ViewBag.Id = id;
            return View();
        }

        /// <summary>
        /// Obtiene la vista inicial de Reporte de encuestas generales
        /// </summary>
        /// <returns>Retorna una lista</returns>
        [HttpGet("encuestas")]
        public IActionResult Surveys() => View();

        /// <summary>
        /// Obtiene una lista de encuestas generales
        /// </summary>
        /// <returns></returns>
        [HttpGet("encuestas/lista")]
        public async Task<IActionResult> SurveyList()
        {
            string userId = _userManager.GetUserId(User);
            var sentParameters = _dataTablesService.GetSentParameters();
            var type = ConstantHelpers.TYPE_SURVEY.GENERAL;
            var system = ConstantHelpers.Solution.JobExchange;
            var result = await _surveyUserService.GetSurveysByUserDatatable(sentParameters, userId, null, null, type, system);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista de Detalle de una encuesta usuario
        /// </summary>
        /// <param name="surveyUserId">Identificador de encuesta-usuario</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("encuestas/{surveyUserId}")]
        public async Task<IActionResult> Survey(Guid surveyUserId)
        {
            var surveyUser = await _surveyUserService.GetIncludeFirstLevel(surveyUserId);

            ViewBag.isAnswered = surveyUser.DateTime != null;
            ViewBag.isExpired = surveyUser.Survey.FinishDate < DateTime.UtcNow;
            ViewBag.SurveyUserId = surveyUserId;
            return View();
        }

        /// <summary>
        /// Envia la respuestas de una encuesta
        /// </summary>
        /// <param name="model">Modelo que contiene las respuestas</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpPost("encuestas/send")]
        public async Task<IActionResult> SendAnswers(SurveyUserTemplate model)
        {
            var surveyUser = await _surveyUserService.GetIncludeFirstLevel(model.SurveyUserId);

            if (surveyUser == null) return BadRequest("La encuesta no se encuentra disponible");
            if (surveyUser.DateTime != null || surveyUser.AnswerByUsers.Count() > 0) return BadRequest("La encuesta ya fue resulta con anterioridad");

            if (surveyUser.Survey.FinishDate < DateTime.UtcNow)
                return BadRequest("Esta encuesta ya vencio");

            var answersByUser = new List<AnswerByUser>();
            foreach (var item in model.SurveyItems)
            {
                foreach (var question in item.Questions)
                {
                    if (question.Type == ConstantHelpers.SURVEY.TEXT_QUESTION || question.Type == ConstantHelpers.SURVEY.LIKERT_QUESTION)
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

        /// <summary>
        /// Obtiene una vista parcial de las preguntas y respuestas de una encuestas-usuario
        /// </summary>
        /// <param name="surveyUserId">Identificador de una encuesta-usuario</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("encuestas/{surveyUserId}/preguntas")]
        public async Task<IActionResult> _Questions(Guid surveyUserId)
        {
            var surveyUser = await _surveyUserService.GetSurveyUserTemplate(surveyUserId);

            return PartialView(surveyUser);
        }

        /// <summary>
        /// Obtiene una lista de solicitud de informe de practicas
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-informe-de-practicas")]
        public async Task<IActionResult> GetInternshipRequests(string searchValue)
        {
            var userId = _userManager.GetUserId(User);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _internshipRequestService.GetInternshipRequestDatatable(sentParameters, userId, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de empresas trabajadas
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-empresas-trabajadas")]
        public async Task<IActionResult> GetWorkedCompanies(string searchValue)
        {
            var userId = _userManager.GetUserId(User);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _internshipRequestService.GetStudentExperienceDatatable(sentParameters, userId, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle de la experiencia del estudiante
        /// </summary>
        /// <param name="studentinformation">Identificador de la experiencia del estudiante</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpGet("detalle-informe-practica/{studentinformation}")]
        public async Task<IActionResult> GetInternshipRequest(Guid studentinformation)
        {
            var result = await _studentExperienceService.GetStudentExperiencePersonalized(studentinformation);
            return Ok(result);
        }

        /// <summary>
        /// Crea una solicitud de convalidacion de practicas
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros para la nueva solicitud de practicas</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpPost("crear-solicitud-de-convalidacion")]
        public async Task<IActionResult> AddInternshipRequest(InternshipRequestViewModel model)
        {
            var studentExperience = await _studentExperienceService.FirstOrDefaultById(model.StudentExperienceId);
            if (!ModelState.IsValid)
            {
                return BadRequest("Formato inválido para la subida de archivo");
            }
            if (model.Document.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 10)
            {
                return BadRequest($"El tamaño del archivo '{model.Document.FileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.APPLICATION.GENERIC / 1024 / 1024 / 10}MB");
            }

            if (!model.Document.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.GENERIC))
            {
                return BadRequest($"El contenido del archivo '{model.Document.FileName}' es inválido");
            }

            if (await _internshipRequestService.AnyByStudentExperience(studentExperience.Id))
            {
                return BadRequest("Ya existe una solicitud pendiente para esta convalidación");
            }

            var storage = new CloudStorageService(_storageCredentials);
            studentExperience.HasReportConfirmation = true;
            var uploadFilePath = await storage.UploadFile(model.Document.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.INTERNSHIPREQUESTS_FILES, Path.GetExtension(model.Document.FileName), ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            var entity = new InternshipRequest {
                Description = model.Description,
                ConvalidationType = model.ConvalidationType,
                StudentExperienceId = model.StudentExperienceId,
                Document = uploadFilePath,
                Extension = Path.GetExtension(model.Document.FileName),
                Status = CORE.Helpers.ConstantHelpers.INTERNSHIPREQUEST.Status.PENDING,
                FileName = model.Document.FileName
            };
            await _internshipRequestService.Insert(entity);
            return Ok();

        }

    }
}
