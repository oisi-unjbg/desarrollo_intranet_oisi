using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Portal;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.ResearchProjectViewModels;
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
        CORE.Helpers.ConstantHelpers.ROLES.TRANSPARENCY_INVESTIGATION_MANAGER + "," +
        ConstantHelpers.ROLES.TANSPARENCY_PORTAL_ADMIN)]
    [Area("Admin")]
    [Route("administrador/proyectos-investigacion")]
    public class ResearchProjectController : BaseController
    {
        private readonly ITransparencyResearchProjectService _transparencyResearchProjectService;
        private readonly ITransparencyResearchProjectFilesService _transparencyResearchProjectFilesService;


        public ResearchProjectController(
            IOptions<CloudStorageCredentials> storageCredentials,
            ITransparencyResearchProjectService transparencyResearchProjectService,
            ITransparencyResearchProjectFilesService transparencyResearchProjectFilesService
        ) : base(storageCredentials)
        {
            _transparencyResearchProjectFilesService = transparencyResearchProjectFilesService;
            _transparencyResearchProjectService = transparencyResearchProjectService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var x = await _transparencyResearchProjectService.Get(id);
            var model = new ResearchProjectViewModel
            {
                Id = x.Id,
                Title = x.Title,
                WithHyperlink = !string.IsNullOrEmpty(x.ExternalUrl),
                Content = x.Content,
                Hyperlink = x.ExternalUrl,
                Year = x.Year
            };
            return View(model);
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get()
        {
            var paginationParameter = GetDataTablePaginationParameter();

            var query = await _transparencyResearchProjectService.GetAll();

            if (!string.IsNullOrEmpty(paginationParameter.SearchValue))
                query = query.Where(x => x.Title.Contains(paginationParameter.SearchValue));
            var countAsync = query.Count();
            var pagedListAsync = query
                .Skip(paginationParameter.CurrentNumber)
                .Take(paginationParameter.RecordsPerPage)
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Title,
                    x.Year
                })
                .ToList();
            var result = GetDataTablePaginationObject(countAsync, pagedListAsync);
            return Ok(result);
        }

        [HttpPost("crear/post")]
        public async Task<IActionResult> Create(ResearchProjectViewModel model)
        {
            if (string.IsNullOrEmpty(model.Title))
                return BadRequest($"Título '{model.Title}' inválido.");

            var researchProject = new TransparencyResearchProject
            {
                Title = model.Title,
                Slug = model.Title.GenerateSlug(),
                Year = model.Year
            };

            if (model.WithHyperlink)
            {
                if (string.IsNullOrEmpty(model.Hyperlink))
                    return BadRequest("Es necesario ingresar el enlace.");

                researchProject.ExternalUrl = model.Hyperlink;
            }

            var exists = await _transparencyResearchProjectService.ExistAnyWithName(Guid.Empty, researchProject.Title);

            if (exists)
                return BadRequest($"El título '{model.Title}' ya existe.");

            await _transparencyResearchProjectService.Insert(researchProject);

            return Ok(researchProject.Id);
        }

        [HttpPost("eliminar/post")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"Id de proyecto de investigación '{id}' no válido.");


            var researchProject = await _transparencyResearchProjectService.Get(id);
            researchProject.Files = await _transparencyResearchProjectFilesService.GetByTransparencyResearchProjectId(id);

            if (researchProject.Files != null && researchProject.Files.Any())
            {
                var storage = new CloudStorageService(_storageCredentials);
                foreach (var file in researchProject.Files)
                {
                    var filename = file.Url.Split("/").Last();
                    var result = await storage.TryDelete(filename, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESEARCH_PROJECTS);
                    await _transparencyResearchProjectFilesService.DeleteById(file.Id);
                }
            }
            await _transparencyResearchProjectService.DeleteById(id);
            return Ok();
        }

        [HttpPost("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id, ResearchProjectViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var exists = await _transparencyResearchProjectService.ExistAnyWithName(id, model.Title);

            if (exists)
                return BadRequest($"El título '{model.Title}' ya existe.");

            var researchProject = await _transparencyResearchProjectService.Get(id);
            researchProject.Title = model.Title;
            researchProject.Content = model.Content;
            researchProject.Slug = model.Title.GenerateSlug();
            researchProject.ExternalUrl = model.Hyperlink;
            researchProject.Year = model.Year;

            await _transparencyResearchProjectService.Update(researchProject);
            return Ok();
        }

        [HttpGet("editar/{id}/archivos/get")]
        public async Task<IActionResult> GetFiles(Guid id)
        {
            var query = (await _transparencyResearchProjectFilesService.GetByTransparencyResearchProjectId(id))
                .Select(x => new
                {
                    id = x.Id,
                    name = x.FileName,
                    x.Url,
                    x.IsLink
                })
                .AsQueryable();
            var countAsync = query.Count();
            var pagedListAsync = query.AsNoTracking().ToList();
            var result = GetDataTablePaginationObject( countAsync,  pagedListAsync);
            return Ok(result);
        }

        [HttpPost("editar/archivos/crear")]
        public async Task<IActionResult> CreateFile(ResearchProjectFileViewModel model)
        {
            if (!model.IsLink)
            {
                if (model.File == null) return BadRequest("Debe ingresar un archivo PDF");
            }
            else
            {
                if (string.IsNullOrEmpty(model.Url)) return BadRequest("Debe ingresar la url externa");
            }

            var researchProject = await _transparencyResearchProjectService.Get(model.Id);

            if (researchProject == null) return BadRequest("Sucedio un error");


            var researchProjectFile = new TransparencyResearchProjectFile
            {
                FileName = model.Name,
                IsLink = model.IsLink,
                TransparencyResearchProjectId = researchProject.Id
            };

            if (model.IsLink)
            {
                researchProjectFile.Url = model.Url;
            }
            else
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileUrl = await storage.UploadFile(model.File.OpenReadStream(),
                    CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESEARCH_PROJECTS,
                    Path.GetExtension(model.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TRANSPARENCY_PORTAL);
                researchProjectFile.Url = fileUrl;
            }
            await _transparencyResearchProjectFilesService.Insert(researchProjectFile);
            return Ok();
        }

        [HttpPost("editar/{id}/archivos/eliminar/post")]
        public async Task<IActionResult> DeleteFile(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"Id de archivo de proyecto de investigación '{id}' no válido.");

            var researchProjectFile = await _transparencyResearchProjectFilesService.Get(id);

            if (!researchProjectFile.IsLink)
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDelete(researchProjectFile.Url, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.RESEARCH_PROJECTS);
            }

            await _transparencyResearchProjectFilesService.DeleteById(id);
            return Ok();
        }
    }
}
