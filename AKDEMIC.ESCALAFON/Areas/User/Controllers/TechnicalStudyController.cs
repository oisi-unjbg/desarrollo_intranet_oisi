using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.TechnicalStudy;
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
    public class TechnicalStudyController : BaseController
    {
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IWorkerTechnicalStudyService _workerTechnicalStudyService;
        private readonly IStringLocalizer<TechnicalStudyController> _localizer;

        public TechnicalStudyController(IWorkerTechnicalStudyService workerTechnicalStudyService, ICountryService countryService,
            IDepartmentService departmentService, IProvinceService provinceService, IDistrictService districtService,
            IStringLocalizer<TechnicalStudyController> localizer, IStringLocalizer<SharedResource> sharedLocalizer,
            UserManager<ApplicationUser> userManager,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials, userManager)
        {
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _workerTechnicalStudyService = workerTechnicalStudyService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene una lista de estudios tecnicos para el usuario logeado
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("estudios-tecnicos/listar")]
        public async Task<IActionResult> GetWorkerTechnicalStudies()
        {
            var user = await _userManager.GetUserAsync(User);
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerTechnicalStudyService.GetWorkerTechnicalStudiesByPaginationParameters(user.Id, paginationParameter);

            var filterRecords = await _workerTechnicalStudyService.GetWorkerTechnicalStudiesQuantity(user.Id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista de detalle de los estudios tecnicos
        /// </summary>
        /// <param name="studyId">Identificador del estudio tecnico</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("estudios-tecnicos/{studyId}/detalle")]
        public async Task<IActionResult> TechnicalStudyDetail( Guid studyId)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var workerTechnicalStudy = await _workerTechnicalStudyService.Get(studyId);

                if (workerTechnicalStudy == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation");
                }

                var viewModel = new TechnicalStudyViewModel
                {
                    StudyId = workerTechnicalStudy.Id,
                    UserId = user.Id,
                    Specialty = workerTechnicalStudy.Specialty,
                    InstitutionId = workerTechnicalStudy.InstitutionId,
                    InstitutionType = workerTechnicalStudy.InstitutionType,
                    DocumentUrl = workerTechnicalStudy.StudyDocument,
                    StudyCountryName = (await _countryService.Get(workerTechnicalStudy.StudyCountryId)).Name,
                    StudyDepartmentName = workerTechnicalStudy.StudyDepartmentId.HasValue ? (await _departmentService.Get(workerTechnicalStudy.StudyDepartmentId.Value)).Name : null,
                    StudyProvinceName = workerTechnicalStudy.StudyProvinceId.HasValue ? (await _provinceService.Get(workerTechnicalStudy.StudyProvinceId.Value)).Name : null,
                    StudyDistrictName = workerTechnicalStudy.StudyDistrictId.HasValue ? (await _districtService.Get(workerTechnicalStudy.StudyDistrictId.Value)).Name : null,
                    ExpeditionDate = workerTechnicalStudy.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerTechnicalStudy.IsApprovedBySunedu,
                    BeginDate = workerTechnicalStudy.BeginDate.HasValue ? workerTechnicalStudy.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerTechnicalStudy.EndDate.HasValue ? workerTechnicalStudy.EndDate.Value.ToLocalDateFormat() : null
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
