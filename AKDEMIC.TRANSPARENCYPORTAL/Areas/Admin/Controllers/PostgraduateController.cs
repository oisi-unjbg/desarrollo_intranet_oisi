// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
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
    [Route("administrador/posgrado")]
    [Area("Admin")]
    public class PostgraduateController : BaseController
    {
        private readonly ITransparencyPortalGeneralService _transparencyPortalGeneralService;
        private readonly ITransparencyPortalGeneralFileService _transparencyPortalGeneralFileService;
        private readonly IDataTablesService _dataTablesService;

        public PostgraduateController(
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

        public async Task<IActionResult> Index()
        {
            var information = await _transparencyPortalGeneralService.GetFirstByType(ConstantHelpers.TRANSPARENCYPORTALGENERAL.POSTGRADUATE);

            var model = new MissionVisionViewModel
            {
                Id = information.Id,
                Title = information.Title,
                Content = information.Content
            };

            return View(model);
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(MissionVisionViewModel model)
        {
            var entity = await _transparencyPortalGeneralService.Get(model.Id);
            entity.Title = model.Title;
            entity.Content = model.Content;
            await _transparencyPortalGeneralService.Update(entity);
            return Ok();
        }

        [HttpGet("archivos/get")]
        public async Task<IActionResult> GetGeneralFiles()
        {
            var information = await _transparencyPortalGeneralService.GetFirstByType(ConstantHelpers.TRANSPARENCYPORTALGENERAL.POSTGRADUATE);

            var sentParamenters = _dataTablesService.GetSentParameters();
            var data = await _transparencyPortalGeneralFileService.GetDataTable(sentParamenters, information.Id);

            return Ok(data);
        }

        [HttpPost("archivos/agregar")]
        public async Task<IActionResult> AddGeneralFile(GeneralFileViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Por favor, revise la información ingresada");

            var information = await _transparencyPortalGeneralService.GetFirstByType(ConstantHelpers.TRANSPARENCYPORTALGENERAL.POSTGRADUATE);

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
                TransparencyPortalGeneralId = information.Id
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

        [HttpPost("archivos/editar")]
        public async Task<IActionResult> UpdateGeneralFile(GeneralFileViewModel model)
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

            await _transparencyPortalGeneralFileService.Update(file);
            return Ok();
        }

        [HttpPost("archivos/eliminar")]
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

        [HttpGet("archivos/descargar/{id}")]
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
