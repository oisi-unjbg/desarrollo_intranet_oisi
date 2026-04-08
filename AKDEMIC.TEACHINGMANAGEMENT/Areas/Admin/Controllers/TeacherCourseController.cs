using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeacherCourseViewModel;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR + "," +
        ConstantHelpers.ROLES.MANAGEMENT_SUPPORT + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_COORDINATOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_GENERAL)]
    [Area("Admin")]
    [Route("admin/asignar-carga")]
    public class TeacherCourseController : BaseController
    {
        private readonly ITeacherService _teacherService;
        private readonly IDataTablesService _dataTablesService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly ICourseTermService _courseTermService;
        private readonly ICourseService _courseService;
        private readonly ISectionService _sectionService;
        private readonly IEvaluationService _evaluationService;
        private readonly ICourseSyllabusService _courseSyllabusService;
        private readonly ICourseUnitService _courseUnitService;
        private readonly ICourseComponentService _courseComponentService;
        private readonly IClassScheduleService _classScheduleService;
        private readonly ITeachingLoadSubTypeService _teachingLoadSubTypeService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly ITeacherScheduleService _teacherScheduleService;
        private readonly ITeachingLoadTypeService _teachingLoadTypeService;
        private readonly ITeacherAcademicChargeService _teacherAcademicChargeService;
        private readonly IClassService _classService;
        private readonly IConfigurationService _configurationService;
        private readonly IClassStudentService _classStudentService;
        private readonly IClassroomService _classroomService;
        private readonly AkdemicContext _context;
        private readonly INonTeachingLoadService _nonTeachingLoadService;
        private readonly IHolidayService _holidayService;
        private readonly IDirectedCourseService _directedCourseService;
        private readonly IExtraTeachingLoadService _extraTeachingLoadService;
        private readonly INonTeachingLoadScheduleService _nonTeachingLoadScheduleService;
        private readonly IUserService _userService;

        public TeacherCourseController(ITeacherService teacherService, IDataTablesService dataTablesService,
            ITeacherSectionService teacherSectionService, ITermService termService, ICourseTermService courseTermService,
            ICourseService courseService,
            ISectionService sectionService, IEvaluationService evaluationService,
            ICourseSyllabusService courseSyllabusService, ICourseUnitService courseUnitService,
            ICourseComponentService courseComponentService,
            IClassScheduleService classScheduleService,
            ITeachingLoadSubTypeService teachingLoadSubTypeService,
            IStudentSectionService studentSectionService,
            ITeacherScheduleService teacherScheduleService,
            ITeachingLoadTypeService teachingLoadTypeService,
            ITeacherAcademicChargeService teacherAcademicChargeService,
            IClassService classService,
            IConfigurationService configurationService,
            IClassStudentService classStudentService,
            IClassroomService classroomService,
            AkdemicContext context,
            INonTeachingLoadService nonTeachingLoadService,
            IHolidayService holidayService,
            IDirectedCourseService directedCourseService,
            IExtraTeachingLoadService extraTeachingLoadService,
            INonTeachingLoadScheduleService nonTeachingLoadScheduleService,
            IUserService userService) : base(termService)
        {
            _teacherService = teacherService;
            _dataTablesService = dataTablesService;
            _teacherSectionService = teacherSectionService;
            _courseTermService = courseTermService;
            _courseService = courseService;
            _sectionService = sectionService;
            _evaluationService = evaluationService;
            _courseSyllabusService = courseSyllabusService;
            _courseUnitService = courseUnitService;
            _courseComponentService = courseComponentService;
            _classScheduleService = classScheduleService;
            _teachingLoadSubTypeService = teachingLoadSubTypeService;
            _studentSectionService = studentSectionService;
            _teacherScheduleService = teacherScheduleService;
            _teachingLoadTypeService = teachingLoadTypeService;
            _teacherAcademicChargeService = teacherAcademicChargeService;
            _classService = classService;
            _configurationService = configurationService;
            _classStudentService = classStudentService;
            _classroomService = classroomService;
            _context = context;
            _nonTeachingLoadService = nonTeachingLoadService;
            _holidayService = holidayService;
            _directedCourseService = directedCourseService;
            _extraTeachingLoadService = extraTeachingLoadService;
            _nonTeachingLoadScheduleService = nonTeachingLoadScheduleService;
            _userService = userService;
        }

        #region -- Listado de Profesores --

        /// <summary>
        /// Vista principal
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Listado de docentes
        /// </summary>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <param name="academicDepartmentId">Identificador del departamento académico</param>
        /// <returns>Retorna un 200 con el objeto</returns>
        [HttpGet("get-profesores")]
        public async Task<IActionResult> GetTeachers(Guid? careerId, string searchValue, Guid? academicDepartmentId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _teacherService.GetTeachersToAssignCourses(parameters, careerId, searchValue, User, academicDepartmentId);
            return Ok(result);
        }

        #endregion

        #region -- Cursos asignados a un profesor--

        /// <summary>
        /// Vista donde se muestran los cursos asignados al docente
        /// </summary>
        /// <param name="teacherId">identificador del docente</param>
        /// <returns>Retorna la vista</returns>
        [HttpGet("profesor/{teacherId}/secciones-asignadas")]
        public async Task<IActionResult> TeacherSection(string teacherId)
        {
            var teacher = await _teacherService.GetTeacherWithData(teacherId);
            var model = new TeacherViewModel
            {
                CareerName = teacher.Career?.Name ?? "-",
                CareerId = teacher.Career?.Id,
                Dedication = teacher.TeacherDedication?.Name ?? "-",
                Condition = teacher.User.WorkerLaborInformation?.WorkerLaborCondition?.Name ?? "-",
                FullName = teacher.User.FullName,
                TeacherId = teacher.UserId,
                AcademicDepartment = teacher.AcademicDepartment?.Name ?? "-",
                TeachingHours = 0,
                ClassSchedule = new ClassScheduleViewModel
                {
                    Fields = new ClassScheduleFieldsViewModel
                    {
                        TeacherId = teacher.UserId
                    }
                }
            };

            return View(model);
        }

        /// <summary>
        /// Obtiene las horas asignadas a la carga académica del docente
        /// </summary>
        /// <param name="teacherId">Identificador del docente</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un 200</returns>

        [HttpGet("profesor/{teacherId}/periodo/{termId}/horas-totales")]
        public async Task<IActionResult> GetTotalHoursByTeacherAndTermId(string teacherId, Guid? termId)
        {
            if (!termId.HasValue)
            {
                var currentTerm = await _termService.GetActiveTerm();
                termId = currentTerm?.Id;
            }

            var result = await _teacherSectionService.GetTotalHoursSectionsByTeacherAndTermId(teacherId, termId.Value);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de las secciones asigandas del docente
        /// </summary>
        /// <param name="teacherId">Identificador del docente</param>
        /// <param name="termId">Identificador de periodo académico</param>
        /// <returns>Retorna un 200</returns>
        [HttpGet("get-secciones-profesor")]
        public async Task<IActionResult> GetTeacherSection(string teacherId, Guid? termId)
        {
            if (!termId.HasValue)
            {
                var currentTerm = await _termService.GetActiveTerm();
                termId = currentTerm?.Id;
            }
            if (termId == null)
                termId = Guid.Empty;

            var paramters = _dataTablesService.GetSentParameters();
            var result = await _teacherSectionService.GetTeacherSectionByTeacherId(paramters, teacherId, termId.Value, true);
            return Ok(result);
        }

        /// <summary>
        /// Método para asignar sección
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del docente y la sección a asignar</param>
        /// <returns>Retorna un Ok o BadRequest.</returns>
        [HttpPost("asignar-seccion")]
        public async Task<IActionResult> AssignSection(SectionViewModel model)
        {
            var term = await _termService.Get(model.TermId);

            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede crear una Sección para un Periodo Académico finalizado.");

            var section = await _sectionService.Get(model.SectionId);

            if (section.IsDirectedCourse)
            {
                var teachersAssigned = await _teacherSectionService.GetAllBySection(section.Id);
                if (teachersAssigned.Any())
                    return BadRequest("La sección ya tiene docente asignado.");
            }

            var sectionAssigned = await _teacherSectionService.GetByTeacherAndSectionId(model.TeacherId, model.SectionId);
            if (sectionAssigned != null)
                return BadRequest("El docente ya se encuentra asignado a esta sección");

            await _teacherSectionService.Insert(new ENTITIES.Models.Enrollment.TeacherSection
            {
                TeacherId = model.TeacherId,
                SectionId = model.SectionId
            });

            return Ok();
        }

        /// <summary>
        /// Método para eliminar la sección
        /// </summary>
        /// <param name="teacherSectionId">Identificador del docente-sección</param>
        /// <param name="termId">Identificador del periodo academico</param>
        /// <returns>Retorna un Ok o BadRequest.</returns>
        [HttpPost("eliminar-seccion")]
        public async Task<IActionResult> DeleteSection(Guid teacherSectionId, Guid termId)
        {
            var termm = await _termService.Get(termId);

            if (termm.Status.Equals(ConstantHelpers.TERM_STATES.FINISHED))
                return BadRequest("No puede eliminar una Sección para un Periodo Académico finalizado.");

            var teacherSection = await _context.TeacherSections.Where(x => x.Id == teacherSectionId).FirstOrDefaultAsync();
            var section = await _sectionService.Get(teacherSection.SectionId);
            var courseTerm = await _courseTermService.GetAsync(section.CourseTermId);

            if (!string.IsNullOrEmpty(courseTerm.CoordinatorId))
            {
                var teacherSectionExclued = await _context.TeacherSections.Where(x => x.Section.CourseTermId == courseTerm.Id && x.SectionId != section.Id).ToListAsync();

                if (!teacherSectionExclued.Any(y => y.TeacherId == courseTerm.CoordinatorId) && courseTerm.CoordinatorId == teacherSection.TeacherId)
                {
                    var deletedTeacher = await _userService.Get(teacherSection.TeacherId);
                    return BadRequest($"No se puede eliminar al docente {deletedTeacher.FullName} ya que se encuentra asignado como coordinador.");
                }

            }

            var hasTeacherSchedules = await _context.TeacherSchedules.AnyAsync(y => y.TeacherId == teacherSection.TeacherId && y.ClassSchedule.SectionId == teacherSection.SectionId);

            if (hasTeacherSchedules)
                return BadRequest("El docente tiene horarios asignados en la sección");

            _context.TeacherSections.Remove(teacherSection);
            await _context.SaveChangesAsync();

            return Ok();
        }

        /// <summary>
        /// Método para asignar al docente seleccionado como principal en la sección
        /// </summary>
        /// <param name="teacherSectionId">Identificador del docente-sección</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("asignar-principal")]
        public async Task<IActionResult> AssignPrincipal(Guid teacherSectionId)
        {
            var entity = await _teacherSectionService.Get(teacherSectionId);
            var teacherSections = await _context.TeacherSections.Where(x => x.SectionId == entity.SectionId).ToListAsync();
            //teacherSections.ForEach(x => x.IsPrincipal = false);
            entity.IsPrincipal = true;
            await _context.SaveChangesAsync();
            return Ok();
        }

        /// <summary>
        /// Método para remover al docente seleccionado como principal 
        /// </summary>
        /// <param name="teacherSectionId">Identificador del docente-sección</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("remover-principal")]
        public async Task<IActionResult> RemovePrincipal(Guid teacherSectionId)
        {
            var entity = await _teacherSectionService.Get(teacherSectionId);
            entity.IsPrincipal = false;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("asignar-coordinador")]
        public async Task<IActionResult> AssignCoordinator(string teacherId, Guid courseTermId)
        {
            var courseTerm = await _courseTermService.GetAsync(courseTermId);
            courseTerm.CoordinatorId = teacherId;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("remover-coordinador")]
        public async Task<IActionResult> RemoveCoordinator(Guid courseTermId)
        {
            var courseTerm = await _courseTermService.GetAsync(courseTermId);
            courseTerm.CoordinatorId = null;
            await _context.SaveChangesAsync();
            return Ok();
        }


        /// <summary>
        /// Obtiene el listado de cursos dirigidos asignados al docente
        /// </summary>
        /// <param name="teacherId">Identificador del docente</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Returna un 200</returns>
        [HttpGet("get-cursos-dirigidos-profesores")]
        public async Task<IActionResult> GetTeacherDirectedCourses(string teacherId, Guid? termId)
        {
            if (!termId.HasValue)
            {
                var currentTerm = await _termService.GetActiveTerm();
                termId = currentTerm?.Id;
            }
            if (termId == null)
                termId = Guid.Empty;

            var parameters = _dataTablesService.GetSentParameters();
            var result = await _directedCourseService.GetDirectedCoursesByTeacherDatatable(parameters, termId.Value, teacherId);
            return Ok(result);
        }

        #endregion

        #region -- Horarios --

        /// <summary>
        /// Obtiene el listado de los horarios asignados a la sección
        /// </summary>
        /// <param name="csid">Identificador de la sección</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("horariosclase/{csid}/get")]
        public async Task<IActionResult> GetClassSchedule(Guid csid)
        {
            var result = await _classScheduleService.GetAsModelB(csid);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de los horarios asignados a la sección - docente
        /// </summary>
        /// <param name="sectionId">Identificador de la sección</param>
        /// <param name="teacherId">Identificador del docente</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("secciones/{sectionId}/horariosclase/get")]
        public async Task<IActionResult> GetSectionClassSchedules(Guid sectionId, string teacherId)
        {
            var result = await _classScheduleService.GetAllAsModelC(sectionId, teacherId);
            return Ok(result);
        }

        /// <summary>
        /// Método para crear un horario de clases
        /// </summary>
        /// <param name="model">Objeto que contiene los datos para el nuevo horario</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("secciones/horariosclase/crear/post")]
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
            };

            var result = await _classScheduleService.CreateClassSchedule(template);

            if (!result.Succeeded)
                return BadRequest(result.Message);

            return Ok();
        }

        /// <summary>
        /// Método para editar un horario de clases
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados del horario de clases</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("secciones/horariosclase/editar/post")]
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
            };

            var result = await _classScheduleService.EditClassSchedule(template);

            if (!result.Succeeded)
                return BadRequest(result.Message);

            return Ok();
        }

        /// <summary>
        /// Método para eliminar un horario de clases
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="scheduleId">Identificador del horario de clases</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("secciones/horariosclase/eliminar/post")]
        public async Task<IActionResult> DeleteSchedule(Guid termId, Guid scheduleId)
        {
            var result = await _classScheduleService.DeleteClassSchedule(scheduleId);

            if (!result.Succeeded)
                return BadRequest(result.Message);

            return Ok();
        }

        /// <summary>
        /// Método para asignar un docente al horario de clases
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="scheduleId">Identificador del horario de clases</param>
        /// <param name="teacherId">Identificador del docente</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("secciones/horariosclase/asignar-docente/post")]
        public async Task<IActionResult> AssignTeacherSchedule(Guid termId, Guid scheduleId, string teacherId)
        {
            var teacher = (await _userService.Get(teacherId)).RawFullName;
            var t_dedication = await _teacherService.GetWithTeacherDedication(teacherId);
            if (t_dedication == null) return BadRequest($"El docente {teacher} no tiene una dedicación asignada, para poder continuar asigne una.");

            var schedule = await _classScheduleService.Get(scheduleId);

            var allowTeacherTimeCrossing = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TeacherManagement.ALLOW_TEACHER_TIME_CROSSING));

            if (!allowTeacherTimeCrossing)
            {
                var conflictedClass = await _teacherScheduleService.GetConflictedClass(teacherId, schedule.WeekDay, schedule.StartTime, schedule.EndTime, termId);
                if (conflictedClass != null)
                    return BadRequest(
                        $"El docente {teacher} está ocupado en ese rango de horas por una clase de la sección {conflictedClass.ClassSchedule.Section.Code} del curso {conflictedClass.ClassSchedule.Section.CourseTerm.Course.FullName}.");
            }

            var hasTeacherSchedule = await _context.TeacherSchedules.AnyAsync(x => x.TeacherId == teacherId && x.ClassScheduleId == schedule.Id);
            if (hasTeacherSchedule)
                return BadRequest("El docente ya ha sido asignado al horario seleccionado.");

            await _teacherScheduleService.Insert(new TeacherSchedule
            {
                TeacherId = teacherId,
                ClassScheduleId = schedule.Id
            });

            return Ok();
        }

        /// <summary>
        /// Método para remover al docente del horario de clases
        /// </summary>
        /// <param name="termId">Identficiador del periodo académico</param>
        /// <param name="scheduleId">Identificador del horario de clases</param>
        /// <param name="teacherId">Identificador del docente</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("secciones/horariosclase/remover-docente/post")]
        public async Task<IActionResult> RemoveTeacherSchedule(Guid termId, Guid scheduleId, string teacherId)
        {
            var teacherSchedule = await _context.TeacherSchedules.Where(x => x.TeacherId == teacherId && x.ClassScheduleId == scheduleId).FirstOrDefaultAsync();
            if (teacherSchedule is null)
                return BadRequest("El docente no se encuentra asignado a este horario.");

            await _teacherScheduleService.Delete(teacherSchedule);
            return Ok();
        }

        #endregion

        #region Carga no Lectiva

        [HttpGet("profesor/{teacherId}/carga-no-lectiva")]
        public async Task<IActionResult> GetNonTeachingLoadDatatable(Guid? termId, string teacherId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _nonTeachingLoadService.GetNonTeachingLoadByTeacher(parameters, teacherId, termId);
            return Ok(result);
        }

        [HttpPost("profesores/{teacherId}/carga-no-lectiva/crear")]
        public async Task<IActionResult> CreateNonTeachingLoad(NonTeachingLoadViewModel model)
        {
            var term = await _termService.Get(model.TermId);

            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No se puede cambiar la carga no lectiva de un periodo finalizado.");

            if (term is null)
                return BadRequest("No se encontró un periodo activo");

            var teachingLoadType = await _teachingLoadTypeService.Get(model.TeachingLoadTypeId);

            if (!teachingLoadType.Enabled)
                return BadRequest("El tipo de carga no se encuentra habilitado para el periodo actual.");

            if (await _teacherAcademicChargeService.HasAcademicChargeValidated(term.Id, model.TeacherId))
                return BadRequest("Su carga académica ya ha sido validada. Por lo tanto no se pueden hacer mas cambios.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var eStartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate);
            var eEndDate = ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);
            if (eStartDate > eEndDate)
                return BadRequest("El rango de fechas especificado no es válido.");

            var nonTeachingLoad = new NonTeachingLoad
            {
                TeacherId = model.TeacherId,
                Name = model.Name,
                Location = model.Location,
                Resolution = model.Resolution,
                TermId = term.Id,
                Minutes = model.Minutes,
                TeachingLoadTypeId = model.TeachingLoadTypeId,
                TeachingLoadSubTypeId = model.TeachingLoadSubtypeId,
                StartDate = eStartDate,
                EndDate = eEndDate
            };


            if (model.TeachingLoadSubtypeId.HasValue)
            {
                var teachingLoadSubType = await _teachingLoadSubTypeService.Get(model.TeachingLoadSubtypeId.Value);

                if (teachingLoadSubType.FixedTime)
                {
                    nonTeachingLoad.Minutes = teachingLoadSubType.MaxHours * 60;
                }
            }


            if (model.RelatedCourseId.HasValue)
            {
                nonTeachingLoad.RelatedCourseId = model.RelatedCourseId;
            }

            await _nonTeachingLoadService.Insert(nonTeachingLoad);
            return Ok();
        }

        [HttpPost("profesores/{teacherId}/carga-no-lectiva/editar")]
        public async Task<IActionResult> UpdateNonTeachingLoad(NonTeachingLoadViewModel model)
        {
            var term = await _termService.Get(model.TermId);

            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No se puede cambiar la carga no lectiva de un periodo finalizado.");

            if (await _teacherAcademicChargeService.HasAcademicChargeValidated(term.Id, model.TeacherId))
                return BadRequest("Su carga académica ya ha sido validada. Por lo tanto no se pueden hacer mas cambios.");

            var eStartDate = ConvertHelpers.DatepickerToUtcDateTime(model.StartDate);
            var eEndDate = ConvertHelpers.DatepickerToUtcDateTime(model.EndDate);
            if (eStartDate > eEndDate)
                return BadRequest("El rango de fechas especificado no es válido.");

            var nonTeachingLoad = await _nonTeachingLoadService.Get(model.Id.Value);

            var currentMinutes = await _nonTeachingLoadScheduleService.GetCurrentMinutesByNonteachingLoadId(model.Id.Value);

            nonTeachingLoad.Name = model.Name;
            nonTeachingLoad.Location = model.Location;
            nonTeachingLoad.Resolution = model.Resolution;
            nonTeachingLoad.Minutes = model.Minutes;
            nonTeachingLoad.TeachingLoadTypeId = model.TeachingLoadTypeId;
            nonTeachingLoad.StartDate = eStartDate;
            nonTeachingLoad.EndDate = eEndDate;
            nonTeachingLoad.TeachingLoadSubTypeId = model.TeachingLoadSubtypeId;
            nonTeachingLoad.RelatedCourseId = model.RelatedCourseId;

            if (model.TeachingLoadSubtypeId.HasValue)
            {
                var teachingLoadSubType = await _teachingLoadSubTypeService.Get(model.TeachingLoadSubtypeId.Value);

                if (teachingLoadSubType.FixedTime)
                {
                    nonTeachingLoad.Minutes = teachingLoadSubType.MaxHours * 60;
                }
            }

            if (currentMinutes > nonTeachingLoad.Minutes)
                return BadRequest($"Actualmente el horario tiene asignado {currentMinutes} minutos, debe modificar el horario para poder asignar menos.");

            await _nonTeachingLoadService.Update(nonTeachingLoad);
            return Ok();
        }

        [HttpPost("profesores/{teacherId}/carga-no-lectiva/eliminar")]
        public async Task<IActionResult> DeleteNonTeacingLoad(string teacherId, Guid id, Guid termId)
        {
            try
            {
                var term = await _termService.Get(termId);

                if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                    return BadRequest("No se puede cambiar la carga no lectiva de un periodo finalizado.");

                if (await _teacherAcademicChargeService.HasAcademicChargeValidated(term.Id, teacherId))
                    return BadRequest("Su carga académica ya ha sido validada. Por lo tanto no se pueden hacer mas cambios.");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);
                if (id == Guid.Empty)
                    return BadRequest($"No se encontró una carga no lectiva con el Id '{id}'");

                var entity = await _nonTeachingLoadService.Get(id);

                var activities = await _context.NonTeachingLoadActivities.Where(x => x.NonTeachingLoadId == entity.Id).AnyAsync();
                var deliverables = await _context.NonTeachingLoadDeliverables.Where(x => x.NonTeachingLoadId == entity.Id).AnyAsync();

                if (activities)
                    return BadRequest("La carga académica tiene actividades asociadas.");

                if (deliverables)
                    return BadRequest("La carga académica tiene entregables asociados.");

                await _nonTeachingLoadService.DeleteById(id);
                return Ok();
            }
            catch (Exception)
            {
                return BadRequest("La carga no lectiva tiene horarios asignados.");
            }
        }

        [HttpGet("profesores/{teacherId}/carga-no-lectiva/horario-datatable")]
        public async Task<IActionResult> GetNonTeachingLoadScheduleDatatable(Guid nonTeachginLoadId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _nonTeachingLoadScheduleService.GetNonTeachingLoadScheduleDatatable(parameters, nonTeachginLoadId);
            return Ok(result);
        }

        [HttpPost("profesores/{teacherId}/carga-no-lectiva/horario/agregar")]
        public async Task<IActionResult> CreateNonTeachingLoadSchedule(NonTeachingLoadScheduleViewModel model)
        {
            var term = await _termService.Get(model.TermId);

            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No se puede cambiar la carga no lectiva de un periodo finalizado.");

            var std = ConvertHelpers.TimepickerToUtcDateTime(model.StartTime);
            var etd = ConvertHelpers.TimepickerToUtcDateTime(model.EndTime);

            if (await _teacherAcademicChargeService.HasAcademicChargeValidated(term.Id, model.TeacherId))
                return BadRequest("Su carga académica ya ha sido validada. Por lo tanto no se pueden hacer mas cambios.");

            if (std >= etd)
                return BadRequest("Rango de tiempo no válido");

            var st = std.TimeOfDay;
            var et = etd.TimeOfDay;

            var hasConflict = await _nonTeachingLoadScheduleService.HasConflict(model.TeacherId, model.WeekDay, st, et);

            if (hasConflict.Item2)
                return BadRequest($"El rango de horas seleccionado está ocupado por la carga con denominación {hasConflict.Item1}.");

            var conflictedClass = await _teacherScheduleService.GetConflictedClass(model.TeacherId, model.WeekDay, st, et, term.Id);

            if (conflictedClass != null)
                return BadRequest(
                    $"Ese rango de horas está ocupado por una clase en la sección {conflictedClass.ClassSchedule.Section.Code} del curso {conflictedClass.ClassSchedule.Section.CourseTerm.Course.FullName}.");

            var minutesToAdd = et.ToLocalTimeSpanUtc().Subtract(st.ToLocalTimeSpanUtc()).TotalMinutes;
            var remainingMinutes = await _nonTeachingLoadScheduleService.GetRemainingMinutesByNonteachingLoadId(model.NonTeachingLoadId);

            if (remainingMinutes <= 0)
                return BadRequest("Ya no quedan minutos disponibles para asignar a la carga no lectiva");

            if (remainingMinutes < minutesToAdd)
                return BadRequest($"Quedan {remainingMinutes} minutos disponibles para asignar a la carga no lectiva.");

            var entity = new NonTeachingLoadSchedule
            {
                EndTime = et,
                StartTime = st,
                NonTeachingLoadId = model.NonTeachingLoadId,
                WeekDay = model.WeekDay
            };

            await _nonTeachingLoadScheduleService.Insert(entity);
            return Ok();
        }

        [HttpPost("profesores/{teacherId}/carga-no-lectiva/horario/editar")]
        public async Task<IActionResult> UpdateNonTeachingLoadSchedule(NonTeachingLoadScheduleViewModel model)
        {
            var term = await _termService.Get(model.TermId);

            if (await _teacherAcademicChargeService.HasAcademicChargeValidated(term.Id, model.TeacherId))
                return BadRequest("Su carga académica ya ha sido validada. Por lo tanto no se pueden hacer mas cambios.");

            var std = ConvertHelpers.TimepickerToUtcDateTime(model.StartTime);
            var etd = ConvertHelpers.TimepickerToUtcDateTime(model.EndTime);

            var entity = await _nonTeachingLoadScheduleService.Get(model.Id.Value);

            var st = std.TimeOfDay;
            var et = etd.TimeOfDay;

            if (std >= etd)
                return BadRequest("Rango de tiempo no válido");

            var hasConflict = await _nonTeachingLoadScheduleService.HasConflict(model.TeacherId, model.WeekDay, st, et, entity.Id);

            if (hasConflict.Item2)
                return BadRequest($"El rango de horas seleccionado está ocupado por la carga con denominación {hasConflict.Item1}.");

            var conflictedClass = await _teacherScheduleService.GetConflictedClass(model.TeacherId, model.WeekDay, st, et, term.Id);

            if (conflictedClass != null)
                return BadRequest(
                    $"Ese rango de horas está ocupado por una clase en la sección {conflictedClass.ClassSchedule.Section.Code} del curso {conflictedClass.ClassSchedule.Section.CourseTerm.Course.FullName}.");

            entity.EndTime = et;
            entity.StartTime = st;
            entity.WeekDay = model.WeekDay;
            await _nonTeachingLoadScheduleService.Update(entity);
            return Ok();
        }

        [HttpPost("profesores/{teacherId}/carga-no-lectiva/horario/eliminar")]
        public async Task<IActionResult> DeleteNonTeachingLoadSchedule(Guid id, string teacherId)
        {
            var entity = await _nonTeachingLoadScheduleService.Get(id);

            var teachingLoad = await _nonTeachingLoadService.Get(entity.NonTeachingLoadId);
            var term = await _termService.Get(teachingLoad.TermId.Value);

            if (await _teacherAcademicChargeService.HasAcademicChargeValidated(term.Id, teacherId))
                return BadRequest("Su carga académica ya ha sido validada. Por lo tanto no se pueden hacer mas cambios.");

            await _nonTeachingLoadScheduleService.Delete(entity);
            return Ok();
        }

        #endregion

        [HttpGet("get-carga-academica-extra")]
        public async Task<IActionResult> GetExtraTeachingLoad(string teacherId, Guid termId)
        {
            var entity = await _extraTeachingLoadService.GetExtraTeachingLoad(termId, teacherId);
            return Ok(entity);
        }

        [HttpPost("actualizar-horas-evaluacion-docente")]
        public async Task<IActionResult> UpdateExtraTeachingLoadEvaluationsHours(string teacherId, Guid termId, int evaluationHours)
        {
            var term = await _termService.Get(termId);

            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede modificar la carga académica para un periodo finalizado.");

            var entity = await _extraTeachingLoadService.GetExtraTeachingLoad(termId, teacherId);

            if (entity == null)
            {
                entity = new ExtraTeachingLoad
                {
                    TeacherId = teacherId,
                    TermId = termId,
                    EvaluationHours = evaluationHours
                };

                await _extraTeachingLoadService.Insert(entity);
            }
            else
            {
                entity.EvaluationHours = evaluationHours;
                await _extraTeachingLoadService.Update(entity);
            }

            return Ok();
        }

        [HttpPost("actualizar-horas-otras-actividades-academicas")]
        public async Task<IActionResult> UpdateExtraTeachingLoadOtherAcademicActivitiesHours(string teacherId, Guid termId, int otherAcademicActivities)
        {
            var term = await _termService.Get(termId);

            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede modificar la carga académica para un periodo finalizado.");

            var entity = await _extraTeachingLoadService.GetExtraTeachingLoad(termId, teacherId);

            if (entity == null)
            {
                entity = new ExtraTeachingLoad
                {
                    TeacherId = teacherId,
                    TermId = termId,
                    OtherAcademicActivities = otherAcademicActivities
                };

                await _extraTeachingLoadService.Insert(entity);
            }
            else
            {
                entity.OtherAcademicActivities = otherAcademicActivities;
                await _extraTeachingLoadService.Update(entity);
            }

            return Ok();
        }
    }
}
