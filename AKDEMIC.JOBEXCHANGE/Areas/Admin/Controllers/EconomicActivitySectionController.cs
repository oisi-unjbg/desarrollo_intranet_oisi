// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.EconomicActivitySectionViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/actividad-economica-seccion")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN)]
    public class EconomicActivitySectionController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IEconomicActivitySectionService _economicActivitySectionService;
        private readonly IEconomicActivityDivisionService _economicActivityDivisionService;

        public EconomicActivitySectionController(
            IDataTablesService dataTablesService,
            IEconomicActivitySectionService economicActivitySectionService,
            IEconomicActivityDivisionService economicActivityDivisionService
        )
        {
            _dataTablesService = dataTablesService;
            _economicActivitySectionService = economicActivitySectionService;
            _economicActivityDivisionService = economicActivityDivisionService;
        }

        #region PorSeccion
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _economicActivitySectionService.GetAllDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Save(EconomicActivitySectionViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            string trimCode = viewModel.Code.Trim();

            if (await _economicActivitySectionService.AnyByCode(trimCode)) return BadRequest("Ya existe una actividad económica por sección con este código");

            var economicActivitySection = new EconomicActivitySection
            {
                Code = trimCode,
                Name = viewModel.Name
            };

            await _economicActivitySectionService.Insert(economicActivitySection);

            return Ok();
        }

        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Get(Guid id)
        {
            var economicActivitySection = await _economicActivitySectionService.Get(id);

            if (economicActivitySection == null) return BadRequest();

            var result = new
            {
                economicActivitySection.Id,
                economicActivitySection.Code,
                economicActivitySection.Name
            };

            return Ok(result);
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(EconomicActivitySectionEditViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            string trimCode = viewModel.Code.Trim();

            if (await _economicActivitySectionService.AnyByCode(trimCode, viewModel.Id)) return BadRequest("Ya existe una actividad económica por sección con este código");

            var economicActivitySection = await _economicActivitySectionService.Get(viewModel.Id);

            economicActivitySection.Code = trimCode;
            economicActivitySection.Name = viewModel.Name;

            await _economicActivitySectionService.Update(economicActivitySection);

            return Ok();
        }


        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var economicActivitySection = await _economicActivitySectionService.Get(id);
            if (economicActivitySection == null) return BadRequest("No se encontró la actividad económica por sección");

            await _economicActivitySectionService.Delete(economicActivitySection);
            return Ok();
        }
        #endregion

        #region Por División

        [HttpGet("{id}/divisiones")]
        public async Task<IActionResult> EconomicActivityDivisions(Guid id)
        {
            var economicActivitySection = await _economicActivitySectionService.Get(id);

            if (economicActivitySection == null) return RedirectToAction("Index");

            var result = new EconomicActivitySectionEditViewModel
            {
                Id = economicActivitySection.Id,
                Code = economicActivitySection.Code,
                Name = economicActivitySection.Name
            };

            return View(result);
        }

        [HttpGet("{id}/divisiones/datatable/get")]
        public async Task<IActionResult> GetDivisionsDatatable(Guid id, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _economicActivityDivisionService.GetAllDatatable(sentParameters, id, searchValue);
            return Ok(result);
        }

        [HttpPost("division/agregar")]
        public async Task<IActionResult> SaveDivision(EconomicActivityDivisionViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var economicActivitySection = await _economicActivitySectionService.Get(viewModel.EconomicActivitySectionId);
            if (economicActivitySection == null) return BadRequest("No se encontró la actividad económica por sección");

            string trimCode = viewModel.Code.Trim();

            if (await _economicActivityDivisionService.AnyByCode(trimCode)) return BadRequest("Ya existe una actividad económica por división con este código");

            var economicActivityDivision = new EconomicActivityDivision
            {
                Code = trimCode,
                Name = viewModel.Name,
                EconomicActivitySectionId = economicActivitySection.Id
            };

            await _economicActivityDivisionService.Insert(economicActivityDivision);

            return Ok();
        }

        [HttpGet("division/{id}/detalle")]
        public async Task<IActionResult> GetEconomicActivityDivisioDetail(Guid id)
        {
            var economicActivityDivision = await _economicActivityDivisionService.Get(id);

            if (economicActivityDivision == null) return BadRequest();

            var result = new
            {
                economicActivityDivision.Id,
                economicActivityDivision.Code,
                economicActivityDivision.Name,
                economicActivityDivision.EconomicActivitySectionId
            };

            return Ok(result);
        }

        [HttpPost("division/actualizar")]
        public async Task<IActionResult> UpdateDivision(EconomicActivityDivisionEditViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            string trimCode = viewModel.Code.Trim();

            if (await _economicActivityDivisionService.AnyByCode(trimCode, viewModel.Id)) return BadRequest("Ya existe una actividad económica por división con este código");

            var economicActivityDivision = await _economicActivityDivisionService.Get(viewModel.Id);

            economicActivityDivision.Code = trimCode;
            economicActivityDivision.Name = viewModel.Name;

            await _economicActivityDivisionService.Update(economicActivityDivision);

            return Ok();
        }


        [HttpPost("division/eliminar")]
        public async Task<IActionResult> DeleteDivision(Guid id)
        {
            var economicActivityDivision = await _economicActivityDivisionService.Get(id);
            if (economicActivityDivision == null) return BadRequest("No se encontró la actividad económica por división");

            await _economicActivityDivisionService.Delete(economicActivityDivision);
            return Ok();
        }

        #endregion




    }
}
