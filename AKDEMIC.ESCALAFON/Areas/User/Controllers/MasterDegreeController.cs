using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.MasterDegree;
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
    public class MasterDegreeController : BaseController
    {
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IWorkerMasterDegreeService _workerMasterDegreeService;
        private readonly IStringLocalizer<MasterDegreeController> _localizer;

        public MasterDegreeController(IWorkerMasterDegreeService workerMasterDegreeService, ICountryService countryService,
            IDepartmentService departmentService, IProvinceService provinceService, IDistrictService districtService,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<MasterDegreeController> localizer, IStringLocalizer<SharedResource> sharedLocalizer, 
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials,userManager)
        {
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _workerMasterDegreeService = workerMasterDegreeService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene una lista de todas las maestrias del usuario logeado
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("maestrias/listar")]
        public async Task<IActionResult> GetWorkerMasterDegrees()
        {
            var user = await _userManager.GetUserAsync(User);
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerMasterDegreeService.GetWorkerMasterDegreesByPaginationParameters(user.Id, paginationParameter);

            var filterRecords = await _workerMasterDegreeService.GetWorkerMasterDegreesQuantity(user.Id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una vista de detalle de la maestria especificada
        /// </summary>
        /// <param name="studyId">Identificador del estudio de maestria</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("maestrias/{studyId}/detalle")]
        public async Task<IActionResult> MasterDegreeDetail(Guid studyId)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var workerMasterDegree = await _workerMasterDegreeService.Get(studyId);

                if (workerMasterDegree == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation");
                }

                var viewModel = new MasterDegreeViewModel
                {
                    StudyId = workerMasterDegree.Id,
                    UserId = user.Id,
                    Specialty = workerMasterDegree.Specialty,
                    InstitutionId = workerMasterDegree.InstitutionId,
                    InstitutionType = workerMasterDegree.InstitutionType,
                    DocumentUrl = workerMasterDegree.StudyDocument,
                    StudyCountryName = (await _countryService.Get(workerMasterDegree.StudyCountryId)).Name,
                    StudyDepartmentName = workerMasterDegree.StudyDepartmentId.HasValue ? (await _departmentService.Get(workerMasterDegree.StudyDepartmentId.Value)).Name : null,
                    StudyProvinceName = workerMasterDegree.StudyProvinceId.HasValue ? (await _provinceService.Get(workerMasterDegree.StudyProvinceId.Value)).Name : null,
                    StudyDistrictName = workerMasterDegree.StudyDistrictId.HasValue ? (await _districtService.Get(workerMasterDegree.StudyDistrictId.Value)).Name : null,
                    ExpeditionDate = workerMasterDegree.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerMasterDegree.IsApprovedBySunedu,
                    BeginDate = workerMasterDegree.BeginDate.HasValue ? workerMasterDegree.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerMasterDegree.EndDate.HasValue ? workerMasterDegree.EndDate.Value.ToLocalDateFormat() : null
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
