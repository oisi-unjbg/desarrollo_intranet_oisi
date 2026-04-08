// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Server;
using AKDEMIC.SERVER.Areas.Admin.Models.SystemModels;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Server.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.SERVER.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN)]
    [Area("Admin")]
    [Route("admin/sistemas")]
    public class SystemController : Controller
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IGeneralLinkService _generalLinkService;
        private readonly ICloudStorageService _cloudStorageService;
        private readonly IConfigurationService _configurationService;
        private readonly IGeneralLinkRoleService _generalLinkRoleService;

        public SystemController(
            IDataTablesService dataTablesService,
            IGeneralLinkService generalLinkService,
            ICloudStorageService cloudStorageService,
            IConfigurationService configurationService,
            IGeneralLinkRoleService generalLinkRoleService
            )
        {
            _dataTablesService = dataTablesService;
            _generalLinkService = generalLinkService;
            _cloudStorageService = cloudStorageService;
            _configurationService = configurationService;
            _generalLinkRoleService = generalLinkRoleService;
        }

        public async Task<IActionResult> Index()
        {
            var confi = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Server.ENABLE_CUSTOM_SYSTEMS);
            ViewBag.Confi = confi;
            return View();
        }

        [HttpPost("actualizar-sistemas-personalizados")]
        public async Task<IActionResult> UpdateEnableCustomSystems(bool value)
        {
            await _configurationService.UpdateConfigurationValue(ConstantHelpers.Configuration.Server.ENABLE_CUSTOM_SYSTEMS, value.ToString());
            return Ok();
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetDatatable()
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _generalLinkService.GetDatatable(parameters, ConstantHelpers.CAMPUS_GENERAL_LINK.TYPE.SYSTEM);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(SystemModel model)
        {
            var url = await _cloudStorageService.UploadFile(
                model.File.OpenReadStream(),
                ConstantHelpers.CONTAINER_NAMES.CAMPUS_IMAGES,
                Path.GetExtension(model.File.FileName));

            var entity = new GeneralLink
            {
                Description = model.Description,
                Type = ConstantHelpers.CAMPUS_GENERAL_LINK.TYPE.SYSTEM,
                Link = model.Link,
                ImageUrl = url,
            };

            if (model.RolesId != null && model.RolesId.Any())
            {
                entity.GeneralLinkRoles = model.RolesId.Select(y => new GeneralLinkRole
                {
                    ApplicationRoleId = y
                }).ToList();
            }

            await _generalLinkService.Insert(entity);
            return Ok();
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(SystemModel model)
        {
            var entity = await _generalLinkService.Get(model.Id.Value);
            var roles = await _generalLinkRoleService.GetGeneralLinkRoles(entity.Id);

            await _generalLinkRoleService.DeleteRange(roles);

            entity.Description = model.Description;
            entity.Link = model.Link;

            if (model.File != null)
            {
                await _cloudStorageService.TryDelete(entity.ImageUrl, ConstantHelpers.CONTAINER_NAMES.CAMPUS_IMAGES);

                var url = await _cloudStorageService.UploadFile(
                    model.File.OpenReadStream(),
                    ConstantHelpers.CONTAINER_NAMES.CAMPUS_IMAGES,
                    Path.GetExtension(model.File.FileName));

                entity.ImageUrl = url;
            }

            if (model.RolesId != null && model.RolesId.Any())
            {
                var rolesToAdd = model.RolesId.Select(x => new GeneralLinkRole
                {
                    ApplicationRoleId = x,
                    GeneralLinkId = entity.Id
                }).ToList();

                await _generalLinkRoleService.InsertRange(rolesToAdd);
            }

            await _generalLinkService.Update(entity);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _generalLinkService.Get(id);
            var roles = await _generalLinkRoleService.GetGeneralLinkRoles(entity.Id);

            await _generalLinkRoleService.DeleteRange(roles);
            await _generalLinkService.Delete(entity);

            return Ok();
        }
    }
}
