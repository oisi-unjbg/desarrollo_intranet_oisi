using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.CourseEquivalence;
using AKDEMIC.ENROLLMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Identity;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.CORE.Options;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.IO;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Hosting;
using AKDEMIC.ENROLLMENT.Model;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/equivalencia")]
    public class CourseEquivalenceController : BaseController
    {
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly ICareerService _careerService;
        private readonly ICurriculumService _curriculumService;
        private readonly ICourseEquivalenceService _courseEquivalenceService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly ITermService _termService;
        private readonly IStudentService _studentService;
        private readonly IStudentObservationService _studentObservationService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IUserService _userService;
        private readonly IFacultyService _facultyService;
        private readonly IAcademicProgramService _academicProgramService;
        private readonly ICurriculumEquivalenceService _curriculumEquivalenceService;

        public CourseEquivalenceController(
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager,
            ICareerService careerService,
            ICurriculumService curriculumService,
            IAcademicYearCourseService academicYearCourseService,
            ITermService termService,
            ICourseEquivalenceService courseEquivalenceService,
            IStudentService studentService,
            IStudentObservationService studentObservationService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IFacultyService facultyService,
            IAcademicProgramService academicProgramService,
            IUserService userService,
            ICurriculumEquivalenceService curriculumEquivalenceService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IConfigurationService configurationService,
            IWebHostEnvironment hostingEnvironment
            ) : base(userManager, dataTablesService, configurationService)
        {
            _careerService = careerService;
            _curriculumService = curriculumService;
            _academicYearCourseService = academicYearCourseService;
            _termService = termService;
            _courseEquivalenceService = courseEquivalenceService;
            _studentService = studentService;
            _studentObservationService = studentObservationService;
            _storageCredentials = storageCredentials;
            _userService = userService;
            _facultyService = facultyService;
            _academicProgramService = academicProgramService;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _curriculumEquivalenceService = curriculumEquivalenceService;
        }
        /// <summary>
        /// Retorna la vista inicial de la gestión de equivalencias de cursos
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de escuelas habilitadas para equivalencia (escuelas con dos planes o más)
        /// </summary>
        /// <param name="search">Término para filtrar la lista</param>
        /// <returns>Lista de escuelas</returns>
        [HttpGet("carreras/get")]
        public async Task<IActionResult> GetCareers(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _careerService.GetEquivalenceDataDatatable(sentParameters, search, User);
            return Ok(result);
        }
        /// <summary>
        /// Vista de gestión de equivalencias de una escuela
        /// </summary>
        /// <param name="id">Id del plan de estudios</param>
        /// <returns>Vista de gestión de equivalencias</returns>
        [HttpGet("cursos/{id}")]
        public async Task<IActionResult> Courses(Guid id)
        {
            //var lastCurriculum = await _curriculumService.GetCareerLastCurriculum(id);
            var lastCurriculum = await _curriculumService.Get(id);
            if (lastCurriculum == null)
            {
                ErrorToastMessage("La escuela no presenta malla curricular");
                return RedirectToAction("Index");
            }

            var career = await _careerService.Get(lastCurriculum.CareerId);
            var faculty = await _facultyService.Get(career.FacultyId);

            //var previousCurriculum = await _curriculumService.GetCareerPreviousCurriculum(id);
            var previousCurriculum = await _curriculumService.GetCurriculumPrevCurriculum(id);
            var curriculumEquivalence = await _curriculumEquivalenceService.GetByNewCurriculumId(id);
            if (curriculumEquivalence != null)
                previousCurriculum = await _curriculumService.Get(curriculumEquivalence.OldCurriculumId);

            var model = new CoursesViewModel
            {
                CurriculumId = lastCurriculum.Id,
                Career = career.Name,
                Faculty = faculty.Name,
                NewCurriculumIsNew = lastCurriculum.IsNew,
                NewCurriculumIsActive = lastCurriculum.IsActive,
                NewCurriculumTerm = lastCurriculum.Name,
                NewCurriculumTermId = lastCurriculum.Id,
                OldCurriculumIsActive = previousCurriculum.IsActive,
                OldCurriculumTerm = previousCurriculum.Name,
            };

            return View(model);
        }
        /// <summary>
        /// Retorna la lista de cursos del último plan de la escuela
        /// </summary>
        /// <param name="id">Id de la escuela</param>
        /// <param name="programId">Id del programa académico</param>
        /// <returns>Lista de cursos</returns>
        [HttpGet("cursos/get/{id}")]
        public async Task<IActionResult> GetCourses(Guid id, Guid? programId)
        {
            var lastCurriculum = await _curriculumService.Get(id);
            if (lastCurriculum == null) return BadRequest("La escuela no presenta malla curricular");

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _courseEquivalenceService.GetEquivalenceDatatable(sentParameters, lastCurriculum.Id, programId);

            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte PDF de convalidaciones del último plan de estudios de una escuela
        /// </summary>
        /// <param name="id">Id del plan de estudios</param>
        /// <param name="programId">Id del programa académico</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("cursos/get/{id}/pdf")]
        public async Task<IActionResult> GetCoursesPdf(Guid id, Guid? programId)
        {
            var lastCurriculum = await _curriculumService.Get(id);
            if (lastCurriculum == null) return BadRequest("La escuela no presenta malla curricular");

            var result = await _courseEquivalenceService.GetEquivalenceData(lastCurriculum.Id, programId);
            var list = result.Select(x => new CourseViewModel
            {
                AcademicYear = x.AcademicYear,
                Code = x.Code,
                Credits = x.Credits,
                Replace = x.Replace,
                Duplicated = x.Duplicated,
                EquivalenceId = x.EquivalenceId,
                Id = x.Id,
                Name = x.Name,
                OldAcademicYear = x.OldAcademicYear,
                OldCode = x.OldCode,
                OldCredits = x.OldCredits,
                OldName = x.OldName,
                AcademicProgram = x.AcademicProgram
            }).ToList();
            var academicprogram = new AcademicProgram();
            if (programId.HasValue && programId != Guid.Empty)
                academicprogram = await _academicProgramService.Get(programId.Value);

            var career = await _careerService.Get(lastCurriculum.CareerId);
            var faculty = await _facultyService.Get(career.FacultyId);

            var previousCurriculum = await _curriculumService.GetCurriculumPrevCurriculum(id);
            var curriculumEquivalence = await _curriculumEquivalenceService.GetByNewCurriculumId(id);
            if (curriculumEquivalence != null)
                previousCurriculum = await _curriculumService.Get(curriculumEquivalence.OldCurriculumId);

            var model = new CoursesPdfViewModel
            {
                List = list,
                CurriculumId = lastCurriculum.Id,
                Career = career.Name,
                Faculty = faculty.Name,
                NewCurriculumIsNew = lastCurriculum.IsNew,
                NewCurriculumIsActive = lastCurriculum.IsActive,
                NewCurriculumTerm = lastCurriculum.Name,
                NewCurriculumTermId = lastCurriculum.Id,
                OldCurriculumIsActive = previousCurriculum.IsActive,
                OldCurriculumTerm = previousCurriculum.Name,
                AcademicProgram = academicprogram.Name ?? "Todos"
            };

            var logoConfiguration = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_LOGO_PATH);
            if (!string.IsNullOrEmpty(logoConfiguration))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION, logoConfiguration);

                    var extension = Path.GetExtension(logoConfiguration);
                    extension = extension.Replace(".", "");
                    model.Logo = $"data:image/{extension};base64,{Convert.ToBase64String(mem.ToArray())}";
                }
            }
            else
                model.Logo = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            model.SubheaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUBHEADER_TEXT);
            model.HeaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_HEADER_TEXT);
            model.SuperiorText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUPERIOR_TEXT);

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"EQUIVALENCIAS POR CURSO"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/CourseEquivalence/CoursesPdf.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }
        /// <summary>
        /// Retorna la lista de programas académicos relacionados al último plan de la escuela
        /// </summary>
        /// <param name="id">Id del plan de estudios</param>
        /// <returns>Lista de programas</returns>
        [HttpGet("cursos/{id}/programas-academicos/get")]
        public async Task<IActionResult> GetCareerAcademicProgramsV2(Guid id)
        {
            var programs = await _academicProgramService.GetCareerAcademicProgramsByPlan(id);
            var result = new
            {
                items = programs
            };

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de cursos del plan anterior de la escuela
        /// </summary>
        /// <param name="id">Id del plan de estudios</param>
        /// <returns>Lista de cursos</returns>
        [Route("cursos/prev/get/{id}")]
        public async Task<IActionResult> GetPrevCourses(Guid id)
        {
            var prevCurriculum = await _curriculumService.GetCurriculumPrevCurriculum(id);
            var curriculumEquivalence = await _curriculumEquivalenceService.GetByNewCurriculumId(id);
            if (curriculumEquivalence != null)
                prevCurriculum = await _curriculumService.Get(curriculumEquivalence.OldCurriculumId);

            if (prevCurriculum == null) return BadRequest("La escuela no presenta malla curricular previa");

            var courses = await _academicYearCourseService.GetCurriculumCoursesSelect2(prevCurriculum.Id);

            var result = new
            {
                items = courses
            };

            return Ok(result);
        }
        /// <summary>
        /// Método para crear una nueva equivalencia de curso
        /// </summary>
        /// <param name="model">Parámetros de la equivalencia</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("cursos/crear")]
        public async Task<IActionResult> CreateCourseEquivalence(CourseEquivalenceViewModel model)
        {
            //var lastCurriculum = await _curriculumService.GetCareerLastCurriculum(model.CareerId);
            //if (lastCurriculum == null) return BadRequest("La escuela no presenta malla curricular");

            var courseEquivalence = new CourseEquivalence
            {
                NewAcademicYearCourseId = model.AcademicYearCourseId,
                OldAcademicYearCourseId = model.OldAcademicYearCourseId,
                ReplaceGrade = model.ReplaceGrade,
                IsOptional = model.IsOptional
            };

            await _courseEquivalenceService.Insert(courseEquivalence);
            return Ok();
        }
        /// <summary>
        /// Método para eliminar una equivalencia de cursos del plan
        /// </summary>
        /// <param name="id">Id de la escuela</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("cursos/eliminar")]
        public async Task<IActionResult> DeleteCourseEquivalence(Guid id)
        {
            await _courseEquivalenceService.DeleteById(id);
            return Ok();
        }
        /// <summary>
        /// Función para activar un plan de estudios inactivo, esto lo ddefinirá como el plan usado para nuevos ingresantes
        /// </summary>
        /// <param name="id">Id de la escuela</param>
        /// <param name="curriculumId">Id del plan de estudios</param>
        /// <returns>Vista inicial del controlador</returns>
        [HttpPost("activar-malla/cursos/{curriculumId}")]
        public async Task<IActionResult> ActivateCurriculum(Guid id, Guid curriculumId)
        {
            await _curriculumService.ActivateCurriculum(id, curriculumId);
            return RedirectToAction("Index");
        }
        /// <summary>
        /// Método POST para convalidar a todos los estudiantes de la malla anterior a la actual de una escuela
        /// </summary>
        /// <param name="model">Objeto con los datos del nuevo plan</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("procesar")]
        public async Task<IActionResult> ProcessStudents(ProcessViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Revise la información ingresada");
            await _curriculumService.ProcessStudents(model.CurriculumId, User);
            return Ok();
        }
        /// <summary>
        /// Método GET usado internamente para convalidar a todos los estudiantes de una malla anterior
        /// </summary>
        /// <param name="careerId">Id del nuevo plan</param>
        /// <returns>Retorna un mensaje satisfactorio</returns>
        [HttpGet("procesar/{curriculumId}")]
        public async Task<IActionResult> ProcessStudents(Guid curriculumId)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            if (!ModelState.IsValid) return BadRequest("Revise la información ingresada");
            await _curriculumService.ProcessStudents(curriculumId);
            return Ok($"Estudiantes procesados! Tiempo transcurrido: {stopwatch.Elapsed.ToString()}");
        }
        /// <summary>
        /// Retorna la lista de estudiantes del plan de estudios anterior
        /// </summary>
        /// <param name="careerId">Id del plan de estudios nuevo</param>
        /// <param name="searchValue">Texto a filtrar en los estudiantes</param>
        /// <returns>Lista de estudiantes</returns>
        [HttpGet("alumnos/get/{curriculumId}")]
        public async Task<IActionResult> GetStudents(Guid curriculumId, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var prevCurriculum = await _curriculumService.GetCurriculumPrevCurriculum(curriculumId);
            var curriculumEquivalence = await _curriculumEquivalenceService.GetByNewCurriculumId(curriculumId);
            if (curriculumEquivalence != null)
                prevCurriculum = await _curriculumService.Get(curriculumEquivalence.OldCurriculumId);

            var result = await _studentService.GetCurriculumStudentsDatatable(sentParameters, searchValue, prevCurriculum.Id);
            return Ok(result);
        }
        /// <summary>
        /// Método para convalidar a un único estudiante de la malla anterior a la actual
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("alumnos/procesar")]
        public async Task<IActionResult> ProcessStudent(Guid id, Guid curriculumId)
        {
            await _curriculumService.ProcessStudent(id, curriculumId);
            var term = await _termService.GetActiveTerm();

            var entity = new StudentObservation
            {
                StudentId = id,
                Observation = "Convalidación de la malla anterior por tabla de equivalencia",
                UserId = _userManager.GetUserId(User),
                Type = ConstantHelpers.OBSERVATION_TYPES.EQUIVALENCE,
                TermId = term != null ? term.Id : (Guid?)null
            };
            await _studentObservationService.Insert(entity);

            return Ok();
        }
        /// <summary>
        /// Método para convalidar a un estudiante con las observaciones indicadas y el documento respectivo 
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <param name="model">Modelo con el documento y observaciones</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("cursos/{curriculumId}/convalidar-alumno")]
        public async Task<IActionResult> ProcessModalStudent(Guid curriculumId, ProcessModalStudentViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            await _curriculumService.ProcessStudent(model.StudentId, curriculumId);

            var term = await _termService.GetActiveTerm();
            var storage = new CloudStorageService(_storageCredentials);
            var entity = new StudentObservation
            {
                StudentId = model.StudentId,
                Observation = model.ObservationStudent,
                UserId = _userManager.GetUserId(User),
                Type = ConstantHelpers.OBSERVATION_TYPES.EQUIVALENCE,
                TermId = term != null ? term.Id : (Guid?)null
            };

            if (model.File != null)
            {
                entity.File = await storage.UploadFile(model.File.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.RESOLUTIONS,
              System.IO.Path.GetExtension(model.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.ENROLLMENT);
            }

            await _studentObservationService.Insert(entity);
            return Ok();
        }

        /// <summary>
        /// Retorna la lista de planes de estudios anteriores al plan de la equivalencia
        /// </summary>
        /// <param name="id">Id del plan de estudios</param>
        /// <returns>Lista de planes anteriores</returns>
        [HttpGet("cursos/{id}/planes-anteriores/get")]
        public async Task<IActionResult> GetPrevCurriculumsList(Guid id)
        {
            var curriculum = await _curriculumService.Get(id);
            var curriculums = await _curriculumService.GetAllCurriculumsByCareer(curriculum.CareerId);

            var prevCurriculums = curriculums
                .Where(x => x.Year < curriculum.Year)
                .Select(x => new
                {
                    id = x.Id,
                    text = $"{x.Year}-{x.Code}"
                })
                .OrderByDescending(x => x.text)
                .ToList();

            var result = new
            {
                items = prevCurriculums
            };

            return Ok(result);
        }

        [HttpPost("cursos/{id}/actualiza-plan-anterior")]
        public async Task<IActionResult> UpdateOldCurriculum(Guid id, Guid oldCurriculumId)
        {
            var entity = new CurriculumEquivalence
            {
                NewCurriculumId = id,
                OldCurriculumId = oldCurriculumId
            };
            await _curriculumEquivalenceService.Insert(entity);
            return RedirectToAction("Courses", new { id = entity.NewCurriculumId });
        }
    }
}
