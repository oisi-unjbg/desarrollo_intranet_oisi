using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.ViewModels.TeacherPortafolioViewModels;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.Controllers
{
    [Authorize]
    [Area("Teacher")]
    [Route("docente/portafolio")]
    public class TeacherPortfolioController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ITeacherPortfolioService _teacherPortfolioService;
        private readonly IUserService _userService;
        private readonly IAcademicCalendarDateService _academicCalendarDateService;
        private readonly ITermService _termService;
        private readonly ITeacherService _teacherService;
        private readonly ITeacherScheduleService _teacherScheduleService;
        private readonly INonTeachingLoadScheduleService _nonTeachingLoadScheduleService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly INonTeachingLoadService _nonTeachingLoadService;
        private readonly AkdemicContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICurriculumService _curriculumService;
        private readonly IClassStudentService _classStudentService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly ICloudStorageService _cloudStorageService;

        public TeacherPortfolioController(
            IDataTablesService dataTablesService,
            ITeacherPortfolioService teacherPortfolioService,
            IUserService userService,
            IAcademicCalendarDateService academicCalendarDateService,
            ITermService termService,
            ITeacherService teacherService,
            ITeacherScheduleService teacherScheduleService,
            INonTeachingLoadScheduleService nonTeachingLoadScheduleService,
            ITeacherSectionService teacherSectionService,
            INonTeachingLoadService nonTeachingLoadService,
            AkdemicContext context,
            UserManager<ApplicationUser> userManager,
            ICurriculumService curriculumService,
            IClassStudentService classStudentService,
            IAcademicYearCourseService academicYearCourseService,
            ICloudStorageService cloudStorageService
            )
        {
            _dataTablesService = dataTablesService;
            _teacherPortfolioService = teacherPortfolioService;
            _userService = userService;
            _academicCalendarDateService = academicCalendarDateService;
            _termService = termService;
            _teacherService = teacherService;
            _teacherScheduleService = teacherScheduleService;
            _nonTeachingLoadScheduleService = nonTeachingLoadScheduleService;
            _teacherSectionService = teacherSectionService;
            _nonTeachingLoadService = nonTeachingLoadService;
            _context = context;
            _userManager = userManager;
            _curriculumService = curriculumService;
            _classStudentService = classStudentService;
            _academicYearCourseService = academicYearCourseService;
            _cloudStorageService = cloudStorageService;
        }

        [HttpGet("")]
        [HttpGet("{teacherId}")]
        public async Task<IActionResult> Index(string teacherId)
        {
            return Redirect("/");
        }

        [HttpGet("folder/{routeName}/{teacherId}")]
        [HttpGet("folder/{routeName}")]
        public async Task<IActionResult> Folder(string routeName, string teacherId)
        {
            return RedirectToAction("Index", "Home");
        }

        [HttpPost("subir-archivos/{type}")]
        public async Task<IActionResult> UploadFiles(byte type, IFormFile file)
        {
            var url = await _cloudStorageService.UploadFile(file.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.TEACHER_PORTFOLIO, Path.GetExtension(file.FileName));
            var userId = _userManager.GetUserId(User);

            var entity = new TeacherPortfolio
            {
                File = url,
                Name = file.FileName,
                Folder = type,
                TeacherId = userId
            };

            await _teacherPortfolioService.Insert(entity);
            return Ok();
        }

        [HttpGet("get-portafolio-archivos-datatable")]
        public async Task<IActionResult> GetPortfolioFilesDatatable(byte folder, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var userId = _userManager.GetUserId(User);
            var result = await _teacherPortfolioService.GetPortfolioDatatable(parameters, userId, folder, search);
            return Ok(result);
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _teacherPortfolioService.Get(id);
            await _teacherPortfolioService.Delete(entity);
            return Ok();
        }


        #region Plan de Estudio

        [HttpGet("planes-estudio/{teacherId}")]
        [HttpGet("planes-estudio")]
        public IActionResult Curriculum(string teacherId)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(teacherId))
                teacherId = userId;

            ViewBag.TeacherId = teacherId;

            return View();
        }


        [HttpGet("planes-estudio/get-datatable")]
        public async Task<IActionResult> GetCurriculumDatatable(Guid termId, string search, string teacherId)
        {
            var userId = _userManager.GetUserId(User);

            if (!string.IsNullOrEmpty(teacherId))
                userId = teacherId;

            var parameters = _dataTablesService.GetSentParameters();
            var result = await _teacherPortfolioService.GetPortfolioCurriculumDatatable(parameters, termId, userId, search);
            return Ok(result);
        }

        [HttpGet("planes-estudio/{teacherId}/{id}/detalle")]
        public async Task<IActionResult> CurriculumDetail(Guid id, Guid teacherId)
        {
            ViewBag.CurriculumId = id;
            ViewBag.TeacherId = teacherId;
            var curriculum = await _curriculumService.GetAsync(id);
            var courses = await _academicYearCourseService.GetAllByCurriculumWithPrerequisites(id);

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
            return View(model);
        }

        #endregion

        #region Silabos

        [HttpGet("silabos/{teacherId}")]
        [HttpGet("silabos")]
        public IActionResult CourseSyllabus(string teacherId)
        {
            ViewBag.TeacherId = teacherId;
            return View();
        }

        [HttpGet("silabos/get-datatable")]
        public async Task<IActionResult> GetCourseSyllabusDatatable(Guid termId, string search, string teacherId)
        {
            var userId = _userManager.GetUserId(User);

            if (!string.IsNullOrEmpty(teacherId))
                userId = teacherId;

            var parameters = _dataTablesService.GetSentParameters();
            var result = await _teacherPortfolioService.GetPortfolioCourseSyllabusDatatable(parameters, termId, userId, search);
            return Ok(result);
        }

        #endregion

        #region Diseño Curricular

        [HttpGet("diseño-curricular/{teacherId}")]
        [HttpGet("diseño-curricular")]
        public IActionResult CurricularDesing(string teacherId)
        {
            ViewBag.TeacherId = teacherId;
            return View();
        }

        [HttpGet("diseño-curricular/get-datatable")]
        public async Task<IActionResult> GetCurricularDesignDatatable(Guid termId, string search, string teacherId)
        {
            var userId = _userManager.GetUserId(User);

            if (!string.IsNullOrEmpty(teacherId))
                userId = teacherId;

            var parameters = _dataTablesService.GetSentParameters();
            var result = await _teacherPortfolioService.GetPortfolioCurricularDesignDatatable(parameters, termId, userId, search);
            return Ok(result);
        }

        #endregion

        #region Calendario

        [HttpGet("calendario")]
        public async Task<IActionResult> Calendar()
        {
            var term = await _termService.GetActiveTerm();
            ViewBag.TermName = term.Name;
            return View();
        }

        [HttpGet("calendario/get-datatable")]
        public async Task<IActionResult> GetCalendarDatatable()
        {
            var term = await _termService.GetActiveTerm();

            if (term != null)
            {
                var result = await _academicCalendarDateService.GetAcademicCalendarDates(term.Id, term);
                return Ok(result);
            }

            return Ok();
        }

        #endregion

        #region Horario

        [HttpGet("horario/{teacherId}")]
        [HttpGet("horario")]
        public IActionResult Schedule(string teacherId)
        {
            ViewBag.TeacherId = teacherId;
            return View();
        }

        [HttpGet("horario/get")]
        public async Task<IActionResult> GetSchedule(DateTime start, DateTime end, string teacherId, Guid termId)
        {

            var userId = _userManager.GetUserId(User);

            if (!string.IsNullOrEmpty(teacherId))
                userId = teacherId;


            var result = await _teacherService.GetTeacherCompleteSchedule(termId, userId, start.AddDays(-1), end.AddDays(1));
            return Ok(result);
        }

        #endregion

        #region Carga Lectiva

        [HttpGet("carga-lectiva/{teacherId}")]
        [HttpGet("carga-lectiva")]
        public IActionResult TeachingLoad(string teacherId)
        {
            ViewBag.TeacherId = teacherId;
            return View();
        }

        [HttpGet("carga-lectiva/secciones/get-datatable")]
        public async Task<IActionResult> GetTeachingLoadSectionsDatatable(string teacherId, Guid termId)
        {
            var userId = _userManager.GetUserId(User);

            if (!string.IsNullOrEmpty(teacherId))
                userId = teacherId;

            var paramters = _dataTablesService.GetSentParameters();
            var result = await _teacherSectionService.GetTeacherSectionByTeacherId(paramters, userId, termId, true);
            return Ok(result);
        }

        [HttpGet("carga-lectiva/secciones/horarios/get-datatable")]
        public async Task<IActionResult> GetTeachingLoadSectionSchedulesDatatable(Guid sectionId, string teacherId)
        {
            var userId = _userManager.GetUserId(User);

            if (!string.IsNullOrEmpty(teacherId))
                userId = teacherId;

            var paramters = _dataTablesService.GetSentParameters();
            var result = await _teacherScheduleService.GetSchedulesDatatable(paramters, sectionId, userId);
            return Ok(result);
        }

        #endregion

        #region Carga no Lectiva

        [HttpGet("carga-no-lectiva")]
        [HttpGet("carga-no-lectiva/{teacherId}")]
        public IActionResult NonTeachingLoad(string teacherId)
        {
            ViewBag.TeacherId = teacherId;
            return View();
        }

        [HttpGet("carga-no-lectiva/get-datatable")]
        public async Task<IActionResult> GetNonTeachingLoadDatatable(string teacherId, Guid termId)
        {
            var userId = _userManager.GetUserId(User);

            if (!string.IsNullOrEmpty(teacherId))
                userId = teacherId;

            var parameters = _dataTablesService.GetSentParameters();
            var result = await _nonTeachingLoadService.GetNonTeachingLoadByTeacher(parameters, userId, termId);
            return Ok(result);
        }

        [HttpGet("carga-no-lectiva/horarios/get-datatable")]
        public async Task<IActionResult> GetNonTeachingLoadScheduleDatatable(Guid id)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _nonTeachingLoadScheduleService.GetNonTeachingLoadScheduleDatatable(parameters, id);
            return Ok(result);
        }

        #endregion

        #region Materiales

        [HttpGet("materiales/{teacherId}")]
        [HttpGet("materiales")]
        public IActionResult Materials(string teacherId)
        {
            ViewBag.TeacherId = teacherId;
            return View();
        }

        [HttpGet("materiales/secciones/get-datatable")]
        public async Task<IActionResult> GetMaterialsSectionsDatatable(string teacherId, Guid termId)
        {
            var userId = _userManager.GetUserId(User);

            if (!string.IsNullOrEmpty(teacherId))
                userId = teacherId;

            var parameters = _dataTablesService.GetSentParameters();
            var result = await _teacherSectionService.GetTeacherSectionByTeacherId(parameters, userId, termId, true);
            return Ok(result);
        }

        [HttpGet("materiales/secciones/{sectionId}/detalles")]
        public async Task<IActionResult> MaterialsDetail(Guid sectionId)
        {
            var section = await _context.Sections.Where(x => x.Id == sectionId)
                 .Select(x => new SectionViewModel
                 {
                     Id = x.Id,
                     Code = x.Code,
                     CourseCode = x.CourseTerm.Course.Code,
                     CourseName = x.CourseTerm.Course.Name,
                     CourseId = x.CourseTerm.CourseId,
                     TermId = x.CourseTerm.TermId,
                     Term = x.CourseTerm.Term.Name
                 })
                 .FirstOrDefaultAsync();

            var resourses = await _context.Resources.Where(x => x.Content.SectionId == sectionId).ToListAsync();
            var readings = await _context.Readings.Where(x => x.Content.SectionId == sectionId).ToListAsync();

            section.CourseUnits = await _context.CourseUnits
                .Where(x => x.CourseSyllabus.CourseId == section.CourseId && x.CourseSyllabus.TermId == section.TermId)
                .Select(x => new CourseUnitViewModel
                {
                    Id = x.Id,
                    Number = x.Number,
                    Name = x.Name,
                    Contents = x.Contents.Select(x => new ContentViewModel
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Index = x.Index,
                        Materials = new List<MaterialViewModel>()
                    })
                    .OrderBy(x => x.Index)
                    .ToList()
                })
                .OrderBy(x => x.Number)
                .ToListAsync();

            foreach (var item in section.CourseUnits)
            {
                foreach (var content in item.Contents)
                {
                    var resoursesFilter = resourses.Where(x => x.ContentId == content.Id).ToList();
                    var readingsFilter = readings.Where(x => x.ContentId == content.Id).ToList();

                    content.Materials.AddRange(resoursesFilter.Select(x => new MaterialViewModel
                    {
                        Activity = "Recurso",
                        CreatedAt = x.CreatedAt,
                        Name = x.Name,
                        Type = x.Type,
                        Url = x.Url
                    }).ToList());

                    content.Materials.AddRange(readingsFilter.Select(x => new MaterialViewModel
                    {
                        Activity = "Lectura",
                        CreatedAt = x.CreatedAt,
                        Name = x.Title
                    }).ToList());
                }
            }

            return View(section);
        }

        #endregion

        #region Instrumentos

        [HttpGet("instrumentos/{teacherId}")]
        [HttpGet("instrumentos")]
        public IActionResult Instruments(string teacherId)
        {
            ViewBag.TeacherId = teacherId;
            return View();
        }

        [HttpGet("instrumentos/secciones/get-datatable")]
        public async Task<IActionResult> GetInstrumentsSectionsDatatable(string teacherId, Guid termId)
        {
            var userId = _userManager.GetUserId(User);

            if (!string.IsNullOrEmpty(teacherId))
                userId = teacherId;

            var parameters = _dataTablesService.GetSentParameters();
            var result = await _teacherSectionService.GetTeacherSectionByTeacherId(parameters, userId, termId, true);
            return Ok(result);
        }

        [HttpGet("instrumentos/secciones/{sectionId}/detalles")]
        public async Task<IActionResult> InstrumentsDetail(Guid sectionId)
        {
            var section = await _context.Sections.Where(x => x.Id == sectionId)
                .Select(x => new SectionViewModel
                {
                    Id = x.Id,
                    Code = x.Code,
                    CourseCode = x.CourseTerm.Course.Code,
                    CourseName = x.CourseTerm.Course.Name,
                    CourseId = x.CourseTerm.CourseId,
                    TermId = x.CourseTerm.TermId,
                    Term = x.CourseTerm.Term.Name
                })
                .FirstOrDefaultAsync();

            var forums = await _context.VForums.Where(x => x.Content.SectionId == sectionId).ToListAsync();
            var homeworks = await _context.Homeworks.Where(x => x.Content.SectionId == sectionId).ToListAsync();
            var exams = await _context.VExams.Where(x => x.Content.SectionId == sectionId).ToListAsync();

            section.CourseUnits = await _context.CourseUnits
                .Where(x => x.CourseSyllabus.CourseId == section.CourseId && x.CourseSyllabus.TermId == section.TermId)
                .Select(x => new CourseUnitViewModel
                {
                    Id = x.Id,
                    Number = x.Number,
                    Name = x.Name,
                    Contents = x.Contents.Select(x => new ContentViewModel
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Index = x.Index,
                        Materials = new List<MaterialViewModel>()
                    })
                    .OrderBy(x => x.Index)
                    .ToList()
                })
                .OrderBy(x => x.Number)
                .ToListAsync();

            foreach (var item in section.CourseUnits)
            {
                foreach (var content in item.Contents)
                {
                    var forumsFilter = forums.Where(x => x.ContentId == content.Id).ToList();
                    var homeworksFilter = homeworks.Where(x => x.ContentId == content.Id).ToList();
                    var examsFilter = exams.Where(x => x.ContentId == content.Id).ToList();

                    content.Materials.AddRange(forumsFilter.Select(x => new MaterialViewModel
                    {
                        Activity = "Foro",
                        CreatedAt = x.CreatedAt,
                        Name = x.Name
                    }).ToList());

                    content.Materials.AddRange(homeworksFilter.Select(x => new MaterialViewModel
                    {
                        Activity = "Tarea",
                        CreatedAt = x.CreatedAt,
                        Name = x.Title
                    }).ToList());

                    content.Materials.AddRange(examsFilter.Select(x => new MaterialViewModel
                    {
                        Activity = "Examenes",
                        CreatedAt = x.CreatedAt,
                        Name = x.Title
                    }).ToList());
                }
            }

            return View(section);
        }

        #endregion

        #region Asistencias

        [HttpGet("asistencias/{teacherId}")]
        [HttpGet("asistencias")]
        public IActionResult Assists(string teacherId)
        {
            ViewBag.TeacherId = teacherId;
            return View();
        }

        [HttpGet("asistencias/secciones/get-datatable")]
        public async Task<IActionResult> GetAssistsSectionsDatatable(string teacherId, Guid termId)
        {
            var userId = _userManager.GetUserId(User);

            if (!string.IsNullOrEmpty(teacherId))
                userId = teacherId;

            var parameters = _dataTablesService.GetSentParameters();
            var result = await _teacherSectionService.GetTeacherSectionByTeacherId(parameters, userId, termId, true);
            return Ok(result);
        }

        [HttpGet("asistencias/secciones/detalle/get-datatable")]
        public async Task<IActionResult> GetAssistsSectionDetailDatatable(Guid sectionId)
        {
            var result = await _classStudentService.GetClassStudentReport(sectionId);
            return Ok(result);
        }

        #endregion
    }
}
