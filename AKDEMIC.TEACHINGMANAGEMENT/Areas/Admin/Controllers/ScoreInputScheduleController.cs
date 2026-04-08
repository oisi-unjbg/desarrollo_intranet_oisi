using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.ScoreInputScheduleViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using AKDEMIC.TEACHINGMANAGEMENT.Model;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.DEAN + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR + "," +
        ConstantHelpers.ROLES.TEACHERS + "," +
        ConstantHelpers.ROLES.ACADEMIC_ASSISTANT + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR)]
    [Area("Admin")]
    [Route("admin/cronograma-de-ingreso-de-notas")]
    public class ScoreInputScheduleController : BaseController
    {
        private readonly IScoreInputScheduleService _scoreInputScheduleService;
        private readonly ICourseComponentService _courseComponentService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IScoreInputScheduleDetailService _scoreInputScheduleDetailService;
        private readonly IConverter _dinkConverter;
        private readonly IDataTablesService _dataTablesService;
        private readonly ICareerService _careerService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        protected ReportSettings _reportSettings;

        public ScoreInputScheduleController(
            IScoreInputScheduleService scoreInputScheduleService,
            ICourseComponentService courseComponentService,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            IScoreInputScheduleDetailService scoreInputScheduleDetailService,
            IConverter dinkConverter,
            ITermService termService,
            IConfigurationService configurationService,
            IDataTablesService dataTablesService,
            ICareerService careerService,
            IWebHostEnvironment webHostEnvironment,
            IOptionsSnapshot<ReportSettings> reportSettings
        ) : base(termService, configurationService)
        {
            _scoreInputScheduleService = scoreInputScheduleService;
            _courseComponentService = courseComponentService;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
            _scoreInputScheduleDetailService = scoreInputScheduleDetailService;
            _dinkConverter = dinkConverter;
            _dataTablesService = dataTablesService;
            _careerService = careerService;
            _webHostEnvironment = webHostEnvironment;
            _reportSettings = reportSettings.Value;
        }

        /// <summary>
        /// Vista principal donde se listan los cronogramas de ingreso de notas por periodo
        /// </summary>
        /// <returns>Retorna la vista principal</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la lista de cronogramas de ingreso de notas por periodos
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un objeto con la lista de cronogramas para ser usado en tablas</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _scoreInputScheduleService.GetScoreInputScheduleDatatable(parameters, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los detalles del cronograma de ingreso de notas
        /// </summary>
        /// <param name="id">Identificador del cronograma de ingreso de notas</param>
        /// <returns>Retorna un objeto con los datos del cronograma de ingreso de notas</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> Get(Guid id)
            => Ok(await _scoreInputScheduleService.GetAsModelB(id));

        /// <summary>
        /// Método para agregar un cronograma de ingreso de notas
        /// </summary>
        /// <param name="model">Objeto que contiene los detalles del nuevo cronograma de ingreso de notas</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no registrar el cronograma de ingreso de notas.</returns>
        [HttpPost("nuevo")]
        public async Task<IActionResult> New(NewScoreInputSchedule model)
        {
            if (await _scoreInputScheduleService.AnyByTermIdCourseComponentId(model.TermId, model.CourseComponentId))
                return BadRequest("El componente ya ha sido usado en el periodo académico indicado.");

            if (model.CourseComponentId.HasValue)
            {
                if (model.Details == null || model.Details.Count() == 0)
                    return BadRequest("No existen detalles en el cronograma creado.");

                if (model.Details.Any(x => string.IsNullOrEmpty(x.InputDateTime)))
                    return BadRequest("Asignar correctamente las fechas a las unidades.");
            }

            var scoreInputSchedule = new ScoreInputSchedule
            {
                TermId = model.TermId,
                CourseComponentId = model.CourseComponentId,
                Details = model.Details != null && model.Details.Any() ? model.Details.Select(x => new ScoreInputScheduleDetail { NumberOfUnit = x.Unit, InputDate = ConvertHelpers.DatepickerToUtcDateTime(x.InputDateTime) }).ToList() : null
            };

            await _scoreInputScheduleService.InsertAsync(scoreInputSchedule);

            return Ok();
        }

        /// <summary>
        /// Método para editar un cronograma de ingreso de notas
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados del cronograma de ingreso de notas</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no actualizar el cronograma de ingreso de notas.</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(EditScoreInputSchedule model)
        {
            if (model.Details == null || model.Details.Count() == 0)
                return BadRequest("No existen detalles en el cronograma creado.");

            if (model.Details.Any(x => string.IsNullOrEmpty(x.InputDateTime)))
                return BadRequest("Asignar correctamente las fechas a las unidades.");

            var scoreInputSchedule = await _scoreInputScheduleService.GetAsync(model.Id);

            var details = await _scoreInputScheduleDetailService.GetAllByFilter(model.Id);

            foreach (var item in model.Details)
            {
                var detail = details.First(x => x.Id == item.Id);
                detail.NumberOfUnit = item.Unit;
                detail.InputDate = ConvertHelpers.DatepickerToUtcDateTime(item.InputDateTime);
            }

            await _scoreInputScheduleDetailService.UpdateRange(details);

            return Ok();
        }

        /// <summary>
        /// Método para eliminar un cronograma de ingreso de notas
        /// </summary>
        /// <param name="id">Identificador del cronograma de ingreso de notas</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar el cronograma de ingreso de notas.</returns>
        [HttpPost("{id}/eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var details = await _scoreInputScheduleDetailService.GetAllByFilter(id);
            await _scoreInputScheduleDetailService.DeleteRange(details);

            var scoreInputSchedule = await _scoreInputScheduleService.GetAsync(id);
            await _scoreInputScheduleService.DeleteAsync(scoreInputSchedule);

            return Ok();
        }

        /// <summary>
        /// Obtiene la cantidad de componentes 
        /// </summary>
        /// <param name="id">Identificador del componente</param>
        /// <returns>Retorna un objeto con los componentes</returns>
        [HttpGet("componente-por-curso/{id}")]
        public async Task<IActionResult> GetComponentDetail(Guid id)
        {
            if(id == Guid.Empty)
                return Ok(new { quantity = "Evaluaciones" });

            var componentQuantity = (await _courseComponentService.GetAsync(id)).QuantityOfUnits;
            return Ok(new { quantity = componentQuantity });
        }

        /// <summary>
        /// Vista donde se muestra el avance de registro de notas
        /// </summary>
        /// <param name="id">Identificador del cronograma de ingreso de notas</param>
        /// <returns>Retorna la vista</returns>
        [HttpGet("componente-por-curso/{id}/reporte")]
        public async Task<IActionResult> Report(Guid id)
        {
            var entity = await _scoreInputScheduleService.GetAsync(id);
            var term = await _termService.Get(entity.TermId);
            var details = await _scoreInputScheduleDetailService.GetAllByFilter(id);
            var model = new ReportScoreInputSchedule
            {
                Id = id,
                Term = term.Name,
                ByUnits = entity.CourseComponentId.HasValue,
                TermId = entity.TermId,
                Details = details.Select(x => new ReportDetail
                {
                    Unit = x.NumberOfUnit,
                    DateTime = x.InputDate.ToLocalDateFormat()
                }).ToList()
            };

            return View(model);
        }

        /// <summary>
        /// Obtiene el avance de ingreso de notas de las secciones habilitadas en base a los siguientes parametros
        /// </summary>
        /// <param name="id">Identificador del cronograma de ingreso de notas</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <param name="unit">Número de unidad</param>
        /// <param name="status">Estado</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <param name="week">Semana</param>
        /// <returns>Retorna un objeto con los datos para ser usado en tablas</returns>
        [HttpGet("componente-por-curso/{id}/reporte/get")]
        public async Task<IActionResult> GetReport(Guid id, Guid? careerId, Guid? curriculumId, int? unit, byte? status, Guid? academicDepartmentId, string searchValue, int? week)
        {
            var paremeters = _dataTablesService.GetSentParameters();
            var result = await _scoreInputScheduleService.GetReportScoreInputScheduleDatatable(paremeters, id, careerId, curriculumId, unit, status, academicDepartmentId, User, searchValue, week);
            return Ok(result);
        }

        /// <summary>
        /// Genera un reporte del avance de ingreso de notas de las secciones habilitadas en base a los siguientes parameotrs
        /// </summary>
        /// <param name="id">Identificador del cronograma de ingreso de notas</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <param name="unit">Número de unidad</param>
        /// <param name="status">Estado</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <param name="week">Semana</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("componente-por-curso/{id}/reporte/excel")]
        public async Task<IActionResult> GeteReportExcel(Guid id, Guid? careerId, Guid? curriculumId, int? unit, byte? status, Guid? academicDepartmentId, int? week)
        {
            var scoreInputSchedule = await _scoreInputScheduleService.GetAsync(id);
            var result = await _scoreInputScheduleService.GetReportScoreInputSchedule(id, careerId, curriculumId, unit, status, academicDepartmentId, User, week);
            var dt = new DataTable
            {
                TableName = "Reporte de Ingreso"
            };

            dt.Columns.Add("Docente Principal");
            dt.Columns.Add("Departamento Académico");
            //dt.Columns.Add("Condición");
            //dt.Columns.Add("Dedicación");
            dt.Columns.Add("Carrera");
            dt.Columns.Add("Curso");
            dt.Columns.Add("Sección");
            dt.Columns.Add("Ciclo");
            if (scoreInputSchedule.CourseComponentId.HasValue)
            {
                dt.Columns.Add("Unidad");
                dt.Columns.Add("Eva. con Notas");
                dt.Columns.Add("Total Eva.");
            }
            else
            {
                dt.Columns.Add("Evaluación");
                dt.Columns.Add("Semana");
            }

            dt.Columns.Add("Estado");
            dt.Columns.Add("Fec. Subida");

            foreach (var item in result.Details)
            {
                if (scoreInputSchedule.CourseComponentId.HasValue)
                {
                    if (item.AllEvaluationWithGrades)
                    {
                        if (item.WasLate)
                        {
                            item.Status = "Tarde";
                        }
                        else
                        {
                            item.Status = "Cumplió";
                        }
                    }
                    else
                    {
                        if (item.TimeIsUp)
                        {
                            item.Status = "Incumplió";
                        }
                        else
                        {
                            item.Status = "Pendiente";
                        }
                    }

                    dt.Rows.Add(item.Teachers, item.AcademicDepartments,/*item.TeacherConditions,item.TeacherDedications,*/ item.Career, item.Course, item.Section, item.Cycle, item.UnitNumber, item.EvaluationsWithGrades,item.TotalEvaluations,item.Status, item.LastGradeRegistration);

                }
                else
                {
                    var lastGradeRegistationDateTime = item.HasGradeRegistration ? item.LastGradeRegistationDateTime.ToString() : "-";
                    if (item.HasGradeRegistration)
                    {
                        if (item.TimeIsUp)
                        {
                            item.Status = "Publicado";
                        }
                        else
                        {
                            item.Status = "Tarde";
                        }
                    }
                    else
                    {
                        if (item.RegisterOnClass)
                        {
                            item.Status = "Evaluado";
                        }
                        else
                        {
                            item.Status = "Pendiente";
                        }
                    }
                    dt.Rows.Add(item.Teachers, item.AcademicDepartments,item.Career, item.Course, item.Section, item.Cycle, item.Evaluation, $"SEMANA {item.EvaluationWeek}",item.Status, lastGradeRegistationDateTime);

                }
            }

            dt.AcceptChanges();

            var img = Path.Combine(_webHostEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Reporte de Ingreso de Notas.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Reporte de Ingreso de Notas", /*img*/null, 8);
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
        /// Obtiene un reporte del cumplimiento de registro de notas de las secciones habilitadas
        /// </summary>
        /// <param name="id">Identificador del cronograma de ingreso de notas</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <param name="unit">Unidad</param>
        /// <param name="status">Estado</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("componente-por-curso/{id}/reporte/pdf")]
        public async Task<IActionResult> GetReportPdf(Guid id, Guid? careerId, Guid? curriculumId, int? unit, byte? status, Guid? academicDepartmentId)
        {
            var result = await _scoreInputScheduleService.GetReportScoreInputSchedule(id, careerId, curriculumId, null, null, null, User,null);
            var model = new ConsolidatedReportPdf
            {
                Sections = result.Details.GroupBy(x => x.SectionId)
                .Select(x => new SectionViewModel
                {
                    AcademicYear = x.Select(y => y.Cycle).FirstOrDefault(),
                    Career = x.Select(y => y.Career).FirstOrDefault(),
                    Code = x.Select(y => y.Section).FirstOrDefault(),
                    Course = x.Select(y => y.Course).FirstOrDefault(),
                    PrincipalTeacher = x.Select(y=>y.Teachers).FirstOrDefault(),
                    CourseUnits = x.Select(y=> new CourseUnitReportViewModel
                    {
                        Status = y.AllEvaluationWithGrades ? y.WasLate ? "Sí(T)" : "Sí" : y.TimeIsUp ? "Incumplió" : "Pendiente",
                        Unit = $"{y.UnitNumber}",
                    }).ToList()
                })
                .ToList()
            };

            return Ok(model);
        }

        /// <summary>
        /// Vista donde se muestran la cantidad de evaluaciones vs evaluaciones calificadas de las secciones habilitadas
        /// </summary>
        /// <returns></returns>
        [HttpGet("reporte-consolidado")]
        public IActionResult ConsolidatedReport()
            => View();

        /// <summary>
        /// Listado de secciones habilitadas donde se detalla las evaluaciones creadas vs evaluaciones calificadas
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <param name="search">Texto de búsqueda</param>
        /// <param name="status">Estado</param>
        /// <returns>Retorna un objeto con los datos para ser usado en tablas</returns>
        [HttpGet("get-reporte-consolidado")]
        public async Task<IActionResult> GetConsolidatedReport(Guid? termId, Guid? careerId, Guid? curriculumId, string search, byte status)
        {
            var parameters = _dataTablesService.GetSentParameters();

            if (!termId.HasValue)
            {
                var term = await _termService.GetActiveTerm();
                termId = term.Id;
            }

            var result = await _scoreInputScheduleService.GetReportConsolidatedScoreInputSchedule(parameters, User, termId.Value, careerId, curriculumId, search, status);
            return Ok(result);
        }

        /// <summary>
        /// Genera un reporte donde se muestra el listado de secciones habilitadas donde se detalla las evaluaciones creadas vs evaluaciones calificadas
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <param name="status">Estado</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("get-reporte-consolidado-pdf")]
        public async Task<IActionResult> GetConsolidiatedReportPdf(Guid? termId, Guid? careerId, Guid curriculumId, byte status)
        {
            if (!termId.HasValue)
            {
                var currentTerm = await _termService.GetActiveTerm();
                termId = currentTerm.Id;
            }

            var term = await _termService.Get(termId.Value);

            var data = await _scoreInputScheduleService.GetReportConsolidatedScoreInputSchedule(User,termId.Value, careerId,curriculumId,status);
            var model = new ReportScoreInputScheduleConsolidatedViewModel
            {
                Career = "Todas",
                Term = term.Name,
                Img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                Details = data.Select(x => new ReportScoreInputScheduleConsolidatedDetailsViewModel
                {
                    Teachers = string.IsNullOrEmpty(x.Teacher) ? "Sin Asignar" : x.Teacher,
                    Complete = x.Complete,
                    CourseUnitsQuantity = x.CourseUnitsQuantity,
                    CourseCode = x.CourseCode,
                    CourseName = x.CourseName,
                    HasEvaluations = x.HasEvaluations,
                    Section = x.Section,
                    Evaluations = x.Evaluations
                })
                .ToList()
            };

            model.HeaderText = _reportSettings.GetConsolidiatedReportPdfHeaderText;

            if (careerId.HasValue && careerId != Guid.Empty)
            {
                var career = await _careerService.Get(careerId.Value);
                model.Career = career.Name;
            }

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE CONSOLIDADO"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/ScoreInputSchedule/ConsolidatedReportPdf.cshtml", model);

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

            var fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Genera un reporte donde se muestra el listado de secciones habilitadas donde se detalla las evaluaciones creadas vs evaluaciones calificadas
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <param name="status">Estado</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("get-reporte-consolidado-excel")]
        public async Task<IActionResult> GetConsolidiatedReportExcel(Guid? termId, Guid? careerId, Guid curriculumId, byte status)
        {
            if (!termId.HasValue)
            {
                var currentTerm = await _termService.GetActiveTerm();
                termId = currentTerm.Id;
            }

            var term = await _termService.Get(termId.Value);

            var data = await _scoreInputScheduleService.GetReportConsolidatedScoreInputSchedule(User, termId.Value, careerId, curriculumId, status);
            var model = new ReportScoreInputScheduleConsolidatedViewModel
            {
                Career = "Todas",
                Term = term.Name,
                Img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                Details = data.Select(x => new ReportScoreInputScheduleConsolidatedDetailsViewModel
                {
                    Teachers = string.IsNullOrEmpty(x.Teacher) ? "Sin Asignar" : x.Teacher,
                    Complete = x.Complete,
                    CourseUnitsQuantity = x.CourseUnitsQuantity,
                    CourseCode = x.CourseCode,
                    CourseName = x.CourseName,
                    HasEvaluations = x.HasEvaluations,
                    Section = x.Section,
                    Evaluations = x.Evaluations
                })
                .ToList()
            };

            model.HeaderText = _reportSettings.GetConsolidiatedReportExcelHeaderText;

            if (careerId.HasValue && careerId != Guid.Empty)
            {
                var career = await _careerService.Get(careerId.Value);
                model.Career = career.Name;
            }

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Curso");
            dt.Columns.Add("Sección");
            dt.Columns.Add("Docente(s)");
            dt.Columns.Add("Cant. Evaluaciones");
            dt.Columns.Add("Estado");

            foreach (var item in model.Details)
            {
                var statusStr = "Sin Evaluaciones";

                if (item.HasEvaluations)
                {
                    if (item.Complete)
                    {
                        statusStr = "Cumplió";
                    }
                    else
                    {
                        statusStr = "Pendiente";
                    }
                }

                dt.Rows.Add(item.CourseCode,item.CourseName,item.Section,item.Teachers,item.Evaluations, statusStr);
            }

            dt.AcceptChanges();
            var fileName = $"Listado de Cursos.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Reporte Consolidado ({model.Career})", null);
                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
