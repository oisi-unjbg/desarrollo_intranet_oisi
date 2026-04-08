using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.InstitutionalAgenda;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.INSTITUTIONALAGENDA.Areas.Admin.ViewModels.MenuManagmentViewModels;
using AKDEMIC.INSTITUTIONALAGENDA.Models;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.INSTITUTIONALAGENDA.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INSTITUTIONAL_AGENDA_ADMIN)]
    [Area("Admin")]
    [Route("admin/gestion-de-menu")]
    public class MenuManagmentController : Controller
    {
        private readonly AkdemicContext _context;
        private readonly ICloudStorageService _cloudStorageService;

        public MenuManagmentController(AkdemicContext context, ICloudStorageService cloudStorageService)
        {
            _context = context;
            _cloudStorageService = cloudStorageService;
        }

        [HttpGet]
        public IActionResult Index() => RedirectToAction("Index", "Home", new { Area = "Admin" });

        [HttpGet("{menu}")]
        public async Task<IActionResult> Index(string menu)
        {
            if (string.IsNullOrEmpty(menu))
            {
                return RedirectToAction("Index", "Home", new { Area = "Admin" });
            }

            if (!await _context.MenuOptions.AnyAsync(x => x.ValidUrl == menu && x.ToShow))
            {
                return RedirectToAction("Index", "Home", new { Area = "Admin" });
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

        [HttpGet("{menu}/nuevo")]
        public async Task<IActionResult> NewEvent(string menu)
        {
            if (string.IsNullOrEmpty(menu))
            {
                return RedirectToAction("Index", "Home", new { Area = "Admin" });
            }

            if (!await _context.MenuOptions.AnyAsync(x => x.ValidUrl == menu && x.ToShow))
            {
                return RedirectToAction("Index", "Home", new { Area = "Admin" });
            }

            MenuOption selectedMenu = await _context.MenuOptions.FirstOrDefaultAsync(x => x.ValidUrl == menu);
            ViewData["MenuName"] = selectedMenu.Name;
            ViewData["MenuUrl"] = selectedMenu.ValidUrl;
            return View();
        }

        [HttpPost("{menu}/nuevo")]
        public async Task<IActionResult> NewEvent(string menu, NewEventViewModel model)
        {


            if (string.IsNullOrEmpty(menu))
            {
                return RedirectToAction("Index", "Home", new { Area = "Admin" });
            }
            if (!await _context.MenuOptions.AnyAsync(x => x.ValidUrl == menu && x.ToShow))
            {
                return RedirectToAction("Index", "Home", new { Area = "Admin" });
            }
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            string[] validExtensions = new string[] { ".jpg", ".jpeg", ".png" };
            string extension = Path.GetExtension(model.Pic.FileName).ToLower();
            if (!validExtensions.Contains(extension))
            {
                return BadRequest("Formato de archivo no permitido.");
            }
            string filename = $"{Guid.NewGuid().ToString()}{extension}";
            string url = await _cloudStorageService.UploadFile(model.Pic.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.INSTITUTIONAL_AGENDA, filename);



            if (DateTime.Parse(model.EndDate) <= DateTime.Parse(model.StartDate))
                return BadRequest("La fecha de fin debe ser mayor a la fecha de inicio");
            else if (DateTime.Parse(model.EndDate) == DateTime.Parse(model.StartDate))
            {
                if (DateTime.Parse(model.EndTime) <= DateTime.Parse(model.StartTime))
                    return BadRequest("La hora de fin debe ser mayor a la hora de inicio");
            }

            if (model.Type == ConstantHelpers.Agenda.AgendaEvent.Type.Event)
            {
                if (DateTime.Parse(model.InscriptionEndDate) <= DateTime.Parse(model.InscriptionStartDate))
                    return BadRequest("La fecha de fin debe ser mayor a la fecha de inicio");
                else if (DateTime.Parse(model.InscriptionEndDate) == DateTime.Parse(model.InscriptionStartDate))
                {
                    if (DateTime.Parse(model.InscriptionEndTime) <= DateTime.Parse(model.InscriptionStartTime))
                        return BadRequest("La hora de fin debe ser mayor a la hora de inicio");
                }
            }

            MenuOption selectedMenu = await _context.MenuOptions.FirstOrDefaultAsync(x => x.ValidUrl == menu);

            AgendaEvent _event = new AgendaEvent
            {
                Cost = 0,
                Pic = url,
                Type = model.Type,
                Name = model.Name,
                IsFree = ConstantHelpers.Agenda.AgendaEvent.Type.Informative == model.Type? true : model.IsFree,
                MenuOptionId = selectedMenu.Id,
                Description = model.Description,
                EndDate = ConvertHelpers.DatetimepickerToUtcDateTime($"{model.EndDate} {model.EndTime}"),
                StartDate = ConvertHelpers.DatetimepickerToUtcDateTime($"{model.StartDate} {model.StartTime}")
            };

            if (_event.Type == ConstantHelpers.Agenda.AgendaEvent.Type.Event)
            {
                _event.Place = model.Place;
                _event.Exhibitor = model.Exhibitor;
                _event.Organizer = model.Organizer;
                _event.DirectedTo = model.DirectedTo;
                _event.InfoContact = model.InfoContact;
                _event.Requiremetes = model.Requiremetes;
                _event.InscriptionEndDate = ConvertHelpers.DatetimepickerToUtcDateTime($"{model.InscriptionEndDate} {model.InscriptionEndTime}");
                _event.InscriptionStartDate = ConvertHelpers.DatetimepickerToUtcDateTime($"{model.InscriptionStartDate} {model.InscriptionStartTime}");

                if (!_event.IsFree)
                {
                    _event.Cost = model.Cost.Value;
                }
            }

            await _context.AgendaEvents.AddAsync(_event);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("{menu}/editar/{id}")]
        public async Task<IActionResult> EditEvent(string menu, Guid id)
        {
            if (string.IsNullOrEmpty(menu))
            {
                return RedirectToAction("Index", "Home", new { Area = "Admin" });
            }

            if (!await _context.MenuOptions.AnyAsync(x => x.ValidUrl == menu && x.ToShow))
            {
                return RedirectToAction("Index", "Home", new { Area = "Admin" });
            }

            MenuOption selectedMenu = await _context.MenuOptions.FirstOrDefaultAsync(x => x.ValidUrl == menu);

            ViewData["MenuName"] = selectedMenu.Name;
            ViewData["MenuUrl"] = selectedMenu.ValidUrl;

            EditEventViewModel model = await _context.AgendaEvents.Where(x => x.Id == id).Select(x => new EditEventViewModel
            {
                Id = x.Id,
                Cost = x.Type == ConstantHelpers.Agenda.AgendaEvent.Type.Informative ? 0 : x.Cost,
                PicUrl = x.Pic,
                Type = x.Type,
                Name = x.Name,
                IsFree = x.Type == ConstantHelpers.Agenda.AgendaEvent.Type.Informative ? true : x.IsFree,
                Description = x.Description,
                EndDate = x.EndDate.ToLocalDateFormat(),
                StartDate = x.StartDate.ToLocalDateFormat(),
                StartTime = x.StartDate.ToLocalTimeFormat(),
                EndTime = x.EndDate.ToLocalTimeFormat(),
                Place = x.Type == ConstantHelpers.Agenda.AgendaEvent.Type.Informative ? "" : x.Place,
                Exhibitor = x.Type == ConstantHelpers.Agenda.AgendaEvent.Type.Informative ? "" : x.Exhibitor,
                Organizer = x.Type == ConstantHelpers.Agenda.AgendaEvent.Type.Informative ? "" : x.Organizer,
                DirectedTo = x.Type == ConstantHelpers.Agenda.AgendaEvent.Type.Informative ? "" : x.DirectedTo,
                InfoContact = x.Type == ConstantHelpers.Agenda.AgendaEvent.Type.Informative ? "" : x.InfoContact,
                Requiremetes = x.Type == ConstantHelpers.Agenda.AgendaEvent.Type.Informative ? "" : x.Requiremetes,
                InscriptionEndDate = x.Type == ConstantHelpers.Agenda.AgendaEvent.Type.Informative ? "" : x.InscriptionEndDate.ToLocalDateFormat(),
                InscriptionStartDate = x.Type == ConstantHelpers.Agenda.AgendaEvent.Type.Informative ? "" : x.InscriptionStartDate.ToLocalDateFormat(),
                InscriptionEndTime = x.Type == ConstantHelpers.Agenda.AgendaEvent.Type.Informative ? "" : x.InscriptionEndDate.ToLocalTimeFormat(),
                InscriptionStartTime = x.Type == ConstantHelpers.Agenda.AgendaEvent.Type.Informative ? "" : x.InscriptionStartDate.ToLocalTimeFormat(),
            }).FirstOrDefaultAsync();
            return View(model);
        }

        [HttpPost("{menu}/editar/{id}")]
        public async Task<IActionResult> EditEvent(string menu, EditEventViewModel model)
        {
            if (string.IsNullOrEmpty(menu))
            {
                return RedirectToAction("Index", "Home", new { Area = "Admin" });
            }

            if (!await _context.MenuOptions.AnyAsync(x => x.ValidUrl == menu && x.ToShow))
            {
                return RedirectToAction("Index", "Home", new { Area = "Admin" });
            }

            //if (!ModelState.IsValid)
            //{
            //    return BadRequest();
            //}




            AgendaEvent _event = await _context.AgendaEvents.FindAsync(model.Id);

            if (_event is null)
            {
                return BadRequest("No existe el evento.");
            }

            if (DateTime.Parse(model.EndDate) <= DateTime.Parse(model.StartDate))
                return BadRequest("La fecha de fin debe ser mayor a la fecha de inicio");
            else if (DateTime.Parse(model.EndDate) == DateTime.Parse(model.StartDate))
            {
                if (DateTime.Parse(model.EndTime) <= DateTime.Parse(model.StartTime))
                    return BadRequest("La hora de fin debe ser mayor a la hora de inicio");
            }

            _event.Cost = 0;
            _event.Type = model.Type;
            _event.Name = model.Name;
            _event.IsFree = model.IsFree;
            _event.Description = model.Description;
            _event.EndDate = ConvertHelpers.DatetimepickerToUtcDateTime($"{model.EndDate} {model.EndTime}");
            _event.StartDate = ConvertHelpers.DatetimepickerToUtcDateTime($"{model.StartDate} {model.StartTime}");

            if (model.Type == ConstantHelpers.Agenda.AgendaEvent.Type.Event)
            {
                if (DateTime.Parse(model.InscriptionEndDate) <= DateTime.Parse(model.InscriptionStartDate))
                    return BadRequest("La fecha de fin debe ser mayor a la fecha de inicio");
                else if (DateTime.Parse(model.InscriptionEndDate) == DateTime.Parse(model.InscriptionStartDate))
                {
                    if (DateTime.Parse(model.InscriptionEndTime) <= DateTime.Parse(model.InscriptionStartTime))
                        return BadRequest("La hora de fin debe ser mayor a la hora de inicio");
                }
            }

            if (model.Type == ConstantHelpers.Agenda.AgendaEvent.Type.Informative)
            {
                _event.Place = "";
                _event.Exhibitor = "";
                _event.Organizer = "";
                _event.DirectedTo = "";
                _event.InfoContact = "";
                _event.Requiremetes = "";
                _event.InscriptionEndDate = new DateTime();
                _event.InscriptionStartDate = new DateTime();
            }
            else {
                _event.Cost = model.Cost;
                _event.Place = model.Place;
                _event.Exhibitor = model.Exhibitor;
                _event.Organizer = model.Organizer;
                _event.DirectedTo = model.DirectedTo;
                _event.InfoContact = model.InfoContact;
                _event.Requiremetes = model.Requiremetes;
                _event.InscriptionEndDate = ConvertHelpers.DatetimepickerToUtcDateTime($"{model.InscriptionEndDate} {model.InscriptionEndTime}");
                _event.InscriptionStartDate = ConvertHelpers.DatetimepickerToUtcDateTime($"{model.InscriptionStartDate} {model.InscriptionStartTime}");
            }

            if (model.Pic != null)
            {
                string[] validExtensions = new string[] { ".jpg", ".jpeg", ".png" };
                string extension = Path.GetExtension(model.Pic.FileName).ToLower();
                if (!validExtensions.Contains(extension))
                {
                    return BadRequest("Formato de archivo no permitido.");
                }

                string filename = $"{Guid.NewGuid().ToString()}{extension}";
                string url = await _cloudStorageService.UploadFile(model.Pic.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.INSTITUTIONAL_AGENDA, filename);
                _event.Pic = url;
            }

            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpPost("{menu}/eliminar")]
        public async Task<IActionResult> DeleteEvent(Guid id)
        {
            AgendaEvent _event = await _context.AgendaEvents.FindAsync(id);
            _context.AgendaEvents.Remove(_event);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
