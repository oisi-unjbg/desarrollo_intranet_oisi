using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE + ","+ ConstantHelpers.ROLES.SUPERADMIN)]
    [Area("Admin")]
    [Route("admin/reporte_alertas_atencion")]
    public class ReportAlertAtendedController : BaseController
    {
        private readonly IInstitutionalAlertService _institutionalAlertService;

        public ReportAlertAtendedController(IInstitutionalAlertService institutionalAlertService) : base()
        {
            _institutionalAlertService = institutionalAlertService;
        }

        /// <summary>
        /// Obtiene la vista inicial del reporte de alertas de atencion
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista para los graficos del reporte de la dependencia
        /// </summary>
        /// <param name="did">Identificador de la dependecia</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("chart/{did}")]
        public async Task<IActionResult> GetChartReport(Guid did)
        {
            var result = await _institutionalAlertService.GetInstitutionalAlertsCountGroupByStatus(did);
            return Ok(result);
        }

    }
}
