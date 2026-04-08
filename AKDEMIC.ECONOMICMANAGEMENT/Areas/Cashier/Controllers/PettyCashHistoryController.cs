using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PettyCashViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Extensions;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.CASHIER)]
    [Area("Cashier")]
    [Route("historial")]
    public class PettyCashHistoryController : BaseController
    {
        private readonly IPettyCashService _pettyCashService;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IUserService _userService;
        private readonly IPaymentService _paymentService;
        private IWebHostEnvironment _hostingEnvironment;

        public PettyCashHistoryController(UserManager<ApplicationUser> userManager,
            IPettyCashService pettyCashService,
            IConverter converter, IViewRenderService viewRenderService,
            IUserService userService,
            IPaymentService paymentService, IWebHostEnvironment hostingEnvironment) : base(userManager)
        {
            _pettyCashService = pettyCashService;
            _dinkConverter = converter;
            _viewRenderService = viewRenderService;
            _userService = userService;
            _paymentService = paymentService;
            _hostingEnvironment = hostingEnvironment;
        }
        /// <summary>
        /// Vista principal del historial de cajas chicas del cajero
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de cajas chicas del cajero
        /// </summary>
        /// <returns>Objeto con lista de cajas chicas</returns>
        [HttpGet("cajas/get")]
        public async Task<IActionResult> GetInvoices()
        {
            var userId = GetUserId();
            var data = await _pettyCashService.GetUserPettyCashes(userId);

            var result = data
                .OrderByDescending(x => x.InitialDate)
                .Select(x => new
                {
                    date = x.InitialDate.ToLocalDateFormat(),
                    initial = x.InitialAmount,
                    collected = x.AmountCollected,
                    declared = x.DeclaredAmount,
                    invoices = x.Invoices.Where(y => y.Canceled).ToList().Count,
                    annulled = x.Invoices.Where(y => y.Annulled).ToList().Count,
                    id = x.Id
                }).ToList();

            return Ok(result);
        }
        /// <summary>
        /// Vista del detalle de la caja chica seleccionada
        /// </summary>
        /// <param name="id">Id de la caja chica</param>
        /// <returns>Vista de detalle</returns>
        [HttpGet("detalle/{id}")]
        public async Task<IActionResult> Detail(Guid id)
        {
            var userId = GetUserId();
            var pettyCash = await _pettyCashService.GetPettyCash(id);

            if (pettyCash == null || userId != pettyCash.UserId) return RedirectToAction("Index");

            var invoices = await _pettyCashService.GetPettyCashInvoices(id);
            var startDate = invoices.OrderBy(x => x.Date).Select(x => x.Date).FirstOrDefault();
            var endDate = invoices.OrderBy(x => x.Date).Select(x => x.Date).LastOrDefault();

            if (startDate == null || endDate == null)
            {
                startDate = pettyCash.InitialDate;
                endDate = pettyCash.InitialDate;
            }

            if (startDate > pettyCash.InitialDate)
            {
                startDate = pettyCash.InitialDate;
            }

            var date = ConvertHelpers.GetStringDatetimeRange(startDate.ToDefaultTimeZone(), endDate.ToDefaultTimeZone());

            var model = new ClosedPettyCashViewModel
            {
                Id = pettyCash.Id,
                InitialAmount = pettyCash.InitialAmount,
                AmountCollected = pettyCash.AmountCollected,
                DeclaredAmount = pettyCash.DeclaredAmount,
                Date = date
            };

            return View(model);
        }
        /// <summary>
        /// Genera el reporte en Excel del detalle de recibos generados en la caja chica
        /// </summary>
        /// <param name="id">Id de la caja chica</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("detalle/{id}/excel")]
        public async Task<IActionResult> Excel(Guid id)
        {
            var pettyCash = await _pettyCashService.GetPettyCash(id);
            var data = await _pettyCashService.GetPettyCashInvoices(id);
            var normalizedDate = pettyCash.InitialDate.ToString("dddd, dd MMMM yyyy", new CultureInfo("es-PE"));

            var result = data.Select(x => new
            {
                number = $"{x.Series}-{x.Number.ToString().PadLeft(CORE.Helpers.ConstantHelpers.Treasury.Invoice.CORRELATIVE_PADLEFT, '0')}",
                client = x.ClientName,
                concept = x.Payments.Select(a => a.ConceptId.HasValue ? a.Concept.Classifier.Code : "").FirstOrDefault(),
                amount = x.TotalAmount,
                state = x.Annulled ? "Anulado" : "Pagado",
                id = x.Id
            }).ToList();

            var total = $"{result.Sum(y => y.amount):F}";
            var dt = new DataTable();

            dt.TableName = "Reporte de Pagos";
            dt.Columns.Add("Nro. Recibo");
            dt.Columns.Add("Descripción");
            dt.Columns.Add("Monto");
            dt.Columns.Add("Estado");

            foreach (var item in result)
            {
                dt.Rows.Add(item.number, item.client/* + ": " + item.concept*/, item.amount, item.state);
                //dt.Rows.Add(item.number, item.client + ": " + item.concept, item.amount, item.state);
            }
            dt.Rows.Add("", "Total", total);

            dt.AcceptChanges();

            string fileName = $"Pagos Realizados {pettyCash.InitialDate:ddMMyyyy}.xlsx";
            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                var ws = wb.Worksheets.Add(dt);

                //ws.AddHeaderToWorkSheet($"CAJA: {normalizedDate}", img, 4);
                ws.AddHeaderToWorkSheet($"CAJA: {normalizedDate}", null, 4);

                //ws.Row(1).InsertRowsAbove(1);
                //ws.Row(2).InsertRowsAbove(1);

                //ws.Cell("A1").Value = "CAJA: " + normalizedDate;
                //ws.Cell("A1").Style.Font.Bold = true;
                //ws.Cell("A1").Style.Font.FontSize = 16;
                //ws.Cell("A1").Style.Alignment.WrapText = true;
                //ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                //ws.Cell("A1").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                //ws.Range("A1:D2").Merge();


                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Genera el reporte en Excel de todas las deudas pagadas en los diferentes recibos de la caja chica
        /// </summary>
        /// <param name="id">Id de la caja chica</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("detalle/{id}/excel-todos-pagos")]
        public async Task<IActionResult> ExcelAllPayment(Guid id)
        {
            var money = new MoneyExtensions();
            var userId = _userManager.GetUserId(User);
            var nameAndLastName = await _userService.GetNameComplete(userId);

            var dataPayment = await _paymentService.GetPaymentWithDataByPettyCashIdClosed(id);
            var query = dataPayment
                            .Select(x => new
                            {
                                SerieNumber = x.Invoice != null ? $"{x.Invoice.Series}-{x.Invoice.Number:00000000}" : "",
                                Date = x.Invoice != null ? $"{x.Invoice.Date:dd-MM-yyyy}" : "",
                                CtaCte = x.CurrentAccountId.HasValue ? x.CurrentAccount.Name : x.ConceptId.HasValue ? x.Concept.CurrentAccount.Name : "",
                                Account = x.Concept != null ? x.Concept.AccountingPlan.Code : "",
                                Quantity = x.Quantity,
                                UnitPrice = x.Quantity <= 0 ? $"S/. {0}" : $"S/. {x.Total / x.Quantity}",
                                TotalAmount = x.Quantity <= 0 ? $"S/. {0}" : $"S/. {x.Total}",
                                //TotalAmount = x.Invoice != null ? $"S/. {x.Invoice.TotalAmount}" : "",
                                ClassName = x.Concept != null ? $"{x.Concept.Classifier.Code}" : "",
                                PayDescription = x.Description,
                                Client = x.Invoice.ClientName,
                                Dni = x.Invoice.Dni,
                                UserNameAndLastName = nameAndLastName
                            }).ToList();

            var dt = new DataTable();

            dt.TableName = "Reporte de Pagos";

            dt.Columns.Add("Serie");
            dt.Columns.Add("Fecha");
            dt.Columns.Add("Cta.Cte");
            dt.Columns.Add("Cta. Contable");
            dt.Columns.Add("Cantidad");
            dt.Columns.Add("Precio Unitario");
            dt.Columns.Add("Monto Total");
            dt.Columns.Add("Clasificador");
            dt.Columns.Add("Descripción de Pago");
            dt.Columns.Add("Dni");
            dt.Columns.Add("Cliente");
            dt.Columns.Add("Tesorero");

            foreach (var item in query)
            {
                dt.Rows.Add(item.SerieNumber, item.Date, item.CtaCte, item.Account, item.Quantity, item.UnitPrice, item.TotalAmount, item.ClassName, item.PayDescription, item.Dni, item.Client.ToUpper(), item.UserNameAndLastName.ToUpper());
            }

            dt.AcceptChanges();

            string fileName = "Pagos Totales Realizados.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Genera el reporte en PDF del detalle de recibos generados en la caja chica
        /// </summary>
        /// <param name="id">Id de la caja chica</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("detalle/{id}/reporte")]
        public async Task<IActionResult> DetailReport(Guid id)
        {
            var userId = GetUserId();
            var user = await _userService.Get(userId);
            var pettyCash = await _pettyCashService.GetPettyCash(id);

            var data = await _pettyCashService.GetPettyCashInvoices(id);

            if (pettyCash == null || userId != pettyCash.UserId) return RedirectToAction("Index");

            var normalizedDate = pettyCash.InitialDate.ToDefaultTimeZone();

            var invoices = await _paymentService.GetInvoiceByPettyCashId(pettyCash.Id);

            var model = new PettyCashReportViewModel
            {
                CollectorUser = user.UserName,
                CollectorName = user.FullName,
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month],
                Year = $"{normalizedDate.Year}",
                NormalizedDate = normalizedDate.ToDateFormat(),
                Total = $"{invoices.Sum(x => x.Total):F}",
                Details = invoices.Select(
                    x => new PettyCashReportDetailViewModel
                    {
                        Number = x.Invoice != null ? $"{x.Invoice.Series} - {x.Invoice.Number:00000000}" : "",
                        Date = x.PaymentDate != null ? x.PaymentDate.ToLocalTimeFormat() : "",
                        ClientName = x.Invoice != null ? x.Invoice.ClientName : "",
                        Account = x.ConceptId.HasValue ? x.Concept.AccountingPlan.Code : "",
                        BroadCastDate = x.PaymentDate != null ? x.PaymentDate.ToLocalDateFormat() : "",
                        Amount = $"{x.Total}",
                        Concept = x.Description
                    }).ToList()
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                //ColorMode = DinkToPdf.ColorMode.Grayscale,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                DocumentTitle = $"Reporte"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/PettyCashReportTemplate.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                //HeaderSettings = { FontName = "Arial", FontSize = 9, Right = "Page [page] of [toPage]", Line = true },
                //FooterSettings = { FontName = "Arial", FontSize = 9, Line = true, Center = "Report Feeder" }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            return File(fileByte, "application/pdf");
        }
        /// <summary>
        /// Genera el reporte en PDF de todas las deudas pagadas en los diferentes recibos de la caja chica
        /// </summary>
        /// <param name="id">Id de la caja chica</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("detalle/{id}/reporte2")]
        public async Task<IActionResult> DetailReport2(Guid id)
        {
            var userId = GetUserId();
            var pettyCash = await _pettyCashService.GetPettyCash(id);

            var data = await _pettyCashService.GetPettyCashInvoices(id);

            if (pettyCash == null || userId != pettyCash.UserId) return RedirectToAction("Index");

            var user = await _userService.Get(userId);

            var normalizedDate = pettyCash.InitialDate.ToDefaultTimeZone();

            var invoices = await _paymentService.GetInvoiceByPettyCashIdV2(pettyCash.Id);

            var model = new PettyCashReportViewModel
            {
                CollectorUser = user.UserName,
                CollectorName = user.FullName,
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month],
                Year = $"{normalizedDate.Year}",
                NormalizedDate = normalizedDate.ToDateFormat(),
                Total = $"{invoices.Where(x => x.Invoice.Canceled && x.Invoice.PettyCash.Closed).Sum(x => x.Total):F}",
                Details = invoices.Select(
                    x => new PettyCashReportDetailViewModel
                    {
                        Number = x.Invoice != null ? $"{x.Invoice.Series}-{x.Invoice.Number:00000000}" : "",
                        Date = x.PaymentDate != null ? x.PaymentDate.ToLocalDateTimeFormat() : "",
                        ClientName = x.Invoice != null ? x.Invoice.ClientName : "",
                        Account = x.ConceptId.HasValue ? x.Concept.AccountingPlan.Code : "",
                        CurrentAccount = x.ConceptId.HasValue ? x.Concept.CurrentAccount.Name : "",
                        BroadCastDate = x.PaymentDate != null ? x.PaymentDate.ToLocalDateTimeFormat() : "",
                        Amount = (x.Invoice.Canceled && !x.Invoice.Annulled) ? $"{x.Total:F2}" : "ANULADO",
                        Concept = x.Description
                    }).ToList(),
                Accounts = invoices
                .Where(y => y.ConceptId.HasValue)
                .GroupBy(y => y.Concept.CurrentAccount.Name)
                .Select(y => new PettyCashReportCurrentAccountViewModel
                {
                    CurrentAccount = y.Key,
                    Total = $"{y.Sum(z => z.Total):F2}"
                }).ToList()
            };

            var annuled = data.Where(x => invoices.Any(y => y.InvoiceId != x.Id) && x.Annulled).ToList();
            var toAdd = annuled.Select(x => new PettyCashReportDetailViewModel
            {
                Number = $"{x.Series} - {x.Number:00000000}",
                Date = x.Date.ToLocalDateTimeFormat(),
                ClientName = x.ClientName,
                Account = "",
                BroadCastDate = x.Date.ToLocalDateTimeFormat(),
                Amount = "-",
                Concept = "ANULADO"
            }).ToList();

            model.Details.AddRange(toAdd);
            model.Details = model.Details.OrderBy(x => x.Number).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                //ColorMode = DinkToPdf.ColorMode.Grayscale,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                DocumentTitle = $"Reporte"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/PettyCashReportTemplate2.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = {
                    FontName = "Arial",
                    FontSize = 8,
                    Line = false,
                    Left = "Oficina de Técnologia Informática",
                    Right = "[page]/[toPage]"

                }
                //HeaderSettings = { FontName = "Arial", FontSize = 9, Right = "Page [page] of [toPage]", Line = true },
                //FooterSettings = { FontName = "Arial", FontSize = 9, Line = true, Center = "Report Feeder" }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            return File(fileByte, "application/pdf");
        }
    }
}
