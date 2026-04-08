// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Report.Controllers
{
    [Authorize(Roles = 
        ConstantHelpers.ROLES.SUPERADMIN + "," + 
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.ADMINISTRATIVE_ASSISTANT + "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.VICERRECTOR)]
    [Area("Report")]
    [Route("reporte/convalidaciones")]
    public class CourseRecognitionController : BaseController
    {
        private readonly IAcademicHistoryService _academicHistoryService;

        public CourseRecognitionController(IDataTablesService dataTablesService,
            IAcademicHistoryService academicHistoryService) : base(dataTablesService)
        {
            _academicHistoryService = academicHistoryService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetStudents(Guid termId, Guid? facultyId, Guid? careerId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _academicHistoryService.GetCourseRecognitionReportDatatable(sentParameters, termId, facultyId, careerId);
            return Ok(result);
        }

        [HttpGet("reporte-excel")]
        public async Task<IActionResult> DownloadExcelReport(Guid termId, Guid? facultyId, Guid? careerId)
        {
            var academicHistories = await _academicHistoryService.GetCourseRecognitionReportData(termId, facultyId, careerId);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Periodo");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Código");
            dt.Columns.Add("Nombre completo");
            dt.Columns.Add("Cod. Curso");
            dt.Columns.Add("Curso");
            dt.Columns.Add("Nota");
            dt.Columns.Add("Observaciones");

            foreach (var item in academicHistories.OrderBy(x => x.Career).ThenBy(x => x.UserName).ToList())
                dt.Rows.Add(item.Term, item.Career, item.UserName, item.FullName, item.CourseCode, item.CourseName, item.Grade > 0 ? item.Grade.ToString("0.##") : "-", item.Observations);

            dt.AcceptChanges();

            var fileName = $"Reporte Convalidaciones.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Convalidaciones", null, 8);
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
