using AKDEMIC.ENROLLMENT.Areas.Admission.Models.VacantViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Admission.Controllers
{
    [Authorize]
    [Area("Admission")]
    [Route("admision/vacantes")]
    public class VacantController : BaseController
    {
        private readonly ICareerService _careerService;
        private readonly IApplicationTermService _applicationTermService;
        private readonly ICareerTermService _careerTermService;
        private readonly IVacantService _vacantService;
        public VacantController(
            ICareerService careerService,
            IApplicationTermService applicationTermService,
            ICareerTermService careerTermService,
            IVacantService vacantService) : base()
        {
            _careerService = careerService;
            _applicationTermService = applicationTermService;
            _careerTermService = careerTermService;
            _vacantService = vacantService;
        }

        /// <summary>
        /// Retorna las listas de procesos de admisión y escuelas profesionales en formato para elementos Select2
        /// </summary>
        /// <returns>Objeto con listas de procesos y escuelas</returns>
        [Route("getapplicationtermsandcareers")]
        public async Task<IActionResult> GetTerms()
        {
            var careers = (await _careerService.GetAll())
                .OrderByDescending(x => x.Name)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                })
                .ToList();

            var applicationterms = await _applicationTermService.GetTermsVacant();

            return Ok(new { applicationterms, careers });
        }
        /// <summary>
        /// Retorna la lista de vacantes por modalidad de admisión de una escuela específica
        /// </summary>
        /// <param name="applicationTermId">Id del proceso de admisión</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Objeto con las vacantes disponibles por modalidad</returns>
        [Route("getvacants/{applicationTermId}/{careerId}")]
        public async Task<IActionResult> GetVacantsByTermAndCareer(Guid applicationTermId, Guid careerId)
        {
            var careerTerm = await _careerTermService.GetCareerTermByCareerIdAndApplicationTermId(careerId, applicationTermId); 
            if (careerTerm == null)
            {
                return Ok();
            }
            var model =  await _vacantService.GetVacantsIncludeCareerAdmissionTerm(careerTerm);
            var vacants = model
                        .Select
                        (x => new VacantViewModel
                        {
                            AdmissionType = x.AdmissionType.Name,
                            Vacants = x.Number
                        }
                        ).ToList();

            return Ok(vacants);
        }
        /// <summary>
        /// Retorna la vista inicial del controlador de vacantes
        /// </summary>
        /// <returns>Index del controlador</returns>
        public async Task<IActionResult> Index()
        {
            var applicationTermId = await GetActiveApplicationTermId();

            if (!applicationTermId.HasValue)
            {
                return View("ErrorMessage", "No presenta un periodo de admisión activo");
            }

            var model = new IndexViewModel
            {
                ApplicationTermId = applicationTermId.Value,
                CareerId = await _careerService.GetGuidFirst()
            };
            return View(model);
        }
    }
}
