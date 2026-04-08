using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.Investigation;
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
    public class InvestigationController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IScaleSectionService _scaleSectionService;
        private readonly IScaleResolutionService _scaleResolutionService;
        private readonly IScaleResolutionTypeService _scaleResolutionTypeService;
        private readonly IScaleSectionResolutionTypeService _scaleSectionResolutionTypeService;
        private readonly IScaleExtraInvestigationFieldService _scaleExtraInvestigationFieldService;
        private readonly IStringLocalizer<InvestigationController> _localizer;

        public InvestigationController(IUserService userService, IScaleSectionService scaleSectionService,
            IScaleResolutionTypeService scaleResolutionTypeService, IScaleResolutionService scaleResolutionService,
            IScaleSectionResolutionTypeService scaleSectionResolutionTypeService,
            IScaleExtraInvestigationFieldService scaleExtraInvestigationFieldService,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<InvestigationController> localizer, IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials,userManager)
        {
            _userService = userService;
            _scaleResolutionService = scaleResolutionService;
            _scaleSectionService = scaleSectionService;
            _scaleResolutionTypeService = scaleResolutionTypeService;
            _scaleSectionResolutionTypeService = scaleSectionResolutionTypeService;
            _scaleExtraInvestigationFieldService = scaleExtraInvestigationFieldService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene la vista inicial de todas las investigacioens registradas al usuario logeado
        /// </summary>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("investigaciones")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.INVESTIGATION);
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
        /// Obtiene una vista de detalle para el tipo de resolucion
        /// </summary>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("investigaciones/tipos/{resolutionTypeId}/detalle")]
        public async Task<IActionResult> Detail( Guid resolutionTypeId)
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.INVESTIGATION);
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
        /// Lista las resoluciones creadas para el tipo de resolucion de la seccion de investigaciones para el usuario logeado
        /// </summary>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("investigaciones/tipos/{resolutionTypeId}/resoluciones/listar")]
        public async Task<IActionResult> GetResolutions(Guid resolutionTypeId, string search)
        {
            var user = await _userManager.GetUserAsync(User);
            var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.INVESTIGATION);
            var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, resolutionTypeId);

            if (!isActiveResolution)
                return BadRequest(GetProcessErrorResourceMessage());

            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _scaleResolutionService.GetInvestigationScaleResolutionsByPaginationParameters(user.Id, section.Id, resolutionTypeId, search, paginationParameter);

            var filterRecords = await _scaleResolutionService.GetScaleResolutionsQuantity(user.Id, section.Id, resolutionTypeId, search);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalla para la resolucion especificada del tipo de resolucion de la seccion de investigaciones para el usuario logeado
        /// </summary>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <param name="resolutionId">Identificador de la resolucion</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("investigaciones/tipos/{resolutionTypeId}/resoluciones/{resolutionId}/detalle")]
        public async Task<IActionResult> ResolutionDetail(Guid resolutionTypeId, Guid resolutionId)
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.INVESTIGATION);
                var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, resolutionType.Id);

                if (!isActiveResolution)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index");
                }

                var extraField = await _scaleExtraInvestigationFieldService.GetScaleExtraInvestigationFieldByResolutionId(resolution.Id);

                var viewModel = new ResolutionViewModel
                {
                    ResolutionId = resolution.Id,
                    UserId = resolution.UserId,
                    InvestigationParticipationTypeId = extraField.InvestigationParticipationTypeId,
                    ResolutionTypeId = resolutionType.Id,
                    ResolutionTypeName = resolutionType.Name,
                    ResolutionNumber = resolution.ResolutionNumber,
                    DocumentType = resolution.DocumentType,
                    IssueAgency = resolution.IssueAgency,
                    Observation = resolution.Observation,
                    ExpeditionDate = resolution.ExpeditionDate.ToLocalDateFormat(),
                    BeginDate = resolution.BeginDate.HasValue ? resolution.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = resolution.EndDate.HasValue ? resolution.EndDate.Value.ToLocalDateFormat() : null,
                    ResolutionDocumentUrl = resolution.ResolutionDocument,
                    WorkTitle = extraField.WorkTitle,
                    WorkType = extraField.WorkType,
                    WorkUrl = extraField.WorkUrl,
                    InstitutionPublication = extraField.InstitutionPublication,
                    PublicationDate = extraField.PublicationDate.HasValue ? extraField.PublicationDate.Value.ToLocalDateFormat() : null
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
