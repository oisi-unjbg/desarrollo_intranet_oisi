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
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.DidacticalMaterialViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/material-didactico")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN)]
    public class DidacticalMaterialController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IDidacticalMaterialService _didacticalMaterialService;
        private readonly IDidacticalMaterialFileService _didacticalMaterialFileService;

        public DidacticalMaterialController(
            IDataTablesService dataTablesService,
            IDidacticalMaterialService didacticalMaterialService,
            IDidacticalMaterialFileService didacticalMaterialFileService,
            IOptions<CloudStorageCredentials> storageCredentials)
        {
            _dataTablesService = dataTablesService;
            _didacticalMaterialService = didacticalMaterialService;
            _didacticalMaterialFileService = didacticalMaterialFileService;
            _storageCredentials = storageCredentials;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _didacticalMaterialService.GetAllDidacticalMaterialsDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        [HttpPost("guardar/post")]
        public async Task<IActionResult> Add(DidacticalMaterialViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest("Revise el formulario");

            var didacticalMaterial = new DidacticalMaterial
            {
                Title = viewModel.Title
            };

            await _didacticalMaterialService.Insert(didacticalMaterial);

            return Ok();
        }

        [HttpPost("actualizar/post")]
        public async Task<IActionResult> Update(DidacticalMaterialEditViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest("Revise el formulario");

            var didacticalMaterial = await _didacticalMaterialService.Get(viewModel.DidacticalMaterialId);

            if (didacticalMaterial == null)
                return BadRequest("Sucedio un error");

            didacticalMaterial.Title = viewModel.Title;
            didacticalMaterial.Description = viewModel.Description;

            await _didacticalMaterialService.Update(didacticalMaterial);

            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var didacticalMaterial = await _didacticalMaterialService.Get(id);

            if (didacticalMaterial == null)
                return BadRequest("Sucedio un error");

            await _didacticalMaterialService.Delete(didacticalMaterial);

            return Ok();
        }


        [HttpGet("{id}/editar")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var didacticalMaterial = await _didacticalMaterialService.Get(id);

            var model = new DidacticalMaterialEditViewModel
            {
                DidacticalMaterialId = didacticalMaterial.Id,
                Title = didacticalMaterial.Title,
                Description = didacticalMaterial.Description
            };

            return View(model);
        }

        [HttpGet("{id}/archivos/datatable/get")]
        public async Task<IActionResult> GetFilesDatatable(Guid id,string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _didacticalMaterialFileService.GetAllDidacticalMaterialFilesDatatable(sentParameters, id, searchValue);
            return Ok(result);
        }

        [HttpPost("archivos/crear")]
        public async Task<IActionResult> CreateFile(DidacticalMaterialFileViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest("Revise el formulario");

            if (viewModel.File == null)
                return BadRequest("Debe ingresar un archivo");

            var didacticalMaterial = await _didacticalMaterialService.Get(viewModel.DidacticalMaterialId);

            if (didacticalMaterial == null) return BadRequest("Sucedió un error");

            var storage = new CloudStorageService(_storageCredentials);

            var fileUrl = await storage.UploadFile(viewModel.File.OpenReadStream(),
                CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.DIDACTICAL_MATERIAL, Path.GetExtension(viewModel.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);

            var didacticalMaterialFile = new DidacticalMaterialFile
            {
                Name = viewModel.Name,
                FilePath = fileUrl,
                DidacticalMaterialId = didacticalMaterial.Id
            };

            await _didacticalMaterialFileService.Insert(didacticalMaterialFile);

            return Ok();
        }

        [HttpPost("archivos/eliminar")]
        public async Task<IActionResult> DeleteFile(Guid id)
        {
            var didacticalMaterialFile = await _didacticalMaterialFileService.Get(id);

            if (didacticalMaterialFile == null)
                return BadRequest("Sucedio un error");

            await _didacticalMaterialFileService.Delete(didacticalMaterialFile);

            return Ok();
        }
    }
}
