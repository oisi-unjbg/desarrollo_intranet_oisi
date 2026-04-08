// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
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
    public class FrequentQuestionController : BaseController
    {
        public FrequentQuestionController(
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
            var model = new FrequentQuestionViewModel(_context);
            await model.LoadAllData();
            return View(model);
        }

        [HttpGet("ListQuestions")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER_STUDENT)]
        public async Task<JsonResult> ListQuestions()
        {
            try
            {
                var result = await _context.FrequentQuestions.Where(x => x.State == true).Select(x => new
                {
                    x.Id,
                    x.Title,
                    x.Description,
                    x.State,
                    x.Links
                }).ToListAsync();

                return Json(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return Json("Error");
            }
        }

        [HttpPost("agregar")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<ActionResult> AddQuestion(FrequentQuestionViewModel model)
        {
            try
            {
                var obj = new FrequentQuestion
                {
                    Title = model.Title,
                    Description = model.Description,
                    State = model.State,
                    Links = model.Links
                };

                await _context.FrequentQuestions.AddAsync(obj);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Text = _sharedLocalizer["SupportTextSuccesMessageAlert"].Value,
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Url = Url.Action("Index", "FrequentQuestion")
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

        [HttpGet("DeleteQuestion")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<ActionResult> DeleteQuestion(Guid FrequentQuestionId)
        {
            try
            {
                var question = await _context.FrequentQuestions.FindAsync(FrequentQuestionId);

                _context.FrequentQuestions.Remove(question);
                await _context.SaveChangesAsync();

                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["DeleteConfirm"]);
                return RedirectToAction("Index", "FrequentQuestion");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, "Error", _sharedLocalizer["DeleteError"]);
                return RedirectToAction("Index", "FrequentQuestion");
            }
        }

        [HttpGet("EditQuestion")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<ActionResult> EditQuestion(Guid FrequentQuestionId)
        {
            var model = new FrequentQuestionViewModel(_context);

            await model.LoadData(FrequentQuestionId);

            return View(model);
        }

        [HttpGet("GetLinks")]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<ActionResult> GetLinks(Guid FrequentQuestionId)
        {
            return Ok(await _context.FrequentQuestionLinks.Where(x => x.FrequentQuestionId == FrequentQuestionId).ToListAsync());
        }

        [HttpPost("EditQuestion")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<ActionResult> EditQuestion(FrequentQuestionViewModel model)
        {
            try
            {
                var question = await _context.FrequentQuestions.Include(x => x.Links).FirstOrDefaultAsync(x => x.Id == model.FrequentQuestionId);
                question.Title = model.Title;
                question.Description = model.Description;
                question.State = model.State;

                //elimino links anteriores
                if (question.Links != null)
                    _context.RemoveRange(question.Links);
                //agregar nuevos
                if (model.Links != null)
                    question.Links = model.Links;

                await _context.SaveChangesAsync();
                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["DeleteConfirm"]);
                return RedirectToAction("Index", "FrequentQuestion");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction("EditQuestion", "FrequentQuestion", new { FrequentQuestionId = model.FrequentQuestionId });
            }
        }
    }
}
