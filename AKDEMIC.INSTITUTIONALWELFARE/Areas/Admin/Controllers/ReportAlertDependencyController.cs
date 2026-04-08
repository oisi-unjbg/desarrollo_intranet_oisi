using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Doctor.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE + "," + ConstantHelpers.ROLES.SUPERADMIN)]
    [Area("Admin")]
    [Route("admin/reporte_alerta_dependencias")]
    public class ReportAlertDependencyController : BaseController
    {
        private readonly IInstitutionalAlertService _institutionalAlertService;

        public ReportAlertDependencyController(IInstitutionalAlertService institutionalAlertService)
        {
            _institutionalAlertService = institutionalAlertService;
        }

        /// <summary>
        /// Obtiene la vista inicial del reporte de alertas de dependencias
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene el reporte del grafico de alertas de dependencias
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("chart")]
        public async Task<IActionResult> GetChartReport()
        {
            var result = await _institutionalAlertService.GetInstitutionalAlertGroupByDependency();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene las alertas por dependecia
        /// </summary>
        /// <param name="pid">Identificador de la dependencia</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{pid}/get")]
        public async Task<IActionResult> GetAlersbytDependency(Guid pid)
        {
            var institutionAlerts = await _institutionalAlertService.GetInstitutionalAlertsByDependecyId(pid);
            var result = institutionAlerts.Select(x => new
                {
                    type = x.Type,
                    description = x.Description,
                    registerdate = x.RegisterDate.ToShortDateString(),
                    status = x.Status

                }).ToList();

            return Ok(result);
        }
    }
}
