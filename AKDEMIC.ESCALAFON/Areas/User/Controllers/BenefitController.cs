using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.Benefit;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.Section;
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
    public class BenefitController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IScaleSectionService _scaleSectionService;
        private readonly IScaleResolutionService _scaleResolutionService;
        private readonly IScaleResolutionTypeService _scaleResolutionTypeService;
        private readonly IScaleSectionResolutionTypeService _scaleSectionResolutionTypeService;
        private readonly IScaleExtraBenefitFieldService _scaleExtraBenefitFieldService;
        private readonly IStringLocalizer<BenefitController> _localizer;

        public BenefitController(IUserService userService, IScaleSectionService scaleSectionService,
            IScaleResolutionTypeService scaleResolutionTypeService, IScaleResolutionService scaleResolutionService,
            IScaleSectionResolutionTypeService scaleSectionResolutionTypeService,
            IScaleExtraBenefitFieldService scaleExtraBenefitFieldService,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<BenefitController> localizer, IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials,userManager)
        {
            _userService = userService;
            _scaleResolutionService = scaleResolutionService;
            _scaleSectionService = scaleSectionService;
            _scaleResolutionTypeService = scaleResolutionTypeService;
            _scaleSectionResolutionTypeService = scaleSectionResolutionTypeService;
            _scaleExtraBenefitFieldService = scaleExtraBenefitFieldService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene la vista inicial del record laboral
        /// </summary>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("record-laboral")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.BENEFITS);
                var resolutionTypes = await _scaleResolutionTypeService.GetScaleResolutionTypesBySectionId(section.Id);

                var viewModel = new IndexViewModel
                {
                    Id = user.Id,
                    SectionId = section.Id,
                    LstResolutions = resolutionTypes,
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
        /// Obtiene la vista de detalle del tipo de resolucion para la seccion de record laboral del usuario logeado
        /// </summary>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <returns>Retorna una vista o redirecciona </returns>
        [HttpGet("record-laboral/tipos/{resolutionTypeId}/detalle")]
        public async Task<IActionResult> Detail(Guid resolutionTypeId)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);

                if (user == null)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Detail", "User");
                }

                var resolutionType = await _scaleResolutionTypeService.Get(resolutionTypeId);

                if (resolutionType == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Detail", "User");
                }

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.BENEFITS);
                var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, resolutionType.Id);

                if (!isActiveResolution)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index");
                }

                var viewModel = new DetailViewModel
                {
                    Id = user.Id,
                    ResolutionTypeId = resolutionType.Id,
                    ResolutionTypeName = resolutionType.Name,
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
        /// Lista todas las resoluciones del tipo de resolucion especificado para la seccion del record laboral del usuario logeado
        /// </summary>
        /// <param name="resolutionTypeId">Identificador del Tipo de resolucion</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("record-laboral/tipos/{resolutionTypeId}/resoluciones/listar")]
        public async Task<IActionResult> GetResolutions(Guid resolutionTypeId, string search)
        {
            var user = await _userManager.GetUserAsync(User);
            var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.BENEFITS);
            var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, resolutionTypeId);

            if (!isActiveResolution)
                return BadRequest(GetProcessErrorResourceMessage());

            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _scaleResolutionService.GetScaleResolutionsByPaginationParameters(user.Id, section.Id, resolutionTypeId, search, paginationParameter);

            var filterRecords = await _scaleResolutionService.GetScaleResolutionsQuantity(user.Id, section.Id, resolutionTypeId, search);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle de la resolucion especificada, para el tipo de resolucion especificado dentro de la seccion del record laboral del usuario logeado
        /// </summary>
        /// <param name="resolutionTypeId">Identificador del Tipo de resolucion</param>
        /// <param name="resolutionId">Identificador de la resolucion</param>
        /// <returns>Retorna una vista o redireccion en caso de error</returns>
        [HttpGet("record-laboral/tipos/{resolutionTypeId}/resoluciones/{resolutionId}/detalle")]
        public async Task<IActionResult> ResolutionDetail( Guid resolutionTypeId, Guid resolutionId)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);

                var userExists = await _userService.Any(user.Id);

                if (!userExists)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Detail", "User");
                }

                var resolution = await _scaleResolutionService.Get(resolutionId);

                if (resolution == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Detail", "User");
                }

                var resolutionType = await _scaleResolutionTypeService.Get(resolutionTypeId);

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.BENEFITS);
                var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, resolutionType.Id);

                if (!isActiveResolution)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index");
                }

                var extraField = await _scaleExtraBenefitFieldService.GetScaleExtraBenefitFieldByResolutionId(resolution.Id);

                var viewModel = new ResolutionViewModel
                {
                    ResolutionId = resolution.Id,
                    UserId = resolution.UserId,
                    ResolutionTypeId = resolutionType.Id,
                    ResolutionTypeName = resolutionType.Name,
                    ResolutionNumber = resolution.ResolutionNumber,
                    DocumentType = resolution.DocumentType,
                    Observation = resolution.Observation,
                    IssueAgency = resolution.IssueAgency,
                    ExpeditionDate = resolution.ExpeditionDate.ToLocalDateFormat(),
                    BeginDate = resolution.BeginDate.HasValue ? resolution.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = resolution.EndDate.HasValue ? resolution.EndDate.Value.ToLocalDateFormat() : null,
                    ResolutionDocumentUrl = resolution.ResolutionDocument,
                    BenefitTypeId = extraField.BenefitTypeId,
                    Quinquennium = extraField.Quinquennium,
                    BenefitGranted = extraField.BenefitGranted,
                    IsQuinquennium = resolutionType.Name != "Acumulación de años de formación profesional",
                    AmountGranted = extraField.AmountGranted,
                    AccomplishmentQuinquenniumDate = extraField.AccomplishmentQuinquenniumDate.HasValue ? extraField.AccomplishmentQuinquenniumDate.Value.ToLocalDateFormat() : null
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Detail", "User");
            }
        }
    }
}
