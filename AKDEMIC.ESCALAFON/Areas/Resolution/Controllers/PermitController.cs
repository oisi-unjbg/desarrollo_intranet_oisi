using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Resolution.ViewModels.Permit;
using AKDEMIC.ESCALAFON.Controllers;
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
    public class PermitController : BaseController
    {
        private readonly IScalePermitAuthorizationService _scalePermitAuthorizationService;
        private readonly IStringLocalizer<PermitController> _localizer;
        private readonly IUserService _userService;

        public PermitController(IScalePermitAuthorizationService scalePermitAuthorizationService,
            IUserService userService,
            IStringLocalizer<PermitController> localizer, IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials)
        {
            _scalePermitAuthorizationService = scalePermitAuthorizationService;
            _localizer = localizer;
            _userService = userService;
        }

        /// <summary>
        /// Obtiene unan lista de los permisos del usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("{id}/permisos/listar")]
        public async Task<IActionResult> GetPermitAuthorizations(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _scalePermitAuthorizationService.GetPermitAuthorizationsByPaginationParameters(id, paginationParameter);

            var filterRecords = await _scalePermitAuthorizationService.GetPermitAuthorizationsQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Crea la vista para crear permisos del usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/permisos/crear")]
        public async Task<IActionResult> AddPermit(string id)
        {
            var user = await _userService.Get(id);

            if (user == null)
            {
                ShowRecordNotFoundToastMessage();
                return RedirectToAction("Index", "User", new { area = "Admin" });
            }

            var viewModel = new PermitViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
            };

            return View(viewModel);
        }

        /// <summary>
        /// Crea un permiso
        /// </summary>
        /// <param name="viewModel">Modelo que contiene los parametros del permiso a crear</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("permisos/crear")]
        public async Task<IActionResult> AddPermitPost(PermitViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            if (viewModel.ResolutionDocument == null)
                return BadRequest(GetDocumentRequiredMessage());

            var beginDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate);
            var endDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate);

            if (beginDate >= endDate)
                return BadRequest(GetDateGreaterThanInfoMessage());

            var storage = new CloudStorageService(_storageCredentials);
            var documentUrl = await GetDocumentUrl(storage, viewModel.ResolutionDocument);

            var permit = new ScalePermitAuthorization
            {
                UserId = viewModel.UserId,
                Reason = viewModel.Reason,
                ResolutionNumber = viewModel.ResolutionNumber,
                DocumentType = viewModel.DocumentType,
                IssueAgency = viewModel.IssueAgency,
                Observation = viewModel.Observation,
                LicenseResolutionTypeId = viewModel.LicenseResolutionTypeId,
                PermitHour = viewModel.PermitHour,
                IsRemunerated = viewModel.IsRemunerated,
                ResolutionDocument = documentUrl,
                ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate),
                BeginDate = beginDate,
                EndDate = endDate,
            };

            await _scalePermitAuthorizationService.Insert(permit);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = permit.UserId,
                permitId = permit.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista para editar un permiso
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="permitId">Identificador del permiso</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/permisos/{permitId}/editar")]
        public async Task<IActionResult> EditPermit(string id, Guid permitId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var permit = await _scalePermitAuthorizationService.Get(permitId);

                if (permit == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "Vacation", new { id });
                }

                var viewModel = new PermitViewModel
                {
                    PermitId = permit.Id,
                    UserId = permit.UserId,
                    Reason = permit.Reason,
                    ResolutionNumber = permit.ResolutionNumber,
                    DocumentType = permit.DocumentType,
                    IssueAgency = permit.IssueAgency,
                    Observation = permit.Observation,
                    LicenseResolutionTypeId = permit.LicenseResolutionTypeId,
                    IsRemunerated = permit.IsRemunerated,
                    PermitHour = permit.PermitHour,
                    ResolutionDocumentUrl = permit.ResolutionDocument,
                    BeginDate = permit.BeginDate.ToLocalDateFormat(),
                    EndDate = permit.EndDate.ToLocalDateFormat(),
                    ExpeditionDate = permit.ExpeditionDate.ToLocalDateFormat(),
                    FullName = user.FullName
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Index", "Vacation", new { id });
            }
        }

        /// <summary>
        /// Edita el permiso
        /// </summary>
        /// <param name="viewModel">Modelo que contiene el permiso y sus parametros a editar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("permisos/editar")]
        public async Task<IActionResult> EditPermitPost(PermitViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var permit = await _scalePermitAuthorizationService.Get(viewModel.PermitId.Value);

            if (permit == null)
                return BadRequest(GetRecordNotFoundMessage());

            var beginDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate);
            var endDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate);

            if (beginDate >= endDate)
                return BadRequest(GetDateGreaterThanInfoMessage());

            if (viewModel.ResolutionDocument != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                permit.ResolutionDocument = await GetDocumentUrl(storage, viewModel.ResolutionDocument);
            }

            permit.Reason = viewModel.Reason;
            permit.ResolutionNumber = viewModel.ResolutionNumber;
            permit.DocumentType = viewModel.DocumentType;
            permit.IssueAgency = viewModel.IssueAgency;
            permit.Observation = viewModel.Observation;

            permit.LicenseResolutionTypeId = viewModel.LicenseResolutionTypeId;
            permit.PermitHour = viewModel.PermitHour;
            permit.IsRemunerated = viewModel.IsRemunerated;

            permit.ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate);
            permit.BeginDate = beginDate;
            permit.EndDate = endDate;

            await _scalePermitAuthorizationService.Update(permit);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = permit.UserId,
                permitId = permit.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista del detalle del permiso
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="permitId">Identificador del permiso</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/permisos/{permitId}/detalle")]
        public async Task<IActionResult> PermitDetail(string id, Guid permitId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var permit = await _scalePermitAuthorizationService.Get(permitId);

                if (permit == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "Vacation", new { id });
                }

                var viewModel = new PermitViewModel
                {
                    PermitId = permit.Id,
                    UserId = permit.UserId,
                    Reason = permit.Reason,
                    ResolutionNumber = permit.ResolutionNumber,
                    DocumentType = permit.DocumentType,
                    IssueAgency = permit.IssueAgency,
                    Observation = permit.Observation,
                    LicenseResolutionTypeId = permit.LicenseResolutionTypeId,
                    IsRemunerated = permit.IsRemunerated,
                    PermitHour = permit.PermitHour,
                    ResolutionDocumentUrl = permit.ResolutionDocument,
                    BeginDate = permit.BeginDate.ToLocalDateFormat(),
                    EndDate = permit.EndDate.ToLocalDateFormat(),
                    ExpeditionDate = permit.ExpeditionDate.ToLocalDateFormat(),
                    FullName = user.FullName
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Index", "Vacation", new { id });
            }
        }

        /// <summary>
        /// Elimina el permiso especificado 
        /// </summary>
        /// <param name="permitId">Identificador del permiso</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("permisos/{permitId}/eliminar")]
        public async Task<IActionResult> DeletePermit(Guid permitId)
        {
            var permit = await _scalePermitAuthorizationService.Get(permitId);

            if (permit == null)
                return BadRequest(GetRecordNotFoundMessage());

            await _scalePermitAuthorizationService.Delete(permit);

            return Ok();
        }

        #region Helpers

        [NonAction]
        private static async Task<string> GetDocumentUrl(CloudStorageService storage, IFormFile file)
        {
            return await storage.UploadFile(file.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.WORKER_VACATIONS_LICENSES, 
                Path.GetExtension(file.FileName), ConstantHelpers.FileStorage.SystemFolder.SCALE);
        }

        #endregion
    }
}
