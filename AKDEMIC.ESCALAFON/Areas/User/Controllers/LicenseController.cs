using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.License;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ESCALAFON.Areas.User.Controllers
{
    [Area("User")]
    [Route("user/resolucion/usuarios")]
    [Authorize(Roles = ConstantHelpers.ROLES.TEACHERS)]
    public class LicenseController : BaseController
    {
        private readonly IScaleLicenseAuthorizationService _scaleLicenseAuthorizationService;
        private readonly IStringLocalizer<LicenseController> _localizer;

        public LicenseController(IScaleLicenseAuthorizationService scaleLicenseAuthorizationService,
            IStringLocalizer<LicenseController> localizer, IStringLocalizer<SharedResource> sharedLocalizer,
            UserManager<ApplicationUser> userManager,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials, userManager)
        {
            _scaleLicenseAuthorizationService = scaleLicenseAuthorizationService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene una lista de licencias para el usuario logeado
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("licencias/listar")]
        public async Task<IActionResult> GetLicenseAuthorizations()
        {
            var user = await _userManager.GetUserAsync(User);
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _scaleLicenseAuthorizationService.GetLicenseAuthorizationsByPaginationParameters(user.Id, paginationParameter);

            var filterRecords = await _scaleLicenseAuthorizationService.GetLicenseAuthorizationsQuantity(user.Id);
            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista de detalle para la licencia especificada del usuario logeado
        /// </summary>
        /// <param name="licenseId">Identificador de la licencia</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("licencias/{licenseId}/detalle")]
        public async Task<IActionResult> LicenseDetail(Guid licenseId)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var license = await _scaleLicenseAuthorizationService.Get(licenseId);

                if (license == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "Vacation");
                }

                var viewModel = new LicenseViewModel
                {
                    LicenseId = license.Id,
                    UserId = license.UserId,
                    Reason = license.Reason,
                    ResolutionNumber = license.ResolutionNumber,
                    IssueAgency = license.IssueAgency,
                    Observation = license.Observation,
                    LicenseResolutionTypeId = license.LicenseResolutionTypeId,
                    IsRemunerated = license.IsRemunerated,
                    ResolutionDocumentUrl = license.ResolutionDocument,
                    BeginDate = license.BeginDate.ToLocalDateFormat(),
                    EndDate = license.EndDate.ToLocalDateFormat(),
                    ExpeditionDate = license.ExpeditionDate.ToLocalDateFormat()
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Index", "Vacation");
            }
        }
    }
}
