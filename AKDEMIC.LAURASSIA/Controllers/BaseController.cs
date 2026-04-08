// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.LAURASSIA.Attributes;
using AKDEMIC.LAURASSIA.Extensions;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.LAURASSIA.Hubs;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Primitives;

namespace AKDEMIC.LAURASSIA.Controllers
{
    [StudentAuthorizationAttribute]
    public class BaseController : Controller
    {
        protected readonly AkdemicContext _context;
        protected readonly IActionContextAccessor _accessor;
        protected readonly IWebHostEnvironment _hostingEnvironment;
        protected readonly UserManager<ApplicationUser> _userManager;
        protected readonly IHubContext<LaurassiaHub> _chatHubContext;
        protected readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        protected async Task<ApplicationUser> GetCurrentUserAsync()
        {
            return await _userManager.GetUserAsync(HttpContext.User);
            //return await _context.Users.FirstOrDefaultAsync(x => x.UserName == "01121087");
        }

        protected BaseController() { }

        protected BaseController(IActionContextAccessor accessor, IWebHostEnvironment hostingEnvironment, AkdemicContext context, IStringLocalizer<SharedResource> sharedLocalizer, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _accessor = accessor;
            _userManager = userManager;
            _sharedLocalizer = sharedLocalizer;
            _hostingEnvironment = hostingEnvironment;
        }

        protected BaseController(IActionContextAccessor accessor, IWebHostEnvironment hostingEnvironment, AkdemicContext context, IStringLocalizer<SharedResource> sharedLocalizer, UserManager<ApplicationUser> userManager, IHubContext<LaurassiaHub> chatHubContext)
        {
            _context = context;
            _accessor = accessor;
            _userManager = userManager;
            _chatHubContext = chatHubContext;
            _sharedLocalizer = sharedLocalizer;
            _hostingEnvironment = hostingEnvironment;
        }

        protected void LogMessage(Exception ex)
        {
            if (ex == null) return;

            var user = _accessor.ActionContext.HttpContext.User.Identities.Select(x => x.Name).FirstOrDefault();
            var request = _accessor.ActionContext.HttpContext.Request;

            StreamWriter sw = null;
            try
            {
                var path = Path.Combine(_hostingEnvironment.WebRootPath, "log/Log.txt");
                sw = System.IO.File.AppendText(path);

                var line = Environment.NewLine;
                var username = $"{line}User: {user}";
                var trace = $"{line}Trace: {ex.StackTrace}";
                if (ex.InnerException != null) trace = $"{trace}{line}Detail: {ex.InnerException.Message}";
                var message = $"{line}Message: {ex.Message}";
                var method = $"{line}Method: {request.Method}";
                var size = $"{line}Size: {request.ContentLength.ToFileSize()}";

                if (request.ContentLength != null)
                {
                    size = $"{size}{line}Files: {string.Join(", ", request.Form.Files.Select(x => x.FileName).ToList())}";
                }

                var date = $"{line}Datetime: {DateTime.UtcNow:dd/MM/yy HH:mm:ss}";
                var parameters = $"{line}Parameters: {(request.HasFormContentType ? request.Form.ToJson() : "")}";
                var route = $"{line}Route: {$"{request.Scheme}://{request.Host}{request.Path}{request.QueryString}"}";

                var log = $"{line}{date}{username}{route}{size}{method}{parameters}{message}{trace}";
                sw.WriteLine(log);
            }
            finally
            {
                //sw.Dispose();
            }
        }

        #region ip

        protected string GetRequestIP(bool tryUseXForwardHeader = true)
        {
            string ip = null;

            if (tryUseXForwardHeader)
            {
                var csvList = GetHeaderValueAs<string>("X-Forwarded-For");
                ip = SplitCsv(csvList).FirstOrDefault();
            }

            if (string.IsNullOrWhiteSpace(ip) && _accessor.ActionContext.HttpContext?.Connection?.RemoteIpAddress != null)
                ip = _accessor.ActionContext.HttpContext.Connection.RemoteIpAddress.ToString();

            if (string.IsNullOrWhiteSpace(ip))
                ip = GetHeaderValueAs<string>("REMOTE_ADDR");

            if (string.IsNullOrWhiteSpace(ip))
                throw new Exception("Unable to determine caller's IP.");

            return ip;
        }

        private T GetHeaderValueAs<T>(string headerName)
        {
            StringValues values;

            if (_accessor.ActionContext.HttpContext?.Request?.Headers?.TryGetValue(headerName, out values) ?? false)
            {
                var rawValues = values.ToString();

                if (!string.IsNullOrWhiteSpace(rawValues))
                    return (T)Convert.ChangeType(values.ToString(), typeof(T));
            }
            return default(T);
        }

        private static List<string> SplitCsv(string csvList, bool nullOrWhitespaceInputReturnsNull = false)
        {
            if (string.IsNullOrWhiteSpace(csvList))
                return nullOrWhitespaceInputReturnsNull ? null : new List<string>();

            return csvList
                .TrimEnd(',')
                .Split(',')
                .AsEnumerable<string>()
                .Select(s => s.Trim())
                .ToList();
        }

        #endregion

        #region messages

