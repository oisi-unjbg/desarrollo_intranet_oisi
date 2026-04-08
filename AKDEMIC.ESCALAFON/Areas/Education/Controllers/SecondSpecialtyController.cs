using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Education.ViewModels.SecondSpecialty;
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
    public class SecondSpecialtyController : BaseController
    {
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IUserService _userService;
        private readonly IWorkerSecondSpecialtyService _workerSecondSpecialtyService;
        private readonly IStringLocalizer<SecondSpecialtyController> _localizer;

        public SecondSpecialtyController(IWorkerSecondSpecialtyService workerSecondSpecialtyService, ICountryService countryService,
            IDepartmentService departmentService, IProvinceService provinceService, IDistrictService districtService,
            IUserService userService,
            IStringLocalizer<SecondSpecialtyController> localizer, IStringLocalizer<SharedResource> sharedLocalizer, 
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials)
        {
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _workerSecondSpecialtyService = workerSecondSpecialtyService;
            _localizer = localizer;
            _userService = userService;
        }

        /// <summary>
        /// Obtiene la lista de especialidades
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/especialidades/listar")]
        public async Task<IActionResult> GetWorkerSecondSpecialties(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerSecondSpecialtyService.GetWorkerSecondSpecialtiesByPaginationParameters(id, paginationParameter);

            var filterRecords = await _workerSecondSpecialtyService.GetWorkerSecondSpecialtiesQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Crea una vista para una nueva especialidad
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/especialidades/crear")]
        public async Task<IActionResult> AddSecondSpecialty(string id)
        {

            var user = await _userService.Get(id);

            if (user == null)
            {
                ShowRecordNotFoundToastMessage();
                return RedirectToAction("Index", "User", new { area = "Admin" });
            }

            var viewModel = new SecondSpecialtyViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
            };

            return View(viewModel);
        }

        /// <summary>
        /// Crea una nueva especialidad al usuario
        /// </summary>
        /// <param name="viewModel">Modelo de la nueva especialidad</param>
        /// <returns></returns>
        [HttpPost("especialidades/crear")]
        public async Task<IActionResult> AddSecondSpecialtyPost(SecondSpecialtyViewModel viewModel)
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

            var workerSecondSpecialty = new WorkerSecondSpecialty
            {
                UserId = viewModel.UserId,
                Specialty = viewModel.Specialty,
                InstitutionId = viewModel.InstitutionId,
                InstitutionType = viewModel.InstitutionType,
                WorkerStudyModality = viewModel.WorkerStudyModality,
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
                FolioNumber = viewModel.FolioNumber,
                BookNumber = viewModel.BookNumber,
                DiplomaNumber = viewModel.DiplomaNumber
            };

            await _workerSecondSpecialtyService.Insert(workerSecondSpecialty);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerSecondSpecialty.UserId,
                studyId = workerSecondSpecialty.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Carga una vista con la especialidad a editar
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="studyId">Identificador de la especialidad</param>
        /// <returns></returns>
        [HttpGet("{id}/especialidades/{studyId}/editar")]
        public async Task<IActionResult> EditSecondSpecialty(string id, Guid studyId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerSecondSpecialty = await _workerSecondSpecialtyService.Get(studyId);

                if (workerSecondSpecialty == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new SecondSpecialtyViewModel
                {
                    StudyId = workerSecondSpecialty.Id,
                    UserId = id,
                    Specialty = workerSecondSpecialty.Specialty,
                    InstitutionId = workerSecondSpecialty.InstitutionId,
                    InstitutionType = workerSecondSpecialty.InstitutionType,
                    WorkerStudyModality = workerSecondSpecialty.WorkerStudyModality,
                    DocumentUrl = workerSecondSpecialty.StudyDocument,
                    ValidationText = workerSecondSpecialty.ValidationText,
                    StudyValidationDocumentUrl = workerSecondSpecialty.StudyValidationDocument,
                    StudyCountryCode = (await _countryService.Get(workerSecondSpecialty.StudyCountryId)).Id,
                    StudyDepartmentId = workerSecondSpecialty.StudyDepartmentId,
                    StudyProvinceId = workerSecondSpecialty.StudyProvinceId,
                    StudyDistrictId = workerSecondSpecialty.StudyDistrictId,
                    ExpeditionDate = workerSecondSpecialty.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerSecondSpecialty.IsApprovedBySunedu,
                    IsComplementary = workerSecondSpecialty.IsComplementary,
                    BeginDate = workerSecondSpecialty.BeginDate.HasValue ? workerSecondSpecialty.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerSecondSpecialty.EndDate.HasValue ? workerSecondSpecialty.EndDate.Value.ToLocalDateFormat() : null,
                    DiplomaNumber = workerSecondSpecialty.DiplomaNumber,
                    BookNumber = workerSecondSpecialty.BookNumber,
                    FolioNumber = workerSecondSpecialty.FolioNumber,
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
        /// Edita la especialidad
        /// </summary>
        /// <param name="viewModel">Model con la especialidad a editar</param>
        /// <returns></returns>
        [HttpPost("especialidades/editar")]
        public async Task<IActionResult> EditSecondSpecialtyPost(SecondSpecialtyViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var workerSecondSpecialty = await _workerSecondSpecialtyService.Get(viewModel.StudyId.Value);

            if (workerSecondSpecialty == null)
                return BadRequest(GetRecordNotFoundMessage());

            var beginDate = !string.IsNullOrWhiteSpace(viewModel.BeginDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate) : (DateTime?)null;
            var endDate = !string.IsNullOrWhiteSpace(viewModel.EndDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate) : (DateTime?)null;

            if (beginDate.HasValue && endDate.HasValue)
                if (beginDate.Value >= endDate.Value)
                    return BadRequest(GetDateGreaterThanInfoMessage());

            var storage = new CloudStorageService(_storageCredentials);

            if (viewModel.Document != null)
            {
                workerSecondSpecialty.StudyDocument = await GetDocumentUrl(storage, viewModel.Document);
            }

            if (workerSecondSpecialty.IsApprovedBySunedu)
            {
                if (viewModel.IsApprovedBySunedu)
                {
                    if (viewModel.StudyValidationDocument != null)
                    {
                        workerSecondSpecialty.StudyValidationDocument = await GetDocumentUrl(storage, viewModel.StudyValidationDocument);
                        workerSecondSpecialty.ValidationText = viewModel.ValidationText;
                    }
                }
                else
                {
                    workerSecondSpecialty.StudyValidationDocument = null;
                    workerSecondSpecialty.ValidationText = null;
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
                        workerSecondSpecialty.StudyValidationDocument = await GetDocumentUrl(storage, viewModel.StudyValidationDocument);
                        workerSecondSpecialty.ValidationText = viewModel.ValidationText;
                    }
                }
                else
                {
                    workerSecondSpecialty.StudyValidationDocument = null;
                    workerSecondSpecialty.ValidationText = null;
                }
            }

            workerSecondSpecialty.Specialty = viewModel.Specialty;
            workerSecondSpecialty.InstitutionId = viewModel.InstitutionId;
            workerSecondSpecialty.InstitutionType = viewModel.InstitutionType;
            workerSecondSpecialty.WorkerStudyModality = viewModel.WorkerStudyModality;

            workerSecondSpecialty.ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate);
            workerSecondSpecialty.BeginDate = beginDate;
            workerSecondSpecialty.EndDate = endDate;
            workerSecondSpecialty.IsApprovedBySunedu = viewModel.IsApprovedBySunedu;
            workerSecondSpecialty.IsComplementary = viewModel.IsComplementary;

            workerSecondSpecialty.StudyCountryId = (await _countryService.Get(viewModel.StudyCountryCode)).Id;
            workerSecondSpecialty.StudyDepartmentId = viewModel.StudyDepartmentId;
            workerSecondSpecialty.StudyProvinceId = viewModel.StudyProvinceId;
            workerSecondSpecialty.StudyDistrictId = viewModel.StudyDistrictId;
            workerSecondSpecialty.FolioNumber = viewModel.FolioNumber;
            workerSecondSpecialty.BookNumber = viewModel.BookNumber;
            workerSecondSpecialty.DiplomaNumber = viewModel.DiplomaNumber;

            await _workerSecondSpecialtyService.Update(workerSecondSpecialty);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerSecondSpecialty.UserId,
                studyId = workerSecondSpecialty.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Carga una vista con el detalle del estudio de la especialidad del usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="studyId">Identificador de la segunda especialidad</param>
        /// <returns></returns>
        [HttpGet("{id}/especialidades/{studyId}/detalle")]
        public async Task<IActionResult> SecondSpecialtyDetail(string id, Guid studyId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerSecondSpecialty = await _workerSecondSpecialtyService.GetWithIncludes(studyId);

                if (workerSecondSpecialty == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new SecondSpecialtyViewModel
                {
                    StudyId = workerSecondSpecialty.Id,
                    UserId = id,
                    Specialty = workerSecondSpecialty.Specialty,
                    InstitutionName = workerSecondSpecialty.Institution.Name,
                    InstitutionType = workerSecondSpecialty.InstitutionType,
                    WorkerStudyModalityText = workerSecondSpecialty.WorkerStudyModality != null && ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES.ContainsKey(workerSecondSpecialty.WorkerStudyModality.Value) ?
                        ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES[workerSecondSpecialty.WorkerStudyModality.Value] : "",
                    ValidationText = workerSecondSpecialty.ValidationText,
                    DocumentUrl = workerSecondSpecialty.StudyDocument,
                    StudyValidationDocumentUrl = workerSecondSpecialty.StudyValidationDocument,
                    StudyCountryName = (await _countryService.Get(workerSecondSpecialty.StudyCountryId)).Name,
                    StudyDepartmentName = workerSecondSpecialty.StudyDepartmentId.HasValue ? (await _departmentService.Get(workerSecondSpecialty.StudyDepartmentId.Value)).Name : null,
                    StudyProvinceName = workerSecondSpecialty.StudyProvinceId.HasValue ? (await _provinceService.Get(workerSecondSpecialty.StudyProvinceId.Value)).Name : null,
                    StudyDistrictName = workerSecondSpecialty.StudyDistrictId.HasValue ? (await _districtService.Get(workerSecondSpecialty.StudyDistrictId.Value)).Name : null,
                    ExpeditionDate = workerSecondSpecialty.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerSecondSpecialty.IsApprovedBySunedu,
                    IsComplementary = workerSecondSpecialty.IsComplementary,
                    BeginDate = workerSecondSpecialty.BeginDate.HasValue ? workerSecondSpecialty.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerSecondSpecialty.EndDate.HasValue ? workerSecondSpecialty.EndDate.Value.ToLocalDateFormat() : null,
                    DiplomaNumber = workerSecondSpecialty.DiplomaNumber,
                    BookNumber = workerSecondSpecialty.BookNumber,
                    FolioNumber = workerSecondSpecialty.FolioNumber,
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
        /// Elimina la segunda especialidad del usuario
        /// </summary>
        /// <param name="studyId">Identificador de la segunda especialidad</param>
        /// <returns></returns>
        [HttpPost("especialidades/{studyId}/eliminar")]
        public async Task<IActionResult> DeleteSecondSpecialty(Guid studyId)
        {
            try
            {
                var workerSecondSpecialty = await _workerSecondSpecialtyService.Get(studyId);

                if (workerSecondSpecialty == null)
                    return BadRequest(GetRecordNotFoundMessage());

                await _workerSecondSpecialtyService.Delete(workerSecondSpecialty);

                return Ok();
            }
            catch (Exception)
            {
                return BadRequest(GetProcessErrorResourceMessage());
            }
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
