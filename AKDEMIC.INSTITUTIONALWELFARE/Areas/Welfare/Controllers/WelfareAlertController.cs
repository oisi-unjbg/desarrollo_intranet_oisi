// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using System;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using AKDEMIC.CORE.Services;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE + "," + ConstantHelpers.ROLES.SUPERADMIN)]
    [Area("Welfare")]
    [Route("welfare/alertas-institucionales")]
    public class WelfareAlertController : BaseController
    {
        private readonly IWelfareAlertService _welfareAlertService;
        public WelfareAlertController(
            IWelfareAlertService welfareAlertService,
            IDataTablesService dataTablesService
        ) : base(dataTablesService)
        {
            _welfareAlertService = welfareAlertService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(int? status = -1, string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            int? statusValue = null;

            if (status != -1) statusValue = status;

            var result = await _welfareAlertService.GetAllDatatable(sentParameters, statusValue, searchValue);
            return Ok(result);
        }

        [HttpPost("{id}/resolver-alerta")]
        public async Task<IActionResult> SolveWelfareAlert(Guid id, string commentary)
        {
            var welfareAlert = await _welfareAlertService.Get(id);

            if (welfareAlert == null)
                return BadRequest("Sucedio un error");

            if (welfareAlert.Status != ConstantHelpers.WELFARE_ALERT.STATUS.PENDING)
                return BadRequest("Esta alerta ya no se encuentra pendiente");

            welfareAlert.Commentary = commentary;
            welfareAlert.Status = ConstantHelpers.WELFARE_ALERT.STATUS.SOLVED;

            await _welfareAlertService.Update(welfareAlert);

            return Ok();
        }
    }
}
