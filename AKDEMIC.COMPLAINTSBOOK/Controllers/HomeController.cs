using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;

namespace AKDEMIC.COMPLAINTSBOOK.Controllers
{
    [Authorize]
    [Route("inicio")]
    public class HomeController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public HomeController(
            IOptions<CloudStorageCredentials> storageCredentials
            )
        {
            _storageCredentials = storageCredentials;
        }

        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Vista general de errores del sistema
        /// </summary>
        /// <param name="code">Código de error</param>
        /// <returns>Vista de errores</returns>
        [AllowAnonymous]
        [Route("/error/{code}")]
        public IActionResult Error(int code)
        {
            // Get the details of the exception that occurred
            var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

            if (exceptionFeature != null)
            {
                // Get which route the exception occurred at
                var routeWhereExceptionOccurred = exceptionFeature.Path;

                // Get the exception that occurred
                var exceptionThatOccurred = exceptionFeature.Error;

                // TODO: Do something with the exception
                // Log it with Serilog?
                // Send an e-mail, text, fax, or carrier pidgeon?  Maybe all of the above?
                // Whatever you do, be careful to catch any exceptions, otherwise you'll end up with a blank page and throwing a 500
            }

            // Valida si el request fue Ajax
            if (HttpContext.Request.Headers["x-requested-with"] == "XMLHttpRequest") return new ObjectResult(ConvertHelpers.ErrorCodeToText(code));

            return View();
        }

        [HttpGet("/descargar/{*path}")]
        public async Task DownloadFile(string path)
        {
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.INTRANET_FILES, path);

                // Download file
                string fileName = Path.GetFileName(path);
                string text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }
    }
}
