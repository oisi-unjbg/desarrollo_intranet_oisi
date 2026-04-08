// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using AKDEMIC.ACADEMICEXCHANGE.Areas.Postulant.Models.ContactMessage;
using AKDEMIC.ACADEMICEXCHANGE.Controllers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.AcademicExchange;
using AKDEMIC.SERVICE.Services.AcademicExchange.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Postulant.Controllers
{
    [Area("Postulant")]
    [Route("postulante/mensajes-contactenos")]
    [Authorize]
    public class ContactMessageController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IUserService _userService;
        private readonly IAeContactMessageService _aeContactMessageService;

        public ContactMessageController(
            IDataTablesService dataTablesService,
            IUserService userService,
            IAeContactMessageService aeContactMessageService
            )
        {
            _dataTablesService = dataTablesService;
            _userService = userService;
            _aeContactMessageService = aeContactMessageService;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get-datatable")]
        public async Task<IActionResult> GetDatatable()
        {
            var paramters = _dataTablesService.GetSentParameters();
            var user = await _userService.GetUserByClaim(User);
            var result = await _aeContactMessageService.GetDatatableByUser(paramters, user.Id);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(ContactMessageViewModel model)
        {
            var user = await _userService.GetUserByClaim(User);

            var entity = new AeContactMessage
            {
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                UserId = user.Id,
                Description = model.Description
            };

            await _aeContactMessageService.Insert(entity);
            return Ok();
        }
    }
}
