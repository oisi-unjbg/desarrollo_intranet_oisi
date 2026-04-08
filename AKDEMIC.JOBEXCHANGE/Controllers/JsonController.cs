using AKDEMIC.JOBEXCHANGE.Helpers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Degree.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using System.IO;
using AKDEMIC.CORE.Options;
using Microsoft.Extensions.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using System.Collections.Generic;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.CORE.Structs;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using static AKDEMIC.JOBEXCHANGE.Controllers.AccountController;
using AKDEMIC.JOBEXCHANGE.ViewModels.StudentGraduatedStaticSurveyViewModels;

namespace AKDEMIC.JOBEXCHANGE.Controllers
{
    [AllowAnonymous]
    public class JsonController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly IEventTypeService _eventTypeService;
        private readonly IRegistryPatternService _registryPatternService;
        private readonly IStudentAcademicEducationService _studentAcademicEducationService;
        private readonly IStudentAbilityService _studentAbilityService;
        private readonly IStudentCertificateService _studentCertificateService;
        private readonly IStudentLanguageService _studentLanguageService;
        private readonly IStudentExperienceService _studentExperienceService;
        private readonly ICurriculumVitaeService _curriculumVitaeService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IAcademicProgramService _academicProgramService;
        private readonly ITermService _termService;
        private readonly ITeacherService _teacherService;
        private readonly IRoleService _roleService;
        private readonly IAbilityService _abilityService;
        private readonly ILanguageService _languageService;
        private readonly ICareerService _careerService;
        private readonly IUserService _userService;
        private readonly ICoordinatorCareerService _coordinatorCareerService;
        private readonly ICompanyService _companyService;
        private readonly IJobOfferApplicationService _jobOfferApplicationService;
        private readonly ISurveyService _surveyService;
        private readonly ICompanyTypeService _companyTypeService;
        private readonly ICompanySizeService _companySizeService;
        private readonly ISectorService _sectorService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly ISelect2Service _select2Service;
        private readonly IEconomicActivitySectionService _economicActivitySectionService;
        private readonly IEconomicActivityDivisionService _economicActivityDivisionService;
        private readonly IEconomicActivityService _economicActivityService;
        private readonly IFacultyService _facultyService;


        public JsonController(
            UserManager<ApplicationUser> userManager,
            IStudentService studentService,
            IRegistryPatternService registryPatternService,
            IEventTypeService eventTypeService,
            IStudentAcademicEducationService studentAcademicEducationService,
            IStudentAbilityService studentAbilityService,
            IStudentCertificateService studentCertificateService,
            IStudentLanguageService studentLanguageService,
            IStudentExperienceService studentExperienceService,
            ICurriculumVitaeService curriculumVitaeService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IAcademicProgramService academicProgramService,
             ISelect2Service select2Service,
            ITermService termService,
            ITeacherService teacherService,
            IRoleService roleService,
            IAbilityService abilityService,
            ILanguageService languageService,
            ICareerService careerService,
            IUserService userService,
            ICoordinatorCareerService coordinatorCareerService,
            ICompanyService companyService,
            IJobOfferApplicationService jobOfferApplicationService,
            ISurveyService surveyService,
            ICompanyTypeService companyTypeService,
            ICompanySizeService companySizeService,
            ISectorService sectorService,
            IDepartmentService departmentService,
            IProvinceService provinceService,
            IDistrictService districtService,
            IEconomicActivitySectionService economicActivitySectionService,
            IEconomicActivityDivisionService economicActivityDivisionService,
            IEconomicActivityService economicActivityService,
            IFacultyService facultyService
            ) : base(userManager)
        {

            _studentService = studentService;
            _eventTypeService = eventTypeService;
            _registryPatternService = registryPatternService;
            _studentAcademicEducationService = studentAcademicEducationService;
            _studentAbilityService = studentAbilityService;
            _studentCertificateService = studentCertificateService;
            _studentLanguageService = studentLanguageService;
            _studentExperienceService = studentExperienceService;
            _curriculumVitaeService = curriculumVitaeService;
            _storageCredentials = storageCredentials;
            _academicProgramService = academicProgramService;
            _termService = termService;
            _teacherService = teacherService;
            _roleService = roleService;
            _abilityService = abilityService;
            _languageService = languageService;
            _careerService = careerService;
            _userService = userService;
            _coordinatorCareerService = coordinatorCareerService;
            _companyService = companyService;
            _jobOfferApplicationService = jobOfferApplicationService;
            _surveyService = surveyService;
            _companyTypeService = companyTypeService;
            _companySizeService = companySizeService;
            _sectorService = sectorService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _select2Service = select2Service;
            _economicActivitySectionService = economicActivitySectionService;
            _economicActivityDivisionService = economicActivityDivisionService;
            _economicActivityService = economicActivityService;
            _facultyService = facultyService;
        }

