using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.COLLECTION + "," + ConstantHelpers.ROLES.TREASURY + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN+ "," + CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.TREASURY_OPERATOR)]
    [Area("Report")]
    [Route("reportes/cuentas-corrientes")]
    public class CurrentAccountController : BaseController
    {
        private readonly ICurrentAccountService _currentAccountService;
        public CurrentAccountController(UserManager<ApplicationUser> userManager,
            ICurrentAccountService currentAccountService, IDataTablesService dataTablesService) : base(userManager, dataTablesService)
        {
            _currentAccountService = currentAccountService;
        }
        /// <summary>
        /// Vista del reporte de ingresos por cuenta corriente
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de cuentas corrientes con los ingresos obtenidos en el rango de fechas
        /// </summary>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de cuentas corrientes</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string startDate, string endDate, string search, int type)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _currentAccountService.GetDatatableReport(sentParameters, search, start, end, type);

            return Ok(result);
        }
    }
}
