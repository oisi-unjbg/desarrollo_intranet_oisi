// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.PaymentRelationViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using AKDEMIC.TRANSPARENCYPORTAL.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TANSPARENCY_PORTAL_ADMIN)]
    [Route("administrador/relacion-pagos")]
    [Area("Admin")]
    public class PaymentRelationController : BaseController
    {
        private readonly ITransparencyPortalGeneralService _transparencyPortalGeneralService;
        private readonly ICloudStorageService _cloudStorageService;

        public PaymentRelationController(
            ITransparencyPortalGeneralService transparencyPortalGeneralService,
            ICloudStorageService cloudStorageService
            )
        {
            _transparencyPortalGeneralService = transparencyPortalGeneralService;
            _cloudStorageService = cloudStorageService;
        }

        public async Task<IActionResult> Index()
        {
            var tariff = await _transparencyPortalGeneralService.GetFirstByType(ConstantHelpers.TRANSPARENCYPORTALGENERAL.PAYMENT_RELATION);
            var tupa = await _transparencyPortalGeneralService.GetFirstByType(ConstantHelpers.TRANSPARENCYPORTALGENERAL.PAYMENT_RELATION_TUPA);

            var model = new PaymentRelationViewModel();

            if(tariff != null)
            {
                model.Id = tariff.Id;
                model.Url = tariff.Url;
                if (string.IsNullOrEmpty(tariff.Url))
                {
                    model.IsUrl = true;
                }
                else
                {
                    model.IsUrl = tariff.Url.StartsWith("http://") || tariff.Url.StartsWith("https://");
                }
            }

            if(tupa != null)
            {
                model.TupaId = tupa.Id;
                model.UrlTupa = tupa.Url;
                if (string.IsNullOrEmpty(tupa.Url))
                {
                    model.IsUrlTupa = true;
                }
                else
                {
                    model.IsUrlTupa = tupa.Url.StartsWith("http://") || tupa.Url.StartsWith("https://");
                }
            }

            return View(model);
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(PaymentRelationViewModel model)
        {
            var entity = await _transparencyPortalGeneralService.Get(model.Id);

            if (!model.IsUrl)
            {
                entity.Url = await _cloudStorageService.UploadFile(model.File.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_GENERAL_FILES, Path.GetExtension(model.File.FileName));
            }
            else
            {
                entity.Url = model.Url;
            }

            await _transparencyPortalGeneralService.Update(entity);

            return Ok();
        }

        [HttpPost("actualizar-tupa")]
        public async Task<IActionResult> UpdateTupa(PaymentRelationViewModel model)
        {
            var entity = await _transparencyPortalGeneralService.Get(model.TupaId);

            if (!model.IsUrl)
            {
                entity.Url = await _cloudStorageService.UploadFile(model.FileTupa.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_GENERAL_FILES, Path.GetExtension(model.FileTupa.FileName));
            }
            else
            {
                entity.Url = model.UrlTupa;
            }

            await _transparencyPortalGeneralService.Update(entity);

            return Ok();
        }

    }
}
