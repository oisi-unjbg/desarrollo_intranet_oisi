using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.ReportPaymentViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{

    [Authorize]
    [Area("Admin")]
    [Route("admin/reporte-cuenta")]
    public class ReportPaymentController : BaseController
    {
        private readonly IPaymentService _paymentService;
        private IWebHostEnvironment _hostingEnvironment;
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private readonly IPettyCashService _pettyCashService;
        private readonly IStudentService _studentService;

        public ReportPaymentController(
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment environment,
            IPaymentService paymentService,
            IPettyCashService pettyCashService,
            IStudentService studentService) : base()
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
            _paymentService = paymentService;
            _pettyCashService = pettyCashService;
            _studentService = studentService;
        }

        /// <summary>
        /// Vista principal del reporte de administrador de los ingresos por dia
        /// </summary>
        /// <returns>Vista inicial</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de pagos de la fecha indicada con la información de estudiante
        /// </summary>
        /// <param name="date">Fecha</param>
        /// <returns>Objeto con la lista de pagos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetPayments(string date)
        {
            var payments = await _paymentService.GetPaymentsReport(ConstantHelpers.PAYMENT.STATUS.PAID, date);

            var _payments = payments.Select(async x => new PaymentViewModel
            {
                Receipt = $"{x.Invoice.Series}-{x.Invoice.Number}",
                Account = x.Invoice.PettyCash.User.UserName,
                Date = x.Invoice.Date.ToString("dd/MM/yyyy"),
                Faculty = (await _studentService.GetFacultyByStudentIncludeCareerUser(x.UserId)),
                Student = await _studentService.GetStudentFullNameIncludeUserByUserId(x.UserId),
                Amount = x.Invoice.TotalAmount
            }).ToList();
            return Ok(_payments);
        }
        /// <summary>
        /// Genera el reporte de ingresos generados por fecha
        /// </summary>
        /// <param name="date">Fecha</param>
        /// <returns>Documento PDF</returns>
        [Route("reporte")]
        [HttpGet]
        public async Task<IActionResult> Report(string date)
        {
            try
            {
                var pettycashes = await _pettyCashService.GetReportPaymentByDate(date);

                var reportByAccount = new List<ReportByAccountViewModel>();

                var pages = pettycashes.Count();
                decimal totalGeneral = 0;
                foreach (var pettycash in pettycashes)
                {
                    var temp = new ReportByAccountViewModel()
                    {
                        Account = pettycash.User.UserName,
                        Payments = new List<PaymentViewModel>()

                    };
                    decimal total = 0;
                    pages += pettycash.Invoices.Count();
                    if (pettycash.Invoices.Count() > 0)
                    {
                        foreach (var invoice in pettycash.Invoices)
                        {

                            total += invoice.TotalAmount;
                            var _payment = (await _paymentService.GetPaymentIncludeUserByStatusAndInvoiceId(ConstantHelpers.PAYMENT.STATUS.PAID, invoice.Id))
                                .Select(async x => new PaymentViewModel
                                {
                                    Receipt = $"{invoice.Series}-{invoice.Number}",
                                    Account = invoice.PettyCash.User.UserName,
                                    Date = invoice.Date.ToString("dd/MM/yyyy"),
                                    UserId = x.UserId,
                                    //Faculty =
                                    Student = await _studentService.GetStudentFullNameIncludeUserByUserId(x.UserId),
                                    Amount = invoice.TotalAmount
                                }).FirstOrDefault();


                            if (_payment.Result.Student != null)
                            {
                                var Faculty = await _studentService.GetFacultyByStudentIncludeCareerUser(_payment.Result.UserId);
                                _payment.Result.Faculty = Faculty;

                                temp.Payments.Add(_payment.Result);
                            }
                        }
                        temp.Total = total;
                        totalGeneral += total;
                        reportByAccount.Add(temp);
                    }
                }

                pages /= 20;

                var paymentsRes = pages % 20;
                if (pages == 0)
                {
                    pages++;
                }

                if (paymentsRes != 0)
                {
                    pages++;
                }

                var model = new ReportViewModel
                {
                    reportByAccounts = reportByAccount,
                    TotalGeneral = totalGeneral,
                    Pages = pages,
                    Date = date
                };

                var globalSettings = new DinkToPdf.GlobalSettings
                {
                    ColorMode = DinkToPdf.ColorMode.Color,
                    Orientation = DinkToPdf.Orientation.Portrait,
                    PaperSize = DinkToPdf.PaperKind.A4,
                    Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 15, Left = 10, Right = 10 }
                };

                var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/ReportPayment/Report.cshtml", model);
                var cssPtah = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/admin/reportpayment/report.css");



                var objectSettings = new DinkToPdf.ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = cssPtah }
                };

                var pdf = new DinkToPdf.HtmlToPdfDocument()
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };
                var fileByte = _dinkConverter.Convert(pdf);

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                return File(fileByte, "application/pdf", "Reporte.pdf");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
