using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using AKDEMIC.SERVICE.Services.Payroll.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;

namespace AKDEMIC.ESCALAFON.Controllers
{
    [Authorize]
    public class JsonController : BaseController
    {
        private readonly ISelect2Service _select2Service;
        private readonly IAcademicDepartmentService _academicDepartmentService;
        private readonly IInvestigationParticipationTypeService _investigationParticipationTypeService;
        private readonly IInstitutionService _institutionService;
        private readonly IBenefitTypeService _benefitTypeService;
        private readonly IStudentService _studentService;
        private readonly ILicenseResolutionTypeService _licenseResolutionTypeService;
        private readonly ITeacherDedicationService _teacherDedicationService;
        private readonly IWorkerLaborRegimeService _workerLaborRegimeService;
        private readonly IWorkerLaborConditionService _workerLaborConditionService;
        private readonly IWorkerLaborCategoryService _workerLaborCategoryService;
        private readonly IPrivateManagementPensionFundService _privateManagementPensionFundService;
        private readonly IBankService _bankService;
        private readonly IBuildingService _buildingService;
        private readonly IScaleResolutionTypeService _scaleResolutionTypeService;
        private readonly ICareerService _careerService;
        private readonly IRoleService _roleService;
        private readonly IDependencyService _dependencyService;
        private readonly ICampusService _campusService;
        private readonly IFacultyService _facultyService;
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IUserService _userService;
        private readonly ITeacherService _teacherService;
        private readonly IDistrictService _districtService;
        private readonly IScaleReportProfileService _scaleReportProfileService;
        private readonly IScaleReportProfileDetailService _scaleReportProfileDetailService;
        private readonly ITermService _termService;
        private readonly IWorkerCapPositionService _workerCapPositionService;
        private readonly IWorkerManagementPositionService _workerManagementPositionService;
        private readonly IWorkerPositionClassificationService _workerPositionClassificationService;
        private readonly ILanguageService _languageService;

        public JsonController(
            IAcademicDepartmentService academicDepartmentService,
            IInstitutionService institutionService,
            ISelect2Service select2Service,
            ITermService termService,
            IStudentService studentService,
            IBankService bankService,
            IInvestigationParticipationTypeService investigationParticipationTypeService,
            ILicenseResolutionTypeService licenseResolutionTypeService,
            IBenefitTypeService benefitTypeService,
            ITeacherDedicationService teacherDedicationService,
            IWorkerLaborConditionService workerLaborConditionService,
            IWorkerLaborCategoryService workerLaborCategoryService,
            IWorkerLaborRegimeService workerLaborRegimeService,
            IPrivateManagementPensionFundService privateManagementPensionFundService,
            IBuildingService buildingService,
            ICareerService careerService,
            IRoleService roleService,
            IDependencyService dependencyService,
            IScaleResolutionTypeService scaleResolutionTypeService,
            ICampusService campusService,
            IFacultyService facultyService,
            ICountryService countryService,
            IDepartmentService departmentService,
            IProvinceService provinceService,
            IUserService userService,
            ITeacherService teacherService,
            IDistrictService districtService,
            IScaleReportProfileService scaleReportProfileService,
            IScaleReportProfileDetailService scaleReportProfileDetailService,
            IOptions<CloudStorageCredentials> storageCredentials,
            UserManager<ApplicationUser> userManager,
            IWorkerCapPositionService workerCapPositionService,
            IWorkerManagementPositionService workerManagementPositionService,
            IWorkerPositionClassificationService workerPositionClassificationService,
            ILanguageService languageService
        ) : base(userManager, storageCredentials)
        {
            _select2Service = select2Service;
            _academicDepartmentService = academicDepartmentService;
            _studentService = studentService;
            _institutionService = institutionService;
            _investigationParticipationTypeService = investigationParticipationTypeService;
            _benefitTypeService = benefitTypeService;
            _bankService = bankService;
            _termService = termService;
            _licenseResolutionTypeService = licenseResolutionTypeService;
            _teacherDedicationService = teacherDedicationService;
            _workerLaborConditionService = workerLaborConditionService;
            _workerLaborRegimeService = workerLaborRegimeService;
            _workerLaborCategoryService = workerLaborCategoryService;
            _privateManagementPensionFundService = privateManagementPensionFundService;
            _buildingService = buildingService;
            _careerService = careerService;
            _scaleResolutionTypeService = scaleResolutionTypeService;
            _roleService = roleService;
            _dependencyService = dependencyService;
            _campusService = campusService;
            _facultyService = facultyService;
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _userService = userService;
            _teacherService = teacherService;
            _districtService = districtService;
            _scaleReportProfileService = scaleReportProfileService;
            _scaleReportProfileDetailService = scaleReportProfileDetailService;
            _workerCapPositionService = workerCapPositionService;
            _workerManagementPositionService = workerManagementPositionService;
            _workerPositionClassificationService = workerPositionClassificationService;
            _languageService = languageService;
        }

