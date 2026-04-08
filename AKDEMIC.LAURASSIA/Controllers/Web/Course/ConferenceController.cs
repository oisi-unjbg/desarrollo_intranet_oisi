// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.LAURASSIA.Services.BigBlueButton;
using AKDEMIC.LAURASSIA.Services.Teams;
using AKDEMIC.LAURASSIA.Services.WebEx;
using AKDEMIC.LAURASSIA.Services.WebEx.Models;
using AKDEMIC.LAURASSIA.Services.Zoom;
using AKDEMIC.LAURASSIA.Services.Zoom.Models;
using AKDEMIC.LAURASSIA.ViewModels.Conference;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using static AKDEMIC.LAURASSIA.Helpers.MessageHelpers;

namespace AKDEMIC.LAURASSIA.Controllers.Web.Course
{
    ///[EnableCors("CorsPolicy")]
    [Authorize]
    [Route("web/conference")]
    public class ConferenceController : BaseController
    {
        private readonly IZoomService _zoomService;
        private readonly ITeamService _teamService;
        private readonly IWebExService _webExService;
        private readonly IBigBlueButtonService _bigBlueButonService;

        public ConferenceController(
            AkdemicContext context,
            IZoomService zoomService,
            IWebExService webexService,
            ITeamService teamService,
            IActionContextAccessor accessor,
            UserManager<ApplicationUser> userManager,
            IBigBlueButtonService bigBlueButonService,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _zoomService = zoomService;
            _teamService = teamService;
            _webExService = webexService;
            _bigBlueButonService = bigBlueButonService;
        }

        public async Task<ActionResult> Index(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                if (User.IsInRole(ConstantHelpers.ROLES.STUDENTS))
                {
                    return View();
                }
                else
                {
                    return RedirectToAction(nameof(IndexTeacher), new { s });
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
        }

        [HttpGet("teacher")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER_MANAGER_SUPERVISOR)]
        public async Task<IActionResult> IndexTeacher(Guid s)
        {
            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            return View();
        }

        [HttpGet("test")]
        public async Task<IActionResult> Test()
        {
            var a = await _teamService.GetReport("rdamian@uncp.edu.pe", "Rr22@Fzcn", "MSo2MDY2MzM4My05MDk2LTQxMWQtYmQ2Ni1hYzc5NmYxYzg5NTYqMCoqMTk6bWVldGluZ19NREptTldNeE1XVXRZMk5pTWkwME1tTTJMV0ZtTURrdE0yWTFNREF4TWpJeE5EYzBAdGhyZWFkLnYy");
            var b = await _teamService.GetMeeting("rdamian@uncp.edu.pe", "Rr22@Fzcn", "MSo2MDY2MzM4My05MDk2LTQxMWQtYmQ2Ni1hYzc5NmYxYzg5NTYqMCoqMTk6bWVldGluZ19NREptTldNeE1XVXRZMk5pTWkwME1tTTJMV0ZtTURrdE0yWTFNREF4TWpJeE5EYzBAdGhyZWFkLnYy");
            return Ok(a);
        }

