using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Controllers.Api
{
    [Route("api/aulas")]
    [Authorize]
    public class ClassroomController : Controller
    {
        private readonly IClassroomService _classroomService;
        private readonly ISelect2Service _select2Service;

        public ClassroomController(IClassroomService classroomService, ISelect2Service select2Service)
        {
            _classroomService = classroomService;
            _select2Service = select2Service;
        }

        /// <summary>
        /// Obtiene las aulas por pabellon
        /// </summary>
        /// <param name="buildingId">Identificador del pabellon</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll(Guid? buildingId = null)
        {

            var result = await _classroomService.GetClassroomsSelect2ClientSide(buildingId);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene una lista de las aulas por pabellon
        /// </summary>
        /// <param name="buildingId">Identificador del pabellon</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get/v2")]
        public async Task<IActionResult> GetAllV2(Guid? buildingId = null)
        {
            var parameters = _select2Service.GetRequestParameters();
            var result = await _classroomService.GetClassroomSelect2(parameters, parameters.SearchTerm, buildingId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene las aulas por sede y filtros
        /// </summary>
        /// <param name="buildingId">Identificador del pabellon</param>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="page">Pagina</param>
        /// <param name="type">Tipo de solicitud</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("get/campus-aulas")]
        public async Task<IActionResult> GetClassroom(Guid buildingId, string search,int page, string type)
        {
            var data = await _classroomService.GetClassroomByBuilding(
                new Select2Structs.RequestParameters
                {
                    CurrentPage = page,
                    Query = search,
                    SearchTerm = search,
                    RequestType = type
                },
                buildingId,
                x => new Select2Structs.Result
                {
                    Id = x.Id,
                    Text = x.Description,
                    Disabled = false
                },
                null,
                search);

            var result = data.Results.Select(x => new
            {
                id = x.Id,
                text = x.Text
            }).ToList();

            return Ok(new { items = result });
            
        }
    }
}
