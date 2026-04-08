using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ECONOMICMANAGEMENT.ViewModels.PdfViewModels;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/reporte-tasas-educacionales")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN)]
    public class EducationalRateSummaryController : BaseController
    {
        private readonly IPaymentService _paymentService;
        private readonly ITermService _termService;
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private IWebHostEnvironment _hostingEnvironment;

        public EducationalRateSummaryController(IConverter dinkConverter,
            IViewRenderService viewRenderService, IWebHostEnvironment environment,
            IPaymentService paymentService, ITermService termService)
        {
            _paymentService = paymentService;
            _termService = termService;
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
        }

        public IActionResult Index() => View();

        [HttpGet("periodos-anuales/get")]
        public async Task<IActionResult> GetTermYears()
        {
            var result = await _termService.GetTermYears();
            return Ok(new
            {
                items = result.Select(x => new
                {
                    id = x,
                    text = x
                })
            });
        }

        [HttpGet("periodos-anuales/{y}/meses/get")]
        public IActionResult GetTermMonths(int y)
        {
            if (y > DateTime.UtcNow.ToDefaultTimeZone().Year)
                return BadRequest();
            var maxMonth = y == DateTime.UtcNow.ToDefaultTimeZone().Year
                ? DateTime.UtcNow.ToDefaultTimeZone().Month
                : 12;
            var result = ConstantHelpers.MONTHS.VALUES
                .Where(x => x.Key >= 0 && x.Key <= maxMonth)
                .OrderByDescending(x => x.Key)
                .Select(x => new
                {
                    id = x.Key,
                    text = x.Value
                })
                .ToList();
            return Ok(new
            {
                items = result,
                selected = maxMonth
            });
        }

        [HttpGet("get")]
        public async Task<IActionResult> GetMonthReport(int year, int month)
        {
            if (year > DateTime.UtcNow.Year || (year == DateTime.UtcNow.Year && month > DateTime.UtcNow.Month))
                return BadRequest("Rango de tiempo inválido");

            var data = await _paymentService.GetEducationalRateSummaryByYearAndMonth(year, month);

            var accountings = data.Select(d => d.accounting).Distinct().OrderBy(x => x).ToList();
            var copyAccountings = new string[accountings.Count()];
            accountings.CopyTo(copyAccountings);
            var prefixAccountings = copyAccountings.Select((x, i) =>
            {
                var match = Regex.Match(x, @"(.*\..*\..*)\.(.*\..*\..*)", RegexOptions.IgnoreCase);
                if (match.Success)
                {
                    accountings[i] = match.Groups[2].Value;
                    return match.Groups[1].Value;
                }
                var match2 = Regex.Match(x, @"(.*)\.(.*)", RegexOptions.IgnoreCase);
                if (match2.Success)
                {
                    accountings[i] = match2.Groups[2].Value;
                    return match2.Groups[1].Value;
                }
                return x;
            }).ToList();
            var rows = Enumerable.Range(1, DateTime.DaysInMonth(year, month))
                .Select(x => new DailyEducationalRateSummaryViewModel
                {
                    Day = x,
                    Total = data.Where(d => d.day == x).Sum(d => d.total),
                    Summaries = accountings
                        .Select(a => data.FirstOrDefault(d => d.day == x && d.accounting == a).total)
                        .ToList()
                }).ToList();

            var model = new EducationalRateSummaryViewModel
            {
                Accountings = accountings,
                PrefixAccountings = prefixAccountings,
                TotalAccountings = accountings
                    .Select(x => data.Where(d => d.accounting == x).Sum(d => d.total))
                    .ToList(),
                Year = year,
                Month = month,
                Rows = rows
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A3,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                DocumentTitle = $"Resumen de Tasas Educacionales para {ConstantHelpers.MONTHS.VALUES[month]} del {year}"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Pdf/EducationalRateSummary.cshtml", model);
            var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css/views/pdf/educationalratesummary.css");

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = cssPath }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            var filename = $"{globalSettings.DocumentTitle}.pdf";

            //HttpContext.Response.Headers["Content-Disposition"] = $"attachment; filename=\"{filename}\"";
            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", filename);
        }
    }
}
