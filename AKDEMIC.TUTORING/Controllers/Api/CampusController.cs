using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Controllers.Api
{
    [Route("api/sedes")]
    [Authorize]
    public class CampusController : Controller
    {
        private readonly ICampusService _campusService;

        public CampusController(ICampusService campusService)
        {
            _campusService = campusService;
        }

        /// <summary>
        /// Obtiene una lista de las sedes
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _campusService.GetAllAsSelect2ClientSide();
            return Ok(new { items = result });
        }
    }
}
