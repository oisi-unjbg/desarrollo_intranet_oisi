// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.INDICATORS.Controllers;
using AKDEMIC.INDICATORS.Helpers;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INDICATORS.Areas.Report.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.INDICATORS_ADMIN)]
    [Area("Report")]
    [Route("reporte/notas")]
    public class AcademicHistoryController : BaseController
    {
        private readonly IAcademicHistoryService _academicHistoryService;
        public AcademicHistoryController(IAcademicHistoryService academicHistoryService)
        {
            _academicHistoryService = academicHistoryService;
        }

        public IActionResult Index() => View();

        [HttpGet("rendimiento/excel")]
        public async Task<IActionResult> AcademicPerformanceExcelReport(int startYear, int endYear)
        {
            var academicHistories = await _academicHistoryService.GetAcademicHistoriesByYearRange(startYear, endYear);

            var yearData = academicHistories
                .GroupBy(x => x.Year)
                .Select(x => new
                {
                    Year = x.Key,
                    Range1 = x.Where(y => 0 <= y.Grade && y.Grade <= 6).Count(),
                    Range2 = x.Where(y => 6.1 <= y.Grade && y.Grade <= 9.9).Count(),
                    Range3 = x.Where(y => 10 <= y.Grade && y.Grade <= 12).Count(),
                    Range4 = x.Where(y => 12.1 <= y.Grade && y.Grade <= 16).Count(),
                    Range5 = x.Where(y => 16.1 <= y.Grade && y.Grade <= 20).Count(),
                    Total = x.Count(),
                }).ToList();

            yearData = yearData.OrderBy(x => x.Year).ToList();

            var termData = academicHistories
                .GroupBy(x => new { x.Year, x.Number, x.Term })
                .Select(x => new
                {
                    x.Key.Year,
                    x.Key.Number,
                    x.Key.Term,
                    Range1 = x.Where(y => 0 <= y.Grade && y.Grade <= 6).Count(),
                    Range2 = x.Where(y => 6.1 <= y.Grade && y.Grade <= 9.9).Count(),
                    Range3 = x.Where(y => 10 <= y.Grade && y.Grade <= 12).Count(),
                    Range4 = x.Where(y => 12.1 <= y.Grade && y.Grade <= 16).Count(),
                    Range5 = x.Where(y => 16.1 <= y.Grade && y.Grade <= 20).Count(),
                    Total = x.Count()
                }).ToList();
            termData = termData.OrderBy(x => x.Year).ThenBy(x => x.Number).ToList();

            using (var wb = new XLWorkbook())
            {
                wb.Style.Font.FontName = "Arial";
                wb.Style.Font.FontSize = 9;

                var dayCount = 1;

                var yearWorkSheet = wb.AddWorksheet("AÑO");
                var termWorkSheet = wb.AddWorksheet("PERIODO");

                //HOJA DE DATA POR AÑO
                #region Data por año
                var totalColumns = 1 + yearData.Count * 2;

                var row = 1;

                yearWorkSheet.Column(1).Width = 20;
                row++;

                yearWorkSheet.Cell(row, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                yearWorkSheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                yearWorkSheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                yearWorkSheet.Cell(row, 1).Style.Font.Bold = true;
                yearWorkSheet.Cell(row, 1).Style.Font.FontSize = 10;
                yearWorkSheet.Range(row, 1, row, totalColumns).Merge();
                row++;

                yearWorkSheet.Cell(row, 1).Value = "FORMATO DE PLANEAMIENTO";
                yearWorkSheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                yearWorkSheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                yearWorkSheet.Cell(row, 1).Style.Font.Bold = true;
                yearWorkSheet.Cell(row, 1).Style.Font.FontSize = 10;
                yearWorkSheet.Range(row, 1, row, totalColumns).Merge();
                row++;

                yearWorkSheet.Cell(row, 1).Value = "RENDIMIENTO ACADÉMICO DE LOS ESTUDIANTES SEGÚN RANGO DE NOTAS";
                yearWorkSheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                yearWorkSheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                yearWorkSheet.Cell(row, 1).Style.Font.Bold = true;
                //yearWorkSheet.Cell(row, 1).Style.Font.FontSize = 10;
                yearWorkSheet.Range(row, 1, row, totalColumns).Merge();
                row++;

                yearWorkSheet.Range(row, 1, row + 7, totalColumns).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                yearWorkSheet.Range(row, 1, row + 7, totalColumns).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                yearWorkSheet.Range(row, 1, row + 7, totalColumns).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                yearWorkSheet.Range(row, 1, row + 7, totalColumns).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                yearWorkSheet.Range(row, 1, row + 7, totalColumns).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                yearWorkSheet.Cell(row, 1).Value = "AÑOS";
                yearWorkSheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                yearWorkSheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                yearWorkSheet.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                yearWorkSheet.Range(row, 1, row, totalColumns).Merge();
                row++;

                var yearColumn = 2;
                foreach (var item in yearData)
                {
                    var yearRow = row;
                    yearWorkSheet.Cell(yearRow, yearColumn).Value = item.Year.ToString();
                    yearWorkSheet.Cell(yearRow, yearColumn).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    yearWorkSheet.Cell(yearRow, yearColumn).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    yearWorkSheet.Cell(yearRow, yearColumn).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                    yearWorkSheet.Range(yearRow, yearColumn, yearRow, yearColumn + 1).Merge();
                    yearRow++;

                    yearWorkSheet.Cell(yearRow, yearColumn).Value = "Total";
                    yearWorkSheet.Cell(yearRow, yearColumn).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    yearWorkSheet.Cell(yearRow, yearColumn).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    yearWorkSheet.Cell(yearRow, yearColumn).Style.Fill.SetBackgroundColor(XLColor.LightGray);

                    yearWorkSheet.Cell(yearRow, yearColumn + 1).Value = "%";
                    yearWorkSheet.Cell(yearRow, yearColumn + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    yearWorkSheet.Cell(yearRow, yearColumn + 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    yearWorkSheet.Cell(yearRow, yearColumn + 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                    yearRow++;

                    //range 1
                    yearWorkSheet.Cell(yearRow, yearColumn).Value = item.Range1;
                    yearWorkSheet.Cell(yearRow, yearColumn + 1).Value = item.Range1 * 1.0 / item.Total;
                    yearWorkSheet.Cell(yearRow, yearColumn + 1).Style.NumberFormat.NumberFormatId = 10;
                    yearRow++;

                    //range 2
                    yearWorkSheet.Cell(yearRow, yearColumn).Value = item.Range2;
                    yearWorkSheet.Cell(yearRow, yearColumn + 1).Value = item.Range2 * 1.0 / item.Total;
                    yearWorkSheet.Cell(yearRow, yearColumn + 1).Style.NumberFormat.NumberFormatId = 10;
                    yearRow++;

                    //range 3
                    yearWorkSheet.Cell(yearRow, yearColumn).Value = item.Range3;
                    yearWorkSheet.Cell(yearRow, yearColumn + 1).Value = item.Range3 * 1.0 / item.Total;
                    yearWorkSheet.Cell(yearRow, yearColumn + 1).Style.NumberFormat.NumberFormatId = 10;
                    yearRow++;

                    //range 4
                    yearWorkSheet.Cell(yearRow, yearColumn).Value = item.Range4;
                    yearWorkSheet.Cell(yearRow, yearColumn + 1).Value = item.Range4 * 1.0 / item.Total;
                    yearWorkSheet.Cell(yearRow, yearColumn + 1).Style.NumberFormat.NumberFormatId = 10;
                    yearRow++;

                    //range 5
                    yearWorkSheet.Cell(yearRow, yearColumn).Value = item.Range5;
                    yearWorkSheet.Cell(yearRow, yearColumn + 1).Value = item.Range5 * 1.0 / item.Total;
                    yearWorkSheet.Cell(yearRow, yearColumn + 1).Style.NumberFormat.NumberFormatId = 10;
                    yearRow++;

                    yearColumn += 2;
                }

                yearWorkSheet.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                row++;

                yearWorkSheet.Cell(row, 1).Value = "RANGO DE NOTAS";
                yearWorkSheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                yearWorkSheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                yearWorkSheet.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                row++;

                yearWorkSheet.Cell(row, 1).Value = "[0.1-6.0]";
                yearWorkSheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                yearWorkSheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                yearWorkSheet.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                row++;

                yearWorkSheet.Cell(row, 1).Value = "[6.1-9.9]";
                yearWorkSheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                yearWorkSheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                yearWorkSheet.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                row++;

                yearWorkSheet.Cell(row, 1).Value = "[10.0-12.0]";
                yearWorkSheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                yearWorkSheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                yearWorkSheet.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                row++;

                yearWorkSheet.Cell(row, 1).Value = "[12.1-16.0]";
                yearWorkSheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                yearWorkSheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                yearWorkSheet.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                row++;

                yearWorkSheet.Cell(row, 1).Value = "[16.1-20.0]";
                yearWorkSheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                yearWorkSheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                yearWorkSheet.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);

                #endregion

                //HOJA DE DATA POR PERIODO
                #region Data por periodo academico
                row = 1;
                totalColumns = 1 + termData.Count * 2;

                termWorkSheet.Column(1).Width = 20;
                row++;

                termWorkSheet.Cell(row, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                termWorkSheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                termWorkSheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                termWorkSheet.Cell(row, 1).Style.Font.Bold = true;
                termWorkSheet.Cell(row, 1).Style.Font.FontSize = 10;
                termWorkSheet.Range(row, 1, row, totalColumns).Merge();
                row++;

                termWorkSheet.Cell(row, 1).Value = "FORMATO DE PLANEAMIENTO";
                termWorkSheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                termWorkSheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                termWorkSheet.Cell(row, 1).Style.Font.Bold = true;
                termWorkSheet.Cell(row, 1).Style.Font.FontSize = 10;
                termWorkSheet.Range(row, 1, row, totalColumns).Merge();
                row++;

                termWorkSheet.Cell(row, 1).Value = "RENDIMIENTO ACADÉMICO DE LOS ESTUDIANTES SEGÚN RANGO DE NOTAS";
                termWorkSheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                termWorkSheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                termWorkSheet.Cell(row, 1).Style.Font.Bold = true;
                //termWorkSheet.Cell(row, 1).Style.Font.FontSize = 10;
                termWorkSheet.Range(row, 1, row, totalColumns).Merge();
                row++;

                termWorkSheet.Range(row, 1, row + 7, totalColumns).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                termWorkSheet.Range(row, 1, row + 7, totalColumns).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                termWorkSheet.Range(row, 1, row + 7, totalColumns).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                termWorkSheet.Range(row, 1, row + 7, totalColumns).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                termWorkSheet.Range(row, 1, row + 7, totalColumns).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                termWorkSheet.Cell(row, 1).Value = "PERIODOS ACADÉMICOS";
                termWorkSheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                termWorkSheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                termWorkSheet.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                termWorkSheet.Range(row, 1, row, totalColumns).Merge();
                row++;

                var termColumn = 2;
                foreach (var item in termData)
                {
                    var yearRow = row;
                    termWorkSheet.Cell(yearRow, termColumn).Value = item.Term;
                    termWorkSheet.Cell(yearRow, termColumn).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    termWorkSheet.Cell(yearRow, termColumn).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    termWorkSheet.Cell(yearRow, termColumn).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                    termWorkSheet.Range(yearRow, termColumn, yearRow, termColumn + 1).Merge();
                    yearRow++;

                    termWorkSheet.Cell(yearRow, termColumn).Value = "Total";
                    termWorkSheet.Cell(yearRow, termColumn).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    termWorkSheet.Cell(yearRow, termColumn).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    termWorkSheet.Cell(yearRow, termColumn).Style.Fill.SetBackgroundColor(XLColor.LightGray);

                    termWorkSheet.Cell(yearRow, termColumn + 1).Value = "%";
                    termWorkSheet.Cell(yearRow, termColumn + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    termWorkSheet.Cell(yearRow, termColumn + 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    termWorkSheet.Cell(yearRow, termColumn + 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                    yearRow++;

                    //range 1
                    termWorkSheet.Cell(yearRow, termColumn).Value = item.Range1;
                    termWorkSheet.Cell(yearRow, termColumn + 1).Value = item.Range1 * 1.0 / item.Total;
                    termWorkSheet.Cell(yearRow, termColumn + 1).Style.NumberFormat.NumberFormatId = 10;
                    yearRow++;

                    //range 2
                    termWorkSheet.Cell(yearRow, termColumn).Value = item.Range2;
                    termWorkSheet.Cell(yearRow, termColumn + 1).Value = item.Range2 * 1.0 / item.Total;
                    termWorkSheet.Cell(yearRow, termColumn + 1).Style.NumberFormat.NumberFormatId = 10;
                    yearRow++;

                    //range 3
                    termWorkSheet.Cell(yearRow, termColumn).Value = item.Range3;
                    termWorkSheet.Cell(yearRow, termColumn + 1).Value = item.Range3 * 1.0 / item.Total;
                    termWorkSheet.Cell(yearRow, termColumn + 1).Style.NumberFormat.NumberFormatId = 10;
                    yearRow++;

                    //range 4
                    termWorkSheet.Cell(yearRow, termColumn).Value = item.Range4;
                    termWorkSheet.Cell(yearRow, termColumn + 1).Value = item.Range4 * 1.0 / item.Total;
                    termWorkSheet.Cell(yearRow, termColumn + 1).Style.NumberFormat.NumberFormatId = 10;
                    yearRow++;

                    //range 5
                    termWorkSheet.Cell(yearRow, termColumn).Value = item.Range5;
                    termWorkSheet.Cell(yearRow, termColumn + 1).Value = item.Range5 * 1.0 / item.Total;
                    termWorkSheet.Cell(yearRow, termColumn + 1).Style.NumberFormat.NumberFormatId = 10;
                    yearRow++;

                    termColumn += 2;
                }

                termWorkSheet.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                row++;

                termWorkSheet.Cell(row, 1).Value = "RANGO DE NOTAS";
                termWorkSheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                termWorkSheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                termWorkSheet.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                row++;

                termWorkSheet.Cell(row, 1).Value = "[0.1-6.0]";
                termWorkSheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                termWorkSheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                termWorkSheet.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                row++;

                termWorkSheet.Cell(row, 1).Value = "[6.1-9.9]";
                termWorkSheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                termWorkSheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                termWorkSheet.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                row++;

                termWorkSheet.Cell(row, 1).Value = "[10.0-12.0]";
                termWorkSheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                termWorkSheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                termWorkSheet.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                row++;

                termWorkSheet.Cell(row, 1).Value = "[12.1-16.0]";
                termWorkSheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                termWorkSheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                termWorkSheet.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                row++;

                termWorkSheet.Cell(row, 1).Value = "[16.1-20.0]";
                termWorkSheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                termWorkSheet.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                termWorkSheet.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                row++;
                #endregion

                var fileName = $"Rendimiento Academico.xlsx";
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                    return File(stream.ToArray(), "application/octet-stream", fileName);
                }
            }
        }

        [HttpGet("estudiantes-desaprobados")]
        public IActionResult DisapprovedAcademicHistories() => View();

        [HttpGet("estudiantes-desaprobados/excel")]
        public async Task<IActionResult> DisapprovedAcademicHistoriesExcelReport(int startYear, int endYear)
        {
            var termData = await _academicHistoryService.GetDisapprovedAcademicHistoriesByYearRange(startYear, endYear);

            using (var wb = new XLWorkbook())
            {
                wb.Style.Font.FontName = "Arial";
                wb.Style.Font.FontSize = 9;

                var ws = wb.AddWorksheet("% ESTUDIANTES QUE REPITIERON");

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

                ws.Cell(row, 1).Value = "PORCENTAJE DE ESTUDIANTE QUE REPITIERON UN CURSO SEGÚN NÚMERO DE VEZ";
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
                    ws.Cell(yearRow, column).Value = item.FirstTry;
                    ws.Cell(yearRow, column).Style.NumberFormat.NumberFormatId = 10;
                    yearRow++;

                    //range 2
                    ws.Cell(yearRow, column).Value = item.SecondTry;
                    ws.Cell(yearRow, column).Style.NumberFormat.NumberFormatId = 10;
                    yearRow++;

                    //range 3
                    ws.Cell(yearRow, column).Value = item.ThirdOrMoreTry;
                    ws.Cell(yearRow, column).Style.NumberFormat.NumberFormatId = 10;
                    yearRow++;

                    column++;
                }
                row++;

                ws.Cell(row, 1).Value = "1ERA VEZ";
                //ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                //ws.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                row++;

                ws.Cell(row, 1).Value = "2DA VEZ";
                //ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                //ws.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                row++;

                ws.Cell(row, 1).Value = "3RA O MÁS VECES";
                //ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                //ws.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(row, 1).Style.Fill.SetBackgroundColor(XLColor.LightGray);
                row++;

                var fileName = $"Estudiantes Desaprobados.xlsx";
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
