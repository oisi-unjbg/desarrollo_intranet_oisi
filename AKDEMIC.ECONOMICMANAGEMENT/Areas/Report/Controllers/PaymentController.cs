using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.TREASURY + "," + ConstantHelpers.ROLES.TREASURY_CHIEF + "," + ConstantHelpers.ROLES.INCOMES + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.TREASURY_OPERATOR)]
    [Area("Report")]
    [Route("reportes/pagos")]
    public class PaymentController : BaseController
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(
            IPaymentService paymentService,
            IDataTablesService dataTablesService
        ) : base(dataTablesService)
        {
            _paymentService = paymentService;
        }
        /// <summary>
        /// Vista del reporte de ingresos detallados en el año
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de ingresos obtenidos en el año indicado
        /// </summary>
        /// <param name="dependencyId">Id de la dependencia</param>
        /// <param name="year">Año</param>
        /// <returns>Objeto con la lista de ingresos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string startDate, string endDate, byte type, Guid? formatId = null, string userId = null)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _paymentService.GetPaymentReportDatatableData(sentParameters, start, end, type, formatId, userId);

            return Ok(result);
        }

        [HttpGet("reporte-excel")]
        public async Task<IActionResult> DownloadExcelReport(string startDate, string endDate, byte type, Guid? formatId = null, string userId = null)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var data = await _paymentService.GetPaymentReportData(start, end, type, formatId, userId);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("COMP.");
            dt.Columns.Add("SERIE");
            dt.Columns.Add("NÚMERO");
            dt.Columns.Add("FEC. EMISIÓN");
            dt.Columns.Add("DOCUMENTO");
            dt.Columns.Add("RAZÓN SOCIAL");
            dt.Columns.Add("CLASIFICADOR");
            dt.Columns.Add("PRODUCTO / SERVICIO");
            dt.Columns.Add("CANTIDAD");
            dt.Columns.Add("IMPORTE");
            dt.Columns.Add("N° CTA");
            dt.Columns.Add("CAJERO");

            foreach (var item in data.OrderBy(x => x.Date).ToList())
            {
                var date = item.Date.ToLocalDateTimeFormat();
                var documentType = "";
                switch (item.DocumentType)
                {
                    case 1: documentType = "Boleta Interna"; break;
                    case 2: documentType = "Boleta de Venta"; break;
                    case 3: documentType = "Factura"; break;
                    default:
                        documentType = "Pago Banco";
                        break;
                }

                dt.Rows.Add(documentType, item.Series, item.Number, date, item.Document, item.ClientName, item.Classifier, item.Concept, item.Quantity, item.Total, item.AccountingPlan, item.Cashier);
            }

            dt.Rows.Add(
               "",
               "",
               "",
               "",
               "",
               "",
               "",
               "",
               "TOTAL:",
               data.Sum(x => x.Total),
               "",
               ""
               );

            dt.AcceptChanges();

            var fileName = $"Reporte de Pagos.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Pagos Realizados", null, 12);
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
