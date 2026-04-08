// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.LAURASSIA.Extensions;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.LAURASSIA.ViewModels.Calendar;
using AKDEMIC.REPOSITORY.Data;
using Google.Apis.Calendar.v3.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using OpenXmlPowerTools;
using static AKDEMIC.LAURASSIA.Helpers.MessageHelpers;

namespace AKDEMIC.LAURASSIA.Controllers.Web.Course
{
    //[EnableCors("CorsPolicy")]
    [Route("web/calendar")]
    public class CalendarController : BaseController
    {
        private readonly RoleManager<ApplicationRole> _roleManager;

        public CalendarController(
            AkdemicContext context,
            IActionContextAccessor accessor,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index(Guid? s)
        {
            var user = await GetCurrentUserAsync();

            if (s.HasValue && await IsNotInSectionAsync(user.Id, s.Value))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            if (User.IsInRole(ConstantHelpers.ROLE_TEACHER))
            {
                return RedirectToAction(nameof(IndexTeacher), new { s });
            }

            if (User.IsInRole(ConstantHelpers.ROLE_MANAGER) || User.IsInRole(ConstantHelpers.ROLE_MANAGER_LAURASSIA))
            {
                return RedirectToAction(nameof(IndexTeacher), new { s });
            }

            return View(user);
        }

        [HttpGet("teacher")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER_MANAGER_SUPERVISOR)]
        public async Task<IActionResult> IndexTeacher(Guid? s)
        {
            var user = await GetCurrentUserAsync();

            if (s.HasValue && await IsNotInSectionAsync(user.Id, s.Value))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            return View(user);
        }

