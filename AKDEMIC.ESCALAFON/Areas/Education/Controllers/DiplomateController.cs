using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Education.ViewModels.Diplomate;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ESCALAFON.Areas.Education.Controllers
{
    [Area("Education")]
    [Route("educacion/usuarios")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin + "," + ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class DiplomateController : BaseController
    {
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IWorkerDiplomateService _workerDiplomateService;
        private readonly IUserService _userService;
        private readonly IStringLocalizer<DiplomateController> _localizer;

        public DiplomateController(IWorkerDiplomateService workerDiplomateService, ICountryService countryService,
            IDepartmentService departmentService, IProvinceService provinceService, IDistrictService districtService,
            IStringLocalizer<DiplomateController> localizer, IStringLocalizer<SharedResource> sharedLocalizer,
            IUserService userService,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials)
        {
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _workerDiplomateService = workerDiplomateService;
            _userService = userService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene los registros de diplomados del usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/diplomados/listar")]
        public async Task<IActionResult> GetWorkerDiplomates(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerDiplomateService.GetWorkerDiplomatesByPaginationParameters(id, paginationParameter);

            var filterRecords = await _workerDiplomateService.GetWorkerDiplomatesQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Crea una vista para registrar un nuevo diplomado
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/diplomados/crear")]
        public async Task<IActionResult> AddDiplomate(string id)
        {
            var user = await _userService.Get(id);

            if (user == null)
            {
                ShowRecordNotFoundToastMessage();
                return RedirectToAction("Index", "User", new { area = "Admin" });
            }

            var viewModel = new DiplomateViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
            };

            return View(viewModel);
        }

        /// <summary>
        /// Agrega un estudio de diplomado al usuario
        /// </summary>
        /// <param name="viewModel">Modelo del nuevo estudio de diplomado</param>
        /// <returns></returns>
        [HttpPost("diplomados/crear")]
        public async Task<IActionResult> AddDiplomatePost(DiplomateViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var beginDate = !string.IsNullOrWhiteSpace(viewModel.BeginDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate) : (DateTime?)null;
            var endDate = !string.IsNullOrWhiteSpace(viewModel.EndDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate) : (DateTime?)null;

            if (beginDate.HasValue && endDate.HasValue)
                if (beginDate.Value >= endDate.Value)
                    return BadRequest(GetDateGreaterThanInfoMessage());

            var storage = new CloudStorageService(_storageCredentials);

            string studyValidationUrl = null;
            string validationText = null;

            if (viewModel.IsApprovedBySunedu)
            {
                if (viewModel.StudyValidationDocument == null)
                {
                    return BadRequest("Debe Enviar un Archivo de Validación");
                }
                else
                {
                    studyValidationUrl = await GetDocumentUrl(storage, viewModel.StudyValidationDocument);
                    validationText = viewModel.ValidationText;
                }
            }

            string documentUrl = "";

            if (viewModel.Document != null)
            {
                documentUrl = await GetDocumentUrl(storage, viewModel.Document);
            }

            var workerDiplomate = new WorkerDiplomate
            {
                UserId = viewModel.UserId,
                Specialty = viewModel.Specialty,
                InstitutionId = viewModel.InstitutionId,
                InstitutionType = viewModel.InstitutionType,
                WorkerStudyModality = viewModel.WorkerStudyModality,
                Hours = viewModel.Hours,
                StudyDocument = documentUrl,
                ValidationText = validationText,
                StudyValidationDocument = studyValidationUrl,
                StudyCountryId = (await _countryService.Get(viewModel.StudyCountryCode)).Id,
                StudyDepartmentId = viewModel.StudyDepartmentId,
                StudyProvinceId = viewModel.StudyProvinceId,
                StudyDistrictId = viewModel.StudyDistrictId,
                ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate),
                BeginDate = beginDate,
                EndDate = endDate,
                IsApprovedBySunedu = viewModel.IsApprovedBySunedu,
                IsComplementary = viewModel.IsComplementary,
                Credits = viewModel.Credits
            };

            await _workerDiplomateService.Insert(workerDiplomate);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerDiplomate.UserId,
                studyId = workerDiplomate.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el estudio de diplomado para mostrarlo en una vista
        /// </summary>
        /// <param name="id">Identificador de usuario</param>
        /// <param name="studyId">Identificador del diplomado</param>
        /// <returns></returns>
        [HttpGet("{id}/diplomados/{studyId}/editar")]
        public async Task<IActionResult> EditDiplomate(string id, Guid studyId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerDiplomate = await _workerDiplomateService.Get(studyId);

                if (workerDiplomate == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new DiplomateViewModel
                {
                    StudyId = workerDiplomate.Id,
                    UserId = id,
                    Specialty = workerDiplomate.Specialty,
                    InstitutionId = workerDiplomate.InstitutionId,
                    InstitutionType = workerDiplomate.InstitutionType,
                    WorkerStudyModality = workerDiplomate.WorkerStudyModality,
                    Hours = workerDiplomate.Hours,
                    DocumentUrl = workerDiplomate.StudyDocument,
                    ValidationText = workerDiplomate.ValidationText,
                    StudyValidationDocumentUrl = workerDiplomate.StudyValidationDocument,
                    StudyCountryCode = (await _countryService.Get(workerDiplomate.StudyCountryId)).Id,
                    StudyDepartmentId = workerDiplomate.StudyDepartmentId,
                    StudyProvinceId = workerDiplomate.StudyProvinceId,
                    StudyDistrictId = workerDiplomate.StudyDistrictId,
                    ExpeditionDate = workerDiplomate.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerDiplomate.IsApprovedBySunedu,
                    IsComplementary = workerDiplomate.IsComplementary,
                    BeginDate = workerDiplomate.BeginDate.HasValue ? workerDiplomate.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerDiplomate.EndDate.HasValue ? workerDiplomate.EndDate.Value.ToLocalDateFormat() : null,
                    Credits = workerDiplomate.Credits,
                    FullName = user.FullName
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Index", "WorkerEducation", new { id });
            }
        }

        /// <summary>
        /// Edita el diplomado
        /// </summary>
        /// <param name="viewModel">Modelo que contiene los parametros del diplomado a editar</param>
        /// <returns></returns>
        [HttpPost("diplomados/editar")]
        public async Task<IActionResult> EditDiplomatePost(DiplomateViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var workerDiplomate = await _workerDiplomateService.Get(viewModel.StudyId.Value);

            if (workerDiplomate == null)
                return BadRequest(GetRecordNotFoundMessage());

            var beginDate = !string.IsNullOrWhiteSpace(viewModel.BeginDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate) : (DateTime?)null;
            var endDate = !string.IsNullOrWhiteSpace(viewModel.EndDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate) : (DateTime?)null;

            if (beginDate.HasValue && endDate.HasValue)
                if (beginDate.Value >= endDate.Value)
                    return BadRequest(GetDateGreaterThanInfoMessage());

            var storage = new CloudStorageService(_storageCredentials);
            if (viewModel.Document != null)
            {
                workerDiplomate.StudyDocument = await GetDocumentUrl(storage, viewModel.Document);
            }

            if (workerDiplomate.IsApprovedBySunedu)
            {
                if (viewModel.IsApprovedBySunedu)
                {
                    if (viewModel.StudyValidationDocument != null)
                    {
                        workerDiplomate.StudyValidationDocument = await GetDocumentUrl(storage, viewModel.StudyValidationDocument);
                        workerDiplomate.ValidationText = viewModel.ValidationText;
                    }
                }
                else
                {
                    workerDiplomate.StudyValidationDocument = null;
                    workerDiplomate.ValidationText = null;
                }
            }
            else
            {
                if (viewModel.IsApprovedBySunedu)
                {
                    if (viewModel.StudyValidationDocument == null)
                    {
                        return BadRequest("Debe Enviar un Archivo de Validación");
                    }
                    else
                    {
                        workerDiplomate.StudyValidationDocument = await GetDocumentUrl(storage, viewModel.StudyValidationDocument);
                        workerDiplomate.ValidationText = viewModel.ValidationText;
                    }
                }
                else
                {
                    workerDiplomate.StudyValidationDocument = null;
                    workerDiplomate.ValidationText = null;
                }
            }

            workerDiplomate.Specialty = viewModel.Specialty;
            workerDiplomate.InstitutionId = viewModel.InstitutionId;
            workerDiplomate.InstitutionType = viewModel.InstitutionType;
            workerDiplomate.Hours = viewModel.Hours;
            workerDiplomate.WorkerStudyModality = viewModel.WorkerStudyModality;

            workerDiplomate.ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate);
            workerDiplomate.BeginDate = beginDate;
            workerDiplomate.EndDate = endDate;
            workerDiplomate.IsApprovedBySunedu = viewModel.IsApprovedBySunedu;
            workerDiplomate.IsComplementary = viewModel.IsComplementary;

            workerDiplomate.StudyCountryId = (await _countryService.Get(viewModel.StudyCountryCode)).Id;
            workerDiplomate.StudyDepartmentId = viewModel.StudyDepartmentId;
            workerDiplomate.StudyProvinceId = viewModel.StudyProvinceId;
            workerDiplomate.StudyDistrictId = viewModel.StudyDistrictId;
            workerDiplomate.Credits = viewModel.Credits;

            await _workerDiplomateService.Update(workerDiplomate);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerDiplomate.UserId,
                studyId = workerDiplomate.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle del estudio diplomado
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="studyId">Identificador del diplomado</param>
        /// <returns></returns>
        [HttpGet("{id}/diplomados/{studyId}/detalle")]
        public async Task<IActionResult> DiplomateDetail(string id, Guid studyId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerDiplomate = await _workerDiplomateService.GetWithIncludes(studyId);

                if (workerDiplomate == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new DiplomateViewModel
                {
                    StudyId = workerDiplomate.Id,
                    UserId = id,
                    Specialty = workerDiplomate.Specialty,
                    InstitutionName = workerDiplomate.Institution.Name,
                    InstitutionType = workerDiplomate.InstitutionType,
                    WorkerStudyModalityText = workerDiplomate.WorkerStudyModality != null && ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES.ContainsKey(workerDiplomate.WorkerStudyModality.Value) ?
                        ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES[workerDiplomate.WorkerStudyModality.Value] : "",
                    Hours = workerDiplomate.Hours,
                    DocumentUrl = workerDiplomate.StudyDocument,
                    ValidationText = workerDiplomate.ValidationText,
                    StudyValidationDocumentUrl = workerDiplomate.StudyValidationDocument,
                    StudyCountryName = (await _countryService.Get(workerDiplomate.StudyCountryId)).Name,
                    StudyDepartmentName = workerDiplomate.StudyDepartmentId.HasValue ? (await _departmentService.Get(workerDiplomate.StudyDepartmentId.Value)).Name : null,
                    StudyProvinceName = workerDiplomate.StudyProvinceId.HasValue ? (await _provinceService.Get(workerDiplomate.StudyProvinceId.Value)).Name : null,
                    StudyDistrictName = workerDiplomate.StudyDistrictId.HasValue ? (await _districtService.Get(workerDiplomate.StudyDistrictId.Value)).Name : null,
                    ExpeditionDate = workerDiplomate.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerDiplomate.IsApprovedBySunedu,
                    IsComplementary = workerDiplomate.IsComplementary,
                    BeginDate = workerDiplomate.BeginDate.HasValue ? workerDiplomate.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerDiplomate.EndDate.HasValue ? workerDiplomate.EndDate.Value.ToLocalDateFormat() : null,
                    Credits = workerDiplomate.Credits,
                    FullName = user.FullName
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Index", "WorkerEducation", new { id });
            }
        }

        /// <summary>
        /// Elimina el estudio diplomado
        /// </summary>
        /// <param name="studyId">Identificador del registro del diplomado</param>
        /// <returns></returns>
        [HttpPost("diplomados/{studyId}/eliminar")]
        public async Task<IActionResult> DeleteDiplomate(Guid studyId)
        {
            var workerDiplomate = await _workerDiplomateService.Get(studyId);

            if (workerDiplomate == null)
                return BadRequest(GetRecordNotFoundMessage());

            await _workerDiplomateService.Delete(workerDiplomate);

            return Ok();
        }

        #region Helpers

        [NonAction]
        private static async Task<string> GetDocumentUrl(CloudStorageService storage, IFormFile file)
        {
            return await storage.UploadFile(file.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PERSONAL_DOCUMENTS, 
                Path.GetExtension(file.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.SCALE);
        }
        #endregion
    }
}
