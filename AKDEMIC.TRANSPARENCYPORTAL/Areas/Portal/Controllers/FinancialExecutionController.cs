using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.FinancialExecutionViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using AKDEMIC.TRANSPARENCYPORTAL.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Controllers
{
    [Route("reporte-financiero")]
    [Area("Portal")]
    public class FinancialExecutionController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IFinancialExecutionService _financialExecutionService;
        private readonly IFinancialExecutionDetailsService _financialExecutionDetailsService;

        public FinancialExecutionController(IOptions<CloudStorageCredentials> storageCredentials,
            IFinancialExecutionService financialExecutionService,
            IFinancialExecutionDetailsService financialExecutionDetailsService
            ) : base()
        {
            _storageCredentials = storageCredentials;
            _financialExecutionService = financialExecutionService;
            _financialExecutionDetailsService = financialExecutionDetailsService;
        }

        [HttpGet("")]
        [HttpGet("detallado")]
        public async Task<IActionResult> General()
        {
            var model = (await _financialExecutionService.GetByType(ConstantHelpers.FinancialExecution.Type.GENERAL))
                .OrderByDescending(x=>x.CreatedAt)
                .Select(x => new FinancialExecutionViewModel
                {
                    Name = x.Name,
                    Files = x.Details
                    .OrderByDescending(x=>x.CreatedAt)
                    .Select(d => new FileViewModel
                    {
                        IsLink = d.IsLink,
                        Id = d.Id,
                        Name = d.Name,
                        Url = d.FilePath
                    }).ToList()
                }).ToList();

            return View(model);
        }

        [HttpGet("proyectos")]
        public async Task<IActionResult> Projects()
        {
            var model = (await _financialExecutionService.GetByType(ConstantHelpers.FinancialExecution.Type.PROJECT))
                .OrderByDescending(x=>x.CreatedAt)
                .Select(x => new FinancialExecutionViewModel
               {
                   Name = x.Name,
                   Files = x.Details
                   .OrderByDescending(x=>x.CreatedAt)
                   .Select(d => new FileViewModel
                   {
                       IsLink = d.IsLink,
                       Id = d.Id,
                       Name = d.Name,
                       Url = d.FilePath
                   }).ToList()
               }).ToList();

            return View(model);
        }

        [HttpGet("balance-scores")]
        public async Task<IActionResult> BalanceScoreCards()
        {
            var model = (await _financialExecutionService.GetByType(ConstantHelpers.FinancialExecution.Type.BALANCE_SCORE_CARD))
                .OrderByDescending(x=>x.CreatedAt)
                .Select(x => new FinancialExecutionViewModel
               {
                   Name = x.Name,
                   Files = x.Details
                   .OrderByDescending(x=>x.CreatedAt)
                   .Select(d => new FileViewModel
                   {
                       Id = d.Id,
                       Name = d.Name,
                       Url = d.FilePath,
                       IsLink = d.IsLink
                   }).ToList()
               }).ToList();

            return View(model);
        }

        [HttpGet("descargar/{id}")]
        public async Task Download(Guid id)
        {
            var file = await _financialExecutionDetailsService.Get(id);

            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                var storageName = file.FilePath.Split('/').Last();

                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.FINANCIAL_EXECUTIONS, storageName);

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
