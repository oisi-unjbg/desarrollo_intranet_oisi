using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeachingLoadTypeViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using DinkToPdf.Contracts;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Model;
using Microsoft.Extensions.Options;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.MANAGEMENT_SUPPORT + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN
        )]
    [Area("Admin")]
    [Route("admin/tipos-de-carga")]
    public class TeachingLoadTypeController : BaseController
    {
        private readonly ITeachingLoadTypeService _teachingLoadTypeService;
        private readonly INonTeachingLoadService _nonTeachingLoadService;
        private readonly IUserService _userService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IConverter _converter;
        private readonly IAcademicDepartmentService _academicDepartmentService;
        private readonly INonTeachingLoadScheduleService _nonTeachingLoadScheduleService;
        private readonly IDataTablesService _dataTablesService;
        private readonly INonTeachingLoadDeliverableService _nonTeachingLoadDeliverableService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly INonTeachingLoadActivityService _nonTeachingLoadActivityService;
        protected ReportSettings _reportSettings;

        public TeachingLoadTypeController(ITeachingLoadTypeService teachingLoadTypeService,
            INonTeachingLoadService nonTeachingLoadService,
            IUserService userService,
            IViewRenderService viewRenderService,
            IConverter converter,
            IAcademicDepartmentService academicDepartmentService,
            IWebHostEnvironment webHostEnvironment,
            INonTeachingLoadActivityService nonTeachingLoadActivityService,
            IConfigurationService configurationService,
            ITermService termService,
            INonTeachingLoadScheduleService nonTeachingLoadScheduleService,
            IDataTablesService dataTablesService,
            INonTeachingLoadDeliverableService nonTeachingLoadDeliverableService,
            IOptionsSnapshot<ReportSettings> reportSettings
        ) : base(termService, configurationService)
        {
            _teachingLoadTypeService = teachingLoadTypeService;
            _nonTeachingLoadService = nonTeachingLoadService;
            _webHostEnvironment = webHostEnvironment;
            _nonTeachingLoadActivityService = nonTeachingLoadActivityService;
            _userService = userService;
            _viewRenderService = viewRenderService;
            _converter = converter;
            _academicDepartmentService = academicDepartmentService;
            _nonTeachingLoadScheduleService = nonTeachingLoadScheduleService;
            _dataTablesService = dataTablesService;
            _nonTeachingLoadDeliverableService = nonTeachingLoadDeliverableService;
            _reportSettings = reportSettings.Value;
        }

        /// <summary>
        /// Vista principal donde se lista los tipo de carga no lectiva
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene el listado de los tipo de carga no lectiva
        /// </summary>
        /// <param name="category"></param>
        /// <returns></returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll(int? category = null)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var data = await _teachingLoadTypeService.GetTeachingLoadTypeDatatable(parameters, category);
            return Ok(data);
        }

        /// <summary>
        /// Obtiene los detalles del tipo de carga no lectiva
        /// </summary>
        /// <param name="id">Identificador del tipo de carga no lectiva</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> Get(Guid id)
        {
            var result = await _teachingLoadTypeService.Get(id);
            return Ok(result);
        }

        /// <summary>
        /// Método para crear un tipo de carga no lectiva
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del nuevo tipo de carga no lectiva</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> Create([Bind(Prefix = "Add")] TeachingLoadTypeViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var anyType = await _teachingLoadTypeService.GetByName(model.Name, model.Category);
            if (anyType != null)
                return BadRequest("Ya existe un tipo de carga con el mismo nombre en dicha categoría.");
            var teachingLoadType = new TeachingLoadType
            {
                Name = model.Name,
                Category = model.Category,
                Enabled = true
            };
            await _teachingLoadTypeService.Insert(teachingLoadType);
            return Ok();
        }

        /// <summary>
        /// Método para editar un tipo de carga no lectiva
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados del tipo de carga no lectiva</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> Update([Bind(Prefix = "Edit")] TeachingLoadTypeViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var anyType = await _teachingLoadTypeService.GetByName(model.Name, model.Category);
            if (anyType != null && anyType.Id != model.Id.Value)
                return BadRequest("Ya existe un tipo de carga con el mismo nombre en dicha categoría.");

            var activeTerm = await _termService.GetActiveTerm();
            var teachingLoadType = await _teachingLoadTypeService.Get(model.Id.Value);

            if (!model.Enabled && await _teachingLoadTypeService.AnyNonTeachingLoadByTerm(model.Id.Value, activeTerm.Id))
                return BadRequest("Se encontró carga no lectiva asignada en el perido activo.");

            teachingLoadType.Name = model.Name;
            teachingLoadType.Category = model.Category;
            teachingLoadType.Enabled = model.Enabled;
            await _teachingLoadTypeService.Update(teachingLoadType);
            return Ok();
        }

        /// <summary>
        /// Método para eliminar un tipo de carga no lectiva
        /// </summary>
        /// <param name="id">Identificador del tipo de carga no lectiva</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (id == Guid.Empty)
                return BadRequest($"No se encontró un tipo de carga con el Id '{id}'");
            await _teachingLoadTypeService.DeleteById(id);
            return Ok();
        }

        /// <summary>
        /// Vista donde se encuentra las cargas no lectivas asignadas por docente
        /// </summary>
        /// <returns>Retorna la vista</returns>
        [HttpGet("reporte-docente")]
        public IActionResult ReportTeacher()
            => View();

        /// <summary>
        /// Obtiene el listado de las cargas no lectivas asignadas por docente
        /// </summary>
        /// <param name="termId">Identificador del periodo academico</param>
        /// <param name="teachingLoadTypeId">Identificador del tipo de carga no lectiva</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpGet("reporte-docente-get")]
        public async Task<IActionResult> GetReportTeacher(Guid? termId, Guid? teachingLoadTypeId, Guid? academicDepartmentId, string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _teachingLoadTypeService.GetTeacherLoadTypeReportDatatable(parameters, termId, teachingLoadTypeId, academicDepartmentId, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle de la carga no lectiva asignada
        /// </summary>
        /// <param name="id">Identificador de la carga no lectiva - docente</param>
        /// <returns>Retorna un PartialView</returns>
        [HttpGet("reporte-docente-detalle-get")]
        public async Task<IActionResult> GetReportTeacherDetailed(Guid id)
        {
            var nonTeachingLoad = await _nonTeachingLoadService.Get(id);
            var teachingLoadType = await _teachingLoadTypeService.Get(nonTeachingLoad.TeachingLoadTypeId);
            var schedules = await _nonTeachingLoadScheduleService.GetByNonTeachingLoad(id);
            var teacher = await _userService.Get(nonTeachingLoad.TeacherId);

            var model = new TeachingLoadHistoryViewModel
            {
                Teacher = teacher.FullName,
                TeachingLoadType = teachingLoadType.Name,
                EndDate = nonTeachingLoad.EndDate.ToLocalDateFormat(),
                StartDate = nonTeachingLoad.StartDate.ToLocalDateFormat(),
                Name = nonTeachingLoad.Name,
                Hours = nonTeachingLoad.Hours,

                Monday = string.Join(", ", schedules.Where(x => x.WeekDay == ConstantHelpers.WEEKDAY.MONDAY).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()}-{x.EndTime.ToLocalDateTimeFormatUtc()}").ToArray()),
                Tuesday = string.Join(", ", schedules.Where(x => x.WeekDay == ConstantHelpers.WEEKDAY.TUESDAY).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()}-{x.EndTime.ToLocalDateTimeFormatUtc()}").ToArray()),
                Wednesday = string.Join(", ", schedules.Where(x => x.WeekDay == ConstantHelpers.WEEKDAY.WEDNESDAY).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()}-{x.EndTime.ToLocalDateTimeFormatUtc()}").ToArray()),
                Thursday = string.Join(", ", schedules.Where(x => x.WeekDay == ConstantHelpers.WEEKDAY.THURSDAY).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()}-{x.EndTime.ToLocalDateTimeFormatUtc()}").ToArray()),
                Friday = string.Join(", ", schedules.Where(x => x.WeekDay == ConstantHelpers.WEEKDAY.FRIDAY).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()}-{x.EndTime.ToLocalDateTimeFormatUtc()}").ToArray()),
                Saturday = string.Join(", ", schedules.Where(x => x.WeekDay == ConstantHelpers.WEEKDAY.SATURDAY).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()}-{x.EndTime.ToLocalDateTimeFormatUtc()}").ToArray()),
            };

            return PartialView(model);

        }

        [HttpGet("carga-academica/entregables/datatable")]
        public async Task<IActionResult> GetNonTeachingLoadDeliverablesDatatable(Guid nonTeachingLoadId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _nonTeachingLoadDeliverableService.GetNonTeachingLoadDeliverablesDatatable(parameters, nonTeachingLoadId);
            return Ok(result);
        }

        [HttpGet("carga-academica/actividades/datatable")]
        public async Task<IActionResult> GetNonTeachingLoadActivityDatatable(Guid nonTeachingLoadId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _nonTeachingLoadActivityService.GetNonTeachingLoadActivitiesDatatable(parameters, nonTeachingLoadId);
            return Ok(result);
        }


        /// <summary>
        /// Obtiene el listado de docentes con las cargas no lectivas asignadas
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <param name="teachingLoadTypeId">Identificador del tipo de carga no lectiva</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("report-docente-pdf")]
        public async Task<IActionResult> GetReportTeacherPDF(Guid? termId, Guid? academicDepartmentId, Guid? teachingLoadTypeId)
        {
            var result = await _teachingLoadTypeService.GetTeacherLoadTypeReportDatatableTemplate(termId, teachingLoadTypeId, academicDepartmentId);


            var model = new TeachingLoadTypeReportPDF
            {
                Img = Path.Combine(_webHostEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                Details = result,
                AcademicDepartment = "Todos",
                LoadType = "Todos"
            };

            model.HeaderText = _reportSettings.GetReportTeacherPDFHeaderText;

            if (academicDepartmentId.HasValue && academicDepartmentId != Guid.Empty)
            {
                var academicdeparment = await _academicDepartmentService.Get(academicDepartmentId.Value);
                model.AcademicDepartment = academicdeparment.Name;
            }

            if (teachingLoadTypeId.HasValue && teachingLoadTypeId != Guid.Empty)
            {
                var teachingLoadType = await _teachingLoadTypeService.Get(teachingLoadTypeId.Value);
                model.LoadType = teachingLoadType.Name;
            }

            if (!termId.HasValue || termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                model.Term = term.Name;
            }
            else
            {
                var term = await _termService.Get(termId.Value);
                model.Term = term.Name;
            }


            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE DOCENTE CARGA NO LECTIVA"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/TeachingLoadType/ReportTeacherDetailedPDF.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = {
                        FontName = "Arial",
                        FontSize = 9,
                        Line = false,
                        Left = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                        Center = "",
                        Right = "Pag: [page]/[toPage]"
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _converter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }
    }
}
