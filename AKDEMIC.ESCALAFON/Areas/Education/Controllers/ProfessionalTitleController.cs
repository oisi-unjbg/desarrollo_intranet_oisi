using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Education.ViewModels.ProfessionalTitle;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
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
    public class ProfessionalTitleController : BaseController
    {
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IUserService _userService;
        private readonly IWorkerProfessionalTitleService _workerProfessionalTitleService;
        private readonly IStringLocalizer<ProfessionalTitleController> _localizer;
        private readonly ITeacherService _teacherService;

        public ProfessionalTitleController(IWorkerProfessionalTitleService workerProfessionalTitleService, ICountryService countryService,
            IDepartmentService departmentService, IProvinceService provinceService, IDistrictService districtService,
            IUserService userService, ITeacherService teacherService,
            IStringLocalizer<ProfessionalTitleController> localizer, IStringLocalizer<SharedResource> sharedLocalizer, 
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials)
        {
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _workerProfessionalTitleService = workerProfessionalTitleService;
            _localizer = localizer;
            _userService = userService;
            _teacherService = teacherService;
        }

        /// <summary>
        /// Obtiene la lista de titulos profesionales
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/titulos-profesionales/listar")]
        public async Task<IActionResult> GetWorkerProfessionalTitles(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerProfessionalTitleService.GetWorkerProfessionalTitlesByPaginationParameters(id, paginationParameter);

            var filterRecords = await _workerProfessionalTitleService.GetWorkerProfessionalTitlesQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Crea una vista para un nuevo titulo profesional
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/titulos-profesionales/crear")]
        public async Task<IActionResult> AddProfessionalTitle(string id)
        {
            var user = await _userService.Get(id);

            if (user == null)
            {
                ShowRecordNotFoundToastMessage();
                return RedirectToAction("Index", "User", new { area = "Admin" });
            }

            var viewModel = new ProfessionalTitleViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
            };

            return View(viewModel);
        }

        /// <summary>
        /// Crea un nuevo titulo profesional
        /// </summary>
        /// <param name="viewModel">Modelo del titulo profesional</param>
        /// <returns></returns>
        [HttpPost("titulos-profesionales/crear")]
        public async Task<IActionResult> AddProfessionalTitlePost(ProfessionalTitleViewModel viewModel)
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

            var teacher = await _teacherService.GetAsync(viewModel.UserId);

            if (teacher != null)
            {
                if (teacher.MaxStudyLevel == null)
                {
                    teacher.MaxStudyLevel = ConstantHelpers.STUDIES_LEVEL.PROFESSIONAL;
                }
                else
                {
                    //Las constantes estan ordenadas, siendo 1 el maximo estudio y 6 el menos considerado

                    if (teacher.MaxStudyLevel > ConstantHelpers.STUDIES_LEVEL.PROFESSIONAL)
                    {
                        teacher.MaxStudyLevel = ConstantHelpers.STUDIES_LEVEL.PROFESSIONAL;
                    }
                }
            }

            var workerProfessionalTitle = new WorkerProfessionalTitle
            {
                Abbreviation = viewModel.Abbreviation,
                UserId = viewModel.UserId,
                Name = viewModel.Name,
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

            await _workerProfessionalTitleService.Insert(workerProfessionalTitle);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerProfessionalTitle.UserId,
                studyId = workerProfessionalTitle.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista del titulo profesional especificado
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="studyId">Identificador del registro de titulo profesional</param>
        /// <returns></returns>
        [HttpGet("{id}/titulos-profesionales/{studyId}/editar")]
        public async Task<IActionResult> EditProfessionalTitle(string id, Guid studyId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerProfessionalTitle = await _workerProfessionalTitleService.Get(studyId);

                if (workerProfessionalTitle == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new ProfessionalTitleViewModel
                {
                    Abbreviation = workerProfessionalTitle.Abbreviation,
                    StudyId = workerProfessionalTitle.Id,
                    UserId = id,
                    Name = workerProfessionalTitle.Name,
                    Specialty = workerProfessionalTitle.Specialty,
                    InstitutionId = workerProfessionalTitle.InstitutionId,
                    InstitutionType = workerProfessionalTitle.InstitutionType,
                    WorkerStudyModality = workerProfessionalTitle.WorkerStudyModality,
                    DocumentUrl = workerProfessionalTitle.StudyDocument,
                    ValidationText = workerProfessionalTitle.ValidationText,
                    StudyValidationDocumentUrl = workerProfessionalTitle.StudyValidationDocument,
                    StudyCountryCode = (await _countryService.Get(workerProfessionalTitle.StudyCountryId)).Id,
                    StudyDepartmentId = workerProfessionalTitle.StudyDepartmentId,
                    StudyProvinceId = workerProfessionalTitle.StudyProvinceId,
                    StudyDistrictId = workerProfessionalTitle.StudyDistrictId,
                    IsApprovedBySunedu = workerProfessionalTitle.IsApprovedBySunedu,
                    IsComplementary = workerProfessionalTitle.IsComplementary,
                    DiplomaNumber = workerProfessionalTitle.DiplomaNumber,
                    BookNumber = workerProfessionalTitle.BookNumber,
                    FolioNumber = workerProfessionalTitle.FolioNumber,
                    ExpeditionDate = workerProfessionalTitle.ExpeditionDate.ToLocalDateFormat(),
                    BeginDate = workerProfessionalTitle.BeginDate.HasValue ? workerProfessionalTitle.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerProfessionalTitle.EndDate.HasValue ? workerProfessionalTitle.EndDate.Value.ToLocalDateFormat() : null,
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
        /// Edita un titulo profesional
        /// </summary>
        /// <param name="viewModel">Modelo que contiene el titulo profesional a editar</param>
        /// <returns></returns>
        [HttpPost("titulos-profesionales/editar")]
        public async Task<IActionResult> EditProfessionalTitlePost(ProfessionalTitleViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var workerProfessionalTitle = await _workerProfessionalTitleService.Get(viewModel.StudyId.Value);

            if (workerProfessionalTitle == null)
                return BadRequest(GetRecordNotFoundMessage());

            var beginDate = !string.IsNullOrWhiteSpace(viewModel.BeginDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate) : (DateTime?)null;
            var endDate = !string.IsNullOrWhiteSpace(viewModel.EndDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate) : (DateTime?)null;

            if (beginDate.HasValue && endDate.HasValue)
                if (beginDate.Value >= endDate.Value)
                    return BadRequest(GetDateGreaterThanInfoMessage());

            var storage = new CloudStorageService(_storageCredentials);

            if (viewModel.Document != null)
            {
                workerProfessionalTitle.StudyDocument = await GetDocumentUrl(storage, viewModel.Document);
            }

            if (workerProfessionalTitle.IsApprovedBySunedu)
            {
                if (viewModel.IsApprovedBySunedu)
                {
                    if (viewModel.StudyValidationDocument != null)
                    {
                        workerProfessionalTitle.StudyValidationDocument = await GetDocumentUrl(storage, viewModel.StudyValidationDocument);
                        workerProfessionalTitle.ValidationText = viewModel.ValidationText;
                    }
                }
                else
                {
                    workerProfessionalTitle.StudyValidationDocument = null;
                    workerProfessionalTitle.ValidationText = null;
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
                        workerProfessionalTitle.StudyValidationDocument = await GetDocumentUrl(storage, viewModel.StudyValidationDocument);
                        workerProfessionalTitle.ValidationText = viewModel.ValidationText;
                    }
                }
                else
                {
                    workerProfessionalTitle.StudyValidationDocument = null;
                    workerProfessionalTitle.ValidationText = null;
                }
            }

            var teacher = await _teacherService.GetAsync(viewModel.UserId);

            if (teacher != null)
            {
                if (teacher.MaxStudyLevel == null)
                {
                    teacher.MaxStudyLevel = ConstantHelpers.STUDIES_LEVEL.PROFESSIONAL;
                }
                else
                {
                    //Las constantes estan ordenadas, siendo 1 el maximo estudio y 6 el menos considerado

                    if (teacher.MaxStudyLevel > ConstantHelpers.STUDIES_LEVEL.PROFESSIONAL)
                    {
                        teacher.MaxStudyLevel = ConstantHelpers.STUDIES_LEVEL.PROFESSIONAL;
                    }
                }
            }

            workerProfessionalTitle.Abbreviation = viewModel.Abbreviation;
            workerProfessionalTitle.Name = viewModel.Name;
            workerProfessionalTitle.Specialty = viewModel.Specialty;
            workerProfessionalTitle.InstitutionId = viewModel.InstitutionId;
            workerProfessionalTitle.InstitutionType = viewModel.InstitutionType;
            workerProfessionalTitle.WorkerStudyModality = viewModel.WorkerStudyModality;

            workerProfessionalTitle.ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate);
            workerProfessionalTitle.BeginDate = beginDate;
            workerProfessionalTitle.EndDate = endDate;
            workerProfessionalTitle.IsApprovedBySunedu = viewModel.IsApprovedBySunedu;
            workerProfessionalTitle.IsComplementary = viewModel.IsComplementary;

            workerProfessionalTitle.StudyCountryId = (await _countryService.Get(viewModel.StudyCountryCode)).Id;
            workerProfessionalTitle.StudyDepartmentId = viewModel.StudyDepartmentId;
            workerProfessionalTitle.StudyProvinceId = viewModel.StudyProvinceId;
            workerProfessionalTitle.StudyDistrictId = viewModel.StudyDistrictId;
            workerProfessionalTitle.FolioNumber = viewModel.FolioNumber;
            workerProfessionalTitle.BookNumber = viewModel.BookNumber;
            workerProfessionalTitle.DiplomaNumber = viewModel.DiplomaNumber;

            await _workerProfessionalTitleService.Update(workerProfessionalTitle);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerProfessionalTitle.UserId,
                studyId = workerProfessionalTitle.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Ontiene una vista de detalle del titulo profesional
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="studyId">Identificador del titutlo profesional</param>
        /// <returns></returns>
        [HttpGet("{id}/titulos-profesionales/{studyId}/detalle")]
        public async Task<IActionResult> ProfessionalTitleDetail(string id, Guid studyId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerProfessionalTitle = await _workerProfessionalTitleService.GetWithIncludes(studyId);

                if (workerProfessionalTitle == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new ProfessionalTitleViewModel
                {
                    Abbreviation = workerProfessionalTitle.Abbreviation,
                    StudyId = workerProfessionalTitle.Id,
                    UserId = id,
                    Name = workerProfessionalTitle.Name,
                    Specialty = workerProfessionalTitle.Specialty,
                    InstitutionName = workerProfessionalTitle.Institution.Name,
                    InstitutionType = workerProfessionalTitle.InstitutionType,
                    WorkerStudyModalityText = workerProfessionalTitle.WorkerStudyModality != null && ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES.ContainsKey(workerProfessionalTitle.WorkerStudyModality.Value) ?
                        ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES[workerProfessionalTitle.WorkerStudyModality.Value] : "",
                    DocumentUrl = workerProfessionalTitle.StudyDocument,
                    ValidationText = workerProfessionalTitle.ValidationText,
                    StudyValidationDocumentUrl = workerProfessionalTitle.StudyValidationDocument,
                    StudyCountryName = (await _countryService.Get(workerProfessionalTitle.StudyCountryId)).Name,
                    StudyDepartmentName = workerProfessionalTitle.StudyDepartmentId.HasValue ? (await _departmentService.Get(workerProfessionalTitle.StudyDepartmentId.Value)).Name : null,
                    StudyProvinceName = workerProfessionalTitle.StudyProvinceId.HasValue ? (await _provinceService.Get(workerProfessionalTitle.StudyProvinceId.Value)).Name : null,
                    StudyDistrictName = workerProfessionalTitle.StudyDistrictId.HasValue ? (await _districtService.Get(workerProfessionalTitle.StudyDistrictId.Value)).Name : null,
                    ExpeditionDate = workerProfessionalTitle.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerProfessionalTitle.IsApprovedBySunedu,
                    IsComplementary = workerProfessionalTitle.IsComplementary,
                    BookNumber = workerProfessionalTitle.BookNumber,
                    DiplomaNumber = workerProfessionalTitle.DiplomaNumber,
                    FolioNumber = workerProfessionalTitle.FolioNumber,
                    BeginDate = workerProfessionalTitle.BeginDate.HasValue ? workerProfessionalTitle.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerProfessionalTitle.EndDate.HasValue ? workerProfessionalTitle.EndDate.Value.ToLocalDateFormat() : null,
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
        /// Elimina el registro del titulo profesional
        /// </summary>
        /// <param name="studyId"></param>
        /// <returns></returns>
        [HttpPost("titulos-profesionales/{studyId}/eliminar")]
        public async Task<IActionResult> DeleteProfessionalTitle(Guid studyId)
        {
            var workerProfessionalTitle = await _workerProfessionalTitleService.Get(studyId);

            if (workerProfessionalTitle == null)
                return BadRequest(GetRecordNotFoundMessage());

            await _workerProfessionalTitleService.Delete(workerProfessionalTitle);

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
