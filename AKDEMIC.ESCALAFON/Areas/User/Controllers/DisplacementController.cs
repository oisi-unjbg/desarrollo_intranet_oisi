using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.Displacement;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.Section;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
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
    public class DisplacementController : BaseController
    {
        private readonly IDependencyService _dependencyService;
        private readonly IWorkerLaborInformationService _workerLaborInformationService;
        private readonly IScaleSectionService _scaleSectionService;
        private readonly IScaleResolutionService _scaleResolutionService;
        private readonly IScaleResolutionTypeService _scaleResolutionTypeService;
        private readonly IScaleSectionResolutionTypeService _scaleSectionResolutionTypeService;
        private readonly IScaleExtraDisplacementFieldService _scaleExtraDisplacementFieldService;
        private readonly IStringLocalizer<DisplacementController> _localizer;

        public DisplacementController(
            IUserService userService,
            IWorkerLaborInformationService workerLaborInformationService,
            IScaleSectionService scaleSectionService,
            IDataTablesService dataTablesService,
            IScaleResolutionTypeService scaleResolutionTypeService,
            IScaleResolutionService scaleResolutionService,
            IScaleSectionResolutionTypeService scaleSectionResolutionTypeService,
            IDependencyService dependencyService,
            IScaleExtraDisplacementFieldService scaleExtraDisplacementFieldService,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<DisplacementController> localizer,
            IStringLocalizer<SharedResource> sharedLocalizer, 
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(dataTablesService,sharedLocalizer, storageCredentials, userService, userManager)
        {
            _dependencyService = dependencyService;
            _workerLaborInformationService = workerLaborInformationService;
            _scaleResolutionService = scaleResolutionService;
            _scaleSectionService = scaleSectionService;
            _scaleResolutionTypeService = scaleResolutionTypeService;
            _scaleSectionResolutionTypeService = scaleSectionResolutionTypeService;
            _scaleExtraDisplacementFieldService = scaleExtraDisplacementFieldService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene una lista con todos los desplazamientos para el usuario logeado
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("desplazamientos/datatable/get")]
        public async Task<IActionResult> GetRecordDatatable( string searchValue)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                ShowRecordNotFoundToastMessage();
                return BadRequest();
            }

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _scaleExtraDisplacementFieldService.GetDisplacementRecordByUser(sentParameters, user.Id, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una vista inicial de los desplazamientos
        /// </summary>
        /// <returns>Retorna una vista o redirecciona</returns>
        [HttpGet("desplazamientos")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.DISPLACEMENT);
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
        /// Obtiene una vista de detalle para el tipo de resolucion de la seccion de desplazamientos para el usuario logeado
        /// </summary>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("desplazamientos/tipos/{resolutionTypeId}/detalle")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.DISPLACEMENT);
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
        /// Obtiene una lista de resoluciones para el tipo de resolucion de la seccion de desplazamientos para el usuario logeado
        /// </summary>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("desplazamientos/tipos/{resolutionTypeId}/resoluciones/listar")]
        public async Task<IActionResult> GetResolutions(Guid resolutionTypeId, string search)
        {
            var user = await _userManager.GetUserAsync(User);
            var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.DISPLACEMENT);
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
        /// Obtiene la vista de detalle para la resolucion especificada del tipo de resolucion para la seccion de desplazamientos del usuario logeado
        /// </summary>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <param name="resolutionId">Identificador de la resolucion</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("desplazamientos/tipos/{resolutionTypeId}/resoluciones/{resolutionId}/detalle")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.DISPLACEMENT);
                var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, resolutionType.Id);

                if (!isActiveResolution)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index");
                }

                var extraField = await _scaleExtraDisplacementFieldService.GetScaleExtraDisplacementFieldByResolutionId(resolution.Id);
                var laborinformation = await _workerLaborInformationService.GetByUserId(user.Id);

                string campus = "";
                string building = "";

                if (laborinformation != null)
                {
                    if (laborinformation.Campus != null) campus = laborinformation.Campus.Name;
                    if (laborinformation.Building != null) building = laborinformation.Building.Name;
                }

                var viewModel = new ResolutionViewModel
                {
                    ResolutionId = resolution.Id,
                    UserId = resolution.UserId,
                    ResolutionTypeId = resolutionType.Id,
                    ResolutionTypeName = resolutionType.Name,
                    Campus = campus,
                    Building = building,
                    ResolutionNumber = resolution.ResolutionNumber,
                    DocumentType = resolution.DocumentType,
                    Observation = resolution.Observation,
                    IssueAgency = resolution.IssueAgency,
                    ExpeditionDate = resolution.ExpeditionDate.ToLocalDateFormat(),
                    BeginDate = resolution.BeginDate.HasValue ? resolution.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = resolution.EndDate.HasValue ? resolution.EndDate.Value.ToLocalDateFormat() : null,
                    ResolutionDocumentUrl = resolution.ResolutionDocument,
                    LaborPosition = extraField.LaborPosition,
                    LaborPositionType = extraField.LaborPositionType,
                    OriginDependencyName = extraField.OriginDependencyId.HasValue ? (await _dependencyService.Get(extraField.OriginDependencyId.Value)).Name : null,
                    DestinationDependencyName = extraField.DestinationDependencyId.HasValue ? (await _dependencyService.Get(extraField.DestinationDependencyId.Value)).Name : null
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
