using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.CourseViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.ENTITIES.Base;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Implementations;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/cursos")]
    public class CourseController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly ICourseService _courseService;
        private readonly ICourseTermService _courseTermService;
        private readonly IDataTablesService _dataTablesService;
        private readonly AkdemicContext _context;
        private readonly IEvaluationService _evaluationService;
        private readonly ISectionCodeService _sectionCodeService;
        private readonly ISectionService _sectionService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly IClassScheduleService _classScheduleService;
        private readonly ITeacherScheduleService _teacherScheduleService;
        private readonly IUserService _userService;
        private readonly IClassStudentService _classStudentService;
        private readonly IConfigurationService _configurationService;

        public CourseController(IOptions<CloudStorageCredentials> storageCredentials,
            IDataTablesService dataTablesService,
            AkdemicContext context,
            ITermService termService,
            ICourseService courseService,
            ICourseTermService courseTermService,
            IEvaluationService evaluationService,
            ISectionCodeService sectionCodeService,
            ISectionService sectionService,
            ITeacherSectionService teacherSectionService,
            IClassScheduleService classScheduleService,
            ITeacherScheduleService teacherScheduleService,
            IUserService userService,
            IClassStudentService classStudentService,
            IConfigurationService configurationService
            ) : base(termService)
        {
            _dataTablesService = dataTablesService;
            _context = context;
            _storageCredentials = storageCredentials;
            _courseService = courseService;
            _courseTermService = courseTermService;
            _evaluationService = evaluationService;
            _sectionCodeService = sectionCodeService;
            _sectionService = sectionService;
            _teacherSectionService = teacherSectionService;
            _classScheduleService = classScheduleService;
            _teacherScheduleService = teacherScheduleService;
            _userService = userService;
            _classStudentService = classStudentService;
            _configurationService = configurationService;
        }


        #region --- COURSE MANAGEMENT ---
        /// <summary>
        /// Retorna la lista completa de Cursos existentes filtrados por Periodo Académico, Área/Carrera y/o Estado.
        /// </summary>
        /// <param name="pid">Id del Periodo Académico.</param>
        /// <param name="aid">Id del Área/Carrera.</param>
        /// <param name="status">Estado del Curso.</param>
        /// <returns>Lista de cursos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetCourses(Guid pid, Guid aid, Guid cid, byte? ayid, Guid apid, string search)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            var paginationParameter = _dataTablesService.GetSentParameters();

            var courses = await _courseService.GetAllByParameters(paginationParameter, pid, aid, cid, ayid, apid, search);

            var time = stopwatch.Elapsed.ToString();

            return Ok(courses);
        }

        /// <summary>
        /// Retorna el detalle de un Curso en base a su Id.
        /// </summary>
        /// <param name="id">Id del Curso.</param>
        /// <returns>Información del curso</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> GetCourse(Guid id)
        {
            var c = await _courseService.GetAsync(id);
            var result = new
            {
                id = c.Id,
                code = c.Code,
                name = c.Name,
                area = c.AreaId,
                career = c.CareerId,
                program = c.AcademicProgramId,
                component = c.CourseComponentId,
                credits = c.Credits,
                courseTypeId = c.CourseTypeId,
                c.TheoreticalHours,
                c.PracticalHours
            };
            return Ok(result);
        }
        /// <summary>
        /// Método para crear un nuevo Curso.
        /// </summary>
        /// <param name="model">Objeto con los datos del Curso.</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> CreateCourse([Bind(Prefix = "Add")] CourseViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(model);
            var exist = await _courseService.AnyByCodeAndName(model.Code, model.Name.ToUpper());
            if (exist)
                return BadRequest("Ya existe un Curso con el mismo código y nombre.");

            return await SaveCourse(model, new Course());
        }
        /// <summary>
        /// Método para editar un Curso existente.
        /// </summary>
        /// <param name="model">Objeto con los datos del Curso.</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> EditCourse([Bind(Prefix = "Edit")] CourseViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(model);

            var course = await _courseService.GetAsync(model.Id.Value);
            if (course.AcademicProgramId != model.AcademicProgramId || course.Credits != model.Credits)
            {
                if (await _courseTermService.AnyByCourseIdAndTermStatus(model.Id.Value, ConstantHelpers.TERM_STATES.FINISHED))
                    return BadRequest("No puede modificar el curso porque tiene información relacionada.");
            }

            //if (await _courseService.AnyByCode(model.Code, model.Id))
            //    return BadRequest("Ya existe un Curso con el mismo código.");

            return await SaveCourse(model, course);
        }
        /// <summary>
        /// Método para sobreescribir y guardar un Curso.
        /// </summary>
        /// <param name="model">Objeto con los nuevos datos del Curso.</param>  
        /// <param name="course">Curso que será modificado.</param>
        /// <returns>Código de estado HTTP</returns>
        private async Task<ActionResult> SaveCourse(CourseViewModel model, Course course)
        {
            course.Code = model.Code;
            course.Name = model.Name;
            course.CourseTypeId = model.CourseTypeId;
            course.Credits = model.Credits;
            course.AreaId = model.AreaId;
            course.CareerId = model.CareerId;
            course.AcademicProgramId = model.AcademicProgramId;
            course.CourseComponentId = model.ComponentId;

            var term = await _termService.GetActiveTerm();
            if (term != null && course.Id != Guid.Empty)
            {
                var sections = await _sectionService.GetAllByCourseAndTerm(course.Id, term.Id);
                var classSchedules = await _classScheduleService.GetAllBySections(sections.Select(x => x.Id).ToList());

                var configuration = await _configurationService.GetByKey(ConstantHelpers.Configuration.Enrollment.PEDAGOGICAL_HOUR_TIME);
                if (configuration == null)
                    return BadRequest("No se ha encontrado el tiempo por hora pedagógica.");

                int.TryParse(configuration.Value, out var pedagogical_hour_time);

                var totalTheorialhours = classSchedules.Where(x => x.SessionType == ConstantHelpers.SESSION_TYPE.THEORY).Select(x =>
                    ((x.EndTime - x.StartTime).TotalMinutes) / pedagogical_hour_time).OrderByDescending(x => x).FirstOrDefault();

                var totalPracticalHours = classSchedules.Where(x => x.SessionType == ConstantHelpers.SESSION_TYPE.PRACTICE).Select(x =>
                    ((x.EndTime - x.StartTime).TotalMinutes) / pedagogical_hour_time).OrderByDescending(x => x).FirstOrDefault();

                if (totalTheorialhours > model.TheoreticalHours)
                    return BadRequest($"No se puede cambiar las horas teóricas ya que se encontraron horarios relacionados que tienen un total de {totalTheorialhours:F} horas");

                if (totalPracticalHours > model.PracticalHours)
                    return BadRequest($"No se puede cambiar las horas prácticas ya que se encontraron horarios relacionados que tienen un total de {totalPracticalHours:F} horas");
            }

            course.PracticalHours = model.PracticalHours;
            course.TheoreticalHours = model.TheoreticalHours;

            if (course.Id == Guid.Empty)
                await _courseService.InsertAsync(course);
            else
                await _courseService.UpdateAsync(course);
            return Ok();
        }
        /// <summary>
        /// Método para activar/desactivar un Curso.
        /// </summary>
        /// <param name="id">Id del Curso a activar/desactivar.</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar/post")]
        public async Task<ActionResult> DeleteCourse(Guid id)
        {
            var curriculums = await _context.Curriculums.Where(x => x.AcademicYearCourses.Any(y => y.CourseId == id)).Select(x => $"{x.Career.Name}-{x.Code}").ToListAsync();
            if (curriculums.Any())
                return BadRequest($"El curso esta asignado a los planes de estudio : {string.Join("; ", curriculums)}");

            var studentSections = await _context.StudentSections.AnyAsync(x => x.Section.CourseTerm.CourseId == id);

            if (studentSections)
                return BadRequest("El curso tiene alumnos matriculados.");

            await _courseService.DeleteById(id);

            return Ok();
        }

        [HttpGet("reporte-excel")]
        public async Task<IActionResult> DownloadExcelReport(Guid pid, Guid aid, Guid cid, byte? ayid, Guid apid, string search)
        {
            var courses = await _courseService.GetAllByParametersReportData(pid, aid, cid, ayid, apid, search);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Nombre");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Tipo");
            dt.Columns.Add("Créditos");

            foreach (var item in courses)
                dt.Rows.Add(item.Code, item.Name, item.AreaCareer, item.Type, item.Credits);

            dt.AcceptChanges();

            var fileName = $"Reporte de Cursos Registrados.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Cursos", null, 5);

                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        #endregion

        #region --- COURSE TERM MANAGEMENT ---
        /// <summary>
        /// Retorna la lista completa Cursos relacionados a un Periodo Académico.
        /// </summary>
        /// <param name="cid">Id del Curso.</param>
        /// <param name="pid">Id del Periodo Académico.</param>
        /// <returns>Lista de cursos</returns>
        [HttpGet("{cid}/periodo/{pid}/get")]
        public async Task<IActionResult> GetCourseTerm(Guid cid, Guid pid)
        {
            if (cid.Equals(Guid.Empty))
                return NotFound($"No se pudo encontrar el Curso con id '{ cid }'.");
            if (pid.Equals(Guid.Empty))
                return NotFound($"No se pudo encontrar el Periodo con id '{ pid }'.");
            var ct = await _courseTermService.GetcourseTermEnrollemtn(cid, pid);
            var result = new
            {
                course = ct.Course.Name,
                term = ct.Term.Name,
                credits = ct.Course.Credits,
                weekhours = ct.WeekHours
            };
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de códigos de sección disponibles
        /// </summary>
        /// <param name="q">Término para filtrar las secciones</param>
        /// <returns>Lista de códigos</returns>
        [HttpGet("get/course-code")]
        public async Task<IActionResult> GetCourseSectionCode(string q)
        {
            var model = await _sectionCodeService.GetAll();


            if (!string.IsNullOrEmpty(q))
                model = model.Where(x =>
                    x.Description.Contains(q));

            var result = model.OrderBy(x => x.Description).Select(x => new
            {
                id = x.Description,
                text = x.Description
            }).ToList();

            return Ok(new
            {
                items = result
            });
        }
        /// <summary>
        /// Método para descargar el temario del curso
        /// </summary>
        /// <param name="cid">Id del curso</param>
        /// <param name="pid">Id del periodo académico</param>
        /// <returns>Documento adjunto del temario</returns>
        [HttpGet("{cid}/periodo/{pid}/temario/descargar")]
        public async Task DownloadTemary(Guid cid, Guid pid)
        {
            try
            {
                CourseTerm courseTerm = await _courseTermService.GetcourseTermEnrollemtn(cid, pid);
                using (MemoryStream mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.TEMARY, courseTerm.Temary.Split('/').Last());

                    // Download file             
                    string fileName = $"{courseTerm.Course.Code}_{ConvertHelpers.RemoveAccent(courseTerm.Course.Name)}_{courseTerm.Term.Name}_Temario.pdf";
                    var text = string.Format("inline;filename=\"{0}\"", fileName.Normalize().Replace(' ', '_'));
                    HttpContext.Response.Headers["Content-Disposition"] = text;
                    mem.Position = 0;
                    await mem.CopyToAsync(HttpContext.Response.Body);
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// Método para eliminar la relación de un Curso con un Periodo Académico.
        /// </summary>
        /// <param name="id">Id de la relación del Curso con un Periodo Académico a eliminar.</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("cursoperiodo/eliminar/post")]
        public async Task<IActionResult> DeleteCourseTerm(Guid id)
        {
            CourseTerm courseTerm = await _courseTermService.GetAsync(id);

            var exsit = await _courseTermService.AnyByIdAndTermStatus(id, ConstantHelpers.TERM_STATES.FINISHED);
            if (exsit)
                return BadRequest("No puede modificar el Curso para un Periodo Académico finalizado.");

            await _courseTermService.DeleteById(id);
            return Ok();
        }
        #endregion

        #region --- EVALUATIONS MANAGEMENT ---
        /// <summary>
        /// Retorna la lista completa de Evaluaciones existentes.
        /// </summary>
        /// <param name="cid">Id del Curso.</param>
        /// <param name="pid">Id del Periodo Académico.</param>
        /// <returns>Lista de evaluaciones</returns>
        [HttpGet("{cid}/periodo/{pid}/evaluaciones/get")]
        public async Task<IActionResult> GetCourseTermEvaluations(Guid cid, Guid pid)
        {
            if (cid.Equals(Guid.Empty))
                return NotFound($"No se pudo encontrar un Curso con el id '{ cid }'.");
            if (pid.Equals(Guid.Empty))
                return NotFound($"No se pudo encontrar un Periodo con el id '{ pid }'.");


            var result = (await _evaluationService.GetAllByCourseAndTerm(cid, pid))
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name,
                    percentage = x.Percentage,
                    retrievable = x.Retrievable
                }).ToList();
            return Ok(result);
        }
        /// <summary>
        /// Retorna el detalle de una Evaluación en base a su Id.
        /// </summary>
        /// <param name="id">Id de la Evaluación.</param>
        /// <returns>Información de la evaluación</returns>
        [HttpGet("evaluaciones/{id}/get")]
        public async Task<IActionResult> GetEvaluation(Guid id)
        {
            var model = await _evaluationService.Get(id);
            var result = new
            {
                id = model.Id,
                name = model.Name,
                percentage = model.Percentage,
                retrievable = model.Retrievable
            };
            return Ok(result);
        }
        /// <summary>
        /// Método para crear una nueva Evaluación.
        /// </summary>
        /// <param name="model">Objeto con los datos de la Evaluación.</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{cid}/periodo/{pid}/evaluaciones/crear/post")]
        public async Task<IActionResult> CreateEvaluation(EvaluationFieldsViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(model);
            var courseTerm = await _courseTermService.GetCourseTermWithTermAndSections(model.CourseTermId);

            if (courseTerm.Term.Status.Equals(ConstantHelpers.TERM_STATES.FINISHED))
                return BadRequest("No puede crear una Evaluación para un Periodo Académico finalizado.");

            if (courseTerm.Evaluations.Any(x => x.Name.Equals(model.Name)))
                return BadRequest("Ya existe una Evaluación en el curso con el mismo nombre.");

            if (courseTerm.Evaluations.Sum(x => x.Percentage) + model.Percentage > 100)
                return BadRequest("El porcentaje dado sobrepasa el límite de 100%.");

            return await SaveEvaluation(model, new Evaluation() { CourseTermId = courseTerm.Id });
        }
        /// <summary>
        /// Método para editar una Evaluación existente.
        /// </summary>
        /// <param name="model">Objeto con los datos de la Evaluación.</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{cid}/periodo/{pid}/evaluaciones/editar/post")]
        public async Task<IActionResult> EditEvaluation(EvaluationViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(model);

            var courseTerm = await _courseTermService.GetCourseTermWithTermAndSections(model.Fields.CourseTermId);

            if (courseTerm.Term.Status.Equals(ConstantHelpers.TERM_STATES.FINISHED))
                return BadRequest("No puede modificar una Evaluación para un Periodo Académico finalizado.");

            if (courseTerm.Evaluations.Any(x => x.Name.Equals(model.Fields.Name) && !x.Id.Equals(model.EvaluationId)))
                return BadRequest("Ya existe una Evaluación en el curso con el mismo nombre.");

            if (courseTerm.Evaluations.Where(x => !x.Id.Equals(model.EvaluationId)).Sum(x => x.Percentage) + model.Fields.Percentage > 100)
                return BadRequest("El porcentaje dado sobrepasa el límite de 100%.");

            return await SaveEvaluation(model.Fields, await _evaluationService.Get(model.EvaluationId));
        }
        /// <summary>
        /// Método para sobreescribir y guardar una Evaluación.
        /// </summary>
        /// <param name="model">Objeto con los nuevos datos de la Evaluación.</param>
        /// <param name="evaluation">Evaluación que será modificada.</param>
        /// <returns>Código de estado HTTP</returns>
        private async Task<IActionResult> SaveEvaluation(EvaluationFieldsViewModel model, Evaluation evaluation)
        {
            evaluation.Name = model.Name;
            evaluation.Percentage = model.Percentage;
            evaluation.Retrievable = model.Retrievable;

            if (evaluation.Id == Guid.Empty || evaluation.Id != null)
                await _evaluationService.InsertAsync(evaluation);
            else
                await _evaluationService.UpdateAsync(evaluation);

            return Ok();
        }
        /// <summary>
        /// Método para eliminar una Evaluación.
        /// </summary>
        /// <param name="id">Id de la Evaluación a eliminar.</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{cid}/periodo/{pid}/evaluaciones/eliminar/post")]
        public async Task<IActionResult> DeleteEvaluation(Guid pid, Guid id)
        {
            Evaluation evaluation = await _evaluationService.Get(id);

            if ((await _termService.Get(id)).Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede eliminar una Evaluación para un Periodo Académico finalizado.");

            await _evaluationService.DeleteById(id);
            return Ok();
        }
        #endregion

        #region --- VIEWS ---
        /// <summary>
        /// Retorna la vista inicial de la gestión de cursos
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Vista de gestión de un curso dentro de un periodo específico
        /// </summary>
        /// <param name="cid">Id del curso</param>
        /// <param name="pid">Id del periodo académico</param>
        /// <returns>Vista del curso en periodo</returns>
        [HttpGet("{cid}/periodo/{pid}")]
        public async Task<IActionResult> CourseTerm(Guid cid, Guid pid)
        {
            try
            {
                if (cid.Equals(Guid.Empty) || pid.Equals(Guid.Empty))
                    throw new ApplicationException($"Invalid Id");

                var course = await _courseService.GetAsync(cid);
                var term = await _termService.Get(pid);

                if (course is null || term is null)
                    throw new ApplicationException($"Invalid course or term");

                if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                    throw new ApplicationException($"Attemp to modify a course that belongs to a finished term");

                var objViewModel = new CourseEditViewModel()
                {
                    //Id = courseTerm.Id,
                    PracticalHours = course.PracticalHours,
                    TheoreticalHours = course.TheoreticalHours,
                    VirtualHours = course.VirtualHours,
                    SeminarHours = course.SeminarHours,
                    TermName = term.Name,
                    CourseId = course.Id,
                    CourseName = course.Name,
                    TermId = term.Id,
                    CourseCode = course.Code,
                    Evaluation = new EvaluationViewModel
                    {
                        Fields = new EvaluationFieldsViewModel()
                    },
                    Section = new SectionViewModel()
                    {
                        Fields = new SectionFieldsViewModel(),
                        ClassSchedule = new ClassScheduleViewModel()
                    }
                    //Evaluation = new EvaluationViewModel() { Fields = new EvaluationFieldsViewModel() { CourseTermId = courseTerm.Id } },
                    //Section = new SectionViewModel() { Fields = new SectionFieldsViewModel() { CourseTermId = courseTerm.Id }, ClassSchedule = new ClassScheduleViewModel() }
                };

                return View(objViewModel);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        /// <summary>
        /// Retorna la lista de planes de estudio en los que existe el curso
        /// </summary>
        /// <param name="courseId">Id del curso</param>
        /// <returns>Lista de planes</returns>
        [HttpGet("planes-estudio/get-datatable")]
        public async Task<IActionResult> GetCurriculumsDatatable(Guid courseId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _courseService.GetCurriculumsByCourseDatatable(parameters, courseId);
            return Ok(result);
        }

        #endregion

        #region -- Course --
        /// <summary>
        /// Método para editar la información básica de un curso
        /// </summary>
        /// <param name="pid">Id del periodo académico</param>
        /// <param name="model">Parámetros del curso</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{cid}/periodo/{pid}/editar/post")]
        public async Task<IActionResult> EditCourse(Guid pid, CourseEditViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(model);

            var term = await _termService.Get(pid);

            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede modificar el Curso para un Periodo Académico finalizado.");

            var course = await _courseService.GetAsync(model.CourseId);

            if (course == null)
                return BadRequest("No se encontró el curso seleccionado.");

            course.PracticalHours = model.PracticalHours;
            course.TheoreticalHours = model.TheoreticalHours;
            course.SeminarHours = model.SeminarHours;
            course.VirtualHours = model.VirtualHours;
            await _courseService.UpdateAsync(course);
            return Ok();
        }
        #endregion

        #region --- SECTIONS MANAGEMENT ---
        /// <summary>
        /// Retorna la lista de secciones de un curso en un periodo específico
        /// </summary>
        /// <param name="search">Término para filtrar las secciones</param>
        /// <param name="cid">Id del curso</param>
        /// <param name="pid">Id del periodo académico</param>
        /// <returns>Lista de secciones</returns>
        [HttpGet("{cid}/periodo/{pid}/secciones/get")]
        public async Task<IActionResult> GetCourseTermSections(string search, Guid cid, Guid pid)
        {
            var result = await _sectionService.GetAllCourseSectionsDataTableClientSide(cid, pid, search);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la información de una sección específica
        /// </summary>
        /// <param name="id">Id de la sección</param>
        /// <returns>Información de la sección</returns>
        [HttpGet("secciones/{id}/get")]
        public async Task<IActionResult> GetSection(Guid id)
        {
            var x = await _sectionService.GetWithTeacherSectionsAndClassSchedules(id);
            var result = new
            {
                id = x.Id,
                code = x.Code,
                teachers = (x.TeacherSections != null) ? x.TeacherSections.Select(ts => new { ts.Teacher.User.FullName, ts.TeacherId, }) : null,
                vacancies = x.Vacancies
            };
            return Ok(result);
        }
        /// <summary>
        /// Método para crear una nueva sección del curso
        /// </summary>
        /// <param name="model">Parámetros de la nueva sección</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{cid}/periodo/{pid}/secciones/crear/post")]
        [HttpPost("periodo/secciones/crear/post")]
        public async Task<IActionResult> CreateSection(SectionFieldsViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(model);

            var term = await _termService.Get(model.TermId);
            var courseTerm = await _courseTermService.GetByFilters(model.CourseId, model.TermId);
            if (courseTerm == null)
            {
                courseTerm = new CourseTerm
                {
                    CourseId = model.CourseId,
                    TermId = model.TermId
                };

                await _courseTermService.InsertAsync(courseTerm);
            }

            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede crear una Sección para un Periodo Académico finalizado.");

            var sections = await _sectionService.GetAllByCourseAndTerm(model.CourseId, model.TermId);

            if (sections.Any(x => x.Code.Equals(model.Code)))
                return BadRequest("Ya existe una Sección en el curso con el mismo código.");

            var section = new Section
            {
                CourseTermId = courseTerm.Id,
                Code = model.Code,
                Vacancies = model.Vacancies
            };
            await _sectionService.InsertAsync(section);
            return await SaveSection(model, section);
        }
        /// <summary>
        /// Método para editar la información de una sección
        /// </summary>
        /// <param name="model">Parámetros de la sección</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{cid}/periodo/{pid}/secciones/editar/post")]
        [HttpPost("periodo/secciones/editar/post")]
        public async Task<IActionResult> EditSection(SectionViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(model);

            if (model.Fields.Vacancies <= 0)
                return BadRequest("El número de vacantes de la sección debe ser mayor a 0.");

            var term = await _termService.Get(model.Fields.TermId);
            var sections = await _sectionService.GetAllByCourseAndTerm(model.Fields.CourseId, model.Fields.TermId);

            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede modificar una Sección para un Periodo Académico finalizado.");

            if (sections.Any(x => x.Code.Equals(model.Fields.Code) && !x.Id.Equals(model.SectionId)))
                return BadRequest("Ya existe una Sección en el curso con el mismo código.");

            var section = await _sectionService.GetWithTeacherSectionsAndClassSchedules(model.SectionId);

            return await SaveSection(model.Fields, section);
        }
        /// <summary>
        /// Método privado uasdo para crear o actualizar una sección
        /// </summary>
        /// <param name="model">Parámetros a actualizar de la sección</param>
        /// <param name="section">Entidad de la sección a actualizar</param>
        /// <returns>Código de estado HTTP</returns>
        private async Task<IActionResult> SaveSection(SectionFieldsViewModel model, Section section)
        {
            section.Code = model.Code;
            section.Vacancies = model.Vacancies;

            if (model.TeacherId != null)
            {
                if (section.TeacherSections != null)
                {
                    var deletedTeachers = section.TeacherSections
                        .Where(x => !model.TeacherId.Contains(x.TeacherId) &&
                                    x.Section.ClassSchedules.Any(cs =>
                                        cs.TeacherSchedules.Any(ts => ts.TeacherId == x.TeacherId))).Select(x => x.Teacher);

                    if (deletedTeachers.Any())
                        return BadRequest(
                            $@"No puede eliminar {(deletedTeachers.Count() > 1 ? "a los profesores" : "al profesor")}: 
                        <ul><li>{string.Join("</li><li>", deletedTeachers.Select(x => x.User.RawFullName))}</li></ul> Ya que 
                        {(deletedTeachers.Count() > 1 ? "tienen" : "tiene")} un horario asignado en la sección, 
                        por favor elimine los horarios pertinentes y vuelva a realizar el cambio.");

                    await _teacherSectionService.DeleteRangeAsync(section.TeacherSections);
                }

                await _teacherSectionService.InsertRangeAsync(model.TeacherId.Select(x =>
                            new TeacherSection { TeacherId = x, SectionId = section.Id }));
            }

            await _sectionService.UpdateAsync(section);

            return Ok();
        }
        /// <summary>
        /// Método para eliminar una sección. Solo se permite eliminar en un periodo activo o pendiente
        /// </summary>
        /// <param name="pid">Id del periodo académico</param>
        /// <param name="id">Id de la sección</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{cid}/periodo/{pid}/secciones/eliminar/post")]
        public async Task<IActionResult> DeleteSection(Guid pid, Guid id)
        {
            var section = await _sectionService.GetWithTeacherSections(id);
            if ((await _termService.Get(pid)).Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede eliminar una Sección para un Periodo Académico finalizado.");

            if (section.TeacherSections != null)
                await _teacherSectionService.DeleteRangeAsync(section.TeacherSections);
            if (section.ClassSchedules != null)
            {
                foreach (var sc in section.ClassSchedules)
                    await _teacherScheduleService.DeleteRange(sc.TeacherSchedules);
                await _classScheduleService.DeleteRangeAsync(section.ClassSchedules);
            }
            await _sectionService.DeleteAsync(section);
            return Ok();
        }
        #endregion

        #region --- CLASS SCHEDULES MANAGEMENT ---
        /// <summary>
        /// Retorna la lista de horarios asignaddos a una sección
        /// </summary>
        /// <param name="cid">Id del curso</param>
        /// <param name="pid">Id del periodo académico</param>
        /// <param name="sid">Id de la sección</param>
        /// <param name="search">Término a filtrar de los horarios</param>
        /// <returns>Lista de horarios</returns>
        [HttpGet("{cid}/periodo/{pid}/secciones/{sid}/horariosclase/get")]
        public async Task<IActionResult> GetSectionClassSchedules(Guid cid, Guid pid, Guid sid, string search)
        {
            if (cid.Equals(Guid.Empty))
                return NotFound($"No se pudo encontrar un Curso con el id '{cid}'.");
            if (pid.Equals(Guid.Empty))
                return NotFound($"No se pudo encontrar un Periodo con el id '{pid}'.");
            if (sid.Equals(Guid.Empty))
                return NotFound($"No se pudo encontrar una Seccion con el id '{sid}'.");

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _classScheduleService.GetSectionClassSchedulesDatatable(sentParameters, sid, search);

            return Ok(result);
        }
        /// <summary>
        /// Método para crear un nuevo horario de clase
        /// </summary>
        /// <param name="model">Parámetros del horario de clase</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{cid}/periodo/{pid}/secciones/horariosclase/crear/post")]
        public async Task<IActionResult> CreateClassSchedule(ClassScheduleFieldsViewModel model)
        {
            if (!ModelState.IsValid || model.SectionId.Equals(Guid.Empty) || model.ClassroomId.Equals(Guid.Empty))
                return BadRequest(ModelState);

            var std = ConvertHelpers.TimepickerToUtcDateTime(model.StartTime);
            var etd = ConvertHelpers.TimepickerToUtcDateTime(model.EndTime);

            if (std >= etd)
                return BadRequest("Rango de tiempo no válido.");

            var st = std.TimeOfDay;
            var et = etd.TimeOfDay;

            var section = await _sectionService.GetWithCourseTermAndClassSchedules(model.SectionId);

            if (section.CourseTerm.Term.Status.Equals(ConstantHelpers.TERM_STATES.FINISHED))
                return BadRequest("No puede crear un Horario de Clase para un Periodo Académico finalizado.");

            //var teachingRange = await _context.TeachingHoursRanges.FirstOrDefaultAsync();
            //if (teachingRange == null)
            //    return BadRequest($"No existe rango de horas hábiles de dictado de clases para los profesores.");
            //if (st < teachingRange.StartTime || et > teachingRange.EndTime)
            //    return BadRequest($"El horario seleccionado no se encuentra dentro del rango de horas hábiles de dictado de clases para los profesores. Debe encontrarse entre las {teachingRange.StartTime.ToLocalDateTimeFormatUtc()} y {teachingRange.EndTime.ToLocalDateTimeFormatUtc()}.");

            if (section.ClassSchedules.Any(x => (x.WeekDay.Equals(model.WeekDay) && IsInConflict(x.StartTime, x.EndTime, st, et))))
                return BadRequest("El rango de horas seleccionado está ocupado.");

            var classroomConflicted = await _classScheduleService.GetWithSectionCourseTermCourse(model.ClassroomId, model.WeekDay, st, et, section.CourseTerm.TermId);

            if (classroomConflicted != null)
                return BadRequest(
                    $"El aula seleccionada se encuentra ocupada en ese rango de horas por una clase de la sección {classroomConflicted.Section.Code} del curso {classroomConflicted.Section.CourseTerm.Course.FullName}.");

            var configuration = await _configurationService.GetByKey(ConstantHelpers.Configuration.Enrollment.PEDAGOGICAL_HOUR_TIME);

            if (configuration == null)
                return BadRequest("No se ha encontrado el tiempo por hora pedagógica.");


            Int32.TryParse(configuration.Value, out var pedagogical_hour_time);

            switch (model.SessionType)
            {
                case ConstantHelpers.SESSION_TYPE.THEORY:
                    if (section.ClassSchedules.Where(x => x.SessionType == ConstantHelpers.SESSION_TYPE.THEORY).Sum(x =>
                    ((x.EndTime - x.StartTime).TotalMinutes) / pedagogical_hour_time) + ((et - st).TotalMinutes / pedagogical_hour_time) >
                    section.CourseTerm.Course.TheoreticalHours)
                        return BadRequest("Las horas dadas sobrepasan el límite de horas de teoría.");
                    break;
                case ConstantHelpers.SESSION_TYPE.PRACTICE:
                    if (section.ClassSchedules.Where(x => x.SessionType == ConstantHelpers.SESSION_TYPE.PRACTICE).Sum(x =>
                        ((x.EndTime - x.StartTime).TotalMinutes) / pedagogical_hour_time) + ((et - st).TotalMinutes / pedagogical_hour_time) >
                        section.CourseTerm.Course.PracticalHours)
                        return BadRequest("Las horas dadas sobrepasan el límite de horas de práctica.");
                    break;
                case ConstantHelpers.SESSION_TYPE.VIRTUAL:
                    if (section.ClassSchedules.Where(x => x.SessionType == ConstantHelpers.SESSION_TYPE.VIRTUAL).Sum(x =>
                        ((x.EndTime - x.StartTime).TotalMinutes) / pedagogical_hour_time) + ((et - st).TotalMinutes / pedagogical_hour_time) >
                        section.CourseTerm.Course.VirtualHours)
                        return BadRequest("Las horas dadas sobrepasan el límite de horas virtuales.");
                    break;
                case ConstantHelpers.SESSION_TYPE.SEMINAR:
                    if (section.ClassSchedules.Where(x => x.SessionType == ConstantHelpers.SESSION_TYPE.SEMINAR).Sum(x =>
                        ((x.EndTime - x.StartTime).TotalMinutes) / pedagogical_hour_time) + ((et - st).TotalMinutes / pedagogical_hour_time) >
                        section.CourseTerm.Course.SeminarHours)
                        return BadRequest("Las horas dadas sobrepasan el límite de horas de seminario.");
                    break;
            }

            if (model.SelectedTeachers != null)
            {
                foreach (var tid in model.SelectedTeachers)
                {
                    var conflictedClass = await _teacherScheduleService.GetConflictedClass(tid, model.WeekDay, st, et, section.CourseTerm.TermId);

                    if (conflictedClass != null)
                    {
                        var user = await _userService.Get(tid);
                        return BadRequest(
                            $"El profesor {user.RawFullName} está ocupado en ese rango de horas por una clase de la sección {conflictedClass.ClassSchedule.Section.Code} del curso {conflictedClass.ClassSchedule.Section.CourseTerm.Course.FullName}.");
                    }
                }
            }

            return await SaveClassSchedule(model, new ClassSchedule() { SectionId = model.SectionId });
        }
        /// <summary>
        /// Método para editar un horario de clase
        /// </summary>
        /// <param name="model">Parámetros del horario a editar</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{cid}/periodo/{pid}/secciones/horariosclase/editar/post")]
        public async Task<IActionResult> EditClassSchedule(ClassScheduleViewModel model)
        {
            if (!ModelState.IsValid || model.Fields.SectionId.Equals(Guid.Empty) || model.Fields.ClassroomId.Equals(Guid.Empty))
                return BadRequest(ModelState);

            var hasAssistances = await _classStudentService.AnyAssistanceByClassScheduleId(model.ClassScheduleId, model.Fields.SectionId);

            if (hasAssistances)
                return BadRequest("No se puede editar un horario en donde ya se ha tomado asistencia de estudiantes");

            var std = ConvertHelpers.TimepickerToUtcDateTime(model.Fields.StartTime);
            var etd = ConvertHelpers.TimepickerToUtcDateTime(model.Fields.EndTime);

            if (std >= etd)
                return BadRequest("Rango de tiempo de no válido.");

            var st = std.TimeOfDay;
            var et = etd.TimeOfDay;

            var section = await _sectionService.GetWithCourseTermAndClassSchedules(model.Fields.SectionId);

            if (section.CourseTerm.Term.Status.Equals(ConstantHelpers.TERM_STATES.FINISHED))
                return BadRequest("No puede modificar un Horario de Clase para un Periodo Académico finalizado.");

            if (section.ClassSchedules.Any(x => !x.Id.Equals(model.ClassScheduleId) && x.WeekDay.Equals(model.Fields.WeekDay) && IsInConflict(x.StartTime, x.EndTime, st, et)))
                return BadRequest("El rango de horas seleccionado está ocupado por otro horario de la misma sección.");

            if (section.ClassSchedules.Where(x => !x.Id.Equals(model.ClassScheduleId)).Sum(x => (x.EndTime - x.StartTime).TotalHours) + (et - st).TotalHours > section.CourseTerm.WeekHours)
                return BadRequest("La horas dadas sobrepasan el límite de horas.");

            var classroomConflicted = await _classScheduleService.GetWithSectionCourseTermCourse(model.Fields.ClassroomId, model.Fields.WeekDay, st, et, section.CourseTerm.TermId, model.ClassScheduleId);

            if (classroomConflicted != null)
                return BadRequest(
                    $"El aula seleccionada se encuentra ocupada en ese rango de horas por una clase de la sección {classroomConflicted.Section.Code} del curso {classroomConflicted.Section.CourseTerm.Course.FullName}.");

            var configuration = await _configurationService.GetByKey(ConstantHelpers.Configuration.Enrollment.PEDAGOGICAL_HOUR_TIME);
            Int32.TryParse(configuration.Value, out var pedagogical_hour_time);


            switch (model.Fields.SessionType)
            {
                case ConstantHelpers.SESSION_TYPE.THEORY:
                    if (section.ClassSchedules.Where(x => x.Id != model.ClassScheduleId &&
                    x.SessionType == ConstantHelpers.SESSION_TYPE.THEORY).Sum(x =>
                    ((x.EndTime - x.StartTime).TotalMinutes) / pedagogical_hour_time) + ((et - st).TotalMinutes / pedagogical_hour_time) >
                    section.CourseTerm.Course.TheoreticalHours)
                        return BadRequest("Las horas dadas sobrepasan el límite de horas de teoría.");
                    break;
                case ConstantHelpers.SESSION_TYPE.PRACTICE:
                    if (section.ClassSchedules.Where(x => x.Id != model.ClassScheduleId &&
                    x.SessionType == ConstantHelpers.SESSION_TYPE.PRACTICE).Sum(x =>
                    ((x.EndTime - x.StartTime).TotalMinutes) / pedagogical_hour_time) + ((et - st).TotalMinutes / pedagogical_hour_time) >
                        section.CourseTerm.Course.PracticalHours)
                        return BadRequest("Las horas dadas sobrepasan el límite de horas de práctica.");
                    break;
                case ConstantHelpers.SESSION_TYPE.VIRTUAL:
                    if (section.ClassSchedules.Where(x => x.Id != model.ClassScheduleId &&
                    x.SessionType == ConstantHelpers.SESSION_TYPE.VIRTUAL).Sum(x =>
                    ((x.EndTime - x.StartTime).TotalMinutes) / pedagogical_hour_time) + ((et - st).TotalMinutes / pedagogical_hour_time) >
                    section.CourseTerm.Course.VirtualHours)
                        return BadRequest("Las horas dadas sobrepasan el límite de horas virtuales.");
                    break;
                case ConstantHelpers.SESSION_TYPE.SEMINAR:
                    if (section.ClassSchedules.Where(x => x.Id != model.ClassScheduleId &&
                    x.SessionType == ConstantHelpers.SESSION_TYPE.SEMINAR).Sum(x =>
                    ((x.EndTime - x.StartTime).TotalMinutes) / pedagogical_hour_time) + ((et - st).TotalMinutes / pedagogical_hour_time) >
                    section.CourseTerm.Course.SeminarHours)
                        return BadRequest("Las horas dadas sobrepasan el límite de horas de seminario.");
                    break;
            }

            if (model.Fields.SelectedTeachers != null)
            {
                foreach (var tid in model.Fields.SelectedTeachers)
                {
                    var conflictedClass = await _teacherScheduleService.GetConflictedClass(tid, model.Fields.WeekDay, st, et, section.CourseTerm.TermId, model.ClassScheduleId);
                    if (conflictedClass != null)
                    {
                        var user = await _userService.Get(tid);
                        return BadRequest(
                            $"El profesor {user.RawFullName} está ocupado en ese rango de horas por una clase de la sección {conflictedClass.ClassSchedule.Section.Code} del curso {conflictedClass.ClassSchedule.Section.CourseTerm.Course.FullName}.");
                    }
                }
            }

            return await SaveClassSchedule(model.Fields, await _classScheduleService.GetWithTeacherSchedules(model.ClassScheduleId));
        }
        /// <summary>
        /// Método privado para guardar la informacion del nuevo horario o editar uno
        /// </summary>
        /// <param name="model">Parámetros del horario</param>
        /// <param name="classSchedule">Entidad actual del horario</param>
        /// <returns>Código de estado HTTP</returns>
        private async Task<IActionResult> SaveClassSchedule(ClassScheduleFieldsViewModel model, ClassSchedule classSchedule)
        {
            classSchedule.EndTime = ConvertHelpers.TimepickerToUtcTimeSpan(model.EndTime);
            classSchedule.StartTime = ConvertHelpers.TimepickerToUtcTimeSpan(model.StartTime);
            classSchedule.ClassroomId = model.ClassroomId;
            classSchedule.SessionType = model.SessionType;
            classSchedule.WeekDay = model.WeekDay;

            if (classSchedule.Id == Guid.Empty)
                await _classScheduleService.InsertAsync(classSchedule);

            if (classSchedule.TeacherSchedules != null)
                await _teacherScheduleService.DeleteRange(classSchedule.TeacherSchedules);

            if (model.SelectedTeachers != null)
            {
                await _teacherScheduleService.InsertRange(model.SelectedTeachers.Select(x =>
              new TeacherSchedule { TeacherId = x, ClassScheduleId = classSchedule.Id }));
            }

            await _teacherScheduleService.SaveChanges();

            return Ok();
        }
        /// <summary>
        /// Retorna la información del horario de clase
        /// </summary>
        /// <param name="csid">Id del horario de clase</param>
        /// <returns>Información del horario</returns>
        [HttpGet("horariosclase/{csid}/get")]
        public async Task<IActionResult> GetClassSchedule(Guid csid)
        {
            var result = await _classScheduleService.GetAsModelB(csid);
            return Ok(result);
        }
        /// <summary>
        /// Método para eliminar un horario de clase
        /// </summary>
        /// <param name="pid">Id del periodo académico</param>
        /// <param name="id">Id del horario</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("{cid}/periodo/{pid}/secciones/horariosclase/eliminar/post")]
        public async Task<IActionResult> DeleteSchedule(Guid pid, Guid id)
        {
            if ((await _termService.Get(pid)).Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede eliminar un Horario de Clase para un Periodo Académico finalizado.");

            var classSchedule = await _classScheduleService.GetWithTeacherSchedules(id);
            await _teacherScheduleService.DeleteRange(classSchedule.TeacherSchedules);
            await _classScheduleService.DeleteAsync(classSchedule);
            return Ok();
        }
        #endregion

        #region --- HELPERS ---
        /// <summary>
        /// Método privado para validar si existe un cruce entre horarios 
        /// </summary>
        /// <param name="st1">Hora inicio del primer horario</param>
        /// <param name="et1">Hora fin del primer horario</param>
        /// <param name="st2">Hora inicio del segundo horario</param>
        /// <param name="et2">Hora fin del segundo horario</param>
        /// <returns>Booleano del resultado</returns>
        private bool IsInConflict(TimeSpan st1, TimeSpan et1, TimeSpan st2, TimeSpan et2)
        {
            return (st1 <= st2 && et1 > st2) || (st1 < et2 && et1 >= et2) || (st2 <= st1 && et2 > st1) || (st2 < et1 && et2 >= et1);
        }

        #endregion




    }
}
