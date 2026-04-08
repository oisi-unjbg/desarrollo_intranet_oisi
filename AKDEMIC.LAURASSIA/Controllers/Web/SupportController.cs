// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.LAURASSIA.Services;
using AKDEMIC.LAURASSIA.ViewModels.Support;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using static AKDEMIC.LAURASSIA.Helpers.MessageHelpers;
using IEmailSender = AKDEMIC.LAURASSIA.Services.Email.IEmailSender;

namespace AKDEMIC.LAURASSIA.Controllers.Web
{
    [Route("web/support")]
    public class SupportController : BaseController
    {
        private readonly IEmailSender _emailSender;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        public SupportController(
            AkdemicContext context,
            IEmailSender emailSender,
            IActionContextAccessor accessor,
            IWebHostEnvironment hostingEnvironment,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _emailSender = emailSender;
            _storageCredentials = storageCredentials;
        }

        [Authorize]
        public ActionResult Index()
        {
            var supp = new SupportViewModel()
            {
            };
            return View(supp);
        }

        [HttpGet("teacher")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        public ActionResult IndexProfessor() => View();

        [HttpPost("save")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<ActionResult> Save(SupportViewModel model)
        {
            try
            {
                var origin_system = !string.IsNullOrEmpty(Request.Cookies["system"]) ? Request.Cookies["system"] : "";
                var url = Url.Action("Index", "Home", null, protocol: Request.Scheme);

                var obj = new Consult
                {
                    ConsultTypeId = model.ConsultTypeId,
                    SectionId = model.SectionId,
                    Subject = model.Subject,
                    Message = model.Message,
                    Phone = model.Phone,
                    UserId = (await GetCurrentUserAsync()).Id,
                    DateCreated = DateTime.UtcNow,
                    State = ConstantHelpers.STATE_ACTIVE
                };
                if (model.File != null)
                {
                    var extension = Path.GetExtension(model.File.FileName);
                    if (model.File.Length < ConstantHelpers.MAX_CONTENTLENGTH && (extension == ".pdf" || extension == ".doc" || extension == ".docx" || extension == ".jpg" || extension == ".png"))
                    {
                        var storage = new CloudStorageService(_storageCredentials);
                        obj.AttachmentUrl = await storage.UploadFile(model.File.OpenReadStream(), ConstantHelpers.CONTENT_SUPPORT, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);
                    }
                    else
                    {
                        return BadRequest(new { Title = _sharedLocalizer["ErrorMessageAlert"].Value, Message = String.Format(_sharedLocalizer["ErrorFileMessageBody"].Value, ConstantHelpers.MAX_CONTENTLENGTHMB) });
                    }
                }

                await _context.Consults.AddAsync(obj);
                await _context.SaveChangesAsync();

                return Ok(new { Title = _sharedLocalizer["SuccesMessageAlert"].Value, Message = _sharedLocalizer["SupportTextSuccesMessageAlert"].Value, Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value, Url = url });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new { Title = _sharedLocalizer["ErrorMessageAlert"].Value, Message = string.Format(_sharedLocalizer["ErrorFileMessageBody"].Value, ConstantHelpers.MAX_CONTENTLENGTHMB) });
            }
        }

        [HttpGet("notification")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPER + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR + "," + AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
        public ActionResult Notification()
        {
            return View();
        }

        [HttpGet("list")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPER + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR + "," + AKDEMIC.CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
        public async Task<IActionResult> GetNotifications(int draw, int start, int length, string user, int role, int date, string subject, Guid? consultTypeId)
        {
            var query = _context.Consults.AsNoTracking();

            var recordsTotal = await query.CountAsync();

            if (!string.IsNullOrEmpty(user))
            {
                query = query.Where(x => x.User.FullName.ToUpper().Contains(user.ToUpper()) || x.User.UserName.ToUpper().Contains(user.ToUpper()));
            }
            if (!string.IsNullOrEmpty(subject))
            {
                query = query.Where(x => x.Subject.ToUpper().Contains(subject.ToUpper()));
            }
            if (consultTypeId.HasValue)
            {
                query = query.Where(x => x.ConsultTypeId == consultTypeId);
            }

            if (role != 0)
            {
                if (role == 1)
                {
                    query = query.Where(x => x.User.UserRoles.Any(y => y.Role.Name == ConstantHelpers.ROLE_TEACHER));
                }
                else
                {
                    query = query.Where(x => x.User.UserRoles.Any(y => y.Role.Name == ConstantHelpers.ROLE_STUDENT));
                }
            }

            if (date != 0)
            {
                var now = DateTime.UtcNow;

                switch (date)
                {
                    case 1: now = now.AddDays(-1); break;
                    case 2: now = now.AddDays(-7); break;
                    case 3: now = now.AddMonths(-1); break;
                }

                query = query.Where(x => x.DateCreated >= now);
            }

            var recordsFiltered = await query.CountAsync();

            query = query.OrderBy(x => x.DateCreated);

            var data = await query.Select(x => new
            {
                id = x.Id,
                subject = x.Subject,
                user = $"{x.User.UserName} - {x.User.FullName}",
                role = x.User.UserRoles.Where(y => y.Role.Name == ConstantHelpers.ROLE_TEACHER || y.Role.Name == ConstantHelpers.ROLE_STUDENT).Select(y => y.Role.Name).FirstOrDefault(),
                date = x.DateCreated.Value.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                type = x.ConsultType.Description,
                state = x.State
            }).Skip(start).Take(length).ToListAsync();

            return Ok(new { draw, data, recordsTotal, recordsFiltered });
        }

        [HttpGet("response")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR)]
        public async Task<IActionResult> ResponseConsult(Guid ct)
        {
            try
            {
                var obj = await _context.Consults.FirstOrDefaultAsync(x => x.Id == ct);
                var model = new ResponseConsultViewModel
                {
                    ConsultId = ct,
                    Subject = obj.Subject,
                    Message = obj.Message,
                    Phone = obj.Phone,
                    Attachment = obj.AttachmentUrl,
                    Response = obj.Response,
                    Status = obj.State == ConstantHelpers.STATE_ACTIVE,
                    DateTimeCreated = obj.DateCreated.HasValue ? $"{obj.DateCreated.Value.ToDefaultTimeZone().ToShortDateString()} {obj.DateCreated.Value.ToDefaultTimeZone().ToShortTimeString()}" : ""
                };
                return View(model);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["ConexionErrorMessageAlert"]);
                return RedirectToAction(nameof(Notification), new { ct });
            }
        }

        [HttpPost("response")]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> ResponseConsult(ResponseConsultViewModel model)
        {
            try
            {
                var obj = await _context.Consults.Where(x => x.Id == model.ConsultId).FirstOrDefaultAsync();
                var student = await _context.Users.FirstOrDefaultAsync(x => x.Id == obj.UserId);
                if (string.IsNullOrEmpty(student.Email))
                {
                    SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], "El usuario no cuenta con correo electrónico");
                    return RedirectToAction(nameof(ResponseConsult), new { ct = model.ConsultId });
                }
                var user = await GetCurrentUserAsync();

                var image = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo.png");
                await _emailSender.SendEmailResponseConsultAsync(image, student.Email, obj.Subject, $"{student.FullName}", model.Response);

                obj.Response = model.Response;
                obj.State = ConstantHelpers.ESTADO_INACTIVO;
                await _context.SaveChangesAsync();
                SweetMessage(MessageType.Info, _sharedLocalizer["SuccessResponseSendSupportTitle"], _sharedLocalizer["SuccessResponseSendSupportText"]);
                return RedirectToAction(nameof(Notification), new { ct = model.ConsultId });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["ConexionErrorMessageAlert"]);
                return RedirectToAction(nameof(Notification), new { ct = model.ConsultId });
            }
        }

        [HttpGet("file/download")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR)]
        public async Task<IActionResult> DownloadFile(Guid ct)
        {
            try
            {
                var obj = await _context.Consults.FirstOrDefaultAsync(x => x.Id == ct);
                var filename = obj.AttachmentUrl.Split("/").Last();
                var storage = new CloudStorageService(_storageCredentials);
                var stream = await storage.DownloadImage(ConstantHelpers.CONTENT_SUPPORT, obj.AttachmentUrl);
                return File(stream.ToArray(), ConstantHelpers.CONTENT_TYPE_STREAM, filename.FileFormat());
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return null;
            }
        }
        [HttpGet("consulttype/list")]
        [Authorize]
        public async Task<IActionResult> GetConsultType()
        {
            try
            {
                if (!User.Identity.IsAuthenticated)
                {
                    return BadRequest();
                }

                var result = await _context.ConsultTypes.Select(x => new
                {
                    ConsultTypeId = x.Id,
                    x.Description
                }).ToListAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }
        [HttpGet("question/list")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> ListQuestions()
        {
            try
            {
                var result = await _context.FrequentQuestions.Where(x => x.State).Select(obj => new
                {
                    show = false,
                    obj.Id,
                    obj.Title,
                    obj.Description,
                    obj.State,
                    Links = obj.Links.ToList()
                }).ToListAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }
        //------------------------------------------------------------- support ------------------------------------------
        [HttpGet("home")]
        [Authorize(Roles = ConstantHelpers.ROLE_SUPPORT)]
        public ActionResult Home() => View();

        [HttpGet("allConferences")]
        [Authorize(Roles = ConstantHelpers.ROLE_SUPPORT)]
        public ActionResult AllConferences() => View();
    }
}
