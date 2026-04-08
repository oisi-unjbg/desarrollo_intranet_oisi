using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ADMISSION.Areas.Postulant.Controllers
{
    [Area("Postulant")]
    [AllowAnonymous]
    [Route("progreso")]
    public class RegistrationProcessController : BaseController
    {
        private readonly IApplicationTermService _applicationTermService;
        public RegistrationProcessController(IApplicationTermService applicationTermService)
        {
            _applicationTermService = applicationTermService;
        }

        /// <summary>
        /// Obtiene la vista inicial del progreso del proceso de admission
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        //[HttpGet("get")]
        //public async Task<IActionResult> GetPostulantProgress(string dni)
        //{
        //    var result = await _postulantService.GetPostulantResultByDni(currentApplicationTermId.Id, dni);

        //    if (result == null) return BadRequest("No se encontró información del postulante.");

        //    return Ok(result);
        //}
        //[AllowAnonymous]
        //[HttpGet("/resultados-admision/postulante/{dni}")]
        //public async Task<IActionResult> PostulantResults(string dni)
        //{
        //    var currentApplicationTermId = await _applicationTermService.GetActiveTerm();

        //    var result = await _postulantService.GetPostulantResultByDni(currentApplicationTermId.Id, dni);

        //    if (result == null) return BadRequest("No se encontró información del postulante.");

        //    return Ok(result);
        //}
    }
}
