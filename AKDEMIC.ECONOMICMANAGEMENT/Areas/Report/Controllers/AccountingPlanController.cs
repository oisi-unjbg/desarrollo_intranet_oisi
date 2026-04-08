// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.COLLECTION + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.TREASURY_OPERATOR)]
    [Area("Report")]
    [Route("reportes/plan-contable")]
    public class AccountingPlanController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IAccountingPlanService _accountingPlanService;
        public AccountingPlanController(IAccountingPlanService accountingPlanService, IDataTablesService dataTablesService)
        {
            _dataTablesService = dataTablesService;
            _accountingPlanService = accountingPlanService;
        }
        /// <summary>
        /// Vista del reporte de planes contables
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de planes contables con sus ingresos según el rango de fechas
        /// </summary>
        /// <param name="startDate">Fecha inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de planes contables</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string startDate, string endDate, string search, bool showAll)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = CORE.Helpers.ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _accountingPlanService.GetReportDatatable(sentParameters, search, start, end, showAll);

            return Ok(result);
        }
    }
}
