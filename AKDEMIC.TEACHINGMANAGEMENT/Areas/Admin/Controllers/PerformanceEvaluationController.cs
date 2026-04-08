using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Templates.PerformanceEvaluationUser;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.PerformanceEvaluationViewModel;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Model;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using static AKDEMIC.CORE.Structs.DataTablesStructs;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_COORDINATOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY + "," +
        ConstantHelpers.ROLES.TEACHING_QUALITY)]
    [Area("Admin")]
    [Route("admin/evaluacion-desempenio")]
    public class PerformanceEvaluationController : BaseController
    {
        private readonly IRoleService _roleService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IScaleExtraPerformanceEvaluationFieldService _scaleExtraPerformanceEvaluationFieldService;
        private readonly ITeacherService _teacherService;
        private readonly ISectionService _sectionService;
        private readonly AkdemicContext _context;
        private readonly ICourseTermService _courseTermService;
        private readonly ICourseService _courseService;
        private readonly IPerformanceEvaluationCriterionService _performanceEvaluationCriterionService;
        private readonly IPerformanceEvaluationService _performanceEvaluationService;
        private readonly IPerformanceEvaluationUserService _performanceEvaluationUserService;
        private readonly IFacultyService _facultyService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IUserService _userService;
        private readonly ICareerService _careerService;
        private readonly ITextSharpService _textSharpService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IAcademicDepartmentService _academicDepartmentService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IPerformanceEvaluationRatingScaleService _performanceEvaluationRatingScaleService;
        private readonly IConverter _converter;
        private readonly IPerformanceEvaluationRubricService _performanceEvaluationRubricService;
        private readonly IPerformanceEvaluationTemplateService _performanceEvaluationTemplateService;
        protected ReportSettings _reportSettings;

        public PerformanceEvaluationController(
            IRoleService roleService,
            IDataTablesService dataTablesService,
            IScaleExtraPerformanceEvaluationFieldService scaleExtraPerformanceEvaluationFieldService,
            ITeacherService teacherService,
            ISectionService sectionService,
            AkdemicContext context,
            ICourseTermService courseTermService,
            ICourseService courseService,
            IPerformanceEvaluationCriterionService performanceEvaluationCriterionService,
            IPerformanceEvaluationService performanceEvaluationService,
            IPerformanceEvaluationUserService performanceEvaluationUserService,
            IFacultyService facultyService,
            IWebHostEnvironment hostingEnvironment,
            IUserService userService,
            ICareerService careerService,
            ITextSharpService textSharpService,
            IWebHostEnvironment webHostEnvironment,
            IAcademicDepartmentService academicDepartmentService,
            IViewRenderService viewRenderService,
            ITermService termService,
            IConfigurationService configurationService,
            IPerformanceEvaluationRatingScaleService performanceEvaluationRatingScaleService,
            IConverter converter,
            IPerformanceEvaluationRubricService performanceEvaluationRubricService,
            IPerformanceEvaluationTemplateService performanceEvaluationTemplateService,
            IOptionsSnapshot<ReportSettings> reportSettings
        ) : base(termService, configurationService)
        {
            _roleService = roleService;
            _dataTablesService = dataTablesService;
            _scaleExtraPerformanceEvaluationFieldService = scaleExtraPerformanceEvaluationFieldService;
            _teacherService = teacherService;
            _sectionService = sectionService;
            _context = context;
            _courseTermService = courseTermService;
            _courseService = courseService;
            _performanceEvaluationCriterionService = performanceEvaluationCriterionService;
            _performanceEvaluationService = performanceEvaluationService;
            _performanceEvaluationUserService = performanceEvaluationUserService;
            _facultyService = facultyService;
            _hostingEnvironment = hostingEnvironment;
            _userService = userService;
            _careerService = careerService;
            _textSharpService = textSharpService;
            _webHostEnvironment = webHostEnvironment;
            _academicDepartmentService = academicDepartmentService;
            _viewRenderService = viewRenderService;
            _performanceEvaluationRatingScaleService = performanceEvaluationRatingScaleService;
            _converter = converter;
            _performanceEvaluationRubricService = performanceEvaluationRubricService;
            _performanceEvaluationTemplateService = performanceEvaluationTemplateService;
            _reportSettings = reportSettings.Value;
        }

        /// <summary>
        /// Vista principal
        /// </summary>
        /// <returns>Retorna vista</returns>
        public ActionResult Index()
        {
            ViewBag.Date = DateTime.UtcNow.Date.ToString("dd/MM/yyyy");
            return View();
        }

        /// <summary>
        /// Obtiene la lista de las evaluaciones docente
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un objeto que contiene los datos de las evaluaciones docentes</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string searchValue)
        {
            SentParameters sentParameters = _dataTablesService.GetSentParameters();
            ReturnedData<object> result = await _performanceEvaluationService.GetPerformanceEvaluationsDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los datos de la evaluación desempeño docente
        /// </summary>
        /// <param name="id">Identificador de la evaluación de desempeño docente</param>
        /// <returns>Retorna un objeto con los datos de la evaluación de desempeño docente</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> GetPerformanceEvaluation(Guid id) => Ok(await _performanceEvaluationService.GetPerformanceEvaluation(id));

        /// <summary>
        /// Agregar una evaluación de desempeño docente
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la nueva evaluación de desempeño docente</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no agregar la evaluación de desempeño docente.</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> AddPerformanceEvaluation([Bind(Prefix = "Add")] PerformanceEvaluationViewModel model)
        {
            try
            {
                string templates = await _performanceEvaluationTemplateService.ValidateActiveTemplates(model.Target);

                if (templates != null)
                {
                    return BadRequest($"Se necesita una plantilla activa con preguntas asignadas para los roles: {templates}");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest("Verifique los datos ingresados.");
                }

                bool validation = true;

                validation = await _performanceEvaluationService.AnyPerformanceEvaluationByTag(model.Code, model.Name, null);

                if (validation)
                {
                    return BadRequest("Ya existe una encuesta con el mismo código / nombre.");
                }

                validation = await _performanceEvaluationService.AnyPerformanceEvaluationByDateRange(model.TermId, ConvertHelpers.DatepickerToUtcDateTime(model.StartDate), ConvertHelpers.DatepickerToUtcDateTime(model.EndDate), null);

                if (validation)
                {
                    return BadRequest("Ya existe una encuesta activa en el rango de tiempo seleccionado.");
                }

                var activeTemplates = await _performanceEvaluationTemplateService.GetPerformanceEvaluationTemplateActive(model.Target);

                var code = await _performanceEvaluationService.GetNewCode(model.TermId);

                PerformanceEvaluation entity = new PerformanceEvaluation()
                {
                    Code = code,
                    Name = model.Name,
                    TermId = model.TermId,
                    EndDate = ConvertHelpers.DatepickerToUtcDateTime(model.EndDate),
                    StartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate),
                    Target = model.Target,
                    RelatedPerformanceEvaluationTemplates = activeTemplates.Select(x => new RelatedPerformanceEvaluationTemplate
                    {
                        PerformanceEvaluationTemplateId = x.Id
                    }).ToList()
                };

                await _performanceEvaluationService.Insert(entity);

                return Ok("Encuesta creada satisfactoriamente.");
            }
            catch (Exception)
            {
                return BadRequest("Error al agregar la encuesta.");
            }
        }

        /// <summary>
        /// Edita una evaluación de desempeño docente
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados de la evaluación de desempeño docente</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no editar la evaluación de desempeño docente.</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> EditPerformanceEvaluation([Bind(Prefix = "Edit")] PerformanceEvaluationViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest("Verifique los datos ingresados.");
                }

                if (await _performanceEvaluationService.AnyPerformanceEvaluationByTag(model.Code, model.Name, model.Id))
                {
                    return BadRequest("Ya existe una encuesta con el mismo código / nombre.");
                }

                var validation = await _performanceEvaluationService.AnyPerformanceEvaluationByDateRange(model.TermId, ConvertHelpers.DatepickerToUtcDateTime(model.StartDate), ConvertHelpers.DatepickerToUtcDateTime(model.EndDate), model.Id);

                if (validation)
                {
                    return BadRequest("Ya existe una encuesta activa en el rango de tiempo seleccionado.");
                }

                PerformanceEvaluation entity = await _performanceEvaluationService.Get(model.Id.Value);
                if (entity == null)
                {
                    return BadRequest("Encuesta no encontrada.");
                }

                entity.Name = model.Name;
                entity.TermId = model.TermId;
                entity.StartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate);
                entity.EndDate = ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);

                await _performanceEvaluationService.Update(entity);
                return Ok("Encuesta actualizada satisfactoriamente.");
            }
            catch (Exception)
            {
                return BadRequest("Error al editar la encuesta.");
            }
        }

        /// <summary>
        /// Edita la fecha de finalización de la evaluación de desempeño docente
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados de la evaluación de desempeño docente</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no extender la evaluación de desempeño docente.</returns>
        [HttpPost("ampliar-fecha")]
        public async Task<IActionResult> ExtendEndDate(PerformanceEvaluationViewModel model)
        {
            var entity = await _performanceEvaluationService.Get(model.Id.Value);
            if (entity == null)
            {
                return BadRequest("Encuesta no encontrada.");
            }

            if (DateTime.UtcNow.Date > entity.EndDate.Date)
                return BadRequest("No se puede extender una encuesta ya finalizada");

            var endDate = ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);

            if (entity.StartDate.Date > endDate)
                return BadRequest("La fecha fin no puede ser menor a la fecha de inicio.");

            var validation = await _performanceEvaluationService.AnyPerformanceEvaluationByDateRange(model.TermId, entity.StartDate, ConvertHelpers.DatepickerToUtcDateTime(model.EndDate), null);

            if (validation)
            {
                return BadRequest("Ya existe una encuesta activa en el rango de tiempo seleccionado.");
            }

            entity.EndDate = endDate;
            await _performanceEvaluationService.Update(entity);
            return Ok("Encuesta extendida satisfactoriamente.");
        }

        /// <summary>
        /// Elimina la evaluación de desempeño docente
        /// </summary>
        /// <param name="id">Identificador de la evaluación de desempeño docente</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar la evaluación de desempeño docente.</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> DeleteEvaluation(Guid id)
        {
            try
            {
                if (await _performanceEvaluationService.EvaluationHasResponses(id))
                    return BadRequest("La evaluación tiene respuestas asociadas.");

                await _performanceEvaluationService.DeleteRelatedPerformanceEvaluation(id);
                await _performanceEvaluationService.DeleteById(id);
                return Ok("La encuesta ha sido eliminada.");
            }
            catch (Exception)
            {
                return BadRequest("Error al eliminar la encuesta.");
            }
        }

        /// <summary>
        /// Vista donde se muestran los departamentos académicos
        /// </summary>
        /// <param name="templateId">Identificador de la evaluación de desempeño docente</param>
        /// <returns></returns>
        [HttpGet("plantilla/{templateId}")]
        public async Task<IActionResult> Careers(Guid templateId)
        {
            var evaluation = await _performanceEvaluationService.Get(templateId);
            var studentRole = await _roleService.GetByName(ConstantHelpers.ROLES.STUDENTS);
            var templates = await _performanceEvaluationTemplateService.GetPerformanceEvaluationTemplates(templateId);

            var studentTemplate = templates.Where(x => x.RoleId == studentRole.Id).FirstOrDefault();

            ViewBag.EnabledCriterions = studentTemplate.EnabledCriterions;
            ViewBag.TemplateId = templateId;
            ViewBag.IsQualified = DateTime.UtcNow.ToDefaultTimeZone().Date > evaluation.EndDate.Date;
            ViewBag.IsPublished = await _scaleExtraPerformanceEvaluationFieldService.AnyByCodeAndTerm(evaluation.Code, evaluation.TermId);
            ViewBag.EvaluationName = $"{evaluation.Name}, Fec. Inicio : {evaluation.StartDate.ToDateFormat()} - Fec. Fin : {evaluation.EndDate.ToDateFormat()}";

            return View();
        }

        /// <summary>
        /// Vista donde ese muestran las secciones que tienen encuestas pendientes
        /// </summary>
        /// <param name="templateId">Identificador de la evaluación de desempeño docente</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <returns>Retorna la vista</returns>
        [HttpGet("plantilla/{templateId}/departamento-academico/{academicDepartmentId}/secciones")]
        [HttpGet("plantilla/{templateId}/departamento-academico/secciones")]
        public IActionResult Sections(Guid templateId, Guid academicDepartmentId)
        {
            ViewBag.TemplateId = templateId;
            ViewBag.AcademicDepartmentId = academicDepartmentId;
            return View();
        }

        /// <summary>
        /// Obtiene las secciones con encuentas pendientes en base a los siguientes parámetros
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <param name="searchValue">texto de búsqueda</param>
        /// <returns>Retorna un objeto con los datos de las secciones para ser usado en tablas</returns>
        [HttpGet("get-secciones")]
        public async Task<IActionResult> GetSectionsReport(Guid evaluationId, Guid academicDepartmentId, Guid? curriculumId, string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _performanceEvaluationUserService.GetSectionsReportDatatable(parameters, evaluationId, academicDepartmentId, curriculumId, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de departamentos académicos
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un objeto con los datos de los departamentos académicos para ser usado en tablas</returns>
        [HttpGet("get-departamentos")]
        public async Task<IActionResult> GetCareersDatatable(string searchValue)
        {
            var data = await _academicDepartmentService.GetAll(searchValue);
            var result = data.OrderByDescending(x => x.Name).ToList();
            result.Add(new ENTITIES.Models.Scale.Entities.AcademicDepartment
            {
                Name = "Sin Asignar"
            });

            result.Reverse();

            if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY))
            {
                var user = await _userService.GetUserByClaim(User);
                result = result.Where(x => x.AcademicDepartmentDirectorId == user.Id || x.AcademicDepartmentSecretaryId == user.Id).ToList();
            }

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de plantillas asociadas a la evaluación de desempeño docente
        /// </summary>
        /// <param name="performanceEvaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <returns>Retorna un objeto con los datos de las plantillas para ser usado en tablas</returns>
        [HttpGet("{performanceEvaluationId}/get-plantillas-asociadas")]
        public async Task<IActionResult> GetRelatedTemplates(Guid performanceEvaluationId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _performanceEvaluationTemplateService.GetPerformanceEvaluationTemplatesDatatable(parameters, null, performanceEvaluationId);
            return Ok(result);
        }

        /// <summary>
        /// Vista parcial donde se muestra la vista previa de la plantilla
        /// </summary>
        /// <param name="templateId">Identificador de la plantilla</param>
        /// <returns>Retorna la vista</returns>
        [HttpGet("previsualizar/{templateId}")]
        public async Task<IActionResult> TemplatePreview(Guid templateId)
        {
            var result = await _performanceEvaluationTemplateService.GetPerformanceEvaluationWithQuestions(templateId);
            var template = await _performanceEvaluationTemplateService.Get(templateId);

            var model = new User.Models.PerformanceEvaluationTemplateViewModel.PerformanceEvaluationTemplateViewModel()
            {
                Max = result.Max,
                TemplateId = result.Id,
                Target = result.Target,
                Instructions = result.Instructions,
                Questions = result.Questions.Select(x => new User.Models.PerformanceEvaluationTemplateViewModel.PerformanceEvaluationQuestionViewModel
                {
                    CriterionId = x.PerformanceEvaluationCriterionId,
                    Id = null,
                    Value = 0,
                    QuestionId = x.Id,
                    Description = x.Description
                }).ToList()
            };

            if (template.EnabledCriterions)
            {
                var criterions = await _performanceEvaluationCriterionService.GetCriterions(templateId);

                if (criterions.Any())
                {
                    model.Criterions = criterions.Select(y => new Areas.User.Models.PerformanceEvaluationTemplateViewModel.PerformanceEvaluationCriterionViewModel
                    {
                        Id = y.Id,
                        Name = y.Name
                    }).ToList();
                }
            }

            return PartialView("Partials/_PartialTemplatePreview", model);
        }

        /// <summary>
        /// Vista en donde se lista los usuarios evaluados en base a los siguientes parámetros
        /// </summary>
        /// <param name="templateId">Identificador de la evaluación de desempeño docente</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <returns>Retorna la vista</returns>
        [HttpGet("usuarios-evaluados/{templateId}/departamento-academico")]
        [HttpGet("usuarios-evaluados/{templateId}/departamento-academico/{academicDepartmentId}")]
        public async Task<IActionResult> EvaluatedUsers(string templateId, Guid academicDepartmentId)
        {
            var academicDeparment = await _academicDepartmentService.Get(academicDepartmentId);

            if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY))
            {
                var user = await _userService.GetUserByClaim(User);
                if (academicDeparment.AcademicDepartmentDirectorId != user.Id && academicDeparment.AcademicDepartmentSecretaryId != user.Id)
                    return RedirectToAction("Careers", new { templateId = templateId });
            }

            var teacherRole = await _roleService.GetByName(ConstantHelpers.ROLES.TEACHERS);
            var evaluation = await _performanceEvaluationService.Get(Guid.Parse(templateId));

            ViewBag.toRoleId = teacherRole.Id;
            ViewBag.TemplateId = templateId;
            ViewBag.AcademicDepartmentId = academicDeparment?.Id;
            ViewBag.AcademicDepartmentName = academicDeparment?.Name;
            ViewBag.TargetEvaluation = evaluation.Target;
            return View();
        }

        /// <summary>
        /// Vista en donde se lista el ranking de los usuarios evaluados en base a los siguientes parámetros
        /// </summary>
        /// <param name="templateId">Identificador de la evaluación de desemepño docente</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <param name="top">Número máximo</param>
        /// <returns>Retorna la vista</returns>
        [HttpGet("usuarios-evaluados/{templateId}/clasificacion/departamento-academico/clasificacion/{top}")]
        public async Task<IActionResult> RankingEvaluatedUsers(string templateId, Guid academicDepartmentId, int top)
        {
            var academicDeparment = await _academicDepartmentService.Get(academicDepartmentId);
            var teacherRole = await _roleService.GetByName(ConstantHelpers.ROLES.TEACHERS);
            var evaluation = await _performanceEvaluationService.Get(Guid.Parse(templateId));

            ViewBag.toRoleId = teacherRole.Id;
            ViewBag.TemplateId = templateId;
            ViewBag.AcademicDepartmentId = academicDeparment?.Id;
            ViewBag.AcademicDepartmentName = academicDeparment?.Name;
            ViewBag.TargetEvaluation = evaluation.Target;
            ViewBag.Top = top;

            return View();
        }

        /// <summary>
        /// Obtiene la información de la evaluación de desempeño docente
        /// </summary>
        /// <param name="userId">Identificador del usuario a evaluar</param>
        /// <returns>Retorna un objeto con los datos de la evaluación de desempeño docente</returns>
        [HttpGet("encuesta/info/{userId}")]
        public async Task<IActionResult> EvaluatorInfo(string userId)
        {
            object result = await _performanceEvaluationService.GetEvaluatorInfo(userId, ConstantHelpers.ROLES.TEACHERS);
            return Ok(result);
        }

        /// <summary>
        /// Listado de los usuarios evaluados con sus resultados detalladaos (Autoridades, Estudiantes misma carrera, estudiantes diferente carrera) en base a los siguientes parámetros.
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <param name="vigesimalScale">¿Escala vigesimal?</param>
        /// <returns>Retorna un objeto con los datos de los evaluados para ser usado en tablas.</returns>
        [HttpGet("usuarios-evaluados/{evaluationId}/{academicDepartmentId}/get")]
        public async Task<IActionResult> GetEvaluatedUsers(Guid evaluationId, Guid academicDepartmentId)
        {
            var result = await _performanceEvaluationUserService.GetEvalutedTeachersDatatableClientSide(evaluationId, academicDepartmentId);
            return Ok(result);
        }

        /// <summary>
        /// Listado del top de los usuarios evaluados detallando los promedios obtenidos por parte de las autoridades y estudiantes en base a los siguientes parámetros.
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <param name="top">Top</param>
        /// <returns>Retorna un objeto con los datos de los evaluados para ser usado en tablas.</returns>
        [HttpGet("usuarios-evaluados/{evaluationId}/{academicDepartmentId}/clasificacion/get")]
        public async Task<IActionResult> GetRankingEvaluatedUsers(Guid evaluationId, Guid academicDepartmentId, int top)
        {
            var result = await _performanceEvaluationUserService.GetEvalutedTeachersDatatableClientSide(evaluationId, academicDepartmentId);
            result.Users = result.Users.OrderByDescending(x => x.TotalFinalGrade).Take(top).ToList();
            var index = 1;
            foreach (var item in result.Users)
            {
                item.Number = index;
                index++;
            }
            return Ok(result);
        }

        /// <summary>
        /// Genera un PDF con el listado de los usuarios evaluados detallando los promedios obtenidos por parte de las autoridades y estudiantes en base a los siguientes parámetros.
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <param name="top">Top</param>
        /// <returns>Retorna un archivo en formato PDF.</returns>
        [HttpGet("usuarios-evaluados/{evaluationId}/{academicDepartmentId}/clasificacion/get-pdf")]
        public async Task<IActionResult> GetRankingEvaluatedUsersPdf(Guid evaluationId, Guid academicDepartmentId, int top, bool vigesimalScale)
        {
            var evaluation = await _performanceEvaluationService.Get(evaluationId);
            var result = await _performanceEvaluationUserService.GetEvalutedTeachersDatatableClientSide(evaluationId, academicDepartmentId);
            var rubrics = await _performanceEvaluationRubricService.GetPerformanceEvaluationRubricsByEvaluation(evaluationId);
            var max = await _performanceEvaluationRubricService.GetMaxRatingScale(evaluationId);

            var header = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_HEADER_TEXT);
            var subHeader = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUBHEADER_TEXT);

            result.Users = result.Users.OrderByDescending(x => x.TotalFinalGrade).Take(top).ToList();
            var index = 1;
            foreach (var item in result.Users)
            {
                item.Number = index;
                index++;
            }

            var model = new PerformanceEvaluationPdf
            {
                AcademicDepartment = result.AcademicDepartment,
                Top = top,
                Header = header,
                SubHeader = subHeader,
                Term = result.Term,
                Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                Users = result.Users.Select(x => new PerformanceEvaluationUserPdf
                {
                    AuthorityFinalGrade = x.VigesimalFinalGradeAuthorities,
                    FinalGrade = x.VigesimalFinalGrade,
                    Number = x.Number,
                    StudentFinalGrade = x.VigesimalStudentFinalGrade,
                    UserCode = x.UserCode,
                    UserFullName = x.UserFullName,
                    Qualification = Math.Round(((100M * x.VigesimalFinalGrade) / 20M), 2, MidpointRounding.AwayFromZero),
                    Assessment = GetAssessmentText(rubrics, x.VigesimalFinalGrade, evaluation.PercentageRaitingScale)
                })
                .ToList()
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/PerformanceEValuation/Pdf/RankingEvaluatedUserPdf.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _converter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Método para obtener el texto descriptivo de la rúbrica
        /// </summary>
        /// <param name="rubrics">Listado de rúbricas</param>
        /// <param name="qualification">Calificación obtenida</param>
        /// <returns>Retorna el texto descriptivo en base a la calificación</returns>
        private string GetAssessmentText(List<PerformanceEvaluationRubric> rubrics, decimal qualification, bool percentageRaitingScale)
        {
            if (percentageRaitingScale)
                qualification = Math.Round((qualification * 100M / 20), 2, MidpointRounding.AwayFromZero);

            foreach (var rubric in rubrics)
            {
                if (qualification >= rubric.Min && qualification <= rubric.Max)
                    return rubric.Description;
            }

            return string.Empty;
        }

        /// <summary>
        /// Vista donde se listan las evaluaciones realizadas a un docente
        /// </summary>
        /// <param name="templateId">Identificador de la evaluación de desempeño docente</param>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <param name="userId">Identificador del usuario evaluado</param>
        /// <returns>Retorna la vista</returns>
        [HttpGet("usuarios-evaluados/rol/{templateId}/escuela/{careerId}/usuario/{userId}")]
        public ActionResult EvaluatedUsersByRol(string templateId, Guid careerId, string userId)
        {
            ViewBag.TemplateId = templateId;
            ViewBag.CareerId = careerId;
            ViewBag.UserId = userId;
            return View();
        }

        /// <summary>
        /// Listado de evaluaciones realizadas a un docente
        /// </summary>
        /// <param name="templateId">Identificador de la evaluacioón de desempeño docente</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <param name="userId">Identificador del usuario evaluado</param>
        /// <returns>Retorna un objeto con los datos de las evaluaciones docentes para ser usado en tablas</returns>
        [HttpGet("usuarios-evaluados/rol/{templateId}/usuario/{userId}/get")]
        public async Task<IActionResult> GetEvaluatedUsersByRol(Guid templateId, string searchValue, string userId)
        {
            SentParameters sentParameters = _dataTablesService.GetSentParameters();
            ReturnedData<object> result = await _performanceEvaluationUserService.GetEvaluatedUsers(sentParameters, templateId, userId);
            return Ok(result);
        }

        /// <summary>
        /// Vista donde se muestra la plantilla de la evaluación de desempeño docente detallando la cantidad de respuestas
        /// </summary>
        /// <param name="templateId">Identificador de la plantilla de desempeño docente</param>
        /// <param name="toUserId">Identificador del docente evaluado</param>
        /// <returns></returns>
        [HttpGet("usuarios-evaluados/{templateId}/detalle/{toUserId}")]
        public async Task<IActionResult> Result(Guid templateId, string toUserId)
        {
            var teacher = await _teacherService.GetAsync(toUserId);
            var evaluation = await _performanceEvaluationService.Get(templateId);

            ViewBag.EvaluationName = evaluation.Name;
            ViewBag.TemplateId = templateId;
            ViewBag.ToUserId = toUserId;
            ViewBag.AcademicDepartmentId = teacher.AcademicDepartmentId;

            return View();
        }

        /// <summary>
        /// Obtiene la plantilla de evaluación con los resultados por pregunta en base a los siguientes parámetros
        /// </summary>
        /// <param name="templateId">Identificador de la evaluación de desempeño docente</param>
        /// <param name="fromRoleId">Identificador del rol evaluador</param>
        /// <param name="toUserId">Identificador del usuario evaluado</param>
        /// <returns>Retorna una PartialView</returns>
        [HttpGet("usuarios-evaluados/{templateId}/{toUserId}/detalle/{fromRoleId}/seccion/{sectionId}")]
        public async Task<IActionResult> GetResult(Guid templateId, string fromRoleId, string toUserId, Guid? sectionId)
        {
            ViewData["TemplateId"] = templateId;
            ViewBag.TemplateId = templateId;
            ViewBag.FromRoleId = fromRoleId;
            ViewBag.ToUserId = toUserId;
            PerformanceEvaluationUserDetail result = await _performanceEvaluationUserService.GetResult(templateId, toUserId, fromRoleId, sectionId);
            return PartialView(result);
        }

        /// <summary>
        /// Vista donde se muestra las rúbricas habilitadas para la evaluación de desempeño docente
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <returns>Retorna la vista con el listado de rúbricas</returns>
        [HttpGet("escala-valorativa/{evaluationId}")]
        public async Task<IActionResult> Rubrics(Guid evaluationId)
        {
            ViewBag.EvaluationId = evaluationId;
            var evaluation = await _performanceEvaluationService.Get(evaluationId);
            ViewBag.PercentageRaitingScale = evaluation.PercentageRaitingScale;
            ViewBag.MaxRubric = await _performanceEvaluationRubricService.GetMaxRatingScale(evaluationId);
            return View();
        }

        /// <summary>
        /// Cambia el tipo de escala (Nota máxima o porcentual).
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación</param>
        /// <param name="percentageRaitingScale">¿Escala porcentual?</param>
        /// <returns>Retorna un estado HTTP</returns>
        [HttpPost("escala-valorativa/cambiar-valoracion")]
        public async Task<IActionResult> ChangeRubricRaitingScale(Guid evaluationId, bool percentageRaitingScale)
        {
            var evaluation = await _performanceEvaluationService.Get(evaluationId);
            var rubris = await _performanceEvaluationRubricService.GetPerformanceEvaluationRubricsByEvaluation(evaluationId);
            if (rubris.Any())
                return BadRequest("La escala valorativa ya se encuenta configurada.");

            evaluation.PercentageRaitingScale = percentageRaitingScale;
            await _performanceEvaluationService.Update(evaluation);
            return Ok();
        }

        /// <summary>
        /// Se obtiene el listado de rubricas de la evaluación de desempeño docente
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <returns>Retorna el listado de rubricas</returns>
        [HttpGet("escala-valorativa/{evaluationId}/get")]
        public async Task<IActionResult> GetRubricsDatatable(Guid evaluationId)
        {
            var rubrics = await _performanceEvaluationRubricService.GetPerformanceEvaluationRubricsByEvaluation(evaluationId);

            var result = rubrics.OrderBy(x => x.Max).Select(x => new
            {
                x.Id,
                x.Min,
                x.Max,
                x.Description,
                x.TeacherRaitingDescription
            })
            .ToList();
            return Ok(result);
        }

        /// <summary>
        /// Método para agregar una rúbrica (escala valorativa)
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la nueva rúbrica</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("escala-valorativa/{evaluationId}/agregar")]
        public async Task<IActionResult> AddRubric(RubricViewModel model)
        {

            if (await _performanceEvaluationRubricService.AnyByName(model.PerformanceEvaluationId, model.Description))
                return BadRequest("Se encontró una escala con la misma descripción");

            var rubrics = await _performanceEvaluationRubricService.GetPerformanceEvaluationRubricsByEvaluation(model.PerformanceEvaluationId);

            var conflicted = rubrics.Where(x => ((x.Max == model.Min) || (x.Max == model.Max) || (model.Max == x.Min) || (x.Min < model.Min && x.Max > model.Min) || (x.Min < model.Max && x.Max > model.Max) || (model.Min < x.Min && model.Max > x.Min) || (model.Min < x.Max && x.Max > x.Max))).FirstOrDefault();

            if (conflicted != null)
            {
                return BadRequest($"Los datos hacen conflicto con la escala {conflicted.Min}-{conflicted.Max}");
            }

            var entity = new PerformanceEvaluationRubric
            {
                Description = model.Description,
                Max = model.Max,
                Min = model.Min,
                PerformanceEvaluationId = model.PerformanceEvaluationId,
                TeacherRaitingDescription = model.TeacherRaitingDescription
            };

            await _performanceEvaluationRubricService.Insert(entity);

            return Ok();
        }

        [HttpPost("escala-valorativa/{evaluationId}/editar")]
        public async Task<IActionResult> EditRubric(RubricViewModel model)
        {
            if (await _performanceEvaluationRubricService.AnyByName(model.PerformanceEvaluationId, model.Description, model.Id))
                return BadRequest("Se encontró una escala con la misma descripción");

            var rubrics = await _performanceEvaluationRubricService.GetPerformanceEvaluationRubricsByEvaluation(model.PerformanceEvaluationId);

            var conflicted = rubrics.Where(x => x.Id != model.Id && (((x.Max == model.Min) || (x.Max == model.Max) || (model.Max == x.Min) || (x.Min < model.Min && x.Max > model.Min) || (x.Min < model.Max && x.Max > model.Max) || (model.Min < x.Min && model.Max > x.Min) || (model.Min < x.Max && x.Max > x.Max)))).FirstOrDefault();

            if (conflicted != null)
            {
                return BadRequest($"Los datos hacen conflicto con la escala {conflicted.Min}-{conflicted.Max}");
            }

            var entity = await _performanceEvaluationRubricService.Get(model.Id.Value);

            entity.Description = model.Description;
            entity.Max = model.Max;
            entity.Min = model.Min;
            entity.TeacherRaitingDescription = model.TeacherRaitingDescription;

            await _performanceEvaluationRubricService.Update(entity);

            return Ok();
        }

        /// <summary>
        /// Método para eliminar una rúbrica
        /// </summary>
        /// <param name="rubricId">Identificador de la rúbrica</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("escala-valorativa/{evaluationId}/eliminar")]
        public async Task<IActionResult> DeleteRubric(Guid rubricId)
        {
            await _performanceEvaluationRubricService.DeleteById(rubricId);
            return Ok();
        }

        /// <summary>
        /// Actualiza las rúbricas de la evaluación de desempeño docente
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados de las rúbricas</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no actualizar la solicitud de silabo.</returns>
        [HttpPost("escala-valorativa/guardar")]
        public async Task<IActionResult> SendEvaluation(List<PerformanceEvaluationRubric> model)
        {

            if (model.Count > 0)
            {
                List<PerformanceEvaluationRubric> result = await _performanceEvaluationRubricService.GetPerformanceEvaluationRubricsByEvaluation(model[0].PerformanceEvaluationId);

                for (var i = 0; i < result.Count; i++)
                {
                    await _performanceEvaluationRubricService.DeleteById(result[i].Id);
                }
            }

            for (var i = 0; i < model.Count; i++)
            {
                var rubric = new PerformanceEvaluationRubric()
                {
                    Description = model[i].Description,
                    Max = model[i].Max,
                    Min = model[i].Min,
                    PerformanceEvaluationId = model[i].PerformanceEvaluationId
                };

                await _performanceEvaluationRubricService.Insert(rubric);
            }

            return Ok();
        }

        //Reporte de Cumplimiento

        /// <summary>
        /// Vista principal del reporte de cumplimiento
        /// </summary>
        /// <returns>Retorna la vista principal</returns>
        [HttpGet("reporte-cumplimiento")]
        public IActionResult ComplianceReport()
            => View();

        /// <summary>
        /// Vista principal del reporte de cumplimiento estudiantes
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <returns>Retorna la vista</returns>
        [HttpGet("reporte-cumplimiento/{evaluationId}/estudiantes")]
        public async Task<IActionResult> StudentCompliance(Guid evaluationId)
        {
            ViewBag.EvaluationId = evaluationId;
            var evaluation = await _performanceEvaluationService.Get(evaluationId);
            return View();
        }

        /// <summary>
        /// Vista donde se muestra el listado de estudiantes con encuentas pendientes
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <returns>Retorna la vista</returns>
        [HttpGet("reporte-cumplimiento/{evaluationId}/estudiantes-detallado")]
        public async Task<IActionResult> StudentComplianceDetailed(Guid evaluationId)
        {
            var evaluation = await _performanceEvaluationService.Get(evaluationId);
            ViewBag.EvaluationId = evaluationId;
            return View();
        }

        /// <summary>
        /// Obtiene el detalle de encuestas respondidas vs encuestas totales
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <returns>Retorna un Ok con los datos</returns>
        [HttpGet("reporte-cumplimiento/{evaluationId}/total-estudiantes-detalles")]
        public async Task<IActionResult> StudentComplianceDetailedJSON(Guid evaluationId)
        {
            var result = await _performanceEvaluationService.GetSummaryStudentsByEvaluation(evaluationId);
            return Ok(result);
        }

        /// <summary>
        /// Listado de estudiantes con encuestas pendientes
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="search">Texto de búsqueda</param>
        /// <returns>Retorna un objeto ocn los datos de los estudiantes para ser usado en tablas</returns>
        [HttpGet("get-cumplimiento-detallado-estudiantes")]
        public async Task<IActionResult> GetStudentComplianceDetailed(Guid evaluationId, Guid? careerId, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _performanceEvaluationUserService.GetStudentCompliancecDetailedReportDatatable(parameters, evaluationId, careerId, search);
            return Ok(result);
        }

        /// <summary>
        /// Genera un excel con el listado de estudiantes con encuestas pendientes
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("get-cumplimiento-detallado-estudiantes-excel")]
        public async Task<IActionResult> GetStudentComplianceDetailedExcel(Guid evaluationId, Guid? careerId)
        {
            var evaluation = await _performanceEvaluationService.Get(evaluationId);
            var term = await _termService.Get(evaluation.TermId);
            var result = await _performanceEvaluationUserService.GetStudentCompliancecDetailedReport(evaluationId, careerId, null);

            result = result.OrderBy(x => x.Career).ThenBy(x => x.Fullname).ToList();

            var dt = new DataTable
            {
                TableName = "REPORTE"
            };

            dt.Columns.Add("Usuario");
            dt.Columns.Add("Nombre");
            dt.Columns.Add("Correo");
            dt.Columns.Add("Celular");
            dt.Columns.Add("Carrera");
            dt.Columns.Add("Plan de Estudio");
            dt.Columns.Add("Total");
            dt.Columns.Add("Respondidas");
            dt.Columns.Add("Pendientes");

            foreach (var item in result)
            {
                dt.Rows.Add(
                    item.Username,
                    item.Fullname,
                    item.Email,
                    item.PhoneNumber,
                    item.Career,
                    item.Curriculum,
                    item.Total,
                    item.Answered,
                    item.Pending
                    );
            }

            dt.AcceptChanges();

            string fileName = $"Reporte de estudiantes con encuestas pendientes.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var worksheet = wb.Worksheet(dt.TableName);
                worksheet.Row(1).InsertRowsAbove(5);

                var mergeRangeColumn = 'D';

                worksheet.Cell(2, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                worksheet.Cell(2, 1).Style.Font.FontSize = 12;
                worksheet.Cell(2, 1).Style.Font.Bold = true;
                worksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A2:{mergeRangeColumn}2").Merge();

                worksheet.Cell(3, 1).Value = $"ESTUDIANTES CON ENCUESTAS PENDIENTES";
                worksheet.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A3:{mergeRangeColumn}3").Merge();

                worksheet.Cell(4, 1).Value = $"{evaluation.Code}-{evaluation.Name} ({term.Name})";
                worksheet.Cell(4, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(4, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A4:{mergeRangeColumn}4").Merge();

                worksheet.Rows().AdjustToContents();
                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Vista principal del reporte cumplimiento de las autoridades
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <returns>Retorna la vista</returns>
        [HttpGet("reporte-cumplimiento/autoridades/{evaluationId}")]
        public IActionResult AuthoritiesCompliance(Guid evaluationId)
        {
            ViewBag.EvaluationId = evaluationId;
            return View();
        }

        /// <summary>
        /// Obtiene el listado evaluaciones de desempeño programadas vs evaluadas ordenadas por escuela profesional
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <returns>Retorna un objeto con los datos para su uso en tabla.</returns>
        [HttpGet("cumplimiento-estudiantes-get")]
        public async Task<IActionResult> GetStudentCompliance(Guid evaluationId)
        {
            var result = await _performanceEvaluationUserService.GetStudentComplianceReportDatatableClientSide(evaluationId);
            return Ok(result);
        }

        /// <summary>
        /// Reporte con el listado de evaluaciones de desempeño programadas vs evaluadas ordenadas por escuela profesional
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("cumplimiento-estudiantes-excel")]
        public async Task<IActionResult> GetStudentComplianceExcel(Guid evaluationId)
        {
            var result = await _performanceEvaluationUserService.GetStudentComplianceReportDatatableClientSide(evaluationId);
            var dt = new DataTable
            {
                TableName = $"Usuarios Evaluados"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Carrera");
            dt.Columns.Add("Programado");
            dt.Columns.Add("Evaluado");
            dt.Columns.Add("Estado");

            foreach (var item in result)
            {
                dt.Rows.Add(
                    $"'{item.Code}",
                    item.Career,
                    item.Programmed,
                    item.Evaluated,
                    item.Status
                    );
            }
            dt.AcceptChanges();
            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
            string fileName = $"Reporte de Usuarios Evaluados.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var worksheet = wb.Worksheet(dt.TableName);
                worksheet.Row(1).InsertRowsAbove(7);

                var mergeRangeColumn = 'E';

                //var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes(img));
                //worksheet.AddPicture(memoryStream).MoveTo(worksheet.Cell("E1")).Scale(0.5);

                worksheet.Cell(2, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                worksheet.Cell(2, 1).Style.Font.FontSize = 12;
                worksheet.Cell(2, 1).Style.Font.Bold = true;
                worksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A2:{mergeRangeColumn}2").Merge();

                worksheet.Cell(3, 1).Value = $"Reporte de Cumplimiento Estudiantes";
                worksheet.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A3:{mergeRangeColumn}3").Merge();

                worksheet.Cell(4, 1).Value = "TOTAL PROGRAMADO";
                worksheet.Cell(4, 1).Style.Font.Bold = true;
                worksheet.Cell(4, 1).Style.Font.FontSize = 11;
                worksheet.Cell(4, 2).Value = $"'{result.Sum(y => y.Programmed)}";

                worksheet.Cell(5, 1).Value = "TOTAL EVALUADO";
                worksheet.Cell(5, 1).Style.Font.Bold = true;
                worksheet.Cell(5, 1).Style.Font.FontSize = 11;
                worksheet.Cell(5, 2).Value = $"'{result.Sum(y => y.Evaluated)}";

                worksheet.Cell(6, 1).Value = "TOTAL COMPLETADO";
                worksheet.Cell(6, 1).Style.Font.Bold = true;
                worksheet.Cell(6, 1).Style.Font.FontSize = 11;
                worksheet.Cell(6, 2).Value = result.Sum(y => y.Evaluated) == 0 ? "0%" : $"'{((decimal)result.Sum(y => y.Evaluated) * 100M / (decimal)result.Sum(y => y.Programmed)):F}%";

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Listado de autoridades de cada escuela profesional donde se detalla las evaluaciones programadas vs evaluadas. Donde se indica el avance.
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <returns>Retorna un objeto para ser usado en tablas</returns>
        [HttpGet("cumplimiento-autoridades-get")]
        public async Task<IActionResult> GetAuthoritiesCompliance(Guid evaluationId, Guid facultyId)
        {
            var result = await _performanceEvaluationUserService.GetAuthoritiesComplianceReportDatatableClientSide(evaluationId);
            return Ok(result);
        }

        /// <summary>
        /// Genera un reporte donde se encuentra el listado de autoridades de cada escuela profesional donde se detalla las evaluaciones programadas vs evaluadas. Donde se indica el avance.
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("cumplimiento-autoridades-excel")]
        public async Task<IActionResult> GetAuthoritiesComplianceExcel(Guid evaluationId)
        {
            var result = await _performanceEvaluationUserService.GetAuthoritiesComplianceReportDatatableClientSide(evaluationId);
            string fileName = $"Reporte de Cumplimiento de Autoridades.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add("Resultado");
                var worksheet = wb.Worksheet("Resultado");
                var mergeRangeColumn = 'E';

                //var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes(img));
                //worksheet.AddPicture(memoryStream).MoveTo(worksheet.Cell("E1")).Scale(0.5);

                worksheet.Cell(2, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                worksheet.Cell(2, 1).Style.Font.FontSize = 12;
                worksheet.Cell(2, 1).Style.Font.Bold = true;
                worksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A2:{mergeRangeColumn}2").Merge();

                worksheet.Cell(3, 1).Value = $"Reporte de Cumplimiento de Autoridades";
                worksheet.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A3:{mergeRangeColumn}3").Merge();

                worksheet.Cell(4, 1).Value = "TOTAL PROGRAMADO";
                worksheet.Cell(4, 1).Style.Font.Bold = true;
                worksheet.Cell(4, 1).Style.Font.FontSize = 11;
                worksheet.Cell(4, 2).Value = $"'{result.Sum(y => y.Programmed)}";

                worksheet.Cell(5, 1).Value = "TOTAL EVALUADO";
                worksheet.Cell(5, 1).Style.Font.Bold = true;
                worksheet.Cell(5, 1).Style.Font.FontSize = 11;
                worksheet.Cell(5, 2).Value = $"'{result.Sum(y => y.Evaluated)}";

                worksheet.Cell(6, 1).Value = "TOTAL COMPLETADO";
                worksheet.Cell(6, 1).Style.Font.Bold = true;
                worksheet.Cell(6, 1).Style.Font.FontSize = 11;
                worksheet.Cell(6, 2).Value = result.Sum(y => y.Evaluated) == 0 || result.Sum(y => y.Programmed) == 0 ? "0%" : $"'{((decimal)result.Sum(y => y.Evaluated) * 100M / (decimal)result.Sum(y => y.Programmed)):F}%";

                worksheet.Cell(8, 1).Value = "Cargo";
                worksheet.Cell(8, 1).Style.Font.Bold = true;
                worksheet.Cell(8, 1).Style.Font.FontSize = 12;
                worksheet.Cell(8, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(8, 1).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(8, 1).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(8, 2).Value = "Apellidos y Nombres";
                worksheet.Cell(8, 2).Style.Font.Bold = true;
                worksheet.Cell(8, 2).Style.Font.FontSize = 12;
                worksheet.Cell(8, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(8, 2).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(8, 2).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(8, 3).Value = "Programado";
                worksheet.Cell(8, 3).Style.Font.Bold = true;
                worksheet.Cell(8, 3).Style.Font.FontSize = 12;
                worksheet.Cell(8, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(8, 3).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(8, 3).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(8, 4).Value = "Evaluado";
                worksheet.Cell(8, 4).Style.Font.Bold = true;
                worksheet.Cell(8, 4).Style.Font.FontSize = 12;
                worksheet.Cell(8, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(8, 4).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(8, 4).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(8, 5).Value = "Estado";
                worksheet.Cell(8, 5).Style.Font.Bold = true;
                worksheet.Cell(8, 5).Style.Font.FontSize = 12;
                worksheet.Cell(8, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(8, 5).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(8, 5).Style.Fill.BackgroundColor = XLColor.LightGray;

                var groupBy = result.GroupBy(x => x.Faculty).ToList();

                var start = 9;

                foreach (var item in groupBy)
                {
                    worksheet.Cell(start, 1).Value = item.Key;
                    worksheet.Cell(start, 1).Style.Font.Bold = true;
                    worksheet.Cell(start, 1).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 5).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Range(start, 1, start, 5).Merge();
                    start++;

                    foreach (var sb in item.Select(y => y).ToList())
                    {

                        worksheet.Cell(start, 1).Value = sb.Position;
                        worksheet.Cell(start, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(start, 1).Style.Border.OutsideBorderColor = XLColor.Black;
                        worksheet.Cell(start, 1).Style.Font.FontSize = 11;

                        worksheet.Cell(start, 2).Value = sb.FullName;
                        worksheet.Cell(start, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(start, 2).Style.Border.OutsideBorderColor = XLColor.Black;
                        worksheet.Cell(start, 2).Style.Font.FontSize = 11;

                        worksheet.Cell(start, 3).Value = sb.Programmed;
                        worksheet.Cell(start, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(start, 3).Style.Border.OutsideBorderColor = XLColor.Black;
                        worksheet.Cell(start, 3).Style.Font.FontSize = 11;

                        worksheet.Cell(start, 4).Value = sb.Evaluated;
                        worksheet.Cell(start, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(start, 4).Style.Border.OutsideBorderColor = XLColor.Black;
                        worksheet.Cell(start, 4).Style.Font.FontSize = 11;

                        worksheet.Cell(start, 5).Value = sb.IsCompleted ? "Completado" : $"Incompleto ({sb.Status}%)";
                        worksheet.Cell(start, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(start, 5).Style.Border.OutsideBorderColor = XLColor.Black;
                        worksheet.Cell(start, 5).Style.Font.FontSize = 11;

                        start++;
                    }
                }

                worksheet.Columns().AdjustToContents();
                worksheet.Rows().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }

        }

        /// <summary>
        /// Genera un reporte donde se encuentra el listado de los usuarios evaluados con sus resultados detalladaos (Autoridades, Estudiantes misma carrera, estudiantes diferente carrera) en base a los siguientes parámetros.
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <param name="vigesimalScale">¿Escala vigesimal?</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("usuarios-evaluados/{evaluationId}/escuela/{academicDepartmentId}/get-excel")]
        [HttpGet("usuarios-evaluados/{evaluationId}/escuela/get-excel")]
        public async Task<IActionResult> GetReportExcel(Guid evaluationId, Guid academicDepartmentId, bool vigesimalScale = true)
        {
            var evaluation = await _performanceEvaluationService.Get(evaluationId);
            var result = await _performanceEvaluationUserService.GetEvalutedTeachersDatatableClientSide(evaluationId, academicDepartmentId);
            var dt = new DataTable
            {
                TableName = $"Usuarios Evaluados"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Apellidos y Nombres");
            dt.Columns.Add("Tot.");
            dt.Columns.Add("Res.");
            dt.Columns.Add("PE");

            if (evaluation.Target == ConstantHelpers.PERFORMANCE_EVALUATION.TARGET.ALL)
            {
                dt.Columns.Add("Decano");
                dt.Columns.Add("Direc DA");
                dt.Columns.Add("Direc Esc");
                dt.Columns.Add("Coord RD");
                dt.Columns.Add("Coord RS");
                dt.Columns.Add("Coord Tut.");
                dt.Columns.Add("PA");
            }

            dt.Columns.Add("PF");

            if (evaluation.Target == ConstantHelpers.PERFORMANCE_EVALUATION.TARGET.ALL)
            {
                foreach (var item in result.Users)
                {
                    if (vigesimalScale)
                    {
                        dt.Rows.Add(
                        item.UserCode,
                        item.UserFullName,
                        item.StudentsEvaluation.Total,
                        item.StudentsEvaluation.Answered,
                        item.StudentsEvaluation.VigesimalFinalGrade,
                        item.VigesimalDeanFinalGrade,
                        item.VigesimalAcademicDepartmentDirectorFinalGrade,
                        item.VigesimalCareerDirectorFinalGrade,
                        item.VigesimalResearchCoordinatorFinalGrade,
                        item.VigesimalSocialResponsabilityCoordinatorFinalGrade,
                        item.VigesimalTutoringCoordinatorFinalGrade,
                        item.VigesimalFinalGradeAuthorities,
                        item.VigesimalFinalGrade
                    );
                    }
                    else
                    {
                        dt.Rows.Add(
                        item.UserCode,
                        item.UserFullName,
                        item.StudentsEvaluation.Total,
                        item.StudentsEvaluation.Answered,
                        item.StudentsEvaluation.TotalFinalGrade,
                        item.TotalDeanFinalGrade,
                        item.TotalAcademicDepartmentDirectorFinalGrade,
                        item.TotalCareerDirectorFinalGrade,
                        item.TotalResearchCoordinatorFinalGrade,
                        item.TotalSocialResponsabilityCoordinatorFinalGrade,
                        item.TotalTutoringCoordinatorFinalGrade,
                        item.TotalFinalGradeAuthorities,
                        item.TotalFinalGrade
                    );
                    }
                }
            }
            else
            {
                foreach (var item in result.Users)
                {
                    if (vigesimalScale)
                    {
                        dt.Rows.Add(
                        item.UserCode,
                        item.UserFullName,
                        item.StudentsEvaluation.Total,
                        item.StudentsEvaluation.Answered,
                        item.StudentsEvaluation.VigesimalFinalGrade,
                        item.VigesimalFinalGrade
                       );
                    }
                    else
                    {
                        dt.Rows.Add(
                        item.UserCode,
                        item.UserFullName,
                        item.StudentsEvaluation.Total,
                        item.StudentsEvaluation.Answered,
                        item.StudentsEvaluation.TotalFinalGrade,
                        item.TotalFinalGrade
                       );
                    }
                }
            }

            dt.AcceptChanges();
            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
            string fileName = $"Reporte de Usuarios Evaluados.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var worksheet = wb.Worksheet(dt.TableName);
                worksheet.Row(1).InsertRowsAbove(6);

                var mergeRangeColumn = evaluation.Target == ConstantHelpers.PERFORMANCE_EVALUATION.TARGET.ALL ? "M" : "F";

                //var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes(img));
                //worksheet.AddPicture(memoryStream).MoveTo(worksheet.Cell("E1")).Scale(0.5);

                worksheet.Cell(2, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                worksheet.Cell(2, 1).Style.Font.FontSize = 12;
                worksheet.Cell(2, 1).Style.Font.Bold = true;
                worksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A2:{mergeRangeColumn}2").Merge();

                worksheet.Cell(3, 1).Value = $"Reporte de Usuarios Evaluado ({result.AcademicDepartment})";
                worksheet.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A3:{mergeRangeColumn}3").Merge();


                worksheet.Range("A6:B6").Merge();
                worksheet.Range("C6:E6").Merge();
                if (evaluation.Target == ConstantHelpers.PERFORMANCE_EVALUATION.TARGET.ALL)
                {
                    worksheet.Range("F6:L6").Merge();
                    worksheet.Range("M6:M6").Merge();
                }
                else
                {
                    worksheet.Range("F6:F6").Merge();
                }

                worksheet.Cell(6, 3).Value = "Estudiantes";
                worksheet.Cell(6, 3).Style.Font.FontSize = 11;
                worksheet.Cell(6, 3).Style.Font.Bold = true;
                worksheet.Cell(6, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(6, 3).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                if (evaluation.Target == ConstantHelpers.PERFORMANCE_EVALUATION.TARGET.ALL)
                {
                    worksheet.Cell(6, 6).Value = "Autoridades";
                    worksheet.Cell(6, 6).Style.Font.FontSize = 11;
                    worksheet.Cell(6, 6).Style.Font.Bold = true;
                    worksheet.Cell(6, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(6, 6).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                }

                worksheet.Range($"A6:{mergeRangeColumn}6").Style.Fill.SetBackgroundColor(XLColor.BlueGray);

                worksheet.Rows().AdjustToContents();
                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }

        }

        /// <summary>
        /// Genera un reporte donde se encuentra el listado de los usuarios evaluados con sus resultados detalladaos (Autoridades, Estudiantes misma carrera, estudiantes diferente carrera) en base a los siguientes parámetros.
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <param name="vigesimalScale">¿Escala vigesimal?</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("usuarios-evaluados/{evaluationId}/escuela/{academicDepartmentId}/get-pdf")]
        [HttpGet("usuarios-evaluados/{evaluationId}/escuela/get-pdf")]
        public async Task<IActionResult> GetReportPDF(Guid evaluationId, Guid academicDepartmentId, bool vigesimalScale = true)
        {
            var evaluation = await _performanceEvaluationService.Get(evaluationId);
            var academicDepartment = await _academicDepartmentService.Get(academicDepartmentId);
            var model = await _performanceEvaluationUserService.GetEvalutedTeachersDatatableClientSide(evaluationId, academicDepartmentId);
            var term = await _termService.Get(evaluation.TermId);
            model.VigesimalScale = vigesimalScale;

            model.Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");
            model.PerformanceEvaluation = $"{evaluation.Name} ({term.Name})";
            model.AcademicDepartment = academicDepartment is null ? "Sin Asignar" : academicDepartment.Name;
            model.Target = evaluation.Target;

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"EVALUACIÓN DOCENTE"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/PerformanceEvaluation/Pdf/UsersEvaluatedResultPDF.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _converter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", $"{evaluation.Name}.pdf");
        }

        /// <summary>
        /// Se genera un reporte en donde se detalla la cantidad de respuestas por cada pregunta agrupado por los departamentos académicos
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <returns>Retorna un archivo en formato EXCEl</returns>
        [HttpGet("{evaluationId}/reporte-estadistico-satisfaccion-estudiante-curso")]
        public async Task<IActionResult> GetStatisticalReportCourseTeacherPerformance(Guid evaluationId)
        {
            var result = await _performanceEvaluationUserService.GetStatisticalReportCareerTeacherPerformance(evaluationId, User);
            var maxColumns = ((result.Max + 1) * result.Questions.Count) + 3;

            string fileName = $"Reporte de Usuarios Evaluados.xlsx";
            using (var wb = new XLWorkbook())
            {
                #region CUADRO ESTADÍSTICO

                var worksheet = wb.Worksheets.Add("CUADRO ESTADÍSTICO");
                worksheet.Cell(1, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                worksheet.Cell(1, 1).Style.Font.FontSize = 12;
                worksheet.Cell(1, 1).Style.Font.Bold = true;
                worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(1, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range(1, 1, 1, maxColumns).Merge();


                worksheet.Cell(2, 1).Value = "CUADRO ESTADÍSTICO DE SATISFACCÍON DE ESTUDIANTES POR DEPARTAMENTO ACADÉMICO";
                worksheet.Cell(2, 1).Style.Font.FontSize = 11;
                worksheet.Cell(2, 1).Style.Font.Bold = true;
                worksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range(2, 1, 2, maxColumns).Merge();


                worksheet.Cell(3, 1).Value = $"AÑO ACADÉMICO {result.Term}";
                worksheet.Cell(3, 1).Style.Font.FontSize = 10;
                worksheet.Cell(3, 1).Style.Font.Bold = true;
                worksheet.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range(3, 1, 3, maxColumns).Merge();


                worksheet.Cell(4, 1).Value = $"Fecha de Reporte : {DateTime.UtcNow.ToLocalDateTimeFormat()}";
                worksheet.Cell(4, 1).Style.Font.FontSize = 10;
                worksheet.Cell(4, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(4, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range(4, 1, 4, maxColumns).Merge();

                //Tabla

                worksheet.Cell(7, 1).Value = $"COD.";
                worksheet.Cell(7, 1).Style.Font.FontSize = 11;
                worksheet.Cell(7, 1).Style.Font.Bold = true;
                //worksheet.Range(6, 1, 8, 1).Merge();
                worksheet.Range(6, 1, 8, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Range(6, 1, 8, 1).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Range(6, 1, 8, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Range(6, 1, 8, 1).Style.Border.OutsideBorderColor = XLColor.Black;


                worksheet.Cell(7, 2).Value = $"DEPARTAMENTO ACADÉMICO";
                worksheet.Cell(7, 2).Style.Font.FontSize = 11;
                worksheet.Cell(7, 2).Style.Font.Bold = true;
                //worksheet.Range(6, 2, 8, 2).Merge();
                worksheet.Range(6, 2, 8, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Range(6, 2, 8, 2).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Range(6, 2, 8, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Range(6, 2, 8, 2).Style.Border.OutsideBorderColor = XLColor.Black;

                worksheet.Cell(7, 3).Value = $"FACULTAD";
                worksheet.Cell(7, 3).Style.Font.FontSize = 11;
                worksheet.Cell(7, 3).Style.Font.Bold = true;
                //worksheet.Range(6, 3, 8, 3).Merge();
                worksheet.Range(6, 3, 8, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Range(6, 3, 8, 3).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Range(6, 3, 8, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Range(6, 3, 8, 3).Style.Border.OutsideBorderColor = XLColor.Black;

                var columnHeader = 4;
                var columnHeaderDetail = 4;
                foreach (var criterionEntity in result.Questions.GroupBy(x => x.CriterionId).ToList())
                {
                    var criterion = criterionEntity.Select(y => y.Criterion).FirstOrDefault();

                    var firstColumCriterion = columnHeader;
                    var lastColumnCriterion = 0;

                    worksheet.Cell(6, columnHeader).Value = criterion;
                    worksheet.Cell(6, columnHeader).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(6, columnHeader).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    worksheet.Cell(6, columnHeader).Style.Font.FontSize = 11;
                    worksheet.Cell(6, columnHeader).Style.Font.Bold = true;

                    var questions = criterionEntity.Select(y => y).ToList();

                    foreach (var question in questions)
                    {
                        worksheet.Cell(7, columnHeader).Value = question.Description;
                        worksheet.Cell(7, columnHeader).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        worksheet.Cell(7, columnHeader).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        worksheet.Cell(7, columnHeader).Style.Font.FontSize = 11;
                        worksheet.Cell(7, columnHeader).Style.Font.Bold = true;
                        worksheet.Cell(7, columnHeader).Style.Alignment.WrapText = true;
                        //worksheet.Range(7, 2, 8, 2).Merge();
                        worksheet.Columns(columnHeader, columnHeader).AdjustToContents();


                        for (int i = result.Max; i >= 1; i--)
                        {
                            worksheet.Cell(8, columnHeaderDetail).Value = ConstantHelpers.PERFORMANCE_EVALUATION.RATING_SCALE.GET_NAME(result.Max, (byte)i);
                            worksheet.Cell(8, columnHeaderDetail).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                            worksheet.Cell(8, columnHeaderDetail).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                            worksheet.Cell(8, columnHeaderDetail).Style.Font.FontSize = 10;
                            worksheet.Cell(8, columnHeaderDetail).Style.Font.Bold = true;
                            worksheet.Cell(8, columnHeaderDetail).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(8, columnHeaderDetail).Style.Border.OutsideBorderColor = XLColor.Black;
                            columnHeaderDetail++;
                        }

                        worksheet.Cell(8, columnHeaderDetail).Value = "TOTAL";
                        worksheet.Cell(8, columnHeaderDetail).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        worksheet.Cell(8, columnHeaderDetail).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        worksheet.Cell(8, columnHeaderDetail).Style.Font.FontSize = 10;
                        worksheet.Cell(8, columnHeaderDetail).Style.Font.Bold = true;
                        worksheet.Cell(8, columnHeaderDetail).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(8, columnHeaderDetail).Style.Border.OutsideBorderColor = XLColor.Black;
                        columnHeaderDetail++;

                        var columnHeaderMergue1 = columnHeader;
                        columnHeader += (result.Max + 1);
                        var columnHeaderMergue2 = columnHeader - 1;
                        worksheet.Range(7, columnHeaderMergue1, 7, columnHeaderMergue2).Merge();
                        worksheet.Range(7, columnHeaderMergue1, 7, columnHeaderMergue2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        worksheet.Range(7, columnHeaderMergue1, 7, columnHeaderMergue2).Style.Border.OutsideBorderColor = XLColor.Black;

                        lastColumnCriterion = columnHeaderMergue2;
                    }

                    worksheet.Range(6, firstColumCriterion, 6, lastColumnCriterion).Merge();
                    worksheet.Range(6, firstColumCriterion, 6, lastColumnCriterion).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Range(6, firstColumCriterion, 6, lastColumnCriterion).Style.Border.OutsideBorderColor = XLColor.Black;
                }

                var row = 9;
                var maxValue = result.Max;

                foreach (var item in result.Details)
                {
                    worksheet.Cell(row, 1).Value = "-";
                    worksheet.Cell(row, 2).Value = item.AcademicDepartment;
                    worksheet.Cell(row, 3).Value = item.Faculty;

                    worksheet.Cell(row, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(row, 1).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(row, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(row, 2).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(row, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(row, 3).Style.Border.OutsideBorderColor = XLColor.Black;

                    var currentRow = 4;
                    foreach (var question in result.Questions)
                    {
                        for (int i = maxValue; i >= 1; i--)
                        {
                            worksheet.Cell(row, currentRow).Value = item.Responses.Where(x => x.QuestionId == question.Id && x.Value == i).Select(x => x.Quantity).FirstOrDefault();
                            worksheet.Cell(row, currentRow).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            worksheet.Cell(row, currentRow).Style.Border.OutsideBorderColor = XLColor.Black;
                            currentRow++;
                        }
                        worksheet.Cell(row, currentRow).Value = item.Responses.Where(x => x.QuestionId == question.Id).Select(x => x.Quantity).Sum();
                        worksheet.Cell(row, currentRow).Style.Font.Bold = true;
                        worksheet.Cell(row, currentRow).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        worksheet.Cell(row, currentRow).Style.Border.OutsideBorderColor = XLColor.Black;
                        currentRow++;
                    }
                    row++;
                }

                worksheet.Range(6, 1, 8, maxColumns).Style.Fill.BackgroundColor = XLColor.LightGray;
                worksheet.Columns().AdjustToContents();
                worksheet.Rows().AdjustToContents();

                #endregion

                #region CONSOLIDADO GENERAL

                var generalConsolidatedWorksheet = wb.Worksheets.Add("CONSOLIDADO GENERAL");
                generalConsolidatedWorksheet.Cell(1, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                generalConsolidatedWorksheet.Cell(1, 1).Style.Font.FontSize = 12;
                generalConsolidatedWorksheet.Cell(1, 1).Style.Font.Bold = true;
                generalConsolidatedWorksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                generalConsolidatedWorksheet.Cell(1, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                generalConsolidatedWorksheet.Range(1, 1, 1, 6).Merge();

                generalConsolidatedWorksheet.Cell(2, 1).Value = "CONSOLIDADO GENERAL";
                generalConsolidatedWorksheet.Cell(2, 1).Style.Font.FontSize = 11;
                generalConsolidatedWorksheet.Cell(2, 1).Style.Font.Bold = true;
                generalConsolidatedWorksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                generalConsolidatedWorksheet.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                generalConsolidatedWorksheet.Range(2, 1, 2, 6).Merge();

                generalConsolidatedWorksheet.Cell(3, 1).Value = $"AÑO ACADÉMICO {result.Term}";
                generalConsolidatedWorksheet.Cell(3, 1).Style.Font.FontSize = 10;
                generalConsolidatedWorksheet.Cell(3, 1).Style.Font.Bold = true;
                generalConsolidatedWorksheet.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                generalConsolidatedWorksheet.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                generalConsolidatedWorksheet.Range(3, 1, 3, 6).Merge();

                generalConsolidatedWorksheet.Cell(4, 1).Value = $"Fecha de Reporte : {DateTime.UtcNow.ToLocalDateTimeFormat()}";
                generalConsolidatedWorksheet.Cell(4, 1).Style.Font.FontSize = 10;
                generalConsolidatedWorksheet.Cell(4, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                generalConsolidatedWorksheet.Cell(4, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                generalConsolidatedWorksheet.Range(4, 1, 4, 6).Merge();

                //Table

                generalConsolidatedWorksheet.Cell(6, 1).Value = $"COD.";
                generalConsolidatedWorksheet.Cell(6, 1).Style.Font.FontSize = 11;
                generalConsolidatedWorksheet.Cell(6, 1).Style.Font.Bold = true;
                generalConsolidatedWorksheet.Cell(6, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                generalConsolidatedWorksheet.Cell(6, 1).Style.Border.OutsideBorderColor = XLColor.Black;

                generalConsolidatedWorksheet.Cell(6, 2).Value = $"DEPARTAMENTO ACADÉMICO";
                generalConsolidatedWorksheet.Cell(6, 2).Style.Font.FontSize = 11;
                generalConsolidatedWorksheet.Cell(6, 2).Style.Font.Bold = true;
                generalConsolidatedWorksheet.Cell(6, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                generalConsolidatedWorksheet.Cell(6, 2).Style.Border.OutsideBorderColor = XLColor.Black;

                generalConsolidatedWorksheet.Cell(6, 3).Value = $"FACULTAD";
                generalConsolidatedWorksheet.Cell(6, 3).Style.Font.FontSize = 11;
                generalConsolidatedWorksheet.Cell(6, 3).Style.Font.Bold = true;
                generalConsolidatedWorksheet.Cell(6, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                generalConsolidatedWorksheet.Cell(6, 3).Style.Border.OutsideBorderColor = XLColor.Black;

                generalConsolidatedWorksheet.Cell(6, 4).Value = $"NOTA";
                generalConsolidatedWorksheet.Cell(6, 4).Style.Font.FontSize = 11;
                generalConsolidatedWorksheet.Cell(6, 4).Style.Font.Bold = true;
                generalConsolidatedWorksheet.Cell(6, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                generalConsolidatedWorksheet.Cell(6, 4).Style.Border.OutsideBorderColor = XLColor.Black;

                generalConsolidatedWorksheet.Cell(6, 5).Value = $"CALIFICACIÓN";
                generalConsolidatedWorksheet.Cell(6, 5).Style.Font.FontSize = 11;
                generalConsolidatedWorksheet.Cell(6, 5).Style.Font.Bold = true;
                generalConsolidatedWorksheet.Cell(6, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                generalConsolidatedWorksheet.Cell(6, 5).Style.Border.OutsideBorderColor = XLColor.Black;

                generalConsolidatedWorksheet.Cell(6, 6).Value = $"CALIFICACIÓN PORCENTAJE";
                generalConsolidatedWorksheet.Cell(6, 6).Style.Font.FontSize = 11;
                generalConsolidatedWorksheet.Cell(6, 6).Style.Font.Bold = true;
                generalConsolidatedWorksheet.Cell(6, 6).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                generalConsolidatedWorksheet.Cell(6, 6).Style.Border.OutsideBorderColor = XLColor.Black;

                generalConsolidatedWorksheet.Range(6, 1, 6, 6).Style.Fill.BackgroundColor = XLColor.LightGray;

                var rowConsolidated = 7;
                foreach (var item in result.Details)
                {
                    generalConsolidatedWorksheet.Cell(rowConsolidated, 1).Value = "-";
                    generalConsolidatedWorksheet.Cell(rowConsolidated, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    generalConsolidatedWorksheet.Cell(rowConsolidated, 1).Style.Border.OutsideBorderColor = XLColor.Black;

                    generalConsolidatedWorksheet.Cell(rowConsolidated, 2).Value = item.AcademicDepartment;
                    generalConsolidatedWorksheet.Cell(rowConsolidated, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    generalConsolidatedWorksheet.Cell(rowConsolidated, 2).Style.Border.OutsideBorderColor = XLColor.Black;

                    generalConsolidatedWorksheet.Cell(rowConsolidated, 3).Value = item.Faculty;
                    generalConsolidatedWorksheet.Cell(rowConsolidated, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    generalConsolidatedWorksheet.Cell(rowConsolidated, 3).Style.Border.OutsideBorderColor = XLColor.Black;

                    generalConsolidatedWorksheet.Cell(rowConsolidated, 4).Value = item.RealQualification;
                    generalConsolidatedWorksheet.Cell(rowConsolidated, 4).Style.Border.OutsideBorderColor = XLColor.Black;
                    generalConsolidatedWorksheet.Cell(rowConsolidated, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                    generalConsolidatedWorksheet.Cell(rowConsolidated, 5).Value = item.Qualification;
                    generalConsolidatedWorksheet.Cell(rowConsolidated, 5).Style.Border.OutsideBorderColor = XLColor.Black;
                    generalConsolidatedWorksheet.Cell(rowConsolidated, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                    generalConsolidatedWorksheet.Cell(rowConsolidated, 6).Value = $"{item.QualificationPercentage}%";
                    generalConsolidatedWorksheet.Cell(rowConsolidated, 6).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    generalConsolidatedWorksheet.Cell(rowConsolidated, 6).Style.Border.OutsideBorderColor = XLColor.Black;
                    rowConsolidated++;
                }

                generalConsolidatedWorksheet.Columns().AdjustToContents();
                generalConsolidatedWorksheet.Rows().AdjustToContents();
                #endregion

                #region POR CRITERIO

                if (result.Criterions.Any())
                {
                    var criterionWorksheet = wb.Worksheets.Add("POR CRITERIOS");
                    criterionWorksheet.Cell(1, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                    criterionWorksheet.Cell(1, 1).Style.Font.FontSize = 12;
                    criterionWorksheet.Cell(1, 1).Style.Font.Bold = true;
                    criterionWorksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    criterionWorksheet.Cell(1, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    criterionWorksheet.Range(1, 1, 1, 5).Merge();

                    criterionWorksheet.Cell(2, 1).Value = "CONSOLIDADO DE RESULTADOS POR CRITERIOS";
                    criterionWorksheet.Cell(2, 1).Style.Font.FontSize = 11;
                    criterionWorksheet.Cell(2, 1).Style.Font.Bold = true;
                    criterionWorksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    criterionWorksheet.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    criterionWorksheet.Range(2, 1, 2, 5).Merge();

                    criterionWorksheet.Cell(3, 1).Value = $"AÑO ACADÉMICO {result.Term}";
                    criterionWorksheet.Cell(3, 1).Style.Font.FontSize = 10;
                    criterionWorksheet.Cell(3, 1).Style.Font.Bold = true;
                    criterionWorksheet.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    criterionWorksheet.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    criterionWorksheet.Range(3, 1, 3, 5).Merge();

                    criterionWorksheet.Cell(4, 1).Value = $"Fecha de Reporte : {DateTime.UtcNow.ToLocalDateTimeFormat()}";
                    criterionWorksheet.Cell(4, 1).Style.Font.FontSize = 10;
                    criterionWorksheet.Cell(4, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    criterionWorksheet.Cell(4, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    criterionWorksheet.Range(4, 1, 4, 5).Merge();

                    //Table

                    var criterionRow = 7;

                    foreach (var item in result.Details)
                    {
                        var criterionDepartmentrow = criterionRow - 1;
                        criterionWorksheet.Cell(criterionDepartmentrow, 1).Value = $"DEPARTAMENTO ACADÉMICO";
                        criterionWorksheet.Cell(criterionDepartmentrow, 1).Style.Font.FontSize = 11;
                        criterionWorksheet.Cell(criterionDepartmentrow, 1).Style.Font.Bold = true;
                        //criterionWorksheet.Range(criterionDepartmentrow, 1, criterionDepartmentrow, 2).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                        criterionWorksheet.Range(criterionDepartmentrow, 1, criterionDepartmentrow, 2).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                        criterionWorksheet.Range(criterionDepartmentrow, 1, criterionDepartmentrow, 2).Style.Border.OutsideBorderColor = XLColor.Black;
                        //criterionWorksheet.Range(criterionDepartmentrow, 1, criterionDepartmentrow, 2).Merge();

                        criterionWorksheet.Cell(criterionDepartmentrow, 3).Value = $"{item.AcademicDepartment}";
                        criterionWorksheet.Cell(criterionDepartmentrow, 3).Style.Font.FontSize = 11;
                        criterionWorksheet.Cell(criterionDepartmentrow, 3).Style.Font.Bold = true;
                        //criterionWorksheet.Range(criterionDepartmentrow, 3, criterionDepartmentrow, 4).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        criterionWorksheet.Range(criterionDepartmentrow, 3, criterionDepartmentrow, 4).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                        criterionWorksheet.Range(criterionDepartmentrow, 3, criterionDepartmentrow, 4).Style.Border.OutsideBorderColor = XLColor.Black;
                        //criterionWorksheet.Range(criterionDepartmentrow, 3, criterionDepartmentrow, 4).Merge();

                        criterionWorksheet.Cell(criterionRow, 1).Value = $"Nº";
                        criterionWorksheet.Cell(criterionRow, 1).Style.Font.FontSize = 11;
                        criterionWorksheet.Cell(criterionRow, 1).Style.Font.Bold = true;
                        criterionWorksheet.Cell(criterionRow, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        criterionWorksheet.Cell(criterionRow, 1).Style.Border.OutsideBorderColor = XLColor.Black;

                        criterionWorksheet.Cell(criterionRow, 2).Value = $"CRITERIO";
                        criterionWorksheet.Cell(criterionRow, 2).Style.Font.FontSize = 11;
                        criterionWorksheet.Cell(criterionRow, 2).Style.Font.Bold = true;
                        criterionWorksheet.Cell(criterionRow, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        criterionWorksheet.Cell(criterionRow, 2).Style.Border.OutsideBorderColor = XLColor.Black;

                        criterionWorksheet.Cell(criterionRow, 3).Value = $"CALIFICACIÓN";
                        criterionWorksheet.Cell(criterionRow, 3).Style.Font.FontSize = 11;
                        criterionWorksheet.Cell(criterionRow, 3).Style.Font.Bold = true;
                        criterionWorksheet.Cell(criterionRow, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        criterionWorksheet.Cell(criterionRow, 3).Style.Border.OutsideBorderColor = XLColor.Black;

                        criterionWorksheet.Cell(criterionRow, 4).Value = $"PORCENTAJE";
                        criterionWorksheet.Cell(criterionRow, 4).Style.Font.FontSize = 11;
                        criterionWorksheet.Cell(criterionRow, 4).Style.Font.Bold = true;
                        criterionWorksheet.Cell(criterionRow, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        criterionWorksheet.Cell(criterionRow, 4).Style.Border.OutsideBorderColor = XLColor.Black;

                        criterionWorksheet.Range(criterionDepartmentrow, 1, criterionRow, 4).Style.Fill.BackgroundColor = XLColor.LightGray;

                        criterionRow++;

                        for (int i = 0; i < result.Criterions.Count(); i++)
                        {

                            var detail = item.CriterionDetails.Where(x => x.Id == result.Criterions[i].Id).FirstOrDefault();

                            criterionWorksheet.Cell(criterionRow, 1).Value = (i + 1);
                            criterionWorksheet.Cell(criterionRow, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            criterionWorksheet.Cell(criterionRow, 1).Style.Border.OutsideBorderColor = XLColor.Black;

                            criterionWorksheet.Cell(criterionRow, 2).Value = result.Criterions[i].Name;
                            criterionWorksheet.Cell(criterionRow, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            criterionWorksheet.Cell(criterionRow, 2).Style.Border.OutsideBorderColor = XLColor.Black;

                            criterionWorksheet.Cell(criterionRow, 3).Value = detail is null ? "-" : detail.Qualification.ToString();
                            criterionWorksheet.Cell(criterionRow, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            criterionWorksheet.Cell(criterionRow, 3).Style.Border.OutsideBorderColor = XLColor.Black;

                            criterionWorksheet.Cell(criterionRow, 4).Value = detail is null ? "-" : $"{detail.QualificationPercentage}%";
                            criterionWorksheet.Cell(criterionRow, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            criterionWorksheet.Cell(criterionRow, 4).Style.Border.OutsideBorderColor = XLColor.Black;

                            criterionRow++;

                            if (i == result.Criterions.Count() - 1)
                            {
                                criterionRow++;
                            }
                        }

                        criterionWorksheet.Columns().AdjustToContents();
                        criterionWorksheet.Rows().AdjustToContents();
                    }
                }

                #endregion

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Vista del reporte detallado donde se muestran las preguntan contabilizando las respuestas en base a un departamento académico
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <returns>Retorna la vista</returns>
        [HttpGet("{evaluationId}/reporte-detallado")]
        public async Task<IActionResult> DetailedReportByCareer(Guid evaluationId)
        {
            var entity = await _performanceEvaluationService.Get(evaluationId);
            var term = await _termService.Get(entity.TermId);

            ViewBag.EvaluationId = evaluationId;
            ViewBag.PerformanceEvaluation = $"{entity.Name}-{term.Name}";

            return View();
        }

        /// <summary>
        /// Obtiene las preguntas realizadas en la evalución contabilizando sus respuestas en base a los siguientes parámetros
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <returns>Retorna un PartialView</returns>
        [HttpGet("{evaluationId}/reporte-detallado/get-chart")]
        public async Task<IActionResult> GetChartDetailedreportByCareer(Guid evaluationId, Guid academicDepartmentId)
        {
            var result = await _performanceEvaluationService.GetDetailedReportChartJS(evaluationId, academicDepartmentId);
            return PartialView("Partials/_PartialDetailedReportCareer", result);
        }

        /// <summary>
        /// Reporte donde se obtiene el listado de las preguntas realizadas en la evalución contabilizando sus respuestas en base a los siguientes parámetros
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("{evaluationId}/reporte-detallado/get-excel")]
        public async Task<IActionResult> GetExcelDetailedReportByCareer(Guid evaluationId, Guid academicDepartmentId)
        {
            var result = await _performanceEvaluationService.GetDetailedReportChartJS(evaluationId, academicDepartmentId);

            using (var wb = new XLWorkbook())
            {
                var worksheet = wb.AddWorksheet("Evaluacion Desempeño");
                var mergeRangeColumn = 'J';

                worksheet.Cell(1, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                worksheet.Cell(1, 1).Style.Font.FontSize = 12;
                worksheet.Cell(1, 1).Style.Font.Bold = true;
                worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(1, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A1:{mergeRangeColumn}1").Merge();

                worksheet.Cell(2, 1).Value = $"EVALUACIÓN AL DESEMPEÑO DOCENTE(ESTUDIANTES) - {result.Term}";
                worksheet.Cell(2, 1).Style.Font.FontSize = 12;
                worksheet.Cell(2, 1).Style.Font.Bold = true;
                worksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A2:{mergeRangeColumn}2").Merge();

                worksheet.Cell(3, 1).Value = $"{result.Faculty}";
                worksheet.Cell(3, 1).Style.Font.FontSize = 12;
                worksheet.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A3:{mergeRangeColumn}3").Merge();

                worksheet.Cell(4, 1).Value = $"{result.AcademicDepartment}";
                worksheet.Cell(4, 1).Style.Font.FontSize = 12;
                worksheet.Cell(4, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(4, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A4:{mergeRangeColumn}4").Merge();

                var currentRow = 6;
                var mergeRangeColumnDetails = 'I';
                var indexQuestion = 1;

                foreach (var question in result.Details)
                {
                    worksheet.Cell(currentRow, 1).Value = $"PREGUNTA";
                    worksheet.Cell(currentRow, 1).Style.Font.FontSize = 12;
                    worksheet.Cell(currentRow, 1).Style.Font.Bold = true;
                    worksheet.Cell(currentRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(currentRow, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    worksheet.Range($"A{currentRow}:B{currentRow}").Merge();
                    worksheet.Range($"A{currentRow}:B{currentRow}").Style.Fill.SetBackgroundColor(XLColor.Black);
                    worksheet.Range($"A{currentRow}:B{currentRow}").Style.Font.FontColor = XLColor.White;

                    worksheet.Cell(currentRow + 1, 1).Value = $"{indexQuestion:00}";
                    worksheet.Cell(currentRow + 1, 1).Style.Font.FontSize = 25;
                    worksheet.Cell(currentRow + 1, 1).Style.Font.Bold = true;
                    worksheet.Cell(currentRow + 1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(currentRow + 1, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    worksheet.Range($"A{currentRow + 1}:B{currentRow + 1}").Merge();
                    worksheet.Range($"A{currentRow + 1}:B{currentRow + 1}").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Range($"A{currentRow + 1}:B{currentRow + 1}").Style.Border.OutsideBorderColor = XLColor.Black;

                    indexQuestion++;

                    worksheet.Cell(currentRow, 3).Value = $"{question.Question}";
                    worksheet.Cell(currentRow, 3).Style.Font.FontSize = 12;
                    worksheet.Cell(currentRow, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(currentRow, 3).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    worksheet.Range($"C{currentRow}:{mergeRangeColumn}{currentRow + 1}").Merge();
                    worksheet.Range($"C{currentRow}:{mergeRangeColumn}{currentRow + 1}").Style.Fill.SetBackgroundColor(XLColor.Black);
                    worksheet.Range($"C{currentRow}:{mergeRangeColumn}{currentRow + 1}").Style.Font.FontColor = XLColor.White;
                    worksheet.Range($"C{currentRow}:{mergeRangeColumn}{currentRow + 1}").Style.Alignment.WrapText = true;

                    currentRow += 3;

                    worksheet.Cell(currentRow, 2).Value = $"CUADRO ESTADÍSTICO DE SATISFACCIÓN";
                    worksheet.Cell(currentRow, 2).Style.Font.FontSize = 12;
                    worksheet.Cell(currentRow, 2).Style.Font.Bold = true;
                    worksheet.Cell(currentRow, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    worksheet.Cell(currentRow, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    worksheet.Range($"B{currentRow}:{mergeRangeColumnDetails}{currentRow}").Merge();
                    worksheet.Range($"B{currentRow}:{mergeRangeColumnDetails}{currentRow}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    worksheet.Range($"B{currentRow}:{mergeRangeColumnDetails}{currentRow}").Style.Border.BottomBorderColor = XLColor.Blue;

                    currentRow += 2;

                    //respuetas
                    worksheet.Cell(currentRow, 2).Value = $"DESCRIPCIÓN";
                    worksheet.Cell(currentRow, 2).Style.Font.FontSize = 12;
                    worksheet.Cell(currentRow, 2).Style.Font.Bold = true;
                    worksheet.Cell(currentRow, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(currentRow, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    worksheet.Range(currentRow, 2, currentRow, 5).Merge();
                    worksheet.Range(currentRow, 2, currentRow, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Range(currentRow, 2, currentRow, 5).Style.Border.OutsideBorderColor = XLColor.Black;

                    worksheet.Cell(currentRow, 6).Value = $"CANTIDAD";
                    worksheet.Cell(currentRow, 6).Style.Font.FontSize = 12;
                    worksheet.Cell(currentRow, 6).Style.Font.Bold = true;
                    worksheet.Cell(currentRow, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(currentRow, 6).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    worksheet.Range(currentRow, 6, currentRow, 7).Merge();
                    worksheet.Range(currentRow, 6, currentRow, 7).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Range(currentRow, 6, currentRow, 7).Style.Border.OutsideBorderColor = XLColor.Black;

                    worksheet.Cell(currentRow, 8).Value = $"PORCENTAJE";
                    worksheet.Cell(currentRow, 8).Style.Font.FontSize = 12;
                    worksheet.Cell(currentRow, 8).Style.Font.Bold = true;
                    worksheet.Cell(currentRow, 8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    worksheet.Cell(currentRow, 8).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    worksheet.Range(currentRow, 8, currentRow, 9).Merge();
                    worksheet.Range(currentRow, 8, currentRow, 9).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Range(currentRow, 8, currentRow, 9).Style.Border.OutsideBorderColor = XLColor.Black;

                    currentRow++;

                    foreach (var response in question.TableDetails)
                    {
                        worksheet.Cell(currentRow, 2).Value = response.Name;
                        worksheet.Cell(currentRow, 2).Style.Font.FontSize = 10;
                        worksheet.Cell(currentRow, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                        worksheet.Cell(currentRow, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        worksheet.Range(currentRow, 2, currentRow, 5).Merge();
                        worksheet.Range(currentRow, 2, currentRow, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        worksheet.Range(currentRow, 2, currentRow, 5).Style.Border.OutsideBorderColor = XLColor.Black;

                        worksheet.Cell(currentRow, 6).Value = response.Quantity;
                        worksheet.Cell(currentRow, 6).Style.Font.FontSize = 10;
                        worksheet.Cell(currentRow, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        worksheet.Cell(currentRow, 6).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        worksheet.Range(currentRow, 6, currentRow, 7).Merge();
                        worksheet.Range(currentRow, 6, currentRow, 7).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        worksheet.Range(currentRow, 6, currentRow, 7).Style.Border.OutsideBorderColor = XLColor.Black;

                        worksheet.Cell(currentRow, 8).Value = response.Percentage;
                        worksheet.Cell(currentRow, 8).Style.Font.FontSize = 10;
                        worksheet.Cell(currentRow, 8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        worksheet.Cell(currentRow, 8).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        worksheet.Range(currentRow, 8, currentRow, 9).Merge();
                        worksheet.Range(currentRow, 8, currentRow, 9).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        worksheet.Range(currentRow, 8, currentRow, 9).Style.Border.OutsideBorderColor = XLColor.Black;
                        currentRow++;
                    }
                    currentRow++;

                }

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Encuesta por escuela profesional y pregunta.xlsx");
                }
            }
        }

        /// <summary>
        /// Obtiene el listado de los comentarios realizados en base a los siguientes parámetros
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("{evaluationId}/reporte-comentarios/{academicDepartmentId}")]
        public async Task<IActionResult> GetExcelReportCommentariesByCareer(Guid evaluationId, Guid academicDepartmentId)
        {
            var result = await _performanceEvaluationService.GetCommentariesByEvaluation(evaluationId, academicDepartmentId);
            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("ITEM");
            dt.Columns.Add("APELLIDOS Y NOMBRES");
            dt.Columns.Add("RESPUESTA DEL ESTUDIANTE AL DESEMPEÑO DOCENTE");

            var index = 1;
            if (result.Details != null)
            {
                foreach (var item in result.Details)
                {
                    dt.Rows.Add(index, item.Teacher, item.Commentary);
                    index++;
                }
            }


            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            string fileName = $"Reporte de Comentarios.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var worksheet = wb.Worksheet(dt.TableName);
                worksheet.Row(1).InsertRowsAbove(5);

                var mergeRangeColumn = 'C';

                //using (var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes(img)))
                //{
                //    worksheet.AddPicture(memoryStream).MoveTo(worksheet.Cell("A1")).Scale(0.5);
                //}

                worksheet.Cell(2, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                worksheet.Cell(2, 1).Style.Font.FontSize = 12;
                worksheet.Cell(2, 1).Style.Font.Bold = true;
                worksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A2:{mergeRangeColumn}2").Merge();

                worksheet.Cell(3, 1).Value = $"EVALUACIÓN AL DESEMPEÑO DOCENTE (ESTUDIANTES) - {result.Term}";
                worksheet.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A3:{mergeRangeColumn}3").Merge();

                worksheet.Cell(4, 1).Value = $"{result.AcademicDepartment}";
                worksheet.Cell(4, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(4, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A4:{mergeRangeColumn}4").Merge();

                //worksheet.Cell(5, 1).Value = $"{result.Career}";
                //worksheet.Cell(5, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                //worksheet.Cell(5, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                //worksheet.Range($"A5:{mergeRangeColumn}5").Merge();

                worksheet.Rows().AdjustToContents();
                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Obtiene el listado de los comentarios realizados en base a los siguientes parámetros
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("{evaluationId}/reporte-comentarios")]
        public async Task<IActionResult> GetExcelReportCommentaries(Guid evaluationId)
        {
            var result = await _performanceEvaluationService.GetCommentariesByEvaluation(evaluationId, User);
            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("ITEM");
            dt.Columns.Add("APELLIDOS Y NOMBRES DOCENTE");
            dt.Columns.Add("DEPARTAMENTO ACADÉMICO");
            dt.Columns.Add("RESPUESTA DEL ESTUDIANTE AL DESEMPEÑO DOCENTE");

            var index = 1;
            foreach (var item in result.Details)
            {
                dt.Rows.Add(index, item.Teacher, item.AcademicDepartment, item.Commentary);
                index++;
            }

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            string fileName = $"Reporte de Comentarios.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var worksheet = wb.Worksheet(dt.TableName);
                worksheet.Row(1).InsertRowsAbove(4);

                var mergeRangeColumn = 'D';

                //using (var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes(img)))
                //{
                //    worksheet.AddPicture(memoryStream).MoveTo(worksheet.Cell("A1")).Scale(0.5);
                //}

                worksheet.Cell(2, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                worksheet.Cell(2, 1).Style.Font.FontSize = 12;
                worksheet.Cell(2, 1).Style.Font.Bold = true;
                worksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A2:{mergeRangeColumn}2").Merge();

                worksheet.Cell(3, 1).Value = $"EVALUACIÓN AL DESEMPEÑO DOCENTE (ESTUDIANTES) - {result.Term}";
                worksheet.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A3:{mergeRangeColumn}3").Merge();

                worksheet.Rows().AdjustToContents();
                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Obtiene el listado de los comentarios realizados a un docente.
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <param name="teacherId">Identificador del docente evaluado</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("{evaluationId}/reporte-comentarios/docente/{teacherId}")]
        public async Task<IActionResult> GetExcelReprotCommentariesByTeacher(Guid evaluationId, string teacherId)
        {
            var teacher = await _userService.Get(teacherId);
            var result = await _performanceEvaluationService.GetCommentariesByTeacher(evaluationId, teacherId);
            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("ITEM");
            dt.Columns.Add("RESPUESTA DEL ESTUDIANTE AL DESEMPEÑO DOCENTE");

            var index = 1;
            foreach (var item in result)
            {
                dt.Rows.Add(index, item.Trim());
                index++;
            }

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            string fileName = $"Reporte de Comentarios del Docente {teacher.FullName}.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var worksheet = wb.Worksheet(dt.TableName);
                worksheet.Row(1).InsertRowsAbove(5);

                var mergeRangeColumn = 'B';

                //using (var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes(img)))
                //{
                //    worksheet.AddPicture(memoryStream).MoveTo(worksheet.Cell("A1")).Scale(0.5);
                //}

                worksheet.Cell(2, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                worksheet.Cell(2, 1).Style.Font.FontSize = 12;
                worksheet.Cell(2, 1).Style.Font.Bold = true;
                worksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A2:{mergeRangeColumn}2").Merge();

                worksheet.Cell(3, 1).Value = $"EVALUACIÓN AL DESEMPEÑO DOCENTE (ESTUDIANTES)";
                worksheet.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A3:{mergeRangeColumn}3").Merge();

                worksheet.Cell(4, 1).Value = $"{teacher.FullName}";
                worksheet.Cell(4, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(4, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A4:{mergeRangeColumn}4").Merge();

                worksheet.Rows().AdjustToContents();
                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Genera un reporte de los resultados de la evaluación de desempeño docente en base a los siguientes parámetros
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <param name="teacherId">Identificador del docente evaluado</param>
        /// <param name="fromRoleId">Identificador del rol evaluador</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("{evaluationId}/exportar-resultado-pdf/{teacherId}/{fromRoleId}")]
        public async Task<IActionResult> ExportTeacherResultPDF(Guid evaluationId, string teacherId, string fromRoleId, Guid? sectionId)
        {
            var teacherUser = await _userService.Get(teacherId);
            var fromRole = await _roleService.Get(fromRoleId);
            var result = await _performanceEvaluationUserService.GetResult(evaluationId, teacherId, fromRoleId, sectionId);
            var evaluation = await _performanceEvaluationService.Get(evaluationId);
            var term = await _termService.Get(evaluation.TermId);
            var teacher = await _teacherService.GetAsync(teacherUser.Id);

            var model = new TeacherResultViewModel
            {
                Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                UserDetail = result,
                Teacher = teacherUser.FullName,
                FromRole = fromRole.Name,
                Evaluation = evaluation.Name,
                RaitingScales = result.RaitingScales != null && result.RaitingScales.Any() ? result.RaitingScales.Select(y => new TeacherResultRaitingScaleViewModel
                {
                    Description = y.Description,
                    Value = y.Value
                }).ToList() : null,
                Term = term.Name,
            };

            if (teacher.AcademicDepartmentId.HasValue)
            {
                var academicDeparment = await _academicDepartmentService.Get(teacher.AcademicDepartmentId.Value);
                model.AcademicDepartment = academicDeparment.Name;
            }

            if (sectionId.HasValue)
            {
                var section = await _sectionService.Get(sectionId.Value);
                var courseTerm = await _courseTermService.GetAsync(section.CourseTermId);
                var course = await _courseService.GetAsync(courseTerm.CourseId);

                model.Section = section.Code;
                model.Course = course.FullName;
            }

            model.HeaderText = _reportSettings.ExportTeacherResultPDFHeaderText;

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"RESULTADOS DEL DOCENTE"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/PerformanceEvaluation/Pdf/TeacherResultPDF.cshtml", model);
            //return View("/Areas/Admin/Views/PerformanceEvaluation/Pdf/TeacherResultPDF.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _converter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", $"RESULTADOS {teacherUser.FullName}.pdf");
        }


        [HttpGet("{evaluationId}/exportar-resultado-detallado-pdf/{teacherId}/{fromRoleId}")]
        public async Task<IActionResult> ExportTeacherResultDetailedQuestionBySectionPDF(Guid evaluationId, string teacherId, string fromRoleId, Guid sectionId)
        {
            var teacherUser = await _userService.Get(teacherId);
            var fromRole = await _roleService.Get(fromRoleId);
            var result = await _performanceEvaluationUserService.GetResult(evaluationId, teacherId, fromRoleId, sectionId);
            var evaluation = await _performanceEvaluationService.Get(evaluationId);
            var term = await _termService.Get(evaluation.TermId);
            var teacher = await _teacherService.GetAsync(teacherUser.Id);

            var model = new TeacherResultViewModel
            {
                Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                UserDetail = result,
                Teacher = teacherUser.FullName,
                FromRole = fromRole.Name,
                Evaluation = evaluation.Name,
                Term = term.Name,
            };

            if (teacher.AcademicDepartmentId.HasValue)
            {
                var academicDeparment = await _academicDepartmentService.Get(teacher.AcademicDepartmentId.Value);
                model.AcademicDepartment = academicDeparment.Name;
            }

            var section = await _sectionService.Get(sectionId);
            var courseTerm = await _courseTermService.GetAsync(section.CourseTermId);
            var course = await _courseService.GetAsync(courseTerm.CourseId);

            model.Section = section.Code;
            model.Course = course.FullName;

            model.HeaderText = _reportSettings.ExportTeacherResultPDFHeaderText;

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"RESULTADOS DEL DOCENTE"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/PerformanceEvaluation/Pdf/TeacherResultDetailedBySectionPDF.cshtml", model);
            //return View("/Areas/Admin/Views/PerformanceEvaluation/Pdf/TeacherResultPDF.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _converter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", $"{course.FullName} - {section.Code}.pdf");
        }

        /// <summary>
        /// Método para obtener el listado de docentes junto a su calificación en base a la escala asignada
        /// </summary>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <returns>Retorna un objeto con la información de los docentes</returns>
        [HttpGet("obtener-docentes-grafico-criterios")]
        public async Task<IActionResult> GetTeacherByAcademicDepartmentCriterions(Guid? academicDepartmentId, Guid evaluationId)
        {
            var result = await _performanceEvaluationUserService.GetTeacherReportPerformanceEvaluationCriterion(academicDepartmentId, evaluationId);
            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el reporte de docentes según ecala valorativa.
        /// </summary>
        /// <param name="json">JSON que contiene la información de los docentes</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpPost("exportar-resultado-docente-criterios-pdf")]
        public async Task<IActionResult> ExportTeacherResultByCriterionsPDf(string json)
        {
            var user = await _userService.GetUserByClaim(User);
            var request = Newtonsoft.Json.JsonConvert.DeserializeObject<List<PerformanceEvaluationCriteronTemplate>>(json);

            if (!request.Any())
                return BadRequest("No se encontraron docentes.");

            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            using (PdfDocument outPdf = new PdfDocument())
            {
                foreach (var item in request)
                {
                    var model = new PerformanceEvaluationCriteronTemplate
                    {
                        Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                        GraphSVG = item.GraphSVG,
                        FullName = item.FullName,
                        Evaluation = item.Evaluation,
                        ChartDataJson = item.ChartDataJson,
                        TeacherId = item.TeacherId,
                        Description = item.Description,
                        EvaluationId = item.EvaluationId,
                        RaitingStr = item.RaitingStr,
                        PercentageRaitingScale = item.PercentageRaitingScale,
                        Raiting = item.Raiting,
                        RaitingPercentage = item.RaitingPercentage,
                        TeacherRaitingDescription = item.TeacherRaitingDescription,
                        Rubrics = item.Rubrics
                        .OrderByDescending(x => x.Max)
                        .Select(x => new PeformanceEvaluationRubricTemplate
                        {
                            Description = x.Description,
                            Max = x.Max,
                            Min = x.Min
                        })
                        .ToList(),
                        Criterions = item.Criterions
                        .Select(x => new CriterionTemplate
                        {
                            Name = x.Name,
                            Raiting = x.Raiting,
                            Description = x.Description,
                            RaitingStr = x.RaitingStr
                        })
                        .ToList()
                    };

                    var globalSettings = new DinkToPdf.GlobalSettings
                    {
                        ColorMode = DinkToPdf.ColorMode.Color,
                        DPI = 400,
                        Orientation = DinkToPdf.Orientation.Portrait,
                        PaperSize = DinkToPdf.PaperKind.A4,
                        Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                        DocumentTitle = $"RESULTADOS DEL DOCENTE"
                    };

                    var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/PerformanceEvaluation/Pdf/TeacherByCriterionResultPDF.cshtml", model);
                    var objectSettings = new DinkToPdf.ObjectSettings
                    {
                        PagesCount = true,
                        HtmlContent = viewToString,
                        FooterSettings =
                        {
                            Center = DateTime.UtcNow.ToLocalDateTimeFormat(),
                            Left = "OFICINA DE ADMISIÓN E INVESTIGACIÓN PEDAGÓGICA",
                            Right = $"Impreso por {user.UserName}",
                            FontSize = 5
                        },
                        WebSettings = new DinkToPdf.WebSettings
                        {
                            DefaultEncoding = "utf-8"
                        }
                    };
                    var pdf = new DinkToPdf.HtmlToPdfDocument()
                    {
                        GlobalSettings = globalSettings,
                        Objects = { objectSettings }
                    };

                    var fileByteTeacher = _converter.Convert(pdf);

                    var teacherPdf = PdfReader.Open(new MemoryStream(fileByteTeacher), PdfDocumentOpenMode.Import);

                    CopyPages(teacherPdf, outPdf);
                }

                MemoryStream stream = new MemoryStream();
                outPdf.Save(stream, false);
                var fileByte = stream.ToArray();

                fileByte = _textSharpService.AddPagination(fileByte, iTextSharp.text.BaseColor.BLACK, 6, false, 287, 20, 0, 1);

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                return File(fileByte, "application/pdf", $"RESULTADOS.pdf");
            }
        }

        [HttpGet("exportar-constancia-consosolidado-pdf/{evaluationId}")]
        public async Task<IActionResult> ExportConstancyPDF(Guid evaluationId, Guid academicDepartmentId)
        {
            var user = await _userService.GetUserByClaim(User);

            var data = await _performanceEvaluationUserService.GetEvalutedTeachersDatatableClientSide(evaluationId, academicDepartmentId);
            var rubrics = await _performanceEvaluationRubricService.GetPerformanceEvaluationRubricsByEvaluation(evaluationId);

            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            using (PdfDocument outPdf = new PdfDocument())
            {
                foreach (var item in data.Users)
                {
                    var model = new TeacherConstancyViewModel
                    {
                        HeaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_HEADER_TEXT),
                        SubHeaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUBHEADER_TEXT),
                        Evaluation = data.PerformanceEvaluation,
                        UserFullName = item.UserFullName,
                        UserCode = item.UserCode,
                        Term = data.Term,
                        Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                        TeacherSections = item.TeacherSections.Select(x => new TeacherSectionConstancyViewModel
                        {
                            AcademicYear = x.AcademicYear,
                            Section = x.Section,
                            Career = x.Career,
                            Faculty = x.Faculty,
                            Course = x.Course,
                            CourseCode = x.CourseCode,
                            Score = x.Score,
                            Surveyed = x.Surveyed,
                            Average = x.Surveyed == 0 ? 0 : Math.Round((x.Score / x.Surveyed), 2, MidpointRounding.AwayFromZero)
                        })
                        .ToList(),
                        Rubrics = rubrics.Select(x => new ConstancyRubricViewModel
                        {
                            Description = x.Description,
                            Max = x.Max,
                            Min = x.Min
                        })
                        .ToList()
                    };

                    var globalSettings = new DinkToPdf.GlobalSettings
                    {
                        ColorMode = DinkToPdf.ColorMode.Color,
                        DPI = 400,
                        Orientation = DinkToPdf.Orientation.Portrait,
                        PaperSize = DinkToPdf.PaperKind.A4,
                        Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                        DocumentTitle = $"CONSTANCIA"
                    };

                    var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/PerformanceEvaluation/Pdf/TeacherConstancyPDF.cshtml", model);
                    var objectSettings = new DinkToPdf.ObjectSettings
                    {
                        PagesCount = true,
                        HtmlContent = viewToString,
                        FooterSettings =
                        {
                            Center = DateTime.UtcNow.ToLocalDateTimeFormat(),
                            Left = "OFICINA DE ADMISIÓN E INVESTIGACIÓN PEDAGÓGICA",
                            Right = $"Impreso por {user.UserName}",
                            FontSize = 5
                        },
                        WebSettings = new DinkToPdf.WebSettings
                        {
                            DefaultEncoding = "utf-8"
                        }
                    };
                    var pdf = new DinkToPdf.HtmlToPdfDocument()
                    {
                        GlobalSettings = globalSettings,
                        Objects = { objectSettings }
                    };

                    var fileByteTeacher = _converter.Convert(pdf);

                    var teacherPdf = PdfReader.Open(new MemoryStream(fileByteTeacher), PdfDocumentOpenMode.Import);

                    CopyPages(teacherPdf, outPdf);
                }


                MemoryStream stream = new MemoryStream();
                outPdf.Save(stream, false);
                var fileByte = stream.ToArray();

                fileByte = _textSharpService.AddPagination(fileByte, iTextSharp.text.BaseColor.BLACK, 6, false, 287, 20, 0, 1);

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                return File(fileByte, "application/pdf", $"Constancias.pdf");
            }
        }

        [HttpPost("exportar-reporte-detallado-departamento-academico-pdf")]
        public async Task<IActionResult> ExportDetailedReportPDFByAcademicDepartment(Guid evaluationId, Guid academicDepartmentId, string json)
        {
            var chartSVG = Newtonsoft.Json.JsonConvert.DeserializeObject<List<string>>(json);
            var result = await _performanceEvaluationService.GetDetailedReportChartJS(evaluationId, academicDepartmentId);
            result.SVGImages = chartSVG;
            result.Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                DPI = 400,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"RESULTADOS DEL DOCENTE"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/PerformanceEvaluation/Pdf/AcademicDepartmentQuestionPDF.cshtml", result);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                FooterSettings =
                        {
                            Center = DateTime.UtcNow.ToLocalDateTimeFormat(),
                            Right = "Pág. [page]/[toPage]",
                            FontSize = 5
                        },
                WebSettings = new DinkToPdf.WebSettings
                {
                    DefaultEncoding = "utf-8"
                }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _converter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", $"REPORTE DETALLADO - {result.AcademicDepartment}.pdf");
        }

        /// <summary>
        /// Genera un reporte de los resultados de la evaluación de desempeño docente en base a los siguientes parámetros
        /// </summary>
        /// <param name="evaluationId">Identificador de la evaluación de desempeño docente</param>
        /// <param name="teacherId">Identificador del docente evaluado</param>
        /// <param name="fromRoleId">Identificador del rol evaluador</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("{evaluationId}/exportar-resultado-excel/{teacherId}/{fromRoleId}")]
        public async Task<IActionResult> ExportTeacherResultExcel(Guid evaluationId, string teacherId, string fromRoleId, Guid? sectionId)
        {
            var teacherUser = await _userService.Get(teacherId);
            var fromRole = await _roleService.Get(fromRoleId);
            var result = await _performanceEvaluationUserService.GetResult(evaluationId, teacherId, fromRoleId, sectionId);
            var evaluation = await _performanceEvaluationService.Get(evaluationId);
            var term = await _termService.Get(evaluation.TermId);

            var model = new TeacherResultViewModel
            {
                UserDetail = result,
                Teacher = teacherUser.FullName,
                FromRole = fromRole.Name,
                Evaluation = evaluation.Name,
                Term = term.Name
            };

            model.HeaderText = _reportSettings.ExportTeacherResultExcelHeaderText;

            var dt = new DataTable
            {
                TableName = $"Resultados"
            };

            dt.Columns.Add("PREGUNTAS");
            for (int j = model.UserDetail.Questions[0].Max; j > 0; j--)
            {
                if (result.RaitingScales != null && result.RaitingScales.Any())
                {
                    dt.Columns.Add(result.RaitingScales.Where(y => y.Value == j).Select(y => y.Description).FirstOrDefault());
                }
                else
                {
                    dt.Columns.Add(ConstantHelpers.PERFORMANCE_EVALUATION.RATING_SCALE.GET_NAME(model.UserDetail.Questions[0].Max, (byte)j));
                }

            }

            for (int i = 0; i < model.UserDetail.Questions.Count; i++)
            {
                var data = new List<string>
                {
                    model.UserDetail.Questions[i].Description.Trim()
                };
                for (var j = model.UserDetail.Questions[i].Max; j > 0; j--)
                {
                    data.Add($"{model.UserDetail.Questions[i].Responses[(j - 1)].Count}");
                }

                dt.Rows.Add(data.ToArray());
            }

            dt.AcceptChanges();
            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
            string fileName = $"RESULTADOS DEL DOCENTE {teacherUser.FullName}.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var worksheet = wb.Worksheet(dt.TableName);
                worksheet.Row(1).InsertRowsAbove(8);

                var mergeRangeColumn = 'E';

                //var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes(img));
                //worksheet.AddPicture(memoryStream).MoveTo(worksheet.Cell("E1")).Scale(0.5);

                worksheet.Cell(2, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                worksheet.Cell(2, 1).Style.Font.FontSize = 12;
                worksheet.Cell(2, 1).Style.Font.Bold = true;
                worksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A2:{mergeRangeColumn}2").Merge();

                worksheet.Cell(3, 1).Value = $"Resultados del Docente";
                worksheet.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A3:{mergeRangeColumn}3").Merge();

                worksheet.Cell(4, 1).Value = "DOCENTE";
                worksheet.Cell(4, 1).Style.Font.Bold = true;
                worksheet.Cell(4, 1).Style.Font.FontSize = 11;
                worksheet.Cell(4, 2).Value = $"{model.Teacher}";
                worksheet.Range($"B4:{mergeRangeColumn}4").Merge();

                worksheet.Cell(5, 1).Value = "EVALUACIÓN / PERIODO";
                worksheet.Cell(5, 1).Style.Font.Bold = true;
                worksheet.Cell(5, 1).Style.Font.FontSize = 11;
                worksheet.Cell(5, 2).Value = $"'{model.Evaluation} / {model.Term}";
                worksheet.Range($"B5:{mergeRangeColumn}5").Merge();

                worksheet.Cell(6, 1).Value = "ROL QUE EVALUÓ";
                worksheet.Cell(6, 1).Style.Font.Bold = true;
                worksheet.Cell(6, 1).Style.Font.FontSize = 11;
                worksheet.Cell(6, 2).Value = $"{model.FromRole}";
                worksheet.Range($"B6:{mergeRangeColumn}6").Merge();

                worksheet.Cell(7, 1).Value = "PROMEDIO FINAL";
                worksheet.Cell(7, 1).Style.Font.Bold = true;
                worksheet.Cell(7, 1).Style.Font.FontSize = 11;
                worksheet.Cell(7, 2).Value = $"'{model.UserDetail.Total:0.00} ({model.UserDetail.Qualification:0.00})";
                worksheet.Range($"B7:{mergeRangeColumn}7").Merge();

                worksheet.Rows().AdjustToContents();
                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("{evaluationId}/exportar-resultado-detallado-excel/{teacherId}/{fromRoleId}")]
        public async Task<IActionResult> ExportTeacherResultDetailedQuestionBySectionExcel(Guid evaluationId, string teacherId, string fromRoleId, Guid sectionId)
        {
            var teacherUser = await _userService.Get(teacherId);
            var fromRole = await _roleService.Get(fromRoleId);
            var result = await _performanceEvaluationUserService.GetResult(evaluationId, teacherId, fromRoleId, sectionId);
            var evaluation = await _performanceEvaluationService.Get(evaluationId);
            var term = await _termService.Get(evaluation.TermId);
            var section = await _sectionService.Get(sectionId);
            var courseTerm = await _courseTermService.GetAsync(section.CourseTermId);
            var course = await _courseService.GetAsync(courseTerm.CourseId);

            var model = new TeacherResultViewModel
            {
                UserDetail = result,
                Teacher = teacherUser.FullName,
                FromRole = fromRole.Name,
                Evaluation = evaluation.Name,
                Term = term.Name
            };

            model.HeaderText = _reportSettings.ExportTeacherResultExcelHeaderText;

            var dt = new DataTable
            {
                TableName = $"Resultados asignatura"
            };

            dt.Columns.Add("Nro");
            dt.Columns.Add("Descripción");
            dt.Columns.Add("Promedio");

            for (int i = 0; i < model.UserDetail.Questions.Count; i++)
            {
                dt.Rows.Add(
                    (i + 1),
                    model.UserDetail.Questions[i].Description,
                    model.UserDetail.Questions[i].Average
                    );
            }

            dt.AcceptChanges();
            string fileName = $"REPORTE DE ENCUESTA POR ASIGNATURA {course.FullName}.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var worksheet = wb.Worksheet(dt.TableName);
                worksheet.Row(1).InsertRowsAbove(8);

                var mergeRangeColumn = 'E';

                //var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes(img));
                //worksheet.AddPicture(memoryStream).MoveTo(worksheet.Cell("E1")).Scale(0.5);

                worksheet.Cell(2, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                worksheet.Cell(2, 1).Style.Font.FontSize = 12;
                worksheet.Cell(2, 1).Style.Font.Bold = true;
                worksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A2:{mergeRangeColumn}2").Merge();

                worksheet.Cell(3, 1).Value = $"REPORTE DE ENCUESTA POR ASIGNATURA";
                worksheet.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A3:{mergeRangeColumn}3").Merge();

                worksheet.Cell(4, 1).Value = "DOCENTE";
                worksheet.Cell(4, 1).Style.Font.Bold = true;
                worksheet.Cell(4, 1).Style.Font.FontSize = 11;
                worksheet.Cell(4, 2).Value = $"{model.Teacher}";
                worksheet.Range($"B4:{mergeRangeColumn}4").Merge();

                worksheet.Cell(5, 1).Value = "EVALUACIÓN / PERIODO";
                worksheet.Cell(5, 1).Style.Font.Bold = true;
                worksheet.Cell(5, 1).Style.Font.FontSize = 11;
                worksheet.Cell(5, 2).Value = $"'{model.Evaluation} / {model.Term}";
                worksheet.Range($"B5:{mergeRangeColumn}5").Merge();

                worksheet.Cell(6, 1).Value = "ROL QUE EVALUÓ";
                worksheet.Cell(6, 1).Style.Font.Bold = true;
                worksheet.Cell(6, 1).Style.Font.FontSize = 11;
                worksheet.Cell(6, 2).Value = $"{model.FromRole}";
                worksheet.Range($"B6:{mergeRangeColumn}6").Merge();

                worksheet.Cell(7, 1).Value = "CURSO - SECCIÓN";
                worksheet.Cell(7, 1).Style.Font.Bold = true;
                worksheet.Cell(7, 1).Style.Font.FontSize = 11;
                worksheet.Cell(7, 2).Value = $"{course.FullName} - {section.Code}";
                worksheet.Range($"B7:{mergeRangeColumn}7").Merge();

                worksheet.Rows().AdjustToContents();
                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }


        [HttpGet("alumnos-pendientes-generar-deuda")]
        public async Task<IActionResult> GenerateStudentDebts(Guid performanceEvaluationId)
        {
            var performanceEvaluation = await _performanceEvaluationService.Get(performanceEvaluationId);

            if (performanceEvaluation.EndDate.Date > DateTime.UtcNow.Date)
                return BadRequest("La encuesta aún se encuenta en proceso.");

            var result = await _performanceEvaluationUserService.GenerateStudentDebts(performanceEvaluationId);
            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        [HttpGet("resultados-publicados/{performanceEvaluationId}")]
        public async Task<IActionResult> PublishedResults(Guid performanceEvaluationId)
        {
            var evaluation = await _performanceEvaluationService.Get(performanceEvaluationId);

            ViewBag.PerformanceEvaluationId = performanceEvaluationId;
            ViewBag.IsQualified = DateTime.UtcNow.ToDefaultTimeZone().Date > evaluation.EndDate.Date;
            ViewBag.IsPublished = await _scaleExtraPerformanceEvaluationFieldService.AnyByCodeAndTerm(evaluation.Code, evaluation.TermId);
            return View();
        }

        [HttpGet("resultados-publicados/get-datatable")]
        public async Task<IActionResult> GetPublishedResultsDatatable(Guid performanceEvaluationId, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _scaleExtraPerformanceEvaluationFieldService.GetPerformanceEvaluationPublishedResultsDatatable(parameters, performanceEvaluationId, search);
            return Ok(result);
        }

        [HttpGet("resultados-publicados/get-excel")]
        public async Task<IActionResult> GetPublishedResultsEXCEL(Guid performanceEvaluationId)
        {
            var evaluation = await _performanceEvaluationService.Get(performanceEvaluationId);
            var data = await _scaleExtraPerformanceEvaluationFieldService.GetPerformanceEvaluationPublishedResults(performanceEvaluationId);
            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("#");
            dt.Columns.Add("Usuario");
            dt.Columns.Add("Nombre Completo");
            dt.Columns.Add("Departamento Académico");
            dt.Columns.Add("Puntaje Máximo");
            dt.Columns.Add("Puntaje Obtenido");
            dt.Columns.Add("Puntaje Vigesimal");

            var index = 1;

            foreach (var item in data)
            {
                dt.Rows.Add(index, item.UserName, item.FullName, item.AcademicDepartment, item.BaseScore, item.Qualification, item.VigesimalScaleQuaiflication);
                index++;
            }

            dt.AcceptChanges();
            string fileName = $"Resultados de Evaluación Desempeño Docente.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Evaluación Desempeño Docente {evaluation.Code}", null, 7);

                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("generar-resultados-escalafon/{performanceEvaluationId}")]
        public async Task<IActionResult> GenerateResultScale(Guid performanceEvaluationId)
        {
            var result = await _performanceEvaluationService.GenerateResultScale(performanceEvaluationId);
            return Ok($"{result} registros agregados.");
        }


        [HttpGet("resultados-docentes-detallado-alumnos-excel")]
        public async Task<IActionResult> GetDetailedTeacherResultExcel(Guid performanceEvaluationId)
        {
            var evaluation = await _performanceEvaluationService.Get(performanceEvaluationId);
            var data = await _performanceEvaluationService.GetDetailedReport(performanceEvaluationId);

            var dt = new DataTable
            {
                TableName = "EVALUACIÓN DESEMPEÑO DOCENTE"
            };

            dt.Columns.Add($"Departamento Académico");
            dt.Columns.Add($"Docente");
            dt.Columns.Add($"Cod. Curso");
            dt.Columns.Add($"Curso");
            dt.Columns.Add($"Escuela");
            dt.Columns.Add($"Plan");
            dt.Columns.Add($"Sección");
            dt.Columns.Add($"Ciclo Curso");
            dt.Columns.Add($"Puntaje");
            dt.Columns.Add($"Número de matriculados");
            dt.Columns.Add($"Número de encuestados");

            foreach (var item in data)
            {
                dt.Rows.Add(
                    item.AcademicDepartment,
                    item.Teacher,
                    item.CodCourse,
                    item.Course,
                    item.Career,
                    item.Curriculum,
                    item.Section,
                    item.AcademicYear,
                    item.Value,
                    item.Enrollment,
                    item.Surveys
                    );
            }

            dt.AcceptChanges();

            var fileName = $"EVALUACIÓN DESEMPEÑO DOCENTE - {evaluation.Code}.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"EVALUACIÓN DESEMPEÑO DOCENTE - {evaluation.Code}", null /*img*/);

                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("usuarios-evaluados/{performanceEvaluationId}/detalle/{teacherId}/consolidado-secciones")]
        public async Task<IActionResult> GetTeacherResultConsolidatedBySectionEXCEL(Guid performanceEvaluationId, string teacherId)
        {
            var performanceEvaluation = await _context.PerformanceEvaluations.Where(x => x.Id == performanceEvaluationId)
                .Select(x => new
                {
                    x.Id,
                    x.TermId,
                    x.Name,
                    x.Code,
                    Term = x.Term.Name,
                    studentTemplate = x.RelatedPerformanceEvaluationTemplates.Where(y => y.PerformanceEvaluationTemplate.Role.Name == ConstantHelpers.ROLES.STUDENTS).Select(y => new
                    {
                        y.PerformanceEvaluationTemplate.Max,
                        y.PerformanceEvaluationTemplate.Name
                    }).FirstOrDefault()
                })
                .FirstOrDefaultAsync();

            var teacher = await _context.Users.Where(x => x.Id == teacherId).Select(x => x.FullName).FirstOrDefaultAsync();

            var sections = await _context.TeacherSections.Where(x => x.Section.CourseTerm.TermId == performanceEvaluation.TermId && x.TeacherId == teacherId)
                .Select(x => new
                {
                    Course = x.Section.CourseTerm.Course.Name,
                    Career = x.Section.CourseTerm.Course.AcademicYearCourses.Select(y => y.Curriculum.Career.Name).FirstOrDefault(),
                    Curriculum = x.Section.CourseTerm.Course.AcademicYearCourses.Select(y => y.Curriculum.Code).FirstOrDefault(),
                    Enrolled = x.Section.StudentSections.Where(y => y.Status != ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Count(),
                    Code = x.Section.Code,
                    Id = x.SectionId,
                })
                .ToListAsync();

            var studentRole = await _context.Roles.Where(x => x.Name == ConstantHelpers.ROLES.STUDENTS).FirstOrDefaultAsync();

            var dt = new DataTable
            {
                TableName = "Asignaturas Encuestadas"
            };

            dt.Columns.Add($"Nro.");
            dt.Columns.Add($"Asignatura");
            dt.Columns.Add($"Sección");
            dt.Columns.Add($"Escuela Profesional");
            dt.Columns.Add($"Plan de Estudio");
            dt.Columns.Add($"Mat.");
            dt.Columns.Add($"Enc.");
            dt.Columns.Add($"Promedio");

            var index = 1;

            var sum = 0m;
            var surveyed = 0m;

            foreach (var item in sections)
            {
                var result = await _performanceEvaluationUserService.GetResult(performanceEvaluation.Id, teacherId, studentRole.Id, item.Id);

                dt.Rows.Add(
                    index,
                    item.Course,
                    item.Code,
                    item.Career,
                    item.Curriculum,
                    item.Enrolled,
                    result.EvaluatedStudents,
                    result.Total
                   );

                sum += (result.Total * result.EvaluatedStudents);
                surveyed += result.EvaluatedStudents;

                index++;
            }

            var average = surveyed == 0 ? 0m : Math.Round((sum / surveyed), 4, MidpointRounding.AwayFromZero);

            dt.AcceptChanges();

            var fileName = $"Asignaturas Encuestadas {teacher}.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var worksheet = wb.Worksheet(dt.TableName);
                worksheet.Row(1).InsertRowsAbove(8);

                var mergeRangeColumn = 'H';

                worksheet.Cell(2, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                worksheet.Cell(2, 1).Style.Font.FontSize = 12;
                worksheet.Cell(2, 1).Style.Font.Bold = true;
                worksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A2:{mergeRangeColumn}2").Merge();

                worksheet.Cell(3, 1).Value = $"Listado de asignaturas encuestadas";
                worksheet.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A3:{mergeRangeColumn}3").Merge();

                worksheet.Cell(4, 1).Value = "DOCENTE";
                worksheet.Cell(4, 1).Style.Font.Bold = true;
                worksheet.Cell(4, 1).Style.Font.FontSize = 11;
                worksheet.Cell(4, 2).Value = $"'{teacher}";
                worksheet.Range($"B4:{mergeRangeColumn}4").Merge();

                worksheet.Cell(5, 1).Value = "EVALUACIÓN";
                worksheet.Cell(5, 1).Style.Font.Bold = true;
                worksheet.Cell(5, 1).Style.Font.FontSize = 11;
                worksheet.Cell(5, 2).Value = $"'{performanceEvaluation.Code} -{performanceEvaluation.Name}";
                worksheet.Range($"B5:{mergeRangeColumn}5").Merge();

                worksheet.Cell(6, 1).Value = "PERIODO ACADÉMICO";
                worksheet.Cell(6, 1).Style.Font.Bold = true;
                worksheet.Cell(6, 1).Style.Font.FontSize = 11;
                worksheet.Cell(6, 2).Value = $"'{performanceEvaluation.Term}";
                worksheet.Range($"B6:{mergeRangeColumn}6").Merge();

                worksheet.Cell(7, 1).Value = "ASIGNATURAS ENCUESTADAS";
                worksheet.Cell(7, 1).Style.Font.Bold = true;
                worksheet.Cell(7, 1).Style.Font.FontSize = 11;
                worksheet.Cell(7, 2).Value = $"'{sections.Count()}";
                worksheet.Range($"B7:{mergeRangeColumn}7").Merge();

                worksheet.Cell((10 + dt.Rows.Count), 7).Value = "Promedio Total";
                worksheet.Cell((10 + dt.Rows.Count), 7).Style.Font.Bold = true;
                worksheet.Cell((10 + dt.Rows.Count), 7).Style.Font.FontSize = 11;

                worksheet.Cell((10 + dt.Rows.Count), 8).Style.Font.Bold = true;
                worksheet.Cell((10 + dt.Rows.Count), 8).Style.Font.FontSize = 11;
                worksheet.Cell((10 + dt.Rows.Count), 8).Value = average;

                var scales = await _performanceEvaluationRatingScaleService.GetRaitingScaleByMax(performanceEvaluation.studentTemplate.Max);

                if (scales != null)
                {
                    worksheet.Cell((12 + dt.Rows.Count), 1).Value = string.Join("   ", scales.Select(y => $"{y.Value}-{y.Description}").ToList());
                }
                else
                {
                    var scalesName = new List<Tuple<byte, string>>();

                    for (byte i = 1; i <= performanceEvaluation.studentTemplate.Max; i++)
                    {
                        scalesName.Add(new Tuple<byte, string>(i, ConstantHelpers.PERFORMANCE_EVALUATION.RATING_SCALE.GET_NAME(performanceEvaluation.studentTemplate.Max, i)));
                    }

                    worksheet.Cell((12 + dt.Rows.Count), 1).Value = string.Join("   ", scalesName.Select(y => $"{y.Item1}-{y.Item2}").ToList());
                }

                worksheet.Cell((12 + dt.Rows.Count), 1).Style.Font.Bold = true;
                worksheet.Cell((12 + dt.Rows.Count), 1).Style.Font.FontSize = 11;
                worksheet.Cell((12 + dt.Rows.Count), 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell((12 + dt.Rows.Count), 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range((12 + dt.Rows.Count), 1, (12 + dt.Rows.Count), 8).Merge();

                worksheet.Rows().AdjustToContents();
                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }

        }

        [HttpGet("{performanceEvaluationId}/reportes")]
        public async Task<IActionResult> PerformanceEvaluationReport(Guid performanceEvaluationId)
        {
            var entity = await _performanceEvaluationService.Get(performanceEvaluationId);
            var term = await _termService.Get(entity.TermId);

            ViewBag.PerformanceEvaluationId = performanceEvaluationId;
            ViewBag.PerformanceEvaluation = $"{entity.Name}-{term.Name}";

            return View();
        }

        [HttpGet("{performanceEvaluationId}/reportes/departamentos-academicos-encuestados")]
        public async Task<IActionResult> ReportConsolidatedByAcademicDepartment(Guid performanceEvaluationId)
        {
            var entity = await _performanceEvaluationService.Get(performanceEvaluationId);
            var term = await _termService.Get(entity.TermId);

            ViewBag.PerformanceEvaluationId = performanceEvaluationId;
            ViewBag.PerformanceEvaluation = $"{entity.Name}-{term.Name}";
            return View();
        }

        [HttpGet("{performanceEvaluationId}/reportes/departamentos-academicos-encuestados/get")]
        public async Task<IActionResult> GetReportConsolidatedByAcademicdepartmentDatatable(Guid performanceEvaluationId)
        {
            var result = await _performanceEvaluationUserService.GetReportConsolidatedByAcademicDepartment(performanceEvaluationId);
            return Ok(result);
        }

        [HttpGet("{performanceEvaluationId}/reportes/departamentos-academicos-encuestados/get-excel")]
        public async Task<IActionResult> GetReportConsolidatedByAcademicdepartmentEXCEL(Guid performanceEvaluationId)
        {
            var entity = await _performanceEvaluationService.Get(performanceEvaluationId);
            var result = await _performanceEvaluationUserService.GetReportConsolidatedByAcademicDepartment(performanceEvaluationId);

            var dt = new DataTable
            {
                TableName = "Departamento Académicos"
            };

            dt.Columns.Add($"Departamento Académico");
            dt.Columns.Add($"Docentes Encuestados");
            dt.Columns.Add($"Promedio");
            dt.Columns.Add($"Semestre");

            foreach (var item in result)
            {
                dt.Rows.Add(
                    item.AcademicDepartment,
                    item.TeachersSurveyed,
                    item.Average,
                    item.Term
                    );
            }

            dt.AcceptChanges();

            var fileName = $"EVALUACIÓN DESEMPEÑO DOCENTE - {entity.Name}.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Listado de Departamentos Académicos Encuestados", null /*img*/);

                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("{performanceEvaluationId}/reportes/reporte-por-pregunta")]
        public async Task<IActionResult> ReportConsolidatedByQuestion(Guid performanceEvaluationId)
        {
            var entity = await _performanceEvaluationService.Get(performanceEvaluationId);

            ViewBag.PerformanceEvaluationId = performanceEvaluationId;
            ViewBag.PerformanceEvaluation = entity.Name;
            return View();
        }

        [HttpGet("{performanceEvaluationId}/reportes/reporte-por-pregunta/get")]
        public async Task<IActionResult> ReportConsolidatedByQuestionDatatable(Guid performanceEvaluationId)
        {
            var result = await _performanceEvaluationUserService.GetReportConsolidatedByQuestion(performanceEvaluationId);
            return Ok(result);
        }

        [HttpGet("{performanceEvaluationId}/reportes/reporte-por-pregunta/get-excel")]
        public async Task<IActionResult> ReportConsolidatedByQuestionEXCEL(Guid performanceEvaluationId)
        {
            var entity = await _performanceEvaluationService.Get(performanceEvaluationId);
            var result = await _performanceEvaluationUserService.GetReportConsolidatedByQuestion(performanceEvaluationId);

            var dt = new DataTable
            {
                TableName = "Preguntas"
            };

            dt.Columns.Add($"Descripción");
            dt.Columns.Add($"Promedio");

            foreach (var item in result)
            {
                dt.Rows.Add(
                    item.Description,
                    item.Average
                    );
            }

            dt.AcceptChanges();

            var fileName = $"EVALUACIÓN DESEMPEÑO DOCENTE - {entity.Name}.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Listado de Preguntas", null /*img*/);

                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Método para juntar PDF's
        /// </summary>
        /// <param name="from">Pdf Origen</param>
        /// <param name="to">Pdf Destino</param>
        private void CopyPages(PdfDocument from, PdfDocument to)
        {
            for (int i = 0; i < from.PageCount; i++)
            {
                to.AddPage(from.Pages[i]);
            }
        }
    }
}
