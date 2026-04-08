using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Resolution.ViewModels.Vacation;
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
    public class VacationController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IScaleVacationAuthorizationService _scaleVacationAuthorizationService;
        private readonly IStringLocalizer<VacationController> _localizer;

        public VacationController(IUserService userService, IScaleVacationAuthorizationService scaleVacationAuthorizationService,
            IStringLocalizer<VacationController> localizer, IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials)
        {
            _userService = userService;
            _scaleVacationAuthorizationService = scaleVacationAuthorizationService;
            _localizer = localizer;
        }

        /// <summary>
        /// Crea la vista para las vacaciones
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/vacaciones-licencias")]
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

                var viewModel = new IndexViewModel
                {
                    Id = id,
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
        /// Obtiene la lista de vacaciones del usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("{id}/vacaciones/listar")]
        public async Task<IActionResult> GetVacationsAuthorizations(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _scaleVacationAuthorizationService.GetVacationAuthorizationsByPaginationParameters(id, paginationParameter);

            var filterRecords = await _scaleVacationAuthorizationService.GetVacationAuthorizationsQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista para crear una nueva vacación
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/vacaciones/crear")]
        public async Task<IActionResult> AddVacation(string id)
        {
            var user = await _userService.Get(id);

            if (user == null)
            {
                ShowRecordNotFoundToastMessage();
                return RedirectToAction("Index", "User", new { area = "Admin" });
            }

            var viewModel = new VacationViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
            };

            return View(viewModel);
        }

        /// <summary>
        /// Agrega una vacación al usuario
        /// </summary>
        /// <param name="viewModel">Modelo que contiene loso parametros para crear una nueva vacacion</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("vacaciones/crear")]
        public async Task<IActionResult> AddVacationPost(VacationViewModel viewModel)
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

            var vacation = new ScaleVacationAuthorization
            {
                UserId = viewModel.UserId,
                Reason = viewModel.Reason,
                ResolutionNumber = viewModel.ResolutionNumber,
                DocumentType = viewModel.DocumentType,
                IssueAgency = viewModel.IssueAgency,
                Observation = viewModel.Observation,
                LicenseResolutionTypeId = viewModel.LicenseResolutionTypeId,
                ResolutionDocument = documentUrl,
                ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate),
                BeginDate = beginDate,
                EndDate = endDate,
            };

            await _scaleVacationAuthorizationService.Insert(vacation);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = vacation.UserId,
                vacationId = vacation.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Crea la vista para editar una vacación
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="vacationId">Identificador de la vacación</param>
        /// <returns>Retorna una vista o redirecciona en caso de error </returns>
        [HttpGet("{id}/vacaciones/{vacationId}/editar")]
        public async Task<IActionResult> EditVacation(string id, Guid vacationId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var vacation = await _scaleVacationAuthorizationService.Get(vacationId);

                if (vacation == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "Vacation", new { id });
                }

                var viewModel = new VacationViewModel
                {
                    VacationId = vacation.Id,
                    UserId = vacation.UserId,
                    Reason = vacation.Reason,
                    ResolutionNumber = vacation.ResolutionNumber,
                    DocumentType = vacation.DocumentType,
                    IssueAgency = vacation.IssueAgency,
                    Observation = vacation.Observation,
                    LicenseResolutionTypeId = vacation.LicenseResolutionTypeId,
                    ResolutionDocumentUrl = vacation.ResolutionDocument,
                    BeginDate = vacation.BeginDate.ToLocalDateFormat(),
                    EndDate = vacation.EndDate.ToLocalDateFormat(),
                    ExpeditionDate = vacation.ExpeditionDate.ToLocalDateFormat(),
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
        /// Edita una vacación
        /// </summary>
        /// <param name="viewModel">Modelo que contiene la vacación a editar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("vacaciones/editar")]
        public async Task<IActionResult> EditVacationPost(VacationViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var vacation = await _scaleVacationAuthorizationService.Get(viewModel.VacationId.Value);

            if (vacation == null)
                return BadRequest(GetRecordNotFoundMessage());

            var beginDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate);
            var endDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate);

            if (beginDate >= endDate)
                return BadRequest(GetDateGreaterThanInfoMessage());

            if (viewModel.ResolutionDocument != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                vacation.ResolutionDocument = await GetDocumentUrl(storage, viewModel.ResolutionDocument);
            }

            vacation.Reason = viewModel.Reason;
            vacation.ResolutionNumber = viewModel.ResolutionNumber;
            vacation.DocumentType = viewModel.DocumentType;
            vacation.IssueAgency = viewModel.IssueAgency;
            vacation.Observation = viewModel.Observation;
            vacation.LicenseResolutionTypeId = viewModel.LicenseResolutionTypeId;

            vacation.ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate);
            vacation.BeginDate = beginDate;
            vacation.EndDate = endDate;

            await _scaleVacationAuthorizationService.Update(vacation);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = vacation.UserId,
                vacationId = vacation.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista de detalle para la vacación
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="vacationId">Identificador de la vacación</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("{id}/vacaciones/{vacationId}/detalle")]
        public async Task<IActionResult> VacationDetail(string id, Guid vacationId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var vacation = await _scaleVacationAuthorizationService.Get(vacationId);

                if (vacation == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "Vacation", new { id });
                }

                var viewModel = new VacationViewModel
                {
                    VacationId = vacation.Id,
                    UserId = vacation.UserId,
                    Reason = vacation.Reason,
                    ResolutionNumber = vacation.ResolutionNumber,
                    DocumentType = vacation.DocumentType,
                    IssueAgency = vacation.IssueAgency,
                    Observation = vacation.Observation,
                    LicenseResolutionTypeId = vacation.LicenseResolutionTypeId,
                    ResolutionDocumentUrl = vacation.ResolutionDocument,
                    BeginDate = vacation.BeginDate.ToLocalDateFormat(),
                    EndDate = vacation.EndDate.ToLocalDateFormat(),
                    ExpeditionDate = vacation.ExpeditionDate.ToLocalDateFormat(),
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
        /// Elimina la vacación especificada
        /// </summary>
        /// <param name="vacationId">Identificador de la vacacaión</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("vacaciones/{vacationId}/eliminar")]
        public async Task<IActionResult> DeleteVacation(Guid vacationId)
        {
            var vacation = await _scaleVacationAuthorizationService.Get(vacationId);

            if (vacation == null)
                return BadRequest(GetRecordNotFoundMessage());

            await _scaleVacationAuthorizationService.Delete(vacation);

            return Ok();
        }

        #region Helpers

        [NonAction]
        private static async Task<string> GetDocumentUrl(CloudStorageService storage, IFormFile file)
        {
            return await storage.UploadFile(file.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.WORKER_VACATIONS_LICENSES, 
                Path.GetExtension(file.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.SCALE);
        }

        #endregion
    }
}
