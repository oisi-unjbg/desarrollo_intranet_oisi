using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.BachelorDegree;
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
    public class BachelorDegreeController : BaseController
    {
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IWorkerBachelorDegreeService _workerBachelorDegreeService;
        private readonly IStringLocalizer<BachelorDegreeController> _localizer;

        public BachelorDegreeController(
            IWorkerBachelorDegreeService workerBachelorDegreeService,
            ICountryService countryService,
            IDepartmentService departmentService,
            IProvinceService provinceService,
            IDistrictService districtService,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<BachelorDegreeController> localizer, IStringLocalizer<SharedResource> sharedLocalizer, 
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials,userManager)
        {
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _workerBachelorDegreeService = workerBachelorDegreeService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene una lista de los estudios de bachiller registrados para el usuario logeado
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("bachilleratos/listar")]
        public async Task<IActionResult> GetWorkerBachelorDegrees()
        {
            var user = await _userManager.GetUserAsync(User);
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerBachelorDegreeService.GetWorkerBachelorDegreesByPaginationParameters(user.Id, paginationParameter);

            var filterRecords = await _workerBachelorDegreeService.GetWorkerBachelorDegreesQuantity(user.Id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle del estudio de bachiller
        /// </summary>
        /// <param name="studyId">Identificador del estudio de bachiller</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("bachilleratos/{studyId}/detalle")]
        public async Task<IActionResult> BachelorDegreeDetail(Guid studyId)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var workerBachelorDegree = await _workerBachelorDegreeService.Get(studyId);

                if (workerBachelorDegree == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation");
                }

                var viewModel = new BachelorDegreeViewModel
                {
                    StudyId = workerBachelorDegree.Id,
                    UserId = user.Id,
                    Specialty = workerBachelorDegree.Specialty,
                    InstitutionId = workerBachelorDegree.InstitutionId,
                    InstitutionType = workerBachelorDegree.InstitutionType,
                    DocumentUrl = workerBachelorDegree.StudyDocument,
                    StudyCountryName = (await _countryService.Get(workerBachelorDegree.StudyCountryId)).Name,
                    StudyDepartmentName = workerBachelorDegree.StudyDepartmentId.HasValue ? (await _departmentService.Get(workerBachelorDegree.StudyDepartmentId.Value)).Name : null,
                    StudyProvinceName = workerBachelorDegree.StudyProvinceId.HasValue ? (await _provinceService.Get(workerBachelorDegree.StudyProvinceId.Value)).Name : null,
                    StudyDistrictName = workerBachelorDegree.StudyDistrictId.HasValue ? (await _districtService.Get(workerBachelorDegree.StudyDistrictId.Value)).Name : null,
                    ExpeditionDate = workerBachelorDegree.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerBachelorDegree.IsApprovedBySunedu,
                    BeginDate = workerBachelorDegree.BeginDate.HasValue ? workerBachelorDegree.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerBachelorDegree.EndDate.HasValue ? workerBachelorDegree.EndDate.Value.ToLocalDateFormat() : null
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
