using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.BankFileViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.ViewModels.BankPayment;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN + "," + ConstantHelpers.ROLES.TREASURY + "," + CORE.Helpers.ConstantHelpers.ROLES.TREASURY_CHIEF + "," + ConstantHelpers.ROLES.INCOMES + "," + ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.BANK_COLLECTION + "," + ConstantHelpers.ROLES.TREASURY_OPERATOR)]
    [Area("Report")]
    [Route("reportes/pagos-banco")]
    public class BankPaymentController : BaseController
    {
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IPaymentService _paymentService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IConverter _converter;
        private readonly IConfigurationService _configurationService;
        private readonly IConceptService _conceptService;
        private readonly IEntityLoadFormatService _entityLoadFormatService;

        public BankPaymentController(IPaymentService paymentService, IConverter dinkConverter, IConfigurationService configurationService,
            IDataTablesService dataTablesService, IConverter converter, IConceptService conceptService,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            IEntityLoadFormatService entityLoadFormatService)
        {
            _dinkConverter = dinkConverter;
            _paymentService = paymentService;
            _dataTablesService = dataTablesService;
            _converter = converter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
            _configurationService = configurationService;
            _conceptService = conceptService;
            _entityLoadFormatService = entityLoadFormatService;
        }
        /// <summary>
        /// Vista del reporte de ingresos cargados por archivos de bancos
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de ingresos por banco en el rango de fechas
        /// </summary>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Retorna la lista de ingresos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string startDate, string endDate, string search, Guid? formatId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var result = await _paymentService.GetBankPaymentDatatableReport(parameters, start, end, formatId, User, search);

            return Ok(result);
        }
        /// <summary>
        /// Retorna el monto total de los ingresos en el rango de fechas indicado
        /// </summary>
        /// <param name="startDate">Fecha inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Monto decimal</returns>
        [HttpGet("get/total")]
        public async Task<IActionResult> GetTotalAmount(string startDate, string endDate, string search)
        {
            DateTime? start = null;
            DateTime? end = null;

            if (!string.IsNullOrEmpty(startDate)) start = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            if (!string.IsNullOrEmpty(endDate)) end = ConvertHelpers.DatepickerToUtcDateTime(endDate).AddDays(1).AddTicks(-1);

            var result = await _paymentService.GetBankPaymentTotalAmount(start, end, User, search);

            return Ok(result);
        }
        /// <summary>
        /// Genera el PDF con los ingresos generados por archivos de banco en una fecha
        /// </summary>
        /// <param name="date">Fecha</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("get-pdf")]
        public async Task<IActionResult> GetPdf(string date)
        {
            var data = await _paymentService.GetAllBankPaymentByDate(date);
            var searchDate = ConvertHelpers.DatepickerToDatetime(date);
            var model = new BankPaymentViewModel
            {
                Date = searchDate.Day + " de " + ConstantHelpers.MONTHS.VALUES[searchDate.Month] + " " + searchDate.Year,
                Details = new List<Detail>()
            };

            var total = 0M;
            foreach (var item in data)
            {
                total += item.Total;
                model.Details.Add(new Detail
                {
                    Amount = $"{item.Total}",
                    Code = item.Concept.Code,
                    Description = item.Concept.Description,
                    Transaction = "0"
                });
            }
            model.TotalAmount = $"{total}";
            model.TotalTransaction = "0";

            var globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Margins = new MarginSettings
                {
                    Bottom = 10,
                    Left = 10,
                    Right = 10,
                    Top = 10,
                },
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4
            };

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Report/Views/BankPayment/ReportPdf.cshtml", model);
            //var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/views/pdf/pdf.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                WebSettings = { DefaultEncoding = "UTF-8", /*UserStyleSheet = userStyleSheet*/ }
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _converter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Reporte-pagos-banco.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            //return View(@"/Areas/Report/Views/BankPayment/ReportPdf.cshtml", model);
            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }
        /// <summary>
        /// Genera el reporte de ingresos bancarios totales por conceptos en el rango de fechas en formato PDF
        /// </summary>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte-general")]
        public async Task<IActionResult> DownloadGeneralInvoiceReportPdf(string startDate, string endDate, string search, Guid formatId)
        {
            var start = ConvertHelpers.DatepickerToDatetime(startDate);
            var end = ConvertHelpers.DatepickerToDatetime(endDate);

            var payments = await _paymentService.GetAllBankPaymentsByDateRange(formatId, $"{start:yyyyMMdd}", $"{end:yyyyMMdd}", User, search);
            var format = await _entityLoadFormatService.Get(formatId);
            var transactionConceptId = format.TransactionConceptId;

            var date = GetStringDatetimeRange(start, end);

            var concepts = payments
                .Where(x => x.ConceptId.HasValue)
                .GroupBy(x => x.ConceptId)
                .Select(x => new GeneralReportConceptViewModel
                {
                    Code = x.Key != transactionConceptId ? x.FirstOrDefault().Concept.BankCode.PadLeft(8, '0') : "",
                    Name = x.FirstOrDefault().Concept.Description,
                    Transactions = x.Key.Value == transactionConceptId ? 0 : x.Count(),
                    Amount = x.Sum(y => y.Total),
                    IsTransactionConcept = x.Key.Value == transactionConceptId
                }).OrderBy(x => x.IsTransactionConcept).ThenBy(x => x.Code).ToList();

            var model = new GeneralReportViewModel
            {
                DateRange = date,
                CurrentAccount = payments.Any(x => x.Id != transactionConceptId) && payments.FirstOrDefault(x => x.Id != transactionConceptId).CurrentAccountId.HasValue
                ? payments.FirstOrDefault(x => x.Id != transactionConceptId).CurrentAccount.Name : "---",
                TotalTransactions = concepts.Sum(x => x.Transactions),
                TotalAmount = payments.Sum(x => x.Total),
                Concepts = concepts
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                DocumentTitle = startDate == endDate ? $"Pagos Realizados en Banco - {startDate}" : $"Pagos Realizados en Banco - {startDate} - {endDate}"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/BankFile/GeneralReportPdf.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);
            var filename = $"{globalSettings.DocumentTitle}.pdf";

            return File(fileByte, "application/pdf", filename);
        }
        /// <summary>
        /// Genera el reporte de ingresos bancarios totales por conceptos en el rango de fechas en formato Excel
        /// </summary>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("reporte-general-excel")]
        public async Task<IActionResult> DownloadGeneralInvoiceReportExcel(Guid formatId, string startDate, string endDate, string search)
        {
            var start = ConvertHelpers.DatepickerToDatetime(startDate);
            var end = ConvertHelpers.DatepickerToDatetime(endDate);
            var payments = await _paymentService.GetAllBankPaymentsByDateRange(formatId, $"{start:yyyyMMdd}", $"{end:yyyyMMdd}", User, search);

            payments = payments.OrderBy(x => x.IssueDate);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("secuencia");
            dt.Columns.Add("des_pag");
            dt.Columns.Add("num_doc");
            dt.Columns.Add("imp_pag");
            dt.Columns.Add("fch_pag");
            dt.Columns.Add("hra_pag");
            dt.Columns.Add("cod_caj");
            dt.Columns.Add("cod_age");
            dt.Columns.Add("con_pag");
            dt.Columns.Add("nom_cli");
            dt.Columns.Add("cuenta");

            foreach (var item in payments)
            {
                var document = "";
                var name = "";

                if (!string.IsNullOrEmpty(item.UserId))
                {
                    if (!string.IsNullOrEmpty(item.User.Document))
                        document = item.User.Document.PadLeft(15, '0');
                    else if (!string.IsNullOrEmpty(item.User.Dni))
                        document = item.User.Dni.PadLeft(15, '0');

                    name = item.User.FullName;
                }
                if (item.ExternalUserId.HasValue && item.ExternalUserId != Guid.Empty)
                {
                    document = item.ExternalUser.DocumentNumber.PadLeft(15, '0');
                    name = item.ExternalUser.FullName;
                }

                dt.Rows.Add(
                 item.OperationCodeB,
                 item.Concept.Description,
                 document,
                 item.Total,
                 $"{item.PaymentDate.ToDefaultTimeZone():yyyy-MM-dd}",
                 $"{item.PaymentDate.ToDefaultTimeZone():HHmmss}",
                 item.BankCashierCode,
                 item.BankAgentCode,
                 item.BankCondition,
                 name,
                 item.CurrentAccountId.HasValue ? item.CurrentAccount.Name.Replace("-", "") : ""
                 );
            }


            dt.AcceptChanges();

            var fileName = $"Detalle de pagos - {startDate}{endDate}.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Vista del reporte consolidado de ingresos bancarios por concepto
        /// </summary>
        /// <param name="startDate">Fecha de inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <returns>Vista ddel reporte consolidado</returns>
        [HttpGet("consolidado")]
        public async Task<IActionResult> Summary(Guid formatId, string startDate, string endDate)
        {
            var start = ConvertHelpers.DatepickerToDatetime(startDate);
            var end = ConvertHelpers.DatepickerToDatetime(endDate);

            var payments = await _paymentService.GetAllBankPaymentsByDateRange(formatId, $"{start:yyyyMMdd}", $"{end:yyyyMMdd}", User);

            var format = await _entityLoadFormatService.Get(formatId);
            var transactionConceptId = format.TransactionConceptId;

            var concepts = payments
                .GroupBy(x => new { x.ConceptId, x.Concept.Description })
                .Select(x => new ConceptViewModel
                {
                    Id = x.Key.ConceptId.Value,
                    Code = x.Key.ConceptId.Value != transactionConceptId ? !string.IsNullOrEmpty(x.FirstOrDefault().Concept.BankCode) ? x.FirstOrDefault().Concept.BankCode.PadLeft(8, '0') : "" : "",
                    Concept = x.Key.Description,
                    Transactions = x.Key.ConceptId.Value == transactionConceptId ? 0 : x.Count(),
                    TotalAmount = x.Sum(y => y.Total),
                    IsBankTransactionConcept = x.Key.ConceptId.Value == transactionConceptId
                }).OrderBy(x => x.IsBankTransactionConcept).ThenBy(x => x.Code).ToList();

            var model = new ProcessedDataViewModel
            {
                StartDate = $"{start:dd/MM/yyyy}",
                StartDateDatetime = start,
                EndDate = $"{end:dd/MM/yyyy}",
                EndDateDateTime = end,
                TotalTransactions = concepts.Sum(x => x.Transactions),
                TotalAmount = payments.Sum(x => x.Total),
                Concepts = concepts,
                StartDateString = startDate, //$"{start:yyyyMMdd}",
                EndDateString = endDate, //$"{end:yyyyMMdd}"
                EntityFormatId = formatId
            };

            return View(model);
        }
        /// <summary>
        /// Genera el reporte de ingresos bancarios en formato Excel del concepto indicado
        /// </summary>
        /// <param name="id">Id del concepto</param>
        /// <param name="startDate">Fecha inicio</param>
        /// <param name="endDate">Fecha fin</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("reporte-excel")]
        public async Task<IActionResult> DownloadConceptDetailExcel(Guid id, Guid formatId, string startDate, string endDate)
        {
            var concept = await _conceptService.GetWithIncludes(id);
            var start = ConvertHelpers.DatepickerToDatetime(startDate);
            var end = ConvertHelpers.DatepickerToDatetime(endDate);
            var payments = await _paymentService.GetAllBankPaymentsByDateRange(formatId, $"{start:yyyyMMdd}", $"{end:yyyyMMdd}", id, User);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("secuencia");
            dt.Columns.Add("des_pag");
            dt.Columns.Add("num_doc");
            dt.Columns.Add("imp_pag");
            dt.Columns.Add("fch_pag");
            dt.Columns.Add("hra_pag");
            dt.Columns.Add("cod_caj");
            dt.Columns.Add("cod_age");
            dt.Columns.Add("con_pag");
            dt.Columns.Add("nom_cli");
            dt.Columns.Add("cuenta");

            foreach (var item in payments)
            {
                var document = "";
                var name = "";

                if (!string.IsNullOrEmpty(item.UserId))
                {
                    if (!string.IsNullOrEmpty(item.User.Document))
                        document = item.User.Document.PadLeft(15, '0');
                    else if (!string.IsNullOrEmpty(item.User.Dni))
                        document = item.User.Dni.PadLeft(15, '0');

                    name = item.User.FullName;
                }
                if (item.ExternalUserId.HasValue && item.ExternalUserId != Guid.Empty)
                {
                    document = item.ExternalUser.DocumentNumber.PadLeft(15, '0');
                    name = item.ExternalUser.FullName;
                }

                dt.Rows.Add(
                 item.OperationCodeB,
                 item.Concept.Description,
                 document,
                 item.Total,
                 $"{item.PaymentDate.ToDefaultTimeZone():yyyy-MM-dd}",
                 $"{item.PaymentDate.ToDefaultTimeZone():HHmmss}",
                 item.BankCashierCode,
                 item.BankAgentCode,
                 item.BankCondition,
                 name,
                 item.CurrentAccountId.HasValue ? item.CurrentAccount.Name.Replace("-", "") : ""
                 );
            }


            dt.AcceptChanges();

            var fileName = $"{concept.Code} - Detalle de pagos - {startDate}{endDate}.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Retorna la lista de formatos de carga de batch del banco
        /// </summary>
        /// <returns>Objeto con la lista de formatos</returns>
        [HttpGet("obtener-formatos-carga")]
        public async Task<IActionResult> GetEntityLoadFormats()
        {
            var result = await _entityLoadFormatService.EntityLoadSelect2();
            return Ok(result);
        }

        /// <summary>
        /// Método privado para generar el texto del rango de fechas
        /// </summary>
        /// <param name="start">Fecha inicio</param>
        /// <param name="end">Fecha fin</param>
        /// <returns>Texto</returns>
        private string GetStringDatetimeRange(DateTime start, DateTime end)
        {
            var date = "";

            if (start.Date == end.Date)
                date = $"{start.Date.Day.ToString().PadLeft(2, '0')} de {ConstantHelpers.MONTHS.VALUES[start.Date.Month]} de {start.Date.Year}";
            else if (start.Date.Month == end.Date.Month && start.Date.Year == end.Date.Year)
                date = $"{start.Date.Day.ToString().PadLeft(2, '0')} al {end.Date.Day.ToString().PadLeft(2, '0')} de {ConstantHelpers.MONTHS.VALUES[start.Date.Month]} de {start.Date.Year}";
            else if (start.Date.Year == end.Date.Year)
                date = $"{start.Date.Day.ToString().PadLeft(2, '0')} de {ConstantHelpers.MONTHS.VALUES[start.Date.Month]} al {end.Date.Day.ToString().PadLeft(2, '0')} de {ConstantHelpers.MONTHS.VALUES[end.Date.Month]} de {start.Date.Year}";
            else
                date = $"{start.Date.Day.ToString().PadLeft(2, '0')} de {ConstantHelpers.MONTHS.VALUES[start.Date.Month]} de {start.Date.Year} al {end.Date.Day.ToString().PadLeft(2, '0')} de {ConstantHelpers.MONTHS.VALUES[end.Date.Month]} de {end.Date.Year}";

            return date;
        }


    }
}
