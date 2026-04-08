// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Portal;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.AdmissionViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using AKDEMIC.TRANSPARENCYPORTAL.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TANSPARENCY_PORTAL_ADMIN)]
    [Route("administrador/remuneraciones")]
    [Area("Admin")]
    public class RemunerationController : BaseController
    {
        private readonly ITransparencyPortalGeneralService _transparencyPortalGeneralService;
        private readonly ICloudStorageService _cloudStorageService;
        private readonly ITransparencyPortalGeneralFileService _transparencyPortalGeneralFileService;

        public RemunerationController(
            ITransparencyPortalGeneralService transparencyPortalGeneralService,
            ICloudStorageService cloudStorageService,
            ITransparencyPortalGeneralFileService transparencyPortalGeneralFileService
            )
        {
            _transparencyPortalGeneralService = transparencyPortalGeneralService;
            _cloudStorageService = cloudStorageService;
            _transparencyPortalGeneralFileService = transparencyPortalGeneralFileService;
        }

        public async Task<IActionResult> Index()
        {
            var information = await _transparencyPortalGeneralService.GetFirstByType(ConstantHelpers.TRANSPARENCYPORTALGENERAL.REMUNERATIONS_AND_BONUSES);

            var model = new MissionVisionViewModel
            {
                Id = information.Id,
                Title = information.Title,
            };

            if (information != null)
            {
                var files = await _transparencyPortalGeneralFileService.GetAll(information.Id);
                model.UrlFile = files.Select(x => x.Path).FirstOrDefault();
            }

            return View(model);
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(MissionVisionViewModel model)
        {
            var entity = await _transparencyPortalGeneralService.Get(model.Id);
            var files = await _transparencyPortalGeneralFileService.GetAll(entity.Id);

            if (model.File != null)
            {
                entity.Title = null;
                await _transparencyPortalGeneralFileService.DeleteRange(files);

                var url = await _cloudStorageService.UploadFile(
                    model.File.OpenReadStream(),
                    ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_GENERAL_FILES,
                    Path.GetExtension(model.File.FileName)
                    );

                var file = new TransparencyPortalGeneralFile
                {
                    TransparencyPortalGeneralId = entity.Id,
                    Path = url,
                    Name = model.File.FileName
                };

                await _transparencyPortalGeneralFileService.Insert(file);
            }
            else
            {
                var result = Uri.TryCreate(model.Title, UriKind.Absolute, out var uriResult)
                             && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
                if (!result) return BadRequest("Formato incorrecto de enlace. Debe incluir http:// o https://");

                await _transparencyPortalGeneralFileService.DeleteRange(files);

                entity.Title = model.Title;
                await _transparencyPortalGeneralService.Update(entity);
            }

            return Ok();
        }
    }
}
