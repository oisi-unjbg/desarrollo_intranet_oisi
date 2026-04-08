// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.LAURASSIA.ViewModels.Support;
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
    [Route("web/[controller]")]
    public class ConsultTypeController : BaseController
    {
        public ConsultTypeController(
            AkdemicContext context,
            IActionContextAccessor accessor,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
        }

        [HttpGet("Index")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> Index()
        {
            try
            {
                var model = new ConsultTypeViewModel(_context);
                await model.LoadAllData();
                return View(model);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost("AddConsultType")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> AddConsultType(ConsultTypeViewModel model)
        {
            try
            {
                var obj = new ConsultType
                {
                    Description = model.Description
                };

                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["SupportTextSuccesMessageAlert"]);
                await _context.ConsultTypes.AddAsync(obj);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index", "ConsultType");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction("Index", "ConsultType");
            }
        }

        [HttpGet("DeleteConsultType")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> DeleteConsultType(Guid ConsultTypeId)
        {
            try
            {
                var ConsultType = await _context.ConsultTypes.FindAsync(ConsultTypeId);

                _context.ConsultTypes.Remove(ConsultType);
                await _context.SaveChangesAsync();

                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["DeleteConfirm"]);
                return RedirectToAction("Index", "ConsultType");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, "Error", _sharedLocalizer["DeleteError"]);
                return RedirectToAction("Index", "ConsultType");
            }
        }

        //Vista de editar tipo de consulta de administrador
        [HttpGet("EditConsultType")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> EditConsultType(Guid ConsultTypeId)
        {
            var model = new ConsultTypeViewModel(_context);

            await model.LoadData(ConsultTypeId);

            return View(model);
        }

        //Editar tipo de consulta de administrador
        [HttpPost("EditConsultType")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> EditConsultType(ConsultTypeViewModel model)
        {
            try
            {
                var period = await _context.ConsultTypes.FirstOrDefaultAsync(x => x.Id == model.ConsultTypeId);
                period.Description = model.Description;

                await _context.SaveChangesAsync();
                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["SupportTextSuccesMessageAlert"]);
                return RedirectToAction("Index", "ConsultType");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction("EditConsultType", "ConsultType");
            }
        }
    }
}
