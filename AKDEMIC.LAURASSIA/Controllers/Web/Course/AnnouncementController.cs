// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.LAURASSIA.ViewModels;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using static AKDEMIC.LAURASSIA.Helpers.MessageHelpers;

namespace AKDEMIC.LAURASSIA.Controllers.Web.Course
{
    //[EnableCors("CorsPolicy")]
    [Route("web/announcement")]
    public class AnnouncementController : BaseController
    {
        public AnnouncementController(
            AkdemicContext context,
            IActionContextAccessor accessor,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
        }

        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public IActionResult Index() => View();

        [HttpGet("list")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> ListAllAnnouncement(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                if (User.IsInRole(ConstantHelpers.ROLE_TEACHER))
                {
                    return RedirectToAction(nameof(AnnouncementController.ListAllAnnouncementTeacher), new { s });
                }
                else
                {
                    return View();
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction(nameof(CourseController.Index), "Course", new { s });
            }
        }

        [HttpGet("teacher/list")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER_MANAGER_SUPERVISOR)]
        public async Task<IActionResult> ListAllAnnouncementTeacher(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController), "Home");
                }

                if (User.IsInRole(ConstantHelpers.ROLE_TEACHER))
                {
                    return View();
                }
                else
                {
                    return RedirectToAction(nameof(ListAllAnnouncement), new { s });
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction(nameof(CourseController.Index), "Course", new { s });
            }
        }

        [HttpPost("additem")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> AddAnnouncementItem(AnnouncementViewModel model)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, model.SectionId))
                {
                    return BadRequest("No pertenece a la sección");
                }

                if (model.DateBegin >= model.DateEnd)
                {
                    SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["ErrorDate"]);
                    return RedirectToAction(nameof(ListAllAnnouncementTeacher),
                        new { s = model.SectionId });
                }

                var announcement = new SectionAnnouncement
                {
                    Title = model.Title,
                    Content = model.Content,
                    DateBegin = model.DateBegin.ToUtcDateTime(),
                    UserId = user.Id,
                    DateEnd = model.DateEnd.ToUtcDateTime(),
                    State = model.State ?? ConstantHelpers.ESTADO_INACTIVO,
                    SectionId = model.SectionId
                };
                await _context.SectionAnnouncements.AddAsync(announcement);
                await _context.SaveChangesAsync();
                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["SupportTextSuccesMessageAlert"]);

                return RedirectToAction(nameof(ListAllAnnouncementTeacher), new { s = model.SectionId });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction(nameof(ListAllAnnouncementTeacher), new { s = model.SectionId });
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        [HttpGet("add")]
        public async Task<IActionResult> AddAnnouncement(Guid s, Guid? a)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController), "Home");
                }

                var viewModel = new ViewModels.Announcement.AnnouncementViewModel();

                if (a.HasValue)
                {
                    var obj = await _context.SectionAnnouncements.FirstOrDefaultAsync(x => x.Id == a.Value);

                    if (obj != null)
                    {
                        viewModel.AnnouncementId = obj.Id;
                        viewModel.SectionId = obj.SectionId;
                        viewModel.Title = obj.Title;
                        viewModel.Content = obj.Content;
                        viewModel.State = obj.State;
                        viewModel.DateBegin = obj.DateBegin.ToDefaultTimeZone();
                        viewModel.DateEnd = obj.DateEnd.ToDefaultTimeZone();
                        return View(viewModel);
                    }
                }
                viewModel.DateBegin = DateTime.UtcNow.ToDefaultTimeZone();
                viewModel.DateEnd = DateTime.UtcNow.AddDays(1).ToDefaultTimeZone();

                return View(viewModel);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction(nameof(CourseController.Index), "Course", new { s });
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        [HttpPost("add")]
        public async Task<IActionResult> AddAnnouncement(ViewModels.Announcement.AnnouncementViewModel viewModel)
        {
            try
            {
                //if (!ModelState.IsValid)
                //{
                //    SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"],
                //        _sharedLocalizer["TextRequiredMessageAlert"]);
                //    return RedirectToAction(nameof(AddAnnouncement),
                //        new { s = viewModel.SectionId, a = viewModel.AnnouncementId });
                //}

                if (viewModel.DateBegin >= viewModel.DateEnd)
                {
                    SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["ErrorDate"]);
                    return RedirectToAction(nameof(AddAnnouncement),
                        new { s = viewModel.SectionId, a = viewModel.AnnouncementId });
                }

                var user = await GetCurrentUserAsync();

                SectionAnnouncement Announcement = null;

                if (!viewModel.AnnouncementId.HasValue)
                {
                    Announcement = new SectionAnnouncement();
                    await _context.SectionAnnouncements.AddAsync(Announcement);
                }
                else
                {
                    Announcement = await _context.SectionAnnouncements.FirstOrDefaultAsync(x => x.Id == viewModel.AnnouncementId.Value);
                }

                Announcement.Title = viewModel.Title;
                Announcement.Content = viewModel.Content;
                Announcement.DateBegin = viewModel.DateBegin.ToUtcDateTime();
                Announcement.UserId = user.Id;
                Announcement.DateEnd = viewModel.DateEnd.ToUtcDateTime();
                Announcement.State = string.IsNullOrEmpty(viewModel.State)
                    ? ConstantHelpers.ESTADO_INACTIVO
                    : viewModel.State;
                Announcement.SectionId = viewModel.SectionId;

                await _context.SaveChangesAsync();

                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["SupportTextSuccesMessageAlert"]);
                return RedirectToAction(nameof(ListAllAnnouncementTeacher), new { s = viewModel.SectionId });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction(nameof(ListAllAnnouncementTeacher), new { s = viewModel.SectionId });
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        [HttpGet("delete")]
        public async Task<IActionResult> DeleteAnnouncement(Guid a, Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController), "Home");
                }

                var obj = await _context.SectionAnnouncements.FirstOrDefaultAsync(x => x.Id == a);
                if (obj != null)
                {
                    _context.Remove(obj);
                    await _context.SaveChangesAsync();
                }

                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["DeleteConfirm"]);
                return RedirectToAction(nameof(ListAllAnnouncementTeacher), new { s });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction(nameof(ListAllAnnouncementTeacher), new { s });
            }
        }

        //~~~~~~~~~~~~~~~~~~~~ in-house services

        [HttpGet("listbysection")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> ListBySection(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s) && !User.IsInRole(ConstantHelpers.ROLE_SUPERVISOR))
                {
                    return BadRequest();
                }

                if (User.IsInRole(ConstantHelpers.ROLE_MANAGER) || User.IsInRole(ConstantHelpers.ROLE_MANAGER_LAURASSIA))
                {
                    var result = await _context.SectionAnnouncements
                        .AsNoTracking()
                        .Where(x => x.SectionId == s && x.State == ConstantHelpers.STATE_ACTIVE && (DateTime.UtcNow <= x.DateBegin || DateTime.UtcNow <= x.DateEnd))
                        .OrderByDescending(x => x.DateBegin)
                        .Select(x => new
                        {
                            id = x.Id,
                            title = x.Title,
                            content = x.Content,
                            teacher = $"{x.User.RawFullName}",
                            dateBegin = $"{x.DateBegin.ToDefaultTimeZone():dddd} {x.DateBegin.ToDefaultTimeZone().Day} {x.DateBegin.ToDefaultTimeZone():MMMM}, {x.DateBegin.ToDefaultTimeZone().Year}",
                            dateEnd = $"{x.DateEnd.ToDefaultTimeZone():dddd} {x.DateEnd.ToDefaultTimeZone().Day} {x.DateEnd.ToDefaultTimeZone():MMMM}, {x.DateEnd.ToDefaultTimeZone().Year}"
                        }).Take(1).ToListAsync();

                    return Ok(result);
                }
                else if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
                {
                    var result = await _context.SectionAnnouncements
                        .AsNoTracking()
                        .Where(x => x.SectionId == s && x.State == ConstantHelpers.STATE_ACTIVE && (DateTime.UtcNow <= x.DateBegin || DateTime.UtcNow <= x.DateEnd))
                        .OrderByDescending(x => x.DateBegin)
                        .Select(x => new
                        {
                            id = x.Id,
                            title = x.Title,
                            content = x.Content,
                            teacher = $"{x.User.RawFullName}",
                            dateBegin = $"{x.DateBegin.ToDefaultTimeZone():dddd} {x.DateBegin.ToDefaultTimeZone().Day} {x.DateBegin.ToDefaultTimeZone():MMMM},{x.DateBegin.ToDefaultTimeZone().Year}",
                            dateEnd = $"{x.DateEnd.ToDefaultTimeZone():dddd} {x.DateEnd.ToDefaultTimeZone().Day} {x.DateEnd.ToDefaultTimeZone():MMMM}, {x.DateEnd.ToDefaultTimeZone().Year}"
                        }).Take(1).ToListAsync();

                    return Ok(result);
                }
                else
                {
                    var result = await _context.SectionAnnouncements
                        .AsNoTracking()
                        .Where(x => x.SectionId == s && x.State == ConstantHelpers.STATE_ACTIVE && (DateTime.UtcNow <= x.DateBegin || DateTime.UtcNow <= x.DateEnd))
                        .OrderByDescending(x => x.DateBegin)
                        .Select(x => new
                        {
                            id = x.Id,
                            title = x.Title,
                            content = x.Content,
                            teacher = $"{x.User.RawFullName}",
                            dateBegin = $"{x.DateBegin.ToDefaultTimeZone():dddd} {x.DateBegin.ToDefaultTimeZone().Day} {x.DateBegin.ToDefaultTimeZone():MMMM}, {x.DateBegin.ToDefaultTimeZone().Year}",
                            dateEnd = $"{x.DateEnd.ToDefaultTimeZone():dddd} {x.DateEnd.ToDefaultTimeZone().Day} {x.DateEnd.ToDefaultTimeZone():MMMM}, {x.DateEnd.ToDefaultTimeZone().Year}"
                        }).Take(1).ToListAsync();

                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("general/list")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> ListGeneralAnnouncement()
        {
            try
            {
                if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
                {
                    var result = await _context.GeneralAnnouncements.Where(
                               x => x.State == ConstantHelpers.STATE_ACTIVE &&
                                    x.DateBegin < DateTime.UtcNow &&
                                    x.DateEnd > DateTime.UtcNow &&
                                    (x.Type == ConstantHelpers.ROLE_STUDENT || x.Type == ConstantHelpers.ROLE_BOTH))
                            .OrderByDescending(x => x.DateBegin)
                            .Select(x => new
                            {
                                id = x.Id,
                                title = x.Title,
                                content = x.Content,
                                area = x.Area,
                                dateBegin = $"{x.DateBegin.ToDefaultTimeZone():dddd} {x.DateBegin.ToDefaultTimeZone().Day} {x.DateBegin.ToDefaultTimeZone():MMMM}, {x.DateBegin.ToDefaultTimeZone().Year}"
                            }).ToListAsync();

                    return Ok(result);
                }
                else
                {
                    var result = await _context.GeneralAnnouncements.Where(
                                x => x.State == ConstantHelpers.STATE_ACTIVE &&
                                    x.DateBegin < DateTime.UtcNow &&
                                    x.DateEnd > DateTime.UtcNow &&
                                    (x.Type == ConstantHelpers.ROLE_TEACHER || x.Type == ConstantHelpers.ROLE_BOTH))
                            .OrderByDescending(x => x.DateBegin)
                            .Select(x => new
                            {
                                id = x.Id,
                                title = x.Title,
                                content = x.Content,
                                area = x.Area,
                                dateBegin = $"{x.DateBegin.ToDefaultTimeZone():dddd} {x.DateBegin.ToDefaultTimeZone().Day} {x.DateBegin.ToDefaultTimeZone():MMMM}, {x.DateBegin.ToDefaultTimeZone().Year}"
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
        public async Task<IActionResult> ListAllBySection(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                var data = await _context.SectionAnnouncements.Include(x => x.User).Where(x => x.SectionId == s).ToListAsync();

                if (User.IsInRole(ConstantHelpers.ROLE_MANAGER) || User.IsInRole(ConstantHelpers.ROLE_MANAGER_LAURASSIA))
                {
                    var result = data.Where(x => x.State == "ACT" && DateTime.UtcNow <= x.DateEnd).Select(x => new
                    {
                        id = x.Id,
                        title = x.Title,
                        content = x.Content,
                        teacher = $"{x.User.RawFullName}",
                        date = x.DateBegin.ToDefaultTimeZone(),
                        dateBegin = $"{x.DateBegin.ToDefaultTimeZone():dddd} {x.DateBegin.ToDefaultTimeZone().Day} {x.DateBegin.ToDefaultTimeZone():MMMM}, {x.DateBegin.ToDefaultTimeZone().Year}",
                        dateEnd = $"{x.DateEnd.ToDefaultTimeZone():dddd} {x.DateEnd.ToDefaultTimeZone().Day} {x.DateEnd.ToDefaultTimeZone():MMMM}, {x.DateEnd.ToDefaultTimeZone().Year}",
                        enable = x.State
                    }).OrderByDescending(x => x.date).ToList();

                    return Ok(result);
                }
                else if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
                {
                    var now = DateTime.UtcNow;

                    var result = data.Where(x => x.State == "ACT" && now <= x.DateEnd).Select(x => new
                    {
                        id = x.Id,
                        title = x.Title,
                        content = x.Content,
                        date = x.DateBegin.ToDefaultTimeZone(),
                        teacher = $"{x.User.RawFullName}",
                        dateBegin = $"{x.DateBegin.ToDefaultTimeZone():dddd} {x.DateBegin.ToDefaultTimeZone().Day} {x.DateBegin.ToDefaultTimeZone():MMMM}, {x.DateBegin.ToDefaultTimeZone().Year}",
                        dateEnd = $"{x.DateEnd.ToDefaultTimeZone():dddd} {x.DateEnd.ToDefaultTimeZone().Day} {x.DateEnd.ToDefaultTimeZone():MMMM}, {x.DateEnd.ToDefaultTimeZone().Year}",
                        enable = x.State
                    }).OrderByDescending(x => x.date).ToList();

                    return Ok(result);
                }
                else
                {
                    var result = data.OrderByDescending(x => x.DateBegin)
                        .Select(x => new
                        {
                            id = x.Id,
                            title = x.Title,
                            content = x.Content,
                            teacher = $"{x.User.RawFullName}",
                            dateBegin = $"{x.DateBegin.ToDefaultTimeZone():dddd} {x.DateBegin.ToDefaultTimeZone().Day} {x.DateBegin.ToDefaultTimeZone():MMMM}, {x.DateBegin.ToDefaultTimeZone().Year}",
                            dateEnd = $"{x.DateEnd.ToDefaultTimeZone():dddd} {x.DateEnd.ToDefaultTimeZone().Day} {x.DateEnd.ToDefaultTimeZone():MMMM}, {x.DateEnd.ToDefaultTimeZone().Year}",
                            enable = x.State
                        }).ToList();
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }
    }
}
