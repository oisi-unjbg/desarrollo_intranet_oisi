using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Portal;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.AcademicRegulationViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using AKDEMIC.TRANSPARENCYPORTAL.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TANSPARENCY_PORTAL_ADMIN)]
    [Route("administrador/reglamento-academico")]
    [Area("Admin")]
    public class AcademicRegulationController : BaseController
    {
        private readonly IConfigurationService _configurationService;
        private readonly ITransparencyPortalRegulationService _transparencyPortalRegulationService;
        private readonly IDirectiveService _directiveService;
        private readonly IDataTablesService _dataTablesService;

        public AcademicRegulationController(
            IOptions<CloudStorageCredentials> storageCredentials,
            IConfigurationService configurationService,
            ITransparencyPortalRegulationService transparencyPortalRegulationService,
            IDirectiveService directiveService,
            IDataTablesService dataTablesService
            ) : base(storageCredentials)
        {
            _dataTablesService = dataTablesService;
            _configurationService = configurationService;
            _transparencyPortalRegulationService = transparencyPortalRegulationService;
            _directiveService = directiveService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("lista")]
        public async Task<IActionResult> ListRegulation()
        {
            var paginationParameter = GetDataTablePaginationParameter();
            var result = await _transparencyPortalRegulationService.GetDataTable(paginationParameter);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> AddRegulation(AcademicRegulationViewModel model)
        {
            if (!model.IsLink)
            {
                if (model.Pdf == null) return BadRequest("Debe ingresar un archivo PDF");
            }
            else
            {
                if (string.IsNullOrEmpty(model.Url)) return BadRequest("Debe ingresar la url externa");
            }

            var regulation = new TransparencyPortalRegulation
            {
                Title = model.Title,
                IsLink = model.IsLink
            };

            if (model.IsLink)
            {
                regulation.Url = model.Url;
            }
            else
            {
                string extension = Path.GetExtension(model.Pdf.FileName);
                var storage = new CloudStorageService(_storageCredentials);
                var fileUrl = await storage.UploadFile(model.Pdf.OpenReadStream(), 
                    CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_REGULATIONS,
                    extension,
                    CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TRANSPARENCY_PORTAL);
                regulation.Url = fileUrl;
            }

            await _transparencyPortalRegulationService.Insert(regulation);

            return Ok();
        }

        [HttpGet("{id}/get")]
        public async Task<IActionResult> GetRegulation(Guid id)
        {
            var regulation = await _transparencyPortalRegulationService.Get(id);
            return Ok(regulation);
        }

        [HttpPost("editar")]
        public async Task<IActionResult> UpdateRegulation(AcademicRegulationViewModel model)
        {
            if (model.IsLink && string.IsNullOrEmpty(model.Url))
                return BadRequest("Debe ingresar la url externa");

            var regulation = await _transparencyPortalRegulationService.Get(model.Id);
            var storage = new CloudStorageService(_storageCredentials);

            if (model.IsLink)
            {
                if(!regulation.IsLink)
                    await storage.TryDelete(regulation.Url, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_REGULATIONS);

                regulation.Url = model.Url;
            }
            else
            {
                if (model.Pdf != null)
                {
                    string extension = Path.GetExtension(model.Pdf.FileName);
                    await storage.TryDelete(regulation.Url, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_REGULATIONS);
                    var fileUrl = await storage.UploadFile(model.Pdf.OpenReadStream(),
                        CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_REGULATIONS,
                        extension,
                        CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TRANSPARENCY_PORTAL);

                    await storage.TryDelete(regulation.Url, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_REGULATIONS);

                    regulation.Url = fileUrl;
                }
            }

            regulation.IsLink = model.IsLink;
            regulation.Title = model.Title;

            await _transparencyPortalRegulationService.Update(regulation);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> DeleteRegulation(Guid id)
        {
            await _transparencyPortalRegulationService.DeleteById(id);

            return Ok();
        }

        [HttpGet("get-titulo")]
        public async Task<IActionResult> GetTitle()
        {
            var title = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TransparencyPortalManagement.ACADEMIC_REGULATION_TITLE);
            return Ok(title);
        }

        [HttpGet("editar-titulo")]
        public async Task<IActionResult> EditTitle(string title)
        {
            var confi = await _configurationService.GetByKey(ConstantHelpers.Configuration.TransparencyPortalManagement.ACADEMIC_REGULATION_TITLE);
            if (confi is null)
            {
                confi = new ENTITIES.Models.Configuration
                {
                    Key = ConstantHelpers.Configuration.TransparencyPortalManagement.ACADEMIC_REGULATION_TITLE,
                    Value = title
                };

                await _configurationService.Insert(confi);
            }
            else
            {
                confi.Value = title;
                await _configurationService.Update(confi);
            }

            return Ok();
        }

        [HttpGet("descargar/{id}")]
        public async Task DownloadInformationFile(Guid id)
        {
            var regulation = await _transparencyPortalRegulationService.Get(id);

            if (!string.IsNullOrEmpty(regulation.Url))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_REGULATIONS, regulation.Url.Split('/').Last());

                    // Download file             
                    var fileName = $"{regulation.Url.Split('/').Last()}.pdf";
                    var text = $"attachment;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                    HttpContext.Response.Headers["Content-Disposition"] = text;
                    mem.Position = 0;
                    await mem.CopyToAsync(HttpContext.Response.Body);
                }
            }
        }

        [HttpGet("directivas/get")]
        public async Task<IActionResult> GetDirectives()
        {
            var sentParamenters = _dataTablesService.GetSentParameters();
            var result = await _directiveService.GetDataTable(sentParamenters);
            return Ok(result);
        }

        [HttpPost("directivas/agregar")]
        public async Task<IActionResult> AddDirective(DirectiveViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Por favor, revise la información ingresada");

            if (model.IsLink && !string.IsNullOrEmpty(model.Link))
            {
                var result = Uri.TryCreate(model.Link, UriKind.Absolute, out var uriResult)
                    && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
                if (!result) return BadRequest("Formato incorrecto de enlace. Debe incluir http:// o https://");
            }

            var directive = new Directive
            {
                Title = model.Title,
                IsLink = model.IsLink,
                Path = model.IsLink ? model.Link : null
            };

            if (!model.IsLink && model.File != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileUrl = await storage.UploadProductBinary(model.File.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_REGULATIONS);
                directive.Path = fileUrl;
            }

            await _directiveService.Insert(directive);

            return Ok();
        }

        [HttpGet("directivas/{id}/get")]
        public async Task<IActionResult> GetDirective(Guid id)
        {
            var directive = await _directiveService.Get(id);
            return Ok(directive);
        }

        [HttpPost("directivas/editar")]
        public async Task<IActionResult> UpdateDirective(DirectiveViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Por favor, revise la información ingresada");

            if (model.IsLink && !string.IsNullOrEmpty(model.Link))
            {
                var result = Uri.TryCreate(model.Link, UriKind.Absolute, out var uriResult)
                    && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
                if (!result) return BadRequest("Formato incorrecto de enlace. Debe incluir http:// o https://");
            }

            var directive = await _directiveService.Get(model.Id);

            if (!model.IsLink)
            {
                if (model.File != null)
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    if (!directive.IsLink && !string.IsNullOrEmpty(directive.Path))
                        await storage.TryDelete(directive.Path, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_REGULATIONS);

                    var fileUrl = await storage.UploadFile(model.File.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_REGULATIONS, Path.GetExtension(model.File.FileName));
                    directive.Path = fileUrl;
                }
            }
            else directive.Path = model.Link;

            directive.Title = model.Title;
            directive.IsLink = model.IsLink;

            await _directiveService.Update(directive);
            return Ok();
        }

        [HttpPost("directivas/eliminar")]
        public async Task<IActionResult> DeleteDirective(Guid id)
        {
            var directive = await _directiveService.Get(id);

            if (!directive.IsLink && !string.IsNullOrEmpty(directive.Path))
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDelete(directive.Path, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_REGULATIONS);
            }

            await _directiveService.DeleteById(id);
            return Ok();
        }

        [HttpGet("directivas/get-titulo")]
        public async Task<IActionResult> GetDirectiveTitle()
        {
            var title = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TransparencyPortalManagement.DIRECTIVE_TITLE);
            return Ok(title);
        }

        [HttpPost("directivas/editar-titulo")]
        public async Task<IActionResult> EditDirectiveTitle(string title)
        {
            await _configurationService.UpdateConfigurationValue(ConstantHelpers.Configuration.TransparencyPortalManagement.DIRECTIVE_TITLE, title);
            return Ok();
        }

        [HttpGet("directivas/descargar/{id}")]
        public async Task DownloadDirectiveFile(Guid id)
        {
            var directive = await _directiveService.Get(id);

            if (!string.IsNullOrEmpty(directive.Path))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_REGULATIONS,
                        directive.Path);

                    // Download file             
                    var fileName = Path.GetFileName(directive.Path);
                    var text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                    HttpContext.Response.Headers["Content-Disposition"] = text;
                    mem.Position = 0;
                    await mem.CopyToAsync(HttpContext.Response.Body);
                }
            }
        }
    }
}
