using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using System.IO;
using Bogus.DataSets;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Implementations;

namespace AKDEMIC.INSTITUTIONALWELFARE.Controllers
{
    [AllowAnonymous]
    public class JsonController : BaseController
    {
        private readonly ICourseService _courseService;
        private readonly ICourseTermService _courseTermService;
        private readonly ISupportOfficeService _supportOfficeService;
        private readonly ICurriculumService _curriculumService;
        private readonly AkdemicContext _context;
        private readonly ISelect2Service _select2Service;
        private readonly IFacultyService _facultyService;
        private readonly ICareerService _careerService;
        private readonly ITutorService _tutorService;
        private readonly ISupportOfficeUserService _supportOfficeUserService;
        private readonly IAcademicProgramService _academicProgramService;
        private readonly IConfigurationService _configurationService;
        private readonly IAdmissionTypeService _admissionTypeService;
        private readonly IPsychologicalDiagnosticService _psychologicalDiagnosticService;
        private readonly ITeacherService _teacherService;
        private readonly IUserService _userService;
        private readonly IAreaService _areaService;
        private readonly ICampusService _campusService;
        private readonly IBuildingService _buildingService;
        private readonly IClassroomService _classroomService;
        private readonly IRoleService _roleService;
        private readonly IDependencyService _dependencyService;
        private readonly IStudentService _studentService;
        private readonly ISectionService _sectionService;
        private readonly ITutorialStudentService _tutorialStudentService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly IClassStudentService _classStudentService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly ICourseUnitService _courseUnitService;
        private readonly IWorkingDayService _workingDayService;
        private readonly IDeanService _deanService;
        private readonly IExtracurricularActivityService _extracurricularActivityService;
        private readonly IExtracurricularCourseService _extracurricularCourseService;
        private readonly IAcademicRecordDepartmentService _academicRecordDepartmentService;
        private readonly ITutoringProblemService _tutoringProblemService;
        private readonly ITutoringStudentService _tutoringStudentService;
        private readonly IAcademicDepartmentService _academicDepartmentService;
        private readonly IMedicalDiagnosticService _medicalDiagnosticService;
        private readonly IInstitutionalWelfareScholarshipTypeService _institutionalWelfareScholarshipTypeService;
        private readonly IApplicationTermService _applicationTermService;
        private readonly IApplicationTermAdmissionTypeService _applicationTermAdmissionTypeService;
        private readonly ICategorizationLevelService _categorizationLevelService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public JsonController(UserManager<ApplicationUser> userManager, ISupportOfficeService supportOfficeService, ITermService termService, ICurriculumService curriculumService, AkdemicContext context
            , ICourseService courseService, ISelect2Service select2Service, IFacultyService facultyService, ICareerService careerService,
            ITutorService tutorService, ISupportOfficeUserService supportOfficeUserService,
            IAcademicProgramService academicProgramService, IConfigurationService configurationService, IAdmissionTypeService admissionTypeService, IPsychologicalDiagnosticService psychologicalDiagnosticService,
            ITeacherService teacherService, IUserService userService, IAreaService areaService, ICampusService campusService, 
            IBuildingService buildingService, IClassroomService classroomService, IRoleService roleService, IDependencyService dependencyService,
            IStudentService studentService, ISectionService sectionService, ITutorialStudentService tutorialStudentService, IStudentSectionService studentSectionService,
            IClassStudentService classStudentService, IAcademicYearCourseService academicYearCourseService, IDepartmentService departmentService,
            IProvinceService provinceService, IDistrictService districtService, ICourseUnitService courseUnitService, IWorkingDayService workingDayService,
            IDeanService deanService, IExtracurricularActivityService extracurricularActivityService, IExtracurricularCourseService extracurricularCourseService,
            IAcademicRecordDepartmentService academicRecordDepartmentService, ITutoringProblemService tutoringProblemService, ITutoringStudentService tutoringStudentService,
            ICourseTermService courseTermService, IOptions<CloudStorageCredentials> storageCredentials, IAcademicDepartmentService academicDepartmentService, IMedicalDiagnosticService medicalDiagnosticService,
            IInstitutionalWelfareScholarshipTypeService institutionalWelfareScholarshipTypeService,
            IApplicationTermService applicationTermService,
            IApplicationTermAdmissionTypeService applicationTermAdmissionTypeService,
            ICategorizationLevelService categorizationLevelService
        ) : base(userManager, termService)
        {
            _courseService = courseService;
            _courseTermService = courseTermService;
            _select2Service = select2Service;
            _facultyService = facultyService;
            _careerService = careerService;
            _tutorService = tutorService;
            _supportOfficeUserService = supportOfficeUserService;
            _academicProgramService = academicProgramService;
            _configurationService = configurationService;
            _admissionTypeService = admissionTypeService;
            _psychologicalDiagnosticService = psychologicalDiagnosticService;
            _teacherService = teacherService;
            _userService = userService;
            _areaService = areaService;
            _campusService = campusService;
            _buildingService = buildingService;
            _classroomService = classroomService;
            _roleService = roleService;
            _dependencyService = dependencyService;
            _studentService = studentService;
            _sectionService = sectionService;
            _tutorialStudentService = tutorialStudentService;
            _studentSectionService = studentSectionService;
            _classStudentService = classStudentService;
            _academicYearCourseService = academicYearCourseService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _courseUnitService = courseUnitService;
            _workingDayService = workingDayService;
            _deanService = deanService;
            _supportOfficeService = supportOfficeService;
            _curriculumService = curriculumService;
            _context = context;
            _extracurricularActivityService = extracurricularActivityService;
            _extracurricularCourseService = extracurricularCourseService;
            _academicRecordDepartmentService = academicRecordDepartmentService;
            _tutoringProblemService = tutoringProblemService;
            _tutoringStudentService = tutoringStudentService;
            _storageCredentials = storageCredentials;
            _academicDepartmentService = academicDepartmentService;
            _medicalDiagnosticService = medicalDiagnosticService;
            _institutionalWelfareScholarshipTypeService = institutionalWelfareScholarshipTypeService;
            _applicationTermService = applicationTermService;
            _applicationTermAdmissionTypeService = applicationTermAdmissionTypeService;
            _categorizationLevelService = categorizationLevelService;
        }