        [HttpPost("bulk-create")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> BulkCreate(BulkCreateViewModel model)
        {
            var culture = Request.HttpContext.Features.Get<IRequestCultureFeature>().RequestCulture.Culture.Name;

            var user = await GetCurrentUserAsync();

            var greeting = await _context.Sections.Where(x => x.Id == model.SectionId).Select(x => $"{x.CourseTerm.Course.Code} {x.CourseTerm.Course.Name} {x.Code}").FirstOrDefaultAsync();

            var students = await _context.StudentSections.Where(x => x.SectionId == model.SectionId && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Select(x => x.Student.User).Select(x => new
            {
                email = x.Email,
                studentId = x.Id,
                first_name = x.Name,
                username = x.UserName,
                last_name = $"{x.PaternalSurname} {x.MaternalSurname}"
            }).ToListAsync();

            for (var i = 0; i < model.List.Count; i++)
            {
                var datetime = new DateTime();

                if (model.List[i].Start.Length == 15)
                {
                    model.List[i].Start = model.List[i].Start.Insert(11, "0");
                }

                if (culture == "en")
                {
                    datetime = DateTime.ParseExact(model.List[i].Start, "MM/dd/yyyy HH:mm", null);
                }
                else
                {
                    datetime = DateTime.ParseExact(model.List[i].Start, "dd/MM/yyyy HH:mm", null);
                }

                VirtualClass virtualClass;

                await _context.SectionAnnouncements.AddAsync(new SectionAnnouncement
                {
                    Title = model.List[i].Name,
                    Content = model.List[i].Name,
                    DateBegin = datetime.ToUtcDateTime(),
                    UserId = user.Id,
                    DateEnd = datetime.ToUtcDateTime().AddMinutes(model.List[i].Minutes.Value),
                    State = "ACT",
                    SectionId = model.SectionId
                });

                var credentials = await _context.VirtualClassCredentials.Where(x => x.TeacherId == user.Id && x.Site == model.Integration.ToString()).FirstOrDefaultAsync();

                if (credentials == null)
                {
                    credentials = new VirtualClassCredential()
                    {
                        TeacherId = user.Id,
                        Email = user.Email,
                        Site = model.Integration.ToString()
                    };
                    await _context.VirtualClassCredentials.AddAsync(credentials);
                }

                switch (model.Integration)
                {
                    case ConstantHelpers.Laurassia.VirtualClass.Integration.NONE:

                        #region NONE

                        virtualClass = new VirtualClass()
                        {
                            ContentId = model.List[i].ContentId,
                            Description = model.List[i].Name,
                            JoinUrl = model.List[i].Url,
                            Start = datetime.ToUtcDateTime(),
                            End = datetime.ToUtcDateTime().AddMinutes(model.List[i].Minutes.Value),
                            Name = model.List[i].Name,
                            UserId = "",
                            Identifier = null,
                            Integration = ConstantHelpers.Laurassia.VirtualClass.Integration.NONE,
                            Show = true
                        };

                        await _context.VirtualClass.AddAsync(virtualClass);

                        #endregion NONE

                        break;

                    case ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX:

                        #region WEBEX

                        var config = new WebExCredential()
                        {
                            Password = credentials.Password,
                            WebExId = credentials.Email
                        };

                        var WebexParams = new Services.WebEx.Models.AddMeetingModel()
                        {
                            Duration = model.List[i].Minutes.Value.ToString(),
                            Name = model.List[i].Name,
                            StartDate = datetime.ToString("MM/dd/yyyy HH:mm:ss"),
                            MaxNumberUsers = students.Count + 1,
                            Greeting = greeting,
                            Attendees = students.Select(x => new Attendee
                            {
                                Email = $"{x.username}@{CORE.Helpers.GeneralHelpers.GetTheme()}.edu.pe",
                                Name = $"{x.first_name} {x.last_name}"
                            }).ToList()
                        };

                        var id = await _webExService.AddMeeting(config, WebexParams);

                        virtualClass = new VirtualClass()
                        {
                            ContentId = model.List[i].ContentId,
                            Description = model.List[i].Name,
                            JoinUrl = "",
                            Start = datetime.ToUtcDateTime(),
                            End = datetime.ToUtcDateTime().AddMinutes(model.List[i].Minutes.Value),
                            Name = model.List[i].Name,
                            Integration = ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX,
                            UserId = "",
                            Identifier = id,
                            Show = true
                        };

                        if (string.IsNullOrEmpty(model.List[i].Url))
                        {
                            virtualClass.VirtualClassCredentialId = credentials.Id;
                        }

                        await _context.VirtualClass.AddAsync(virtualClass);

                        var virtualClassStudents = new List<VirtualClassStudent>() {
                            new VirtualClassStudent() {
                                        StudentId = user.Id,
                                        Email = user.Email,
                                        VirtualClassId = virtualClass.Id,
                                        Url = ""
                                    }
                                };

                        for (var j = 0; j < students.Count; j++)
                        {
                            var student = students[j];
                            var virtualClassStudent = new VirtualClassStudent()
                            {
                                StudentId = student.studentId,
                                Email = student.email,
                                VirtualClassId = virtualClass.Id,
                                Url = ""
                            };
                            virtualClassStudents.Add(virtualClassStudent);
                        }

                        await _context.VirtualClassStudents.AddRangeAsync(virtualClassStudents);

                        #endregion WEBEX

                        break;

                    case ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM:

                        #region ZOOM

                        var userId = await _zoomService.GetUserId(credentials.Email);

                        if (userId == null)
                        {
                            return BadRequest(new
                            {
                                Text = _sharedLocalizer["Usuario no encontrado."].Value,
                                Title = _sharedLocalizer["ConexionErrorMessageAlert"].Value
                            });
                        }

                        var ZoomParams = new Services.Zoom.Models.AddMeetingModel()
                        {
                            UserId = userId,
                            Name = model.List[i].Name,
                            StartTime = datetime,
                            Duration = model.List[i].Minutes.Value,
                            Description = ""
                        };

                        var addMeetingResult = await _zoomService.AddMeeting(ZoomParams);

                        virtualClass = new VirtualClass()
                        {
                            UserId = userId,
                            Name = model.List[i].Name,
                            Start = datetime.ToUtcDateTime(),
                            VirtualClassCredentialId = credentials.Id,
                            Identifier = addMeetingResult.id,
                            Description = model.List[i].Name,
                            JoinUrl = addMeetingResult.join_url,
                            Integration = ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM,
                            End = datetime.ToUtcDateTime().AddMinutes(model.List[i].Minutes.Value),
                            RegisterUrl = "",
                            ContentId = model.List[i].ContentId,
                            Show = true
                        };
                        await _context.VirtualClass.AddAsync(virtualClass);

                        #endregion ZOOM

                        break;

                    case ConstantHelpers.Laurassia.VirtualClass.Integration.MEET:

                        #region MEET

                        virtualClass = new VirtualClass
                        {
                            UserId = user.Id,
                            Name = model.List[i].Name,
                            Start = datetime.ToUtcDateTime(),
                            VirtualClassCredentialId = credentials.Id,
                            Description = "",
                            End = datetime.ToUtcDateTime().AddMinutes(model.List[i].Minutes.Value),
                            ContentId = model.List[i].ContentId,
                            Identifier = model.List[i].GoogleId,
                            Integration = ConstantHelpers.Laurassia.VirtualClass.Integration.MEET,
                            RegisterUrl = "",
                            JoinUrl = model.List[i].Hangout,
                            Show = true
                        };

                        await _context.VirtualClass.AddAsync(virtualClass);

                        #endregion MEET

                        break;

                    case ConstantHelpers.Laurassia.VirtualClass.Integration.BBB:

                        #region BBB

                        virtualClass = new VirtualClass()
                        {
                            UserId = "",
                            Name = model.List[i].Name,
                            Start = datetime.ToUtcDateTime(),
                            VirtualClassCredentialId = credentials.Id,
                            Integration = Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.BBB,
                            Identifier = "",
                            JoinUrl = "",
                            End = datetime.ToUtcDateTime().AddMinutes(model.List[i].Minutes.Value),
                            RegisterUrl = "",
                            ContentId = model.List[i].ContentId,
                            Show = true
                        };
                        await _context.VirtualClass.AddAsync(virtualClass);

                        #endregion BBB

                        break;

                    case ConstantHelpers.Laurassia.VirtualClass.Integration.TEAMS:

                        #region TEAMS

                        var addMeetingTeam = await _teamService.AddMeeting(credentials.Email, credentials.Password, datetime.ToUtcDateTime(), datetime.ToUtcDateTime().AddMinutes(model.List[i].Minutes.Value), model.List[i].Name);

                        virtualClass = new VirtualClass()
                        {
                            UserId = "",
                            Name = model.List[i].Name,
                            Start = datetime.ToUtcDateTime(),
                            VirtualClassCredentialId = credentials.Id,
                            Identifier = addMeetingTeam.Id,
                            Description = model.List[i].Name,
                            JoinUrl = addMeetingTeam.JoinWebUrl,
                            Integration = ConstantHelpers.Laurassia.VirtualClass.Integration.TEAMS,
                            End = datetime.ToUtcDateTime().AddMinutes(model.List[i].Minutes.Value),
                            RegisterUrl = "",
                            ContentId = model.List[i].ContentId,
                            Show = true
                        };
                        await _context.VirtualClass.AddAsync(virtualClass);

                        #endregion TEAMS

                        break;
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new
            {
                url = "",
                Text = _sharedLocalizer["SupportTextSuccesMessageAlert"].Value,
                Title = _sharedLocalizer["SuccesMessageAlert"].Value
            });
        }

        [HttpPost("editar")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> EditVirtualClass(ClassViewModel model)
        {
            var vc = await _context.VirtualClass.Where(x => x.Id == model.Id).FirstOrDefaultAsync();
            if (vc != null)
            {
                vc.JoinUrl = model.Url;
                await _context.SaveChangesAsync();
            }

            return Ok(new
            {
                url = "",
                Text = _sharedLocalizer["SupportTextSuccesMessageAlert"].Value,
                Title = _sharedLocalizer["SuccesMessageAlert"].Value
            });
        }

        [HttpGet("usage")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER_MANAGER_SUPERVISOR + "," + ConstantHelpers.ROLE_SUPPORT)]
        public async Task<IActionResult> UsageClassroom(Guid? id)
        {
            if (id == null) return Ok();

            try
            {
                var now = DateTime.UtcNow;
                var user = await GetCurrentUserAsync();
                var virtualClass = await _context.VirtualClass.Include(x => x.VirtualClassCredential).Where(x => x.Id == id).FirstOrDefaultAsync();

                if (virtualClass == null)
                {
                    return BadRequest("No se encontró la videoconferencia.");
                }

                if (virtualClass.End >= now)
                {
                    return BadRequest("La videoconferencia sigue en curso.");
                }

                var credential = virtualClass.VirtualClassCredential;

                if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX)
                {
                    var config = new WebExCredential()
                    {
                        Password = credential.Password,
                        WebExId = credential.Email
                    };

                    var report = await _webExService.GetAttendeeHistory(config, virtualClass.Identifier);

                    if (report == null)
                    {
                        return BadRequest("No se encontraron registros.");
                    }

                    var result = new
                    {
                        id = virtualClass.Id,
                        title = virtualClass.Name,
                        integration = virtualClass.Integration,
                        date = report.Start.Date.ToString("d"),
                        startTime = report.Start.ToString("dddd, dd MMMM yyyy - HH:mm:ss"),
                        endTime = report.End.ToString("dddd, dd MMMM yyyy - HH:mm:ss"),
                        state = virtualClass.Start > now ? _sharedLocalizer["WaitingClass"].Value : (virtualClass.End < now ? _sharedLocalizer["FinishClass"].Value : _sharedLocalizer["ProcessClass"].Value)
                    };

                    var attendees = report.Participants.Select(x => new
                    {
                        username = x.Name,
                        duration = x.Duration.ToString(@"hh\:mm\:ss"),
                        start = x.Start.ToString("dd/MM/yyyy HH:mm:ss"),
                        end = x.End.ToString("dd/MM/yyyy HH:mm:ss")
                    }).OrderBy(x => x.username).ToList();

                    return Ok(new { virtualclass = result, usage = attendees });
                }

                else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM)
                {
                    var report = await _zoomService.GetReport(virtualClass.Identifier, virtualClass.UserId, virtualClass.Start);

                    if (report == null)
                    {
                        return BadRequest("No se encontraron registros.");
                    }

                    var result = new
                    {
                        id = virtualClass.Id,
                        title = virtualClass.Name,
                        integration = virtualClass.Integration,
                        date = report.Start.Date.ToString("d"),
                        startTime = report.Start.ToString("dddd, dd MMMM yyyy - HH:mm:ss"),
                        endTime = report.End.ToString("dddd, dd MMMM yyyy - HH:mm:ss"),
                        state = virtualClass.Start > now ? _sharedLocalizer["WaitingClass"].Value : (virtualClass.End < now ? _sharedLocalizer["FinishClass"].Value : _sharedLocalizer["ProcessClass"].Value)
                    };

                    var attendees = report.Participants.Select(x => new
                    {
                        username = x.Name,
                        duration = x.Duration.ToString(@"hh\:mm\:ss"),
                        start = x.Start.ToString("dd/MM/yyyy HH:mm:ss"),
                        end = x.End.ToString("dd/MM/yyyy HH:mm:ss")
                    }).OrderBy(x => x.username).ToList();

                    return Ok(new { virtualclass = result, usage = attendees });
                }
                else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.MEET)
                {
                    var start = await _context.VirtualClassLogs.Where(x => x.VirtualClass.Identifier == virtualClass.Identifier).OrderBy(x => x.Start).Select(x => x.Start).FirstOrDefaultAsync();
                    var end = await _context.VirtualClassLogs.Where(x => x.VirtualClass.Identifier == virtualClass.Identifier).OrderByDescending(x => x.End).Select(x => x.End).FirstOrDefaultAsync();

                    var result = new
                    {
                        id = virtualClass.Id,
                        title = virtualClass.Name,
                        integration = virtualClass.Integration,
                        date = start.ToString("d"),
                        startTime = start.ToString("dddd, dd MMMM yyyy - HH:mm:ss"),
                        endTime = end == new DateTime() ? "-" : end.ToString("dddd, dd MMMM yyyy - HH:mm:ss"),
                        state = virtualClass.Start > now ? _sharedLocalizer["WaitingClass"].Value : (virtualClass.End < now ? _sharedLocalizer["FinishClass"].Value : _sharedLocalizer["ProcessClass"].Value)
                    };

                    var attendees = await _context.VirtualClassLogs.Where(x => x.VirtualClass.Identifier == virtualClass.Identifier).OrderBy(x => x.Name).Select(x => new
                    {
                        username = x.Name,
                        duration = x.Duration.ToString(@"hh\:mm\:ss"),
                        start = x.Start.ToString("dd/MM/yyyy HH:mm:ss"),
                        end = x.End == new DateTime() ? "-" : x.End.ToString("dd/MM/yyyy HH:mm:ss")
                    }).ToListAsync();

                    return Ok(new { virtualclass = result, usage = attendees });
                }
                else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.BBB)
                {
                    var start = await _context.VirtualClassLogs.Where(x => x.VirtualClass.Identifier == virtualClass.Identifier).OrderBy(x => x.Start).Select(x => x.Start).FirstOrDefaultAsync();
                    var end = await _context.VirtualClassLogs.Where(x => x.VirtualClass.Identifier == virtualClass.Identifier).OrderByDescending(x => x.End).Select(x => x.End).FirstOrDefaultAsync();

                    var result = new
                    {
                        id = virtualClass.Id,
                        title = virtualClass.Name,
                        integration = virtualClass.Integration,
                        date = start.ToString("d"),
                        startTime = start.ToString("dddd, dd MMMM yyyy - HH:mm:ss"),
                        endTime = end == new DateTime() ? "-" : end.ToString("dddd, dd MMMM yyyy - HH:mm:ss"),
                        state = virtualClass.Start > now ? _sharedLocalizer["WaitingClass"].Value : (virtualClass.End < now ? _sharedLocalizer["FinishClass"].Value : _sharedLocalizer["ProcessClass"].Value)
                    };

                    var attendees = await _context.VirtualClassLogs.Where(x => x.VirtualClass.Identifier == virtualClass.Identifier).OrderBy(x => x.Name).Select(x => new
                    {
                        username = x.Name,
                        duration = x.Duration.ToString(@"hh\:mm\:ss"),
                        start = x.Start.ToString("dd/MM/yyyy HH:mm:ss"),
                        end = x.End == new DateTime() ? "-" : x.End.ToString("dd/MM/yyyy HH:mm:ss")
                    }).ToListAsync();

                    return Ok(new { virtualclass = result, usage = attendees });
                }
                else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.TEAMS)
                {
                    var report = await _teamService.GetReport(credential.Email, credential.Password, virtualClass.Identifier);

                    if (report == null)
                    {
                        return BadRequest("No se encontraron registros.");
                    }

                    var result = new
                    {
                        id = virtualClass.Id,
                        title = virtualClass.Name,
                        integration = virtualClass.Integration,
                        date = report.Start.Date.ToString("d"),
                        startTime = report.Start.ToString("dddd, dd MMMM yyyy - HH:mm:ss"),
                        endTime = report.End.ToString("dddd, dd MMMM yyyy - HH:mm:ss"),
                        state = virtualClass.Start > now ? _sharedLocalizer["WaitingClass"].Value : (virtualClass.End < now ? _sharedLocalizer["FinishClass"].Value : _sharedLocalizer["ProcessClass"].Value)
                    };

                    var attendees = report.Participants.Select(x => new
                    {
                        username = x.Name,
                        duration = x.Duration.ToString(@"hh\:mm\:ss"),
                        start = x.Start.ToString("dd/MM/yyyy HH:mm:ss"),
                        end = x.End.ToString("dd/MM/yyyy HH:mm:ss")
                    }).OrderBy(x => x.username).ToList();

                    return Ok(new { virtualclass = result, usage = attendees });
                }
                else
                {
                    return BadRequest("No hay integración.");
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("list/recorded")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL + "," + ConstantHelpers.ROLE_SUPPORT)]
        public async Task<IActionResult> DownloadRecordedClassroom(Guid id)
        {
            try
            {
                var virtualClass = await _context.VirtualClass.Where(x => x.Id == id).FirstOrDefaultAsync();

                var credential = await _context.VirtualClass.Where(x => x.Id == id).Select(x => x.VirtualClassCredential).FirstOrDefaultAsync();

                if (credential == null)
                {
                    return Ok();
                }

                if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX)
                {
                    var config = new WebExCredential()
                    {
                        Password = credential.Password,
                        WebExId = credential.Email
                    };

                    var result = await _webExService.GetRecordings(config, virtualClass.Identifier);

                    if (result == null) return BadRequest();

                    return Ok(result);
                }
                else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM)
                {
                    var result = await _zoomService.GetMeetingRecordings(virtualClass.Identifier, virtualClass.UserId, virtualClass.Start);

                    if (result == null) return BadRequest();

                    return Ok(result);
                }
                else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.BBB)
                {
                    var result = _bigBlueButonService.GetRecordings(virtualClass.Identifier);

                    if (result == null) return BadRequest();

                    return Ok(result);
                }
                else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.MEET)
                {
                    return Ok();
                }
                else
                {
                    return BadRequest("No hay integración.");
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("list")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> ListClassroom(Guid s)
        {
            try
            {
                var now = DateTime.UtcNow;
                var user = (await GetCurrentUserAsync());

                var result = await _context.VirtualClass.Where(x => x.Content.SectionId == s).OrderByDescending(x => x.End).Select(x => new
                {
                    id = x.Id,
                    title = x.Name,
                    start = x.Start.ToDefaultTimeZone().ToString("HH:mm"),
                    date = x.Start.ToDefaultTimeZone().Date.ToString("d"),
                    StartTime = x.Start.ToDefaultTimeZone(),
                    EndTime = x.End.ToDefaultTimeZone(),
                    state = x.Start > now ? _sharedLocalizer["WaitingClass"].Value : (x.End < now ? _sharedLocalizer["FinishClass"].Value : _sharedLocalizer["ProcessClass"].Value),
                    RecordUrl = "",
                    owner = x.CreatedBy == user.UserName || x.CreatedBy == user.Email,
                    url = x.JoinUrl,
                    integration = x.Integration,
                    timer = x.Start > now ? ((int)x.Start.Subtract(now).TotalSeconds >= 216000 ? 216000 : (int)x.Start.Subtract(now).TotalSeconds) : 0
                }).ToListAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("delete")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> Delete(Guid c, Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                var conference = await _context.VirtualClass.FirstOrDefaultAsync(x => x.Id == c);

                if (conference != null)
                {
                    var credential = await _context.VirtualClass.Where(x => x.Id == c).Select(x => x.VirtualClassCredential).FirstOrDefaultAsync();

                    switch (conference.Integration)
                    {
                        case ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX:
                            var config = new WebExCredential()
                            {
                                Password = credential.Password,
                                WebExId = credential.Email
                            };
                            await _webExService.DeleteMeeting(config, conference.Identifier); break;

                        case ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM:
                            await _zoomService.DeleteMeeting(conference.Identifier); break;

                        case ConstantHelpers.Laurassia.VirtualClass.Integration.MEET:
                            break;

                        case ConstantHelpers.Laurassia.VirtualClass.Integration.BBB:
                            _bigBlueButonService.End(conference.Identifier, conference.JoinUrl);
                            break;

                        case ConstantHelpers.Laurassia.VirtualClass.Integration.TEAMS:
                            await _teamService.DeleteMeeting(credential.Email, credential.Password, conference.Identifier);
                            break;

                        case ConstantHelpers.Laurassia.VirtualClass.Integration.NONE:
                            break;
                    }

                    var conferenceStudents = await _context.VirtualClassStudents.Where(x => x.VirtualClassId == c).ToListAsync();
                    var recordings = await _context.VirtualClassRecordings.Where(x => x.VirtualClassId == c).ToListAsync();
                    var logs = await _context.VirtualClassLogs.Where(x => x.VirtualClassId == c).ToListAsync();
                    var calendar = await _context.Calendars.FirstOrDefaultAsync(x => x.SectionId == s && x.DateBegin == conference.Start && conference.Name == x.Title);

                    if (calendar != null)
                    {
                        _context.Calendars.Remove(calendar);
                    }

                    var classes = await _context.Classes.Where(x => x.VirtualClassId == c).ToListAsync();
                    for (var i = 0; i < classes.Count(); i++)
                    {
                        classes[i].VirtualClassId = null;
                    }

                    _context.VirtualClassLogs.RemoveRange(logs);
                    _context.VirtualClassRecordings.RemoveRange(recordings);
                    _context.VirtualClassStudents.RemoveRange(conferenceStudents);
                    _context.VirtualClass.Remove(conference);
                    await _context.SaveChangesAsync();
                }
                SweetMessage(MessageType.Success, _sharedLocalizer["Information"], _sharedLocalizer["DeleteConfirm"]);
                return RedirectToAction(nameof(IndexTeacher), new { s });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("alumnos/{sectionId}/get")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> GetSectionStudents(Guid sectionId)
        {
            var students = await _context.StudentSections.Where(x => x.SectionId == sectionId && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Select(x => new
            {
                email = x.Student.User.Email,
                displayName = x.Student.User.FullName
            }).ToListAsync();

            return Ok(students);
        }

        [HttpGet("launchclass")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> LaunchClass(Guid s, Guid id, bool shared)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s) && !shared)
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                var url = "";

                var virtualClass = await _context.VirtualClass.Include(x => x.VirtualClassCredential).Where(x => x.Id == id).FirstOrDefaultAsync();

                if (virtualClass == null)
                {
                    return RedirectToAction(nameof(ConferenceController.Index), "Conference", new { s });
                }

                if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.NONE)
                {
                    if (!virtualClass.JoinUrl.Contains("http"))
                    {
                        url = $"https://{virtualClass.JoinUrl}";
                    }
                    else
                    {
                        url = virtualClass.JoinUrl;
                    }
                }
                else
                {
                    if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX)
                    {
                        var config = new WebExCredential()
                        {
                            Password = virtualClass.VirtualClassCredential.Password,
                            WebExId = virtualClass.VirtualClassCredential.Email
                        };

                        if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
                        {
                            var virtualClassStudent = await _context.VirtualClassStudents.Include(x => x.Student).Where(x => x.VirtualClass.Content.SectionId == s && x.VirtualClassId == id && x.StudentId == user.Id).FirstOrDefaultAsync();
                            var name = $"{virtualClassStudent.Student.Name} {virtualClassStudent.Student.PaternalSurname} {virtualClassStudent.Student.MaternalSurname}";
                            var email = ConvertHelpers.ValidEmail(virtualClassStudent.Student.Email, virtualClassStudent.Student.UserName);
                            var password = await _webExService.GetTeleconferenceSession(config, virtualClass.Identifier);

                            url = await _webExService.GetJoinUrlMeeting(config, virtualClass.Identifier, name, email, password);
                        }
                        else
                        {
                            url = await _webExService.GetHostUrlMeeting(config, virtualClass.Identifier);
                        }
                    }
                    else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM)
                    {
                        if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
                        {
                            var virtualClassStudent = await _context.VirtualClassStudents.Where(x => x.VirtualClass.Content.SectionId == s && x.VirtualClassId == id && x.StudentId == user.Id).FirstOrDefaultAsync();

                            if (virtualClassStudent == null)
                            {
                                var requestParameters = new AddMeetingRegistrantRequest()
                                {
                                    email = ConvertHelpers.ValidEmail(user.Email, user.UserName),
                                    last_name = string.IsNullOrEmpty($"{user.PaternalSurname} {user.MaternalSurname}") ? "-" : $"{user.PaternalSurname} {user.MaternalSurname}",
                                    first_name = string.IsNullOrEmpty(user.Name) ? "-" : user.Name
                                };

                                var addRegistrantResult = await _zoomService.AddMeetingRegistrant(requestParameters, virtualClass.Identifier);

                                if (addRegistrantResult != null && !string.IsNullOrEmpty(addRegistrantResult.join_url))
                                {
                                    virtualClassStudent = new VirtualClassStudent()
                                    {
                                        StudentId = user.Id,
                                        Email = requestParameters.email,
                                        VirtualClassId = virtualClass.Id,
                                        Url = addRegistrantResult.join_url
                                    };

                                    await _context.VirtualClassStudents.AddAsync(virtualClassStudent);
                                    await _context.SaveChangesAsync();
                                }
                                else
                                {
                                    url = virtualClass.JoinUrl;
                                }
                            }

                            if (virtualClassStudent == null)
                            {
                                url = virtualClass.JoinUrl;
                            }
                            else
                            {
                                url = virtualClassStudent.Url;
                            }
                        }
                        else if (User.IsInRole(ConstantHelpers.ROLE_TEACHER) && user.Id == virtualClass.VirtualClassCredential.TeacherId)
                        {
                            var meeting = await _zoomService.GetMeeting(virtualClass.Identifier);
                            url = meeting.start_url;
                        }
                        else
                        {
                            url = virtualClass.JoinUrl;
                        }
                    }
                    else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.BBB)
                    {
                        if (virtualClass.Identifier == "" && virtualClass.JoinUrl == "" && virtualClass.RegisterUrl == "")
                        {
                            var meetingId = Guid.NewGuid().ToString();
                            var redirectUrl = $"{Request.Scheme}://{Request.Host.ToUriComponent()}{Request.PathBase.ToUriComponent()}/web/conference/{meetingId}/log";
                            var result = _bigBlueButonService.Create(meetingId, virtualClass.Name, virtualClass.Description, virtualClass.End.Subtract(virtualClass.Start).TotalMinutes, redirectUrl);

                            virtualClass.Identifier = result.MeetingId;
                            virtualClass.RegisterUrl = result.AttendeePw;
                            virtualClass.JoinUrl = result.ModeratorPw;

                            await _context.SaveChangesAsync();
                        }

                        var log = await _context.VirtualClassLogs.Where(x => x.VirtualClassId == virtualClass.Id && x.Name == user.FullName).FirstOrDefaultAsync();

                        if (log == null)
                        {
                            var now = DateTime.UtcNow;
                            log = new VirtualClassLog()
                            {
                                Email = user.Email,
                                Start = now,
                                VirtualClassId = virtualClass.Id,
                                Name = user.FullName
                            };
                            await _context.VirtualClassLogs.AddAsync(log);
                            await _context.SaveChangesAsync();
                        }

                        if (User.IsInRole(ConstantHelpers.ROLE_TEACHER))
                        {

                            url = _bigBlueButonService.Join(virtualClass.Identifier, user.FullName, user.Id, virtualClass.JoinUrl);
                        }
                        else
                        {
                            url = _bigBlueButonService.Join(virtualClass.Identifier, user.FullName, user.Id, virtualClass.RegisterUrl);
                        }
                    }
                    else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.MEET)
                    {
                        var log = await _context.VirtualClassLogs.Where(x => x.VirtualClassId == virtualClass.Id && x.Name == user.FullName).FirstOrDefaultAsync();

                        if (log == null)
                        {
                            var now = DateTime.UtcNow;
                            log = new VirtualClassLog()
                            {
                                Email = user.Email,
                                Start = now,
                                VirtualClassId = virtualClass.Id,
                                Name = user.FullName
                            };
                            await _context.VirtualClassLogs.AddAsync(log);
                            await _context.SaveChangesAsync();
                        }

                        url = virtualClass.JoinUrl;
                    }
                    else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.TEAMS)
                    {
                        url = virtualClass.JoinUrl;
                    }
                }

                return Redirect(url);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction(nameof(ConferenceController.Index), "Home");
            }
        }

        [HttpPost("finalizar/{id}")]
        public async Task<IActionResult> FinishClass(Guid id)
        {
            var virtualClass = await _context.VirtualClass.Where(x => x.Id == id).FirstOrDefaultAsync();

            if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM)
            {
                if (virtualClass != null)
                {
                    var now = DateTime.UtcNow;
                    var time = virtualClass.End.Subtract(now);
                    var seconds = time.TotalSeconds;
                    var value = Convert.ToInt32(seconds) - 0; // delay
                    Thread.Sleep(value * 1000);
                    await _zoomService.FinishMeeting(virtualClass.Identifier);
                }
            }
            else if (virtualClass.Integration == ConstantHelpers.Laurassia.VirtualClass.Integration.BBB)
            {
                _bigBlueButonService.End(virtualClass.Identifier, virtualClass.JoinUrl);
            }

            return Ok();
        }

        [HttpGet("autenticar")]
        public async Task<IActionResult> Login()
        {
            var url = "";
            if (ConstantHelpers.Laurassia.VirtualClass.Integration.HasWebex())
            {
                var user = await GetCurrentUserAsync();

                var credential = await _context.VirtualClassCredentials.Where(x => x.TeacherId == user.Id && x.Site == CORE.Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX.ToString()).FirstOrDefaultAsync();

                if (credential != null)
                {
                    var config = new WebExCredential()
                    {
                        Password = credential.Password,
                        WebExId = credential.Email
                    };

                    url = await _webExService.GetLoginUrlUser(config);
                }
            }

            return Ok(url);
        }

        [HttpGet("{meetingId}/log")]
        public async Task<IActionResult> Log(string meetingId)
        {
            var user = await GetCurrentUserAsync();
            var now = DateTime.UtcNow;

            var vc = await _context.VirtualClass.Where(x => x.Identifier == meetingId).Select(x => new
            {
                id = x.Id,
                sectionId = x.Content.SectionId
            }).FirstOrDefaultAsync();

            var log = await _context.VirtualClassLogs.Where(x => x.VirtualClassId == vc.id && x.Name == user.FullName).FirstOrDefaultAsync();

            if (log == null)
            {
                log = new VirtualClassLog()
                {
                    Email = user.Email,
                    Start = now,
                    End = now,
                    Duration = TimeSpan.Zero,
                    VirtualClassId = vc.id,
                    Name = user.FullName
                };
                await _context.VirtualClassLogs.AddAsync(log);
            }
            else
            {
                log.End = now;
                log.Duration = now.Subtract(log.Start);
            }

            await _context.SaveChangesAsync();

            var url = $"{Request.Scheme}://{Request.Host.ToUriComponent()}{Request.PathBase.ToUriComponent()}/web/course?s={vc.sectionId}";

            return Redirect(url);
        }

        #region admin

        [HttpGet("supervision-clases")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPER + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR + "," + AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
        public ActionResult ClassSupervision() => View();

        [HttpGet("supervision-clases/listar")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPER + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR + "," + AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
        public async Task<IActionResult> ListConsolidated(int draw, int start, int length, Guid? careerId, string teacherId, string course, string section, int state)
        {
            try
            {
                var now = DateTime.UtcNow;
                var query = _context.VirtualClass.AsNoTracking()
                    .Where(x => x.Content.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE)
                    .Where(x => x.End > now)
                    .OrderBy(x => x.Start)
                    .Select(x => new
                    {
                        id = x.Id,
                        name = x.Name,
                        started = x.Start < now,
                        integration = x.Integration,
                        sectionId = x.Content.SectionId,
                        section = x.Content.Section.Code,
                        end = x.End.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        start = x.Start.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        careerId = x.Content.Section.CourseTerm.Course.CareerId,
                        career = x.Content.Section.CourseTerm.Course.Career.Name,
                        teacherId = x.VirtualClassCredential == null ? null : x.VirtualClassCredential.TeacherId,
                        teacher = x.VirtualClassCredential == null ? "-" : x.VirtualClassCredential.Teacher.User.FullName,
                        courseCode = x.Content.Section.CourseTerm.Course.Code,
                        courseName = x.Content.Section.CourseTerm.Course.Name
                    });

                if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                {

                    var user = await GetCurrentUserAsync();
                    var creeerssupervisor = await _context.SupervisorCareers.Where(x => x.UserId == user.Id).ToListAsync();
                    var allcareers = await _context.Careers.ToListAsync();
                    var careers = allcareers.Where(x => creeerssupervisor.Any(v => v.CareerId.HasValue ? v.CareerId.Value == x.Id : true)).Select(x => x.Id).ToList();

                    query = query.Where(x => x.careerId != null && careers.Contains(x.careerId.Value));
                }

                var recordsTotal = await query.CountAsync();

                if (careerId.HasValue)
                {
                    query = query.Where(x => x.careerId == careerId);
                }
                if (!string.IsNullOrEmpty(teacherId))
                {
                    query = query.Where(x => x.teacherId == teacherId);
                }
                if (!string.IsNullOrEmpty(course))
                {
                    query = query.Where(x => x.courseCode.ToUpper().Contains(course.ToUpper()) || x.courseName.ToUpper().Contains(course.ToUpper()));
                }
                if (!string.IsNullOrEmpty(section))
                {
                    query = query.Where(x => x.section.ToUpper().Contains(section.ToUpper()));
                }
                if (state != 0)
                {
                    if (state == 1)
                    {
                        query = query.Where(x => x.started);
                    }
                    else
                    {
                        query = query.Where(x => !x.started);
                    }
                }

                var recordsFiltered = await query.CountAsync();
                var data = await query.Skip(start).Take(length).ToListAsync();

                return Ok(new { draw, data, recordsTotal, recordsFiltered });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        #endregion admin
    }
}
