// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + CORE.Helpers.ConstantHelpers.ROLES.PROCUREMENTS_UNIT)]
    [Area("Report")]
    [Route("reportes/proveedores-por-rubro")]
    public class SupplierCategoryController : BaseController
    {
        private readonly ISupplierCategoryService _supplierCategoryService;

        public SupplierCategoryController(
            UserManager<ApplicationUser> userManager,
             IDataTablesService dataTablesService,
             ISupplierCategoryService supplierCategoryService
         ) : base(userManager, dataTablesService)
        {
            _supplierCategoryService = supplierCategoryService;
        }
        /// <summary>
        /// Vista del reporte de proveedores por rubro
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorrna la lista de proveedores registrados
        /// </summary>
        /// <param name="searchValue">Término a filtrar</param>
        /// <param name="supplierCategoryId">Id de categoría de proveedor</param>
        /// <returns></returns>
        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetTeachers(string searchValue,Guid? supplierCategoryId = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _supplierCategoryService.GetSuppliersReportDatatable(sentParameters, supplierCategoryId, searchValue);
            return Ok(result);
        }
    }
}
