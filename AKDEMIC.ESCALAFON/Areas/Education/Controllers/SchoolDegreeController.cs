using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Education.ViewModels.SchoolDegree;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.REPOSITORY.Data;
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
    public class SchoolDegreeController : BaseController
    {
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IUserService _userService;
        private readonly IWorkerSchoolDegreeService _workerSchoolDegreeService;
        private readonly IStringLocalizer<SchoolDegreeController> _localizer;

        public SchoolDegreeController(IWorkerSchoolDegreeService workerSchoolDegreeService, ICountryService countryService,
            IDepartmentService departmentService, IProvinceService provinceService, IDistrictService districtService,
            IUserService userService,
            IStringLocalizer<SchoolDegreeController> localizer, IStringLocalizer<SharedResource> sharedLocalizer, AkdemicContext context,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials, context)
        {
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _workerSchoolDegreeService = workerSchoolDegreeService;
            _localizer = localizer;
            _userService = userService;
        }

        /// <summary>
        /// Obtiene la tabla de estudios de primaria y secundaria del alumno
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/primaria-secundaria/listar")]
        public async Task<IActionResult> GetWorkerSchoolDegrees(string id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerSchoolDegreeService.GetWorkerSchoolDegreesByPaginationParameters(id, paginationParameter);

            var filterRecords = await _workerSchoolDegreeService.GetWorkerSchoolDegreesQuantity(id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Crea la vista para un  nuevo estudio escolar (Secundaria- Primaria)
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns></returns>
        [HttpGet("{id}/primaria-secundaria/crear")]
        public async Task<IActionResult> AddSchoolDegree(string id)
        {
            var user = await _userService.Get(id);

            if (user == null)
            {
                ShowRecordNotFoundToastMessage();
                return RedirectToAction("Index", "User", new { area = "Admin" });
            }

            var viewModel = new SchoolDegreeViewModel
            {
                UserId = user.Id,
                FullName = user.FullName,
            };

            return View(viewModel);
        }

        /// <summary>
        /// Crea un nuevo estudio escolar
        /// </summary>
        /// <param name="viewModel">Modelo del nuevo estudio escolar</param>
        /// <returns></returns>
        [HttpPost("primaria-secundaria/crear")]
        public async Task<IActionResult> AddSchoolDegreePost(SchoolDegreeViewModel viewModel)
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

            var country = await _countryService.Get(viewModel.StudyCountryCode);

            var workerSchoolDegree = new WorkerSchoolDegree
            {
                UserId = viewModel.UserId,
                Specialty = viewModel.Specialty,
                InstitutionId = viewModel.InstitutionId,
                InstitutionType = viewModel.InstitutionType,
                WorkerStudyModality = viewModel.WorkerStudyModality,
                StudyType = viewModel.StudyType,
                StudyDocument = documentUrl,
                StudyCountryId = country.Id,
                StudyDepartmentId = viewModel.StudyDepartmentId,
                StudyProvinceId = viewModel.StudyProvinceId,
                StudyDistrictId = viewModel.StudyDistrictId,
                ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate),
                BeginDate = beginDate,
                EndDate = endDate,
            };

            await _workerSchoolDegreeService.Insert(workerSchoolDegree);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerSchoolDegree.UserId,
                studyId = workerSchoolDegree.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista para editar el estudio escolar
        /// </summary>
        /// <param name="id">Identificador del Usuario</param>
        /// <param name="studyId">Identificador del estudio escolar</param>
        /// <returns></returns>
        [HttpGet("{id}/primaria-secundaria/{studyId}/editar")]
        public async Task<IActionResult> EditSchoolDegree(string id, Guid studyId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerSchoolDegree = await _workerSchoolDegreeService.Get(studyId);

                if (workerSchoolDegree == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new SchoolDegreeViewModel
                {
                    StudyId = workerSchoolDegree.Id,
                    UserId = id,
                    Specialty = workerSchoolDegree.Specialty,
                    InstitutionId = workerSchoolDegree.InstitutionId,
                    InstitutionType = workerSchoolDegree.InstitutionType,
                    WorkerStudyModality = workerSchoolDegree.WorkerStudyModality,
                    StudyType = workerSchoolDegree.StudyType,
                    DocumentUrl = workerSchoolDegree.StudyDocument,
                    StudyCountryCode = (await _countryService.Get(workerSchoolDegree.StudyCountryId)).Id,
                    StudyDepartmentId = workerSchoolDegree.StudyDepartmentId,
                    StudyProvinceId = workerSchoolDegree.StudyProvinceId,
                    StudyDistrictId = workerSchoolDegree.StudyDistrictId,
                    ExpeditionDate = workerSchoolDegree.ExpeditionDate.ToLocalDateFormat(),
                    BeginDate = workerSchoolDegree.BeginDate.HasValue ? workerSchoolDegree.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerSchoolDegree.EndDate.HasValue ? workerSchoolDegree.EndDate.Value.ToLocalDateFormat() : null,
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
        /// Edita el estudio escolar
        /// </summary>
        /// <param name="viewModel">Modelo del estudio escolar</param>
        /// <returns></returns>
        [HttpPost("primaria-secundaria/editar")]
        public async Task<IActionResult> EditSchoolDegreePost(SchoolDegreeViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(GetValidationMessage(ModelState));

            var workerSchoolDegree = await _workerSchoolDegreeService.Get(viewModel.StudyId.Value);

            if (workerSchoolDegree == null)
                return BadRequest(GetRecordNotFoundMessage());

            var beginDate = !string.IsNullOrWhiteSpace(viewModel.BeginDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.BeginDate) : (DateTime?)null;
            var endDate = !string.IsNullOrWhiteSpace(viewModel.EndDate) ? ConvertHelpers.DatepickerToUtcDateTime(viewModel.EndDate) : (DateTime?)null;

            if (beginDate.HasValue && endDate.HasValue)
                if (beginDate.Value >= endDate.Value)
                    return BadRequest(GetDateGreaterThanInfoMessage());

            if (viewModel.Document != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                workerSchoolDegree.StudyDocument = await GetDocumentUrl(storage, viewModel.Document);
            }

            workerSchoolDegree.StudyType = viewModel.StudyType;
            workerSchoolDegree.Specialty = viewModel.Specialty;
            workerSchoolDegree.InstitutionId = viewModel.InstitutionId;
            workerSchoolDegree.InstitutionType = viewModel.InstitutionType;
            workerSchoolDegree.WorkerStudyModality = viewModel.WorkerStudyModality;

            workerSchoolDegree.ExpeditionDate = ConvertHelpers.DatepickerToUtcDateTime(viewModel.ExpeditionDate);
            workerSchoolDegree.BeginDate = beginDate;
            workerSchoolDegree.EndDate = endDate;

            workerSchoolDegree.StudyCountryId = (await _countryService.Get(viewModel.StudyCountryCode)).Id;
            workerSchoolDegree.StudyDepartmentId = viewModel.StudyDepartmentId;
            workerSchoolDegree.StudyProvinceId = viewModel.StudyProvinceId;
            workerSchoolDegree.StudyDistrictId = viewModel.StudyDistrictId;

            await _workerSchoolDegreeService.Update(workerSchoolDegree);

            ShowSuccessToastMessage();
            var result = new
            {
                userId = workerSchoolDegree.UserId,
                studyId = workerSchoolDegree.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Detalle del Estudio escolar
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <param name="studyId">Identificador del estudio escolar</param>
        /// <returns></returns>
        [HttpGet("{id}/primaria-secundaria/{studyId}/detalle")]
        public async Task<IActionResult> SchoolDegreeDetail(string id, Guid studyId)
        {
            try
            {
                var user = await _userService.Get(id);

                if (user == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "User", new { area = "Admin" });
                }

                var workerSchoolDegree = await _workerSchoolDegreeService.GetWithIncludes(studyId);

                if (workerSchoolDegree == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation", new { id });
                }

                var viewModel = new SchoolDegreeViewModel
                {
                    StudyId = workerSchoolDegree.Id,
                    UserId = id,
                    Specialty = workerSchoolDegree.Specialty,
                    InstitutionName = workerSchoolDegree.Institution.Name,
                    InstitutionType = workerSchoolDegree.InstitutionType,
                    WorkerStudyModalityText = workerSchoolDegree.WorkerStudyModality != null && ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES.ContainsKey(workerSchoolDegree.WorkerStudyModality.Value) ?
                        ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES[workerSchoolDegree.WorkerStudyModality.Value] : "",
                    StudyType = workerSchoolDegree.StudyType,
                    DocumentUrl = workerSchoolDegree.StudyDocument,
                    StudyCountryName = (await _countryService.Get(workerSchoolDegree.StudyCountryId)).Name,
                    StudyDepartmentName = workerSchoolDegree.StudyDepartmentId.HasValue ? (await _departmentService.Get(workerSchoolDegree.StudyDepartmentId.Value)).Name : null,
                    StudyProvinceName = workerSchoolDegree.StudyProvinceId.HasValue ? (await _provinceService.Get(workerSchoolDegree.StudyProvinceId.Value)).Name : null,
                    StudyDistrictName = workerSchoolDegree.StudyDistrictId.HasValue ? (await _districtService.Get(workerSchoolDegree.StudyDistrictId.Value)).Name : null,
                    ExpeditionDate = workerSchoolDegree.ExpeditionDate.ToLocalDateFormat(),
                    BeginDate = workerSchoolDegree.BeginDate.HasValue ? workerSchoolDegree.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerSchoolDegree.EndDate.HasValue ? workerSchoolDegree.EndDate.Value.ToLocalDateFormat() : null,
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
        /// Elimina el estudio escolar
        /// </summary>
        /// <param name="studyId">Identificador del estudio escolar</param>
        /// <returns></returns>
        [HttpPost("primaria-secundaria/{studyId}/eliminar")]
        public async Task<IActionResult> DeleteSchoolDegree(Guid studyId)
        {
            var workerSchoolDegree = await _workerSchoolDegreeService.Get(studyId);

            if (workerSchoolDegree == null)
                return BadRequest(GetRecordNotFoundMessage());

            await _workerSchoolDegreeService.Delete(workerSchoolDegree);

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
