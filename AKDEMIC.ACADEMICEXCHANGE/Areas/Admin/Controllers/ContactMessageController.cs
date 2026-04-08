// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using AKDEMIC.ACADEMICEXCHANGE.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.AcademicExchange;
using AKDEMIC.SERVICE.Services.AcademicExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin/mensajes-contactenos")]
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.ACADEMIC_EXCHANGE_ADMIN
        )]
    public class ContactMessageController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IAeContactMessageService _aeContactMessageService;

        public ContactMessageController(
            IDataTablesService dataTablesService,
            IAeContactMessageService aeContactMessageService
            )
        {
            _dataTablesService = dataTablesService;
            _aeContactMessageService = aeContactMessageService;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get-datatable")]
        public async Task<IActionResult> GetDatatable(string search)
        {
            var paramters = _dataTablesService.GetSentParameters();
            var result = await _aeContactMessageService.GetDatatable(paramters, search);
            return Ok(result);
        }
    }
}
