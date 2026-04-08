using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Portal;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.InstitutionalActivityViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using AKDEMIC.TRANSPARENCYPORTAL.Extensions;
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
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TANSPARENCY_PORTAL_ADMIN)]
    [Area("Admin")]
    [Route("administrador/actividades")]
    public class InstitutionalActivityController : BaseController
    {
        private readonly IInstitutionalActivityService _institutionalActivityService;
        private readonly IInstitutionalActivityFilesService _institutionalActivityFilesService;

        public InstitutionalActivityController(
            IOptions<CloudStorageCredentials> storageCredentials,
            IInstitutionalActivityService institutionalActivityService,
            IInstitutionalActivityFilesService institutionalActivityFilesService
        ) : base(storageCredentials)
        {
            _institutionalActivityFilesService = institutionalActivityFilesService;
            _institutionalActivityService = institutionalActivityService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get()
        {
            var paginationParameter = GetDataTablePaginationParameter();

            var query = (await _institutionalActivityService.GetAll())
                            .Select(x => new
                            {
                                id = x.Id,
                                name = x.Title
                            })
                .AsQueryable();

            var filterRecordsAsync = query.Count();

            var pagedList =  query
                .ToList();

            var filterRecords =  filterRecordsAsync;

            var result = GetDataTablePaginationObject(filterRecords, pagedList);

            return Ok(result);
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Create(string Name)
        {
            var activity = new InstitutionalActivity
            {
                Title = Name,
                Slug = Name.GenerateSlug()
            };

            await _institutionalActivityService.Insert(activity);

            return RedirectToAction("Edit", new { id = activity.Id });
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var activity = await _institutionalActivityService.Get(id);
            var files = await _institutionalActivityFilesService.GetByInstitutionalActivityId(id);

            var storage = new CloudStorageService(_storageCredentials);

            foreach (var file in files)
            {
                var filename = file.Url.Split("/").Last();

                var result = await storage.TryDelete(filename, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.FINANCIAL_EXECUTIONS);
                await _institutionalActivityFilesService.DeleteById(file.Id);
            }
            await _institutionalActivityService.DeleteById(id);
            return Ok();
        }

        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var x = await _institutionalActivityService.Get(id);
            var model = new ActivityViewModel
            {
                Id = x.Id,
                Title = x.Title,
                Content = x.Content
            };

            return View(model);
        }

        [HttpPost("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id, ActivityViewModel model)
        {
            var exist = await _institutionalActivityService.ExistAnyWithName(id, model.Title);

            if (exist)
            {
                return BadRequest("El título debe ser único");
            }
            var activity = await _institutionalActivityService.Get(id);

            activity.Title = model.Title;
            activity.Content = model.Content;
            activity.Slug = model.Title.GenerateSlug();

            await _institutionalActivityService.Update(activity);
            return Ok();
        }

        [HttpGet("editar/{id}/archivos/get")]
        public async Task<IActionResult> GetFiles(Guid id)
        {
            var paginationParameter = GetDataTablePaginationParameter();

            var query = (await _institutionalActivityFilesService.GetByInstitutionalActivityId(id))
                .Select(x => new
                {
                    id = x.Id,
                    name = x.FileName,
                    url = x.Url,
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

            var institutionalActivity = await _institutionalActivityService.Get(model.Id);


            var detail = new InstitutionalActivityFile
            {
                FileName = model.Name,
                InstitutionalActivityId = institutionalActivity.Id,
                IsLink = model.IsLink
            };

            if (institutionalActivity == null) return BadRequest("Sucedio un error");

            if (model.IsLink)
            {
                detail.Url = model.Url;
            }
            else
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileUrl = await storage.UploadFile(model.File.OpenReadStream(),
                    CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.INSTITUTIONAL_ACTIVITIES, Path.GetExtension(model.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TRANSPARENCY_PORTAL);
                detail.Url = fileUrl;
            }

            await _institutionalActivityFilesService.Insert(detail);

            return Ok();
        }

        [HttpPost("archivos/eliminar")]
        public async Task<IActionResult> DeleteFile(Guid id)
        {
            var detail = await _institutionalActivityFilesService.Get(id);

            if (!detail.IsLink)
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDelete(detail.Url, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.INSTITUTIONAL_ACTIVITIES);
            }

            await _institutionalActivityFilesService.DeleteById(id);
            return Ok();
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
