using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.FinancialStatementViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Controllers
{
    [Route("estados-financieros")]
    [Area("Portal")]
    public class FinancialStatementController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IFinancialStatementService _financialStatementService;
        private readonly IFinancialStatementFilesService _financialStatementFilesService;

        public FinancialStatementController(IOptions<CloudStorageCredentials> storageCredentials,
            IFinancialStatementService financialStatementService,
            IFinancialStatementFilesService financialStatementFilesService) : base()
        {
            _storageCredentials = storageCredentials;
            _financialStatementService = financialStatementService;
            _financialStatementFilesService = financialStatementFilesService;
        }

        public async Task<IActionResult> Index()
        {
            var statements = await _financialStatementService.GetAll();
            if (!statements.Any()) return RedirectToAction("Index", "Home");

            var statement = statements.FirstOrDefault();
            return RedirectToAction("Statement", new { slug = statement.Slug });
        }

        [HttpGet("{slug}")]
        public async Task<IActionResult> Statement(string slug)
        {
            var model = (await _financialStatementService.GetBySlug(slug))
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new FinancialStatementViewModel
                {
                    Title = x.Name,
                    Content = x.Content,
                    Files = x.Files
                    .OrderByDescending(x=>x.CreatedAt)
                    .Select(f => new FileViewModel
                    {
                        IsLink = f.IsLink,
                        Id = f.Id,
                        FileName = f.Name,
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
            var file = await _financialStatementFilesService.Get(id);

            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                var storageName = file.Url.Split('/').Last();

                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.FINANCIAL_STATEMENT, storageName);

                // Download file
                var fileName = file.Name + Path.GetExtension(storageName);

                var text = $"attachment;filename=\"{fileName}\"";

                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }
    }
}
