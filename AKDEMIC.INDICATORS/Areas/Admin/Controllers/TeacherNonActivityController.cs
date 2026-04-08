using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AKDEMIC.INDICATORS.Controllers;
using AKDEMIC.INDICATORS.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INDICATORS.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.INDICATORS_ADMIN)]
    [Area("Admin")]
    [Route("admin/actividades-no-lectivas")]
    public class TeacherNonActivityController : BaseController
    {
        private readonly ITeacherService _teacherService;

        public TeacherNonActivityController(ITeacherService teacherService)
        {
            _teacherService = teacherService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> GetTeachers(Guid termId, int week, Guid? facultyId = null, Guid? teacherDedicationId = null)
        {
            IEnumerable<ENTITIES.Models.Generals.Teacher> result =
                await _teacherService.GetPerformanceByCareerAndTermAndWeekAndDedication(termId, week, facultyId,
                    teacherDedicationId);
            return Ok(new { data = result });
        }

        [HttpGet("resumen/get")]
        public async Task<IActionResult> GetSummaryTeachers(Guid termId, int week, Guid? facultyId = null, Guid? teacherDedicationId = null)
        {
            object result =
                await _teacherService.CountPerformanceByCareerAndTermAndWeekAndDedication(termId, week, facultyId,
                    teacherDedicationId);
            return Ok(new { data = result });
        }

        [HttpGet("grafico1")]
        public async Task<IActionResult> GetPieChart(Guid termId, int week, Guid facultyId, Guid teacherDedicationId)
        {
            object result =
                await _teacherService.CountPerformanceByCareerAndTermAndWeekAndDedication(termId,
                    week, facultyId, teacherDedicationId);
            return Ok(result);
        }

        [HttpGet("grafico2")]
        public async Task<IActionResult> GetBarChart(Guid termId, int week, Guid? facultyId = null, Guid? teacherDedicationId = null)
        {
            object result =
                await _teacherService.CountPerformanceByCareerAndTermAndWeekAndDedication(termId,
                    week, facultyId, teacherDedicationId);
            return Ok(result);
        }

        [HttpGet("grafico3")]
        public async Task<IActionResult> GetBarChart(Guid termId, Guid? facultyId = null, Guid? teacherDedicationId = null)
        {
            object result =
                await _teacherService.CountPerformanceByCareerAndTermAndWeekAndDedication(termId,
                    null, facultyId, teacherDedicationId);
            return Ok(result);
        }
    }
}