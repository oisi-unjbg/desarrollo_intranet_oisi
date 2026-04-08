using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Controllers.Api
{
    [Route("api/problemas")]
    [Authorize]
    public class TutoringProblemController : Controller
    {
        private ITutoringProblemService _tutoringProblemService;

        public TutoringProblemController(ITutoringProblemService tutoringProblemService)
        {
            _tutoringProblemService = tutoringProblemService;
        }

        /// <summary>
        /// Obtiene una lista de problemas de tutoría
        /// </summary>
        /// <param name="category">Indicador de la categoría del problema</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll(byte? category = null)
        {
            var data = category.HasValue
                ? await _tutoringProblemService.GetAllByCategory(category.Value)
                : await _tutoringProblemService.GetAll();
            var result = data.Select(x => new
            {
                id = x.Id,
                text = x.Description
            }).ToList();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene la información del problema de tutoria
        /// </summary>
        /// <param name="id">Identificador del problema de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> Get(Guid id)
        {
            var data = await _tutoringProblemService.Get(id);
            return Ok(data);
        }
    }
}
