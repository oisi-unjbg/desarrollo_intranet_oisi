using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.Contract;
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
    public class ContractController : BaseController
    {
        private readonly IDependencyService _dependencyService;
        private readonly IScaleSectionService _scaleSectionService;
        private readonly IScaleResolutionService _scaleResolutionService;
        private readonly IScaleResolutionTypeService _scaleResolutionTypeService;
        private readonly IScaleSectionResolutionTypeService _scaleSectionResolutionTypeService;
        private readonly IScaleExtraContractFieldService _scaleExtraContractFieldService;
        private readonly IStringLocalizer<ContractController> _localizer;

        public ContractController(
            IUserService userService,
            IDataTablesService dataTablesService,
            IScaleSectionService scaleSectionService,
            IScaleResolutionTypeService scaleResolutionTypeService,
            IScaleResolutionService scaleResolutionService,
            IScaleSectionResolutionTypeService scaleSectionResolutionTypeService,
            IDependencyService dependencyService,
            IScaleExtraContractFieldService scaleExtraContractFieldService,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<ContractController> localizer,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials
        ) : base(dataTablesService,sharedLocalizer, storageCredentials , userService , userManager)
        {
            _dependencyService = dependencyService;
            _scaleResolutionService = scaleResolutionService;
            _scaleSectionService = scaleSectionService;
            _scaleResolutionTypeService = scaleResolutionTypeService;
            _scaleSectionResolutionTypeService = scaleSectionResolutionTypeService;
            _scaleExtraContractFieldService = scaleExtraContractFieldService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene el historial del record laboral
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("history/datatable/get")]
        public async Task<IActionResult> GetRecordDatatable(string searchValue)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                ShowRecordNotFoundToastMessage();
                return BadRequest();
            }

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _scaleExtraContractFieldService.GetContractRecordByUser(sentParameters, user.Id, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista inicial de contratos del usuario logeado
        /// </summary>
        /// <returns>Retorna una vista o redirecciona</returns>
        [HttpGet("contratos")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.CONTRACTS);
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
        /// Obtiene el detalle del tipo de resolucion para la seccion de contratos para el usuario logeado
        /// </summary>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("contratos/tipos/{resolutionTypeId}/detalle")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.CONTRACTS);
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
        /// Obtiene una lista de resoluciones para el tipo de resolucion especificado de la seccion de contratos para el usuario logeado
        /// </summary>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("contratos/tipos/{resolutionTypeId}/resoluciones/listar")]
        public async Task<IActionResult> GetResolutions(Guid resolutionTypeId, string search)
        {
            var user = await _userManager.GetUserAsync(User);
            var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.CONTRACTS);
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
        /// Obtiene la vista de detalle de la resolucion especificada para la seccion de contratos del usuario logeado
        /// </summary>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <param name="resolutionId">Identificador de la resolucion</param>
        /// <returns>Retorna una vista o redirecciona</returns>
        [HttpGet("contratos/tipos/{resolutionTypeId}/resoluciones/{resolutionId}/detalle")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.CONTRACTS);
                var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, resolutionType.Id);

                if (!isActiveResolution)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index");
                }

                var extraField = await _scaleExtraContractFieldService.GetScaleExtraContractFieldByResolutionId(resolution.Id);

                var viewModel = new ResolutionViewModel
                {
                    TeacherDedicationName = extraField.TeacherDedication == null ? "" : extraField.TeacherDedication.Name,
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
                    LaborPosition = extraField.LaborPosition,
                    LaborPositionType = extraField.LaborPositionType,
                    ConditionName = extraField.WorkerLaborCondition == null ? "" : extraField.WorkerLaborCondition.Name,
                    CategoryName = extraField.WorkerLaborCategory == null ? "" : extraField.WorkerLaborCategory.Name,
                    DependencyName = extraField.DependencyId.HasValue ? (await _dependencyService.Get(extraField.DependencyId.Value)).Name : null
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
