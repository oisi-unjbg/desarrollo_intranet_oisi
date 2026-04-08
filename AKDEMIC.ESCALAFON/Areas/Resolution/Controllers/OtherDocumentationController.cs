using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Resolution.ViewModels.OtherDocumentation;
using AKDEMIC.ESCALAFON.Areas.Resolution.ViewModels.Section;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ESCALAFON.Areas.Resolution.Controllers
{
    [Area("Resolution")]
    [Route("resolucion/usuarios")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin + "," + ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class OtherDocumentationController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IScaleSectionService _scaleSectionService;
        private readonly IScaleResolutionService _scaleResolutionService;
        private readonly IScaleResolutionTypeService _scaleResolutionTypeService;
        private readonly IScaleSectionResolutionTypeService _scaleSectionResolutionTypeService;
        private readonly IStringLocalizer<OtherDocumentationController> _localizer;

        public OtherDocumentationController(IUserService userService, IScaleSectionService scaleSectionService,
            IScaleResolutionTypeService scaleResolutionTypeService, IScaleResolutionService scaleResolutionService,
            IScaleSectionResolutionTypeService scaleSectionResolutionTypeService,
            IStringLocalizer<OtherDocumentationController> localizer, IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials)
        {
            _userService = userService;
            _scaleResolutionService = scaleResolutionService;
            _scaleSectionService = scaleSectionService;
            _scaleResolutionTypeService = scaleResolutionTypeService;
            _scaleSectionResolutionTypeService = scaleSectionResolutionTypeService;
            _localizer = localizer;
        }

        /// <summary>
        /// Crea la vista inicial para la seccion de otra documentacion del usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/otra-documentacion")]
        public async Task<IActionResult> Index(string id)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.OTHER_DOCUMENTATIONS);
                var resolutionTypes = await _scaleResolutionTypeService.GetScaleResolutionTypesBySectionIdAndUser(section.Id,user.Id);

                var viewModel = new IndexViewModel
                {
                    Id = id,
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
                return RedirectToAction("Detail", "User", new { area = "Admin", id });
            }
        }

        /// <summary>
        /// Crea una vista del detalle del tipo de resolucion especificado
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/otra-documentacion/tipos/{resolutionTypeId}/detalle")]
        public async Task<IActionResult> Detail(string id, Guid resolutionTypeId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var resolutionType = await _scaleResolutionTypeService.Get(resolutionTypeId);

                if (resolutionType == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Detail", "User", new { area = "Admin", id });
                }

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.OTHER_DOCUMENTATIONS);
                var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, resolutionType.Id);

                if (!isActiveResolution)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index", new { id });
                }

                var viewModel = new DetailViewModel
                {
                    Id = id,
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
                return RedirectToAction("Detail", "User", new { area = "Admin", id });
            }
        }

        /// <summary>
        /// Obtiene una lista de todas las resoluciones del tipo de resolucion especificado para la seccion de otra documentacion
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("{id}/otra-documentacion/tipos/{resolutionTypeId}/resoluciones/listar")]
        public async Task<IActionResult> GetResolutions(string id, Guid resolutionTypeId, string search)
        {
            var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.OTHER_DOCUMENTATIONS);
            var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, resolutionTypeId);

            if (!isActiveResolution)
                return BadRequest(GetProcessErrorResourceMessage());

            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _scaleResolutionService.GetScaleResolutionsByPaginationParameters(id, section.Id, resolutionTypeId, search, paginationParameter);

            var filterRecords = await _scaleResolutionService.GetScaleResolutionsQuantity(id, section.Id, resolutionTypeId, search);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Crea una vista para crear una resolucion del tipo de resolucion especificado para la seccion de otra documentacion
        /// </summary>
        /// <param name="id">Identifcador del usuario</param>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/otra-documentacion/tipos/{resolutionTypeId}/resoluciones/crear")]
        public async Task<IActionResult> AddResolution(string id, Guid resolutionTypeId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var resolutionType = await _scaleResolutionTypeService.Get(resolutionTypeId);

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.OTHER_DOCUMENTATIONS);
                var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, resolutionType.Id);

                if (!isActiveResolution)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index", new { id });
                }

                var viewModel = new ResolutionViewModel
                {
                    UserId = id,
                    ResolutionTypeId = resolutionType.Id,
                    ResolutionTypeName = resolutionType.Name,
                    FullName = user.FullName
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Detail", "User", new { area = "Admin", id });
            }
        }

        /// <summary>
        /// Crea una nueva resolucion del tipo especificado para la seccion de otra documentacion
        /// </summary>
        /// <param name="viewModel">Modelo que contiene la nueva resolucion a insertar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("otra-documentacion/tipos/crear")]
        public async Task<IActionResult> AddResolutionPost(ResolutionViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.OTHER_DOCUMENTATIONS);
            var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, viewModel.ResolutionTypeId);

            if (!isActiveResolution)
                return BadRequest(GetProcessErrorResourceMessage());

            if (viewModel.ResolutionDocument == null)
                return BadRequest(GetDocumentRequiredMessage());

            var beginDate = !string.IsNullOrWhiteSpace(viewModel.BeginDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate) : (DateTime?)null;
            var endDate = !string.IsNullOrWhiteSpace(viewModel.EndDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate) : (DateTime?)null;

            if (beginDate.HasValue && endDate.HasValue)
                if (beginDate.Value >= endDate.Value)
                    return BadRequest(GetDateGreaterThanInfoMessage());

            var sectionResolutionTypeId = (await _scaleSectionResolutionTypeService.GetByRelations(section.Id, viewModel.ResolutionTypeId)).Id;

            var storage = new CloudStorageService(_storageCredentials);
            var documentUrl = await GetDocumentUrl(storage, viewModel.ResolutionDocument);

            var resolution = new ScaleResolution
            {
                UserId = viewModel.UserId,
                ScaleSectionResolutionTypeId = sectionResolutionTypeId,
                IssueAgency = viewModel.IssueAgency,
                Observation = viewModel.Observation,
                ResolutionNumber = viewModel.ResolutionNumber,
                DocumentType = viewModel.DocumentType,
                ResolutionDocument = documentUrl,
                ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate),
                BeginDate = beginDate,
                EndDate = endDate
            };

            await _scaleResolutionService.Insert(resolution);

            //var extraField = new ScaleExtraContractField
            //{
            //    ScaleResolutionId = resolution.Id,
            //    LaborPositionType = viewModel.LaborPositionType,
            //};

            //await _scaleExtraContractFieldService.Insert(extraField);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = resolution.UserId,
                resolutionTypeId = viewModel.ResolutionTypeId,
                resolutionId = resolution.Id
            };

            return Ok(result);
        }


        /// <summary>
        /// Crea una vista para editar la resolucion
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <param name="resolutionId">Identificador de la resolucion</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/otra-documentacion/tipos/{resolutionTypeId}/resoluciones/{resolutionId}/editar")]
        public async Task<IActionResult> EditResolution(string id, Guid resolutionTypeId, Guid resolutionId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var resolution = await _scaleResolutionService.Get(resolutionId);

                if (resolution == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Detail", "User", new { area = "Admin", id });
                }

                var resolutionType = await _scaleResolutionTypeService.Get(resolutionTypeId);

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.OTHER_DOCUMENTATIONS);
                var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, resolutionType.Id);

                if (!isActiveResolution)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index", new { id });
                }

                //var extraField = await _scaleExtraContractFieldService.GetScaleExtraContractFieldByResolutionId(resolution.Id);

                var viewModel = new ResolutionViewModel
                {
                    ResolutionId = resolution.Id,
                    UserId = resolution.UserId,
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
                    FullName = user.FullName
                    //LaborPosition = extraField.LaborPosition
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Detail", "User", new { area = "Admin", id });
            }
        }

        /// <summary>
        /// Edita la resolucion especificada 
        /// </summary>
        /// <param name="viewModel">Modelo que contiene la resolucion a editar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("otra-documentacion/tipos/editar")]
        public async Task<IActionResult> EditResolutionPost(ResolutionViewModel viewModel)
        {
            var userExists = await _userService.Any(viewModel.UserId);

            if (!userExists)
                return BadRequest(GetProcessErrorResourceMessage());

            var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.OTHER_DOCUMENTATIONS);
            var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, viewModel.ResolutionTypeId);

            if (!isActiveResolution)
                return BadRequest(GetProcessErrorResourceMessage());

            var resolution = await _scaleResolutionService.Get(viewModel.ResolutionId.Value);

            if (resolution == null)
                return BadRequest(GetRecordNotFoundMessage());

            //var extraField = await _scaleExtraContractFieldService.GetScaleExtraContractFieldByResolutionId(resolution.Id);

            //if (extraField == null)
            //    return BadRequest(GetRecordNotFoundMessage());

            var beginDate = !string.IsNullOrWhiteSpace(viewModel.BeginDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate) : (DateTime?)null;
            var endDate = !string.IsNullOrWhiteSpace(viewModel.EndDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate) : (DateTime?)null;

            if (beginDate.HasValue && endDate.HasValue)
                if (beginDate.Value >= endDate.Value)
                    return BadRequest(GetDateGreaterThanInfoMessage());

            if (viewModel.ResolutionDocument != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                resolution.ResolutionDocument = await GetDocumentUrl(storage, viewModel.ResolutionDocument);
            }

            resolution.Observation = viewModel.Observation;
            resolution.IssueAgency = viewModel.IssueAgency;
            resolution.ResolutionNumber = viewModel.ResolutionNumber;
            resolution.DocumentType = viewModel.DocumentType;

            resolution.ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate);
            resolution.BeginDate = beginDate;
            resolution.EndDate = endDate;

            await _scaleResolutionService.Update(resolution);

            //extraField.LaborPosition = viewModel.LaborPosition;

            //await _scaleExtraContractFieldService.Update(extraField);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = resolution.UserId,
                resolutionTypeId = viewModel.ResolutionTypeId,
                resolutionId = resolution.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista del detalle de la resolucion del tipo de resolucion especificada para la seccion de otra documentacion
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <param name="resolutionId">Identificador de la resolucion</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/otra-documentacion/tipos/{resolutionTypeId}/resoluciones/{resolutionId}/detalle")]
        public async Task<IActionResult> ResolutionDetail(string id, Guid resolutionTypeId, Guid resolutionId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var resolution = await _scaleResolutionService.Get(resolutionId);

                if (resolution == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Detail", "User", new { area = "Admin", id });
                }

                var resolutionType = await _scaleResolutionTypeService.Get(resolutionTypeId);

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.OTHER_DOCUMENTATIONS);
                var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, resolutionType.Id);

                if (!isActiveResolution)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index", new { id });
                }

                //var extraField = await _scaleExtraContractFieldService.GetScaleExtraContractFieldByResolutionId(resolution.Id);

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
                    FullName = user.FullName
                    //LaborPosition = extraField.LaborPosition,
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Detail", "User", new { area = "Admin", id });
            }
        }

        /// <summary>
        /// Elimina la resolucion especificada
        /// </summary>
        /// <param name="resolutionId">Identificador de la resolucion</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("otra-documentacion/tipos/resoluciones/{resolutionId}/eliminar")]
        public async Task<IActionResult> DeleteResolution(Guid resolutionId)
        {
            var resolution = await _scaleResolutionService.Get(resolutionId);

            if (resolution == null)
                return BadRequest(GetRecordNotFoundMessage());

            var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.OTHER_DOCUMENTATIONS);
            var sectionResolutionType = await _scaleSectionResolutionTypeService.Get(resolution.ScaleSectionResolutionTypeId);
            var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, sectionResolutionType.ScaleResolutionTypeId);

            if (!isActiveResolution)
                return BadRequest(GetProcessErrorResourceMessage());

            //var extraField = await _scaleExtraContractFieldService.GetScaleExtraContractFieldByResolutionId(resolution.Id);

            //await _scaleExtraContractFieldService.Delete(extraField);
            await _scaleResolutionService.Delete(resolution);

            return Ok();
        }

        #region Helpers

        [NonAction]
        private static async Task<string> GetDocumentUrl(CloudStorageService storage, IFormFile file)
        {
            return await storage.UploadFile(file.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.WORKER_RESOLUTIONS, 
                Path.GetExtension(file.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.SCALE);
        }

        #endregion
    }
}
