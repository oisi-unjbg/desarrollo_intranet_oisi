using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Education.ViewModels.TechnicalStudy;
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
    public class TechnicalStudyController : BaseController
    {
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IUserService _userService;
        private readonly IWorkerTechnicalStudyService _workerTechnicalStudyService;
        private readonly IStringLocalizer<TechnicalStudyController> _localizer;

        public TechnicalStudyController(IWorkerTechnicalStudyService workerTechnicalStudyService, ICountryService countryService,
            IDepartmentService departmentService, IProvinceService provinceService, IDistrictService districtService,
            IUserService userService,
            IStringLocalizer<TechnicalStudyController> localizer, IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials)
        {
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _workerTechnicalStudyService = workerTechnicalStudyService;
            _localizer = localizer;
            _userService = userService;
        }

        /// <summary>
        /// Obtiene la tabla del estudio tecnico
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/estudios-tecnicos/listar")]
        public async Task<IActionResult> GetWorkerTechnicalStudies(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerTechnicalStudyService.GetWorkerTechnicalStudiesByPaginationParameters(id, paginationParameter);

            var filterRecords = await _workerTechnicalStudyService.GetWorkerTechnicalStudiesQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Crea una vista del estudio tecnico
        /// </summary>
        /// <param name="id">Identificador del estudio tecnico</param>
        /// <returns></returns>
        [HttpGet("{id}/estudios-tecnicos/crear")]
        public async Task<IActionResult> AddTechnicalStudy(string id)
        {

            var user = await _userService.Get(id);

            if (user == null)
            {
                ShowRecordNotFoundToastMessage();
                return RedirectToAction("Index", "User", new { area = "Admin" });
            }

            var viewModel = new TechnicalStudyViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
            };

            return View(viewModel);
        }

        /// <summary>
        /// Crea unn nuevo estudio tecnico
        /// </summary>
        /// <param name="viewModel">Modelo con el nuevo estudio tecnico a crear</param>
        /// <returns></returns>
        [HttpPost("estudios-tecnicos/crear")]
        public async Task<IActionResult> AddTechnicalStudyPost(TechnicalStudyViewModel viewModel)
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

            var workerTechnicalStudy = new WorkerTechnicalStudy
            {
                UserId = viewModel.UserId,
                Specialty = viewModel.Specialty,
                InstitutionId = viewModel.InstitutionId,
                InstitutionType = viewModel.InstitutionType,
                WorkerStudyModality = viewModel.WorkerStudyModality,
                StudyDocument = documentUrl,
                StudyCountryId = (await _countryService.Get(viewModel.StudyCountryCode)).Id,
                StudyDepartmentId = viewModel.StudyDepartmentId,
                StudyProvinceId = viewModel.StudyProvinceId,
                StudyDistrictId = viewModel.StudyDistrictId,
                ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate),
                BeginDate = beginDate,
                EndDate = endDate,
                IsApprovedBySunedu = viewModel.IsApprovedBySunedu
            };

            await _workerTechnicalStudyService.Insert(workerTechnicalStudy);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerTechnicalStudy.UserId,
                studyId = workerTechnicalStudy.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Carga una vista con al informacion del estudio tecnico a editar
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="studyId">Identificador del estudio tecnico</param>
        /// <returns></returns>
        [HttpGet("{id}/estudios-tecnicos/{studyId}/editar")]
        public async Task<IActionResult> EditTechnicalStudy(string id, Guid studyId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerTechnicalStudy = await _workerTechnicalStudyService.Get(studyId);

                if (workerTechnicalStudy == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new TechnicalStudyViewModel
                {
                    StudyId = workerTechnicalStudy.Id,
                    UserId = id,
                    Specialty = workerTechnicalStudy.Specialty,
                    InstitutionId = workerTechnicalStudy.InstitutionId,
                    InstitutionType = workerTechnicalStudy.InstitutionType,
                    WorkerStudyModality = workerTechnicalStudy.WorkerStudyModality,
                    DocumentUrl = workerTechnicalStudy.StudyDocument,
                    StudyCountryCode = (await _countryService.Get(workerTechnicalStudy.StudyCountryId)).Id,
                    StudyDepartmentId = workerTechnicalStudy.StudyDepartmentId,
                    StudyProvinceId = workerTechnicalStudy.StudyProvinceId,
                    StudyDistrictId = workerTechnicalStudy.StudyDistrictId,
                    ExpeditionDate = workerTechnicalStudy.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerTechnicalStudy.IsApprovedBySunedu,
                    BeginDate = workerTechnicalStudy.BeginDate.HasValue ? workerTechnicalStudy.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerTechnicalStudy.EndDate.HasValue ? workerTechnicalStudy.EndDate.Value.ToLocalDateFormat() : null,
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
        /// Edita el estudio tecnico
        /// </summary>
        /// <param name="viewModel">Modelo del estudio tecnico a editar</param>
        /// <returns></returns>
        [HttpPost("estudios-tecnicos/editar")]
        public async Task<IActionResult> EditTechnicalStudyPost(TechnicalStudyViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var workerTechnicalStudy = await _workerTechnicalStudyService.Get(viewModel.StudyId.Value);

            if (workerTechnicalStudy == null)
                return BadRequest(GetRecordNotFoundMessage());

            var beginDate = !string.IsNullOrWhiteSpace(viewModel.BeginDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate) : (DateTime?)null;
            var endDate = !string.IsNullOrWhiteSpace(viewModel.EndDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate) : (DateTime?)null;

            if (beginDate.HasValue && endDate.HasValue)
                if (beginDate.Value >= endDate.Value)
                    return BadRequest(GetDateGreaterThanInfoMessage());

            if (viewModel.Document != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                workerTechnicalStudy.StudyDocument = await GetDocumentUrl(storage, viewModel.Document);
            }

            workerTechnicalStudy.Specialty = viewModel.Specialty;
            workerTechnicalStudy.InstitutionId = viewModel.InstitutionId;
            workerTechnicalStudy.InstitutionType = viewModel.InstitutionType;
            workerTechnicalStudy.WorkerStudyModality = viewModel.WorkerStudyModality;

            workerTechnicalStudy.ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate);
            workerTechnicalStudy.BeginDate = beginDate;
            workerTechnicalStudy.EndDate = endDate;
            workerTechnicalStudy.IsApprovedBySunedu = viewModel.IsApprovedBySunedu;

            workerTechnicalStudy.StudyCountryId = (await _countryService.Get(viewModel.StudyCountryCode)).Id;
            workerTechnicalStudy.StudyDepartmentId = viewModel.StudyDepartmentId;
            workerTechnicalStudy.StudyProvinceId = viewModel.StudyProvinceId;
            workerTechnicalStudy.StudyDistrictId = viewModel.StudyDistrictId;

            await _workerTechnicalStudyService.Update(workerTechnicalStudy);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerTechnicalStudy.UserId,
                studyId = workerTechnicalStudy.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Carga una vista con el detalle del estudio tecnico
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="studyId">Identificador del estudio tecnico</param>
        /// <returns></returns>
        [HttpGet("{id}/estudios-tecnicos/{studyId}/detalle")]
        public async Task<IActionResult> TechnicalStudyDetail(string id, Guid studyId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerTechnicalStudy = await _workerTechnicalStudyService.GetWithIncludes(studyId);

                if (workerTechnicalStudy == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new TechnicalStudyViewModel
                {
                    StudyId = workerTechnicalStudy.Id,
                    UserId = id,
                    Specialty = workerTechnicalStudy.Specialty,
                    InstitutionName = workerTechnicalStudy.Institution.Name,
                    InstitutionType = workerTechnicalStudy.InstitutionType,
                    WorkerStudyModalityText = workerTechnicalStudy.WorkerStudyModality != null && ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES.ContainsKey(workerTechnicalStudy.WorkerStudyModality.Value) ?
                        ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES[workerTechnicalStudy.WorkerStudyModality.Value] : "",
                    DocumentUrl = workerTechnicalStudy.StudyDocument,
                    StudyCountryName = (await _countryService.Get(workerTechnicalStudy.StudyCountryId)).Name,
                    StudyDepartmentName = workerTechnicalStudy.StudyDepartmentId.HasValue ? (await _departmentService.Get(workerTechnicalStudy.StudyDepartmentId.Value)).Name : null,
                    StudyProvinceName = workerTechnicalStudy.StudyProvinceId.HasValue ? (await _provinceService.Get(workerTechnicalStudy.StudyProvinceId.Value)).Name : null,
                    StudyDistrictName = workerTechnicalStudy.StudyDistrictId.HasValue ? (await _districtService.Get(workerTechnicalStudy.StudyDistrictId.Value)).Name : null,
                    ExpeditionDate = workerTechnicalStudy.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerTechnicalStudy.IsApprovedBySunedu,
                    BeginDate = workerTechnicalStudy.BeginDate.HasValue ? workerTechnicalStudy.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerTechnicalStudy.EndDate.HasValue ? workerTechnicalStudy.EndDate.Value.ToLocalDateFormat() : null,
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
        /// Elimina el estudio tecnico
        /// </summary>
        /// <param name="studyId">Identificador del estudio tecnico</param>
        /// <returns></returns>
        [HttpPost("estudios-tecnicos/{studyId}/eliminar")]
        public async Task<IActionResult> DeleteTechnicalStudy(Guid studyId)
        {
            var workerTechnicalStudy = await _workerTechnicalStudyService.Get(studyId);

            if (workerTechnicalStudy == null)
                return BadRequest(GetRecordNotFoundMessage());

            await _workerTechnicalStudyService.Delete(workerTechnicalStudy);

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
