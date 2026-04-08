using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.SurveyVIewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.ENTITIES.Models.JobExchange;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.ReportViewModel;
using Newtonsoft.Json;
using ClosedXML.Excel;
using System.IO;
using AKDEMIC.CORE.Services;
using IEmailSender = AKDEMIC.JOBEXCHANGE.Services.Email.IEmailSender;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Templates.SurveyUser;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using MySqlConnector;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR + "," + CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("Admin")]
    [Route("admin/encuestas")]
    public class SurveyController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ICareerService _careerService;
        private readonly ISurveyService _surveyService;
        private readonly ISurveyItemService _surveyItemService;
        private readonly ISurveyUserService _surveyUserService;
        private readonly ISelect2Service _select2Service;
        private readonly IStudentService _studentService;
        private readonly ICompanyService _companyService;
        private readonly IQuestionService _questionService;
        private readonly IUserRoleService _userRoleService;
        private readonly IAnswerService _answerService;
        private readonly IAnswerByUserService _answerByUserService;
        private readonly IEmployeeSurveyService _employeeSurveyService;
        private readonly IEmailSender _emailSender;

        public SurveyController(
            IConfiguration configuration,
            ICareerService careerService,
            IDataTablesService dataTablesService,
            IRoleService roleService,
            ISurveyService surveyService,
            ISurveyItemService surveyItemService,
            ISurveyUserService surveyUserService,
            IStudentService studentService,
            ICompanyService companyService,
            IEmailSender emailSender,
            IEmployeeSurveyService employeeSurveyService,
            IQuestionService questionService,
            IAnswerService answerService,
            IAnswerByUserService answerByUserService,
            IUserService userService,
            IUserRoleService userRoleService,
            ICoordinatorCareerService coordinatorCareerService,
            ISelect2Service select2Service,
            UserManager<ApplicationUser> _userManager
        ) : base(configuration, _userManager, userService, roleService, coordinatorCareerService)
        {
            _dataTablesService = dataTablesService;
            _select2Service = select2Service;
            _surveyService = surveyService;
            _studentService = studentService;
            _surveyUserService = surveyUserService;
            _companyService = companyService;
            _careerService = careerService;
            _surveyItemService = surveyItemService;
            _employeeSurveyService = employeeSurveyService;
            _questionService = questionService;
            _answerService = answerService;
            _answerByUserService = answerByUserService;
            _userRoleService = userRoleService;
            _emailSender = emailSender;
        }

        #region EncuestasReporteJefeDirecto

        /// <summary>
        /// Obtiene la vista inicial de encuestas de jefe directo
        /// </summary>
        /// <returns>Retorna la vista inicial para encuesta de jefe directo</returns>
        [HttpGet("jefe-directo")]
        public IActionResult Reports()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la lista de encuestas creadas de tipo jefe directo segun los filtros
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <param name="careerId">Identificador de escuela</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("jefe-directo/get")]
        public async Task<IActionResult> ListBossReportSurvey(string searchValue, Guid? careerId = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var system = ConstantHelpers.Solution.JobExchange;
            var result = await _surveyService.GetJobExchangeSurveysDatatable(sentParameters, system, careerId, null, null, searchValue, User);

            return Ok(result);
        }

        [HttpPost("jefe-directo/crear/post")]
        public async Task<IActionResult> CreateBossReportSurvey(BossReportSurveyViewModel model)
        {
            if (ModelState["CareerId"].AttemptedValue == "0")
            {
                ModelState["CareerId"].ValidationState = Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Valid;
            }

            if (!ModelState.IsValid)
                return BadRequest("Sucedio un error");

            if (User.IsInRole(ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR) && model.CareerId == null)
            {
                return BadRequest("El coordinador de seguimiento debe tener al menos una Escuela Profesional asignada y seleccionarla");
            }

            var type = ConstantHelpers.TYPE_SURVEY.BOSS_REPORT;
            var system = ConstantHelpers.Solution.JobExchange;

            if (await _surveyService.ExistSurveyCode(type, system, model.Code)) return BadRequest("El código de encuesta ya existe");
            if (await _surveyService.AnySurveyByName(type, system, model.Name)) return BadRequest("Ya existe una encuesta con el mismo nombre.");

            try
            {
                var survey = new Survey
                {
                    Name = model.Name,
                    Description = model.Name,
                    PublicationDate = DateTime.UtcNow,
                    FinishDate = DateTime.UtcNow,
                    Code = model.Code,
                    Type = type,
                    CreatedDate = DateTime.UtcNow,
                    State = ConstantHelpers.SURVEY_STATES.NOTSENT,
                    System = ConstantHelpers.Solution.JobExchange,
                    CareerId = model.CareerId
                };

                await _surveyService.Insert(survey);
                return Ok();
            }
            catch (Exception e)
            {
                return BadRequest("Error al crear la encuesta.");
            }
        }

        /// <summary>
        /// Obtiene la informacion de una encuesta de tipo jefe directo
        /// </summary>
        /// <param name="surveyId">Identificador de la encuesta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("jefe-directo/{surveyId}/get")]
        public async Task<IActionResult> GetBossReportSurvey(Guid surveyId)
        {
            var survey = await _surveyService.Get(surveyId);

            if (survey == null)
                return BadRequest("No se encontró la encuesta");

            var result = new
            {
                id = survey.Id,
                name = survey.Name,
                code = survey.Code,
                careerId = survey.CareerId,
            };
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle de una encuesta de tipo jefe directo
        /// </summary>
        /// <param name="surveyId">Identificador de la encuesta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("jefe-directo/{surveyId}/detalle")]
        public async Task<IActionResult> BossReportSurveyDetail(Guid surveyId)
        {
            ViewBag.Id = surveyId;
            var survey = await _surveyService.Get(surveyId);

            if (survey == null)
                return BadRequest("No se encontró la encuesta");

            if (survey.State != ConstantHelpers.SURVEY_STATES.NOTSENT)
                ViewBag.Sent = 1;
            else
                ViewBag.Sent = 0;
            return View();
        }

        /// <summary>
        /// Edita la encuesta de jefe directo
        /// </summary>
        /// <param name="model">Modelo que contiene la encuesta a editar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("encuesta-jefe-directo/editar/post")]
        public async Task<IActionResult> BossReportEditSurvey(BossReportSurveyEditViewModel model)
        {
            if (ModelState["CareerId"].AttemptedValue == "0")
            {
                ModelState["CareerId"].ValidationState = Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Valid;
            }

            if (!ModelState.IsValid) return BadRequest("Sucedio un error");
            var type = ConstantHelpers.TYPE_SURVEY.BOSS_REPORT;
            var system = ConstantHelpers.Solution.JobExchange;
            if (await _surveyService.AnySurveyByName(type, system, model.Name, model.SurveyId))
                return BadRequest("Ya existe una encuesta con el mismo nombre");
            if (await _surveyService.ExistSurveyCode(type, system, model.Code, model.SurveyId))
                return BadRequest("El código de encuesta ya existe");

            var survey = await _surveyService.Get(model.SurveyId);

            if (survey == null)
                return BadRequest("No se encontro la encuesta");

            survey.Name = model.Name;
            survey.Code = model.Code;
            survey.CareerId = model.CareerId;

            await _surveyService.Update(survey);
            return Ok();
        }

        /// <summary>
        /// Enviar la encuesta de jefe directo a la empresa en base a un practicante
        /// </summary>
        /// <param name="model">Modelo que contiene la encuesta a enviar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("enviar")]
        public async Task<IActionResult> SendSurvey(SendSurveyViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Por favor ingrese los campos requeridos");

            var survey = await _surveyService.Get(model.SurveyId);


            var student = await _studentService.Get(model.StudentId);
            var company = await _companyService.GetWithIncludes(model.CompanyId);

            if (survey == null || student == null || company == null)
                return BadRequest("Sucedio un error");

            var studentAlreadySurveyedByCompany = await _employeeSurveyService.StudentSurveyed(survey.Id, company.UserId, student.UserId);

            if (studentAlreadySurveyedByCompany)
                return BadRequest("La empresa ya ha calificado a este alumno");

            //El estudiante seria el que es calificado
            var employeeSurvey = new EmployeeSurvey
            {
                UserId = student.UserId,
                SurveyUser = new SurveyUser()
            };

            //En este caso la persona que va a llenar la encuesta, seria el empleador
            var surveyUser = new SurveyUser
            {
                UserId = company.UserId,
                SurveyId = survey.Id,
                IsGraduated = student.GraduationTermId.HasValue,
                SectionId = null,
            };
            if (!string.IsNullOrEmpty(company.User.Email))
            {
                try
                {
                    var url = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";
                    await _emailSender.SendEmailSurveyUserAsync(company.User.Email, url);
                }
                catch (Exception)
                {
                    employeeSurvey.SurveyUser = surveyUser;
                    survey.State = ConstantHelpers.SURVEY_STATES.SENT;
                    await _employeeSurveyService.Insert(employeeSurvey);
                    return Ok();
                }
            }
            employeeSurvey.SurveyUser = surveyUser;
            survey.State = ConstantHelpers.SURVEY_STATES.SENT;


            await _employeeSurveyService.Insert(employeeSurvey);
            return Ok();
        }
        #endregion

        #region EncuestasGenerales
        /// <summary>
        /// Obtiene la vista inicial de las encuestas generales
        /// </summary>
        /// <returns>Retorna una vista inicial</returns>
        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene la lista de encuestas generales
        /// </summary>
        /// <param name="searchValue">Texto de Busqueda</param>
        /// <param name="careerId">Identificador de la escuela</param>
        /// <param name="startSearchDate">Fecha de Inicio</param>
        /// <param name="endSearchDate">Fecha de Fin</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("general/get")]
        public async Task<IActionResult> GetGeneralSurvey(string searchValue = null, Guid? careerId = null, string startSearchDate = null, string endSearchDate = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var system = ConstantHelpers.Solution.JobExchange;
            var result = await _surveyService.GetGeneralSurveysDatatable(sentParameters, system, careerId, startSearchDate, endSearchDate, searchValue, User);

            return Ok(result);
        }

        /// <summary>
        /// Permite editar las fechas de la encuesta, para asi extenderal en caso ya se haya enviado
        /// </summary>
        /// <param name="model">Modelo que contiene las fechas nuevas de la encuesta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("general/editar/cambiarfechas")]
        public async Task<IActionResult> EditDateSurvey(SurveyEditSendedViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var survey = await _surveyService.Get(model.Id);

            var startDate = ConvertHelpers.DatepickerToUtcDateTime(model.PublicationDate);
            var endDate = ConvertHelpers.DatepickerToUtcDateTime(model.FinishDate);

            if (startDate > endDate)
                return BadRequest("La fecha de inicio de la encuesta no puede ser mayor a la fecha de fin");

            survey.PublicationDate = (ConvertHelpers.DatepickerToDatetime(model.PublicationDate)).AddHours(5);
            survey.FinishDate = (ConvertHelpers.DatepickerToDatetime(model.FinishDate)).AddHours(5);

            await _surveyService.Update(survey);
            return Ok();
        }

        /// <summary>
        /// Permite editar la encuesta general
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros de la encuesta general</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("general/editar/post")]
        public async Task<IActionResult> EditSurvey(SurveyEditViewModel model)
        {
            if (model.CareerId == Guid.Empty)
                model.CareerId = null;

            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            if (User.IsInRole(ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR) && model.CareerId == null )
            {
                return BadRequest("El coordinador de seguimiento debe tener al menos un Escuela Profesional asignada y seleccionarlo");
            }

            var type = ConstantHelpers.TYPE_SURVEY.GENERAL;
            var system = ConstantHelpers.Solution.JobExchange;
            var survey = await _surveyService.Get(model.Id);

            if (model.Name.ToUpper() != survey.Name.ToUpper())
            {
                if (await _surveyService.AnySurveyByName(type, system, model.Name)) return BadRequest("Ya existe una encuesta con el mismo nombre.");
            }

            var startDate = ConvertHelpers.DatepickerToUtcDateTime(model.PublicationDate);
            var endDate = ConvertHelpers.DatepickerToUtcDateTime(model.FinishDate);

            if (startDate > endDate)
                return BadRequest("La fecha de inicio de la encuesta no puede ser mayor a la fecha de fin");

            survey.Name = model.Name;
            survey.Description = model.Description;
            survey.CareerId = model.CareerId;
            //en la vista esta bloqueado la edicion del codigo
            //survey.Code = model.Code;
            survey.PublicationDate = (ConvertHelpers.DatepickerToDatetime(model.PublicationDate)).AddHours(5);
            survey.FinishDate = (ConvertHelpers.DatepickerToDatetime(model.FinishDate)).AddHours(5);

            await _surveyService.Update(survey);
            return Ok();
        }

        /// <summary>
        /// Crea una nueva encuesta
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros de la nueva encuesta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> CreateSurvey([Bind(Prefix = "Add")] SurveyViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest("Sucedio un error");

                if (User.IsInRole(ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR) && model.CareerId == null)
                {
                    return BadRequest("El coordinador de seguimiento debe tener al menos un Escuela Profesional asignada y seleccionarlo");
                }

                var type = ConstantHelpers.TYPE_SURVEY.BOSS_REPORT;
                var system = ConstantHelpers.Solution.JobExchange;

                if (model.Type == ConstantHelpers.TYPE_SURVEY.GENERAL)
                {

                    type = ConstantHelpers.TYPE_SURVEY.GENERAL;
                    if (await _surveyService.ExistSurveyCode(type, system, model.Code)) return BadRequest("El código de encuesta ya existe");
                    if (model.PublishStringDate == null || model.FinishStringDate == null)
                    {
                        return BadRequest("Verifique las fechas");
                    }
                    var publishDate = ConvertHelpers.DatepickerToUtcDateTime(model.PublishStringDate);
                    var finishDate = ConvertHelpers.DatepickerToUtcDateTime(model.FinishStringDate);

                    if (publishDate >= finishDate)
                        return BadRequest("La fecha de inicio de la encuesta no puede ser mayor o igual a la fecha de fin");

                    if (await _surveyService.AnySurveyByName(model.Type, system, model.Name)) return BadRequest("Ya existe una encuesta con el mismo nombre.");

                }

                if (await _surveyService.ExistSurveyCode(type, system, model.Code)) return BadRequest("El código de encuesta ya existe");
                if (await _surveyService.AnySurveyByName(model.Type, system, model.Name)) return BadRequest("Ya existe una encuesta con el mismo nombre.");


                var survey = new Survey
                {
                    Name = model.Name,
                    Description = model.Name,
                    PublicationDate = model.PublishStringDate == null ? DateTime.Now : (ConvertHelpers.DatepickerToDatetime(model.PublishStringDate)).AddHours(5),
                    FinishDate = model.FinishStringDate == null ? DateTime.Now : (ConvertHelpers.DatepickerToDatetime(model.FinishStringDate)).AddHours(5),
                    Code = model.Code,
                    Type = model.Type,
                    CreatedDate = DateTime.UtcNow,
                    State = ConstantHelpers.SURVEY_STATES.NOTSENT,
                    System = ConstantHelpers.Solution.JobExchange,
                    CareerId = model.CareerId
                };

                await _surveyService.Insert(survey);
                return Ok(survey.Id);
            }
            catch (Exception e)
            {
                return BadRequest("Error al crear la encuesta.");
            }
        }

        /// <summary>
        /// Elimina la encuesta especificada
        /// </summary>
        /// <param name="id">Identificador de la encuesta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _surveyService.DeleteById(id);
            return Ok();
        }

        /// <summary>
        /// Obtiene el detalle de la encuesta
        /// </summary>
        /// <param name="surveyId">Identificador de la encuesta</param>
        /// <returns>Retorna una vista de detalle de la encuesta</returns>
        [HttpGet("detalle/{surveyId}")]
        public async Task<IActionResult> SurveyDetail(Guid surveyId)
        {
            ViewBag.SurveyId = surveyId;
            bool sended = false;

            var survey = await _surveyService.Get(surveyId);
            if (survey.State != ConstantHelpers.SURVEY_STATES.NOTSENT)
                sended = true;

            var hasSurveyItems = await _surveyService.HasSurveyItems(survey.Id);

            ViewBag.Sended = sended;
            ViewBag.HasSurveyItems = hasSurveyItems;
            return View();

        }

        /// <summary>
        /// Obtiene las preguntas de una encuesta-usuario
        /// </summary>
        /// <param name="surveyUserId">Identificador de encuesta-usuario</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("detalle/{surveyUserId}/preguntas")]
        public async Task<IActionResult> _Questions(Guid surveyUserId)
        {
            var surveyUser = await _surveyUserService.GetSurveyUserTemplate(surveyUserId);

            return PartialView(surveyUser);
        }

        /// <summary>
        /// Obtiene una lista de respuestas a una pregunta de texto en especifico
        /// </summary>
        /// <param name="questionId">Identificador de pregunta</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("pregunta/{questionId}/respuestas")]
        public async Task<IActionResult> AnswersUserByQuestionTable(Guid questionId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _answerByUserService.GetAnswersFromTextQuesitonDataTable(sentParameters, questionId, null);

            return Ok(result);
        }

        #endregion

        /// <summary>
        /// Obtiene una lista de usuarios a los que fueron enviados una encuesta
        /// </summary>
        /// <param name="surveyId">Identificador de encuesta</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("getsurveyusers/{surveyId}")]
        public async Task<IActionResult> GetSurveyUsers(Guid surveyId, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _surveyUserService.GetSurveyUserDatatable(sentParameters, surveyId, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista de la encuesta general en especifico
        /// </summary>
        /// <param name="id">Identificador de encuesta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetSurveyGeneral(Guid id)
        {
            var survey = await _surveyService.GetSurveyDetail(id);
            return Ok(survey);
        }

        /// <summary>
        /// Obtiene una vista de respuestas de una encuesta
        /// </summary>
        /// <param name="id">Identificador de encuesta</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("respuestas/{id}")]
        public IActionResult Answer(Guid id)
        {
            ViewBag.SurveyId = id;
            return View();
        }

        /// <summary>
        /// Obtiene la vista de respuestas de una encuesta de un usuario en especifico
        /// </summary>
        /// <param name="surveyUserId">Identificador de encuesta-usuario</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("respuestas/detalle/{surveyUserId}")]
        public async Task<IActionResult> Detail(Guid surveyUserId)
        {
            var surveyUser = await _surveyUserService.GetIncludeFirstLevel(surveyUserId);

            ViewBag.SurveyId = surveyUser.SurveyId;
            ViewBag.FullName = surveyUser.User.FullName;
            ViewBag.SurveyUserId = surveyUserId;
            return View();
        }

        /// <summary>
        /// Obtiene la vista del reporte de encuesta general de un usuario
        /// </summary>
        /// <param name="surveyId">Identificador de Encuesta</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("general/reporte/{surveyId}")]
        public async Task<IActionResult> AnswerReport(Guid surveyId)
        {
            //Al menos uno es estudiante ?
            var isStudent = await _surveyUserService.AtLeastOneIsStudent(surveyId);
            ViewBag.IsStudent = isStudent;
            ViewBag.SurveyId = surveyId;
            return View();
        }

        /// <summary>
        /// Obtiene las preguntas de una encuesta general
        /// </summary>
        /// <param name="surveyId">Identificador de la encuesta</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("general/reporte/{surveyId}/preguntas")]
        public async Task<IActionResult> _GetNumberQuestions(Guid surveyId)
        {
            var result = await _surveyItemService.GetSurveyItemTemplate(surveyId, null);

            return PartialView(result);
        }

        /// <summary>
        /// Obtiene la lista de encuestados segun los filtros
        /// </summary>
        /// <param name="id">Identificador de encuesta</param>
        /// <param name="careerId">Identificador de Escuela</param>
        /// <param name="facultyId">Identificador de Facultad</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("general/reporte/{id}/encuestados")]
        public async Task<IActionResult> GetSurveyUserReport(Guid id, Guid careerId, Guid facultyId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _userService.GetUsersBySurveyJobExchangeGeneralDatatable(sentParameters, id, careerId, facultyId);

            return Ok(result);
        }

        #region SURVEYITEMS

        /// <summary>
        /// Crea una nueva seccion dentro de una encuesta
        /// </summary>
        /// <param name="model">Modelo que contiene la seccion nueva</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("encuesta-seccion/crear")]
        public async Task<IActionResult> AddSection(SurveyItemViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Title))
                return BadRequest("Debe escribir un Título para la sección");

            if (!ModelState.IsValid) return BadRequest("Sucedio un Error");

            var surveyItem = new SurveyItem
            {
                SurveyId = model.Id,
                Title = model.Title,
                IsLikert = model.IsLikert
            };
            await _surveyItemService.Insert(surveyItem);
            return Ok();
        }

        /// <summary>
        /// Obtiene los datos de una seccion en especifico
        /// </summary>
        /// <param name="id">Identificador de la seccion</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("encuesta-seccion/{id}/get")]
        public async Task<IActionResult> GetSection(Guid id)
        {
            var surveyItem = await _surveyItemService.Get(id);
            var result = new
            {
                surveyItem.Title,
                surveyItem.Id,
                surveyItem.IsLikert
            };

            return Ok(result);
        }

        /// <summary>
        /// Edita una seccion de la encuesta en especifico
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros a editar de la seccion</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("encuesta-seccion/editar")]
        public async Task<IActionResult> EditSection(SurveyItemViewModel model)
        {
            var surveyItem = await _surveyItemService.Get(model.Id);

            if (surveyItem == null) return BadRequest("Sucedio un error");

            if (!ModelState.IsValid) return BadRequest("Sucedio un Error");

            if (string.IsNullOrWhiteSpace(model.Title))
                return BadRequest("Debe escribir un Título para la sección");

            //Si vamos a cambiar el tipo de seccion, debemos asegurarnos que no existan preguntas
            if (surveyItem.IsLikert != model.IsLikert)
            {
                if (await _surveyItemService.HasQuestions(surveyItem.Id))
                {
                    return BadRequest("No se puede cambiar el tipo de sección (Escala Likert), ya que tiene preguntas. Debe eliminar primero las preguntas y intentarlo otra vez");
                }
            }

            surveyItem.Title = model.Title;
            surveyItem.IsLikert = model.IsLikert;

            await _surveyItemService.Update(surveyItem);
            return Ok();
        }

        /// <summary>
        /// Obtiene laos datos de una encuesta, secciones, preguntas, respuestas
        /// </summary>
        /// <param name="surveyId">Identificador de la encuesta</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("items/get/{surveyId}")]
        public async Task<IActionResult> GetItems(Guid surveyId)
        {
            var survey = await _surveyService.Get(surveyId);
            bool sended = false;
            if (survey.State != ConstantHelpers.SURVEY_STATES.NOTSENT) sended = true;
            var query = await _surveyItemService.GetBySurvey(surveyId);

            var model = query
                 .Select(x => new SurveyItemQuestionViewModel
                 {
                     Id = x.Id,
                     Title = x.Title,
                     Sended = sended,
                     IsLikert = x.IsLikert,
                     Questions = x.Questions.Select(y => new QuestionViewModel
                     {
                         Id = y.Id,
                         Type = y.Type,
                         Description = y.Description,
                         Answers = y.Answers.Select(z => new AnswerViewModel
                         {
                             Id = z.Id,
                             Description = z.Description
                         }).ToList()
                     }).ToList()
                 }).ToList();

            return PartialView("_ItemsList", model);
        }

        /// <summary>
        /// Elimina una seccion en especifico
        /// </summary>
        /// <param name="id">Identificador de la seccion de la encuesta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("item/eliminar")]
        public async Task<IActionResult> DeleteItem(Guid id)
        {
            await _surveyItemService.DeleteById(id);
            return Ok();
        }
        #endregion

        #region QUESTIONS
        /// <summary>
        /// Agrega una nueva pregunta y respuesta para una seccion de la encuesta
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros de la nueva pregunta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("registrar/pregunta/post")]
        public async Task<IActionResult> AddQuestion(QuestionCreateViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Verifique los datos ingresados");

            var surveyItem = await _surveyItemService.Get(model.SurveyItemId);

            var question = new Question
            {
                SurveyItemId = surveyItem.Id,
                Type = model.Type,
                Description = model.Description,
                Answers = new List<Answer>()
            };
            var answersQuantity = 0;

            if (model.Answers != null) answersQuantity = model.Answers.Count();

            if (model.Type == ConstantHelpers.SURVEY.UNIQUE_SELECTION_QUESTION || model.Type == ConstantHelpers.SURVEY.MULTIPLE_SELECTION_QUESTION)
            {
                if (answersQuantity < 2) return BadRequest("Agregue por lo menos dos respuestas");
                foreach (var answer in model.Answers)
                {
                    var newAnswer = new Answer
                    {
                        Description = answer.Description
                    };

                    question.Answers.Add(newAnswer);
                }
            }
            await _questionService.Insert(question);
            return Ok();
        }

        /// <summary>
        /// Edita una pregunta
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros a editar de la pregunta y respuetas</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar/pregunta/post")]
        public async Task<IActionResult> EditQuestion(QuestionEditViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var question = await _questionService.GetIncludeAnswers(model.Id);

            question.Type = model.Type;
            question.Description = model.Description;

            await _answerService.DeleteRange(question.Answers);

            var answersQuantity = 0;

            if (model.Answers != null) answersQuantity = model.Answers.Count();

            if (model.Type == ConstantHelpers.SURVEY.UNIQUE_SELECTION_QUESTION || model.Type == ConstantHelpers.SURVEY.MULTIPLE_SELECTION_QUESTION)
            {
                if (answersQuantity < 2) return BadRequest("Agregue por lo menos dos respuestas");
                foreach (var answer in model.Answers)
                {
                    var newAnswer = new Answer
                    {
                        Description = answer.Description
                    };

                    question.Answers.Add(newAnswer);
                }
            }
            await _questionService.Update(question);

            return Ok();
        }

        /// <summary>
        /// Elimina la pregunta en especifico
        /// </summary>
        /// <param name="id">Identificador de la pregunta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("preguntas/eliminar")]
        public async Task<IActionResult> DeleteQuestion(Guid id)
        {
            await _questionService.DeleteById(id);
            return Ok();
        }

        /// <summary>
        /// Obtiene la informacion de la pregunta en especifico
        /// </summary>
        /// <param name="id">Identificador de la pregunta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("pregunta/get/{id}")]
        public async Task<IActionResult> GetQuestion(Guid id)
        {
            var query = await _questionService.GetIncludeAnswers(id);

            var question = new
            {
                query.Id,
                query.SurveyItemId,
                query.Description,
                query.Type,
                Answers = query.Answers
                    .Select(x => new
                    {
                        x.Id,
                        x.Description
                    }).ToList()
            };

            return Ok(question);
        }


        /// <summary>
        /// Crea una pregunta de tipo liker dentro de un item de la encuesta
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros para la creacion de la pregunta con su respuestas</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("registrar/pregunta-likert/post")]
        public async Task<IActionResult> AddLikertQuestion(LikertQuestionCreateViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var surveyItem = await _surveyItemService.Get(model.SurveyItemId);

            if (!surveyItem.IsLikert)
            {
                return BadRequest("Esta sección no permite preguntas en Escala de Likert");
            }

            var question = new Question
            {
                SurveyItemId = surveyItem.Id,
                Type = ConstantHelpers.SURVEY.LIKERT_QUESTION,
                Description = model.Description
            };

            await _questionService.Insert(question);
            return Ok();
        }

        /// <summary>
        /// Editar una pregunta de tipo liker dentro de un item de la encuesta
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros para la edición de la pregunta con su respuestas</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar/pregunta-likert/post")]
        public async Task<IActionResult> EditLikertQuestion(LikertQuestionEditViewModel model)
        {
            var question = await _questionService.Get(model.QuestionId);

            if (question == null)
            {
                return BadRequest("Sucedio un error");
            }

            question.Description = model.Description;

            await _questionService.Update(question);
            return Ok();
        }

        /// <summary>
        /// Obtiene la información de si la sección es Likert o no
        /// </summary>
        /// <param name="surveyItemId">Identificador de la sección de la encuesta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("seccion/{surveyItemId}/validar-likert")]
        public async Task<IActionResult> SurveyItemInformation(Guid surveyItemId)
        {
            var surveyItem = await _surveyItemService.Get(surveyItemId);

            if (surveyItem == null)
                return BadRequest("No existe la sección");

            var result = new
            {
                surveyItem.Id,
                surveyItem.IsLikert
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la informacion de la pregunta, para saber si es de tipo likert
        /// </summary>
        /// <param name="questionId">Identificador de la pregunta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("pregunta/{questionId}/validar-likert")]
        public async Task<IActionResult> QuestionInformation(Guid questionId)
        {
            var question = await _questionService.Get(questionId);

            if (question == null)
                return BadRequest("No existe la pregunta");

            var surveyItem = await _surveyItemService.Get(question.SurveyItemId);

            var result = new
            {
                QuestionId = question.Id,
                IsLikert = surveyItem.IsLikert
            };

            return Ok(result);
        }
        #endregion


        [HttpPost("importar-encuesta")]
        public async Task<IActionResult> ImportSectionsFromSurvey(SurveyToImportViewModel model)
        {
            if (string.IsNullOrEmpty(model.SurveyCode))
                return BadRequest("Debe indicar el código de la encuesta de la cual desea importar");

            var currentSurvey = await _surveyService.Get(model.SurveyId);
            var surveyToImport = await _surveyService.GetByCode(model.SurveyCode, ConstantHelpers.Solution.JobExchange);

            if (surveyToImport == null || currentSurvey == null)
                return BadRequest("No se ha encontrado ninguna encuesta con ese código");

            if (currentSurvey == null)
                return BadRequest("Sucedio un error");

            var surveyItems = await _surveyItemService.GetSurveyItemsToImport(surveyToImport.Id);

            if (surveyItems.Count <= 0)
            {
                return BadRequest("La encuesta no tiene secciones para importar");
            }

            var hasSurveyItems = await _surveyService.HasSurveyItems(currentSurvey.Id);

            if (hasSurveyItems)
                return BadRequest("No se ha podido importar, ya que la encuesta ya presenta al menos una sección creada");

            foreach (var surveyItem in surveyItems)
            {
                var newSurveyItem = new SurveyItem
                {
                    Title = surveyItem.Title,
                    IsLikert = surveyItem.IsLikert,
                    SurveyId = currentSurvey.Id,
                };

                _ = await _surveyItemService.Add(newSurveyItem);

                foreach (var question in surveyItem.Questions)
                {
                    var newQuestion = new Question
                    {
                        Type = question.Type,
                        Description = question.Description,
                        SurveyItemId = newSurveyItem.Id,
                    };

                    _ = await _questionService.Add(newQuestion);

                    foreach (var answer in question.Answers)
                    {
                        var newAnswer = new Answer
                        {
                            Description = answer.Description,
                            QuestionId = newQuestion.Id,
                        };

                        _ = await _answerService.Add(newAnswer);
                    }
                }
            }

            await _surveyItemService.SaveChanges();
            return Ok();
        }

        #region Enviar Encuesta
        /// <summary>
        /// Valida la encuesta, que tenga al menos una seccio ncon una pregunta creada
        /// </summary>
        /// <param name="id">Identificador de la encuesta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("general/enviar/validate")]
        public async Task<IActionResult> ValidateSendSurvey(Guid id)
        {
            var isValid = await _surveyService.ValidateSurvey(id);
            if (isValid)
                return Ok();
            else
                return BadRequest();
        }

        /// <summary>
        /// Obtiene la vista para enviar una encuesta general
        /// </summary>
        /// <param name="id">Identificador ed la encuesta</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("general/enviar/{id}")]
        public async Task<ActionResult> SendSurvey(Guid id)
        {
            ViewBag.SurveyId = id;
            var yearDegreeTemporal = DateTime.UtcNow.Year;
            ViewBag.DegreeYear = yearDegreeTemporal;

            var survey = await _surveyService.Get(id);

            ViewBag.HasCareer = false;
            ViewBag.CurrentCareerId = Guid.Empty;
            ViewBag.CurrentCareer = "--";

            if (survey.CareerId != null)
            {
                var career = await _careerService.Get(survey.CareerId.Value);
                ViewBag.HasCareer = true;
                ViewBag.CurrentCareerId = survey.CareerId;
                ViewBag.CurrentCareer = career.Name;
            }
            if (survey.State != ConstantHelpers.SURVEY_STATES.NOTSENT)
                return RedirectToAction("Index");
            return View();
        }

        /// <summary>
        /// Obtiene una lista de los usuarios segun los filtros
        /// </summary>
        /// <param name="surveyId">Identificador de encuesta</param>
        /// <param name="rol">Indicador del rol</param>
        /// <param name="status">Indicador del estado en caso del rol ser estudiante</param>
        /// <param name="companyId">Identificador de la Empresa en caso del rol ser empresa</param>
        /// <param name="graduationTerms">Lista de los periodos de graduacion</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <param name="careerId">Identificador de Escuela Profesional</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("enviar/usuarios/{surveyId}/get")]
        public async Task<IActionResult> GetUsers(Guid surveyId, string rol, int status, Guid companyId, string graduationTerms, string searchValue = null, Guid? careerId = null)
        {
            var selectedGraduationTerms = JsonConvert.DeserializeObject<List<Guid>>(graduationTerms);

            var survey = await _surveyService.Get(surveyId);

            if (survey == null)
                return BadRequest();

            //Si la encuesta tiene carrera...asignada entonces se filtran los usuarios por carrera
            if (survey.CareerId != null)
                careerId = survey.CareerId;

            var sentParameters = _dataTablesService.GetSentParameters();

            var result = await _userService.GetSurveyJobExchangeUsersDatatable(sentParameters, companyId, status, rol, selectedGraduationTerms, searchValue, careerId, User);

            return Ok(result);
        }

        /// <summary>
        /// Envia la encuesta a una lista de usuarios
        /// </summary>
        /// <param name="surveyId">Identificador de encuesta</param>
        /// <param name="list">Lista de usuarios</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("enviar/usuarios/{surveyId}")]
        public async Task<IActionResult> SendSurveys(Guid surveyId, List<string> list)
        {

            var result = await _userService.GetSurveyUsersToSend(list);

            if (result.Count > 0)
            {
                List<SurveyUser> surveyUsers = new List<SurveyUser>();
                for (int i = 0; i < result.Count; i++)
                {
                    SurveyUser surveyUser = new SurveyUser()
                    {
                        UserId = result[i].UserId,
                        SurveyId = surveyId,
                        IsGraduated = result[i].IsGradutated,
                        SectionId = null
                    };
                    surveyUsers.Add(surveyUser);

                }
                await _surveyUserService.AddRange(surveyUsers);

                var survey = await _surveyService.Get(surveyId);

                //var userEmails = await _userService.GetAllEmails(list);

                //if (userEmails.Count > 0)
                //{
                //    var url = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";
                //    await _emailSender.SendEmailSurveyUserAsync(userEmails, url);
                //}

                survey.State = ConstantHelpers.SURVEY_STATES.SENT;
                await _surveyService.Update(survey);
                return Ok();
            }
            else
            {
                return BadRequest("No se encontraron usuarios selecionados");
            }
        }

        /// <summary>
        /// Cuenta a cuantos usuarios se enviara la encuesta para saber si lo hara por job o normal
        /// </summary>
        /// <param name="type">Indicador del tipo de boton que selecciono el usuario</param>
        /// <param name="surveyId">Identificador de encuesta</param>
        /// <param name="rol">Indicador del rol</param>
        /// <param name="status">Indicador del estado en caso del rol ser estudiante</param>
        /// <param name="companyId">Identificador de la Empresa en caso del rol ser empresa</param>
        /// <param name="graduationTerms">Lista de los periodos de graduacion</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <param name="careerId">Identificador de Escuela Profesional</param>
        /// <returns>Retorna la cantidad de usuarios a enviar</returns>
        [HttpPost("enviar/usuarios/{surveyId}/{type}")]
        public async Task<IActionResult> SendSurveys(string rol, int status, Guid companyId, string graduationTerms, string searchValue, string type, Guid surveyId , Guid? careerId = null)
        {
            var survey = await _surveyService.Get(surveyId);
            if (survey == null)
                return BadRequest("Esta encuesta no existe");
            if (survey.State == ConstantHelpers.SURVEY_STATES.SENT)
                return BadRequest("Esta encuesta ya fue enviada");

            //Si la encuesta tiene carrera...asignada entonces se filtran los usuarios por carrera
            if (survey.CareerId != null)
                careerId = survey.CareerId;

            int count = 0;
            if (type == "Filtros")
            {
                var selectedGraduationTerms = JsonConvert.DeserializeObject<List<Guid>>(graduationTerms);
                count = await _userService.CountSurveyJobExchangeUsersDatatable(companyId, status, rol, selectedGraduationTerms, searchValue, careerId, User);
            }
            else if (type == "Todos")
            {
                var emptyList = new List<Guid>();
                count = await _userService.CountSurveyJobExchangeUsersDatatable(Guid.Empty, 0, null, emptyList, null, careerId, User);
            }
            else
            {
                var role = await _roleService.GetByName(type);
                rol = role.Id;
                var emptyList = new List<Guid>();
                count = await _userService.CountSurveyJobExchangeUsersDatatable(Guid.Empty, 0, rol, emptyList, null, careerId, User);
            }
            return Ok(count);
        }

        /// <summary>
        /// Envia las encuestas a menos de 1000 usuarios
        /// </summary>
        /// <param name="type">Indicador del tipo de boton que selecciono el usuario</param>
        /// <param name="surveyId">Identificador de encuesta</param>
        /// <param name="rol">Indicador del rol</param>
        /// <param name="status">Indicador del estado en caso del rol ser estudiante</param>
        /// <param name="companyId">Identificador de la Empresa en caso del rol ser empresa</param>
        /// <param name="graduationTerms">Lista de los periodos de graduacion</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <param name="careerId">Identificador de Escuela Profesional</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("nojob/enviar/usuarios/{surveyId}/{type}")]
        public async Task<IActionResult> NotJobSurvey(string rol, int status, Guid companyId, string graduationTerms, string searchValue, string type, Guid surveyId, Guid? careerId = null)
        {
            var userEmails = new List<string>();
            var survey = await _surveyService.Get(surveyId);
            if (survey == null)
                return BadRequest("Esta encuesta no existe");
            if (survey.State == ConstantHelpers.SURVEY_STATES.SENT)
                return BadRequest("Esta encuesta ya fue enviada");

            //Si la encuesta tiene carrera...asignada entonces se filtran los usuarios por carrera
            if (survey.CareerId != null)
                careerId = survey.CareerId;

            var result = new List<SurveyUserTemplate>();
            if (type == "Filtros")
            {
                var selectedGraduationTerms = JsonConvert.DeserializeObject<List<Guid>>(graduationTerms);
                result = await _userService.GetSurveyJobExchangeUsers(companyId, status, rol, selectedGraduationTerms, searchValue, careerId, User);
            }
            else if (type == "Todos")
            {
                var emptyList = new List<Guid>();
                result = await _userService.GetSurveyJobExchangeUsers(Guid.Empty, 0, null, emptyList, null, careerId, User);
            }
            else
            {
                //Donde type puede ser Alumnos , Empresa o Todos(Ambos).
                var role = await _roleService.GetByName(type);
                rol = role.Id;
                var emptyList = new List<Guid>();
                result = await _userService.GetSurveyJobExchangeUsers(Guid.Empty, 0, rol, emptyList, null, careerId, User);
            }

            userEmails = await _userService.GetAllEmails(result.Select(x => x.UserId).ToList());

            var surveyUsers = new List<SurveyUser>();
            for (int i = 0; i < result.Count; i++)
            {
                var surveyUser = new SurveyUser()
                {
                    UserId = result[i].UserId,
                    SurveyId = surveyId,
                    IsGraduated = result[i].IsGradutated,
                    SectionId = null
                };
                surveyUsers.Add(surveyUser);
            }
            await _surveyUserService.AddRange(surveyUsers);

            //if (userEmails.Count > 0)
            //{
            //    try
            //    {
            //        var url = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";
            //        await _emailSender.SendEmailSurveyUserAsync(userEmails, url);
            //    }
            //    catch (Exception)
            //    {
            //        //NADA
            //    }
            //}
            survey.State = ConstantHelpers.SURVEY_STATES.SENT;
            await _surveyService.Update(survey);
            return Ok();
        }

        /// <summary>
        /// Envia las encuestas por job en caso de > 1000 encuestados
        /// </summary>
        /// <param name="type">Indicador del tipo de boton que selecciono el usuario</param>
        /// <param name="surveyId">Identificador de encuesta</param>
        /// <param name="rol">Indicador del rol</param>
        /// <param name="status">Indicador del estado en caso del rol ser estudiante</param>
        /// <param name="companyId">Identificador de la Empresa en caso del rol ser empresa</param>
        /// <param name="graduationTerms">Lista de los periodos de graduacion</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <param name="careerId">Identificador de Escuela Profesional</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("job/enviar/usuarios/{surveyId}/{type}")]
        public async Task<IActionResult> JobSurvey(string rol, int status, Guid companyId, string graduationTerms, string searchValue, string type, Guid surveyId, Guid? careerId = null)
        {
            var survey = await _surveyService.Get(surveyId);
            if (survey == null)
                return BadRequest("Esta encuesta no existe");
            if (survey.State == ConstantHelpers.SURVEY_STATES.SENT)
                return BadRequest("Esta encuesta ya fue enviada");
            var result = new List<SurveyUserTemplate>();


            //Si la encuesta tiene carrera...asignada entonces se filtran los usuarios por carrera
            if (survey.CareerId != null)
                careerId = survey.CareerId;

            if (type == "Filtros")
            {
                var selectedGraduationTerms = JsonConvert.DeserializeObject<List<Guid>>(graduationTerms);
                result = await _userService.GetSurveyJobExchangeUsers(companyId, status, rol, selectedGraduationTerms, searchValue, careerId, User);
            }
            else if (type == "Todos")
            {
                var emptyList = new List<Guid>();
                result = await _userService.GetSurveyJobExchangeUsers(Guid.Empty, 0, null, emptyList, null, careerId, User);
            }
            else
            {
                //Donde type puede ser Alumnos , Empresa .
                var role = await _roleService.GetByName(type);
                rol = role.Id;
                var emptyList = new List<Guid>();
                result = await _userService.GetSurveyJobExchangeUsers(Guid.Empty, 0, rol, emptyList, null, careerId, User);

            }

            survey.State = ConstantHelpers.SURVEY_STATES.INPROCESS;
            await _surveyService.Update(survey);
            var userEmails = await _userService.GetAllEmails(result.Select(x => x.UserId).ToList());

            var connectionString = _configuration.GetConnectionString(ConstantHelpers.DATABASES.CONNECTION_STRINGS.VALUES[new Tuple<int, int>(ConstantHelpers.GENERAL.DATABASES.DATABASE, ConstantHelpers.GENERAL.DATABASES.CONNECTION_STRINGS.CONNECTION_STRING)]);

            var table = ConstantHelpers.ENTITY_MODELS.INTRANET.SURVEY_USER;

            if (ConstantHelpers.GENERAL.DATABASES.DATABASE == ConstantHelpers.DATABASES.MYSQL)
            {
                table = table.Replace(".", "_");

                using (var mySqlConnection = new MySqlConnection(connectionString))
                {
                    await mySqlConnection.OpenAsync();
                    using (var mySqlTransaction = mySqlConnection.BeginTransaction())
                    {
                        using (var mySqlCommand = mySqlConnection.CreateCommand())
                        {
                            mySqlCommand.CommandText = $"INSERT INTO {table} " +
                                $"(Id , CreatedAt , SurveyId , UserId , IsGraduated)" +
                                $"VALUES( @Id , @CreatedAt, @SurveyId, @UserId, @IsGraduated)";
                            mySqlCommand.Transaction = mySqlTransaction;

                            mySqlCommand.Parameters.Add("@Id", DbType.String);
                            mySqlCommand.Parameters.Add("@SurveyId", DbType.String);
                            mySqlCommand.Parameters.Add("@UserId", DbType.String);
                            mySqlCommand.Parameters.Add("@CreatedAt", DbType.DateTime);
                            mySqlCommand.Parameters.Add("@IsGraduated", DbType.Boolean);
                            mySqlCommand.Prepare();

                            for (int i = 0; i < result.Count(); i++)
                            {
                                mySqlCommand.Parameters["@Id"].Value = Guid.NewGuid();
                                mySqlCommand.Parameters["@SurveyId"].Value = surveyId;
                                mySqlCommand.Parameters["@UserId"].Value = result[i].UserId;
                                mySqlCommand.Parameters["@CreatedAt"].Value = DateTime.UtcNow;
                                mySqlCommand.Parameters["@IsGraduated"].Value = result[i].IsGradutated ? 1 : 0;
                                await mySqlCommand.ExecuteNonQueryAsync();
                            }
                            mySqlTransaction.Commit();
                        }
                    }
                }
            }
            else
            {
                using (var sqlConnection = new SqlConnection(connectionString))
                {
                    await sqlConnection.OpenAsync();
                    using (var sqlTransaction = sqlConnection.BeginTransaction())
                    {
                        using (var sqlCommand = sqlConnection.CreateCommand())
                        {
                            sqlCommand.CommandText = $"INSERT INTO {table} " +
                                $"(Id , CreatedAt , SurveyId , UserId , IsGraduated)" +
                                $"VALUES( @Id , @CreatedAt, @SurveyId, @UserId, @IsGraduated)";
                            sqlCommand.Transaction = sqlTransaction;

                            sqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier);
                            sqlCommand.Parameters.Add("@SurveyId", SqlDbType.UniqueIdentifier);
                            sqlCommand.Parameters.Add("@UserId", SqlDbType.NVarChar, 450);
                            sqlCommand.Parameters.Add("@CreatedAt", SqlDbType.DateTime2, 7);
                            sqlCommand.Parameters.Add("@IsGraduated", SqlDbType.Bit);
                            sqlCommand.Prepare();

                            for (int i = 0; i < result.Count(); i++)
                            {
                                sqlCommand.Parameters["@Id"].Value = Guid.NewGuid();
                                sqlCommand.Parameters["@SurveyId"].Value = surveyId;
                                sqlCommand.Parameters["@UserId"].Value = result[i].UserId;
                                sqlCommand.Parameters["@CreatedAt"].Value = DateTime.UtcNow;
                                sqlCommand.Parameters["@IsGraduated"].Value = result[i].IsGradutated ? 1 : 0;
                                await sqlCommand.ExecuteNonQueryAsync();
                            }
                            sqlTransaction.Commit();
                        }
                    }
                }
            }

            survey.State = ConstantHelpers.SURVEY_STATES.SENT;
            await _surveyService.Update(survey);

            ////Comment for development and test purposes
            //if (userEmails.Count > 0)
            //{
            //    try
            //    {
            //        var url = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";
            //        await _emailSender.SendEmailSurveyUserAsync(userEmails, url);
            //    }
            //    catch (Exception)
            //    {
            //        //NADA
            //    }
            //}
            return Ok();
        }
        #endregion


        /// <summary>
        /// Obtiene un reporte ne excel de la encuesta general
        /// </summary>
        /// <param name="surveyId">Identificador de la encuesta</param>
        /// <returns>Retorna un archivo excel</returns>
        [HttpGet("general/{surveyId}/reporte-excel")]
        public async Task<IActionResult> Excel(Guid surveyId)
        {
            var survey = await _surveyService.Get(surveyId);

            if (survey.Type != ConstantHelpers.TYPE_SURVEY.GENERAL && survey.System != ConstantHelpers.Solution.JobExchange)
            {
                return BadRequest();
            }
            var dt = new DataTable
            {
                TableName = "Reporte"
            };
            //Datos de alumno
            dt.Columns.Add("Usuario");
            dt.Columns.Add("NombreCompleto");
            //dt.Columns.Add("Dni");
            //dt.Columns.Add("EscuelaProfesional");
            //Respuestas de los participantes a la encuesta
            var questionFromSurvey = await _surveyService.GetQuestions(surveyId);
            var surveyUserAnswers = await _answerByUserService.GetUserAnswersBySurvey(surveyId);
            foreach (var question in questionFromSurvey)
            {
                dt.Columns.Add(question.Question);
            }

            foreach (var surveyUser in surveyUserAnswers)
            {
                DataRow dr = dt.NewRow();
                dr["Usuario"] = surveyUser.UserName;
                dr["NombreCompleto"] = surveyUser.FullName;
                //dr["Dni"] = surveyUser.Dni;
                //dr["EscuelaProfesional"] = surveyUser.Career;
                foreach (var question in questionFromSurvey)
                {
                    var answer = string.Join(", ", surveyUser.AnswersQuestions.Where(x => x.QuestionId == question.QuestionId).Select(x => x.Answer).ToList());
                    dr[question.Question] = answer;
                }
                dt.Rows.Add(dr);
            }

            dt.AcceptChanges();

            string fileName = $"{survey.Name}.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
