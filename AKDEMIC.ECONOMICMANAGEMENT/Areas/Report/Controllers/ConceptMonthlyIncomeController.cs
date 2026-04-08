// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.TREASURY + "," + ConstantHelpers.ROLES.TREASURY_CHIEF + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.TREASURY_OPERATOR)]
    [Area("Report")]
    [Route("reportes/ingresos-mensuales-concepto")]
    public class ConceptMonthlyIncomeController : BaseController
    {
        private readonly IConceptService _conceptService;

        public ConceptMonthlyIncomeController(IDataTablesService dataTablesService,
            IConceptService conceptService) : base(dataTablesService)
        {
            _conceptService = conceptService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(int? year, int type)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _conceptService.GetConceptMonthlyIncomeDatatable(sentParameters, year, type);
            return Ok(result);
        }
    }
}
