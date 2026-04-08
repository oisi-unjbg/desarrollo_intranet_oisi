// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using System;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin/reporte-historico-comedor")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE + "," + ConstantHelpers.ROLES.ADMIN_SOCIAL_WORKER)]
    public class ReportStudentCafeteriaBenefitController : BaseController
    {

        private readonly ICafeteriaStudentManagmentService _cafeteriaStudentManagmentService;
        private readonly ISelect2Service _select2Service;
        public ReportStudentCafeteriaBenefitController
        (
            IDataTablesService dataTablesService,
            ISelect2Service select2Service,
            ICafeteriaStudentManagmentService cafeteriaStudentManagmentService) : base(dataTablesService)
        {
            _select2Service = select2Service;
            _cafeteriaStudentManagmentService = cafeteriaStudentManagmentService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("estudiantes")]
        public async Task<IActionResult> GetHistoricCafeteria(Guid termId, byte? sisfohClasification = 0, Guid? categorizationLevelId = null, Guid? careerId = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            byte? sisfohClasificationVal = null;
            if (sisfohClasification.HasValue && sisfohClasification != 0)
                sisfohClasificationVal = sisfohClasification;

            var result = await _cafeteriaStudentManagmentService.GetHistoricInstituionalWelfareDatatable(sentParameters, termId, sisfohClasificationVal, categorizationLevelId, careerId);
            return Ok(result);
        }
    }
}
