// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Server;
using AKDEMIC.SERVER.Areas.Admin.Models.SliderModels;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Server.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.SERVER.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN)]
    [Area("Admin")]
    [Route("admin/slider")]
    public class SliderController : Controller
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IConfigurationService _configurationService;
        private readonly IGeneralLinkService _generalLinkService;
        private readonly ICloudStorageService _cloudStorageService;

        public SliderController(
           IDataTablesService dataTablesService,
           IConfigurationService configurationService,
           IGeneralLinkService generalLinkService,
           ICloudStorageService cloudStorageService
           )
        {
            _dataTablesService = dataTablesService;
            _configurationService = configurationService;
            _generalLinkService = generalLinkService;
            _cloudStorageService = cloudStorageService;
        }

        public async Task<IActionResult> Index()
        {
            var confi = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Server.ENABLE_SLIDER);
            ViewBag.Confi = confi;
            return View();
        }


        [HttpPost("habilitar-slider")]
        public async Task<IActionResult> UpdateEnableCustomSystems(bool value)
        {
            await _configurationService.UpdateConfigurationValue(ConstantHelpers.Configuration.Server.ENABLE_SLIDER, value.ToString());
            return Ok();
        }


        [HttpGet("get")]
        public async Task<IActionResult> GetDatatable()
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _generalLinkService.GetDatatable(parameters, ConstantHelpers.CAMPUS_GENERAL_LINK.TYPE.SLIDER);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(SliderModel model)
        {
            var url = await _cloudStorageService.UploadFile(
                model.File.OpenReadStream(),
                ConstantHelpers.CONTAINER_NAMES.CAMPUS_IMAGES,
                Path.GetExtension(model.File.FileName));

            var entity = new GeneralLink
            {
                Description = model.File.FileName,
                Type = ConstantHelpers.CAMPUS_GENERAL_LINK.TYPE.SLIDER,
                ImageUrl = url
            };

            await _generalLinkService.Insert(entity);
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
