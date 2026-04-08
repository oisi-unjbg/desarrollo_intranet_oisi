using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.CashierViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Extensions;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/cajeros")]
    public class CashierController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IPettyCashService _pettyCashService;
        private readonly IPaymentService _paymentService;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly ICashierDependencyService _cashierDependencyService;
        private readonly IInvoiceService _invoiceService;
        private readonly IInvoiceDetailsService _invoiceDetailsService;
        private readonly IIncomeService _incomeService;
        private readonly IConceptService _conceptService;

        public CashierController(UserManager<ApplicationUser> userManager,
            IUserService userService, IDataTablesService dataTablesService,
            IPettyCashService pettyCashService,
            IPaymentService paymentService,
            IConverter converter, IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            ICashierDependencyService cashierDependencyService,
            IInvoiceDetailsService invoiceDetailsService,
            IInvoiceService invoiceService,
            IIncomeService incomeService,
            IConceptService conceptService) : base(userManager, dataTablesService)
        {
            _userService = userService;
            _dinkConverter = converter;
            _viewRenderService = viewRenderService;
            _pettyCashService = pettyCashService;
            _paymentService = paymentService;
            _hostingEnvironment = hostingEnvironment;
            _cashierDependencyService = cashierDependencyService;
            _invoiceDetailsService = invoiceDetailsService;
            _invoiceService = invoiceService;
            _incomeService = incomeService;
            _conceptService = conceptService;

        }
        /// <summary>
        /// Vista inicial de la gestión de cajeros
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de usuarios con el rol de cajero
        /// </summary>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de cajeros</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _userService.GetUserCashierDatatable(sentParameters);
            return Ok(result);
        }
        /// <summary>
        /// Método para actualizar los centros de costo del cajero indicado
        /// </summary>
        /// <param name="model">Modelo con información de los centros</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar/centros")]
        public async Task<IActionResult> UpdateCashierDependencies(DependencyViewModel model)
        {
            var oldDependencies = await _cashierDependencyService.GetCashierDependeciesByIdList(model.Id);

            _cashierDependencyService.RemoveRange(oldDependencies);

            var newDependencies = model.Dependencies
                .Select(x => new CashierDependency
                {
                    UserId = model.Id,
                    DependencyId = x
                }).ToList();

            await _cashierDependencyService.InserRange(newDependencies);

            return Ok();
        }
        /// <summary>
        /// Redirige a la vista del historial de cajas chicas del usuario
        /// </summary>
        /// <param name="userId">Id del usuario</param>
        /// <returns>Vista del historial de cajas</returns>
        [HttpGet("{userId}/historial")]
        public async Task<IActionResult> CashierHistory(string userId)
        {
            ViewBag.UserId = userId;
            var user = await _userService.Get(userId);
            ViewBag.FullName = user.FullName;
            return View();
        }
        /// <summary>
        /// Retorna la lista de cajas chicas del usuario
        /// </summary>
        /// <param name="userId">Id del usuario</param>
        /// <returns>Lista de cajas</returns>
        [HttpGet("{userId}/historial/get-cajas")]
        public async Task<IActionResult> GetInvoices(string userId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _pettyCashService.GetUserPettyCashesDatatable(parameters, userId);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la vista detallada de la caja chica seleccionada
        /// </summary>
        /// <param name="userId">Id del usuario</param>
        /// <param name="id">Id de la caja chica</param>
        /// <returns>Vista del detalle de caja chica</returns>
        [HttpGet("{userId}/historial/get-cajas/detalle/{id}")]
        public async Task<IActionResult> CashierHistoryDetail(string userId, Guid id)
        {
            var pettyCash = await _pettyCashService.GetPettyCash(id);
            var user = await _userService.Get(userId);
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
                UserName = user.UserName,
                Id = pettyCash.Id,
                UserId = userId,
                UserFullName = user.FullName,
                InitialAmount = pettyCash.InitialAmount,
                AmountCollected = pettyCash.AmountCollected,
                DeclaredAmount = pettyCash.DeclaredAmount,
                Date = date,
                UpdatedBy = !string.IsNullOrEmpty(pettyCash.UpdatedBy) && pettyCash.UpdatedBy != pettyCash.CreatedBy ? pettyCash.UpdatedBy : null,
            };

            return View(model);
        }

        [HttpPost("historial/detalle/actualiza-monto")]
        public async Task<IActionResult> UpdateDeclaredAmount(Guid id, decimal amount)
        {
            var pettyCash = await _pettyCashService.GetPettyCash(id);
            pettyCash.DeclaredAmount = amount;
            await _pettyCashService.Update(pettyCash);
            return Ok();
        }

        /// <summary>
        /// Retorna la lista de recibos generados en la caja chica
        /// </summary>
        /// <param name="id">Id de la caja chica</param>
        /// <returns>Objeto con la lista de recibos</returns>
        [HttpGet("{userId}/historial/{id}/recibos/get")]
        public async Task<IActionResult> GetInvoices(Guid id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _pettyCashService.GetInvoiceDatatable(sentParameters, id);

            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte de formato Excel del detalle de recibos generados en la caja chica
        /// </summary>
        /// <param name="id">Id de la caja chica</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("{userId}/historial/detalle/{id}/excel")]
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
            dt.Columns.Add("Cliente");
            //dt.Columns.Add("Clasificador");
            dt.Columns.Add("Monto");
            dt.Columns.Add("Estado");

            foreach (var item in result)
            {
                dt.Rows.Add(item.number, item.client/*, item.concept*/, item.amount, item.state);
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

                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();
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
        /// Genera el reporte detallado de deudas pagadas en la caja chica en formato Excel
        /// </summary>
        /// <param name="id">Id de la caja chica</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("{userId}/historial/detalle/{id}/excel-todos-pagos")]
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
                                //TotalAmount = x.Invoice != null ? $"S/. {x.Invoice.TotalAmount}" : "",
                                TotalAmount = $"S/. {x.Total}",
                                ClassName = x.Concept != null ? $"{x.Concept.Classifier.Code}" : "",
                                PayDescription = x.Description,
                                Client = x.Invoice.ClientName,
                                UserNameAndLastName = nameAndLastName
                            }).ToList();

            var dt = new DataTable();

            dt.TableName = "Reporte de Pagos";

            dt.Columns.Add("Serie");
            dt.Columns.Add("Fecha");
            dt.Columns.Add("Cta.Cte");
            dt.Columns.Add("Cta. Contable");
            dt.Columns.Add("Monto Total");
            dt.Columns.Add("Clasificador");
            dt.Columns.Add("Descripción de Pago");
            dt.Columns.Add("Cliente");
            dt.Columns.Add("Tesorero");

            foreach (var item in query)
            {
                dt.Rows.Add(item.SerieNumber, item.Date, item.CtaCte, item.Account, item.TotalAmount, item.ClassName, item.PayDescription, item.Client.ToUpper(), item.UserNameAndLastName.ToUpper());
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
        /// Genera el reporte de formato PDF del detalle de recibos generados en la caja chica
        /// </summary>
        /// <param name="id">Id de la caja chica</param>
        /// <param name="userId">Id del usuario</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("{userId}/historial/detalle/{id}/reporte")]
        public async Task<IActionResult> DetailReport(string userId, Guid id)
        {
            var user = await _userService.Get(userId);
            var pettyCash = await _pettyCashService.GetPettyCash(id);

            var normalizedDate = pettyCash.InitialDate.ToDefaultTimeZone();

            //var invoices = await _paymentService.GetInvoiceByPettyCashId(pettyCash.Id);
            var invoiceDetails = await _invoiceDetailsService.GetByPettyCash(pettyCash.Id);

            var model = new Cashier.ViewModels.PettyCashViewModels.PettyCashReportViewModel
            {
                CollectorUser = user.UserName,
                CollectorName = user.FullName,
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month],
                Year = $"{normalizedDate.Year}",
                NormalizedDate = normalizedDate.ToDateFormat(),
                Total = $"{invoiceDetails.Where(x => !x.Invoice.Annulled).Sum(x => x.Total):F}",
                Details = invoiceDetails
                .Select(x => new Cashier.ViewModels.PettyCashViewModels.PettyCashReportDetailViewModel
                {
                    InvoiceAnnulled = x.Invoice.Annulled,
                    Number = $"{x.Invoice.Series}-{x.Invoice.Number:00000000}",
                    Date = x.Invoice.Date.ToDefaultTimeZone().ToLocalTimeFormat(),
                    ClientName = x.Invoice.ClientName,
                    Account = x.ConceptId.HasValue ? x.Concept.AccountingPlan.Code : "",
                    BroadCastDate = x.Invoice.Date.ToDefaultTimeZone().ToLocalDateFormat(),
                    Amount = $"{x.Total}",
                    InvoicePaymentType = x.Invoice.PaymentType,
                    Concept = x.Invoice.Annulled ? "ANULADO" : x.Description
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
        /// Genera el reporte de deudas pagadas en la caja chica en formato PDF
        /// </summary>
        /// <param name="userId">Id del usuario</param>
        /// <param name="id">Id de la caja chica</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("{userId}/historial/detalle/{id}/reporte2")]
        public async Task<IActionResult> DetailReport2(string userId, Guid id)
        {
            var pettyCash = await _pettyCashService.GetPettyCash(id);

            var data = await _pettyCashService.GetPettyCashInvoices(id);

            var user = await _userService.Get(userId);

            var normalizedDate = pettyCash.InitialDate.ToDefaultTimeZone();

            var invoices = await _paymentService.GetInvoiceByPettyCashIdV2(pettyCash.Id);

            var model = new Cashier.ViewModels.PettyCashViewModels.PettyCashReportViewModel
            {
                CollectorUser = user.UserName,
                CollectorName = user.FullName,
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month],
                Year = $"{normalizedDate.Year}",
                NormalizedDate = normalizedDate.ToDateFormat(),
                Total = $"{invoices.Where(x => x.Invoice.Canceled && x.Invoice.PettyCash.Closed).Sum(x => x.Total):F}",
                Details = invoices.Select(
                    x => new Cashier.ViewModels.PettyCashViewModels.PettyCashReportDetailViewModel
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
                .Select(y => new Cashier.ViewModels.PettyCashViewModels.PettyCashReportCurrentAccountViewModel
                {
                    CurrentAccount = y.Key,
                    Total = $"{y.Sum(z => z.Total):F2}"
                }).ToList()
            };

            var annuled = data.Where(x => invoices.Any(y => y.InvoiceId != x.Id) && x.Annulled).ToList();
            var toAdd = annuled.Select(x => new Cashier.ViewModels.PettyCashViewModels.PettyCashReportDetailViewModel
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


        /// <summary>
        /// Vista de edición de un recibo
        /// </summary>
        /// <param name="id">Id del recibo</param>
        /// <returns>Vista de edición de recibo</returns>
        [HttpGet("{userId}/historial/detalle/{pettyCashId}/recibo/{id}/editar")]
        public async Task<IActionResult> EditInvoice(string userId, Guid pettyCashId, Guid id)
        {
            var invoice = await _invoiceService.GetInclude(id);

            var model = new Cashier.ViewModels.PettyCashViewModels.EditInvoiceViewModel
            {
                InvoiceId = invoice.Id,
                Invoice = $"{invoice.Series}-{invoice.Number:00000000}",
                ClientName = invoice.ExternalUserId.HasValue ? invoice.ExternalUser.FullName : !string.IsNullOrEmpty(invoice.UserId) ? invoice.User.FullName : invoice.ClientName,
                Comment = invoice.Comment,
                Date = invoice.Date.ToLocalDateFormat(),
                SaleType = CORE.Helpers.ConstantHelpers.Treasury.DocumentType.NAMES[invoice.DocumentType],
                Subtotal = invoice.Subtotal,
                Igv = invoice.IgvAmount,
                Total = invoice.TotalAmount
            };

            var payments = await _paymentService.GetPaymentListByInvoiceId(id);

            model.Details = payments
                .Select(x => new Cashier.ViewModels.PettyCashViewModels.InvoiceDetailViewModel
                {
                    PaymentId = x.Id,
                    ConceptId = x.ConceptId.HasValue ? x.ConceptId.Value : Guid.Empty,
                    Concept = x.ConceptId.HasValue ? $"{x.Concept.AccountingPlan.Code} - {x.Description}" : x.Description,
                    Amount = x.Total,
                    CurrentAccount = x.CurrentAccount.Name,
                    Quantity = x.Quantity
                }).ToList();

            ViewData["User"] = userId;
            ViewData["PettyCash"] = pettyCashId;

            return View(model);
        }
        /// <summary>
        /// Método para guardar las modificaciones del recibo
        /// </summary>
        /// <param name="id">Id del recibo</param>
        /// <param name="model">Modelo con los datos actualizados</param>
        /// <returns>Id del recibo</returns>
        [HttpPost("recibo/editar")]
        public async Task<IActionResult> EditInvoice(Cashier.ViewModels.PettyCashViewModels.EditInvoiceViewModel model)
        {
            var userId = GetUserId();
            var pettyCash = await _pettyCashService.GetUserPettyCashWithSerialNumber(userId);

            var invoice = await _invoiceService.GetInvoice(model.InvoiceId);
            invoice.Comment = model.Comment;

            var payments = await _paymentService.GetPaymentListByInvoiceId(model.InvoiceId);

            var oldIncomes = await _incomeService.GetByInvoiceId(model.InvoiceId);
            await _incomeService.DeleteRange(oldIncomes);

            var oldDetails = await _invoiceDetailsService.GetByInvoice(model.InvoiceId);
            await _invoiceDetailsService.DeleteRange(oldDetails);

            var incomes = new List<Income>();
            var invoiceDetails = new List<InvoiceDetail>();

            foreach (var item in payments)
            {
                var detailModel = model.Details.FirstOrDefault(x => x.PaymentId == item.Id);
                if (detailModel != null) item.ConceptId = detailModel.ConceptId;

                if (!item.ConceptId.HasValue) continue;

                var concept = await _conceptService.GetWithIncludes(item.ConceptId.Value);
                item.Description = concept.Description;

                invoiceDetails.Add(new InvoiceDetail
                {
                    Code = concept != null ? concept.Code : "",
                    Description = item.Description,
                    InvoiceId = model.InvoiceId,
                    Quantity = item.Quantity,
                    Total = item.Total,
                    SubTotal = item.SubTotal,
                    IgvAmount = item.IgvAmount,
                    ConceptId = item.ConceptId,
                    CurrentAccountId = item.CurrentAccountId
                });

                //validar si es un pago de banco, en ese caso ya tiene income
                if (!string.IsNullOrEmpty(item.OperationCodeB)) continue;

                if (!concept.IsDividedAmount)
                {
                    //Si no se divide entonces el monto es completo 100%
                    incomes.Add(new Income
                    {
                        PaymentId = item.Id,
                        DependencyId = concept.DependencyId,
                        Date = invoice.Date,
                        Amount = item.Total,
                        Invoice = $"{invoice.Series} - {invoice.Number:00000000}",
                        Type = CORE.Helpers.ConstantHelpers.Treasury.Income.Type.INCOME,
                        Description = item.Description,
                        CurrentAccountId = item.CurrentAccountId
                    });

                }
                else
                {
                    //Por cada division de concepto creamos un income
                    foreach (var conceptDistributionDetail in concept.ConceptDistribution.ConceptDistributionDetails)
                    {
                        if (conceptDistributionDetail.IsUnit) continue;

                        incomes.Add(new Income
                        {
                            PaymentId = item.Id,
                            DependencyId = conceptDistributionDetail.DependencyId.Value,
                            Date = invoice.Date,
                            Amount = item.Total * conceptDistributionDetail.Weight / 100.0M,
                            Invoice = $"{invoice.Series} - {invoice.Number:00000000}",
                            Type = ConstantHelpers.Treasury.Income.Type.INCOME,
                            Description = $"{item.Description} ( {concept.ConceptDistribution.Name} )",
                            CurrentAccountId = item.CurrentAccountId
                        });
                    }
                }
            }

            await _incomeService.InsertRange(incomes);
            await _invoiceDetailsService.InsertRange(invoiceDetails);

            return Ok(invoice.Id);
        }


    }
}
