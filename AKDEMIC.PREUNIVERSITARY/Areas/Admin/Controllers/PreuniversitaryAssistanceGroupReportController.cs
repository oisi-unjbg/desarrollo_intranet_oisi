using AKDEMIC.CORE.Services;
using AKDEMIC.PREUNIVERSITARY.Controllers;
using AKDEMIC.PREUNIVERSITARY.Helpers;
using AKDEMIC.SERVICE.Services.Preuniversitary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.PREUNIVERSITARY_ADMIN)]
    [Area("Admin")]
    [Route("reportes/asistencia-grupo")]
    public class PreuniversitaryAssistanceGroupReportController : BaseController
    {
        private readonly IPreuniversitaryGroupService _preuniversitaryGroupService;
        private readonly IDataTablesService _dataTablesService;

        public PreuniversitaryAssistanceGroupReportController(
            IPreuniversitaryGroupService preuniversitaryGroupService,
            IDataTablesService dataTablesService
            )
        {
            _preuniversitaryGroupService = preuniversitaryGroupService;
            _dataTablesService = dataTablesService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid preuniversitaryTermId,string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _preuniversitaryGroupService.GetReportDatatable(parameters, preuniversitaryTermId, search);
            return Ok(result);
        }

        [HttpGet("{groupId}/alumnos/get")]
        public async Task<IActionResult> GetStudents(Guid groupId)
        {
            var result = await _preuniversitaryGroupService.GetStudentsByGroupId(groupId);
            return Ok(result);
        }
    }
}