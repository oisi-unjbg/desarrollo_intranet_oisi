using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.GroupViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.ENROLLMENT.Model;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/apertura-grupos")]
    public class GroupController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly AkdemicContext _context;
        private readonly ICourseTermService _courseTermService;
        private readonly ICourseService _courseService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IConverter _converter;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly ICurriculumService _curriculumService;
        private readonly ISectionService _sectionService;
        private readonly IStudentSectionService _studentSectionService;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public GroupController(
            ICourseTermService courseTermService,
            ICourseService courseService,
            ITermService termService,
            IViewRenderService viewRenderService,
            IConverter converter,
            IDataTablesService dataTablesService,
            AkdemicContext context,
            ISectionService sectionService,
            IStudentSectionService studentSectionService,
            IAcademicYearCourseService academicYearCourseService,
            IConfigurationService configurationService,
            ICurriculumService curriculumService,
            IWebHostEnvironment hostingEnvironment,
            IOptions<CloudStorageCredentials> storageCredentials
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
            _viewRenderService = viewRenderService;
            _converter = converter;
            _hostingEnvironment = hostingEnvironment;
            _storageCredentials = storageCredentials;

        }
        /// <summary>
        /// Vista inicial de la gestión de apertura de nuevos grupos para los cursos
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de cursos de los planes de estudios según los filtros del usuario
        /// </summary>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="academicProgramId">Id del programa académico</param>
        /// <param name="curriculumId">Id del plan de estudios</param>
        /// <param name="cycle">Ciclo del curso</param>
        /// <param name="group">Código de seccion</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns>Objeto con la lista de cursos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetCourses(Guid careerId, Guid? academicProgramId, Guid curriculumId, int cycle, string group, Guid? termId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            var result = await _academicYearCourseService.GetCurriculumCourses2Datatable(sentParameters, careerId, academicProgramId, curriculumId, cycle, termId, group);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de planes de estudio de una escuela
        /// </summary>
        /// <param name="id">Id de la escuela</param>
        /// <returns>Lista de planes</returns>
        [HttpGet("planes-estudio/{id}/escuelas/get")]
        public async Task<IActionResult> GetCurriculumAcademicPrograms(Guid id)
        {
            var item = await _curriculumService.GetCareerCurriculumJson(id);

            return Ok(item);
        }

        /// <summary>
        /// Método para guardar la información sobre las secciones de los cursos. Creará o actualizará grupos en caso ya existan
        /// </summary>
        /// <param name="GroupsDetails">Parámetros sobre las secciones</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="curriculumId">Id del plan de estudios</param>
        /// <param name="cycle">Ciclo académico</param>
        /// <param name="group">Código del grupo a insertar</param>
        /// <param name="term">Id del periodo</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("guardar")]
        public async Task<IActionResult> Save(List<GroupViewModel> GroupsDetails, Guid careerId, Guid curriculumId, int cycle, string group, Guid term)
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

                        if (courseTerm is null)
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
        /// Retorna la información detallada del curso y la sección indicada
        /// </summary>
        /// <param name="id">Id del curso</param>
        /// <param name="groupCode">Código de sección</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns></returns>
        [HttpGet("obtener-detalle")]
        public async Task<IActionResult> GetDetail(Guid id, string groupCode, Guid? termId)
        {
            var result = await _academicYearCourseService.GetDataDetailById(id, groupCode, termId);
            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte de vacantes por cursos en formato PDF
        /// </summary>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="curriculumId">Id del plan de estudios</param>
        /// <param name="academicYear">Ciclo académico</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte-cursos-vacantes-pdf")]
        public async Task<IActionResult> VacanciesReport(Guid? careerId, Guid? termId, Guid? curriculumId, int? academicYear)
        {
            if (!termId.HasValue || termId == Guid.Empty)
                termId = await _context.Terms.Where(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE).Select(x => x.Id).FirstOrDefaultAsync();

            var query = _context.Sections.AsNoTracking();

            var model = new PdfReportViewModel();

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
        /// Genera el reporte de cursos con sus vacantes y total de alumnos matriculados en formato PDF
        /// </summary>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="curriculumId">Id del plan de estudios</param>
        /// <param name="academicYear">Ciclo académico</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte-cursos-matriculados-vacantes-pdf")]
        public async Task<IActionResult> EnrolledReport(Guid? careerId, Guid? termId, Guid? curriculumId, int? academicYear)
        {
            if (!termId.HasValue || termId == Guid.Empty)
                termId = await _context.Terms.Where(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE).Select(x => x.Id).FirstOrDefaultAsync();

            var query = _context.Sections.AsNoTracking();

            var model = new PdfReportViewModel();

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

            model.Term = term.Name;
            model.SectionCodes = await query.GroupBy(x => x.Code).Select(x => new SectionCodeViewModel { Code = x.Key }).ToListAsync();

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

            var sections = await query
                .Select(x => new
                {
                    AcademicYear = curriculumId.HasValue ? x.CourseTerm.Course.AcademicYearCourses.Where(y => y.CurriculumId == curriculumId).Select(y => y.AcademicYear).FirstOrDefault() : x.CourseTerm.Course.AcademicYearCourses.Select(y => y.AcademicYear).FirstOrDefault(),
                    Course = x.CourseTerm.Course.Name,
                    CourseCode = x.CourseTerm.Course.Code,
                    Code = x.Code,
                    CourseId = x.CourseTerm.CourseId,
                    Enrolled = x.StudentSections.Count(),
                    Vacancies = x.Vacancies,
                    StudentGroups = x.StudentSections
                    .Where(y => y.SectionGroupId.HasValue)
                    .Select(y => y.SectionGroupId.Value)
                    .ToList()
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
                        y.Vacancies,
                        y.StudentGroups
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
                            Vacancies = z.Vacancies,
                            StudentGroups = z.StudentGroups
                        })
                        .ToList()
                    })
                    .ToList()
                })
                .ToList();

            model.AcademicYearCourses = model.AcademicYearCourses.OrderBy(x => x.AcademicYear).ToList();

            var sectionGroups = await _context.SectionGroups.ToListAsync();
            sectionGroups = sectionGroups.Where(x => sections.Any(y => y.StudentGroups.Contains(x.Id))).ToList();
            model.SectionGroups = sectionGroups
                .OrderBy(x => x.Code)
                .Select(x => new SectionGroupViewModel
                {
                    Id = x.Id,
                    Code = x.Code
                }).ToList();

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
