// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.TREASURY + "," + ConstantHelpers.ROLES.TREASURY_OPERATOR)]
    [Area("Report")]
    [Route("reportes/pagos-estudiantes")]
    public class StudentPaymentController : BaseController
    {
        private readonly IPaymentService _paymentService;

        public StudentPaymentController(IDataTablesService dataTablesService,
            IPaymentService paymentService) : base(dataTablesService)
        {
            _paymentService = paymentService;
        }
        /// <summary>
        /// Retorna la vista inicial del reporte de pagos de estudiantes
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Retorna la lista de pagos realizados por los estudiantes
        /// </summary>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <param name="conceptId">Id del concepto</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Retorna la lista de ingresos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string startDate, string endDate, Guid? conceptId, string search, byte? type)
        {
            var parameters = _dataTablesService.GetSentParameters();
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var result = await _paymentService.GetStudentPaymentDatatable(parameters, start, end, conceptId, User, type, search);

            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte de pagos de estudiantes en formato Excel
        /// </summary>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <param name="conceptId">Id del concepto</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("reporte-excel")]
        public async Task<IActionResult> DownloadExcelReport(string startDate, string endDate, Guid? conceptId, string search, byte? type)
        {
            //var start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            //var end = ConvertHelpers.DatepickerToUtcDateTime(endDate);
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var payments = await _paymentService.GetStudentPaymentData(start, end, conceptId, User, type, search);
            payments = payments.OrderBy(x => x.Date).ToList();

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Nombre completo");
            dt.Columns.Add("Escuela profesional");
            dt.Columns.Add("Tipo");
            dt.Columns.Add("Concepto de pago");
            dt.Columns.Add("Monto");
            dt.Columns.Add("Recibo / Operación");
            dt.Columns.Add("Fecha de pago");

            foreach (var item in payments)
                dt.Rows.Add(
                    item.User,
                    item.FullName,
                    item.Career,
                    item.Type,
                    item.Concept,
                    item.Amount,
                    item.Invoice,
                    item.Date.ToLocalDateFormat()
                    );

            dt.AcceptChanges();

            var fileName = $"Pagos estudiantes {startDate}-{endDate}.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Reporte de Pagos de Estudiantes", null, 8);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

    }
}
