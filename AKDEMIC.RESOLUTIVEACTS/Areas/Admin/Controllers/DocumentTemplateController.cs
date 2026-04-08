// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.RESOLUTIVEACTS.Areas.Admin.ViewModels.DocumentTemplate;
using AKDEMIC.RESOLUTIVEACTS.Controllers;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.RESOLUTIVEACTS.Areas.Admin.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.RESOLUTIVE_ACTS_DIRECTOR + "," +
        ConstantHelpers.ROLES.LEGAL_SECREATARY)]
    [Area("Admin")]
    [Route("admin/plantillas-documentos")]
    public class DocumentTemplateController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IDocumentTemplateService _documentTemplateService;

        public DocumentTemplateController(
            IDataTablesService dataTablesService,
            IDocumentTemplateService documentTemplateService
            )
        {
            _dataTablesService = dataTablesService;
            _documentTemplateService = documentTemplateService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _documentTemplateService.GetDatatable(sentParameters, search, ConstantHelpers.SYSTEMS.RESOLUTIVE_ACTS);
            return Ok(result);
        }

        [HttpGet("agregar")]
        public IActionResult Add()
            => View();

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(DocumentTemplateViewModel model)
        {
            var entity = new DocumentTemplate
            {
                Name = model.Name,
                Html = model.Html,
                System = ConstantHelpers.SYSTEMS.RESOLUTIVE_ACTS
            };

            await _documentTemplateService.Insert(entity);
            return Ok();
        }

        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var entity = await _documentTemplateService.Get(id);
            var model = new DocumentTemplateViewModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Html = entity.Html
            };

            return View(model);
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(DocumentTemplateViewModel model)
        {
            var entity = await _documentTemplateService.Get(model.Id.Value);

            entity.Name = model.Name;
            entity.Html = model.Html;

            await _documentTemplateService.Update(entity);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _documentTemplateService.DeleteById(id);
            return Ok();
        }
    }
}
