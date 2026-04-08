// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.FooterViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TANSPARENCY_PORTAL_ADMIN)]
    [Area("Admin")]
    [Route("admin/gestion-pie-pagina")]
    public class FooterController : BaseController
    {
        private readonly IConfigurationService _configurationService;

        public FooterController(
            IConfigurationService configurationService
            )
        {
            _configurationService = configurationService;
        }

        [HttpGet("información-contacto")]
        public async Task<IActionResult> ContactInformation()
        {
            var confiContactInformation = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TransparencyPortalManagement.CONTACT_INFORMATION);
            var model = new ContactInformationViewModel
            {
                Description = confiContactInformation
            };

            return View(model);
        }

        [HttpPost("información-contacto-actualizar")]
        public async Task<IActionResult> UpdateContactInformation(ContactInformationViewModel model)
        {
            await _configurationService.UpdateConfigurationValue(ConstantHelpers.Configuration.TransparencyPortalManagement.CONTACT_INFORMATION, model.Description);
            return Ok();
        }
    }
}
