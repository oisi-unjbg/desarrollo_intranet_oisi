using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.TREASURY_OPERATOR)]
    [Area("Report")]
    [Route("reportes/ingresos-mensuales")]
    public class MonthlyIncomeController : BaseController
    {
        private readonly IDependencyService _dependencyService;
        public MonthlyIncomeController(UserManager<ApplicationUser> userManager,
             IDataTablesService dataTablesService,
             IDependencyService dependencyService) : base(userManager, dataTablesService)
        {
            _dependencyService = dependencyService;
        }
        /// <summary>
        /// Vista del reporte de ingresos mensuales totales por dependencia
        /// </summary>
        /// <returns>Vista de inicio</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de dependencias con los ingresos obtenidos por mes durante todo el año indicado
        /// </summary>
        /// <param name="year">Año</param>
        /// <returns></returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(int? year)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _dependencyService.GetDependencyDatatableReportManual(sentParameters, year);
            return Ok(result);
        }
    }
}
