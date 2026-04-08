using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Helpers;
using AKDEMIC.TRANSPARENCYPORTAL.Models;
using AKDEMIC.TRANSPARENCYPORTAL.ViewModels.HomeViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.TRANSPARENCYPORTAL.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ITransparencyPortalGeneralService _transparencyPortalGeneralService;
        private readonly ITransparencyPortalGeneralFileService _transparencyPortalGeneralFileService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public HomeController(
            IOptions<CloudStorageCredentials> storageCredentials,
            ITransparencyPortalGeneralService transparencyPortalGeneralService,
            ITransparencyPortalGeneralFileService transparencyPortalGeneralFileService
            )
        {
            _storageCredentials = storageCredentials;
            _transparencyPortalGeneralService = transparencyPortalGeneralService;
            _transparencyPortalGeneralFileService = transparencyPortalGeneralFileService;
        }
        public async Task<IActionResult> Index()
        {
            var remunerationLink = await _transparencyPortalGeneralService.GetFirstByType(ConstantHelpers.TRANSPARENCYPORTALGENERAL.REMUNERATIONS_AND_BONUSES);
            var paymentLink = await _transparencyPortalGeneralService.GetFirstByType(ConstantHelpers.TRANSPARENCYPORTALGENERAL.PAYMENT_RELATION);
            var remunerationFiles = await _transparencyPortalGeneralFileService.GetAll(remunerationLink.Id);

            var model = new IndexViewModel
            {
                PaymentRelationLink = paymentLink.Title,
                RemunerationLink = remunerationFiles.Any() ? $"/imagenes/{remunerationFiles.Select(x=>x.Path).FirstOrDefault()}" : remunerationLink.Title
            };

            return View(model);
        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [AllowAnonymous]
        [HttpGet("documentos/{*path}")]
        public async Task DownloadDocument(string path)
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

        [AllowAnonymous]
        [HttpGet("imagenes/{*path}")]
        public async Task DownloadImage(string path)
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
