using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.INSTITUTIONALWELFARE.Models;
using Microsoft.AspNetCore.Authorization;
using System.IO;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Options;
using Microsoft.Extensions.Options;

namespace AKDEMIC.INSTITUTIONALWELFARE.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public HomeController(
            IOptions<CloudStorageCredentials> storageCredentials
            )
        {
            _storageCredentials = storageCredentials;
        }
        /// <summary>
        /// Obtiene la vista de Home innicial
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        /// <summary>
        /// Descarga las imagenes archivos segun el path indicado
        /// </summary>
        /// <param name="path">Path donde se encuentra el archivo a descargar</param>
        /// <returns>Retorna el archivo</returns>
        [AllowAnonymous]
        [HttpGet("imagenes/{*path}")]
        public async Task DownloadImgService(string path)
        {
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                await storage.TryDownload(mem, "", path);

                // Download file
                var fileName = Path.GetFileName(path);
                var text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }

        /// <summary>
        /// Descarga las imagenes archivos segun el path indicado
        /// </summary>
        /// <param name="path">Path donde se encuentra el archivo a descargar</param>
        /// <returns>Retorna el archivo</returns>
        [AllowAnonymous]
        [HttpGet("archivos/{*path}")]
        public async Task DownloadFileService(string path)
        {
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                await storage.TryDownload(mem, "", path);

                // Download file
                var fileName = Path.GetFileName(path);
                var text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }
    }
}
