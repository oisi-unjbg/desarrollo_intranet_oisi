using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.INCOMES+ "," + CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.TREASURY_OPERATOR)]
    [Area("Report")]
    [Route("reportes/centros-costo")]
    public class DependencyController : BaseController
    {
        private readonly IDependencyService _dependencyService;
        public DependencyController(UserManager<ApplicationUser> userManager,
             IDataTablesService dataTablesService,
            IDependencyService dependencyService) : base(userManager, dataTablesService)
        {
            _dependencyService = dependencyService;
        }
        /// <summary>
        /// Vista del reporte de ingresos por centro de costo
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de dependencias con los ingresos totales obtenidos en el rango de fechas
        /// </summary>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de dependencias</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string startDate, string endDate, string search, bool showAll)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _dependencyService.GetDependencyDatatableReport(sentParameters, search, start, end, showAll);

            return Ok(result);
        }
        /// <summary>
        /// Retorna el monto total de ingresos en el rango de fechas
        /// </summary>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Texto con el monto total</returns>
        [HttpGet("get/total")]
        public async Task<IActionResult> GetTotalAmount(string startDate, string endDate, string search)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var result = await _dependencyService.GetDependencyDatatableReportTotalAmount(search, start, end);

            return Ok($"S/. {result:F2}");
        }
    }
}
