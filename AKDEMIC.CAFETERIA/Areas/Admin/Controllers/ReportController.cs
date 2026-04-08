using AKDEMIC.CAFETERIA.Areas.Admin.Models.Report;
using AKDEMIC.CAFETERIA.Controllers;
using AKDEMIC.CAFETERIA.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using ClosedXML.Excel;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/reportes")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.CAFETERIA_ADMIN)]
    public class ReportController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IProviderService _providerService;
        private readonly ISupplyOrderService _supplyOrderService;
        private readonly IConverter _converter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IHostingEnvironment _hostingEnvironment;

        public ReportController(
             IConverter converter,
            IViewRenderService viewRenderService,
            IHostingEnvironment hostingEnvironment,
            IDataTablesService dataTablesService,
            ISupplyOrderService supplyOrderService,
            IProviderService providerService
            )
        {
            _dataTablesService = dataTablesService;
            _converter = converter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
            _supplyOrderService = supplyOrderService;
            _providerService = providerService;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet("reporte-proveedor")]
        public IActionResult Provider()
        {
            return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetDataTable(Guid? providerId, string search = "")
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _supplyOrderService.GetPurchaseOrderDetailReportDatatable(sentParameters, (providerId == null ? Guid.Empty : providerId), search);
            return Ok(result);
        }

        [HttpGet("obtener-proveedores")]
        public async Task<IActionResult> GetProviders()
        {
            return Ok(await _providerService.GetSelectProviders());
        }

        [HttpGet("get-consolidado")]
        public async Task<IActionResult> GetOrdersDataTable(string search = "")
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _supplyOrderService.GetSupplyOrderDetailReportDatatable(sentParameters, search);
            return Ok(result);
        }

        //excel
        [HttpGet("reporte-insumos/excel")]
        public async Task<IActionResult> GetSuppliesExcel(Guid? providerId)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                SuppliesCreateHeaderRow(worksheet);
                try
                {
                    await LoadSuppliesPatternInformation(worksheet, providerId);
                }
                catch (Exception e)
                {
                    return BadRequest(e.Message);
                }

                worksheet.RangeUsed().SetAutoFilter();

                Response.Cookies.Append("fileDownload", "true", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddHours(1) });

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Reporte de Actividades " + DateTime.Now.ToString("dd/MM") + ".xlsx");
                }
            }
        }
        private async Task LoadSuppliesPatternInformation(IXLWorksheet worksheet, Guid? providerId)
        {
            var row = 2;
            //const int SUPPLY_NAME = 1;
            const int NUM = 1;
            const int CODE = 2;
            const int UMMC = 3;
            const int QTY = 4;
            const int UNITARY_PRICE = 5;
            const int TOTAL = 6;

            //var data = (await _interestGroupService.GetActivityReportData(interestGroupId)).ToList();

            var data = await _supplyOrderService.GetPurchaseOrderDetailReportData(providerId);

            var group = "";
            foreach (var item in data)
            {
                //si es diferente creo la cabecera
                if (group != item.supplyName)
                {
                    var column = 0;
                    group = item.supplyName;
                    worksheet.Column(++column).Width = 15;
                    SetHeaderRowStyle(worksheet, item.providerSupplyGeneratedId + " - " + item.supplyName.ToUpper(), column, row);

                    row++;
                }
                if (item != null)
                {
                    SetInformationStyle(worksheet, row, NUM, item.providerSupplyGeneratedId.ToString());
                    SetInformationStyle(worksheet, row, CODE, item.supplyOrderGeneratedId);
                    SetInformationStyle(worksheet, row, UMMC, item.ummc);
                    SetInformationStyle(worksheet, row, QTY, item.quantity_solicited.ToString());
                    SetInformationStyle(worksheet, row, UNITARY_PRICE, item.unitprice.ToString());
                    SetInformationStyle(worksheet, row, TOTAL, item.total.ToString());
                    row++;
                }
            }
        }
        private static void SuppliesCreateHeaderRow(IXLWorksheet worksheet)
        {
            const int position = 1;
            var column = 0;

            worksheet.Column(++column).Width = 50;
            SetHeaderRowStyle(worksheet, "N°", column);

            worksheet.Column(++column).Width = 30;
            SetHeaderRowStyle(worksheet, "CÓDIGO SOLICITUD", column);

            worksheet.Column(++column).Width = 30;
            SetHeaderRowStyle(worksheet, "UND", column);

            worksheet.Column(++column).Width = 30;
            SetHeaderRowStyle(worksheet, "CANTIDAD", column);

            worksheet.Column(++column).Width = 30;
            SetHeaderRowStyle(worksheet, "PRECIO UNIT.", column);

            worksheet.Column(++column).Width = 30;
            SetHeaderRowStyle(worksheet, "TOTAL", column);

            worksheet.Column(++column).Width = 50;
            worksheet.SheetView.FreezeRows(position);
        }

        [HttpGet("reporte-proveedor/excel")]
        public async Task<IActionResult> GetProvidersExcel()
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                ProviderCreateHeaderRow(worksheet);
                try
                {
                    await LoadProviderPatternInformation(worksheet);
                }
                catch (Exception e)
                {
                    return BadRequest(e.Message);
                }

                worksheet.RangeUsed().SetAutoFilter();

                Response.Cookies.Append("fileDownload", "true", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddHours(1) });

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Reporte de Actividades " + DateTime.Now.ToString("dd/MM") + ".xlsx");
                }
            }
        }
        private async Task LoadProviderPatternInformation(IXLWorksheet worksheet)
        {
            var row = 2;
            //const int ORD_ID = 1;
            //const int PROVIDER_NAME = 2;
            const int SUPPLY_NAME = 1;
            const int UMMC = 2;
            const int ORDER_PRICE = 3;

            const int M1 = 4;
            const int M2 = 5;
            const int M3 = 6;
            const int M4 = 7;
            const int M5 = 8;
            const int M6 = 9;
            const int M7 = 10;
            const int M8 = 11;
            const int M9 = 12;
            const int M10 = 13;
            const int M11 = 14;
            const int M12 = 15;

            const int TOTAL = 16;
            const int BALANCE = 17;
            const int PROGRESS = 18;

            //var data = (await _interestGroupService.GetActivityReportData(interestGroupId)).ToList();

            var data = await _supplyOrderService.GetSupplyOrderDetailReportData();

            var group = "";
            foreach (var item in data)
            {
                //si es diferente creo la cabecera
                if (group != item.groupname)
                {
                    var column = 0;
                    group = item.groupname;
                    worksheet.Column(++column).Width = 15;
                    SetHeaderRowStyle(worksheet, item.purchaseId.ToUpper(), column, row);

                    worksheet.Column(++column).Width = 50;
                    SetHeaderRowStyle(worksheet, item.provider.ToUpper(), column, row);
                    row++;
                }
                if (item != null)
                {
                    //SetInformationStyle(worksheet, row, ORD_ID, item.purchaseId);
                    //SetInformationStyle(worksheet, row, PROVIDER_NAME, item.provider);
                    SetInformationStyle(worksheet, row, SUPPLY_NAME, item.providerSupplyGeneratedId + " - " + item.supplyName);
                    SetInformationStyle(worksheet, row, UMMC, item.ummc);
                    SetInformationStyle(worksheet, row, ORDER_PRICE, item.totalprice.ToString());

                    SetInformationStyle(worksheet, row, M1, item.m1.ToString());
                    SetInformationStyle(worksheet, row, M2, item.m2.ToString());
                    SetInformationStyle(worksheet, row, M3, item.m3.ToString());
                    SetInformationStyle(worksheet, row, M4, item.m4.ToString());
                    SetInformationStyle(worksheet, row, M5, item.m5.ToString());
                    SetInformationStyle(worksheet, row, M6, item.m6.ToString());
                    SetInformationStyle(worksheet, row, M7, item.m7.ToString());
                    SetInformationStyle(worksheet, row, M8, item.m8.ToString());
                    SetInformationStyle(worksheet, row, M9, item.m9.ToString());
                    SetInformationStyle(worksheet, row, M10, item.m10.ToString());
                    SetInformationStyle(worksheet, row, M11, item.m11.ToString());
                    SetInformationStyle(worksheet, row, M12, item.m12.ToString());

                    SetInformationStyle(worksheet, row, TOTAL, item.total.ToString());
                    SetInformationStyle(worksheet, row, BALANCE, item.balance.ToString());
                    SetInformationStyle(worksheet, row, PROGRESS, item.progress.ToString());
                    row++;
                }
            }
        }
        private static void ProviderCreateHeaderRow(IXLWorksheet worksheet)
        {
            const int position = 1;
            var column = 0;

            //worksheet.Column(++column).Width = 15;
            //SetHeaderRowStyle(worksheet, "ORDEN", column);

            //worksheet.Column(++column).Width = 50;
            //SetHeaderRowStyle(worksheet, "N°", column);

            worksheet.Column(++column).Width = 50;
            SetHeaderRowStyle(worksheet, "NOMB. INSUMO", column);

            worksheet.Column(++column).Width = 15;
            SetHeaderRowStyle(worksheet, "UND", column);

            worksheet.Column(++column).Width = 30;
            SetHeaderRowStyle(worksheet, "PRECIO EN ORDEN", column);

            foreach (var item in ConstantHelpers.MONTHS.VALUES)
            {
                worksheet.Column(++column).Width = 10;
                SetHeaderRowStyle(worksheet, item.Value.ToUpper(), column);
            }

            worksheet.Column(++column).Width = 15;
            SetHeaderRowStyle(worksheet, "TOTAL", column);

            worksheet.Column(++column).Width = 15;
            SetHeaderRowStyle(worksheet, "SALDO", column);

            worksheet.Column(++column).Width = 10;
            SetHeaderRowStyle(worksheet, "%", column);

            worksheet.Column(++column).Width = 50;
            worksheet.SheetView.FreezeRows(position);
        }

        //
        private static void SetInformationStyle(IXLWorksheet worksheet, int row, int column, string data)
        {
            const XLBorderStyleValues outsideBorder = XLBorderStyleValues.Thin;
            var outsideBorderColor = XLColor.FromArgb(0x55acd8);

            worksheet.Cell(row, column).Value = data;
            worksheet.Cell(row, column).Style.Border.OutsideBorder = outsideBorder;
            worksheet.Cell(row, column).Style.Border.OutsideBorderColor = outsideBorderColor;
        }
        private static void SetHeaderRowStyle(IXLWorksheet worksheet, string headerName, int column, int position = 1)
        {
            //const int position = 1;
            var fillColor = XLColor.FromArgb(0x0c618c);
            var outsideBorderColor = XLColor.FromArgb(0x55acd8);
            var fontColor = XLColor.White;
            const XLBorderStyleValues outsideBorder = XLBorderStyleValues.Thin;
            const XLAlignmentHorizontalValues alignmentHorizontal = XLAlignmentHorizontalValues.Left;

            worksheet.Column(column).Style.Alignment.Horizontal = alignmentHorizontal;
            worksheet.Cell(position, column).Value = headerName;
            worksheet.Cell(position, column).Style.Font.Bold = true;
            worksheet.Cell(position, column).Style.Font.FontColor = fontColor;
            worksheet.Cell(position, column).Style.Fill.BackgroundColor = fillColor;
            worksheet.Cell(position, column).Style.Border.OutsideBorder = outsideBorder;
            worksheet.Cell(position, column).Style.Border.OutsideBorderColor = outsideBorderColor;
        }
        //pdf
        [HttpGet("reporte-insumos/pdf")]
        public async Task<IActionResult> PrintPdfPurchaseOrderDetailReportData(Guid providerId)
        {
            var model = new PurchaseOrderDetailReportAsPdfViewModel();

            var data = await _supplyOrderService.GetPurchaseOrderDetailReportData(providerId);
            var newModel = data
                                .Select(x =>
                                new PurchaseOrderDetailReportViewModel
                                {
                                    supplyOrderGeneratedId = x.supplyOrderGeneratedId,
                                    supplyName = x.supplyName,
                                    quantity = x.quantity,
                                    ummc = x.ummc,
                                    status = x.status,
                                    totalprice = x.totalprice,
                                    unitprice = x.unitprice,
                                    quantity_solicited = x.quantity_solicited,
                                    providerSupplyGeneratedId = x.providerSupplyGeneratedId,
                                    total = x.total
                                }).ToList();

            var provider = await _providerService.Get(providerId);

            model.RUC = provider.User.Dni;
            model.ProviderName = provider.User.FullName;
            model.PurchaseOrderDetailReport = newModel;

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


            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Admin/Views/Report/Pdf/PurchaseOrderDetailReportPdf.cshtml", model);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/admin/report/report.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                WebSettings = { DefaultEncoding = "UTF-8", /*UserStyleSheet = userStyleSheet */}
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _converter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Reporte-de-insumos-de-proveedor.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }
        [HttpGet("reporte-proveedor/pdf")]
        public async Task<IActionResult> PrintPdfSupplyOrderDetailReportData()
        {           
            var data = await _supplyOrderService.GetSupplyOrderDetailReportData();
            var newModel = data
                                .Select(x =>
                                new SupplyOrderDetailReportViewModel
                                {
                                    providerSupplyGeneratedId = x.providerSupplyGeneratedId,
                                    purchaseId = x.purchaseId,
                                    provider = x.provider,
                                    groupname = x.groupname,
                                    supplyName = x.supplyName,
                                    ummc = x.ummc,
                                    totalprice = x.totalprice,
                                    supplyOrderGeneratedId = x.supplyOrderGeneratedId,
                                    quantity_solicited = x.quantity_solicited.ToString("0.00"),
                                    m1 = x.m1.ToString("0.00"),
                                    m2 = x.m2.ToString("0.00"),
                                    m3 = x.m3.ToString("0.00"),
                                    m4 = x.m4.ToString("0.00"),
                                    m5 = x.m5.ToString("0.00"),
                                    m6 = x.m6.ToString("0.00"),
                                    m7 = x.m7.ToString("0.00"),
                                    m8 = x.m8.ToString("0.00"),
                                    m9 = x.m9.ToString("0.00"),
                                    m10 = x.m10.ToString("0.00"),
                                    m11 = x.m11.ToString("0.00"),
                                    m12 = x.m12.ToString("0.00"),
                                    total = x.total.ToString("0.00"),
                                    balance = x.balance.ToString("0.00"),
                                    progress = x.progress.ToString("0.00"),
                                    PurchaseOrderDetailId = x.PurchaseOrderDetailId,
                                    PurchaseOrderId = x.PurchaseOrderId,
                                    ProviderSupplyId = x.ProviderSupplyId
                                }).ToList();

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
                Orientation = Orientation.Landscape,
                PaperSize = PaperKind.Letter
            };


            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Admin/Views/Report/Pdf/SupplyOrderDetailReportPdf.cshtml", newModel);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/admin/report/report.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                WebSettings = { DefaultEncoding = "UTF-8", /*UserStyleSheet = userStyleSheet */}
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _converter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Reporte-de-proveedores-insumos.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }
    }
}