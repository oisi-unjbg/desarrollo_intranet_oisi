using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.PREUNIVERSITARY.Controllers;
using AKDEMIC.PREUNIVERSITARY.Helpers;
using AKDEMIC.SERVICE.Services.Preuniversitary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.PREUNIVERSITARY_ADMIN)]
    [Area("Admin")]
    [Route("reportes/avance-grupo")]
    public class PreuniversitaryGroupProgressReportController : BaseController
    {
        private readonly IPreuniversitaryGroupService _preuniversitaryGroupService;
        private readonly IDataTablesService _dataTablesService;

        public PreuniversitaryGroupProgressReportController(
            IPreuniversitaryGroupService preuniversitaryGroupService,
            IDataTablesService dataTablesService
            )
        {
            _preuniversitaryGroupService = preuniversitaryGroupService;
            _dataTablesService = dataTablesService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid preuniversitaryTermId, string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _preuniversitaryGroupService.GetReportAdvanceDatatable(parameters, preuniversitaryTermId, searchValue);
            return Ok(result);
        }

        [HttpGet("{groupId}/temas/get")]
        public async Task<IActionResult> GetTemaries(Guid groupId, bool? status = null)
        {
            var result = await _preuniversitaryGroupService.GetTemaries(groupId, status);
            return Ok(result);
        }
    }
}