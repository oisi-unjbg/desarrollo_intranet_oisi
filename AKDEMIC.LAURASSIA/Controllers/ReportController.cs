using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.LAURASSIA.Services;
using AKDEMIC.LAURASSIA.Services.Teams;
using AKDEMIC.LAURASSIA.Services.WebEx;
using AKDEMIC.LAURASSIA.Services.WebEx.Models;
using AKDEMIC.LAURASSIA.Services.Zoom;
using AKDEMIC.LAURASSIA.Utils;
using AKDEMIC.LAURASSIA.ViewModels.Report;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace AKDEMIC.LAURASSIA.Controllers
{
    [Route("reports")]
    [Authorize]
    public class ReportController : BaseController
    {
        private readonly IZoomService _zoomService;
        private readonly ITeamService _teamService;
        private readonly IWebExService _webexService;
        private readonly IDataTablesService _dataTablesService;

        public ReportController(
            AkdemicContext context,
            IZoomService zoomService,
            IWebExService webexService,
            ITeamService teamService,
            IActionContextAccessor accessor,
            IDataTablesService dataTablesService,
            IWebHostEnvironment hostingEnvironment,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<SharedResource> sharedLocalizer) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _dataTablesService = dataTablesService;
            _webexService = webexService;
            _teamService = teamService;
            _zoomService = zoomService;
        }

        [HttpGet("activity")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPER + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR + "," + AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
        public async Task<IActionResult> Activity()
        {
            if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
            {
                var user = await GetCurrentUserAsync();
                var creeerssupervisor = await _context.SupervisorCareers.Where(x => x.UserId == user.Id).ToListAsync();
                var allcareers = await _context.Careers.ToListAsync();
                var careers = allcareers.Where(x => creeerssupervisor.Any(v => v.CareerId.HasValue ? v.CareerId.Value == x.Id : true))
                    .OrderBy(x => x.Name).Select(x => new CareerViewModel
                    {
                        Id = x.Id,
                        Name = x.Name
                    }).ToList();
                return View(careers);
            }
            else
            {
                var careers = await _context.Careers.AsNoTracking().OrderBy(x => x.Name).Select(x => new CareerViewModel
                {
                    Id = x.Id,
                    Name = x.Name
                }).ToListAsync();
                return View(careers);
            }
        }

        [HttpGet("listActivity")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPER + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR + "," + AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
        public async Task<IActionResult> ListActivity(int draw, int start, int length, Guid? careerId, string teacherId, string course, string section, int activity, Guid? termId)
        {
            try
            {
                IEnumerable<ActivityDetailViewModel> list = new List<ActivityDetailViewModel>();

                var careers = new List<Guid>();

                if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                {
                    var user = await GetCurrentUserAsync();
                    var creeerssupervisor = await _context.SupervisorCareers.Where(x => x.UserId == user.Id).ToListAsync();
                    var allcareers = await _context.Careers.ToListAsync();
                    careers = allcareers.Where(x => creeerssupervisor.Any(v => v.CareerId.HasValue ? v.CareerId.Value == x.Id : true)).Select(x => x.Id).ToList();
                }

                var total = 0;

                if (activity == 1 || activity == 0)
                {
                    var query = _context.VForums.AsNoTracking();

                    if (careerId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId.Value);
                    }
                    if (termId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.TermId == termId.Value);
                    }
                    if (!string.IsNullOrEmpty(teacherId))
                    {
                        query = query.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.UserId.Contains(teacherId)));
                    }
                    if (!string.IsNullOrEmpty(course))
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                    }
                    if (!string.IsNullOrEmpty(section))
                    {
                        query = query.Where(x => x.Content.Section.Code.ToUpper().Contains(section.ToUpper()));
                    }
                    if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                    {
                        query = query.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                    }

                    var temp = await query.Select(x => new ActivityDetailViewModel
                    {
                        Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name,
                        CourseCode = x.Content.Section.CourseTerm.Course.Code,
                        CourseName = x.Content.Section.CourseTerm.Course.Name,
                        Section = x.Content.Section.Code,
                        Name = x.Name,
                        Activity = _sharedLocalizer["ForumsTitle"].Value,
                        Date = x.DateBegin.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        Teachers = string.Join("; ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    }).ToListAsync();

                    var count = await _context.VForums.CountAsync();
                    list = list.Union(temp);
                    total += count;
                }
                if (activity == 2 || activity == 0)
                {
                    var query = _context.VExams.AsNoTracking();

                    if (careerId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId.Value);
                    }
                    if (termId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.TermId == termId.Value);
                    }
                    if (!string.IsNullOrEmpty(teacherId))
                    {
                        query = query.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.UserId.Contains(teacherId)));
                    }
                    if (!string.IsNullOrEmpty(course))
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                    }
                    if (!string.IsNullOrEmpty(section))
                    {
                        query = query.Where(x => x.Content.Section.Code.ToUpper().Contains(section.ToUpper()));
                    }
                    if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                    {
                        query = query.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                    }

                    var temp = await query.AsQueryable().Select(x => new ActivityDetailViewModel
                    {
                        Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name,
                        CourseCode = x.Content.Section.CourseTerm.Course.Code,
                        CourseName = x.Content.Section.CourseTerm.Course.Name,
                        Section = x.Content.Section.Code,
                        Name = x.Title,
                        Activity = _sharedLocalizer["IndexCourseOnlineTestTitle"].Value,
                        Date = x.DateBegin.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        Teachers = string.Join("; ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    }).ToListAsync();

                    var count = await _context.VExams.CountAsync();
                    list = list.Union(temp);
                    total += count;
                }
                if (activity == 3 || activity == 0)
                {
                    var query = _context.VirtualClass.AsNoTracking();

                    if (careerId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId.Value);
                    }
                    if (termId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.TermId == termId.Value);
                    }
                    if (!string.IsNullOrEmpty(teacherId))
                    {
                        query = query.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.UserId.Contains(teacherId)));
                    }
                    if (!string.IsNullOrEmpty(course))
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                    }
                    if (!string.IsNullOrEmpty(section))
                    {
                        query = query.Where(x => x.Content.Section.Code.ToUpper().Contains(section.ToUpper()));
                    }
                    if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                    {
                        query = query.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                    }

                    var temp = await query.Select(x => new ActivityDetailViewModel
                    {
                        Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name,
                        CourseCode = x.Content.Section.CourseTerm.Course.Code,
                        CourseName = x.Content.Section.CourseTerm.Course.Name,
                        Section = x.Content.Section.Code,
                        Name = x.Name,
                        Activity = _sharedLocalizer["VirtualClass"].Value,
                        Date = x.Start.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        Teachers = string.Join("; ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    }).ToListAsync();

                    var count = await _context.VirtualClass.CountAsync();
                    list = list.Union(temp);
                    total += count;
                }
                if (activity == 4 || activity == 0)
                {
                    var query = _context.Resources.AsNoTracking();

                    if (careerId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId.Value);
                    }
                    if (termId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.TermId == termId.Value);
                    }
                    if (!string.IsNullOrEmpty(teacherId))
                    {
                        query = query.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.UserId.Contains(teacherId)));
                    }
                    if (!string.IsNullOrEmpty(course))
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                    }
                    if (!string.IsNullOrEmpty(section))
                    {
                        query = query.Where(x => x.Content.Section.Code.ToUpper().Contains(section.ToUpper()));
                    }
                    if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                    {
                        query = query.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                    }

                    var temp = await query.Select(x => new ActivityDetailViewModel
                    {
                        Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name,
                        CourseCode = x.Content.Section.CourseTerm.Course.Code,
                        CourseName = x.Content.Section.CourseTerm.Course.Name,
                        Section = x.Content.Section.Code,
                        Name = x.Name,
                        Activity = _sharedLocalizer["IndexUnitTitle"].Value,
                        Date = x.CreatedAt.Value.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        Teachers = string.Join("; ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    }).ToListAsync();

                    var count = await _context.Resources.CountAsync();
                    list = list.Union(temp);
                    total += count;
                }
                if (activity == 5 || activity == 0)
                {
                    var query = _context.Readings.AsNoTracking();

                    if (careerId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId.Value);
                    }
                    if (termId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.TermId == termId.Value);
                    }
                    if (!string.IsNullOrEmpty(teacherId))
                    {
                        query = query.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.UserId.Contains(teacherId)));
                    }
                    if (!string.IsNullOrEmpty(course))
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                    }
                    if (!string.IsNullOrEmpty(section))
                    {
                        query = query.Where(x => x.Content.Section.Code.ToUpper().Contains(section.ToUpper()));
                    }
                    if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                    {
                        query = query.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                    }

                    var temp = await query.AsQueryable().Select(x => new ActivityDetailViewModel
                    {
                        Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name,
                        CourseCode = x.Content.Section.CourseTerm.Course.Code,
                        CourseName = x.Content.Section.CourseTerm.Course.Name,
                        Section = x.Content.Section.Code,
                        Name = x.Title,
                        Activity = _sharedLocalizer["ReadingsTitle"].Value,
                        Date = x.CreatedAt.Value.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        Teachers = string.Join("; ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    }).ToListAsync();

                    var count = await _context.Readings.CountAsync();
                    list = list.Union(temp);
                    total += count;
                }
                if (activity == 6 || activity == 0)
                {
                    var query = _context.Homeworks.AsNoTracking();

                    if (careerId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId.Value);
                    }
                    if (termId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.TermId == termId.Value);
                    }
                    if (!string.IsNullOrEmpty(teacherId))
                    {
                        query = query.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.UserId.Contains(teacherId)));
                    }
                    if (!string.IsNullOrEmpty(course))
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                    }
                    if (!string.IsNullOrEmpty(section))
                    {
                        query = query.Where(x => x.Content.Section.Code.ToUpper().Contains(section.ToUpper()));
                    }
                    if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                    {
                        query = query.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                    }
                    var temp = await query.Select(x => new ActivityDetailViewModel
                    {
                        Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name,
                        CourseCode = x.Content.Section.CourseTerm.Course.Code,
                        CourseName = x.Content.Section.CourseTerm.Course.Name,
                        Section = x.Content.Section.Code,
                        Name = x.Title,
                        Activity = _sharedLocalizer["HomeworksHomeworks"].Value,
                        Date = x.DateBegin.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        Teachers = string.Join("; ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    }).ToListAsync();

                    var count = await _context.Readings.CountAsync();
                    list = list.Union(temp);
                    total += count;
                }
                var filteredcount = list.Count();
                list = list.Skip(start).Take(length);

                return Ok(new { draw, data = list, recordsTotal = total, recordsFiltered = filteredcount });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("actividades")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPER + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR + "," + AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
        public async Task<IActionResult> ReportActivity(Guid? careerId, string teacherId, string course, string section, int activity, Guid? termId)
        {
            try
            {
                IEnumerable<ActivityDetailViewModel> list = new List<ActivityDetailViewModel>();

                var careers = new List<Guid>();

                if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                {
                    var user = await GetCurrentUserAsync();
                    var creeerssupervisor = await _context.SupervisorCareers.Where(x => x.UserId == user.Id).ToListAsync();
                    var allcareers = await _context.Careers.ToListAsync();
                    careers = allcareers.Where(x => creeerssupervisor.Any(v => v.CareerId.HasValue ? v.CareerId.Value == x.Id : true)).Select(x => x.Id).ToList();
                }

                var total = 0;

                if (activity == 1 || activity == 0)
                {
                    var query = _context.VForums.AsNoTracking();

                    if (careerId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId.Value);
                    }
                    if (termId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.TermId == termId.Value);
                    }
                    if (!string.IsNullOrEmpty(teacherId))
                    {
                        query = query.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.UserId.Contains(teacherId)));
                    }
                    if (!string.IsNullOrEmpty(course))
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                    }
                    if (!string.IsNullOrEmpty(section))
                    {
                        query = query.Where(x => x.Content.Section.Code.ToUpper().Contains(section.ToUpper()));
                    }
                    if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                    {
                        query = query.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                    }

                    var temp = await query.Select(x => new ActivityDetailViewModel
                    {
                        Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name,
                        CourseCode = x.Content.Section.CourseTerm.Course.Code,
                        CourseName = x.Content.Section.CourseTerm.Course.Name,
                        Section = x.Content.Section.Code,
                        Name = x.Name,
                        Activity = _sharedLocalizer["ForumsTitle"].Value,
                        Date = x.DateBegin.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        Teachers = string.Join("; ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    }).ToListAsync();

                    var count = await _context.VForums.CountAsync();
                    list = list.Union(temp);
                    total += count;
                }
                if (activity == 2 || activity == 0)
                {
                    var query = _context.VExams.AsNoTracking();

                    if (careerId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId.Value);
                    }
                    if (termId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.TermId == termId.Value);
                    }
                    if (!string.IsNullOrEmpty(teacherId))
                    {
                        query = query.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.UserId.Contains(teacherId)));
                    }
                    if (!string.IsNullOrEmpty(course))
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                    }
                    if (!string.IsNullOrEmpty(section))
                    {
                        query = query.Where(x => x.Content.Section.Code.ToUpper().Contains(section.ToUpper()));
                    }
                    if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                    {
                        query = query.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                    }

                    var temp = await query.AsQueryable().Select(x => new ActivityDetailViewModel
                    {
                        Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name,
                        CourseCode = x.Content.Section.CourseTerm.Course.Code,
                        CourseName = x.Content.Section.CourseTerm.Course.Name,
                        Section = x.Content.Section.Code,
                        Name = x.Title,
                        Activity = _sharedLocalizer["IndexCourseOnlineTestTitle"].Value,
                        Date = x.DateBegin.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        Teachers = string.Join("; ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    }).ToListAsync();

                    var count = await _context.VExams.CountAsync();
                    list = list.Union(temp);
                    total += count;
                }
                if (activity == 3 || activity == 0)
                {
                    var query = _context.VirtualClass.AsNoTracking();

                    if (careerId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId.Value);
                    }
                    if (termId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.TermId == termId.Value);
                    }
                    if (!string.IsNullOrEmpty(teacherId))
                    {
                        query = query.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.UserId.Contains(teacherId)));
                    }
                    if (!string.IsNullOrEmpty(course))
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                    }
                    if (!string.IsNullOrEmpty(section))
                    {
                        query = query.Where(x => x.Content.Section.Code.ToUpper().Contains(section.ToUpper()));
                    }
                    if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                    {
                        query = query.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                    }

                    var temp = await query.Select(x => new ActivityDetailViewModel
                    {
                        Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name,
                        CourseCode = x.Content.Section.CourseTerm.Course.Code,
                        CourseName = x.Content.Section.CourseTerm.Course.Name,
                        Section = x.Content.Section.Code,
                        Name = x.Name,
                        Activity = _sharedLocalizer["VirtualClass"].Value,
                        Date = x.Start.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        Teachers = string.Join("; ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    }).ToListAsync();

                    var count = await _context.VirtualClass.CountAsync();
                    list = list.Union(temp);
                    total += count;
                }
                if (activity == 4 || activity == 0)
                {
                    var query = _context.Resources.AsNoTracking();

                    if (careerId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId.Value);
                    }
                    if (termId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.TermId == termId.Value);
                    }
                    if (!string.IsNullOrEmpty(teacherId))
                    {
                        query = query.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.UserId.Contains(teacherId)));
                    }
                    if (!string.IsNullOrEmpty(course))
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                    }
                    if (!string.IsNullOrEmpty(section))
                    {
                        query = query.Where(x => x.Content.Section.Code.ToUpper().Contains(section.ToUpper()));
                    }
                    if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                    {
                        query = query.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                    }

                    var temp = await query.Select(x => new ActivityDetailViewModel
                    {
                        Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name,
                        CourseCode = x.Content.Section.CourseTerm.Course.Code,
                        CourseName = x.Content.Section.CourseTerm.Course.Name,
                        Section = x.Content.Section.Code,
                        Name = x.Name,
                        Activity = _sharedLocalizer["IndexUnitTitle"].Value,
                        Date = x.CreatedAt.Value.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        Teachers = string.Join("; ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    }).ToListAsync();

                    var count = await _context.Resources.CountAsync();
                    list = list.Union(temp);
                    total += count;
                }
                if (activity == 5 || activity == 0)
                {
                    var query = _context.Readings.AsNoTracking();

                    if (careerId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId.Value);
                    }
                    if (termId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.TermId == termId.Value);
                    }
                    if (!string.IsNullOrEmpty(teacherId))
                    {
                        query = query.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.UserId.Contains(teacherId)));
                    }
                    if (!string.IsNullOrEmpty(course))
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                    }
                    if (!string.IsNullOrEmpty(section))
                    {
                        query = query.Where(x => x.Content.Section.Code.ToUpper().Contains(section.ToUpper()));
                    }
                    if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                    {
                        query = query.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                    }

                    var temp = await query.AsQueryable().Select(x => new ActivityDetailViewModel
                    {
                        Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name,
                        CourseCode = x.Content.Section.CourseTerm.Course.Code,
                        CourseName = x.Content.Section.CourseTerm.Course.Name,
                        Section = x.Content.Section.Code,
                        Name = x.Title,
                        Activity = _sharedLocalizer["ReadingsTitle"].Value,
                        Date = x.CreatedAt.Value.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        Teachers = string.Join("; ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    }).ToListAsync();

                    var count = await _context.Readings.CountAsync();
                    list = list.Union(temp);
                    total += count;
                }
                if (activity == 6 || activity == 0)
                {
                    var query = _context.Homeworks.AsNoTracking();

                    if (careerId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.CareerId == careerId.Value);
                    }
                    if (termId.HasValue)
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.TermId == termId.Value);
                    }
                    if (!string.IsNullOrEmpty(teacherId))
                    {
                        query = query.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.UserId.Contains(teacherId)));
                    }
                    if (!string.IsNullOrEmpty(course))
                    {
                        query = query.Where(x => x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()) || x.Content.Section.CourseTerm.Course.Code.ToUpper().Contains(course.ToUpper()));
                    }
                    if (!string.IsNullOrEmpty(section))
                    {
                        query = query.Where(x => x.Content.Section.Code.ToUpper().Contains(section.ToUpper()));
                    }
                    if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                    {
                        query = query.Where(x => careers.Contains(x.Content.Section.CourseTerm.Course.CareerId.Value));
                    }
                    var temp = await query.Select(x => new ActivityDetailViewModel
                    {
                        Deparment = x.Content.Section.CourseTerm.Course.Career == null ? "" : x.Content.Section.CourseTerm.Course.Career.Name,
                        CourseCode = x.Content.Section.CourseTerm.Course.Code,
                        CourseName = x.Content.Section.CourseTerm.Course.Name,
                        Section = x.Content.Section.Code,
                        Name = x.Title,
                        Activity = _sharedLocalizer["HomeworksHomeworks"].Value,
                        Date = x.DateBegin.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        Teachers = string.Join("; ", x.Content.Section.TeacherSections.Select(y => y.Teacher.User.FullName)),
                    }).ToListAsync();

                    var count = await _context.Readings.CountAsync();
                    list = list.Union(temp);
                    total += count;
                }

                var _result = list.ToList();

                var result = _result.Select(x => new
                {
                    Name = $"{x.Name}",
                    Date = $"{x.Date}",
                    CourseCode = $"{x.CourseCode}",
                    CourseName = x.CourseName.Trim(),
                    Teacher = $"{string.Join("; ", x.Teachers)}",
                    Section = $"{x.Section}",
                    Activity = $"{x.Activity}",
                    DateBegin = $"{x.Date}",
                    Deparment = $"{x.Deparment}"
                }).ToList();

                const string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                var package = new ExcelPackage();

                var ws = package.Workbook.Worksheets.Add($"Actividades");

                var nextRow = 5;
                var columns = 9;

                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 18;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "REPORTE DE ACTIVIDADES";
                nextRow += 2;

                {
                    ws.Cells[$"B{nextRow}"].Value = "#";
                    ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"C{nextRow}"].Value = "Escuela";
                    ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"D{nextRow}"].Value = "Código";
                    ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"E{nextRow}"].Value = "Curso";
                    ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"F{nextRow}"].Value = "Sección";
                    ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"G{nextRow}"].Value = "Actividad";
                    ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"H{nextRow}"].Value = "Nombre";
                    ws.Cells[$"H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"I{nextRow}"].Value = "Fecha";
                    ws.Cells[$"I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    nextRow++;

                    for (var i = 0; i < result.Count(); i++)
                    {
                        var row = result[i];
                        if (row != null)
                        {
                            ws.Cells[$"B{nextRow}"].Value = i + 1;
                            ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"C{nextRow}"].Value = $"{row.Deparment}";
                            ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"D{nextRow}"].Value = $"{row.CourseCode}";
                            ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"E{nextRow}"].Value = $"{row.CourseName}";
                            ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"F{nextRow}"].Value = $"{row.Section}";
                            ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"G{nextRow}"].Value = $"{row.Activity}";
                            ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"H{nextRow}"].Value = $"{row.Name}";
                            ws.Cells[$"H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"I{nextRow}"].Value = $"{row.Date}";
                            ws.Cells[$"I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            nextRow++;
                        }
                    }

                    if (result.Count == 0)
                    {
                        ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                        ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "No se encontraron registros coincidentes";
                    }

                    nextRow++;
                }

                var modelCells = ws.Cells["B7"];
                var modelRows = result.Count + 7;
                var modelRange = "B7:" + EpPlusExtension.GetWord(columns) + modelRows.ToString();
                var modelTable = ws.Cells[modelRange];

                modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                if (result.Count != 0)
                {

                    for (var i = 1; i <= columns; i++)
                    {
                        ws.Column(i).Width = 25;
                    }
                }
                else
                {
                    ws.Column(1).Width = 5;
                    ws.Column(2).Width = 15;
                    ws.Column(3).Width = 7;
                    ws.Column(4).Width = 15;
                    ws.Column(6).Width = 15;
                    ws.Column(7).Width = 15;
                    ws.Column(8).Width = 15;
                    ws.Column(9).Width = 15;
                }

                using (ExcelRange range = ws.Cells[7, 2, 7, columns])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                }
                return File(package.GetAsByteArray(), XlsxContentType, "Reporte de actividades.xlsx");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return StatusCode(500);
            }
        }

        [HttpGet("consolidated")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPER + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR + "," + AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
        public async Task<IActionResult> Consolidated()
        {
            if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
            {
                var user = await GetCurrentUserAsync();
                var creeerssupervisor = await _context.SupervisorCareers.Where(x => x.UserId == user.Id).ToListAsync();
                var allcareers = await _context.Careers.ToListAsync();
                var careers = allcareers.Where(x => creeerssupervisor.Any(v => v.CareerId.HasValue ? v.CareerId.Value == x.Id : true))
                    .OrderBy(x => x.Name).Select(x => new CareerViewModel
                    {
                        Id = x.Id,
                        Name = x.Name
                    }).ToList();
                return View(careers);
            }
            else
            {
                var careers = await _context.Careers.AsNoTracking().OrderBy(x => x.Name).Select(x => new CareerViewModel
                {
                    Id = x.Id,
                    Name = x.Name
                }).ToListAsync();
                return View(careers);
            }
        }

        [HttpGet("listConsolidated")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPER + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR + "," + AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
        public async Task<IActionResult> ListConsolidated(int draw, int start, int length, Guid? careerId, string teacherId, string course, string section, Guid? termId)
        {
            try
            {
                var query = _context.Sections.AsNoTracking().AsQueryable().Select(x => new
                {
                    Section = x.Code,
                    SectionId = x.Id,
                    TermId = x.CourseTerm.TermId,
                    DeparmentId = x.CourseTerm.Course.CareerId.Value,
                    CourseCode = x.CourseTerm.Course.Code,
                    CourseName = x.CourseTerm.Course.Name.ToUpper(),
                    TeachersId = x.TeacherSections.Select(y => y.Teacher.UserId),
                    Teachers = x.TeacherSections.Select(y => y.Teacher.User.FullName),
                    Deparment = x.CourseTerm.Course.Career == null ? "" : x.CourseTerm.Course.Career.Name
                });

                if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                {
                    var user = await GetCurrentUserAsync();
                    var creeerssupervisor = await _context.SupervisorCareers.Where(x => x.UserId == user.Id).ToListAsync();
                    var allcareers = await _context.Careers.ToListAsync();
                    var careers = allcareers.Where(x => creeerssupervisor.Any(v => v.CareerId.HasValue ? v.CareerId.Value == x.Id : true)).Select(x => x.Id).ToList();
                    query = query.Where(x => careers.Any(y => y == x.DeparmentId));
                }
                int total = await query.CountAsync();
                if (careerId.HasValue)
                {
                    query = query.Where(x => x.DeparmentId == careerId.Value);
                }
                if (termId.HasValue)
                {
                    query = query.Where(x => x.TermId == termId.Value);
                }
                if (!string.IsNullOrEmpty(teacherId))
                {
                    query = query.Where(x => x.TeachersId.Any(y => y == teacherId));
                }
                if (!string.IsNullOrEmpty(course))
                {
                    query = query.Where(x => x.CourseCode.ToUpper().Contains(course.ToUpper()) || x.CourseName.ToUpper().Contains(course.ToUpper()));
                }
                if (!string.IsNullOrEmpty(section))
                {
                    query = query.Where(x => x.Section.ToUpper().Contains(section.ToUpper()));
                }

                var filteredcount = await query.CountAsync();
                query = query.Skip(start).Take(length);
                var _result = await query.ToListAsync();
                var hashSet = _result.Select(x => x.SectionId).ToHashSet();

                var forums = await _context.VForums.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();
                var readings = await _context.Readings.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();
                var homeworks = await _context.Homeworks.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();
                var units = await _context.Resources.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();
                var exams = await _context.VExams.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();
                var classes = await _context.VirtualClass.Where(x => hashSet.Contains(x.Content.SectionId) && x.Integration != Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.NONE).Select(x => x.Content.SectionId).ToListAsync();
                var classes2 = await _context.VirtualClass.Where(x => hashSet.Contains(x.Content.SectionId) && x.Integration == Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.NONE).Select(x => x.Content.SectionId).ToListAsync();

                var result = _result.Select(x => new
                {
                    SectionId = x.SectionId,
                    Teacher = string.Join(" ; ", x.Teachers),
                    Section = x.Section,
                    Deparment = x.Deparment,
                    CourseCode = x.CourseCode,
                    CourseName = x.CourseName,
                    Units = units.Count(y => y == x.SectionId),
                    Exams = exams.Count(y => y == x.SectionId),
                    Forums = forums.Count(y => y == x.SectionId),
                    Classes = classes.Count(y => y == x.SectionId),
                    Classes2 = classes2.Count(y => y == x.SectionId),
                    Readings = readings.Count(y => y == x.SectionId),
                    Homeworks = homeworks.Count(y => y == x.SectionId),
                }).OrderBy(x => x.Deparment).ThenBy(x => x.CourseCode).ToList();
                return Ok(new { draw, data = result, recordsTotal = total, recordsFiltered = filteredcount });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("consolidado-actividades")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPER + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR + "," + AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
        public async Task<IActionResult> ReportConsolidated(Guid? careerId, string teacherId, string course, string section, Guid? termId)
        {
            try
            {
                var query = _context.Sections.AsNoTracking().AsQueryable().Select(x => new
                {
                    Section = x.Code,
                    SectionId = x.Id,
                    TermId = x.CourseTerm.TermId,
                    Term = x.CourseTerm.Term.Name,
                    DeparmentId = x.CourseTerm.Course.CareerId.Value,
                    CourseCode = x.CourseTerm.Course.Code,
                    CourseName = x.CourseTerm.Course.Name.ToUpper(),
                    TeachersId = x.TeacherSections.Select(y => y.Teacher.UserId),
                    Teachers = x.TeacherSections.Select(y => y.Teacher.User.FullName),
                    Number = x.TeacherSections.Select(y => y.Teacher.User.PhoneNumber),
                    Students = x.StudentSections.Where(y => y.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Count(),
                    Deparment = x.CourseTerm.Course.Career == null ? "" : x.CourseTerm.Course.Career.Name
                });

                if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                {
                    var user = await GetCurrentUserAsync();
                    var creeerssupervisor = await _context.SupervisorCareers.Where(x => x.UserId == user.Id).ToListAsync();
                    var allcareers = await _context.Careers.ToListAsync();
                    var careers = allcareers.Where(x => creeerssupervisor.Any(v => v.CareerId.HasValue ? v.CareerId.Value == x.Id : true)).Select(x => x.Id).ToList();
                    query = query.Where(x => careers.Any(y => y == x.DeparmentId));
                }
                if (careerId.HasValue)
                {
                    query = query.Where(x => x.DeparmentId == careerId.Value);
                }
                if (termId.HasValue)
                {
                    query = query.Where(x => x.TermId == termId.Value);
                }
                if (!string.IsNullOrEmpty(teacherId))
                {
                    query = query.Where(x => x.TeachersId.Any(y => y == teacherId));
                }
                if (!string.IsNullOrEmpty(course))
                {
                    query = query.Where(x => x.CourseCode.ToUpper().Contains(course.ToUpper()) || x.CourseName.ToUpper().Contains(course.ToUpper()));
                }
                if (!string.IsNullOrEmpty(section))
                {
                    query = query.Where(x => x.Section.ToUpper().Contains(section.ToUpper()));
                }
                var _result = await query.ToListAsync();
                var hashSet = _result.Select(x => x.SectionId).ToHashSet();

                var forums = await _context.VForums.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();
                var readings = await _context.Readings.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();
                var homeworks = await _context.Homeworks.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();
                var units = await _context.Resources.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();
                var exams = await _context.VExams.Where(x => hashSet.Contains(x.Content.SectionId)).Select(x => x.Content.SectionId).ToListAsync();
                var classes = await _context.VirtualClass.Where(x => hashSet.Contains(x.Content.SectionId) && x.Integration != Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.NONE).Select(x => x.Content.SectionId).ToListAsync();
                var classes2 = await _context.VirtualClass.Where(x => hashSet.Contains(x.Content.SectionId) && x.Integration == Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.NONE).Select(x => x.Content.SectionId).ToListAsync();

                var result = _result.Select(x => new
                {
                    Term = x.Term,
                    Number = string.Join(" ; ", x.Number),
                    Teacher = string.Join(" ; ", x.Teachers),
                    Section = x.Section,
                    Students = x.Students,
                    Deparment = x.Deparment,
                    CourseCode = x.CourseCode,
                    CourseName = x.CourseName,
                    Units = units.Count(y => y == x.SectionId),
                    Exams = exams.Count(y => y == x.SectionId),
                    Forums = forums.Count(y => y == x.SectionId),
                    Readings = readings.Count(y => y == x.SectionId),
                    Homeworks = homeworks.Count(y => y == x.SectionId),
                    Classes = classes.Count(y => y == x.SectionId),
                    Classes2 = classes2.Count(y => y == x.SectionId),
                    Count = units.Count(y => y == x.SectionId) + exams.Count(y => y == x.SectionId) + forums.Count(y => y == x.SectionId) + readings.Count(y => y == x.SectionId) + readings.Count(y => y == x.SectionId) + homeworks.Count(y => y == x.SectionId) + classes.Count(y => y == x.SectionId) + classes2.Count(y => y == x.SectionId)
                }).OrderBy(x => x.Term).ThenBy(x => x.Deparment).ThenBy(x => x.CourseCode).ToList();

                const string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                var package = new ExcelPackage();

                var ws = package.Workbook.Worksheets.Add($"Actividades");

                var nextRow = 3;
                var columns = 18;

                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 18;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "REPORTE DE ACTIVIDADES";
                nextRow += 4;

                {
                    ws.Cells[$"B{nextRow}"].Value = "#";
                    ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"C{nextRow}"].Value = "Periodo Académico";
                    ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"D{nextRow}"].Value = "Escuela";
                    ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"E{nextRow}"].Value = "Código";
                    ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"F{nextRow}"].Value = "Curso";
                    ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"G{nextRow}"].Value = "Grupo";
                    ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"H{nextRow}"].Value = "Profesor";
                    ws.Cells[$"H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"I{nextRow}"].Value = "Teléfono";
                    ws.Cells[$"I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"J{nextRow}"].Value = "Alumnos";
                    ws.Cells[$"J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"K{nextRow}"].Value = "Foros";
                    ws.Cells[$"K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"L{nextRow}"].Value = "Evaluaciones";
                    ws.Cells[$"L{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"M{nextRow}"].Value = "Contenidos";
                    ws.Cells[$"M{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"N{nextRow}"].Value = "Lecturas";
                    ws.Cells[$"N{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"O{nextRow}"].Value = "Tareas";
                    ws.Cells[$"O{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"P{nextRow}"].Value = "Videoconferencias";
                    ws.Cells[$"P{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"Q{nextRow}"].Value = "Videoconferencias (Enlace)";
                    ws.Cells[$"Q{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"R{nextRow}"].Value = "Total";
                    ws.Cells[$"R{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    nextRow++;

                    for (var i = 0; i < result.Count(); i++)
                    {
                        var row = result[i];
                        if (row != null)
                        {
                            ws.Cells[$"B{nextRow}"].Value = i + 1;
                            ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"C{nextRow}"].Value = $"{row.Term}";
                            ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"D{nextRow}"].Value = $"{row.Deparment.Trim()}";
                            ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"E{nextRow}"].Value = $"{row.CourseCode}";
                            ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"F{nextRow}"].Value = $"{row.CourseName.Trim()}";
                            ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"G{nextRow}"].Value = $"{row.Section}";
                            ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"H{nextRow}"].Value = $"{row.Teacher}";
                            ws.Cells[$"H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"I{nextRow}"].Value = $"{row.Number}";
                            ws.Cells[$"I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"J{nextRow}"].Value = row.Students;
                            ws.Cells[$"J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"K{nextRow}"].Value = row.Forums;
                            ws.Cells[$"K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"L{nextRow}"].Value = row.Exams;
                            ws.Cells[$"L{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"M{nextRow}"].Value = row.Units;
                            ws.Cells[$"M{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"N{nextRow}"].Value = row.Readings;
                            ws.Cells[$"N{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"O{nextRow}"].Value = row.Homeworks;
                            ws.Cells[$"O{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"P{nextRow}"].Value = row.Classes;
                            ws.Cells[$"P{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"Q{nextRow}"].Value = row.Classes2;
                            ws.Cells[$"Q{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"R{nextRow}"].Value = row.Count;
                            ws.Cells[$"R{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            nextRow++;
                        }
                    }

                    if (result.Count == 0)
                    {
                        ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                        ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "No se encontraron registros coincidentes";
                    }

                    nextRow++;
                }

                var modelCells = ws.Cells["B7"];
                var modelRows = result.Count + 7;
                var modelRange = "B7:" + EpPlusExtension.GetWord(columns) + modelRows.ToString();
                var modelTable = ws.Cells[modelRange];

                modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

                ws.Column(1).Width = 5;
                ws.Column(2).Width = 5;
                ws.Column(3).Width = 20;
                ws.Column(4).Width = 25;
                ws.Column(5).Width = 10;
                ws.Column(6).Width = 40;
                ws.Column(7).Width = 5;
                ws.Column(8).Width = 40;
                ws.Column(9).Width = 15;
                ws.Column(10).Width = 12;
                ws.Column(11).Width = 12;
                ws.Column(12).Width = 12;
                ws.Column(13).Width = 12;
                ws.Column(14).Width = 12;
                ws.Column(15).Width = 12;
                ws.Column(16).Width = 12;
                ws.Column(17).Width = 12;
                ws.Column(18).Width = 12;

                using (var range = ws.Cells[7, 2, 7, columns])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                }
                return File(package.GetAsByteArray(), XlsxContentType, "Consolidado de actividades.xlsx");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                throw;
            }
        }

        [HttpGet("detalle-actividades/{sectionId}")]
        public async Task<IActionResult> GetActivityDetail(Guid sectionId)
        {
            #region activities

            var exams = await _context.VExams.AsNoTracking().Where(x => x.Content.SectionId == sectionId).Select(x => new
            {
                name = x.Title,
                id = x.Id,
                contentId = x.ContentId,
                unitId = x.Content.CourseUnitId
            }).ToListAsync();

            var forums = await _context.VForums.AsNoTracking().Where(x => x.Content.SectionId == sectionId).Select(x => new
            {
                name = x.Name,
                id = x.Id,
                contentId = x.ContentId,
                unitId = x.Content.CourseUnitId
            }).ToListAsync();

            var readings = await _context.Readings.AsNoTracking().Where(x => x.Content.SectionId == sectionId).Select(x => new
            {
                name = x.Title,
                id = x.Id,
                contentId = x.ContentId,
                unitId = x.Content.CourseUnitId
            }).ToListAsync();

            var homeworks = await _context.Homeworks.AsNoTracking().Where(x => x.Content.SectionId == sectionId).Select(x => new
            {
                name = x.Title,
                id = x.Id,
                contentId = x.ContentId,
                unitId = x.Content.CourseUnitId
            }).ToListAsync();

            var resources = await _context.Resources.AsNoTracking().Where(x => x.Content.SectionId == sectionId).Select(x => new
            {
                name = x.Name,
                id = x.Id,
                contentId = x.ContentId,
                unitId = x.Content.CourseUnitId
            }).ToListAsync();

            var virtualClasses = await _context.VirtualClass.AsNoTracking().Where(x => x.Content.SectionId == sectionId && x.Integration != Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.NONE).Select(x => new
            {
                name = x.Name,
                id = x.Id,
                contentId = x.ContentId,
                unitId = x.Content.CourseUnitId
            }).ToListAsync();

            #endregion activities

            var section = await _context.Sections.AsNoTracking().Where(x => x.Id == sectionId).Select(x => new
            {
                termId = x.CourseTerm.TermId,
                courseId = x.CourseTerm.CourseId,
                term = x.CourseTerm.Term.Name,
                code = x.Code,
                course = x.CourseTerm.Course.Name,
                faculty = x.CourseTerm.Course.Career.Faculty.Name,
                career = x.CourseTerm.Course.Career.Name,
                teacher = x.TeacherSections.Select(y => y.Teacher.User.FullName).FirstOrDefault()
            }).FirstOrDefaultAsync();

            var units = await _context.CourseSyllabus
                .AsNoTracking()
                .Where(x => x.CourseId == section.courseId && x.TermId == section.termId)
                .Select(x => x.ListCourseUnit.Select(y => new
                {
                    order = y.Number,
                    id = y.Id,
                    name = y.Name,
                    text = $"Semana {y.WeekNumberStart} al {y.WeekNumberEnd}",
                    contents = y.Contents.Where(x => x.SectionId == sectionId).Select(z => new
                    {
                        name = z.Name,
                        id = z.Id
                    }).ToList()
                }).OrderBy(y => y.order).ToList()).FirstOrDefaultAsync();


            byte[] reportBytes;
            var XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            var package = new ExcelPackage();

            var ws = package.Workbook.Worksheets.Add("Detalle de actividades");

            var nextRow = 3;

            ws.Cells[$"A{nextRow}:I{nextRow}"].Merge = true;
            ws.Cells[$"A{nextRow}:I{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow}:I{nextRow}"].Value = "REPORTE DETALLADO DE ACTIVIDADES";
            ws.Cells[$"A{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            nextRow += 2;

            ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "PERIODO ACADÉMICO";
            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Merge = true;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Value = section.term;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow++;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "PROFESOR";
            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Merge = true;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Value = section.teacher;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow++;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "GRUPO";
            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Merge = true;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Value = section.code;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow++;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "CURSO";
            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Merge = true;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Value = section.course;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow++;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "FACULTAD / CARRERA";
            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Merge = true;
            ws.Cells[$"C{nextRow}:I{nextRow}"].Value = $"{section.faculty} / {section.career}";
            ws.Cells[$"C{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
            nextRow += 2;

            #region labels

            ws.Cells[$"A{nextRow + 2}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow + 2}"].Value = "FOROS";
            ws.Cells[$"A{nextRow + 2}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"A{nextRow + 2}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            ws.Cells[$"A{nextRow + 3}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow + 3}"].Value = "EXÁMENES";
            ws.Cells[$"A{nextRow + 3}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"A{nextRow + 3}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            ws.Cells[$"A{nextRow + 4}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow + 4}"].Value = "UNIDADES";
            ws.Cells[$"A{nextRow + 4}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"A{nextRow + 4}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            ws.Cells[$"A{nextRow + 5}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow + 5}"].Value = "TAREAS";
            ws.Cells[$"A{nextRow + 5}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"A{nextRow + 5}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            ws.Cells[$"A{nextRow + 6}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow + 6}"].Value = "LECTURAS";
            ws.Cells[$"A{nextRow + 6}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"A{nextRow + 6}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            ws.Cells[$"A{nextRow + 7}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow + 7}"].Value = "CLASES";
            ws.Cells[$"A{nextRow + 7}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"A{nextRow + 7}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            #endregion labels

            var colNumber = 2;
            var unitsCount = units?.Count();
            var contentCount = 1;

            for (var i = 0; i < units?.Count; i++)
            {
                var unit = units[i];
                var contents = unit.contents.Count;

                ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}:{EpPlusExtension.GetWord(colNumber + contents)}{nextRow}"].Merge = true;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}:{EpPlusExtension.GetWord(colNumber + contents)}{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}:{EpPlusExtension.GetWord(colNumber + contents)}{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}:{EpPlusExtension.GetWord(colNumber + contents)}{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}:{EpPlusExtension.GetWord(colNumber + contents)}{nextRow}"].Value = $"U{i + 1}";
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}:{EpPlusExtension.GetWord(colNumber + contents)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}:{EpPlusExtension.GetWord(colNumber + contents)}{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                ws.Cells[$"A{nextRow + 9 + i}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"A{nextRow + 9 + i}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"A{nextRow + 9 + i}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow + 9 + i}"].Value = $"U{i + 1}";
                ws.Cells[$"A{nextRow + 9 + i}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"A{nextRow + 9 + i}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                ws.Cells[$"B{nextRow + 9 + i}:G{nextRow + 9 + i}"].Merge = true;
                ws.Cells[$"B{nextRow + 9 + i}:G{nextRow + 9 + i}"].Value = unit.name;
                ws.Cells[$"B{nextRow + 9 + i}:G{nextRow + 9 + i}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"B{nextRow + 9 + i}:G{nextRow + 9 + i}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                ws.Cells[$"H{nextRow + 9 + i}:I{nextRow + 9 + i}"].Merge = true;
                ws.Cells[$"H{nextRow + 9 + i}:I{nextRow + 9 + i}"].Value = unit.text;
                ws.Cells[$"H{nextRow + 9 + i}:I{nextRow + 9 + i}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"H{nextRow + 9 + i}:I{nextRow + 9 + i}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                for (var j = 0; j < unit.contents.Count; j++)
                {
                    var content = unit.contents[j];
                    var examsCount = exams.Where(x => x.contentId == content.id).Count();
                    var forumsCount = forums.Where(x => x.contentId == content.id).Count();
                    var readingsCount = readings.Where(x => x.contentId == content.id).Count();
                    var resourcesCount = resources.Where(x => x.contentId == content.id).Count();
                    var homeworksCount = homeworks.Where(x => x.contentId == content.id).Count();
                    var virtualClassesCount = virtualClasses.Where(x => x.contentId == content.id).Count();

                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 1}"].Style.Font.Bold = true;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 1}"].Value = $"S{contentCount}";
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 1}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 1}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    ws.Cells[$"A{nextRow + 9 + unitsCount + contentCount}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[$"A{nextRow + 9 + unitsCount + contentCount}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    ws.Cells[$"A{nextRow + 9 + unitsCount + contentCount}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow + 9 + unitsCount + contentCount}"].Value = $"S{contentCount}";
                    ws.Cells[$"A{nextRow + 9 + unitsCount + contentCount}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"A{nextRow + 9 + unitsCount + contentCount}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    ws.Cells[$"B{nextRow + 9 + unitsCount + contentCount}:I{nextRow + 9 + unitsCount + contentCount}"].Merge = true;
                    ws.Cells[$"B{nextRow + 9 + unitsCount + contentCount}:I{nextRow + 9 + unitsCount + contentCount}"].Value = content.name;
                    ws.Cells[$"B{nextRow + 9 + unitsCount + contentCount}:I{nextRow + 9 + unitsCount + contentCount}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"B{nextRow + 9 + unitsCount + contentCount}:I{nextRow + 9 + unitsCount + contentCount}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    contentCount++;

                    #region activities

                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 2}"].Value = forumsCount;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 2}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 2}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 3}"].Value = examsCount;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 3}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 3}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 4}"].Value = resourcesCount;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 4}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 4}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 5}"].Value = homeworksCount;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 5}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 5}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 6}"].Value = readingsCount;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 6}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 6}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 7}"].Value = virtualClassesCount;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 7}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"{EpPlusExtension.GetWord(colNumber + j)}{nextRow + 7}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                    #endregion activities
                }

                var examsUnitCount = exams.Where(x => x.unitId == unit.id).Count();
                var forumsUnitCount = forums.Where(x => x.unitId == unit.id).Count();
                var readingsUnitCount = readings.Where(x => x.unitId == unit.id).Count();
                var resourcesUnitCount = resources.Where(x => x.unitId == unit.id).Count();
                var homeworksUnitCount = homeworks.Where(x => x.unitId == unit.id).Count();
                var virtualClassesUnitCount = virtualClasses.Where(x => x.unitId == unit.id).Count();

                #region total

                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 1}"].Style.Font.Bold = true;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 1}"].Value = "Total";
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 1}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 1}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                #region activities

                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 2}"].Value = forumsUnitCount;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 2}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 2}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 3}"].Value = examsUnitCount;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 3}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 3}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 4}"].Value = resourcesUnitCount;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 4}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 4}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 5}"].Value = homeworksUnitCount;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 5}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 5}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 6}"].Value = readingsUnitCount;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 6}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 6}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 7}"].Value = virtualClassesUnitCount;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 7}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"{EpPlusExtension.GetWord(colNumber + unit.contents.Count)}{nextRow + 7}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                #endregion activities

                #endregion total

                colNumber += (contents + 1);
            }

            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}"].Value = $"TOTAL";
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 1}"].Style.Font.Bold = true;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 1}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 1}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 1}"].Value = $"GENERAL";
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 1}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 1}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 2}"].Value = forums.Count;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 2}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 2}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 3}"].Value = exams.Count;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 3}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 3}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 4}"].Value = resources.Count;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 4}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 4}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 5}"].Value = homeworks.Count;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 5}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 5}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 6}"].Value = readings.Count;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 6}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 6}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 7}"].Value = virtualClasses.Count;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 7}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"{EpPlusExtension.GetWord(colNumber)}{nextRow + 7}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);


            ws.Column(1).Width = 15;

            using (var pack = package)
            {
                reportBytes = pack.GetAsByteArray();
            }

            return File(reportBytes, XlsxContentType, "Reporte detallado de actividades.xlsx");
        }

        [HttpGet("VideoconferenceReport")]
        public async Task<IActionResult> VideoconferenceReport(Guid id)
        {
            var user = await GetCurrentUserAsync();

            VirtualClassDetail virtualClassDetail;

            var report = new VirtualClassReport();

            var virtualClass = await _context.VirtualClass.Include(x => x.VirtualClassCredential.Teacher.User).Where(x => x.Id == id).FirstOrDefaultAsync();

            var credential = virtualClass.VirtualClassCredential;

            if (virtualClass.Integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX)
            {
                var config = new WebExCredential()
                {
                    Password = credential.Password,
                    WebExId = credential.Email
                };

                report = await _webexService.GetAttendeeHistory(config, virtualClass.Identifier);

                if (report == null)
                {
                    return BadRequest("No se encontraron registros");
                }

                virtualClassDetail = new VirtualClassDetail()
                {
                    End = report.End,
                    Start = report.Start
                };

                virtualClassDetail.Duration = (int)virtualClassDetail.End.Subtract(virtualClassDetail.Start).TotalSeconds;
            }
            else if (virtualClass.Integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM)
            {
                report = await _zoomService.GetReport(virtualClass.Identifier, virtualClass.UserId, virtualClass.Start);

                if (report == null)
                {
                    return BadRequest("No se encontraron registros");
                }

                virtualClassDetail = new VirtualClassDetail()
                {
                    End = report.End,
                    Start = report.Start
                };

                virtualClassDetail.Duration = (int)virtualClassDetail.End.Subtract(virtualClassDetail.Start).TotalSeconds;
            }
            else if (virtualClass.Integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.BBB)
            {
                var start = await _context.VirtualClassLogs.Where(x => x.VirtualClassId == id).OrderBy(x => x.Start).Select(x => x.Start).FirstOrDefaultAsync();
                var end = await _context.VirtualClassLogs.Where(x => x.VirtualClassId == id).OrderByDescending(x => x.End).Select(x => x.End).FirstOrDefaultAsync();

                virtualClassDetail = new VirtualClassDetail()
                {
                    End = end,
                    Start = start
                };

                virtualClassDetail.Duration = (int)virtualClassDetail.End.Subtract(virtualClassDetail.Start).TotalSeconds;
            }
            else if (virtualClass.Integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.MEET)
            {
                return Ok("Integración con Google Meet");
            }
            else if (virtualClass.Integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.TEAMS)
            {
                report = await _teamService.GetReport(credential.Email, credential.Password, virtualClass.Identifier);

                if (report == null)
                {
                    return BadRequest("No se encontraron registros");
                }

                virtualClassDetail = new VirtualClassDetail()
                {
                    End = report.End,
                    Start = report.Start
                };

                virtualClassDetail.Duration = (int)virtualClassDetail.End.Subtract(virtualClassDetail.Start).TotalSeconds;
            }
            else
            {
                return BadRequest("Conferencia no integrada");
            }

            var result = _context.VirtualClass.AsNoTracking().Select(x => new
            {
                id = x.Id,
                title = x.Name,
                classid = x.Identifier,
                sectionId = x.Content.SectionId,
                section = x.Content.Section.Code,
                course = $"{x.Content.Section.CourseTerm.Course.Code} {x.Content.Section.CourseTerm.Course.Name}",
                faculty = $"{x.Content.Section.CourseTerm.Course.Career.Faculty.Name.Trim()} / {x.Content.Section.CourseTerm.Course.Career.Name.Trim()}",
                term = x.Content.Section.CourseTerm.Term.Name,
                teacher = x.VirtualClassCredential.Teacher.User.FullName,
                name = x.Name
            }).FirstOrDefault(x => x.id == id);

            byte[] reportBytes;
            var XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            var package = new ExcelPackage();

            #region detailed
            {
                var ws = package.Workbook.Worksheets.Add("Detalle de Asistencia");

                var nextRow = 3;

                ws.Cells[$"A{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:K{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:K{nextRow}"].Value = "REPORTE DETALLADO DE ASISTENCIA A VIDEOCONFERENCIA";
                ws.Cells[$"A{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                nextRow += 3;

                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "PERIODO ACADÉMICO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = result.term;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "PROFESOR";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = result.teacher;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "VIDEOCONFERENCIA";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.name}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "INICIO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClassDetail.Start.ToString("dddd, dd MMMM yyyy - HH:mm:ss");
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "FIN";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClassDetail.End == new DateTime() ? "--" : virtualClassDetail.End.ToString("dddd, dd MMMM yyyy - HH:mm:ss");
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "DURACIÓN";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClassDetail.End == new DateTime() ? "--" : virtualClassDetail.End.Subtract(virtualClassDetail.Start).ToString(@"hh\:mm\:ss");
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "SECCIÓN";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.section}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "CURSO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.course}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "FACULTAD / CARRERA";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.faculty}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow += 2;

                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "CORREO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"C{nextRow}:G{nextRow}"].Value = "USUARIO";
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"H{nextRow}:I{nextRow}"].Value = "DURACIÓN";
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"J{nextRow}:J{nextRow}"].Merge = true;
                ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"J{nextRow}:J{nextRow}"].Value = "INICIO";
                ws.Cells[$"J{nextRow}:J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"K{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"K{nextRow}:K{nextRow}"].Value = "FIN";
                ws.Cells[$"K{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                nextRow++;

                if (virtualClass.Integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX ||
                    virtualClass.Integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM ||
                    virtualClass.Integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.TEAMS)
                {
                    for (var i = 0; i < report.Participants.Count; i++)
                    {
                        var x = report.Participants[i];
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Value = x.Email;
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Value = x.Name;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Value = x.Duration.ToString(@"hh\:mm\:ss");
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"J{nextRow}:J{nextRow}"].Merge = true;
                        ws.Cells[$"J{nextRow}:J{nextRow}"].Value = x.Start.ToString("dd/MM/yyyy HH:mm:ss");
                        ws.Cells[$"J{nextRow}:J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"K{nextRow}:K{nextRow}"].Merge = true;
                        ws.Cells[$"K{nextRow}:K{nextRow}"].Value = x.End.ToString("dd/MM/yyyy HH:mm:ss");
                        ws.Cells[$"K{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        nextRow++;
                    }
                }
                if (virtualClass.Integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.BBB)
                {
                    var participants = await _context.VirtualClassLogs.Where(x => x.VirtualClassId == id).OrderBy(x => x.Name).Select(x => new
                    {
                        Name = x.Name,
                        Duration = x.Duration,
                        Start = x.Start,
                        End = x.End
                    }).ToListAsync();

                    for (var i = 0; i < participants.Count; i++)
                    {
                        var x = participants[i];
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "";
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Value = x.Name;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Value = x.Duration.ToString(@"hh\:mm\:ss");
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"J{nextRow}:J{nextRow}"].Merge = true;
                        ws.Cells[$"J{nextRow}:J{nextRow}"].Value = x.Start.ToString("dd/MM/yyyy HH:mm:ss");
                        ws.Cells[$"J{nextRow}:J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"K{nextRow}:K{nextRow}"].Merge = true;
                        ws.Cells[$"K{nextRow}:K{nextRow}"].Value = x.End.ToString("dd/MM/yyyy HH:mm:ss");
                        ws.Cells[$"K{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        nextRow++;
                    }
                }

                ws.Column(1).Width = 15;
                ws.Column(2).Width = 15;
                ws.Column(3).Width = 10;
                ws.Column(4).Width = 10;
                ws.Column(5).Width = 10;
                ws.Column(6).Width = 10;
                ws.Column(7).Width = 10;
                ws.Column(8).Width = 10;
                ws.Column(9).Width = 10;
                ws.Column(10).Width = 20;
                ws.Column(11).Width = 20;
            }
            #endregion

            #region consolidated
            {
                var ws = package.Workbook.Worksheets.Add("Consolidado de Asistencia");

                var nextRow = 3;

                ws.Cells[$"A{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:K{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:K{nextRow}"].Value = "REPORTE CONSOLIDADO DE ASISTENCIA A VIDEOCONFERENCIA";
                ws.Cells[$"A{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                nextRow += 3;

                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "PERIODO ACADÉMICO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = result.term;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "PROFESOR";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = result.teacher;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "VIDEOCONFERENCIA";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{result.name}";
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "INICIO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClassDetail.Start.ToString("dddd, dd MMMM yyyy - HH:mm:ss");
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "FIN";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClass.End == new DateTime() ? "--" : virtualClassDetail.End.ToString("dddd, dd MMMM yyyy - HH:mm:ss");
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "DURACIÓN";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClass.End == new DateTime() ? "--" : virtualClassDetail.End.Subtract(virtualClassDetail.Start).ToString(@"hh\:mm\:ss");
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "SECCIÓN";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = result.section;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "CURSO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = result.course;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "FACULTAD / CARRERA";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Value = result.faculty;
                ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow += 2;

                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "CORREO";
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"C{nextRow}:G{nextRow}"].Value = "USUARIO";
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"H{nextRow}:I{nextRow}"].Value = "TIEMPO";
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"J{nextRow}:K{nextRow}"].Merge = true;
                ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"J{nextRow}:K{nextRow}"].Value = "PORCENTAJE";
                ws.Cells[$"J{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                nextRow++;

                if (virtualClass.Integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX ||
                    virtualClass.Integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM ||
                    virtualClass.Integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.TEAMS)
                {
                    var participants = report.Participants;

                    var consolidated = participants.GroupBy(x => $"{x.Email}-{x.Name}").ToList();

                    for (var i = 0; i < consolidated.Count; i++)
                    {
                        var x = consolidated[i].OrderBy(x => x.Start).ToList();
                        var times = x.Select(y => new
                        {
                            end = y.End,
                            start = y.Start
                        }).OrderBy(y => y.start).ToList();

                        var datesStart = new List<DateTime>();
                        var datesEnd = new List<DateTime>();

                        for (var j = 0; j < x.Count(); j++)
                        {
                            var date = x.ElementAt(j);
                            if (date.Start < report.Start)
                                date.Start = report.Start;
                            if (date.End > report.End)
                                date.End = report.End;

                            var collission = false;

                            for (var k = 0; k < datesStart.Count(); k++)
                            {
                                if (date.Start >= datesStart[k] && date.End <= datesEnd[k])
                                {
                                    collission = true;
                                }
                                if (date.Start >= datesStart[k] && date.End >= datesEnd[k])
                                {
                                    collission = true;
                                    datesEnd[k] = date.End;
                                }
                            }

                            if (!collission)
                            {
                                datesStart.Add(date.Start);
                                datesEnd.Add(date.End);
                            }
                        }

                        var times2 = new List<TimeSpan>();

                        for (var j = 0; j < datesStart.Count(); j++)
                        {
                            times2.Add(datesEnd[j].Subtract(datesStart[j]));
                        }

                        var time = new TimeSpan();

                        for (var j = 0; j < times2.Count; j++)
                        {
                            time = time.Add(times2[j]);
                        }

                        ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Value = x.First().Email;
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Value = x.First().Name;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Value = time.ToString(@"hh\:mm\:ss");
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"J{nextRow}:K{nextRow}"].Merge = true;
                        ws.Cells[$"J{nextRow}:K{nextRow}"].Value = (time.TotalSeconds / virtualClassDetail.Duration).ToString("00.00%");
                        ws.Cells[$"J{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        nextRow++;
                    }
                }
                if (virtualClass.Integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.BBB)
                {
                    var participants = await _context.VirtualClassLogs.Where(x => x.VirtualClassId == id).OrderBy(x => x.Name).Select(x => new
                    {
                        Name = x.Name,
                        time = x.Duration,
                        start = x.Start,
                        end = x.End
                    }).ToListAsync();

                    for (var i = 0; i < participants.Count; i++)
                    {
                        var x = participants[i];

                        ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "";
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Value = x.Name;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Value = x.time.ToString(@"hh\:mm\:ss");
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        ws.Cells[$"J{nextRow}:K{nextRow}"].Merge = true;
                        ws.Cells[$"J{nextRow}:K{nextRow}"].Value = (x.time.TotalSeconds / virtualClassDetail.Duration).ToString("00.00%");
                        ws.Cells[$"J{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        nextRow++;
                    }
                }

                ws.Column(1).Width = 15;
                ws.Column(2).Width = 15;
                ws.Column(3).Width = 10;
                ws.Column(4).Width = 10;
                ws.Column(5).Width = 10;
                ws.Column(6).Width = 10;
                ws.Column(7).Width = 10;
                ws.Column(8).Width = 10;
                ws.Column(9).Width = 10;
                ws.Column(10).Width = 20;
                ws.Column(11).Width = 20;
            }

            #endregion

            using (var pack = package)
            {
                reportBytes = pack.GetAsByteArray();
            }

            return File(reportBytes, XlsxContentType, "Relación de Asistencia.xlsx");
        }

        [HttpGet("Videoconference")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
        public async Task<IActionResult> Videoconference()
        {
            var careers = await _context.Careers.AsNoTracking().OrderBy(x => x.Name).Select(x => new CareerViewModel
            {
                Id = x.Id,
                Name = x.Name
            }).ToListAsync();
            return View(careers);
        }

        [HttpGet("VideoconferencesReport")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
        public async Task<IActionResult> VideoconferencesReport(Guid sectionId)
        {
            var now = DateTime.UtcNow;

            var virtualClasses = await _context.VirtualClass.Where(x => x.Content.SectionId == sectionId && x.Integration != Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.NONE && x.End < now).OrderBy(x => x.Start).Select(x => new
            {
                id = x.Id,
                identifier = x.Identifier,
                integration = x.Integration,
                section = x.Content.Section.Code,
                course = $"{x.Content.Section.CourseTerm.Course.Code} {x.Content.Section.CourseTerm.Course.Name}",
                career = x.Content.Section.CourseTerm.Course.Career.Name.Trim(),
                faculty = x.Content.Section.CourseTerm.Course.Career.Faculty.Name.Trim(),
                term = x.Content.Section.CourseTerm.Term.Name,
                name = x.Name,
                credentials = x.VirtualClassCredential,
                teacher = x.VirtualClassCredential.Teacher.User.FullName,
                userId = x.UserId,
                start = x.Start
            }).ToListAsync();

            byte[] reportBytes;
            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            var package = new ExcelPackage();

            for (var z = 0; z < virtualClasses.Count; z++)
            {
                var virtualClass = virtualClasses[z];
                var credential = virtualClass.credentials;

                var report = new VirtualClassReport();

                VirtualClassDetail virtualClassDetail;

                if (virtualClass.integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX)
                {
                    var config = new WebExCredential()
                    {
                        Password = credential.Password,
                        WebExId = credential.Email
                    };

                    report = await _webexService.GetAttendeeHistory(config, virtualClass.identifier);

                    if (report == null)
                    {
                        virtualClassDetail = new VirtualClassDetail()
                        {
                            End = new DateTime(),
                            Start = new DateTime()
                        };
                    }
                    else
                    {
                        virtualClassDetail = new VirtualClassDetail()
                        {
                            End = report.End,
                            Start = report.Start
                        };
                    }

                    virtualClassDetail.Duration = (int)virtualClassDetail.End.Subtract(virtualClassDetail.Start).TotalSeconds;
                }
                else if (virtualClass.integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM)
                {
                    report = await _zoomService.GetReport(virtualClass.identifier, virtualClass.userId, virtualClass.start);

                    if (report == null)
                    {
                        virtualClassDetail = new VirtualClassDetail()
                        {
                            End = new DateTime(),
                            Start = new DateTime()
                        };
                    }
                    else
                    {
                        virtualClassDetail = new VirtualClassDetail()
                        {
                            End = report.End,
                            Start = report.Start
                        };
                    }

                    virtualClassDetail.Duration = (int)virtualClassDetail.End.Subtract(virtualClassDetail.Start).TotalSeconds;
                }
                else if (virtualClass.integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.BBB)
                {
                    virtualClassDetail = new VirtualClassDetail()
                    {
                        End = await _context.VirtualClassLogs.Where(x => x.VirtualClassId == virtualClass.id).OrderByDescending(x => x.End).Select(x => x.End).FirstOrDefaultAsync(),
                        Start = await _context.VirtualClassLogs.Where(x => x.VirtualClassId == virtualClass.id).OrderBy(x => x.Start).Select(x => x.Start).FirstOrDefaultAsync()
                    };

                    virtualClassDetail.Duration = (int)virtualClassDetail.End.Subtract(virtualClassDetail.Start).TotalSeconds;
                }
                else if (virtualClass.integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.MEET)
                {
                    return Ok("Integración con Google Meet");
                }
                else if (virtualClass.integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.TEAMS)
                {
                    report = await _teamService.GetReport(credential.Email, credential.Password, virtualClass.identifier);

                    if (report == null)
                    {
                        virtualClassDetail = new VirtualClassDetail()
                        {
                            End = new DateTime(),
                            Start = new DateTime()
                        };
                    }
                    else
                    {
                        virtualClassDetail = new VirtualClassDetail()
                        {
                            End = report.End,
                            Start = report.Start
                        };
                    }

                    virtualClassDetail.Duration = (int)virtualClassDetail.End.Subtract(virtualClassDetail.Start).TotalSeconds;
                }
                else
                {
                    return BadRequest("Conferencia no integrada");
                }

                var startTime = virtualClassDetail.Start == new DateTime() ? "Clase no iniciada" : virtualClassDetail.Start.ToString("dddd, dd MMMM yyyy - HH:mm:ss");
                var endTime = virtualClassDetail.Start == new DateTime() ? "Clase no iniciada" : virtualClassDetail.End.ToString("dddd, dd MMMM yyyy - HH:mm:ss");

                #region detailed
                {
                    var ws = package.Workbook.Worksheets.Add($"Detalle {virtualClass.identifier}");

                    var nextRow = 3;

                    ws.Cells[$"A{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Value = "REPORTE DETALLADO DE ASISTENCIA A VIDEOCONFERENCIA";
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    nextRow += 3;

                    ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "PERIODO ACADÉMICO";
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClass.term;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    nextRow++;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "PROFESOR";
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClass.teacher;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    nextRow++;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "VIDEOCONFERENCIA";
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClass.name;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    nextRow++;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "INICIO";
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Value = startTime;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    nextRow++;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "FIN";
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Value = endTime;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    nextRow++;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "DURACIÓN";
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClassDetail.End.Subtract(virtualClassDetail.Start).ToString(@"hh\:mm\:ss");
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    nextRow++;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "SECCIÓN";
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClass.section;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    nextRow++;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "CURSO";
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClass.course;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    nextRow++;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "FACULTAD / ESCUELA";
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{virtualClass.faculty}/{virtualClass.career}";
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    nextRow += 2;

                    ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "CORREO";
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    ws.Cells[$"C{nextRow}:G{nextRow}"].Value = "USUARIO";
                    ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                    ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    ws.Cells[$"H{nextRow}:I{nextRow}"].Value = "DURACIÓN";
                    ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[$"J{nextRow}:J{nextRow}"].Merge = true;
                    ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    ws.Cells[$"J{nextRow}:J{nextRow}"].Value = "INICIO";
                    ws.Cells[$"J{nextRow}:J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[$"K{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    ws.Cells[$"K{nextRow}:K{nextRow}"].Value = "FIN";
                    ws.Cells[$"K{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    nextRow++;

                    if (virtualClass.integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX ||
                        virtualClass.integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM ||
                        virtualClass.integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.TEAMS)
                    {
                        try
                        {
                            var participants = report.Participants;

                            for (var i = 0; i < participants.Count; i++)
                            {
                                var x = participants[i];
                                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = x.Email;
                                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                                ws.Cells[$"C{nextRow}:G{nextRow}"].Value = x.Name;
                                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                                ws.Cells[$"H{nextRow}:I{nextRow}"].Value = x.Duration.ToString(@"hh\:mm\:ss");
                                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                ws.Cells[$"J{nextRow}:J{nextRow}"].Merge = true;
                                ws.Cells[$"J{nextRow}:J{nextRow}"].Value = x.Start.ToString("dd/MM/yyyy HH:mm:ss");
                                ws.Cells[$"J{nextRow}:J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                ws.Cells[$"K{nextRow}:K{nextRow}"].Merge = true;
                                ws.Cells[$"K{nextRow}:K{nextRow}"].Value = x.End.ToString("dd/MM/yyyy HH:mm:ss");
                                ws.Cells[$"K{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                nextRow++;
                            }
                        }
                        catch (Exception ex)
                        {
                            LogMessage(ex);
                        }
                    }
                    if (virtualClass.integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.BBB)
                    {
                        var participants = await _context.VirtualClassLogs.Where(x => x.VirtualClassId == virtualClass.id).OrderBy(x => x.Name).Select(x => new
                        {
                            Name = x.Name,
                            Duration = x.Duration,
                            Start = x.Start,
                            End = x.End
                        }).ToListAsync();

                        for (var i = 0; i < participants.Count; i++)
                        {
                            var x = participants[i];
                            ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                            ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "";
                            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Value = x.Name;
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Value = x.Duration.ToString(@"hh\:mm\:ss");
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"J{nextRow}:J{nextRow}"].Merge = true;
                            ws.Cells[$"J{nextRow}:J{nextRow}"].Value = x.Start.ToString("dd/MM/yyyy HH:mm:ss");
                            ws.Cells[$"J{nextRow}:J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"J{nextRow}:J{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"K{nextRow}:K{nextRow}"].Merge = true;
                            ws.Cells[$"K{nextRow}:K{nextRow}"].Value = x.End.ToString("dd/MM/yyyy HH:mm:ss");
                            ws.Cells[$"K{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"K{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            nextRow++;
                        }
                    }

                    ws.Column(1).Width = 15;
                    ws.Column(2).Width = 15;
                    ws.Column(3).Width = 10;
                    ws.Column(4).Width = 10;
                    ws.Column(5).Width = 10;
                    ws.Column(6).Width = 10;
                    ws.Column(7).Width = 10;
                    ws.Column(8).Width = 10;
                    ws.Column(9).Width = 10;
                    ws.Column(10).Width = 20;
                    ws.Column(11).Width = 20;
                }
                #endregion*

                #region consolidated
                {
                    var ws = package.Workbook.Worksheets.Add($"Consolidado {virtualClass.identifier}");

                    var nextRow = 3;

                    ws.Cells[$"A{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Value = "REPORTE CONSOLIDADO DE ASISTENCIA A VIDEOCONFERENCIA";
                    ws.Cells[$"A{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    nextRow += 3;

                    ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "PERIODO ACADÉMICO";
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClass.term;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    nextRow++;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "PROFESOR";
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClass.teacher;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    nextRow++;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "VIDEOCONFERENCIA";
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClass.name;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    nextRow++;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "INICIO";
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Value = startTime;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    nextRow++;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "FIN";
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Value = endTime;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    nextRow++;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "DURACIÓN";
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClassDetail.End.Subtract(virtualClassDetail.Start).ToString(@"hh\:mm\:ss");
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    nextRow++;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "SECCIÓN";
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClass.section;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    nextRow++;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "CURSO";
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Value = virtualClass.course;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    nextRow++;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "FACULTAD / CARRERA";
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Value = $"{virtualClass.faculty}/{virtualClass.career}";
                    ws.Cells[$"C{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    nextRow += 2;

                    ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "CORREO";
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    ws.Cells[$"C{nextRow}:G{nextRow}"].Value = "USUARIO";
                    ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                    ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    ws.Cells[$"H{nextRow}:I{nextRow}"].Value = "TIEMPO";
                    ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[$"J{nextRow}:K{nextRow}"].Merge = true;
                    ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Font.Bold = true;
                    ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    ws.Cells[$"J{nextRow}:K{nextRow}"].Value = "PORCENTAJE";
                    ws.Cells[$"J{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    nextRow++;

                    if (virtualClass.integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX ||
                        virtualClass.integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM ||
                        virtualClass.integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.TEAMS)
                    {
                        try
                        {
                            var participants = report.Participants;

                            var consolidated = participants.GroupBy(x => x.Email).ToList();

                            for (var i = 0; i < consolidated.Count; i++)
                            {
                                var x = consolidated[i].OrderBy(x => x.Start).ToList();
                                var times = x.Select(y => new
                                {
                                    end = y.End,
                                    start = y.Start
                                }).OrderBy(y => y.start).ToList();

                                var datesStart = new List<DateTime>();
                                var datesEnd = new List<DateTime>();

                                for (var j = 0; j < x.Count(); j++)
                                {
                                    var date = x.ElementAt(j);
                                    if (date.Start < report.Start)
                                        date.Start = report.Start;
                                    if (date.End > report.End)
                                        date.End = report.End;

                                    var collission = false;

                                    for (var k = 0; k < datesStart.Count(); k++)
                                    {
                                        if (date.Start >= datesStart[k] && date.End <= datesEnd[k])
                                        {
                                            collission = true;
                                        }
                                        if (date.Start >= datesStart[k] && date.End >= datesEnd[k])
                                        {
                                            collission = true;
                                            datesEnd[k] = date.End;
                                        }
                                    }

                                    if (!collission)
                                    {
                                        datesStart.Add(date.Start);
                                        datesEnd.Add(date.End);
                                    }
                                }

                                var times2 = new List<TimeSpan>();

                                for (var j = 0; j < datesStart.Count(); j++)
                                {
                                    times2.Add(datesEnd[j].Subtract(datesStart[j]));
                                }

                                var time = new TimeSpan();

                                for (var j = 0; j < times2.Count; j++)
                                {
                                    time = time.Add(times2[j]);
                                }

                                ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                                ws.Cells[$"A{nextRow}:B{nextRow}"].Value = x.First().Email;
                                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                                ws.Cells[$"C{nextRow}:G{nextRow}"].Value = x.First().Name;
                                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                                ws.Cells[$"H{nextRow}:I{nextRow}"].Value = time.ToString(@"hh\:mm\:ss");
                                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                ws.Cells[$"J{nextRow}:K{nextRow}"].Merge = true;
                                ws.Cells[$"J{nextRow}:K{nextRow}"].Value = (time.TotalSeconds / virtualClassDetail.Duration).ToString("00.00%");
                                ws.Cells[$"J{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                nextRow++;
                            }
                        }
                        catch (Exception ex)
                        {
                            LogMessage(ex);
                        }
                    }
                    if (virtualClass.integration == AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.BBB)
                    {
                        var participants = await _context.VirtualClassLogs.Where(x => x.VirtualClassId == virtualClass.id).OrderBy(x => x.Name).Select(x => new
                        {
                            Name = x.Name,
                            time = x.Duration,
                            start = x.Start,
                            end = x.End
                        }).ToListAsync();

                        for (var i = 0; i < participants.Count; i++)
                        {
                            var x = participants[i];

                            ws.Cells[$"A{nextRow}:B{nextRow}"].Merge = true;
                            ws.Cells[$"A{nextRow}:B{nextRow}"].Value = "";
                            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"A{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Merge = true;
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Value = x.Name;
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"C{nextRow}:G{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Merge = true;
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Value = x.time.ToString(@"hh\:mm\:ss");
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"H{nextRow}:I{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"J{nextRow}:K{nextRow}"].Merge = true;
                            ws.Cells[$"J{nextRow}:K{nextRow}"].Value = (x.time.TotalSeconds / virtualClassDetail.Duration).ToString("00.00%");
                            ws.Cells[$"J{nextRow}:K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"J{nextRow}:K{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            nextRow++;
                        }
                    }

                    ws.Column(1).Width = 15;
                    ws.Column(2).Width = 15;
                    ws.Column(3).Width = 10;
                    ws.Column(4).Width = 10;
                    ws.Column(5).Width = 10;
                    ws.Column(6).Width = 10;
                    ws.Column(7).Width = 10;
                    ws.Column(8).Width = 10;
                    ws.Column(9).Width = 10;
                    ws.Column(10).Width = 20;
                    ws.Column(11).Width = 20;
                }

                #endregion
            }

            using (var pack = package)
            {
                reportBytes = pack.GetAsByteArray();
            }

            return File(reportBytes, contentType, "Relación de Asistencia.xlsx");
        }

        #region teacher
        [HttpGet("")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_TEACHER_MANAGER_SUPERVISOR)]
        public async Task<ActionResult> Index(Guid s)
        {
            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            return View();
        }


        [HttpGet("list")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_TEACHER_MANAGER_SUPERVISOR)]
        public async Task<IActionResult> GetReportActivities(Guid s, int type, Guid? unitId, int status, string name)
        {
            var parameters = _dataTablesService.GetSentParameters();

            #region query

            var queryExams = _context.VExams.AsNoTracking().Where(x => x.Content.SectionId == s);
            var queryForums = _context.VForums.AsNoTracking().Where(x => x.Content.SectionId == s);
            var queryHomeworks = _context.Homeworks.AsNoTracking().Where(x => x.Content.SectionId == s);

            var students = await _context.StudentSections.AsNoTracking().Where(x => x.SectionId == s && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Select(x => x.Student.UserId).ToListAsync();

            #endregion

            #region filter

            var recordsTotal = await queryExams.CountAsync() + await queryForums.CountAsync() + await queryHomeworks.CountAsync();

            if (!string.IsNullOrEmpty(name))
            {
                queryExams = queryExams.Where(x => x.Title.ToUpper().Contains(name.ToUpper()));
                queryForums = queryForums.Where(x => x.Name.ToUpper().Contains(name.ToUpper()));
                queryHomeworks = queryHomeworks.Where(x => x.Title.ToUpper().Contains(name.ToUpper()));
            }

            if (unitId.HasValue)
            {
                queryExams = queryExams.Where(x => x.Content.CourseUnitId == unitId);
                queryForums = queryForums.Where(x => x.Content.CourseUnitId == unitId);
                queryHomeworks = queryHomeworks.Where(x => x.Content.CourseUnitId == unitId);
            }

            if (status != 0)
            {
                var now = DateTime.UtcNow;

                queryExams = queryExams.Where(x => x.DateEnd <= now);
                queryForums = queryForums.Where(x => x.DateEnd <= now);
                queryHomeworks = queryHomeworks.Where(x => x.DateEnd <= now);
            }

            if (type != 0)
            {
                switch (type)
                {
                    case 1:
                        queryForums = queryForums.Take(0);
                        queryHomeworks = queryHomeworks.Take(0);
                        break;
                    case 2:
                        queryExams = queryExams.Take(0);
                        queryForums = queryForums.Take(0);
                        break;
                    case 3:
                        queryExams = queryExams.Take(0);
                        queryHomeworks = queryHomeworks.Take(0);
                        break;
                }
            }

            #endregion

            #region activities

            var exams = await queryExams.Select(x => new ActivityReportViewModel
            {
                Src = $"/images/layout/icons/themes/{GeneralHelpers.GetTheme()}/sidebar/icon-evaluaciones",
                Id = x.Id,
                Name = x.Title,
                Unit = x.Content.CourseUnit.Name,
                Date = x.DateBegin,
                UnitIndex = x.Content.CourseUnit.Number,
                Start = x.DateBegin.ToDefaultTimeZone().ToString("dd/MM/y HH:mm"),
                End = x.DateEnd.ToString("dd/MM/y HH:mm")
            }).ToListAsync();

            var homeworks = await queryHomeworks.Select(x => new ActivityReportViewModel
            {
                Src = $"/images/layout/icons/themes/{GeneralHelpers.GetTheme()}/sidebar/icon-tareas",
                Id = x.Id,
                Name = x.Title,
                Unit = x.Content.CourseUnit.Name,
                Date = x.DateBegin,
                UnitIndex = x.Content.CourseUnit.Number,
                Start = x.DateBegin.ToDefaultTimeZone().ToString("dd/MM/y HH:mm"),
                End = x.DateEnd.ToString("dd/MM/y HH:mm")
            }).ToListAsync();

            var forums = await queryForums.Select(x => new ActivityReportViewModel
            {
                Src = $"/images/layout/icons/themes/{GeneralHelpers.GetTheme()}/sidebar/icon-foro",
                Id = x.Id,
                Name = x.Name,
                Unit = x.Content.CourseUnit.Name,
                Date = x.DateBegin,
                UnitIndex = x.Content.CourseUnit.Number,
                Start = x.DateBegin.ToDefaultTimeZone().ToString("dd/MM/y HH:mm"),
                End = x.DateEnd.ToString("dd/MM/y HH:mm")
            }).ToListAsync();

            var recordsFiltered = exams.Count + homeworks.Count + forums.Count;

            #endregion

            #region studentActivities

            var examResolutions = await _context.ExamResolutions.Where(x => x.State != "DE" && x.ExamStudent.VExam.Content.SectionId == s).Select(x => new
            {
                score = (int)Math.Round(x.PointsBase20, 0),
                studentId = x.ExamStudent.StudentId,
                examId = x.ExamStudent.VExamId
            }).ToListAsync();

            var forumChildren = await _context.VForumChildren.Where(x => x.Rated && x.VForum.Content.SectionId == s).Select(x => new
            {
                score = (int)Math.Round(x.Score, 0),
                studentId = x.StudentId,
                forumId = x.VForumId,
                mode = x.VForum.QualificationMode
            }).ToListAsync();

            var homeworkStudents = await _context.HomeworkStudents.Where(x => x.Score.HasValue && x.Homework.Content.SectionId == s).Select(x => new
            {
                score = (int)Math.Round(x.Score.Value, 0),
                studentId = x.StudentId,
                homeworkId = x.HomeworkId
            }).ToListAsync();

            forumChildren = forumChildren.Where(x => students.Any(y => y == x.studentId)).ToList();
            examResolutions = examResolutions.Where(x => students.Any(y => y == x.studentId)).ToList();
            homeworkStudents = homeworkStudents.Where(x => students.Any(y => y == x.studentId)).ToList();

            var groupedExamResolutions = examResolutions.GroupBy(x => x.examId).Select(x => new
            {
                examId = x.Key,
                students = x.GroupBy(y => y.studentId).Select(y => new
                {
                    studentId = y.Key,
                    scores = y.Select(z => z.score).OrderByDescending(z => z).ToList()
                }).ToList()
            }).ToList();

            var groupedHomeworkStudents = homeworkStudents.GroupBy(x => x.homeworkId).Select(x => new
            {
                homeworkId = x.Key,
                students = x.GroupBy(y => y.studentId).Select(y => new
                {
                    studentId = y.Key,
                    scores = y.Select(z => z.score).OrderByDescending(z => z).ToList()
                }).ToList()
            }).ToList();

            var groupedforumChildren = forumChildren.GroupBy(x => x.forumId).Select(x => new
            {
                forumId = x.Key,
                mode = x.First().mode,
                students = x.GroupBy(y => y.studentId).Select(y => new
                {
                    studentId = y.Key,
                    scores = y.Select(z => z.score).OrderByDescending(z => z).ToList()
                }).ToList()
            }).ToList();

            #endregion

            var examsWithData = exams.Select(x => new
            {
                Src = x.Src,
                Id = x.Id,
                Name = x.Name,
                Unit = x.Unit,
                Date = x.Date,
                UnitIndex = x.UnitIndex,
                Start = x.Start,
                End = x.End,
                Data = groupedExamResolutions.Where(y => y.examId == x.Id).FirstOrDefault()
            });

            var homeworksWithData = homeworks.Select(x => new
            {
                Src = x.Src,
                Id = x.Id,
                Name = x.Name,
                Unit = x.Unit,
                Date = x.Date,
                UnitIndex = x.UnitIndex,
                Start = x.Start,
                End = x.End,
                Data = groupedHomeworkStudents.Where(y => y.homeworkId == x.Id).FirstOrDefault()
            });

            var forumsWithData = forums.Select(x => new
            {
                Src = x.Src,
                Id = x.Id,
                Name = x.Name,
                Unit = x.Unit,
                Date = x.Date,
                UnitIndex = x.UnitIndex,
                Start = x.Start,
                End = x.End,
                Data = groupedforumChildren.Where(y => y.forumId == x.Id).FirstOrDefault()
            });

            var examsWithData2 = examsWithData.Select(x => new ActivityReportViewModel
            {
                Src = x.Src,
                Id = x.Id,
                Name = x.Name,
                Unit = x.Unit,
                Date = x.Date,
                UnitIndex = x.UnitIndex,
                Start = x.Start,
                End = x.End,

                Max = x.Data?.students.Select(y => y.scores.First()).OrderByDescending(y => y).FirstOrDefault(),
                Min = x.Data?.students.Select(y => y.scores.First()).OrderBy(y => y).FirstOrDefault(),
                Appr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 11).Count(),
                Nappr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y < 11).Count(),
                Nr = x.Data == null ? students.Count : students.Count - x.Data.students.Count(),
                Avg = (x.Data == null || x.Data.students.Count == 0) ? "-" : x.Data.students.Select(y => y.scores.First()).Average().ToString("0.0")
            });

            var homeworksWithData2 = homeworksWithData.Select(x => new ActivityReportViewModel
            {
                Src = x.Src,
                Id = x.Id,
                Name = x.Name,
                Unit = x.Unit,
                Date = x.Date,
                UnitIndex = x.UnitIndex,
                Start = x.Start,
                End = x.End,

                Max = x.Data?.students.Select(y => y.scores.First()).OrderByDescending(y => y).FirstOrDefault(),
                Min = x.Data?.students.Select(y => y.scores.First()).OrderBy(y => y).FirstOrDefault(),
                Appr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 11).Count(),
                Nappr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y < 11).Count(),
                Nr = x.Data == null ? students.Count : students.Count - x.Data.students.Count(),
                Avg = (x.Data == null || x.Data.students.Count == 0) ? "-" : x.Data.students.Select(y => y.scores.First()).Average().ToString("0.0")
            });

            var forumsWithData2 = forumsWithData.Select(x => new ActivityReportViewModel
            {
                Src = x.Src,
                Id = x.Id,
                Name = x.Name,
                Unit = x.Unit,
                Date = x.Date,
                UnitIndex = x.UnitIndex,
                Start = x.Start,
                End = x.End,

                Max = x.Data?.students.Select(y => y.scores.First()).OrderByDescending(y => y).FirstOrDefault(),
                Min = x.Data?.students.Select(y => y.scores.First()).OrderBy(y => y).FirstOrDefault(),
                Appr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 11).Count(),
                Nappr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y < 11).Count(),
                Nr = x.Data == null ? students.Count : students.Count - x.Data.students.Count(),
                Avg = (x.Data == null || x.Data.students.Count == 0) ? "-" : x.Data.students.Select(y => y.scores.First()).Average().ToString("0.0")
            });

            var data = examsWithData2.Union(homeworksWithData2).Union(forumsWithData2).OrderBy(x => x.UnitIndex).ThenBy(x => x.Date).Skip(parameters.PagingFirstRecord).Take(parameters.RecordsPerDraw).Select(x => new
            {
                id = x.Id,
                end = x.End,
                name = x.Name,
                start = x.Start,
                max = x.Max == null ? "-" : x.Max.Value.ToString(),
                min = x.Min == null ? "-" : x.Min.Value.ToString(),
                avg = x.Avg,
                src = x.Src,
                unit = x.Unit,
                nr = students.Count() == 0 ? "-" : students.Count() == x.Nr ? $"{x.Nr} (100%)" : $"{x.Nr} ({(100.0 * x.Nr / students.Count()).ToString("0.0")}%)",
                appr = students.Count() == 0 ? "-" : students.Count() == x.Nr ? $"{x.Appr} (100%)" : $"{x.Appr} ({(100.0 * x.Appr / students.Count()).ToString("0.0")}%)",
                nappr = students.Count() == 0 ? "-" : students.Count() == x.Nr ? $"{x.Nappr} (100%)" : $"{x.Nappr} ({(100.0 * x.Nappr / students.Count()).ToString("0.0")}%)"
            }).ToList();

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }


        [HttpGet("list/download")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_TEACHER_MANAGER_SUPERVISOR)]
        public async Task<IActionResult> DownloadListReport(Guid s, int type, Guid? u, int status, string name)
        {
            #region query

            var queryExams = _context.VExams.AsNoTracking().Where(x => x.Content.SectionId == s);
            var queryForums = _context.VForums.AsNoTracking().Where(x => x.Content.SectionId == s);
            var queryHomeworks = _context.Homeworks.AsNoTracking().Where(x => x.Content.SectionId == s);

            var students = await _context.StudentSections.AsNoTracking().Where(x => x.SectionId == s && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Select(x => x.Student.UserId).ToListAsync();

            #endregion

            #region filter

            var recordsTotal = await queryExams.CountAsync() + await queryForums.CountAsync() + await queryHomeworks.CountAsync();

            if (!string.IsNullOrEmpty(name))
            {
                queryExams = queryExams.Where(x => x.Title.ToUpper().Contains(name.ToUpper()));
                queryForums = queryForums.Where(x => x.Name.ToUpper().Contains(name.ToUpper()));
                queryHomeworks = queryHomeworks.Where(x => x.Title.ToUpper().Contains(name.ToUpper()));
            }

            if (u.HasValue)
            {
                queryExams = queryExams.Where(x => x.Content.CourseUnitId == u);
                queryForums = queryForums.Where(x => x.Content.CourseUnitId == u);
                queryHomeworks = queryHomeworks.Where(x => x.Content.CourseUnitId == u);
            }

            if (status != 0)
            {
                var now = DateTime.UtcNow;

                queryExams = queryExams.Where(x => x.DateEnd <= now);
                queryForums = queryForums.Where(x => x.DateEnd <= now);
                queryHomeworks = queryHomeworks.Where(x => x.DateEnd <= now);
            }

            if (type != 0)
            {
                switch (type)
                {
                    case 1:
                        queryForums = queryForums.Take(0);
                        queryHomeworks = queryHomeworks.Take(0);
                        break;
                    case 2:
                        queryExams = queryExams.Take(0);
                        queryForums = queryForums.Take(0);
                        break;
                    case 3:
                        queryExams = queryExams.Take(0);
                        queryHomeworks = queryHomeworks.Take(0);
                        break;
                }
            }

            #endregion

            #region activities

            var exams = await queryExams.Select(x => new ActivityReportViewModel
            {
                Id = x.Id,
                Name = x.Title,
                Unit = x.Content.CourseUnit.Name,
                Date = x.DateBegin,
                UnitIndex = x.Content.CourseUnit.Number,
                Start = x.DateBegin.ToDefaultTimeZone().ToString("dd/MM/y HH:mm"),
                End = x.DateEnd.ToDefaultTimeZone().ToString("dd/MM/y HH:mm")
            }).ToListAsync();

            var homeworks = await queryHomeworks.Select(x => new ActivityReportViewModel
            {
                Id = x.Id,
                Name = x.Title,
                Unit = x.Content.CourseUnit.Name,
                Date = x.DateBegin,
                UnitIndex = x.Content.CourseUnit.Number,
                Start = x.DateBegin.ToDefaultTimeZone().ToString("dd/MM/y HH:mm"),
                End = x.DateEnd.ToDefaultTimeZone().ToString("dd/MM/y HH:mm")
            }).ToListAsync();

            var forums = await queryForums.Select(x => new ActivityReportViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Unit = x.Content.CourseUnit.Name,
                Date = x.DateBegin,
                UnitIndex = x.Content.CourseUnit.Number,
                Start = x.DateBegin.ToDefaultTimeZone().ToString("dd/MM/y HH:mm"),
                End = x.DateEnd.ToDefaultTimeZone().ToString("dd/MM/y HH:mm")
            }).ToListAsync();

            var recordsFiltered = exams.Count + homeworks.Count + forums.Count;

            #endregion

            #region studentActivities

            var examResolutions = await _context.ExamResolutions.Where(x => x.State != "DE" && x.ExamStudent.VExam.Content.SectionId == s).Select(x => new
            {
                score = (int)Math.Round(x.PointsBase20, 0),
                studentId = x.ExamStudent.StudentId,
                examId = x.ExamStudent.VExamId
            }).ToListAsync();

            var forumChildren = await _context.VForumChildren.Where(x => x.Rated && x.VForum.Content.SectionId == s).Select(x => new
            {
                score = (int)Math.Round(x.Score, 0),
                studentId = x.StudentId,
                forumId = x.VForumId,
                mode = x.VForum.QualificationMode
            }).ToListAsync();

            var homeworkStudents = await _context.HomeworkStudents.Where(x => x.Score.HasValue && x.Homework.Content.SectionId == s).Select(x => new
            {
                score = (int)Math.Round(x.Score.Value, 0),
                studentId = x.StudentId,
                homeworkId = x.HomeworkId
            }).ToListAsync();

            forumChildren = forumChildren.Where(x => students.Any(y => y == x.studentId)).ToList();
            examResolutions = examResolutions.Where(x => students.Any(y => y == x.studentId)).ToList();
            homeworkStudents = homeworkStudents.Where(x => students.Any(y => y == x.studentId)).ToList();

            var groupedExamResolutions = examResolutions.GroupBy(x => x.examId).Select(x => new
            {
                examId = x.Key,
                students = x.GroupBy(y => y.studentId).Select(y => new
                {
                    studentId = y.Key,
                    scores = y.Select(z => z.score).OrderByDescending(z => z).ToList()
                }).ToList()
            }).ToList();

            var groupedHomeworkStudents = homeworkStudents.GroupBy(x => x.homeworkId).Select(x => new
            {
                homeworkId = x.Key,
                students = x.GroupBy(y => y.studentId).Select(y => new
                {
                    studentId = y.Key,
                    scores = y.Select(z => z.score).OrderByDescending(z => z).ToList()
                }).ToList()
            }).ToList();

            var groupedforumChildren = forumChildren.GroupBy(x => x.forumId).Select(x => new
            {
                forumId = x.Key,
                mode = x.First().mode,
                students = x.GroupBy(y => y.studentId).Select(y => new
                {
                    studentId = y.Key,
                    scores = y.Select(z => z.score).OrderByDescending(z => z).ToList()
                }).ToList()
            }).ToList();

            #endregion

            var examsWithData = exams.Select(x => new
            {
                Id = x.Id,
                Name = x.Name,
                Unit = x.Unit,
                Date = x.Date,
                UnitIndex = x.UnitIndex,
                Start = x.Start,
                End = x.End,
                Data = groupedExamResolutions.Where(y => y.examId == x.Id).FirstOrDefault()
            });

            var homeworksWithData = homeworks.Select(x => new
            {
                Id = x.Id,
                Name = x.Name,
                Unit = x.Unit,
                Date = x.Date,
                UnitIndex = x.UnitIndex,
                Start = x.Start,
                End = x.End,
                Data = groupedHomeworkStudents.Where(y => y.homeworkId == x.Id).FirstOrDefault()
            });

            var forumsWithData = forums.Select(x => new
            {
                Id = x.Id,
                Name = x.Name,
                Unit = x.Unit,
                Date = x.Date,
                UnitIndex = x.UnitIndex,
                Start = x.Start,
                End = x.End,
                Data = groupedforumChildren.Where(y => y.forumId == x.Id).FirstOrDefault()
            });

            var examsWithData2 = examsWithData.Select(x => new ActivityReportViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Unit = x.Unit,
                Date = x.Date,
                UnitIndex = x.UnitIndex,
                Start = x.Start,
                End = x.End,

                Max = x.Data?.students.Select(y => y.scores.First()).OrderByDescending(y => y).FirstOrDefault(),
                Min = x.Data?.students.Select(y => y.scores.First()).OrderBy(y => y).FirstOrDefault(),
                Appr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 11).Count(),
                Nappr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y < 11).Count(),
                Nr = x.Data == null ? students.Count : students.Count - x.Data.students.Count(),
                Avg = (x.Data == null || x.Data.students.Count == 0) ? "-" : x.Data.students.Select(y => y.scores.First()).Average().ToString("0.0")
            });

            var homeworksWithData2 = homeworksWithData.Select(x => new ActivityReportViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Unit = x.Unit,
                Date = x.Date,
                UnitIndex = x.UnitIndex,
                Start = x.Start,
                End = x.End,

                Max = x.Data?.students.Select(y => y.scores.First()).OrderByDescending(y => y).FirstOrDefault(),
                Min = x.Data?.students.Select(y => y.scores.First()).OrderBy(y => y).FirstOrDefault(),
                Appr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 11).Count(),
                Nappr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y < 11).Count(),
                Nr = x.Data == null ? students.Count : students.Count - x.Data.students.Count(),
                Avg = (x.Data == null || x.Data.students.Count == 0) ? "-" : x.Data.students.Select(y => y.scores.First()).Average().ToString("0.0")
            });

            var forumsWithData2 = forumsWithData.Select(x => new ActivityReportViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Unit = x.Unit,
                Date = x.Date,
                UnitIndex = x.UnitIndex,
                Start = x.Start,
                End = x.End,

                Max = x.Data?.students.Select(y => y.scores.First()).OrderByDescending(y => y).FirstOrDefault(),
                Min = x.Data?.students.Select(y => y.scores.First()).OrderBy(y => y).FirstOrDefault(),
                Appr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 11).Count(),
                Nappr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y < 11).Count(),
                Nr = x.Data == null ? students.Count : students.Count - x.Data.students.Count(),
                Avg = (x.Data == null || x.Data.students.Count == 0) ? "-" : x.Data.students.Select(y => y.scores.First()).Average().ToString("0.0")
            });

            var data = examsWithData2.Union(homeworksWithData2).Union(forumsWithData2).OrderBy(x => x.UnitIndex).ThenBy(x => x.Date).Select(x => new
            {
                id = x.Id,
                end = x.End,
                name = x.Name,
                start = x.Start,
                max = x.Max == null ? "-" : x.Max.Value.ToString(),
                min = x.Min == null ? "-" : x.Min.Value.ToString(),
                avg = x.Avg,
                unit = x.Unit,
                nr = students.Count() == 0 ? "-" : students.Count() == x.Nr ? $"{x.Nr} (100%)" : $"{x.Nr} ({(100.0 * x.Nr / students.Count()).ToString("0.0")}%)",
                appr = students.Count() == 0 ? "-" : students.Count() == x.Nr ? $"{x.Appr} (100%)" : $"{x.Appr} ({(100.0 * x.Appr / students.Count()).ToString("0.0")}%)",
                nappr = students.Count() == 0 ? "-" : students.Count() == x.Nr ? $"{x.Nappr} (100%)" : $"{x.Nappr} ({(100.0 * x.Nappr / students.Count()).ToString("0.0")}%)"
            }).ToList();

            const string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            var package = new ExcelPackage();

            var ws = package.Workbook.Worksheets.Add($"Reporte General");

            var nextRow = 2;
            var columns = 12;

            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 18;
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "REPORTE GENERAL DE ACTIVIDADES";
            nextRow += 2;

            {
                ws.Cells[$"B{nextRow}"].Value = "#";
                ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"C{nextRow}"].Value = "Actividad";
                ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"D{nextRow}"].Value = "Unidad";
                ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"E{nextRow}"].Value = "Inicio";
                ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"F{nextRow}"].Value = "Fin";
                ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"G{nextRow}"].Value = "Nota Max";
                ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"H{nextRow}"].Value = "Nota Min";
                ws.Cells[$"H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"I{nextRow}"].Value = "Nota Prom";
                ws.Cells[$"I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"J{nextRow}"].Value = "Aprobados";
                ws.Cells[$"J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"K{nextRow}"].Value = "Desaprobados";
                ws.Cells[$"K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"L{nextRow}"].Value = "No rindió";
                ws.Cells[$"L{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                nextRow++;

                for (var i = 0; i < data.Count(); i++)
                {
                    var row = data[i];
                    if (row != null)
                    {
                        ws.Cells[$"B{nextRow}"].Value = i + 1;
                        ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"C{nextRow}"].Value = $"{row.name}";
                        ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"D{nextRow}"].Value = $"{row.unit}";
                        ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"E{nextRow}"].Value = $"{row.start}";
                        ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"F{nextRow}"].Value = $"{row.end}";
                        ws.Cells[$"F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"G{nextRow}"].Value = $"{row.max}";
                        ws.Cells[$"G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"H{nextRow}"].Value = $"{row.min}";
                        ws.Cells[$"H{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"I{nextRow}"].Value = $"{row.avg}";
                        ws.Cells[$"I{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"J{nextRow}"].Value = $"{row.appr}";
                        ws.Cells[$"J{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"K{nextRow}"].Value = $"{row.nappr}";
                        ws.Cells[$"K{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"L{nextRow}"].Value = $"{row.nr}";
                        ws.Cells[$"L{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        nextRow++;
                    }
                }

                if (data.Count == 0)
                {
                    ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                    ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "No se encontraron registros";
                }

                nextRow++;
            }

            var modelCells = ws.Cells["B4"];
            var modelRows = data.Count + 4;
            var modelRange = "B4:" + EpPlusExtension.GetWord(columns) + modelRows.ToString();
            var modelTable = ws.Cells[modelRange];

            modelTable.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            modelTable.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;

            if (data.Count == 0)
            {
                for (var i = 1; i <= columns; i++)
                {
                    ws.Column(i).Width = 25;
                }
            }
            else
            {
                ws.Column(1).Width = 5;
                ws.Column(2).Width = 7;
                ws.Column(3).Width = 30;
                ws.Column(4).Width = 15;
                ws.Column(5).Width = 15;
                ws.Column(6).Width = 15;
                ws.Column(7).Width = 12;
                ws.Column(8).Width = 12;
                ws.Column(9).Width = 12;
                ws.Column(10).Width = 15;
                ws.Column(11).Width = 15;
                ws.Column(12).Width = 15;
            }

            using (var range = ws.Cells[4, 2, 4, columns])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(Color.Yellow);
            }
            return File(package.GetAsByteArray(), XlsxContentType, "Reporte General de Actividades.xlsx");
        }

        [HttpGet("notas")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_TEACHER_MANAGER_SUPERVISOR)]
        public async Task<IActionResult> GetGrades(Guid id, Guid s)
        {
            var exam = await _context.VExams.Where(x => x.Id == id).FirstOrDefaultAsync();
            var forum = await _context.VForums.Where(x => x.Id == id).FirstOrDefaultAsync();
            var homework = await _context.Homeworks.Where(x => x.Id == id).FirstOrDefaultAsync();

            var students = await _context.StudentSections.AsNoTracking().Where(x => x.SectionId == s && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Select(x => x.Student.UserId).ToListAsync();

            if (exam != null)
            {
                var data = await _context.ExamResolutions.Where(x => x.State != "DE" && x.ExamStudent.VExamId == id).Select(x => new
                {
                    score = (int)Math.Round(x.PointsBase20, 0),
                    studentId = x.ExamStudent.StudentId
                }).ToListAsync();

                data = data.Where(x => students.Any(y => y == x.studentId)).ToList();

                var grouped = data.GroupBy(x => x.studentId).Select(x => new
                {
                    studentId = x.Key,
                    scores = x.Select(y => y.score).OrderByDescending(y => y).ToList()
                }).ToList();

                return Ok(grouped.Select(x => x.scores.First()).ToList());
            }

            if (forum != null)
            {
                var data = await _context.VForumChildren.Where(x => x.Rated && x.VForumId == id).Select(x => new
                {
                    score = (int)Math.Round(x.Score, 0),
                    studentId = x.StudentId
                }).ToListAsync();

                data = data.Where(x => students.Any(y => y == x.studentId)).ToList();

                var grouped = data.GroupBy(x => x.studentId).Select(x => new
                {
                    studentId = x.Key,
                    scores = x.Select(y => y.score).OrderByDescending(y => y).ToList()
                }).ToList();

                return Ok(grouped.Select(x => x.scores.First()).ToList());
            }

            if (homework != null)
            {
                var data = await _context.HomeworkStudents.Where(x => x.Score.HasValue && x.HomeworkId == id).Select(x => new
                {
                    score = (int)Math.Round(x.Score.Value, 0),
                    studentId = x.StudentId
                }).OrderByDescending(x => x.score).ToListAsync();

                data = data.Where(x => students.Any(y => y == x.studentId)).ToList();

                var grouped = data.GroupBy(x => x.studentId).Select(x => new
                {
                    studentId = x.Key,
                    scores = x.Select(y => y.score).OrderByDescending(y => y).ToList()
                }).ToList();

                return Ok(grouped.Select(x => x.scores.First()).ToList());
            }

            return Ok(new List<int>());
        }

        [HttpGet("reporte-actividades")]
        public async Task<IActionResult> ActivityData(int type, Guid s)
        {
            var students = await _context.StudentSections.AsNoTracking().Where(x => x.SectionId == s && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Select(x => x.Student.UserId).ToListAsync();

            switch (type)
            {
                case 1:

                    var queryExams = _context.VExams.AsNoTracking().Where(x => x.Content.SectionId == s);

                    var exams = await queryExams.Select(x => new
                    {
                        Id = x.Id,
                        Name = x.Title
                    }).ToListAsync();

                    var examResolutions = await _context.ExamResolutions.Where(x => x.State != "DE" && x.ExamStudent.VExam.Content.SectionId == s).Select(x => new
                    {
                        score = (int)Math.Round(x.PointsBase20, 0),
                        studentId = x.ExamStudent.StudentId,
                        examId = x.ExamStudent.VExamId
                    }).ToListAsync();

                    examResolutions = examResolutions.Where(x => students.Any(y => y == x.studentId)).ToList();

                    var groupedExamResolutions = examResolutions.GroupBy(x => x.examId).Select(x => new
                    {
                        examId = x.Key,
                        students = x.GroupBy(y => y.studentId).Select(y => new
                        {
                            studentId = y.Key,
                            scores = y.Select(z => z.score).OrderByDescending(z => z).ToList()
                        }).ToList()
                    }).ToList();

                    var examsWithData = exams.Select(x => new
                    {
                        Name = x.Name,
                        Data = groupedExamResolutions.Where(y => y.examId == x.Id).FirstOrDefault()
                    });

                    var examsWithData2 = examsWithData.Select(x => new
                    {
                        Name = x.Name,
                        Nr = x.Data == null ? students.Count : students.Count - x.Data.students.Count(),
                        Appr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 11).Count(),
                        Nappr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y < 11).Count(),
                        L0 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 00 && y <= 10).Count(),
                        L1 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 11 && y <= 13).Count(),
                        L2 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 14 && y <= 16).Count(),
                        L3 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 17 && y <= 20).Count()
                    });

                    return Ok(new
                    {
                        disapproved = examsWithData2.Select(x => x.Nappr).ToList(),
                        categories = examsWithData2.Select(x => x.Name).ToList(),
                        approved = examsWithData2.Select(x => x.Appr).ToList(),
                        nr = examsWithData2.Select(x => x.Nr).ToList(),
                        l0 = examsWithData2.Select(x => x.L0).ToList(),
                        l1 = examsWithData2.Select(x => x.L1).ToList(),
                        l2 = examsWithData2.Select(x => x.L2).ToList(),
                        l3 = examsWithData2.Select(x => x.L3).ToList()
                    });

                case 2:

                    var queryHomeworks = _context.Homeworks.AsNoTracking().Where(x => x.Content.SectionId == s);

                    var homeworks = await queryHomeworks.Select(x => new
                    {
                        Id = x.Id,
                        Name = x.Title,
                    }).ToListAsync();

                    var homeworkStudents = await _context.HomeworkStudents.Where(x => x.Score.HasValue && x.Homework.Content.SectionId == s).Select(x => new
                    {
                        score = (int)Math.Round(x.Score.Value, 0),
                        studentId = x.StudentId,
                        homeworkId = x.HomeworkId
                    }).ToListAsync();

                    homeworkStudents = homeworkStudents.Where(x => students.Any(y => y == x.studentId)).ToList();

                    var groupedHomeworkStudents = homeworkStudents.GroupBy(x => x.homeworkId).Select(x => new
                    {
                        homeworkId = x.Key,
                        students = x.GroupBy(y => y.studentId).Select(y => new
                        {
                            studentId = y.Key,
                            scores = y.Select(z => z.score).OrderByDescending(z => z).ToList()
                        }).ToList()
                    }).ToList();

                    var homeworksWithData = homeworks.Select(x => new
                    {
                        Name = x.Name,
                        Data = groupedHomeworkStudents.Where(y => y.homeworkId == x.Id).FirstOrDefault()
                    });

                    var homeworksWithData2 = homeworksWithData.Select(x => new
                    {
                        Name = x.Name,
                        Nr = x.Data == null ? students.Count : students.Count - x.Data.students.Count(),
                        Appr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 11).Count(),
                        Nappr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y < 11).Count(),
                        L0 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 00 && y <= 10).Count(),
                        L1 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 11 && y <= 13).Count(),
                        L2 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 14 && y <= 16).Count(),
                        L3 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 17 && y <= 20).Count()
                    });

                    return Ok(new
                    {
                        disapproved = homeworksWithData2.Select(x => x.Nappr).ToList(),
                        categories = homeworksWithData2.Select(x => x.Name).ToList(),
                        approved = homeworksWithData2.Select(x => x.Appr).ToList(),
                        nr = homeworksWithData2.Select(x => x.Nr).ToList(),
                        l0 = homeworksWithData2.Select(x => x.L0).ToList(),
                        l1 = homeworksWithData2.Select(x => x.L1).ToList(),
                        l2 = homeworksWithData2.Select(x => x.L2).ToList(),
                        l3 = homeworksWithData2.Select(x => x.L3).ToList()
                    });

                case 3:

                    var queryForums = _context.VForums.AsNoTracking().Where(x => x.Content.SectionId == s);

                    var forums = await queryForums.Select(x => new
                    {
                        Id = x.Id,
                        Name = x.Name
                    }).ToListAsync();

                    var forumChildren = await _context.VForumChildren.Where(x => x.Rated && x.VForum.Content.SectionId == s).Select(x => new
                    {
                        score = (int)Math.Round(x.Score, 0),
                        studentId = x.StudentId,
                        forumId = x.VForumId,
                        mode = x.VForum.QualificationMode
                    }).ToListAsync();

                    forumChildren = forumChildren.Where(x => students.Any(y => y == x.studentId)).ToList();

                    var groupedforumChildren = forumChildren.GroupBy(x => x.forumId).Select(x => new
                    {
                        forumId = x.Key,
                        mode = x.First().mode,
                        students = x.GroupBy(y => y.studentId).Select(y => new
                        {
                            studentId = y.Key,
                            scores = y.Select(z => z.score).OrderByDescending(z => z).ToList()
                        }).ToList()
                    }).ToList();

                    var forumsWithData = forums.Select(x => new
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Data = groupedforumChildren.Where(y => y.forumId == x.Id).FirstOrDefault()
                    });

                    var forumsWithData2 = forumsWithData.Select(x => new
                    {
                        Name = x.Name,
                        Nr = x.Data == null ? students.Count : students.Count - x.Data.students.Count(),
                        Appr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 11).Count(),
                        Nappr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y < 11).Count(),
                        L0 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 00 && y <= 10).Count(),
                        L1 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 11 && y <= 13).Count(),
                        L2 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 14 && y <= 16).Count(),
                        L3 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 17 && y <= 20).Count()
                    });

                    return Ok(new
                    {
                        disapproved = forumsWithData2.Select(x => x.Nappr).ToList(),
                        categories = forumsWithData2.Select(x => x.Name).ToList(),
                        approved = forumsWithData2.Select(x => x.Appr).ToList(),
                        nr = forumsWithData2.Select(x => x.Nr).ToList(),
                        l0 = forumsWithData2.Select(x => x.L0).ToList(),
                        l1 = forumsWithData2.Select(x => x.L1).ToList(),
                        l2 = forumsWithData2.Select(x => x.L2).ToList(),
                        l3 = forumsWithData2.Select(x => x.L3).ToList()
                    });
            }

            return Ok();
        }

        [HttpGet("reporte-consolidado")]
        public async Task<IActionResult> ConsolidatedData(Guid s)
        {


            #region query

            var queryExams = _context.VExams.AsNoTracking().Where(x => x.Content.SectionId == s);
            var queryForums = _context.VForums.AsNoTracking().Where(x => x.Content.SectionId == s);
            var queryHomeworks = _context.Homeworks.AsNoTracking().Where(x => x.Content.SectionId == s);

            var students = await _context.StudentSections.AsNoTracking().Where(x => x.SectionId == s && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Select(x => x.Student.UserId).ToListAsync();

            #endregion

            #region filter

            #endregion

            #region activities

            var exams = await queryExams.Select(x => new
            {
                Id = x.Id,
                Name = x.Title,
            }).ToListAsync();

            var homeworks = await queryHomeworks.Select(x => new
            {
                Id = x.Id,
                Name = x.Title,
            }).ToListAsync();

            var forums = await queryForums.Select(x => new
            {
                Id = x.Id,
                Name = x.Name
            }).ToListAsync();

            #endregion

            #region studentActivities

            var examResolutions = await _context.ExamResolutions.Where(x => x.State != "DE" && x.ExamStudent.VExam.Content.SectionId == s).Select(x => new
            {
                score = (int)Math.Round(x.PointsBase20, 0),
                studentId = x.ExamStudent.StudentId,
                examId = x.ExamStudent.VExamId
            }).ToListAsync();

            var forumChildren = await _context.VForumChildren.Where(x => x.Rated && x.VForum.Content.SectionId == s).Select(x => new
            {
                score = (int)Math.Round(x.Score, 0),
                studentId = x.StudentId,
                forumId = x.VForumId,
                mode = x.VForum.QualificationMode
            }).ToListAsync();

            var homeworkStudents = await _context.HomeworkStudents.Where(x => x.Score.HasValue && x.Homework.Content.SectionId == s).Select(x => new
            {
                score = (int)Math.Round(x.Score.Value, 0),
                studentId = x.StudentId,
                homeworkId = x.HomeworkId
            }).ToListAsync();

            forumChildren = forumChildren.Where(x => students.Any(y => y == x.studentId)).ToList();
            examResolutions = examResolutions.Where(x => students.Any(y => y == x.studentId)).ToList();
            homeworkStudents = homeworkStudents.Where(x => students.Any(y => y == x.studentId)).ToList();

            var groupedExamResolutions = examResolutions.GroupBy(x => x.examId).Select(x => new
            {
                examId = x.Key,
                students = x.GroupBy(y => y.studentId).Select(y => new
                {
                    studentId = y.Key,
                    scores = y.Select(z => z.score).OrderByDescending(z => z).ToList()
                }).ToList()
            }).ToList();

            var groupedHomeworkStudents = homeworkStudents.GroupBy(x => x.homeworkId).Select(x => new
            {
                homeworkId = x.Key,
                students = x.GroupBy(y => y.studentId).Select(y => new
                {
                    studentId = y.Key,
                    scores = y.Select(z => z.score).OrderByDescending(z => z).ToList()
                }).ToList()
            }).ToList();

            var groupedforumChildren = forumChildren.GroupBy(x => x.forumId).Select(x => new
            {
                forumId = x.Key,
                mode = x.First().mode,
                students = x.GroupBy(y => y.studentId).Select(y => new
                {
                    studentId = y.Key,
                    scores = y.Select(z => z.score).OrderByDescending(z => z).ToList()
                }).ToList()
            }).ToList();

            #endregion

            var examsWithData = exams.Select(x => new
            {
                Data = groupedExamResolutions.Where(y => y.examId == x.Id).FirstOrDefault()
            });

            var homeworksWithData = homeworks.Select(x => new
            {
                Data = groupedHomeworkStudents.Where(y => y.homeworkId == x.Id).FirstOrDefault()
            });

            var forumsWithData = forums.Select(x => new
            {
                Data = groupedforumChildren.Where(y => y.forumId == x.Id).FirstOrDefault()
            });

            var examsWithData2 = examsWithData.Select(x => new
            {
                Appr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 11).Count(),
                Nappr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y < 11).Count(),
                Nr = x.Data == null ? students.Count : students.Count - x.Data.students.Count(),
                L0 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 00 && y <= 10).Count(),
                L1 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 11 && y <= 13).Count(),
                L2 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 14 && y <= 16).Count(),
                L3 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 17 && y <= 20).Count()
            });

            var homeworksWithData2 = homeworksWithData.Select(x => new
            {
                Appr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 11).Count(),
                Nappr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y < 11).Count(),
                Nr = x.Data == null ? students.Count : students.Count - x.Data.students.Count(),
                L0 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 00 && y <= 10).Count(),
                L1 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 11 && y <= 13).Count(),
                L2 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 14 && y <= 16).Count(),
                L3 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 17 && y <= 20).Count()
            });

            var forumsWithData2 = forumsWithData.Select(x => new
            {
                Appr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 11).Count(),
                Nappr = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y < 11).Count(),
                Nr = x.Data == null ? students.Count : students.Count - x.Data.students.Count(),
                L0 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 00 && y <= 10).Count(),
                L1 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 11 && y <= 13).Count(),
                L2 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 14 && y <= 16).Count(),
                L3 = x.Data == null ? 0 : x.Data.students.Select(y => y.scores.First()).Where(y => y >= 17 && y <= 20).Count()
            });

            return Ok(new
            {
                disapproved = new List<int>() { examsWithData2.Sum(x => x.Nappr), homeworksWithData2.Sum(x => x.Nappr), forumsWithData2.Sum(x => x.Nappr) },
                approved = new List<int>() { examsWithData2.Sum(x => x.Appr), homeworksWithData2.Sum(x => x.Appr), forumsWithData2.Sum(x => x.Appr) },
                nr = new List<int>() { examsWithData2.Sum(x => x.Nr), homeworksWithData2.Sum(x => x.Nr), forumsWithData2.Sum(x => x.Nr) },
                l0 = new List<int>() { examsWithData2.Sum(x => x.L0), homeworksWithData2.Sum(x => x.L0), forumsWithData2.Sum(x => x.L0) },
                l1 = new List<int>() { examsWithData2.Sum(x => x.L1), homeworksWithData2.Sum(x => x.L1), forumsWithData2.Sum(x => x.L1) },
                l2 = new List<int>() { examsWithData2.Sum(x => x.L2), homeworksWithData2.Sum(x => x.L2), forumsWithData2.Sum(x => x.L2) },
                l3 = new List<int>() { examsWithData2.Sum(x => x.L3), homeworksWithData2.Sum(x => x.L3), forumsWithData2.Sum(x => x.L3) }
            });
        }

        #endregion
    }
}
