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
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Report.Controllers
{
    [Authorize(Roles = 
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY+ "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_RECORD + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.DEAN + "," + ConstantHelpers.ROLES.VICERRECTOR)]
    [Area("Report")]
    [Route("reporte/cumplimiento-aforo")]
    public class NoCapacityFullfilmentController : BaseController
    {
        private readonly ISectionService _sectionService;

        public NoCapacityFullfilmentController(IDataTablesService dataTablesService,
            ISectionService sectionService) : base(dataTablesService)
        {
            _sectionService = sectionService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid termId, Guid? careerId, int capacity)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _sectionService.GetCapacityFullfilmentReportDatatable(sentParameters, termId, careerId, capacity, User);

            return Ok(result);
        }

        [HttpGet("reporte-excel")]
        public async Task<IActionResult> DownloadExcelReport(Guid termId, Guid? careerId, int capacity)
        {
            var sections = await _sectionService.GetCapacityFullfilmentReportData(termId, careerId, capacity, User);

            var dt = new DataTable
            {
                TableName = "Reporte Aforo"
            };

            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Curso");
            dt.Columns.Add("Código");
            dt.Columns.Add("Estudiantes");

            foreach (var item in sections.OrderBy(x => x.Career).ThenBy(x => x.Course).ThenBy(x => x.Code).ToList())
                dt.Rows.Add(item.Career, item.Course, item.Code, item.Students);

            dt.AcceptChanges();

            var fileName = $"Reporte Cumplimiento Aforo.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Secciones", null, 4);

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