        [HttpGet("delete")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER_STUDENT)]
        public async Task<IActionResult> Delete(Guid cd, Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                if (user == null)
                {
                    SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"].Value, _sharedLocalizer["ConexionErrorMessageAlert"].Value);
                    return RedirectToAction(nameof(Index), new { s });
                }

                var obj = await _context.Calendars.FirstOrDefaultAsync(x => x.CalendarId == cd && x.UserId == user.Id);

                if (obj == null)
                {
                    SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"].Value, _sharedLocalizer["ConexionErrorMessageAlert"].Value);
                    return RedirectToAction(nameof(Index), new { s });
                }

                _context.Calendars.Remove(obj);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index), new { s });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"].Value, _sharedLocalizer["ConexionErrorMessageAlert"].Value);
                return RedirectToAction(nameof(Index), new { s });
            }
        }

        //~~~~~~~~~~~~~~~~~~~~ in-house services

        [HttpPost("date/detail")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> GetDateData(Guid cl)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var data = await _context.Calendars.Include(x => x.User).Where(x => x.CalendarId == cl).ToListAsync();

                if (user == null)
                {
                    return BadRequest();
                }

                var result = data.Select(x => new
                {
                    id = x.CalendarId,
                    datebegin = x.DateBegin.ToDefaultTimeZone().ToString(),
                    dateend = x.DateEnd?.ToDefaultTimeZone().ToString() ?? null,
                    hangoutLink = x.HangoutLink ?? null,
                    isOwner = x.UserId == user?.Id ? true : false,
                    author = $"{x.User.FullName}",
                    title = x.Title,
                    url = x.Url == null ? "" : x.Url
                }).FirstOrDefault();

                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("list/fulldetail")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> GetDatesCalendar(Guid? s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                var query = _context.Calendars.AsNoTracking().AsQueryable();

                if (User.IsInRole(ConstantHelpers.ROLE_STUDENT) && s.HasValue)
                {
                    var teachers = await _context.TeacherSections.Where(x => x.SectionId == s).Select(x => x.Teacher.UserId).ToListAsync();
                    query = query.Where(x => teachers.Any(y => y == x.UserId) || x.UserId == user.Id);
                }
                else
                {
                    query = query.Where(x => x.UserId == user.Id);
                }

                if (s.HasValue)
                {
                    query = query.Where(x => x.SectionId == s);
                }

                var data = await query.OrderBy(x => x.DateBegin).ToListAsync();


                ///////////////////////////////////////////////////

                var resultX = data.Where(x => (x.DateEnd == null || x.DateBegin == x.DateEnd)).Select(x => new
                {
                    title = $"{x.Title}",
                    id = x.CalendarId,
                    userId = x.UserId,
                    section = x.SectionId,
                    className = x.ClassName,
                    start =
                        (x.DateBegin.ToDefaultTimeZone().Year < 10 ? "0" + x.DateBegin.ToDefaultTimeZone().Year : "" + x.DateBegin.ToDefaultTimeZone().Year) + "-" +
                        (x.DateBegin.ToDefaultTimeZone().Month < 10 ? "0" + x.DateBegin.ToDefaultTimeZone().Month : "" + x.DateBegin.ToDefaultTimeZone().Month) + "-" +
                        (x.DateBegin.ToDefaultTimeZone().Day < 10 ? "0" + x.DateBegin.ToDefaultTimeZone().Day : "" + x.DateBegin.ToDefaultTimeZone().Day) +
                        "T" + (x.DateBegin.ToDefaultTimeZone().Hour < 10 ? "0" + x.DateBegin.ToDefaultTimeZone().Hour : "" + x.DateBegin.ToDefaultTimeZone().Hour) + ":" +
                        (x.DateBegin.ToDefaultTimeZone().Minute < 10 ? "0" + x.DateBegin.ToDefaultTimeZone().Minute : "" + x.DateBegin.ToDefaultTimeZone().Minute) + ":" +
                        (x.DateBegin.ToDefaultTimeZone().Second < 10 ? "0" + x.DateBegin.ToDefaultTimeZone().Second : "" + x.DateBegin.ToDefaultTimeZone().Second),
                    end =
                         (x.DateEnd?.ToDefaultTimeZone().Year < 10 ? "0" + x.DateEnd?.ToDefaultTimeZone().Year : "" + x.DateEnd?.ToDefaultTimeZone().Year) + "-" +
                         (x.DateEnd?.ToDefaultTimeZone().Month < 10 ? "0" + x.DateEnd?.ToDefaultTimeZone().Month : "" + x.DateEnd?.ToDefaultTimeZone().Month) + "-" +
                         (x.DateEnd?.ToDefaultTimeZone().Day < 10 ? "0" + x.DateEnd?.ToDefaultTimeZone().Day : "" + x.DateEnd?.ToDefaultTimeZone().Day) +
                         "T" + (x.DateEnd?.ToDefaultTimeZone().Hour < 10 ? "0" + x.DateEnd?.ToDefaultTimeZone().Hour : "" + x.DateEnd?.ToDefaultTimeZone().Hour) + ":" +
                         (x.DateEnd?.ToDefaultTimeZone().Minute < 10 ? "0" + x.DateEnd?.ToDefaultTimeZone().Minute : "" + x.DateEnd?.ToDefaultTimeZone().Minute) + ":" +
                         (x.DateEnd?.ToDefaultTimeZone().Second < 10 ? "0" + x.DateEnd?.ToDefaultTimeZone().Second : "" + x.DateEnd?.ToDefaultTimeZone().Second)
                });

                var resultS = data.Where(x => (x.DateEnd != null && x.DateEnd.Value.Date != x.DateBegin.Date)).Select(x => new
                {
                    title = $"Inicio: {x.Title}",
                    id = x.CalendarId,
                    userId = x.UserId,
                    section = x.SectionId,
                    className = x.ClassName,
                    start =
                        (x.DateBegin.ToDefaultTimeZone().Year < 10 ? "0" + x.DateBegin.ToDefaultTimeZone().Year : "" + x.DateBegin.ToDefaultTimeZone().Year) + "-" +
                        (x.DateBegin.ToDefaultTimeZone().Month < 10 ? "0" + x.DateBegin.ToDefaultTimeZone().Month : "" + x.DateBegin.ToDefaultTimeZone().Month) + "-" +
                        (x.DateBegin.ToDefaultTimeZone().Day < 10 ? "0" + x.DateBegin.ToDefaultTimeZone().Day : "" + x.DateBegin.ToDefaultTimeZone().Day) +
                        "T" + (x.DateBegin.ToDefaultTimeZone().Hour < 10 ? "0" + x.DateBegin.ToDefaultTimeZone().Hour : "" + x.DateBegin.ToDefaultTimeZone().Hour) + ":" +
                        (x.DateBegin.ToDefaultTimeZone().Minute < 10 ? "0" + x.DateBegin.ToDefaultTimeZone().Minute : "" + x.DateBegin.ToDefaultTimeZone().Minute) + ":" +
                        (x.DateBegin.ToDefaultTimeZone().Second < 10 ? "0" + x.DateBegin.ToDefaultTimeZone().Second : "" + x.DateBegin.ToDefaultTimeZone().Second),
                    end =
                        (x.DateBegin.ToDefaultTimeZone().Year < 10 ? "0" + x.DateBegin.ToDefaultTimeZone().Year : "" + x.DateBegin.ToDefaultTimeZone().Year) + "-" +
                        (x.DateBegin.ToDefaultTimeZone().Month < 10 ? "0" + x.DateBegin.ToDefaultTimeZone().Month : "" + x.DateBegin.ToDefaultTimeZone().Month) + "-" +
                        (x.DateBegin.ToDefaultTimeZone().Day < 10 ? "0" + x.DateBegin.ToDefaultTimeZone().Day : "" + x.DateBegin.ToDefaultTimeZone().Day) +
                        "T" + (x.DateBegin.ToDefaultTimeZone().Hour < 10 ? "0" + x.DateBegin.ToDefaultTimeZone().Hour : "" + x.DateBegin.ToDefaultTimeZone().Hour) + ":" +
                        (x.DateBegin.ToDefaultTimeZone().Minute < 10 ? "0" + x.DateBegin.ToDefaultTimeZone().Minute : "" + x.DateBegin.ToDefaultTimeZone().Minute) + ":" +
                        (x.DateBegin.ToDefaultTimeZone().Second < 10 ? "0" + x.DateBegin.ToDefaultTimeZone().Second : "" + x.DateBegin.ToDefaultTimeZone().Second),
                });

                var resultE = data.Where(x => (x.DateEnd != null && x.DateEnd.Value.Date != x.DateBegin.Date)).Select(x => new
                {
                    title = $"Fin: {x.Title}",
                    id = x.CalendarId,
                    userId = x.UserId,
                    section = x.SectionId,
                    className = x.ClassName,
                    start =
                        (x.DateEnd?.ToDefaultTimeZone().Year < 10 ? "0" + x.DateEnd?.ToDefaultTimeZone().Year : "" + x.DateEnd?.ToDefaultTimeZone().Year) + "-" +
                        (x.DateEnd?.ToDefaultTimeZone().Month < 10 ? "0" + x.DateEnd?.ToDefaultTimeZone().Month : "" + x.DateEnd?.ToDefaultTimeZone().Month) + "-" +
                        (x.DateEnd?.ToDefaultTimeZone().Day < 10 ? "0" + x.DateEnd?.ToDefaultTimeZone().Day : "" + x.DateEnd?.ToDefaultTimeZone().Day) +
                        "T" + (x.DateEnd?.ToDefaultTimeZone().Hour < 10 ? "0" + x.DateEnd?.ToDefaultTimeZone().Hour : "" + x.DateEnd?.ToDefaultTimeZone().Hour) + ":" +
                        (x.DateEnd?.ToDefaultTimeZone().Minute < 10 ? "0" + x.DateEnd?.ToDefaultTimeZone().Minute : "" + x.DateEnd?.ToDefaultTimeZone().Minute) + ":" +
                        (x.DateEnd?.ToDefaultTimeZone().Second < 10 ? "0" + x.DateEnd?.ToDefaultTimeZone().Second : "" + x.DateEnd?.ToDefaultTimeZone().Second),
                    end =
                        (x.DateEnd?.ToDefaultTimeZone().Year < 10 ? "0" + x.DateEnd?.ToDefaultTimeZone().Year : "" + x.DateEnd?.ToDefaultTimeZone().Year) + "-" +
                        (x.DateEnd?.ToDefaultTimeZone().Month < 10 ? "0" + x.DateEnd?.ToDefaultTimeZone().Month : "" + x.DateEnd?.ToDefaultTimeZone().Month) + "-" +
                        (x.DateEnd?.ToDefaultTimeZone().Day < 10 ? "0" + x.DateEnd?.ToDefaultTimeZone().Day : "" + x.DateEnd?.ToDefaultTimeZone().Day) +
                        "T" + (x.DateEnd?.ToDefaultTimeZone().Hour < 10 ? "0" + x.DateEnd?.ToDefaultTimeZone().Hour : "" + x.DateEnd?.ToDefaultTimeZone().Hour) + ":" +
                        (x.DateEnd?.ToDefaultTimeZone().Minute < 10 ? "0" + x.DateEnd?.ToDefaultTimeZone().Minute : "" + x.DateEnd?.ToDefaultTimeZone().Minute) + ":" +
                        (x.DateEnd?.ToDefaultTimeZone().Second < 10 ? "0" + x.DateEnd?.ToDefaultTimeZone().Second : "" + x.DateEnd?.ToDefaultTimeZone().Second)
                });

                var result = resultX.Union(resultS.Union(resultE));

                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("list")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> ListCalendars()
        {
            try
            {
                var user = await GetCurrentUserAsync();
                if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
                {
                    var sections = await _context.StudentSections.Where(x => x.Student.UserId == user.Id && x.Section.CourseTerm.Term.Status == 1 && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Select(x => x.SectionId).ToListAsync();
                    var teachers = await _context.TeacherSections.Where(x => sections.Any(y => y == x.SectionId)).Select(x => x.Teacher.UserId).ToListAsync();

                    var result = await _context.Calendars.Where(x => x.DateEnd >= DateTime.UtcNow && (x.UserId == user.Id || teachers.Any(y => y == x.UserId))).Select(x => new
                    {
                        Id = x.CalendarId,
                        x.Title,
                        User = $"{x.User.FullName}",
                        DateDay = x.DateBegin.ToDefaultTimeZone().Day,
                        DateMonth = x.DateBegin.ToDefaultTimeZone().ToString("MMMM"),
                        Url = x.Url
                    }).Take(2).ToListAsync();
                    return Ok(result);
                }
                else
                {
                    var sections = await _context.TeacherSections.Where(x => x.TeacherId == user.Id).Where(x => x.Section.CourseTerm.Term.Status == 1).Select(x => new
                    {
                        x.SectionId,
                        x.TeacherId
                    }).ToListAsync();
                    var result = await _context.Calendars.Where(x => x.DateEnd >= DateTime.UtcNow && (x.UserId == user.Id)).
                        Select(x => new
                        {
                            Id = x.CalendarId,
                            x.Title,
                            User = $"{x.User.FullName}",
                            DateDay = x.DateBegin.ToDefaultTimeZone().Day,
                            DateMonth = x.DateBegin.ToDefaultTimeZone().ToString("MMMM"),
                            Url = x.Url
                        }).Take(2).ToListAsync();
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("listbysection")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> ListCalendarsBySection(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s) && !User.IsInRole(ConstantHelpers.ROLE_SUPERVISOR))
                {
                    return BadRequest();
                }

                var RoleId = _roleManager.FindByNameAsync(ConstantHelpers.ROLE_TEACHER).Result.Id;

                if (User.IsInRole(ConstantHelpers.ROLE_STUDENT) || User.IsInRole(ConstantHelpers.ROLE_SUPERVISOR))
                {
                    var result = await _context.Calendars
                        .AsNoTracking()
                        .Where(x => x.SectionId == s && (x.UserId == user.Id || x.User.UserRoles.FirstOrDefault(h => h.RoleId == RoleId) != null) && x.DateEnd >= DateTime.UtcNow).
                        Select(x => new
                        {
                            Id = x.CalendarId,
                            Title = x.Title,
                            User = $"{x.User.FullName}",
                            DateDay = x.DateBegin.ToDefaultTimeZone().Day,
                            DateMonth = x.DateBegin.ToDefaultTimeZone().ToString("MMMM"),
                            Url = x.Url
                        }).Take(2).ToListAsync();

                    return Ok(result);
                }
                else
                {
                    var result = await _context.Calendars.AsNoTracking()
                        .Where(x => x.SectionId == s && x.UserId == user.Id && x.DateEnd >= DateTime.UtcNow).
                        Select(x => new
                        {
                            Id = x.CalendarId,
                            Title = x.Title,
                            User = $"{x.User.FullName}",
                            DateDay = x.DateBegin.ToDefaultTimeZone().Day,
                            DateMonth = x.DateBegin.ToDefaultTimeZone().ToString("MMMM"),
                            Url = x.Url
                        }).Take(2).ToListAsync();

                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("listall")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> ListCalendarsAll()
        {
            try
            {
                var user = await GetCurrentUserAsync();

                var RoleId = _roleManager.FindByNameAsync(ConstantHelpers.ROLE_TEACHER).Result.Id;

                if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
                {
                    var result = await _context.Calendars.Include(x => x.User.UserRoles).Where(x => (x.UserId == user.Id || x.User.UserRoles.FirstOrDefault(h => h.RoleId == RoleId) != null) && x.DateBegin >= DateTime.UtcNow).
                        Select(x => new
                        {
                            Id = x.CalendarId,
                            Title = x.Title,
                            User = $"{x.User.FullName}",
                            DateDay = x.DateBegin.ToDefaultTimeZone().Day,
                            DateMonth = x.DateBegin.ToDefaultTimeZone().ToString("MMMM")
                        }).ToListAsync();

                    return Ok(result);
                }
                else
                {
                    var result = await _context.Calendars.Where(x => x.UserId == user.Id && x.DateBegin >= DateTime.UtcNow).
                        Select(x => new
                        {
                            Id = x.CalendarId,
                            Title = x.Title,
                            User = $"{x.User.FullName}",
                            DateDay = x.DateBegin.ToDefaultTimeZone().Day,
                            DateMonth = x.DateBegin.ToDefaultTimeZone().ToString("MMMM")
                        }).ToListAsync();

                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("listallbysection")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> ListCalendarsAllBySection(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return BadRequest();
                }

                string RoleId = _roleManager.FindByNameAsync(ConstantHelpers.ROLE_TEACHER).Result.Id;

                if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
                {
                    var result = await _context.Calendars.Include(x => x.User.UserRoles).Where(x => x.SectionId == s && (x.UserId == user.Id || x.User.UserRoles.FirstOrDefault(h => h.RoleId == RoleId) != null) && x.DateBegin >= DateTime.UtcNow).
                        Select(x => new
                        {
                            Id = x.CalendarId,
                            Title = x.Title,
                            User = $"{x.User.FullName}",
                            DateDay = x.DateBegin.ToDefaultTimeZone().Day,
                            DateMonth = x.DateBegin.ToDefaultTimeZone().ToString("MMMM")
                        }).ToListAsync();

                    return Ok(result);
                }
                else
                {
                    var result = await _context.Calendars.Where(x => x.SectionId == s && x.UserId == user.Id && x.UserId == user.Id && x.DateBegin >= DateTime.UtcNow).
                        Select(x => new
                        {
                            Id = x.CalendarId,
                            Title = x.Title,
                            User = $"{x.User.FullName}",
                            DateDay = x.DateBegin.ToDefaultTimeZone().Day,
                            DateMonth = x.DateBegin.ToDefaultTimeZone().ToString("MMMM")
                        }).ToListAsync();

                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpPost("save")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER_STUDENT)]
        public async Task<IActionResult> EditCalendarItem(AddEditCalendarViewModel calendar)
        {
            try
            {
                if (calendar.CalendarId != Guid.Empty)
                {
                    var item = await _context.Calendars.FindAsync(calendar.CalendarId);

                    item.DateBegin = calendar.DateBegin.ToUtcDateTime();
                    item.DateEnd = calendar.DateEnd?.ToUtcDateTime() ?? null;
                    item.Title = calendar.Title;

                    await _context.SaveChangesAsync();

                    SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["SuccessMessageBody"]);
                    return Ok(new { Type = MessageType.Success, Title = _sharedLocalizer["SuccesMessageAlert"].Value, Message = _sharedLocalizer["SuccessMessageBody"].Value, Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value });
                }
                else
                {
                    var item = new ENTITIES.Models.Laurassia.Calendar();

                    item.DateBegin = calendar.DateBegin.ToUtcDateTime();
                    item.DateEnd = calendar.DateEnd?.ToUtcDateTime() ?? null;
                    item.Title = calendar.Title;
                    item.UserId = calendar.UserId;
                    item.SectionId = calendar.s;
                    item.ClassName = ConstantHelpers.CLASS_CALENDAR_PRIV;

                    await _context.Calendars.AddAsync(item);
                    await _context.SaveChangesAsync();


                    SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["SuccessMessageBody"]);
                    return Ok(new { Title = _sharedLocalizer["SuccesMessageAlert"].Value, Message = _sharedLocalizer["SuccessMessageBody"].Value, Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value });
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);

                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Body = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                });
            }
        }

        [HttpPost("google/event/check")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER_STUDENT)]
        public async Task<IActionResult> CheckEvents([FromBody] ICollection<Event> events)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var result = new List<Event>();

                var pastEvents = await _context.Calendars.Where(x => x.GEventId != null && x.UserId == user.Id).Select(x => x.GEventId).ToListAsync();

                foreach (var _event in events)
                {
                    if (pastEvents.Count < 1)
                    {
                        result.Add(_event);
                        continue;
                    }
                    bool temp = false;
                    foreach (string _pastevent in pastEvents)
                    {
                        if (_event.Id == _pastevent)
                        {
                            temp = true;
                            break;
                        }
                    }
                    if (!temp)
                    {
                        result.Add(_event);
                    }
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpPost("google/event/save")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER_STUDENT)]
        public async Task<IActionResult> SubmitGoogleEvents([FromBody] GoogleCalendarViewModel model)
        {
            var user = await GetCurrentUserAsync();

            if (model.SectionId.HasValue)
            {
                if (await IsNotInSectionAsync(user.Id, model.SectionId.Value))
                {
                    return BadRequest();
                }
            }

            foreach (var item in model.Events)
            {
                try
                {
                    var obj = new ENTITIES.Models.Laurassia.Calendar
                    {
                        DateBegin = item.Start.DateTime?.ToUtcDateTime() ?? item.Start.Date.ToDateTime().ToUtcDateTime(),
                        DateEnd = item.End.DateTime?.ToUtcDateTime() ?? item.End.Date.ToDateTime().ToUtcDateTime(),
                        GEventId = item.Id,
                        SectionId = model.SectionId,
                        Title = item.Summary,
                        UserId = (await GetCurrentUserAsync()).Id,
                        HangoutLink = item.HangoutLink,
                        ClassName = ConstantHelpers.CLASS_CALENDAR_PRIV
                    };

                    await _context.Calendars.AddAsync(obj);
                    await _context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    LogMessage(ex);
                    continue;
                }
            }
            return Ok(new { Type = MessageType.Success, Title = _sharedLocalizer["SuccesMessageAlert"].Value, Message = _sharedLocalizer["SuccessMessageBody"].Value, Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value });
        }
    }
}
