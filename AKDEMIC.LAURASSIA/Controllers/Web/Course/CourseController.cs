// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.LAURASSIA.Utils;
using AKDEMIC.LAURASSIA.ViewModels;
using AKDEMIC.LAURASSIA.ViewModels.Course;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using DinkToPdf;
using DinkToPdf.Contracts;
using IdentityServer4.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using static AKDEMIC.LAURASSIA.Helpers.MessageHelpers;

namespace AKDEMIC.LAURASSIA.Controllers.Web.Course
{
    //[EnableCors("CorsPolicy")]
    [Route("web/course")]
    public class CourseController : BaseController
    {
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private readonly ICourseSyllabusService _courseSyllabusService;
        private readonly ITermService _termService;
        private readonly ICourseService _courseService;
        private readonly ISectionService _sectionService;
        private readonly IFacultyService _facultyService;
        private readonly IUserService _userService;
        private readonly IConfigurationService _configurationService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly IEvaluationService _evaluationService;
        private readonly IAcademicYearCoursePreRequisiteService _academicYearCoursePreRequisiteService;
        private readonly ICourseUnitService _courseUnitService;
        private readonly ICourseTermService _courseTermService;
        private readonly ICourseSyllabusWeekService _courseSyllabusWeekService;
        private readonly IAcademicProgramService _academicProgramService;
        private readonly ISyllabusTeacherService _syllabusTeacherService;
        private readonly ICareerService _careerService;
        private readonly IDirectedCourseService _directedCourseService;
        private readonly ICourseComponentService _courseComponentService;
        private readonly ITeacherService _teacherService;
        private readonly IClassScheduleService _classScheduleService;
        private readonly ICourseSyllabusTeacherService _courseSyllabusTeacherService;

        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public CourseController(AkdemicContext context,
            IActionContextAccessor accessor,
            UserManager<ApplicationUser> userManager,
            IConverter dinkConverter,
            ITermService termService,
            ICourseService courseService,
            IViewRenderService viewRenderService,
            ICourseUnitService courseUnitService,
            IFacultyService facultyService,
            IUserService userService,
            IAcademicYearCourseService academicYearCourseService,
            IAcademicProgramService academicProgramService,
            IClassScheduleService classScheduleService,
            ISyllabusTeacherService syllabusTeacherService,
            ICourseTermService courseTermService,
            IConfigurationService configurationService,
            IDirectedCourseService directedCourseService,
            ICourseSyllabusTeacherService courseSyllabusTeacherService,
            IEvaluationService evaluationService,
            ITeacherSectionService teacherSectionService,
            ICareerService careerService,
            ISectionService sectionService,
            ICourseComponentService courseComponentService,
            ITeacherService teacherService,
            ICourseSyllabusService courseSyllabusService,
            ICourseSyllabusWeekService courseSyllabusWeekService,
            IAcademicYearCoursePreRequisiteService academicYearCoursePreRequisiteService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _termService = termService;
            _userService = userService;
            _dinkConverter = dinkConverter;
            _courseService = courseService;
            _careerService = careerService;
            _teacherService = teacherService;
            _sectionService = sectionService;
            _facultyService = facultyService;
            _courseTermService = courseTermService;
            _evaluationService = evaluationService;
            _viewRenderService = viewRenderService;
            _courseUnitService = courseUnitService;
            _configurationService = configurationService;
            _storageCredentials = storageCredentials;
            _classScheduleService = classScheduleService;
            _courseSyllabusService = courseSyllabusService;
            _directedCourseService = directedCourseService;
            _teacherSectionService = teacherSectionService;
            _academicProgramService = academicProgramService;
            _courseComponentService = courseComponentService;
            _syllabusTeacherService = syllabusTeacherService;
            _courseSyllabusWeekService = courseSyllabusWeekService;
            _academicYearCourseService = academicYearCourseService;
            _courseSyllabusTeacherService = courseSyllabusTeacherService;
            _academicYearCoursePreRequisiteService = academicYearCoursePreRequisiteService;
        }

        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> Index(Guid s)
        {
            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s) && !User.IsInRole(LAURASSIA.Helpers.ConstantHelpers.ROLE_SUPERVISOR))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            if (User.IsInRole(AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_MANAGER) || User.IsInRole(Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA) || User.IsInRole(Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA) || User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
            {
                return View();
            }

            return View();
        }

