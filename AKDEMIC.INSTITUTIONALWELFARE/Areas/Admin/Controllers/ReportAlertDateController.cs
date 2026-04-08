using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE + "," + ConstantHelpers.ROLES.SUPERADMIN)]
    [Area("Admin")]
    [Route("admin/reporte_alertas_fechas")]
    public class ReportAlertDateController : BaseController
    {
        private readonly IInstitutionalAlertService _institutionalAlertService;

        public ReportAlertDateController(IInstitutionalAlertService institutionalAlertService)
        {
            _institutionalAlertService = institutionalAlertService;
        }
        /// <summary>
        /// Obtiene la vista inicial del reporte de fechas de alertas
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }


        /// <summary>
        /// Retorna una lista para el grafico del reporte de alertas
        /// </summary>
        /// <param name="StartDate">Fecha de inicio</param>
        /// <param name="EndDate">Fecha de fin</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("chart")]
        public async Task<IActionResult> GetChartReport(string StartDate, string EndDate)
        {
            try
            {
                if (string.IsNullOrEmpty(StartDate) || string.IsNullOrEmpty(EndDate))
                    return BadRequest("Ingresar fechas");

                var startDatetime = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(StartDate); 
                var endDatetime = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(EndDate);
                var result = await _institutionalAlertService.GetInstitutionalAlertGroupByDependency(startDatetime, endDatetime);
                return Ok(result);
            }
            catch(Exception ex)
            {
                throw ex;
            }

        }
    }
}
