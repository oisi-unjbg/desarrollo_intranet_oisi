// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ESCALAFON.Areas.Report.Controllers
{
    //[Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN )]
    //[Area("SystemReport")]
    //[Route("admin/accesos-sistema")]
    //public class AccessSystemReportController : BaseController
    //{
    //    private readonly IDataTablesService _dataTablesService;
    //    private readonly IStudentService _studentService;

    //    public AccessSystemReportController(IDataTablesService dataTablesService,
    //        IUserService userService,
    //        IStudentService studentService)
    //    {
    //        _dataTablesService = dataTablesService;
    //        _studentService = studentService;
    //    }

    //    /// <summary>
    //    /// Obtiene la vista inicial para el reporte
    //    /// </summary>
    //    /// <returns></returns>
    //    public IActionResult Index()
    //    {
    //        return View();
    //    }

    //    /// <summary>
    //    /// Obtiene una lista de los usuarios con fechas de acceso al sistema
    //    /// </summary>
    //    /// <param name="roleType">Tipo de rol</param>
    //    /// <param name="startDate">Fecha de inicio de busqueda</param>
    //    /// <param name="endDate">Fecha de fin de busqueda</param>
    //    /// <param name="search">Texto de busqueda</param>
    //    /// <returns>Retorna un objeto que contiene la estructura de una tabla</returns>
    //    [HttpGet("reporte-accesos-sistema-listado")]
    //    public async Task<ActionResult> AccessSystemReportDatatable(byte roleType, string startDate = null, string endDate = null, string search = null)
    //    {
    //        var sentParameters = _dataTablesService.GetSentParameters();
    //        var result = await _studentService.GetUserLoginStudentsDatatable(sentParameters, ConstantHelpers.SYSTEMS.SCALE, roleType, startDate, endDate, search);
    //        return Ok(result);
    //    }
    //}
}
