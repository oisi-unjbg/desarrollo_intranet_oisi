// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.CORE.Extensions;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.TREASURY + "," + ConstantHelpers.ROLES.TREASURY_CHIEF + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.TREASURY_OPERATOR)]
    [Area("Report")]
    [Route("reportes/ingresos-facultad/detallado")]
    public class FacultyDetailedIncomeController : BaseController
    {
        private readonly IFacultyService _facultyService;
        public FacultyDetailedIncomeController(IDataTablesService dataTablesService,
             IFacultyService facultyService) : base(dataTablesService)
        {
            _facultyService = facultyService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid? facultyId, string startDate, string endDate, int type)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _facultyService.GetFacultyDetailedIncomesDatatable(sentParameters, start, end, type, facultyId);
            return Ok(result);
        }

        [HttpGet("reporte-excel")]
        public async Task<IActionResult> DownloadExcelReport(Guid? facultyId, string startDate, string endDate, int type, string search)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var data = await _facultyService.GetFacultyDetailedIncomesData(start, end, type, facultyId);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Serie");
            dt.Columns.Add("Recibo");
            dt.Columns.Add("Fecha pago");
            dt.Columns.Add("Total");
            dt.Columns.Add("Descripción");
            dt.Columns.Add("Clasificador");
            dt.Columns.Add("Documento");
            dt.Columns.Add("Nombres");
            dt.Columns.Add("Código");
            dt.Columns.Add("Facultad");
            dt.Columns.Add("Cajero");

            foreach (var item in data.OrderBy(x => x.Date).ThenBy(x => x.FullName).ToList())
            {
                dt.Rows.Add(item.Series, item.Number, item.Date, item.Total, item.Description, item.Classifier, item.Document, item.FullName, item.FacultyCode, item.FacultyName, item.Cashier);
            }

            dt.AcceptChanges();

            var fileName = $"Ingresos Detallados Facultad.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Reporte de Ingresos Detallados por Facultad", null, 11);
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
