using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Templates.AcademicYearCourse;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using static AKDEMIC.CORE.Structs.Select2Structs;

namespace AKDEMIC.TEACHINGMANAGEMENT.Controllers
{
    [Authorize]
    public class JsonController : BaseController
    {
        private readonly IRoleService _roleService;
        private readonly IAreaService _areaService;
        private readonly IUserService _userService;
        private readonly ISurveyService _surveyService;
        private readonly ICourseService _courseService;
        private readonly IFacultyService _facultyService;
        private readonly ITeacherService _teacherService;
        private readonly ISelect2Service _select2Service;
        private readonly AkdemicContext _akdemicContext;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly ISectionService _sectionService;
        private readonly ICompetencieService _competencieService;
        private readonly ITeachingLoadSubTypeService _teachingLoadSubTypeService;
        private readonly ICourseTypeService _courseTypeService;
        private readonly IWorkerLaborCategoryService _workerLaborCategoryService;
        private readonly IEvaluationTypeService _evaluationTypeService;
        private readonly ICampusService _campusService;
        private readonly IWorkerLaborRegimeService _workerLaborRegimeService;
        private readonly ITeacherDedicationService _teacherDedicationService;
        private readonly IWorkerLaborConditionService _workerLaborConditionService;
        private readonly IAcademicDepartmentService _academicDepartmentService;
        private readonly ISyllabusRequestService _syllabusRequestService;
        private readonly IPerformanceEvaluationCriterionService _performanceEvaluationCriterionService;
        private readonly IConceptService _conceptService;
        private readonly IClassroomService _classroomService;
        private readonly ICourseUnitService _courseUnitService;
        private readonly ICurriculumService _curriculumService;
        private readonly ISectionCodeService _sectionCodeService;
        private readonly ISectionGroupService _sectionGroupService;
        private readonly IUnitActivityService _unitActivityService;
        private readonly IUnitResourceService _unitResourceService;
        private readonly IConfigurationService _configurationService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly ICourseComponentService _courseComponentService;
        private readonly IAcademicProgramService _academicProgramService;
        private readonly ITeachingLoadTypeService _teachingLoadTypeService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly ICourseCertificateService _courseCertificateService;

        public JsonController(UserManager<ApplicationUser> userManager, ICourseComponentService courseComponentService, IRoleService roleService,
            ISurveyService surveyService, IFacultyService facultyService, ICareerService careerService, ICourseService courseService,
            ITermService termService, ITeacherService teacherService, IAcademicProgramService academicProgramService, IAreaService areaService,
            IAcademicYearCourseService academicYearCourseService, IClassroomService classroomService, ICourseUnitService courseUnitService,
            IUnitActivityService unitActivityService, IUnitResourceService unitResourceService, ITeacherSectionService teacherSectionService,
            ITeachingLoadTypeService teachingLoadTypeService, ICurriculumService curriculumService, ISectionCodeService sectionCodeService,
            IUserService userService, ISelect2Service select2Service, AkdemicContext akdemicContext,
            IOptions<CloudStorageCredentials> storageCredentials,
            ISectionService sectionService,
            ICompetencieService competencieService,
            ITeachingLoadSubTypeService teachingLoadSubTypeService,
            ICourseTypeService courseTypeService,
            IWorkerLaborCategoryService workerLaborCategoryService,
            IEvaluationTypeService evaluationTypeService,
            ICampusService campusService,
            IWorkerLaborRegimeService workerLaborRegimeService,
            ITeacherDedicationService teacherDedicationService,
            IWorkerLaborConditionService workerLaborConditionService,
            IAcademicDepartmentService academicDepartmentService,
            ISyllabusRequestService syllabusRequestService,
            IPerformanceEvaluationCriterionService performanceEvaluationCriterionService,
            IConceptService conceptService, ICourseCertificateService courseCertificateService,
            ISectionGroupService sectionGroupService, IConfigurationService configurationService) : base(userManager, termService, careerService)
        {
            _roleService = roleService;
            _areaService = areaService;
            _userService = userService;
            _surveyService = surveyService;
            _courseService = courseService;
            _facultyService = facultyService;
            _teacherService = teacherService;
            _select2Service = select2Service;
            _akdemicContext = akdemicContext;
            _storageCredentials = storageCredentials;
            _sectionService = sectionService;
            _competencieService = competencieService;
            _teachingLoadSubTypeService = teachingLoadSubTypeService;
            _courseTypeService = courseTypeService;
            _workerLaborCategoryService = workerLaborCategoryService;
            _evaluationTypeService = evaluationTypeService;
            _campusService = campusService;
            _workerLaborRegimeService = workerLaborRegimeService;
            _teacherDedicationService = teacherDedicationService;
            _workerLaborConditionService = workerLaborConditionService;
            _academicDepartmentService = academicDepartmentService;
            _syllabusRequestService = syllabusRequestService;
            _performanceEvaluationCriterionService = performanceEvaluationCriterionService;
            _conceptService = conceptService;
            _classroomService = classroomService;
            _courseUnitService = courseUnitService;
            _curriculumService = curriculumService;
            _sectionCodeService = sectionCodeService;
            _sectionGroupService = sectionGroupService;
            _unitActivityService = unitActivityService;
            _unitResourceService = unitResourceService;
            _configurationService = configurationService;
            _teacherSectionService = teacherSectionService;
            _courseComponentService = courseComponentService;
            _academicProgramService = academicProgramService;
            _teachingLoadTypeService = teachingLoadTypeService;
            _academicYearCourseService = academicYearCourseService;
            _courseCertificateService = courseCertificateService;
        }

