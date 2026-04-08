using AKDEMIC.CORE.Helpers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TUTORING.Controllers.Api
{
    [Route("api/periodos")]
    [Authorize]
    public class TermController : Controller
    {
        private readonly ITermService _termService;

        public TermController(ITermService termService)
        {
            _termService = termService;
        }

        /// <summary>
        /// Obtiene los periodo académicos con el periodo activo seleccionado
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetTerms()
        {
            var terms = await _termService.GetTermsSelect2ClientSide();
            var activeTerm = await _termService.GetActiveTerm();
            return Ok(new { items = terms, selected = activeTerm?.Id });
        }
    }
}
