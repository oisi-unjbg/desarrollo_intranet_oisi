// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.ProcurementsOffice.ViewModels.SupplierCategoryViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.ProcurementsOffice.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.PROCUREMENTS_UNIT + "," + CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("ProcurementsOffice")]
    [Route("oficinaadquisicion/rubro-proveedor")]
    public class SupplierCategoryController : BaseController
    {
        private readonly ISupplierCategoryService _supplierCategoryService;

        public SupplierCategoryController(
            IDataTablesService dataTablesService,
            ISupplierCategoryService supplierCategoryService
        ) : base(dataTablesService)
        {
            _supplierCategoryService = supplierCategoryService;
        }


        public IActionResult Index() => View();

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _supplierCategoryService.GetSupplierCategoriesDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(SupplierCategoryViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            string trimName = viewModel.Name.Trim();

            if (await _supplierCategoryService.AnyByName(trimName)) return BadRequest("Ya existe rubro con este Nombre");

            var supplierCategory = new SupplierCategory
            {
                Name = trimName
            };

            await _supplierCategoryService.Insert(supplierCategory);

            return Ok();
        }

        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Get(Guid id)
        {
            var supplierCategory = await _supplierCategoryService.Get(id);
            return Ok(supplierCategory);
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(SupplierCategoryViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            string trimName = viewModel.Name.Trim();

            if (await _supplierCategoryService.AnyByName(trimName, viewModel.Id)) return BadRequest("Ya existe rubro con este Nombre");

            var supplierCategory = await _supplierCategoryService.Get(viewModel.Id);

            supplierCategory.Name = trimName;

            await _supplierCategoryService.Update(supplierCategory);

            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var supplierCategory = await _supplierCategoryService.Get(id);
            await _supplierCategoryService.Delete(supplierCategory);
            return Ok();
        }
    }
}
