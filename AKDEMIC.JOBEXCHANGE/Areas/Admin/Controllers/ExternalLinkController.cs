// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.ExternalLinkViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN)]
    [Area("Admin")]
    [Route("admin/gestion-enlaces-externos")]
    public class ExternalLinkController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IExternalLinkService _externalLinkService;

        public ExternalLinkController(
            IDataTablesService dataTablesService,
            ICloudStorageService cloudStorageService,
            IExternalLinkService externalLinkService
        ) : base(cloudStorageService)
        {
            _dataTablesService = dataTablesService;
            _externalLinkService = externalLinkService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(int type = -1, string searchValue = null)
        {
            int? typeValue = null;

            if (type != -1) typeValue = type;

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _externalLinkService.GetDatatable(sentParameters, typeValue, searchValue);
            return Ok(result);
        }

        [HttpGet("agregar")]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost("crear")]
        public async Task<IActionResult> CreateExternalLink(ExternalLinkViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest("Revise el formulario");

            string imagePath = "";
            if (viewModel.ImageFile != null)
            {
                if (viewModel.ImageFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.IMAGE.GENERIC)
                {
                    return BadRequest($"El tamaño del archivo '{viewModel.ImageFile.FileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.IMAGE.GENERIC / 1024 / 1024}MB");
                }

                if (!viewModel.ImageFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.IMAGE.GENERIC))
                {
                    return BadRequest($"El contenido del archivo '{viewModel.ImageFile.FileName}' es inválido");
                }
                string extension = Path.GetExtension(viewModel.ImageFile.FileName);
                imagePath = await _cloudStorageService.UploadFile(viewModel.ImageFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.EXTERNALLINK_PICTURE,
                    extension, ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }

            if (!ConstantHelpers.EXTERNAL_LINK.TYPE.VALUES.ContainsKey(viewModel.Type))
                return BadRequest("Debe elegir un tipo de enlace externo valido");

            var externalLink = new ExternalLink
            {
                Description = viewModel.Description,
                ExternalUrl = viewModel.ExternalUrl,
                Type = viewModel.Type,
                ImageUrl = imagePath,
            };

            await _externalLinkService.Insert(externalLink);

            return Ok(externalLink.Id);
        }

        [HttpGet("{id}/editar")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var externalLink = await _externalLinkService.Get(id);

            if (externalLink == null) return RedirectToAction("Index");

            var model = new ExternalLinkEditViewModel
            {
                Id = externalLink.Id,
                Description = externalLink.Description,
                ImageUrl = externalLink.ImageUrl,
                ExternalUrl = externalLink.ExternalUrl,
                Type = externalLink.Type,
            };

            return View(model);
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> UpdateExternalLink(ExternalLinkEditViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest("Revise el formulario");

            var externalLink = await _externalLinkService.Get(viewModel.Id);

            if (externalLink == null) return BadRequest("Sucedio un error");

            string imagePath = externalLink.ImageUrl;
            if (viewModel.ImageFile != null)
            {
                if (viewModel.ImageFile.Length > ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.IMAGE.GENERIC)
                {
                    return BadRequest($"El tamaño del archivo '{viewModel.ImageFile.FileName}' excede el límite de {ConstantHelpers.DOCUMENTS.FILE_SIZE_BYTES.IMAGE.GENERIC / 1024 / 1024}MB");
                }

                if (!viewModel.ImageFile.HasContentType(ConstantHelpers.DOCUMENTS.MIME_TYPE.IMAGE.GENERIC))
                {
                    return BadRequest($"El contenido del archivo '{viewModel.ImageFile.FileName}' es inválido");
                }
                string extension = Path.GetExtension(viewModel.ImageFile.FileName);
                imagePath = await _cloudStorageService.UploadFile(viewModel.ImageFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.EXTERNALLINK_PICTURE,
                    extension, ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }

            if (!ConstantHelpers.EXTERNAL_LINK.TYPE.VALUES.ContainsKey(viewModel.Type))
                return BadRequest("Debe elegir un tipo de enlace externo valido");

            externalLink.Description = viewModel.Description;
            externalLink.ExternalUrl = viewModel.ExternalUrl;
            externalLink.Type = viewModel.Type;
            externalLink.ImageUrl = imagePath;

            await _externalLinkService.Update(externalLink);

            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> DeleteExternalLink(Guid id)
        {
            var externalLink = await _externalLinkService.Get(id);

            if (externalLink == null) return BadRequest("Sucedio un error");

            await _externalLinkService.Delete(externalLink);

            return Ok();
        }
    }
}
