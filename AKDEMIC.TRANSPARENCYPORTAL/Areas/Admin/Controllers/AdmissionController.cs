using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Portal;
using AKDEMIC.SERVICE.Services.TransparencyPortal.Interfaces;
using AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.AdmissionViewModels;
using AKDEMIC.TRANSPARENCYPORTAL.Controllers;
using AKDEMIC.TRANSPARENCYPORTAL.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TANSPARENCY_PORTAL_ADMIN)]
    [Route("administrador")]
    [Area("Admin")]
    public class AdmissionController : BaseController
    {
        private readonly ITransparencyPortalGeneralService _transparencyPortalGeneralService;
        private readonly ITransparencyPortalGeneralFileService _transparencyPortalGeneralFileService;
        private readonly IDataTablesService _dataTablesService;

        public AdmissionController(
            IOptions<CloudStorageCredentials> storageCredentials,
            ITransparencyPortalGeneralService transparencyPortalGeneralService,
            ITransparencyPortalGeneralFileService transparencyPortalGeneralFileService,
            IDataTablesService dataTablesService
        ) : base(storageCredentials)
        {
            _dataTablesService = dataTablesService;

            _transparencyPortalGeneralService = transparencyPortalGeneralService;
            _transparencyPortalGeneralFileService = transparencyPortalGeneralFileService;
        }

        [HttpGet("reglamento")]
        public async Task<IActionResult> GetRegulation()
        {
            var regulation = await _transparencyPortalGeneralService.GetFirstByType(Helpers.ConstantHelpers.TRANSPARENCYPORTALGENERAL.REGULATION);
            var files = await _transparencyPortalGeneralFileService.GetAll(regulation.Id);

            var model = new MissionVisionViewModel
            {
                Id = regulation.Id,
                Title = regulation.Title,
                Content = regulation.Content,
                Url = regulation.Url,

                UrlFile = files.Select(y => y.Path).FirstOrDefault()
            };

            return View(model);
        }

        [HttpPost("limpiar-imagen-reglamento")]
        public async Task<IActionResult> CleanImageRegulation()
        {
            var regulation = await _transparencyPortalGeneralService.GetFirstByType(Helpers.ConstantHelpers.TRANSPARENCYPORTALGENERAL.REGULATION);

            if (!string.IsNullOrEmpty(regulation.Url))
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDelete(regulation.Url, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TRANSPARENCY_PORTAL);
            }

            regulation.Url = null;
            await _transparencyPortalGeneralService.Update(regulation);
            return Ok();

        }

        [HttpGet("calendario")]
        public async Task<IActionResult> GetCalendar()
        {
            var calendar = await _transparencyPortalGeneralService.GetFirstByType(Helpers.ConstantHelpers.TRANSPARENCYPORTALGENERAL.CALENDAR);
            var files = await _transparencyPortalGeneralFileService.GetAll(calendar.Id);

            var model = new MissionVisionViewModel
            {
                Id = calendar.Id,
                Title = calendar.Title,
                Content = calendar.Content,

                UrlFile = files.Select(y => y.Path).FirstOrDefault()
            };

            return View(model);
        }

        [HttpGet("temario")]
        public async Task<IActionResult> GetTemary()
        {
            var temary = await _transparencyPortalGeneralService.GetFirstByType(Helpers.ConstantHelpers.TRANSPARENCYPORTALGENERAL.TEMARY);
            var files = await _transparencyPortalGeneralFileService.GetAll(temary.Id);

            var model = new MissionVisionViewModel
            {
                Id = temary.Id,
                Title = temary.Title,
                Content = temary.Content,
                UrlFile = files.Select(y => y.Path).FirstOrDefault()
            };

            return View(model);
        }

        [HttpPost("actualizar/reglamento")]
        public async Task<IActionResult> UpdateRegulation(MissionVisionViewModel model)
        {
            var storage = new CloudStorageService(_storageCredentials);

            var entity = await _transparencyPortalGeneralService.Get(model.Id);
            if (entity == null)
            {
                return RedirectToAction("GetRegulation");
            }

            entity.Content = model.Content;

            if (model.Image != null)
            {
                if (!model.Image.ContentType.Contains("image"))
                    return BadRequest("El archivo adjunto no es el formato correcto");

                if (!string.IsNullOrEmpty(entity.Url))
                    await storage.TryDelete(entity.Url.Split('/').Last(), "admission");

                entity.Url = await storage.UploadFile(model.Image.OpenReadStream(), "admission",
                    System.IO.Path.GetExtension(model.Image.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TRANSPARENCY_PORTAL);
            }

            if (model.File != null)
            {
                var files = await _transparencyPortalGeneralFileService.GetAll(entity.Id);
                await _transparencyPortalGeneralFileService.DeleteRange(files);

                var path = await storage.UploadFile(model.File.OpenReadStream(), "admission",
                    System.IO.Path.GetExtension(model.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TRANSPARENCY_PORTAL);

                var fileToAdd = new TransparencyPortalGeneralFile
                {
                    Path = path,
                    TransparencyPortalGeneralId = entity.Id,
                    Name = model.File.FileName
                };

                await _transparencyPortalGeneralFileService.Insert(fileToAdd);
            }

            await _transparencyPortalGeneralService.Update(entity);

            return RedirectToAction("GetRegulation");
        }

        [HttpPost("actualizar/calendario")]
        public async Task<IActionResult> UpdateCalendar(MissionVisionViewModel model)
        {
            var entity = await _transparencyPortalGeneralService.Get(model.Id);
            if (entity == null)
            {
                return RedirectToAction("GetCalendar");
            }
            entity.Content = model.Content;
            entity.Title = model.Title;

            if (model.File != null)
            {
                var storage = new CloudStorageService(_storageCredentials);

                var files = await _transparencyPortalGeneralFileService.GetAll(entity.Id);
                await _transparencyPortalGeneralFileService.DeleteRange(files);

                var path = await storage.UploadFile(model.File.OpenReadStream(), "admission",
                    System.IO.Path.GetExtension(model.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TRANSPARENCY_PORTAL);

                var fileToAdd = new TransparencyPortalGeneralFile
                {
                    Path = path,
                    TransparencyPortalGeneralId = entity.Id,
                    Name = model.File.FileName
                };

                await _transparencyPortalGeneralFileService.Insert(fileToAdd);
            }

            await _transparencyPortalGeneralService.Update(entity);

            return RedirectToAction("GetCalendar");
        }

        [HttpPost("actualizar/temario")]
        public async Task<IActionResult> UpdateTemary(MissionVisionViewModel model)
        {
            var entity = await _transparencyPortalGeneralService.Get(model.Id);
            if (entity == null)
            {
                return RedirectToAction("GetTemary");
            }
            entity.Content = model.Content;
            entity.Title = model.Title;

            if (model.File != null)
            {
                var storage = new CloudStorageService(_storageCredentials);

                var files = await _transparencyPortalGeneralFileService.GetAll(entity.Id);
                await _transparencyPortalGeneralFileService.DeleteRange(files);

                var path = await storage.UploadFile(model.File.OpenReadStream(), "admission",
                    System.IO.Path.GetExtension(model.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TRANSPARENCY_PORTAL);

                var fileToAdd = new TransparencyPortalGeneralFile
                {
                    Path = path,
                    TransparencyPortalGeneralId = entity.Id,
                    Name = model.File.FileName
                };

                await _transparencyPortalGeneralFileService.Insert(fileToAdd);
            }


            await _transparencyPortalGeneralService.Update(entity);
            return RedirectToAction("GetTemary");
        }

        [HttpGet("admision/informacion-ingresantes")]
        public async Task<IActionResult> EntrantInformation()
        {
            var information = await _transparencyPortalGeneralService.GetFirstByType(ConstantHelpers.TRANSPARENCYPORTALGENERAL.ENTRANT_INFORMATION);

            var model = new MissionVisionViewModel
            {
                Id = information.Id,
                Title = information.Title,
                Content = information.Content
            };

            return View(model);
        }

        [HttpPost("admision/informacion-ingresantes/actualizar")]
        public async Task<IActionResult> UpdateEntrantInformation(MissionVisionViewModel model)
        {
            var entity = await _transparencyPortalGeneralService.Get(model.Id);
            if (entity == null)
            {
                return BadRequest("Sucedio un error");
            }
            entity.Content = model.Content;
            entity.Title = model.Title;
            await _transparencyPortalGeneralService.Update(entity);
            return Ok();
        }

        [HttpGet("admision/{id}/archivos/get")]
        public async Task<IActionResult> GetGeneralFiles(Guid id)
        {
            var sentParamenters = _dataTablesService.GetSentParameters();
            var data = await _transparencyPortalGeneralFileService.GetDataTable(sentParamenters, id);

            return Ok(data);
        }

        [HttpPost("admision/{id}/archivos/agregar")]
        public async Task<IActionResult> AddGeneralFile(Guid id, GeneralFileViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Por favor, revise la información ingresada");

            if (model.IsLink && !string.IsNullOrEmpty(model.Link))
            {
                var result = Uri.TryCreate(model.Link, UriKind.Absolute, out var uriResult)
                    && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
                if (!result) return BadRequest("Formato incorrecto de enlace. Debe incluir http:// o https://");
            }

            var file = new TransparencyPortalGeneralFile
            {
                Name = model.Name,
                IsLink = model.IsLink,
                Path = model.IsLink ? model.Link : null,
                TransparencyPortalGeneralId = id
            };

            if (!model.IsLink && model.File != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                var fileUrl = await storage.UploadFile(model.File.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_GENERAL_FILES, Path.GetExtension(model.File.FileName));
                file.Path = fileUrl;
            }

            await _transparencyPortalGeneralFileService.Insert(file);

            return Ok();
        }

        [HttpPost("admision/{generalId}/archivos/editar")]
        public async Task<IActionResult> UpdateGeneralFile(Guid generalId, GeneralFileViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Por favor, revise la información ingresada");

            if (model.IsLink && !string.IsNullOrEmpty(model.Link))
            {
                var result = Uri.TryCreate(model.Link, UriKind.Absolute, out var uriResult)
                    && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
                if (!result) return BadRequest("Formato incorrecto de enlace. Debe incluir http:// o https://");
            }

            var file = await _transparencyPortalGeneralFileService.Get(model.Id);

            if (!model.IsLink)
            {
                if (model.File != null)
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    if (!file.IsLink && !string.IsNullOrEmpty(file.Path))
                        await storage.TryDelete(file.Path, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_GENERAL_FILES);

                    var fileUrl = await storage.UploadFile(model.File.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_GENERAL_FILES, Path.GetExtension(model.File.FileName));
                    file.Path = fileUrl;
                }
            }
            else file.Path = model.Link;

            file.Name = model.Name;
            file.IsLink = model.IsLink;
            file.TransparencyPortalGeneralId = generalId;

            await _transparencyPortalGeneralFileService.Update(file);
            return Ok();
        }

        [HttpPost("admision/archivos/eliminar")]
        public async Task<IActionResult> DeleteGeneralFile(Guid id)
        {
            var file = await _transparencyPortalGeneralFileService.Get(id);

            if (!file.IsLink && !string.IsNullOrEmpty(file.Path))
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDelete(file.Path, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_GENERAL_FILES);

            }

            await _transparencyPortalGeneralFileService.DeleteById(id);
            return Ok();
        }

        [HttpGet("admision/archivos/descargar/{id}")]
        public async Task DownloadGeneralFile(Guid id)
        {
            var file = await _transparencyPortalGeneralFileService.Get(id);

            if (!string.IsNullOrEmpty(file.Path))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TRANSPARENCY_PORTAL_GENERAL_FILES,
                        file.Path);

                    // Download file             
                    var fileName = Path.GetFileName(file.Path);
                    var text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                    HttpContext.Response.Headers["Content-Disposition"] = text;
                    mem.Position = 0;
                    await mem.CopyToAsync(HttpContext.Response.Body);
                }
            }
        }
    }
}
