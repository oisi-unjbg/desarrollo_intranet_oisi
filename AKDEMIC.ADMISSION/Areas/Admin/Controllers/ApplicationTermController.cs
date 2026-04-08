using AKDEMIC.ADMISSION.Areas.Admin.ViewModels.ApplicationTermViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using DocumentFormat.OpenXml.Bibliography;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Admin")]
    [Route("admin/procesos-admision")]
    public class ApplicationTermController : BaseController
    {
        private readonly IApplicationTermService _applicationTermService;
        private readonly IApplicationTermAdmissionTypeService _applicationTermAdmissionTypeService;
        private readonly IApplicationTermCampusService _applicationTermCampusService;
        private readonly IApplicationTermManagerService _applicationTermManagerService;
        private readonly IUserService _userService;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IApplicationTermSurveyQuestionService _applicationTermSurveyQuestionService;

        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private readonly IApplicationTermSurveyService _applicationTermSurveyService;
        private readonly IApplicationTermAdmissionFileService _applicationTermAdmissionFileService;

        public ApplicationTermController(
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IApplicationTermSurveyService applicationTermSurveyService,
            IApplicationTermAdmissionFileService applicationTermAdmissionFileService,
            IWebHostEnvironment environment,
            IDataTablesService dataTablesService,
            IApplicationTermSurveyQuestionService ApplicationTermSurveyQuestionService,
            IApplicationTermService applicationTermService,
            IApplicationTermAdmissionTypeService applicationTermAdmissionTypeService,
            IApplicationTermCampusService applicationTermCampusService,
            IApplicationTermManagerService applicationTermManagerService,
            IUserService userService
            ) : base(dataTablesService)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _applicationTermSurveyService = applicationTermSurveyService;
            _applicationTermAdmissionFileService = applicationTermAdmissionFileService;
            _hostingEnvironment = environment;
            _applicationTermSurveyQuestionService = ApplicationTermSurveyQuestionService;
            _applicationTermService = applicationTermService;
            _applicationTermAdmissionTypeService = applicationTermAdmissionTypeService;
            _applicationTermManagerService = applicationTermManagerService;
            _applicationTermCampusService = applicationTermCampusService;
            _userService = userService;
        }

        /// <summary>
        /// Retorna la vista inicial de Periodos de Admisión.
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Retorna la lista completa de periodos de admisión existentes.
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetApplicationTerms(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _applicationTermService.GetDatatable(sentParameters, search);
            return Ok(result);
        }


        /// <summary>
        /// Retorna el detalle de un periodo de admisión en base a su Id.
        /// </summary>
        /// <param name="id">Id del periodo de admisión.</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> GetApplicationTerm(Guid id)
        {
            var result = await _applicationTermService.GetApplicationTermObject(id);
            return Ok(result);
        }
        /// <summary>
        /// Método para registrar un nuevo periodo de admisión.
        /// </summary>
        /// <param name="model">Objeto con los datos del periodo de admisión.</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("registrar/post")]
        public async Task<IActionResult> Create(ApplicationTermFieldsViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Verifique la información ingresada");

            var applicationTerm = new ApplicationTerm
            {
                Name = model.Description,
                TermId = model.TermId,
                ReinscriptionDays = model.AllowReinscription ? model.ReinscriptionDays : 0
            };

            applicationTerm.StartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate);
            applicationTerm.EndDate = ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);
            //
            applicationTerm.ExtraStartDate = !string.IsNullOrEmpty(model.ExtraStartDate) ? (DateTime?)ConvertHelpers.DatetimepickerToUtcDateTime(model.ExtraStartDate) : null;
            applicationTerm.ExtraEndDate = !string.IsNullOrEmpty(model.ExtraEndDate) ? (DateTime?)ConvertHelpers.DatetimepickerToUtcDateTime(model.ExtraEndDate) : null; ;
            //
            applicationTerm.InscriptionStartDate = ConvertHelpers.DatetimepickerToUtcDateTime(model.InscriptionStartDate);
            applicationTerm.InscriptionEndDate = ConvertHelpers.DatetimepickerToUtcDateTime(model.InscriptionEndDate);

            applicationTerm.PublicationDate = ConvertHelpers.DatepickerToUtcDateTime(model.PublicationDate);

            //if (applicationTerm.StartDate <= DateTime.UtcNow && DateTime.UtcNow <= applicationTerm.EndDate)
            //{
                //applicationTerm.Status = CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE;

            //    //var active = await _applicationTermService.GetActiveTerm();
            //    //if (applicationTerm.Id != Guid.Empty && active.Id != applicationTerm.Id)
            //    //    active.Status = CORE.Helpers.ConstantHelpers.TERM_STATES.FINISHED;
            //    ////await _applicationTermService.UpdateApplicationTerm(active);
            //}
            await _applicationTermService.InsertApplicationTerm(applicationTerm);

            return Ok();
        }

        /// <summary>
        /// Activar o finaliza el periodo de aplicación
        /// </summary>
        /// <param name="id">Identificador del periodo de aplicación</param>
        /// <param name="active">Indicador de activo o inactivo</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("activar/finalizar")]
        public async Task<IActionResult> ActiveFinished(Guid id, bool active)
        {
            var applicationTerm = await _applicationTermService.GetApplicationTermById(id);
            applicationTerm.Status = active ? ConstantHelpers.TERM_STATES.ACTIVE : ConstantHelpers.TERM_STATES.FINISHED;
            await _applicationTermService.UpdateApplicationTerm(applicationTerm);
            return Ok();
        }

        /// <summary>
        /// Método para editar un periodo de admisión existente.
        /// </summary>
        /// <param name="model">Objeto con los datos del periodo de admisión.</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> Edit(ApplicationTermViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Verifique la información ingresada");

            var applicationTerm = await _applicationTermService.GetApplicationTermById(model.Id);

            applicationTerm.Name = model.Fields.Description;
            applicationTerm.TermId = model.Fields.TermId;

            applicationTerm.StartDate = ConvertHelpers.DatepickerToUtcDateTime(model.Fields.StartDate);
            applicationTerm.EndDate = ConvertHelpers.DatepickerToUtcDateTime(model.Fields.EndDate);

            applicationTerm.ExtraStartDate = !string.IsNullOrEmpty(model.Fields.ExtraStartDate) ? (DateTime?)ConvertHelpers.DatetimepickerToUtcDateTime(model.Fields.ExtraStartDate) : null;
            applicationTerm.ExtraEndDate = !string.IsNullOrEmpty(model.Fields.ExtraEndDate) ? (DateTime?)ConvertHelpers.DatetimepickerToUtcDateTime(model.Fields.ExtraEndDate) : null; ;
            //
            applicationTerm.InscriptionStartDate = ConvertHelpers.DatetimepickerToUtcDateTime(model.Fields.InscriptionStartDate);
            applicationTerm.InscriptionEndDate = ConvertHelpers.DatetimepickerToUtcDateTime(model.Fields.InscriptionEndDate);
            applicationTerm.PublicationDate = ConvertHelpers.DatepickerToUtcDateTime(model.Fields.PublicationDate);

            //if (applicationTerm.StartDate <= DateTime.UtcNow && DateTime.UtcNow <= (applicationTerm.ExtraEndDate == null ? applicationTerm.EndDate : applicationTerm.ExtraStartDate.Value))
            //{
            //    applicationTerm.Status = CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE;
            //    //var active = await _applicationTermService.GetActiveTerm();
            //    //if (applicationTerm.Id != Guid.Empty && active.Id != applicationTerm.Id)
            //    //    active.Status = CORE.Helpers.ConstantHelpers.TERM_STATES.FINISHED;
            //    ////await _applicationTermService.UpdateApplicationTerm(active);
            //}

            applicationTerm.ReinscriptionDays = model.Fields.AllowReinscription ? model.Fields.ReinscriptionDays : 0;

            await _applicationTermService.UpdateApplicationTerm(applicationTerm);

            return Ok();
        }

        /// <summary>
        /// Elimina un periodo de aplicación
        /// </summary>
        /// <param name="id">Identificador del periodo de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var term = await _applicationTermService.GetApplicationTermById(id);

            //if (term.Status != ConstantHelpers.TERM_STATES.INACTIVE) return BadRequest();

            await _applicationTermService.DeleteApplicationTerm(term);
            return Ok();
        }

        #region GESTION

        /// <summary>
        /// Vista para la gestion de la encuesta del periodo de aplicación
        /// </summary>
        /// <param name="id">Identificador del periodo de aplicación</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("gestion/{id}")]
        public async Task<IActionResult> Manage(Guid id)
        {
            var hasSurvey = await _applicationTermSurveyService.AnyByApplicationTermId(id);
            ViewBag.HasSurvey = hasSurvey;
            return View(id);
        }

        /// <summary>
        /// Obtiene una lista de los tipos de admision por periodo de aplicación
        /// </summary>
        /// <param name="id">Identificador del periodo de aplicación</param>
        /// <param name="type">Indicador del Tipo de admision</param>
        /// <param name="isAllChecked">Indicador si esta todo seleccionado</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("gestion/{id}/get")]
        public async Task<IActionResult> GetAdmissionTypesCategories(Guid id, int type, bool isAllChecked, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _applicationTermAdmissionTypeService.GetByApplicationTermId(sentParameters, id, type, isAllChecked, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de los tipos de admision por periodo de aplicación
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("gestion/campuses/{applicationTermId}/get")]
        public async Task<IActionResult> GetApplicationTermsCampuses(Guid applicationTermId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _applicationTermCampusService.GetCampusesDatatable(sentParameters, applicationTermId);

            return Ok(result);
        }

        /// <summary>
        /// Guarda el tipo de admisión del periodo de aplicación
        /// </summary>
        /// <param name="id">Identificador del tipo de admisión del periodo de aplicacion</param>
        /// <param name="model">Modelo que contiene los parametros para agregar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("gestion/{id}/guardar-modalidades")]
        public async Task<IActionResult> SaveAdmissionTypes(Guid id, ApplicationTermAdmissionTypeViewModel model)
        {
            await _applicationTermAdmissionTypeService.SaveApplicationTermAdmissionTypes(id, model.IsCheckAll, model.LstToAdd, model.LstToAvoid);
            return Ok();
        }

        /// <summary>
        /// Agrega o elimina el tipo de admision para el periodo de aplicación
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <param name="admissionTypeId">Identificador del tipo de admisión</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("gestion/{applicationTermId}/asignar-remover-modalidad")]
        public async Task<IActionResult> AddOrRemoveAdmissionTypes(Guid applicationTermId, Guid admissionTypeId)
        {
            if(await _applicationTermAdmissionTypeService.AnyPostulantByApplicationTermIdAndAdmissionTypeId(applicationTermId, admissionTypeId))
                return BadRequest("Se encontraron postulantes inscritos bajo esta modalidad");

            await _applicationTermAdmissionTypeService.AddRemoveApplicationTermAdmissionType(applicationTermId, admissionTypeId);
            return Ok();
        }

        /// <summary>
        /// Agrega o elimina el tipo de admision para el periodo de aplicación
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <param name="examCampusId">Identificador del campus del examen</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("gestion/campuses/{applicationTermId}/asignar-remover-campus")]
        public async Task<IActionResult> AddOrRemoveCampuses(Guid applicationTermId, Guid examCampusId, int type)
        {
            var result = await _applicationTermCampusService.AddRemoveApplicationTermExamCampusId(applicationTermId, examCampusId, type);
            if (!result.Item1)
                return BadRequest(result.Item2);

            return Ok();
        }

        /// <summary>
        /// Obtiene el tipo de admisión por periodo de aplicación 
        /// </summary>
        /// <param name="id">Identificador del periodo de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("gestion/{id}/getselected")]
        public async Task<IActionResult> GetSelectedAdmissionTypesCategories(Guid id)
        {
            var result = await _applicationTermAdmissionTypeService.GetByApplicationTermId(id);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de los tipos de admisión por periodo de aplicación
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("gestion/{applicationTermId}/get-agregados-datatable")]
        public async Task<IActionResult> GetSelectedAdmissionTypesCategoriesDatatable(Guid applicationTermId, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _applicationTermAdmissionTypeService.GeApplicationTermAdmissionTypesDatatable(sentParameters, applicationTermId,searchValue);
            return Ok(result);
        }

        #endregion

        #region ENCARGADOS

        /// <summary>
        /// Obtiene la vista de encargados
        /// </summary>
        /// <param name="id">Identificador del Periodo de aplicación</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("encargados/{id}")]
        public IActionResult Managers(Guid id)
        {
            return View(id);
        }

        /// <summary>
        /// Obtiene la lista de encargados para el periodo de aplicación
        /// </summary>
        /// <param name="id">Identificador del Periodo de aplicación</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("encargados/{id}/get-table")]
        public async Task<IActionResult> GetManagers(Guid id, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var managers = await _applicationTermManagerService.GetByApplicationTermIdDataTable(sentParameters, id, searchValue);
            return Ok(managers);
        }

        /// <summary>
        /// Obtiene el reporte de los encargados por periodo de aplicación
        /// </summary>
        /// <param name="id">Identificador del periodo de aplicación</param>
        /// <returns>Retorna un archivo PDF</returns>
        [HttpGet("encargados/{id}/get-pdf")]
        public async Task<IActionResult> GetManagersPdf(Guid id)
        {
            var managers = await _applicationTermManagerService.GetByApplicationTermId(id);
            var model = new PdfViewModel<ApplicationTermManager>
            {
                Title = $"Encargados del proceso de admisión",
                Img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                Rows = managers
            };
            DinkToPdf.GlobalSettings globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"Listado de encargados del proceso de admisión"
            };

            string viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/ApplicationTerm/ManagersPdf.cshtml", model);

            DinkToPdf.ObjectSettings objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" }
            };

            DinkToPdf.HtmlToPdfDocument pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            byte[] fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", $"{globalSettings.DocumentTitle}.pdf");
        }

        /// <summary>
        /// Obtiene el reporte de encargados por periodo de aplicación
        /// </summary>
        /// <param name="id">Identificador del periodo de aplicación</param>
        /// <returns>Retorna un reporte en formato Excel</returns>
        [Route("encargados/{id}/get-excel")]
        public async Task<IActionResult> GetManagersExcel(Guid id)
        {
            var managers = await _applicationTermManagerService.GetByApplicationTermId(id);
            var dt = new DataTable
            {
                TableName = $"Listado"
            };

            dt.Columns.Add("Alumno");
            dt.Columns.Add("Dni");
            dt.Columns.Add("Responsabilidad");

            foreach (var item in managers)
                dt.Rows.Add(
                    item.User.FullName,
                    item.User.UserName,
                    item.Description);

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
            var fileName = $"encargados del proceso de admisión.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado encargados", img);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }

        }

        /// <summary>
        /// Obtiene el encargado en especifico por periodo de aplicación
        /// </summary>
        /// <param name="appTermId">Periodo de aplicación</param>
        /// <param name="id">Identiicador del encargado</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("encargados/{appTermId}/get/{id}")]
        public async Task<IActionResult> GetManager(Guid appTermId, Guid id)
        {
            var manager = await _applicationTermManagerService.Get(id);
            if (manager == null)
                return BadRequest("No se encontró al encargado seleccionado.");

            var user = await _userService.Get(manager.UserId);
            var result = new
            {
                id = manager.Id,
                description = manager.Description,
                userId = manager.UserId,
                fullName = user.FullName
            };

            return Ok(result);
        }

        /// <summary>
        /// Crea los un encargado de periodo de aplicación
        /// </summary>
        /// <param name="id">Identificador del periodo de aplicación</param>
        /// <param name="model">Modelo que contiene la informacion de encargado</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("encargados/{id}/create")]
        public async Task<IActionResult> CreateManager(Guid id, ManagerViewModel model)
        {
            var exist = await _applicationTermManagerService.AnyByApplicationTerm(id, model.UserId);
            if (exist)
                return BadRequest("Ya el docente está asignado como encargado para este proceso.");
            await _applicationTermManagerService.Insert(new ApplicationTermManager
            {
                Description = model.Description,
                ApplicationTermId = id,
                UserId = model.UserId,
            });
            return Ok();
        }

        /// <summary>
        /// Edita un encargado del periodo de aplicación
        /// </summary>
        /// <param name="id">Identificador del periodo de aplicación</param>
        /// <param name="model">Modelo que contiene la informacion de encargado</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("encargados/{id}/edit")]
        public async Task<IActionResult> EditManager(Guid id, ManagerViewModel model)
        {
            var appmanager = await _applicationTermManagerService.Get(id);

            appmanager.Description = model.Description;

            await _applicationTermManagerService.Update(appmanager);
            return Ok();
        }

        /// <summary>
        /// Eliminina el encargado del periodo de aplicación
        /// </summary>
        /// <param name="id">Identificador del encargado del periodo de aplicación</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("encargados/delete")]
        public async Task<IActionResult> DeleteManager(Guid id)
        {
            await _applicationTermManagerService.DeleteById(id);
            return Ok();
        }
        #endregion

        /// <summary>
        /// Obtiene una lista de los archivos cargados por periodo de aplicación
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("archivos-cargados/get")]
        public async Task<IActionResult> GetApplicationTermAdmissionFiles(Guid applicationTermId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _applicationTermAdmissionFileService.GetDatatable(parameters, applicationTermId);
            return Ok(result);
        }

        #region CUESTIONARIO

        /// <summary>
        /// Obtiene la encuesta del periodo de aplicación
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("gestion/{applicationTermId}/cuestionario")]
        public async Task<IActionResult> Survey(Guid applicationTermId)
        {
            if (!await _applicationTermSurveyService.AnyByApplicationTermId(applicationTermId))
                return RedirectToAction(nameof(Manage), new { id = applicationTermId });

            var survey = await _applicationTermSurveyService.GetByApplicationTermId(applicationTermId);
            var anyUser = await _applicationTermSurveyService.AnySurveyUser(survey.Id);

            var model = new SurveyViewModel
            {
                Id = survey.Id,
                ApplicationTermId = applicationTermId,
                Name = survey.Name,
                AnyAnswerByUser = anyUser
            };

            return View(model);
        }

        /// <summary>
        /// Crea una encuesta para el periodo de aplicación
        /// </summary>
        /// <param name="model">Modelo que contiene la información para la encuesta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("gestion/{applicationTermId}/cuestionario/crear")]
        public async Task<IActionResult> CreateSurvey(SurveyViewModel model)
        {
            if (await _applicationTermSurveyService.AnyByApplicationTermId(model.ApplicationTermId))
                return BadRequest("El proceso de admisión ya tiene un cuestionario asociado.");

            var survey = new ApplicationTermSurvey
            {
                Name = model.Name,
                ApplicationTermId = model.ApplicationTermId
            };

            await _applicationTermSurveyService.Insert(survey);
            return Ok();

        }
        /// <summary>
        /// Obtiene las preguntas de la encuesta
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de aplicación</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("gestion/{applicationTermId}/cuestionario/preguntas")]
        public async Task<IActionResult> GetSurveyQuestions(Guid applicationTermId)
        {
            var survey = await _applicationTermSurveyService.GetByApplicationTermId(applicationTermId);
            var questions = await _applicationTermSurveyQuestionService.GetQuestionsBySurveyId(survey.Id);
            var anyUser = await _applicationTermSurveyService.AnySurveyUser(survey.Id);

            var model = new SurveyViewModel
            {
                Id = survey.Id,
                Name = survey.Name,
                AnyAnswerByUser = anyUser
            };

            model.SurveyQuestions = questions.OrderBy(x => x.CreatedAt).Select(x => new SurveyQuestionViewModel
            {
                Description = x.Description,
                Type = x.Type,
                Id = x.Id,
                SurveyId = x.ApplicationTermSurveyId,
                SurveyAnswers = x.ApplicationTermSurveyAnswers.OrderBy(x => x.Description).Select(y => new SurveyAnswerViewModel
                {
                    Id = y.Id,
                    Description = y.Description
                }).ToList()
            }).ToList();

            return PartialView(model);
        }

        /// <summary>
        /// Guarda las preguntas y respuesta de la encuesta
        /// </summary>
        /// <param name="model">Modelo que contieen la información de las preguntas y respuestas para la encuesta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("gestion/{applicationTermId}/cuestionario/preguntas/crear")]
        public async Task<IActionResult> CreateSurveyQuestion(SurveyQuestionViewModel model)
        {

            if (await _applicationTermSurveyService.AnySurveyUser(model.SurveyId))
                return BadRequest("La encuesta tiene postulantes asociados.");

            var question = new ApplicationTermSurveyQuestion
            {
                ApplicationTermSurveyId = model.SurveyId,
                Type = model.Type,
                Description = model.Description
            };

            if (model.Type == ConstantHelpers.ADMISSION_APPLICATION_TERM_SURVEY.APPLICATION_TERM_QUESTION_TYPE.SELECT_QUESTION)
            {
                if (model.SurveyAnswers == null || !model.SurveyAnswers.Any())
                    return BadRequest("Es necesario ingresar las respuestas.");

                question.ApplicationTermSurveyAnswers = model.SurveyAnswers.Select(x => new ApplicationTermSurveyAnswer
                {
                    Description = x.Description
                }).ToList();
            }

            await _applicationTermSurveyQuestionService.Insert(question);
            return Ok();
        }

        /// <summary>
        /// Obtiene la informacion de la pregunta y sus respuestas
        /// </summary>
        /// <param name="id">Identificador del la pregunta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("gestion/{applicationTermId}/cuestionario/preguntas/get")]
        public async Task<IActionResult> GetSurveyQuestion(Guid id)
        {
            var question = await _applicationTermSurveyQuestionService.Get(id);
            var answers = await _applicationTermSurveyQuestionService.GetAnswersByQuestionId(question.Id);
            question.ApplicationTermSurveyAnswers = answers;

            var result = new
            {
                question.Id,
                question.Description,
                question.Type,
                answers = answers.Select(x => new
                {
                    x.Description
                }).ToList()
            };

            return Ok(result);
        }

        /// <summary>
        /// Edita las preguntas y respuestas de la encuesta
        /// </summary>
        /// <param name="model">Modelo que contiene la información la pregutna y respuesta de la encuesta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("gestion/{applicationTermId}/cuestionario/preguntas/editar")]
        public async Task<IActionResult> EditSurveyQuestion(SurveyQuestionViewModel model)
        {
            if (await _applicationTermSurveyService.AnySurveyUser(model.SurveyId))
                return BadRequest("La encuesta tiene postulantes asociados.");

            var question = await _applicationTermSurveyQuestionService.Get(model.Id.Value);

            if (model.Type == ConstantHelpers.ADMISSION_APPLICATION_TERM_SURVEY.APPLICATION_TERM_QUESTION_TYPE.SELECT_QUESTION)
            {
                if (model.SurveyAnswers == null || !model.SurveyAnswers.Any())
                    return BadRequest("Es necesario ingresar las respuestas.");

                await _applicationTermSurveyQuestionService.DeleteAnswers(question.Id);

                question.ApplicationTermSurveyAnswers = model.SurveyAnswers.Select(x => new ApplicationTermSurveyAnswer
                {
                    Description = x.Description
                }).ToList();
            }

            question.Type = model.Type;
            question.Description = model.Description;

            await _applicationTermSurveyQuestionService.Update(question);

            return Ok();
        }

        /// <summary>
        /// Elimina la pregunta y sus respuestas
        /// </summary>
        /// <param name="id">Identificador de la pregunta</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("gestion/{applicationTermId}/cuestionario/preguntas/eliminar")]
        public async Task<IActionResult> DeleteSurveyQuestion(Guid id)
        {
            var question = await _applicationTermSurveyQuestionService.Get(id);

            if (await _applicationTermSurveyService.AnySurveyUser(question.ApplicationTermSurveyId))
                return BadRequest("La encuesta tiene postulantes asociados.");

            await _applicationTermSurveyQuestionService.DeleteAnswers(id);
            await _applicationTermSurveyQuestionService.Delete(question);
            return Ok();
        }

        #endregion
    }
}
