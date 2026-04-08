using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.InstitutionalAgenda;
using AKDEMIC.INSTITUTIONALAGENDA.Models;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Microsoft.Extensions.Options;

namespace AKDEMIC.INSTITUTIONALAGENDA.Areas.User.Controllers
{
    [Area("User")]
    [Route("/")]
    public class HomeController : Controller
    {
        private readonly AkdemicContext _context;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public HomeController(AkdemicContext context, IOptions<CloudStorageCredentials> storageCredentials)
        {
            _context = context;
            _storageCredentials = storageCredentials;
        }

        public ActionResult Index() => View();

        [HttpGet("calendario")]
        public async Task<IActionResult> GetCalendar(int? mes = null, int? anio = null)
        {
            DateTime currentTime = !mes.HasValue && !anio.HasValue ? DateTime.UtcNow : new DateTime(anio.Value, mes.Value, 1);

            var _events = await _context.AgendaEvents
                .Where(x => x.StartDate.Year == currentTime.Year && x.StartDate.Month == currentTime.Month)
                .ToArrayAsync();

            var groups = _events
                .GroupBy(x => x.StartDate.Day)
                .Select(x => new Tuple<int, int>(x.Count(), x.First().StartDate.ToDefaultTimeZone().Day))
                .ToList();

            Tuple<int, int, List<Tuple<int, int>>> output = new Tuple<int, int, List<Tuple<int, int>>>(currentTime.Year, currentTime.Month, groups);

            return PartialView(output);
        }

        [HttpGet("lista-de-eventos")]
        public async Task<IActionResult> EventsList(int dia, int mes, int anio, int? page)
        {
            int pageNumber = page ?? 1;
            int pageSize = 5;

            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("es-ES");

            //IIncludableQueryable<AgendaEvent, MenuOption> query = _context.AgendaEvents
            //    .Where(x => x.StartDate.ToDefaultTimeZone().Year == anio &&
            //    x.StartDate.ToDefaultTimeZone().Month == mes && x.StartDate.ToDefaultTimeZone().Day == dia)
            //    .Include(x => x.MenuOption);

            IIncludableQueryable<AgendaEvent, MenuOption> query = _context.AgendaEvents
                .Where(x => x.StartDate.Year == anio &&
                x.StartDate.Month == mes && x.StartDate.Day == dia)
                .Include(x => x.MenuOption);

            return PartialView(await PaginatedList<AgendaEvent>.CreateAsync(query.AsNoTracking(), pageNumber, pageSize));
        }

        [HttpGet("filtro-de-eventos")]
        public async Task<IActionResult> EventsListByName(string keyname, int? page)
        {
            int pageNumber = page ?? 1;
            int pageSize = 5;

            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("es-ES");

            IIncludableQueryable<AgendaEvent, MenuOption> query = _context.AgendaEvents
                .Where(x => x.Name.Trim().ToLower().Contains(keyname.Trim().ToLower()) || x.Description.Trim().ToLower().Contains(keyname.Trim().ToLower()))
                .Include(x => x.MenuOption);

            return PartialView("EventsList", await PaginatedList<AgendaEvent>.CreateAsync(query.AsNoTracking(), pageNumber, pageSize));
        }


        [AllowAnonymous]
        [HttpGet("imagenes/{*path}")]
        public async Task DownloadImage(string path)
        {
            using (MemoryStream mem = new MemoryStream())
            {
                CloudStorageService storage = new CloudStorageService(_storageCredentials);

                await storage.TryDownload(mem, "", path);

                string fileName = Path.GetFileName(path);
                string text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                mem.CopyTo(HttpContext.Response.Body);
            }
        }
    }
}