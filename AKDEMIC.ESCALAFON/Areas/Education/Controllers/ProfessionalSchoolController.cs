using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Education.ViewModels.ProfessionalSchool;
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
    public class ProfessionalSchoolController : BaseController
    {
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IUserService _userService;
        private readonly IWorkerProfessionalSchoolService _workerProfessionalSchoolService;
        private readonly IStringLocalizer<ProfessionalSchoolController> _localizer;

        public ProfessionalSchoolController(IWorkerProfessionalSchoolService workerProfessionalSchoolService, ICountryService countryService,
            IDepartmentService departmentService, IProvinceService provinceService, IDistrictService districtService,
            IUserService userService,
            IStringLocalizer<ProfessionalSchoolController> localizer, IStringLocalizer<SharedResource> sharedLocalizer, 
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials)
        {
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _userService = userService;
            _workerProfessionalSchoolService = workerProfessionalSchoolService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene las colegiaturas del usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/colegiaturas/listar")]
        public async Task<IActionResult> GetWorkerProfessionalSchools(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerProfessionalSchoolService.GetWorkerProfessionalSchoolsByPaginationParameters(id, paginationParameter);

            var filterRecords = await _workerProfessionalSchoolService.GetWorkerProfessionalSchoolsQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Crea una vista para una nueva colegiatura del usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/colegiaturas/crear")]
        public async Task<IActionResult> AddProfessionalSchool(string id)
        {
            var user = await _userService.Get(id);

            if (user == null)
            {
                ShowRecordNotFoundToastMessage();
                return RedirectToAction("Index", "User", new { area = "Admin" });
            }

            var viewModel = new ProfessionalSchoolViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
            };

            return View(viewModel);
        }

        /// <summary>
        /// Crea una nueva colegiatura
        /// </summary>
        /// <param name="viewModel">Modelo de la nueva colegiatura</param>
        /// <returns></returns>
        [HttpPost("colegiaturas/crear")]
        public async Task<IActionResult> AddProfessionalSchoolPost(ProfessionalSchoolViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var storage = new CloudStorageService(_storageCredentials);

            string documentUrl = "";

            if (viewModel.Document != null)
            {
                documentUrl = await GetDocumentUrl(storage, viewModel.Document);
            }

            var workerProfessionalSchool = new WorkerProfessionalSchool
            {
                UserId = viewModel.UserId,
                Specialty = viewModel.Specialty,
                InstitutionId = viewModel.InstitutionId,
                WorkerStudyModality = viewModel.WorkerStudyModality,
                RegistryNumber = viewModel.RegistryNumber,
                StartDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.StartDate),
                EndDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate),
                StudyDocument = documentUrl,
                StudyCountryId = (await _countryService.Get(viewModel.StudyCountryCode)).Id,
                StudyDepartmentId = viewModel.StudyDepartmentId,
                StudyProvinceId = viewModel.StudyProvinceId,
                StudyDistrictId = viewModel.StudyDistrictId,
                ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate)
            };

            await _workerProfessionalSchoolService.Insert(workerProfessionalSchool);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerProfessionalSchool.UserId,
                studyId = workerProfessionalSchool.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista con los campos de la colegiatura a editar
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="studyId">Identificador de la colegiatura</param>
        /// <returns></returns>
        [HttpGet("{id}/colegiaturas/{studyId}/editar")]
        public async Task<IActionResult> EditProfessionalSchool(string id, Guid studyId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerProfessionalSchool = await _workerProfessionalSchoolService.Get(studyId);

                if (workerProfessionalSchool == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new ProfessionalSchoolViewModel
                {
                    StudyId = workerProfessionalSchool.Id,
                    UserId = id,
                    Specialty = workerProfessionalSchool.Specialty,
                    InstitutionId = workerProfessionalSchool.InstitutionId,
                    WorkerStudyModality = workerProfessionalSchool.WorkerStudyModality,
                    StartDate = workerProfessionalSchool.StartDate.ToLocalDateFormat(),
                    EndDate = workerProfessionalSchool.EndDate.ToLocalDateFormat(),
                    RegistryNumber = workerProfessionalSchool.RegistryNumber,
                    DocumentUrl = workerProfessionalSchool.StudyDocument,
                    StudyCountryCode = (await _countryService.Get(workerProfessionalSchool.StudyCountryId)).Id,
                    StudyDepartmentId = workerProfessionalSchool.StudyDepartmentId,
                    StudyProvinceId = workerProfessionalSchool.StudyProvinceId,
                    StudyDistrictId = workerProfessionalSchool.StudyDistrictId,
                    ExpeditionDate = workerProfessionalSchool.ExpeditionDate.ToLocalDateFormat(),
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
        /// Edita el registro de la colegiatura
        /// </summary>
        /// <param name="viewModel">Modelo de la colegiatura</param>
        /// <returns></returns>
        [HttpPost("colegiaturas/editar")]
        public async Task<IActionResult> EditProfessionalSchoolPost(ProfessionalSchoolViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var workerProfessionalSchool = await _workerProfessionalSchoolService.Get(viewModel.StudyId.Value);

            if (workerProfessionalSchool == null)
                return BadRequest(GetRecordNotFoundMessage());

            if (viewModel.Document != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                workerProfessionalSchool.StudyDocument = await GetDocumentUrl(storage, viewModel.Document);
            }

            workerProfessionalSchool.Specialty = viewModel.Specialty;
            workerProfessionalSchool.InstitutionId = viewModel.InstitutionId;
            workerProfessionalSchool.WorkerStudyModality = viewModel.WorkerStudyModality;
            workerProfessionalSchool.RegistryNumber = viewModel.RegistryNumber;
            workerProfessionalSchool.StartDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.StartDate);
            workerProfessionalSchool.EndDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate);
            workerProfessionalSchool.ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate);

            workerProfessionalSchool.StudyCountryId = (await _countryService.Get(viewModel.StudyCountryCode)).Id;
            workerProfessionalSchool.StudyDepartmentId = viewModel.StudyDepartmentId;
            workerProfessionalSchool.StudyProvinceId = viewModel.StudyProvinceId;
            workerProfessionalSchool.StudyDistrictId = viewModel.StudyDistrictId;

            await _workerProfessionalSchoolService.Update(workerProfessionalSchool);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerProfessionalSchool.UserId,
                studyId = workerProfessionalSchool.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Detalle de la colegiatura
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="studyId">Identificador del estudio de la colegiatura</param>
        /// <returns></returns>
        [HttpGet("{id}/colegiaturas/{studyId}/detalle")]
        public async Task<IActionResult> ProfessionalSchoolDetail(string id, Guid studyId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerProfessionalSchool = await _workerProfessionalSchoolService.GetWithIncludes(studyId);

                if (workerProfessionalSchool == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new ProfessionalSchoolViewModel
                {
                    StudyId = workerProfessionalSchool.Id,
                    UserId = id,
                    Specialty = workerProfessionalSchool.Specialty,
                    InstitutionName = workerProfessionalSchool.Institution.Name,
                    WorkerStudyModalityText = workerProfessionalSchool.WorkerStudyModality != null && ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES.ContainsKey(workerProfessionalSchool.WorkerStudyModality.Value) ?
                        ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES[workerProfessionalSchool.WorkerStudyModality.Value] : "",
                    RegistryNumber = workerProfessionalSchool.RegistryNumber,
                    DocumentUrl = workerProfessionalSchool.StudyDocument,
                    StudyCountryName = (await _countryService.Get(workerProfessionalSchool.StudyCountryId)).Name,
                    StudyDepartmentName = workerProfessionalSchool.StudyDepartmentId.HasValue ? (await _departmentService.Get(workerProfessionalSchool.StudyDepartmentId.Value)).Name : null,
                    StudyProvinceName = workerProfessionalSchool.StudyProvinceId.HasValue ? (await _provinceService.Get(workerProfessionalSchool.StudyProvinceId.Value)).Name : null,
                    StudyDistrictName = workerProfessionalSchool.StudyDistrictId.HasValue ? (await _districtService.Get(workerProfessionalSchool.StudyDistrictId.Value)).Name : null,
                    ExpeditionDate = workerProfessionalSchool.ExpeditionDate.ToLocalDateFormat(),
                    StartDate = workerProfessionalSchool.StartDate.ToLocalDateFormat(),
                    EndDate = workerProfessionalSchool.EndDate.ToLocalDateFormat(),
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
        /// Eliminar una colegiatura
        /// </summary>
        /// <param name="studyId">Identificador del registro de colegiatura</param>
        /// <returns></returns>
        [HttpPost("colegiaturas/{studyId}/eliminar")]
        public async Task<IActionResult> DeleteProfessionalSchool(Guid studyId)
        {
            var workerProfessionalSchool = await _workerProfessionalSchoolService.Get(studyId);

            if (workerProfessionalSchool == null)
                return BadRequest(GetRecordNotFoundMessage());

            await _workerProfessionalSchoolService.Delete(workerProfessionalSchool);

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
