using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Controllers.Api
{
    [Route("api/pabellones")]
    [Authorize]
    public class BuildingController : Controller
    {
        private readonly IBuildingService _buildingService;

        public BuildingController(IBuildingService buildingService)
        {
            _buildingService = buildingService;
        }

        /// <summary>
        /// Obtiene los pabellones
        /// </summary>
        /// <param name="campusId">Identificador de la sede</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll(Guid? campusId = null)
        {
            var result = await _buildingService.GetBuildingsSelect2ClientSide(campusId);
            return Ok(new { items = result });
        }
    }
}