        /// <summary>
        /// Método para obtener los conceptos
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("conceptos/get")]
        public async Task<IActionResult> GetConcepts()
        {
            var result = await _conceptService.GetConceptsJson(null);
            return Ok(result);
        }

        /// <summary>
        /// Método para obtener el equivalente a una hora pedagogica en base a la configuración del sistema
        /// </summary>
        /// <returns>Retorna un 200</returns>
        [HttpGet("get-horas-pedagogicas")]
        public async Task<IActionResult> GetPedagogicalHourTime()
        {
            Configuration result = await _configurationService.GetByKey(ConstantHelpers.Configuration.Enrollment.PEDAGOGICAL_HOUR_TIME);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los sub-grupos asignados a una sección
        /// </summary>
        /// <param name="sectionId">Identificador de la sección</param>
        /// <returns>Retorna un Ok</returns>    
        [HttpGet("secciones-grupos-por-seccion/get")]
        public async Task<IActionResult> GetSectionGroupBySectionId(Guid sectionId)
        {
            IEnumerable<Result> result = await _sectionGroupService.GetSectionGroupBySectionSelect2lientSide(sectionId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene las secciones creadas en base a los siguientes parámetros
        /// </summary>
        /// <param name="courseId">Identificador del curso</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="withDirectedCourses">¿Incluir cursos digiridos?</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("secciones-codigo-creadas")]
        public async Task<IActionResult> GetCodeSectionByCourseAndTermId(Guid courseId, Guid termId, bool withDirectedCourses)
        {
            object result = await _sectionService.GetJsonByCourseAndTermId(courseId, termId, withDirectedCourses);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los detalles del curso
        /// </summary>
        /// <param name="courseId">Identificador del curso</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("curso-detalle")]
        public async Task<IActionResult> GetCourseDetail(Guid courseId)
        {
            var course = await _courseService.GetAsync(courseId);
            var result = new
            {
                course.Id,
                course.Name,
                course.TotalHours,
                course.VirtualHours,
                course.TheoreticalHours,
                course.Credits,
                course.PracticalHours,
                course.SeminarHours,
                course.EffectiveHours,
                course.Code,
                course.ShortCode
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de codigos para la creación de sub-grupos
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("secciones-grupos/get")]
        public async Task<IActionResult> GetSectionGroups() => Ok(await _sectionGroupService.GetSectionGroupsSelect2ClientSide());

        /// <summary>
        /// Obtiene el listado de ciclos en números romanos
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("ciclos-romanos/get")]
        public IActionResult GetAcademicYearRoman()
        {
            var result = ConstantHelpers.ACADEMIC_YEAR.ROMAN_NUMERALS.Where(x => x.Key > 0).Select(x => new
            {
                id = x.Key,
                text = x.Value
            }).ToList();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de usuarios adminsitrativos
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("administrativos")]
        public async Task<IActionResult> GetOnlyAdministratives()
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Restart();

            object result = await _userService.GetOnlyAdministrative(_select2Service.GetRequestParameters(), _select2Service.GetSearchTerm());
            return Ok(result);
        }

        [HttpGet("usuarios/get-select")]
        public async Task<IActionResult> GetUsers()
        {
            var parameters = _select2Service.GetRequestParameters();
            object result = await _userService.GetUsersSelect2(parameters, parameters.SearchTerm);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de codigos para la creación de secciones
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("secciones-codigo")]
        public async Task<IActionResult> GetCodeSections() => Ok(await _sectionCodeService.GetFakeSelect2());

        /// <summary>
        /// Obtienes el listado de componentes por curso
        /// </summary>
        /// <param name="validate">¿Validado?</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("componentes-por-curso")]
        public async Task<IActionResult> GetCourseComponents(bool validate) => Ok(await _courseComponentService.GetAllAsSelect2ClientSide(validate));

        /// <summary>
        /// Obtiene el listado de los roles creados
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("roles/get")]
        public async Task<IActionResult> GetRoles()
        {
            object result = await _roleService.GetAllAsSelect2ClientSide();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de programas académicos
        /// </summary>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <param name="academicProgramId">Identificador del programa académico</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("programas-academico/get")]
        public async Task<IActionResult> GetAcademicPrograms(Guid curriculumId, Guid? academicProgramId)
        {
            List<AcademicProgramByCurriculumTemplate> result = await _academicYearCourseService.GetAcademicProgramByCurriculum(curriculumId, academicProgramId);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de encuestas de una sección
        /// </summary>
        /// <param name="sectionId">Identificador de la sección</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("encuestas/{sectionId}/get")]
        public async Task<IActionResult> GetEncuestasOnSection(Guid sectionId)
        {
            object result = await _surveyService.GetAllAsSelect2CliendSide(sectionId);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de facultades en base al rol del usuario logueado
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("facultades/v3/get")]
        public async Task<IActionResult> GetFaculties(string q)
        {
            return Ok(new { items = await _facultyService.GetFacultiesJson(q, User) });
        }

        /// <summary>
        /// Obtiene el listado de facultades
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("facultades/get")]
        public async Task<IActionResult> GetFaculties()
        {
            object result = await _facultyService.GetAllAsSelect2ClientSide2();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de facultades
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("facultades/v2/get")]
        public async Task<IActionResult> GetFacultiesAll()
        {
            object result = await _facultyService.GetAllAsSelect2ClientSide2(true);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de las escuelas profesionales
        /// </summary>
        /// <param name="id">Identificador de la facultad</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("facultades/{id}/carreras/v2/get")]
        public async Task<IActionResult> GetFacultyCareersAll(Guid id)
        {
            object result = await _careerService.GetAllAsSelect2ClientSide(id, true);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de las escuelas profesionales en base a los roles del usuario logueado
        /// </summary>
        /// <param name="includeTitle">¿Incluye titlo?</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("solo-carreras/v2/get")]
        public async Task<IActionResult> GetFacultyCareersAll(bool includeTitle = true)
        {
            object result = await _careerService.GetAllAsSelect2ClientSide(includeTitle: includeTitle, user: User);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de las escuelas profesionales en base a los roles del usuario logueado
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("carreras/get")]
        public async Task<IActionResult> GetAllCareers()
        {
            if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_SECRETARY))
            {
                ApplicationUser user = await _userService.GetUserByClaim(User);
                object result = await _careerService.GetAllAsSelect2ClientSide(null, false, null, user.Id);
                return Ok(new { items = result });
            }
            else if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_COORDINATOR))
            {
                object result = await _careerService.GetCareersJson(null, User);
                return Ok(new { items = result });
            }
            else
            {
                object result = await _careerService.GetAllAsSelect2ClientSide();
                return Ok(new { items = result });
            }
        }

        /// <summary>
        /// Obtiene la lista de las escuelas profesionales server-side en base a los roles del usuario logueado
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("carreras/get/v2")]
        public async Task<IActionResult> GetAllCareersV2()
        {
            var parameter = _select2Service.GetRequestParameters();
            var result = await _careerService.GetCareerSelect2(parameter, parameter.SearchTerm, null, User);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de las escuelas profesionales server-side
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("carreras/get/v3")]
        public async Task<IActionResult> GetAllCareersV3()
        {
            var parameter = _select2Service.GetRequestParameters();
            var result = await _careerService.GetCareerSelect2(parameter, parameter.SearchTerm, null);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de los estados de los alunos
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("alumno/tipos/v2/get")]
        public IActionResult GetStudentTypesAll(Guid id)
        {
            Dictionary<int, string> dic = ConstantHelpers.Student.States.VALUES;
            var types = ConstantHelpers.Student.States.VALUES.Select(x => new
            {
                id = x.Key,
                text = x.Value
            }).ToList();
            types.Insert(0, new { id = -1, text = "Todas" });
            return Ok(new { items = types });
        }

