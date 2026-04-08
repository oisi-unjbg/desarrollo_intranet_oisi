using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Resolution.ViewModels.Displacement;
using AKDEMIC.ESCALAFON.Areas.Resolution.ViewModels.Section;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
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
    public class DisplacementController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IWorkerLaborInformationService _workerLaborInformationService;
        private readonly IDependencyService _dependencyService;
        private readonly IScaleSectionService _scaleSectionService;
        private readonly IScaleResolutionService _scaleResolutionService;
        private readonly IScaleResolutionTypeService _scaleResolutionTypeService;
        private readonly IScaleSectionResolutionTypeService _scaleSectionResolutionTypeService;
        private readonly IScaleExtraDisplacementFieldService _scaleExtraDisplacementFieldService;
        private readonly IStringLocalizer<DisplacementController> _localizer;

        public DisplacementController(
            IUserService userService,
            IScaleSectionService scaleSectionService,
            IDataTablesService dataTablesService,
            IWorkerLaborInformationService workerLaborInformationService,
            IScaleResolutionTypeService scaleResolutionTypeService,
            IScaleResolutionService scaleResolutionService,
            IScaleSectionResolutionTypeService scaleSectionResolutionTypeService,
            IDependencyService dependencyService,
            IScaleExtraDisplacementFieldService scaleExtraDisplacementFieldService,
            IStringLocalizer<DisplacementController> localizer, IStringLocalizer<SharedResource> sharedLocalizer, 
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials , dataTablesService)
        {
            _userService = userService;
            _workerLaborInformationService = workerLaborInformationService;
            _dependencyService = dependencyService;
            _scaleResolutionService = scaleResolutionService;
            _scaleSectionService = scaleSectionService;
            _scaleResolutionTypeService = scaleResolutionTypeService;
            _scaleSectionResolutionTypeService = scaleSectionResolutionTypeService;
            _scaleExtraDisplacementFieldService = scaleExtraDisplacementFieldService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene una lista de los desplazamientos segun los filtros
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto que contiene la estructura de la tabla</returns>
        [HttpGet("{id}/desplazamientos/datatable/get")]
        public async Task<IActionResult> GetRecordDatatable(string id, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _scaleExtraDisplacementFieldService.GetDisplacementRecordByUser(sentParameters, id, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Crea una vista con informacion del usuario para la seccion de desplazamiento
        /// </summary>
        /// <param name="id">Identifcador del usuario</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/desplazamientos")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.DISPLACEMENT);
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
        /// Obtiene una vista de detalle del tipo de resolucion
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/desplazamientos/tipos/{resolutionTypeId}/detalle")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.DISPLACEMENT);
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
        /// Obtiene la lista de resoluciones del tipo de resolucion escpecificado para la seccion de desplazamientos
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto que contiene la estructura de la tabla</returns>
        [HttpGet("{id}/desplazamientos/tipos/{resolutionTypeId}/resoluciones/listar")]
        public async Task<IActionResult> GetResolutions(string id, Guid resolutionTypeId, string search)
        {
            var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.DISPLACEMENT);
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
        /// Agrega una nueva resolucion para el tipo de resolucion especificada de la seccion desplazamientos
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <returns>Retorna una vista o redireccion en caso de error</returns>
        [HttpGet("{id}/desplazamientos/tipos/{resolutionTypeId}/resoluciones/crear")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.DISPLACEMENT);
                var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, resolutionType.Id);

                if (!isActiveResolution)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index", new { id });
                }

                var laborinformation = await _workerLaborInformationService.GetByUserId(id);

                string campus = "";
                string building = "";

                if(laborinformation != null)
                {
                    if (laborinformation.Campus != null) campus = laborinformation.Campus.Name;
                    if (laborinformation.Building != null) building = laborinformation.Building.Name;
                }

                var viewModel = new ResolutionViewModel
                {
                    UserId = id,
                    ResolutionTypeId = resolutionType.Id,
                    ResolutionTypeName = resolutionType.Name,
                    Campus = campus,
                    Building = building,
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
        /// Crea una resolucion para la seccion de desplazamientos
        /// </summary>
        /// <param name="viewModel">Modelo de resolucion</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("desplazamientos/tipos/crear")]
        public async Task<IActionResult> AddResolutionPost(ResolutionViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.DISPLACEMENT);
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

            var extraField = new ScaleExtraDisplacementField
            {
                ScaleResolutionId = resolution.Id,
                LaborPositionType = viewModel.LaborPositionType,
                LaborPosition = viewModel.LaborPosition,
                OriginDependencyId = viewModel.OriginDependency,
                DestinationDependencyId = viewModel.DestinationDependency
            };

            await _scaleExtraDisplacementFieldService.Insert(extraField);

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
        /// Crea una vista para Edita una resolucion del tipo de resolucion especificada para la seccion de desplazamientos
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <param name="resolutionId">Identificador de la resolucion</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/desplazamientos/tipos/{resolutionTypeId}/resoluciones/{resolutionId}/editar")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.DISPLACEMENT);
                var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, resolutionType.Id);

                if (!isActiveResolution)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index", new { id });
                }

                var extraField = await _scaleExtraDisplacementFieldService.GetScaleExtraDisplacementFieldByResolutionId(resolution.Id);

                var laborinformation = await _workerLaborInformationService.GetByUserId(id);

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
                    IssueAgency = resolution.IssueAgency,
                    Observation = resolution.Observation,
                    ExpeditionDate = resolution.ExpeditionDate.ToLocalDateFormat(),
                    BeginDate = resolution.BeginDate.HasValue ? resolution.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = resolution.EndDate.HasValue ? resolution.EndDate.Value.ToLocalDateFormat() : null,
                    ResolutionDocumentUrl = resolution.ResolutionDocument,
                    LaborPosition = extraField.LaborPosition,
                    LaborPositionType = extraField.LaborPositionType,
                    OriginDependency = extraField.OriginDependencyId,
                    DestinationDependency = extraField.DestinationDependencyId,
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
        /// Edita la resolucion del desplazamiento
        /// </summary>
        /// <param name="viewModel">Modelo de la resolucion</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("desplazamientos/tipos/editar")]
        public async Task<IActionResult> EditResolutionPost(ResolutionViewModel viewModel)
        {
            var userExists = await _userService.Any(viewModel.UserId);

            if (!userExists)
                return BadRequest(GetProcessErrorResourceMessage());

            var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.DISPLACEMENT);
            var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, viewModel.ResolutionTypeId);

            if (!isActiveResolution)
                return BadRequest(GetProcessErrorResourceMessage());

            var resolution = await _scaleResolutionService.Get(viewModel.ResolutionId.Value);

            if (resolution == null)
                return BadRequest(GetRecordNotFoundMessage());

            var extraField = await _scaleExtraDisplacementFieldService.GetScaleExtraDisplacementFieldByResolutionId(resolution.Id);

            if (extraField == null)
                return BadRequest(GetRecordNotFoundMessage());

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

            extraField.LaborPosition = viewModel.LaborPosition;
            extraField.LaborPositionType = viewModel.LaborPositionType;
            extraField.OriginDependencyId = viewModel.OriginDependency;
            extraField.DestinationDependencyId = viewModel.DestinationDependency;

            await _scaleExtraDisplacementFieldService.Update(extraField);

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
        /// Crea una vista de detalle para una resolucion del tipo de resolucion para la seccion de desplazamientos
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <param name="resolutionId">Identificador de la resolucion</param>
        /// <returns>Retorna una vista o redirecciona</returns>
        [HttpGet("{id}/desplazamientos/tipos/{resolutionTypeId}/resoluciones/{resolutionId}/detalle")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.DISPLACEMENT);
                var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, resolutionType.Id);

                if (!isActiveResolution)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index", new { id });
                }

                var extraField = await _scaleExtraDisplacementFieldService.GetScaleExtraDisplacementFieldByResolutionId(resolution.Id);
                var laborinformation = await _workerLaborInformationService.GetByUserId(id);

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
                    DestinationDependencyName = extraField.DestinationDependencyId.HasValue ? (await _dependencyService.Get(extraField.DestinationDependencyId.Value)).Name : null,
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
        /// Elimina una resolucion en especifico
        /// </summary>
        /// <param name="resolutionId">Identificador de la resolucion</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("desplazamientos/tipos/resoluciones/{resolutionId}/eliminar")]
        public async Task<IActionResult> DeleteResolution(Guid resolutionId)
        {
            var succes = await _scaleResolutionService.DeleteBySection(resolutionId, ConstantHelpers.RESOLUTION_SECTIONS.DISPLACEMENT);
            if (succes)
            {
                return Ok();
            }
            else
            {
                return BadRequest(GetProcessErrorResourceMessage());
            }
        }

        #region Helpers

        [NonAction]
        private static async Task<string> GetDocumentUrl(CloudStorageService storage, IFormFile file)
        {
            return await storage.UploadFile(file.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.WORKER_RESOLUTIONS, 
                Path.GetExtension(file.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.SCALE);
        }
        
        #endregion
    }
}
