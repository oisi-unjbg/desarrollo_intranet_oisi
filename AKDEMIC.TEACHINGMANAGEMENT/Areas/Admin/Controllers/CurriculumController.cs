using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CurriculumViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using AKDEMIC.TEACHINGMANAGEMENT.Model;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ConvertHelpers = AKDEMIC.CORE.Helpers.ConvertHelpers;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," +
        ConstantHelpers.ROLES.DEAN + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR_GENERAL + "," +
        ConstantHelpers.ROLES.QUERY_LIBRARY + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY)]
    [Area("Admin")]
    [Route("admin/plan-estudios")]
    public class CurriculumController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly ISelect2Service _select2Service;
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private readonly AkdemicContext _context;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly ICurriculumService _curriculumService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IAcademicProgramService _academicProgramService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly IAcademicYearCoursePreRequisiteService _academicYearCoursePreRequisiteService;
        private readonly ICourseService _courseService;
        private readonly IAcademicProgramCurriculumService _academicProgramCurriculumService;
        private readonly ICourseTypeService _courseTypeService;
        private readonly IFacultyService _facultyService;
        private readonly ICareerService _careerService;
        private readonly IAcademicYearCourseCertificateService _academicYearCourseCertificateService;
        private readonly IAcademicYearCreditService _academicYearCreditService;
        protected ReportSettings _reportSettings;

        public CurriculumController(IOptions<CloudStorageCredentials> storageCredentials,
            ISelect2Service select2Service,
            IConfigurationService configurationService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            AkdemicContext context,
            IWebHostEnvironment environment,
            ICurriculumService curriculumService,
            IDataTablesService dataTablesService,
            IAcademicProgramService academicProgramService,
            IAcademicYearCourseService academicYearCourseService,
            IAcademicYearCoursePreRequisiteService academicYearCoursePreRequisiteService,
            ICourseService courseService,
            IAcademicProgramCurriculumService academicProgramCurriculumService,
            ICourseTypeService courseTypeService,
            IAcademicYearCourseCertificateService academicYearCourseCertificateService,
            IFacultyService facultyService,
            ICareerService careerService,
            IAcademicYearCreditService academicYearCreditService,
            IOptionsSnapshot<ReportSettings> reportSettings
         ) : base(configurationService)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _context = context;
            _storageCredentials = storageCredentials;
            _select2Service = select2Service;
            _hostingEnvironment = environment;
            _curriculumService = curriculumService;
            _dataTablesService = dataTablesService;
            _academicProgramService = academicProgramService;
            _academicYearCourseService = academicYearCourseService;
            _academicYearCoursePreRequisiteService = academicYearCoursePreRequisiteService;
            _courseService = courseService;
            _academicProgramCurriculumService = academicProgramCurriculumService;
            _courseTypeService = courseTypeService;
            _facultyService = facultyService;
            _careerService = careerService;
            _academicYearCourseCertificateService = academicYearCourseCertificateService;
            _academicYearCreditService = academicYearCreditService;
            _reportSettings = reportSettings.Value;
        }

        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Método utilizado para obtener todas las mallas curriculares.
        /// </summary>
        /// <returns>Devuelve un Ok</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid faculty, Guid career)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _curriculumService.CurriculumsDatatable(sentParameters, faculty, career, User);
            return Ok(result);
        }

        /// <summary>
        /// Creacion de un plan de estudio
        /// </summary>
        /// <returns>Retorna la vista para crear un plan de estudio</returns>
        [HttpGet("crear")]
        public async Task<IActionResult> Add()
        {
            var curriculumCompetencieConfi = await _configurationService.GetByKey(ConstantHelpers.Configuration.TeacherManagement.ENABLED_CURRICULUM_COMPETENCIE);
            var curriculumCompetencie = Convert.ToBoolean(curriculumCompetencieConfi.Value);
            var model = new AddCurriculumViewModel
            {
                StudyRegimes = new SelectList(ConstantHelpers.CURRICULUM.STUDY_REGIME.VALUES, "Key", "Value"),
                EnabledCurriculumCompetencie = curriculumCompetencie
            };

            return View(model);
        }

        /// <summary>
        /// Creacion de un plan de estudio
        /// </summary>
        /// <param name="model">Objeto con los datos del nuevo plan de estudio</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no crear un nuevo plan de estudio.</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> Add(AddCurriculumViewModel model)
        {
            model.StudyRegimes = new SelectList(ConstantHelpers.CURRICULUM.STUDY_REGIME.VALUES, "Key", "Value");

            var validityStart = ConvertHelpers.DatepickerToUtcDateTime(model.ValidityStart);

            var storage = new CloudStorageService(_storageCredentials);

            model.GeneralCompetencies.AddRange(model.SpecificCompetencies);

            var curriculum = new Curriculum
            {
                CareerId = model.CareerId,
                AcademicProgramId = model.AcademicProgramId,
                StudyRegime = model.StudyRegime,
                ValidityStart = validityStart,
                Year = validityStart.Year,
                CreationResolutionNumber = model.CreationResolution,
                ApprovedResolutionNumber = model.AprobeResolution,
                UniversityAssemblyResolution = model.UniversityAssemblyResolution,
                ElectiveCredits = model.ElectiveCredits,
                ExtracurricularCredits = model.ExtracurricularCredits,
                ProfessionalPracticeHours = model.ProfessionalPracticeHours,
                CurriculumCompetencies = model.GeneralCompetencies.Select(x => new CurriculumCompetencie
                {
                    CompetencieId = x
                }).ToList(),
                Code = model.Code,
                IsActive = true,
                RequiredCredits = model.RequiredCredits
            };

            if (!string.IsNullOrEmpty(model.ValidityEnd))
            {
                var validityEnd = ConvertHelpers.DatepickerToUtcDateTime(model.ValidityEnd);
                curriculum.ValidityEnd = validityEnd;
            }

            if (!string.IsNullOrEmpty(model.CreationResolutionDate))
            {
                curriculum.CreationResolutionDate = ConvertHelpers.DatepickerToUtcDateTime(model.CreationResolutionDate);
            }

            if (!string.IsNullOrEmpty(model.AprobeResolutionDate))
            {
                curriculum.ApprovedResolutionDate = ConvertHelpers.DatepickerToUtcDateTime(model.AprobeResolutionDate);
            }

            if (!string.IsNullOrEmpty(model.UniversityAssemblyResolutionDate))
            {
                curriculum.UniversityAssemblyResolutionDate = ConvertHelpers.DatepickerToUtcDateTime(model.UniversityAssemblyResolutionDate);
            }

            if (model.CreationResolutionFile != null)
            {
                var creationResolutionfileUrl = await storage.UploadFile(model.CreationResolutionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS, Path.GetExtension(model.CreationResolutionFile.FileName));
                curriculum.CreationResolutionFile = creationResolutionfileUrl;
            }

            if (model.AprobeResolutionFile != null)
            {
                var aprobeResolutionfileUrl = await storage.UploadFile(model.AprobeResolutionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.APROBERESOLUTIONS, Path.GetExtension(model.AprobeResolutionFile.FileName));
                curriculum.ApprovedResolutionFile = aprobeResolutionfileUrl;
            }

            if (model.UniversityAssemblyResolutionFile != null)
            {
                var universityAssemblyResolutionFile = await storage.UploadFile(model.UniversityAssemblyResolutionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS, Path.GetExtension(model.UniversityAssemblyResolutionFile.FileName));
                curriculum.UniversityAssemblyResolutionFile = universityAssemblyResolutionFile;
            }

            await _curriculumService.InsertAsync(curriculum);

            SuccessToastMessage();

            return Ok(curriculum.Id);
            //return RedirectToAction("Edit", new { id = curriculum.Id });

        }

        /// <summary>
        /// Obtiene los detalles del plan de estudio para mostrarlo a la vista
        /// </summary>
        /// <param name="id">Identificador del plan de estudio</param>
        /// <returns>Retorna la vista</returns>
        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_SECRETARY))
                return RedirectToAction("Index", new { id });

            var result = await _curriculumService.GetAsModelD(id);
            var curriculumCompetencieConfi = await _configurationService.GetByKey(ConstantHelpers.Configuration.TeacherManagement.ENABLED_CURRICULUM_COMPETENCIE);
            var curriculumCompetencie = Convert.ToBoolean(curriculumCompetencieConfi.Value);
            var creditsModality = int.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.TERM_CREDITS_MODALITY));


            var model = new EditCurriculumViewModel
            {
                EnabledCurriculumCompetencie = curriculumCompetencie,
                Id = result.Id,
                AcademicProgramId = result.AcademicProgramId,
                FacultyId = result.FacultyId,
                Code = result.Code,
                CareerId = result.CareerId,
                Career = result.Career,
                Year = result.Year,
                ValidityStart = result.ValidityStart,
                ValidityEnd = result.ValidityEnd,
                IsActive = result.IsActive,
                IsNew = result.IsNew,
                StudyRegime = result.StudyRegime,
                CurriculumName = result.CurriculumName,
                CreationResolution = result.CreationResolution,
                CreationResolutionDate = result.CreationResolutionDate,
                AprobeResolution = result.AprobeResolution,
                AprobeResolutionDate = result.AprobeResolutionDate,
                AcademicDegreeBachelor = result.AcademicDegreeBachelor,
                AcademicDegreeProfessionalTitle = result.AcademicDegreeProfessionalTitle,
                RequiredCredits = result.RequiredCredits,
                ElectiveCredits = result.ElectiveCredits,
                ExtracurricularCredits = result.ExtracurricularCredits,
                ProfessionalPracticeHours = result.ProfessionalPracticeHours,
                HasCompetencies = result.HasCompetencies,
                UniversityAssemblyResolution = result.UniversityAssemblyResolution,
                UniversityAssemblyResolutionDate = result.UniversityAssemblyResolutionDate,
                IsEdit = true,
                UniversityAssemblyResolutionFileStr = result.UniversityAssemblyResolutionFile,
                EnableCreditsConfiguration = creditsModality == ConstantHelpers.Term.CreditsModality.ACADEMIC_YEAR_CREDITS_CONFIGURATION,
                CurricularDesingFileUrl = result.CurricularDesingFileUrl

            };
            model.StudyRegimes = new SelectList(ConstantHelpers.CURRICULUM.STUDY_REGIME.VALUES, "Key", "Value");

            if (model.IsNew || model.IsActive)
                return View(model);

            return RedirectToAction("DetailCurriculum", new { id });
        }

        /// <summary>
        /// Obtiene las competencias del curso
        /// </summary>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <param name="type">Tipo</param>
        /// <returns>Devuelve un 200</returns>
        [HttpGet("get-competencias/{curriculumId}/{type}")]
        public async Task<IActionResult> GetCurriculumCompetencies(Guid curriculumId, byte type)
        {
            var result = await _curriculumService.GetCurriculumCompetencies(curriculumId, type);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene las compentecias del curso en base al plan de estudio
        /// </summary>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <returns>Devuelve un 200</returns>
        [HttpGet("get-competencias-group/{curriculumId}")]
        public async Task<IActionResult> GetCurriculumCompetenciesGrouped(Guid curriculumId)
        {
            var result = await _curriculumService.GetCurriculumCompetencies(curriculumId, null);

            var grouped = result.GroupBy(x => ConstantHelpers.COMPETENCIE.VALUES[x.Type])
                .Select(x => new
                {
                    text = x.Key,
                    children = x.Select(y => new
                    {
                        id = y.Id,
                        text = y.Name,
                    }).ToList()
                })
                .ToList();

            return Ok(grouped);
        }

        /// <summary>
        /// Edita un plan de estudio
        /// </summary>
        /// <param name="id">Identificador del plan de estudio</param>
        /// <param name="model">Objeto que contiene los datos del plan de estudio</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no actualizar el plan de estudio.</returns>
        [HttpPost("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id, EditCurriculumViewModel model)
        {
            model.StudyRegimes = new SelectList(ConstantHelpers.CURRICULUM.STUDY_REGIME.VALUES, "Key", "Value");

            var curriculum = await _curriculumService.GetAsync(model.Id);

            var storage = new CloudStorageService(_storageCredentials);

            model.GeneralCompetencies.AddRange(model.SpecificCompetencies);
            var updateComponents = await _curriculumService.UpdateCurriculumCompetence(model.Id, model.GeneralCompetencies);

            if (!updateComponents.Item2)
                return BadRequest(updateComponents.Item1);

            var validityStart = ConvertHelpers.DatepickerToUtcDateTime(model.ValidityStart);


            curriculum.AcademicProgramId = model.AcademicProgramId;
            curriculum.CareerId = model.CareerId;
            curriculum.StudyRegime = model.StudyRegime;
            curriculum.ValidityStart = validityStart;
            curriculum.ValidityEnd = null;
            curriculum.Year = validityStart.Year;
            curriculum.CreationResolutionNumber = model.CreationResolution;
            curriculum.ApprovedResolutionNumber = model.AprobeResolution;
            curriculum.ExtracurricularCredits = model.ExtracurricularCredits;
            curriculum.ElectiveCredits = model.ElectiveCredits;
            curriculum.ProfessionalPracticeHours = model.ProfessionalPracticeHours;
            curriculum.RequiredCredits = model.RequiredCredits;
            curriculum.Code = model.Code;

            if (!string.IsNullOrEmpty(model.ValidityEnd))
            {
                var validityEnd = ConvertHelpers.DatepickerToUtcDateTime(model.ValidityEnd);
                curriculum.ValidityEnd = validityEnd;
            }

            if (!string.IsNullOrEmpty(model.CreationResolutionDate))
            {
                curriculum.CreationResolutionDate = ConvertHelpers.DatepickerToUtcDateTime(model.CreationResolutionDate);
            }

            if (!string.IsNullOrEmpty(model.AprobeResolutionDate))
            {
                curriculum.ApprovedResolutionDate = ConvertHelpers.DatepickerToUtcDateTime(model.AprobeResolutionDate);
            }

            if (!string.IsNullOrEmpty(model.UniversityAssemblyResolutionDate))
            {
                curriculum.UniversityAssemblyResolutionDate = ConvertHelpers.DatepickerToUtcDateTime(model.UniversityAssemblyResolutionDate);
            }

            if (model.CreationResolutionFile != null)
            {
                var creationResolutionfileUrl = await storage.UploadFile(model.CreationResolutionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS, Path.GetExtension(model.CreationResolutionFile.FileName));
                curriculum.CreationResolutionFile = creationResolutionfileUrl;
            }

            if (model.AprobeResolutionFile != null)
            {
                var aprobeResolutionfileUrl = await storage.UploadFile(model.AprobeResolutionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.APROBERESOLUTIONS, Path.GetExtension(model.AprobeResolutionFile.FileName));
                curriculum.ApprovedResolutionFile = aprobeResolutionfileUrl;
            }

            if (model.UniversityAssemblyResolutionFile != null)
            {
                var universityAssemblyResolutionFile = await storage.UploadFile(model.UniversityAssemblyResolutionFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS, Path.GetExtension(model.UniversityAssemblyResolutionFile.FileName));
                curriculum.UniversityAssemblyResolutionFile = universityAssemblyResolutionFile;
            }

            if (model.CurricularDesingFile != null)
            {
                var curricularDesingFile = await storage.UploadFile(model.CurricularDesingFile.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS, Path.GetExtension(model.CurricularDesingFile.FileName));
                curriculum.CurricularDesignFile = curricularDesingFile;
            }

            await _curriculumService.UpdateAsync(curriculum);
            return Ok();
        }

        /// <summary>
        /// Actualizar los grados del plan de estudio
        /// </summary>
        /// <param name="model">Objeto que contiene los detalles del plan de estudio</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no actualizar el plan de estudio.</returns>
        [HttpPost("editar-grados/{id}")]
        public async Task<IActionResult> EditGrades(EditCurriculumViewModel model)
        {
            var curriculum = await _curriculumService.GetAsync(model.Id);
            curriculum.AcademicDegreeProfessionalTitle = model.AcademicDegreeProfessionalTitle;
            curriculum.AcademicDegreeBachelor = model.AcademicDegreeBachelor;
            await _curriculumService.UpdateAsync(curriculum);
            return Ok();
        }


        /// <summary>
        /// Obtiene el listado de los cursos para ser usado en tablas
        /// </summary>
        /// <param name="id">Identificador del plan de estudio</param>
        /// <param name="academicProgramId">Identificador del programa académico</param>
        /// <param name="competencieId">Identificador de la competencia</param>
        /// <returns>Devuelve un 200</returns>
        [HttpGet("{id}/cursos/get")]
        public async Task<IActionResult> GetAcademicYearCourses(Guid id, Guid? academicProgramId, Guid? competencieId)
        {
            var result = await _academicYearCourseService.GetCurriculumCoursesDatatableClientSide(id, academicProgramId, competencieId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de los cursos electivos para ser usado en tablas
        /// </summary>
        /// <param name="id">Identificador del plan de estudio</param>
        /// <returns>Devuelve un 200</returns>
        [HttpGet("{id}/cursos/electivos/get")]
        public async Task<IActionResult> GetElectiveCourses(Guid id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            return Ok(await _academicYearCourseService.GetCurriculumCourses2Datatable(sentParameters, id));
        }
        /// <summary>
        /// Retorna la vista de detalle de la malla curricular seleccionada.
        /// </summary>
        /// <param name="id">Id de la malla curricular.</param>
        /// <returns>Retorna la vista</returns>
        [HttpGet("detalle/{id}")]
        public async Task<IActionResult> DetailCurriculum(Guid id)
        {
            var query = await _curriculumService.GetAsModelC(id);
            var model = new CurriculumViewModel
            {
                Id = query.Id,
                Career = query.Career,
                IsActive = query.IsActive,
                Term = query.Term
            };
            return View(model);
        }

        #region GET

        /// <summary>
        /// Método utilizado para obtener todas las mallas curriculares de una facultad.
        /// </summary>
        /// <param name="facultyId">Id de la facultad.</param>
        /// <returns>Retorna un 200</returns>
        [HttpGet("get/{facultyId}")]
        public async Task<IActionResult> GetCurriculums(Guid facultyId)
        {
            var result = await _curriculumService.GetAllAsModelB(facultyId: facultyId);
            return Ok(result);
        }
        /// <summary>
        /// Método utilizado para obtener todas las mallas curriculares de una carrera específica.
        /// </summary>
        /// <param name="facultyId">Id del periodo académico.</param>
        /// <param name="careerId">Id del periodo académico.</param>
        /// <returns>Retorna un 200</returns>
        [HttpGet("get/{facultyId}/{careerId}")]
        public async Task<IActionResult> GetCurriculums(Guid facultyId, Guid careerId)
        {
            var result = await _curriculumService.GetAllAsModelB(careerId: careerId);
            return Ok(result);
        }


        /// <summary>
        /// Método utilizado para obtener el detalle de una malla curricular por Ajax.
        /// </summary>
        /// <param name="id">Id de la malla curricular.</param>
        /// <returns>Returna un PartialView</returns>
        [HttpGet("ciclos/get")]
        public async Task<IActionResult> GetAcademicYears(Guid id, string academicProgramCode)
        {
            var curriculum = await _curriculumService.GetAsync(id);
            var courses = await _academicYearCourseService.GetAllByCurriculumWithPrerequisites(id);

            if (!string.IsNullOrEmpty(academicProgramCode))
            {
                var academicProgram = await _academicProgramService.GetByCode(academicProgramCode);
                if (academicProgram != null)
                    courses = courses.Where(x => x.Course.AcademicProgramId == academicProgram.Id);
            }

            var result = courses
                .GroupBy(x => x.AcademicYear)
                .ToList();

            var model = result.Select(x => new AcademicYearViewModel
            {
                Number = x.Key,
                Courses = x.Select(y => new AcademicYearCourseViewModel
                {
                    Id = y.Id,
                    CourseId = y.CourseId,
                    Course = y.Course.Name,
                    IsElective = y.IsElective,
                    PreRequisites = y.PreRequisites.Select(z => new PreRequisiteViewModel
                    {
                        Course = z.Course?.FullName ?? "-",
                        Id = z.Id
                    }).ToList()
                }).ToList()
            }).ToList();

            model = model.OrderBy(x => x.Number).ToList();

            ViewData["type"] = curriculum.IsNew || curriculum.IsActive ? "edit" : "detail";
            return PartialView("_AcademicYearList", model);
        }

        /// <summary>
        /// Obtiene un pdf de los detalles de un plan de estudio
        /// </summary>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <param name="academicProgramId">Identificador del programa académico</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("ciclos/reporte-pro")]
        public async Task<IActionResult> GetAcademicYearDownloads(Guid curriculumId, Guid? academicProgramId)
        {
            var rr = await _academicYearCourseService.GetAllAsModelZById(curriculumId, academicProgramId);
            var curriculumList = rr.Select(
                    x => new CurriculumStudentReportRow
                    {
                        Code = x.Code,
                        Credit = x.Credit,
                        RequeridCredit = x.RequeridCredit,
                        Cycle = x.Cycle,
                        Name = x.Name,
                        PlannedHours = x.PlannedHours,
                        PracticalHours = x.PracticalHours,
                        TotalHours = x.PlannedHours + x.PracticalHours,
                        Speciality = x.Speciality,
                        Requirement = x.Requirement,
                        SeminarHours = x.SeminarHours,
                        VirtualHours = x.VirtualHours
                    }
                ).ToList();

            var numbs = curriculumList.Select(x => x.Cycle).Distinct().ToArray();

            var entity = await _curriculumService.GetAsModelA(id: curriculumId);

            var Settings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
            };
            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
            var model = new CurriculumStudentReport
            {
                CurriculumList = curriculumList,
                Logo = img,
                Year = entity.Year,
                Title = entity.Title,
                Cicles = numbs,
                Faculty = entity.Faculty
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Pdf/CurriculumStudentReport.cshtml", model);

            var objectSettings = new ObjectSettings()
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8"
                }
            };

            var pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = Settings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Método utilizado para obtener la lista de cursos disponibles en base a una palabra.
        /// </summary>
        /// <param name="term">Término ingresado por el usuario.</param>
        /// <param name="academicProgramId">Identificador del programa académico.</param>
        /// <returns>Retorna un 200</returns>
        [Route("cursos/get")]
        public async Task<IActionResult> GetCourses(string term, Guid? academicProgramId)
        {
            var courses = await _courseService.GetAllAsSelectClientSide(name: term, academicProgramId: academicProgramId);
            return Ok(new { items = courses });
        }

        /// <summary>
        /// Método utilizado para obtener la lista de cursos disponibles en base a una palabra.
        /// </summary>
        /// <param name="term">Término ingresado por el usuario.</param>
        /// <param name="academicProgramId">Identificador del programa académico.</param>
        /// <returns>Retorna un 200</returns>
        [Route("cursos/v2/get")]
        public async Task<IActionResult> GetCoursesV2(string searchValue, Guid? academicProgramId, bool? generalCourses = null)
        {
            var parameters = _select2Service.GetRequestParameters();
            var result = await _courseService.GetCoursesSelect2(parameters, null, searchValue, academicProgramId, generalCourses);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de pre-requisitos en base a los siguientes parámetros para ser usado en select
        /// </summary>
        /// <param name="curriculum">Identificador del plan de estudio</param>
        /// <param name="term">Texto de busqueda</param>
        /// <param name="courseId">Identificador del curso</param>
        /// <returns>Retorna un 200</returns>
        [Route("pre-requisitos/get")]
        public async Task<IActionResult> GetPreRequisiteCourses(Guid curriculum, string term, Guid courseId)
        {
            var courses = await _academicYearCourseService.GetAllAsSelect2ClientSide(curriculum, term, courseId);

            return Ok(new { items = courses });
        }

        //[Route("pre-requisitos/opcionales/get")]
        //public async Task<IActionResult> GetOptionalPreRequisiteCourses(Guid curriculum, string term, Guid courseId)
        //{
        //    var courses = await _academicYearCourseService.GetAllAsSelect2ClientSide(curriculum, term, courseId);
        //    return Ok(new { items = courses });
        //}

        /// <summary>
        /// Obtiene el listado de tipos de curso para ser usado en select
        /// </summary>
        /// <returns>Retorna un 200</returns>
        [HttpGet("tipo-cursos/get")]
        public async Task<IActionResult> GetCourseTypes()
        {
            var types = await _courseTypeService.GetAcademicYearsSelect2Template();
            var result = new
            {
                Items = types
            };

            return Ok(result);
        }

        /// <summary>
        /// Descarga la resolucion de creacion del plan de estudio
        /// </summary>
        /// <param name="id">Identificador del plan de estudi</param>
        /// <returns>Retorna un archivo</returns>
        [HttpGet("descargar/resolucion-de-creacion/{id}")]
        public async Task DownloadCreationResolution(Guid id)
        {
            var curriculum = await _curriculumService.GetAsync(id);
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS, curriculum.CreationResolutionFile.Split('/').Last());

                // Download file             
                var fileName = $"{curriculum.CreationResolutionNumber}.pdf";
                var text = $"attachment;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }

        /// <summary>
        /// Descarga la resolucion de aprobacion del plan de estudio
        /// </summary>
        /// <param name="id">Identificador del plan de estudi</param>
        /// <returns>Retorna un archivo</returns>
        [HttpGet("descargar/resolucion-de-aprobacion/{id}")]
        public async Task AprobeCreationResolution(Guid id)
        {
            var curriculum = await _curriculumService.GetAsync(id);
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.APROBERESOLUTIONS, curriculum.ApprovedResolutionFile.Split('/').Last());

                // Download file             
                var fileName = $"{curriculum.ApprovedResolutionNumber}.pdf";
                var text = $"attachment;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }

        /// <summary>
        /// Obtiene el pdf de los detalles del plan de estudio
        /// </summary>
        /// <param name="id">Identificador del plan de estudio</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [Route("pdf/{id}")]
        public async Task<IActionResult> DownloadCurriculumPdf(Guid id)
        {
            var rr = await _academicYearCourseService.GetAllAsModelA(curriculumId: id);


            var curriculumList = rr.Select(
                    x => new CoursesCurriculumViewModel
                    {
                        Id = x.Id,
                        AcademicYearNumber = x.AcademicYearNumber,
                        Area = x.Area,
                        Code = x.Code,
                        Credit = x.Credit,
                        Cycle = x.Cycle,
                        Name = x.Name,
                        PlannedHours = x.PlannedHours,
                        PracticalHours = x.PracticalHours,
                        Regularized = x.Regularized,
                        TotalHours = x.TotalHours,
                        Type = x.Type,
                        Requisites = x.Requisites.Count() > 0 ? string.Join(",", x.Requisites) : "Ningun Requisito",
                        CodRequisites = x.Requisites.Count() > 0 ? string.Join(",", x.CodRequisites) : "------",
                        Category = x.Category

                    }
                ).ToList();
            var numbs = curriculumList.Select(x => x.AcademicYearNumber).Distinct().ToArray();

            var entity = await _curriculumService.GetAsModelA(id: id);

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
            var model = new CurriculumReport
            {
                CurriculumList = curriculumList,
                Logo = img,
                Year = entity.Year,
                Title = entity.Title,
                Cicles = numbs
            };

            model.TechnologyOffice = _reportSettings.AdminDownloadCurriculumPdfTechnologyOffice;

            var curriculum = await _curriculumService.Get(id);
            if (curriculum != null)
            {
                var career = await _careerService.Get(curriculum.CareerId);
                model.Career = career != null ? career.Name : "-";

                if (career != null)
                {
                    var faculty = await _facultyService.Get(career.FacultyId);
                    model.Faculty = faculty != null ? faculty.Name : "-";
                }
            }

            var Settings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4,
                Margins = new MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Pdf/CurriculumReport.cshtml", model);

            var cssPtah = Path.Combine(_hostingEnvironment.WebRootPath, @"css/pages/pdf/curriculumreport.css");

            var objectSettings = new ObjectSettings()
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8",
                    UserStyleSheet = cssPtah
                }
            };

            var pdf = new HtmlToPdfDocument()
            {
                GlobalSettings = Settings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene el listado de los programas académicos para ser usado en tablas
        /// </summary>
        /// <param name="id">Identificador plan de estudio</param>
        /// <returns>Retorna un 200 con los datos de los programas académicos</returns>
        [HttpGet("programas-academicos/get")]
        public async Task<IActionResult> GetAcademicPrograms(Guid id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            return Ok(await _academicProgramService.AcademicProgramsDatatable(sentParameters, id));
        }
        #endregion

        #region CREATE

        /// <summary>
        /// Método utilizado para registrar un nuevo curso en un ciclo de la malla curricular.
        /// </summary>
        /// <param name="model">objeto con la información del curso a ingresar.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no asignar el curso al plan de estudio.</returns>
        [HttpPost("editar/{curriculum}/registrar/curso")]
        public async Task<IActionResult> CreateAcademicYearCourse(Guid curriculum, AddExistingCourseViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Por favor, revise la información ingresada.");

            if (await _academicYearCourseService.AnyByCourseIdAndAndCurriculumId(model.Course, curriculum))
                return BadRequest("El curso ya esta registrado en la malla");

            var academicYearCourse = new AcademicYearCourse
            {
                CurriculumId = curriculum,
                AcademicYear = model.AcademicYear,
                CourseId = model.Course,
                IsElective = model.IsElective,
                RequiredCredits = model.RequiredCredits
            };

            await _academicYearCourseService.InsertAsync(academicYearCourse);

            var course = await _courseService.GetAsync(model.Course);

            if (course.AcademicProgramId.HasValue)
            {
                var exist = await _academicProgramCurriculumService.AnyByAcademicProgramAndCurriculum(course.AcademicProgramId.Value, academicYearCourse.CurriculumId);

                if (!exist)
                {
                    await _academicProgramCurriculumService.InsertAsync(new AcademicProgramCurriculum
                    {
                        AcademicProgramId = course.AcademicProgramId.Value,
                        CurriculumId = academicYearCourse.CurriculumId
                    });
                }
            }

            return Ok();
        }

        /// <summary>
        /// Método utilizado para registrar un nuevo curso en un ciclo de la malla curricular.
        /// </summary>
        /// <param name="model">objeto con la información del curso a ingresar.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no asignar el curso al plan de estudio.</returns>
        [HttpPost("registrar/nuevo-curso")]
        public async Task<IActionResult> CreateCourse(AddCourseViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("La infomación ingresada no es correcta.");

            var curriculum = await _curriculumService.Get(model.CurriculumId);

            var course = new Course
            {
                ShortCode = model.ShortCode,
                Code = model.ShortCode,
                Name = model.Name,
                CourseTypeId = model.TypeId,
                Credits = model.Credits,
                PracticalHours = model.PracticalHours,
                TheoreticalHours = model.TheoreticalHours,
                SeminarHours = model.SeminarHours,
                VirtualHours = model.VirtualHours,
                CareerId = model.CareerId,
                CourseComponentId = model.ComponentId,
                AreaId = model.AreaId != Guid.Empty && model.AreaId != null ? model.AreaId : null,
                AcademicProgramId = curriculum.AcademicProgramId
            };

            await _courseService.InsertAsync(course);

            var academicYearCourse = new AcademicYearCourse
            {
                CurriculumId = model.CurriculumId,
                AcademicYear = (byte)model.AcademicYear,
                Course = course,
                IsElective = model.IsElective,
                RequiredCredits = model.RequiredCredits
            };
            await _academicYearCourseService.InsertAsync(academicYearCourse);

            if (model.AcademicProgramId != Guid.Empty && model.AcademicProgramId != null)
            {
                var exist = await _academicProgramCurriculumService.AnyByAcademicProgramAndCurriculum(model.AcademicProgramId.Value, model.CurriculumId);

                if (!exist)
                {
                    await _academicProgramCurriculumService.InsertAsync(new AcademicProgramCurriculum
                    {
                        AcademicProgramId = model.AcademicProgramId.Value,
                        CurriculumId = model.CurriculumId
                    });
                }
            }

            return Ok();
        }

        [HttpGet("get-plan-estudio-curso")]
        public async Task<IActionResult> GetAcademicYearCourse(Guid academicYerCourseId)
        {
            var academicYearCourse = await _academicYearCourseService.GetAsync(academicYerCourseId);
            var course = await _courseService.GetAsync(academicYearCourse.CourseId);
            var anyCourseTerm = await _courseService.AnyCourseTerm(course.Id);

            var result = new
            {
                shortCode = string.IsNullOrEmpty(course.ShortCode) ? course.Code : course.ShortCode,
                course.Name,
                course.PracticalHours,
                course.TheoreticalHours,
                course.VirtualHours,
                course.SeminarHours,
                course.Credits,
                academicYearCourse.RequiredCredits,
                academicYearCourse.AcademicYear,
                course.CourseTypeId,
                academicYearCourse.IsElective,
                course.AreaId,
                course.CourseComponentId,
                course.AcademicProgramId,
                anyCourseTerm
            };

            return Ok(result);
        }

        [HttpPost("editar/curso")]
        public async Task<IActionResult> EditCourse(AddCourseViewModel model)
        {

            var academicYearCourse = await _academicYearCourseService.GetAsync(model.AcademicYearCourseId);
            var course = await _courseService.GetAsync(academicYearCourse.CourseId);
            var curriculum = await _curriculumService.GetAsync(academicYearCourse.CurriculumId);

            if (await _courseService.AnyCourseTerm(course.Id))
                return BadRequest("El curso tiene información relacionada.");

            course.ShortCode = model.ShortCode;
            course.Code = model.ShortCode;

            course.Name = model.Name;
            course.CourseTypeId = model.TypeId;
            course.Credits = model.Credits;
            course.PracticalHours = model.PracticalHours;
            course.TheoreticalHours = model.TheoreticalHours;
            course.SeminarHours = model.SeminarHours;
            course.VirtualHours = model.VirtualHours;
            course.CourseComponentId = model.ComponentId;
            course.AreaId = model.AreaId != Guid.Empty && model.AreaId != null ? model.AreaId : null;
            course.AcademicProgramId = curriculum.AcademicProgramId;

            academicYearCourse.AcademicYear = (byte)model.AcademicYear;
            academicYearCourse.IsElective = model.IsElective;
            academicYearCourse.RequiredCredits = model.RequiredCredits;

            await _courseService.UpdateAsync(course);

            return Ok();
        }
        /// <summary>
        /// Método utilizado para registrar un nuevo pre requisito de un curso
        /// </summary>
        /// <param name="Id">Id del curso en la malla curricular</param>
        /// <param name="Course">Id del curso que será pre requisito</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no agregar el prerequisito.</returns>
        [HttpPost("registrar/prerequisito")]
        public async Task<IActionResult> CreateAcademicYearCoursePreRequisite(Guid Id, Guid Course)
        {
            if (await _academicYearCourseService.AnyByIdAndCourseId(Id, Course))
                return BadRequest("No puede ser pre-requisito de si mismo");

            if (await _academicYearCoursePreRequisiteService.AnyByAcademicYearCourseAndCourseId(Id, Course))
                return BadRequest("El curso ya es un pre-requisito");

            var academicYearCoursePreRequisite = new AcademicYearCoursePreRequisite
            {
                AcademicYearCourseId = Id,
                CourseId = Course
            };

            await _academicYearCoursePreRequisiteService.InsertAsync(academicYearCoursePreRequisite);

            return Ok();
        }

        /// <summary>
        /// Método utilizado para registrar un nuevo pre requisito de un curso
        /// </summary>
        /// <param name="model">Objeto que contiene los datos del pre-requisito</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no agregar el prerequisito.</returns>
        [HttpPost("registrar/prerequisitos")]
        public async Task<IActionResult> CreateCoursePreRequisites(EditPreRequisiteViewModel model)
        {
            foreach (var item in model.Courses)
            {
                if (await _academicYearCourseService.AnyByIdAndCourseId(model.Id, item))
                    return BadRequest("No puede ser pre-requisito de si mismo");
            }

            foreach (var item in model.OptionalCourses)
            {
                if (await _academicYearCourseService.AnyByIdAndCourseId(model.Id, item))
                    return BadRequest("No puede ser pre-requisito de si mismo");
            }

            var oldRequisites = await _academicYearCoursePreRequisiteService.GetAllByFilter(academicYearCourseId: model.Id);
            await _academicYearCoursePreRequisiteService.DeleteRangeAsync(oldRequisites);

            var newPrerequisites = new List<AcademicYearCoursePreRequisite>();

            foreach (var item in model.Courses)
            {
                var academicYearCoursePreRequisite = new AcademicYearCoursePreRequisite
                {
                    AcademicYearCourseId = model.Id,
                    CourseId = item,
                    IsOptional = false
                };

                newPrerequisites.Add(academicYearCoursePreRequisite);
            }

            foreach (var item in model.OptionalCourses)
            {
                var academicYearCoursePreRequisite = new AcademicYearCoursePreRequisite
                {
                    AcademicYearCourseId = model.Id,
                    CourseId = item,
                    IsOptional = true
                };

                newPrerequisites.Add(academicYearCoursePreRequisite);
            }

            await _academicYearCoursePreRequisiteService.InsertRangeAsync(newPrerequisites);

            var oldCertificates = await _academicYearCourseCertificateService.GetCourseCertificates(model.Id);
            await _academicYearCourseCertificateService.DeleteRange(oldCertificates);
            var newCertificates = new List<AcademicYearCourseCertificate>();
            foreach (var item in model.Certificates)
            {
                newCertificates.Add(new AcademicYearCourseCertificate
                {
                    AcademicYearCourseId = model.Id,
                    CourseCertificateId = item
                });
            }
            await _academicYearCourseCertificateService.InsertRange(newCertificates);

            var academicYearCourse = await _academicYearCourseService.GetAsync(model.Id);
            academicYearCourse.RequiredCredits = model.Credits;
            academicYearCourse.CompetencieId = model.CompetencieId;
            academicYearCourse.IsExonerable = model.IsExonerable;
            academicYearCourse.IsElective = model.IsElective;
            await _academicYearCourseService.UpdateAsync(academicYearCourse);

            return Ok();
        }
        #endregion

        /// <summary>
        /// Método para activar el plan estudio
        /// </summary>
        /// <param name="id">Identificador del curso</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no activar el plan de estudio.</returns>
        [HttpPost("activar")]
        public async Task<IActionResult> Activate(Guid id)
        {
            var curriculum = await _curriculumService.GetAsync(id);

            curriculum.IsActive = true;
            curriculum.IsNew = false;

            await _curriculumService.UpdateAsync(curriculum);

            return Ok();
        }

        #region DELETE
        /// <summary>
        /// Eliminar un plan de estudio
        /// </summary>
        /// <param name="id">Identificador del plan de estudio</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar el plan de estudio.</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> DeleteCurriculum(Guid id)
        {
            if (await _context.Students.AnyAsync(x => x.CurriculumId == id))
                return BadRequest("Existen estudiantes asociados al plan de estudio.");

            var coursePrerequisites = await _context.AcademicYearCoursePreRequisites.Where(x => x.AcademicYearCourse.CurriculumId == id).ToListAsync();
            var academicYearCourses = await _context.AcademicYearCourses.Where(x => x.CurriculumId == id).ToListAsync();
            var curriculum = await _context.Curriculums.Where(x => x.Id == id).FirstOrDefaultAsync();

            _context.AcademicYearCoursePreRequisites.RemoveRange(coursePrerequisites);
            _context.AcademicYearCourses.RemoveRange(academicYearCourses);
            _context.Curriculums.Remove(curriculum);

            await _context.SaveChangesAsync();
            return Ok();
        }

        /// <summary>
        /// Método utilizado para eliminar un curso de un ciclo de la malla curricular.
        /// </summary>
        /// <param name="Id">Id del curso en el ciclo.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar el curso del plan de estudio.</returns>
        [HttpPost("eliminar/curso")]
        public async Task<IActionResult> DeleteAcademicYearCourse(Guid Id)
        {
            var academicYearCourse = await _academicYearCourseService.GetAsync(Id);

            var course = await _courseService.GetAsync(academicYearCourse.CourseId);

            if (await _courseService.AnyCourseTerm(course.Id))
                return BadRequest("El curso tiene información relacionada.");

            var coursePrerequisites = await _academicYearCoursePreRequisiteService.GetAllByFilter(academicYearCourseId: Id);
            await _academicYearCoursePreRequisiteService.DeleteRangeAsync(coursePrerequisites);

            if (course.AcademicProgramId.HasValue)
            {
                var courseCount = await _academicYearCourseService.CountAll(curriculumId: academicYearCourse.CurriculumId, academicProgramId: course.AcademicProgramId);

                if (courseCount == 1)
                {
                    var academicProgram = await _academicProgramCurriculumService.GetByFilter(course.AcademicProgramId.Value, academicYearCourse.CurriculumId);

                    if (academicProgram != null)
                        await _academicProgramCurriculumService.DeleteAsync(academicProgram);
                }
            }

            await _academicYearCourseService.DeleteAsync(academicYearCourse);

            return Ok();
        }

        /// <summary>
        /// Método utilizado para eliminar un ciclo de la malla curricular. Eliminar un ciclo, eliminara tambien todos los cursos dentro de este.
        /// </summary>
        /// <param name="Id">Id del ciclo.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar el ciclo del plan de estudio.</returns>
        [HttpPost("eliminar/ciclo")]
        public async Task<IActionResult> DeleteAcademicYear(byte year)
        {
            var listCourses = await _academicYearCourseService.GetAll(academicYear: year);
            var listPrerequisites = await _academicYearCoursePreRequisiteService.GetAllByFilter(year);

            await _academicYearCoursePreRequisiteService.DeleteRangeAsync(listPrerequisites);
            await _academicYearCourseService.DeleteRangeAsync(listCourses);

            return Ok();
        }
        /// <summary>
        /// Método utilizado para eliminar un pre-requisito de un curso.
        /// </summary>
        /// <param name="Id">Id del pre-requisito.</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no eliminar el pre-requisito.</returns>
        [HttpPost("eliminar/prerequisito")]
        public async Task<IActionResult> DeleteAcademicYearCoursePreRequisite(Guid Id)
        {
            var academicYearCoursePreRequisite = await _academicYearCoursePreRequisiteService.GetAsync(Id);

            await _academicYearCoursePreRequisiteService.DeleteAsync(academicYearCoursePreRequisite);

            return Ok();
        }
        #endregion

        /// <summary>
        /// Obtiene El detalle de los creditos del plan de estudio
        /// </summary>
        /// <param name="id">Identificador del plan de estudio</param>
        /// <returns>Retorna un 200</returns>
        [HttpGet("detalle/{id}/creditos-ciclo/get")]
        public async Task<IActionResult> GetAcademicYearCredits(Guid id)
        {
            var academicYearCredits = await _academicYearCreditService.GetCurriculumAcademicYearCredits(id);
            var academicYears = await _curriculumService.GetAllAcademicYears(id);

            var result = academicYears
                .Where(x => x > 0)
                .Select(x => new
                {
                    academicYear = x,
                    startCredits = academicYearCredits.FirstOrDefault(y => y.AcademicYear == x)?.StartCredits ?? 0,
                    endCredits = academicYearCredits.FirstOrDefault(y => y.AcademicYear == x)?.EndCredits ?? 0,
                    credits = academicYearCredits.FirstOrDefault(y => y.AcademicYear == x)?.Credits ?? 0,
                }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Actualiza los creditos para cada ciclo académico de un plan de estudio
        /// </summary>
        /// <param name="id">Identificador del Plan de Estudio</param>
        /// <param name="academicYears">Objetos que contienen información de los ciclos académicos</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no actualizar los ciclos académicos.</returns>
        [HttpPost("detalle/{id}/creditos-ciclo/actualizar")]
        public async Task<IActionResult> UpdateAcademicYearCredits(Guid id, List<AcademicYearCreditViewModel> academicYears)
        {
            var creditsModality = int.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.TERM_CREDITS_MODALITY));

            var academicYearCredits = await _academicYearCreditService.GetCurriculumAcademicYearCredits(id);
            var newAcademicYearCredits = new List<AcademicYearCredit>();

            if (academicYears.Any(x => x.StartCredits > x.EndCredits))
                return BadRequest("El mínimo de créditos no puede ser mayor al máximo");

            if (academicYears.Any(x => academicYears.Any(y => y.AcademicYear != x.AcademicYear
            && ((y.StartCredits <= x.StartCredits && x.StartCredits <= y.StartCredits) || (y.StartCredits <= x.EndCredits && x.EndCredits <= y.StartCredits)))))
                return BadRequest("Hay un cruce en los rangos de créditos");

            foreach (var item in academicYears)
            {
                var academicYearCredit = academicYearCredits.FirstOrDefault(x => x.AcademicYear == item.AcademicYear);
                if (academicYearCredit == null)
                {
                    academicYearCredit = new AcademicYearCredit
                    {
                        AcademicYear = item.AcademicYear,
                        Credits = creditsModality == ConstantHelpers.Term.CreditsModality.ACADEMIC_YEAR_CREDITS_CONFIGURATION ? item.Credits : 0,
                        CurriculumId = id,
                        StartCredits = item.StartCredits,
                        EndCredits = item.EndCredits
                    };

                    newAcademicYearCredits.Add(academicYearCredit);
                }
                else
                {
                    academicYearCredit.StartCredits = item.StartCredits;
                    academicYearCredit.EndCredits = item.EndCredits;
                    academicYearCredit.Credits = creditsModality == ConstantHelpers.Term.CreditsModality.ACADEMIC_YEAR_CREDITS_CONFIGURATION ? item.Credits : 0;
                }
            }

            if (newAcademicYearCredits.Count > 0)
                await _academicYearCreditService.InsertRange(newAcademicYearCredits);
            else
                await _academicYearCreditService.UpdateRange(academicYearCredits);

            return Ok();
        }

        [HttpGet("obtener-competencias-vista")]
        public async Task<IActionResult> EditCompetenciesPartialView(Guid curriculumId, byte type)
        {
            var competencies = await _context.CurriculumCompetencies.Where(x => x.CurriculumId == curriculumId && x.Competencie.Type == type)
                .Select(x => new CompetencieViewModel
                {
                    CompetencieId = x.CompetencieId,
                    Name = x.Competencie.Name,
                    Description = x.Description
                })
                .ToListAsync();

            return PartialView(competencies);
        }

        [HttpPost("editar-descripcion-competencias")]
        public async Task<IActionResult> EditCompetenciesDescription(CurriculumViewModel model)
        {
            var competencies = await _context.CurriculumCompetencies.Where(x => x.CurriculumId == model.Id).ToListAsync();

            if (model.Competencies != null && model.Competencies.Any())
            {

                foreach (var item in competencies)
                {
                    if (model.Competencies.Any(y => y.CompetencieId == item.CompetencieId))
                    {
                        var competencie = model.Competencies.Where(x => x.CompetencieId == item.CompetencieId).FirstOrDefault();
                        item.Description = competencie.Description;
                    }
                }
            }

            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
