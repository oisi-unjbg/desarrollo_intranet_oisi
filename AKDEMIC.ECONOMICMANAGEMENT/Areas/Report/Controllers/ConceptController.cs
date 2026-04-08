using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.TREASURY_OPERATOR)]
    [Area("Report")]
    [Route("reportes/conceptos")]
    public class ConceptController : BaseController
    {
        private readonly IPaymentService _paymentService;
        private readonly IConceptService _conceptService;
        public ConceptController(UserManager<ApplicationUser> userManager,
             IDataTablesService dataTablesService,
            IPaymentService paymentService,
            IConceptService conceptService) : base(userManager, dataTablesService)
        {
            _paymentService = paymentService;
            _conceptService = conceptService;
        }
        /// <summary>
        /// Vista del reporte de pagos realizados
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de pagos consolidado por concepto
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con lista de conceptos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string startDate, string endDate, string search, byte type = 0)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var result = await _conceptService.GetConceptReportDatatable(sentParameters, start, end, User, search, type);

            return Ok(result);
        }

        [HttpGet("get-total")]
        public async Task<IActionResult> GetTotalAmount(string startDate, string endDate, string search, byte type = 0)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var result = await _conceptService.GetConceptReportTotalAmount(start, end, User, search, type);

            return Ok($"S/. {result:F2}");
        }

        [HttpGet("reporte-excel")]
        public async Task<IActionResult> GetExcelReport(string startDate, string endDate, string search, byte type = 0)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var data = await _conceptService.GetConceptReportExcelData(start, end, User, search, type);

            var dt = new DataTable
            {
                TableName = "CONCEPTOS"
            };

            dt.Columns.Add("CTA. CONTABLE");
            dt.Columns.Add("CLASIFICADOR");
            dt.Columns.Add("COD. CONCEPTO");
            dt.Columns.Add("CONCEPTO");
            dt.Columns.Add("CANTIDAD");
            dt.Columns.Add("IMPORTE");
            dt.Columns.Add("CTA. BANCARIA");

            foreach (var item in data)
            {
                dt.Rows.Add(
                    item.AccountingPlan,
                    item.Classifier,
                    item.Code,
                    item.Name,
                    item.Count,
                    item.Total,
                    item.CurrentAccount
                    );
            }

            dt.Rows.Add("", "", "", "Total:", data.Sum(x => x.Count), data.Sum(x => x.Total), "");

            dt.AcceptChanges();

            var fileName = $"INGRESOS POR CONCEPTO.xlsx";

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
                ws.Range($"A2:G2").Merge();

                ws.Cell(3, 1).Value = "VENTAS MENSUALES - RESUMEN POR CONCEPTO";
                ws.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Range($"A3:G3").Merge();

                var dateText = $"{start.ToLocalDateFormat()} - {end.ToLocalDateFormat()}";
                ws.Cell(4, 1).Value = dateText;
                ws.Cell(4, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(4, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Range($"A4:G4").Merge();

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


        [HttpGet("get-pagos-excel")]
        public async Task<IActionResult> GetPaymentsExcel(Guid id, string startDate, string endDate, byte type = 0)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var concept = await _conceptService.GetWithIncludes(id);
            var payments = await _conceptService.GetPaymentsByConceptId(id, start, end, type);

            var dt = new DataTable
            {
                TableName = "REPORTE"
            };

            dt.Columns.Add("Numero-Serie");
            dt.Columns.Add("Creado por");
            dt.Columns.Add("Tipo");
            dt.Columns.Add("Descripción");
            dt.Columns.Add("Usuario Relacionado");
            dt.Columns.Add("Fec. Emisión");
            dt.Columns.Add("Fec. Pago");
            dt.Columns.Add("Cantidad");
            dt.Columns.Add("Monto Total");

            foreach (var item in payments)
            {
                dt.Rows.Add(
                    $"{item.Serie}",
                    item.CreatedBy,
                    item.PaymentType,
                    item.Description,
                    item.User,
                    item.IssueDate,
                    item.PaymentDate,
                    item.Quantity,
                    item.TotalAmount
                    );
            }

            dt.Rows.Add(
                    "",
                    "",
                    "",
                    "",
                    "",
                    "",
                    "",
                    "TOTAL:",
                    payments.Sum(x => x.TotalAmount)
                    );

            dt.AcceptChanges();

            var fileName = $"PAGOS {concept.Code}.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"PAGOS ASOCIADOS AL CONCEPTO {concept.Code} - {concept.Description}", null /*img*/, 9);

                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }

        }
    }
}
