// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN)]
    [Area("Admin")]
    [Route("admin/sugerencias")]
    public class UserSuggestionController : BaseController
    {
        private readonly IUserSuggestionService _userSuggestionService;
        private readonly IDataTablesService _dataTablesService;

        public UserSuggestionController(
            IUserSuggestionService userSuggestionService,
            IDataTablesService dataTablesService
        )
        {
            _userSuggestionService = userSuggestionService;
            _dataTablesService = dataTablesService;
        }

        public IActionResult Index()
        {
            return View();
        }


        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _userSuggestionService.GetAllUserSuggestionDatatable(sentParameters, null, searchValue);
            return Ok(result);
        }
    }
}
