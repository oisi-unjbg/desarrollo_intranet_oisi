// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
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

namespace AKDEMIC.LAURASSIA.Controllers.Web
{
    //[EnableCors("CorsPolicy")]
    [Route("web/user/info")]
    public class UserInfoController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public UserInfoController(
            AkdemicContext context,
            IActionContextAccessor accessor,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _storageCredentials = storageCredentials;
        }

        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        [HttpGet("data")]
        public async Task<IActionResult> GetUser()
        {
            try
            {
                if (!User.Identity.IsAuthenticated)
                {
                    return BadRequest();
                }

                var user = await GetCurrentUserAsync();

                var career = "";
                var lib = false;

                if (User.IsInRole(ConstantHelpers.ROLES.TEACHERS))
                {
                    career = await _context.Teachers.Where(x => x.UserId == user.Id).Select(x => x.Career.Name).FirstOrDefaultAsync();
                }
                if (User.IsInRole(ConstantHelpers.ROLES.STUDENTS))
                {
                    career = await _context.Students.Where(x => x.UserId == user.Id).Select(x => x.Career.Name).FirstOrDefaultAsync();
                }
                if (career != null)
                {
                    career = career.Trim();
                }
                if (career == "MEDICINA VETERINARIA" || career == "MEDICINA HUMANA" || career == "OBSTETRICIA" || career == "ENFERMERÍA")
                {
                    lib = true;
                }

                return Ok(new { Name = $"{user.FullName}", user.Picture, user.Id, lib });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        [HttpGet("name")]
        public async Task<IActionResult> GetName()
        {
            try
            {
                if (!User.Identity.IsAuthenticated)
                {
                    return BadRequest();
                }

                var user = await GetCurrentUserAsync();
                return Ok(new { Name = $"{user.FullName}" });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        [HttpGet("courseinrole")]
        public async Task<IActionResult> CourseInRole()
        {
            var termId = Request.Cookies["Term"];

            if (termId == null)
            {
                termId = await _context.Terms.Where(x => x.Status == 1).Select(x => x.Id.ToString()).FirstOrDefaultAsync();
            }

            var user = await GetCurrentUserAsync();

            if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
            {
                var result = await _context.StudentSections
                    .Include(x => x.Section.CourseTerm.Course.Career.Faculty)
                    .Include(x => x.Section.CourseTerm.Course.CourseType)
                    .Include(x => x.Section.CourseTerm.Course.Area)
                    .Where(x => x.Student.UserId == user.Id && x.Section.CourseTerm.TermId.ToString() == termId && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN)
                .Select(x => new
                {
                    id = x.Section.CourseTerm.CourseId,
                    codeCourse = x.Section.CourseTerm.Course.Code,
                    sectionId = x.SectionId,
                    codeSection = x.Section.Code,
                    name = x.Section.CourseTerm.Course.Name,
                    type = x.Section.CourseTerm.Course.CourseType.Name ?? "",
                    area = x.Section.CourseTerm.Course.Area.Name ?? "",
                    deparment = x.Section.CourseTerm.Course.Career.Name ?? "",
                    faculty = x.Section.CourseTerm.Course.Career.Faculty.Name ?? ""
                }).ToListAsync();

                return Ok(result);
            }
            else
            {
                var result = await _context.TeacherSections
                    .Include(x => x.Section.CourseTerm.Course.Career.Faculty)
                    .Include(x => x.Section.CourseTerm.Course.CourseType)
                    .Include(x => x.Section.CourseTerm.Course.Area)
                    .Where(x => x.TeacherId == user.Id && x.Section.CourseTerm.TermId.ToString() == termId)
                .Select(x => new
                {
                    id = x.Section.CourseTerm.CourseId,
                    codeCourse = x.Section.CourseTerm.Course.Code,
                    sectionId = x.SectionId,
                    codeSection = x.Section.Code,
                    name = x.Section.CourseTerm.Course.Name,
                    type = x.Section.CourseTerm.Course.CourseType.Name ?? "",
                    area = x.Section.CourseTerm.Course.Area.Name ?? "",
                    deparment = x.Section.CourseTerm.Course.Career.Name ?? "",
                    faculty = x.Section.CourseTerm.Course.Career.Faculty.Name ?? ""
                }).ToListAsync();

                return Ok(result);
            }
        }

        [Authorize]
        [HttpGet("system/courseinrole")]
        public async Task<IActionResult> CourseInRoleBySistems()
        {
            var termId = Request.Cookies["Term"];

            if (termId == null)
            {
                termId = await _context.Terms.Where(x => x.Status == 1).Select(x => x.Id.ToString()).FirstOrDefaultAsync();
            }

            var user = await GetCurrentUserAsync();

            if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
            {
                var result = await _context.StudentSections.Where(x => x.Student.UserId == user.Id && x.Section.CourseTerm.TermId.ToString() == termId && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Select(x => new
                {
                    id = x.Section.CourseTerm.CourseId,
                    codeCourse = x.Section.CourseTerm.Course.Code,
                    sectionId = x.SectionId,
                    codeSection = x.Section.Code,
                    name = x.Section.CourseTerm.Course.Name.Trim(),
                    type = x.Section.CourseTerm.Course.CourseType.Name.Trim() ?? "",
                    area = x.Section.CourseTerm.Course.Area.Name.Trim() ?? "",
                    deparment = x.Section.CourseTerm.Course.Career.Name.Trim() ?? "",
                    faculty = x.Section.CourseTerm.Course.Career.Faculty.Name.Trim() ?? ""
                })
                .OrderBy(x => x.name)
                .ThenBy(x => x.codeSection)
                .ToListAsync();
                return Ok(result);
            }
            else
            {
                var result = await _context.TeacherSections.Where(x => x.Teacher.UserId == user.Id && x.Section.CourseTerm.TermId.ToString() == termId).Select(x => new
                {
                    id = x.Section.CourseTerm.CourseId,
                    codeCourse = x.Section.CourseTerm.Course.Code,
                    sectionId = x.SectionId,
                    codeSection = x.Section.Code,
                    name = x.Section.CourseTerm.Course.Name.Trim(),
                    type = x.Section.CourseTerm.Course.CourseType.Name.Trim() ?? "",
                    area = x.Section.CourseTerm.Course.Area.Name.Trim() ?? "",
                    deparment = x.Section.CourseTerm.Course.Career.Name.Trim() ?? "",
                    faculty = x.Section.CourseTerm.Course.Career.Faculty.Name.Trim() ?? ""
                })
                .OrderBy(x => x.name)
                .ThenBy(x => x.codeSection)
                .ToListAsync();

                return Ok(result);
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        [HttpGet("tagsinrole")]
        public async Task<IActionResult> TagsInRole()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return new JsonResult("");
            }

            var user = await GetCurrentUserAsync();
            var academyPeriod = await _context.Terms.FirstOrDefaultAsync(x => x.Status == 1);

            if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
            {
                var query = await _context.StudentSections.Include(x => x.Section.CourseTerm.Course).Include(x => x.Student).Where(x => x.Student.UserId == user.Id && x.Section.CourseTerm.TermId == academyPeriod.Id && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN)
                .Select(x => new { x.SectionId }).ToListAsync();
                var result = new List<string>();
                if (query != null)
                {
                    foreach (var item in query)
                    {
                        result.Add(item.SectionId.ToString());
                    }
                }

                return new JsonResult(result);
            }
            else
            {
                var query = await _context.TeacherSections.Include(x => x.Section.CourseTerm.Course).Include(x => x.Teacher).Where(x => x.Teacher.UserId == user.Id && x.Section.CourseTerm.TermId == academyPeriod.Id)
                .Select(x => new { x.SectionId }).ToListAsync();
                var result = new List<string>();

                if (query != null)
                {
                    foreach (var item in query)
                    {
                        result.Add(item.SectionId.ToString());
                    }
                }

                return new JsonResult(result);
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var user = await GetCurrentUserAsync();
            var result = await _context.Users
                .Select(x => new
                {
                    id = x.Id,
                    firstName = x.Name,
                    firstSurname = x.PaternalSurname,
                    secondSurname = x.MaternalSurname,
                    birthday = x.BirthDate,
                    code = x.UserName,
                    email = x.Email
                }).FirstOrDefaultAsync(x => x.id == user.Id);
            return new JsonResult(result);
        }

        [HttpPost("editProfile")]
        [Authorize]
        public async Task<IActionResult> EditProfile(ProfileViewModel model)
        {
            var user = await GetCurrentUserAsync();
            if (_context.TeacherSections.FirstOrDefault(x => x.SectionId == model.SectionId && x.TeacherId == user.Id) == null)
            {
                return BadRequest();
            }

            if (model.Image != null)
            {
                var extension = Path.GetExtension(model.Image.FileName);
                if (model.Image.Length < ConstantHelpers.MAX_CONTENTLENGTH && (extension == ".jpg" || extension == ".png" || extension == ".jpeg"))
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    user.Picture = await storage.UploadFile(model.Image.OpenReadStream(), ConstantHelpers.CONTENT_CONTENT, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);
                    await _context.SaveChangesAsync();
                    return new ObjectResult(new { Type = "Success", Title = _sharedLocalizer["SuccesMessageAlert"].Value, Message = _sharedLocalizer["SuccessMessageBody"].Value, Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value });
                }
                return new ObjectResult(new { Type = "Error", Title = _sharedLocalizer["ErrorMessageAlert"].Value, Message = string.Format(_sharedLocalizer["ErrorFileMessageBody"].Value, ConstantHelpers.MAX_CONTENTLENGTHMB) });
            }
            return new ObjectResult(new { Type = "Error", Title = _sharedLocalizer["ErrorMessageAlert"].Value, Message = _sharedLocalizer["DeleteError"].Value });
        }
    }
}
