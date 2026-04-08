using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Education.ViewModels.MasterDegree;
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
    public class MasterDegreeController : BaseController
    {
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IWorkerMasterDegreeService _workerMasterDegreeService;
        private readonly IUserService _userService;
        private readonly ITeacherService _teacherService;
        private readonly IStringLocalizer<MasterDegreeController> _localizer;

        public MasterDegreeController(
            IWorkerMasterDegreeService workerMasterDegreeService, ICountryService countryService,
            IDepartmentService departmentService, IProvinceService provinceService, IDistrictService districtService,
            IUserService userService, ITeacherService teacherService,
            IStringLocalizer<MasterDegreeController> localizer, IStringLocalizer<SharedResource> sharedLocalizer, 
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials)
        {
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _workerMasterDegreeService = workerMasterDegreeService;
            _userService = userService;
            _localizer = localizer;
            _teacherService = teacherService;
        }

        /// <summary>
        /// Obtiene la lista de maestrias
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/maestrias/listar")]
        public async Task<IActionResult> GetWorkerMasterDegrees(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerMasterDegreeService.GetWorkerMasterDegreesByPaginationParameters(id, paginationParameter);

            var filterRecords = await _workerMasterDegreeService.GetWorkerMasterDegreesQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Crea la vista de la maestria
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/maestrias/crear")]
        public async Task<IActionResult> AddMasterDegree(string id)
        {
            var user = await _userService.Get(id);

            if (user == null)
            {
                ShowRecordNotFoundToastMessage();
                return RedirectToAction("Index", "User", new { area = "Admin" });
            }

            var viewModel = new MasterDegreeViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
            };

            return View(viewModel);
        }

        /// <summary>
        /// Crea el nuevo estudio de maestria
        /// </summary>
        /// <param name="viewModel">Modelo del estudio de maestria</param>
        /// <returns></returns>
        [HttpPost("maestrias/crear")]
        public async Task<IActionResult> AddMasterDegreePost(MasterDegreeViewModel viewModel)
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
                    teacher.MaxStudyLevel = ConstantHelpers.STUDIES_LEVEL.MASTER;
                }
                else
                {
                    //Las constantes estan ordenadas, siendo 1 el maximo estudio y 6 el menos considerado

                    if (teacher.MaxStudyLevel > ConstantHelpers.STUDIES_LEVEL.MASTER)
                    {
                        teacher.MaxStudyLevel = ConstantHelpers.STUDIES_LEVEL.MASTER;
                    }
                }
            }

            var workerMasterDegree = new WorkerMasterDegree
            {
                UserId = viewModel.UserId,
                Abbreviation = viewModel.Abbreviation,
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

            await _workerMasterDegreeService.Insert(workerMasterDegree);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerMasterDegree.UserId,
                studyId = workerMasterDegree.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Crea la vista con la informacion de la maestria para editar
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="studyId">Identificador del estudio</param>
        /// <returns></returns>
        [HttpGet("{id}/maestrias/{studyId}/editar")]
        public async Task<IActionResult> EditMasterDegree(string id, Guid studyId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerMasterDegree = await _workerMasterDegreeService.Get(studyId);

                if (workerMasterDegree == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new MasterDegreeViewModel
                {
                    StudyId = workerMasterDegree.Id,
                    UserId = id,
                    Abbreviation = workerMasterDegree.Abbreviation,
                    Name = workerMasterDegree.Name,
                    Specialty = workerMasterDegree.Specialty,
                    InstitutionId = workerMasterDegree.InstitutionId,
                    InstitutionType = workerMasterDegree.InstitutionType,
                    WorkerStudyModality = workerMasterDegree.WorkerStudyModality,
                    DocumentUrl = workerMasterDegree.StudyDocument,
                    ValidationText = workerMasterDegree.ValidationText,
                    StudyValidationDocumentUrl = workerMasterDegree.StudyValidationDocument,
                    StudyCountryCode = (await _countryService.Get(workerMasterDegree.StudyCountryId)).Id,
                    StudyDepartmentId = workerMasterDegree.StudyDepartmentId,
                    StudyProvinceId = workerMasterDegree.StudyProvinceId,
                    StudyDistrictId = workerMasterDegree.StudyDistrictId,
                    ExpeditionDate = workerMasterDegree.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerMasterDegree.IsApprovedBySunedu,
                    IsComplementary = workerMasterDegree.IsComplementary,
                    BeginDate = workerMasterDegree.BeginDate.HasValue ? workerMasterDegree.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerMasterDegree.EndDate.HasValue ? workerMasterDegree.EndDate.Value.ToLocalDateFormat() : null,
                    DiplomaNumber = workerMasterDegree.DiplomaNumber,
                    BookNumber = workerMasterDegree.BookNumber,
                    FolioNumber = workerMasterDegree.FolioNumber,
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
        /// Edita la maestria del usuario
        /// </summary>
        /// <param name="viewModel">Modelo que contiene los parametros a editar de la maestria</param>
        /// <returns></returns>
        [HttpPost("maestrias/editar")]
        public async Task<IActionResult> EditMasterDegreePost(MasterDegreeViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var workerMasterDegree = await _workerMasterDegreeService.Get(viewModel.StudyId.Value);

            if (workerMasterDegree == null)
                return BadRequest(GetRecordNotFoundMessage());

            var beginDate = !string.IsNullOrWhiteSpace(viewModel.BeginDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate) : (DateTime?)null;
            var endDate = !string.IsNullOrWhiteSpace(viewModel.EndDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate) : (DateTime?)null;

            if (beginDate.HasValue && endDate.HasValue)
                if (beginDate.Value >= endDate.Value)
                    return BadRequest(GetDateGreaterThanInfoMessage());

            var storage = new CloudStorageService(_storageCredentials);
            if (viewModel.Document != null)
            {
                workerMasterDegree.StudyDocument = await GetDocumentUrl(storage, viewModel.Document);
            }

            if (workerMasterDegree.IsApprovedBySunedu)
            {
                if (viewModel.IsApprovedBySunedu)
                {
                    if (viewModel.StudyValidationDocument != null)
                    {
                        workerMasterDegree.StudyValidationDocument = await GetDocumentUrl(storage, viewModel.StudyValidationDocument);
                        workerMasterDegree.ValidationText = viewModel.ValidationText;
                    }
                }
                else
                {
                    workerMasterDegree.StudyValidationDocument = null;
                    workerMasterDegree.ValidationText = null;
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
                        workerMasterDegree.StudyValidationDocument = await GetDocumentUrl(storage, viewModel.StudyValidationDocument);
                        workerMasterDegree.ValidationText = viewModel.ValidationText;
                    }
                }
                else
                {
                    workerMasterDegree.StudyValidationDocument = null;
                    workerMasterDegree.ValidationText = null;
                }
            }

            var teacher = await _teacherService.GetAsync(viewModel.UserId);

            if (teacher != null)
            {
                if (teacher.MaxStudyLevel == null)
                {
                    teacher.MaxStudyLevel = ConstantHelpers.STUDIES_LEVEL.MASTER;
                }
                else
                {
                    //Las constantes estan ordenadas, siendo 1 el maximo estudio y 6 el menos considerado

                    if (teacher.MaxStudyLevel > ConstantHelpers.STUDIES_LEVEL.MASTER)
                    {
                        teacher.MaxStudyLevel = ConstantHelpers.STUDIES_LEVEL.MASTER;
                    }
                }
            }

            workerMasterDegree.Abbreviation = viewModel.Abbreviation;
            workerMasterDegree.Name = viewModel.Name;
            workerMasterDegree.Specialty = viewModel.Specialty;
            workerMasterDegree.InstitutionId = viewModel.InstitutionId;
            workerMasterDegree.InstitutionType = viewModel.InstitutionType;
            workerMasterDegree.WorkerStudyModality = viewModel.WorkerStudyModality;

            workerMasterDegree.ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate);
            workerMasterDegree.BeginDate = beginDate;
            workerMasterDegree.EndDate = endDate;
            workerMasterDegree.IsApprovedBySunedu = viewModel.IsApprovedBySunedu;
            workerMasterDegree.IsComplementary = viewModel.IsComplementary;

            workerMasterDegree.StudyCountryId = (await _countryService.Get(viewModel.StudyCountryCode)).Id;
            workerMasterDegree.StudyDepartmentId = viewModel.StudyDepartmentId;
            workerMasterDegree.StudyProvinceId = viewModel.StudyProvinceId;
            workerMasterDegree.StudyDistrictId = viewModel.StudyDistrictId;
            workerMasterDegree.FolioNumber = viewModel.FolioNumber;
            workerMasterDegree.BookNumber = viewModel.BookNumber;
            workerMasterDegree.DiplomaNumber = viewModel.DiplomaNumber;

            await _workerMasterDegreeService.Update(workerMasterDegree);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerMasterDegree.UserId,
                studyId = workerMasterDegree.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle de la maestria
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="studyId">Identificador de la maestria</param>
        /// <returns></returns>
        [HttpGet("{id}/maestrias/{studyId}/detalle")]
        public async Task<IActionResult> MasterDegreeDetail(string id, Guid studyId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerMasterDegree = await _workerMasterDegreeService.GetWithIncludes(studyId);

                if (workerMasterDegree == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new MasterDegreeViewModel
                {
                    StudyId = workerMasterDegree.Id,
                    UserId = id,
                    Abbreviation = workerMasterDegree.Abbreviation,
                    Name = workerMasterDegree.Name,
                    Specialty = workerMasterDegree.Specialty,
                    InstitutionName = workerMasterDegree.Institution.Name,
                    InstitutionType = workerMasterDegree.InstitutionType,
                    WorkerStudyModalityText = workerMasterDegree.WorkerStudyModality != null && ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES.ContainsKey(workerMasterDegree.WorkerStudyModality.Value) ?
                        ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES[workerMasterDegree.WorkerStudyModality.Value] : "",
                    DocumentUrl = workerMasterDegree.StudyDocument,
                    ValidationText = workerMasterDegree.ValidationText,
                    StudyValidationDocumentUrl = workerMasterDegree.StudyValidationDocument,
                    StudyCountryName = (await _countryService.Get(workerMasterDegree.StudyCountryId)).Name,
                    StudyDepartmentName = workerMasterDegree.StudyDepartmentId.HasValue ? (await _departmentService.Get(workerMasterDegree.StudyDepartmentId.Value)).Name : null,
                    StudyProvinceName = workerMasterDegree.StudyProvinceId.HasValue ? (await _provinceService.Get(workerMasterDegree.StudyProvinceId.Value)).Name : null,
                    StudyDistrictName = workerMasterDegree.StudyDistrictId.HasValue ? (await _districtService.Get(workerMasterDegree.StudyDistrictId.Value)).Name : null,
                    ExpeditionDate = workerMasterDegree.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerMasterDegree.IsApprovedBySunedu,
                    IsComplementary = workerMasterDegree.IsComplementary,
                    BeginDate = workerMasterDegree.BeginDate.HasValue ? workerMasterDegree.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerMasterDegree.EndDate.HasValue ? workerMasterDegree.EndDate.Value.ToLocalDateFormat() : null,
                    DiplomaNumber = workerMasterDegree.DiplomaNumber,
                    BookNumber = workerMasterDegree.BookNumber,
                    FolioNumber = workerMasterDegree.FolioNumber,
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
        /// Elimina el estudio de maestria
        /// </summary>
        /// <param name="studyId">Identificador del estudio de maestria</param>
        /// <returns></returns>
        [HttpPost("maestrias/{studyId}/eliminar")]
        public async Task<IActionResult> DeleteMasterDegree(Guid studyId)
        {
            var workerMasterDegree = await _workerMasterDegreeService.Get(studyId);

            if (workerMasterDegree == null)
                return BadRequest(GetRecordNotFoundMessage());

            await _workerMasterDegreeService.Delete(workerMasterDegree);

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
