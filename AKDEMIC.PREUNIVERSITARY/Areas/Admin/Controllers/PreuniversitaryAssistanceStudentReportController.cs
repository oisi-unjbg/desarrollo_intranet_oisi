using System;
using System.Threading.Tasks;
using AKDEMIC.PREUNIVERSITARY.Helpers;
using AKDEMIC.PREUNIVERSITARY.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.PREUNIVERSITARY.Areas.Admin.ViewModels.PreuniversitaryAssistanceStudentReportViewModels;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Preuniversitary.Interfaces;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.PREUNIVERSITARY_ADMIN)]
    [Area("Admin")]
    [Route("reportes/asistencia-estudiante")]
    public class PreuniversitaryAssistanceStudentReportController : BaseController
    {
        private readonly IUserService _userService;
        private readonly ITermService _termService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IPreuniversitaryUserGroupService _preuniversitaryUserGroupService;
        private readonly IPreuniversitaryScheduleService _preuniversitaryScheduleService;
        private readonly IPreuniversitaryTermService _preuniversitaryTermService;
        public PreuniversitaryAssistanceStudentReportController(
            IUserService userService,
            ITermService termService,
            IDataTablesService dataTablesService,
            IPreuniversitaryUserGroupService preuniversitaryUserGroupService,
            IPreuniversitaryScheduleService preuniversitaryScheduleService,
            IPreuniversitaryTermService preuniversitaryTermService
            )
        {
            _userService = userService;
            _termService = termService;
            _dataTablesService = dataTablesService;
            _preuniversitaryUserGroupService = preuniversitaryUserGroupService;
            _preuniversitaryScheduleService = preuniversitaryScheduleService;
            _preuniversitaryTermService = preuniversitaryTermService;
        }

        public IActionResult Index() => View();

        [HttpGet("periodo/{termId}/alumno/{studentId}/detalle")]
        public async Task<IActionResult> Detail(Guid termId, string studentId)
        {
            var student = await _userService.Get(studentId);
            var pre = await _preuniversitaryTermService.Get(termId);
            //var term = await _termService.Get(pre.Name);
            var model = new StudentTermViewModel
            {
                StudentId = student.Id,
                TermId = pre.Id,
                TermName = pre.Name,
                StudentName = student.RawFullName
            };
            return View(model);
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetDatatable(Guid preuniversitaryTermId, string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var data = await _userService.GetPreuniversitaryStudentsDatatable(parameters, preuniversitaryTermId, searchValue);
            return Ok(data);
        }

        [HttpGet("periodo/{termId}/alumno/{studentId}/detalle/cursos/get")]
        public async Task<IActionResult> Get(Guid termId, string studentId)
        {
            var result = await _preuniversitaryUserGroupService.GetPreuniversitaryUserGroupList(termId, studentId);
            return Ok(result);
        }


        [HttpGet("periodo/{termId}/alumno/{studentId}/detalle/cursos/{userGroupId}/get")]
        public async Task<IActionResult> GetWeeksDetail(Guid termId, Guid userGroupId, bool? absent = null, int? week = null)
        {
            var result = await _preuniversitaryScheduleService.GetWeekDetails(termId, userGroupId, absent, week);
            return Ok(result);
        }

        [HttpGet("periodo/{termId}/alumno/{studentId}/detalle/semanas/get")]
        public async Task<IActionResult> GetWeeks(Guid termId)
        {
            var result = await _preuniversitaryScheduleService.GetWeeks(termId);
            return Ok(new { items = result });
        }
    }
}