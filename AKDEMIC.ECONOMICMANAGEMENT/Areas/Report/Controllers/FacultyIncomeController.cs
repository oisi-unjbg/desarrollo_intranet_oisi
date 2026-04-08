using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.TREASURY_OPERATOR)]
    [Area("Report")]
    [Route("reportes/ingresos-facultad")]
    public class FacultyIncomeController : BaseController
    {
        private readonly IFacultyService _facultyService;
        public FacultyIncomeController(IDataTablesService dataTablesService,
             IFacultyService facultyService) : base(dataTablesService)
        {
            _facultyService = facultyService;
        }
        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(int? year, int type)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _facultyService.GetFacultyIncomesDatatable(sentParameters, year, type);
            return Ok(result);
        }
    }
}
