// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.CAFETERIA.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Cafeteria.Implementations;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.CAFETERIA_ADMIN)]
    [Area("Admin")]
    [Route("admin/asistencia-historico")]
    public class HistoricAssistanceController : BaseController
    {
        private readonly ICafeteriaAssistanceService _cafeteriaAssistanceService;
        private readonly ISelect2Service _select2Service;
        private readonly IDataTablesService _dataTablesService;
        private readonly ITermService _termService;

        public HistoricAssistanceController(IDataTablesService dataTablesService,
    ICafeteriaAssistanceService cafeteriaAssistanceService,
    ITermService termService,
    ISelect2Service select2Service)
        {
            _dataTablesService = dataTablesService;
            _cafeteriaAssistanceService = cafeteriaAssistanceService;
            _termService = termService;
            _select2Service = select2Service;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("estudiantes/listar/datatable")]
        public async Task<IActionResult> GetStudentWithServiceForAssistanceDatatableClientSide(string date = null, byte? type = null)
        {
            var term = await _termService.GetActiveTerm();

            var result = await _cafeteriaAssistanceService.GetHistoricAssistance(term.Id, date, type);
            return Ok(result);
        }

        //[HttpGet("estudiantes/listar/detalle/datatable/{studentId}")]
        //public async Task<IActionResult> GetStudentWithServiceForAssistanceDatatableClientSide(Guid studentId)
        //{
        //    var result = await _cafeteriaAssistanceService.GetAssistanceDetail(studentId);
        //    return Ok(result);
        //}

        [HttpGet("estudiantes/listar/detalle/{studentId}")]
        public async Task<IActionResult> StudentDetail(Guid studentId)
        {
            ViewBag.StudentId = studentId;
            return View();
        }

        [HttpGet("estudiantes/listar/detalle/datatable/{studentId}")]
        public async Task<IActionResult> GetStudentWithServiceForAssistanceDatatableClientSide(Guid studentId, string date)
        {
            var result = await _cafeteriaAssistanceService.GetAssistanceDetail(studentId, date);
            return Ok(result);
        }

    }
}
