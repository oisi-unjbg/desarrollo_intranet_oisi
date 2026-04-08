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
using AKDEMIC.LAURASSIA.ViewModels;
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

namespace AKDEMIC.LAURASSIA.Controllers.Web
{
    [Route("[controller]")]
    public class ManualController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public ManualController(
            AkdemicContext context,
            IActionContextAccessor accessor,
            UserManager<ApplicationUser> userManager,
            IOptions<CloudStorageCredentials> storageCredentials,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _storageCredentials = storageCredentials;
        }

        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("Index")]
        public async Task<IActionResult> Index()
        {
            var model = new ManualViewModel(_context);
            await model.LoadAllData();
            return View(model);
        }

        [HttpPost("agregar")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> AddManualItem(ManualViewModel model)
        {
            try
            {
                //if (!ModelState.IsValid)
                //{
                //    return BadRequest(new
                //    {
                //        Text = _sharedLocalizer["TextRequiredMessageAlert"].Value,
                //        Title = _sharedLocalizer["ErrorMessageAlert"].Value
                //    });
                //}

                var obj = new Manual
                {
                    Type = model.Type,
                    Title = model.Title,
                    Content = model.Content,
                    Available = model.Available
                };

                var extension = Path.GetExtension(model.URL.FileName);

                if (model.URL != null && model.URL.Length < ConstantHelpers.MAX_CONTENTLENGTH && (extension.ToUpper() == ".PDF" || extension.ToUpper() == ".DOC" || extension.ToUpper() == ".DOCX"))
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    var path = await storage.UploadFile(model.URL.OpenReadStream(), ConstantHelpers.CONTENT_MANUAL, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);
                    obj.URL = path;

                    await _context.Manuals.AddAsync(obj);
                    await _context.SaveChangesAsync();

                    return Ok(new
                    {
                        Text = _sharedLocalizer["SupportTextSuccesMessageAlert"].Value,
                        Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                        Url = Url.Action("Index", "Manual")
                    });
                }

                return BadRequest(new
                {
                    Text = _sharedLocalizer["TextRequiredMessageAlert"].Value,
                    Title = _sharedLocalizer["ConexionErrorMessageAlert"].Value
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
        [HttpGet("EditManual")]
        public async Task<ActionResult> EditManual(Guid ManualId)
        {
            var model = new ManualViewModel(_context);
            await model.LoadData(ManualId);
            return View(model);
        }

        [HttpPost("EditManual")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<ActionResult> EditManual(ManualViewModel model)
        {
            try
            {
                //if (!ModelState.IsValid)
                //{
                //    SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["TextRequiredMessageAlert"]);
                //    return RedirectToAction("Index", "Manual");
                //}
                var manual = await _context.Manuals.FirstOrDefaultAsync(x => x.Id == model.ManualId);
                manual.Type = model.Type;
                manual.Title = model.Title;
                manual.Content = model.Content;
                manual.Available = model.Available;
                if (model.URL != null)
                {
                    var extension = Path.GetExtension(model.URL.FileName);
                    if (model.URL != null && model.URL.Length < ConstantHelpers.MAX_CONTENTLENGTH)
                    {
                        var storage = new CloudStorageService(_storageCredentials);
                        var path = await storage.UploadFile(model.URL.OpenReadStream(), ConstantHelpers.CONTENT_MANUAL, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);
                        manual.URL = path;
                        await _context.SaveChangesAsync();
                        SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["SupportTextSuccesMessageAlert"]);
                        return RedirectToAction("Index", "Manual");
                    }
                    else
                    {
                        await _context.SaveChangesAsync();
                        SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["SupportTextSuccesMessageAlert"]);
                        return RedirectToAction("Index", "Manual");
                    }
                }
                await _context.SaveChangesAsync();
                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["SupportTextSuccesMessageAlert"]);
                return RedirectToAction("Index", "Manual");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction("Index", "Manual");
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("DeleteManual")]
        public async Task<IActionResult> DeleteManual(Guid ManualId)
        {
            try
            {
                var Manual = await _context.Manuals.FindAsync(ManualId);
                _context.Manuals.Remove(Manual);
                await _context.SaveChangesAsync();

                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["DeleteConfirm"]);
                return RedirectToAction("Index", "Manual");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, "Error", _sharedLocalizer["DeleteError"]);
                return RedirectToAction("Index", "Manual");
            }
        }

        [HttpGet("ListAllManuals")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public IActionResult ListAllManuals()
        {
            try
            {
                return View();
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet("ListManuals")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> ListManuals()
        {
            try
            {
                if (!User.Identity.IsAuthenticated)
                {
                    return new JsonResult("");
                }

                var user = await GetCurrentUserAsync();
                if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
                {
                    var result = await _context.Manuals.Where(x => x.Available && (x.Type == ConstantHelpers.ROLE_STUDENT || x.Type == ConstantHelpers.ROLE_TEACHER_STUDENT)).Select(x => new
                    {
                        id = x.Id,
                        title = x.Title,
                        type = x.Type,
                        content = x.Content,
                        url = x.URL,
                    }).ToListAsync();
                    return new JsonResult(result);
                }
                else
                {
                    var result = await _context.Manuals.Where(x => x.Available && (x.Type == ConstantHelpers.ROLE_TEACHER || x.Type == ConstantHelpers.ROLE_TEACHER_STUDENT)).Select(x => new
                    {
                        id = x.Id,
                        title = x.Title,
                        type = x.Type,
                        content = x.Content,
                        url = x.URL,
                    }).ToListAsync();
                    return new JsonResult(result);
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return new JsonResult("");
            }
        }

        [Authorize]
        [HttpGet("descarga/{id}")]
        public async Task<IActionResult> Download(Guid id)
        {
            try
            {
                var resource = await _context.Manuals.FirstAsync(x => x.Id == id);
                var storage = new CloudStorageService(_storageCredentials);

                var file = await storage.DownloadImage(ConstantHelpers.CONTENT_MANUAL, resource.URL);
                var extens = Path.GetExtension(resource.URL);
                var mimeType = extens == ".pdf" ? "application/pdf" : "application/octet-stream";
                Response.Headers.Add("Content-Disposition", "inline; filename=" + $"{resource.Title.FileFormat()}{extens}");
                return File(file.ToArray(), mimeType);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return null;
            }
        }
    }
}
