using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.INDICATORS.Controllers;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INDICATORS.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    [Route("admin/periodos")]
    public class TermController : BaseController
    {
        public TermController(AkdemicContext _context,
                                    UserManager<ApplicationUser> _userManager) : base(_context, _userManager)
        { }

        [HttpGet("periodos/get")]
        public async Task<IActionResult> GetTerms()
        {
            var result = await _context.Terms.ToListAsync();

            var active = result.FirstOrDefault(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);

            return Ok(new
            {
                items = result.OrderBy(x => x.Name).Select(x => new
                {
                    id = x.Id,
                    text = x.Name
                }),
                selected = (active?.Id.ToString())
            });
        }
    }
}