        [HttpGet("categorizaciones/get")]
        public async Task<IActionResult> GetCategorizationLevels()
        {
            var query = await _categorizationLevelService.GetAll();
            var result = query.Select(x => new
            {
                id = x.Id,
                text = x.Name
            })
            .ToArray();

            return Ok(result);
        }

        [HttpGet("oficina-soporte/get")]
        public async Task<IActionResult> GetSupportOfficeAll()
        {
            var data = await _supportOfficeService.GetSelect2WithOut();

            return Ok(new { items = data });
        }

        /// <summary>
        /// Obtiene los diagnosticos medicos 
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("diagnosticos-medicos-select/get")]
        public async Task<IActionResult> GetMedicalDiagnosticsSelect2()
        {
            return Ok(await _medicalDiagnosticService.GetMedicalDiagnosticSelect2ClientSide());
        }

        /// <summary>
        /// Obtiene los tipos de pregutna de una encuesta
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("tipospregunta/get")]
        public IActionResult GetQuestionTypes()
        {
            var result = ConstantHelpers.SURVEY
                                .TYPE_QUESTION.Select(x => new
                                {
                                    id = x.Key,
                                    text = x.Value
                                }).ToList();


            return Ok(new { items = result });
        }


        /// <summary>
        /// Obtiene los periodos académicos
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("periodos/get")]
        public async Task<IActionResult> GetTerms()
        {
            IEnumerable<Select2Structs.Result> terms = await _termService.GetTermsSelect2ClientSide(true);
            var activeTerm = await GetActiveTerm();
            return Ok(new { items = terms, selected = activeTerm?.Id });
        }

        /// <summary>
        /// Obtiene los periodos académicos, con el periodo activo seleccionado
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("periodos/get/v2")]
        public async Task<IActionResult> GetTermsV2()
        {
            object result = await _termService.GetTermsWithStatus(ConstantHelpers.TERM_STATES.ACTIVE);
            var activeTerm = await _termService.GetActiveTerm();
            return Ok(new { items = result, selected = activeTerm?.Id });
        }


        /// <summary>
        /// Obtiene los periodos academicos por estudiante
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("periodos-por-estudiante/get")]
        public async Task<IActionResult> GetTerms(Guid studentId)
        {
            object result = await _termService.GetTermsByStudentIdSelect2ClientSide(studentId);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los periodos de los cursos
        /// </summary>
        /// <param name="cid">Identificador del curso</param>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("cursos/{cid}/periodos/get")]
        public async Task<JsonResult> GetCourseTerms(Guid cid, string q)
        {
            Select2Structs.RequestParameters parameters = _select2Service.GetRequestParameters();
            Select2Structs.ResponseParameters result = await _termService.GetTermsByCourseIdSelect2(parameters, cid, q);
            return Json(result);
        }

        /// <summary>
        /// Obtiene el periodo academico especificado
        /// </summary>
        /// <param name="pid">Identificador del periodo académico</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("periodos/{pid}/get")]
        public async Task<JsonResult> GetTerm(Guid pid)
        {
            ENTITIES.Models.Enrollment.Term term = await _termService.Get(pid);
            var result = new
            {
                term.Id,
                Text = term.Name
            };

            return Json(result);
        }

        /// <summary>
        /// Obtieen las facultades por filtro
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("facultades/get")]
        public async Task<IActionResult> GetFaculties(string q)
        {
            object result = await _facultyService.GetFacultiesSelect2ClientSide(false, User);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtieen las facultades 
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("facultades/v2/get")]
        public async Task<IActionResult> GetFacultiesAll()
        {
            object faculties = await _facultyService.GetFacultiesSelect2ClientSide(true, User);

            var result = new
            {
                items = faculties
            };
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los registros academicos por facultad
        /// </summary>
        /// <param name="facultyId">Identificador de facultad</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("carreras/registroacademico/get")]
        public async Task<IActionResult> GetCareersByAcademicRegister(Guid? facultyId)
            => Ok(await _academicRecordDepartmentService.GetCareersSelect2ClientSide(User, facultyId));

        /// <summary>
        /// Obtiene los registros academicos
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("facultades/registroacademico/get")]
        public async Task<IActionResult> GetFacultiesByAcademicRegister()
            => Ok(await _academicRecordDepartmentService.GetFacultiesSelect2ClientSide(User));


        /// <summary>
        /// Obtiene las Escuelas Profesionales por facultad
        /// </summary>
        /// <param name="facultyId">Identificador de facultad</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("carrerasporfacultad/{facultyId}/get")]
        public async Task<IActionResult> GetCareersByFaculty(Guid? facultyId)
        {
            if (facultyId == Guid.Empty)
            {
                facultyId = null;
            }

            object careers = await _careerService.GetCareerSelect2ClientSide(null, facultyId);
            return Ok(new { items = careers });
        }

        /// <summary>
        /// Obtiene las especialidades por Escuela Profesional
        /// </summary>
        /// <param name="careerId">Identificador de Escuela Profesional</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("especialidadporcarrera/{careerId}/get")]
        public async Task<IActionResult> GetSpecialityByCareer(Guid? careerId)
        {
            if (careerId == Guid.Empty)
            {
                careerId = null;
            }

            IEnumerable<Select2Structs.Result> result = await _academicProgramService.GetAcademicProgramByCareerSelect2ClientSide(careerId);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene las Escuela Profesional por facultad sin "Todos"
        /// </summary>
        /// <param name="id">Identificador de la facultad</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("facultades/{id}/carreras/get")]
        public async Task<IActionResult> GetFacultyCareers(Guid id)
        {
            object careers = await _careerService.GetCareerSelect2ClientSide(null, id);
            var result = new { items = careers };
            return Ok(result);
        }

        /// <summary>
        /// Obtiene las Escuela Profesional por facultad con "Todos"
        /// </summary>
        /// <param name="id">Identificador de la facultad</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("facultades/{id}/carreras/v2/get")]
        public async Task<IActionResult> GetFacultyCareersAll(Guid id)
        {
            object careers = await _careerService.GetCareerSelect2ClientSide(null, id, true);
            var result = new { items = careers };
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los tipos de admision
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("admissionTypes/get")]
        public async Task<IActionResult> GetAdmissionTypes()
        {
            var result = await _admissionTypeService.GetAdmissionTypesSelect2ClientSide();
            return Json(new { items = result });
        }

        /// <summary>
        /// Obtiene los diagnosticos psicologicos
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("diagnostics-psicologicos/get")]
        public async Task<IActionResult> GetPsychologicalDiagnostics()
        {
            IEnumerable<Select2Structs.Result> result = await _psychologicalDiagnosticService.GetPychologicalDiagnosticsSelect2ClientSide();
            return Json(new { items = result });
        }

        /// <summary>
        /// Obtiene los docentes
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("profesores/get")]
        public async Task<IActionResult> GetTeachers(string q)
        {
            Select2Structs.RequestParameters parameters = _select2Service.GetRequestParameters();
            Select2Structs.ResponseParameters result = await _teacherService.GetTeachersSelect2(parameters, q);
            return Json(new { items = result });
        }

        /// <summary>
        /// Obtiene la lista de los registros academicos por rol de Personal de registro academico
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("registros_academicos/get")]
        public async Task<IActionResult> GetAcademicRecords(string q)
        {
            List<string> roles = new List<string>
            {
                ConstantHelpers.ROLES.ACADEMIC_RECORD_STAFF
            };

            IEnumerable<Select2Structs.Result> result = await _userService.GetUsersByRolesSelect2ClientSide(roles);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los profesores
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("profesores/get/v2")]
        public async Task<IActionResult> GetTeachersV2(string q)
        {
            Select2Structs.RequestParameters parameters = _select2Service.GetRequestParameters();
            Select2Structs.ResponseParameters result = await _teacherService.GetTeachersSelect2(parameters, q);
            return Json(result);
        }

        /// <summary>
        /// obtiene los profesores segun filtros
        /// </summary>
        /// <param name="fid">Identificador de facultad</param>
        /// <param name="cid">Identificador de Escuela Profesional</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("profesores/get/{fid}/{cid}")]
        public async Task<IActionResult> GetTeachersAndCarrer(Guid fid, Guid cid)
        {
            IEnumerable<Select2Structs.Result> result = await _teacherService.GetTeachersSelect2ClientSide(fid, cid);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene un docente en especifico
        /// </summary>
        /// <param name="tid">Identificador del docente</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("profesores/{tid}/get")]
        public async Task<IActionResult> GetTeacher(string tid)
        {
            Teacher teacher = await _teacherService.GetAsync(tid);
            ApplicationUser user = await _userService.Get(teacher.UserId);

            var result = new
            {
                Id = teacher.UserId,
                Text = user.FullName
            };

            return Json(result);
        }

        /// <summary>
        /// Obtiene la lista de areas y carreras
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("areascarreras/get")]
        public async Task<IActionResult> GetAreasAndCareers()
        {
            object careers = await _careerService.GetCareerSelect2ClientSide();
            IEnumerable<Select2Structs.Result> areas = await _areaService.GetAreasSelect2ClientSide();
            List<object> list = new List<object>();
            list.Add(new
            {
                Text = "Áreas",
                children = areas
            });

            list.Add(new
            {
                Text = "Carreras",
                Children = careers
            });

            return Ok(new { items = list });
        }

        /// <summary>
        /// Obtiene la lista de areas o carreras
        /// </summary>
        /// <param name="id">Identificador del area</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("areascarreras/{id}/get")]
        public async Task<IActionResult> GetAreaOrCareer(Guid id)
        {
            ENTITIES.Models.Enrollment.Area area = await _areaService.Get(id);
            var resultArea = new
            {
                area.Id,
                Text = area.Name
            };

            if (area == null)
            {
                Career career = await _careerService.Get(id);
                var resultCareer = new
                {
                    career.Id,
                    Text = career.Name
                };

                return Ok(resultCareer);
            }

            return Ok(area);
        }

        /// <summary>
        /// Obtiene una lista de las sedes
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("sedes/get")]
        public async Task<IActionResult> GetCampuses()
        {
            object result = await _campusService.GetAllAsSelect2ClientSide();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene las especialidades
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("especialidades/get")]
        public async Task<IActionResult> GetSpecialties()
        {
            var result = await _context.Roles
                .Where(x => x.Name == ConstantHelpers.ROLES.PSYCHOLOGY || x.Name == ConstantHelpers.ROLES.NUTRITION || x.Name == ConstantHelpers.ROLES.INFIRMARY)
                .Select(x => new
                {
                    x.Id,
                    text = x.Name
                })
                .ToListAsync();
            //IEnumerable<Select2Structs.Result> result = await _doctorSpecialtyService.GetSpecialitiesSelect2ClientSide();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los pabellones de las sedes
        /// </summary>
        /// <param name="id">Identificador de la sede</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("sedes/{id}/pabellones/get")]
        public async Task<IActionResult> GetBuildings(Guid id)
        {
            IEnumerable<Select2Structs.Result> result = await _buildingService.GetBuildingsSelect2ClientSide(id);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene las aulas segun el pabellon
        /// </summary>
        /// <param name="bid">Identificador del pabellon</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("sedes/{cid}/pabellones/{bid}/aulas/get")]
        public async Task<IActionResult> GetBuildingClassrooms(Guid bid)
        {
            IEnumerable<Select2Structs.Result> result = await _classroomService.GetClassroomsSelect2ClientSide(bid);
            return Json(new { items = result });
        }

        /// <summary>
        /// Obtien todas las aulas
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("aulas/get")]
        public async Task<IActionResult> GetClassrooms()
        {
            IEnumerable<Select2Structs.Result> result = await _classroomService.GetClassroomsSelect2ClientSide();
            return Json(new { items = result });
        }

        /// <summary>
        /// Obtine uan aula en especifico
        /// </summary>
        /// <param name="id">Identificador de la aula</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("aulas/{id}/get/")]
        public async Task<IActionResult> GetClassroom(Guid id)
        {
            ENTITIES.Models.Enrollment.Classroom classroom = await _classroomService.Get(id);
            var result = new
            {
                classroom.Id,
                Text = classroom.Description
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene los roles del estudiante y docente
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("roles_selected/get")]
        public async Task<IActionResult> GetSelectedRoles()
        {
            List<string> roles = new List<string>
            {
                ConstantHelpers.ROLES.STUDENTS,
                ConstantHelpers.ROLES.TEACHERS
            };

            IEnumerable<ApplicationRole> rolesResult = await _roleService.GetAllByName(roles);
            var result = rolesResult.Select(x => new
            {
                x.Id,
                Text = x.Name
            });

            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene las dependencias
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("dependencias/get")]
        public async Task<IActionResult> GetDependencies(string q)
        {
            Select2Structs.RequestParameters parameters = _select2Service.GetRequestParameters();
            Select2Structs.ResponseParameters result = await _dependencyService.GetDependenciesSelect2(parameters, q);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene todas las dependencias
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("dependencias/todas")]
        public async Task<IActionResult> GetAllDependencies(string q)
        {
            object result = await _dependencyService.GetDependenciesJson();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una dependencia en especifico
        /// </summary>
        /// <param name="id">Identificador de la dependencia</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("dependencias/{id}/get")]
        public async Task<JsonResult> GetDependency(Guid id)
        {
            ENTITIES.Models.DocumentaryProcedure.Dependency dependecy = await _dependencyService.Get(id);
            return Json(new { id = dependecy.Id, text = dependecy.Name });
        }

        /// <summary>
        /// Obtiene los roles de estudiante y docente
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("roles/get")]
        public async Task<JsonResult> GetRoles(string q)
        {
            object result = await _roleService.GetAllAsSelect2ClientSide(new List<string> {
                ConstantHelpers.ROLES.STUDENTS,
                ConstantHelpers.ROLES.TEACHERS
            });

            return Json(new { items = result });
        }

        /// <summary>
        /// Obtiene todos los roles
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("roles_todos/get")]
        public async Task<JsonResult> GetAllRoles()
        {
            object result = await _roleService.GetAllAsSelect2ClientSide();

            return Json(new { items = result });
        }

        /// <summary>
        /// Obtiene un rol en especifico
        /// </summary>
        /// <param name="id">Identificador del rol</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("roles/{id}/get")]
        public async Task<JsonResult> GetRole(string id)
        {
            ApplicationRole result = await _roleService.Get(id);
            return Json(new { id = result.Id, text = result.Name });
        }

        /// <summary>
        /// Obtiene los cursos
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <param name="cid">Identificador de escuela</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("cursos/get")]
        public async Task<IActionResult> GetCourses(string q, [FromQuery] Guid? cid)
        {
            IEnumerable<Select2Structs.Result> courses = await _courseService.GetCoursesSelect2ClientSide(cid, q);
            return Json(new { items = courses });
        }

        /// <summary>
        /// Obtiene las Escuelas profesionales
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <param name="fid">Identificador de facultad</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("carreras/get")]
        public async Task<IActionResult> GetCareers(string q, [FromQuery] Guid? fid)
        {
            object careers = await _careerService.GetCareerSelect2ClientSide(null, fid, false, null, User);
            return Json(new { items = careers });
        }

        /// <summary>
        /// Obtiene las escuelas
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("carreras/v2/get")]
        public async Task<IActionResult> GetAllCareers()
        {
            IEnumerable<Career> careers = await _careerService.GetAll();
            var result = careers.Select(x => new
            {
                id = x.Id,
                text = x.Name
            }).ToList();

            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene una escuela profesionales en especifico
        /// </summary>
        /// <param name="id">Identificador de la escuela profesional</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("carreras/{id}/get")]
        public async Task<IActionResult> GetCareer(Guid id)
        {
            Career career = await _careerService.Get(id);
            return Ok(new { id = career.Id, text = career.Name });
        }

        /// <summary>
        /// Obtiene todos los estudiantes por seccion
        /// </summary>
        /// <param name="sid">Identificador de la seccion</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("alumnos/get")]
        public async Task<IActionResult> GetStudents(Guid sid)
        {
            IEnumerable<Student> students = await _studentService.GetStudentsBySeciontId(sid);
            var result = students.Select(s => new
            {
                id = s.Id,
                text = s.User.FullName
            }).ToList();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los alumnos
        /// </summary>
        /// <param name="selectedId">Identificador del estudiante seleccionado</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("alumnosv2/get")]
        public async Task<IActionResult> GetStudentsv2(Guid? selectedId, string searchValue)
        {
            Select2Structs.RequestParameters requestParameters = _select2Service.GetRequestParameters();
            Select2Structs.ResponseParameters result = await _studentService.GetStudentSelect2(requestParameters, (x) => new Select2Structs.Result
            {
                Id = x.Id,
                Text = x.User.FullName,
                Selected = x.Id == selectedId
            }, (x) => new[] { x.User.FullName }, searchValue);
            return Ok(result);
        }

        [HttpGet("usuarios/get")]
        public async Task<IActionResult> GetSelectUsers(string selectedId, string searchValue, int userType = -1)
        {
            int? userTypeSearch = null;
            if (userType != -1)
                userTypeSearch = userType;

            var requestParameters = _select2Service.GetRequestParameters();
            var result = await _userService.GetUsersByTypeSelect2(requestParameters, userTypeSearch, searchValue);
            return Ok(result);
        }

        [HttpGet("tiposdeusuario/get")]
        public IActionResult GetUserTypeSelect()
        {
            //Solo para bienestar
            var userTypes = ConstantHelpers.USER_TYPES.VALUES
                .Where(x => x.Key == ConstantHelpers.USER_TYPES.STUDENT ||
                    x.Key == ConstantHelpers.USER_TYPES.TEACHER ||
                    x.Key == ConstantHelpers.USER_TYPES.ADMINISTRATIVE)
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();


            return Ok(userTypes);
        }

        [HttpGet("tipodeescuela/get")]
        public IActionResult StudentInformationTypeSchool()
        {
            var result = ConstantHelpers.STUDENT_INFORMATION.PERSONAL_INFORMATION.PERSONAL_INFORMATION_TYPE_SCHOOL.TYPE_SCHOOL
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();
            return Ok(result);
        }

        [HttpGet("preparacion-universitaria/get")]
        public IActionResult StudentInformationUniversityPreparation()
        {
            var result = ConstantHelpers.STUDENT_INFORMATION.PERSONAL_INFORMATION.PERSONAL_INFORMATION_UNIVERSITY_PREPARATION.UNIVERSITY_PREPARATION
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();
            return Ok(result);
        }

        [HttpGet("sostiene-hogar/get")]
        public IActionResult StudentInformationEconomyPrincipalPerson()
        {
            var result = ConstantHelpers.STUDENT_INFORMATION.ECONOMY.ECONOMY_PRINCIPAL_PERSON.PRINCIPAL_PERSON
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();
            return Ok(result);
        }

        [HttpGet("metodo-economico/get")]
        public IActionResult StudentInformationEconomyEconomicMethod()
        {
            var result = ConstantHelpers.STUDENT_INFORMATION.ECONOMY.ECONOMY_ECONOMIC_METHOD.ECONOMIC_METHOD
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();
            return Ok(result);
        }

        [HttpGet("d-sector-economico/get")]
        public IActionResult StudentInformationEconomyDSector()
        {
            var result = ConstantHelpers.STUDENT_INFORMATION.ECONOMY.ECONOMY_D_SECTOR.D_SECTOR
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();
            return Ok(result);
        }

        [HttpGet("d-condicion-laboral/get")]
        public IActionResult StudentInformationEconomyDWorkCondition()
        {
            var result = ConstantHelpers.STUDENT_INFORMATION.ECONOMY.ECONOMY_D_WORK_CONDITION.D_WORK_CONDITION
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();
            return Ok(result);
        }

        [HttpGet("desocupado/get")]
        public IActionResult StudentInformationEconomyBusy()
        {
            var result = ConstantHelpers.STUDENT_INFORMATION.ECONOMY.ECONOMY_BUSY.BUSY
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();
            return Ok(result);
        }

        [HttpGet("i-sector-economico/get")]
        public IActionResult StudentInformationEconomyISector()
        {
            var result = ConstantHelpers.STUDENT_INFORMATION.ECONOMY.ECONOMY_I_SECTOR.I_SECTOR
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();
            return Ok(result);
        }

        [HttpGet("i-condicion-laboral/get")]
        public IActionResult StudentInformationEconomyIWorkCondition()
        {
            var result = ConstantHelpers.STUDENT_INFORMATION.ECONOMY.ECONOMY_I_WORK_CONDITION.I_WORK_CONDITION
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();
            return Ok(result);
        }

        [HttpGet("dependencia-economica/get")]
        public IActionResult StudentInformationEconomyStudentDependency()
        {
            var result = ConstantHelpers.STUDENT_INFORMATION.ECONOMY.ECONOMY_STUDENT_DEPENDENCY.STUDENT_DEPENDENCY
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();
            return Ok(result);
        }

        [HttpGet("vivienda/get")]
        public IActionResult StudentInformationEconomyStudentCoexistence()
        {
            var result = ConstantHelpers.STUDENT_INFORMATION.ECONOMY.ECONOMY_STUDENT_COEXISTENCE.STUDENT_COEXISTENCE
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();
            return Ok(result);
        }

        [HttpGet("riesgo-familiar/get")]
        public IActionResult StudentInformationEconomyStudentRisk()
        {
            var result = ConstantHelpers.STUDENT_INFORMATION.ECONOMY.ECONOMY_STUDENT_RISK.STUDENT_RISK
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();
            return Ok(result);
        }

        [HttpGet("estudiante-dedicacion-laboral/get")]
        public IActionResult StudentInformationEconomyWorkDedication()
        {
            var result = ConstantHelpers.STUDENT_INFORMATION.ECONOMY.ECONOMY_WORK_DEDICATION.VALUES
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();
            return Ok(result);
        }

        [HttpGet("estudiante-condicion-laboral/get")]
        public IActionResult StudentInformationEconomyWorkCondition()
        {
            var result = ConstantHelpers.STUDENT_INFORMATION.ECONOMY.ECONOMY_WORK_CONDITION.VALUES
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();
            return Ok(result);
        }

        [HttpGet("salud-familiar-enfermo/get")]
        public IActionResult StudentInformationHealthParentSick()
        {
            var result = ConstantHelpers.STUDENT_INFORMATION.HEALTH.HEALTH_PARENT_SICK.PARENT_SICK
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();
            return Ok(result);
        }

        [HttpGet("salud-tiene-seguro/get")]
        public IActionResult StudentInformationHealthHasInsurance()
        {
            var result = ConstantHelpers.STUDENT_INFORMATION.HEALTH.HEALTH_INSURANCE.INSURANCE
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();
            return Ok(result);
        }

        [HttpGet("salud-tipo-de-seguro/get")]
        public IActionResult StudentInformationHealthTypeInsurance()
        {
            var result = ConstantHelpers.STUDENT_INFORMATION.HEALTH.TYPE_INSURANCE.VALUES
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();
            return Ok(result);
        }


        /// <summary>
        /// Obtiene los alumnos
        /// </summary>
        /// <param name="selectedId">Identificador del alumno seleccionado</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("alumnos/v3/get")]
        public async Task<IActionResult> GetStudentsv3(Guid? selectedId, string searchValue)
        {
            Select2Structs.RequestParameters requestParameters = _select2Service.GetRequestParameters();
            Select2Structs.ResponseParameters result = await _studentService.GetStudentSelect2(requestParameters, (x) => new Select2Structs.Result
            {
                Id = x.UserId,
                Text = $"{x.User.UserName} - {x.User.FullName}",
                Selected = x.Id == selectedId
            }, (x) => new[] { x.User.FullName }, searchValue);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene las secciones del profesor logeado por periodo activo
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("profesor/seccionescurso/get")]
        public async Task<IActionResult> GetTeacherSectionCourse()
        {
            string teacherId = _userManager.GetUserId(User);
            ENTITIES.Models.Enrollment.Term term = await _termService.GetActiveTerm();
            IEnumerable<Select2Structs.Result> sections = await _sectionService.GetSectionsByTermIdAndTeacherIdSelect2ClientSide(term.Id, teacherId);
            return Ok(new { items = sections });
        }

        /// <summary>
        /// Obtiene las tutorias del estudiante por tutoria
        /// </summary>
        /// <param name="tid">Identificador de tutoria</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("tutorias/{tid}/alumnos/get")]
        public async Task<IActionResult> GetTutorialStudents(Guid tid)
        {
            IEnumerable<Select2Structs.Result> result = await _tutorialStudentService.GetStudentsByTutorialIdSelect2ClientSide(tid);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene las secciones por alumno, en el periodo activo
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("alumno/seccionescurso/get")]
        public async Task<IActionResult> GetStudentSectionCourse()
        {
            ENTITIES.Models.Enrollment.Term term = await _termService.GetActiveTerm();
            string userId = _userManager.GetUserId(User);
            Student student = await _studentService.GetStudentByUser(userId);
            IEnumerable<Select2Structs.Result> result = await _sectionService.GetSectionsByStudentIdAndTermIdSelect2ClientSide(student.Id, term.Id);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene las inasistencias del estudiante
        /// </summary>
        /// <param name="sid">Identificador del estudiante</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("alumno/secciones/{sid}/inasistencias/get")]
        public async Task<IActionResult> GetStudentAbsences(Guid sid)
        {
            string userId = _userManager.GetUserId(User);
            Student student = await _studentService.GetStudentByUser(userId);
            IEnumerable<Select2Structs.Result> result = await _classStudentService.GetClassStudentSelect2ClientSide(student.UserId, sid, true);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los periodos finalizados
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("periodos-finalizados/get")]
        public async Task<IActionResult> GetFinishedTerms()
        {
            object result = await _termService.GetTermsFinishedSelect2ClientSide();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtienen los doctores con descripcion de Psicología
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("doctores/get")]
        public async Task<IActionResult> GetDoctors()
        {
            var result = await _context.Users.Where(x => x.UserRoles.Any(y => y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY))
                .Select(y => new
                {
                    y.Id,
                    text = y.FullName
                })
                .ToListAsync();

            //var speciality = await _doctorSpecialtyService.GetSpecialtyByDescription("Psicología");
            //IEnumerable<Select2Structs.Result> result = await _doctorService.GetDoctorsSelect2ClientSide(speciality.Id);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los cursos por escuela profesional y plan de estudios activo
        /// </summary>
        /// <param name="cid">Identificador de la escuela profesional</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("carreras/{cid}/cursos/get")]
        public async Task<IActionResult> GetCoursesFromCareer(Guid cid)
        {
            object result = await _academicYearCourseService.GetCoursesByCareerIdAndCurriculumActive(cid);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los cursos del periodo activo por escuela profesional
        /// </summary>
        /// <param name="cid">Identificador de escuela profesional</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("carreras/{cid}/cursos/activeterm/get")]
        public async Task<IActionResult> GetCoursesFromCareerAndActiveTerm(Guid cid)
        {
            ENTITIES.Models.Enrollment.Term term = await _termService.GetActiveTerm();
            IEnumerable<ENTITIES.Models.Enrollment.CourseTerm> courses = await _courseTermService.GetAllByTermAndCareer(cid, term.Id);
            var result = courses.Select(x => new
            {
                id = x.CourseId,
                text = $"{x.Course.Code} - {x.Course.Name}"
            }).ToList();

            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los programas academicos por escuela profesional
        /// </summary>
        /// <param name="cid">Identificador de escuela profesional</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("carreras/{cid}/programas/get")]
        public async Task<IActionResult> GetAcademicProgramFromCareer(Guid cid)
        {
            IEnumerable<Select2Structs.Result> result = await _academicProgramService.GetAcademicProgramByCareerSelect2ClientSide(cid);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtienen los departamentos
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <param name="countryCode">Codigo de Pais</param>
        /// <returns>Retorna una lista en formato select</returns>
        [AllowAnonymous]
        [HttpGet("departamentos/get")]
        public async Task<IActionResult> GetDepartments(string q, string countryCode)
        {
            object result = await _departmentService.GetDepartmentsByCountryCode(countryCode, q);
            return Ok(new { items = result });
        }

        /// <summary>
        /// obtiene los las provincias por departamento
        /// </summary>
        /// <param name="did">Identificador de departamento</param>
        /// <param name="q"></param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("departamentos/{did}/provincias/get")]
        public async Task<IActionResult> GetProvinces(Guid did, string q)
        {
            IEnumerable<Select2Structs.Result> result = await _provinceService.GetProvincesSelect2ClientSide(did);

            if (!string.IsNullOrEmpty(q))
            {
                result = result.Where(p => p.Text.Contains(q));
            }

            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los distrito por provincia
        /// </summary>
        /// <param name="pid">Identificador de la provincia</param>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato select</returns>
        [AllowAnonymous]
        [HttpGet("departamentos/{did}/provincias/{pid}/distritos/get")]
        public async Task<IActionResult> GetDistricts(Guid pid, string q)
        {
            IEnumerable<Select2Structs.Result> result = await _districtService.GetDistrictsSelect2ClientSide(pid);

            if (!string.IsNullOrEmpty(q))
            {
                result = result.Where(d => d.Text.Contains(q));
            }

            return Ok(new { items = result });
        }

        [AllowAnonymous]
        [HttpGet("provincias/{provinceId}/distritos/get")]
        public async Task<IActionResult> GetDistrictsV2(Guid provinceId, string q)
        {
            var result = await _districtService.GetDistrictsSelect2ClientSide(provinceId);

            if (!string.IsNullOrEmpty(q))
            {
                result = result.Where(d => d.Text.Contains(q));
            }

            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los temarios por curso del periodo activo
        /// </summary>
        /// <param name="id">Identificador del curso</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("cursos/{id}/temario/get")]
        public async Task<IActionResult> GetCourseSyllabus(Guid id)
        {
            ENTITIES.Models.Enrollment.Term term = await _termService.GetActiveTerm();
            object result = await _courseUnitService.GetCourseUnitsSelect2ClientSide(id, term.Id);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene las inasistencias del usuario logeado
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("personal/inasistencias/get")]
        public async Task<IActionResult> GetUserAbsences()
        {
            string userId = _userManager.GetUserId(User);
            ENTITIES.Models.Enrollment.Term term = await _termService.GetActiveTerm();
            IEnumerable<Select2Structs.Result> result = await _workingDayService.GetWorkingDaySelect2ClientSide(term.Id, userId, true);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene las escuelas del decano logeado
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("decano/carreras/get")]
        [Authorize(Roles = ConstantHelpers.ROLES.DEAN)]
        public async Task<IActionResult> GetDeanCareers(string q)
        {
            string userId = _userManager.GetUserId(User);
            Dean dean = await _deanService.Get(userId);
            object careers = await _careerService.GetCareerSelect2ClientSide(null, dean.FacultyId);
            return Ok(new { items = careers });
        }

        /// <summary>
        /// Obtiene las actividades extracurriculares
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("extracurricular-activities/get")]
        public async Task<IActionResult> GetExtracurricularActivities()
        {

            IEnumerable<Select2Structs.Result> result = await _extracurricularActivityService.GetExtracurricularActivitiesSelect2ClientSide();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene la situacion academica del alumno por ciclo
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <param name="aid">Ciclo Academico</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("alumnos/{id}/situacion/nivel/{aid}/get")]
        public async Task<IActionResult> GetAcademicYearDetail(Guid id, byte? aid)
        {
            if (id == Guid.Empty)
            {
                return BadRequest($"No se pudo encontrar un usuario con el id {id}.");
            }

            if (!aid.HasValue)
            {
                return BadRequest($"Debe seleccionar un año académico.");
            }

            object result = await _academicYearCourseService.GetAcademicYearDetailByStudentIdAndAcademicYearId(id, aid.Value);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los Ciclos Academicos del plan de estudio
        /// </summary>
        /// <param name="curriculumid">Identiicador del plan de estudio</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("planes-estudio/{curriculumid}/niveles/get")]
        public async Task<IActionResult> GetCurriculumAcademicYears(Guid curriculumid)
        {
            object result = await _academicYearCourseService.GetCurriculumAcademicYearsJson(curriculumid);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los Ciclos Academicos por escuela Profesional 
        /// </summary>
        /// <param name="careerId">Identificador de la escuela Profesional</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("carrera/{careerId}/niveles/get")]
        public async Task<IActionResult> GetAcademicYears(Guid careerId)
        {
            object result = await _academicYearCourseService.GetCareerAcademicYear(careerId);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene las secciones por escuela profesional
        /// </summary>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("secciones/{careerId}/get")]
        public async Task<IActionResult> GetSections(Guid careerId)
        {
            object result = await _sectionService.GetSectionsByCareerSelect2ClientSide(careerId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la situacion Academica de cursos eelectivos por estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("alumnos/{id}/situacion/electivos/get")]
        public async Task<IActionResult> GetAcademicSituationElective(Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest($"No se pudo encontrar un usuario con el id {id}.");
            }

            object result = await _academicYearCourseService.GetAcademicSituationElectiveByStudentId(id);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el historial de la situacion academica del estudiante por periodo académico
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <param name="pid">Identificador del periodo académico</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("alumnos/{id}/historial/periodo/{pid}/get")]
        public async Task<IActionResult> GetAcademicSummaryDetail(Guid id, Guid pid)
        {
            if (pid.Equals(Guid.Empty))
            {
                return BadRequest($"No se pudo encontrar un período con el id {pid}.");
            }

            object result = await _academicYearCourseService.GetAcademicSummaryDetail(id, pid);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los cursos extracurriculares
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("cursosextracurriculares/get")]
        public async Task<IActionResult> GetExtracurricularCourses()
        {
            IEnumerable<Select2Structs.Result> result = await _extracurricularCourseService.GetExtracurricularCoursesSelect2ClientSide();
            return Json(new { items = result });
        }

        /// <summary>
        /// obtiene los planes curriculares por escuela profesional
        /// </summary>
        /// <param name="id">Identificador de escuela profesional</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("carreras/{id}/planestudio/get")]
        public async Task<IActionResult> GetCurriculumByCareer(Guid id)
        {
            object result = await _curriculumService.GetCareerCurriculumJson(id);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los cursos por plan curricular
        /// </summary>
        /// <param name="id">Identificador del plan curricular</param>
        /// <returns></returns>
        [HttpGet("curriculum/{id}/cursos/get")]
        public async Task<IActionResult> GetCoursesByCurriculum(Guid id)
        {
            object result = await _academicYearCourseService.GetCoursesByCurriculum(id);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los docentes por facultad
        /// </summary>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("facultades/{id}/docentes/get")]
        public async Task<IActionResult> GetFacultyTeachers(Guid? facultyId, string search)
        {
            Select2Structs.RequestParameters parameters = _select2Service.GetRequestParameters();
            Select2Structs.ResponseParameters result = await _teacherService.GetTeachersByFacultySelect2(parameters, search, facultyId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los docentes por facultades
        /// </summary>
        /// <param name="id">Identificador de la facultad</param>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("facultades/{id}/docentes/v2/get")]
        public async Task<IActionResult> GetFacultyTeachersAll(Guid id)
        {
            IEnumerable<Select2Structs.Result> teachers = await _teacherService.GetTeachersSelect2ClientSide(id, null);
            var result = new
            {
                items = teachers
            };
            return Ok(result);
        }

        /// <summary>
        /// Obtienen los departamentos academicos
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("departamentos-academicos/get")]
        public async Task<IActionResult> GetAcademicDepartments()
        {
            IEnumerable<ENTITIES.Models.Scale.Entities.AcademicDepartment> departments = await _academicDepartmentService.GetAll();

            var result = departments
            .Select(x => new
            {
                id = x.Id,
                text = x.Name
            })
            .OrderBy(x => x.text)
            .ToList();

            return Ok(result);
        }

        /// <summary>
        /// obtiene las especialidades de los doctores
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("usuario-especialidades/get")]
        public async Task<IActionResult> GetUserSpecialty()
        {

            var query = _context.Users
                .Where(x=>x.UserRoles.Any(y => y.Role.Name == ConstantHelpers.ROLES.INFIRMARY || y.Role.Name == ConstantHelpers.ROLES.PSYCHOLOGY || y.Role.Name == ConstantHelpers.ROLES.NUTRITION))
                .AsNoTracking();

            var userId = _userManager.GetUserId(User);

            query = query.Where(x => x.Id != userId);

            var result = await query
                .Select(x => new Select2Structs.Result
                {
                    Id = x.Id,
                    Text = $"{string.Join(", ", x.UserRoles.Select(y=>y.Role.Name).ToList())} - {x.FullName}"
                }).ToListAsync();

            result = result.OrderBy(y => y.Text).ToList();

            return Ok(result);
        }

        #region Holiday

        /// <summary>
        /// Obtiene los tipos de feriado
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("tipos-feriado")]
        public ActionResult GetHolidayTypes()
        {
            var types = ConstantHelpers.Generals.Holiday.Type.VALUES.Select(x => new
            {
                id = x.Key,
                text = x.Value
            }).ToList();

            var result = new
            {
                items = types
            };

            return Ok(result);
        }

        #endregion

        /// <summary>
        /// Descarga el archivo
        /// </summary>
        /// <param name="path">Path donde se encuentra guardado el archivo</param>
        /// <returns>Descarga un archivo</returns>
        [HttpGet("file/{*path}")]
        public async Task DownloadFile(string path)
        {
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDownload(mem, "institutionalwelfare", path);

                // Download file
                string fileName = Path.GetFileName(path);
                string text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }

        /// <summary>
        /// Crea 3 usuarios de doctores por defecto en el sistema
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("generar-informacion-doctores")]
        public async Task<IActionResult> GenerateProcedures()
        {

            var address = new Address("es_MX");
            var date = new Date("es_MX");
            var name = new Name("es_MX");
            var password = "Enchufate.2020";

            var user1 = await _context.Users.Where(x => x.UserName == "nutricionista").FirstOrDefaultAsync();
            var user2 = await _context.Users.Where(x => x.UserName == "psicologo").FirstOrDefaultAsync();
            var user3 = await _context.Users.Where(x => x.UserName == "doctor").FirstOrDefaultAsync();

            if (user1 == null)
            {
                var userModel = new ApplicationUser
                {
                    Address = address.StreetAddress(),
                    Email = "nutricionista@enchufate.pe",
                    EmailConfirmed = true,
                    Name = name.FirstName(Name.Gender.Male),
                    MaternalSurname = name.LastName(),
                    PaternalSurname = name.LastName(),
                    Sex = ConstantHelpers.SEX.MALE,
                    UserName = "nutricionista",
                    Dni = "78923485",
                    BirthDate = date.Between(DateTime.Now.AddYears(-60),
                     DateTime.Now.AddYears(-30))
                };

                await _userManager.CreateAsync(userModel, password);
                var roles = await _roleService.GetAllById(new string[] { ConstantHelpers.ROLES.NUTRITION });
                await _userManager.AddToRolesAsync(userModel, roles.Select(x => x.Name));
            }

            if (user2 == null)
            {
                var userModel = new ApplicationUser
                {
                    Address = address.StreetAddress(),
                    Email = "psicologo@enchufate.pe",
                    EmailConfirmed = true,
                    Name = name.FirstName(Name.Gender.Male),
                    MaternalSurname = name.LastName(),
                    PaternalSurname = name.LastName(),
                    Sex = ConstantHelpers.SEX.MALE,
                    UserName = "psicologo",
                    Dni = "71239879",
                    BirthDate = date.Between(DateTime.Now.AddYears(-60),
                     DateTime.Now.AddYears(-30))
                };

                await _userManager.CreateAsync(userModel, password);
                var roles = await _roleService.GetAllById(new string[] { ConstantHelpers.ROLES.PSYCHOLOGY });
                await _userManager.AddToRolesAsync(userModel, roles.Select(x => x.Name));
            }

            if (user3 == null)
            {
                var userModel = new ApplicationUser
                {
                    Address = address.StreetAddress(),
                    Email = "doctor@enchufate.pe",
                    EmailConfirmed = true,
                    Name = name.FirstName(Name.Gender.Male),
                    MaternalSurname = name.LastName(),
                    PaternalSurname = name.LastName(),
                    Sex = ConstantHelpers.SEX.MALE,
                    UserName = "doctor",
                    Dni = "75804790",
                    BirthDate = date.Between(DateTime.Now.AddYears(-60),
                     DateTime.Now.AddYears(-30))
                };

                await _userManager.CreateAsync(userModel, password);
                var roles = await _roleService.GetAllById(new string[] { ConstantHelpers.ROLES.INFIRMARY });
                await _userManager.AddToRolesAsync(userModel, roles.Select(x => x.Name));
            }


            return Ok("Se realizó correctamente el proceso");
        }

        /// <summary>
        /// Obtiene el listado de tipos de beca
        /// </summary>
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("get-tipos-beca")]
        public async Task<IActionResult> GetScholarshipTypes()
        {
            var result = await _institutionalWelfareScholarshipTypeService.GetScholarshipTypeSelect2();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de citas médicas del usuario logeado
        /// <returns>Retorna una lista en formato select</returns>
        [HttpGet("get-citas-medicas")]
        public async Task<IActionResult> GetMedicalAppointments(bool? attended)
        {
            var userId = _userManager.GetUserId(User);

            var query = _context.MedicalAppointments.Where(x => x.DoctorId == userId && x.EndTimeMedicalCare < DateTime.UtcNow).AsNoTracking();

            if (attended.HasValue)
                query = query.Where(x => x.Attended == attended);

            var result = await query
                .OrderByDescending(x => x.StartTimeMedicalCare)
                .Select(x => new
                {
                    x.Id,
                    text = $"{x.StartTimeMedicalCare.ToLocalDateTimeFormat()}-{x.EndTimeMedicalCare.ToLocalDateTimeFormat()}"
                })
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet("get-periodos-admision")]
        public async Task<IActionResult> GetApplicationTermSelect()
        {
            var result = await _applicationTermService.GetAdmissionTerms();
            return Ok(result);
        }

        [HttpGet("get-modalidades-admision")]
        public async Task<IActionResult> GetAdmisionTypesSelect(Guid applicationTermId)
        {
            var result = await _applicationTermAdmissionTypeService.GetByApplicationTermIdSelect2(applicationTermId);
            return Ok(result);
        }
    }
}
