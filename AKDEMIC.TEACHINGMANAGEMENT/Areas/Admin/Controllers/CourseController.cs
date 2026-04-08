using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CourseViewModel;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CourseViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," +
        ConstantHelpers.ROLES.ACADEMIC_ASSISTANT + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR_GENERAL + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_GENERAL + "," +
        ConstantHelpers.ROLES.OTI_SUPPORT + "," +
        ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR)]
    [Area("Admin")]
    [Route("admin/cursos")]
    public class CourseController : BaseController
    {
        private readonly AppCustomSettings _appConfig;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IConfigurationService _configurationService;
        private readonly ICourseTermService _courseTermService;
        public IConverter _dinkConverter { get; }
        private readonly ISectionService _sectionService;
        private readonly IViewRenderService _viewRenderService;
        private readonly ICourseUnitService _courseUnitService;
        private readonly ICourseService _courseService;
        private readonly ICourseSyllabusService _courseSyllabusService;
        private readonly IClassStudentService _classStudentService;
        private readonly IClassScheduleService _classScheduleService;
        private readonly IEvaluationService _evaluationService;
        private readonly IEvaluationReportService _evaluationReportService;
        private readonly IClassroomService _classroomService;
        private readonly IUnitActivityService _unitActivityService;
        private readonly IHolidayService _holidayService;
        private readonly IUnitResourceService _unitResourceService;
        private readonly IClassRescheduleService _classRescheduleService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly IClassService _classService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly IFacultyService _facultyService;
        private readonly ITeacherScheduleService _teacherScheduleService;
        private readonly IAcademicProgramService _academicProgramService;
        private readonly IAreaService _areaService;
        private readonly ICourseComponentService _courseComponentService;
        private readonly ICompetenceEvaluationService _competenceEvaluationService;
        private readonly IUserService _userService;
        private readonly ITeacherService _teacherService;
        private readonly ISectionEvaluationService _sectionEvaluationService;
        private readonly AkdemicContext _context;
        private readonly ITeacherDedicationService _teacherDedicationService;
        private readonly IGradeService _gradeService;
        private readonly IDataTablesService _dataTablesService;

        public CourseController(UserManager<ApplicationUser> userManager,
            IOptions<AppCustomSettings> optionsAccessor,
            IOptions<CloudStorageCredentials> storageCredentials, IDataTablesService dataTablesService,
            IConfigurationService configurationService, ITermService termService,
            ICourseTermService courseTermService, ISectionService sectionService,
            ICourseUnitService courseUnitService, ICourseService courseService,
            ICourseSyllabusService courseSyllabusService,
            IClassStudentService classStudentService,
            IClassScheduleService classScheduleService,
            IEvaluationService evaluationService,
            IEvaluationReportService evaluationReportService,
            IClassroomService classroomService,
            IConverter dinkConverter,
            IUnitActivityService unitActivityService,
            IHolidayService holidayService,
            IUnitResourceService unitResourceService,
            IClassRescheduleService classRescheduleService,
            IStudentSectionService studentSectionService,
            IClassService classService,
            ITeacherSectionService teacherSectionService,
            IFacultyService facultyService,
            ITeacherScheduleService teacherScheduleService,
            IAcademicProgramService academicProgramService,
            IAreaService areaService, ICareerService careerService,
            ICourseComponentService courseComponentService,
            IGradeService gradeService,
            IViewRenderService viewRenderService,
            ICompetenceEvaluationService competenceEvaluationService,
            IUserService userService,
            ITeacherService teacherService,
            ISectionEvaluationService sectionEvaluationService,
            AkdemicContext context,
            ITeacherDedicationService teacherDedicationService) : base(userManager, termService, careerService)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;

            _dataTablesService = dataTablesService;
            _storageCredentials = storageCredentials;
            _configurationService = configurationService;
            _courseTermService = courseTermService;
            _sectionService = sectionService;
            _courseUnitService = courseUnitService;
            _courseService = courseService;
            _courseSyllabusService = courseSyllabusService;
            _classStudentService = classStudentService;
            _classScheduleService = classScheduleService;
            _evaluationService = evaluationService;
            _evaluationReportService = evaluationReportService;
            _classroomService = classroomService;
            _unitActivityService = unitActivityService;
            _holidayService = holidayService;
            _unitResourceService = unitResourceService;
            _classRescheduleService = classRescheduleService;
            _studentSectionService = studentSectionService;
            _classService = classService;
            _teacherSectionService = teacherSectionService;
            _facultyService = facultyService;
            _teacherScheduleService = teacherScheduleService;
            _academicProgramService = academicProgramService;
            _areaService = areaService;
            _courseComponentService = courseComponentService;
            _competenceEvaluationService = competenceEvaluationService;
            _userService = userService;
            _teacherService = teacherService;
            _sectionEvaluationService = sectionEvaluationService;
            _context = context;
            _teacherDedicationService = teacherDedicationService;
            _gradeService = gradeService;
            if (optionsAccessor == null) throw new ArgumentNullException(nameof(optionsAccessor));
            _appConfig = optionsAccessor.Value;
        }

        /// <summary>
        /// Retorna la lista completa de Secciones existentes en base a los siguientes parámetros
        /// </summary>
        /// <param name="pid">Id del Periodo Académico.</param>
        /// <param name="cid">Id del Curso.</param>
        /// <returns>Devuelve el objeto con los datos para ser usado en tablas</returns>
        [HttpGet("{cid}/periodo/{pid}/secciones/get")]
        public async Task<IActionResult> GetCourseTermSections(Guid cid, Guid pid)
        {
            if (cid.Equals(Guid.Empty))
                return NotFound($"No se pudo encontrar un Curso con el id '{cid}'.");
            if (pid.Equals(Guid.Empty))
                return NotFound($"No se pudo encontrar un Periodo con el id '{pid}'.");

            var result = await _sectionService.GetAllAsModelB(termId: pid, courseId: cid);
            return Ok(result);
        }

        /// <summary>
        /// Retorna la lista completa de Secciones existentes en base a los siguientes parámetros
        /// </summary>
        /// <param name="pid">Id del Periodo Académico.</param>
        /// <param name="cid">Id del Curso.</param>
        /// <returns>Devuelve el objeto con los datos para ser usado en tablas</returns>
        [HttpGet("{cid}/periodo/{pid}/secciones/get/all")]
        public async Task<IActionResult> GetCourseTermSectionsV2(Guid cid, Guid pid)
        {
            var query = _context.Sections.AsNoTracking();
            var teacherQuery = _context.TeacherSections.AsNoTracking();

            query = query.Where(x => x.CourseTerm.TermId == pid);
            teacherQuery = teacherQuery.Where(x => x.Section.CourseTerm.TermId == pid);
            query = query.Where(x => x.CourseTerm.CourseId == cid);
            teacherQuery = teacherQuery.Where(x => x.Section.CourseTerm.CourseId == cid);

            var teacherSections = await teacherQuery
                .IgnoreQueryFilters()
                .Include(x => x.Teacher)
                .ThenInclude(x => x.User)
                .ToListAsync();

            var sections = await query
                .Select(x => new
                {
                    id = x.Id,
                    code = x.Code,
                    vacancies = x.Vacancies,
                    careerId = x.CourseTerm.Course.CareerId
                }).ToListAsync();

            var result = sections
                .Select(x => new
                {
                    x.id,
                    x.code,
                    teacher = teacherSections.Any(y => y.SectionId == x.id)
                        ? string.Join("<br/> ", teacherSections.Where(y => y.SectionId == x.id).Select(ts => ts.Teacher?.User?.FullName).OrderBy(ts => ts).ToList())
                        : "No Asignado",
                    x.vacancies,
                    x.careerId
                }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Método para editar un Curso existente.
        /// </summary>
        /// <param name="model">Objeto con los datos del Curso.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no editar el curso.</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> EditCourse([Bind(Prefix = "Edit")] CourseViewModel model)
        {
            if (!ModelState.IsValid || model.AreaCareerId.Equals(Guid.Empty))
                return BadRequest(model);

            if (await _courseTermService.AnyByCourseIdAndTermStatus(model.Id.Value, ConstantHelpers.TERM_STATES.FINISHED))
                return BadRequest("No puede modificar el Curso debido a que posee historial con información relevante. Por favor, cree uno nuevo y desactive este curso.");

            if (await _courseService.AnyByCode(model.Code, model.Id))
                return BadRequest("Ya existe un Curso con el mismo código.");

            return await SaveCourse(model, await _courseService.GetAsync(model.Id.Value));
        }

        /// <summary>
        /// Método para sobreescribir y guardar un Curso.
        /// </summary>
        /// <param name="model">Objeto con los nuevos datos del Curso.</param>  
        /// <param name="course">Curso que será modificado.</param>
        /// <returns></returns>
        private async Task<ActionResult> SaveCourse(CourseViewModel model, Course course)
        {
            course.Code = model.Code;
            course.Name = model.Name;
            course.CourseTypeId = model.CourseTypeId;
            course.Credits = model.Credits;

            var area = await _areaService.Get(model.AreaCareerId);
            if (area == null)
            {
                var career = await _careerService.Get(model.AreaCareerId);
                course.Career = career;
                if (course.AreaId != null)
                {
                    var toRemove = await _areaService.Get(course.AreaId.Value);
                    await _courseService.DeleteAsync(course);
                }
            }
            else
            {
                course.Area = area;
                if (course.CareerId != null)
                {
                    var toRemove = await _careerService.Get(course.CareerId.Value);
                    await _courseService.DeleteAsync(course);
                }
            }
            await _areaService.Update(area);
            return Ok();
        }

        /// <summary>
        /// Retorna el detalle de una Sección en base a su Id.
        /// </summary>
        /// <param name="id">Id de la Sección.</param>
        /// <returns>Devuelve un objeto con los datoas de la seccion</returns>
        [HttpGet("secciones/{id}/get")]
        public async Task<IActionResult> GetSection(Guid id)
        {
            var x = await _sectionService.GetWithTeacherSectionsAndClassSchedules(id);
            var result = new
            {
                id = x.Id,
                code = x.Code,
                principalTeacher = (x.TeacherSections != null) ? x.TeacherSections.Where(x => x.IsPrincipal).Select(ts => new { ts.Teacher.User.FullName, ts.TeacherId }).ToList() : null,
                teachers = (x.TeacherSections != null) ? x.TeacherSections.Where(x => !x.IsPrincipal).Select(ts => new { ts.Teacher.User.FullName, ts.TeacherId, }).ToList() : null,
                vacancies = x.Vacancies
            };
            return Ok(result);
        }

        /// <summary>
        /// Método para crear una nueva Sección.
        /// </summary>
        /// <param name="model">Objeto con los datos de la Sección.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no registrar la seccion.</returns>
        [HttpPost("secciones/crear/post")]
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
        /// Método para editar una Sección existente.
        /// </summary>
        /// <param name="model">Objeto con los datos de la Sección.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no editar la seccion.</returns>
        [HttpPost("secciones/editar/post")]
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

            var enrolledStudents = await _studentSectionService.GetAllSectionStudentsWithUserBySectionId(model.SectionId);

            if (enrolledStudents != null && enrolledStudents.Any())
            {
                if (enrolledStudents.Count() > model.Fields.Vacancies)
                    return BadRequest("La cantidad de matriculados supera a las vacantes solicitadas.");
            }

            return await SaveSection(model.Fields, section);
        }

        /// <summary>
        /// Método para sobreescribir y guardar una Sección.
        /// </summary>
        /// <param name="model">Objeto con los nuevos datos de la Sección.</param>
        /// <param name="section">Sección que será modificada.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro guardar los datos de la seccion.</returns>
        private async Task<IActionResult> SaveSection(SectionFieldsViewModel model, Section section)
        {
            try
            {
                if (model.TeacherId.Any() && model.PrincipalTeacherId.Any())
                {
                    foreach (var teacher in model.PrincipalTeacherId)
                    {
                        if (model.TeacherId.Contains(teacher))
                        {
                            var principal = await _userService.Get(teacher);
                            return BadRequest($"El docente {principal.FullName} está siendo asignado 2 veces.");
                        }
                    }
                }

                if (model.PrincipalTeacherId.Any())
                    model.TeacherId.AddRange(model.PrincipalTeacherId);

                section.Code = model.Code;
                section.Vacancies = model.Vacancies;

                var teacherSectionExclued = await _context.TeacherSections.Where(x => x.Section.CourseTermId == section.CourseTermId && x.SectionId != section.Id).ToListAsync();

                var courseTerm = await _courseTermService.GetAsync(section.CourseTermId);

                if (!User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR))
                {
                    if (model.TeacherId != null && model.TeacherId.Any())
                    {
                        if (section.TeacherSections != null)
                        {
                            var deletedTeachers = section.TeacherSections.Where(x => !model.TeacherId.Contains(x.TeacherId)).ToList();

                            var deletedTeachersWithSchedules = deletedTeachers
                                .Where(x => x.Section.ClassSchedules.Any(cs =>
                                     cs.TeacherSchedules.Any(ts => ts.TeacherId == x.TeacherId))).Select(x => x.Teacher);

                            if (deletedTeachersWithSchedules.Any())
                            {
                                return BadRequest(
                                $@"No puede eliminar {(deletedTeachersWithSchedules.Count() > 1 ? "a los profesores" : "al profesor")}: 
                                  {string.Join(", ", deletedTeachersWithSchedules.Select(x => x.User.FullName))} Ya que 
                                  {(deletedTeachers.Count() > 1 ? "tienen" : "tiene")} un horario asignado en la sección, 
                                    por favor elimine los horarios pertinentes y vuelva a realizar el cambio.");
                            }

                            if (!teacherSectionExclued.Any(y => y.TeacherId == courseTerm.CoordinatorId) && deletedTeachers.Any(y => y.TeacherId == courseTerm.CoordinatorId))
                            {
                                var deletedTeacher = deletedTeachers.Where(y => y.TeacherId == courseTerm.CoordinatorId).FirstOrDefault();
                                return BadRequest($"No se puede eliminar al docente {deletedTeacher.Teacher.User.FullName} ya que se encuentra asignado como coordinador.");
                            }

                            await _teacherSectionService.DeleteRangeAsync(section.TeacherSections);
                        }

                        var insertTeacherSection = model.TeacherId
                            .Select(x => new TeacherSection
                            {
                                TeacherId = x,
                                SectionId = section.Id,
                                IsPrincipal = model.PrincipalTeacherId.Contains(x)
                            })
                            .ToList();

                        await _teacherSectionService.InsertRangeAsync(insertTeacherSection);
                    }
                    else
                    {
                        if (section.TeacherSections != null)
                        {

                            if (!teacherSectionExclued.Any(y => y.TeacherId == courseTerm.CoordinatorId) && section.TeacherSections.Any(y => y.TeacherId == courseTerm.CoordinatorId))
                            {
                                var coordinator = await _context.Users.Where(x => x.Id == courseTerm.CoordinatorId).FirstOrDefaultAsync();
                                return BadRequest($"No se puede eliminar al docente {coordinator.FullName} ya que se encuentra asignado como coordinador.");
                            }

                            if (section.TeacherSections.Any(x => x.Section.ClassSchedules.Any(y => y.TeacherSchedules.Any(z => !string.IsNullOrEmpty(z.TeacherId)))))
                            {
                                return BadRequest($"Existen docentes con horario asignado dentro de la sección.");
                            }
                            else
                            {
                                await _teacherSectionService.DeleteRangeAsync(section.TeacherSections);
                            }
                        }
                    }
                }

                await _sectionService.UpdateAsync(section);
            }
            catch (Exception)
            {
                return BadRequest("No se puede eliminar la sección porque tiene informacion relacionada.");
            }

            return Ok();
        }

        /// <summary>
        /// Método para eliminar una Sección.
        /// </summary>
        /// <param name="id">Id de la Sección a eliminar.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar la seccion.</returns>
        [HttpPost("{cid}/periodo/{pid}/secciones/eliminar/post")]
        public async Task<IActionResult> DeleteSection(Guid pid, Guid id)
        {
            var termm = await _termService.Get(pid);

            if (termm.Status.Equals(ConstantHelpers.TERM_STATES.FINISHED))
                return BadRequest("No puede eliminar una Sección para un Periodo Académico finalizado.");

            var hasStudents = await _studentSectionService.GetAllSectionStudentsWithUserBySectionId(id);

            if (hasStudents != null && hasStudents.Any())
                return BadRequest("No se puede eliminar una sección con estudiantes matriculados.");

            var classSChedulesId = await _context.ClassSchedules.Where(x => x.SectionId == id).Select(x => x.Id).ToListAsync();
            var @class = await _context.Classes.Where(x => classSChedulesId.Contains(x.ClassScheduleId) && (x.IsDictated || x.ClassStudents.Any()))
                .Select(x => new
                {
                    x.ClassSchedule.StartTime,
                    x.ClassSchedule.EndTime,
                    x.ClassSchedule.WeekDay
                })
                .FirstOrDefaultAsync();

            if (@class != null)
                return BadRequest($"Se encontraron clases dictadas en el horario de {@class.StartTime.ToLocalDateTimeFormatUtc()} a {@class.EndTime.ToLocalDateTimeFormatUtc()} de los días {ConstantHelpers.WEEKDAY.VALUES[@class.WeekDay]}.");

            var teacherSections = await _context.TeacherSections.Where(x => x.SectionId == id).ToListAsync();

            if (teacherSections.Any())
                return BadRequest("Se encontraron docentes asignados a la sección");

            var classSchedules = await _context.ClassSchedules.Where(x => x.SectionId == id).ToListAsync();

            if (teacherSections != null)
                _context.TeacherSections.RemoveRange(teacherSections);

            if (classSchedules != null)
            {
                foreach (var sc in classSchedules)
                {
                    var classes = await _context.Classes.Where(x => x.ClassScheduleId == sc.Id).ToListAsync();
                    var teacherSchedule = await _context.TeacherSchedules.Where(x => x.ClassScheduleId == sc.Id).ToListAsync();

                    _context.Classes.RemoveRange(classes);
                    _context.TeacherSchedules.RemoveRange(teacherSchedule);
                }

                _context.ClassSchedules.RemoveRange(classSchedules);
            }

            var section = await _sectionService.Get(id);
            _context.Sections.Remove(section);
            await _context.SaveChangesAsync();

            return Ok();
        }

        /// <summary>
        /// Listado de cursos en base a los siguientes parámetros
        /// </summary>
        /// <param name="tid">Identificador del periodo académico</param>
        /// <param name="acid">Identificador de la escuela profesional</param>
        /// <param name="pid">Identificador del plan de estudio</param>
        /// <param name="proid">Identificador de la especialidad</param>
        /// <param name="cycid">Ciclo</param>
        /// <param name="search">Texto de búsqueda</param>
        /// <returns>Devuelve un objeto con los datos de los cursos para ser usado en tablas.</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetCourses(Guid tid, Guid? acid, Guid? pid, Guid? proid, int cycid, string search = null)
        {
            if (acid == Guid.Empty) acid = null;
            if (pid == Guid.Empty) pid = null;
            if (proid == Guid.Empty) proid = null;

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _courseService.GetAllAsModelB(sentParameters, tid, areaCareerId: acid, planId: pid, programId: proid, cycle: cycid, search: search, user: User);
            //var result = await _curriculumService.CurriculumsDatatable(sentParameters, faculty, career);

            return Ok(result);
        }

        /// <summary>
        /// Retorna el detalle de la Unidad de un curso en base a su Id.
        /// </summary>
        /// <param name="uid">Id de la Unidad.</param>
        /// <returns>Devuelve un 200 con los datos de la unidad</returns>
        [HttpGet("{cid}/periodo/{tid}/unidades/{uid}/get")]
        public async Task<IActionResult> GetCourseUnit(Guid uid)
        {
            var result = await _courseUnitService.GetAsModelB(uid);
            return Ok(result);
        }

        /// <summary>
        /// Retorna el detalle de la Actividad de una Unidad en base a su Id.
        /// </summary>
        /// <param name="aid">Id de la Actividad.</param>
        /// <returns>Devuelve un 200 con los datos de la actividad</returns>
        [HttpGet("{cid}/periodo/{tid}/unidades/{uid}/actividades/{aid}/get")]
        public async Task<IActionResult> GetUnitActivity(Guid aid)
        {
            var result = await _unitActivityService.GetAsModelA(aid);
            return Ok(result);
        }

        /// <summary>
        /// Retorna el detalle del Recurso de una Unidad en base a su Id.
        /// </summary>
        /// <param name="rid">Id del Recurso.</param>
        /// <returns>Devuelve un 200 con los datos del recurso</returns>
        [HttpGet("{cid}/periodo/{tid}/unidades/{uid}/recursos/{rid}/get")]
        public async Task<IActionResult> GetUnitResource(Guid rid)
        {
            var result = await _unitResourceService.GetAsModelA(rid);
            return Ok(result);
        }

        #region --- CLASS SCHEDULES MANAGEMENT ---
        /// <summary>
        /// Retorna la lista completa de Horarios de Clase existentes.
        /// </summary>
        /// <param name="cid">Id del Curso.</param>
        /// <param name="pid">Id del Periodo Académico.</param>
        /// <param name="sid">Id de la Sección.</param>
        /// <returns>Devuelve 200 con con los datos de los horarios para ser usado en tablas</returns>
        [HttpGet("{cid}/periodo/{pid}/secciones/{sid}/horariosclase/get")]
        public async Task<IActionResult> GetSectionClassSchedules(Guid cid, Guid pid, Guid sid)
        {
            if (cid.Equals(Guid.Empty))
                return NotFound($"No se pudo encontrar un Curso con el id '{cid}'.");
            if (pid.Equals(Guid.Empty))
                return NotFound($"No se pudo encontrar un Periodo con el id '{pid}'.");
            if (sid.Equals(Guid.Empty))
                return NotFound($"No se pudo encontrar una Seccion con el id '{sid}'.");

            var result = await _classScheduleService.GetAllAsModelC(sid);
            return Ok(result);
        }

        /// <summary>
        /// Método para crear un nuevo Horario de Clase.
        /// </summary>
        /// <param name="model">Objeto con los datos del Horario de Clase.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no crear el horario.</returns>
        [HttpPost("{cid}/periodo/{pid}/secciones/horariosclase/crear/post")]
        public async Task<IActionResult> CreateClassSchedule(ClassScheduleFieldsViewModel model)
        {
            if (!ModelState.IsValid || model.SectionId.Equals(Guid.Empty) || model.ClassroomId.Equals(Guid.Empty))
                return BadRequest(ModelState);

            var std = ConvertHelpers.TimepickerToUtcTimeSpan(model.StartTime);
            var etd = ConvertHelpers.TimepickerToUtcTimeSpan(model.EndTime);

            var template = new REPOSITORY.Repositories.Intranet.Templates.ClassSchedule.ValidateClassScheduleTemplate
            {
                ClassroomId = model.ClassroomId,
                SectionId = model.SectionId,
                StartTimeUTC = std,
                EndTimeUTC = etd,
                WeekDay = model.WeekDay,
                SessionType = model.SessionType,
                SectionGroupId = model.SectionGroupId,
                DividedByGroups = model.DividedByGroups,
                Teachers = model.SelectedTeachers,
                ValidateTeachers = !User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR)
            };

            var result = await _classScheduleService.CreateClassSchedule(template);

            if (!result.Succeeded)
                return BadRequest(result.Message);

            return Ok();
        }

        /// <summary>
        /// Método para editar un Horario de Clase existente.
        /// </summary>
        /// <param name="model">Objeto con los datos del Horario de Clase.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no editar el horario.</returns>
        [HttpPost("{cid}/periodo/{pid}/secciones/horariosclase/editar/post")]
        public async Task<IActionResult> EditClassSchedule(ClassScheduleViewModel model)
        {
            if (!ModelState.IsValid || model.Fields.SectionId.Equals(Guid.Empty) || model.Fields.ClassroomId.Equals(Guid.Empty))
                return BadRequest(ModelState);

            var std = ConvertHelpers.TimepickerToUtcTimeSpan(model.Fields.StartTime);
            var etd = ConvertHelpers.TimepickerToUtcTimeSpan(model.Fields.EndTime);

            var template = new REPOSITORY.Repositories.Intranet.Templates.ClassSchedule.ValidateClassScheduleTemplate
            {
                Id = model.ClassScheduleId,
                ClassroomId = model.Fields.ClassroomId,
                SectionId = model.Fields.SectionId,
                StartTimeUTC = std,
                EndTimeUTC = etd,
                WeekDay = model.Fields.WeekDay,
                SessionType = model.Fields.SessionType,
                SectionGroupId = model.Fields.SectionGroupId,
                DividedByGroups = model.Fields.DividedByGroups,
                Teachers = model.Fields.SelectedTeachers,
                ValidateTeachers = !User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR)
            };

            var result = await _classScheduleService.EditClassSchedule(template);

            if (!result.Succeeded)
                return BadRequest(result.Message);

            return Ok();
        }

        /// <summary>
        /// Retorna el detalle de un Horario de Clase en base a su Id.
        /// </summary>
        /// <param name="csid">Id del Horario de Clase.</param>
        /// <returns>Devuelve un 200 con los datos del horario de clase</returns>
        [HttpGet("horariosclase/{csid}/get")]
        public async Task<IActionResult> GetClassSchedule(Guid csid)
        {
            var result = await _classScheduleService.GetAsModelB(csid);
            return Ok(result);
        }

        /// <summary>
        /// Método para eliminar un Horario de Clase.
        /// </summary>
        /// <param name="id">Id del Horario de Clase a eliminar.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar el horario.</returns>
        [HttpPost("{cid}/periodo/{pid}/secciones/horariosclase/eliminar/post")]
        public async Task<IActionResult> DeleteSchedule(Guid pid, Guid id)
        {
            var result = await _classScheduleService.DeleteClassSchedule(id);

            if (!result.Succeeded)
                return BadRequest(result.Message);

            return Ok();
        }
        #endregion


        #region --- COURSE TERM MANAGEMENT ---
        /// <summary>
        /// Retorna los detalles del curso-perido
        /// </summary>
        /// <param name="cid">Id del Curso.</param>
        /// <param name="pid">Id del Periodo Académico.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no encontrar los detalles del curso.</returns>
        [HttpGet("{cid}/periodo/{pid}/get")]
        public async Task<IActionResult> GetCourseTerm(Guid cid, Guid pid)
        {
            if (cid.Equals(Guid.Empty))
                return NotFound($"No se pudo encontrar el Curso con id '{cid}'.");
            if (pid.Equals(Guid.Empty))
                return NotFound($"No se pudo encontrar el Periodo con id '{pid}'.");

            var course = await _context.Courses.Where(x => x.Id == cid).FirstOrDefaultAsync();
            var term = await _context.Terms.Where(x => x.Id == pid).FirstOrDefaultAsync();
            var courseTerm = await _context.CourseTerms.Where(x => x.CourseId == cid && x.TermId == pid).FirstOrDefaultAsync();

            var result = new
            {
                course = course.Name,
                term = term.Name,
                credits = course.Credits,
                weekhours = courseTerm?.WeekHours
            };

            return Ok(result);
        }

        /// <summary>
        /// Descargar el temario de un curso-periodo
        /// </summary>
        /// <param name="cid">Identificador del curso</param>
        /// <param name="pid">Identificador del periodo</param>
        /// <returns>Devuelve un archivo</returns>
        [HttpGet("{cid}/periodo/{pid}/temario/descargar")]
        public async Task DownloadTemary(Guid cid, Guid pid)
        {
            try
            {
                var courseTerm = await _courseTermService.GetByFilters(courseId: cid, termId: pid);
                courseTerm.Course = await _courseService.GetAsync(courseTerm.CourseId);
                courseTerm.Term = await _termService.Get(courseTerm.TermId);
                using (MemoryStream mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.TEMARY, courseTerm.Temary.Split('/').Last());

                    // Download file             
                    string fileName = $"{courseTerm.Course.Code}_{ConvertHelpers.RemoveAccent(courseTerm.Course.Name)}_{courseTerm.Term.Name}_Temario.pdf";
                    var text = string.Format("inline;filename=\"{0}\"", fileName.Normalize().Replace(' ', '_'));
                    HttpContext.Response.Headers["Content-Disposition"] = text;
                    mem.Position = 0;
                    mem.CopyTo(HttpContext.Response.Body);
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// Obtiene los docentes asignados a un curso en base a los siguientes parámetros
        /// </summary>
        /// <param name="cid">Identificador del curso</param>
        /// <param name="pid">Identificador del periodo</param>
        /// <returns>Devuelve 200 con un objeto con los datos para ser usado en select</returns>
        [HttpGet("{cid}/periodo/{pid}/profesores/get")]
        public async Task<IActionResult> GetTeacher(Guid cid, Guid pid)
        {
            try
            {
                //var course = await _context.Courses.Include(x => x.Career)
                //.FirstOrDefaultAsync(x => x.Id == cid);

                //if (course == null) return BadRequest();

                //var _result = _context.WorkerLaborInformation.Include(x => x.AcademicDepartment).Where(x => x.AcademicDepartmentId.HasValue && course.CareerId.HasValue && x.AcademicDepartment.FacultyId == course.Career.School.FacultyId).Select(x => x.UserId).ToList();

                //var result = await _context
                //    .Teacher.Where(x => _result.Any(y => y == x.UserId)).Select(t => new
                //    {
                //        id = t.UserId,
                //        text = t.User.FullName
                //    }).ToListAsync();

                var result = await _teacherSectionService.GetAllAsSelect2ClientSide2(cid, pid);

                return Ok(new { items = result });
            }
            catch (Exception)
            {
                throw;
            }

        }

        /// <summary>
        /// Método para eliminar la relación de un Curso con un Periodo Académico.
        /// </summary>
        /// <param name="id">Id de la relación del Curso con un Periodo Académico a eliminar.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar el curso-periodo.</returns>
        [HttpPost("cursoperiodo/eliminar/post")]
        public async Task<IActionResult> DeleteCourseTerm(Guid id)
        {
            var courseTerm = await _courseTermService.GetAsync(id);
            var termm = await _termService.Get(courseTerm.TermId);

            if (termm.Status.Equals(ConstantHelpers.TERM_STATES.FINISHED))
                return BadRequest("No puede modificar el Curso para un Periodo Académico finalizado.");

            await _courseTermService.DeleteAsync(courseTerm);
            return Ok();
        }
        #endregion

        #region --- EVALUATION MANAGEMENT ---

        /// <summary>
        /// Retorna el detalle de la Evaluación de una Unidad en base a su Id.
        /// </summary>
        /// <param name="eid">Id de la Evaluación.</param>
        /// <returns>Devuel un 200</returns>
        [HttpGet("{cid}/periodo/{tid}/evaluaciones/{eid}/get")]
        public async Task<IActionResult> GetEvaluationDetail(Guid eid)
        {
            var result = await _evaluationService.GetAsModelB(eid);
            return Ok(result);
        }

        /// <summary>
        /// Método para crear una nueva Evaluación.
        /// </summary>
        /// <param name="model">Objeto con los datos de la Evaluación.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no registrar la evaluacion.</returns>
        [HttpPost("{cid}/periodo/{pid}/evaluaciones/crear/post")]
        public async Task<IActionResult> CreateEvaluation(EvaluationFieldsViewModel model)
        {
            if (model.Percentage < 1 || model.Percentage > 100) return BadRequest("El porcentaje debe tener un valor entre 1 y 100");

            var courseTerm = await _courseTermService.GetByFilters(model.CourseId, model.TermId);
            var sections = await _sectionService.GetAllByCourseAndTerm(model.CourseId, model.TermId);
            var evaluationsByUnit = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TeacherManagement.EVALUATIONS_BY_UNIT));

            if (courseTerm is null || !sections.Any())
                return BadRequest("No se puede agregar evaluaciones a un curso que no tiene secciones asignadas.");

            if (await _evaluationReportService.AnyEvaluationReportByCourseAndTerm(courseTerm.CourseId, courseTerm.TermId))
                return BadRequest("Se encontraron actas generadas relacionadas al curso.");

            var course = await _courseService.GetAsync(model.CourseId);
            var term = await _termService.Get(model.TermId);

            var evaluations = await _evaluationService.GetAllByCourseTerm(courseTerm.Id);

            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede crear una Evaluación para un Periodo Académico finalizado.");

            if (evaluations.Any(x => x.Name.Equals(model.Name)))
                return BadRequest("Ya existe una Evaluación en el curso con el mismo nombre.");

            if (evaluationsByUnit)
            {
                if (evaluations.Where(x => x.CourseUnitId == model.UnitId).Sum(x => x.Percentage) + model.Percentage > 100)
                    return BadRequest("El porcentaje dado sobrepasa el límite de 100% por unidad.");
            }

            if (await _evaluationReportService.AnyEvaluationReportByCourseAndTerm(courseTerm.CourseId, courseTerm.TermId))
                return BadRequest("Se encontraron actas asociadas al curso.");

            var evaluation = new Evaluation
            {
                CourseTermId = courseTerm.Id,
                Name = model.Name,
                Percentage = model.Percentage,
                Retrievable = model.Retrievable,
                Week = model.Week,
                Description = model.Description,
                EvaluationTypeId = model.EvaluationTypeId
            };

            if (model.UnitId != Guid.Empty)
                evaluation.CourseUnitId = model.UnitId;

            await _evaluationService.InsertAsync(evaluation);
            await _studentSectionService.RecalculateFinalGradeByCourseTerm(evaluation.CourseTermId);

            return Ok();
        }

        /// <summary>
        /// Método para editar una Evaluación existente.
        /// </summary>
        /// <param name="model">Objeto con los datos de la Evaluación.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no editar la evaluacion.</returns>
        [HttpPost("{cid}/periodo/{pid}/evaluaciones/editar/post")]
        public async Task<IActionResult> EditEvaluation(EvaluationViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Todos los campos son requeridos");

            var courseTerm = await _courseTermService.GetByFilters(model.Fields.CourseId, model.Fields.TermId);
            var sections = await _sectionService.GetAllByCourseAndTerm(model.Fields.CourseId, model.Fields.TermId);
            var evaluationsByUnit = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TeacherManagement.EVALUATIONS_BY_UNIT));

            if (courseTerm is null || !sections.Any())
                return BadRequest("No se puede editar evaluaciones a un curso que no tiene secciones asignadas.");

            var course = await _courseService.GetAsync(model.Fields.CourseId);
            var term = await _termService.Get(model.Fields.TermId);

            var evaluations = await _evaluationService.GetAllByCourseTerm(courseTerm.Id);

            if (courseTerm.Term.Status.Equals(ConstantHelpers.TERM_STATES.FINISHED))
                return BadRequest("No puede modificar una Evaluación para un Periodo Académico finalizado.");

            if (evaluationsByUnit)
            {
                if (evaluations.Where(x => !x.Id.Equals(model.EvaluationId) && x.CourseUnitId == model.Fields.UnitId).Sum(x => x.Percentage) + model.Fields.Percentage > 100)
                    return BadRequest("El porcentaje dado sobrepasa el límite de 100% por unidad.");
            }

            var evaluation = await _evaluationService.Get(model.EvaluationId.Value);

            if (await _evaluationReportService.AnyEvaluationReportByCourseAndTerm(courseTerm.CourseId, courseTerm.TermId) && (model.Fields.Percentage != evaluation.Percentage || model.Fields.UnitId != evaluation.CourseUnitId))
                return BadRequest("No se puede editar el peso de la evaluación ya que existen actas asociadas al curso.");

            evaluation.Name = model.Fields.Name;
            evaluation.Percentage = model.Fields.Percentage;
            evaluation.Retrievable = model.Fields.Retrievable;
            evaluation.EvaluationTypeId = model.Fields.EvaluationTypeId;

            if (model.Fields.UnitId == Guid.Empty)
            {
                evaluation.CourseUnitId = null;
            }
            else
            {
                evaluation.CourseUnitId = model.Fields.UnitId;
            }
            evaluation.Week = model.Fields.Week;
            evaluation.Description = model.Fields.Description;
            await _evaluationService.UpdateAsync(evaluation);
            await _studentSectionService.RecalculateFinalGradeByCourseTerm(evaluation.CourseTermId);
            return Ok();
        }

        /// <summary>
        /// Obtiene el listado de evaluaciones en base a los siguientes parámetros
        /// </summary>
        /// <param name="cid">Identificador del curso</param>
        /// <param name="tid">Identificador del periodo académico</param>
        /// <returns>Retorna un 200</returns>
        [HttpGet("{cid}/periodo/{tid}/evaluaciones/get")]
        public async Task<IActionResult> GetEvaluationWeeks(Guid cid, Guid tid)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _evaluationService.GetEvaluationsDatatable(parameters, tid, cid);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de evaluaciones en base a los siguientes parámetros
        /// </summary>
        /// <param name="cid">Identificador del curso</param>
        /// <param name="tid">Identificador del periodo académico</param>
        /// <returns>Retorna un 200</returns>
        [HttpGet("{cid}/periodo/{tid}/evaluaciones/get/v2")]
        public async Task<IActionResult> GetEvaluationWeeksv2(Guid cid, Guid tid)
        {
            var result = await _evaluationService.GetAllAsModelA(tid, cid);
            return Ok(result);
        }

        #endregion

        /// <summary>
        /// Método para editar la relación existente de un Curso con un Periodo Académico.
        /// </summary>
        /// <param name="model">Objeto con los datos del Curso relacionado a un Periodo Académico.</param>
        /// <param name="pid">Id del Periodo Académico</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no editar.</returns>
        [HttpPost("{cid}/periodo/{pid}/editar/post")]
        public async Task<IActionResult> EditCourse(Guid pid, CourseEditViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(model);

            if ((await _termService.Get(pid)).Status.Equals(ConstantHelpers.TERM_STATES.FINISHED))
                return BadRequest("No puede modificar el Curso para un Periodo Académico finalizado.");

            return await SaveCourseTerm(model, await _courseService.GetAsync(model.CourseId), pid);
        }

        /// <summary>
        /// Método para sobreescribir y guardar la relación de un Curso con un Periodo Académico.
        /// </summary>
        /// <param name="model">Objeto con los nuevos datos de la relación de un Curso con un Periodo Académico.</param>
        /// <param name="course">Objeto con los datos del curso</param>
        /// <param name="pid">Identificador del periodo académico</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no editar.</returns>
        private async Task<IActionResult> SaveCourseTerm(CourseEditViewModel model, Course course, Guid? pid)
        {
            try
            {
                if (!pid.HasValue) return BadRequest();
                var sections = await _sectionService.GetAllByCourseAndTerm(course.Id, pid.Value);
                var courseTerm = await _courseTermService.GetByFilters(courseId: course.Id, termId: pid);

                var user = await _userService.GetUserByClaim(User);

                var syllabus = await _courseSyllabusService.GetByCourseIdAndTermId(course.Id, pid.Value);

                if (User.IsInRole(ConstantHelpers.ROLES.SUPERADMIN) || User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_SECRETARY) || User.IsInRole(ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN))
                {
                    var classSchedules = await _classScheduleService.GetAllBySections(sections.Select(x => x.Id).ToList());

                    var configuration = await _configurationService.GetByKey(ConstantHelpers.Configuration.Enrollment.PEDAGOGICAL_HOUR_TIME);

                    if (configuration == null)
                        return BadRequest("No se ha encontrado el tiempo por hora pedagógica.");

                    Int32.TryParse(configuration.Value, out var pedagogical_hour_time);

                    var totalTheorialhours = classSchedules.Where(x => x.SessionType == ConstantHelpers.SESSION_TYPE.THEORY).Select(x =>
                        ((x.EndTime - x.StartTime).TotalMinutes) / pedagogical_hour_time).OrderByDescending(x => x).FirstOrDefault();

                    var totalVirtualHours = classSchedules.Where(x => x.SessionType == ConstantHelpers.SESSION_TYPE.VIRTUAL).Select(x =>
                        ((x.EndTime - x.StartTime).TotalMinutes) / pedagogical_hour_time).OrderByDescending(x => x).FirstOrDefault();

                    var totalPracticalHours = classSchedules.Where(x => x.SessionType == ConstantHelpers.SESSION_TYPE.PRACTICE).Select(x =>
                        ((x.EndTime - x.StartTime).TotalMinutes) / pedagogical_hour_time).OrderByDescending(x => x).FirstOrDefault();

                    if (totalTheorialhours > model.TheoreticalHours)
                        return BadRequest($"No se puede cambiar las horas teóricas ya que se encontraron horarios relacionados que tienen un total de {totalTheorialhours:F} horas");

                    if (totalVirtualHours > model.VirtualHours)
                        return BadRequest($"No se puede cambiar las horas virtuales ya que se encontraron horarios relacionados que tienen un total de {totalVirtualHours:F} horas");

                    if (totalPracticalHours > model.PracticalHours)
                        return BadRequest($"No se puede cambiar las horas prácticas ya que se encontraron horarios relacionados que tienen un total de {totalPracticalHours:F} horas");

                    course.TheoreticalHours = model.TheoreticalHours;
                    course.VirtualHours = model.VirtualHours;
                    course.PracticalHours = model.PracticalHours;
                    course.SeminarHours = model.SeminarHours;
                }

                if (courseTerm != null)
                {
                    courseTerm.CoordinatorId = model.CoordinatorTeacherId;
                }

                if (await _evaluationReportService.AnyEvaluationReportByCourseAndTerm(courseTerm.CourseId, courseTerm.TermId) && course.CourseComponentId != model.CourseComponentId)
                    return BadRequest("La cantidad de unidades no puede ser modificada ya que se encontraron actas relacionadas al curso.");

                var courseComponents = await _courseComponentService.GetAsync(model.CourseComponentId);
                course.CourseComponentId = model.CourseComponentId;

                var evaluationsByCompetence = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.EVALUATIONS_BY_COMPETENCE));
                var evaluationsByUnits = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.EVALUATIONS_BY_UNIT));

                if (syllabus != null)
                {
                    var currentCourseUnits = await _courseUnitService.GetAllBySyllabusId2(syllabus.Id);
                    if (currentCourseUnits.Count() != courseComponents.QuantityOfUnits)
                    {

                        if (currentCourseUnits.Count() < courseComponents.QuantityOfUnits)
                        {
                            for (int i = currentCourseUnits.Count() + 1; i <= courseComponents.QuantityOfUnits; i++)
                            {
                                var unit = new CourseUnit
                                {
                                    Name = $"UNIDAD {i}",
                                    Number = (byte)i,
                                    WeekNumberStart = 0,
                                    WeekNumberEnd = 0,
                                    CourseSyllabusId = syllabus.Id
                                };

                                await _courseUnitService.InsertAsync(unit);

                                if (!evaluationsByCompetence) continue;

                                var templates = await _competenceEvaluationService.GetAll();

                                if (courseTerm != null)
                                {
                                    foreach (var item in templates)
                                    {
                                        var activity = new UnitActivity
                                        {
                                            Name = $"{unit.Name} {item.Name}",
                                            Week = unit.WeekNumberStart,
                                            CourseUnitId = unit.Id,
                                            Order = 1
                                        };

                                        await _unitActivityService.InsertAsync(activity);
                                    }
                                }
                            }
                        }
                        else
                        {
                            var numberUnitsTodelete = currentCourseUnits.Count() - courseComponents.QuantityOfUnits;
                            var unitToDelete = currentCourseUnits.OrderByDescending(x => x.Number).ToArray();

                            for (int i = 0; i < numberUnitsTodelete; i++)
                            {
                                var unit = unitToDelete[i];

                                var anyEvaluation = await _context.CourseUnits.Where(x => x.CourseSyllabusId == syllabus.Id && x.Id == unit.Id).AnyAsync(x => x.Evaluations.Count() > 0);
                                var anyActivity = await _context.CourseUnits.Where(x => x.CourseSyllabusId == syllabus.Id && x.Id == unit.Id).AnyAsync(x => x.UnitActivities.Count() > 0);
                                var anyUnitResource = await _context.CourseUnits.Where(x => x.CourseSyllabusId == syllabus.Id && x.Id == unit.Id).AnyAsync(x => x.UnitResources.Count() > 0);
                                var anyContent = await _context.CourseUnits.Where(x => x.CourseSyllabusId == syllabus.Id && x.Id == unit.Id).AnyAsync(x => x.Contents.Count() > 0);

                                if (anyEvaluation)
                                    return BadRequest("No se puede cambiar la cantidad de unidades porque existen evaluaciones asociadas.");

                                if (anyActivity)
                                    return BadRequest("No se puede cambiar la cantidad de unidades porque existen actividades asociadas.");

                                if (anyUnitResource)
                                    return BadRequest("No se puede cambiar la cantidad de unidades porque existen recursos asociados.");

                                if (anyContent)
                                    return BadRequest("No se puede cambiar la cantidad de unidades porque existen contenidos en aula asociados.");

                                _context.CourseUnits.Remove(unit);
                            }

                            await _context.SaveChangesAsync();
                        }
                    }

                    //Correguir numero de unidad
                    await UpdateUnitNumbers(syllabus.Id);

                    //Asignar evaluaciones en base a configuración
                    if (evaluationsByCompetence && courseTerm != null && evaluationsByUnits)
                    {
                        var courseUnitsWithOutEvaluations = await _context.CourseUnits.Where(x => x.CourseSyllabusId == syllabus.Id).Where(x => !x.Evaluations.Any()).ToListAsync();

                        var templates = await _competenceEvaluationService.GetAll();

                        foreach (var unit in courseUnitsWithOutEvaluations)
                        {
                            foreach (var item in templates)
                            {
                                var exam = new Evaluation
                                {
                                    CourseTermId = courseTerm.Id,
                                    Name = $"{unit.Name} {item.Name}",
                                    Percentage = item.Percentage,
                                    Retrievable = false,
                                    CourseUnitId = unit.Id,
                                    EvaluationTypeId = item.EvaluationTypeId
                                };

                                await _evaluationService.InsertAsync(exam);
                            }
                        }
                    }
                }

                await _courseService.UpdateAsync(course);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest("La data ingresada ya se encuentra en uso.");
            }
        }

        /// <summary>
        /// Actualiza el numero de las unidades de un curso
        /// </summary>
        /// <param name="courseSyllabusId">Identificador del curso-silabo</param>
        /// <returns>Retorna un 200</returns>
        private async Task UpdateUnitNumbers(Guid courseSyllabusId)
        {
            //Correguir numero de unidad
            var currentCourseUnits = await _courseUnitService.GetAllBySyllabusId2(courseSyllabusId);
            var courseUnits = await _courseUnitService.GetAllBySyllabusId2(courseSyllabusId);
            var totalUnits = currentCourseUnits.Count();

            var indexUnit = 1;

            var unitsOrder = courseUnits.ToList();

            if (courseUnits.All(x => x.WeekNumberStart != 0))
            {
                unitsOrder = unitsOrder.OrderBy(x => x.WeekNumberStart).ToList();
            }
            else
            {
                unitsOrder = unitsOrder.OrderBy(x => x.Name).ToList();
            }


            foreach (var item in unitsOrder)
            {
                if (item.Number != indexUnit)
                    item.Number = (byte)indexUnit;

                indexUnit++;
            }

            await _courseUnitService.UpdateRangeAsync(unitsOrder);
        }

        /// <summary>
        /// Método para crear una nueva Unidad.
        /// </summary>
        /// <param name="model">Objeto con los datos de la Unidad.</param>
        /// <param name="tid">Id del Periodo Académico.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no registrar la unidad.</returns>
        [HttpPost("{cid}/periodo/{tid}/unidades/crear/post")]
        public async Task<IActionResult> AddUnitSave([Bind(Prefix = "Add")] UnitViewModel model, Guid tid, Guid cid)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var term = await _termService.Get(tid);
                if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                    return BadRequest("No puede modificar información de un periodo académico finalizado.");

                var courseterm = await _courseTermService.GetByFilters(courseId: cid, termId: term.Id);
                //var currentquantities = await _context.CourseUnits.CountAsync(x => x.CourseSyllabusId == model.SylabusId);

                //var courseComponentQuantity = await _context.Courses.Where(x => x.Id == cid).Select(x => x.CourseComponent.QuantityOfUnits).FirstOrDefaultAsync();

                //if (currentquantities == courseComponentQuantity)
                //    return BadRequest("Ha superado la cantidad de unidades creadas.");

                var unit = new CourseUnit
                {
                    Name = model.Name,
                    WeekNumberStart = model.WeekNumberStart,
                    WeekNumberEnd = model.WeekNumberEnd,
                    CourseSyllabusId = model.SylabusId
                };

                var anotherUnit = await _courseUnitService.GetInDateRangeBySyllabus(model.WeekNumberStart, model.WeekNumberEnd, model.SylabusId, model.Id);

                if (anotherUnit != null)
                    return BadRequest($"La unidad se cruza con la unidad \"{anotherUnit.Name}\".");

                await _courseUnitService.InsertAsync(unit);


                var value = await GetConfigurationValue(ConstantHelpers.Configuration.TeacherManagement.EVALUATIONS_BY_COMPETENCE);

                if (!Boolean.Parse(value)) return Ok();

                var templates = await _competenceEvaluationService.GetAll();

                foreach (var item in templates)
                {
                    var exam = new Evaluation
                    {
                        CourseTermId = courseterm.Id,
                        Name = $"{model.Name} {item.Name}",
                        Percentage = item.Percentage,
                        Retrievable = false,
                        CourseUnitId = unit.Id,
                        EvaluationTypeId = item.EvaluationTypeId
                    };

                    await _evaluationService.InsertAsync(exam);

                    var activity = new UnitActivity
                    {
                        Name = $"{model.Name} {item.Name}",
                        Week = model.WeekNumberStart,
                        CourseUnitId = unit.Id,
                        Order = 1
                    };

                    await _unitActivityService.InsertAsync(activity);
                }

                return Ok();
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        /// <summary>
        /// Método para editar una Unidad existente.
        /// </summary>
        /// <param name="model">Objeto con los datos de la Unidad.</param>
        /// <param name="tid">Id del Periodo Académico.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no editar la unidad.</returns>
        [HttpPost("{cid}/periodo/{tid}/unidades/editar/post")]
        public async Task<IActionResult> EditUnitSave([Bind(Prefix = "Edit")] UnitViewModel model, Guid tid)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!model.Id.HasValue) return BadRequest("No se pudo editar la unidad.");

            var term = await _termService.Get(tid);
            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede modificar información de un periodo académico finalizado.");

            var unit = await _courseUnitService.GetAsync(model.Id.Value);

            var corseSyllabus = await _courseSyllabusService.GetAsync(unit.CourseSyllabusId);

            if (await _evaluationReportService.AnyEvaluationReportByCourseAndTerm(corseSyllabus.CourseId, corseSyllabus.TermId))
                return BadRequest("Se encontraron actas generadas relacionadas al curso.");

            if (model.EquivalentUnits)
            {
                var units = await _context.CourseUnits.Where(x => x.CourseSyllabusId == unit.CourseSyllabusId && x.Id != unit.Id).ToListAsync();
                units.ForEach(x => x.AcademicProgressPercentage = 0);
                unit.AcademicProgressPercentage = 0;
            }
            else
            {
                var currentAcademicProgesPercentage = await _courseUnitService.GetTotalAcademicProgressPercentage(unit.CourseSyllabusId, model.Id.Value);
                if (model.AcademicProgressPercentage > (100 - currentAcademicProgesPercentage))
                    return BadRequest("El porcentaje total de las unidades no debe pasar el 100%");

                unit.AcademicProgressPercentage = model.AcademicProgressPercentage;
            }


            unit.Name = model.Name;
            unit.WeekNumberStart = model.WeekNumberStart;
            unit.WeekNumberEnd = model.WeekNumberEnd;

            var anotherUnit = await _courseUnitService.GetInDateRangeBySyllabus(model.WeekNumberStart, model.WeekNumberEnd, model.SylabusId, model.Id);
            if (anotherUnit != null)
                return BadRequest($"La unidad se cruza con la unidad \"{anotherUnit.Name}\".");

            await _courseUnitService.UpdateAsync(unit);
            await _studentSectionService.RecalculateFinalGradeByCourseSyllabusId(unit.CourseSyllabusId);
            await UpdateUnitNumbers(unit.CourseSyllabusId);
            return Ok();
        }

        /// <summary>
        /// Método para eliminar una Unidad.
        /// </summary>
        /// <param name="id">Id de la Unidad a eliminar.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar la unidad.</returns>
        [HttpPost("{cid}/periodo/{tid}/unidades/eliminar/post")]
        public async Task<IActionResult> RemoveUnitSave(Guid uid)
        {
            var courseUnit = await _courseUnitService.GetAsync(uid);

            if (courseUnit == null)
                return BadRequest($"No se pudo encontrar la unidad con el id '{uid}'.");

            var courseSyllabus = await _courseSyllabusService.GetAsync(courseUnit.CourseSyllabusId);
            var term = await _termService.Get(courseSyllabus.TermId);
            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede modificar información de un periodo académico finalizado.");

            await _courseUnitService.DeleteUnitWithData(uid);

            return Ok();
        }

        /// <summary>
        /// Método para crear una nueva Actividad.
        /// </summary>
        /// <param name="model">Objeto con los datos de la Actividad.</param>
        /// <param name="tid">Id del Periodo Académico.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no agregar la actividad.</returns>
        [HttpPost("{cid}/periodo/{tid}/unidades/{uid}/actividades/crear/post")]
        public async Task<IActionResult> AddActivitySave([Bind(Prefix = "AddActivity")] UnitActivityViewModel model, Guid tid)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var term = await _termService.Get(tid);
            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede modificar información de un periodo académico finalizado.");

            var activity = new UnitActivity
            {
                Name = model.Name,
                Week = model.Week,
                CourseUnitId = model.CourseUnitId,
                Order = model.Order
            };

            await _unitActivityService.InsertAsync(activity);
            return Ok();
        }

        /// <summary>
        /// Método para editar una Actividad existente.
        /// </summary>
        /// <param name="model">Objeto con los datos dela Activiad.</param>
        /// <param name="tid">Id de la Actividad.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no editar la actividad.</returns>
        [HttpPost("{cid}/periodo/{tid}/unidades/{uid}/actividades/editar/post")]
        public async Task<IActionResult> EditActivitySave([Bind(Prefix = "EditActivity")] UnitActivityViewModel model, Guid tid)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var term = await _termService.Get(tid);
            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede modificar información de un periodo académico finalizado.");

            var activity = await _unitActivityService.GetAsync(model.Id.Value);
            activity.Name = model.Name;
            activity.Order = model.Order;
            activity.Week = model.Week;
            await _unitActivityService.UpdateAsync(activity);
            return Ok();
        }

        /// <summary>
        /// Método para eliminar una Actividad.
        /// </summary>
        /// <param name="id">Id de la Actividad a eliminar.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar la actividad.</returns>
        [HttpPost("{cid}/periodo/{tid}/unidades/{uid}/actividades/eliminar/post")]
        public async Task<IActionResult> RemoveActivitySave(Guid id)
        {
            var activity = await _unitActivityService.GetAsync(id);
            if (activity == null)
                return BadRequest($"No se pudo encontrar la actividad con id '{id}'.");

            var courseUnit = await _courseUnitService.GetAsync(activity.CourseUnitId);
            var courseSyllabus = await _courseSyllabusService.GetAsync(courseUnit.CourseSyllabusId);
            var term = await _termService.Get(courseSyllabus.TermId);

            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede modificar información de periodos finalizados.");
            await _unitActivityService.DeleteAsync(activity);
            return Ok();
        }

        /// <summary>
        /// Método para eliminar una Evaluación.
        /// </summary>
        /// <param name="id">Id de la Evaluación a eliminar.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar la evaluacion.</returns>
        [HttpPost("{cid}/periodo/{tid}/unidades/{uid}/evaluaciones/eliminar/post")]
        public async Task<IActionResult> RemoveEvaluationSave(Guid id)
        {
            var gradesCount = await _gradeService.CountByFilter(evaluationId: id);

            if (gradesCount > 0)
                return BadRequest($"La evaluación tiene calificaciones relacionadas.");

            var temporalGrades = await _context.TemporalGrades.Where(x => x.EvaluationId == id).AnyAsync();

            if (temporalGrades)
                return BadRequest("La evaluación tiene notas temporales relacionadas.");

            var evaluation = await _evaluationService.Get(id);
            if (evaluation == null)
                return BadRequest($"No se pudo encontrar la evaluación con id '{id}'.");

            var courseTerm = await _courseTermService.GetAsync(evaluation.CourseTermId);
            var term = await _termService.Get(courseTerm.TermId);
            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede modificar información de periodos finalizados.");

            if (await _evaluationReportService.AnyEvaluationReportByCourseAndTerm(courseTerm.CourseId, courseTerm.TermId))
                return BadRequest("Se encontraron actas generadas relacionadas al curso.");


            var gradeRegistrations = await _context.GradeRegistrations.Where(x => x.EvaluationId == id).ToListAsync();

            if (gradeRegistrations.Any() && gradesCount == 0 && !temporalGrades)
            {
                _context.GradeRegistrations.RemoveRange(gradeRegistrations);
            }

            await _evaluationService.DeleteAsync(evaluation);
            await _studentSectionService.RecalculateFinalGradeByCourseTerm(evaluation.CourseTermId);

            return Ok();
        }

        /// <summary>
        /// Método para crear un nuevo Recurso.
        /// </summary>
        /// <param name="model">Objeto con los datos del Recurso.</param>
        /// <param name="tid">Id del Periodo Académico.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no agregar el recurso.</returns>
        [HttpPost("{cid}/periodo/{tid}/recursos/crear/post")]
        public async Task<IActionResult> AddResourceSave([Bind(Prefix = "AddResource")] UnitResourceViewModel model, Guid tid)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var term = await _termService.Get(tid);
            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede modificar información de un periodo académico finalizado.");

            var resource = new UnitResource
            {
                Name = model.Name,
                Week = model.Week,
                CourseUnitId = model.CourseUnitId
            };

            await _unitResourceService.InsertAsync(resource);
            return Ok();
        }

        /// <summary>
        /// Método para editar un Recurso existente.
        /// </summary>
        /// <param name="model">Objeto con los datos del Recurso.</param>
        /// <param name="tid">Id del Periodo Académico.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no editar el recurso.</returns>
        [HttpPost("{cid}/periodo/{tid}/recursos/editar/post")]
        public async Task<IActionResult> EditResourceSave([Bind(Prefix = "EditResource")] UnitResourceViewModel model, Guid tid)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var term = await _termService.Get(tid);
            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede modificar información de un periodo académico finalizado.");

            var resource = await _unitResourceService.GetAsync(model.Id.Value);
            resource.Name = model.Name;
            resource.Week = model.Week;

            await _unitResourceService.UpdateAsync(resource);
            return Ok();
        }

        /// <summary>
        /// Método para eliminar un Recurso.
        /// </summary>
        /// <param name="id">Id del Recurso a eliminar.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar el recurso.</returns>
        [HttpPost("{cid}/periodo/{tid}/recursos/eliminar/post")]
        public async Task<IActionResult> RemoveResourceSave(Guid id)
        {
            var resource = await _unitResourceService.GetAsync(id);
            if (resource == null)
                return BadRequest($"No se pudo encontrar el recurso con id '{id}'.");

            var courseUnit = await _courseUnitService.GetAsync(resource.CourseUnitId);
            var courseSyllabus = await _courseSyllabusService.GetAsync(courseUnit.CourseSyllabusId);
            var term = await _termService.Get(courseSyllabus.TermId);

            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede modificar información de periodos finalizados.");

            await _unitResourceService.DeleteAsync(resource);
            return Ok();
        }

        /// <summary>
        /// Retorna la vista parcial del listado de Unidades para el Sílabo.
        /// </summary>
        /// <param name="cid">Id del Curso.</param>
        /// <param name="tid">Id del Periodo Académico.</param>
        /// <returns>Devuelve un 200</returns>
        [HttpGet("{cid}/periodo/{tid}/unidades/get")]
        public async Task<IActionResult> Units(Guid cid, Guid tid)
        {
            var result = await _courseUnitService.GetAllAsModelA(courseId: cid, termId: tid);
            var model = result.Select(
                    x => new UnitViewModel
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Number = x.Number,
                        SylabusId = x.SylabusId,
                        WeekNumberEnd = x.WeekNumberEnd,
                        AcademicProgressPercentage = x.AcademicProgressPercentage,
                        WeekNumberStart = x.WeekNumberStart,
                        UnitActivities = x.UnitActivities != null ? x.UnitActivities.Select(
                                y => new UnitActivityViewModel
                                {
                                    Id = y.Id,
                                    CourseUnitId = y.CourseUnitId,
                                    Name = y.Name,
                                    Order = y.Order,
                                    Week = y.Week
                                }
                            ).ToList() : null,
                        UnitResources = x.UnitResources != null ? x.UnitResources.Select(
                                y => new UnitResourceViewModel
                                {
                                    Id = y.Id,
                                    Week = y.Week,
                                    Name = y.Name,
                                    CourseUnitId = y.CourseUnitId
                                }
                            ).ToList() : null
                    }
                ).OrderBy(x => x.Number).ToList();
            return PartialView("_Units", model);
        }

        #region --- HELPERS ---
        /// <summary>
        /// Método para verificar si un rango de tiempo está en cruce con otro rango de tiempo dado.
        /// </summary>
        /// <param name="st1">Inicio de rango de tiempo 1.</param>
        /// <param name="et1">Final de rango de tiempo 1.</param>
        /// <param name="st2">Inicio de rango de tiempo 2.</param>
        /// <param name="et2">Final de rango de tiempo 2.</param>
        /// <returns>Devuelve un true o false dependiendo si se encontro conflicto o no</returns>
        private bool IsInConflict(TimeSpan st1, TimeSpan et1, TimeSpan st2, TimeSpan et2)
        {
            return (st1 <= st2 && et1 > st2) || (st1 < et2 && et1 >= et2) || (st2 <= st1 && et2 > st1) || (st2 < et1 && et2 >= et1);
        }

        /// <summary>
        /// Obtiene los datos de la configuracion
        /// </summary>
        /// <param name="key">Identificador de la configuracion</param>
        /// <returns>Devuelve el valor de la configuracion</returns>
        protected async Task<string> GetConfigurationValue(string key)
        {
            var configuration = await _configurationService.GetByKey(key);

            if (configuration == null)
            {
                configuration = new Configuration
                {
                    Key = key,
                    Value = CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.DEFAULT_VALUES[key]
                };

                await _configurationService.Insert(configuration);
            }

            return configuration.Value;
        }

        /// <summary>
        /// Obtiene los datos de la configuracion
        /// </summary>
        /// <param name="key">Identificador de la configuracion</param>
        /// <returns>Devuelve el valor de la configuracion</returns>
        protected async Task<int> GetIntConfigurationValue(string key)
        {
            var configuration = await _configurationService.GetByKey(key);

            if (configuration == null)
            {
                configuration = new Configuration
                {
                    Key = key,
                    Value = CORE.Helpers.ConstantHelpers.Configuration.TeacherManagement.DEFAULT_VALUES[key]
                };

                await _configurationService.Insert(configuration);
            }

            return int.Parse(configuration.Value);
        }
        #endregion

        /// <summary>
        /// Obitene el listado de los cursos para ser usado en select
        /// </summary>
        /// <returns>Devuelve un 200</returns>
        [HttpGet("select2/get")]
        public async Task<IActionResult> GetCourses()
        {
            var term = await GetActiveTerm();
            if (term == null) return BadRequest();

            var result = await _courseTermService.GetCourseTermByTermSelect2ClientSide(term.Id);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de secciones para ser usado en select
        /// </summary>
        /// <param name="cid">Identificador del curso</param>
        /// <param name="termId">identificador del periodo académico</param>
        /// <returns>Retorna un 200</returns>
        [HttpGet("{cid}/secciones/select2/get")]
        public async Task<IActionResult> GetSectionCourses(Guid cid, Guid? termId = null)
        {
            var activerTerm = await GetActiveTerm();
            var test = await _courseTermService.GetByFilters(cid, !termId.HasValue ? activerTerm.Id : termId);//activerTerm.Id);
            var ctid = test == null ? Guid.Empty : test.Id;
            var result = await _sectionService.GetSectionsByCourseTermIdSelect2ClientSide(ctid);
            return Ok(new { items = result });
        }

        [HttpGet("{courseId}/periodo/{termId}/evaluaciones-por-seccion/get-datatable")]
        public async Task<IActionResult> GetSectionEvaluationsDatatable(Guid courseId, Guid termId, Guid sectionId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _evaluationService.GetEvaluationsDatatableByTeacherConfiguration(parameters, termId, courseId, sectionId);
            return Ok(result);
        }


        #region Views
        public IActionResult Index()
            => View();

        /// <summary>
        /// Retorna la vista de detalle del Sílabo del Curso.
        /// </summary>
        /// <param name="cid">Id del Curso.</param>
        /// <param name="tid">Id del Periodo Académico.</param>
        /// <returns>Retorna la vista principal con los detalles del curso</returns>
        [HttpGet("{cid}/periodo/{tid}")]
        public async Task<IActionResult> CourseTerm(Guid cid, Guid tid)
        {
            var term = await _termService.Get(tid);

            //if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
            //    throw new ApplicationException("Attemp to modify a course that belongs to a finished term");

            var course = await _courseService.GetAsync(cid);

            var courseTerm = await _courseTermService.GetByFilters(termId: tid, courseId: cid);

            var sections = await _sectionService.GetAllByCourseAndTerm(course.Id, term.Id);
            var hasEval = false;
            foreach (var item in sections)
            {
                var count = (await _evaluationService.GetAllByCourseAndTermWithTaken(course.Id, term.Id, item.Id)).Count();
                hasEval = (count > 0);
            }

            var evaluationsByUnit = Convert.ToBoolean(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TeacherManagement.EVALUATIONS_BY_UNIT));
            var evaluationsByCompetence = Convert.ToBoolean(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TeacherManagement.EVALUATIONS_BY_COMPETENCE));

            var user = await _userService.GetUserByClaim(User);

            var objCourseEditViewModel = new CourseEditViewModel()
            {
                hasEvaluations = hasEval,
                //Id = courseTerm.Id,
                PracticalHours = course.PracticalHours,
                TheoreticalHours = course.TheoreticalHours,
                VirtualHours = course.VirtualHours,
                SeminarHours = course.SeminarHours,
                CourseComponentId = course.CourseComponentId,
                TermName = term.Name,
                CourseId = course.Id,
                CourseName = course.Name,
                CourseCode = course.Code,
                CoordinatorTeacherId = courseTerm is null ? null : courseTerm.CoordinatorId,
                Evaluation = new EvaluationViewModel
                {
                    Fields = new EvaluationFieldsViewModel
                    {
                        EvaluationByUnits = evaluationsByUnit
                    }
                },
                Section = new SectionViewModel
                {
                    Fields = new SectionFieldsViewModel(),
                    ClassSchedule = new ClassScheduleViewModel()
                }
                //Evaluation = new EvaluationViewModel() { Fields = new EvaluationFieldsViewModel() { CourseTermId = courseTerm.Id } },
                //Section = new SectionViewModel() { Fields = new SectionFieldsViewModel() { CourseTermId = courseTerm.Id }, ClassSchedule = new ClassScheduleViewModel() }
            };

            var resultCS = await _courseSyllabusService.GetAsModelAByFilter(courseId: cid, termId: tid);

            if (resultCS != null)
            {
                var model2 = new SylabusViewModel
                {
                    CourseCode = resultCS.CourseCode,
                    CourseId = resultCS.CourseId,
                    CourseName = resultCS.CourseName,
                    TermId = resultCS.TermId,
                    TermName = resultCS.TermName,
                    Id = resultCS.Id,
                };

                model2.Evaluation = new EvaluationViewModel()
                {
                    Fields = new EvaluationFieldsViewModel
                    {
                        EvaluationByUnits = evaluationsByUnit
                    }
                };
                //model2.Evaluation = new EvaluationViewModel() { Fields = new EvaluationFieldsViewModel() { CourseTermId = courseTerm.Id } };
                model2.CourseEditViewModel = objCourseEditViewModel;

                if (!await _courseUnitService.AnyByCourseSyllabusId(model2.Id))
                {
                    var courseCompononet2 = await _courseComponentService.GetAsync(objCourseEditViewModel.CourseComponentId);

                    for (int i = 1; i <= courseCompononet2.QuantityOfUnits; i++)
                    {
                        var evaluations = await _competenceEvaluationService.GetAll();

                        var unit = new CourseUnit
                        {
                            Name = $"UNIDAD {i}",
                            Number = (byte)i,
                            CourseSyllabusId = model2.Id
                        };

                        await _courseUnitService.InsertAsync(unit);
                    }
                }

                if (evaluationsByUnit && evaluationsByCompetence && courseTerm != null && resultCS != null)
                {
                    var courseUnits = await _courseUnitService.GetAllBySyllabusId(resultCS.Id);
                    var allEvaluationsByCourseTerm = await _evaluationService.GetAllByCourseTerm(courseTerm.Id);

                    var evaluations = await _competenceEvaluationService.GetAll();

                    foreach (var courseUnit in courseUnits)
                    {
                        if (!allEvaluationsByCourseTerm.Any(y => y.CourseUnitId == courseUnit.Id))
                        {
                            var evaluationsToadd = evaluations.Select(y => new Evaluation
                            {
                                Name = $"{courseUnit.Name} - {y.Name}",
                                EvaluationTypeId = y.EvaluationTypeId,
                                Percentage = y.Percentage,
                                CourseTermId = courseTerm.Id,
                                CourseUnitId = courseUnit.Id
                            }).ToList();

                            await _evaluationService.InsertRangeAsync(evaluationsToadd);
                        }
                    }
                }

                return View(model2);
            }


            var model = new SylabusViewModel
            {
                CourseId = course.Id,
                CourseCode = course.Code,
                CourseName = course.Name,
                TermName = term.Name,
                TermId = term.Id,
                CourseEditViewModel = objCourseEditViewModel,
            };

            var existCourseSyllabus = await _courseSyllabusService.GetByCourseIdAndTermId(cid, tid);

            if (existCourseSyllabus == null)
            {
                var courseSylabus = new CourseSyllabus
                {
                    CourseId = course.Id,
                    TermId = term.Id
                };

                await _courseSyllabusService.InsertAsync(courseSylabus);
                model.Id = courseSylabus.Id;
            }
            else
            {
                model.Id = existCourseSyllabus.Id;
            }

            var courseCompononet1 = await _courseComponentService.GetAsync(objCourseEditViewModel.CourseComponentId);

            for (int i = 1; i <= courseCompononet1.QuantityOfUnits; i++)
            {
                var unit = new CourseUnit
                {
                    Name = $"UNIDAD {i}",
                    Number = (byte)i,
                    //WeekNumberStart = model.WeekNumberStart,
                    //WeekNumberEnd = model.WeekNumberEnd,
                    CourseSyllabusId = model.Id
                };

                await _courseUnitService.InsertAsync(unit);
            }

            if (evaluationsByUnit && evaluationsByCompetence && courseTerm != null && resultCS != null)
            {
                var courseUnits = await _courseUnitService.GetAllBySyllabusId(resultCS.Id);
                var allEvaluationsByCourseTerm = await _evaluationService.GetAllByCourseTerm(courseTerm.Id);

                var evaluations = await _competenceEvaluationService.GetAll();

                foreach (var courseUnit in courseUnits)
                {
                    if (!allEvaluationsByCourseTerm.Any(y => y.CourseUnitId == courseUnit.Id))
                    {
                        var evaluationsToadd = evaluations.Select(y => new Evaluation
                        {
                            Name = $"{courseUnit.Name} - {y.Name}",
                            EvaluationTypeId = y.EvaluationTypeId,
                            Percentage = y.Percentage,
                            CourseTermId = courseTerm.Id,
                            CourseUnitId = courseUnit.Id
                        }).ToList();

                        await _evaluationService.InsertRangeAsync(evaluationsToadd);
                    }
                }
            }

            model.Evaluation = new EvaluationViewModel
            {
                Fields = new EvaluationFieldsViewModel
                {
                    EvaluationByUnits = evaluationsByUnit
                }
            };

            return View(model);
        }


        #endregion
    }
}
