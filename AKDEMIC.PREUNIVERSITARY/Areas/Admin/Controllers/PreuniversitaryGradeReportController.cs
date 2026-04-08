using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.PREUNIVERSITARY.Controllers;
using AKDEMIC.SERVICE.Services.Preuniversitary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.PREUNIVERSITARY_ADMIN)]
    [Area("Admin")]
    [Route("admin/reporte-de-notas")]
    public class PreuniversitaryGradeReportController: BaseController
    {
        private readonly IPreuniversitaryPostulantService _preuniversitaryPostulantService;
        private readonly IDataTablesService _dataTablesService;

        public PreuniversitaryGradeReportController(
            IPreuniversitaryPostulantService preuniversitaryPostulantService,
            IDataTablesService dataTablesService
            )
        {
            _preuniversitaryPostulantService = preuniversitaryPostulantService;
            _dataTablesService = dataTablesService;
        }

        public IActionResult Index() => View();

        [HttpGet("detalle/{id}")]
        public IActionResult Detail(Guid id)
        {
            return View(id);
        }

        [HttpGet("postulantes/{termId}")]
        public async Task<IActionResult> GetPostulanPayments(string searchValue, Guid termId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _preuniversitaryPostulantService.GetPostulantsDatatable(parameters, termId, searchValue);
            return Ok(result);
        }

        [HttpGet("obtener-notas/{pid}")]
        public async Task<IActionResult> GetGradesByStudentAsync(Guid pid)
        {
            var userGroups = await _preuniversitaryPostulantService.GetGradesByStudent(pid);
            return Ok(userGroups);
        }
    }
}
