using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Preuniversitary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.PREUNIVERSITARY.Controllers
{
    [Authorize]
    public class JsonController : BaseController
    {
        private readonly ITermService _termService;
        private readonly IApplicationTermService _applicationTermService;
        private readonly ICourseTermService _courseTermService;
        private readonly ITeacherService _teacherService;
        private readonly IUserService _userService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly ICareerService _careerService;
        private readonly IAreaService _areaService;
        private readonly IClassroomService _classroomService;
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IAdmissionTypeService _admissionTypeService;
        private readonly IStudentService _studentService;
        private readonly IFacultyService _facultyService;
        private readonly IClassroomTypeService _classroomTypeService;
        private readonly ICampusService _campusService;
        private readonly ICampusCareerService _campusCareerService;
        private readonly IBuildingService _buildingService;
        //private readonly ISimulationSubjectService _simulationSubjectService;
        //private readonly IAdmissionSubjectService _admissionSubjectService;
        //private readonly ISimulationSubjectAreaService _simulationSubjectAreaService;
        //private readonly IAdmissionSubjectAreaService _admissionSubjectAreaService;
        private readonly IProcedureService _procedureService;
        private readonly ICourseTypeService _courseTypeService;
        private readonly ICurriculumAreaService _curriculumAreaService;
        private readonly IEvaluationTypeService _evaluationTypeService;
        private readonly IPreuniversitaryTermService _preuniversitaryTermService;
        private readonly ISchoolService _schoolService;
        private readonly IPreuniversitaryChannelService _preuniversitaryChannelService;

        public JsonController(
            ITermService termService,
            IApplicationTermService applicationTermService,
            ICourseTermService courseTermService,
            ITeacherService teacherService,
            IUserService userService,
            ITeacherSectionService teacherSectionService,
            ICareerService careerService,
            IAreaService areaService,
            IClassroomService classroomService,
            ICountryService countryService,
            IDepartmentService departmentService,
            IProvinceService provinceService,
            IDistrictService districtService,
            IAdmissionTypeService admissionTypeService,
            IStudentService studentService,
            IFacultyService facultyService,
            IClassroomTypeService classroomTypeService,
            ICampusService campusService,
            ICampusCareerService campusCareerService,
            IBuildingService buildingService,
            //ISimulationSubjectService simulationSubjectService,
            //IAdmissionSubjectService admissionSubjectService,
            //ISimulationSubjectAreaService simulationSubjectAreaService,
            //IAdmissionSubjectAreaService admissionSubjectAreaService,
            IProcedureService procedureService,
            ICourseTypeService courseTypeService,
            ICurriculumAreaService curriculumAreaService,
            IEvaluationTypeService evaluationTypeService,
            IPreuniversitaryTermService preuniversitaryTermService,
            ISchoolService schoolService,
            IPreuniversitaryChannelService preuniversitaryChannelService
            )
        {
            _termService = termService;
            _applicationTermService = applicationTermService;
            _courseTermService = courseTermService;
            _teacherService = teacherService;
            _userService = userService;
            _teacherSectionService = teacherSectionService;
            _careerService = careerService;
            _areaService = areaService;
            _classroomService = classroomService;
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _admissionTypeService = admissionTypeService;
            _studentService = studentService;
            _facultyService = facultyService;
            _classroomTypeService = classroomTypeService;
            _campusService = campusService;
            _campusCareerService = campusCareerService;
            _buildingService = buildingService;
            //_simulationSubjectService = simulationSubjectService;
            //_admissionSubjectService = admissionSubjectService;
            //_simulationSubjectAreaService = simulationSubjectAreaService;
            //_admissionSubjectAreaService = admissionSubjectAreaService;
            _procedureService = procedureService;
            _courseTypeService = courseTypeService;
            _curriculumAreaService = curriculumAreaService;
            _evaluationTypeService = evaluationTypeService;
            _preuniversitaryTermService = preuniversitaryTermService;
            _schoolService = schoolService;
            _preuniversitaryChannelService = preuniversitaryChannelService;
        }

        [HttpGet("periodos/get")]
        public async Task<IActionResult> GetTerms()
        {
            var result = await _termService.GetSelect2Terms();
            var active = await _termService.GetActiveTerm();
            return Ok(new { items = result, selected = (active?.Id.ToString()) });
        }

        [HttpGet("periodos-admision/get")]
        public async Task<IActionResult> GetAdmissionTerms()
        {
            var result = await _applicationTermService.GetTermsVacant();
            var active = await _applicationTermService.GetActiveTerm();
            return Ok(new { items = result, selected = (active?.Id.ToString()) });
        }

        [HttpGet("periodos-preuniversitarios/get")]
        public async Task<IActionResult> GetPreuniversitaryTerms()
        {
            var result = await _preuniversitaryTermService.GetPreunviersitaryTermSelect2ClientSide();
            var active = await _preuniversitaryTermService.GetActivePreUniversitaryApplicationTerm();
            return Ok(new { items = result, selected = (active?.Id.ToString()) });
        }

        [HttpGet("cursos/{cid}/periodos/get")]
        public async Task<IActionResult> GetCourseTerms(Guid cid, string q)
        {
            var result = await _courseTermService.GetCourseTerms(cid, q);

            return Ok(new
            {
                items = result
            });
        }

        [HttpGet("periodos/{pid}/get")]
        public async Task<IActionResult> GetTerm(Guid pid)
        {
            var result = await _termService.Get(pid);
            return Ok(new
            {
                id = result.Id,
                text = result.Name
            });
        }

        [HttpGet("profesores/get")]
        public async Task<IActionResult> GetTeachers(string q)
        {
            var result = await _teacherService.GetAllAsSelect2ClientSide(null, q);

            return Ok(new
            {
                items = result
            });
        }

        [HttpGet("profesores/{id}/get")]
        public async Task<IActionResult> GetTeacher(string id)
        {
            var data = await _userService.Get(id);
            var result = new
            {
                id = data.Id,
                text = data.FullName
            };
            return Ok(result);
        }

        [HttpGet("seccion/{sid}/profesores/get")]
        public async Task<IActionResult> GetSectionTeachers(Guid sid)
        {
            var result = await _teacherSectionService.GetAllAsSelect2ClientSide(sid);
            return Ok(new { items = result });
        }

        [AllowAnonymous]
        [HttpGet("carreras/get")]
        public async Task<IActionResult> GetCareers(string q)
        {
            var result = await _careerService.GetCareerSelect2ClientSide();
            return Ok(new
            {
                items = result
            });
        }

        [HttpGet("areascarreras/get")]
        public async Task<IActionResult> GetAreasAndCareers()
        {
            var careers = await _careerService.GetCareerSelect2ClientSide();
            var areas = await _areaService.GetAllAsSelect2ClientSide();

            var result = new
            {
                items = new[] {
                    new { text = "Áreas", children = areas },
                    new { text = "Carreras", children = careers }
                }
            };

            return Ok(result);
        }

        [HttpGet("areascarreras/{id}/get")]
        public async Task<IActionResult> GetAreaOrCareer(Guid id)
        {
            var dataArea = await _areaService.Get(id);
            var area = new
            {
                id = dataArea.Id,
                text = dataArea.Name
            };

            if (dataArea == null)
            {
                var dataCareer = await _careerService.Get(id);
                var career = new
                {
                    id = dataCareer.Id,
                    text = dataCareer.Name
                };

                return Ok(career);
            }

            return Ok(area);
        }

        [HttpGet("aulas/get")]
        public async Task<IActionResult> GetClassrooms(string q)
        {
            var result = await _classroomService.GetClassroomsJson(q);
            return Ok(new { items = result });
        }

        [HttpGet("aulas/{id}/get/")]
        public async Task<IActionResult> GetClassroom(Guid id)
        {
            var result = await _classroomService.Get(id);

            return Ok(new
            {
                id = result.Id,
                text = result.Description
            });
        }

        [HttpGet("aulas/v2/get")]
        public async Task<IActionResult> GetClassroomsWithCampus(string q)
        {
            var result = await _classroomService.GetClassroomsWithCampusJson(q);
            return Ok(new { items = result });
        }

        [AllowAnonymous]
        [HttpGet("paises/get")]
        public async Task<IActionResult> GetCountries(string q)
        {
            var qry = await _countryService.GetAllAsSelect2ClientSide();
            var result = new
            {
                items = qry
            };

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("departamentos/get")]
        public async Task<IActionResult> GetDepartments(string q, string countryCode, Guid? countryId)
        {
            var result = await _departmentService.GetDepartmentsByCountryCode(countryCode, q);
            return Ok(new { items = result });
        }

        [AllowAnonymous]
        [HttpGet("departamentos/{did}/provincias/get")]
        public async Task<IActionResult> GetProvinces(Guid did, string q)
        {
            var result = await _provinceService.GetProvincesSelect2ClientSide(did);
            return Ok(new { items = result });
        }

        [AllowAnonymous]
        [HttpGet("departamentos/{did}/provincias/{pid}/distritos/get")]
        public async Task<IActionResult> GetDistricts(Guid pid, string q)
        {
            var result = await _districtService.GetDistrictsSelect2ClientSide(pid);
            return Ok(new { items = result });
        }

        [AllowAnonymous]
        [HttpGet("tiposadmision/get")]
        public async Task<IActionResult> GetAdmissionTypes()
        {
            var result = await _admissionTypeService.GetAdmissionTypeJson();
            return Ok(new { items = result });
        }


        [HttpGet("alumnos/get")]
        public async Task<IActionResult> GetStudents(Guid? sid)
        {
            var result = await _studentService.GetStudentJson(sid);
            return Ok(new { items = result });
        }


        [HttpGet("facultades/get")]
        public async Task<IActionResult> GetFaculties(string q)
        {
            var result = await _facultyService.GetAllAsSelect2ClientSide();
            return Ok(new
            {
                items = result
            });
        }

        [HttpGet("facultades/v2/get")]
        public async Task<IActionResult> GetFacultiesAll()
        {
            var data = await _facultyService.GetAllAsSelect2ClientSide2(true);
            var result = new
            {
                items = data
            };

            return Ok(result);
        }

        [HttpGet("facultades/{id}/carreras/get")]
        public async Task<IActionResult> GetFacultyCareers(Guid id)
        {
            var careers = await _careerService.GetAllAsSelect2ClientSide(id);

            var result = new
            {
                items = careers
            };

            return Ok(result);
        }

        [HttpGet("facultades/{id}/carreras/v2/get")]
        public async Task<IActionResult> GetFacultyCareersAll(Guid id)
        {
            var careers = await _careerService.GetAllAsSelect2ClientSide(id, true);

            var result = new
            {
                items = careers
            };

            return Ok(result);
        }

        [HttpGet("tiposaulas/get")]
        public async Task<IActionResult> GetClassroomTypes()
        {
            var result = await _classroomTypeService.GetClassroomTypes();
            return Ok(new { items = result });
        }

        [AllowAnonymous]
        [HttpGet("sedes/get")]
        public async Task<IActionResult> GetCampuses()
        {
            var result = await _campusService.GetAllAsSelect2ClientSide();
            return Ok(new { items = result });
        }

        [AllowAnonymous]
        [HttpGet("sedes/{cid}/carreras/get")]
        public async Task<IActionResult> GetCampusCareers(Guid cid)
        {
            var result = await _campusCareerService.GetCareerSelect2ByCampusId(cid);
            return Ok(new { items = result });
        }

        [HttpGet("sedes/{id}/pabellones/get")]
        public async Task<IActionResult> GetBuildings(Guid id)
        {
            var result = await _buildingService.GetBuildingsSelect2ClientSide(id);
            return Ok(new { items = result });
        }

        [HttpGet("sedes/pabellones/get")]
        public async Task<IActionResult> GetBuildings()
        {
            var result = await _buildingService.GetBuildingsSelect2ClientSide();
            return Ok(new { items = result });
        }

        //[HttpGet("asignaturas/get")]
        //public async Task<IActionResult> GetSimulationSubjects()
        //{
        //    var result = await _simulationSubjectService.GetSimulationSubjectsJson();
        //    return Ok(new { items = result });
        //}

        //[HttpGet("asignaturas_admision/get")]
        //public async Task<IActionResult> GetAdmissionSubjects()
        //{
        //    var result = await _admissionSubjectService.GetSubjects();
        //    return Ok(new { items = result });
        //}

        //[HttpGet("asignaturas/{id}/areas/get")]
        //public async Task<IActionResult> GetAreas(Guid id)
        //{
        //    var result = await _simulationSubjectAreaService.GetAreasJson(id);
        //    return Ok(new { items = result });
        //}

        //[HttpGet("asignaturas_admision/{id}/areas/get")]
        //public async Task<IActionResult> GetAdmissionAreas(Guid id)
        //{
        //    var result = await _admissionSubjectAreaService.GetAdmissionAreasJson(id);
        //    return Ok(new { items = result });
        //}

        [HttpGet("tramites/get")]
        public async Task<IActionResult> GetProcedures(string term)
        {
            var procedures = await _procedureService.GetProcedureJson(term);

            var result = new
            {
                items = procedures
            };

            return Ok(result);
        }

        [HttpGet("cursos/tipos/get")]
        public async Task<IActionResult> GetCourseTypes()
        {
            var result = await _courseTypeService.GetCourseTypesJson();
            return Ok(new { items = result });
        }

        [HttpGet("alumno/tipos/v2/get")]
        public IActionResult GetStudentTypesAll(Guid id)
        {
            var dic = CORE.Helpers.ConstantHelpers.Student.States.VALUES;
            var types = CORE.Helpers.ConstantHelpers.Student.States.VALUES
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                }).ToList();
            types.Insert(0, new { id = -1, text = "Todas" });

            var result = new
            {
                items = types
            };

            return Ok(result);
        }

        [HttpGet("areas-curriculares/get")]
        public async Task<IActionResult> GetCurriculumAreas(string q)
        {
            var result = await _curriculumAreaService.GetCurriculumAreasJson(q);
            return Ok(new
            {
                items = result
            });
        }

        [HttpGet("tipos-evaluaciones/get")]
        public async Task<IActionResult> GetEvaluationTypes()
        {
            var result = await _evaluationTypeService.GetEvaluationTypeJson();
            return Ok(new { items = result });
        }

        [AllowAnonymous]
        [HttpGet("colegios/v2/get")]
        public async Task<IActionResult> GetSchoolsV2(string term, int type, Guid? departmentId, Guid? provinceId)
        {
            var result = await _schoolService.GetSelect2ServerSide(term, type, departmentId, provinceId);
            return Ok(new { items = result });
        }

        [AllowAnonymous]
        [HttpGet("canales/get")]
        public async Task<IActionResult> GetPreuniversitaryChannels()
        {
            var data = await _preuniversitaryChannelService.GetAll();

            var result = data
                .OrderBy(x => x.Name)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                })
                .ToList();

            return Ok(new { items = result });
        }
    }
}
