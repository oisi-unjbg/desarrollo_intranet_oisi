using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.InstitutionalActivityViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Controllers
{
    [Route("actividades")]
    [Area("Portal")]
    public class InstitutionalActivityController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IInstitutionalActivityService _institutionalActivityService;
        private readonly IInstitutionalActivityFilesService _institutionalActivityFilesService;

        public InstitutionalActivityController(IOptions<CloudStorageCredentials> storageCredentials,
            IInstitutionalActivityService institutionalActivityService,
            IInstitutionalActivityFilesService institutionalActivityFilesService) : base()
        {
            _storageCredentials = storageCredentials;
            _institutionalActivityFilesService = institutionalActivityFilesService;
            _institutionalActivityService = institutionalActivityService;
        }

        [HttpGet("{slug}")]
        public async Task<IActionResult> Activity(string slug)
        {
            var model =(await _institutionalActivityService.GetBySlug(slug))
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new ActivityViewModel
                {
                    Title = x.Title,
                    Content = x.Content,
                    Files = x.Files
                    .OrderByDescending(x=>x.CreatedAt)
                    .Select(f => new FileViewModel
                    {
                        IsLink = f.IsLink,
                        Id = f.Id,
                        FileName = f.FileName,
                        Url = f.Url
                    }).ToList()
                }).FirstOrDefault();

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpGet("descargar/{id}")]
        public async Task Download(Guid id)
        {
            var file = await _institutionalActivityFilesService.Get(id);

            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                var storageName = file.Url.Split('/').Last();

                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.INSTITUTIONAL_ACTIVITIES, storageName);

                // Download file
                var fileName = file.FileName + Path.GetExtension(storageName);

                var text = $"attachment;filename=\"{fileName}\"";

                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }

    }
}
