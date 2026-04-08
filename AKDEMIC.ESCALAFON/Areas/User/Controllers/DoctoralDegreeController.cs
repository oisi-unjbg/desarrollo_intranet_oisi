using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ESCALAFON.Areas.User.ViewModels.DoctoralDegree;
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
    public class DoctoralDegreeController : BaseController
    {
        private readonly ICountryService _countryService;
        private readonly IDepartmentService _departmentService;
        private readonly IProvinceService _provinceService;
        private readonly IDistrictService _districtService;
        private readonly IWorkerDoctoralDegreeService _workerDoctoralDegreeService;
        private readonly IStringLocalizer<DoctoralDegreeController> _localizer;

        public DoctoralDegreeController(IWorkerDoctoralDegreeService workerDoctoralDegreeService, ICountryService countryService,
            IDepartmentService departmentService, IProvinceService provinceService, IDistrictService districtService,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<DoctoralDegreeController> localizer, IStringLocalizer<SharedResource> sharedLocalizer, 
            IOptions<CloudStorageCredentials> storageCredentials) :
            base(sharedLocalizer, storageCredentials, userManager)
        {
            _countryService = countryService;
            _departmentService = departmentService;
            _provinceService = provinceService;
            _districtService = districtService;
            _workerDoctoralDegreeService = workerDoctoralDegreeService;
            _localizer = localizer;
        }

        /// <summary>
        /// Lista de doctorados para el usuario logeado
        /// </summary>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("doctorados/listar")]
        public async Task<IActionResult> GetWorkerDoctoralDegrees()
        {
            var user = await _userManager.GetUserAsync(User);
            var paginationParameter = GetDataTablePaginationParameter();
            var pagedList = await _workerDoctoralDegreeService.GetWorkerDoctoralDegreesByPaginationParameters(user.Id, paginationParameter);

            var filterRecords = await _workerDoctoralDegreeService.GetWorkerDoctoralDegreesQuantity(user.Id);

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene una vista de detalle del estudio de doctorado seleccionado para el usuario logeado
        /// </summary>
        /// <param name="studyId">Identificador del estudio de doctorado</param>
        /// <returns>Retorna una vista o redirecciona en caso de error</returns>
        [HttpGet("doctorados/{studyId}/detalle")]
        public async Task<IActionResult> DoctoralDegreeDetail(Guid studyId)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var workerDoctoralDegree = await _workerDoctoralDegreeService.Get(studyId);

                if (workerDoctoralDegree == null)
                {
                    ShowRecordNotFoundToastMessage();
                    return RedirectToAction("Index", "WorkerEducation");
                }

                var viewModel = new DoctoralDegreeViewModel
                {
                    StudyId = workerDoctoralDegree.Id,
                    UserId = user.Id,
                    Specialty = workerDoctoralDegree.Specialty,
                    InstitutionId = workerDoctoralDegree.InstitutionId,
                    InstitutionType = workerDoctoralDegree.InstitutionType,
                    DocumentUrl = workerDoctoralDegree.StudyDocument,
                    StudyCountryName = (await _countryService.Get(workerDoctoralDegree.StudyCountryId)).Name,
                    StudyDepartmentName = workerDoctoralDegree.StudyDepartmentId.HasValue ? (await _departmentService.Get(workerDoctoralDegree.StudyDepartmentId.Value)).Name : null,
                    StudyProvinceName = workerDoctoralDegree.StudyProvinceId.HasValue ? (await _provinceService.Get(workerDoctoralDegree.StudyProvinceId.Value)).Name : null,
                    StudyDistrictName = workerDoctoralDegree.StudyDistrictId.HasValue ? (await _districtService.Get(workerDoctoralDegree.StudyDistrictId.Value)).Name : null,
                    ExpeditionDate = workerDoctoralDegree.ExpeditionDate.ToLocalDateFormat(),
                    IsApprovedBySunedu = workerDoctoralDegree.IsApprovedBySunedu,
                    BeginDate = workerDoctoralDegree.BeginDate.HasValue ? workerDoctoralDegree.BeginDate.Value.ToLocalDateFormat() : null,
                    EndDate = workerDoctoralDegree.EndDate.HasValue ? workerDoctoralDegree.EndDate.Value.ToLocalDateFormat() : null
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
