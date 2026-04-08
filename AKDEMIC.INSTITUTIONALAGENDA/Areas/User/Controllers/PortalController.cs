using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.InstitutionalAgenda;
using AKDEMIC.INSTITUTIONALAGENDA.Areas.User.ViewModels.PortalViewModels;
using AKDEMIC.INSTITUTIONALAGENDA.Models;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INSTITUTIONALAGENDA.Areas.User.Controllers
{
    [Area("User")]
    [Route("portal")]
    public class PortalController : Controller
    {
        private readonly AkdemicContext _context;

        public PortalController(AkdemicContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index() => RedirectToAction("Index", "Home", new { Area = "User" });

        [HttpGet("{menu}")]
        public async Task<IActionResult> Index(string menu)
        {
            if (string.IsNullOrEmpty(menu))
            {
                return RedirectToAction("Index", "Home", new { Area = "User" });
            }

            if (!await _context.MenuOptions.AnyAsync(x => x.ValidUrl == menu && x.ToShow))
            {
                return RedirectToAction("Index", "Home", new { Area = "User" });
            }

            MenuOption selectedMenu = await _context.MenuOptions.FirstOrDefaultAsync(x => x.ValidUrl == menu);

            ViewData["MenuName"] = selectedMenu.Name;
            ViewData["MenuUrl"] = selectedMenu.ValidUrl;

            return View();
        }

        [HttpGet("{menu}/get")]
        public async Task<IActionResult> EventsList(string menu, int? page)
        {
            int pageNumber = page ?? 1;
            int pageSize = 5;

            MenuOption selectedMenu = await _context.MenuOptions.FirstOrDefaultAsync(x => x.ValidUrl == menu);
            ViewData["MenuName"] = selectedMenu.Name;
            ViewData["MenuUrl"] = selectedMenu.ValidUrl;

            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("es-ES");

            if (string.IsNullOrEmpty(menu))
            {
                return BadRequest();
            }

            if (!await _context.MenuOptions.AnyAsync(x => x.ValidUrl == menu && x.ToShow))
            {
                return BadRequest();
            }

            IQueryable<AgendaEvent> query = _context.AgendaEvents.Where(x => x.MenuOption.ValidUrl == menu);

            return PartialView(await PaginatedList<AgendaEvent>.CreateAsync(query.AsNoTracking(), pageNumber, pageSize));
        }

        [HttpGet("{menu}/detalle/{id}")]
        public async Task<IActionResult> EventDetail(string menu, Guid id)
        {
            if (string.IsNullOrEmpty(menu))
            {
                return RedirectToAction("Index", "Home", new { Area = "User" });
            }

            if (!await _context.MenuOptions.AnyAsync(x => x.ValidUrl == menu && x.ToShow))
            {
                return RedirectToAction("Index", "Home", new { Area = "User" });
            }

            MenuOption selectedMenu = await _context.MenuOptions.FirstOrDefaultAsync(x => x.ValidUrl == menu);

            ViewData["MenuName"] = selectedMenu.Name;
            ViewData["MenuUrl"] = selectedMenu.ValidUrl;

            AgendaEvent _event = await _context.AgendaEvents.FindAsync(id);

            return View(_event);
        }

        [HttpPost("{menu}/inscripcion")]
        public async Task<IActionResult> RegisterOnEvent(RegisterOnEventViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            Inscription inscription = new Inscription
            {
                DocumentOfIdentification = model.DocumentOfIdentification,
                Email = model.Email,
                Names = model.Names,
                PhoneNumber = model.PhoneNumber,
                Surnames = model.SurNames,
                AgendaEventId = model.EventId
            };

            await _context.Inscriptions.AddAsync(inscription);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}