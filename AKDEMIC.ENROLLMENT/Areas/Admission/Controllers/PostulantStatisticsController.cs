using AKDEMIC.ENROLLMENT.Areas.Admission.Models.PostulantStatisticsViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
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
    [Route("admision/estadistico-postulantes")]
    public class PostulantStatisticsController : BaseController
    {
        private readonly ICareerService _careerService;
        private readonly IPostulantService _postulantService;
        private readonly IAdmissionTypeService _admissionTypeService;
        public PostulantStatisticsController(
            ICareerService careerService,
            ITermService termService,
            IPostulantService postulantService,
            IAdmissionTypeService admissionTypeService) : base( termService)
        {
            _careerService = careerService;
            _postulantService = postulantService;
            _admissionTypeService = admissionTypeService;
        }
        /// <summary>
        /// Obtiene las listas de periodos académicos y escuelas profesionales en formato para elementos Select2
        /// </summary>
        /// <returns>Objeto con lista de escuelas y periodos</returns>
        [Route("getfilters")]
        public async Task<IActionResult> GetFilters()
        {
            var careers = (await _careerService.GetAll())
                .OrderByDescending(x => x.Name)
                 .Select(x => new
                 {
                     id = x.Id,
                     text = x.Name
                 })
                 .ToList();

            var terms = (await _termService.GetAll())
                .OrderByDescending(x => x.Name)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                })
                .ToList();
            return Ok(new { careers, terms });
        }
        /// <summary>
        /// Retorna la lista de modalidades de admisión con la cantidad de postulantes inscritos en cada una
        /// </summary>
        /// <param name="TermId">Id del periodo académico</param>
        /// <param name="CareerId">Id de la escuela</param>
        /// <returns>Objeto con la lista de modalidades</returns>
        [HttpPost("getpostulants/{TermId}/{CareerId}")]
        public async Task<IActionResult> GetPostulants(Guid TermId, Guid CareerId)
        {
            var career = await _careerService.Get(CareerId);
            var term = await _termService.Get(TermId);

            var postulants = await _postulantService.GetPostulantIncludeApplication(term, career.Id);


            var result = (await _admissionTypeService.GetAllAdmissionTypes())
            .Select(x => new CareerTermViewModel
            {
                AdmissionType = x.Name,
                Postulants = postulants.Count(y => y.AdmissionType.Id == x.Id)

            }).ToList();
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista completa de postulantes inscritos en una escuela en un periodo académico
        /// </summary>
        /// <param name="TermId">Id del periodo académico</param>
        /// <param name="CareerId">Id de la escuela</param>
        /// <returns>Lista de postulantes inscritos</returns>
        [HttpPost("getpostulantsdetail/{TermId}/{CareerId}")]
        public async Task<IActionResult> GetPostulantsDetail(Guid TermId, Guid CareerId)
        {

            var career = await _careerService.Get(CareerId);
            var term = await _termService.Get(TermId);

            var model = await _postulantService.GetPostulantsDetail(term.Id, career.Id);
            var postulants = model
                           .Select(x => new PostulantDetailViewModel
                           {
                               Name = x.Name,
                               PaternalSurname = x.PaternalSurname,
                               MaternalSurname = x.MaternalSurname,
                               AdmissionType = x.AdmissionType.Name,
                               Dni = x.Document,
                               Career = x.Career.Name
                           })
                           .ToList();

            return Ok(postulants);
        }

        /// <summary>
        /// Retorna la vista inicial del reporte estadístico de postulantes
        /// </summary>
        /// <returns>Index del controladdor</returns>
        public async Task<IActionResult> Index()
        {
            var termId = await GetActiveTermId();

            if (!termId.HasValue)
            {
                ErrorToastMessage("No presenta un periodo académico activo");
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            var model = new FiltersViewModel
            {
                TermId = termId.Value,
                CareerId = await _careerService.GetGuidFirst()
            };

            return View(model);
        }
    }
}
