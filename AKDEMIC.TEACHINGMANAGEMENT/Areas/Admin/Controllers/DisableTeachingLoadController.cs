// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.MANAGEMENT_SUPPORT + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN
        )]
    [Area("Admin")]
    [Route("admin/inhabilitar-carga")]
    public class DisableTeachingLoadController : BaseController
    {
        private readonly AkdemicContext _context;
        private readonly IDataTablesService _dataTablesService;

        public DisableTeachingLoadController(
            AkdemicContext context,
            IDataTablesService dataTablesService
            )
        {
            _context = context;
            _dataTablesService = dataTablesService;
        }

        [HttpGet]
        public IActionResult Index() => View();

        [HttpGet("get-secciones-datatable")]
        public async Task<IActionResult> GetSectionsDataTable(Guid termId, Guid? careerId, Guid? curriculumId, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();

            var query = _context.Sections
                .Where(x => x.CourseTerm.TermId == termId)
                .AsNoTracking();

            if (careerId.HasValue && careerId != Guid.Empty)
                query = query.Where(x => x.CourseTerm.Course.CareerId == careerId || x.CourseTerm.Course.AcademicYearCourses.Any(y => y.Course.CareerId == careerId));

            if (curriculumId.HasValue)
                query = query.Where(x => x.CourseTerm.Course.AcademicYearCourses.Any(y => y.CurriculumId == curriculumId));

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower().Trim();
                query = query.Where(x => x.CourseTerm.Course.Code.Contains(search) || x.CourseTerm.Course.Name.Contains(search));
            }

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.CourseTerm.Course.Name)
                .Select(x => new
                {
                    x.Id,
                    x.Code,
                    CourseCode = x.CourseTerm.Course.Code,
                    CourseName = x.CourseTerm.Course.Name,
                    Enrolled = x.StudentSections.Count(),
                    x.TeachingLoadEnabled,
                    TeacherSections = x.TeacherSections.Select(y => new
                    {
                        y.Teacher.User.FullName
                    }).ToList()
                })
                .Skip(parameters.PagingFirstRecord)
                .Take(parameters.RecordsPerDraw)
                .ToListAsync();

            return Ok(new
            {
                Data = data,
                parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsFiltered
            });
        }

        [HttpPost("inhabilitar")]
        public async Task<IActionResult> DisableSection(Guid sectionId)
        {
            var section = await _context.Sections.Where(x => x.Id == sectionId).FirstOrDefaultAsync();
            section.TeachingLoadEnabled = !section.TeachingLoadEnabled;

            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
