// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Data;
using System.IO;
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
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.TREASURY)]
    [Area("Report")]
    [Route("reportes/recibos-anulados")]
    public class AnnulledInvoiceController : BaseController
    {
        private readonly IInvoiceService _invoiceService;

        public AnnulledInvoiceController(IDataTablesService dataTablesService,
            IInvoiceService invoiceService) : base(dataTablesService)
        {
            _invoiceService = invoiceService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(string startDate, string endDate, string userId = null)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _invoiceService.GetAnnulledInvoiceReportDatatable(sentParameters, start, end, userId);

            return Ok(result);
        }

        [HttpGet("reporte-excel")]
        public async Task<IActionResult> GetExcelReport(string startDate, string endDate, string userId = null)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var data = await _invoiceService.GetAnnulledInvoiceReportData(start, end, userId);

            var dt = new DataTable
            {
                TableName = "REPORTE RECIBOS ANULADOS"
            };

            dt.Columns.Add("Recibo");
            dt.Columns.Add("Fecha");
            dt.Columns.Add("Cliente");
            dt.Columns.Add("Total");
            dt.Columns.Add("Cajero");

            foreach (var item in data)
            {
                dt.Rows.Add(
                    item.Invoice,
                    item.Date,
                    item.Client,
                    item.Total,
                    item.Cashier
                    );
            }

            dt.AcceptChanges();

            var fileName = $"Recibos Anulados.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);

                ws.Row(1).InsertRowsAbove(6);

                ws.Cell(2, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                ws.Cell(2, 1).Style.Font.FontSize = 12;
                ws.Cell(2, 1).Style.Font.Bold = true;
                ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Range($"A2:E2").Merge();

                ws.Cell(3, 1).Value = "Reporte de Recibos Anulados";
                ws.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Range($"A3:E3").Merge();

                var dateText = $"{start.ToLocalDateFormat()} - {end.ToLocalDateFormat()}";
                ws.Cell(4, 1).Value = dateText;
                ws.Cell(4, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(4, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Range($"A4:E4").Merge();

                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }

        }

    }
}
