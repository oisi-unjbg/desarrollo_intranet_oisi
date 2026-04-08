// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.AgreementTemplateViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN)]
    [Area("Admin")]
    [Route("admin/template-de-formato-convenio")]
    public class AgreementTemplateController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IAgreementTemplateService _agreementTemplateService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        public AgreementTemplateController(
            IDataTablesService dataTablesService,
            IAgreementTemplateService agreementTemplateService,
            IOptions<CloudStorageCredentials> storageCredentials
        )
        {
            _dataTablesService = dataTablesService;
            _agreementTemplateService = agreementTemplateService;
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
            var result = await _agreementTemplateService.GetAllAgreementTemplateDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(AgreementTemplateViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var filePath = "";
            try
            {
                var storage = new CloudStorageService(_storageCredentials);

                filePath = await storage.UploadFile(viewModel.File.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.AGREEMENTTEMPLATE_FILES,
                    Path.GetExtension(viewModel.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);
            }
            catch (Exception e)
            {
                return BadRequest("No se pudo subir el archivo");
            }

            var agreementTemplate = new AgreementTemplate
            {
                Title = viewModel.Title,
                FilePath = filePath
            };

            await _agreementTemplateService.Insert(agreementTemplate);

            return Ok();
        }

        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var agreementTemplate = await _agreementTemplateService.Get(id);
            var result = new
            {
                title = agreementTemplate.Title,
                id = agreementTemplate.Id
            };
            return Ok(result);
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Update(AgreementTemplateEditViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var agreementTemplate = await _agreementTemplateService.Get(viewModel.AgreementTemplateId);

            if (agreementTemplate == null) return BadRequest("Sucedio un error");

            if (viewModel.File != null)
            {
                var filePath = "";
                try
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    filePath = await storage.UploadFile(viewModel.File.OpenReadStream(), CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.AGREEMENTTEMPLATE_FILES,
                        Path.GetExtension(viewModel.File.FileName), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.JOBEXCHANGE);

                    agreementTemplate.FilePath = filePath;
                }
                catch (Exception e)
                {
                    return BadRequest("No se pudo subir el archivo");
                }
            }

            agreementTemplate.Title = viewModel.Title;

            await _agreementTemplateService.SaveChanges();

            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var agreementTemplate = await _agreementTemplateService.Get(id);

            if (agreementTemplate == null) return BadRequest("Sucedio un error");

            await _agreementTemplateService.Delete(agreementTemplate);

            return Ok();
        }
    }
}
