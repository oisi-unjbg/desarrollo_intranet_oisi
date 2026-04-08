// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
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

namespace AKDEMIC.LAURASSIA.Controllers.Web
{
    [Route("[controller]")]

    public class GeneralAnnouncementController : BaseController
    {
        public GeneralAnnouncementController(
            AkdemicContext context,
            IActionContextAccessor accessor,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
        }

        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var model = new GeneralAnnouncementViewModel(_context);
            await model.LoadAllData();
            return View(model);
        }

        [HttpPost("agregar")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> AddGeneralAnnouncementItem(GeneralAnnouncementViewModel model)
        {
            try
            {
                if (model.DateBegin >= model.DateEnd)
                {
                    return BadRequest(new
                    {
                        Text = _sharedLocalizer["ErrorDate"].Value,
                        Title = _sharedLocalizer["ErrorMessageAlert"].Value
                    });
                }

                var generalAnnouncement = new GeneralAnnouncement
                {
                    Title = model.Title,
                    Content = model.Content,
                    DateBegin = model.DateBegin.ToUtcDateTime(),
                    DateEnd = model.DateEnd.ToUtcDateTime(),
                    Area = _sharedLocalizer["Manager"],
                    Type = model.Type,
                    State = model.State ? "ACT" : "INA",
                    CreatedAt = DateTime.UtcNow
                };

                await _context.GeneralAnnouncements.AddAsync(generalAnnouncement);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Text = _sharedLocalizer["SupportTextSuccesMessageAlert"].Value,
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Url = Url.Action("Index", "GeneralAnnouncement")
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Text = _sharedLocalizer["TextRequiredMessageAlert"].Value,
                    Title = _sharedLocalizer["ConexionErrorMessageAlert"].Value
                });
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("DeleteAnnouncement")]
        public async Task<IActionResult> DeleteAnnouncement(Guid AnnouncementId)
        {
            try
            {
                var GeneralAnnouncement = await _context.GeneralAnnouncements.FindAsync(AnnouncementId);

                _context.GeneralAnnouncements.Remove(GeneralAnnouncement);
                await _context.SaveChangesAsync();
                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["DeleteConfirm"]);
                return RedirectToAction("Index", "GeneralAnnouncement");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, "Error", _sharedLocalizer["DeleteError"]);
                return RedirectToAction("Index", "GeneralAnnouncement");
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("EditGeneralAnnouncement")]
        public async Task<IActionResult> EditGeneralAnnouncement(Guid GeneralAnnouncementId)
        {
            try
            {
                var model = new GeneralAnnouncementViewModel(_context);
                await model.LoadData(GeneralAnnouncementId);
                return View(model);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, "Error", _sharedLocalizer["DeleteError"]);
                return RedirectToAction("Index", "GeneralAnnouncement");
            }
        }

        [HttpPost("EditGeneralAnnouncement")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> EditGeneralAnnouncement(GeneralAnnouncementViewModel model)
        {
            try
            {
                if (model.DateBegin >= model.DateEnd)
                {
                    SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["ErrorDate"]);
                    return RedirectToAction("EditGeneralAnnouncement", new { model.GeneralAnnouncementId });
                }

                var Announcement = await _context.GeneralAnnouncements.FirstOrDefaultAsync(x => x.Id == model.GeneralAnnouncementId);
                Announcement.Title = model.Title;
                Announcement.Content = model.Content;
                Announcement.DateBegin = model.DateBegin.ToUtcDateTime();
                Announcement.DateEnd = model.DateEnd.ToUtcDateTime();
                Announcement.Type = model.Type;
                Announcement.State = model.State ? "ACT" : "INA";

                await _context.SaveChangesAsync();
                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["SupportTextSuccesMessageAlert"]);
                return RedirectToAction("Index", "GeneralAnnouncement");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction("EditGeneralAnnouncement", "GeneralAnnouncement", new { GeneralAnnouncementId = model.GeneralAnnouncementId });
            }
        }
    }
}
