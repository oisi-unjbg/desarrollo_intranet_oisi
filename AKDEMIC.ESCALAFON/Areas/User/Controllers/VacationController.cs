using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.Vacation;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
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
    public class VacationController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IScaleVacationAuthorizationService _scaleVacationAuthorizationService;
        private readonly IStringLocalizer<VacationController> _localizer;

        public VacationController(IUserService userService, IScaleVacationAuthorizationService scaleVacationAuthorizationService,
            IStringLocalizer<VacationController> localizer, IStringLocalizer<SharedResource> sharedLocalizer,
            UserManager<ApplicationUser> userManager,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials,userManager)
        {
            _userService = userService;
            _scaleVacationAuthorizationService = scaleVacationAuthorizationService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene la vista inicial de vacaciones licencias del usuario logeado
        /// </summary>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("vacaciones-licencias")]
        public async Task<IActionResult> Index()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Detail", "User");
                }
                var viewModel = new IndexViewModel
                {
                    Id = user.Id,
                    UserName = user.FullName,
                    UserDni = user.Dni
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Detail", "User");
            }
        }

        /// <summary>
        /// Obtiene una lista de la vacaciones del usuario logeado
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("vacaciones/listar")]
        public async Task<IActionResult> GetVacationsAuthorizations()
        {
            var user = await _userManager.GetUserAsync(User);
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _scaleVacationAuthorizationService.GetVacationAuthorizationsByPaginationParameters(user.Id, paginationParameter);

            var filterRecords = await _scaleVacationAuthorizationService.GetVacationAuthorizationsQuantity(user.Id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista de detalle de la vacacion especificada para el usuario logeado
        /// </summary>
        /// <param name="vacationId">Identificador de la vacación</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("vacaciones/{vacationId}/detalle")]
        public async Task<IActionResult> VacationDetail( Guid vacationId)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var vacation = await _scaleVacationAuthorizationService.Get(vacationId);

                if (vacation == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "Vacation");
                }

                var viewModel = new VacationViewModel
                {
                    VacationId = vacation.Id,
                    UserId = vacation.UserId,
                    Reason = vacation.Reason,
                    ResolutionNumber = vacation.ResolutionNumber,
                    IssueAgency = vacation.IssueAgency,
                    Observation = vacation.Observation,
                    LicenseResolutionTypeId = vacation.LicenseResolutionTypeId,
                    DocumentType = vacation.DocumentType,
                    ResolutionDocumentUrl = vacation.ResolutionDocument,
                    BeginDate = vacation.BeginDate.ToLocalDateFormat(),
                    EndDate = vacation.EndDate.ToLocalDateFormat(),
                    ExpeditionDate = vacation.ExpeditionDate.ToLocalDateFormat()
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
