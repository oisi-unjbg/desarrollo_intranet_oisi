// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.TREASURY + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + ConstantHelpers.ROLES.INCOMES + "," + ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.BANK_COLLECTION + "," + ConstantHelpers.ROLES.TREASURY_OPERATOR)]
    [Area("Report")]
    [Route("reportes/carga-banco")]
    public class BankLoadController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IPaymentService _paymentService;

        public BankLoadController(IPaymentService paymentService,
          IDataTablesService dataTablesService)
        {
            _paymentService = paymentService;
            _dataTablesService = dataTablesService;
        }
        /// <summary>
        /// Vista del reporte de archivos de banco cargados en fechas
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de meses y su estado de pagos cargados
        /// </summary>
        /// <param name="year">Año</param>
        /// <returns>Objeto con la lista de meses</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(int year)
        {
            var result = await _paymentService.GetBankLoadDatatableReport(year);
            return Ok(result);
        }
        /// <summary>
        /// Retorna el detalle de ingresos del mes indicado
        /// </summary>
        /// <param name="year">Año</param>
        /// <param name="month">Número del mes</param>
        /// <returns>Objeto con lista de ingresos</returns>
        [HttpGet("mes/detalle/get")]
        public async Task<IActionResult> GetMonthDetail(int year, int month)
        {
            var result = await _paymentService.GetBankLoadFullCalendar(year, month);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de años con ingresos registrados
        /// </summary>
        /// <returns>Objeto con lista de ingresos</returns>
        [HttpGet("anios/get")]
        public async Task<IActionResult> GetYears()
        {
            var result = await _paymentService.GetBankLoadYearsSelect2();
            return Ok(result);
        }
    }
}
