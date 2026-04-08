using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.ViewModels.IncomeReceipt;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.EconomicManagement.Templates.Payment;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.INCOMES + "," + CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + CORE.Helpers.ConstantHelpers.ROLES.PROCUREMENTS_UNIT + "," + ConstantHelpers.ROLES.TREASURY_OPERATOR)]
    [Area("Report")]
    [Route("reportes/recibo-ingresos")]
    public class IncomeReceiptController : BaseController
    {
        private readonly AkdemicContext _context;
        private readonly IPaymentService _paymentService;
        private readonly IConfigurationService _configurationService;

        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly ITextSharpService _textSharpService;

        public IncomeReceiptController(AkdemicContext context, IPaymentService paymentService,
            IConfigurationService configurationService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            IOptions<CloudStorageCredentials> storageCredentials,
            ITextSharpService textSharpService)
        {
            _context = context;
            _paymentService = paymentService;
            _configurationService = configurationService;

            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _storageCredentials = storageCredentials;
            _textSharpService = textSharpService;
        }
        /// <summary>
        /// Vista del reporte de ingresos 
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Genera el reporte Excel de los ingresos totales por dia, planes contables y corrientes según el rango de fechas
        /// </summary>
        /// <param name="startDate">Fecha inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <returns>DDocumento Excel</returns>
        [HttpGet("reporte-excel")]
        public async Task<IActionResult> DownloadConceptDetailExcel(string startDate, string endDate, int type)
        {
            var start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            var end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var days = await _paymentService.GetIncomeReceiptReportData(start, end, type);

            //var dt = new DataTable
            //{
            //    TableName = "Reporte"
            //};

            //dt.Columns.Add("secuencia");
            //dt.Columns.Add("des_pag");
            //dt.Columns.Add("num_doc");
            //dt.Columns.Add("imp_pag");
            //dt.Columns.Add("fch_pag");
            //dt.Columns.Add("hra_pag");
            //dt.Columns.Add("cod_caj");
            //dt.Columns.Add("cod_age");
            //dt.Columns.Add("con_pag");
            //dt.Columns.Add("nom_cli");
            //dt.Columns.Add("cuenta");

            //dt.AcceptChanges();

            var fileName = $"Recibos ingresos.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Style.Font.FontName = "Arial";
                wb.Style.Font.FontSize = 9;

                var dayCount = 1;
                var row = 1;

                if (days.Count == 0)
                {
                    wb.AddWorksheet("VACIO");
                }

                foreach (var item in days)
                {
                    var worksheetName = MonthToText(item.Date.Month);
                    if (days.First().Date.Year != days.Last().Date.Year) worksheetName = $"{worksheetName}{item.Date.Year}";

                    var ws = wb.Worksheets.FirstOrDefault(x => x.Name == worksheetName);
                    if (ws == null)
                    {
                        ws = wb.AddWorksheet(worksheetName);
                        row = 1;

                        ws.Column(1).Width = 5.86;
                        ws.Column(2).Width = 14.86;
                        ws.Column(3).Width = 10.71;
                        ws.Column(4).Width = 11.57;
                        ws.Column(5).Width = 10.71;
                        ws.Column(6).Width = 10.71;
                        ws.Column(7).Width = 9;
                        ws.Column(8).Width = 12;
                        ws.Column(9).Width = 11.29;
                        ws.Column(10).Width = 12.57;
                        ws.Column(11).Width = 13.86;

                        ws.Style.Font.FontName = "Arial";
                        ws.Style.Font.FontSize = 9;
                    }

                    var startRow = row;

                    ws.Cell(row, 1).Value = ConstantHelpers.Institution.Names[ConstantHelpers.GENERAL.Institution.Value].ToUpper();
                    ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Cell($"A{row}").Style.Font.Bold = true;
                    ws.Cell($"A{row}").Style.Font.FontSize = 10;
                    ws.Range($"A{row}:E{row}").Merge();
                    row++;

                    ws.Cell(row, 1).Value = "OFICINA DE GESTIÓN FINANCIERA";
                    ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Cell($"A{row}").Style.Font.Bold = true;
                    ws.Cell($"A{row}").Style.Font.FontSize = 10;
                    ws.Range($"A{row}:E{row}").Merge();
                    row++;

                    ws.Cell(row, 1).Value = "OFICINA DE TESORERÍA";
                    ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Cell($"A{row}").Style.Font.Bold = true;
                    ws.Cell($"A{row}").Style.Font.FontSize = 10;
                    ws.Range($"A{row}:E{row}").Merge();
                    row++;

                    ws.Cell($"H{row}").Value = "N°";
                    ws.Cell($"I{row}").Value = "DÍA";
                    ws.Cell($"J{row}").Value = "MES";
                    ws.Cell($"K{row}").Value = "AÑO";

                    ws.Range($"H{row}:K{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Range($"H{row}:K{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"H{row}:K{row}").Style.Font.Bold = true;
                    ws.Range($"H{row}:K{row}").Style.Fill.SetBackgroundColor(XLColor.Pink);
                    ws.Range($"H{row}:K{row}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Range($"H{row}:K{row}").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Range($"H{row}:K{row}").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range($"H{row}:K{row}").Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Range($"H{row}:K{row}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    row++;

                    ws.Cell($"H{row}").Value = dayCount.ToString().PadLeft(2, '0');
                    ws.Cell($"I{row}").Value = item.Date.Day.ToString().PadLeft(2, '0');
                    ws.Cell($"J{row}").Value = item.Date.Month.ToString().PadLeft(2, '0');
                    ws.Cell($"K{row}").Value = item.Date.Year.ToString();
                    ws.Range($"H{row}:K{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Range($"H{row}:K{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"H{row}:K{row}").Style.Fill.SetBackgroundColor(XLColor.Pink);
                    ws.Range($"H{row}:K{row}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Range($"H{row}:K{row}").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Range($"H{row}:K{row}").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range($"H{row}:K{row}").Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Range($"H{row}:K{row}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    row++;


                    ws.Cell($"D{row}").Value = "RECIBOS DE INGRESOS";
                    ws.Cell($"D{row}").Style.Font.FontSize = 14;
                    ws.Cell($"D{row}").Style.Font.Bold = true;
                    ws.Cell($"D{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"D{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"D{row}:H{row}").Merge();
                    row++;

                    ws.Cell($"D{row}").Value = $"PRESUPUESTO AÑO {item.Date.Year}";
                    ws.Cell($"D{row}").Style.Font.FontSize = 14;
                    ws.Cell($"D{row}").Style.Font.Bold = true;
                    ws.Cell($"D{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"D{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"D{row}:H{row}").Merge();
                    row++;

                    var tableStartRow = row;

                    ws.Cell($"A{row}").Value = "COD.";
                    ws.Cell($"B{row}").Value = "CONCEPTO";
                    ws.Range($"B{row}:H{row}").Merge();

                    ws.Cell($"I{row}").Value = "COD. INGR.";
                    ws.Cell($"J{row}").Value = "SUB. TOTAL";
                    ws.Cell($"K{row}").Value = "TOTAL";

                    ws.Range($"A{row}:K{row}").Style.Font.Bold = true;
                    ws.Range($"A{row}:K{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Range($"A{row}:K{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"A{row}:K{row}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{row}:K{row}").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{row}:K{row}").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{row}:K{row}").Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    row++;

                    foreach (var category in item.Categories)
                    {
                        ws.Cell($"A{row}").Value = $"'{category.Code}";
                        ws.Cell($"A{row}").Style.Font.FontSize = 9;
                        ws.Cell($"A{row}").Style.Font.Bold = true;
                        ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

                        ws.Cell($"B{row}").Value = category.Name.ToUpper();
                        ws.Cell($"B{row}").Style.Font.FontSize = 9;
                        ws.Cell($"B{row}").Style.Font.Bold = true;
                        ws.Cell($"B{row}").Style.Font.Underline = XLFontUnderlineValues.Single;
                        ws.Range($"B{row}:H{row}").Merge();

                        ws.Cell($"K{row}").Value = category.Total;
                        ws.Cell($"K{row}").Style.NumberFormat.NumberFormatId = 2;
                        ws.Cell($"K{row}").Style.Font.FontSize = 9;
                        ws.Cell($"K{row}").Style.Font.Bold = true;
                        row++;

                        foreach (var account in category.Accounts)
                        {
                            ws.Cell($"B{row}").Value = $"'{account.Code}";
                            ws.Cell($"B{row}").Style.Font.FontSize = 9;
                            ws.Cell($"B{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

                            ws.Cell($"C{row}").Value = account.Name;
                            ws.Cell($"C{row}").Style.Font.FontSize = 9;
                            ws.Cell($"C{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

                            ws.Cell($"I{row}").Value = account.Classifier;
                            ws.Cell($"I{row}").Style.Font.FontSize = 9;
                            ws.Cell($"I{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

                            ws.Cell($"J{row}").Value = account.Total;
                            ws.Cell($"J{row}").Style.Font.FontSize = 9;
                            ws.Cell($"J{row}").Style.NumberFormat.NumberFormatId = 2;
                            row++;
                        }
                    }

                    ws.Cell($"K{row}").Value = item.Total;
                    ws.Cell($"K{row}").Style.Font.FontSize = 9;
                    ws.Cell($"K{row}").Style.Font.Bold = true;
                    ws.Cell($"K{row}").Style.NumberFormat.NumberFormatId = 2;
                    row++;

                    ws.Range($"A{tableStartRow}:K{row}").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                    ws.Range($"A{tableStartRow}:A{row}").Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Range($"B{tableStartRow}:B{row}").Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Range($"I{tableStartRow}:I{row}").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range($"J{tableStartRow}:J{row}").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range($"K{tableStartRow}:K{row}").Style.Border.LeftBorder = XLBorderStyleValues.Thin;

                    row++;
                    ws.Range($"A{row}:K{row}").Merge();

                    row++;
                    ws.Cell($"A{row}").Value = "Cta. Mayor";
                    ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"A{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"A{row}:B{row}").Merge();

                    ws.Cell($"C{row}").Value = "Sector";
                    ws.Cell($"C{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"C{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"C{row}:C{row + 1}").Merge();

                    ws.Cell($"D{row}").Value = "Pliego";
                    ws.Cell($"D{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"D{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"D{row}:D{row + 1}").Merge();

                    ws.Cell($"E{row}").Value = "Programa";
                    ws.Cell($"E{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"E{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"E{row}:E{row + 1}").Merge();

                    ws.Cell($"F{row}").Value = "Sub. Prg.";
                    ws.Cell($"F{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"F{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"F{row}:F{row + 1}").Merge();

                    ws.Cell($"G{row}").Value = "Actividad";
                    ws.Cell($"G{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"G{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"G{row}:G{row + 1}").Merge();

                    ws.Cell($"H{row}").Value = "Tarea";
                    ws.Cell($"H{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"H{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"H{row}:I{row + 1}").Merge();

                    ws.Cell($"J{row}").Value = "Fte. Fto.";
                    ws.Cell($"J{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"J{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"J{row}:J{row + 1}").Merge();

                    ws.Cell($"K{row}").Value = "Dependencia";
                    ws.Cell($"K{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"K{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"K{row}:K{row + 1}").Merge();

                    row++;
                    ws.Cell($"A{row}").Value = "Debe";
                    ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"A{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    ws.Cell($"C{row}").Value = "Haber";
                    ws.Cell($"C{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"C{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    row++;
                    ws.Range($"A{row - 2}:K{row}").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{row - 2}:K{row}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{row - 2}:K{row}").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{row - 2}:K{row}").Style.Border.RightBorder = XLBorderStyleValues.Thin;

                    row++;

                    ws.Cell($"A{row}").Value = "CONTABILIDAD PATRIMORDIAL";
                    ws.Cell($"A{row}").Style.Font.Bold = true;
                    ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"A{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"A{row}:E{row}").Merge();
                    row++;

                    var summaryTableStart = row;

                    ws.Cell($"A{row}").Value = "CÓDIGO";
                    ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"A{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"A{row}:C{row}").Merge();

                    ws.Cell($"D{row}").Value = "IMPORTE";
                    ws.Cell($"D{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"D{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"D{row}:E{row}").Merge();

                    row++;

                    ws.Cell($"A{row}").Value = "Cta. Mayor";
                    ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"A{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    ws.Cell($"B{row}").Value = "Subcuentas";
                    ws.Cell($"B{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"B{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"B{row}:C{row}").Merge();

                    ws.Cell($"D{row}").Value = "Debe";
                    ws.Cell($"D{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"D{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    ws.Cell($"E{row}").Value = "Haber";
                    ws.Cell($"E{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"E{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    ws.Range($"A{summaryTableStart}:E{row}").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{summaryTableStart}:E{row}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{summaryTableStart}:E{row}").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{summaryTableStart}:E{row}").Style.Border.RightBorder = XLBorderStyleValues.Thin;

                    row++;

                    ws.Cell($"A{row}").Value = "1";
                    ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"A{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    ws.Cell($"D{row}").Value = item.Total;
                    ws.Cell($"D{row}").Style.NumberFormat.NumberFormatId = 2;
                    row++;

                    foreach (var category in item.Categories.OrderByDescending(x => x.Code).ToList())
                    {
                        ws.Cell($"C{row}").Value = category.Code;
                        ws.Cell($"C{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

                        ws.Cell($"E{row}").Value = category.Total;
                        ws.Cell($"E{row}").Style.NumberFormat.NumberFormatId = 2;
                        row++;
                    }

                    ws.Range($"A{summaryTableStart}:E{row}").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                    ws.Range($"A{summaryTableStart}:A{row}").Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Range($"B{summaryTableStart}:B{row}").Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Range($"C{summaryTableStart}:C{row}").Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Range($"D{summaryTableStart}:D{row}").Style.Border.RightBorder = XLBorderStyleValues.Thin;

                    //SELLOS
                    ws.Cell($"J{summaryTableStart + 1}").Value = "1";
                    ws.Cell($"J{summaryTableStart + 1}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    ws.Range($"J{summaryTableStart + 1}:K{summaryTableStart + 1}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;

                    ws.Cell($"J{summaryTableStart + 2}").Value = "Director de Presupuesto y Contabilidad" + Environment.NewLine + "(Sello y Firma)";
                    ws.Cell($"J{summaryTableStart + 2}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"J{summaryTableStart + 2}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"J{summaryTableStart + 2}:K{summaryTableStart + 4}").Merge();

                    ws.Cell($"J{summaryTableStart + 7}").Value = "2";
                    ws.Cell($"J{summaryTableStart + 7}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    ws.Range($"J{summaryTableStart + 7}:K{summaryTableStart + 7}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;

                    ws.Cell($"J{summaryTableStart + 8}").Value = "Recepcionista del Depósito" + Environment.NewLine + "(Sello y Firma)";
                    ws.Cell($"J{summaryTableStart + 8}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"J{summaryTableStart + 8}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"J{summaryTableStart + 8}:K{summaryTableStart + 10}").Merge();
                    //

                    row++;
                    ws.Cell($"A{row}").Value = "V°B°";
                    ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

                    if (row < summaryTableStart + 11) row = summaryTableStart + 11;

                    ws.Range($"A{startRow}:K{row}").Style.Border.OutsideBorder = XLBorderStyleValues.Medium;

                    row++;
                    row++;

                    foreach (var currentAccount in item.CurrentAccounts)
                    {
                        ws.Cell($"F{row}").Value = $"CTA. {currentAccount.Key}";
                        ws.Cell($"I{row}").Value = currentAccount.Total;
                        ws.Cell($"I{row}").Style.NumberFormat.NumberFormatId = 2;
                        row++;
                    }

                    ws.Cell($"F{row}").Value = $"TOTAL";
                    ws.Cell($"F{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"F{row}").Style.Font.Bold = true;
                    ws.Range($"F{row}:G{row}").Style.Fill.SetBackgroundColor(XLColor.Yellow);

                    ws.Cell($"I{row}").Value = item.Total;
                    ws.Cell($"I{row}").Style.NumberFormat.NumberFormatId = 2;
                    ws.Cell($"I{row}").Style.Font.Bold = true;
                    ws.Cell($"I{row}").Style.Fill.SetBackgroundColor(XLColor.Yellow);

                    row++;
                    row++;
                    row++;

                    dayCount++;
                }

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/octet-stream", fileName);
                }
            }
        }
        /// <summary>
        /// Método privado que retorna el mes convertido a texto
        /// </summary>
        /// <param name="number">Número del mes</param>
        /// <returns>Texto del mes</returns>
        private string MonthToText(int number)
        {
            switch (number)
            {
                case 1: return "ENE.";
                case 2: return "FEB.";
                case 3: return "MAR";
                case 4: return "ABRIL";
                case 5: return "MAYO";
                case 6: return "JUNIO";
                case 7: return "JULIO";
                case 8: return "AGOSTO";
                case 9: return "SETIEMBRE";
                case 10: return "OCT.";
                case 11: return "NOVIEMBRE";
                case 12: return "DICIEMBRE";
                default:
                    return "ENE.";
            }
        }

        [HttpGet("reporte-clasificadores")]
        public async Task<IActionResult> DownloadClassifierReportExcel(string startDate, string endDate, int type, bool isRange = false)
        {
            var start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            var end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            //var days = await _paymentService.GetClassifierReportData(start, end, type);

            var days = new List<IncomeReceiptTemplate>();

            if (isRange)
            {
                var day = await _paymentService.GetClassifierReportDataRange(start, end, type);
                days.Add(day);
            }
            else
                days = await _paymentService.GetClassifierReportData(start, end, type);

            var fileName = $"Reporte Clasificadores.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Style.Font.FontName = "Arial";
                wb.Style.Font.FontSize = 9;

                var dayCount = 1;
                var row = 1;

                if (days.Count == 0)
                {
                    wb.AddWorksheet("VACIO");
                }

                foreach (var item in days)
                {
                    var worksheetName = MonthToText(item.Date.Month);
                    if (days.First().Date.Year != days.Last().Date.Year) worksheetName = $"{worksheetName}{item.Date.Year}";

                    var ws = wb.Worksheets.FirstOrDefault(x => x.Name == worksheetName);
                    if (ws == null)
                    {
                        ws = wb.AddWorksheet(worksheetName);
                        row = 1;

                        //ws.Column(1).Width = 5.86;
                        //ws.Column(2).Width = 14.86;
                        //ws.Column(3).Width = 10.71;
                        //ws.Column(4).Width = 11.57;
                        //ws.Column(5).Width = 10.71;
                        //ws.Column(6).Width = 10.71;
                        //ws.Column(7).Width = 9;
                        //ws.Column(8).Width = 12;
                        //ws.Column(9).Width = 11.29;
                        //ws.Column(10).Width = 12.57;
                        //ws.Column(10).Width = 13.86;

                        ws.Style.Font.FontName = "Arial";
                        ws.Style.Font.FontSize = 9;
                    }

                    var startRow = row;

                    ws.Cell(row, 1).Value = ConstantHelpers.Institution.Names[ConstantHelpers.GENERAL.Institution.Value].ToUpper();
                    ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Cell($"A{row}").Style.Font.Bold = true;
                    ws.Cell($"A{row}").Style.Font.FontSize = 10;
                    ws.Range($"A{row}:E{row}").Merge();
                    row++;

                    ws.Cell(row, 1).Value = "OFICINA DE TESORERÍA";
                    ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Cell($"A{row}").Style.Font.Bold = true;
                    ws.Cell($"A{row}").Style.Font.FontSize = 10;
                    ws.Range($"A{row}:E{row}").Merge();
                    row++;

                    ws.Cell(row, 1).Value = "RECIBO DE INGRESOS";
                    ws.Cell($"A{row}").Style.Font.Bold = true;
                    ws.Cell($"A{row}").Style.Font.FontSize = 14;
                    ws.Cell($"A{row}").Style.Font.Underline = XLFontUnderlineValues.Single;
                    ws.Range($"A{row}:K{row}").Merge();
                    ws.Range($"A{row}:K{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    row++;

                    if (isRange)
                    {
                        ws.Cell(row, 1).Value = $"DEL {start.ToLocalDateFormat()} AL {end.ToLocalDateFormat()}";
                        //ws.Cell($"A{row}").Style.Font.Bold = true;
                        ws.Cell($"A{row}").Style.Font.FontSize = 12;
                        //ws.Cell($"A{row}").Style.Font.Underline = XLFontUnderlineValues.Single;
                        ws.Range($"A{row}:K{row}").Merge();
                        ws.Range($"A{row}:K{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    }

                    row++;

                    ws.Cell($"A{row}").Value = "REG. SIAF N°";
                    ws.Cell($"A{row}").Style.Font.Bold = true;
                    ws.Range($"A{row}:D{row}").Merge();
                    ws.Range($"A{row}:D{row}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{row}:D{row}").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{row}:D{row}").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{row}:D{row}").Style.Border.RightBorder = XLBorderStyleValues.Thin;

                    ws.Cell($"H{row}").Value = "NRO";
                    ws.Cell($"I{row}").Value = "Día";
                    ws.Cell($"J{row}").Value = "Mes";
                    ws.Cell($"K{row}").Value = "Año";
                    ws.Range($"H{row}:K{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Range($"H{row}:K{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"H{row}:K{row}").Style.Font.Bold = true;
                    ws.Range($"H{row}:K{row}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Range($"H{row}:K{row}").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Range($"H{row}:K{row}").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range($"H{row}:K{row}").Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Range($"H{row}:K{row}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    row++;

                    ws.Cell($"A{row}").Value = "D";
                    ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"C{row}").Value = "R";
                    ws.Cell($"C{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Range($"A{row}:D{row}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{row}:D{row}").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{row}:D{row}").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{row}:D{row}").Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{row}:D{row}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    ws.Cell($"H{row}").Value = dayCount.ToString().PadLeft(2, '0');
                    ws.Cell($"I{row}").Value = item.Date.Day.ToString().PadLeft(2, '0');
                    ws.Cell($"J{row}").Value = item.Date.Month.ToString().PadLeft(2, '0');
                    ws.Cell($"K{row}").Value = item.Date.Year.ToString();
                    ws.Range($"H{row}:K{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Range($"H{row}:K{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"H{row}:K{row}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Range($"H{row}:K{row}").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Range($"H{row}:K{row}").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range($"H{row}:K{row}").Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Range($"H{row}:K{row}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    row++;
                    row++;

                    var tableStartRow = row;

                    ws.Cell($"A{row}").Value = $"1{Environment.NewLine}CÓDIGO";
                    ws.Range($"A{row}:A{row + 1}").Merge();
                    ws.Cell($"B{row}").Value = $"2{Environment.NewLine}CONCEPTO";
                    ws.Range($"B{row}:I{row + 1}").Merge();
                    ws.Cell($"J{row}").Value = $"3{Environment.NewLine}IMPORTE";
                    ws.Range($"J{row}:K{row}").Merge();

                    ws.Range($"A{row}:K{row + 1}").Style.Font.Bold = true;
                    ws.Range($"A{row}:K{row + 1}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Range($"A{row}:K{row + 1}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"A{row}:K{row + 1}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{row}:K{row + 1}").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{row}:K{row + 1}").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{row}:K{row + 1}").Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{row}:K{row + 1}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    row++;

                    ws.Cell($"J{row}").Value = $"(a){Environment.NewLine}PARCIAL";
                    ws.Cell($"K{row}").Value = $"(b){Environment.NewLine}TOTAL";
                    row++;

                    foreach (var category in item.Categories)
                    {
                        ws.Cell($"A{row}").Value = $"'{category.Code}";
                        ws.Cell($"A{row}").Style.Font.FontSize = 9;
                        ws.Cell($"A{row}").Style.Font.Bold = true;
                        ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

                        ws.Cell($"B{row}").Value = category.Name.ToUpper();
                        ws.Cell($"B{row}").Style.Font.FontSize = 9;
                        ws.Cell($"B{row}").Style.Font.Bold = true;
                        ws.Range($"B{row}:K{row}").Merge();

                        ws.Range($"A{row}:K{row}").Style.Border.BottomBorder = XLBorderStyleValues.Dashed;
                        ws.Range($"A{row}:K{row}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                        row++;

                        foreach (var account in category.Accounts)
                        {
                            //if (subcategory.Details.Any())
                            //{
                            //    ws.Cell($"A{row}").Value = $"'{subcategory.Code}";
                            //    ws.Cell($"A{row}").Style.Font.FontSize = 9;
                            //    ws.Cell($"A{row}").Style.Font.Bold = true;
                            //    ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

                            //    ws.Cell($"B{row}").Value = subcategory.Name.ToUpper();
                            //    ws.Cell($"B{row}").Style.Font.FontSize = 9;
                            //    ws.Cell($"B{row}").Style.Font.Bold = true;
                            //    ws.Range($"B{row}:K{row}").Merge();

                            //    ws.Range($"A{row}:K{row}").Style.Border.BottomBorder = XLBorderStyleValues.Dashed;
                            //    ws.Range($"A{row}:K{row}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                            //    row++;
                            //}

                            //foreach (var detail in subcategory.Details)
                            //{
                            //    ws.Cell($"A{row}").Value = $"'{detail.Code}";
                            //    ws.Cell($"A{row}").Style.Font.FontSize = 9;
                            //    ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

                            //    ws.Cell($"B{row}").Value = detail.Name;
                            //    ws.Cell($"B{row}").Style.Font.FontSize = 9;
                            //    ws.Cell($"B{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                            //    ws.Range($"B{row}:I{row}").Merge();

                            //    ws.Cell($"J{row}").Value = detail.Total;
                            //    ws.Cell($"J{row}").Style.Font.FontSize = 9;
                            //    ws.Cell($"J{row}").Style.NumberFormat.NumberFormatId = 2;

                            //    ws.Range($"A{row}:K{row}").Style.Border.BottomBorder = XLBorderStyleValues.Dashed;
                            //    ws.Range($"A{row}:K{row}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                            //    row++;
                            //}
                            ws.Cell($"A{row}").Value = $"'{account.Code}";
                            ws.Cell($"A{row}").Style.Font.FontSize = 9;
                            ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

                            ws.Cell($"B{row}").Value = account.Name;
                            ws.Cell($"B{row}").Style.Font.FontSize = 9;
                            ws.Cell($"B{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                            ws.Range($"B{row}:I{row}").Merge();

                            ws.Cell($"J{row}").Value = account.Total;
                            ws.Cell($"J{row}").Style.Font.FontSize = 9;
                            ws.Cell($"J{row}").Style.NumberFormat.NumberFormatId = 2;

                            ws.Range($"A{row}:K{row}").Style.Border.BottomBorder = XLBorderStyleValues.Dashed;
                            ws.Range($"A{row}:K{row}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                            row++;


                            //if (subcategory.Details.Any())
                            //{
                            //    ws.Cell($"A{row}").Value = subcategory.Total;
                            //    ws.Cell($"A{row}").Style.NumberFormat.NumberFormatId = 2;
                            //    ws.Cell($"A{row}").Style.Font.FontSize = 9;
                            //    ws.Cell($"A{row}").Style.Font.Bold = true;
                            //    ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                            //    ws.Range($"A{row}:K{row}").Merge();
                            //    ws.Range($"A{row}:K{row}").Style.Border.BottomBorder = XLBorderStyleValues.Dashed;
                            //    row++;
                            //}
                        }

                        ws.Cell($"A{row}").Value = category.Total;
                        ws.Cell($"A{row}").Style.NumberFormat.NumberFormatId = 2;
                        ws.Cell($"A{row}").Style.Font.FontSize = 9;
                        ws.Cell($"A{row}").Style.Font.Bold = true;
                        ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        ws.Range($"A{row}:K{row}").Merge();
                        ws.Range($"A{row}:K{row}").Style.Border.BottomBorder = XLBorderStyleValues.Dashed;
                        row++;
                    }
                    ws.Range($"B{row}:I{row}").Merge();

                    ws.Cell($"J{row}").Value = "TOTAL S/.";
                    ws.Cell($"J{row}").Style.Font.FontSize = 9;
                    ws.Cell($"J{row}").Style.Font.Bold = true;
                    ws.Cell($"J{row}").Style.NumberFormat.NumberFormatId = 2;

                    ws.Cell($"K{row}").Value = item.Total;
                    ws.Cell($"K{row}").Style.Font.FontSize = 9;
                    ws.Cell($"K{row}").Style.Font.Bold = true;
                    ws.Cell($"K{row}").Style.NumberFormat.NumberFormatId = 2;

                    ws.Range($"A{row}:K{row}").Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{row}:K{row}").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{row}:K{row}").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{row}:K{row}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{row}:K{row}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    ws.Range($"A{tableStartRow}:K{row}").Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{tableStartRow}:K{row}").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{tableStartRow}:K{row}").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{tableStartRow}:K{row}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    row++;
                    row++;

                    var publicTableStartRow = row;
                    ws.Cell($"A{row}").Value = "Código de la Contabilidad Presupuestal y Clasificación Programática del Gasto Público";
                    ws.Cell($"A{row}").Style.Font.Bold = true;
                    ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Range($"A{row}:N{row}").Merge();
                    row++;

                    ws.Cell($"A{row}").Value = "CUENTA MAYOR";
                    ws.Range($"A{row}:B{row}").Merge();

                    //ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    //ws.Cell($"A{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    ws.Cell($"C{row}").Value = "Sector";
                    ws.Cell($"C{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"C{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"C{row}:C{row + 1}").Merge();

                    ws.Cell($"D{row}").Value = "Pliego";
                    ws.Cell($"D{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"D{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"D{row}:D{row + 1}").Merge();

                    ws.Cell($"E{row}").Value = "Programa";
                    ws.Cell($"E{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"E{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"E{row}:E{row + 1}").Merge();

                    ws.Cell($"F{row}").Value = "Sub Programa";
                    ws.Cell($"F{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"F{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"F{row}:F{row + 1}").Merge();

                    ws.Cell($"G{row}").Value = "Proyecto";
                    ws.Cell($"G{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"G{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"G{row}:G{row + 1}").Merge();

                    ws.Cell($"H{row}").Value = "Obra";
                    ws.Cell($"H{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"H{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"H{row}:H{row + 1}").Merge();

                    ws.Cell($"I{row}").Value = "Actividad";
                    ws.Cell($"I{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"I{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"I{row}:I{row + 1}").Merge();

                    ws.Cell($"J{row}").Value = "Tarea";
                    ws.Cell($"J{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"J{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"J{row}:J{row + 1}").Merge();

                    ws.Cell($"K{row}").Value = "Funcional";
                    ws.Cell($"K{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"K{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"K{row}:K{row + 1}").Merge();

                    ws.Cell($"L{row}").Value = "Rubro";
                    ws.Cell($"L{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"L{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"L{row}:L{row + 1}").Merge();

                    ws.Cell($"M{row}").Value = "Dependencia";
                    ws.Cell($"M{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"M{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"M{row}:M{row + 1}").Merge();

                    ws.Cell($"N{row}").Value = "V° B°";
                    ws.Cell($"N{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"N{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"N{row}:N{row + 1}").Merge();
                    row++;

                    ws.Cell($"A{row}").Value = "DEBE";
                    ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"A{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    ws.Cell($"B{row}").Value = "HABER";
                    ws.Cell($"B{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"B{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    row++;

                    ws.Cell($"C{row}").Value = "Gob. Nacional";
                    ws.Cell($"D{row}").Value = "0095";
                    ws.Cell($"L{row}").Value = "09-RDR";

                    ws.Range($"A{publicTableStartRow}:N{row}").Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{publicTableStartRow}:N{row}").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{publicTableStartRow}:N{row}").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{publicTableStartRow}:N{row}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{publicTableStartRow}:N{row}").Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{publicTableStartRow}:N{row}").Style.Font.FontSize = 7;
                    row++;
                    row++;

                    var summaryTableStart = row;
                    ws.Cell($"A{row}").Value = "CONTABILIDAD PATRIMORDIAL";
                    ws.Cell($"A{row}").Style.Font.Bold = true;
                    ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"A{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"A{row}:D{row}").Merge();
                    row++;

                    ws.Cell($"A{row}").Value = "CÓDIGO";
                    ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"A{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"A{row}:B{row}").Merge();

                    ws.Cell($"C{row}").Value = "IMPORTE";
                    ws.Cell($"C{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"C{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range($"C{row}:D{row}").Merge();
                    row++;

                    ws.Cell($"A{row}").Value = "Cuenta Mayor";
                    ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"A{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    ws.Cell($"B{row}").Value = "Sub Cuentas";
                    ws.Cell($"B{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"B{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    ws.Cell($"C{row}").Value = "Debe";
                    ws.Cell($"C{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"C{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    ws.Cell($"D{row}").Value = "Haber";
                    ws.Cell($"D{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"D{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    ws.Range($"A{summaryTableStart}:E{row}").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{summaryTableStart}:E{row}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{summaryTableStart}:E{row}").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{summaryTableStart}:E{row}").Style.Border.RightBorder = XLBorderStyleValues.Thin;

                    row++;
                    row++;

                    ws.Cell($"C{row}").Value = item.Total;
                    ws.Cell($"C{row}").Style.NumberFormat.NumberFormatId = 2;
                    row++;
                    ws.Cell($"D{row}").Value = item.Total;
                    ws.Cell($"D{row}").Style.NumberFormat.NumberFormatId = 2;
                    row++;
                    row++;
                    row++;
                    row++;

                    ws.Cell($"A{row}").Value = "V° B°";
                    ws.Cell($"A{row}").Style.Font.Bold = true;
                    ws.Cell($"A{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"A{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    ws.Cell($"B{row}").Value = "Total ingresos";
                    ws.Cell($"B{row}").Style.Font.Bold = true;
                    ws.Cell($"B{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell($"B{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    ws.Cell($"C{row}").Value = item.Total;
                    ws.Cell($"C{row}").Style.NumberFormat.NumberFormatId = 2;

                    ws.Cell($"D{row}").Value = item.Total;
                    ws.Cell($"D{row}").Style.NumberFormat.NumberFormatId = 2;

                    ws.Cell($"E{summaryTableStart}").Value = $"CONTADOR GENERAL{Environment.NewLine}(Firma y Sello)";
                    ws.Range($"E{summaryTableStart}:H{summaryTableStart + 4}").Merge();
                    ws.Range($"E{summaryTableStart}:H{summaryTableStart + 4}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Range($"E{summaryTableStart}:H{summaryTableStart + 4}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Bottom;
                    ws.Range($"E{summaryTableStart}:H{summaryTableStart + 4}").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range($"E{summaryTableStart}:H{summaryTableStart + 4}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Range($"E{summaryTableStart}:H{summaryTableStart + 4}").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Range($"E{summaryTableStart}:H{summaryTableStart + 4}").Style.Border.RightBorder = XLBorderStyleValues.Thin;

                    ws.Cell($"E{summaryTableStart + 5}").Value = $"TESORERO{Environment.NewLine}(Firma y Sello)";
                    ws.Range($"E{summaryTableStart + 5}:H{row}").Merge();
                    ws.Range($"E{summaryTableStart + 5}:H{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Range($"E{summaryTableStart + 5}:H{row}").Style.Alignment.Vertical = XLAlignmentVerticalValues.Bottom;
                    ws.Range($"E{summaryTableStart + 5}:H{row}").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range($"E{summaryTableStart + 5}:H{row}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Range($"E{summaryTableStart + 5}:H{row}").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Range($"E{summaryTableStart + 5}:H{row}").Style.Border.RightBorder = XLBorderStyleValues.Thin;

                    ws.Range($"A{summaryTableStart}:H{row}").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{summaryTableStart}:H{row}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{summaryTableStart}:H{row}").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Range($"A{summaryTableStart}:H{row}").Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    row++;
                    row++;
                    row++;
                    row++;
                    row++;
                    row++;

                    dayCount++;
                }

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/octet-stream", fileName);
                }
            }
        }

        [HttpGet("reporte-clasificadores-pdf")]
        public async Task<IActionResult> DownloadClassifierReportPdf(string startDate, string endDate, int type, bool isRange = false, bool isPublicSector = false)
        {
            var start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            var end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var days = new List<IncomeReceiptTemplate>();

            if (isRange)
            {
                var day = await _paymentService.GetClassifierReportDataRange(start, end, type, isPublicSector);
                days.Add(day);
            }
            else
            {
                days = await _paymentService.GetClassifierReportData(start, end, type, isPublicSector);
            }

            var logo = string.Empty;

            var logoConfiguration = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_LOGO_PATH);
            if (!string.IsNullOrEmpty(logoConfiguration))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION, logoConfiguration);

                    var extension = Path.GetExtension(logoConfiguration);
                    extension = extension.Replace(".", "");
                    logo = $"data:image/{extension};base64,{Convert.ToBase64String(mem.ToArray())}";
                }
            }
            else
                logo = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 38, Bottom = 10, Left = 10, Right = 10 },
                DocumentTitle = $"RECIBOS DE INGRESOS",
                DPI = 290
            };

            using var resultPdf = new PdfDocument();

            var pages = new List<DinkToPdf.ObjectSettings>();
            var pdfDocuments = new List<PdfDocument>();
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);


            if (days.Count == 0)
            {
                resultPdf.AddPage();
                //return BadRequest("No hay información de pagos en las fechas indicadas");
            }

            foreach (var day in days)
            {
                var model = new ClassifierReportPdfViewModel
                {
                    IncomeReceipt = day,
                    DateRangeText = isRange ? $"DEL {start.ToLocalDateFormat()} AL {end.ToLocalDateFormat()}" : null,
                    Logo = logo,
                    IsPublicSector = isPublicSector
                };

                var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/IncomeReceipt/ClassifierReportPdf.cshtml", model);
                var objectSettings = new DinkToPdf.ObjectSettings
                {
                    HtmlContent = viewToString,
                    WebSettings = { DefaultEncoding = "utf-8" },
                };
                var bodyPdf = new DinkToPdf.HtmlToPdfDocument()
                {
                    GlobalSettings = globalSettings,
                    Objects = {
                        new DinkToPdf.ObjectSettings
                        {
                            HtmlContent = viewToString,
                            WebSettings = {
                                DefaultEncoding = "utf-8"
                            }
                        }
                    }
                };
                var bodyByte = _dinkConverter.Convert(bodyPdf);

                var headerToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/IncomeReceipt/ClassifierReportHeaderPdf.cshtml", model);
                var headerPdf = new DinkToPdf.HtmlToPdfDocument()
                {
                    GlobalSettings = new DinkToPdf.GlobalSettings
                    {
                        ColorMode = DinkToPdf.ColorMode.Color,
                        Orientation = DinkToPdf.Orientation.Portrait,
                        PaperSize = DinkToPdf.PaperKind.A4,
                        Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 50, Left = 10, Right = 10 },
                        DocumentTitle = $"RECIBOS DE INGRESOS",
                        DPI = 290
                    },
                    Objects = {
                        new DinkToPdf.ObjectSettings
                        {
                            HtmlContent = headerToString,
                            WebSettings = {
                                DefaultEncoding = "utf-8"
                            }
                        }
                    }
                };
                var headerByte = _dinkConverter.Convert(headerPdf);

                var dayPdf = _textSharpService.AddHeaderToAllPages(bodyByte, headerByte);
                using var document = PdfReader.Open(new MemoryStream(dayPdf), PdfDocumentOpenMode.Import);

                foreach (var page in document.Pages)
                    resultPdf.AddPage(page);
            }

            var stream = new MemoryStream();
            resultPdf.Save(stream, false);
            var bytes = stream.ToArray();

            bytes = _textSharpService.AddPagination(bytes, iTextSharp.text.BaseColor.BLACK, 8, false, 510, 813, 0, 3);
            bytes = _textSharpService.AddText(bytes, DateTime.UtcNow.ToLocalDateFormat(), iTextSharp.text.BaseColor.BLACK, 8, false, 520, 803, 0);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(bytes, "application/pdf", $"Reporte Recibos.pdf");
        }
    }
}