        [HttpGet("{id}/sections/list")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> GetSections(Guid id, Guid? termId)
        {
            try
            {
                var courseName = await _context.Courses.Where(x => x.Id == id).Select(x => $"{x.Name} - {x.Code}").FirstOrDefaultAsync();

                var query = await _context.Terms.AsNoTracking().Select(x => new
                {
                    x.Id,
                    x.IsActive
                }).ToListAsync();

                if (termId == null)
                {
                    var term = query.FirstOrDefault(x => x.IsActive);
                    var courseTerm = await _context.CourseTerms
                        .Where(x => x.TermId == term.Id && x.CourseId == id)
                        .FirstOrDefaultAsync();

                    var sections = await _context.Sections
                        .Where(x => x.CourseTerm.TermId == term.Id && x.CourseTerm.CourseId == id)
                        .Select(x => new
                        {
                            id = x.Id,
                            sectionCode = x.Code,
                            vacancies = x.Vacancies,
                            teachers = string.Join("; ", x.TeacherSections.Select(y => y.Teacher.User.FullName).Distinct().ToList()),
                            students = x.StudentSections.Where(y => y.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Count()
                        }).ToListAsync();

                    return Ok(new { courseName, sections });
                }
                else
                {
                    var term = query.FirstOrDefault(x => x.Id == termId);
                    var courseTerm = await _context.CourseTerms
                        .Where(x => x.TermId == term.Id && x.CourseId == id)
                        .FirstOrDefaultAsync();

                    var sections = await _context.Sections
                        .Where(x => x.CourseTerm.TermId == term.Id && x.CourseTerm.CourseId == id)
                        .Select(x => new
                        {
                            id = x.Id,
                            sectionCode = x.Code,
                            vacancies = x.Vacancies,
                            teachers = string.Join("; ", x.TeacherSections.Select(y => y.Teacher.User.FullName).Distinct().ToList()),
                            students = x.StudentSections.Where(y => y.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Count()
                        }).ToListAsync();

                    return Ok(new { courseName, sections });
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("section/get")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> SectionDetail(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                if (await IsNotInSectionAsync(user.Id, s))
                {
                    BadRequest();
                }

                if (User.IsInRole(AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_MANAGER) || User.IsInRole(Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA))
                {
                    var section = await _context.StudentSections.Include(x => x.Section).Include(x => x.Section.CourseTerm.Course).FirstOrDefaultAsync(x => x.SectionId == s && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN);
                    var result = new
                    {
                        sectionId = section.SectionId,
                        codigo = section.Section.Code,
                        name = section.Section.CourseTerm.Course.Name
                    };
                    return Ok(result);
                }
                else if (User.IsInRole(AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_STUDENT))
                {
                    var section = await _context.StudentSections.Include(x => x.Student).Include(x => x.Section.CourseTerm.Course).FirstOrDefaultAsync(x => x.SectionId == s && x.Student.UserId == user.Id && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN);
                    var result = new
                    {
                        sectionId = section.SectionId,
                        codigo = section.Section.Code,
                        name = section.Section.CourseTerm.Course.Name
                    };
                    return Ok(result);
                }
                else if (User.IsInRole(AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_TEACHER))
                {
                    var section = await _context.TeacherSections.Include(x => x.Section).Include(x => x.Section.CourseTerm.Course).FirstOrDefaultAsync(x => x.SectionId == s && x.TeacherId == user.Id);
                    var result = new
                    {
                        sectionId = section.SectionId,
                        codigo = section.Section.Code,
                        name = section.Section.CourseTerm.Course.Name
                    };
                    return Ok(result);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("getcourseguides")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> CourseGuides(Guid s)
        {
            try
            {
                Guid? courseId = await _context.Sections.Where(x => x.Id == s).Select(x => x.CourseTerm.CourseId).FirstOrDefaultAsync();
                if (courseId == null)
                {
                    return Ok(null);
                }

                var guides = await _context.CourseGuides.Where(x => x.CourseId == courseId).Select(x => new { x.Name, x.Url }).ToListAsync();
                return Ok(guides);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        // ------------------------------------------------ MANAGER ----------------------------------------------

        [HttpGet("list")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPER + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR)]
        public IActionResult ListCourses() => View();

        [HttpGet("listCourses")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPER + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR)]
        public async Task<IActionResult> ListCourses(int draw, int start, int length, Guid careerId, Guid curriculumId, int cycle, string code, string name, Guid? termId)
        {
            try
            {

                Expression<Func<AKDEMIC.ENTITIES.Models.Enrollment.Course, dynamic>> orderByPredicate = null;
                var orderColumn = Request.Query.ContainsKey(ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.ORDER_COLUMN) ? Request.Query[ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.ORDER_COLUMN].ToString() : null;
                var orderDirection = Request.Query.ContainsKey(ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.ORDER_DIRECTION) ? Request.Query[ConstantHelpers.DATATABLE.SERVER_SIDE.SENT_PARAMETERS.ORDER_DIRECTION].ToString().ToUpper() : ConstantHelpers.DATATABLE.SERVER_SIDE.DEFAULT.ORDER_DIRECTION;

                switch (orderColumn)
                {
                    case "0":
                        orderByPredicate = ((x) => x.Code.Trim()); break;
                    case "1":
                        orderByPredicate = ((x) => x.AcademicYearCourses.Select(y => y.AcademicYear).FirstOrDefault()); break;
                    case "2":
                        orderByPredicate = ((x) => x.Name.Trim()); break;
                    default:
                        orderByPredicate = ((x) => x.Career.Name.Trim()); break;
                }

                var query = _context.Courses.AsQueryable();

                if (!termId.HasValue)
                {
                    termId = await _context.Terms.Where(x => x.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE).Select(x => x.Id).FirstOrDefaultAsync();
                }

                if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                {
                    var user = await GetCurrentUserAsync();
                    var creeerssupervisor = await _context.SupervisorCareers.Where(x => x.UserId == user.Id).ToListAsync();
                    var allcareers = await _context.Careers.ToListAsync();
                    var careers = allcareers.Where(x => creeerssupervisor.Any(v => v.CareerId.HasValue ? v.CareerId.Value == x.Id : true)).Select(x => x.Id).ToList();

                    var departmentsupervisor = await _context.SupervisorDepartments.Where(x => x.UserId == user.Id).ToListAsync();
                    var alldepartmentIds = await _context.AcademicDepartments.Select(x => x.Id).ToListAsync();
                    var departments = alldepartmentIds.Where(x => departmentsupervisor.Any(v => v.AcademicDepartmentId.HasValue ? v.AcademicDepartmentId.Value == x : true)).Select(x => x).ToList();

                    var careers2 = await _context.Careers.Where(x => x.AcademicDepartments.Any(y => departments.Any(z => z == y.Id))).Select(x => x.Id).ToListAsync();


                    query = query.Where(x => (x.CareerId != null && (careers.Contains(x.CareerId.Value)) || (careers2.Contains(x.CareerId.Value))));
                }

                //query = query.Where(x => x.CourseTerms.Where(y => y.TermId == termId).FirstOrDefault() != null);

                var total = await query.CountAsync();

                if (!string.IsNullOrEmpty(code))
                {
                    query = query.Where(x => x.Code.ToUpper().Contains(code.ToUpper()));
                }

                if (cycle != 0)
                {
                    query = query.Where(x => (x.AcademicYearCourses.FirstOrDefault()).AcademicYear == Convert.ToByte(cycle));
                }

                if (!string.IsNullOrEmpty(name))
                {
                    query = query.Where(x => x.Name.ToUpper().Contains(name.ToUpper()));
                }

                if (careerId != Guid.Empty)
                {
                    query = query.Where(x => x.CareerId == careerId);
                }

                if (curriculumId != Guid.Empty)
                {
                    var academicYearCourses = await _context.AcademicYearCourses.Where(x => x.CurriculumId == curriculumId).Select(x => x.CourseId).ToArrayAsync();
                    query = query.Where(x => academicYearCourses.Any(y => y == x.Id));
                }

                var result = await query

                    .OrderByDescendingCondition(orderDirection == ConstantHelpers.DATATABLE.SERVER_SIDE.DEFAULT.ORDER_DIRECTION, orderByPredicate)
                    .Skip(start)
                    .Take(length)
                    .Select(x => new
                    {
                        CourseId = x.Id,
                        x.CareerId,
                        x.Code,
                        Cycle = x.AcademicYearCourses.Select(y => y.AcademicYear).FirstOrDefault(),
                        x.Name,
                        State = x.DeletedAt == null ? "ACT" : "INA",
                        Area = x.Area == null ? "-" : x.Area.Name,
                        Faculty = x.Career.Faculty == null ? "-" : x.Career.Faculty.Name,
                        Deparment = x.Career == null ? "-" : x.Career.Name,
                        photo = x.BannerImage,
                        sections = _context.Sections.Where(y => y.CourseTerm.TermId == termId && y.CourseTerm.CourseId == x.Id).Count()
                    }).ToListAsync();

                var filteredcount = await query.CountAsync();
                var data = result
                    .Select(x => new
                    {
                        x.Area,
                        x.Code,
                        x.CourseId,
                        Cycle = "SEMESTRE " + Helpers.ConvertHelpers.ToRoman(x.Cycle),
                        x.Deparment,
                        x.Faculty,
                        x.Name,
                        x.State,
                        x.photo,
                        x.sections
                    }).ToList();

                return Ok(new { draw, data, recordsTotal = total, recordsFiltered = filteredcount });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("actividades-pendientes")]
        public async Task<IActionResult> GetPendingActivities(Guid s)
        {

            if (!User.IsInRole(Helpers.ConstantHelpers.ROLES.STUDENTS))
            {
                return Ok();
            }

            var now = DateTime.UtcNow;

            var user = await GetCurrentUserAsync();

            var exams = await _context.VExams.AsNoTracking().Where(x => x.Show && x.Content.SectionId == s && x.DateBegin < now && x.DateEnd > now && !x.IsRecovery).Select(x => x.Id).ToListAsync();
            var forums = await _context.VForums.AsNoTracking().Where(x => x.Show && x.Content.SectionId == s && x.DateBegin < now && x.DateEnd > now).Select(x => x.Id).ToListAsync();
            var homeworks = await _context.Homeworks.AsNoTracking().Where(x => x.Show && x.Content.SectionId == s && x.DateBegin < now && x.DateEnd > now).Select(x => x.Id).ToListAsync();

            var examStudents = await _context.VExamStudents.AsNoTracking().Where(x => exams.Any(y => y == x.VExamId) && x.StudentId == user.Id).Select(x => x.VExamId).Distinct().CountAsync();
            var forumstudents = await _context.VForumChildren.AsNoTracking().Where(x => forums.Any(y => y == x.VForumId) && x.StudentId == user.Id).Select(x => x.VForumId).Distinct().CountAsync();
            var homeworkStudents = await _context.HomeworkStudents.AsNoTracking().Where(x => homeworks.Any(y => y == x.HomeworkId) && x.StudentId == user.Id).Select(x => x.HomeworkId).Distinct().CountAsync();


            var examsRec = await _context.VExams.AsNoTracking().Where(x => x.Show && x.Content.SectionId == s && x.DateBegin < now && x.DateEnd > now && x.IsRecovery && x.RecoveryExamStudents.Select(y => y.Student.UserId).Any(y => y == user.Id)).Select(x => x.Id).ToListAsync();

            return Ok(new
            {
                exams = exams.Count() + examsRec.Count() - examStudents,
                forums = forums.Count() - forumstudents,
                homeworks = homeworks.Count() - homeworkStudents
            });
        }

        [HttpGet("actividades/{courseId}")]
        public async Task<IActionResult> DownloadList(Guid courseId)
        {
            try
            {

                var term = await _context.Terms.AsNoTracking().Where(x => x.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE).Select(x => new
                {
                    id = x.Id,
                    name = x.Name
                }).FirstOrDefaultAsync();

                var exams = await _context.VExams.AsNoTracking().Where(x => x.Content.Section.CourseTerm.CourseId == courseId).Select(x => x.Content.SectionId).ToListAsync();
                var forums = await _context.VForums.AsNoTracking().Where(x => x.Content.Section.CourseTerm.CourseId == courseId).Select(x => x.Content.SectionId).ToListAsync();
                var readings = await _context.Readings.AsNoTracking().Where(x => x.Content.Section.CourseTerm.CourseId == courseId).Select(x => x.Content.SectionId).ToListAsync();
                var homeworks = await _context.Homeworks.AsNoTracking().Where(x => x.Content.Section.CourseTerm.CourseId == courseId).Select(x => x.Content.SectionId).ToListAsync();
                var virtualClasses = await _context.VirtualClass.AsNoTracking().Where(x => x.Content.Section.CourseTerm.CourseId == courseId).Select(x => x.Content.SectionId).ToListAsync();
                var resources = await _context.Resources.AsNoTracking().Where(x => x.Content.Section.CourseTerm.CourseId == courseId).Select(x => new
                {
                    x.Content.SectionId,
                    link = x.Type == 1,
                    file = x.Type == 0 && x.Url != null
                }).ToListAsync();

                var _sections = await _context.Sections.AsNoTracking().Where(x => x.CourseTerm.TermId == term.id && x.CourseTerm.CourseId == courseId).Select(x => new
                {
                    Id = x.Id,
                    section = x.Code,
                    folder = x.Contents.Count,
                    course = x.CourseTerm.Course.Name,
                    students = x.StudentSections.Where(y => y.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Count(),
                    career = x.CourseTerm.Course.Career.Name,
                    teachers = x.TeacherSections.Select(y => y.Teacher.User.FullName).ToList()
                }).ToListAsync();

                var sections = _sections.Select(x => new
                {
                    id = x.Id,
                    section = x.section,
                    folder = x.folder,
                    course = x.course,
                    students = x.students,
                    career = x.career,
                    teachers = x.teachers,
                    exams = exams.Where(y => y == x.Id).Count(),
                    forums = forums.Where(y => y == x.Id).Count(),
                    readings = readings.Where(y => y == x.Id).Count(),
                    homeworks = homeworks.Where(y => y == x.Id).Count(),
                    virtualClasses = virtualClasses.Where(y => y == x.Id).Count(),
                    links = resources.Where(y => y.link && y.SectionId == x.Id).Count(),
                    files = resources.Where(y => y.file && y.SectionId == x.Id).Count()
                }).ToList();

                var course = await _context.Courses.AsNoTracking().Where(x => x.Id == courseId).Select(x => new
                {
                    name = x.Name.Trim(),
                    career = x.Career.Name,
                    faculty = x.Career.Faculty.Name,
                    term = term.name
                }).FirstOrDefaultAsync();

                const string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                var package = new ExcelPackage();

                var ws = package.Workbook.Worksheets.Add($"{course.name}");

                var nextRow = 3;
                var columns = 13;

                // TITLE
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 13;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "REPORTE DE RECURSOS Y ACTIVIDADES POR CURSO";
                nextRow += 4;

                ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Size = 12;
                ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
                ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "CURSO";
                ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 12;
                ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = course.name;
                ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;

                ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Size = 12;
                ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
                ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "ESCUELA PROFESIONAL";
                ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 12;
                ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = course.career;
                ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;

                ws.Cells[$"B{nextRow}:C{nextRow}"].Style.Font.Size = 12;
                ws.Cells[$"B{nextRow}:C{nextRow}"].Merge = true;
                ws.Cells[$"B{nextRow}:C{nextRow}"].Value = "FACULTAD";
                ws.Cells[$"B{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 12;
                ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = course.faculty;
                ws.Cells[$"D{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow += 2;

                ws.Cells[$"B{nextRow}"].Value = "ESCUELA PROFESIONAL";
                ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"C{nextRow}"].Value = "CURSO";
                ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"D{nextRow}"].Value = "SECCIÓN";
                ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"E{nextRow}"].Value = "ESTUDIANTES";
                ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"F{nextRow}"].Value = "DOCENTES";
                ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"G{nextRow}"].Value = "TAREA";
                ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"H{nextRow}"].Value = "FORO";
                ws.Cells[$"H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"I{nextRow}"].Value = "EXÁMENES";
                ws.Cells[$"I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"J{nextRow}"].Value = "ARCHIVO";
                ws.Cells[$"J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"K{nextRow}"].Value = "URL";
                ws.Cells[$"K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"L{nextRow}"].Value = "VIDEOCONFERENCIAS";
                ws.Cells[$"L{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"M{nextRow}"].Value = "LECTURAS";
                ws.Cells[$"M{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                nextRow++;

                if (sections.Count > 0)
                {
                    for (var i = 0; i < sections.Count(); i++)
                    {
                        var section = sections[i];
                        if (section != null)
                        {
                            ws.Cells[$"B{nextRow}"].Value = section.career;
                            ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                            ws.Cells[$"C{nextRow}"].Value = section.course;
                            ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                            ws.Cells[$"D{nextRow}"].Value = section.section;
                            ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"E{nextRow}"].Value = section.students;
                            ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"F{nextRow}"].Value = section.teachers != null ? string.Join(", ", section.teachers) : "";
                            ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                            ws.Cells[$"G{nextRow}"].Value = section.homeworks;
                            ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"H{nextRow}"].Value = section.forums;
                            ws.Cells[$"H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"I{nextRow}"].Value = section.exams;
                            ws.Cells[$"I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"J{nextRow}"].Value = section.files;
                            ws.Cells[$"J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"K{nextRow}"].Value = section.links;
                            ws.Cells[$"K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"L{nextRow}"].Value = section.virtualClasses;
                            ws.Cells[$"L{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"M{nextRow}"].Value = section.readings;
                            ws.Cells[$"M{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            nextRow++;
                        }
                    }
                }

                else
                {

                    ws.Cells[$"B{nextRow}:L{nextRow}"].Merge = true;
                    ws.Cells[$"B{nextRow}:L{nextRow}"].Value = "No se encontraron registros";
                    ws.Cells[$"B{nextRow}:L{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }
                nextRow++;

                //Assign borders
                var modelCells = ws.Cells["B11"];
                var modelRows = sections.Count + 11 + (sections.Count == 0 ? 1 : 0);
                var modelRange = "B11:" + EpPlusExtension.GetWord(columns) + modelRows.ToString();
                var modelTable = ws.Cells[modelRange];

                modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                //Autofit
                for (var i = 1; i <= columns; i++)
                {
                    ws.Column(i).AutoFit();
                }

                ws.Column(1).Width = 5;

                using (var range = ws.Cells[11, 2, 11, columns])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                }
                return File(package.GetAsByteArray(), XlsxContentType, "Reporte de recursos y actividades.xlsx");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return StatusCode(500);
            }
        }

        [HttpGet("guides")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPER + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR)]
        public async Task<IActionResult> ListGuides(Guid c)
        {
            try
            {
                var model = new CourseGuidesViewModel
                {
                    List = await _context.CourseGuides.Where(x => x.CourseId == c).ToListAsync(),
                    CourseId = c
                };
                return View(model);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction("ListCourses", "Course");
            }
        }

        [HttpPost("addGuide")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> AddNewGuide(CourseGuidesViewModel model)
        {
            try
            {
                var obj = new CourseGuide();
                var extension = Path.GetExtension(model.URL.FileName);
                if (model.URL != null && model.URL.Length < Helpers.ConstantHelpers.MAX_CONTENTLENGTH && (extension == ".doc" || extension == ".docx" || extension == ".pdf"))
                {
                    obj.Name = model.Name;
                    var storage = new CloudStorageService(_storageCredentials);
                    obj.Url = await storage.UploadFile(model.URL.OpenReadStream(), Helpers.ConstantHelpers.CONTENT_GUIDE, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);
                    obj.CourseId = model.CourseId;
                    await _context.CourseGuides.AddAsync(obj);
                    await _context.SaveChangesAsync();
                    SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["SupportTextSuccesMessageAlert"]);
                    return RedirectToAction("ListGuides", "Course", new { c = model.CourseId });
                }
                SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["ManualTextErrorWeight"]);
                return RedirectToAction("ListGuides", "Course", new { c = model.CourseId });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["ManualTextErrorWeight"]);
                return RedirectToAction("ListGuides", "Course", new { c = model.CourseId });
            }
        }

        [HttpGet("deleteGuide")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> CourseGuideDelete(Guid g)
        {
            try
            {
                var guide = await _context.CourseGuides.FindAsync(g);
                var c = guide.CourseId;
                _context.CourseGuides.Remove(guide);
                await _context.SaveChangesAsync();
                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["DeleteConfirm"]);
                return RedirectToAction("ListGuides", "Course", new { c });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, "Error", _sharedLocalizer["DeleteError"]);
                return RedirectToAction("ListCourses", "Course");
            }
        }

        [HttpGet("listCyclesAndDepartments")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPER + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR)]
        public async Task<IActionResult> ListCyclesAndDepartments()
        {
            try
            {
                var courses = await _context.Courses.ToListAsync();
                var cycles = await _context.AcademicYearCourses.Select(x => new
                {
                    Cycle = x.AcademicYear
                }).Distinct().OrderBy(x => x.Cycle).Select(x => new
                {
                    text = x.Cycle,
                    value = "SEMESTRE " + Helpers.ConvertHelpers.ToRoman(x.Cycle)
                }).ToListAsync();

                if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                {
                    var user = await GetCurrentUserAsync();
                    var creeerssupervisor = await _context.SupervisorCareers.Where(x => x.UserId == user.Id).ToListAsync();
                    var allcareers = await _context.Careers.ToListAsync();
                    var departmentsdirector = allcareers.Where(x => creeerssupervisor.Any(v => v.CareerId.HasValue ? v.CareerId.Value == x.Id : true))
                        .Select(x => new
                        {
                            x.Id,
                            Deparment = x.Name
                        }).Distinct().OrderBy(x => x.Deparment).ToList();
                    return Ok(new { cycles, departments = departmentsdirector });
                }
                var departments = await _context.Careers.Select(x => new
                {
                    Id = x.Id,
                    Deparment = x.Name
                }).Distinct().OrderBy(x => x.Deparment).ToListAsync();
                return Ok(new { cycles, departments });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpPost("imagen/{id}")]
        public async Task<IActionResult> AddPhoto(Guid id)
        {
            var files = HttpContext.Request.Form.Files;

            if (files == null) return BadRequest();

            var course = await _context.Courses.FirstOrDefaultAsync(x => x.Id == id);

            if (course == null) return BadRequest();

            var file = files[0];

            var extension = Path.GetExtension(file.FileName);
            var storage = new CloudStorageService(_storageCredentials);
            course.BannerImage = await storage.UploadFile(file.OpenReadStream(), Helpers.ConstantHelpers.CONTENT_COURSE, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);
            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpGet("listTerms")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPER + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR)]
        public async Task<IActionResult> ListTerms()
        {
            try
            {
                var terms = await _context.Terms.OrderBy(x => x.Year).ThenBy(x => x.Number).Select(x => new
                {
                    id = x.Id,
                    name = x.Name
                }).ToListAsync();

                return Ok(terms);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        //[HttpGet("listDepartments")]
        //[Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        //public async Task<IActionResult> ListDepartments()
        //{
        //    try
        //    {
        //        var departments = await _context.Departments.Select(x => new { Deparment = x.Name }).Distinct().OrderBy(x => x.Deparment).ToListAsync();
        //        return Ok(new { departments });
        //    }
        //    catch (Exception ex)
        //    {
        //        LogMessage(ex);
        //        return BadRequest();
        //    }
        //}

        [HttpGet("teacher-syllabus/{sectionId}")]
        public async Task<IActionResult> TeacherSyllabus(Guid sectionId)
        {
            try
            {
                var courseTermId = await _context.Sections.Where(x => x.Id == sectionId).Select(x => x.CourseTermId).FirstAsync();
                var syllabus = await _context.SyllabusTeachers.Where(x => x.CourseTermId == courseTermId).Select(x => x.Url).FirstOrDefaultAsync();
                if (syllabus == null) return BadRequest();

                return Ok(syllabus);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("syllabus/{sectionId}")]
        public async Task<IActionResult> Syllabus(Guid sectionId)
        {
            var courseTermId = await _context.Sections.Where(x => x.Id == sectionId).Select(x => x.CourseTermId).FirstAsync();
            var course = await _context.Sections.Where(x => x.Id == sectionId).Select(x => $"Silabo - {x.CourseTerm.Course.Code} - {x.CourseTerm.Course.Name}").FirstOrDefaultAsync();
            var syllabus = await _context.SyllabusTeachers.Where(x => x.CourseTermId == courseTermId).Select(x => x.Url).FirstOrDefaultAsync();

            if (syllabus != null)
            {
                var storage = new CloudStorageService(_storageCredentials);

                var file = await storage.DownloadImage("syllabus", syllabus);
                var extension = Path.GetExtension(syllabus);

                if (extension == ".pdf")
                {
                    Response.Headers.Add("Content-Disposition", "inline; filename=" + $"{course.FileFormat()}{extension}");
                    return File(file.ToArray(), "application/pdf");
                }
                else
                {
                    Response.Headers.Add("Content-Disposition", "inline; filename=" + $"{course.FileFormat()}{extension}");
                    return File(file.ToArray(), "application/octet-stream", $"{course.FileFormat()}{extension}");
                }
            }
            else
            {
                var courseId = await _context.Sections.Where(x => x.Id == sectionId).Select(x => x.CourseTerm.Course.Id).FirstOrDefaultAsync();
                var termId = await _context.Sections.Where(x => x.Id == sectionId).Select(x => x.CourseTerm.TermId).FirstOrDefaultAsync();
                var curriculumId = await _context.Sections.Where(x => x.Id == sectionId).Select(x => x.CourseTerm.Course.AcademicYearCourses.First().CurriculumId).FirstOrDefaultAsync();

                var model = await GetModel(courseId, termId, curriculumId);

                var settings = new GlobalSettings
                {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                };

                var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Course/Syllabus.cshtml", model);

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
                    GlobalSettings = settings,
                    Objects = { objectSettings }
                };

                var fileByte = _dinkConverter.Convert(pdf);

                return File(fileByte, "application/pdf");
            }
        }

        private async Task<CourseTermSyllabusViewModel> GetModel(Guid courseId, Guid termId, Guid curriculumId)
        {
            var courseSyllabus = await _courseSyllabusService.GetIncludingTermAndCourse(courseId, termId);
            var confiSyllabusValidation = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TeacherManagement.ENABLED_SYLLABUS_VALIDATION);
            if (courseSyllabus is null)
            {
                await CreateCourseTerm(courseId, termId, curriculumId);
                courseSyllabus = await _courseSyllabusService.GetIncludingTermAndCourse(courseId, termId);
            }

            var course = courseSyllabus.Course;
            var term = courseSyllabus.Term;

            var teacherSections = await _teacherSectionService.GetTeacherSectionsByTermIdAndCourseId(term.Id, course.Id);
            var classrooms = await _classScheduleService.GetAllBySections(teacherSections.Select(x => x.SectionId).ToList());
            var academicYearCourse = await _academicYearCourseService.GetWithCourseAndCurriculum(courseId, curriculumId);
            var prerequisites = await _academicYearCoursePreRequisiteService.GetAllByFilter(null, academicYearCourse?.Id, null);
            var courseTerm = await _courseTermService.GetByFilters(courseId, termId);
            var courseSyllabusWeeks = await _courseSyllabusWeekService.GetAllByCourseSyllabusId(courseSyllabus.Id);

            //Rango de semanas en base al periodo
            var termClassesRange = new List<DateTime[]>();
            var init = term.ClassStartDate.ToDefaultTimeZone().Date;
            while (init <= term.ClassEndDate.ToDefaultTimeZone().Date)
            {
                var final = init.AddDays(7).Date > term.ClassEndDate.ToDefaultTimeZone().Date ? term.ClassEndDate.ToDefaultTimeZone().Date : init.AddDays(7);
                termClassesRange.Add(new DateTime[]
                {
                    init,final
                });
                init = init.AddDays(7);
            };

            var currentUser = await _userService.GetUserByClaim(User);

            var model = new CourseTermSyllabusViewModel
            {
                CanEdit = User.IsInRole(ConstantHelpers.ROLES.SUPERADMIN)
                        || User.IsInRole(ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN)
                        || User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR)
                        || courseTerm?.CoordinatorId == currentUser.Id,
                CanValidate = User.IsInRole(ConstantHelpers.ROLES.SUPERADMIN)
                        || User.IsInRole(ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN)
                        || User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR)
                        || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR),
                IsCoordinator = courseTerm?.CoordinatorId == currentUser.Id,
                CourseSyllabusId = courseSyllabus.Id,
                EnabledSyllabusValidation = bool.Parse(confiSyllabusValidation),
                CourseId = course.Id,
                TermId = term.Id,
                CourseComponentId = course.CourseComponentId,
                CurriculumId = curriculumId,
                GeneralInformation = new CourseTermSyllabusGeneralInformationViewModel
                {
                    Teachers = new List<CourseTermSyllabusTeacherViewModel>(),
                    CourseName = course.Name,
                    CourseCode = course.Code,
                    PracticalHours = $"{course.PracticalHours:00}",
                    TheoreticalHours = $"{course.TheoreticalHours:00}",
                    SeminarHours = $"{course.SeminarHours:00}",
                    //VirtualHours = $"{course.VirtualHours:00}",
                    VirtualHours = $"{courseSyllabus.ListCourseUnit.Sum(y => y.VirtualHours):00}",
                    TotalHours = $"{course.TotalHours:00}",
                    Credits = $"{course.Credits:00}",
                    TermName = term.Name,
                    TermClassEnd = term.ClassEndDate.ToDefaultTimeZone(),
                    TermClassStart = term.ClassStartDate.ToDefaultTimeZone(),
                    TermYear = term.Year,
                    Area = course?.Area?.Name,
                    AreaId = course?.Area?.Id,
                    Cycle = academicYearCourse.AcademicYear,
                    Features = courseSyllabus.Features,
                    Prerequisites = (prerequisites != null && prerequisites.Any()) ? string.Join(", ",
                    prerequisites.Select(x => $"{(x.Course.Code)} - {x.Course.Name}").ToList()) : "Ninguno",
                    TotalWeeks = (int)Math.Floor((term.ClassEndDate - term.ClassStartDate).TotalDays / 7) + 1,
                    //Classroom
                    LearningEnvironment = courseSyllabus.LearningEnvironment,
                    Classrooms = classrooms.GroupBy(x => new { building = x.Classroom.Building.Name, campus = x.Classroom.Building.Campus.Name, classroom = x.Classroom.Description }).Select(x => new CourseTermSyllabusClassroomViewModel
                    {
                        Building = x.Key.classroom == "Sin Asignar" ? x.Key.classroom : x.Key.building,
                        Campus = x.Key.classroom == "Sin Asignar" ? x.Key.classroom : x.Key.campus,
                        Classroom = x.Key.classroom
                    }).ToList()
                },
                Raiting = courseSyllabus.Raiting,
                Summary = courseSyllabus.Summary,
                Competences = courseSyllabus.Competences,
                GraduateProfile = courseSyllabus.GraduateProfile,
                LearningAchievement = courseSyllabus.LearningAchievement,
                CourseSyllabusWeek = courseSyllabusWeeks.Select(x => new CourseSyllabusWeekViewModel
                {
                    EssentialKnowledge = x.EssentialKnowledge,
                    PerformanceCriterion = x.PerformanceCriterion,
                    Id = x.Id,
                    Week = x.Week
                }).ToList(),
                CourseUnits = courseSyllabus.ListCourseUnit.Select(x => new CourseUnitViewModel
                {
                    Id = x.Id,
                    DevelopmentTime = GetDevelopmentTimeString(termClassesRange, x.WeekNumberStart, x.WeekNumberEnd, course.TotalHours),
                    EssentialKnowledge = x.EssentialKnowledge,
                    GradeEntryDate = x.GradeEntryDate.HasValue ? x.GradeEntryDate.ToLocalDateFormat() : "Sin Asignar",
                    LearningAchievements = x.LearningAchievements,
                    Name = x.Name,
                    AcademicProgressPercentage = x.AcademicProgressPercentage,
                    Number = x.Number,
                    PerformanceCriterion = x.PerformanceCriterion,
                    VirtualHours = $"{x.VirtualHours:00}",
                    PerformanceEvidence = x.PerformanceEvidence,
                    Techniques = x.Techniques,
                    Tools = x.Tools,
                    Weighing = x.Weighing,
                    WeekNumberStart = x.WeekNumberStart,
                    WeekNumberEnd = x.WeekNumberEnd
                }).OrderBy(x => x.Number).ToList(),
                MethodologicalStrategies = new MethodologicalStrategiesViewModel
                {
                    Learning = courseSyllabus.MethodologicalLearningStrategies,
                    Research = courseSyllabus.MethodologicalResearchStrategies,
                    SocialResponsability = courseSyllabus.MethodologicalStrategiesOfSocialResponsability,
                    Teaching = courseSyllabus.TeachingMethodologicalStrategies,
                    VirtualTeaching = courseSyllabus.VirtualTeachingMethodologicalStrategies
                },
                DidacticMaterials = courseSyllabus.DidacticMaterials,
                LearningProduct = new LearningProductViewModel
                {
                    PresentationDate = courseSyllabus.LearningProductPresentationDate,
                    Product = courseSyllabus.LearningProductEntity
                },
                BibliographicReferences = new BibliographicReferencesViewModel
                {
                    Basic = courseSyllabus.BasicBibliographicReferences,
                    Complementary = courseSyllabus.ComplementaryBibliographicReferences,
                    Electronic = courseSyllabus.ElectronicBibliographicReferences,
                    IntellectualProduction = courseSyllabus.IntellectualProductionBibliographicReferences
                }
            };

            var directedCourse = await _directedCourseService.GetByFilters(term.Id, null, course.Id);
            if (directedCourse != null)
            {
                var practicalHours = (decimal)course.PracticalHours / 2;
                var seminarHours = (decimal)course.SeminarHours / 2;
                var virtualHours = (decimal)course.VirtualHours / 2;
                var theoreticalHours = (decimal)course.TheoreticalHours / 2;

                model.GeneralInformation.PracticalHours = practicalHours % 1 != 0 ? $"{practicalHours:0.0}" : $"{practicalHours:00}";
                model.GeneralInformation.SeminarHours = virtualHours % 1 != 0 ? $"{virtualHours:0.0}" : $"{virtualHours:00}";
                model.GeneralInformation.VirtualHours = virtualHours % 1 != 0 ? $"{virtualHours:0.0}" : $"{virtualHours:00}";
                model.GeneralInformation.TheoreticalHours = theoreticalHours % 1 != 0 ? $"{theoreticalHours:0.0}" : $"{theoreticalHours:00}";
            }

            if (courseTerm != null)
            {

                var syllabusTeacherRequest = await _syllabusTeacherService.GetByCourseTermId(courseTerm.Id);

                if (syllabusTeacherRequest != null)
                {
                    if (
                        courseTerm?.CoordinatorId == currentUser.Id &&
                        (syllabusTeacherRequest.Status == ConstantHelpers.SYLLABUS_TEACHER.STATUS.IN_VALIDATION || syllabusTeacherRequest.Status == ConstantHelpers.SYLLABUS_TEACHER.STATUS.PRESENTED)
                        )
                    {
                        model.CanEdit = false;
                    }

                    model.SyllabusTeacherRequest = new SyllabusTeacherRequest
                    {
                        Id = syllabusTeacherRequest.Id,
                        Status = syllabusTeacherRequest.Status,
                        PresentationDate = syllabusTeacherRequest.PresentationDate.ToLocalDateTimeFormat()
                    };
                }
            }

            if (course.CareerId.HasValue)
            {
                var career = await _careerService.Get(course.CareerId.Value);
                var faculty = await _facultyService.Get(career.FacultyId);

                model.GeneralInformation.Career = career?.Name;
                model.GeneralInformation.Faculty = faculty?.Name;

                if (course.AcademicProgramId.HasValue)
                {
                    var academicProgram = await _academicProgramService.Get(course.AcademicProgramId.Value);

                    model.GeneralInformation.AcademicProgram = academicProgram.Name;
                }
            }

            #region -- Asignación Docente --

            var teacherTempDataBySyllabus = await _courseSyllabusTeacherService.GetByCourseSyllabusId(courseSyllabus.Id);

            if (teacherSections.Any())
            {
                //Otros docentes
                var teacherSectionFilter = teacherSections.GroupBy(x => x.TeacherId).Select(x => new
                {
                    teacherId = x.Key
                }).ToList();

                foreach (var teacherSection in teacherSectionFilter)
                {
                    var teacherDetail = await _teacherService.GetTeacherWithData(teacherSection.teacherId);
                    var teacherTempData = teacherTempDataBySyllabus.Where(x => x.TeacherId == teacherSection.teacherId).FirstOrDefault();

                    if (teacherDetail != null)
                    {
                        var teacherModel = new CourseTermSyllabusTeacherViewModel
                        {
                            TeacherId = teacherDetail.UserId,

                            Name = teacherDetail.User?.FullName,
                            IsTemporalName = false,

                            //TeacherCondition = teacherDetail.User?.WorkerLaborInformation?.WorkerLaborCondition?.Name,
                            TeacherCondition = string.Empty,
                            IsTemporalCondition = false,

                            //TeacherSpeciality = string.Join("-", teacherDetail.User?.WorkerProfessionalTitles.Select(y => y.Specialty).ToArray()),
                            TeacherSpeciality = string.Empty,
                            IsTemporalSpeciality = false,

                            IsCoordinator = teacherDetail.UserId == courseTerm?.CoordinatorId
                        };

                        if (string.IsNullOrEmpty(teacherModel.TeacherCondition))
                        {
                            teacherModel.TeacherCondition = teacherTempData?.Condition;

                            if (string.IsNullOrEmpty(teacherTempData?.Condition))
                                teacherModel.TeacherCondition = teacherDetail.User?.WorkerLaborInformation?.WorkerLaborCondition?.Name;

                            teacherModel.IsTemporalCondition = true;
                        }

                        if (string.IsNullOrEmpty(teacherModel.TeacherSpeciality))
                        {
                            teacherModel.TeacherSpeciality = teacherTempData?.Speciality;

                            if (string.IsNullOrEmpty(teacherTempData?.Speciality))
                                teacherModel.TeacherSpeciality = string.Join("-", teacherDetail.User?.WorkerProfessionalTitles.Select(y => y.Specialty).ToArray());

                            teacherModel.IsTemporalSpeciality = true;
                        }

                        model.GeneralInformation.Teachers.Add(teacherModel);
                    }
                }

                model.GeneralInformation.Teachers = model.GeneralInformation.Teachers.OrderByDescending(x => x.IsCoordinator).ToList();

            }
            else
            {
                var tempData = teacherTempDataBySyllabus.Where(x => string.IsNullOrEmpty(x.TeacherId)).FirstOrDefault();

                var teacherModel = new CourseTermSyllabusTeacherViewModel
                {
                    Name = tempData?.TempTeacherName,
                    IsTemporalName = true,

                    TeacherCondition = tempData?.Condition,
                    IsTemporalCondition = true,

                    TeacherSpeciality = tempData?.Speciality,
                    IsTemporalSpeciality = true,
                };

                model.GeneralInformation.Teachers.Add(teacherModel);
            }

            #endregion

            return model;
        }

        private async Task CreateCourseTerm(Guid courseId, Guid termId, Guid curriculumId)
        {
            #region course controller 
            var termTpm = await _termService.Get(termId);
            if (termTpm.Status == ConstantHelpers.TERM_STATES.FINISHED)
                throw new ApplicationException("Attemp to modify a course that belongs to a finished term");

            var courseTpm = await _courseService.GetAsync(courseId);
            var sections = await _sectionService.GetAllByCourseAndTerm(courseId, termTpm.Id);
            var hasEval = false;
            foreach (var item in sections)
            {
                var count = (await _evaluationService.GetAllByCourseAndTermWithTaken(courseId, termTpm.Id, item.Id)).Count();
                hasEval = (count > 0);
            }

            var resultCS = await _courseSyllabusService.GetAsModelAByFilter(courseId: courseId, termId: termId);
            if (resultCS != null)
            {
                if (!await _courseUnitService.AnyByCourseSyllabusId(resultCS.Id))
                {
                    var courseCompononet2 = await _courseComponentService.GetAsync(courseTpm.CourseComponentId);

                    for (int i = 1; i <= courseCompononet2.QuantityOfUnits; i++)
                    {
                        var unit = new CourseUnit
                        {
                            Name = $"UNIDAD {i}",
                            Number = (byte)i,
                            CourseSyllabusId = resultCS.Id
                        };

                        await _courseUnitService.InsertAsync(unit);
                    }
                }

                return;
            }

            var courseSylabus = new CourseSyllabus
            {
                CourseId = courseTpm.Id,
                TermId = termTpm.Id
            };

            await _courseSyllabusService.InsertAsync(courseSylabus);

            var courseCompononet1 = await _courseComponentService.GetAsync(courseTpm.CourseComponentId);

            for (int i = 1; i <= courseCompononet1.QuantityOfUnits; i++)
            {
                var unit = new CourseUnit
                {
                    Name = $"UNIDAD {i}",
                    Number = (byte)i,
                    CourseSyllabusId = courseSylabus.Id
                };

                await _courseUnitService.InsertAsync(unit);
            }

            return;

            #endregion
        }

        private string GetDevelopmentTimeString(List<DateTime[]> termClassesRange, int weekNumberStart, int weekNumberEnd, int totalHoursByWeek)
        {
            var weekNumberStartTpm = weekNumberStart == 0 ? 0 : weekNumberStart - 1;
            var weekNumberEndTpm = weekNumberEnd == 0 ? 0 : weekNumberEnd - 1;

            if (weekNumberStart == 0 && weekNumberEnd == 0)
                return $"Tiempo de desarrollo no especificado";

            var startDate = termClassesRange.ElementAtOrDefault(weekNumberStartTpm)[0];
            var endDate = termClassesRange.ElementAtOrDefault(weekNumberEndTpm)[1];
            var totalWeeks = weekNumberEnd - (weekNumberStart == 0 ? 0 : (weekNumberStart - 1));

            //if (startDate == null || endDate == null)
            //    return $"De la semana {weekNumberStart} a la semana {weekNumberStart}";

            var result = $"Del {startDate.Day} de {ConstantHelpers.MONTHS.VALUES[startDate.Month]} al {endDate.Day} de {ConstantHelpers.MONTHS.VALUES[endDate.Month]} del {endDate.Year} (Total {totalWeeks * totalHoursByWeek} horas)";
            return result;
        }

        private async Task UpdateUnitNumbers(Guid courseSyllabusId)
        {
            //Correguir numero de unidad
            var currentCourseUnits = await _courseUnitService.GetAllBySyllabusId2(courseSyllabusId);
            var courseUnits = await _courseUnitService.GetAllBySyllabusId2(courseSyllabusId);
            var totalUnits = currentCourseUnits.Count();

            var indexUnit = 1;

            var unitsOrder = courseUnits.ToList();

            if (courseUnits.All(x => x.WeekNumberStart != 0))
            {
                unitsOrder = unitsOrder.OrderBy(x => x.WeekNumberStart).ToList();
            }
            else
            {
                unitsOrder = unitsOrder.OrderBy(x => x.Name).ToList();
            }


            foreach (var item in unitsOrder)
            {
                if (item.Number != indexUnit)
                    item.Number = (byte)indexUnit;

                indexUnit++;
            }

            await _courseUnitService.UpdateRangeAsync(unitsOrder);
        }
    }
}
