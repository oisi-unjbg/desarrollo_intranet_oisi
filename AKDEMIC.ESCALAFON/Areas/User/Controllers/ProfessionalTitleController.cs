using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.ProfessionalTitle;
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
    public class ProfessionalTitleController : BaseController
    {
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IWorkerProfessionalTitleService _workerProfessionalTitleService;
        private readonly IStringLocalizer<ProfessionalTitleController> _localizer;

        public ProfessionalTitleController(IWorkerProfessionalTitleService workerProfessionalTitleService, ICountryService countryService,
            IDepartmentService departmentService, IProvinceService provinceService, IDistrictService districtService,
            IStringLocalizer<ProfessionalTitleController> localizer, IStringLocalizer<SharedResource> sharedLocalizer, 
            UserManager<ApplicationUser> userManager,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials , userManager)
        {
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _workerProfessionalTitleService = workerProfessionalTitleService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene una lista de los titulos profesionales registrados al usuario logeado
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("titulos-profesionales/listar")]
        public async Task<IActionResult> GetWorkerProfessionalTitles()
        {
            var user = await _userManager.GetUserAsync(User);
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerProfessionalTitleService.GetWorkerProfessionalTitlesByPaginationParameters(user.Id, paginationParameter);

            var filterRecords = await _workerProfessionalTitleService.GetWorkerProfessionalTitlesQuantity(user.Id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista de detalle del titulo profesional especificado
        /// </summary>
        /// <param name="studyId">Identificador del estudio</param>
        /// <returns>Retorna una vista o redirecciona</returns>
        [HttpGet("titulos-profesionales/{studyId}/detalle")]
        public async Task<IActionResult> ProfessionalTitleDetail(Guid studyId)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var workerProfessionalTitle = await _workerProfessionalTitleService.Get(studyId);

                if (workerProfessionalTitle == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation");
                }

                var viewModel = new ProfessionalTitleViewModel
                {
                    StudyId = workerProfessionalTitle.Id,
                    UserId = user.Id,
                    Specialty = workerProfessionalTitle.Specialty,
                    InstitutionId = workerProfessionalTitle.InstitutionId,
                    InstitutionType = workerProfessionalTitle.InstitutionType,
                    DocumentUrl = workerProfessionalTitle.StudyDocument,
                    StudyCountryName = (await _countryService.Get(workerProfessionalTitle.StudyCountryId)).Name,
                    StudyDepartmentName = workerProfessionalTitle.StudyDepartmentId.HasValue ? (await _departmentService.Get(workerProfessionalTitle.StudyDepartmentId.Value)).Name : null,
                    StudyProvinceName = workerProfessionalTitle.StudyProvinceId.HasValue ? (await _provinceService.Get(workerProfessionalTitle.StudyProvinceId.Value)).Name : null,
                    StudyDistrictName = workerProfessionalTitle.StudyDistrictId.HasValue ? (await _districtService.Get(workerProfessionalTitle.StudyDistrictId.Value)).Name : null,
                    ExpeditionDate = workerProfessionalTitle.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerProfessionalTitle.IsApprovedBySunedu,
                    BeginDate = workerProfessionalTitle.BeginDate.HasValue ? workerProfessionalTitle.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerProfessionalTitle.EndDate.HasValue ? workerProfessionalTitle.EndDate.Value.ToLocalDateFormat() : null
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
