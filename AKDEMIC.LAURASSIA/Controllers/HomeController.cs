// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.LAURASSIA.Controllers.Web;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.LAURASSIA.Services;
using AKDEMIC.LAURASSIA.ViewModels.Home;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using static AKDEMIC.LAURASSIA.Helpers.MessageHelpers;
using IEmailSender = AKDEMIC.LAURASSIA.Services.Email.IEmailSender;

namespace AKDEMIC.LAURASSIA.Controllers
{
    [Route("home")]
    [Authorize]
    //[EnableCors("CorsPolicy")]
    public class HomeController : BaseController
    {
        private readonly IEmailSender _emailSender;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        public HomeController(
            AkdemicContext context,
            IEmailSender emailSender,
            IActionContextAccessor accessor,
            IWebHostEnvironment hostingEnvironment,
            UserManager<ApplicationUser> userManager,
             IHttpContextAccessor httpContextAccessor,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _emailSender = emailSender;
            _httpContextAccessor = httpContextAccessor;
            _storageCredentials = storageCredentials;
        }

        [HttpGet("/")]
        public async Task<IActionResult> Index(bool locked)
        {
            var user = await GetCurrentUserAsync();
            if (user == null)
            {
                return RedirectToAction(nameof(AccountController.Login), "Account");
            }

            if (User.IsInRole(ConstantHelpers.ROLE_SUPPORT))
            {
                return RedirectToAction(nameof(SupportController.Home), "Support");
            }

            if (User.IsInRole(AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES) || User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
            {
                return RedirectToAction(nameof(HomeController.Empty));
            }

            if (User.IsInRole(ConstantHelpers.ROLE_MANAGER) || User.IsInRole(ConstantHelpers.ROLE_MANAGER_LAURASSIA) || User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPER))
            {
                return RedirectToAction(nameof(SupportController.Notification), "Support");
            }

            var origin_system = !string.IsNullOrEmpty(Request.Cookies["system"]) ? Request.Cookies["system"] : "";
            var model = new NewViewModel(_context);

            await model.LoadData();

            if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
            {
                model.BeginningAnnouncements = model.BeginningAnnouncements.Where(x => x.BeginningAnnouncementRoles.Any(y => y.Role.Name == ConstantHelpers.ROLE_STUDENT)).ToList();

                if (locked)
                {
                    SweetMessage(MessageType.Warning, "Acceso denegado", "Hay una encuesta pendiente");
                }

                return View(model);
            }
            if (User.IsInRole(ConstantHelpers.ROLE_TEACHER))
            {
                model.BeginningAnnouncements = model.BeginningAnnouncements.Where(x => x.BeginningAnnouncementRoles.Any(y => y.Role.Name == ConstantHelpers.ROLE_TEACHER)).ToList();

                if (locked)
                {
                    SweetMessage(MessageType.Warning, "Acceso denegado", "Hay una encuesta pendiente");
                }

                return View(model);
            }

            return RedirectToAction("AccessDenied", "Home");
        }

        [HttpGet("profile")]
        public async Task<IActionResult> ProfileUser()
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var model = new ProfileViewModel();
                model.LoadData(user);
                return View(model);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost("profile")]
        public async Task<IActionResult> ProfileUser(ProfileViewModel model)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                model.Name = user.Name;
                model.PaternalSurname = user.PaternalSurname;
                model.MaternalSurname = user.MaternalSurname;
                model.UserName = user.UserName;
                model.BirthDate = user.BirthDate.Date.ToString();

                if (!string.IsNullOrEmpty(model.CurrentPassword) && !string.IsNullOrEmpty(model.Password))
                {
                    var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.Password);
                    if (!result.Succeeded)
                    {
                        SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["WrongCurrentPassword"]);
                        return View(model);
                    }
                }
                if (model.Picture != null)
                {
                    var path = "";
                    var extension = Path.GetExtension(model.Picture.FileName);
                    var storage = new CloudStorageService(_storageCredentials);
                    path = await storage.UploadFile(model.Picture.OpenReadStream(), ConstantHelpers.CONTENT_USER_PROFILE, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);
                    user.Picture = string.IsNullOrEmpty(path) ? null : path;
                }
                user.Address = model.Address;
                user.PhoneNumber = model.PhoneNumber;
                await _context.SaveChangesAsync();
                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["ProfileTextSuccesMessageAlert"]);
                return RedirectToAction(nameof(ProfileUser));
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction("Index", "Home");
            }
        }
        [HttpGet("culture/set")]
        [AllowAnonymous]
        public IActionResult SetCulture(string culture, string returnUrl)
        {
            culture = $"c={culture}|uic={culture}";
            Response.Cookies.Append(CookieRequestCultureProvider.DefaultCookieName, culture, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                HttpOnly = false,
                Secure = false,
                IsEssential = true
            });
            return LocalRedirect(returnUrl);
        }

        [HttpGet("system/change")]
        [AllowAnonymous]
        public IActionResult ChangeSystem(string returnUrl, string system = "")
        {
            Response.Cookies.Append("system", system, new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) });
            return LocalRedirect(returnUrl);
        }

        [HttpGet("mail")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL_BUT_STUDENT)]
        public IActionResult Mail() => View();

        [HttpPost("sendmail")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL_BUT_STUDENT)]
        public async Task<IActionResult> SendMail(List<string> to, string subject, string body, Guid optionSelectedId)
        {
            try
            {
                var section = await _context.Sections.Where(x => x.Id == optionSelectedId).Select(x => $"{x.CourseTerm.Course.Code} {x.CourseTerm.Course.Name} {x.Code}").FirstOrDefaultAsync();

                subject = $"{subject} - {section}";

                var user = await GetCurrentUserAsync();
                var image = $"{Request.Scheme}://{Request.Host}/images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo.png";
                await _emailSender.SendEmailConsultUserToUserAsync(image, to.Where(x => ConvertHelpers.IsValidEmail(x)).ToList(), subject, $"{user.FullName}", body, $"{user.FullName}", user.Email);
                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["SendMailMessage"]);
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction("Index", "Home");
            }
        }

        public IActionResult MailProfessor() => View();

        [AllowAnonymous]
        [HttpGet("/documentos/{*path}")]
        [HttpGet("/archivos/{*path}")]
        public async Task DownloadImage(string path)
        {
            path = path.Replace("%2F", "/");

            using var mem = new MemoryStream();
            var storage = new CloudStorageService(_storageCredentials);
            await storage.TryDownload(mem, "", path);
            var fileName = Path.GetFileName(path);
            var text = $"inline;filename=\"{fileName.Normalize().FileFormat()}\"";

            HttpContext.Features.Get<IHttpBodyControlFeature>().AllowSynchronousIO = true;

            HttpContext.Response.Headers["Content-Disposition"] = text;
            mem.Position = 0;
            mem.CopyTo(HttpContext.Response.Body);
        }

        [HttpGet("/reportes")]
        public IActionResult Empty()
        {
            return View();
        }

        [HttpGet("/acceso-denegado")]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpGet("/reset/{user}")]
        public async Task<IActionResult> Reset(string username)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.UserName == username);
            var code = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, code, "Enchufate.2020"); 
            return Ok();
        }
    }
}
