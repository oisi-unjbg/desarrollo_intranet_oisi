// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AKDEMIC.LAURASSIA.Controllers
{
    public class JsonController : BaseController
    {
        public JsonController(
            AkdemicContext context,
            IActionContextAccessor accessor,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IWebHostEnvironment hostingEnvironment,
            UserManager<ApplicationUser> userManager) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager) { }

        [HttpGet("carreras/get")]
        public async Task<IActionResult> GetAllCareers()
        {
            if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
            {
                var user = await GetCurrentUserAsync();
                var creeerssupervisor = await _context.SupervisorCareers.Where(x => x.UserId == user.Id).ToListAsync();
                var allcareers = await _context.Careers.ToListAsync();
                var result2 = allcareers.Where(x => creeerssupervisor.Any(v => v.CareerId.HasValue ? v.CareerId.Value == x.Id : true))
                    .Select(x => new
                    {
                        id = x.Id,
                        text = x.Name
                    }).OrderBy(x => x.text).ToList();
                return Ok(result2);
            }
            var result = await _context.Careers.AsNoTracking().Select(x => new
            {
                id = x.Id,
                text = x.Name
            }).OrderBy(x => x.text).ToListAsync();
            return Ok(result);
        }

        [HttpGet("tipos-consulta/get")]
        public async Task<IActionResult> GetConsultTypes()
        {
            var data = await _context.ConsultTypes.OrderBy(x => x.Description).Select(x => new
            {
                id = x.Id,
                text = x.Description
            }).ToListAsync();

            return Ok(data);
        }

        [HttpGet("carrera/docentes/{id?}")]
        public async Task<IActionResult> GetAllTeachers(Guid? id = null)
        {
            IQueryable<Teacher> query = _context.Teachers.AsNoTracking();
            if (User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
            {
                var user = await GetCurrentUserAsync();
                var creeerssupervisor = await _context.SupervisorCareers.Where(x => x.UserId == user.Id).ToListAsync();
                var allcareers = await _context.Careers.ToListAsync();
                var departmentsdirector = allcareers.Where(x => creeerssupervisor.Any(v => v.CareerId.HasValue ? v.CareerId.Value == x.Id : true)).Select(x => x.Id);
                query = query.Where(x => departmentsdirector.Contains(x.CareerId.Value));
            }
            if (id != null)
            {
                query = query.Where(x => x.CareerId == id);
            }
            var result = await query.Select(x => new
            {
                id = x.UserId,
                text = x.User.FullName
            }).OrderBy(x => x.text).ToListAsync();
            return Ok(result);
        }

        [HttpGet("periodos-academicos/get")]
        public async Task<IActionResult> GetAllTerms()
        {
            var result = await _context.Terms.AsNoTracking().Select(x => new
            {
                id = x.Id,
                text = x.Name,
                selected = x.Status == AKDEMIC.CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE
            }).OrderBy(x => x.text).ToListAsync();
            return Ok(result);
        }

        [HttpGet("alumnos/get")]
        public async Task<IActionResult> GetAllStudents(string term)
        {
            var query = _context.Students.AsNoTracking();
            if (!string.IsNullOrEmpty(term))
                query = query.Where(x => x.User.FullName.ToUpper().Contains(term.ToUpper()) || x.User.UserName.ToUpper().Contains(term.ToUpper()));
            var result = await query.Select(x => new
            {
                id = x.Id,
                text = $"{x.User.UserName} - {x.User.FullName}"
            }).Take(10).ToListAsync();
            return Ok(result);
        }

        [HttpGet("administrativos")]
        public async Task<IActionResult> GetOnlyAdministratives(string term)
        {
            var query = _context.Users.Where(x =>
            x.Type == AKDEMIC.CORE.Helpers.ConstantHelpers.USER_TYPES.ADMINISTRATIVE ||
            x.Type == AKDEMIC.CORE.Helpers.ConstantHelpers.USER_TYPES.NOT_ASIGNED).AsQueryable();
            if (!string.IsNullOrEmpty(term))
            {
                query = query.Where(x => x.FullName.ToUpper().Contains(term.ToUpper()) || x.UserName.ToUpper().Contains(term.ToUpper()));
            }
            var users = await query
                     .OrderBy(x => x.UserName)
                .Select(x => new
                {
                    id = x.Id,
                    text = $"{x.UserName} - {x.FullName}"
                })
                .Take(10)
                .ToListAsync();
            return Ok(users);
        }

        [HttpGet("plan-estudio")]
        public async Task<IActionResult> GetCurriculumnsCareer(Guid id)
        {
            var query = _context.Curriculums.AsQueryable();

            if (id != Guid.Empty)
                query = query.Where(x => x.CareerId == id);

            var result = await query
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Code)
                .Select(ay => new
                {
                    id = ay.Id,
                    text = $"{ay.Year}-{ay.Code}"
                })
                .ToListAsync();

            //var a = _context.Contents.Select(x=>x.At)

            return Ok(result);
        }

        [HttpGet("alumnos/{s}")]
        public async Task<IActionResult> GetStudentSections(Guid s)
        {
            var query = _context.StudentSections.AsQueryable();

            query = query.Where(x => x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN);

            query = query.Where(x => x.SectionId == s);

            var result = await query.Select(x => new
            {
                id = x.StudentId,
                name = x.Student.User.FullName,
                username = x.Student.User.UserName
            }).OrderBy(x => x.name).ToListAsync();

            return Ok(result);
        }

        #region Multiple Terms

        [HttpGet("periodos-academicos/disponibles/get")]
        public async Task<IActionResult> GetAvailablesTerms()
        {
            var termId = Request.Cookies["Term"];

            var now = DateTime.UtcNow;

            var query = _context.Terms.AsNoTracking().Where(x => x.StartDate < now || x.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE).OrderByDescending(x => x.StartDate).AsQueryable();

            {
                query = query.Take(2);
            }

            if (termId == null)
            {
                var result = await query.Select(x => new
                {
                    id = x.Id,
                    text = x.Name,
                    selected = x.Status == AKDEMIC.CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE
                }).OrderBy(x => x.text).ToListAsync();
                return Ok(result);
            }
            else
            {
                var result = await query.Select(x => new
                {
                    id = x.Id,
                    text = x.Name,
                    selected = x.Id.ToString() == termId
                }).OrderBy(x => x.text).ToListAsync();
                return Ok(result);
            }
        }

        [HttpGet("/periodos-academicos/disponibles/set/{termId}")]
        public IActionResult SetAvailableTerm(Guid? termId)
        {
            if (termId.HasValue)
            {
                Response.Cookies.Delete("Term");
                var option = new CookieOptions
                {
                    Expires = DateTime.UtcNow.ToDefaultTimeZone().AddDays(1)
                };
                Response.Cookies.Append("Term", termId.ToString(), option);
            }

            return Ok();
        }

        #endregion Multiple Terms
    }
}
