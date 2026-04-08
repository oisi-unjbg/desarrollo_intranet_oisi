using AKDEMIC.CORE.Services;
using AKDEMIC.RESOLUTIVEACTS.Controllers;
using AKDEMIC.RESOLUTIVEACTS.Helpers;
using AKDEMIC.SERVICE.Services.ResolutiveActs.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.RESOLUTIVEACTS.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.RESOLUTIVE_ACTS_ADMIN)]
    [Area("Admin")]
    [Route("admin/reportes")]
    public class ReportController : BaseController
    {
        private readonly IDocumentService _documentService;
        private readonly IDataTablesService _dataTablesService;

        public ReportController(IDocumentService documentService, IDataTablesService dataTablesService) : base()
        {
            _documentService = documentService;
            _dataTablesService = dataTablesService;
        }

        [HttpGet("test")]
        public IActionResult Test(string datetime)
        {
            return Ok(ConvertHelpers.DatepickerToDatetime(datetime));
        }

        [HttpGet("dependencias")]
        public async Task<IActionResult> GetDependencies()
        {
            var dependencies = await _documentService.GetDependencies();
            return Ok(dependencies);
        }

        [HttpGet("por-clasificador-categoria")]
        public IActionResult ReportSorterCategory()
        {
            return View();
        }

        [HttpGet("por-autor")]
        public IActionResult ReportDependency()
        {
            return View();
        }

        [HttpGet("fechas")]
        public IActionResult ReportDates()
        {
            return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetDocuments(Guid? dependencyId, Guid? sorterId, Guid? categoryId, string startDate, string endDate, string matter, int? year)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _documentService.GetDocumentsDatatable(parameters, null, matter, dependencyId, null, sorterId, categoryId, startDate, endDate, null, null, null, year);
            return Ok(result);
        }

        [HttpGet("chart-by-autor")]
        public async Task<IActionResult> GetReportToChart(Guid? dependencyId)
        {
            return Ok(await _documentService.GetReportByDependencyId(dependencyId));
        }
    }
}
