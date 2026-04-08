using AKDEMIC.CORE.Helpers;
using AKDEMIC.INSTITUTIONALAGENDA.Areas.Admin.ViewModels.HomeViewModels;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALAGENDA.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INSTITUTIONAL_AGENDA_ADMIN)]
    [Area("Admin")]
    [Route("admin")]
    public class HomeController : Controller
    {
        private readonly AkdemicContext _context;

        public HomeController(AkdemicContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("obtener-menu")]
        public async Task<IActionResult> GetMenu()
        {
            return Ok(await _context.MenuOptions.Select(x => new { x.Id, x.Name, x.ValidUrl, x.ToShow }).ToListAsync());
        }

        [HttpPost("actualizar-menu")]
        public async Task<IActionResult> UpdateMenu(EditMenuViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();

            if (model != null)
            {
                for (int i = 0; i < model.Items.Count; i++)
                {
                    var _menu = await _context.MenuOptions.FindAsync(model.Items[i].Id);
                    _menu.Name = model.Items[i].Name;
                    _menu.ValidUrl = BuildLink(model.Items[i].Name);
                    _menu.ToShow = model.Items[i].ToShow;
                }
            }

            await _context.SaveChangesAsync();
            return Ok();
        }

        private string BuildLink(string name)
        {
            var normalized = name.Normalize(System.Text.NormalizationForm.FormD);
            var reg = new Regex("[^a-zA-Z0-9 ]");
            var noaccents = reg.Replace(normalized, "");
            noaccents = noaccents.Replace(" ", "-").ToLower();
            return noaccents;
        }
    }
}