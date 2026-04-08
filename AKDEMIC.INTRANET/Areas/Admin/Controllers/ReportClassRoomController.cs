// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.INTRANET.Controllers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INTRANET.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INTRANET_ADMIN + "," + ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("Admin")]
    [Route("admin/reporte_ambientes")]
    public class ReportClassRoomController : BaseController
    {
        private readonly IClassroomService _classroomService;
        public ReportClassRoomController(
            IDataTablesService dataTablesService,
            IClassroomService classroomService
        ) : base(dataTablesService)
        {
            _classroomService = classroomService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(Guid? termId = null, string searchValue = null)
        {
            //Reporte de escuelas acreditadas hasta la fecha
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _classroomService.GetIntranetReportClassroomDatatable(sentParameters, termId, searchValue);
            return Ok(result);
        }
    }
}