        /// <summary>
        /// Obtiene una lista para el select de los cargos cap
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("idiomas/get")]
        public async Task<IActionResult> GetLanguages()
        {
            var query = await _languageService.GetAll();

            var result = query.Select(x => new
            {
                id = x.Id,
                text = x.Name
            })
            .ToArray();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de los cargos cap
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("cargos-cap/get")]
        public async Task<IActionResult> GetWorkerCapPosition(string search)
        {
            var query = await _workerCapPositionService.GetAll(search, true);
            var result = query.Select(x => new
            {
                id = x.Id,
                text = x.Name
            })
            .ToArray();

            return Ok(result);
        }

        [HttpGet("tipos-de-usuario/get")]
        public IActionResult GetUserTypes()
        {
            var result = ConstantHelpers.USER_TYPES.VALUES
                .Where(x => x.Key == ConstantHelpers.USER_TYPES.ADMINISTRATIVE || x.Key == ConstantHelpers.USER_TYPES.TEACHER)
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();

            return Ok(result);
        }

        [HttpGet("relacion-parentesco-familia/get")]
        public IActionResult GetFamilyRelationShip()
        {
            var result = ConstantHelpers.WORKERFAMILYINFORMATION_RELATIONSHIP.VALUES
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de las clasificaciones de cargo
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("clasificacion-cargos/get")]
        public async Task<IActionResult> GetAllUserPositionClassifications(string search)
        {
            var query = await _workerPositionClassificationService.GetAll(ConstantHelpers.STATES.ACTIVE, search);
            var result = query.Select(x => new
            {
                id = x.Id,
                text = x.Name
            })
            .ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de los cargos directivos
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("cargos-directivos/get")]
        public async Task<IActionResult> GetAllUserManagementPositions(string search)
        {
            var query = await _workerManagementPositionService.GetAll(search, true);
            var result = query.Select(x => new
            {
                id = x.Id,
                text = x.Name
            }).ToList();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de los niveles de estudio
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("niveles-estudio/get")]
        public IActionResult GetStudyLevels()
        {
            var result = ConstantHelpers.STUDIES_LEVEL
                .VALUES.Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de los estados del usuario
        /// </summary>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("usuario-estados/get")]
        public IActionResult GetUserStates()
        {
            var result = ConstantHelpers.USER_STATES
                .VALUES.Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de los perfiles escalafonarios
        /// </summary>
        /// <param name="scaleReportProfileId">Idenrtificador del perfil de reporte escalafonario</param>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("reporte-escalafonario/secciones/get")]
        public async Task<IActionResult> GetScaleReportSections(Guid? scaleReportProfileId = null)
        {
            var currentSections = new List<int>();
            if (scaleReportProfileId != null)
                currentSections = await _scaleReportProfileDetailService.GetSectionsByProfile(scaleReportProfileId.Value);

            var result = ConstantHelpers.SCALEPDFSECTIONS
                .VALUES.Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                }).ToList();

            if (currentSections.Count > 0)
            {
                result = result.Where(x => !currentSections.Any(y => y == x.id)).ToList();
            }

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de los departamentos academicos
        /// </summary>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("departamento-academico/get")]
        public async Task<IActionResult> GetAcademicDepartments()
        {
            var academicDepartments = await _academicDepartmentService.GetAll(null, true);

            var result = academicDepartments
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                })
                .OrderByDescending(x => x.text)
                .ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de los periodos academicos
        /// </summary>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("periodo-academico/get")]
        public async Task<IActionResult> GetTerms()
        {
            var terms = await _termService.GetAll();

            var result = terms.Select(x => new
            {
                id = x.Id,
                text = x.Name
            })
            .OrderByDescending(x => x.text)
            .ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de las secciones del perfil de reporte escalafonario
        /// </summary>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("secciones-reporte/get")]
        public async Task<IActionResult> GetPdfSections()
        {
            var query = await _scaleReportProfileService.GetAll();
            var result = query
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de los bancos
        /// </summary>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("bancos/get")]
        public async Task<IActionResult> GetBanks()
        {
            var query = await _bankService.GetAll();

            var result = query
                .Select(x => new
                {
                    id = x.Id,
                    text = $"{x.Code} - {x.Name}"
                })
                .ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el archivo guardado en el servidor
        /// </summary>
        /// <returns>Retorna un archivo</returns>
        [AllowAnonymous]
        [HttpGet("documentos/{*path}")]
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
        /// Obtiene una lista para el select de los estados
        /// </summary>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("status-generic/get")]
        public IActionResult GetGenericStatus()
        {
            var result = ConstantHelpers.STATES
                    .VALUES.Select(x => new
                    {
                        id = x.Key,
                        text = x.Value
                    }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de las instituciones
        /// </summary>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("instituciones/get")]
        public async Task<IActionResult> GetInstitutions()
        {
            var query = (await _institutionService.GetAll());
            var result = query
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                })
                .ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de los tipos de instituciones
        /// </summary>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("tipos-instituciones/get")]
        public IActionResult GetInstitutionTypes()
        {
            var result = ConstantHelpers.INSTITUTION_TYPES
                .VALUES.Where(x => x.Key != ConstantHelpers.INSTITUTION_TYPES.UNKNOW)
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de los tipos de participacion
        /// </summary>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("tipos-de-participacion/get")]
        public async Task<IActionResult> GetParticipationTypeInvestigation()
        {
            var query = await _investigationParticipationTypeService.GetAll();

            var result = query
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                })
                .ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de los tipos de beneficios
        /// </summary>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("tipos-de-beneficios/get")]
        public async Task<IActionResult> GetBenefitType()
        {
            var query = await _benefitTypeService.GetAll();

            var result = query
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                })
                .ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de los tipos de licencia
        /// </summary>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("tipos-de-licencia/get")]
        public async Task<IActionResult> GetLicenseType()
        {
            var query = await _licenseResolutionTypeService.GetAll();

            var result = query
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                })
                .ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de las dedicaciones docente
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="laborRegimenId">Identificador del regimen laboral</param>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("dedicacion/get")]
        public async Task<IActionResult> GetTeacherDedication(string search, Guid? laborRegimenId = null)
        {
            var query = await _teacherDedicationService.GetAll();

            if (laborRegimenId != null)
                query = query.Where(x => x.WorkerLaborRegimeId == laborRegimenId);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.Name.Contains(search));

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
        /// Obtiene una lista para el select de las dedicaciones del docente
        /// </summary>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("dedicacion/v2/get")]
        public async Task<IActionResult> GetTeacherDedicationRegimen()
        {
            var query = await _teacherDedicationService.GetAllWithIncludes(ConstantHelpers.STATES.ACTIVE);

            var result = query
                .Select(x => new
                {
                    id = x.Id,
                    text = x.WorkerLaborRegime == null ? $"Sin Regimen - {x.Name}" : $"{x.Name} - Reg. {x.WorkerLaborRegime.Name}"
                })
                .ToList();

            return Ok(result);
        }


        /// <summary>
        /// Obtiene una lista para el select de las condiciones laborales
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="laborRegimenId">Identificador del regimen laboral</param>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("condiciones-laborales/get")]
        public async Task<IActionResult> GetAllUserLaborConditions(string search, Guid? laborRegimenId = null)
        {
            var query = await _workerLaborConditionService.GetAllWithIncludes(ConstantHelpers.STATES.ACTIVE);

            if (laborRegimenId != null)
                query = query.Where(x => x.WorkerLaborRegimeId == laborRegimenId);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.Name.Contains(search));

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
        /// Obtiene una lista para el select del sistema de pensiones
        /// </summary>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("sistema-privado-de-pensiones/get")]
        public async Task<IActionResult> GetAfp()
        {
            var query = await _privateManagementPensionFundService.GetAll();

            var result = query
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                })
                .ToList();

            return Ok(result);
        }


        /// <summary>
        /// Obtiene una lista para el select de los pabellones
        /// </summary>
        /// <param name="campusId">Identificador del campus</param>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("pabellon/get")]
        public async Task<IActionResult> GetBuilding(Guid? campusId)
        {
            var query = await _buildingService.GetAll();

            if (campusId != null)
                query = query.Where(x => x.CampusId == campusId);


            var result = query
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                })
                .ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de las categorias laborales
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="laborRegimenId">Identificador del regimen laboral</param>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("categorias-laborales/get")]
        public async Task<IActionResult> GetAllUserCategories(string search, Guid? laborRegimenId = null)
        {
            var query = await _workerLaborCategoryService.GetAll();

            if (laborRegimenId != null)
                query = query.Where(x => x.WorkerLaborRegimeId == laborRegimenId);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.Name.Contains(search));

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
        /// Obtiene una lista para el select de los usuarios no estudiantes
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("usuarios-no-estudiantes/select2/get")]
        public async Task<IActionResult> GetUsersWithPagination(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            //var result = await _dependencyService.GetDependenciesSelect2(requestParameters, searchValue ?? requestParameters.SearchTerm);
            var query = await _studentService.GetAllWithUser();

            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(x => x.User.Name.ToUpper().Contains(searchValue.ToUpper())
                    || x.User.PaternalSurname.ToUpper().Contains(searchValue.ToUpper())
                    || x.User.MaternalSurname.ToUpper().Contains(searchValue.ToUpper()));
            }

            var currentPage = requestParameters.CurrentPage != 0 ? requestParameters.CurrentPage - 1 : 0;
            var results = query
                .Select(x => new Select2Structs.Result
                {
                    Id = x.UserId,
                    Text = x.User.FullName
                })
                .Skip(currentPage * ConstantHelpers.SELECT2.DEFAULT.PAGE_SIZE)
                .Take(ConstantHelpers.SELECT2.DEFAULT.PAGE_SIZE)
                .ToList();

            var response = new Select2Structs.ResponseParameters
            {
                Pagination = new Select2Structs.Pagination
                {
                    More = results.Count >= ConstantHelpers.SELECT2.DEFAULT.PAGE_SIZE
                },
                Results = results
            };


            return Ok(response);
        }

        /// <summary>
        /// Obtiene una lista para el select de los regimens laborales
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("regimen/get")]
        public async Task<IActionResult> GetAllLaborRegimes(string search)
        {
            var query = await _workerLaborRegimeService.GetAll(search, true);
            var result = query.Select(x => new
            {
                id = x.Id,
                text = x.Name
            }).ToArray();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de los tipos de resolucion
        /// </summary>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("tipo-resolucion/get")]
        public async Task<IActionResult> GetScaleResolutionTypes()
        {
            var result = (await _scaleResolutionTypeService.GetAll())
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de las carreras
        /// </summary>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("carreras/get")]
        public async Task<IActionResult> GetCareers()
        {
            var result = await _careerService.GetAllAsSelect2ClientSide();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de las carreras
        /// </summary>
        /// <param name="facultyId">Identificador de la facultad</param>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("carreras/{facultyId}/get")]
        public async Task<IActionResult> GetCareersByFaculty(Guid? facultyId = null)
        {
            var careers = await _careerService.GetAllByfacultyId(facultyId);
            var result = careers
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de los condiciones laborales
        /// </summary>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("condicion-laboral/get")]
        public async Task<IActionResult> GetConditions()
        {
            var result = (await _workerLaborConditionService.GetAll())
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de los roles
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [Route("roles/get")]
        public async Task<JsonResult> GetRoles(string search)
        {
            var result = (await _roleService.GetAll())
                .Where(x => !x.Name.Equals(ConstantHelpers.ROLES.STUDENTS))
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                result = result.Where(x => x.text.Contains(search));

            var list = result.OrderBy(x => x.text).ToList();

            return Json(new { items = list });
        }

        [Route("roles/get/v2")]
        public async Task<JsonResult> GetRolesV2(string search)
        {
            var exceptionRoles = ConstantHelpers.Solution.Roles.Select(x => x.Value).ToList();
            exceptionRoles.Add(ConstantHelpers.ROLES.SUPERADMIN);

            var result = await _roleService.GetAllAsSelect2ClientSide(exceptionRoles);

            return Json(new { items = result });
        }

        /// <summary>
        /// Obtiene una lista para el select de las dependencias
        /// </summary>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("dependencias/v2/get")]
        public async Task<IActionResult> GetAllDependencies()
        {
            var result = (await _dependencyService.GetAll())
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de las dependencias
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [Route("dependencias/get")]
        public async Task<JsonResult> GetDependencies(string search)
        {
            var result = (await _dependencyService.GetAll())
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).AsQueryable();

            if (!string.IsNullOrEmpty(search))
                result = result.Where(x => x.text.Contains(search));

            var list = result.OrderBy(x => x.text).ToList();

            return Json(list);
        }

        /// <summary>
        /// Obtiene una lista para el select del campus
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [Route("campus/get")]
        public async Task<JsonResult> GetCampuses(string search)
        {
            var result = (await _campusService.GetAll())
                            .Select(x => new
                            {
                                id = x.Id,
                                text = x.Name
                            }).AsQueryable();

            if (!string.IsNullOrEmpty(search))
                result = result.Where(x => x.text.Contains(search));

            var list = result.OrderBy(x => x.text).ToList();

            return Json(list);
        }

        /// <summary>
        /// Obtiene una lista para el select de las facultades
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [Route("facultades/get")]
        public async Task<JsonResult> GetFaculties(string search)
        {
            var result = (await _facultyService.GetAll())
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }).AsQueryable();

            if (!string.IsNullOrEmpty(search))
                result = result.Where(x => x.text.Contains(search));

            var list = result.OrderBy(x => x.text).ToList();

            return Json(list);
        }

        /// <summary>
        /// Obtiene una lista para el select de las facultades
        /// </summary>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("facultades/v2/get")]
        public async Task<IActionResult> GetFacultiesVer()
        {
            var result = (await _facultyService.GetAll())
                    .OrderBy(x => x.Name)
                    .Select(x => new
                    {
                        id = x.Id,
                        text = x.Name
                    }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista para el select de los usuarios
        /// </summary>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("usuarios/get")]
        public async Task<IActionResult> GetTeacherSelect2()
        {
            var parameters = _select2Service.GetRequestParameters();
            var result = await _userService.GetUsersSelect2(parameters, parameters.SearchTerm);
            return Ok(result);
        }

        #region Paises, Departamentos, Provincias, Distritos

        /// <summary>
        /// Obtiene una lista para el select de los paises
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [Route("paises/get")]
        public async Task<IActionResult> GetCountries(string q)
        {
            var result = (await _countryService.GetAll())
                .Select(c => new
                {
                    id = c.Id,
                    flag = c.Code,
                    text = c.Name
                }).AsQueryable();

            if (!string.IsNullOrEmpty(q))
                result = result.Where(c => c.text.Contains(q));

            return Ok(new { items = result.OrderBy(x => x.text).ToList() });
        }

        /// <summary>
        /// Obtiene una lista para el select de los departamentos
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <param name="countryCode">Identificador del pais</param>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
        [HttpGet("departamentos/get")]
        public async Task<IActionResult> GetDepartments(string q = null, Guid? countryCode = null)
        {
            var query = (await _departmentService.GetAll())
                .Select(d => new
                {
                    id = d.Id,
                    countryCode = d.CountryId,
                    text = d.Name
                }).AsQueryable();

            if (countryCode.HasValue)
                query = query.Where(d => d.countryCode == countryCode);

            if (!string.IsNullOrEmpty(q))
                query = query.Where(d => d.text.Contains(q));

            var result = query.OrderBy(d => d.text).ToList();

            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene una lista para el select de las provincias
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <param name="did">Identificador del departamento</param>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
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
        /// Obtiene una lista para el select de los distritos
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <param name="pid">Identificador de la provincia</param>
        /// <returns>Retorna un objeto con una estructura para los select</returns>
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

        #endregion
    }
}