        /// <summary>
        /// Obtiene el listado de los planes de estudio
        /// </summary>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <param name="onlyActive">¿Solo activos?</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("planes2")]
        public async Task<IActionResult> GetPlans2(Guid careerId, bool onlyActive = false)
        {
            object planes = await _curriculumService.GetAllNumberPlusCodeByCareerId(careerId, onlyActive);
            return Ok(planes);
        }

        /// <summary>
        /// Obtiene el listado de planes de estudio en base a los roles del usuario logueado
        /// </summary>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <param name="academicProgramId">Identificador del programa academico</param>
        /// <param name="onlyActive">¿Solo activos?</param>
        /// <returns>Retorna un OK</returns>
        [HttpGet("planes-estudio/v2/programas-academicos/get")]
        public async Task<IActionResult> GetCurriculumAcademicProgramsV(Guid careerId, Guid? academicProgramId = null, bool? onlyActive = false)
        {
            return Ok(await _curriculumService.GetAllByAcademicProgramOrCareerJson(careerId, academicProgramId, User, onlyActive));
        }

        /// <summary>
        /// Obtiene el listado de planes de estudio
        /// </summary>
        /// <param name="id">Identificador del programa academico</param>
        /// <param name="onlyActive">¿Solo activos?</param>
        /// <returns></returns>
        [HttpGet("planes-estudio/{id}/programas-academicos/get")]
        public async Task<IActionResult> GetCurriculumAcademicPrograms(Guid id, bool? onlyActive = false)
        {
            return Ok(await _curriculumService.GetAcademicProgramsCurriculumJson(id, onlyActive));
        }

        /// <summary>
        /// Obtiene el listado de programas académico
        /// </summary>
        /// <param name="planId">Identificador del plan de estudio</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("programas-por-plan")]
        public async Task<IActionResult> GetProgramsByPlan(Guid planId) => Ok(await _academicProgramService.GetCareerAcademicProgramsByPlan(planId));

