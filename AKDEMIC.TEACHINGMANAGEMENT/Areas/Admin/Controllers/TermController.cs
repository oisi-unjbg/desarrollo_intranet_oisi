using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    [Route("admin/periodos")]
    public class TermController : BaseController
    {
        /// <summary>
        /// Obtiene el listado de periodos para ser usado en select
        /// </summary>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("periodos/get")]
        public async Task<IActionResult> GetTerms()
        {
            var result = await _termService.GetAll();
            var active = GetActiveTerm();

            return Ok(new { items = result.OrderBy(x => x.Name).Select(x => new
            {
                id = x.Id,
                text = x.Name
            }), selected = (active?.Id.ToString()) });
        }
    }
}
