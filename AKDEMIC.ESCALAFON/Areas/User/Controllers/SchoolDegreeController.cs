using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.SchoolDegree;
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
    public class SchoolDegreeController : BaseController
    {
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IWorkerSchoolDegreeService _workerSchoolDegreeService;
        private readonly IStringLocalizer<SchoolDegreeController> _localizer;

        public SchoolDegreeController(IWorkerSchoolDegreeService workerSchoolDegreeService, ICountryService countryService,
            IDepartmentService departmentService, IProvinceService provinceService, IDistrictService districtService,
            IStringLocalizer<SchoolDegreeController> localizer, IStringLocalizer<SharedResource> sharedLocalizer,
            UserManager<ApplicationUser> userManager,
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials,userManager)
        {
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _workerSchoolDegreeService = workerSchoolDegreeService;
            _localizer = localizer;
        }

        /// <summary>
        /// Obtiene la lista de estudios registrados para primaria o secundaria del usuario logeado
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("primaria-secundaria/listar")]
        public async Task<IActionResult> GetWorkerSchoolDegrees()
        {
            var user = await _userManager.GetUserAsync(User);
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerSchoolDegreeService.GetWorkerSchoolDegreesByPaginationParameters(user.Id, paginationParameter);

            var filterRecords = await _workerSchoolDegreeService.GetWorkerSchoolDegreesQuantity(user.Id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una vista de detalle para el estudio de primaria o secundaria del usuario logeado
        /// </summary>
        /// <param name="studyId">Identificador del estudio</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("primaria-secundaria/{studyId}/detalle")]
        public async Task<IActionResult> SchoolDegreeDetail( Guid studyId)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var workerSchoolDegree = await _workerSchoolDegreeService.Get(studyId);

                if (workerSchoolDegree == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation");
                }

                var viewModel = new SchoolDegreeViewModel
                {
                    StudyId = workerSchoolDegree.Id,
                    UserId = user.Id,
                    Specialty = workerSchoolDegree.Specialty,
                    InstitutionId = workerSchoolDegree.InstitutionId,
                    InstitutionType = workerSchoolDegree.InstitutionType,
                    StudyType = workerSchoolDegree.StudyType,
                    DocumentUrl = workerSchoolDegree.StudyDocument,
                    StudyCountryName = (await _countryService.Get(workerSchoolDegree.StudyCountryId)).Name,
                    StudyDepartmentName = workerSchoolDegree.StudyDepartmentId.HasValue ? (await _departmentService.Get(workerSchoolDegree.StudyDepartmentId.Value)).Name : null,
                    StudyProvinceName = workerSchoolDegree.StudyProvinceId.HasValue ? (await _provinceService.Get(workerSchoolDegree.StudyProvinceId.Value)).Name : null,
                    StudyDistrictName = workerSchoolDegree.StudyDistrictId.HasValue ? (await _districtService.Get(workerSchoolDegree.StudyDistrictId.Value)).Name : null,
                    ExpeditionDate = workerSchoolDegree.ExpeditionDate.ToLocalDateFormat(),
                    BeginDate = workerSchoolDegree.BeginDate.HasValue ? workerSchoolDegree.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerSchoolDegree.EndDate.HasValue ? workerSchoolDegree.EndDate.Value.ToLocalDateFormat() : null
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
