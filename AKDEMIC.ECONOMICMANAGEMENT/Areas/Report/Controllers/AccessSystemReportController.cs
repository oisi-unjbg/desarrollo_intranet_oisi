// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.PROCUREMENTS_UNIT)]
    [Area("Report")]
    [Route("admin/accesos-sistema")]
    public class AccessSystemReportController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IStudentService _studentService;

        public AccessSystemReportController(IDataTablesService dataTablesService,
            IUserService userService,
            IStudentService studentService)
        {
            _dataTablesService = dataTablesService;
            _studentService = studentService;
        }
        /// <summary>
        /// Vista del reporte de accesos al sistema
        /// </summary>
        /// <returns>Vista inicial del controlador</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna el reporte de accesos registrados en el sistema de Tesoreria
        /// </summary>
        /// <param name="roleType">Tipo de rol</param>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de accesos</returns>
        [HttpGet("reporte-accesos-sistema-listado")]
        public async Task<ActionResult> AccessSystemReportDatatable(byte roleType, string startDate = null, string endDate = null, string search = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetUserLoginStudentsDatatable(sentParameters, ConstantHelpers.SYSTEMS.ECONOMICMANAGEMENT, roleType, startDate, endDate, search);
            return Ok(result);
        }
    }
}
