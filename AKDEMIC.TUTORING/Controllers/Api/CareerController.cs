using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.ViewModels.ProfileViewModels
{
    [Route("api/carreras")]
    [Authorize]
    public class CareerController : Controller
    {
        private readonly ICareerService _careerService;
        private readonly IAcademicDepartmentService _academicDepartmentService;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public CareerController(ICareerService careerService, SignInManager<ApplicationUser> signInManager,
            IAcademicDepartmentService academicDepartmentService)
        {
            _careerService = careerService;
            _signInManager = signInManager;
            _academicDepartmentService = academicDepartmentService;
        }

        /// <summary>
        /// Obtiene una lista de las escuelas profesionales
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _careerService.GetAllAsSelect2ClientSide();
            return Ok(new { items = result });
        }

        [HttpGet("v2/get")]
        public async Task<IActionResult> GetV2All(string q)
        {
            var result = await _careerService.GetTutoringCareersJson(q, User);
            return Ok(new { items = result });
        }
        /// <summary>
        /// Obtiene una lista de las escuelas profesionales según filtro
        /// </summary>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [AllowAnonymous]
        [HttpGet("get3")]
        public async Task<IActionResult> GetCareers(string q)
        {
            if (_signInManager.IsSignedIn(User))
            {
                return Ok(new { items = await _careerService.GetCareersJson(q, User) });
            }
            else
            {
                return Ok(new { items = await _careerService.GetCareersJson(q) });
            }
        }
        /// <summary>
        /// Obtiene una lista de escuelas profesionales por facultad
        /// </summary>
        /// <param name="facultyId">Identificador de facultad</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("get/{facultyId}")]
        public async Task<IActionResult> GetAllByFaculty(Guid? facultyId = null)
        {
            var result = await _careerService.GetAllAsSelect2ClientSide(facultyId);
            return Ok(new { items = result });
        }
    }
}
