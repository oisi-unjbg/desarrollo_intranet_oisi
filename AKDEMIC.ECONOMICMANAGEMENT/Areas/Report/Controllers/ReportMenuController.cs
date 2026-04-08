// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Area("Report")]
    public class ReportMenuController : Controller
    {
        [HttpGet("reportes/menu/pagos-deudas")]
        public IActionResult PaymentReportMenu()
        {
            return View();
        }

        [HttpGet("reportes/menu/ingresos")]
        public IActionResult IncomeReportMenu()
        {
            return View();
        }

        [HttpGet("reportes/menu/recibos")]
        public IActionResult InvoiceReportMenu()
        {
            return View();
        }
    }
}
