using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.Permit;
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
    public class PermitController : BaseController
    {
        private readonly IScalePermitAuthorizationService _scalePermitAuthorizationService;
        private readonly IStringLocalizer<PermitController> _localizer;

        public PermitController(IScalePermitAuthorizationService scalePermitAuthorizationService,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<PermitController> localizer, IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials,userManager)
        {
            _scalePermitAuthorizationService = scalePermitAuthorizationService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtener una lista de los permisos registrados para el usuario logeado
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("permisos/listar")]
        public async Task<IActionResult> GetPermitAuthorizations()
        {
            var user = await _userManager.GetUserAsync(User);
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _scalePermitAuthorizationService.GetPermitAuthorizationsByPaginationParameters(user.Id, paginationParameter);

            var filterRecords = await _scalePermitAuthorizationService.GetPermitAuthorizationsQuantity(user.Id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista de detalle del permiso especificado
        /// </summary>
        /// <param name="permitId">Identificador del permiso</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("permisos/{permitId}/detalle")]
        public async Task<IActionResult> PermitDetail(Guid permitId)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var permit = await _scalePermitAuthorizationService.Get(permitId);

                if (permit == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "Vacation");
                }

                var viewModel = new PermitViewModel
                {
                    PermitId = permit.Id,
                    UserId = permit.UserId,
                    Reason = permit.Reason,
                    ResolutionNumber = permit.ResolutionNumber,
                    IssueAgency = permit.IssueAgency,
                    Observation = permit.Observation,
                    LicenseResolutionTypeId = permit.LicenseResolutionTypeId,
                    IsRemunerated = permit.IsRemunerated,
                    PermitHour = permit.PermitHour,
                    ResolutionDocumentUrl = permit.ResolutionDocument,
                    BeginDate = permit.BeginDate.ToLocalDateFormat(),
                    EndDate = permit.EndDate.ToLocalDateFormat(),
                    ExpeditionDate = permit.ExpeditionDate.ToLocalDateFormat()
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
