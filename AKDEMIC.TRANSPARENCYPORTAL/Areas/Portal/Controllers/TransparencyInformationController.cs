using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.TransparencyInformationViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using AKDEMIC.CORE.Options;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Controllers
{
    [Route("transparencia")]
    [Area("Portal")]
    public class TransparencyInformationController : BaseController
    {
        private readonly ITransparencyPublicInformationService _transparencyPublicInformationService;
        private readonly ITransparencyPublicInformationFilesService _transparencyPublicInformationFilesService;
        private readonly ITransparencyResearchProjectService _transparencyResearchProjectService;
        private readonly ITransparencyResearchProjectFilesService _transparencyResearchProjectFilesService;

        public TransparencyInformationController(
            IOptions<CloudStorageCredentials> storageCredentials,
            ITransparencyPublicInformationService transparencyPublicInformationService,
            ITransparencyPublicInformationFilesService transparencyPublicInformationFilesService,
            ITransparencyResearchProjectService transparencyResearchProjectService,
            ITransparencyResearchProjectFilesService transparencyResearchProjectFilesService
        ) :base(storageCredentials)
        {
            _transparencyPublicInformationService = transparencyPublicInformationService;
            _transparencyPublicInformationFilesService = transparencyPublicInformationFilesService;
            _transparencyResearchProjectService = transparencyResearchProjectService;
            _transparencyResearchProjectFilesService = transparencyResearchProjectFilesService;
        }

        [HttpGet("informacion-publica/{slug}")]
        public async Task<IActionResult> PublicInformation(string slug)
        {
            var model = (await _transparencyPublicInformationService.GetBySlug(slug))
                .OrderByDescending(x=>x.CreatedAt)
                .Select(x => new TransparencyInformationViewModel
                {
                    Title = x.Title,
                    Content = x.Content,
                    Files = x.Files
                    .OrderByDescending(x=>x.CreatedAt)
                    .Select(f => new FileViewModel
                    {
                        Id = f.Id,
                        FileName = f.FileName,
                        Url = f.Url,
                        IsLink = f.IsLink
                    }).ToList()
                }).FirstOrDefault();

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }


        [HttpGet("proyectos-investigacion")]
        public async Task<IActionResult> ResearchProjects()
        {
            var projects = await _transparencyResearchProjectService.GetAll();
            if (!projects.Any())
            {
                InfoToastMessage("No se encontraron proyectos de investigación", "Información");
                return RedirectToAction(nameof(HomeController.Index), "Home", new { area = "" });
            }
            return View(projects);
        }

        [HttpGet("proyectos-investigacion/{slug}")]
        public async Task<IActionResult> ResearchProjectDetail(string slug)
        {
            var model = (await _transparencyResearchProjectService.GetBySlug(slug))
                .OrderByDescending(x=>x.CreatedAt)
                .Select(x => new TransparencyInformationViewModel
                {
                    Title = x.Title,
                    Content = x.Content,
                    Hyperlink = x.ExternalUrl,
                    WithHyperlink = !string.IsNullOrEmpty(x.ExternalUrl),
                    Files = x.Files
                    .OrderByDescending(x=>x.CreatedAt)
                    .Select(f => new FileViewModel
                    {
                        Id = f.Id,
                        FileName = f.FileName,
                        Url = f.Url,
                        IsLink = f.IsLink
                    }).ToList()
                }).FirstOrDefault();

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

        [HttpGet("informacion-publica/descargar/{id}")]
        public async Task PublicInformationDownload(Guid id)
        {
            var path = await _transparencyPublicInformationFilesService.Get(id);
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                await storage.TryDownload(mem, "", path.Url);

                // Download file
                var fileName = Path.GetFileName(path.Url);
                var text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }

        [HttpGet("proyectos-investigacion/descargar/{id}")]
        public async Task ProjectResearchDownload(Guid id)
        {
            var file = await _transparencyResearchProjectFilesService.Get(id);
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);
                var storageName = file.Url.Split('/').Last();
                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESEARCH_PROJECTS, storageName);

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
