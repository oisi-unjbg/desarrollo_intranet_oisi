using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.SecondSpecialty;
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
    public class SecondSpecialtyController : BaseController
    {
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IWorkerSecondSpecialtyService _workerSecondSpecialtyService;
        private readonly IStringLocalizer<SecondSpecialtyController> _localizer;

        public SecondSpecialtyController(IWorkerSecondSpecialtyService workerSecondSpecialtyService, ICountryService countryService,
            IDepartmentService departmentService, IProvinceService provinceService, IDistrictService districtService,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<SecondSpecialtyController> localizer, IStringLocalizer<SharedResource> sharedLocalizer, 
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials, userManager)
        {
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _workerSecondSpecialtyService = workerSecondSpecialtyService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene una lista de las especialidad del usuario logeado
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("especialidades/listar")]
        public async Task<IActionResult> GetWorkerSecondSpecialties()
        {
            var user = await _userManager.GetUserAsync(User);
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerSecondSpecialtyService.GetWorkerSecondSpecialtiesByPaginationParameters(user.Id, paginationParameter);

            var filterRecords = await _workerSecondSpecialtyService.GetWorkerSecondSpecialtiesQuantity(user.Id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista de detalle del estudio de especialidad especificado
        /// </summary>
        /// <param name="studyId">Identificador del estudio</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("especialidades/{studyId}/detalle")]
        public async Task<IActionResult> SecondSpecialtyDetail(Guid studyId)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var workerSecondSpecialty = await _workerSecondSpecialtyService.Get(studyId);

                if (workerSecondSpecialty == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation");
                }

                var viewModel = new SecondSpecialtyViewModel
                {
                    StudyId = workerSecondSpecialty.Id,
                    UserId = user.Id,
                    Specialty = workerSecondSpecialty.Specialty,
                    InstitutionId = workerSecondSpecialty.InstitutionId,
                    InstitutionType = workerSecondSpecialty.InstitutionType,
                    DocumentUrl = workerSecondSpecialty.StudyDocument,
                    StudyCountryName = (await _countryService.Get(workerSecondSpecialty.StudyCountryId)).Name,
                    StudyDepartmentName = workerSecondSpecialty.StudyDepartmentId.HasValue ? (await _departmentService.Get(workerSecondSpecialty.StudyDepartmentId.Value)).Name : null,
                    StudyProvinceName = workerSecondSpecialty.StudyProvinceId.HasValue ? (await _provinceService.Get(workerSecondSpecialty.StudyProvinceId.Value)).Name : null,
                    StudyDistrictName = workerSecondSpecialty.StudyDistrictId.HasValue ? (await _districtService.Get(workerSecondSpecialty.StudyDistrictId.Value)).Name : null,
                    ExpeditionDate = workerSecondSpecialty.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerSecondSpecialty.IsApprovedBySunedu,
                    BeginDate = workerSecondSpecialty.BeginDate.HasValue ? workerSecondSpecialty.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerSecondSpecialty.EndDate.HasValue ? workerSecondSpecialty.EndDate.Value.ToLocalDateFormat() : null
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
