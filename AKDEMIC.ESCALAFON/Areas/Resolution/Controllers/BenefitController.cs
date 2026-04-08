using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Resolution.ViewModels.Benefit;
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
            IStringLocalizer<BenefitController> localizer, IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials)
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
        /// Vista de entrada del record laboral del usuario con informacion del usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/record-laboral")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.BENEFITS);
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
        /// Vista del detalle del tipo de resolucion dentro de la seccion "Record Laboral" 
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <returns></returns>
        [HttpGet("{id}/record-laboral/tipos/{resolutionTypeId}/detalle")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.BENEFITS);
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
        /// Lista de todas las resoluciones de la seccion "Record Laboral" 
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns></returns>
        [HttpGet("{id}/record-laboral/tipos/{resolutionTypeId}/resoluciones/listar")]
        public async Task<IActionResult> GetResolutions(string id, Guid resolutionTypeId, string search)
        {
            var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.BENEFITS);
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
        /// Agrega una resolucion segun el tipo de resolucion de la seccion "Record Laboral" 
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/record-laboral/tipos/{resolutionTypeId}/resoluciones/crear")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.BENEFITS);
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
                    IsQuinquennium = resolutionType.Name != "Acumulación de años de formación profesional",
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
        /// Crea una nueva resolucion de la seccion record laboral
        /// </summary>
        /// <param name="viewModel">Modelo de la nueva resolucion con sus parametros relacionados</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("record-laboral/tipos/crear")]
        public async Task<IActionResult> AddResolutionPost(ResolutionViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.BENEFITS);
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

            var extraField = new ScaleExtraBenefitField
            {
                ScaleResolutionId = resolution.Id,
                BenefitTypeId = viewModel.BenefitTypeId,
                Quinquennium = viewModel.Quinquennium,
                BenefitGranted = viewModel.BenefitGranted,
                AmountGranted = viewModel.AmountGranted,
                AccomplishmentQuinquenniumDate = !string.IsNullOrWhiteSpace(viewModel.AccomplishmentQuinquenniumDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.AccomplishmentQuinquenniumDate) : (DateTime?)null,
            };

            await _scaleExtraBenefitFieldService.Insert(extraField);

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
        /// Carga una vista con los datos de la resolucion especificada para asi editarla
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <param name="resolutionId">Identificador de la resolucion</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/record-laboral/tipos/{resolutionTypeId}/resoluciones/{resolutionId}/editar")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.BENEFITS);
                var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, resolutionType.Id);

                if (!isActiveResolution)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index", new { id });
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
                    IssueAgency = resolution.IssueAgency,
                    Observation = resolution.Observation,
                    ExpeditionDate = resolution.ExpeditionDate.ToLocalDateFormat(),
                    BeginDate = resolution.BeginDate.HasValue ? resolution.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = resolution.EndDate.HasValue ? resolution.EndDate.Value.ToLocalDateFormat() : null,
                    ResolutionDocumentUrl = resolution.ResolutionDocument,
                    BenefitTypeId = extraField.BenefitTypeId,
                    Quinquennium = extraField.Quinquennium,
                    BenefitGranted = extraField.BenefitGranted,
                    IsQuinquennium = resolutionType.Name != "Acumulación de años de formación profesional",
                    AmountGranted = extraField.AmountGranted,
                    AccomplishmentQuinquenniumDate = extraField.AccomplishmentQuinquenniumDate.HasValue ? extraField.AccomplishmentQuinquenniumDate.Value.ToLocalDateFormat() : null,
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
        /// Edita la resolucion
        /// </summary>
        /// <param name="viewModel">Modelo que contiene la resolucion que va a editar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("record-laboral/tipos/editar")]
        public async Task<IActionResult> EditResolutionPost(ResolutionViewModel viewModel)
        {
            try
            {
                var userExists = await _userService.Any(viewModel.UserId);

                if (!userExists)
                    return BadRequest(GetProcessErrorResourceMessage());

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.BENEFITS);
                var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, viewModel.ResolutionTypeId);

                if (!isActiveResolution)
                    return BadRequest(GetProcessErrorResourceMessage());

                var resolution = await _scaleResolutionService.Get(viewModel.ResolutionId.Value);

                if (resolution == null)
                    return BadRequest(GetRecordNotFoundMessage());
                
                var extraField = await _scaleExtraBenefitFieldService.GetScaleExtraBenefitFieldByResolutionId(resolution.Id);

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

                extraField.BenefitTypeId = viewModel.BenefitTypeId;
                extraField.Quinquennium = viewModel.Quinquennium;
                extraField.BenefitGranted = viewModel.BenefitGranted;
                extraField.AmountGranted = viewModel.AmountGranted;
                extraField.AccomplishmentQuinquenniumDate = !string.IsNullOrWhiteSpace(viewModel.AccomplishmentQuinquenniumDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.AccomplishmentQuinquenniumDate) : (DateTime?)null;

                await _scaleExtraBenefitFieldService.Update(extraField);

                ShowSuccessToastMessage();
                var result = new
                {
                    userId = resolution.UserId,
                    resolutionTypeId = viewModel.ResolutionTypeId,
                    resolutionId = resolution.Id
                };

                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(GetProcessErrorResourceMessage());
            }
        }

        /// <summary>
        /// Crea una vista de detalle de la resolucion, del tipo de resolucion especificada de la seccion de record laboral
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="resolutionTypeId">Identificador del tipo de resolucion</param>
        /// <param name="resolutionId">Identificador de la resolucion</param>
        /// <returns>Retorna la vista o redirecciona en caso de vista</returns>
        [HttpGet("{id}/record-laboral/tipos/{resolutionTypeId}/resoluciones/{resolutionId}/detalle")]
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

                var section = await _scaleSectionService.GetScaleSectionByNumber(ConstantHelpers.RESOLUTION_SECTIONS.BENEFITS);
                var isActiveResolution = await _scaleSectionResolutionTypeService.IsActive(section.Id, resolutionType.Id);

                if (!isActiveResolution)
                {
                    ErrorToastMessage();
                    return RedirectToAction("Index", new { id });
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
                    AccomplishmentQuinquenniumDate = extraField.AccomplishmentQuinquenniumDate.HasValue ? extraField.AccomplishmentQuinquenniumDate.Value.ToLocalDateFormat() : null,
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
        [HttpPost("record-laboral/tipos/resoluciones/{resolutionId}/eliminar")]
        public async Task<IActionResult> DeleteResolution(Guid resolutionId)
        {
            var succes = await _scaleResolutionService.DeleteBySection(resolutionId, ConstantHelpers.RESOLUTION_SECTIONS.BENEFITS);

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
