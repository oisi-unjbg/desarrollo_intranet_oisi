using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Portal;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.FinancialExecutionViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using AKDEMIC.TRANSPARENCYPORTAL.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Controllers
{
    [Authorize(Roles = 
        CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," +
        CORE.Helpers.ConstantHelpers.ROLES.TRANSPARENCY_INVESTMENT_MANAGER + "," +
        ConstantHelpers.ROLES.TANSPARENCY_PORTAL_ADMIN)]
    [Area("Admin")]
    [Route("administrador/ejecucion-proyectos")]
    public class ProjectFinancialExecutionController : BaseController
    {
        private readonly IFinancialExecutionService _financialExecutionService;
        private readonly IFinancialExecutionDetailsService _financialExecutionDetailsService;

        public ProjectFinancialExecutionController(
            IOptions<CloudStorageCredentials> storageCredentials,
            IFinancialExecutionService financialExecutionService,
            IFinancialExecutionDetailsService financialExecutionDetailsService
        ) : base(storageCredentials)
        {
            _financialExecutionDetailsService = financialExecutionDetailsService;
            _financialExecutionService = financialExecutionService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var paginationParameter = GetDataTablePaginationParameter();

            var query = (await _financialExecutionService.GetByType(ConstantHelpers.FinancialExecution.Type.PROJECT))
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name,
                    date = x.ParsedCreatedAt
                })
                .AsQueryable();

            var filterRecordsAsync = query.Count();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(x => x.name.Contains(search));
            }

            var pagedList =  query
                .ToList();

            var filterRecords =  filterRecordsAsync;

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Create(string Name)
        {
            var financialExecution = new FinancialExecution
            {
                Name = Name,
                Type = ConstantHelpers.FinancialExecution.Type.PROJECT
            };
            await _financialExecutionService.Insert(financialExecution);

            return RedirectToAction("Edit", new { id = financialExecution.Id });
        }


        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var execution = await _financialExecutionService.Get(id);
            var details = await _financialExecutionDetailsService.GetByFinancialExecutionId(id);

            var storage = new CloudStorageService(_storageCredentials);

            foreach (var detail in details)
            {
                var filename = detail.FilePath.Split("/").Last();

                var result = await storage.TryDelete(filename, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.FINANCIAL_EXECUTIONS);
                await _financialExecutionDetailsService.DeleteById(detail.Id);
            }
            await _financialExecutionService.DeleteById(id);
            return Ok();
        }

        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var x = await _financialExecutionService.Get(id);
            var model = new EditViewModel
            {
                Id = x.Id,
                Name = x.Name
            };

            return View(model);
        }

        [HttpPost("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id, EditViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();
            var financialExecution = await _financialExecutionService.Get(model.Id);

            financialExecution.Name = model.Name;

            await _financialExecutionService.Update(financialExecution);
            return Ok();
        }

        [HttpGet("editar/{id}/detalle/get")]
        public async Task<IActionResult> GetDetails(Guid id)
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var query = (await _financialExecutionDetailsService.GetByFinancialExecutionId(id))
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name,
                    url = x.FilePath,
                    date = x.ParsedCreatedAt,
                    x.IsLink
                })
                .AsQueryable();

            var filterRecordsAsync = query.Count();

            var pagedList =  query
                .ToList();

            var filterRecords = filterRecordsAsync;

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        [HttpPost("editar/detalle/crear")]
        public async Task<IActionResult> CreateDetail(DetailViewModel model)
        {
            if (!model.IsLink)
            {
                if (model.File == null) return BadRequest("Debe ingresar un archivo PDF");
            }
            else
            {
                if (string.IsNullOrEmpty(model.Url)) return BadRequest("Debe ingresar la url externa");
            }

            var detail = new FinancialExecutionDetail
            {
                Name = model.Name,
                FinancialExecutionId = model.Id,
                IsLink = model.IsLink
            };

            if (model.IsLink)
            {
                detail.FilePath = model.Url;
            }
            else
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileUrl = await storage.UploadFile(model.File.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.FINANCIAL_EXECUTIONS, Path.GetExtension(model.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TRANSPARENCY_PORTAL);
                detail.FilePath = fileUrl;
            }

            await _financialExecutionDetailsService.Insert(detail);

            return Ok();
        }

        [HttpPost("detalle/eliminar")]
        public async Task<IActionResult> DeleteDetail(Guid id)
        {
            var detail = await _financialExecutionDetailsService.Get(id);

            if (!detail.IsLink)
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDelete(detail.FilePath, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.FINANCIAL_EXECUTIONS);
            }

            await _financialExecutionDetailsService.DeleteById(id);

            return Ok();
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
