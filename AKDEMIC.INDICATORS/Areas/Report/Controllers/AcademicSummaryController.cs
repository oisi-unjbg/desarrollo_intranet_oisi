// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INDICATORS.Areas.Report.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.INDICATORS_ADMIN)]
    [Area("Report")]
    [Route("reporte/resumen-academico")]
    public class AcademicSummaryController : Controller
    {
        private readonly IAcademicSummariesService _academicSummariesService;
        public AcademicSummaryController(IAcademicSummariesService academicSummariesService)
        {
            _academicSummariesService = academicSummariesService;
        }

        public IActionResult Index() => View();


        [HttpGet("estudiantes-desaprobados/excel")]
        public async Task<IActionResult> DisapprovedStudentsByTermReport(int startYear, int endYear)
        {
            var termData = await _academicSummariesService.GetDisapprrovedStudentsByTerm(startYear, endYear);

            using (var wb = new XLWorkbook())
            {
                wb.Style.Font.FontName = "Arial";
                wb.Style.Font.FontSize = 9;

                var ws = wb.AddWorksheet("NRO ESTUDIANTES QUE NO APRO.");

                var totalColumns = 1 + termData.Count;

                var row = 1;

                ws.Column(1).Width = 20;
                row++;

                ws.Cell(row, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(row, 1).Style.Font.Bold = true;
                ws.Cell(row, 1).Style.Font.FontSize = 10;
                ws.Range(row, 1, row, totalColumns).Merge();
                row++;

                ws.Cell(row, 1).Value = "FORMATO DE PLANEAMIENTO";
                ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(row, 1).Style.Font.Bold = true;
                ws.Cell(row, 1).Style.Font.FontSize = 10;
                ws.Range(row, 1, row, totalColumns).Merge();
                row++;

                ws.Cell(row, 1).Value = "NÚMERO DE ESTUDIANTES QUE NO APROBARON NINGÚN CURSO";
                ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(row, 1).Style.Font.Bold = true;
                ws.Range(row, 1, row, totalColumns).Merge();
                row++;

                ws.Range(row, 1, row + 3, totalColumns).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                ws.Range(row, 1, row + 3, totalColumns).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                ws.Range(row, 1, row + 3, totalColumns).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                ws.Range(row, 1, row + 3, totalColumns).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                ws.Range(row, 1, row + 3, totalColumns).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                ws.Cell(row, 1).Value = "PERIODO ACADÉMICO";
                //ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                //ws.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);

                var column = 2;
                foreach (var item in termData)
                {
                    var yearRow = row;
                    ws.Cell(yearRow, column).Value = item.Term;
                    ws.Cell(yearRow, column).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell(yearRow, column).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Cell(yearRow, column).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                    yearRow++;

                    //range 1
                    ws.Cell(yearRow, column).Value = item.DisapprovedStudents;
                    yearRow++;

                    //range 2
                    ws.Cell(yearRow, column).Value = item.TotalStudents;
                    yearRow++;

                    //range 3
                    ws.Cell(yearRow, column).Value = item.TotalStudents > 0 ? item.DisapprovedStudents * 1.0 / item.TotalStudents : 0;
                    ws.Cell(yearRow, column).Style.NumberFormat.NumberFormatId = 10;
                    yearRow++;

                    column++;
                }
                row++;

                ws.Cell(row, 1).Value = "TOTAL DE ESTUDIANTES QUE NO APROBARON NINGÚN CURSO";
                ws.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                row++;

                ws.Cell(row, 1).Value = "TOTAL DE ESTUDIANTES";
                //ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                //ws.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                row++;

                ws.Cell(row, 1).Value = "PORCENTAJE DE ESTUDIANTES QUE NO APROBARON NINGÚN CURSO(%)";
                //ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                //ws.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                row++;

                var fileName = $"Reporte de Estudiantes sin Curso Aprobado.xlsx";
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                    return File(stream.ToArray(), "application/octet-stream", fileName);
                }
            }
        }


        [HttpGet("distribucion-por-tiempo")]
        public IActionResult StudentDistributionByTime() => View();

        [HttpGet("distribucion-por-tiempo/excel")]
        public async Task<IActionResult> StudentDistributionByTimeExcel(Guid termId)
        {
            var data = await _academicSummariesService.StudentDistributionByEnrolledTime(termId);

            using (var wb = new XLWorkbook())
            {
                wb.Style.Font.FontName = "Arial";
                wb.Style.Font.FontSize = 9;

                var ws = wb.AddWorksheet("EST. TIEMPO DE PERM.");

                var row = 1;

                ws.Column(1).Width = 50;
                row++;

                ws.Cell(row, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(row, 1).Style.Font.Bold = true;
                ws.Cell(row, 1).Style.Font.FontSize = 10;
                ws.Range(row, 1, row, 3).Merge();
                row++;

                ws.Cell(row, 1).Value = "FORMATO DE PLANEAMIENTO";
                ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(row, 1).Style.Font.Bold = true;
                ws.Cell(row, 1).Style.Font.FontSize = 10;
                ws.Range(row, 1, row, 3).Merge();
                row++;

                ws.Cell(row, 1).Value = "DISTRIBUCIÓN PORCENTUAL DE ESTUDIANTES POR TIEMPO DE PERMANENCIA EN LA UNIVERSIDAD";
                ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(row, 1).Style.Font.Bold = true;
                ws.Range(row, 1, row, 3).Merge();
                row++;

                ws.Range(row, 1, row + 5, 3).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                ws.Range(row, 1, row + 5, 3).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                ws.Range(row, 1, row + 5, 3).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                ws.Range(row, 1, row + 5, 3).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                ws.Range(row, 1, row + 5, 3).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                ws.Cell(row, 1).Value = "AÑOS DE PERMANENCIA EN LA UNIVERSIDAD";
                //ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                //ws.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);

                ws.Cell(row, 2).Value = "Total";
                ws.Cell(row, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(row, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(row, 2).Style.Fill.SetBackgroundColor(XLColor.LightGray);

                ws.Cell(row, 3).Value = "%";
                ws.Cell(row, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(row, 3).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(row, 3).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                row++;

                ws.Cell(row, 1).Value = "6 años o menos";
                if (data.SixYears > 0)
                {
                    ws.Cell(row, 2).Value = data.SixYears;
                    ws.Cell(row, 3).Value = data.SixYears * 1.0 / data.Total;
                    ws.Cell(row, 3).Style.NumberFormat.NumberFormatId = 10;
                }
                else
                {
                    ws.Cell(row, 2).Value = "-";
                    ws.Cell(row, 3).Value = "-";
                }
                row++;

                ws.Cell(row, 1).Value = "<6 años - 10 años>";
                if (data.TenYears > 0)
                {
                    ws.Cell(row, 2).Value = data.TenYears;
                    ws.Cell(row, 3).Value = data.TenYears * 1.0 / data.Total;
                    ws.Cell(row, 3).Style.NumberFormat.NumberFormatId = 10;
                }
                else
                {
                    ws.Cell(row, 2).Value = "-";
                    ws.Cell(row, 3).Value = "-";
                }
                row++;

                ws.Cell(row, 1).Value = "<10 años - 15 años>";
                if (data.FifteenYears > 0)
                {
                    ws.Cell(row, 2).Value = data.FifteenYears;
                    ws.Cell(row, 3).Value = data.FifteenYears * 1.0 / data.Total;
                    ws.Cell(row, 3).Style.NumberFormat.NumberFormatId = 10;
                }
                else
                {
                    ws.Cell(row, 2).Value = "-";
                    ws.Cell(row, 3).Value = "-";
                }
                row++;

                ws.Cell(row, 1).Value = "<15 años - 20 años>";
                if (data.TwentyYears > 0)
                {
                    ws.Cell(row, 2).Value = data.TwentyYears;
                    ws.Cell(row, 3).Value = data.TwentyYears * 1.0 / data.Total;
                    ws.Cell(row, 3).Style.NumberFormat.NumberFormatId = 10;
                }
                else
                {
                    ws.Cell(row, 2).Value = "-";
                    ws.Cell(row, 3).Value = "-";
                }
                row++;

                ws.Cell(row, 1).Value = "Más de 20 años";
                if (data.MoreThanTwentyYears > 0)
                {
                    ws.Cell(row, 2).Value = data.MoreThanTwentyYears;
                    ws.Cell(row, 3).Value = data.MoreThanTwentyYears * 1.0 / data.Total;
                    ws.Cell(row, 3).Style.NumberFormat.NumberFormatId = 10;
                }
                else
                {
                    ws.Cell(row, 2).Value = "-";
                    ws.Cell(row, 3).Value = "-";
                }
                row++;

                var fileName = $"Reporte de Tiempo de Permanencia.xlsx";
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                    return File(stream.ToArray(), "application/octet-stream", fileName);
                }
            }
        }
    }
}
