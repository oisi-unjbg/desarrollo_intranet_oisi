using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.Diplomate;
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
    public class DiplomateController : BaseController
    {
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IWorkerDiplomateService _workerDiplomateService;
        private readonly IStringLocalizer<DiplomateController> _localizer;

        public DiplomateController(IWorkerDiplomateService workerDiplomateService, ICountryService countryService,
            IDepartmentService departmentService, IProvinceService provinceService, IDistrictService districtService,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<DiplomateController> localizer, IStringLocalizer<SharedResource> sharedLocalizer, 
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials, userManager)
        {
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _workerDiplomateService = workerDiplomateService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene una lista de los estudios diplomados del usuario logeado
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("diplomados/listar")]
        public async Task<IActionResult> GetWorkerDiplomates()
        {
            var user = await _userManager.GetUserAsync(User);
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerDiplomateService.GetWorkerDiplomatesByPaginationParameters(user.Id, paginationParameter);

            var filterRecords = await _workerDiplomateService.GetWorkerDiplomatesQuantity(user.Id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una vista de detalle para el estudio especificado del usuario logeado
        /// </summary>
        /// <param name="studyId">Identificador del estudio diplomado</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("diplomados/{studyId}/detalle")]
        public async Task<IActionResult> DiplomateDetail(Guid studyId)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);

                var workerDiplomate = await _workerDiplomateService.Get(studyId);

                if (workerDiplomate == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation");
                }

                var viewModel = new DiplomateViewModel
                {
                    StudyId = workerDiplomate.Id,
                    UserId = user.Id,
                    Specialty = workerDiplomate.Specialty,
                    InstitutionId = workerDiplomate.InstitutionId,
                    InstitutionType = workerDiplomate.InstitutionType,
                    Hours = workerDiplomate.Hours,
                    DocumentUrl = workerDiplomate.StudyDocument,
                    StudyCountryName = (await _countryService.Get(workerDiplomate.StudyCountryId)).Name,
                    StudyDepartmentName = workerDiplomate.StudyDepartmentId.HasValue ? (await _departmentService.Get(workerDiplomate.StudyDepartmentId.Value)).Name : null,
                    StudyProvinceName = workerDiplomate.StudyProvinceId.HasValue ? (await _provinceService.Get(workerDiplomate.StudyProvinceId.Value)).Name : null,
                    StudyDistrictName = workerDiplomate.StudyDistrictId.HasValue ? (await _districtService.Get(workerDiplomate.StudyDistrictId.Value)).Name : null,
                    ExpeditionDate = workerDiplomate.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerDiplomate.IsApprovedBySunedu,
                    BeginDate = workerDiplomate.BeginDate.HasValue ? workerDiplomate.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerDiplomate.EndDate.HasValue ? workerDiplomate.EndDate.Value.ToLocalDateFormat() : null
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
