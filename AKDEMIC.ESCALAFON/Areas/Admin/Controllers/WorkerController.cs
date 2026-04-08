// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Payroll.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/trabajadores")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ESCALAFON_ADMIN)]
    public class WorkerController : BaseController
    {
        private readonly IWorkerService _workerService;
        public WorkerController(
            IDataTablesService dataTablesService,
            IWorkerService workerService
        ) : base(dataTablesService)
        {
            _workerService = workerService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetWorkersDatatable(string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _workerService.GetWorkersDatatable(sentParameters, searchValue);
            return Ok(result);
        }
    }
}
