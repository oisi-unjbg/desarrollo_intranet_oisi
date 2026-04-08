// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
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

namespace AKDEMIC.LAURASSIA.Controllers.Web.Course
{
    //[EnableCors("CorsPolicy")]
    [Route("web/schedule")]
    public class ScheduleController : BaseController
    {
        public ScheduleController(
            AkdemicContext context,
            IActionContextAccessor accessor,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager) { }

        //~~~~~~~~~~~~~~~~~~~~ in-house services

        [HttpGet("listbysection")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public IActionResult ListBySection(Guid s)
        {
            try
            {
                if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
                {
                    var result = _context.SectionSchedules.Include(x => x.Schedule).Where(x => x.SectionId == s).
                        Select(x => new
                        {
                            scheduleId = x.ScheduleId,
                            sectionId = x.SectionId,
                            hInicio = $"{x.Schedule.HBegin.Hours}:{x.Schedule.HBegin.Minutes}",
                            hfin = $"{x.Schedule.HEnd.Hours}:{x.Schedule.HEnd.Minutes}",
                            dayString = x.Schedule.DayString
                        });
                    return Ok(result);
                }
                else
                {
                    var result = _context.SectionSchedules.Include(x => x.Schedule).Where(x => x.SectionId == s).
                        Select(x => new
                        {
                            scheduleId = x.ScheduleId,
                            sectionId = x.SectionId,
                            hInicio = $"{x.Schedule.HBegin.Hours}:{x.Schedule.HBegin.Minutes}",
                            hfin = $"{x.Schedule.HEnd.Hours}:{x.Schedule.HEnd.Minutes}",
                            dayString = x.Schedule.DayString
                        });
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
