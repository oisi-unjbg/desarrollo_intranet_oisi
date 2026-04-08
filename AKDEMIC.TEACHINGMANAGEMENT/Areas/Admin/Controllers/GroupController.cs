using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.GroupViewModel;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Model;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR_GENERAL)]
    [Area("Admin")]
    [Route("admin/grupos")]
    public class GroupController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly AkdemicContext _context;
        private readonly ICourseTermService _courseTermService;
        private readonly ICourseService _courseService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IConverter _converter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly ICurriculumService _curriculumService;
        private readonly ISectionService _sectionService;
        private readonly IStudentSectionService _studentSectionService;
        protected ReportSettings _reportSettings;

        public GroupController(
            ICourseTermService courseTermService,
            ICourseService courseService,
            IWebHostEnvironment webHostEnvironment,
            IConverter converter,
            ITermService termService,
            IViewRenderService viewRenderService,
            IConfigurationService configurationService,
            IDataTablesService dataTablesService,
            AkdemicContext context,
            ISectionService sectionService,
            IStudentSectionService studentSectionService,
            IAcademicYearCourseService academicYearCourseService,
            ICurriculumService curriculumService,
            IOptionsSnapshot<ReportSettings> reportSettings
        ) : base(termService, configurationService)
        {
            _dataTablesService = dataTablesService;
            _context = context;
            _academicYearCourseService = academicYearCourseService;
            _curriculumService = curriculumService;
            _sectionService = sectionService;
            _studentSectionService = studentSectionService;
            _courseTermService = courseTermService;
            _courseService = courseService;
            _webHostEnvironment = webHostEnvironment;
            _converter = converter;
            _viewRenderService = viewRenderService;
            _reportSettings = reportSettings.Value;
        }

        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene el listado de los cursos en base a los siguientes parámetros
        /// </summary>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <param name="academicProgramId">Identificador del programa académico</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <param name="cycle">Ciclo</param>
        /// <param name="group">Código del grupo</param>
        /// <param name="termId">Identificador del periodo academico</param>
        /// <returns>Retorna un objeto para su uso en una tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetCourses(Guid careerId, Guid? academicProgramId, Guid curriculumId, int? cycle, string group, Guid? termId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _academicYearCourseService.GetCurriculumCourses2Datatable(sentParameters, careerId, academicProgramId, curriculumId, cycle, termId, group, User);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de planes de estudio en base a los siguientes parámetros
        /// </summary>
        /// <param name="id">Identificador de la carrera</param>
        /// <returns>Retorna un objeto con los datos del plan de estudio para ser usado en select</returns>
        [HttpGet("planes-estudio/{id}/escuelas/get")]
        public async Task<IActionResult> GetCurriculumAcademicPrograms(Guid id)
        {
            var item = await _curriculumService.GetCareerCurriculumJson(id);

            return Ok(item);
        }

        /// <summary>
        /// Crea o actualiza las secciones con las vacantes establecidas en la vista
        /// </summary>
        /// <param name="GroupsDetails">Objeto que contiene los datos de la seccion</param>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <param name="cycle">Ciclo</param>
        /// <param name="group">Grupo</param>
        /// <param name="term">Identificador de la carrera</param>
        /// <returns>Devuelve un Ok o BadRequest dependiendo si se logro o no crear y actualizar las secciones.</returns>
        [HttpPost("guardar")]
        public async Task<IActionResult> Save(List<GroupsDetail> GroupsDetails, Guid careerId, Guid curriculumId, int cycle, string group, Guid term)
        {
            var sectionsToAdd = new List<Section>();
            var sectionsToUpdate = new List<Section>();
            var sectionsToDelete = new List<Section>();

            foreach (var item in GroupsDetails)
            {
                var currentSection = await _context.Sections.Where(x => x.CourseTerm.CourseId == item.courseId && x.CourseTerm.TermId == term && x.Code == group).FirstOrDefaultAsync();
                var course = await _courseService.GetAsync(item.courseId);

                if (currentSection == null)
                {
                    if (item.vacants > 0)
                    {
                        var courseTerm = await _courseTermService.GetByFilters(item.courseId, term);

                        var newSection = new Section
                        {
                            Code = group,
                            Vacancies = item.vacants
                        };

                        if(courseTerm is null)
                        {
                            newSection.CourseTerm = new CourseTerm
                            {
                                CourseId = item.courseId,
                                TermId = term
                            };
                        }
                        else
                        {
                            newSection.CourseTermId = courseTerm.Id;
                        }

                        sectionsToAdd.Add(newSection);
                    }
                }
                else
                {
                    var s = await _sectionService.Get(currentSection.Id);
                    var enrolledStudents = await _studentSectionService.GetAllSectionStudentsWithUserBySectionId(currentSection.Id);

                    if (enrolledStudents != null && enrolledStudents.Any())
                    {
                        if (enrolledStudents.Count() > item.vacants)
                            return BadRequest($"La cantidad de matriculados en el curso {course.FullName} supera a las vacantes solicitadas.");
                    }

                    if (item.vacants > 0)
                    {
                        s.Vacancies = item.vacants;
                        sectionsToUpdate.Add(s);
                    }
                    else
                    {
                        sectionsToDelete.Add(s);
                    }
                }
            }

            await _context.Sections.AddRangeAsync(sectionsToAdd);
            _context.Sections.RemoveRange(sectionsToDelete);
            await _context.SaveChangesAsync();

            return Ok();
        }

        /// <summary>
        /// Obtiene las vacantes disponibles por cada sección - curso en base a los siguientes parámetros
        /// </summary>
        /// <param name="id">Identificador del curso dentro de un plan</param>
        /// <param name="groupCode">Código de la sección</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un objeto con los datos de la sección</returns>
        [HttpGet("obtener-detalle")]
        public async Task<IActionResult> GetDetail(Guid id, string groupCode, Guid? termId)
        {
            var result = await _academicYearCourseService.GetDataDetailById(id, groupCode, termId);
            return Ok(result);
        }

        /// <summary>
        /// Generar un reporte de las vacantes disponibles en base a los siguientes parámetros
        /// </summary>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <param name="academicYear">Ciclo</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("reporte-cursos-vacantes-pdf")]
        public async Task<IActionResult> VacanciesReport(Guid? careerId, Guid? termId, Guid? curriculumId, int? academicYear)
        {
            if (!termId.HasValue || termId == Guid.Empty)
                termId = await _context.Terms.Where(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE).Select(x => x.Id).FirstOrDefaultAsync();

            var query = _context.Sections.AsNoTracking();

            var model = new PdfReportViewModel();

            model.HeaderText = _reportSettings.VacanciesReportHeaderText;

            if (careerId.HasValue && careerId != Guid.Empty)
            {
                query = query.Where(x => x.CourseTerm.Course.CareerId == careerId);
                var career = await _context.Careers.Where(x => x.Id == careerId).FirstOrDefaultAsync();
                model.Career = $"{career.Code}-{career.Name}";
            }

            if (curriculumId.HasValue && curriculumId != Guid.Empty)
            {
                query = query.Where(x => x.CourseTerm.Course.AcademicYearCourses.Any(y => y.CurriculumId == curriculumId));
                var curriculum = await _context.Curriculums.Where(x => x.Id == curriculumId).FirstOrDefaultAsync();
                model.Curriculum = curriculum.Code;
            }

            if (academicYear.HasValue)
            {
                query = query.Where(x => x.CourseTerm.Course.AcademicYearCourses.Any(y => y.AcademicYear == academicYear));
            }

            var term = await _context.Terms.Where(x => x.Id == termId).FirstOrDefaultAsync();

            query = query.Where(x => x.CourseTerm.TermId == termId);

            model.Image = Path.Combine(_webHostEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");
            model.Term = term.Name;
            model.SectionCodes = await query.GroupBy(x => x.Code).Select(x => new SectionCodeViewModel { Code = x.Key }).ToListAsync();

            var sections = await query
                .Select(x => new
                {
                    AcademicYear = curriculumId.HasValue ? x.CourseTerm.Course.AcademicYearCourses.Where(y => y.CurriculumId == curriculumId).Select(y => y.AcademicYear).FirstOrDefault() : x.CourseTerm.Course.AcademicYearCourses.Select(y => y.AcademicYear).FirstOrDefault(),
                    Course = x.CourseTerm.Course.Name,
                    CourseCode = x.CourseTerm.Course.Code,
                    Code = x.Code,
                    CourseId = x.CourseTerm.CourseId,
                    Enrolled = x.StudentSections.Count(),
                    Vacancies = x.Vacancies
                })
                .ToListAsync();

            var courses = sections.GroupBy(x => x.CourseId)
                .Select(x => new
                {
                    AcademicYear = x.Select(y => y.AcademicYear).FirstOrDefault(),
                    Code = x.Select(y => y.CourseCode).FirstOrDefault(),
                    Name = x.Select(y => y.Course).FirstOrDefault(),
                    Sections = x.Select(y => new
                    {
                        y.Code,
                        y.Enrolled,
                        y.Vacancies
                    })
                    .ToList()
                })
                .ToList();

            model.AcademicYearCourses = courses.GroupBy(y => y.AcademicYear)
                .Select(x => new AcademicYearCourseViewModel
                {
                    AcademicYear = x.Key,
                    Courses = x.Select(y => new CourseViewModel
                    {
                        Code = y.Code,
                        Name = y.Name,
                        Sections = y.Sections.Select(z => new SectionViewModel
                        {
                            Code = z.Code,
                            Enrolled = z.Enrolled,
                            Vacancies = z.Vacancies
                        })
                        .ToList()
                    })
                    .ToList()
                })
                .ToList();

            model.AcademicYearCourses = model.AcademicYearCourses.OrderBy(x => x.AcademicYear).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE DE VACANTES POR CURSO"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/Group/VacanciesReport.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = {
                        FontName = "Arial",
                        FontSize = 9,
                        Line = false,
                        Left = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                        Center = "",
                        Right = "Pag: [page]/[toPage]"
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _converter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene las secciones habilitadas mostrando los detalles vacantes totales vs matriculados
        /// </summary>
        /// <param name="careerId">Identificador de la carrera</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="curriculumId">Identificador del plan de estudio</param>
        /// <param name="academicYear">Ciclo</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("reporte-cursos-matriculados-vacantes-pdf")]
        public async Task<IActionResult> EnrolledReport(Guid? careerId, Guid? termId, Guid? curriculumId, int? academicYear)
        {
            if (!termId.HasValue || termId == Guid.Empty)
                termId = await _context.Terms.Where(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE).Select(x => x.Id).FirstOrDefaultAsync();

            var query = _context.Sections.AsNoTracking();

            var model = new PdfReportViewModel();

            model.HeaderText = _reportSettings.EnrolledReportHeaderText;

            if (careerId.HasValue && careerId != Guid.Empty)
            {
                query = query.Where(x => x.CourseTerm.Course.CareerId == careerId);
                var career = await _context.Careers.Where(x => x.Id == careerId).FirstOrDefaultAsync();
                model.Career = $"{career.Code}-{career.Name}";
            }

            if (curriculumId.HasValue && curriculumId != Guid.Empty)
            {
                query = query.Where(x => x.CourseTerm.Course.AcademicYearCourses.Any(y => y.CurriculumId == curriculumId));
                var curriculum = await _context.Curriculums.Where(x => x.Id == curriculumId).FirstOrDefaultAsync();
                model.Curriculum = curriculum.Code;
            }

            if (academicYear.HasValue)
            {
                query = query.Where(x => x.CourseTerm.Course.AcademicYearCourses.Any(y => y.AcademicYear == academicYear));
            }

            var term = await _context.Terms.Where(x => x.Id == termId).FirstOrDefaultAsync();

            query = query.Where(x => x.CourseTerm.TermId == termId);

            model.Image = Path.Combine(_webHostEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");
            model.Term = term.Name;
            model.SectionCodes = await query.GroupBy(x => x.Code).Select(x => new SectionCodeViewModel { Code = x.Key }).ToListAsync();

            var sections = await query
                .Select(x => new
                {
                    AcademicYear = curriculumId.HasValue ? x.CourseTerm.Course.AcademicYearCourses.Where(y => y.CurriculumId == curriculumId).Select(y => y.AcademicYear).FirstOrDefault() : x.CourseTerm.Course.AcademicYearCourses.Select(y => y.AcademicYear).FirstOrDefault(),
                    Course = x.CourseTerm.Course.Name,
                    CourseCode = x.CourseTerm.Course.Code,
                    Code = x.Code,
                    CourseId = x.CourseTerm.CourseId,
                    Enrolled = x.StudentSections.Count(),
                    Vacancies = x.Vacancies
                })
                .ToListAsync();

            var courses = sections.GroupBy(x => x.CourseId)
                .Select(x => new
                {
                    AcademicYear = x.Select(y => y.AcademicYear).FirstOrDefault(),
                    Code = x.Select(y => y.CourseCode).FirstOrDefault(),
                    Name = x.Select(y => y.Course).FirstOrDefault(),
                    Sections = x.Select(y => new
                    {
                        y.Code,
                        y.Enrolled,
                        y.Vacancies
                    })
                    .ToList()
                })
                .ToList();

            model.AcademicYearCourses = courses.GroupBy(y => y.AcademicYear)
                .Select(x => new AcademicYearCourseViewModel
                {
                    AcademicYear = x.Key,
                    Courses = x.Select(y => new CourseViewModel
                    {
                        Code = y.Code,
                        Name = y.Name,
                        Sections = y.Sections.Select(z => new SectionViewModel
                        {
                            Code = z.Code,
                            Enrolled = z.Enrolled,
                            Vacancies = z.Vacancies
                        })
                        .ToList()
                    })
                    .ToList()
                })
                .ToList();

            model.AcademicYearCourses = model.AcademicYearCourses.OrderBy(x => x.AcademicYear).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE DE MATRICULADOS POR CURSO"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/Group/EnrolledReport.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = {
                        FontName = "Arial",
                        FontSize = 9,
                        Line = false,
                        Left = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                        Center = "",
                        Right = "Pag: [page]/[toPage]"
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _converter.Convert(pdf);
            return File(fileByte, "application/pdf");
        }
    }
}