        /// <summary>
        /// Obtiene el listado de las escuelas profesionales
        /// </summary>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <returns></returns>
        [HttpGet("carreras/{facultyId}/get")]
        public async Task<IActionResult> GetCareers(Guid facultyId)
        {
            object result = await _careerService.GetAllAsSelect2ClientSide(facultyId);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de cursos en base a los roles del usuario logueado
        /// </summary>
        /// <returns>Retorna un OK</returns>
        [HttpGet("cursos/get/v2")]
        public async Task<IActionResult> GetCareersV2()
        {
            var parameters = _select2Service.GetRequestParameters();
            var result = await _courseService.GetCoursesSelect2(parameters, User, parameters.SearchTerm);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de cursos asignados al docente
        /// </summary>
        /// <param name="teacherId">Identificador del docente</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("cursos-de-docente/get")]
        public async Task<IActionResult> GeTeacherCourseSelect(string teacherId, Guid? termId)
        {
            if (string.IsNullOrEmpty(teacherId))
            {
                var user = await _userService.GetUserByClaim(User);
                teacherId = user.Id;
            }

            var result = await _courseService.GetTeacherCoursesSelect2ClientSide(teacherId, termId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de secciones asignadas al docente
        /// </summary>
        /// <param name="teacherId">Identificador del docente</param>
        /// <param name="courseId">Identificador del curso</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("secciones-por-curso/{courseId}/docente/{teacherId}")]
        public async Task<IActionResult> GetTeacherCoursesSelect(string teacherId, Guid courseId, Guid? termId)
        {
            if (!termId.HasValue)
            {
                var activeTerm = await _termService.GetActiveTerm();
                termId = activeTerm.Id;
            }

            var query = _akdemicContext.TeacherSections
                .Where(x => x.TeacherId == teacherId && x.Section.CourseTerm.TermId == termId && x.Section.CourseTerm.CourseId == courseId).AsNoTracking();

            var result = await query
                .Select(x => new
                {
                    Id = x.SectionId,
                    Text = x.Section.Code
                })
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("secciones-por-curso/{courseId}/periodo/{termId}")]
        public async Task<IActionResult> GetTeacherCoursesSelect(Guid courseId, Guid? termId)
        {
            if (!termId.HasValue)
            {
                var activeTerm = await _termService.GetActiveTerm();
                termId = activeTerm.Id;
            }

            var user = await _userService.GetUserByClaim(User);

            var query = _akdemicContext.TeacherSections
                .Where(x => x.TeacherId == user.Id && x.Section.CourseTerm.TermId == termId && x.Section.CourseTerm.CourseId == courseId).AsNoTracking();

            var result = await query
                .Select(x => new
                {
                    Id = x.SectionId,
                    Text = x.Section.Code
                })
                .ToListAsync();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene  el listado de cursos 
        /// </summary>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("cursos/{careerId}/get")]
        public async Task<IActionResult> GetCourses(Guid careerId)
        {
            object result = await _courseService.GetAllAsSelectClientSide(careerId: careerId);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de cursos
        /// </summary>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <param name="onlyWithSections">¿Solo con secciones habilitadas?</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("cursos-por-planestudio/{curriculumId}")]
        public async Task<IActionResult> GetCoursesByCurriculum(Guid curriculumId, bool onlyWithSections)
        {
            IEnumerable<Select2Structs.Result> result = await _courseService.GetCoursesSelect2ClientSide(null, null, curriculumId, onlyWithSections);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de cursos
        /// </summary>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <param name="academicProgramId">Identificador del programa académico</param>
        /// <returns>Retorna un OK</returns>
        [HttpGet("cursos-por-planestudio-programa")]
        public async Task<IActionResult> GetCourseByCurriculumAndAcademicPrgroamId(Guid curriculumId, Guid? academicProgramId)
        {
            var query = _akdemicContext.AcademicYearCourses.Where(x => x.CurriculumId == curriculumId).AsNoTracking();

            if (academicProgramId.HasValue && academicProgramId != null)
                query = query.Where(x => x.Course.AcademicProgramId == academicProgramId);

            var result = await query
                .Select(x => new
                {
                    Id = x.CourseId,
                    Text = $"{x.Course.Code}-{x.Course.Name}"
                })
                .ToListAsync();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de los tipos de pregunta
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("tipospregunta/get")]
        public IActionResult GetQuestionTypes()
        {
            var result = ConstantHelpers.SURVEY.TYPE_QUESTION.Select(x => new
            {
                id = x.Key,
                text = x.Value
            }).ToList();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de periodos
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("periodos/get")]
        public async Task<IActionResult> GetTerms()
        {
            object result = await _termService.GetSelect2Terms();
            Term active = await GetActiveTerm();
            return Ok(new { items = result, selected = (active?.Id.ToString()) });
        }

        /// <summary>
        /// Obtiene el listado de periodos
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("periodos-portafolio/get")]
        public async Task<IActionResult> GetTermsTeacherPortfolio()
        {
            var terms = await _akdemicContext.Terms
                .Where(x=>x.Status != ConstantHelpers.TERM_STATES.INACTIVE)
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Number)
                .Take(3)
                .Select(x => new
                {
                    x.Id,
                    Text = x.Name
                })
                .ToListAsync();

            Term active = await GetActiveTerm();
            return Ok(new { items = terms, selected = (active?.Id.ToString()) });
        }

        /// <summary>
        /// Obtiene el listado de periodos que no sean verano
        /// </summary>
        /// <returns>REtorna un OK</returns>
        [HttpGet("periodos/get/no-verano")]
        public async Task<IActionResult> GetNotSummerTerms()
        {
            var result = await _akdemicContext.Terms.AsNoTracking()
                .OrderByDescending(x => x.Name)
                .Where(x => !x.IsSummer).Select(x => new
                {
                    id = x.Id,
                    text = x.Name,
                    selected = x.Status == ConstantHelpers.TERM_STATES.ACTIVE
                }).ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de periodos
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("periodos/get/v2")]
        public async Task<IActionResult> GetTermsV2()
        {
            IEnumerable<Select2Structs.Result> result = await _termService.GetTermsSelect2ClientSide();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de carreras
        /// </summary>
        /// <param name="id">Identificador de la facultad</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("facultades/{id}/carreras/get")]
        public async Task<IActionResult> GetFacultyCareers(Guid id)
        {
            object careers = await _careerService.GetAllAsSelect2ClientSide(id, user: User);
            return Ok(new { items = careers });
        }

        /// <summary>
        /// Obtiene el listado de programas academicos
        /// </summary>
        /// <param name="cid">Identificador de la escuela profesional</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("carreras/{cid}/programas/get")]
        public async Task<IActionResult> GetAcademicProgramFromCareer(Guid cid)
        {
            IEnumerable<Select2Structs.Result> result = await _academicProgramService.GetAcademicProgramByCareerSelect2ClientSide(cid);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de programas academicos
        /// </summary>
        /// <param name="cid">Identificador de la escuela profesional</param>
        /// <returns>Retorna un OK</returns>
        [HttpGet("carreras/{cid}/programas/v2/get")]
        public async Task<IActionResult> GetAcademicPRogramsV2FromCareer(Guid cid)
        {
            object result = await _academicProgramService.GetAcademicProgramByCoursesSelect2CliendSide(cid);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de escuelas profesionales en base al usuario logueado
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("carreras/coordinador/get")]
        public async Task<IActionResult> GetCoordinatorCareers()
        {
            ApplicationUser user = await GetCurrentUserAsync();
            object careers = await _careerService.GetAllAsSelect2ClientSide(coordinatorId: user.Id);
            return Ok(new { items = careers });
        }

        /// <summary>
        /// Obtiene el listado de areas y carreras en base al usuario logueado
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("areascarreras/por-escuela/get")]
        public async Task<IActionResult> GetAreasAndCareersPerSchool()
        {
            ApplicationUser user = await GetCurrentUserAsync();

            object careers = await _careerService.GetAllAsSelect2ClientSide(coordinatorId: user.Id);
            object areas = await _areaService.GetAllAsSelect2ClientSide();

            var result = new
            {
                items = new[] {
                    new { text = "Escuelas", children = careers },
                    new { text = "Áreas", children = areas }
                }
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de docentes
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("profesores/get")]
        public async Task<IActionResult> GetTeacher()
        {
            object result = await _teacherService.GetAllAsSelect2ClientSide();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de docentes server-side
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <param name="isActive">¿Docentes activos?</param>
        /// <returns></returns>
        [HttpGet("profesores/get/v2")]
        public async Task<IActionResult> GetTeacherV2(string searchValue, bool? isActive)
        {
            Select2Structs.RequestParameters parameter = _select2Service.GetRequestParameters();
            Select2Structs.ResponseParameters result = await _teacherService.GetTeachersByFacultySelect2(parameter, parameter.SearchTerm ?? searchValue, null, isActive);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado docentes en base a los roles del usuario logueado
        /// </summary>
        /// <returns>Retorna un OK</returns>
        [HttpGet("profesores/por-escuela/get")]
        public async Task<IActionResult> GetTeacherBySchool()
        {
            ApplicationUser user = await GetCurrentUserAsync();
            object result = await _teacherService.GetAllAsSelect2ClientSide(coordinatorId: user.Id);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de docentes
        /// </summary>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <param name="academicDepartmentId">Identificador del departamento academico</param>
        /// <returns>Retorna un OK</returns>
        [HttpGet("profesores/por-escuela-2/get")]
        public async Task<IActionResult> GetTeacherBySchool2(Guid careerId, Guid? academicDepartmentId = null)
        {
            object result = await _teacherService.GetAllAsSelect2ClientSide(careerId: careerId, academicDepartmentId: academicDepartmentId);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de docentes server-side
        /// </summary>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <param name="academicDepartmentId">Identificador del departamento academico</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("profesores/por-escuela/v2/get")]
        public async Task<IActionResult> GetTeachersByCareerId(Guid careerId, string searchValue, Guid? academicDepartmentId = null)
        {
            var parameters = _select2Service.GetRequestParameters();
            var result = await _teacherService.GetTeachersSelect2(parameters, searchValue, careerId, academicDepartmentId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de docentes que por lo menos tenga una sección asiganda en el periodo actual
        /// </summary>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("profesores/secciones/por-escuela/get")]
        public async Task<IActionResult> GetTeacherBySections(Guid careerId, string searchValue)
        {
            var parameters = _select2Service.GetRequestParameters();
            var term = await _termService.GetActiveTerm();
            if (term == null)
            {
                var result = await _teacherSectionService.GetTeachersSelect2(parameters, searchValue, null, careerId);
                return Ok(result);
            }
            else
            {
                var result = await _teacherSectionService.GetTeachersSelect2(parameters, searchValue, term.Id, careerId);
                return Ok(result);
            }

        }

        /// <summary>
        /// Obtiene el listado de periodos academicos con el detalle de inicio y fin de clases
        /// </summary>
        /// <returns>Retorna un OK</returns>
        [HttpGet("periodos-con-clases/get")]
        public async Task<IActionResult> GetValidClassTerms()
        {
            object result = await _termService.GetTermsFinishedSelect2ClientSideByClassStartDate();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de semanas en base al inicio y fin de clases
        /// </summary>
        /// <param name="termId">Identificador del periodo academico</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("semanas-pasadas/get")]
        public async Task<IActionResult> GetPastWeeks(Guid? termId)
        {
            Term term = termId != null ? await _termService.Get(termId.Value) : await GetActiveTerm();
            int maxWeeks = 0;
            if (DateTime.UtcNow >= term.ClassStartDate && DateTime.UtcNow <= term.ClassEndDate)
            {
                maxWeeks = (int)Math.Floor((DateTime.UtcNow - term.ClassStartDate).TotalDays / 7);
            }
            else if (DateTime.UtcNow > term.ClassEndDate)
            {
                maxWeeks = (int)Math.Floor((term.ClassEndDate - term.ClassStartDate).TotalDays / 7);
            }
            var result = Enumerable.Empty<object>().Select(r => new { id = 0, text = "" }).ToList();
            for (int i = 1; i <= maxWeeks + 1; ++i)
            {
                result.Add(new { id = i, text = $"Semana {i}" });
            }
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de semanas en base al inicio y fin de clases
        /// </summary>
        /// <param name="termId">Identificador del periodo academico</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("semanas/get")]
        public async Task<IActionResult> GetWeeks(Guid? termId)
        {
            Term term = termId != null ? await _termService.Get(termId.Value) : await GetActiveTerm();
            int maxWeeks = (int)Math.Ceiling((term.ClassEndDate - term.ClassStartDate).TotalDays / 7);
            var result = Enumerable.Empty<object>().Select(r => new { id = 0, text = "" }).ToList();
            for (int i = 1; i <= maxWeeks; ++i)
            {
                result.Add(new { id = i, text = $"Semana {i}" });
            }
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de aulas
        /// </summary>
        /// <param name="q">Texto de búsqueda</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("aulas/get")]
        public async Task<IActionResult> GetClassrooms(string q, Guid? campusId = null)
        {
            IEnumerable<Select2Structs.Result> result = await _classroomService.GetClassroomsSelect2ClientSide(null, campusId);
            if (!string.IsNullOrEmpty(q))
            {
                result = result.Where(c => c.Text.Contains(q));
            }
            return Ok(new { items = result.OrderBy(c => c.Text).ToList() });
        }

        /// <summary>
        /// Obtiene el listado de aulas server-side
        /// </summary>
        /// <param name="q">Texto de búsqueda</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("aular/get/v2")]
        public async Task<IActionResult> GetClassroomsSelect2ServerSide(string q, Guid? campusId = null)
        {
            Select2Structs.RequestParameters paramteres = _select2Service.GetRequestParameters();
            Select2Structs.ResponseParameters result = await _classroomService.GetClassroomSelect2(paramteres, q, null, campusId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los detalles del aula
        /// </summary>
        /// <param name="id">Identificador de</param>
        /// <returns>Retorna un OK</returns>
        [HttpGet("aulas/{id}/get/")]
        public async Task<IActionResult> GetClassroom(Guid id)
        {
            Classroom result = await _classroomService.Get(id);
            return Ok(new
            {
                id = result.Id,
                text = result.Description
            });
        }

        /// <summary>
        /// Obtiene el listado de profesores asignados a una sección
        /// </summary>
        /// <param name="sid">Identificador de la sección</param>
        /// <returns>Retorna un OK</returns>
        [HttpGet("seccion/{sid}/profesores/get")]
        public async Task<IActionResult> GetSectionTeachers(Guid sid)
        {
            object result = await _teacherSectionService.GetAllAsSelect2ClientSide(sid);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de semanas en base al inicio y fin de clases
        /// </summary>
        /// <param name="tid">Identificador del periodo academico</param>
        /// <returns>Retorna un OK</returns>
        [HttpGet("periodos/{tid}/semanas/get")]
        public async Task<IActionResult> GetTermWeeks(Guid tid)
        {
            Term term = await _termService.Get(tid);
            var maxWeeks = Math.Ceiling((term.ClassEndDate - term.ClassStartDate).TotalDays / 7);
            var result = Enumerable.Empty<object>().Select(r => new { id = 0, text = "" }).ToList();
            for (int i = 1; i <= maxWeeks; ++i)
            {
                result.Add(new { id = i, text = $"Semana {i}" });
            }
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de unidades de un curso
        /// </summary>
        /// <param name="cid">Identificador del curso</param>
        /// <param name="tid">Identificador del periodo académico</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("unidades/curso/{cid}/periodo/{tid}/get")]
        public async Task<IActionResult> Units(Guid cid, Guid tid)
        {
            object model = await _courseUnitService.GetCourseUnitsSelect2ClientSide2(cid, tid);
            return Ok(new { items = model });
        }

        /// <summary>
        /// Obtiene el listado de semanas posibles para asignar a la unidad
        /// </summary>
        /// <param name="uid">Identificador de la undiad</param>
        /// <param name="aid">Identificador de la actividad</param>
        /// <param name="type">Tipo</param>
        /// <returns>Retorna un OK</returns>
        [HttpGet("unidades/{uid}/semanas/get")]
        public async Task<IActionResult> GetUnitWeeks(Guid uid, [FromQuery] Guid? aid, int? type)
        {
            CourseUnit unit = await _courseUnitService.GetAsync(uid);
            List<object> result = Enumerable.Empty<object>().ToList();
            if (unit.WeekNumberEnd > 0 && unit.WeekNumberStart > 0)
            {
                for (int i = unit.WeekNumberStart; i <= unit.WeekNumberEnd; ++i)
                {
                    result.Add(new { id = i, text = $"Semana {i}" });
                }
            }

            int? selected = null;

            if (aid.HasValue)
            {
                switch (type.Value)
                {
                    case ConstantHelpers.COURSE.ACTIVITY.THEME:
                        selected = (await _unitActivityService.GetAsync(aid.Value)).Week;
                        break;
                    case ConstantHelpers.COURSE.ACTIVITY.RESOURCE:
                        selected = (await _unitResourceService.GetAsync(aid.Value)).Week;
                        break;
                    default:
                        selected = null;
                        break;
                }
            }
            return Ok(new { items = result, selected });
        }

        /// <summary>
        /// Obtiene el listado de las areas y carreras
        /// </summary>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("areascarreras/get")]
        public async Task<IActionResult> GetAreasAndCareers(Guid facultyId)
        {
            object careers = await _careerService.GetAllAsSelect2ClientSide(facultyId: facultyId, user: User); ;
            object areas = await _areaService.GetAllAsSelect2ClientSide();
            var result = new
            {
                items = new[] {
                    new { text = "Carreras", children = careers },
                    new { text = "Áreas", children = areas }
                }
            };
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de los ciclos academicos
        /// </summary>
        /// <param name="id">Identificador del plan de estudio</param>
        /// <returns>Retorna un OK</returns>
        [HttpGet("carreras/{id}/curriculumactivo/niveles/por-escuela/get")]
        public async Task<IActionResult> GetAcademicYearsPerSchool(Guid id)
        {
            ApplicationUser user = await GetCurrentUserAsync();
            object academicYears = await _academicYearCourseService.GetCurriculumAcademicYearsAsSelect2(id, isActive: true, coordinatorId: user.Id);
            return Ok(new { items = academicYears });
        }

        /// <summary>
        /// Obtiene el listado de los ciclos academicos
        /// </summary>
        /// <param name="curriculumid">Identificador del plan de estudio</param>
        /// <returns>Retorna un OK</returns>
        [HttpGet("planes-estudio/{curriculumid}/niveles/get")]
        public async Task<IActionResult> GetCurriculumAcademicYears(Guid curriculumid)
        {
            object result = await _academicYearCourseService.GetCurriculumAcademicYearsJson(curriculumid, User);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de ciclos académicos
        /// </summary>
        /// <param name="id">Identificador de la escuela profesional</param>
        /// <returns>Retorna un OK</returns>
        [HttpGet("carreras/{id}/curriculumactivo/niveles/get")]
        public async Task<IActionResult> GetAcademicYears(Guid id)
        {
            object result = await _academicYearCourseService.GetCurriculumAcademicYearsAsSelect2(id, isActive: true);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de las areas
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("areas/get")]
        public async Task<IActionResult> GetAreas()
        {
            object areas = await _areaService.GetAllAsSelect2ClientSide();
            return Ok(new { items = areas });
        }

        /// <summary>
        /// Obtiene el listado de las areas para ser usado en los silabos
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("areas-para-silabo/get")]
        public async Task<IActionResult> GetAreasToSyllabus()
        {
            object areas = await _areaService.GetAllAsSelect2ClientSide();
            return Ok(new { items = areas });
        }

        /// <summary>
        /// Obtiene el listado de los programas academico
        /// </summary>
        /// <param name="id">Identificador de la carrera</param>
        /// <returns>Retorna un OK</returns>
        [HttpGet("carrera/{id}/programas-academicos/get")]
        public async Task<IActionResult> GetCareerAcademicPrograms(Guid id)
        {
            IEnumerable<Select2Structs.Result> areas = await _academicProgramService.GetAcademicProgramByCareerSelect2ClientSide(id);
            return Ok(new { items = areas });
        }

        /// <summary>
        /// Obtiene el listado de tipos de carga no lectiva
        /// </summary>
        /// <param name="category">Categoria</param>
        /// <returns>Retorna un OK</returns>
        [HttpGet("tipos-de-carga")]
        public async Task<IActionResult> GetTeachingLoadTypes(int? category = null, bool? enabled = null)
        {
            IEnumerable<Select2Structs.Result> types = await _teachingLoadTypeService.GetSelect2ClientSide(category, enabled);
            return Ok(new { items = types });
        }

        [HttpGet("subtipos-carga")]
        public async Task<IActionResult> GetTeachingLoadSubTypes(Guid? teachingLoadTypeId, bool? enabled = null)
        {
            var result = await _teachingLoadSubTypeService.GetTeachingLoadSubTypeSelect2(teachingLoadTypeId, enabled);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de roles para la evaluación de desempeño docente
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("evaluacion-desempenio/roles")]
        public async Task<IActionResult> GetPerformanceEvaluationRoles()
        {
            var result = await _akdemicContext.Roles.Where(x =>
            x.Name == ConstantHelpers.ROLES.STUDENTS ||
            x.Name == ConstantHelpers.ROLES.DEAN ||
            x.Name == ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR ||
            x.Name == ConstantHelpers.ROLES.CAREER_DIRECTOR ||
            x.Name == ConstantHelpers.ROLES.RESEARCH_COORDINATOR ||
            x.Name == ConstantHelpers.ROLES.SOCIAL_RESPONSABILITY_COORDINATOR ||
            x.Name == ConstantHelpers.ROLES.TUTORING_COORDINATOR).Select(x => new
            {
                id = x.Id,
                text = x.Name
            }).OrderBy(x => x.text).ToListAsync();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Método para decargar un archivo
        /// </summary>
        /// <param name="path">Ruta del archivo</param>
        /// <returns>Retorna una rchivo</returns>
        [AllowAnonymous]
        [HttpGet("documentos/{*path}")]
        public async Task DownloadDocument(string path)
        {
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                await storage.TryDownload(mem, "", path);

                // Download file
                var fileName = Path.GetFileName(path);
                var text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }

        /// <summary>
        /// Obtiene el listado de departamentos académicos en base al usuario logueado
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("get-departamentos-academicos")]
        public async Task<IActionResult> GetDepartments()
        {
            var parameters = _select2Service.GetRequestParameters();
            var result = await _academicDepartmentService.GetAcademicDepartmentSelect2(parameters, User, parameters.SearchTerm);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de departamentos académicos en base al usuario logueado
        /// </summary>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("get-departamentos-academicos/v2")]
        public async Task<IActionResult> GetDepartmentsV2(Guid? facultyId = null)
        {
            var result = await _academicDepartmentService.GetAcademicDepartmentSelect2ClientSide(User, facultyId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene uan lista de los certificados del curso
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("certificados-cursos/get")]
        public async Task<IActionResult> GetCourseCertificates()
        {
            object result = await _courseCertificateService.GetSelect2ClientSide();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el listado de las competencias del plan de estudio
        /// </summary>
        /// <param name="type">Tipo</param>
        /// <param name="search">Texto de búsqueda</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("get-competencias")]
        public async Task<IActionResult> GetCompetenciesSelect2(byte? type, string search, Guid? curriculumId)
        {
            var parameters = _select2Service.GetRequestParameters();
            var result = await _competencieService.GetCompetenciesSelect2(parameters, type, search, curriculumId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de regimenes
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("get-regimenes")]
        public async Task<IActionResult> GetRegimens()
        {
            var result = (await _workerLaborRegimeService.GetAll(string.Empty, null))
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de categorias laborales
        /// </summary>
        /// <param name="laborRegimenId">Identificador del regimen</param>
        /// <returns>Retorna un OK</returns>
        [HttpGet("categorias-laborales/get")]
        public async Task<IActionResult> GetAllUserCategories(Guid? laborRegimenId = null)
        {
            var query = await _workerLaborCategoryService.GetAll();

            if (laborRegimenId != null)
                query = query.Where(x => x.WorkerLaborRegimeId == laborRegimenId);

            var result = query
                .Where(x => x.Status == ConstantHelpers.STATES.ACTIVE)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                })
                .ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtien el lisitado de condiciones laborales
        /// </summary>
        /// <param name="laborRegimenId">Identificador del regimen</param>
        /// <returns>Retorna un OK</returns>
        [HttpGet("condiciones-laborales/get")]
        public async Task<IActionResult> GetAllUserLaborConditions(Guid? laborRegimenId = null)
        {
            var query = await _workerLaborConditionService.GetAllWithIncludes(ConstantHelpers.STATES.ACTIVE);

            if (laborRegimenId != null)
                query = query.Where(x => x.WorkerLaborRegimeId == laborRegimenId);

            var result = query
                .Select(x => new
                {
                    id = x.Id,
                    text = x.WorkerLaborRegime == null ? $"{x.Name} - Sin Regimen"
                    : $"{x.Name} - Regimen {x.WorkerLaborRegime.Name}"
                })
                .ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de las dedicaciones
        /// </summary>
        /// <param name="laborRegimenId">Identificador del regimen</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("dedicacion/get")]
        public async Task<IActionResult> GetTeacherDedication(Guid? laborRegimenId = null)
        {
            var query = await _teacherDedicationService.GetAll();

            if (laborRegimenId != null)
                query = query.Where(x => x.WorkerLaborRegimeId == laborRegimenId);

            var result = query
                .Where(x => x.Status == ConstantHelpers.STATES.ACTIVE)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                })
                .ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de las encuetas habilitadas para la evaluación de desempeño docente
        /// </summary>
        /// <param name="termId">Identificador del periodo academico</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("get-encuestas-docente")]
        public async Task<IActionResult> GetTeacherPerformanceEvaluation(Guid termId)
        {
            var result = await _akdemicContext.PerformanceEvaluations.Where(x => x.TermId == termId)
                .Select(x => new
                {
                    x.Id,
                    Text = $"{x.Code}-{x.Name}"
                })
                .ToListAsync();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de los periodos que tegan una solicitud de silabo habilitada
        /// </summary>
        /// <returns>Retorna un OK</returns>
        [HttpGet("get-periodos-solicitud-silabo")]
        public async Task<IActionResult> GetSyllabusRequestTerm()
        {
            var result = await _syllabusRequestService.GetSyllabusRequestTermSelect2();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de criterios de la evaluación de desempeño docente
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("get-evaluacion-desempeño-criterios")]
        public async Task<IActionResult> GetCriterions(Guid templateId)
        {
            var parameters = _select2Service.GetRequestParameters();
            var result = await _performanceEvaluationCriterionService.GetCriterionsSelect2(parameters, templateId, parameters.SearchTerm);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de secciones asignadas al docente
        /// </summary>
        /// <param name="teacherId">Identificador del docente</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("get-secciones-cursos-docente/{teacherId}")]
        public async Task<IActionResult> GetSectionCoursesByTeacher(string teacherId, Guid? evaluationId)
        {
            var termId = Guid.Empty;
            if (evaluationId.HasValue)
            {
                termId = await _akdemicContext.PerformanceEvaluations.Where(x => x.Id == evaluationId).Select(x => x.TermId).FirstOrDefaultAsync();
            }
            else
            {
                var activeTerm = await _termService.GetActiveTerm();
            }

            var result = await _akdemicContext.TeacherSections
                .Where(x => x.Section.CourseTerm.TermId == termId && x.TeacherId == teacherId)
                .Select(x => new
                {
                    id = x.SectionId,
                    text = $"{x.Section.CourseTerm.Course.Code} - {x.Section.CourseTerm.Course.Name} - {x.Section.Code}"
                })
                .ToListAsync();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de tipos de evaluaciones
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("get-tipos-evaluaciones")]
        public async Task<IActionResult> GetEvaluationsTypesSelect2()
        {
            var result = await _evaluationTypeService.GetEvaluationTypeJson();
            return Ok(result);
        }

        [HttpGet("get-periodos-evaluacion-rendimiento-docente")]
        public async Task<IActionResult> GetTermPerformanceEvaluation()
        {
            var terms = await _akdemicContext.Terms.Where(x => x.ScaleExtraPerformanceEvaluationFields.Any())
                .Select(x => new
                {
                    x.Year,
                    x.Number,
                    x.Id,
                    text = x.Name,
                    evaluations = x.PerformanceEvaluations
                    .OrderBy(y => y.StartDate)
                    .Select(y => new
                    {
                        y.Code
                    }).ToList()
                })
                .ToListAsync();

            var termToTable = terms
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Number)
                .ToList();

            var termsToSelect = terms
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Number)
                .ToList();

            return Ok(new
            {
                termsToSelect,
                termToTable
            });
        }

        [HttpGet("sedes/select/get")]
        public async Task<IActionResult> GetCampusesSelect()
        {
            var result = await _campusService.GetAllAsSelect2ClientSide();
            return Ok(result);
        }
    }
}
