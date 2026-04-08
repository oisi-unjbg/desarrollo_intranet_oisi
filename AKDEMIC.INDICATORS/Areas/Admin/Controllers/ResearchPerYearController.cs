// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Indicators;
using AKDEMIC.INDICATORS.Areas.Admin.Models.ResearchPerYearViewModels;
using AKDEMIC.INDICATORS.Controllers;
using AKDEMIC.SERVICE.Services.Indicators.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INDICATORS.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INDICATORS_ADMIN)]
    [Area("Admin")]
    [Route("admin/investigaciones-revistas")]
    public class ResearchPerYearController : BaseController
    {
        private readonly IResearchPerYearService _researchPerYearService;
        public ResearchPerYearController(IDataTablesService dataTablesService,
            IResearchPerYearService researchPerYearService) : base(dataTablesService)
        {
            _researchPerYearService = researchPerYearService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get()
        {

            var sentParamters = _dataTablesService.GetSentParameters();
            var result = await _researchPerYearService.GetDatatable(sentParamters);

            return Ok(result);
        }

        [HttpPost("crear")]
        public async Task<IActionResult> Create(ResearchPerYearViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Revise la información ingresada");

            if (await _researchPerYearService.AnyByYear(model.Year))
                return BadRequest("Ya existe la información en el año indicado");

            var researchPerYear = new ResearchPerYear
            {
                Year = model.Year,
                PublishedResearch = model.Published,
                TotalInvestigations = model.Total,
            };

            await _researchPerYearService.Insert(researchPerYear);
            return Ok();
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(ResearchPerYearViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Revise la información ingresada");

            if (await _researchPerYearService.AnyByYear(model.Year, model.Id))
                return BadRequest("Ya existe la información en el año indicado");

            var researchPerYear = await _researchPerYearService.Get(model.Id);

            researchPerYear.Year = model.Year;
            researchPerYear.PublishedResearch = model.Published;
            researchPerYear.TotalInvestigations = model.Total;

            await _researchPerYearService.Update(researchPerYear);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _researchPerYearService.DeleteById(id);
            return Ok();
        }
    }
}
