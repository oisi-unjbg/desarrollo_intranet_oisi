// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.AgreementTypeViewModels;
using AKDEMIC.ACADEMICEXCHANGE.Controllers;
using AKDEMIC.ACADEMICEXCHANGE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.AcademicExchange;
using AKDEMIC.SERVICE.Services.AcademicExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Controllers
{
    [Area("admin")]
    [Route("admin/tipos-convenios")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_EXCHANGE_ADMIN)]
    public class AgreementTypeController : BaseController
    {
        private readonly IAgreementTypeService _agreementTypeService;

        public AgreementTypeController(IDataTablesService dataTablesService,
            IAgreementTypeService agreementTypeService) : base(dataTablesService)
        {
            _agreementTypeService = agreementTypeService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(string search = null)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _agreementTypeService.GetDataDatatable(parameters, search);
            return Ok(result);
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Create(AgreementTypeViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Debe completar la información requerida");
            var type = new AgreementType
            {
                Code = model.Code,
                Name = model.Name
            };
            await _agreementTypeService.Insert(type);

            return Ok();
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(AgreementTypeViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Debe completar la información requerida");

            var type = await _agreementTypeService.Get(model.Id);
            type.Code = model.Code;
            type.Name = model.Name;
            await _agreementTypeService.Update(type);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _agreementTypeService.DeleteById(id);
            return Ok();
        }

    }
}
