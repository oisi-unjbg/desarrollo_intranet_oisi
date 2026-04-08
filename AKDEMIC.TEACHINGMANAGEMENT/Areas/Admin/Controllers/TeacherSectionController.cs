using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeacherSectionViewModel;

using System.Threading.Tasks;
using System.Linq;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.ENTITIES.Models;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.IO;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Hosting;
using DinkToPdf.Contracts;
using AKDEMIC.TEACHINGMANAGEMENT.Model;
using Microsoft.Extensions.Options;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + ","
        + ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + ","
        + ConstantHelpers.ROLES.CAREER_DIRECTOR + ","
        + ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY + ","
        + ConstantHelpers.ROLES.MANAGEMENT_SUPPORT + ","
        + ConstantHelpers.ROLES.ACADEMIC_SECRETARY + ","
        + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/secciones-profesores")]
    public class TeacherSectionController : BaseController
    {
        private readonly ICourseService _courseService;
        private readonly ISectionService _sectionService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly IClassScheduleService _classScheduleService;
        private readonly ITeacherScheduleService _teacherScheduleService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IConverter _converter;
        private readonly IStudentSectionService _studentSectionService;
        private readonly ICourseTermService _courseTermService;
        private readonly ITeacherService _teacherService;
        private readonly IUserService _userService;
        private readonly IClassroomService _classroomService;
        private readonly AkdemicContext _context;
        private readonly IHolidayService _holidayService;
        private readonly IClassService _classService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IClassStudentService _classStudentService;
        protected ReportSettings _reportSettings;

        public TeacherSectionController(ITermService termService, ICourseService courseService,
            ISectionService sectionService, ITeacherSectionService teacherSectionService,
            IClassScheduleService classScheduleService, ITeacherScheduleService teacherScheduleService,
            IDataTablesService dataTablesService,
            IWebHostEnvironment webHostEnvironment,
            IConverter converter,
            IStudentSectionService studentSectionService,
            ICourseTermService courseTermService,
            IConfigurationService configurationService,
            ITeacherService teacherService,
            IUserService userService,
            IClassroomService classroomService,
            AkdemicContext context,
            IHolidayService holidayService,
            IClassService classService,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            IClassStudentService classStudentService,
            IOptionsSnapshot<ReportSettings> reportSettings
            ) : base(termService, configurationService)
        {
            _courseService = courseService;
            _sectionService = sectionService;
            _teacherSectionService = teacherSectionService;
            _classScheduleService = classScheduleService;
            _teacherScheduleService = teacherScheduleService;
            _dataTablesService = dataTablesService;
            _webHostEnvironment = webHostEnvironment;
            _converter = converter;
            _studentSectionService = studentSectionService;
            _courseTermService = courseTermService;
            _teacherService = teacherService;
            _userService = userService;
            _classroomService = classroomService;
            _context = context;
            _holidayService = holidayService;
            _classService = classService;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
            _classStudentService = classStudentService;
            _reportSettings = reportSettings.Value;
        }

        /// <summary>
        /// Vista principal para configurar secciones, docentes y horarios.
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index()
            => View();

        /// <summary>
        /// Obtiene el listado de los ccursos
        /// </summary>
        /// <param name="tid">Identificador del periodo academico</param>
        /// <param name="acid">Identificador de la escuela profesional</param>
        /// <param name="acaprog">Identificador del programa académico</param>
        /// <param name="ayid">Ciclo</param>
        /// <param name="onlyWithSections">¿Solo aquellos cursos con secciones habilitadas?</param>
        /// <param name="keyName">Texto de busqueda</param>
        /// <param name="onlyWithOutCoordinator">¿Con coordinador asignado?</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <returns></returns>
        [HttpGet("cursos/get")]
        public async Task<IActionResult> GetCourses(Guid tid, Guid acid, Guid acaprog, byte? ayid, bool onlyWithSections, string keyName, bool onlyWithOutCoordinator, Guid? curriculumId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            return Ok(await _courseService.GetAllByTermAndAreaCareerAndAcademicYearAndPaginationParameters(sentParameters, tid, acid, acaprog, ayid, keyName, onlyWithSections, User, onlyWithOutCoordinator, curriculumId));
        }

        /// <summary>
        /// Reporte que contiene el listado de los cursos
        /// </summary>
        /// <param name="termId">Identificador del periodo academico</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="academicProgramId">Identificador del programa académico</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <param name="academicYear">Ciclo</param>
        /// <param name="onlyWithSections">¿Solo aquellos cursos con secciones habilitadas?</param>
        /// <param name="onlyWithOutCoordinator">¿Con coordinador asignado?</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("cursos/get-reporte/excel")]
        public async Task<IActionResult> GetReportExcelCourses(Guid termId, Guid? careerId, Guid? academicProgramId, Guid? curriculumId, byte? academicYear, bool? onlyWithSections, bool? onlyWithOutCoordinator)
        {
            var result = await _courseService.GetCourseTeacherExcel(User, termId, careerId, academicProgramId, curriculumId, academicYear, onlyWithSections, onlyWithOutCoordinator);
            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Curso");
            dt.Columns.Add("Tipo");
            dt.Columns.Add("Escuela");
            dt.Columns.Add("Créditos");
            dt.Columns.Add("Nª de Secciones");
            dt.Columns.Add("Coordinador");

            foreach (var item in result)
                dt.Rows.Add(item.CourseCode, item.Course, item.Type, item.Career, item.Credits, item.Sections, item.Coordinator);

            dt.AcceptChanges();

            var img = Path.Combine(_webHostEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Listado de Cursos.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Cursos", null);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }

        }

        /// <summary>
        /// Obtiene el listado de secciones
        /// </summary>
        /// <param name="cid">Identificador del curso</param>
        /// <param name="tid">Identificador del periodo academico</param>
        /// <returns>Retorna un 200</returns>
        [HttpGet("cursos/{cid}/secciones/get")]
        public async Task<IActionResult> GetSections(Guid cid, Guid tid)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            return Ok(await _sectionService.GetAllByCourseAndTermAndPaginationParameters(sentParameters, cid, tid));
        }

        /// <summary>
        /// Obtiene el detalle de la sección
        /// </summary>
        /// <param name="id">Identificador de la sección</param>
        /// <returns>Retorna un 200</returns>
        [HttpGet("cursos/{cid}/secciones/seccion/get")]
        public async Task<IActionResult> Get(Guid id)
        {
            var section = await _sectionService.GetWithCourseTermAndCourse(id);
            var teacherSections = await _teacherSectionService.GetAllBySection(section.Id);
            var result = new
            {
                courseId = section.CourseTerm.CourseId,
                code = section.Code,
                vacancies = section.Vacancies,
                id = section.Id,
                termId = section.CourseTerm.TermId,
                principalTeacher = teacherSections.Where(x => x.IsPrincipal)
                .Select(x => new
                {
                    userId = x.Teacher.User.Id,
                    fullName = x.Teacher.User.FullName
                }).ToList(),
                teacherSections = teacherSections.Where(x => !x.IsPrincipal).Select(x => new
                {
                    userId = x.Teacher.User.Id,
                    fullName = x.Teacher.User.FullName
                }).ToList()
            };

            return Ok(result);
        }

        /// <summary>
        /// Método para crear una sección
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la nueva sección</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("cursos/{cid}/secciones/crear")]
        public async Task<IActionResult> CreateSection(SectionViewModel model)
        {
            var term = await _termService.Get(model.TermId);

            if (term.Status.Equals(ConstantHelpers.TERM_STATES.FINISHED))
                return BadRequest("No puede crear una Sección para un Periodo Académico finalizado.");

            var courseTerm = await _courseTermService.GetFirstByCourseAndeTermId(model.CourseId, model.TermId);

            if (courseTerm == null) 
            {
                courseTerm = new CourseTerm
                {
                    CourseId = model.CourseId,
                    TermId = model.TermId
                };

                await _courseTermService.InsertAsync(courseTerm);
            }

            var sections = await _sectionService.GetAll(courseTermId: courseTerm.Id);

            if (sections.Any(y => y.Code.Equals(model.Code)))
                return BadRequest("Ya existe una Sección en el curso con el mismo código.");

            var entity = new Section
            {
                CourseTermId = courseTerm.Id,
                Code = model.Code,
                Vacancies = model.Vacancies
            };

            if (!User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR))
            {
                if (model.TeachersId.Any() && model.PrincipalTeacherId.Any())
                {
                    foreach (var teacher in model.PrincipalTeacherId)
                    {
                        if (model.TeachersId.Contains(teacher))
                        {
                            var principal = await _userService.Get(teacher);
                            return BadRequest($"El docente {principal.FullName} está siendo asignado 2 veces.");
                        }
                    }
                }

                if (model.PrincipalTeacherId.Any())
                    model.TeachersId.AddRange(model.PrincipalTeacherId);

                if (model.TeachersId != null)
                {
                    entity.TeacherSections = model.TeachersId.Select(x => new TeacherSection
                    {
                        TeacherId = x,
                        IsPrincipal = model.PrincipalTeacherId.Contains(x)
                    }).ToList();
                }
            }

            await _sectionService.InsertAsync(entity);

            return Ok();
        }

        /// <summary>
        /// Método para editar una sección
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados de la sección</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("cursos/{cid}/secciones/editar")]
        public async Task<IActionResult> EditSection(SectionViewModel model)
        {
            try
            {
                var section = await _sectionService.GetWithTeacherSectionsAndClassSchedules(model.SectionId.Value);
                var courseTerm = await _courseTermService.GetAsync(section.CourseTermId);
                var term = await _termService.Get(courseTerm.TermId);

                if (User.IsInRole(ConstantHelpers.ROLES.SUPERADMIN))
                {
                    if (section.TeacherSections.Any())
                    {
                        if (term.Status.Equals(ConstantHelpers.TERM_STATES.FINISHED))
                            return BadRequest("No puede editar una Sección de un Periodo Académico finalizado.");
                    }
                }
                else
                {
                    if (term.Status.Equals(ConstantHelpers.TERM_STATES.FINISHED))
                        return BadRequest("No puede editar una Sección de un Periodo Académico finalizado.");
                }

                var sections = await _sectionService.GetAll(courseTermId: courseTerm.Id);

                if (sections.Any(y => y.Code.Equals(model.Code) && y.Id != section.Id))
                    return BadRequest("Ya existe una Sección en el curso con el mismo código.");

                var enrolledStudents = await _studentSectionService.GetAllSectionStudentsWithUserBySectionId(model.SectionId.Value);

                if (enrolledStudents != null && enrolledStudents.Any())
                {
                    if (enrolledStudents.Count() > model.Vacancies)
                        return BadRequest("La cantidad de matriculados supera a las vacantes solicitadas.");
                }

                section.Code = model.Code;
                section.Vacancies = model.Vacancies;

                var teacherSectionExclued = await _context.TeacherSections.Where(x=>x.Section.CourseTermId == courseTerm.Id && x.SectionId != section.Id).ToListAsync();

                if (!User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR))
                {

                    if (model.TeachersId.Any() && model.PrincipalTeacherId.Any())
                    {
                        foreach (var teacher in model.PrincipalTeacherId)
                        {
                            if (model.TeachersId.Contains(teacher))
                            {
                                var principal = await _userService.Get(teacher);
                                return BadRequest($"El docente {principal.FullName} está siendo asignado 2 veces.");
                            }
                        }
                    }

                    if (model.PrincipalTeacherId.Any())
                        model.TeachersId.AddRange(model.PrincipalTeacherId);


                    if (model.TeachersId != null && model.TeachersId.Any())
                    {
                        if (section.TeacherSections != null)
                        {
                            var deletedTeachers = section.TeacherSections.Where(x => !model.TeachersId.Contains(x.TeacherId)).ToList();

                            var deletedTeachersWithSchedules = deletedTeachers
                            .Where(x =>  x.Section.ClassSchedules.Any(cs =>
                                            cs.TeacherSchedules.Any(ts => ts.TeacherId == x.TeacherId))).Select(x => x.Teacher);

                            if (deletedTeachersWithSchedules.Any())
                            {
                                return BadRequest(
                                $@"No puede eliminar {(deletedTeachersWithSchedules.Count() > 1 ? "a los profesores" : "al profesor")}: 
                                  {string.Join(", ", deletedTeachersWithSchedules.Select(x => x.User.FullName))} Ya que 
                                  {(deletedTeachers.Count() > 1 ? "tienen" : "tiene")} un horario asignado en la sección, 
                                    por favor elimine los horarios pertinentes y vuelva a realizar el cambio.");
                            }

                            if(!teacherSectionExclued.Any(y=>y.TeacherId == courseTerm.CoordinatorId) && deletedTeachers.Any(y=>y.TeacherId == courseTerm.CoordinatorId))
                            {
                                var deletedTeacher = deletedTeachers.Where(y => y.TeacherId == courseTerm.CoordinatorId).FirstOrDefault();
                                return BadRequest($"No se puede eliminar al docente {deletedTeacher.Teacher.User.FullName} ya que se encuentra asignado como coordinador.");
                            }

                            await _teacherSectionService.DeleteRangeAsync(section.TeacherSections);
                        }

                        var insertTeacherSection = model.TeachersId.Select(x =>
                            new TeacherSection { TeacherId = x, SectionId = section.Id, IsPrincipal = model.PrincipalTeacherId.Contains(x) })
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

                return Ok();
            }
            catch (Exception)
            {
                return BadRequest("No se puede eliminar la sección porque tiene informacion relacionada.");
            }

        }

        /// <summary>
        /// Método para eliminar una sección
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="sectionId">Identificador de la sección</param>
        /// <returns></returns>
        [HttpPost("cursos/{cid}/secciones/eliminar")]
        public async Task<IActionResult> DeleteSection(Guid termId, Guid sectionId)
        {
            var termm = await _termService.Get(termId);

            if (termm.Status.Equals(ConstantHelpers.TERM_STATES.FINISHED))
                return BadRequest("No puede eliminar una Sección para un Periodo Académico finalizado.");

            var hasStudents = await _studentSectionService.GetAllSectionStudentsWithUserBySectionId(sectionId);

            if (hasStudents != null && hasStudents.Any())
                return BadRequest("No se puede eliminar una sección con estudiantes matriculados.");

            var classSChedulesId = await _context.ClassSchedules.Where(x => x.SectionId == sectionId).Select(x => x.Id).ToListAsync();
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

            var teacherSections = await _context.TeacherSections.Where(x => x.SectionId == sectionId).ToListAsync();
            var classSchedules = await _context.ClassSchedules.Where(x => x.SectionId == sectionId).ToListAsync();

            if (teacherSections.Any())
                return BadRequest("Se encontraron docentes asignados a la sección");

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

            var section = await _sectionService.Get(sectionId);
            await _sectionService.DeleteAsync(section);
            await _context.SaveChangesAsync();

            return Ok();
        }

        /// <summary>
        /// Obtiene el listado de los horarios de una sección
        /// </summary>
        /// <param name="cid">Identificador del curso</param>
        /// <param name="sid">Identificador de la sección</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("cursos/{cid}/secciones/{sid}/horarios/get")]
        public async Task<IActionResult> GetClassSchedules(Guid cid, Guid sid)
        {
            var result = await _classScheduleService.GetAllBySection(sid);
            return Ok(new { data = result });
        }

        /// <summary>
        /// Método para crear un horario
        /// </summary>
        /// <param name="model">Objeto que contiene los datos para crear un horario</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("cursos/{cid}/secciones/{sid}/horarios/crear")]
        public async Task<IActionResult> CreateClassSchedule(ClassScheduleViewModel model)
        {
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
        /// Obtiene los detalles del horario
        /// </summary>
        /// <param name="classScheduleId">Identificador del horario</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("cursos/{cid}/secciones/{sid}/horarios/horario/get")]
        public async Task<IActionResult> GetClassSchedule(Guid classScheduleId)
        {
            var result = await _classScheduleService.GetAsModelB(classScheduleId);
            return Ok(result);
        }

        /// <summary>
        /// Método para editar un horario
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados del horario</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("cursos/{cid}/secciones/{sid}/horarios/editar")]
        public async Task<IActionResult> EditClassSchedule(ClassScheduleViewModel model)
        {
            var std = ConvertHelpers.TimepickerToUtcTimeSpan(model.StartTime);
            var etd = ConvertHelpers.TimepickerToUtcTimeSpan(model.EndTime);

            var template = new REPOSITORY.Repositories.Intranet.Templates.ClassSchedule.ValidateClassScheduleTemplate
            {
                Id = model.ClassScheduleId,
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

            var result = await _classScheduleService.EditClassSchedule(template);

            if (!result.Succeeded)
                return BadRequest(result.Message);

            return Ok();
        }

        /// <summary>
        /// Método para eliminar un horario
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="classScheduleId">Identificador del horario</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("cursos/{cid}/secciones/{sid}/horarios/eliminar")]
        public async Task<IActionResult> DeleteClassSchedule(Guid termId, Guid classScheduleId)
        {
            var result = await _classScheduleService.DeleteClassSchedule(classScheduleId);

            if (!result.Succeeded)
                return BadRequest(result.Message);

            return Ok();
        }

        /// <summary>
        /// Obtiene el listado de alumnos matriculado en una sección
        /// </summary>
        /// <param name="sectionId">Identificador de la sección</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("reporte-alumnos-seccion")]
        public async Task<IActionResult> StudentsSectionReport(Guid sectionId)
        {
            var data = await _sectionService.GetSpecificSectionDate(sectionId);
            var students = await _studentSectionService.GetAllBySectionIdWithIncludes(sectionId);
            var result = students.Select(x => new Tuple<string, string, string>(x.Student.User.UserName, x.Student.User.FullName, ConstantHelpers.STUDENT_SECTION_STATES.VALUES[x.Status])).ToList();
            var course = await _courseService.GetCourseBySectionId(sectionId);
            return View(new Tuple<string, int, string[], List<Tuple<string, string,string>>, string>(data.Item1, data.Item2, data.Item3, result, course?.FullName));
        }

        /// <summary>
        /// Obtiene los datos de los docentes asignados a una sección
        /// </summary>
        /// <param name="sid">Identificador de la sección</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("cursos/{cid}/secciones/{sid}/profesores/get")]
        public async Task<IActionResult> GetTeacherSections(Guid sid)
        {
            var result = await _teacherSectionService.GetAllBySection(sid);
            return Ok(new { data = result });
        }

        /// <summary>
        /// Método para asignar un docente a una sección
        /// </summary>
        /// <param name="teacherId">Identificador del docente</param>
        /// <param name="sid">identificador de la sección</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("cursos/{cid}/secciones/{sid}/profesores/crear/post")]
        public async Task<IActionResult> CreateTeacherSection(string teacherId, Guid sid)
        {
            if (!string.IsNullOrEmpty(teacherId))
                return BadRequest($"No se pudo encontrar un profesor con el ID {teacherId}");
            var teacherSection = new TeacherSection
            {
                SectionId = sid,
                TeacherId = teacherId,
                IsPrincipal = false,
            };
            await _teacherSectionService.Insert(teacherSection);
            return Ok();
        }

        /// <summary>
        /// Método para actualizar al docente principal
        /// </summary>
        /// <param name="teacherSectionId">Identificador docente - sección</param>
        /// <param name="sid">Identificador de la sección</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("cursos/{cid}/secciones/{sid}/profesores/actualizar/post")]
        public async Task<IActionResult> UpdateMainTeacher(Guid teacherSectionId, Guid sid)
        {
            if (teacherSectionId != Guid.Empty)
                return BadRequest(
                    $"No se pudo encontrar un objeto de clase profesor-sección con el ID {teacherSectionId}");
            await _teacherSectionService.UpdateMainTeacher(teacherSectionId, sid);
            return Ok();
        }

        /// <summary>
        /// Método para eliminar un docente asignado a una sección
        /// </summary>
        /// <param name="teacherSectionId">Identificador de sección-docente</param>
        /// <param name="sid">Identificador de la sección</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("cursos/{cid}/secciones/{sid}/profesores/eliminar/post")]
        public async Task<IActionResult> DeleteTeacherSection(Guid teacherSectionId, Guid sid)
        {
            if (teacherSectionId != Guid.Empty)
                return BadRequest($"No se pudo encontrar un objeto de clase profesor-sección con el ID {teacherSectionId}");
            await _teacherSectionService.DeleteById(teacherSectionId);
            return Ok();
        }

        /// <summary>
        /// Método para obtener los horarios asignados al docente
        /// </summary>
        /// <param name="csid">Identificador del horario</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpGet("cursos/{cid}/secciones/{sid}/horarios/{csid}/profesores/get")]
        public async Task<IActionResult> GetTeacherSchedules(Guid csid)
        {
            var result = await _teacherScheduleService.GetAllByClassSchedule(csid);
            return Ok(new { data = result });
        }

        /// <summary>
        /// Método para asignar un horario al docente
        /// </summary>
        /// <param name="teacherId">Identificador del docente</param>
        /// <param name="csid">Identificador del horario</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("cursos/{cid}/secciones/{sid}/horarios/{csid}/profesores/crear/post")]
        public async Task<IActionResult> CreateTeacherSchedule(string teacherId, Guid csid)
        {
            if (!string.IsNullOrEmpty(teacherId))
                return BadRequest($"No se pudo encontrar un profesor con el ID {teacherId}");
            var teacherSchedule = new TeacherSchedule
            {
                ClassScheduleId = csid,
                TeacherId = teacherId
            };
            await _teacherScheduleService.Insert(teacherSchedule);
            return Ok();
        }

        /// <summary>
        /// Método para eliminar al docente del horario
        /// </summary>
        /// <param name="teacherScheduleId">Identificador del docente-horario</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("cursos/{cid}/secciones/{sid}/horarios/{csid}/profesores/eliminar/post")]
        public async Task<IActionResult> DeleteTeacherSchedule(Guid teacherScheduleId)
        {
            if (teacherScheduleId != Guid.Empty)
                return BadRequest(
                    $"No se pudo encontrar un objeto de clase profesor-horario con el ID {teacherScheduleId}");
            await _teacherScheduleService.DeleteById(teacherScheduleId);
            return Ok();
        }

        /// <summary>
        /// Obtiene el listado de docentes de un curso
        /// </summary>
        /// <param name="cid">Identificador del curso</param>
        /// <param name="tid">Identificador del periodo académico</param>
        /// <returns></returns>
        [HttpGet("cursos/{cid}/periodo/{tid}/docentes")]
        public async Task<IActionResult> GetTeachersSectionsBySection(Guid cid, Guid tid)
        {
            var result = await _teacherSectionService.GetAllAsSelect2ClientSide2(cid, tid);
            return Ok(result);
        }

        /// <summary>
        /// Método para asignar al docente coordinador
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del coordinador y del curso</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("cursos/{cid}/secciones/asignar-docente")]
        public async Task<IActionResult> GetTeachersSectionsBySection(CoordinatorViewModel model)
        {
            var courseTerm = await _courseTermService.GetByFilters(model.CourseId, model.TermId);
            if (courseTerm is null)
                return BadRequest("Para poder asignar un docente coordinador. Es necesario crear secciones.");

            courseTerm.CoordinatorId = model.TeacherCoordinatorId;
            await _courseTermService.UpdateAsync(courseTerm);
            return Ok();
        }

        /// <summary>
        /// Exporta la carga horaria de los docentes en base a los siguientes parámetros
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="academicProgramId">Identificador del programa académico</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <param name="academicYear">Ciclo</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("exportar-carga-horaria-pdf")]
        public async Task<IActionResult> GetCourseSectionScheduleLoad(Guid termId, Guid? careerId, Guid? academicProgramId, Guid? curriculumId, int? academicYear)
        {
            var result = await _courseService.GetCourseSectionsScheduleLoad(termId, careerId, academicProgramId, curriculumId, academicYear);
            var model = new CourseScheduleLoadPDfViewModel();
            var auxterm = await _termService.Get(termId);

            model.HeaderText = _reportSettings.GetCourseSectionScheduleLoadHeaderText;

            model.Term = auxterm.Name;
            model.Img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");
            model.Curriculums = result.GroupBy(x=>x.CurriculumId)
                .Select(x => new Curriculums
                {
                    Code = x.Select(y=>y.Curriculum).FirstOrDefault(),
                    Courses = x.Select(y=> new CourseScheduleLoadViewModel
                    {
                        AcademicYearNumber = y.AcademicYearNumber,
                        AcademicYear = y.AcademicYear,
                        Course = y.Course,
                        CourseCode = y.CourseCode,
                        EnrolledStudents = y.EnrolledStudents,
                        Section = y.Section,
                        SeminarHours = y.AssignedSeminarHours,
                        TheoreticalHours = y.AssignedTheoreticalHours,
                        PracticalHours = y.AssignedPracticalHours,
                        VirtualHours = y.AssignedVirtualHours,
                        Schedules = y.Details.Select(z => new CourseScheduleLoadDetailViewModel
                        {
                            EndTime = z.EndTime,
                            ScheduleFormat = z.ScheduleFormat,
                            StartTime = z.StartTime,
                            WeekDay = z.WeekDay
                        })
                        .ToList(),
                    })
                    .OrderBy(x=>x.AcademicYearNumber)
                    .ToList()
                })
                .ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"DISTRIBUCIÓN HORARIA POR PERIODO ACADÉMICO"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/TeacherSection/CourseSectionScheduleLoadPDF.cshtml", model);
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


        #region --- HELPERS ---


        /// <summary>
        /// Método para obtener el valor de la configuración
        /// </summary>
        /// <param name="key">Identificador</param>
        /// <returns>Retorna el valor como string</returns>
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
        /// Método para obtener el valor de la configuración
        /// </summary>
        /// <param name="key">Identificador</param>
        /// <returns>Retorna el valor como int</returns>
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
    }
}
