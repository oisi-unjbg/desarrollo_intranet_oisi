using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Resolution.ViewModels.License;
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
    public class LicenseController : BaseController
    {
        private readonly IScaleLicenseAuthorizationService _scaleLicenseAuthorizationService;
        private readonly IStringLocalizer<LicenseController> _localizer;
        private readonly IConfigurationService _configurationService;
        private readonly IUserService _userService;

        public LicenseController(
            IScaleLicenseAuthorizationService scaleLicenseAuthorizationService,
            IConfigurationService configurationService,
            IStringLocalizer<LicenseController> localizer,
            IUserService userService,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials)
        {
            _scaleLicenseAuthorizationService = scaleLicenseAuthorizationService;
            _localizer = localizer;
            _configurationService = configurationService;
            _userService = userService;
        }

        /// <summary>
        /// Obtiene una lista de las licencias del usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/licencias/listar")]
        public async Task<IActionResult> GetLicenseAuthorizations(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _scaleLicenseAuthorizationService.GetLicenseAuthorizationsByPaginationParameters(id, paginationParameter);

            var filterRecords = await _scaleLicenseAuthorizationService.GetLicenseAuthorizationsQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la informacion de dias de licencia que le quedan al usuario, esto depende de la configuracion que se encuentra en el sistema
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns>Retorna un mensaje con la información de si le queda tiempo de licencia o no</returns>
        [HttpGet("{id}/licencias/alerta")]
        public async Task<IActionResult> LicenseAlert(string id)
        {
            //Get Configuration Max Days
            var licenseConfiguration = await _configurationService.GetByKey(ConstantHelpers.Configuration.ScaleConfiguration.LICENSE_MAX_DAYS);
            int maxDays = int.Parse(ConstantHelpers.Configuration.ScaleConfiguration.DEFAULT_VALUES[ConstantHelpers.Configuration.ScaleConfiguration.LICENSE_MAX_DAYS]);
            if (licenseConfiguration == null)
            {
                await _configurationService.Insert(new ENTITIES.Models.Configuration
                {
                    Key = ConstantHelpers.Configuration.ScaleConfiguration.LICENSE_MAX_DAYS,
                    Value = ConstantHelpers.Configuration.ScaleConfiguration.DEFAULT_VALUES[ConstantHelpers.Configuration.ScaleConfiguration.LICENSE_MAX_DAYS]
                });
            }
            else
            {
                maxDays = int.Parse(licenseConfiguration.Value);
            }
            string message = "";
            bool hasLicenseTimeLeft = true;

            //Tiempo de licencia hasta el momento
            int currentLicenseDaysTotal = await _scaleLicenseAuthorizationService.GetTotalLicenseTimeByUser(id);
            if (currentLicenseDaysTotal == -1)
            {
                message = "El usuario no tiene un contrato vigente";
                hasLicenseTimeLeft = false;
            }
            else
            {
                if (currentLicenseDaysTotal >= maxDays)
                {
                    message = $"El usuario ha llegado al limite de dias por año para una licencia";
                    hasLicenseTimeLeft = false;
                }
                else
                {
                    message = $"El usuario tiene {maxDays - currentLicenseDaysTotal} dias disponibles para posibles licencias";
                }
            }

            var result = new
            {
                message,
                hasLicenseTimeLeft
            };
            return Ok(result);
        }

        /// <summary>
        /// Crea una vista para agregar una licencia
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/licencias/crear")]
        public async Task<IActionResult> AddLicense(string id)
        {
            var user = await _userService.Get(id);

            if (user == null)
            {
                ShowRecordNotFoundToastMessage();
                return RedirectToAction("Index", "User", new { area = "Admin" });
            }

            var viewModel = new LicenseViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
            };

            return View(viewModel);
        }

        /// <summary>
        /// Crea una nueva licencia para el usuario
        /// </summary>
        /// <param name="viewModel">Modelo de la resolucion de la licencia</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("licencias/crear")]
        public async Task<IActionResult> AddLicensePost(LicenseViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            if (viewModel.ResolutionDocument == null)
                return BadRequest(GetDocumentRequiredMessage());

            var beginDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate);
            var endDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate);

            if (beginDate >= endDate)
                return BadRequest(GetDateGreaterThanInfoMessage());

            //Get Configuration Max Days
            var licenseConfiguration = await _configurationService.GetByKey(ConstantHelpers.Configuration.ScaleConfiguration.LICENSE_MAX_DAYS);
            int maxDays = int.Parse(ConstantHelpers.Configuration.ScaleConfiguration.DEFAULT_VALUES[ConstantHelpers.Configuration.ScaleConfiguration.LICENSE_MAX_DAYS]);
            if (licenseConfiguration == null)
            {
                await _configurationService.Insert(new ENTITIES.Models.Configuration
                {
                    Key = ConstantHelpers.Configuration.ScaleConfiguration.LICENSE_MAX_DAYS,
                    Value = ConstantHelpers.Configuration.ScaleConfiguration.DEFAULT_VALUES[ConstantHelpers.Configuration.ScaleConfiguration.LICENSE_MAX_DAYS]
                });
            }
            else
            {
                maxDays = int.Parse(licenseConfiguration.Value);
            }

            //Tiempo de licencia hasta el momento
            int currentLicenseDaysTotal = await _scaleLicenseAuthorizationService.GetTotalLicenseTimeByUser(viewModel.UserId);
            if (currentLicenseDaysTotal == -1) return BadRequest("El usuario no tiene un contrato vigente");

            if ((currentLicenseDaysTotal + (endDate - beginDate).Days) > maxDays)
                return BadRequest($"El tiempo de licencia especificado sobrepasa el limite de configuración actual por año, Tiempo de licencia por año : {maxDays} dias ");

            var storage = new CloudStorageService(_storageCredentials);
            var documentUrl = await GetDocumentUrl(storage, viewModel.ResolutionDocument);

            var license = new ScaleLicenseAuthorization
            {
                UserId = viewModel.UserId,
                Reason = viewModel.Reason,
                ResolutionNumber = viewModel.ResolutionNumber,
                DocumentType = viewModel.DocumentType,
                IssueAgency = viewModel.IssueAgency,
                Observation = viewModel.Observation,
                LicenseResolutionTypeId = viewModel.LicenseResolutionTypeId,
                IsRemunerated = viewModel.IsRemunerated,
                ResolutionDocument = documentUrl,
                ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate),
                BeginDate = beginDate,
                EndDate = endDate,
            };

            await _scaleLicenseAuthorizationService.Insert(license);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = license.UserId,
                licenseId = license.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una vista para editar la licencia
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="licenseId">Identificador de la licencia</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/licencias/{licenseId}/editar")]
        public async Task<IActionResult> EditLicense(string id, Guid licenseId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var license = await _scaleLicenseAuthorizationService.Get(licenseId);

                if (license == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "Vacation", new { id });
                }

                var viewModel = new LicenseViewModel
                {
                    LicenseId = license.Id,
                    UserId = license.UserId,
                    Reason = license.Reason,
                    ResolutionNumber = license.ResolutionNumber,
                    DocumentType = license.DocumentType,
                    IssueAgency = license.IssueAgency,
                    Observation = license.Observation,
                    LicenseResolutionTypeId = license.LicenseResolutionTypeId,
                    IsRemunerated = license.IsRemunerated,
                    ResolutionDocumentUrl = license.ResolutionDocument,
                    BeginDate = license.BeginDate.ToLocalDateFormat(),
                    EndDate = license.EndDate.ToLocalDateFormat(),
                    ExpeditionDate = license.ExpeditionDate.ToLocalDateFormat(),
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
        /// Edita una licencia
        /// </summary>
        /// <param name="viewModel">Modelo con los parametros de la licencia a editar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("licencias/editar")]
        public async Task<IActionResult> EditLicensePost(LicenseViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var license = await _scaleLicenseAuthorizationService.Get(viewModel.LicenseId.Value);

            if (license == null)
                return BadRequest(GetRecordNotFoundMessage());

            var beginDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate);
            var endDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate);

            if (beginDate >= endDate)
                return BadRequest(GetDateGreaterThanInfoMessage());

            if (viewModel.ResolutionDocument != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                license.ResolutionDocument = await GetDocumentUrl(storage, viewModel.ResolutionDocument);
            }

            license.Reason = viewModel.Reason;
            license.ResolutionNumber = viewModel.ResolutionNumber;
            license.DocumentType = viewModel.DocumentType;
            license.IssueAgency = viewModel.IssueAgency;
            license.Observation = viewModel.Observation;

            license.LicenseResolutionTypeId = viewModel.LicenseResolutionTypeId;
            license.IsRemunerated = viewModel.IsRemunerated;

            license.ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate);
            license.BeginDate = beginDate;
            license.EndDate = endDate;

            await _scaleLicenseAuthorizationService.Update(license);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = license.UserId,
                licenseId = license.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Crea una vista con el detalle de una licencia
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="licenseId">Identificador de la licencia</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/licencias/{licenseId}/detalle")]
        public async Task<IActionResult> LicenseDetail(string id, Guid licenseId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var license = await _scaleLicenseAuthorizationService.Get(licenseId);

                if (license == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "Vacation", new { id });
                }

                var viewModel = new LicenseViewModel
                {
                    LicenseId = license.Id,
                    UserId = license.UserId,
                    Reason = license.Reason,
                    ResolutionNumber = license.ResolutionNumber,
                    DocumentType = license.DocumentType,
                    IssueAgency = license.IssueAgency,
                    Observation = license.Observation,
                    LicenseResolutionTypeId = license.LicenseResolutionTypeId,
                    IsRemunerated = license.IsRemunerated,
                    ResolutionDocumentUrl = license.ResolutionDocument,
                    BeginDate = license.BeginDate.ToLocalDateFormat(),
                    EndDate = license.EndDate.ToLocalDateFormat(),
                    ExpeditionDate = license.ExpeditionDate.ToLocalDateFormat(),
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
        /// Elimina una licencia
        /// </summary>
        /// <param name="licenseId"></param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("licencias/{licenseId}/eliminar")]
        public async Task<IActionResult> DeleteLicense(Guid licenseId)
        {
            var license = await _scaleLicenseAuthorizationService.Get(licenseId);

            if (license == null)
                return BadRequest(GetRecordNotFoundMessage());

            await _scaleLicenseAuthorizationService.Delete(license);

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
