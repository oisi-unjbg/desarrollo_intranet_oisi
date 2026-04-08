// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.ViewModels.CashierDailyIncome;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.CASHIER)]
    [Area("Report")]
    [Route("reportes/ingreso-diario-cajero")]
    public class CashierDailyIncomeController : BaseController
    {
        private readonly IPaymentService _paymentService;
        private readonly IConfigurationService _configurationService;

        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _converter;
        private readonly IViewRenderService _viewRenderService;

        public CashierDailyIncomeController(
            IPaymentService paymentService,
            IConfigurationService configurationService,
            UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            IOptions<CloudStorageCredentials> storageCredentials
        ) : base(userManager, dataTablesService)
        {
            _paymentService = paymentService;
            _configurationService = configurationService;

            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _converter = dinkConverter;
            _storageCredentials = storageCredentials;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(string date)
        {
            var userId = GetUserId();
            var start = ConvertHelpers.DatepickerToUtcDateTime(date);
            var result = await _paymentService.GetCashierDailyIncomeDatatableData(start, userId);
            return Ok(result);
        }


        [HttpGet("reporte-pdf")]
        public async Task<IActionResult> DownloadReportPdf(string date)
        {
            var userId = GetUserId();
            var userName = _userManager.GetUserName(User);

            var start = ConvertHelpers.DatepickerToUtcDateTime(date);
            var data = await _paymentService.GetCashierDailyIncomeData(start, userId);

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

            var model = new ReportPdfViewModel
            {
                Date = date,
                Logo = logo,
                Cashier = userName,
                Series = $"DEL {data.FirstSeries} AL {data.LastSeries}",
                Details = data.Details
                .Select(x => new ReportPdfDetailViewModel
                {
                    Code = x.Code,
                    Name = x.Name,
                    Amount = x.Amount,
                    PrevAmount = x.PrevAmount,
                    Total = x.Total,
                }).ToList()
            };

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Report/Views/CashierDailyIncome/ReportPdf.cshtml", model);
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                WebSettings = { DefaultEncoding = "UTF-8", },
                FooterSettings = {
                    FontName = "Arial",
                    FontSize = 8,
                    Line = false,
                    Left = $"FECHA DE IMPRESIÓN: {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                    Right = "[page]/[toPage]"

                }
            };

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
                PaperSize = PaperKind.A4,
                DPI = 290
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _converter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Ingresos Diarios.pdf");
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }
    }
}