        [HttpGet("facultades/v2/get")]
        public async Task<IActionResult> GetFacultiesSelect2()
        {
            var result = await _facultyService.GetAllAsSelect2ClientSide();
            return Ok(result);
        }

        [HttpGet("api/obtener-empresa")]
        public async Task<IActionResult> GetCompanyData(string ruc)
        {
            return BadRequest("No puedes utilizar este API");

        }

        /// <summary>
        /// Obtiene los roles especificados para anuncios 
        /// Alumnos, Coordinador de seguimiento, Empresa
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("roles-anuncios")]
        public async Task<IActionResult> GetAll()
        {
            var data = await _roleService.GetAll();
            var result = data
                .Where(x => x.Name == ConstantHelpers.ROLES.STUDENTS ||
                            x.Name == ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR ||
                            x.Name == ConstantHelpers.ROLES.ENTERPRISE)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los tipos de inscripcion de eventos
        /// </summary>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpGet("tipos-de-eventos")]
        public async Task<IActionResult> GetEventTypes()
        {
            var result = await _eventTypeService.GetAllEventTypesInscription();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los roles especificados para anuncios 
        /// Alumnos, Coordinador de seguimiento, Empresa
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("roles-email")]
        public async Task<IActionResult> GetRolForEmailSend()
        {
            var data = await _roleService.GetAll();
            var result = data
                .Where(x => x.Name == ConstantHelpers.ROLES.STUDENTS ||
                            x.Name == ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR ||
                            x.Name == ConstantHelpers.ROLES.ENTERPRISE)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los programas academicos por escuela profesional
        /// </summary>
        /// <param name="careerId">Identificador de Escuela Profesional</param>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("programa-academico/v2/get")]
        public async Task<IActionResult> GetAcademicProgram(Guid? careerId = null)
        {
            var result = await _academicProgramService.GetAcademicProgramByCareerSelect2ClientSide(careerId);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los periodos academicos, siendo el periodo activo seleccionado por defecto
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("periodos/actual/get")]
        public async Task<IActionResult> GetTermsActiveSelected()
        {
            var activeTerm = await _termService.GetActiveTerm();
            var result = await _termService.GetSelect2Terms();
            return Ok(new { items = result, selected = activeTerm?.Id });
        }

        /// <summary>
        /// Obtiene años desde el 2015, hasta el año actual
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("temporalgraduacionyear/get")]
        public IActionResult GetDegreeYear()
        {
            var nowyear = DateTime.Now.Year;
            var minyear = 2015;
            var result = new[] { new { id = minyear, text = minyear } }.ToList();
            for (int i = minyear + 1; i <= nowyear; i++)
            {
                result.Add(new { id = i, text = i });
            }

            return Ok(new { items = result });
        }


        /// <summary>
        /// Obtiene todos los periodos academicos
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("periodos/get")]
        public async Task<IActionResult> GetTerms()
        {
            var result = await _termService.GetSelect2Terms();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los profesores segun escuela profesional
        /// </summary>
        /// <param name="careerId">Identificador de Escuela Profesional</param>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("profesores/get/{careerId}")]
        public async Task<IActionResult> GetTeachers(Guid careerId)
        {
            var result = await _teacherService.GetTeachersSelect2ClientSide(null, careerId);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los usuarios que no tengan rol de estudiante
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("getUsersWithOutStudents")]
        public async Task<IActionResult> GetUsers(string searchValue)
        {
            Select2Structs.RequestParameters requestParameters = _select2Service.GetRequestParameters();
            Select2Structs.ResponseParameters result = await _userService.Select2WithOutStudentRole(requestParameters, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los roles de Alumnos y Empresa
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("rolesseleccionados/get")]
        public async Task<IActionResult> GetSelectedRoles()
        {
            var rolesToSearch = new List<string>() { ConstantHelpers.ROLES.STUDENTS, ConstantHelpers.ROLES.ENTERPRISE };
            var roles = await _roleService.GetAllByName(rolesToSearch);
            var result = roles
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                })
                .OrderBy(x => x.text)
                .ToList();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los tipos de encuesta
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("tipo-encuestas-bolsa/get")]
        public IActionResult GetSurveyTipeFilter()
        {
            var result = ConstantHelpers.TYPE_SURVEY.VALUES
                                .Where(x => x.Key == ConstantHelpers.TYPE_SURVEY.GENERAL ||
                                x.Key == ConstantHelpers.TYPE_SURVEY.BOSS_REPORT)
                                .Select(x => new
                                {
                                    id = x.Key,
                                    text = x.Value
                                }).ToList();

            return Ok(new { items = result });
        }

        [HttpGet("tipo-de-enlace-externo/get")]
        public IActionResult GetExternalLinkTypes()
        {
            var result = ConstantHelpers.EXTERNAL_LINK.TYPE.VALUES
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                }).ToList();

            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene el tipo de convalidacion de practicas
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("tipo-convalidacion-practicas/get")]
        public IActionResult GetConvalidationType()
        {
            var result = ConstantHelpers.INTERNSHIPREQUEST.Type.VALUES
                    .Select(x => new
                    {
                        id = x.Key,
                        text = x.Value
                    }).ToList();

            return Ok(result);
        }

        [HttpGet("oferta-laboral/tipo-de-trabajo/get")]
        public IActionResult GetJobOfferWorkTypeSelect()
        {
            var result = ConstantHelpers.JobOffer.WorkType.VALUES
                    .Select(x => new
                    {
                        id = x.Key,
                        text = x.Value
                    }).ToList();

            return Ok(result);
        }

        [HttpGet("nivel-postulante/get")]
        public IActionResult GetJobOfferTypeSelect()
        {
            var result = ConstantHelpers.JobOffer.Type.VALUES
                    .Select(x => new
                    {
                        id = x.Key,
                        text = x.Value
                    }).ToList();

            return Ok(result);
        }

        [HttpGet("formacion-minima-requerida/get")]
        public IActionResult GetJobOfferMinimumFormationRequiredSelect()
        {
            var result = ConstantHelpers.JobOffer.MinimumFormationRequired.VALUES
                    .Select(x => new
                    {
                        id = x.Key,
                        text = x.Value
                    }).ToList();

            return Ok(result);
        }

        [HttpGet("empresas/select/get")]
        public async Task<IActionResult> GetCompaniesSelectServerSide(string searchValue = null)
        {
            var parameter = _select2Service.GetRequestParameters();
            var result = await _companyService.GetCompaniesSelect2(parameter, parameter.SearchTerm ?? searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los estados de Regular y Graduado de los estudiantes
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("estadoestudiante/get")]
        public IActionResult GetStudentState()
        {
            var result = ConstantHelpers.Student.States.VALUES
                                .Where(x => x.Key == ConstantHelpers.Student.States.GRADUATED ||
                                x.Key == ConstantHelpers.Student.States.REGULAR)
                                .Select(x => new
                                {
                                    id = x.Key,
                                    text = x.Value
                                }).ToList();

            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los estados de Todos y Egresado, siendo u ngrupo de estados segun
        /// Todos: { ENTRANT , REGULAR, TRANSFER, IRREGULAR, REPEATER, UNBEATEN, SANCTIONED, OBSERVED} "-1" , Egresado: { GRADUATED , BACHELOR , QUALIFIED} "-2"
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("estadoestudiante/v2/get")]
        public IActionResult GetStudentStates()
        {
            //Regular { ENTRANT , REGULAR, TRANSFER, IRREGULAR, REPEATER, UNBEATEN, SANCTIONED, OBSERVED} "-1"
            //EGRESADO { GRADUATED , BACHELOR , QUALIFIED} "-2"
            var result = new[] { new { id = -1, text = "Todos" } }.ToList();
            result.Add(new { id = -2, text = "Egresado" });

            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los tipos de pregunta para encuestas
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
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
        /// Obtiene las habilidades
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("habilidades/get")]
        public async Task<IActionResult> GetAbilities()
        {
            var result = await _abilityService.GetAbilitiesSelect2ClientSide();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los idiomas
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("lenguajes/get")]
        public async Task<IActionResult> GetLanguages()
        {
            var result = await _languageService.GetSelect2CLientSide();

            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene las Escuelas Profesionales
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("carreras/get")]
        public async Task<IActionResult> GetCareers()
        {
            var result = await _careerService.GetAllAsSelect2ClientSide();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene las escuelas por facultad
        /// </summary>
        /// <param name="facultyId">Identificador de facultad</param>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("carreras/v2/get")]
        public async Task<IActionResult> GetCareersByFaculty(Guid? facultyId = null)
        {
            var result = await _coordinatorCareerService.GetCareersByFacultySelect2ClientSide(facultyId, User);
            return Ok(result);
        }
        /// <summary>
        /// Obtiene las escuelas Profesionales
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("carreras/v3/get")]
        public async Task<IActionResult> GetCareersV3()
        {
            var data = await _careerService.GetAll();
            var result = data.Select(x => new
            {
                id = x.Id,
                text = x.Name
            }).ToList();
            return Ok(new { items = result.OrderBy(x => x.text) });
        }


        /// <summary>
        /// Obtiene las escuelas Profesionales por facultad
        /// </summary>
        /// <param name="facultyId">Identificador de facultad</param>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("carreras/{facultyId}/get")]
        public async Task<IActionResult> GetFacultyCareers(Guid facultyId)
        {
            var result = await _careerService.GetAllAsSelect2ClientSide(facultyId, false, null, null);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene las Escuelas profesionales segun rol del Usuario logeado
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("carreras/condicion")]
        public async Task<IActionResult> CarrerCondition()
        {
            var result = await _careerService.GetCarrerConditionSelect2(User);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los años trabajando
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("tiempotrabajando/get")]
        public async Task<IActionResult> GetYearWorking()
        {
            var Studentexperience = await _studentExperienceService.GetYearWorking();
            var nowyear = DateTime.Now.Year;
            var minyear = DateTime.Now.Year;
            if (Studentexperience != null) minyear = Studentexperience.StartDate.Year;
            var result = new[] { new { id = minyear, text = minyear } }.ToList();
            for (int i = minyear + 1; i <= nowyear; i++)
            {
                result.Add(new { id = i, text = i });
            }
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene las Facultades del coordinador de Escuelas
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("facultades/get")]
        public async Task<IActionResult> GetFaculties()
        {
            var result = await _coordinatorCareerService.GetFacultieSelect2ClientSide(User);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene las empresas sin convenio
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("empresas/sin-convenio/get")]
        public async Task<IActionResult> GetCompaniesWithOutAgreement()
        {
            var result = await _companyService.GetCompaniesWithOutAgreement();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene las empresas
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("empresas/get")]
        public async Task<IActionResult> GetCompanies()
        {
            var result = await _companyService.GetCompaniesByUserSelect2ClientSide(User);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los practicantes por empresa
        /// </summary>
        /// <param name="id">Identificador de empresa</param>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("practicantes/{id}/get")]
        public async Task<IActionResult> GetStudents(Guid id)
        {
            var result = await _studentExperienceService.GetStudentExperiencesByCompanyIdSelect2ClientSide(id);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los practicantes a los que se les puede enviar una encuesta por empresa
        /// </summary>
        /// <param name="companyId">Identificador de Empresa</param>
        /// <param name="surveyId">Identificador de encuesta</param>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("practicantes/{companyId}/{surveyId}/get")]
        public async Task<IActionResult> GetStudentsExperienceBySurveyCareer(Guid companyId, Guid surveyId)
        {
            var survey = await _surveyService.Get(surveyId);
            if (survey == null) return BadRequest("No se encontró la encuesta");
            var result = await _jobOfferApplicationService.GetJobOfferApplicationSelect2ClientSide(companyId, survey.CareerId);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene las encuestas por escuela profesional
        /// </summary>
        /// <param name="careerId">Identificador de Escuela Profesional</param>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("encuestas/{careerId}/get")]
        public async Task<IActionResult> GetSurveys(Guid careerId)
        {
            var result = await _surveyService.GetSurveyByCareerIdSelect2ClientSide(careerId);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene las encuestas de bolsa por tipo y escuela profesional
        /// </summary>
        /// <param name="careerId">Identificador de escuela</param>
        /// <param name="surveyType">Indicador de Tipo de encuesta</param>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("encuestas/{surveyType}/{careerId}/get")]
        public async Task<IActionResult> GetSurveys(Guid careerId, int surveyType, int? year = null)
        {
            var system = ConstantHelpers.Solution.JobExchange;
            var result = await _surveyService.GetSurveyByCareerIdSelect2ClientSide(careerId, surveyType, system, year);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los tipos de empresa
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("listar-tipos-empresas")]
        public async Task<IActionResult> GetEnterpriseTypes()
        {
            var result = await _companyTypeService.GetCompanyTypeSelect2();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los tamaños de empresa
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("listar-tamano-empresas")]
        public async Task<IActionResult> GetEnterprisesSizesAsync()
        {
            var result = await _companySizeService.GetCompanySizeSelect2();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los sectores
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("listar-sectores")]
        public async Task<IActionResult> GetSectors()
        {
            var result = await _sectorService.GetSectorsSelect2V2();
            return Ok(result);
        }

        [HttpGet("actividades-economicas-por-seccion/get")]
        public async Task<IActionResult> GetEconomicActivitySectionSelect()
        {
            var result = await _economicActivitySectionService.GetClientSideSelect2();
            return Ok(result);
        }

        [HttpGet("actividades-economicas-por-division/get")]
        public async Task<IActionResult> GetEconomicActivityDivisionSelect(Guid? economicActivitySectionId = null)
        {
            var result = await _economicActivityDivisionService.GetClientSideSelect2(economicActivitySectionId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene las actividades economicas
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("actividades-economicas-por-clase/get")]
        public async Task<IActionResult> GetEconomicActivities(Guid? economicActivityDivisionId = null)
        {
            var result = await _economicActivityService.GetClientSideSelect2(economicActivityDivisionId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los departamentos
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("departamentos/get")]
        public async Task<IActionResult> GetDepartments()
        {
            var result = await _departmentService.GetDepartmentSelect2ClientSide();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene las provincias por departamentos
        /// </summary>
        /// <param name="did">Identificador de Departamento</param>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("departamentos/{did}/provincias/get")]
        public async Task<IActionResult> GetProvinces(Guid did)
        {
            var result = await _provinceService.GetProvincesSelect2ClientSide(did);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los distritos segun provincia
        /// </summary>
        /// <param name="pid">Identificador de Provincia</param>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("departamentos/provincias/{pid}/distritos/get")]
        public async Task<IActionResult> GetDistricts(Guid pid)
        {
            var result = await _districtService.GetDistrictsSelect2ClientSide(pid);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene las empresas donde trabajo el estudiante logeado basado en sus studentExperience
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("empresas-user-select")]
        public async Task<IActionResult> GetCompaniesUser()
        {
            var userId = _userManager.GetUserId(User);
            var companies = await _companyService.GetCompaniesByStudentExperiencesUserSelect2ClientSide(userId);
            return Ok(companies);
        }

        /// <summary>
        /// Obtiene las empresas donde fue aceptado el estudiante para trabajo
        /// </summary>
        /// <returns>Retorna una objeto con formato de select2</returns>
        [HttpGet("empresas/estudiante-aceptado")]
        public async Task<IActionResult> GetCompaniesUserJobApplication()
        {
            var userId = _userManager.GetUserId(User);
            var companies = await _companyService.GetCompaniesByStudentJobOfferApplicationAceptedSelect2ClientSide(userId);
            return Ok(companies);
        }

        /// <summary>
        /// Obtiene el detalle del perfil del estudiante
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("detalle-perfil/{studentId}")]
        public async Task<IActionResult> DetailProfile(Guid studentId)
        {
            var student = await _studentService.GetWithIncludes(studentId);
            var lstStudentAcademicEducations = await _studentAcademicEducationService.GetAllByStudentTemplate(studentId);
            var lstStudentAbilities = await _studentAbilityService.GetAllByStudentTemplate(studentId);
            var lstFormationDegrees = await _registryPatternService.GetAllByStudentTemplate(studentId);
            var lstStudentCertificates = await _studentCertificateService.GetAllByStudentTemplate(studentId);
            var lstStudentLanguages = await _studentLanguageService.GetAllByStudentTemplate(studentId);
            var lstStudentWorkExperiences = await _studentExperienceService.GetAllByStudentTemplate(studentId);
            var curriculumVitae = await _curriculumVitaeService.GetByStudent(studentId);
            AKDEMIC.REPOSITORY.Repositories.JobExchange.Templates.ProfileDetailTemplate.TemplateDataCV model = new AKDEMIC.REPOSITORY.Repositories.JobExchange.Templates.ProfileDetailTemplate.TemplateDataCV();
            model.StudentId = studentId;
            model.FullName = student.User.FullName;
            model.Birthday = student.User.BirthDate.ToLocalDateFormat();
            model.Career = student.Career.Name;
            model.Phone = student.User.PhoneNumber;
            model.Address = student.User.Address;
            model.Email = student.User.Email;
            model.DNI = student.User.Dni;
            model.CivilStatus = ConstantHelpers.CIVIL_STATUS.VALUES[student.User.CivilStatus];
            model.Sex = ConstantHelpers.SEX.VALUES.ContainsKey(student.User.Sex) ? ConstantHelpers.SEX.VALUES[student.User.Sex] : "";
            model.Description = (curriculumVitae != null) ? curriculumVitae.Description : "";
            model.LstAcademicFormationDates = lstStudentAcademicEducations;
            model.LstDegreeDates = lstFormationDegrees;
            model.LstCertificateDates = lstStudentCertificates;
            model.LstAbilityDates = lstStudentAbilities;
            model.LstLanguageDates = lstStudentLanguages;
            model.LstExperienceDates = lstStudentWorkExperiences;
            return View(model);

        }

        /// <summary>
        /// Descarga una imagen
        /// </summary>
        /// <param name="path">Path donde se encuentra el archivo</param>
        /// <returns>Retorna un archivo, imagen, documento, etc</returns>
        [AllowAnonymous]
        [HttpGet("imagenes/{*path}")]
        public async Task DownloadImage(string path)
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
        /// Descarga un documento
        /// </summary>
        /// <param name="path">Path donde se encuentra el archivo</param>
        /// <returns>Retorna un archivo, imagen, documento, etc</returns>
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
    }
}
