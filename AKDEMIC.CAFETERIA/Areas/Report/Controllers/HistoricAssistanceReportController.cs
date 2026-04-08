// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using AKDEMIC.CAFETERIA.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Cafeteria.Implementations;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.CAFETERIA.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.CAFETERIA_ADMIN)]
    [Area("Report")]
    [Route("reporte/historico-asistencia")]
    public class HistoricAssistanceReportController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ICafeteriaStudentManagmentService _cafeteriaStudentManagmentService;
        private readonly ITermService _termService;

        public HistoricAssistanceReportController(IDataTablesService dataTablesService,
            ICafeteriaStudentManagmentService cafeteriaStudentManagmentService,
            ITermService termService)
        {
            _dataTablesService = dataTablesService;
            _cafeteriaStudentManagmentService = cafeteriaStudentManagmentService;
            _termService = termService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("get/datatable")]
        public async Task<IActionResult> GetDatatable(string searchValue, string date, byte? type)
        {
            var term = await _termService.GetActiveTerm();

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _cafeteriaStudentManagmentService.GetHistoricAssistanceDatatable(sentParameters, term.Id, date, type, searchValue);
            return Ok(result);
        }


    }
}
