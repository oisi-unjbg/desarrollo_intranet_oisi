using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Resolution.ViewModels.Contract;
using AKDEMIC.ESCALAFON.Areas.Resolution.ViewModels.Section;
using AKDEMIC.ESCALAFON.Controllers;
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
    public class ContractController : BaseController
    {

        private readonly IDependencyService _dependencyService;
        private readonly IScaleSectionService _scaleSectionService;
        private readonly IScaleResolutionService _scaleResolutionService;
        private readonly IScaleResolutionTypeService _scaleResolutionTypeService;
        private readonly IScaleSectionResolutionTypeService _scaleSectionResolutionTypeService;
        private readonly IScaleExtraContractFieldService _scaleExtraContractFieldService;
        private readonly IStringLocalizer<ContractController> _localizer;
        private readonly IWorkerLaborInformationService _workerLaborInformationService;

        public ContractController(
            IUserService userService,
            IDataTablesService dataTablesService,
            IScaleSectionService scaleSectionService,
            IScaleResolutionTypeService scaleResolutionTypeService,
            IScaleResolutionService scaleResolutionService,
            IScaleSectionResolutionTypeService scaleSectionResolutionTypeService,
            IDependencyService dependencyService,
            IScaleExtraContractFieldService scaleExtraContractFieldService,
            IStringLocalizer<ContractController> localizer,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IWorkerLaborInformationService workerLaborInformationService,
            IOptions<CloudStorageCredentials> storageCredentials
        ) : base(dataTablesService,sharedLocalizer, storageCredentials , userService)
        {
            _dependencyService = dependencyService;
            _scaleResolutionService = scaleResolutionService;
            _scaleSectionService = scaleSectionService;
            _scaleResolutionTypeService = scaleResolutionTypeService;
            _scaleSectionResolutionTypeService = scaleSectionResolutionTypeService;
            _scaleExtraContractFieldService = scaleExtraContractFieldService;
            _localizer = localizer;
            _workerLaborInformationService = workerLaborInformationService;
        }

        /// <summary>
        /// Obtiene el historial de resoluciones de tipo contrato de un usuario
        /// </summary>
        /// <param name="id">Identificador de usuario</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna el objeto que contiene la estructura de la tabla</returns>
        [HttpGet("history/{id}/datatable/get")]
        public async Task<IActionResult> GetRecordDatatable(string id,string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _scaleExtraContractFieldService.GetContractRecordByUser(sentParameters, id, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Crea la vista de contratos
        /// </summary>
        /// <param name="id">Identificador de usuario</param>
        /// <returns>Devuelve una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/contratos")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.CONTRACTS);
                //Temp insertar miniseccion adicional, luego agregarlo al seeder de la db
                string newMiniSection = "Instituciones Externas";

                var resolutionType = await _scaleResolutionTypeService.GetByName(newMiniSection);
                if(resolutionType == null)
                {
                    var newScaleSectionResolutionType = new ScaleSectionResolutionType
                    {
                        ScaleResolutionType = new ScaleResolutionType
                        {
                            Name = newMiniSection,
                            Description = newMiniSection,
                            IsSystemDefault = true,
                            CreatedAt = DateTime.UtcNow,
                            Status = 1
                        },
                        ScaleSectionId = section.Id,
                        CreatedAt = DateTime.UtcNow,
                        Status = 1,
                    };

                    await _scaleSectionResolutionTypeService.Insert(newScaleSectionResolutionType);
                }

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
        /// Obtiene el detalle del tipo de resolucion de la seccion Contratos
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/contratos/tipos/{resolutionTypeId}/detalle")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.CONTRACTS);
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
        /// Obtiene la lista de resoluciones del tipo de resolucion especificado para la seccion de contratos
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna el objeto que contiene la estructura de la tabla</returns>
        [HttpGet("{id}/contratos/tipos/{resolutionTypeId}/resoluciones/listar")]
        public async Task<IActionResult> GetResolutions(string id, Guid resolutionTypeId, string search)
        {
            var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.CONTRACTS);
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
        /// Crea una vista para una nueva resolucion, segun el tipo de resolucion especificado para la seccion de contratos
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <returns>Retorna una vista o redirecciona</returns>
        [HttpGet("{id}/contratos/tipos/{resolutionTypeId}/resoluciones/crear")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.CONTRACTS);
                var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, resolutionType.Id);

                if (!isActiveResolution)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index", new { id });
                }

                var viewModel = new ResolutionViewModel
                {
                    UserId = user.Id,
                    ResolutionTypeId = resolutionType.Id,
                    ResolutionTypeName = resolutionType.Name,
                    FullName = user.FullName,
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
        /// Crea laresolucion para el tipo de resolucion especificado dentro de la seccion de contratos
        /// </summary>
        /// <param name="viewModel">Modelo que contiene la informacion de la nueva resolucion</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("contratos/tipos/crear")]
        public async Task<IActionResult> AddResolutionPost(ResolutionViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.CONTRACTS);
            var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, viewModel.ResolutionTypeId);

            if (!isActiveResolution)
                return BadRequest(GetProcessErrorResourceMessage());

            var beginDate = !string.IsNullOrWhiteSpace(viewModel.BeginDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate) : (DateTime?)null;
            var endDate = !string.IsNullOrWhiteSpace(viewModel.EndDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate) : (DateTime?)null;

            if (beginDate.HasValue && endDate.HasValue)
                if (beginDate.Value >= endDate.Value)
                    return BadRequest(GetDateGreaterThanInfoMessage());

            var sectionResolutionType = await _scaleSectionResolutionTypeService.GetByRelations(section.Id, viewModel.ResolutionTypeId);

            var storage = new CloudStorageService(_storageCredentials);

            string documentUrl = "";
            if (viewModel.ResolutionDocument != null)
                documentUrl = await GetDocumentUrl(storage, viewModel.ResolutionDocument);

            var resolution = new ScaleResolution
            {
                UserId = viewModel.UserId,
                ScaleSectionResolutionTypeId = sectionResolutionType.Id,
                IssueAgency = viewModel.IssueAgency,
                Observation = viewModel.Observation,
                ResolutionNumber = viewModel.ResolutionNumber,
                DocumentType = viewModel.DocumentType,
                ResolutionDocument = documentUrl,
                ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate),
                BeginDate = beginDate,
                EndDate = endDate
            };

            await _scaleResolutionService.Add(resolution);

            var extraField = new ScaleExtraContractField
            {
                ScaleResolutionId = resolution.Id,
                LaborPositionType = viewModel.LaborPositionType,
                LaborPosition = viewModel.LaborPosition,
                WorkerLaborConditionId = viewModel.ConditionId,
                WorkerLaborCategoryId = viewModel.CategoryId,
                DependencyId = viewModel.Dependency,
                TeacherDedicationId = viewModel.TeacherDedicationId
            };

            if (sectionResolutionType.ScaleResolutionType.Name == "Instituciones Externas")
            {
                extraField.Functions = viewModel.Functions;
                if (!extraField.IsAcademicActivity)
                    extraField.Investigations = viewModel.Investigations;
            };

            int workStatus = 0;
            //ver si el usuario tiene un workerlaborinformation
            var laborinformation = await _workerLaborInformationService.GetByUserId(viewModel.UserId);

            if (sectionResolutionType.ScaleResolutionType.Name == "Contratos")
            {
                workStatus = ConstantHelpers.WORKERSTATUS.ACTIVE;
            }
            else if (sectionResolutionType.ScaleResolutionType.Name == "Cese temporal" || sectionResolutionType.ScaleResolutionType.Name == "Cese definitivo" || sectionResolutionType.ScaleResolutionType.Name == "Cese por fallecimiento")
            {
                workStatus = ConstantHelpers.WORKERSTATUS.UNEMPLOYED;
            }

            if (laborinformation == null)
            {
                var nuevoLaborInformation = new WorkerLaborInformation
                {
                    UserId = viewModel.UserId,
                    WorkerStatus = workStatus
                };

                await _workerLaborInformationService.Insert(nuevoLaborInformation);
            }
            else
            {
                laborinformation.WorkerStatus = workStatus;
            }

            await _scaleExtraContractFieldService.Insert(extraField);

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
        /// Crea la vista de edicion, para la resolucion del tipo de resolucion especificada para la seccion de contratos
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <param name="resolutionId">Identificador de la resolucion</param>
        /// <returns>Retorna una vista o redirecciona</returns>
        [HttpGet("{id}/contratos/tipos/{resolutionTypeId}/resoluciones/{resolutionId}/editar")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.CONTRACTS);
                var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, resolutionType.Id);

                if (!isActiveResolution)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index", new { id });
                }

                var extraField = await _scaleExtraContractFieldService.GetScaleExtraContractFieldByResolutionId(resolution.Id);

                var viewModel = new ResolutionViewModel
                {
                    TeacherDedicationId = extraField.TeacherDedicationId,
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
                    LaborPosition = extraField.LaborPosition,
                    LaborPositionType = extraField.LaborPositionType,
                    ConditionId = extraField.WorkerLaborConditionId,
                    CategoryId = extraField.WorkerLaborCategoryId,
                    Dependency = extraField.DependencyId,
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
        /// Edita la resolucion del tipo de resolucion especificada para la seccion de contratos
        /// </summary>
        /// <param name="viewModel">Modelo de la resolucion</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("contratos/tipos/editar")]
        public async Task<IActionResult> EditResolutionPost(ResolutionViewModel viewModel)
        {
            var userExists = await _userService.Any(viewModel.UserId);

            if (!userExists)
                return BadRequest(GetProcessErrorResourceMessage());

            var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.CONTRACTS);
            var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, viewModel.ResolutionTypeId);

            if (!isActiveResolution)
                return BadRequest(GetProcessErrorResourceMessage());

            var resolution = await _scaleResolutionService.Get(viewModel.ResolutionId.Value);

            if (resolution == null)
                return BadRequest(GetRecordNotFoundMessage());

            var extraField = await _scaleExtraContractFieldService.GetScaleExtraContractFieldByResolutionId(resolution.Id);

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
            extraField.WorkerLaborConditionId = viewModel.ConditionId;
            extraField.WorkerLaborCategoryId = viewModel.CategoryId;
            extraField.DependencyId = viewModel.Dependency;
            extraField.TeacherDedicationId = viewModel.TeacherDedicationId;

            await _scaleExtraContractFieldService.Update(extraField);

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
        /// Crea la vista de detalle con la informacion de la resolucion, del tipo de resolucion especificado dentro de la seccion de contratos
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <param name="resolutionId">Identificador de la resolucion</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/contratos/tipos/{resolutionTypeId}/resoluciones/{resolutionId}/detalle")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.CONTRACTS);
                var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, resolutionType.Id);

                if (!isActiveResolution)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index", new { id });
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
                    CategoryName = extraField.WorkerLaborCategory == null ? "" : extraField.WorkerLaborCategory.Name ,
                    DependencyName = extraField.DependencyId.HasValue ? (await _dependencyService.Get(extraField.DependencyId.Value)).Name : null,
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
        /// Elimina la resolucion
        /// </summary>
        /// <param name="resolutionId">Identificador de la resolucion</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("contratos/tipos/resoluciones/{resolutionId}/eliminar")]
        public async Task<IActionResult> DeleteResolution(Guid resolutionId)
        {
            var succes = await _scaleResolutionService.DeleteBySection(resolutionId, ConstantHelpers.RESOLUTION_SECTIONS.CONTRACTS);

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
            return await storage.UploadFile(file.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.WORKER_RESOLUTIONS, 
                Path.GetExtension(file.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.SCALE);
        }

        #endregion
    }
}
