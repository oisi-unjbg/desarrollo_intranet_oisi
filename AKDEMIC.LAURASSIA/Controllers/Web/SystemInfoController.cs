// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AKDEMIC.LAURASSIA.Controllers.Web
{
    //[EnableCors("CorsPolicy")]
    [Route("web/[controller]")]
    public class SystemInfoController : BaseController
    {
        public SystemInfoController(
            AkdemicContext context,
            IActionContextAccessor accessor,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager) { }

        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        [HttpGet("generalAnnouncements")]
        public async Task<IActionResult> GetGeneralAnnouncement()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return BadRequest();
            }

            var origin_system = !string.IsNullOrEmpty(Request.Cookies["system"]) ? Request.Cookies["system"] : "";

            if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
            {
                var result = await _context.GeneralAnnouncements.Where(x => x.State == ConstantHelpers.STATE_ACTIVE &&
                                                                           x.DateBegin < DateTime.UtcNow &&
                                                                           x.DateEnd > DateTime.UtcNow &&
                                                                           (x.Type == ConstantHelpers.ROLE_STUDENT || x.Type == ConstantHelpers.ROLE_BOTH)).OrderByDescending(x => x.DateBegin)
                .Select(x => new
                {
                    id = x.Id,
                    title = x.Title,
                    content = x.Content,
                    area = x.Area,
                    dateBegin = x.DateBegin.ToDefaultTimeZone().ToString("dddd") + " " + x.DateBegin.ToDefaultTimeZone().Day + " " + x.DateBegin.ToDefaultTimeZone().ToString("MMMM") + " , " + x.DateBegin.ToDefaultTimeZone().Year
                }).Take(2).ToListAsync();

                return Ok(result);
            }
            else
            {
                var result = await _context.GeneralAnnouncements.Where(x => x.State == ConstantHelpers.STATE_ACTIVE &&
                                                                           x.DateBegin < DateTime.UtcNow &&
                                                                           x.DateEnd > DateTime.UtcNow &&
                                                                           (x.Type == ConstantHelpers.ROLE_TEACHER || x.Type == ConstantHelpers.ROLE_BOTH)).OrderByDescending(x => x.DateBegin)
                .Select(x => new
                {
                    id = x.Id,
                    title = x.Title,
                    content = x.Content,
                    area = x.Area,
                    dateBegin = x.DateBegin.ToDefaultTimeZone().ToString("dddd") + " " + x.DateBegin.ToDefaultTimeZone().Day + " " + x.DateBegin.ToDefaultTimeZone().ToString("MMMM") + " , " + x.DateBegin.ToDefaultTimeZone().Year
                }).Take(2).ToListAsync();

                return Ok(result);
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        [HttpGet("manuals")]
        public async Task<IActionResult> GetManual()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return new JsonResult("");
            }

            if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
            {
                var result = await _context.Manuals.Where(x => x.Type == ConstantHelpers.ROLE_STUDENT || x.Type == ConstantHelpers.ROLE_ALL)
                .Select(x => new
                {
                    id = x.Id,
                    title = x.Title,
                    type = x.Type,
                    content = x.Content
                }).Take(2).ToListAsync();

                return new JsonResult(result);
            }
            else
            {
                var result = await _context.Manuals.Where(x => x.Type == ConstantHelpers.ROLE_TEACHER || x.Type == ConstantHelpers.ROLE_ALL)
                .Select(x => new
                {
                    id = x.Id,
                    title = x.Title,
                    type = x.Type,
                    content = x.Content
                }).Take(2).ToListAsync();

                return new JsonResult(result);
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        [HttpGet("allgeneralannouncements")]
        public async Task<IActionResult> GetAllGeneralAnnouncement()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return new JsonResult("");
            }

            if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
            {
                var result = await _context.GeneralAnnouncements.Where(x => x.State == ConstantHelpers.STATE_ACTIVE && x.DateBegin < DateTime.UtcNow && x.DateEnd > DateTime.UtcNow && (x.Type == ConstantHelpers.ROLE_STUDENT || x.Type == ConstantHelpers.ROLE_ALL)).OrderByDescending(x => x.DateBegin)
                    .Select(x => new
                    {
                        id = x.Id,
                        title = x.Title,
                        content = x.Content,
                        area = x.Area,
                        dateBegin = x.DateBegin.ToDefaultTimeZone().ToString("dddd") + " " + x.DateBegin.ToDefaultTimeZone().Day + " " + x.DateBegin.ToDefaultTimeZone().ToString("MMMM") + " , " + x.DateBegin.ToDefaultTimeZone().Year
                    }).ToListAsync();
                return new JsonResult(result);
            }
            else
            {
                var result = await _context.GeneralAnnouncements.Where(x => x.State == ConstantHelpers.STATE_ACTIVE && x.DateBegin < DateTime.UtcNow && x.DateEnd > DateTime.UtcNow && (x.Type == ConstantHelpers.ROLE_TEACHER || x.Type == ConstantHelpers.ROLE_ALL)).OrderByDescending(x => x.DateBegin)
                    .Select(x => new
                    {
                        id = x.Id,
                        title = x.Title,
                        content = x.Content,
                        area = x.Area,
                        dateBegin = x.DateBegin.ToDefaultTimeZone().ToString("dddd") + " " + x.DateBegin.ToDefaultTimeZone().Day + " " + x.DateBegin.ToDefaultTimeZone().ToString("MMMM") + " , " + x.DateBegin.ToDefaultTimeZone().Year
                    }).ToListAsync();
                return new JsonResult(result);
            }
        }
    }
}
