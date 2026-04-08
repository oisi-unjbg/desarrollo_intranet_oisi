using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.COMPLAINTSBOOK.Controllers
{
    [Authorize]
    public class JsonController : BaseController
    {
        private readonly AkdemicContext _context;

        public JsonController(
            AkdemicContext context
            )
        {
            _context = context;
        }

        [AllowAnonymous]
        [HttpGet("get-campuses/select")]
        public async Task<IActionResult> GetCampusesSelect()
        {
            var result = await _context.Campuses
                .Select(x=> new
                {
                    Id = x.Id,
                    Text = x.Name
                })
                .ToListAsync();

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("get-tipo-reclamo/select")]
        public async Task<IActionResult> GetComplaintTypeSelect()
        {
            var result = await _context.ComplaintTypes
                .Select(x => new
                {
                    Id = x.Id,
                    Text = x.Name
                })
                .ToListAsync();

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("get-dependencias/select")]
        public async Task<IActionResult> GetDependenciesSelect()
        {
            var result = await _context.Dependencies
                .Select(x => new
                {
                    Id = x.Id,
                    Text = x.Name
                })
                .ToListAsync();

            return Ok(result);
        }
    }
}
