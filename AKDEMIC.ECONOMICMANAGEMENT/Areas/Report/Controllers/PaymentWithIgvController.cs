// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY)]
    [Area("Report")]
    [Route("reportes/recibos-afectos-igv")]
    public class PaymentWithIgvController : BaseController
    {
        private readonly AkdemicContext _context;
        private readonly IPaymentService _paymentService;
        public PaymentWithIgvController(AkdemicContext context, IPaymentService paymentService)
        {
            _context = context;
            _paymentService = paymentService;
        }

        public IActionResult Index() => View();

        [HttpGet("reporte-excel")]
        public async Task<IActionResult> DownloadConceptDetailExcel(string startDate, string endDate)
        {
            var start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            var end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var payments = await _context.Payments
                .Where(x => x.PaymentDate.HasValue && x.Status == ConstantHelpers.PAYMENT.STATUS.PAID
                && start <= x.PaymentDate.Value && x.PaymentDate.Value <= end
                && x.ConceptId.HasValue
                && x.IgvAmount > 0
                && x.InvoiceId.HasValue)
                .Select(x => new
                {
                    ClassifierCode = x.Concept.Classifier.Code,
                    Classifier = x.Concept.Classifier.Name,
                    PaymentDate = x.PaymentDate.Value,
                    x.IgvAmount,
                    x.SubTotal,
                    x.Total,
                    Client = x.ExternalUserId.HasValue ? x.ExternalUser.FullName : x.User.FullName,
                    Invoice = $"{x.Invoice.Series}-{x.Invoice.Number:00000000}"
                })
                .ToListAsync();

            var classifiers = payments
                .GroupBy(x => new { x.ClassifierCode, x.Classifier })
                .Select(x => new
                {
                    x.Key.ClassifierCode,
                    x.Key.Classifier,
                    Payments = x.GroupBy(y => new { y.Invoice, y.Client, y.PaymentDate })
                                .Select(y => new
                                {
                                    y.Key.Invoice,
                                    y.Key.Client,
                                    Date = y.Key.PaymentDate.ToLocalDateFormat(),
                                    Subtotal = y.Sum(z => z.SubTotal),
                                    Igv = y.Sum(z => z.IgvAmount),
                                    Total = y.Sum(z => z.Total),
                                }).ToList()
                }).ToList();

            var fileName = $"Recibos ingresos.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Style.Font.FontName = "Arial";
                wb.Style.Font.FontSize = 9;

                var row = 1;

                var ws = wb.AddWorksheet("REPORTE");
                row = 2;

                ws.Cell(row, 1).Value = "REPORTE DE RECIBOS AFECTO AL IGV";
                ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell($"A{row}").Style.Font.Bold = true;
                ws.Cell($"A{row}").Style.Font.FontSize = 12;
                ws.Range($"A{row}:G{row}").Merge();
                row++;

                ws.Cell(row, 1).Value = $"DEL {start.ToLocalDateFormat()} AL {end.ToLocalDateFormat()}";
                ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(row, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell($"A{row}").Style.Font.Bold = true;
                ws.Cell($"A{row}").Style.Font.FontSize = 10;
                ws.Range($"A{row}:G{row}").Merge();
                row++;
                row++;

                ws.Cell($"A{row}").Value = "PARTIDA";
                ws.Cell($"B{row}").Value = "NRO RECIBO";
                ws.Cell($"C{row}").Value = "APELLIDOS Y NOMBRES";
                ws.Cell($"D{row}").Value = "FECHA PAGO";
                ws.Cell($"E{row}").Value = "V. VENTA";
                ws.Cell($"F{row}").Value = "I.G.V.";
                ws.Cell($"G{row}").Value = "TOTAL";

                ws.Range($"A{row}:G{row}").Style.Border.TopBorder = XLBorderStyleValues.Dashed;
                ws.Range($"A{row}:G{row}").Style.Border.BottomBorder = XLBorderStyleValues.Dashed;

                row++;

                foreach (var classifier in classifiers)
                {
                    ws.Cell($"A{row}").Value = classifier.ClassifierCode;
                    ws.Cell($"B{row}").Value = classifier.Classifier.ToUpper();
                    ws.Range($"B{row}:G{row}").Merge();

                    ws.Range($"A{row}:G{row}").Style.Font.Bold = true;
                    ws.Range($"A{row}:G{row}").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    row++;

                    foreach (var payment in classifier.Payments)
                    {
                        ws.Cell($"B{row}").Value = payment.Invoice;
                        ws.Cell($"B{row}").Style.Font.FontSize = 9;
                        ws.Cell($"B{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

                        ws.Cell($"C{row}").Value = payment.Client;
                        ws.Cell($"C{row}").Style.Font.FontSize = 9;
                        ws.Cell($"C{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

                        ws.Cell($"D{row}").Value = payment.Date;
                        ws.Cell($"D{row}").Style.Font.FontSize = 9;
                        ws.Cell($"D{row}").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

                        ws.Cell($"E{row}").Value = payment.Subtotal;
                        ws.Cell($"E{row}").Style.Font.FontSize = 9;
                        ws.Cell($"E{row}").Style.NumberFormat.NumberFormatId = 2;

                        ws.Cell($"F{row}").Value = payment.Igv;
                        ws.Cell($"F{row}").Style.Font.FontSize = 9;
                        ws.Cell($"F{row}").Style.NumberFormat.NumberFormatId = 2;

                        ws.Cell($"G{row}").Value = payment.Total;
                        ws.Cell($"G{row}").Style.Font.FontSize = 9;
                        ws.Cell($"G{row}").Style.NumberFormat.NumberFormatId = 2;
                        row++;
                    }

                    ws.Cell($"D{row}").Value = "SUB TOTAL";

                    ws.Cell($"E{row}").Value = classifier.Payments.Sum(x => x.Subtotal);
                    ws.Cell($"E{row}").Style.NumberFormat.NumberFormatId = 2;

                    ws.Cell($"F{row}").Value = classifier.Payments.Sum(x => x.Igv);
                    ws.Cell($"F{row}").Style.NumberFormat.NumberFormatId = 2;

                    ws.Cell($"G{row}").Value = classifier.Payments.Sum(x => x.Total);
                    ws.Cell($"G{row}").Style.NumberFormat.NumberFormatId = 2;

                    ws.Range($"B{row}:G{row}").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    row++;
                }

                ws.Cell($"D{row}").Value = "TOTAL";

                ws.Cell($"E{row}").Value = classifiers.Sum(x => x.Payments.Sum(y => y.Subtotal));
                ws.Cell($"E{row}").Style.NumberFormat.NumberFormatId = 2;

                ws.Cell($"F{row}").Value = classifiers.Sum(x => x.Payments.Sum(y => y.Igv));
                ws.Cell($"F{row}").Style.NumberFormat.NumberFormatId = 2;

                ws.Cell($"G{row}").Value = classifiers.Sum(x => x.Payments.Sum(y => y.Total));
                ws.Cell($"G{row}").Style.NumberFormat.NumberFormatId = 2;

                ws.Range($"A{row}:G{row}").Style.Border.TopBorder = XLBorderStyleValues.Thin;

                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/octet-stream", fileName);
                }
            }
        }
    }
}
