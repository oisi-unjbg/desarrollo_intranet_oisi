using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.OtherStudy;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.ESCALAFON.Helpers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ESCALAFON.Areas.User.Controllers
{
    [Area("User")]
    [Route("user/educacion/usuarios")]
    [Authorize(Roles = ConstantHelpers.ROLES.TEACHERS)]
    public class OtherStudyController : BaseController
    {
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IWorkerOtherStudyService _workerOtherStudyService;
        private readonly IStringLocalizer<OtherStudyController> _localizer;

        public OtherStudyController(IWorkerOtherStudyService workerOtherStudyService, ICountryService countryService,
            IDepartmentService departmentService, IProvinceService provinceService, IDistrictService districtService,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<OtherStudyController> localizer, IStringLocalizer<SharedResource> sharedLocalizer, 
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials,userManager)
        {
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _workerOtherStudyService = workerOtherStudyService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene una lista de otros estudios realizados por el usuario logeado
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("otros-estudios/listar")]
        public async Task<IActionResult> GetWorkerOtherStudies()
        {
            var user = await _userManager.GetUserAsync(User);
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerOtherStudyService.GetWorkerOtherStudiesByPaginationParameters(user.Id, paginationParameter);

            var filterRecords = await _workerOtherStudyService.GetWorkerOtherStudiesQuantity(user.Id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista de detalle del otro tipo de estudio especificado para el usuario logeado
        /// </summary>
        /// <param name="studyId">Identificador del estudio especificado</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("otros-estudios/{studyId}/detalle")]
        public async Task<IActionResult> OtherStudyDetail(Guid studyId)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var workerOtherStudy = await _workerOtherStudyService.Get(studyId);

                if (workerOtherStudy == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation");
                }

                var viewModel = new OtherStudyViewModel
                {
                    StudyId = workerOtherStudy.Id,
                    UserId = user.Id,
                    Specialty = workerOtherStudy.Specialty,
                    InstitutionId = workerOtherStudy.InstitutionId,
                    InstitutionType = workerOtherStudy.InstitutionType,
                    Hours = workerOtherStudy.Hours,
                    DocumentUrl = workerOtherStudy.StudyDocument,
                    StudyCountryName = (await _countryService.Get(workerOtherStudy.StudyCountryId)).Name,
                    StudyDepartmentName = workerOtherStudy.StudyDepartmentId.HasValue ? (await _departmentService.Get(workerOtherStudy.StudyDepartmentId.Value)).Name : null,
                    StudyProvinceName = workerOtherStudy.StudyProvinceId.HasValue ? (await _provinceService.Get(workerOtherStudy.StudyProvinceId.Value)).Name : null,
                    StudyDistrictName = workerOtherStudy.StudyDistrictId.HasValue ? (await _districtService.Get(workerOtherStudy.StudyDistrictId.Value)).Name : null,
                    ExpeditionDate = workerOtherStudy.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerOtherStudy.IsApprovedBySunedu,
                    BeginDate = workerOtherStudy.BeginDate.HasValue ? workerOtherStudy.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerOtherStudy.EndDate.HasValue ? workerOtherStudy.EndDate.Value.ToLocalDateFormat() : null
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Index", "WorkerEducation");
            }
        }
    }
}
