// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Server;
using AKDEMIC.SERVER.Areas.Admin.Models.TopBarModels;
using AKDEMIC.SERVICE.Services.Server.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.SERVER.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN)]
    [Area("Admin")]
    [Route("admin/barra-superior")]
    public class TopBarController : Controller
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IGeneralLinkService _generalLinkService;

        public TopBarController(
            IDataTablesService dataTablesService,
            IGeneralLinkService generalLinkService
            )
        {
            _dataTablesService = dataTablesService;
            _generalLinkService = generalLinkService;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get")]
        public async Task<IActionResult> GetDatatable()
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _generalLinkService.GetDatatable(parameters, ConstantHelpers.CAMPUS_GENERAL_LINK.TYPE.TOPBAR);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(TopBarLinkModel model)
        {
            var entity = new GeneralLink
            {
                Description = model.Description,
                Type = ConstantHelpers.CAMPUS_GENERAL_LINK.TYPE.TOPBAR,
                Link = model.Link
            };

            await _generalLinkService.Insert(entity);
            return Ok();
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(TopBarLinkModel model)
        {
            var entity = await _generalLinkService.Get(model.Id.Value);
            entity.Description = model.Description;
            entity.Link = model.Link;
            await _generalLinkService.Update(entity);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _generalLinkService.Get(id);
            await _generalLinkService.Delete(entity);
            return Ok();
        }

    }
}
