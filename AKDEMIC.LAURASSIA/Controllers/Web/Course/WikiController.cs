// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.LAURASSIA.ViewModels.Wiki;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using static AKDEMIC.LAURASSIA.Helpers.MessageHelpers;

namespace AKDEMIC.LAURASSIA.Controllers.Web.Course
{
    //[EnableCors("CorsPolicy")]
    [Route("web/wiki")]
    public class WikiController : BaseController
    {
        public WikiController(
            IStringLocalizer<SharedResource> sharedLocalizer,
            AkdemicContext context,
            IActionContextAccessor accessor,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
        }

        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public IActionResult Index(Guid s)
        {
            if (User.IsInRole(ConstantHelpers.ROLE_TEACHER))
            {
                return RedirectToAction(nameof(IndexTeacher), new { s });
            }

            return View();
        }
        [HttpGet("teacher")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        public IActionResult IndexTeacher(Guid s) => View();

        [HttpGet("add")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER_STUDENT)]
        public async Task<IActionResult> AddEditWiki(Guid s, Guid? w)
        {
            try
            {
                var model = new AddEditWikiViewModel();
                var user = await GetCurrentUserAsync();

                model.SectionId = s;
                model.IsOwner = true;

                if (!w.HasValue)
                {
                    return View(model);
                }

                Wiki wiki = await _context.Wikis.FirstOrDefaultAsync(x => x.Section.Id == s && x.Id == w);

                model.Id = wiki.Id;
                model.Title = wiki.Title;
                model.Description = wiki.Description;
                model.Text = wiki.Text;
                model.Plain_Text = wiki.Plain_Text;
                model.State = wiki.State;
                model.UserId = wiki.OwnerId;
                model.isEditable = wiki.Editable;
                model.IsOwner = user.Id == wiki.OwnerId ? true : false;

                return View(model);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["ConexionErrorMessageAlert"]);
                return RedirectToAction(nameof(Index), new { s });
            }
        }

