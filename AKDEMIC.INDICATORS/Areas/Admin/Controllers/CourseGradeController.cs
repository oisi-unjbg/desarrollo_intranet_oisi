using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.INDICATORS.Controllers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INDICATORS.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.INDICATORS_ADMIN)]
    [Area("Admin")]
    [Route("admin/notas-por-curso")]
    public class CourseGradeController : BaseController
    {
        private readonly IStudentSectionService _studentSectionService;
        public CourseGradeController(
            IStudentSectionService studentSection
        ) : base()
        {
            _studentSectionService = studentSection;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> GetStatusStudent(Guid termId, Guid courseId, Guid curriculumId, byte academicYear)
        {
            var result = await _studentSectionService.GetGradesByCourses(termId, null, null, curriculumId, null, courseId, academicYear);
            return Ok(result);
        }
    }
}