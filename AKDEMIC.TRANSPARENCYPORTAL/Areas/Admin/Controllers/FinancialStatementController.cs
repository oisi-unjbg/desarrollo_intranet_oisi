using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Portal;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.FinancialStatementViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using AKDEMIC.TRANSPARENCYPORTAL.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Controllers
{
    [Authorize(Roles = 
        CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," +
        CORE.Helpers.ConstantHelpers.ROLES.TRANSPARENCY_FINANCIAL_MANAGER + "," +
        ConstantHelpers.ROLES.TANSPARENCY_PORTAL_ADMIN)]
    [Area("Admin")]
    [Route("administrador/estados-financieros")]
    public class FinancialStatementController : BaseController
    {
        private readonly IFinancialStatementService _financialStatementService;
        private readonly AkdemicContext _context;
        private readonly IFinancialStatementFilesService _financialStatementFilesService;

        public FinancialStatementController(
            IOptions<CloudStorageCredentials> storageCredentials,
            IFinancialStatementService financialStatementService,
            AkdemicContext context,
            IFinancialStatementFilesService financialStatementFilesService
        ) : base(storageCredentials)
        {
            _financialStatementService = financialStatementService;
            _context = context;
            _financialStatementFilesService = financialStatementFilesService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get()
        {
            var paginationParameter = GetDataTablePaginationParameter();

            var query = (await _financialStatementService.GetAll())
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name
                })
                .AsQueryable();

            var filterRecordsAsync = query.Count();

            var pagedList =  query
                .Skip(paginationParameter.CurrentNumber)
                .Take(paginationParameter.RecordsPerPage)
                .ToList();

            var filterRecords =  filterRecordsAsync;

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Create(string Name)
        {
            var statement = new FinancialStatement
            {
                Name = Name,
                Slug = Name.GenerateSlug()
            };

            await _financialStatementService.Insert(statement);
            return RedirectToAction("Edit", new { id = statement.Id });
        }

        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var x = await _financialStatementService.Get(id);

            var model = new EditViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Content = x.Content
            };

            return View(model);
        }

        [HttpPost("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id, EditViewModel model)
        {
            var exist = await _financialStatementService.ExistAnyWithName(id, model.Name);
            if (exist)
            {
                return BadRequest("El título debe ser único");
            }

            var statement = await _financialStatementService.Get(id);
            statement.Name = model.Name;
            statement.Content = model.Content;
            statement.Slug = model.Name.GenerateSlug();

            await _financialStatementService.Update(statement);

            return Ok();
        }

        [HttpGet("editar/{id}/archivos/get")]
        public async Task<IActionResult> GetFiles(Guid id)
        {
            var paginationParameter = GetDataTablePaginationParameter();

            var query = (await _financialStatementFilesService.GetByFinancialStatementId(id))
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name,
                    x.Url,
                    x.IsLink
                })
                .AsQueryable();

            var filterRecordsAsync = query.Count();

            var pagedList =  query
                .ToList();

            var filterRecords =  filterRecordsAsync;

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        [HttpPost("editar/archivos/crear")]
        public async Task<IActionResult> CreateFile(FileViewModel model)
        {

            if (!model.IsLink)
            {
                if (model.File == null) return BadRequest("Debe ingresar un archivo PDF");
            }
            else
            {
                if (string.IsNullOrEmpty(model.Url)) return BadRequest("Debe ingresar la url externa");
            }

            var financialStatetement = await _financialStatementService.Get(model.Id);

            if (financialStatetement == null) return BadRequest("Sucedió un error");

            var detail = new FinancialStatementFile
            {
                Name = model.Name,
                FinancialStatementId = model.Id,
                IsLink = model.IsLink
            };

            if (model.IsLink)
            {
                detail.Url = model.Url;
            }
            else
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileUrl = await storage.UploadFile(model.File.OpenReadStream(),
                    CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.FINANCIAL_STATEMENT, Path.GetExtension(model.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TRANSPARENCY_PORTAL);

                detail.Url = fileUrl;
            }

            await _financialStatementFilesService.Insert(detail);

            return Ok();
        }

        [HttpPost("archivos/eliminar")]
        public async Task<IActionResult> DeleteFile(Guid id)
        {
            var detail = await _financialStatementFilesService.Get(id);

            if (!detail.IsLink)
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDelete(detail.Url, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.FINANCIAL_STATEMENT);
            }

            await _financialStatementFilesService.DeleteById(id);

            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entity = await _context.FinancialStatements.Where(x => x.Id == id).FirstOrDefaultAsync();
            var files = await _context.FinancialStatementFiles.Where(x => x.FinancialStatementId == entity.Id).ToListAsync();

            _context.FinancialStatementFiles.RemoveRange(files);
            _context.FinancialStatements.Remove(entity);

            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
