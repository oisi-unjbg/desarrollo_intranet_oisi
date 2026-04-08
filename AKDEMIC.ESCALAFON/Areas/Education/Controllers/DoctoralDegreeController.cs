using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Education.ViewModels.DoctoralDegree;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using OfficeOpenXml.ConditionalFormatting.Contracts;

namespace AKDEMIC.ESCALAFON.Areas.Education.Controllers
{
    [Area("Education")]
    [Route("educacion/usuarios")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin + "," + ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class DoctoralDegreeController : BaseController
    {
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly ITeacherService _teacherService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IUserService _userService;
        private readonly IWorkerDoctoralDegreeService _workerDoctoralDegreeService;
        private readonly IStringLocalizer<DoctoralDegreeController> _localizer;

        public DoctoralDegreeController(
            IWorkerDoctoralDegreeService workerDoctoralDegreeService,
            ITeacherService teacherService,
            ICountryService countryService,
            IDepartmentService departmentService,
            IProvinceService provinceService,
            IDistrictService districtService,
            IUserService userService,
            IStringLocalizer<DoctoralDegreeController> localizer,
            IStringLocalizer<SharedResource> sharedLocalizer, 
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials)
        {
            _teacherService = teacherService;
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _workerDoctoralDegreeService = workerDoctoralDegreeService;
            _localizer = localizer;
            _userService = userService;
        }

        /// <summary>
        /// Obtiene la tabla del estudio de doctorado
        /// </summary>
        /// <param name="id">Identificadro del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/doctorados/listar")]
        public async Task<IActionResult> GetWorkerDoctoralDegrees(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerDoctoralDegreeService.GetWorkerDoctoralDegreesByPaginationParameters(id, paginationParameter);

            var filterRecords = await _workerDoctoralDegreeService.GetWorkerDoctoralDegreesQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Crea una vista para crear un nuevo doctorado
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/doctorados/crear")]
        public async Task<IActionResult> AddDoctoralDegree(string id)
        {
            var user = await _userService.Get(id);

            if (user == null)
            {
                ShowRecordNotFoundToastMessage();
                return RedirectToAction("Index", "User", new { area = "Admin" });
            }

            var viewModel = new DoctoralDegreeViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
            };

            return View(viewModel);
        }

        /// <summary>
        /// Crea un nuevo estudio de doctorado
        /// </summary>
        /// <param name="viewModel">Modelo del nuevo estudio de doctorado</param>
        /// <returns></returns>
        [HttpPost("doctorados/crear")]
        public async Task<IActionResult> AddDoctoralDegreePost(DoctoralDegreeViewModel viewModel)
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
                    teacher.MaxStudyLevel = ConstantHelpers.STUDIES_LEVEL.DOCTORAL;
                }
                else
                {
                    //Las constantes estan ordenadas, siendo 1 el maximo estudio y 6 el menos considerado

                    if (teacher.MaxStudyLevel > ConstantHelpers.STUDIES_LEVEL.DOCTORAL)
                    {
                        teacher.MaxStudyLevel = ConstantHelpers.STUDIES_LEVEL.DOCTORAL;
                    }
                }
            }


            var workerDoctoralDegree = new WorkerDoctoralDegree
            {
                UserId = viewModel.UserId,
                Abbreviation = viewModel.Abbreviation,
                StudyValidationDocument = studyValidationUrl,
                Specialty = viewModel.Specialty,
                InstitutionId = viewModel.InstitutionId,
                InstitutionType = viewModel.InstitutionType,
                WorkerStudyModality = viewModel.WorkerStudyModality,
                ValidationText = validationText,
                StudyDocument = documentUrl,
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
                DiplomaNumber = viewModel.DiplomaNumber,
                BookNumber = viewModel.BookNumber
            };

