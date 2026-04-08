using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.ProfessionalSchool;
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
    public class ProfessionalSchoolController : BaseController
    {
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IWorkerProfessionalSchoolService _workerProfessionalSchoolService;
        private readonly IStringLocalizer<ProfessionalSchoolController> _localizer;

        public ProfessionalSchoolController(IWorkerProfessionalSchoolService workerProfessionalSchoolService, ICountryService countryService,
            IDepartmentService departmentService, IProvinceService provinceService, IDistrictService districtService,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<ProfessionalSchoolController> localizer, IStringLocalizer<SharedResource> sharedLocalizer, 
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials, userManager)
        {
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _workerProfessionalSchoolService = workerProfessionalSchoolService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene una lista de colegiaturas registradas al usuario logeado
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("colegiaturas/listar")]
        public async Task<IActionResult> GetWorkerProfessionalSchools()
        {
            var user = await _userManager.GetUserAsync(User);
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerProfessionalSchoolService.GetWorkerProfessionalSchoolsByPaginationParameters(user.Id, paginationParameter);

            var filterRecords = await _workerProfessionalSchoolService.GetWorkerProfessionalSchoolsQuantity(user.Id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista de detalle del estudio de colegiatura para el usuario logeado
        /// </summary>
        /// <param name="studyId">Identificador del estudio</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("colegiaturas/{studyId}/detalle")]
        public async Task<IActionResult> ProfessionalSchoolDetail(Guid studyId)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var workerProfessionalSchool = await _workerProfessionalSchoolService.Get(studyId);

                if (workerProfessionalSchool == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation");
                }

                var viewModel = new ProfessionalSchoolViewModel
                {
                    StudyId = workerProfessionalSchool.Id,
                    UserId = user.Id,
                    Specialty = workerProfessionalSchool.Specialty,
                    InstitutionId = workerProfessionalSchool.InstitutionId,
                    RegistryNumber = workerProfessionalSchool.RegistryNumber,
                    DocumentUrl = workerProfessionalSchool.StudyDocument,
                    StudyCountryName = (await _countryService.Get(workerProfessionalSchool.StudyCountryId)).Name,
                    StudyDepartmentName = workerProfessionalSchool.StudyDepartmentId.HasValue ? (await _departmentService.Get(workerProfessionalSchool.StudyDepartmentId.Value)).Name : null,
                    StudyProvinceName = workerProfessionalSchool.StudyProvinceId.HasValue ? (await _provinceService.Get(workerProfessionalSchool.StudyProvinceId.Value)).Name : null,
                    StudyDistrictName = workerProfessionalSchool.StudyDistrictId.HasValue ? (await _districtService.Get(workerProfessionalSchool.StudyDistrictId.Value)).Name : null,
                    ExpeditionDate = workerProfessionalSchool.ExpeditionDate.ToLocalDateFormat()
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
