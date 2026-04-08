// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.LAURASSIA.ViewModels.Home;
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
    //[EnableCors("CorsPolicy")]
    [Route("web/new")]
    public class NewController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        public NewController(
            AkdemicContext context,
            IActionContextAccessor accessor,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _storageCredentials = storageCredentials;
        }

        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> Index()
        {
            var user = await GetCurrentUserAsync();
            var model = new NewViewModel(_context);
            await model.LoadAllNews(user);
            return View(model);
        }

        [HttpPost("add")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> AddNewItem(NewViewModel model)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var obj = new New
                {
                    State = model.State == true ? ConstantHelpers.ESTADO_ACTIVO : ConstantHelpers.ESTADO_INACTIVO
                };
                var extension = Path.GetExtension(model.URL.FileName);
                if (model.URL != null && model.URL.Length < ConstantHelpers.MAX_CONTENTLENGTH && (extension == ".jpg" || extension == ".png"))
                {
                    obj.Name = model.Name;
                    obj.Alt = model.Alt;

                    obj.URL = "";

                    var storage = new CloudStorageService(_storageCredentials);
                    obj.URL = await storage.UploadFile(model.URL.OpenReadStream(), ConstantHelpers.CONTENT_NEW, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);
                    await _context.News.AddAsync(obj);
                    await _context.SaveChangesAsync();
                    SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["SupportTextSuccesMessageAlert"]);
                    return RedirectToAction("Index", "New");
                }
                SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["ManualTextErrorWeight"]);
                return RedirectToAction("Index", "New");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction("Index", "New");
            }
        }
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("EditNew")]
        public async Task<IActionResult> EditNew(Guid NewId)
        {
            var model = new NewViewModel(_context);
            await model.LoadNew(NewId);
            return View(model);
        }

        [HttpPost("EditNew")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> EditNew(NewViewModel model)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                var New = await _context.News.FirstOrDefaultAsync(x => x.Id == model.NewId);
                New.State = model.State == true ? ConstantHelpers.ESTADO_ACTIVO : ConstantHelpers.ESTADO_INACTIVO;
                New.Name = model.Name;
                New.Alt = model.Alt;
                if (model.URL != null)
                {
                    var extension = Path.GetExtension(model.URL.FileName);
                    if (model.URL.Length < ConstantHelpers.MAX_CONTENTLENGTH && (extension == ".jpg" || extension == ".png"))
                    {
                        var storage = new CloudStorageService(_storageCredentials);
                        New.URL = await storage.UploadFile(model.URL.OpenReadStream(), ConstantHelpers.CONTENT_NEW, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);
                    }
                }

                await _context.SaveChangesAsync();
                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["SupportTextSuccesMessageAlert"]);
                return RedirectToAction("Index", "New");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["ManualTextErrorWeight"]);
                return RedirectToAction("EditNew", "New", new { model.NewId });
            }
        }
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("DeleteNew")]
        public async Task<IActionResult> DeleteNew(Guid NewId)
        {
            try
            {
                var New = await _context.News.FindAsync(NewId);
                _context.News.Remove(New);
                await _context.SaveChangesAsync();
                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["DeleteConfirm"]);
                return RedirectToAction("Index", "New");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, "Error", _sharedLocalizer["DeleteError"]);
                return RedirectToAction("Index", "New");
            }
        }
    }
}
