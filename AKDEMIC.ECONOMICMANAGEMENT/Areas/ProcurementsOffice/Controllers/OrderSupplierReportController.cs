using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.ProcurementsOffice.ViewModels.OrderSupplierReportViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.ProcurementsOffice.ViewModels.OrderSupplierReportViewModels.PdfViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using ClosedXML.Excel;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.ProcurementsOffice.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.PROCUREMENTS_UNIT+","+CORE.Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("ProcurementsOffice")]
    [Route("oficinaadquisicion/ordenes/reportes/proveedores")]
    public class OrderSupplierReportController : Controller
    {
        public IConverter _converter { get; }
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IViewRenderService _viewRenderService;
        private readonly IOrderService _orderService;
        private readonly ISupplierService _supplierService;

        public OrderSupplierReportController(
            IConverter converter,
            IWebHostEnvironment hostingEnvironment,
            IViewRenderService viewRenderService,
            IOrderService orderService,
            ISupplierService supplierService
        )
        {
            _converter = converter;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _orderService = orderService;
            _supplierService = supplierService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [Route("detalle/{sid}")]
        public async Task<IActionResult> Detail(Guid sid)
        {
            var supplier = await _supplierService.Get(sid);

            var orderSupplierReportViewModel = new OrderSupplierReportViewModel
            {
                SupplierViewModel = new ViewModels.OrderSupplierReportViewModels.SupplierViewModel
                {
                    Id = supplier.Id,
                    UserId = supplier.UserId,
                    Name = supplier.Name,
                    RUC = supplier.RUC
                },
                Total = await _orderService.CountBySupplier(supplier.Id),
                OrderStatusValues = ConstantHelpers.ORDERS.STATUS.VALUES.ToDictionary(pair => pair.Key.ToString() ,pair => pair.Value)
            };

            return View(orderSupplierReportViewModel);
        }

        [Route("proveedores/{sid}/pdf/get")]
        [HttpGet]
        public async Task<IActionResult> GetOrderReportPDFBySupplier(Guid sid)
        {
            var supplier = await _supplierService.Get(sid);
            var orders = await _orderService.GetOrdersBySupplier(sid);
            var orderViewModels = new List<OrderViewModel>();

            foreach (var order in orders)
            {
                orderViewModels.Add(new OrderViewModel
                {
                    Title = order.Title,
                    Cost = order.Cost,
                    ParsedEndDate = order.EndDate.ToLocalDateTimeFormat(),
                    ParsedStartDate = order.StartDate.ToLocalDateTimeFormat(),
                    Status = order.Status
                });
            }

            var model = new ReportViewModel
            {
                SupplierViewModel = new ViewModels.OrderSupplierReportViewModels.PdfViewModels.SupplierViewModel
                {
                    Name = supplier.Name
                },
                OrderViewModels = orderViewModels
            };

            var globalSettings = new GlobalSettings
            {
                ColorMode = ColorMode.Color,
                Margins = new MarginSettings
                {
                    Bottom = 10,
                    Left = 10,
                    Right = 10,
                    Top = 10
                },
                Orientation = Orientation.Portrait,
                PaperSize = PaperKind.A4
            };

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/ProcurementsOffice/Views/OrderSupplierReport/Pdf/Report.cshtml", model);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/procurementsoffice/ordersupplierreport/pdf/report.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                WebSettings = { DefaultEncoding = "UTF-8", UserStyleSheet = userStyleSheet }
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _converter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Reporte-Órdenes-Proveedor-{supplier.Name}.pdf");

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }

        [HttpGet("proveedores/{sid}/excel/get")]
        public async Task GetOrderReportExcelBySupplier(Guid sid)
        {
            var supplier = await _supplierService.Get(sid);
            var orders = await _orderService.GetOrdersBySupplier(sid);

            using (var memoryStream = new MemoryStream())
            {
                using (var xlWorkbook = new XLWorkbook())
                {
                    var worksheet = xlWorkbook.Worksheets.Add($"REPOORDEPROV");

                    worksheet.BoldThickBorderedCell("A2").Value = "PROVEEDOR";
                    worksheet.BoldThinBorderedCell("B2").Value = supplier.Name;

                    worksheet.BoldThickBorderedCell("A4").Value = "TÍTULO";
                    worksheet.BoldThickBorderedCell("B4").Value = "COSTO";
                    worksheet.BoldThickBorderedCell("D4").Value = "FECHA DE INICIO";
                    worksheet.BoldThickBorderedCell("C4").Value = "FECHA DE FIN";
                    worksheet.BoldThickBorderedCell("E4").Value = "ESTADO";

                    worksheet.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    worksheet.Style.Alignment.WrapText = true;

                    var cellNumber = 5;

                    foreach (var order in orders)
                    {
                        worksheet.ThinBorderedCell("A" + cellNumber).Value = order.Title;
                        worksheet.ThinBorderedCell("B" + cellNumber).Value = $"S/. {order.Cost}";
                        worksheet.ThinBorderedCell("C" + cellNumber).Value = order.ParsedStartDate;
                        worksheet.ThinBorderedCell("D" + cellNumber).Value = order.ParsedEndDate;
                        worksheet.ThinBorderedCell("E" + cellNumber).Value = ConstantHelpers.ORDERS.STATUS.VALUES[order.Status];
                        cellNumber++;
                    }

                    worksheet.Columns(1, 10).AdjustToContents(0.0, 75.0);
                    xlWorkbook.SaveAs(memoryStream);
                }

                var fileName = HttpUtility.UrlEncode($"Reporte-Órdenes-Proveedor-{supplier.Name}.xlsx");
                memoryStream.Position = 0;
                Response.ContentType = ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.XLSX;
                Response.Headers["Content-Disposition"] = $"attachment;filename=\"{fileName}\"";
                Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                await memoryStream.CopyToAsync(HttpContext.Response.Body);
            }
        }
    }
}