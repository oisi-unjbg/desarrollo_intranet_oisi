using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Controllers
{
    [Authorize]
    public class JsonController : BaseController
    {
        private readonly IApplicationTermService _applicationTermService;
        private readonly IApplicationTermCampusService _applicationTermCampusService;
        private readonly IAcademicProgramService _academicProgramService;
        private readonly IFacultyService _facultyService;
        private readonly ICareerService _careerService;
        private readonly IProcedureService _procedureService;
        private readonly IStudentService _studentService;
        private readonly IAdmissionTypeService _admissionTypeService;
        private readonly ITermService _termService;
        private readonly IUserService _userService;
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly ICourseTermService _courseTermService;
        private readonly ITeacherService _teacherService;
        private readonly ICampusService _campusService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly IAreaService _areaService;
        private readonly IClassroomService _classroomService;
        private readonly IClassroomTypeService _classroomTypeService;
        private readonly ICampusCareerService _campusCareerService;
        private readonly IBuildingService _buildingService;
        private readonly ICourseTypeService _courseTypeService;
        private readonly ISelect2Service _select2Service;
        private readonly ICurriculumAreaService _curriculumAreaService;
        private readonly IEvaluationTypeService _evaluationTypeService;
        private readonly IChannelService _channelService;
        private readonly IChannelCareerService _channelCareerService;
        private readonly IApplicationTermAdmissionTypeService _applicationTermAdmissionTypeService;
        private readonly ICareerTermService _careerTermService;
        private readonly IVacantService _vacantService;
        private readonly IPostulantService _postulantService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly ISchoolService _schoolService;
        private readonly IAdmissionExamService _admissionExamService;

        public JsonController(
            ITermService termService,
            IUserService userService,
            IApplicationTermService applicationTermService,
            IApplicationTermCampusService applicationTermCampusService,
            IFacultyService facultyService,
            ICareerService careerService,
            IProcedureService procedureService,
            IStudentService studentService,
            IAdmissionTypeService admissionTypeService,
            ICountryService countryService,
            IDepartmentService departmentService,
            IProvinceService provinceService,
            IDistrictService districtService,
            ICampusService campusService,
            IAcademicProgramService academicProgramService,
            ICourseTermService courseTermService,
            ITeacherService teacherService,
            ITeacherSectionService teacherSectionService,
            IAreaService areaService,
            IClassroomService classroomService,
            IClassroomTypeService classroomTypeService,
            ICampusCareerService campusCareerService,
            IBuildingService buildingService,
            ICourseTypeService courseTypeService,
            ISelect2Service select2Service,
            ICurriculumAreaService curriculumAreaService,
            IEvaluationTypeService evaluationTypeService,
            IChannelService channelService,
            IChannelCareerService channelCareerService,
            IApplicationTermAdmissionTypeService applicationTermAdmissionTypeService,
            ICareerTermService careerTermService,
            IVacantService vacantService,
            IPostulantService postulantService,
            ISchoolService schoolService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IAdmissionExamService admissionExamService
            ) : base()
        {
            _termService = termService;
            _userService = userService;
            _applicationTermService = applicationTermService;
            _applicationTermCampusService = applicationTermCampusService;
            _facultyService = facultyService;
            _careerService = careerService;
            _procedureService = procedureService;
            _studentService = studentService;
            _admissionTypeService = admissionTypeService;
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _campusService = campusService;
            _courseTermService = courseTermService;
            _teacherService = teacherService;
            _teacherSectionService = teacherSectionService;
            _areaService = areaService;
            _classroomService = classroomService;
            _classroomTypeService = classroomTypeService;
            _campusCareerService = campusCareerService;
            _buildingService = buildingService;
            _courseTypeService = courseTypeService;
            _select2Service = select2Service;
            _curriculumAreaService = curriculumAreaService;
            _evaluationTypeService = evaluationTypeService;
            _channelService = channelService;
            _channelCareerService = channelCareerService;
            _academicProgramService = academicProgramService;
            _applicationTermAdmissionTypeService = applicationTermAdmissionTypeService;
            _careerTermService = careerTermService;
            _vacantService = vacantService;
            _postulantService = postulantService;
            _storageCredentials = storageCredentials;
            _schoolService = schoolService;
            _admissionExamService = admissionExamService;
        }
        /// <summary>
        /// Obtiene los periodos académicos
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [AllowAnonymous]
        [HttpGet("periodos/get")]
        public async Task<IActionResult> GetTerms()
        {
            var result = await _termService.GetSelect2Terms();
            var active = await _termService.GetActiveTerm();
            return Ok(new { items = result, selected = (active?.Id.ToString()) });
        }

        /// <summary>
        /// Obtiene una lista de periodos de aplicación activos por postulante
        /// </summary>
        /// <param name="postulantId">Identificador del postulante</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("periodos-admission/activos/no-inscrito/{postulantId}/get")]
        public async Task<IActionResult> GetAdmissionTermPostulantNotInscribed(Guid postulantId)
        {
            var postulant = await _postulantService.GetPostulantById(postulantId);

            var dni = "";

            if (postulant != null)
            {
                dni = postulant.Document;
            }

            var result = await _postulantService.GetApplicationTermsActiveByDni(dni);

            return Ok(result);
        }

        [HttpGet("periodos-admision/no-inscrito/{document}/get")]
        public async Task<IActionResult> GetApplicationTermsPostulantNotInscribedByDocument(string document)
        {
            var result = await _postulantService.GetApplicationTermsActiveByDni(document);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de periodos de aplicación
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="hasAll">Indicador de si lleva el Todos en el select</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("periodos-admision/get")]
        public async Task<IActionResult> GetAdmissionTerms(Guid? termId = null, bool hasAll = false)
        {
            if (termId == null && termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                termId = term.Id;
            }

            var applicationTerms = await _applicationTermService.GetAllApplicationTermsWithData(termId);

            var result = applicationTerms
                .OrderByDescending(x => x.Term.Year)
                .ThenByDescending(x => x.Term.Number)
                .ThenBy(x => x.Name)
                .Select(x => new
                {
                    id = x.Id,
                    text = $"{x.Term.Name} - {x.Name}"
                })
                .ToList();

            if (hasAll)
            {
                result.Insert(0, new { id = Guid.Empty, text = "Todos" });
            }

            var active = applicationTerms.FirstOrDefault(x => x.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE);

            return Ok(new { items = result, selected = (active?.Id.ToString()) });
        }

        /// <summary>
        /// Obtiene los periodos de aplicación activo
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("periodos-admision/activos/get")]
        public async Task<IActionResult> GetActiveAdmissionTerms()
        {
            var applicationTerms = await _applicationTermService.GetAllApplicationTermsWithData();

            var result = applicationTerms
                .Where(x => x.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE)
                .Select(x => new
                {
                    id = x.Id,
                    text = $"{x.Term.Name} - {x.Name}"
                })
                .ToList();

            var active = applicationTerms.FirstOrDefault(x => x.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE);

            return Ok(new { items = result, selected = (active?.Id.ToString()) });
        }

        /// <summary>
        /// Obtiene las escuelas por periodo de aplicación
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo aplicación</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("periodo-admision/{applicationTermId}/carreras/get")]
        public async Task<IActionResult> GetApplicationTermCareers(Guid applicationTermId)
        {
            var result = (await _careerTermService.GetCareersByTermInclude(applicationTermId))
                .Select(c => new
                {
                    id = c.CareerId,
                    text = c.Career.Name
                })
                .OrderBy(x => x.text)
                .Distinct()
                .ToList();

            return Ok(new
            {
                items = result.ToList()
            });
        }

        /// <summary>
        /// Obtiene los tipos de admisión por periodo de aplicación
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo aplicación</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("periodo-admision/{applicationTermId}/modalidades/get")]
        public async Task<IActionResult> GetApplicationTermAdmissionTypes(Guid applicationTermId)
        {
            var result = (await _applicationTermAdmissionTypeService.GetAllByApplicationTermId(applicationTermId))
                .Select(c => new
                {
                    id = c.AdmissionTypeId,
                    text = c.AdmissionType.Name
                })
                .OrderBy(x => x.text)
                .ToList();

            return Ok(new
            {
                items = result.ToList()
            });
        }

        /// <summary>
        /// Obtiene los periodos académicos por curso
        /// </summary>
        /// <param name="cid">Identificador del curso</param>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("cursos/{cid}/periodos/get")]
        public async Task<IActionResult> GetCourseTerms(Guid cid, string q)
        {
            var result = (await _courseTermService.GetAll())
                .Where(c => c.CourseId.Equals(cid))
                .Select(c => new
                {
                    id = c.TermId,
                    text = c.Term.Name
                }).AsQueryable();

            if (!string.IsNullOrEmpty(q))
                result = result.Where(x => x.text.Contains(q));

            return Ok(new
            {
                items = result.ToList()
            });
        }

        /// <summary>
        /// Obtiene el periodos académicos
        /// </summary>
        /// <param name="pid">Identificador del periodo académico</param>
        /// <returns>Retorna una lista en formato de select</returns>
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

        /// <summary>
        /// Obtiene los docentes
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <returns></returns>
        [HttpGet("profesores/get")]
        public async Task<IActionResult> GetTeachers(string q)
        {
            var result = await _teacherService.GetAllAsSelect2ClientSide(keyWord: q);

            return Ok(new
            {
                items = result,
            });
        }

        /// <summary>
        /// Obtiene el personal que no es docente
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("personal/get")]
        public async Task<IActionResult> GetTeachersV2()

        {
            var parameter = _select2Service.GetRequestParameters();
            var result = await _userService.Select2WithOutStudentRole(parameter, parameter.SearchTerm);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el profesor
        /// </summary>
        /// <param name="id">Identificador del docente</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("profesores/{id}/get")]
        public async Task<IActionResult> GetTeacher(string id)
        {
            var result = await _teacherService.GetTeacherJsonByUserId(id);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los profesores por Nombre
        /// </summary>
        /// <param name="term">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("profesores/ajax/get")]
        public async Task<IActionResult> GetTeachersAjax(string term)
        {
            var result = await _teacherService.SearchTeacherByTerm(term);

            return Ok(new
            {
                items = result,
            });
        }

        /// <summary>
        /// Obtiene los profesores por sección
        /// </summary>
        /// <param name="sid">Identificador de la sección</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("seccion/{sid}/profesores/get")]
        public async Task<IActionResult> GetSectionTeachers(Guid sid)
        {
            var result = (await _teacherSectionService.GetAllBySection(sid))
                .Select(ts => new
                {
                    id = ts.TeacherId,
                    text = ts.Teacher.User.FullName
                }).ToList();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene las escuelas profesionales
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [AllowAnonymous]
        [HttpGet("carreras/get")]
        public async Task<IActionResult> GetCareers(string q)
        {
            var result = (await _careerService.GetAll())
                .Select(c => new
                {
                    id = c.Id,
                    text = c.Name
                }).AsQueryable();

            if (!string.IsNullOrEmpty(q))
                result = result.Where(c => c.text.Equals(q));

            return Ok(new
            {
                items = result.OrderBy(x => x.text).ToList()
            });
        }

        /// <summary>
        /// Obtiene las areas y escuelas profesionales
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("areascarreras/get")]
        public async Task<IActionResult> GetAreasAndCareers()
        {
            var careers = (await _careerService.GetAll())
                .Select(c => new
                {
                    id = c.Id,
                    text = c.Name
                }).ToList();
            var areas = await _areaService.GetAreasSelect2ClientSide();

            var result = new
            {
                items = new object[] {
                    new { text = "Áreas", children = areas },
                    new { text = "Carreras", children = careers }
                }
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene los programas academicos por escuela profesional
        /// </summary>
        /// <param name="id">Identificador de escuela profesional</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("carrera/{id}/programas-academicos/get")]
        public async Task<IActionResult> GetCareerAcademicPrograms(Guid id)
        {
            var programs = await _academicProgramService.GetCareerAcademicProgramsJson(id);

            var result = new
            {
                items = programs
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene los programas academicos
        /// </summary>
        /// <param name="selectedId">Identificador del programa académico seleccionado</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [AllowAnonymous]
        [HttpGet("programas-academicos/get")]
        public async Task<IActionResult> GetAcademicPgroams(Guid? selectedId = null)
        {
            var result = await _academicProgramService.GetAcademicProgramByCareerSelect2ClientSide(null, selectedId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene las Areas o Escuelas profesionales
        /// </summary>
        /// <param name="id">Identificador del Area</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("areascarreras/{id}/get")]
        public async Task<IActionResult> GetAreaOrCareer(Guid id)
        {
            var a = (await _areaService.Get(id));
            var area = new
            {
                id = a.Id,
                text = a.Name
            };

            if (area == null)
            {
                var c = (await _careerService.Get(id));
                var career = new
                {
                    id = c.Id,
                    text = c.Name
                };

                return Ok(career);
            }

            return Ok(area);
        }

        /// <summary>
        /// Obtiene las aulas
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("aulas/get")]
        public async Task<IActionResult> GetClassrooms(string q)
        {
            var result = await _classroomService.GetClassroomsSelect2ClientSide();

            if (!string.IsNullOrEmpty(q))
                result = result.Where(c => c.Text.Contains(q));

            return Ok(new { items = result.OrderBy(c => c.Text).ToList() });
        }

        /// <summary>
        /// Obtiene la informacion de un aula
        /// </summary>
        /// <param name="id">Identificador del aula</param>
        /// <returns>Retorna una lista en formato de select</returns>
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

        /// <summary>
        /// Obtiene las Aulas
        /// </summary>
        /// <param name="term">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("aulas/v2/get")]
        public async Task<IActionResult> GetClassroomsWithCampus(string term)
        {
            var result = await _classroomService.GetClassroomsWithDataSelect2ClientSide(search: term);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los paises
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [AllowAnonymous]
        [HttpGet("paises/get")]
        public async Task<IActionResult> GetCountries(string q)
        {
            var qry = (await _countryService.GetAll())
                .Select(c => new
                {
                    id = c.Id,
                    text = c.Name,
                    flag = c.Code
                }).AsQueryable();

            if (!string.IsNullOrEmpty(q))
                qry = qry.Where(c => c.text.Contains(q));

            var result = new
            {
                items = qry.ToList(),
                peru = qry.Where(x => x.text.ToLower().Equals("perú")).Select(x => x.id).FirstOrDefault()
            };

            return Ok(result);
        }
        /// <summary>
        /// Obtiene los departamentos por pais
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <param name="countryCode">Codigo de pais</param>
        /// <param name="countryId">Identificador del pais</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [AllowAnonymous]
        [HttpGet("departamentos/get")]
        public async Task<IActionResult> GetDepartments(string q, string countryCode, Guid? countryId)
        {
            var result = (await _departmentService.GetAll())
                .Select(d => new
                {
                    id = d.Id,
                    countryCode = (d.Country != null) ? d.Country.Code : null,
                    countryId = d.CountryId,
                    text = d.Name
                }).AsQueryable();

            if (!string.IsNullOrEmpty(countryCode))
                result = result.Where(d => d.countryCode.Equals(countryCode));

            if (!string.IsNullOrEmpty(q))
                result = result.Where(d => d.text.Contains(q));

            if (countryId != null)
                result = result.Where(d => d.countryId == countryId);

            return Ok(new { items = result.OrderBy(d => d.text).ToList() });
        }

        /// <summary>
        /// Obtiene las provincias por departamento
        /// </summary>
        /// <param name="did">Identificador del departamento</param>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [AllowAnonymous]
        [HttpGet("departamentos/{did}/provincias/get")]
        public async Task<IActionResult> GetProvinces(Guid did, string q)
        {
            var result = (await _provinceService.GetAll())
                .Where(p => p.DepartmentId.Equals(did))
                .Select(p => new
                {
                    id = p.Id,
                    text = p.Name
                }).AsQueryable();

            if (!string.IsNullOrEmpty(q))
                result = result.Where(p => p.text.Contains(q));

            return Ok(new { items = result.OrderBy(p => p.text).ToList() });
        }

        /// <summary>
        /// Obtiene los distritos por provincia
        /// </summary>
        /// <param name="pid">Identificador de la provincia</param>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [AllowAnonymous]
        [HttpGet("departamentos/{did}/provincias/{pid}/distritos/get")]
        public async Task<IActionResult> GetDistricts(Guid pid, string q)
        {
            var result = (await _districtService.GetAll())
                .Where(d => d.ProvinceId.Equals(pid))
                .Select(d => new
                {
                    id = d.Id,
                    text = d.Name
                }).AsQueryable();

            if (!string.IsNullOrEmpty(q))
                result = result.Where(d => d.text.Contains(q));

            return Ok(new { items = result.OrderBy(d => d.text).ToList() });
        }

        /// <summary>
        /// Obtiene los tipo de admisión
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [AllowAnonymous]
        [HttpGet("tiposadmision/get")]
        public async Task<IActionResult> GetAdmissionTypes()
        {
            var result = (await _admissionTypeService.GetAllAdmissionTypes())
                .Where(at => at.IsPermanent)
                .OrderBy(x => x.Name)
                .Select(at => new
                {
                    id = at.Id,
                    text = at.Name
                }).ToList();

            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los tipo de admisión por usuario logeado
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [AllowAnonymous]
        [HttpGet("tiposadmision/v2/get")]
        public async Task<IActionResult> GetAdmissionTypesv2()
        {
            var result = await _admissionTypeService.GetAdmissionTypesSelect2ClientSide(true);

            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los alumnos por sección
        /// </summary>
        /// <param name="sid">Identificador de la sección</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("alumnos/get")]
        public async Task<IActionResult> GetStudents(Guid? sid)
        {
            var result = (await _studentService.GetAllBySectionId(sid.Value))
                .Select(s => new
                {
                    id = s.Id,
                    text = s.User.FullName
                }).ToList();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene las facultades
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("facultades/get")]
        public async Task<IActionResult> GetFaculties(string q)
        {
            var result = (await _facultyService.GetAll())
                .Select(f => new
                {
                    id = f.Id,
                    text = f.Name
                }).AsQueryable();

            if (!string.IsNullOrEmpty(q))
                result = result.Where(x => x.text.Contains(q));

            return Ok(new
            {
                items = result.ToList()
            });
        }

        /// <summary>
        /// Obtiene las facultades con la opcion "Todos"
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("facultades/v2/get")]
        public async Task<IActionResult> GetFacultiesAll()
        {
            var faculties = await _facultyService.GetAllAsSelect2ClientSide(true);

            var result = new
            {
                items = faculties
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene las facultades con la opcion "Todos" y por usuario logeado
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("facultades/v3/get")]
        public async Task<IActionResult> GetFacultiesAllWithUser()
        {
            var faculties = await _facultyService.GetAllAsSelect2ClientSide(true, User);

            var result = new
            {
                items = faculties
            };

            return Ok(result);
        }
        /// <summary>
        /// Obtiene las escuelas profesionales por facultad
        /// </summary>
        /// <param name="id">Identificador de la facultad</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("facultades/{id}/carreras/get")]
        public async Task<IActionResult> GetFacultyCareers(Guid id)
        {
            var careers = await _careerService.GetAllAsSelect2ClientSide(facultyId: id);

            var result = new
            {
                items = careers
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene las escuelas profesionales por facultad con la opción de "Todos"
        /// </summary>
        /// <param name="id">Identificador de la facultad</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("facultades/{id}/carreras/v2/get")]
        public async Task<IActionResult> GetFacultyCareersAll(Guid id)
        {
            var careers = await _careerService.GetAllAsSelect2ClientSide(facultyId: id, includeTitle: true);
            var result = new
            {
                items = careers
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene los tipos de aula
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("tiposaulas/get")]
        public async Task<IActionResult> GetClassroomTypes()
        {
            var result = (await _classroomTypeService.GetAll())
                .Select(ct => new
                {
                    id = ct.Id,
                    text = ct.Name
                }).ToList();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene todos los campus/sedes
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [AllowAnonymous]
        [HttpGet("sedes/get")]
        public async Task<IActionResult> GetCampuses()
        {
            var result = await _campusService.GetAllAsSelect2ClientSide();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los campos asociados al proceso de admisión
        /// </summary>
        /// <param name="applicationTermId">Identificador del periodo de applicación al proceso de admisión</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet("sedes-examen/{applicationTermId}/get")]
        public async Task<IActionResult> GetExamCampuses(Guid applicationTermId)
        {
            var result = await _applicationTermCampusService.GetCampusByApplicationTermSelect(applicationTermId, 1);
            return Ok(new { items = result });
        }

        [AllowAnonymous]
        [HttpGet("sedes-postular/{applicationTermId}/get")]
        public async Task<IActionResult> GetApplyCampuses(Guid applicationTermId)
        {
            var result = await _applicationTermCampusService.GetCampusByApplicationTermSelect(applicationTermId, 2);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los campus/sedes por escuela profesional
        /// </summary>
        /// <param name="cid">Identificador de la escuela profesional</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [AllowAnonymous]
        [HttpGet("sedes/{cid}/carreras/get")]
        public async Task<IActionResult> GetCampusCareers(Guid cid)
        {
            var result = await _campusCareerService.GetCareerSelect2ByCampusId(cid);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene una lista de vacantes por filtros
        /// </summary>
        /// <param name="cid">Identificador de la escuela profesional</param>
        /// <param name="AppTermAdmissionTypeId">Identificador del tipo de admisión para el periodo de aplicación</param>
        /// <returns>Retorna una lista en formato de select</returns>

        [AllowAnonymous]
        [HttpGet("vacantes/{applicationTermId}/carreras/get")]
        public async Task<IActionResult> GetApplicationTermCareerVacants(Guid applicationTermId)
        {
            var result = await _vacantService.GetAvailableCareersSelect2(applicationTermId);
            return Ok(new { items = result });
        }

        [AllowAnonymous]
        [HttpGet("vacantes/{applicationTermId}/carreras/{careerId}/programas/get")]
        public async Task<IActionResult> GetCareerVacantsAcademicPrograms(Guid applicationTermId, Guid careerId)
        {
            var result = await _vacantService.GetAcademicProgramVacantsSelect2(applicationTermId, careerId);
            return Ok(new { items = result });
        }


        [AllowAnonymous]
        [HttpGet("vacantes/{applicationTermId}/carreras/{careerId}/programas/{academicProgramId}/sedes/get")]
        public async Task<IActionResult> GetVacantsAvailableCampuses(Guid applicationTermId, Guid careerId, Guid academicProgramId)
        {
            var result = await _vacantService.GetAvailableCampusesSelect2(applicationTermId, careerId, academicProgramId);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los programs academicos por sede/campus
        /// </summary>
        /// <param name="cid">Identificador del campus/sede</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [AllowAnonymous]
        [HttpGet("sedes/{cid}/programas-academicos/get")]
        public async Task<IActionResult> GetCampusAcademicPrograms(Guid cid)
        {
            var result = await _academicProgramService.GetAcademicProgramByCampusIdSelect2ClientSide(cid);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los pabellones por sede/campus
        /// </summary>
        /// <param name="id">Identificador de la sede/campus</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("sedes/{id}/pabellones/get")]
        public async Task<IActionResult> GetBuildings(Guid id)
        {
            var result = (await _buildingService.GetAllByCampusId(id))
                .Select(b => new
                {
                    id = b.Id,
                    text = b.Name
                }).ToList();
            return Ok(new { items = result });
        }
        /// <summary>
        /// Obtiene todos los pabellones
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("sedes/pabellones/get")]
        public async Task<IActionResult> GetBuildings()
        {

            var result = (await _buildingService.GetAll())
                        .Select(b => new
                        {
                            id = b.Id,
                            text = $"{b.Campus.Name}-{b.Name}"
                        }).OrderBy(x => x.text).ToList();
            return Ok(new { items = result });
        }
        /// <summary>
        /// Obtiene los tramites por filtro
        /// </summary>
        /// <param name="term">texto de busqueda</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("tramites/get")]
        public async Task<IActionResult> GetProcedures(string term)
        {
            var qry = await _procedureService.GetAll();

            if (term != null) qry = qry.Where(x => x.Name.Contains(term));

            var procedures = qry
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).OrderBy(x => x.text).ToList();

            var result = new
            {
                items = procedures
            };
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los tipos de cursos
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("cursos/tipos/get")]
        public async Task<IActionResult> GetCourseTypes()
        {
            var result = await _courseTypeService.GetCourseTypesJson();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los estados de los alumnos
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("alumno/tipos/v2/get")]
        public IActionResult GetStudentTypesAll()
        {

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

        /// <summary>
        /// Obtiene las areas curriculares
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("areas-curriculares/get")]
        public async Task<IActionResult> GetCurriculumAreas(string q)
        {
            var result = await _curriculumAreaService.GetCurriculumAreasJson(q);

            return Ok(new
            {
                items = result
            });
        }

        /// <summary>
        /// Obtiene los tipos de evaluaciones
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("tipos-evaluaciones/get")]
        public async Task<IActionResult> GetEvaluationTypes()
        {
            var result = await _evaluationTypeService.GetEvaluationTypeJson();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los canales de admisión
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [AllowAnonymous]
        [HttpGet("canales/get")]
        public async Task<IActionResult> GetChannels(string q)
        {
            var result = (await _channelService.GetAllOnlyWithCareers())
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                })
                .OrderBy(x => x.text)
                .AsQueryable();

            if (!string.IsNullOrEmpty(q))
                result = result.Where(x => x.text.Contains(q));

            return Ok(new
            {
                items = result.OrderBy(x => x.text).ToList()
            });
        }

        /// <summary>
        /// Obtiene los canales por escuelas y filtros
        /// </summary>
        /// <param name="id">Identificador del canal</param>
        /// <param name="appTermAdmissionTypeId">Identificador de la tipo de admisión por periodo de aplicación</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [AllowAnonymous]
        [HttpGet("canales/{id}/carreras/get")]
        [HttpGet("canales/{id}/carreras/get/{appTermAdmissionTypeId}")]
        public async Task<IActionResult> GetChannelCareers(Guid id, Guid? appTermAdmissionTypeId)
        {
            var careers = (await _channelCareerService.GetAllByChannelId(id, appTermAdmissionTypeId))
                .Select(c => new
                {
                    id = c.CareerId,
                    text = c.Career.Name
                }).OrderBy(x => x.text).ToList();

            var result = new
            {
                items = careers
            };

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("canales/{id}/carreras/get/{applicationTermId}/{admissionTypeId}")]
        public async Task<IActionResult> GetChannelCareers(Guid id, Guid applicationTermId, Guid admissionTypeId)
        {
            var careers = (await _channelCareerService.GetAllByChannelId(id, applicationTermId, admissionTypeId))
                .Select(c => new
                {
                    id = c.CareerId,
                    text = c.Career.Name
                }).OrderBy(x => x.text).ToList();

            var result = new
            {
                items = careers
            };

            return Ok(result);
        }

        /// <summary>
        /// obtiene los canales por escuela profesionales segun canal
        /// </summary>
        /// <param name="id">Identificador del canal</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [AllowAnonymous]
        [HttpGet("canales/{id}/programas-academicos/get")]
        public async Task<IActionResult> GetChannelAcademicPrograms(Guid id)
        {
            var data = await _channelCareerService.GetAcademicProgramsSelect2ByChannelId(id);
            var result = new
            {
                items = data
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene los periodos de aplicación
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("procesos-admision/get")]
        public async Task<IActionResult> GetApplicationTermSelect2()
        {
            var result = await _applicationTermService.GetApplicationTermWithTerm();
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("colegios/get")]
        public async Task<IActionResult> GetSchools()
        {
            var result = await _schoolService.GetSelect2ClientSide();
            return Ok(new { items = result });
        }

        [AllowAnonymous]
        [HttpGet("colegios/v2/get")]
        public async Task<IActionResult> GetSchoolsV2(string term, int type, Guid? departmentId, Guid? provinceId)
        {
            var result = await _schoolService.GetSelect2ServerSide(term, type, departmentId, provinceId);
            return Ok(new { items = result });
        }

        [HttpGet("proceso-admision/{applicationTermId}/examenes/get")]
        public async Task<IActionResult> GetApplicationTermExams(Guid applicationTermId)
        {
            var data = await _admissionExamService.GetByApplicationTermId(applicationTermId);
            var result = data
                .Select(x => new
                {
                    text = x.Name,
                    id = x.Id
                })
                .ToList();

            return Ok(new { items = result });
        }

        [HttpGet("procesos-activos/examenes/get")]
        public async Task<IActionResult> GetActiveApplicationTermExams()
        {
            var data = await _admissionExamService.GetActiveApplicationTermsExams();
            var result = data
                .Select(x => new
                {
                    text = x.Name,
                    id = x.Id
                })
                .ToList();

            return Ok(new { items = result });
        }


        [HttpGet("estado-constancia/get")]
        public IActionResult GetProofOfIncomeStatus()
        {
            var data = ConstantHelpers.PROOF_OF_INCOME_STATUS.VALUES
                .OrderBy(x => x.Key)
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();

            return Ok(data);
        }
    }
}
