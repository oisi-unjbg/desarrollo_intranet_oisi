// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TEACHERS)]
    [Area("Teacher")]
    [Route("docente/documentos-digitales")]
    public class DigitalDocumentController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IUserService _userService;
        private readonly IDigitalDocumentService _digitalDocumentService;

        public DigitalDocumentController(
            IDataTablesService dataTablesService,
            IUserService userService,
            IDigitalDocumentService digitalDocumentService
            )
        {
            _dataTablesService = dataTablesService;
            _userService = userService;
            _digitalDocumentService = digitalDocumentService;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get-datatable")]
        public async Task<IActionResult> GetDatatable(string search)
        {
            var user = await _userService.GetUserByClaim(User);
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _digitalDocumentService.GetDigitalDocumentToTeacherDatatable(parameters, user.Id);
            return Ok(result);
        }
    }
}
