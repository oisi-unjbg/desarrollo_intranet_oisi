using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Portal;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.PublicInformationViewModels;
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
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TANSPARENCY_PORTAL_ADMIN)]
    [Area("Admin")]
    [Route("administrador/informacion-publica")]
    public class PublicInformationController : BaseController
    {
        private readonly ITransparencyPublicInformationService _transparencyPublicInformationService;
        private readonly ITransparencyPublicInformationFilesService _transparencyPublicInformationFilesService;
        public PublicInformationController(
            IOptions<CloudStorageCredentials> storageCredentials,
            ITransparencyPublicInformationService transparencyPublicInformationService,
            ITransparencyPublicInformationFilesService transparencyPublicInformationFilesService
        ) : base(storageCredentials)
        {
            _transparencyPublicInformationFilesService = transparencyPublicInformationFilesService;
            _transparencyPublicInformationService = transparencyPublicInformationService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var x = await _transparencyPublicInformationService.Get(id);
            var model = new PublicInformationViewModel
            {
                Id = x.Id,
                Title = x.Title,
                Content = x.Content
            };
            return View(model);
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get()
        {
            var paginationParameter = GetDataTablePaginationParameter();

            var query = (await _transparencyPublicInformationService.GetAll()).AsQueryable();

            if (!string.IsNullOrEmpty(paginationParameter.SearchValue))
                query = query.Where(x => x.Title.Contains(paginationParameter.SearchValue));

            var countAsync = query.Count();
            var pagedListAsync = query
                .Skip(paginationParameter.CurrentNumber)
                .Take(paginationParameter.RecordsPerPage)
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Title
                })
                .AsNoTracking()
                .ToList();
            var result = GetDataTablePaginationObject(countAsync, pagedListAsync);
            return Ok(result);
        }

        [HttpPost("crear/post")]
        public async Task<IActionResult> Create(string name)
        {
            if (string.IsNullOrEmpty(name))
                return BadRequest($"Nombre '{name}' inválido.");
            var publicInformation = new TransparencyPublicInformation
            {
                Title = name,
                Slug = name.GenerateSlug()
            };

            await _transparencyPublicInformationService.Insert(publicInformation);
            return RedirectToAction("Edit", new { id = publicInformation.Id });
        }

        [HttpPost("eliminar/post")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"Id de información pública '{id}' no válido.");

            var publicInformation = await _transparencyPublicInformationService.Get(id);
            publicInformation.Files = await _transparencyPublicInformationFilesService.GetByTransparencyPublicInformationId(id);

            if (publicInformation.Files != null && publicInformation.Files.Any())
            {
                var storage = new CloudStorageService(_storageCredentials);
                foreach (var file in publicInformation.Files)
                {
                    var filename = file.Url.Split("/").Last();
                    var result = await storage.TryDelete(filename, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.PUBLIC_INFORMATION);
                    await _transparencyPublicInformationFilesService.DeleteById(file.Id);
                }
            }
            await _transparencyPublicInformationService.DeleteById(id);
            return Ok();
        }

        [HttpPost("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id, PublicInformationViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var exists = await _transparencyPublicInformationService.ExistAnyWithName(id, model.Title);

            if (exists)
                return BadRequest($"El título '{model.Title}' ya existe.");

            var publicInformation = await _transparencyPublicInformationService.Get(id);
            publicInformation.Title = model.Title;
            publicInformation.Content = model.Content;
            publicInformation.Slug = model.Title.GenerateSlug();
            await _transparencyPublicInformationService.Update(publicInformation);

            return Ok();
        }

        [HttpGet("editar/{id}/archivos/get")]
        public async Task<IActionResult> GetFiles(Guid id)
        {
            var query = (await _transparencyPublicInformationFilesService.GetByTransparencyPublicInformationId(id))
                .Select(x => new
                {
                    id = x.Id,
                    x.IsLink,
                    name = x.FileName,
                    x.Url
                })
                .AsQueryable();
            var countAsync = query.Count();
            var pagedListAsync = query.AsNoTracking().ToList();
            var result = GetDataTablePaginationObject(countAsync, pagedListAsync);
            return Ok(result);
        }

        [HttpPost("editar/archivos/crear")]
        public async Task<IActionResult> CreateFile(PublicInformationFileViewModel model)
        {
            if (!model.IsLink)
            {
                if (model.File == null) return BadRequest("Debe ingresar un archivo PDF");
            }
            else
            {
                if (string.IsNullOrEmpty(model.Url)) return BadRequest("Debe ingresar la url externa");
            }

            var publicInformation = await _transparencyPublicInformationService.Get(model.Id);

            if (publicInformation == null) return BadRequest("Sucedió un error");

            var publicInformationFile = new TransparencyPublicInformationFile
            {
                FileName = model.Name,
                IsLink = model.IsLink,
                TransparencyPublicInformationId = model.Id
            };

            if (model.IsLink) 
            {
                publicInformationFile.Url = model.Url;
            }
            else
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileUrl = await storage.UploadFile(model.File.OpenReadStream(),
                    CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.PUBLIC_INFORMATION, Path.GetExtension(model.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TRANSPARENCY_PORTAL);
                publicInformationFile.Url = fileUrl;
            }

            await _transparencyPublicInformationFilesService.Insert(publicInformationFile);
            return Ok();
        }

        [HttpPost("editar/{id}/archivos/eliminar/post")]
        public async Task<IActionResult> DeleteFile(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"Id de archivo de información pública '{id}' no válido.");

            var publicInformationFile = await _transparencyPublicInformationFilesService.Get(id);
            if (!publicInformationFile.IsLink)
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDelete(publicInformationFile.Url, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.PUBLIC_INFORMATION);
            }

            await _transparencyPublicInformationFilesService.DeleteById(id);
            return Ok();
        }
    }
}