        [HttpPost("add")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER_STUDENT)]
        public async Task<IActionResult> AddEditWiki(AddEditWikiViewModel model)
        {
            try
            {
                var obj = new Wiki();
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, model.SectionId))
                {
                    SweetMessage(MessageType.Error, _sharedLocalizer["AccessDeniedActionTitle"], _sharedLocalizer["AccessDeniedActionMessage"]);
                    return RedirectToAction(nameof(Index), new { s = model.SectionId });
                }

                if (model.Id.HasValue)
                {
                    obj = _context.Wikis.Include(x => x.Owner)
                                      .Include(x => x.Section)
                                      .FirstOrDefault(x => x.Id == model.Id.Value);

                    if (user.Id != obj.Owner.Id && !obj.Editable)
                    {
                        SweetMessage(MessageType.Error, _sharedLocalizer["AccessDeniedActionTitle"], _sharedLocalizer["AccessDeniedActionMessage"]);
                        return RedirectToAction(nameof(Index), new { s = model.SectionId, w = model.Id });
                    }

                    //obj.Date = DateTime.UtcNow.ToDefaultTimeZone();
                }

                obj.Title = model.Title;
                obj.Description = model.Description;
                obj.Text = model.Text;
                //obj.Date_Create = !model.Id.HasValue ? DateTime.UtcNow.ToDefaultTimeZone() : obj.Date_Create;
                obj.Plain_Text = model.Plain_Text;
                obj.State = model.State;
                obj.SectionId = model.SectionId;
                obj.Editable = model.isEditable;

                if (!model.Id.HasValue)
                {
                    obj.OwnerId = user.Id;
                    await _context.Wikis.AddAsync(obj);
                }

                await _context.SaveChangesAsync();

                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["SuccessMessageBody"]);
                return RedirectToAction(nameof(Index), new { s = model.SectionId });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["ConexionErrorMessageAlert"]);
                return RedirectToAction(nameof(AddEditWiki), new { s = model.SectionId, w = model.Id });
            }
        }

        [HttpGet("detail")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> DetailWiki(Guid s, Guid? w)
        {
            try
            {
                var model = new AddEditWikiViewModel
                {
                    SectionId = s
                };

                if (!w.HasValue)
                {
                    return View(model);
                }

                var wiki = await _context.Wikis.FirstOrDefaultAsync(x => x.Section.Id == s && x.Id == w);

                model.Id = wiki.Id;
                model.Title = wiki.Title;
                model.Description = wiki.Description;
                model.Text = wiki.Text;
                model.Plain_Text = wiki.Plain_Text;
                model.State = wiki.State;
                model.isEditable = wiki.Editable;

                return View(model);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["ConexionErrorMessageAlert"]);
                return RedirectToAction(nameof(Index), new { s });
            }
        }

        //~~~~~~~~~~~~~~~~~~~~ in-house services


        [HttpGet("get")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> GetWiki(Guid s)
        {
            try
            {
                var result = await _context.Wikis.FirstOrDefaultAsync(x => x.Section.Id == s);
                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("list")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> ListWikis(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                var students = await _context.StudentSections.Where(x => x.SectionId == s && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Select(x => new { x.Student.User.Id }).ToListAsync();
                var teachers = await _context.TeacherSections.Where(x => x.SectionId == s).Select(x => new { x.Teacher.User.Id }).ToListAsync();
                var users = students.Union(teachers).ToList();

                var result = await _context.Wikis.AsNoTracking()
                                         .Where(x => ((x.Owner.Id != user.Id && x.State == true) || (x.Owner.Id == user.Id)) && x.Section.Id == s)
                                         .OrderByDescending(x => x.CreatedAt)
                                         .ThenBy(x => x.Title)
                                         .Select(x => new
                                         {
                                             userId = x.OwnerId,
                                             id = x.Id,
                                             sectionId = x.Section.Id,
                                             title = x.Title,
                                             description = x.Description,
                                             username = x.Owner.RawFullName,
                                             plain_text = x.Plain_Text,
                                             html_text = x.Text,
                                             create_date = $"{x.CreatedAt.ToDefaultTimeZone():dddd} {x.CreatedAt.ToDefaultTimeZone().Value.Day} {x.CreatedAt.ToDefaultTimeZone():MMMM},{x.CreatedAt.Value.ToDefaultTimeZone().Year}",
                                             state = x.State,
                                             state_label = x.State == true ? _sharedLocalizer["Enabled"].Value : _sharedLocalizer["Disabled"].Value,
                                             isOwner = x.OwnerId == user.Id,
                                             isEditable = x.Editable
                                         }).ToListAsync();
                var result2 = result.Where(x => users.Any(y => y.Id == x.userId)).ToList();
                return Ok(result2);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("public/list")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> ListWikis(Guid s, String t)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                var resultquery = _context.Wikis.AsNoTracking().Where(x => x.Section.Id == s && x.State == true);

                if (!string.IsNullOrEmpty(t))
                {
                    foreach (var filtro in t.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        resultquery = resultquery.Where(x => x.Plain_Text.Contains(filtro) || x.Title.Contains(filtro));
                    }
                }

                resultquery = resultquery.OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Title);

                var result = await resultquery.Select(x => new
                {
                    id = x.Id,
                    sectionId = x.Section.Id,
                    title = x.Title,
                    description = x.Description,
                    username = $"{x.Owner.RawFullName}",
                    plain_text = x.Plain_Text,
                    html_text = x.Text,
                    create_date = $"{x.CreatedAt.ToDefaultTimeZone():dddd} {x.CreatedAt.ToDefaultTimeZone().Value.Day} {x.CreatedAt.ToDefaultTimeZone():MMMM},{x.CreatedAt.Value.ToDefaultTimeZone().Year}",
                    state = x.State,
                    state_label = x.State == true ? _sharedLocalizer["Enabled"].Value : _sharedLocalizer["Disabled"].Value,
                    isOwner = x.OwnerId == user.Id
                }).ToListAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("delete")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> DeleteWiki(Guid w)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                var wiki = await _context.Wikis.FirstOrDefaultAsync(x => x.Id == w && x.OwnerId == user.Id);

                if (wiki != null)
                {
                    _context.Wikis.Remove(wiki);
                    await _context.SaveChangesAsync();

                    return Ok();
                }

                return BadRequest();
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }
    }
}
