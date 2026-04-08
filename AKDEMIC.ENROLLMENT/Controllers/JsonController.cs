using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ENROLLMENT.Controllers
{
    [Authorize]
    public class JsonController : BaseController
    {
        private readonly IApplicationTermService _applicationTermService;
        private readonly ICourseTermService _courseTermService;
        private readonly ITeacherService _teacherService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly ICareerService _careerService;
        private readonly IAreaService _areaService;
        private readonly IAcademicProgramService _academicProgramService;
        private readonly IClassroomService _classroomService;
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly ISurveyService _surveyService;
        private readonly IDistrictService _districtService;
        private readonly IAdmissionTypeService _admissionTypeService;
        private readonly IStudentService _studentService;
        private readonly IFacultyService _facultyService;
        private readonly IClassroomTypeService _classroomTypeService;
        private readonly ISectionService _sectionService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly ICurriculumService _curriculumService;
        private readonly ICampusService _campuseService;
        private readonly ICourseService _courseService;
        private readonly IBuildingService _buildingService;
        private readonly ICourseComponentService _courseComponentService;
        private readonly IEvaluationTypeService _evaluationTypeService;
        private readonly ICurriculumAreaService _curriculumAreaService;
        private readonly ICourseTypeService _courseTypeService;
        private readonly IConceptService _conceptService;
        private readonly IProcedureService _procedureService;
        private readonly ISelect2Service _select2Service;
        private readonly ISectionCodeService _sectionCodeService;
        private readonly IDirectedCourseService _directedCourseService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ISupportOfficeService _supportOfficeService;
        private readonly IStudentScaleService _studentScaleService;
        private readonly IRoleService _roleService;

        public JsonController(ITermService termService,
            UserManager<ApplicationUser> userManager,
            IApplicationTermService applicationTermService,
            ICourseTermService courseTermService,
            ITeacherService teacherService,
            ITeacherSectionService teacherSectionService,
            ICareerService careerService,
            IAreaService areaService,
            IAcademicProgramService academicProgramService,
            IClassroomService classroomService,
            ICountryService countryService,
            IDepartmentService departmentService,
            IProvinceService provinceService,
            IDistrictService districtService,
            IAdmissionTypeService admissionTypeService,
            IStudentService studentService,
            IFacultyService facultyService,
            IOptions<CloudStorageCredentials> storageCredentials,
            ISurveyService surveyService,
            IClassroomTypeService classroomTypeService,
            ISectionService sectionService,
            IAcademicYearCourseService academicYearCourseService,
            ICurriculumService curriculumService,
            ICampusService campuseService,
            ICourseService courseService,
            IBuildingService buildingService,
            ICourseComponentService courseComponentService,
            IEvaluationTypeService evaluationTypeService,
            ICurriculumAreaService curriculumAreaService,
            ICourseTypeService courseTypeService,
            IConceptService conceptService,
            IProcedureService procedureService,
            ISelect2Service select2Service,
            ISectionCodeService sectionCodeService,
            IDirectedCourseService directedCourseService,
            ISupportOfficeService supportOfficeService,
            IStudentScaleService studentScaleService,
            IRoleService roleService,
            SignInManager<ApplicationUser> signInManager) : base(termService)
        {
            _applicationTermService = applicationTermService;
            _courseTermService = courseTermService;
            _teacherService = teacherService;
            _teacherSectionService = teacherSectionService;
            _careerService = careerService;
            _academicProgramService = academicProgramService;
            _classroomService = classroomService;
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _admissionTypeService = admissionTypeService;
            _studentService = studentService;
            _facultyService = facultyService;
            _classroomTypeService = classroomTypeService;
            _sectionService = sectionService;
            _academicYearCourseService = academicYearCourseService;
            _curriculumService = curriculumService;
            _campuseService = campuseService;
            _courseService = courseService;
            _buildingService = buildingService;
            _areaService = areaService;
            _courseComponentService = courseComponentService;
            _evaluationTypeService = evaluationTypeService;
            _curriculumAreaService = curriculumAreaService;
            _courseTypeService = courseTypeService;
            _storageCredentials = storageCredentials;
            _surveyService = surveyService;
            _conceptService = conceptService;
            _procedureService = procedureService;
            _select2Service = select2Service;
            _userManager = userManager;
            _signInManager = signInManager;
            _sectionCodeService = sectionCodeService;
            _directedCourseService = directedCourseService;
            _supportOfficeService = supportOfficeService;
            _studentScaleService = studentScaleService;
            _roleService = roleService;
        }
        /// <summary>
        /// Retorna la lista completa de periodos académicos
        /// </summary>
        /// <returns>Objeto con la lista de periodos</returns>
        [HttpGet("periodos/v2/get")]
        public async Task<IActionResult> GetAllTerms()
        {
            var terms = await _termService.GetAll();
            var result = terms.OrderByDescending(x => x.Year).ThenByDescending(x => x.Number).Select(x => new
            {
                id = x.Id,
                text = x.Name
            }).ToList();

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de periodos académicos indicando el periodo actual en formato para elementos Select2
        /// </summary>
        /// <returns>Objeto con la lista de periodos</returns>
        [HttpGet("periodos/get")]
        public async Task<IActionResult> GetTerms()
        {
            object result = await _termService.GetTermsWithStatus(CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE);
            Term active = await _termService.GetActiveTerm();
            return Ok(new { items = result, selected = (active?.Id.ToString()) });
        }
        /// <summary>
        /// Retorna la lista de periodos académicos finalizados
        /// </summary>
        /// <returns>Objeto con la lista de periodos</returns>
        [HttpGet("periodos-finalizados/get")]
        public async Task<IActionResult> GetFinishedTerms()
        {
            var terms = await _termService.GetAll();
            var result = terms.OrderByDescending(x => x.Year).ThenByDescending(x => x.Number)
                .Where(x=>x.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.FINISHED)
                .Select(x => new
            {
                id = x.Id,
                text = x.Name
            }).ToList();

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista completa de procesos de admisión, indicando el proceso activo
        /// </summary>
        /// <returns>Objeto con la lista de procesos</returns>
        [HttpGet("periodos-admision/get")]
        public async Task<IActionResult> GetAdmissionTerms()
        {
            object result = await _applicationTermService.GetAdmissionTerms();
            var active = await _applicationTermService.GetActiveTerm();
            return Ok(new { items = result, selected = (active?.Id.ToString()) });
        }
        /// <summary>
        /// Retorna la lista de cursos disponibles de una carrera según su plan de estudios activo
        /// </summary>
        /// <param name="cid">Id de la escuela</param>
        /// <returns>Objeto con la lista de cursos</returns>
        [HttpGet("carreras/{cid}/cursos/get")]
        public async Task<IActionResult> GetCoursesFromCareer(Guid cid)
        {
            object result = await _academicYearCourseService.GetCoursesByCareerIdAndCurriculumActive(cid);
            return Ok(new { items = result });
        }
        /// <summary>
        /// Retorna la lista de cursos dirigidos existentes en una escuela en un periodo académico
        /// </summary>
        /// <param name="cid">Id de la escuela</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns>Objeto con lista de cursos dirigidos</returns>
        [HttpGet("carreras/{cid}/cursos-dirigidos/get")]
        public async Task<IActionResult> GetDirectedCoursesFromCareer(Guid cid, Guid termId)
        {
            var data = await _directedCourseService.GetByCareerAndTerm(cid, termId);
            var result = data.Select(x => new
            {
                id = x.CourseId,
                text = x.Course.FullName
            });
            return Ok(new { items = result });
        }
        /// <summary>
        /// Retorna la lista de periodos académicos donde estuvo habilitado el curso indicado
        /// </summary>
        /// <param name="cid">Id del curso</param>
        /// <param name="q">Término a filtrar en periodos</param>
        /// <returns>Objetoc con la lista de periodos</returns>
        [HttpGet("cursos/{cid}/periodos/get")]
        public async Task<IActionResult> GetCourseTerms(Guid cid, string q)
        {
            return Ok(new { items = await _courseTermService.GetCourseTerms(cid, q) });
        }
        /// <summary>
        /// Retorna el periodo académico según el identificador dado
        /// </summary>
        /// <param name="pid">Id del periodo académico</param>
        /// <returns>Objeto con datos del periodo</returns>
        [HttpGet("periodos/{pid}/get")]
        public async Task<IActionResult> GetTerm(Guid pid)
        {
            Term result = await _termService.Get(pid);
            return Ok(new { id = result.Id, text = result.Name });
        }
        /// <summary>
        /// Retorna la lista de docentes registrados
        /// </summary>
        /// <param name="q">Término a filtrar</param>
        /// <returns>Objeto con la lista de docentes</returns>
        [HttpGet("profesores/get")]
        public async Task<IActionResult> GetTeachers(string q)
        {
            return Ok(new { items = await _teacherService.GetTeachersJson(q) });
        }
        /// <summary>
        /// Retorna la lista de docentes registrados en formato para elementos Select2
        /// </summary>
        /// <returns>Objeto con lista de docentes</returns>
        [HttpGet("profesores/v2/get")]
        public async Task<IActionResult> GetTeachers()
        {
            var paramters = _select2Service.GetRequestParameters();
            var result = await _teacherService.GetTeachersSelect2(paramters, paramters.Query);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la información de un docente según su identificador
        /// </summary>
        /// <param name="id">Id del docente</param>
        /// <returns>Objeto con datos del docente</returns>
        [HttpGet("profesores/{id}/get")]
        public async Task<IActionResult> GetTeacher(string id)
        {
            return Ok(await _teacherService.GetTeacherJsonByUserId(id));
        }
        /// <summary>
        /// Retorna la lista de docentes asignados a la sección indicada
        /// </summary>
        /// <param name="sid">Id de la sección</param>
        /// <returns>Objeto con la lista de docentes</returns>
        [HttpGet("seccion/{sid}/profesores/get")]
        public async Task<IActionResult> GetSectionTeachers(Guid sid)
        {
            return Ok(new { items = await _teacherSectionService.GetSectionTeachersJson(sid) });
        }
        /// <summary>
        /// Retorna la lista de escuelas profesionales
        /// </summary>
        /// <param name="id">Id de la facultad</param>
        /// <returns>Objeto con la lista de carreras</returns>
        [HttpGet("carreras/v2/get")]
        public async Task<IActionResult> GetCareersByFaculty(Guid? id)
        {
            var careers = await _careerService.GetAll();

            if (id != null)
            {
                careers = careers.Where(x => x.FacultyId == id);
            }

            var result = careers
                .OrderBy(x => x.Name)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Métodoo público para obtener la lista de escuelas profesionales. En caso este autenticado se mostraran las escuelas asignadas a su rol
        /// </summary>
        /// <param name="q">Término a filtrar</param>
        /// <returns>Objeto con la lista de escuelas</returns>
        [AllowAnonymous]
        [HttpGet("carreras/get")]
        public async Task<IActionResult> GetCareers(string q)
        {
            if (_signInManager.IsSignedIn(User) || User?.Identity.IsAuthenticated == true)
            {
                return Ok(new { items = await _careerService.GetCareersJson(q, User) });
            }
            else
            {
                return Ok(new { items = await _careerService.GetCareersJson(q) });
            }
        }
        /// <summary>
        /// Retorna la lista de escuelas profesionales en formato para elementos Select2 y según roles del usuario
        /// </summary>
        /// <returns>Objeto con la lista de escuelas</returns>
        [HttpGet("carreras/get/v2")]
        public async Task<IActionResult> GetAllCareersV2()
        {
            var parameter = _select2Service.GetRequestParameters();
            var result = await _careerService.GetCareerSelect2(parameter, parameter.SearchTerm, null, User);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de escuelas y sus áreas
        /// </summary>
        /// <returns>Objeto con la lista de escuelas</returns>
        [HttpGet("areascarreras/get")]
        public async Task<IActionResult> GetAreasAndCareers()
        {
            return Ok(await _careerService.GetCareerAndAreaJson());
        }
        /// <summary>
        /// Retorna la escuela o área correspondiente según el identificador único
        /// </summary>
        /// <param name="id">Id de la escuela o área</param>
        /// <returns>Objeto con datos de la escuela o área</returns>
        [HttpGet("areascarreras/{id}/get")]
        public async Task<IActionResult> GetAreaOrCareer(Guid id)
        {
            var area = await _areaService.GetAreaJson(id);

            if (area == null)
            {
                var career = await _careerService.GetCareersByIdJson(id);

                return Ok(career);
            }

            return Ok(area);
        }
        /// <summary>
        /// Retorna la lista de áreas
        /// </summary>
        /// <returns>Objeto con la lista de áreas</returns>
        [HttpGet("areas/get")]
        public async Task<IActionResult> GetAreas()
        {
            return Ok(new { items = await _areaService.GetAreaWithDataJson() });
        }
        /// <summary>
        /// Retorna la lista de programas académicos de la escuela indicada
        /// </summary>
        /// <param name="id">Id de la escuela</param>
        /// <returns>Objeto con la lista de programas</returns>
        [HttpGet("carrera/{id}/programas-academicos/get")]
        public async Task<IActionResult> GetCareerAcademicPrograms(Guid id)
        {
            return Ok(new { items = await _academicProgramService.GetCareerAcademicProgramsJson(id) });
        }
        /// <summary>
        /// Retorna la lista de programas académicos de la escuela y que tengan cursos asignados
        /// </summary>
        /// <param name="id">Id de la escuela</param>
        /// <returns>Objeto con la lista de programas</returns>
        [HttpGet("carrera/{id}/programas-academicos/v2/get")]
        public async Task<IActionResult> GetCareerAcademicProgramsV2(Guid id)
        {
            return Ok(new { items = await _academicProgramService.GetCareerAcademicProgramsJson(id, true) });
        }
        /// <summary>
        /// Retorna la lista de aulas de la univeridad
        /// </summary>
        /// <param name="q">Término a filtrar</param>
        /// <returns>Objeto con la lista de aulas</returns>
        [HttpGet("aulas/get")]
        public async Task<IActionResult> GetClassrooms(string q)
        {
            return Ok(new { items = await _classroomService.GetClassroomsJson(q) });
        }
        /// <summary>
        /// Retorna la lista completa de aulas registradas en formato para elmentos Select2
        /// </summary>
        /// <param name="q">Término a filtrar</param>
        /// <returns>Objeto con la lista de aulas</returns>
        [HttpGet("aular/get/v2")]
        public async Task<IActionResult> GetClassroomsSelect2ServerSide(string q)
        {
            var paramteres = _select2Service.GetRequestParameters();
            var result = await _classroomService.GetClassroomSelect2(paramteres, q);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la información del aula según su identificador
        /// </summary>
        /// <param name="id">Id del aula</param>
        /// <returns>Objeto con información del aula</returns>
        [HttpGet("aulas/{id}/get/")]
        public async Task<IActionResult> GetClassroom(Guid id)
        {
            var result = await _classroomService.Get(id);
            return Ok(new { id = result.Id, text = result.Description });
        }
        /// <summary>
        /// Retorna la lista de aulas con información del campus y pabellón al que pertenecen
        /// </summary>
        /// <param name="q">Término a filtrar</param>
        /// <returns>Objeto con lista de aulas</returns>
        [HttpGet("aulas/v2/get")]
        public async Task<IActionResult> GetClassroomsWithCampus(string q)
        {
            return Ok(new { items = await _classroomService.GetClassroomsWithCampusJson(q) });
        }
        /// <summary>
        /// Método público para retornar la lista de paises registrados en el sistema
        /// </summary>
        /// <param name="q">Término a filtrar</param>
        /// <returns>Objeto con la lista de paises</returns>
        [AllowAnonymous]
        [HttpGet("paises/get")]
        public async Task<IActionResult> GetCountries(string q)
        {
            return Ok(new { items = await _countryService.GetCountryJson(q) });
        }
        /// <summary>
        /// Método público que retorna la lista de departamentos del país
        /// </summary>
        /// <param name="q">Término a filtrar</param>
        /// <param name="countryCode">Código del país</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet("departamentos/get")]
        public async Task<IActionResult> GetDepartments(string q, string countryCode)
        {
            return Ok(new { items = await _departmentService.GetDepartmenstJson(q, countryCode) });
        }
        /// <summary>
        /// Método público que retorna la lista de provincias del departamento
        /// </summary>
        /// <param name="did">Id del departamento</param>
        /// <param name="q">Término a filtrar</param>
        /// <returns>Objeto con la lista de provincias</returns>
        [AllowAnonymous]
        [HttpGet("departamentos/{did}/provincias/get")]
        public async Task<IActionResult> GetProvinces(Guid did, string q)
        {
            return Ok(new { items = await _provinceService.GetProvincesJson(did, q) });
        }
        /// <summary>
        /// Método público que retorna la lista de distritos de la provincia
        /// </summary>
        /// <param name="pid">Id de la provincia</param>
        /// <param name="q">Término a filtrar</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet("departamentos/{did}/provincias/{pid}/distritos/get")]
        public async Task<IActionResult> GetDistricts(Guid pid, string q)
        {
            return Ok(new { items = await _districtService.GetDistrictsJson(pid, q) });
        }
        /// <summary>
        /// Método público que retorna la lista de modalidades de admisión
        /// </summary>
        /// <returns>Objeto con las modalidades</returns>
        [AllowAnonymous]
        [HttpGet("tiposadmision/get")]
        public async Task<IActionResult> GetAdmissionTypes()
        {
            return Ok(new { items = await _admissionTypeService.GetAdmissionTypeJson() });
        }

        /// <summary>
        /// Retorna la lista de estudiantes o estudiante en formato para elementos Select
        /// </summary>
        /// <param name="sid">Id del estudiante</param>
        /// <returns>Objeto con la lista de estudiantes</returns>
        [HttpGet("alumnos/get")]
        public async Task<IActionResult> GetStudents(Guid? sid)
        {
            return Ok(new { items = await _studentService.GetStudentJson(sid) });
        }

        /// <summary>
        /// Retorna la lista de facultades relacionadas a los roles del usuario en formato para elementos Select2
        /// </summary>
        /// <param name="q">Término a filtrar</param>
        /// <returns>Objeto con la lista de facultades</returns>
        [HttpGet("facultades/get")]
        public async Task<IActionResult> GetFaculties(string q)
        {
            return Ok(new { items = await _facultyService.GetFacultiesJson(q, User) });
        }
        /// <summary>
        /// Retorna la lista completa de facultades registradas en formato para elementos Select2
        /// </summary>
        /// <returns>Objeto con la lista de facultades</returns>
        [HttpGet("facultades/v2/get")]
        public async Task<IActionResult> GetAllFaculties()
        {
            var faculties = await _facultyService.GetAll();

            var result = faculties.Select(x => new
            {
                id = x.Id,
                text = x.Name
            }).ToList();

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de escuelas profesionales de la facultad indicada en formato para elementos Select2
        /// </summary>
        /// <param name="id">Id de la facultad</param>
        /// <returns>Objeto con la lista de escuelas</returns>
        [HttpGet("facultades/{id}/carreras/get")]
        public async Task<IActionResult> GetFacultyCareers(Guid id)
        {
            return Ok(new { items = await _careerService.GetCareersByFacultyIdJson(id, false, User) });
        }
        /// <summary>
        /// Retorna la lista de docentes de la facultad indicada
        /// </summary>
        /// <param name="id">Id de la facultad</param>
        /// <returns>Objeto con la lista de docentes</returns>
        [HttpGet("facultades/{id}/docentes/v2/get")]
        public async Task<IActionResult> GetFacultyTeachersAll(Guid id)
        {
            return Ok(new { items = await _teacherService.GetTeachersByIdJson(id) });
        }
        /// <summary>
        /// Retorna la lista de tipos de aulas registrados
        /// </summary>
        /// <returns>Objeto con la lista de tipos dde aula</returns>
        [HttpGet("tiposaulas/get")]
        public async Task<IActionResult> GetClassroomTypes()
        {
            return Ok(new { items = await _classroomTypeService.GetClassroomTypes() });
        }
        /// <summary>
        /// Retorna la lista de ciclos académicos disponibles en el plan activo de la escuela
        /// </summary>
        /// <param name="id">Id de la escuela</param>
        /// <returns>Objeto con la lista de ciclos</returns>
        [HttpGet("carreras/{id}/curriculumactivo/niveles/get")]
        public async Task<IActionResult> GetCareerAcademicYears(Guid id)
        {
            return Ok(new { items = await _academicYearCourseService.GetCareerAcademicYear(id) });
        }
        /// <summary>
        /// Retorna la lista completa de ciclos académicos disponibles en todos los planes de la escuela
        /// </summary>
        /// <param name="id">Id de la escuela</param>
        /// <returns>Objeto con la lista de ciclos</returns>
        [HttpGet("carreras/{id}/curriculum/niveles/get")]
        public async Task<IActionResult> GetAllAcademicYearsCareer(Guid id)
        {
            return Ok(new { items = await _academicYearCourseService.GetCareerAcademicYear(id) });
        }
        /// <summary>
        /// Retorna la lista de planes de estudio de la escuela indicada
        /// </summary>
        /// <param name="id">Id de la escuela</param>
        /// <param name="onlyActive">Flag para mostrar solo planes activos</param>
        /// <returns>Objeto con la lista de planes</returns>
        [HttpGet("carreras/{id}/planes-estudio/get")]
        public async Task<IActionResult> GetCareerCurriculums(Guid id, bool? onlyActive = false)
        {
            return Ok(new { items = await _curriculumService.GetCareerCurriculumJson(id,onlyActive) });
        }
        /// <summary>
        /// Retorna la lista de planes académicos de la escuela donde existan cursos del programa indicado
        /// </summary>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="academicProgramId">Id del programa académico</param>
        /// <returns>Objeto con la lista de planes</returns>
        [HttpGet("carreras/planes-estudio/v2/get")]
        public async Task<IActionResult> GetCurriculums(Guid? careerId = null, Guid? academicProgramId = null)
        {
            var data = await _curriculumService.GetAllCurriculumsByCareer(careerId, academicProgramId);

            var result = data
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Code)
                .Select(x => new
                {
                    id = x.Id,
                    text = $"{x.Year}-{x.Code}"
                }).ToList();

            return Ok(new { items = result });
        }
        /// <summary>
        /// Retorna la lista de ciclos académicos que existen en el plan de estudios indicado
        /// </summary>
        /// <param name="id">Id del plan de estudios</param>
        /// <returns>Objeto con la lista de ciclos</returns>
        [HttpGet("planes-estudio/{id}/niveles/get")]
        public async Task<IActionResult> GetCurriculumAcademicYears(Guid id)
        {
            return Ok(new { items = await _academicYearCourseService.GetCurriculumAcademicYearsJson(id) });
        }
        /// <summary>
        /// Retorna la lista de programas académicos disponibles en el plan de estudios indicado
        /// </summary>
        /// <param name="id">Id del plan de estudios</param>
        /// <returns>Objeto con la lista de programas académicos</returns>
        [HttpGet("planes-estudio/{id}/programas-academicos/get")]
        public async Task<IActionResult> GetCurriculumAcademicPrograms(Guid id)
        {
            return Ok(new { items = await _academicProgramService.GetCurriculumAcademicProgramsJson(id) });
        }
        /// <summary>
        /// Retorna la lista de planes de estudio de la escuela y programa académico indicados
        /// </summary>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="academicProgramId">Id del programa académico</param>
        /// <param name="onlyActive">Flag de solo planes activos</param>
        /// <returns>Objeto con la lista de planes</returns>
        [HttpGet("programa-academico/planes-estudio/get")]
        public async Task<IActionResult> GetCurriculumAcademicProgramsV(Guid careerId, Guid? academicProgramId = null, bool? onlyActive = null)
        {
            return Ok(await _curriculumService.GetAllByAcademicProgramOrCareerJson(careerId, academicProgramId,null,onlyActive));
        }
        /// <summary>
        /// Método público para retornar la lista de sedes de la universidad
        /// </summary>
        /// <returns>Objeto con la lista de sedes</returns>
        [AllowAnonymous]
        [HttpGet("sedes/get")]
        public async Task<IActionResult> GetCampuses()
        {
            return Ok(new { items = await _campuseService.GetCampusJson() });
        }
        /// <summary>
        /// Método público para retornar la lista de escuelas disponibles en la sede indicada
        /// </summary>
        /// <param name="cid"></param>
        /// <returns>Objeto con la lista de escuelas</returns>
        [AllowAnonymous]
        [HttpGet("sedes/{cid}/carreras/get")]
        public async Task<IActionResult> GetCampusCareers(Guid cid)
        {
            return Ok(new { items = await _campuseService.GetCampusCareerJson(cid) });
        }
        /// <summary>
        /// Retorna la lista de pabellones de la sede
        /// </summary>
        /// <param name="id">Id de la sede</param>
        /// <returns>Objeto con la lista de pabellones</returns>
        [HttpGet("sedes/{id}/pabellones/get")]
        public async Task<IActionResult> GetBuildings(Guid id)
        {
            return Ok(new { items = await _buildingService.GetBuildingsJson(id) });
        }
        /// <summary>
        /// Retorna la lista de trámites 
        /// </summary>
        /// <param name="term">Término a filtrar</param>
        /// <returns>Objeto con la lista de trámites</returns>
        [HttpGet("tramites/get")]
        public async Task<IActionResult> GetProcedures(string term)
        {
            return Ok(new { items = await _procedureService.GetProcedureJson(term) });
        }
        /// <summary>
        /// Retorna la lista completa de conceptos registrados
        /// </summary>
        /// <param name="term"></param>
        /// <returns>Objeto con la lista de conceptos</returns>
        [HttpGet("conceptos/get")]
        public async Task<IActionResult> GetConcepts(string term)
        {
            return Ok(new { items = await _conceptService.GetConceptsJson(term) });
        }
        /// <summary>
        /// Retorna la lista de tipos de cursos
        /// </summary>
        /// <returns>Objeto con la lista de tipos de cursos</returns>
        [HttpGet("cursos/tipos/get")]
        public async Task<IActionResult> GetCourseTypes()
        {
            return Ok(new { items = await _courseTypeService.GetCourseTypesJson() });
        }
        /// <summary>
        /// Retorna la lista de estados de alumno configurados en el sistema
        /// </summary>
        /// <returns>Objeto con la lista de estados</returns>
        [HttpGet("alumno/tipos/v2/get")]
        public IActionResult GetStudentTypesAll()
        {
            var types = CORE.Helpers.ConstantHelpers.Student.States.VALUES.Select(x => new
            {
                id = x.Key,
                text = x.Value
            }).ToList();

            types.Insert(0, new { id = -1, text = "Todas" });

            return Ok(new
            {
                items = types
            });
        }
        /// <summary>
        /// Retorna la lista de áreas curriculares
        /// </summary>
        /// <param name="q">Término a filtrar</param>
        /// <returns>Objeto con la lista de áreas</returns>
        [HttpGet("areas-curriculares/get")]
        public async Task<IActionResult> GetCurriculumAreas(string q)
        {
            return Ok(new { items = await _curriculumAreaService.GetCurriculumAreasJson(q) });
        }
        /// <summary>
        /// Retorna la lista de tipos de evaluación registrados
        /// </summary>
        /// <returns>Objeto con la lista de tipos de evaluación</returns>
        [HttpGet("tipos-evaluaciones/get")]
        public async Task<IActionResult> GetEvaluationTypes()
        {
            return Ok(new { items = await _evaluationTypeService.GetEvaluationTypeJson() });
        }
        /// <summary>
        /// Retorna la lista de componentes de cursos
        /// </summary>
        /// <returns>Objeto con la lista de componentes</returns>
        [HttpGet("componentes-curso/get")]
        public async Task<IActionResult> GetCourseComponents()
        {
            return Ok(new { items = await _courseComponentService.GetCourseComponentsJson() });
        }
        /// <summary>
        /// Retorna los valores de autorización configurados en las constantes del sistema
        /// </summary>
        /// <returns>Objeto con la lista de valores de autorización</returns>
        [HttpGet("tipos-autorizacion/get")]
        public ActionResult GetAuthorizationTypes()
        {
            return Ok(new
            {
                items = CORE.Helpers.ConstantHelpers.Configuration.Authorization.VALUES.Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                }).ToList()
            });
        }

        /// <summary>
        /// Retorna los tipos de constituciones configurados en las constantes del sistema
        /// </summary>
        /// <returns>Objeto con la lista de constituciones</returns>
        [HttpGet("tipos-constitucion/get")]
        public ActionResult GetConstitutionTypes()
        {
            return Ok(new
            {
                items = CORE.Helpers.ConstantHelpers.Configuration.ConstitutionType.VALUES.Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                }).ToList()
            });
        }
        /// <summary>
        /// Retorna la lista de vigencias configuradas en las constantes del sistema
        /// </summary>
        /// <returns>Objeto con la lista de vigencias</returns>
        [HttpGet("vigencia/get")]
        public ActionResult GetValiditys()
        {
            return Ok(new
            {
                items = CORE.Helpers.ConstantHelpers.Configuration.Validity.VALUES.Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                }).ToList()
            });
        }
        /// <summary>
        /// Retorna la lista de tipos de gestión definidas en las constantes del sistema
        /// </summary>
        /// <returns>Objeto con la lista de tipos de gestión</returns>
        [HttpGet("tipo-gestion/get")]
        public ActionResult GetManagementTypes()
        {
            return Ok(new
            {
                items = CORE.Helpers.ConstantHelpers.Configuration.ManagementType.VALUES.Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                }).ToList()
            });
        }
        /// <summary>
        /// Retorna la lista de códigos de sección registrados en el sistema
        /// </summary>
        /// <returns>Objeto con la lista de códigos de sección</returns>
        [HttpGet("tipo-constitucion")]
        public async Task<IActionResult> GetCodeSections()
        {
            return Ok(await _sectionCodeService.GetFakeSelect2());
        }

        #region CAMPUS
        /// <summary>
        /// Retorna la lista de tipos de servicios de la sede definidos en las constantes del sistema
        /// </summary>
        /// <returns>Objeto con la lista de tipos de servicios</returns>
        [HttpGet("campus/tipos-servicio/get")]
        public ActionResult GetCampusServiceTypes()
        {
            return Ok(new
            {
                items = Helpers.ConstantHelpers.CAMPUS.SERVICE_TYPE.VALUES.Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                }).ToList()
            });
        }
        /// <summary>
        /// Retorna la lista de tipos de autorización de las sedes
        /// </summary>
        /// <returns>Objeto con la lista de tipos de autorización</returns>
        [HttpGet("campus/tipos-autorizacion/get")]
        public ActionResult GetCampusAuthorizationTypes()
        {
            return Ok(new
            {
                items = Helpers.ConstantHelpers.CAMPUS.AUTHORIZATION_TYPE.VALUES.Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                }).ToList()
            });
        }

        #endregion
        /// <summary>
        /// Retorna la lista completa de códigos de sección registrados 
        /// </summary>
        /// <returns>Objeto con la lista de códigos de sección</returns>
        [HttpGet("secciones-codigo")]
        public async Task<IActionResult> GetSectionsCodes()
        {
            var codes = await _sectionCodeService.GetFakeSelect2();
            return Ok(codes);
        }

        /// <summary>
        /// Retorna el número total de estudiantes matriculados en el periodo actual
        /// </summary>
        /// <returns>Total de matriculados</returns>
        [HttpGet("periodo/total-matriculados")]
        public async Task<IActionResult> GetActiveTermTotalEnrolledStudents()
        {
            var term = await _termService.GetActiveTerm();
            if (term == null) return Ok(0);

            var result = await _termService.GetTotalStudentsEnrolled(term.Id, null, User);
            return Ok(result);
        }
        /// <summary>
        /// Método público para descargar documentos según la ruta del archivo
        /// </summary>
        /// <param name="path">Ruta física del archivo</param>
        /// <returns>Archivo descargado</returns>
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
        /// Retorna la lista de encuestas previas a la matrícula
        /// </summary>
        /// <returns>Objeto con la lista de encuestas</returns>
        [HttpGet("get-encuestas-pre-matricula/activas")]
        public async Task<IActionResult> GetPreEnrollmentSurveys()
        {
            var result = await _surveyService.GetPreEnrollmentSurveySelect2ClientSide();
            return Ok(result);
        }

        [HttpGet("get-cursos-con-secciones")]
        public async Task<IActionResult> GetCoursesWithSectionsSelect(Guid termId, Guid? careerId,Guid? curriculumId, int? academicYear)
        {
            var result = await _courseTermService.GetCoursesWithSectionsSelect(termId, careerId, curriculumId, academicYear);
            return Ok(result);
        }

        [HttpGet("get-secciones-habilitadas")]
        public async Task<IActionResult> GetSectionsSelect(Guid termId, Guid courseId)
        {
            var result = await _sectionService.GetSectionsByTermIdSelect2ClientSide(termId, courseId);
            return Ok(result);
        }

        [HttpGet("escalas-pago/get")]
        public async Task<IActionResult> GetStudentScalesSelect()
        {
            return Ok(new { items = await _studentScaleService.GetStudentScalesSelect() });
        }

        [HttpGet("roles/get")]
        public async Task<JsonResult> GetAllRoles()
        {
            object result = await _roleService.GetAllAsSelect2ClientSide();

            return Json(new { items = result });
        }
    }
}
