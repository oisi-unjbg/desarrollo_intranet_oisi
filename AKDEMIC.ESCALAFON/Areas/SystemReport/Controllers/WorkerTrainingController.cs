// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.Controllers
{
    [Area("SystemReport")]
    [Route("reportes/capacitaciones")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin + "," + Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + Helpers.ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class WorkerTrainingController : BaseController
    {
        private readonly IWorkerTrainingService _workerTrainingService;
        public WorkerTrainingController(
            IDataTablesService dataTablesService,
            IWorkerTrainingService workerTrainingService
            ) : base(dataTablesService)
        {
            _workerTrainingService = workerTrainingService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetApplicationUsers(string search = null, int userType = -1)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            int? userTypeValue = null;
            if (userType != -1) userTypeValue = userType;

            var result = await _workerTrainingService.GetUsersWorkerTrainingDatatble(sentParameters, userTypeValue, search);

            return Ok(result);
        }
    }
}
