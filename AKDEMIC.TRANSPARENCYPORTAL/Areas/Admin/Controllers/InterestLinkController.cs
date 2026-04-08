// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Portal;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.InterestLinkViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TANSPARENCY_PORTAL_ADMIN)]
    [Area("Admin")]
    [Route("admin/enlaces-interes")]
    public class InterestLinkController : BaseController
    {
        private readonly ITransparencyPortalInterestLinkService _transparencyPortalInterestLinkService;
        private readonly IDataTablesService _dataTablesService;

        public InterestLinkController(
            ITransparencyPortalInterestLinkService transparencyPortalInterestLinkService,
            IDataTablesService dataTablesService
            )
        {
            _transparencyPortalInterestLinkService = transparencyPortalInterestLinkService;
            _dataTablesService = dataTablesService;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _transparencyPortalInterestLinkService.GetDatatable(parameters, search, ConstantHelpers.TRANSPARENCY_PORTAL_INTEREST_LINK.TYPE.FOOTER);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(InterestLinkViewModel model)
        {
            var entity = new TransparencyPortalInterestLink
            {
                Icon = model.Icon,
                Text = model.Text,
                Url = model.Url,
                Type = ConstantHelpers.TRANSPARENCY_PORTAL_INTEREST_LINK.TYPE.FOOTER
            };

            await _transparencyPortalInterestLinkService.Insert(entity);
            return Ok();
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(InterestLinkViewModel model)
        {
            var entity = await _transparencyPortalInterestLinkService.Get(model.Id.Value);

            entity.Icon = model.Icon;
            entity.Text = model.Text;
            entity.Url = model.Url;

            await _transparencyPortalInterestLinkService.Update(entity);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _transparencyPortalInterestLinkService.Get(id);
            await _transparencyPortalInterestLinkService.Delete(entity);
            return Ok();
        }
    }
}
