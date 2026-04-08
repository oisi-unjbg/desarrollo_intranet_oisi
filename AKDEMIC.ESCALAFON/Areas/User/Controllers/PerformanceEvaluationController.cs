using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.PerformanceEvaluation;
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
    public class PerformanceEvaluationController : BaseController
    {
        private readonly IScaleSectionService _scaleSectionService;
        private readonly IScaleResolutionService _scaleResolutionService;
        private readonly IScaleResolutionTypeService _scaleResolutionTypeService;
        private readonly IScaleSectionResolutionTypeService _scaleSectionResolutionTypeService;
        private readonly IScaleExtraPerformanceEvaluationFieldService _scaleExtraPerformanceEvaluationFieldService;
        private readonly IStringLocalizer<PerformanceEvaluationController> _localizer;

        public PerformanceEvaluationController(
            IUserService userService,
            IScaleSectionService scaleSectionService,
            IDataTablesService dataTablesService,
            IScaleResolutionTypeService scaleResolutionTypeService,
            IScaleResolutionService scaleResolutionService,
            IScaleSectionResolutionTypeService scaleSectionResolutionTypeService,
            UserManager<ApplicationUser> userManager,
            IScaleExtraPerformanceEvaluationFieldService scaleExtraPerformanceEvaluationFieldService,
            IStringLocalizer<PerformanceEvaluationController> localizer, IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials
        ) :base(dataTablesService, sharedLocalizer, storageCredentials, userService, userManager)
        {
            _scaleResolutionService = scaleResolutionService;
            _scaleSectionService = scaleSectionService;
            _scaleResolutionTypeService = scaleResolutionTypeService;
            _scaleSectionResolutionTypeService = scaleSectionResolutionTypeService;
            _scaleExtraPerformanceEvaluationFieldService = scaleExtraPerformanceEvaluationFieldService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene una lista de las evaluaciones laborales para el usuario logeado
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("evaluacion-laboral/datatable/get")]
        public async Task<IActionResult> GetRecordDatatable(string searchValue)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                ShowRecordNotFoundToastMessage();
                return BadRequest();
            }

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _scaleExtraPerformanceEvaluationFieldService.GetEvaluationRecordByUser(sentParameters, user.Id, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista inicial de evaluacion laboral
        /// </summary>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("evaluacion-laboral")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.PERFORMANCE_EVALUATION);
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
        /// Obtiene una vista de detalle para el tipo de resolucion laboral especificada del usuario logeado
        /// </summary>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("evaluacion-laboral/tipos/{resolutionTypeId}/detalle")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.PERFORMANCE_EVALUATION);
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
        /// Obtiene una lista de las resoluciones para el tipo de resolucion especificado de la seccion de evaluaciones laborales para el usuario logeado
        /// </summary>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("evaluacion-laboral/tipos/{resolutionTypeId}/resoluciones/listar")]
        public async Task<IActionResult> GetResolutions( Guid resolutionTypeId, string search)
        {
            var user = await _userManager.GetUserAsync(User);
            var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.PERFORMANCE_EVALUATION);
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
        /// Obtiene la vista de detalle para el tipo de resolucion especificada para el usuario logeado
        /// </summary>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <param name="resolutionId">Identificador de la resolucion</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("evaluacion-laboral/tipos/{resolutionTypeId}/resoluciones/{resolutionId}/detalle")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.PERFORMANCE_EVALUATION);
                var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, resolutionType.Id);

                if (!isActiveResolution)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index");
                }

                var extraField = await _scaleExtraPerformanceEvaluationFieldService.GetScaleExtraPerformanceEvaluationFieldByResolutionId(resolution.Id);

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
                    EvaluationType = extraField.EvaluationType,
                    BaseScore = extraField.BaseScore,
                    Qualification = extraField.Qualification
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
