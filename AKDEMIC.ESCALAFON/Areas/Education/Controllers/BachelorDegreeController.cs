using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Education.ViewModels.BachelorDegree;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using DocumentFormat.OpenXml.VariantTypes;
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
    public class BachelorDegreeController : BaseController
    {
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IUserService _userService;
        private readonly IWorkerBachelorDegreeService _workerBachelorDegreeService;
        private readonly IStringLocalizer<BachelorDegreeController> _localizer;

        public BachelorDegreeController(IWorkerBachelorDegreeService workerBachelorDegreeService, ICountryService countryService,
            IDepartmentService departmentService, IProvinceService provinceService, IDistrictService districtService,
            IStringLocalizer<BachelorDegreeController> localizer, IStringLocalizer<SharedResource> sharedLocalizer,
            IUserService userService,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials)
        {
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _workerBachelorDegreeService = workerBachelorDegreeService;
            _localizer = localizer;
            _userService = userService;
        }

        /// <summary>
        /// Obtiene los bachilleratos del usuario
        /// </summary>
        /// <param name="id">identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/bachilleratos/listar")]
        public async Task<IActionResult> GetWorkerBachelorDegrees(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerBachelorDegreeService.GetWorkerBachelorDegreesByPaginationParameters(id, paginationParameter);

            var filterRecords = await _workerBachelorDegreeService.GetWorkerBachelorDegreesQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Vista para crear un bachillerato
        /// </summary>
        /// <param name="id">identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/bachilleratos/crear")]
        public async Task<IActionResult> AddBachelorDegree(string id)
        {
            var user = await _userService.Get(id);

            if (user == null)
            {
                ShowRecordNotFoundToastMessage();
                return RedirectToAction("Index", "User", new { area = "Admin" });
            }

            var viewModel = new BachelorDegreeViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
            };

            return View(viewModel);
        }

        /// <summary>
        /// Agrega un nuevo estudio de bachiller al usuario
        /// </summary>
        /// <param name="viewModel">Model del estudio de bachiller</param>
        /// <returns></returns>
        [HttpPost("bachilleratos/crear")]
        public async Task<IActionResult> AddBachelorDegreePost(BachelorDegreeViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(GetValidationMessage(ModelState));

                var beginDate = !string.IsNullOrWhiteSpace(viewModel.BeginDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate) : (DateTime?) null;
                var endDate = !string.IsNullOrWhiteSpace(viewModel.EndDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate) : (DateTime?) null;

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


                var workerBachelorDegree = new WorkerBachelorDegree
                {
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
                    BookNumber = viewModel.BookNumber,
                    DiplomaNumber = viewModel.DiplomaNumber,
                    FolioNumber = viewModel.FolioNumber,
                    IsComplementary = viewModel.IsComplementary
                };

                await _workerBachelorDegreeService.Insert(workerBachelorDegree);

                ShowSuccessToastMessage();
                var result = new
                {
                    userId = workerBachelorDegree.UserId,
                    studyId = workerBachelorDegree.Id
                };

                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(GetProcessErrorResourceMessage());
            }
        }

        /// <summary>
        /// Edita un estudi de bachiller al usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="studyId">Identificador del estudio</param>
        /// <returns></returns>
        [HttpGet("{id}/bachilleratos/{studyId}/editar")]
        public async Task<IActionResult> EditBachelorDegree(string id, Guid studyId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerBachelorDegree = await _workerBachelorDegreeService.Get(studyId);

                if (workerBachelorDegree == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new BachelorDegreeViewModel
                {
                    StudyId = workerBachelorDegree.Id,
                    UserId = id,
                    Name = workerBachelorDegree.Name,
                    Specialty = workerBachelorDegree.Specialty,
                    InstitutionId = workerBachelorDegree.InstitutionId,
                    InstitutionType = workerBachelorDegree.InstitutionType,
                    WorkerStudyModality = workerBachelorDegree.WorkerStudyModality,
                    DocumentUrl = workerBachelorDegree.StudyDocument,
                    ValidationText = workerBachelorDegree.ValidationText,
                    StudyValidationDocumentUrl = workerBachelorDegree.StudyValidationDocument,
                    StudyCountryCode = (await _countryService.Get(workerBachelorDegree.StudyCountryId)).Id,
                    StudyDepartmentId = workerBachelorDegree.StudyDepartmentId,
                    StudyProvinceId = workerBachelorDegree.StudyProvinceId,
                    StudyDistrictId = workerBachelorDegree.StudyDistrictId,
                    IsApprovedBySunedu = workerBachelorDegree.IsApprovedBySunedu,
                    IsComplementary = workerBachelorDegree.IsComplementary,
                    ExpeditionDate = workerBachelorDegree.ExpeditionDate.ToLocalDateFormat(),
                    BeginDate = workerBachelorDegree.BeginDate.HasValue ? workerBachelorDegree.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerBachelorDegree.EndDate.HasValue ? workerBachelorDegree.EndDate.Value.ToLocalDateFormat() : null,
                    FolioNumber = workerBachelorDegree.FolioNumber,
                    BookNumber = workerBachelorDegree.BookNumber,
                    DiplomaNumber = workerBachelorDegree.DiplomaNumber,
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
        /// Edita el estudio de bachiller
        /// </summary>
        /// <param name="viewModel">Model del estudio de bachiller a editar</param>
        /// <returns></returns>
        [HttpPost("bachilleratos/editar")]
        public async Task<IActionResult> EditBachelorDegreePost(BachelorDegreeViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(GetValidationMessage(ModelState));

                var workerBachelorDegree = await _workerBachelorDegreeService.Get(viewModel.StudyId.Value);

                if (workerBachelorDegree == null)
                    return BadRequest(GetRecordNotFoundMessage());

                var beginDate = !string.IsNullOrWhiteSpace(viewModel.BeginDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate) : (DateTime?) null;
                var endDate = !string.IsNullOrWhiteSpace(viewModel.EndDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate) : (DateTime?) null;

                if (beginDate.HasValue && endDate.HasValue)
                    if (beginDate.Value >= endDate.Value)
                        return BadRequest(GetDateGreaterThanInfoMessage());

                var storage = new CloudStorageService(_storageCredentials);
                if (viewModel.Document != null)
                {
                    workerBachelorDegree.StudyDocument = await GetDocumentUrl(storage, viewModel.Document);
                }

                if (workerBachelorDegree.IsApprovedBySunedu)
                {
                    if (viewModel.IsApprovedBySunedu)
                    {
                        if (viewModel.StudyValidationDocument != null)
                        {
                            workerBachelorDegree.StudyValidationDocument = await GetDocumentUrl(storage, viewModel.StudyValidationDocument);
                            workerBachelorDegree.ValidationText = viewModel.ValidationText;
                        }
                    }
                    else
                    {
                        workerBachelorDegree.StudyValidationDocument = null;
                        workerBachelorDegree.ValidationText = null;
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
                            workerBachelorDegree.StudyValidationDocument = await GetDocumentUrl(storage, viewModel.StudyValidationDocument);
                            workerBachelorDegree.ValidationText = viewModel.ValidationText;
                        }
                    }
                    else
                    {
                        workerBachelorDegree.StudyValidationDocument = null;
                        workerBachelorDegree.ValidationText = null;
                    }
                }

                workerBachelorDegree.Name = viewModel.Name;
                workerBachelorDegree.Specialty = viewModel.Specialty;
                workerBachelorDegree.InstitutionId = viewModel.InstitutionId;
                workerBachelorDegree.InstitutionType = viewModel.InstitutionType;
                workerBachelorDegree.WorkerStudyModality = viewModel.WorkerStudyModality;

                workerBachelorDegree.ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate);
                workerBachelorDegree.BeginDate = beginDate;
                workerBachelorDegree.EndDate = endDate;
                workerBachelorDegree.IsApprovedBySunedu = viewModel.IsApprovedBySunedu;
                workerBachelorDegree.IsComplementary = viewModel.IsComplementary;
                workerBachelorDegree.DiplomaNumber = viewModel.DiplomaNumber;
                workerBachelorDegree.BookNumber = viewModel.BookNumber;
                workerBachelorDegree.FolioNumber = viewModel.FolioNumber;

                workerBachelorDegree.StudyCountryId = (await _countryService.Get(viewModel.StudyCountryCode)).Id;
                workerBachelorDegree.StudyDepartmentId = viewModel.StudyDepartmentId;
                workerBachelorDegree.StudyProvinceId = viewModel.StudyProvinceId;
                workerBachelorDegree.StudyDistrictId = viewModel.StudyDistrictId;

                await _workerBachelorDegreeService.Update(workerBachelorDegree);

                ShowSuccessToastMessage();
                var result = new
                {
                    userId = workerBachelorDegree.UserId,
                    studyId = workerBachelorDegree.Id
                };

                return Ok(result);
            }
            catch (Exception)
            {
                return BadRequest(GetProcessErrorResourceMessage());
            }
        }

        /// <summary>
        /// Obtiene el detalle de un estudio de bachiller
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="studyId">Identificador del estudio</param>
        /// <returns></returns>
        [HttpGet("{id}/bachilleratos/{studyId}/detalle")]
        public async Task<IActionResult> BachelorDegreeDetail(string id, Guid studyId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerBachelorDegree = await _workerBachelorDegreeService.GetWithIncludes(studyId);

                if (workerBachelorDegree == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new BachelorDegreeViewModel
                {
                    StudyId = workerBachelorDegree.Id,
                    UserId = id,
                    Name = workerBachelorDegree.Name,
                    Specialty = workerBachelorDegree.Specialty,
                    InstitutionName = workerBachelorDegree.Institution.Name,
                    InstitutionType = workerBachelorDegree.InstitutionType,
                    WorkerStudyModalityText = workerBachelorDegree.WorkerStudyModality != null && ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES.ContainsKey(workerBachelorDegree.WorkerStudyModality.Value) ?
                        ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES[workerBachelorDegree.WorkerStudyModality.Value] : "",
                    DocumentUrl = workerBachelorDegree.StudyDocument,
                    ValidationText = workerBachelorDegree.ValidationText,
                    StudyValidationDocumentUrl = workerBachelorDegree.StudyValidationDocument,
                    StudyCountryName = (await _countryService.Get(workerBachelorDegree.StudyCountryId)).Name,
                    StudyDepartmentName = workerBachelorDegree.StudyDepartmentId.HasValue ? (await _departmentService.Get(workerBachelorDegree.StudyDepartmentId.Value)).Name : null,
                    StudyProvinceName = workerBachelorDegree.StudyProvinceId.HasValue ? (await _provinceService.Get(workerBachelorDegree.StudyProvinceId.Value)).Name : null,
                    StudyDistrictName = workerBachelorDegree.StudyDistrictId.HasValue ? (await _districtService.Get(workerBachelorDegree.StudyDistrictId.Value)).Name : null,
                    ExpeditionDate = workerBachelorDegree.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerBachelorDegree.IsApprovedBySunedu,
                    IsComplementary = workerBachelorDegree.IsComplementary,
                    BeginDate = workerBachelorDegree.BeginDate.HasValue ? workerBachelorDegree.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerBachelorDegree.EndDate.HasValue ? workerBachelorDegree.EndDate.Value.ToLocalDateFormat() : null,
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
        /// Elimina el estudio de bachiller del usuario
        /// </summary>
        /// <param name="studyId">identificador del bachiller</param>
        /// <returns></returns>
        [HttpPost("bachilleratos/{studyId}/eliminar")]
        public async Task<IActionResult> DeleteBachelorDegree(Guid studyId)
        {
            var workerBachelorDegree = await _workerBachelorDegreeService.Get(studyId);

            if (workerBachelorDegree == null)
                return BadRequest(GetRecordNotFoundMessage());

            var storage = new CloudStorageService(_storageCredentials);

            if (!string.IsNullOrEmpty(workerBachelorDegree.StudyDocument))
                await storage.TryDelete(workerBachelorDegree.StudyDocument, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.USER_PERSONAL_DOCUMENTS);

            await _workerBachelorDegreeService.Delete(workerBachelorDegree);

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
