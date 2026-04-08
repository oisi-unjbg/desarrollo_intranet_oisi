using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.VisitManagement.Interfaces;
using AKDEMIC.VISITMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AKDEMIC.VISITMANAGEMENT.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin/reportes")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.VISIT_ADMINISTRATOR)]
    public class ReportController : BaseController
    {
        private readonly IVisitService _visitService;
        private readonly IVisitInformationService _visitInformationService;

        public ReportController(IVisitService visitService, IVisitInformationService visitInformationService,
            IDataTablesService dataTablesService) : base(dataTablesService)
        {
            _visitService = visitService;
            _visitInformationService = visitInformationService;
        }

        [HttpGet("reporte-dependencia")]
        public IActionResult DependenciesReport() => View();

        [HttpGet("reporte-dependencia-chart")]
        public async Task<IActionResult> GetDependenciesReportChart()
            => Ok(await _visitService.GetVisitByDependenciesChart());

        [HttpGet("reporte-visitante")]
        public IActionResult VisitorReport() => View();

        [HttpGet("reporte-visitante-chart")]
        public async Task<IActionResult> GetVisitorReportChart()
            => Ok(await _visitInformationService.GetVisitsByVisitorsChart());

        [HttpGet("reporte-fechas")]
        public IActionResult DatesReport() => View();

        [HttpGet("get-reporte-fechas")]
        public async Task<IActionResult> GetDatesReport(string startDate, string endDate)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _visitService.GetVisitDatatable(parameters, startDate, endDate);
            return Ok(result);
        }

    }
}