            await _workerDoctoralDegreeService.Insert(workerDoctoralDegree);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerDoctoralDegree.UserId,
                studyId = workerDoctoralDegree.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una vista para el estudio de doctorado
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="studyId">Identificador del estudio de doctorado</param>
        /// <returns></returns>
        [HttpGet("{id}/doctorados/{studyId}/editar")]
        public async Task<IActionResult> EditDoctoralDegree(string id, Guid studyId)
        {
            try
            {

                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerDoctoralDegree = await _workerDoctoralDegreeService.Get(studyId);

                if (workerDoctoralDegree == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new DoctoralDegreeViewModel
                {
                    StudyId = workerDoctoralDegree.Id,
                    UserId = id,
                    Abbreviation = workerDoctoralDegree.Abbreviation,
                    Specialty = workerDoctoralDegree.Specialty,
                    InstitutionId = workerDoctoralDegree.InstitutionId,
                    WorkerStudyModality = workerDoctoralDegree.WorkerStudyModality,
                    ValidationText = workerDoctoralDegree.ValidationText,
                    InstitutionType = workerDoctoralDegree.InstitutionType,
                    StudyValidationDocumentUrl = workerDoctoralDegree.StudyValidationDocument,
                    DocumentUrl = workerDoctoralDegree.StudyDocument,
                    StudyCountryCode = (await _countryService.Get(workerDoctoralDegree.StudyCountryId)).Id,
                    StudyDepartmentId = workerDoctoralDegree.StudyDepartmentId,
                    StudyProvinceId = workerDoctoralDegree.StudyProvinceId,
                    StudyDistrictId = workerDoctoralDegree.StudyDistrictId,
                    ExpeditionDate = workerDoctoralDegree.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerDoctoralDegree.IsApprovedBySunedu,
                    IsComplementary = workerDoctoralDegree.IsComplementary,
                    BeginDate = workerDoctoralDegree.BeginDate.HasValue ? workerDoctoralDegree.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerDoctoralDegree.EndDate.HasValue ? workerDoctoralDegree.EndDate.Value.ToLocalDateFormat() : null,
                    BookNumber = workerDoctoralDegree.BookNumber,
                    DiplomaNumber = workerDoctoralDegree.DiplomaNumber,
                    FolioNumber = workerDoctoralDegree.FolioNumber,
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
        /// Edita el estudio de doctorado
        /// </summary>
        /// <param name="viewModel">Modelo del estudio de doctorado</param>
        /// <returns></returns>
        [HttpPost("doctorados/editar")]
        public async Task<IActionResult> EditDoctoralDegreePost(DoctoralDegreeViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var workerDoctoralDegree = await _workerDoctoralDegreeService.Get(viewModel.StudyId.Value);

            if (workerDoctoralDegree == null)
                return BadRequest(GetRecordNotFoundMessage());

            var beginDate = !string.IsNullOrWhiteSpace(viewModel.BeginDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate) : (DateTime?)null;
            var endDate = !string.IsNullOrWhiteSpace(viewModel.EndDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate) : (DateTime?)null;

            if (beginDate.HasValue && endDate.HasValue)
                if (beginDate.Value >= endDate.Value)
                    return BadRequest(GetDateGreaterThanInfoMessage());

            var storage = new CloudStorageService(_storageCredentials);

            if (viewModel.Document != null)
            {
                workerDoctoralDegree.StudyDocument = await GetDocumentUrl(storage, viewModel.Document);
            }

            if (workerDoctoralDegree.IsApprovedBySunedu)
            {
                if (viewModel.IsApprovedBySunedu)
                {
                    if (viewModel.StudyValidationDocument != null)
                    {
                        workerDoctoralDegree.StudyValidationDocument = await GetDocumentUrl(storage, viewModel.StudyValidationDocument);
                        workerDoctoralDegree.ValidationText = viewModel.ValidationText;
                    }
                }
                else
                {
                    workerDoctoralDegree.StudyValidationDocument = null;
                    workerDoctoralDegree.ValidationText = null;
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
                        workerDoctoralDegree.StudyValidationDocument = await GetDocumentUrl(storage, viewModel.StudyValidationDocument);
                        workerDoctoralDegree.ValidationText = viewModel.ValidationText;
                    }
                }
                else
                {
                    workerDoctoralDegree.StudyValidationDocument = null;
                    workerDoctoralDegree.ValidationText = null;
                }
            }

            var teacher = await _teacherService.GetAsync(viewModel.UserId);

            if (teacher != null)
            {
                if (teacher.MaxStudyLevel == null)
                {
                    teacher.MaxStudyLevel = ConstantHelpers.STUDIES_LEVEL.DOCTORAL;
                }
                else
                {
                    //Las constantes estan ordenadas, siendo 1 el maximo estudio y 6 el menos considerado

                    if (teacher.MaxStudyLevel > ConstantHelpers.STUDIES_LEVEL.DOCTORAL)
                    {
                        teacher.MaxStudyLevel = ConstantHelpers.STUDIES_LEVEL.DOCTORAL;
                    }
                }
            }

            workerDoctoralDegree.Abbreviation = viewModel.Abbreviation;
            workerDoctoralDegree.Specialty = viewModel.Specialty;
            workerDoctoralDegree.InstitutionId = viewModel.InstitutionId;
            workerDoctoralDegree.InstitutionType = viewModel.InstitutionType;
            workerDoctoralDegree.WorkerStudyModality = viewModel.WorkerStudyModality;

            workerDoctoralDegree.ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate);
            workerDoctoralDegree.BeginDate = beginDate;
            workerDoctoralDegree.EndDate = endDate;
            workerDoctoralDegree.IsApprovedBySunedu = viewModel.IsApprovedBySunedu;
            workerDoctoralDegree.IsComplementary = viewModel.IsComplementary;
            workerDoctoralDegree.FolioNumber = viewModel.FolioNumber;
            workerDoctoralDegree.BookNumber = viewModel.BookNumber;
            workerDoctoralDegree.DiplomaNumber = viewModel.DiplomaNumber;

            workerDoctoralDegree.StudyCountryId = (await _countryService.Get(viewModel.StudyCountryCode)).Id;
            workerDoctoralDegree.StudyDepartmentId = viewModel.StudyDepartmentId;
            workerDoctoralDegree.StudyProvinceId = viewModel.StudyProvinceId;
            workerDoctoralDegree.StudyDistrictId = viewModel.StudyDistrictId;

            await _workerDoctoralDegreeService.Update(workerDoctoralDegree);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerDoctoralDegree.UserId,
                studyId = workerDoctoralDegree.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Crea una vista de detalle del estudio de doctorado
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="studyId">Identificador del doctorado</param>
        /// <returns></returns>
        [HttpGet("{id}/doctorados/{studyId}/detalle")]
        public async Task<IActionResult> DoctoralDegreeDetail(string id, Guid studyId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerDoctoralDegree = await _workerDoctoralDegreeService.GetWithIncludes(studyId);

                if (workerDoctoralDegree == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new DoctoralDegreeViewModel
                {
                    Abbreviation = workerDoctoralDegree.Abbreviation,
                    StudyId = workerDoctoralDegree.Id,
                    UserId = id,
                    Specialty = workerDoctoralDegree.Specialty,
                    InstitutionName = workerDoctoralDegree.Institution.Name,
                    InstitutionType = workerDoctoralDegree.InstitutionType,
                    WorkerStudyModalityText = workerDoctoralDegree.WorkerStudyModality != null && ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES.ContainsKey(workerDoctoralDegree.WorkerStudyModality.Value) ?
                        ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES[workerDoctoralDegree.WorkerStudyModality.Value] : "",
                    ValidationText = workerDoctoralDegree.ValidationText,
                    DocumentUrl = workerDoctoralDegree.StudyDocument,
                    StudyValidationDocumentUrl = workerDoctoralDegree.StudyValidationDocument,
                    StudyCountryName = (await _countryService.Get(workerDoctoralDegree.StudyCountryId)).Name,
                    StudyDepartmentName = workerDoctoralDegree.StudyDepartmentId.HasValue ? (await _departmentService.Get(workerDoctoralDegree.StudyDepartmentId.Value)).Name : null,
                    StudyProvinceName = workerDoctoralDegree.StudyProvinceId.HasValue ? (await _provinceService.Get(workerDoctoralDegree.StudyProvinceId.Value)).Name : null,
                    StudyDistrictName = workerDoctoralDegree.StudyDistrictId.HasValue ? (await _districtService.Get(workerDoctoralDegree.StudyDistrictId.Value)).Name : null,
                    ExpeditionDate = workerDoctoralDegree.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerDoctoralDegree.IsApprovedBySunedu,
                    IsComplementary = workerDoctoralDegree.IsComplementary,
                    BeginDate = workerDoctoralDegree.BeginDate.HasValue ? workerDoctoralDegree.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerDoctoralDegree.EndDate.HasValue ? workerDoctoralDegree.EndDate.Value.ToLocalDateFormat() : null,
                    DiplomaNumber = workerDoctoralDegree.DiplomaNumber,
                    BookNumber = workerDoctoralDegree.BookNumber,
                    FolioNumber = workerDoctoralDegree.FolioNumber,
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
        /// Elimina el estudio de doctorado
        /// </summary>
        /// <param name="studyId">Identificador del estudio de doctorado</param>
        /// <returns></returns>
        [HttpPost("doctorados/{studyId}/eliminar")]
        public async Task<IActionResult> DeleteDoctoralDegree(Guid studyId)
        {
            var workerDoctoralDegree = await _workerDoctoralDegreeService.Get(studyId);

            if (workerDoctoralDegree == null)
                return BadRequest(GetRecordNotFoundMessage());

            await _workerDoctoralDegreeService.Delete(workerDoctoralDegree);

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
