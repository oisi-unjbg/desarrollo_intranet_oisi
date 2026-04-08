using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Education.ViewModels.OtherStudy;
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
    public class OtherStudyController : BaseController
    {
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IUserService _userService;
        private readonly IWorkerOtherStudyService _workerOtherStudyService;
        private readonly IStringLocalizer<OtherStudyController> _localizer;

        public OtherStudyController(IWorkerOtherStudyService workerOtherStudyService, ICountryService countryService,
            IDepartmentService departmentService, IProvinceService provinceService, IDistrictService districtService,
            IUserService userService,
            IStringLocalizer<OtherStudyController> localizer, IStringLocalizer<SharedResource> sharedLocalizer, 
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials)
        {
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _workerOtherStudyService = workerOtherStudyService;
            _localizer = localizer;
            _userService = userService;
        }

        /// <summary>
        /// Lista otros estudios que tenga registrado el usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/otros-estudios/listar")]
        public async Task<IActionResult> GetWorkerOtherStudies(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerOtherStudyService.GetWorkerOtherStudiesByPaginationParameters(id, paginationParameter);

            var filterRecords = await _workerOtherStudyService.GetWorkerOtherStudiesQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Vista para crear un nuevo registro de otro estudio
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/otros-estudios/crear")]
        public async Task<IActionResult> AddOtherStudy(string id)
        {
            var user = await _userService.Get(id);

            if (user == null)
            {
                ShowRecordNotFoundToastMessage();
                return RedirectToAction("Index", "User", new { area = "Admin" });
            }

            var viewModel = new OtherStudyViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
            };

            return View(viewModel);
        }

        /// <summary>
        /// Crea otro nuevo estudio
        /// </summary>
        /// <param name="viewModel">Modelo del otro estudio</param>
        /// <returns></returns>
        [HttpPost("otros-estudios/crear")]
        public async Task<IActionResult> AddOtherStudyPost(OtherStudyViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var beginDate = !string.IsNullOrWhiteSpace(viewModel.BeginDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate) : (DateTime?)null;
            var endDate = !string.IsNullOrWhiteSpace(viewModel.EndDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate) : (DateTime?)null;

            if (beginDate.HasValue && endDate.HasValue)
                if (beginDate.Value >= endDate.Value)
                    return BadRequest(GetDateGreaterThanInfoMessage());

            var storage = new CloudStorageService(_storageCredentials);

            string documentUrl = "";

            if (viewModel.Document != null)
            {
                documentUrl = await GetDocumentUrl(storage, viewModel.Document);
            }

            var workerOtherStudy = new WorkerOtherStudy
            {
                UserId = viewModel.UserId,
                Specialty = viewModel.Specialty,
                InstitutionId = viewModel.InstitutionId,
                InstitutionType = viewModel.InstitutionType,
                WorkerStudyModality = viewModel.WorkerStudyModality,
                Hours = viewModel.Hours,
                StudyDocument = documentUrl,
                StudyCountryId = viewModel.StudyCountryCode,
                StudyDepartmentId = viewModel.StudyDepartmentId,
                StudyProvinceId = viewModel.StudyProvinceId,
                StudyDistrictId = viewModel.StudyDistrictId,
                ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate),
                BeginDate = beginDate,
                EndDate = endDate,
                IsApprovedBySunedu = viewModel.IsApprovedBySunedu
            };

            await _workerOtherStudyService.Insert(workerOtherStudy);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerOtherStudy.UserId,
                studyId = workerOtherStudy.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista del otro estudio registrado para el usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="studyId">Identificador del otro estudio</param>
        /// <returns></returns>
        [HttpGet("{id}/otros-estudios/{studyId}/editar")]
        public async Task<IActionResult> EditOtherStudy(string id, Guid studyId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerOtherStudy = await _workerOtherStudyService.Get(studyId);

                if (workerOtherStudy == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new OtherStudyViewModel
                {
                    StudyId = workerOtherStudy.Id,
                    UserId = id,
                    Specialty = workerOtherStudy.Specialty,
                    InstitutionId = workerOtherStudy.InstitutionId,
                    InstitutionType = workerOtherStudy.InstitutionType,
                    WorkerStudyModality = workerOtherStudy.WorkerStudyModality,
                    Hours = workerOtherStudy.Hours,
                    DocumentUrl = workerOtherStudy.StudyDocument,
                    StudyCountryCode = workerOtherStudy.StudyCountryId,
                    StudyDepartmentId = workerOtherStudy.StudyDepartmentId,
                    StudyProvinceId = workerOtherStudy.StudyProvinceId,
                    StudyDistrictId = workerOtherStudy.StudyDistrictId,
                    ExpeditionDate = workerOtherStudy.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerOtherStudy.IsApprovedBySunedu,
                    BeginDate = workerOtherStudy.BeginDate.HasValue ? workerOtherStudy.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerOtherStudy.EndDate.HasValue ? workerOtherStudy.EndDate.Value.ToLocalDateFormat() : null,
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
        /// Edita el otro estudio del usuario
        /// </summary>
        /// <param name="viewModel">Modelo que contiene el otro estudio a editar</param>
        /// <returns></returns>
        [HttpPost("otros-estudios/editar")]
        public async Task<IActionResult> EditOtherStudyPost(OtherStudyViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var workerOtherStudy = await _workerOtherStudyService.Get(viewModel.StudyId.Value);

            if (workerOtherStudy == null)
                return BadRequest(GetRecordNotFoundMessage());

            var beginDate = !string.IsNullOrWhiteSpace(viewModel.BeginDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate) : (DateTime?)null;
            var endDate = !string.IsNullOrWhiteSpace(viewModel.EndDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate) : (DateTime?)null;

            if (beginDate.HasValue && endDate.HasValue)
                if (beginDate.Value >= endDate.Value)
                    return BadRequest(GetDateGreaterThanInfoMessage());

            if (viewModel.Document != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                workerOtherStudy.StudyDocument = await GetDocumentUrl(storage, viewModel.Document);
            }

            workerOtherStudy.Specialty = viewModel.Specialty;
            workerOtherStudy.InstitutionId = viewModel.InstitutionId;
            workerOtherStudy.InstitutionType = viewModel.InstitutionType;
            workerOtherStudy.Hours = viewModel.Hours;
            workerOtherStudy.WorkerStudyModality = viewModel.WorkerStudyModality;

            workerOtherStudy.ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate);
            workerOtherStudy.BeginDate = beginDate;
            workerOtherStudy.EndDate = endDate;
            workerOtherStudy.IsApprovedBySunedu = viewModel.IsApprovedBySunedu;

            workerOtherStudy.StudyCountryId = viewModel.StudyCountryCode;
            workerOtherStudy.StudyDepartmentId = viewModel.StudyDepartmentId;
            workerOtherStudy.StudyProvinceId = viewModel.StudyProvinceId;
            workerOtherStudy.StudyDistrictId = viewModel.StudyDistrictId;

            await _workerOtherStudyService.Update(workerOtherStudy);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerOtherStudy.UserId,
                studyId = workerOtherStudy.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle del otro estudio del usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="studyId">Identificador del otro estudio</param>
        /// <returns></returns>
        [HttpGet("{id}/otros-estudios/{studyId}/detalle")]
        public async Task<IActionResult> OtherStudyDetail(string id, Guid studyId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerOtherStudy = await _workerOtherStudyService.GetWithIncludes(studyId);

                if (workerOtherStudy == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new OtherStudyViewModel
                {
                    StudyId = workerOtherStudy.Id,
                    UserId = id,
                    Specialty = workerOtherStudy.Specialty,
                    InstitutionName = workerOtherStudy.Institution.Name,
                    InstitutionType = workerOtherStudy.InstitutionType,
                    WorkerStudyModalityText = workerOtherStudy.WorkerStudyModality != null && ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES.ContainsKey(workerOtherStudy.WorkerStudyModality.Value) ?
                        ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES[workerOtherStudy.WorkerStudyModality.Value] : "",
                    Hours = workerOtherStudy.Hours,
                    DocumentUrl = workerOtherStudy.StudyDocument,
                    StudyCountryName = (await _countryService.Get(workerOtherStudy.StudyCountryId)).Name,
                    StudyDepartmentName = workerOtherStudy.StudyDepartmentId.HasValue ? (await _departmentService.Get(workerOtherStudy.StudyDepartmentId.Value)).Name : null,
                    StudyProvinceName = workerOtherStudy.StudyProvinceId.HasValue ? (await _provinceService.Get(workerOtherStudy.StudyProvinceId.Value)).Name : null,
                    StudyDistrictName = workerOtherStudy.StudyDistrictId.HasValue ? (await _districtService.Get(workerOtherStudy.StudyDistrictId.Value)).Name : null,
                    ExpeditionDate = workerOtherStudy.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerOtherStudy.IsApprovedBySunedu,
                    BeginDate = workerOtherStudy.BeginDate.HasValue ? workerOtherStudy.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerOtherStudy.EndDate.HasValue ? workerOtherStudy.EndDate.Value.ToLocalDateFormat() : null,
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
        /// Elimina el registro del otro estudio
        /// </summary>
        /// <param name="studyId">Identificador del otro estudio</param>
        /// <returns></returns>
        [HttpPost("otros-estudios/{studyId}/eliminar")]
        public async Task<IActionResult> DeleteOtherStudy(Guid studyId)
        {
            var workerOtherStudy = await _workerOtherStudyService.Get(studyId);

            if (workerOtherStudy == null)
                return BadRequest(GetRecordNotFoundMessage());

            await _workerOtherStudyService.Delete(workerOtherStudy);

            return Ok();
        }

        #region Helpers

        [NonAction]
        private static async Task<string> GetDocumentUrl(CloudStorageService storage, IFormFile file)
        {
            return await storage.UploadFile(file.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.USER_PERSONAL_DOCUMENTS, 
                Path.GetExtension(file.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.SCALE);
        }
       #endregion
    }
}