        protected void SweetMessage(MessageHelpers.MessageType type, string title, string body)
        {
            switch (type)
            {
                case MessageHelpers.MessageType.Success: TempData["SweetAlert"] = "<script>swal({title: '" + title + "', text: '" + body + "', confirmButtonColor: '#66BB6A',type: 'success'});</script>"; break;
                case MessageHelpers.MessageType.Error: TempData["SweetAlert"] = "<script>swal({title: '" + title + "',text: '" + body + "', confirmButtonColor: '#EF5350',type: 'error'});</script>"; ; break;
                case MessageHelpers.MessageType.Info: TempData["SweetAlert"] = "<script>swal({title: '" + title + "',text: '" + body + "', confirmButtonColor: '#2196F3',type: 'info'});</script>"; ; break;
                case MessageHelpers.MessageType.Warning: TempData["SweetAlert"] = "<script>swal({title: '" + title + "',text: '" + body + "', confirmButtonColor: '#ff5722',type: 'warning'});</script>"; ; break;
            }
        }

        protected void SweetMessage(MessageHelpers.MessageType type, string title, string body, string link)
        {
            switch (type)
            {
                case MessageHelpers.MessageType.Success: TempData["SweetAlert"] = "<script>swal({title: '" + title + "', text: '" + body + "', confirmButtonColor: '#66BB6A',type: 'success'}, function () { window.location.href = '" + link + "'});</script>"; break;
                case MessageHelpers.MessageType.Error: TempData["SweetAlert"] = "<script>swal({title: '" + title + "',text: '" + body + "', confirmButtonColor: '#EF5350',type: 'error'  }, function () { window.location.href = '" + link + "'});</script>"; ; break;
            }
        }

        protected void SweetMessage(MessageHelpers.MessageType type, string link)
        {
            switch (type)
            {
                case MessageHelpers.MessageType.Success: TempData["SweetAlert"] = "<script>swal({title: 'Confirmado', text: 'Los datos se guardaron exitosamente!', confirmButtonColor: '#66BB6A',type: 'success'}, function () { window.location.href = '" + link + "'});</script>"; break;
                case MessageHelpers.MessageType.Error: TempData["SweetAlert"] = "<script>swal({title: 'Error!',text: 'Ha ocurrido un error al procesar la solicitud', confirmButtonColor: '#EF5350',type: 'error'  }, function () { window.location.href = '" + link + "'});</script>"; ; break;
            }
        }

        protected void SweetMessage(MessageHelpers.MessageType type, string title, string body, bool loader, string link)
        {
            switch (type)
            {
                case MessageHelpers.MessageType.Success: TempData["SweetAlert"] = "<script>swal({title: '" + title + "', text: '" + body + "', confirmButtonColor: '#66BB6A',type: 'success' ,showLoaderOnConfirm: " + loader + "}, function () { window.location.href = '" + link + "'});</script>"; break;
                case MessageHelpers.MessageType.Error: TempData["SweetAlert"] = "<script>swal({title: '" + title + "',text: '" + body + "', confirmButtonColor: '#EF5350',type: 'error' ,showLoaderOnConfirm: " + loader + " }, function () { window.location.href = '" + link + "'});</script>"; ; break;
            }
        }

        protected void SweetMessage(MessageHelpers.MessageType type, string title, string body, bool loader)
        {
            switch (type)
            {
                case MessageHelpers.MessageType.Success: TempData["SweetAlert"] = "<script>swal({title: '" + title + "', text: '" + body + "', confirmButtonColor: '#66BB6A',type: 'success',showLoaderOnConfirm: " + loader + "});</script>"; break;
                case MessageHelpers.MessageType.Error: TempData["SweetAlert"] = "<script>swal({title: '" + title + "',text: '" + body + "', confirmButtonColor: '#EF5350',type: 'error' ,showLoaderOnConfirm: " + loader + " });</script>"; ; break;
            }
        }

        #endregion

        protected async Task<bool> IsNotInSectionAsync(string u, Guid s)
        {
            if (User.IsInRole(ConstantHelpers.ROLE_MANAGER) || User.IsInRole(ConstantHelpers.ROLE_MANAGER_LAURASSIA) || User.IsInRole(ConstantHelpers.ROLE_SUPERVISOR) || User.IsInRole(ConstantHelpers.ROLE_SUPER))
            {
                return false;
            }

            else if (User.IsInRole(ConstantHelpers.ROLE_TEACHER))
            {
                if (await _context.TeacherSections.FirstOrDefaultAsync(x => x.Teacher.UserId == u && x.SectionId == s) != null)
                {
                    return false;
                }
            }
            else
            {
                if (await _context.StudentSections.FirstOrDefaultAsync(x => x.Student.UserId == u && x.SectionId == s && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN) != null)
                {
                    return false;
                }
            }
            return true;
        }

        [NonAction]
        public void SetDefaultCulture(string culture = "es")
        {
            var lang = Request.Cookies[CookieRequestCultureProvider.DefaultCookieName];
            if (string.IsNullOrEmpty(lang))
            {
                Response.Cookies.Append(CookieRequestCultureProvider.DefaultCookieName, CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)), new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) });
            }
        }
    }
}
