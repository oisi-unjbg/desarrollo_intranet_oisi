// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Threading.Tasks;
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

namespace AKDEMIC.LAURASSIA.Controllers.Web
{
    [Route("web/student")]
    public class StudentController : BaseController
    {
        private readonly RoleManager<ApplicationRole> _roleManager;

        public StudentController(
            AkdemicContext context,
            IActionContextAccessor accessor,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _roleManager = roleManager;
        }

        public ActionResult Index() => View();

        [HttpGet("section/detail/list")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER_STUDENT)]
        public async Task<IActionResult> ListDetailStudents(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var query = await _context.StudentSections.Include(x => x.Student).FirstOrDefaultAsync(x => x.Student.UserId == user.Id && x.SectionId == s && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN);
                var queryT = await _context.TeacherSections.Include(x => x.Teacher).FirstOrDefaultAsync(x => x.Teacher.UserId == user.Id && x.SectionId == s);
                if (query == null && queryT == null)
                {
                    return BadRequest();
                }

                var data = _context.StudentSections.Include(x => x.Student.User).Where(x => x.SectionId == s && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Select(x => new
                {
                    x.Student.User.Id,
                    x.Student.User.Name,
                    LastName = x.Student.User.PaternalSurname,
                    MLastName = x.Student.User.MaternalSurname,
                    x.Student.User.Email,
                    Code = x.Student.User.UserName
                }).ToListAsync();


                var result = data.Result.OrderBy(x => x.LastName).ThenBy(x => x.MLastName).ThenBy(x => x.Name);
                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("section/list")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]   
        public async Task<IActionResult> ListStudents(Guid s, String term)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                if (await IsNotInSectionAsync(user.Id, s) && !User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                {
                    return BadRequest();
                }

                var data = _context.StudentSections.Where(x => x.SectionId == s && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN);
                if (!string.IsNullOrEmpty(term))
                {
                    foreach (var filtro in term.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        data = data.Where(x => x.Student.User.Name.Contains(filtro) || x.Student.User.PaternalSurname.Contains(filtro) || x.Student.User.MaternalSurname.Contains(filtro));
                    }
                }

                var result = await data.Select(x => new
                {
                    id = x.Student.User.Id,
                    code = x.Student.User.UserName,
                    telephone = x.Student.User.PhoneNumber == null ? "No registrado" : x.Student.User.PhoneNumber,
                    text = x.Student.User.FullName,
                    lastname = x.Student.User.PaternalSurname,
                    email = x.Student.User.Email == null ? "No registrado" : x.Student.User.Email,
                    condition = CORE.Helpers.ConstantHelpers.Student.COURSE_ATTEMPTS.NAMES.ContainsKey(x.Try) ? CORE.Helpers.ConstantHelpers.Student.COURSE_ATTEMPTS.NAMES[x.Try] : "",
                    isActive = x.Student.User.IsActive,
                    fullname = x.Student.User.FullName
                }).OrderBy(x => x.fullname).ToListAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("section/already/list")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER_STUDENT)]
        public async Task<IActionResult> ListAlreadyStudents(Guid s, Guid gr)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return BadRequest();
                }

                var rol = await _roleManager.FindByNameAsync(ConstantHelpers.ROLE_TEACHER);

                var data = _context.VGroupUsers.Include(x => x.User.UserRoles).Where(x => x.VGroupId == gr && x.User.UserRoles.FirstOrDefault(y => y.RoleId == rol.Id) == null);

                var result = data.Select(x => new
                {
                    id = x.User.Id,
                    text = $"{x.User.RawFullName}"
                }).ToList();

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
