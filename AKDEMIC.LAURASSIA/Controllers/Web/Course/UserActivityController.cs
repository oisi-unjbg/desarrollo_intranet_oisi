// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models;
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
    [Route("web/useractivity")]
    public class UserActivityController : BaseController
    {
        public UserActivityController(AkdemicContext context,
            IActionContextAccessor accessor,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
        }

        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public IActionResult Index() => View();

        //~~~~~~~~~~~~~~~~~~~~ in-house services

        [Authorize]
        [HttpGet("connect")]
        public async Task<IActionResult> Connect(string connectionId)
        {
            try
            {
                if (!string.IsNullOrEmpty(connectionId))
                {
                    var user = await GetCurrentUserAsync();
                    var UserConnection = _context.Connections.Add(new Connection { Code = connectionId, UserId = user.Id });
                    //user.IsActive = true;
                    await _context.SaveChangesAsync();
                    return Ok();
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpGet("add")]
        public Task AddLogin(/*Guid? s*/)
        {
            //try
            //{
            //var user = await GetCurrentUserAsync();
            //var _login = _context.Logins.AsQueryable();

            //_login = _login.Where(x => x.UserId == user.Id).OrderByDescending(x => x.DateLogin);

            //var login = _login.FirstOrDefault();

            //if (login == null)
            //{
            //    var Ip = Request.HttpContext.Connection.RemoteIpAddress.ToString();
            //    var Ua = Request.Headers["User-Agent"];

            //    login = new Login()
            //    {
            //        Id = Guid.NewGuid().ToString(),
            //        DateLogin = DateTime.UtcNow.ToDefaultTimeZone(),
            //        DateLogout = DateTime.UtcNow.ToDefaultTimeZone(),
            //        UserId = user.Id,
            //        Ip = Ip,
            //        Ua = Ua,
            //        SectionId = s
            //    };

            //    await _context.Logins.AddAsync(login);
            //    await _context.SaveChangesAsync();
            //}
            //    return Ok();
            //}
            //catch (Exception ex)
            //{
            //    var user = User.Identities.Select(x => x.Name).FirstOrDefault();
            //    LogMessage(ex, user, Request);
            //    return BadRequest(ex.Message);
            //}
            return null;
        }

        [Authorize]
        [HttpGet("close")]
        public Task CloseLogin(/*Guid? s*/)
        {
            return null;
            //try
            //{
            //var user = await GetCurrentUserAsync();
            //var login = _context.Logins.AsQueryable();
            //var countconnection = 0;

            //login = login.Where(x => x.UserId == user.Id).OrderByDescending(x => x.DateLogin);
            //countconnection = _context.Connections.Count(x => x.UserId == user.Id);

            //var _login = login.FirstOrDefault();
            //if (_login == null)
            //{
            //    var Ip = Request.HttpContext.Connection.RemoteIpAddress.ToString();
            //    var Ua = Request.Headers["User-Agent"];

            //    _login = new Login()
            //    {
            //        Id = Guid.NewGuid().ToString(),
            //        DateLogin = DateTime.UtcNow.ToDefaultTimeZone(),
            //        DateLogout = DateTime.UtcNow.ToDefaultTimeZone(),
            //        UserId = user.Id,
            //        Ip = Ip,
            //        Ua = Ua,
            //        SectionId = s
            //    };
            //    await _context.Logins.AddAsync(_login);
            //}
            //_login.DateLogout = DateTime.UtcNow.ToDefaultTimeZone();

            //await _context.SaveChangesAsync();
            //    return Ok();
            //}
            //catch (Exception ex)
            //{
            //    var user = User.Identities.Select(x => x.Name).FirstOrDefault();
            //    LogMessage(ex, user, Request);
            //    return BadRequest(ex.Message);
            //}
        }

        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("list")]
        public async Task<IActionResult> ListUserActivity()
        {
            try
            {
                var result = await _context.Users.Include(x => x.Connections).Select(x => new
                {
                    userId = x.Id,
                    username = x.UserName,
                    name = $"{x.FullName}",
                    email = x.Email,
                    state = x.Connections.Count > 0 ? true : false,
                    roles = _context.UserRoles.Where(y => y.UserId == x.Id).Join(
                        _context.Roles,
                        ur => ur.RoleId,
                        r => r.Id,
                        (ur, r) => new { UserRole = ur, Role = r }).Select(y => new
                        {
                            y.Role.Name
                        })
                }).Skip(0).Take(5).ToListAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }
    }
}
