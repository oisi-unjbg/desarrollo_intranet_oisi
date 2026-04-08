using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserInternalProcedureDateRangeReportViewModels.PdfViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.DOCUMENT_RECEPTION + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/tramites/externos/usuarios/expedientes/reportes/fechas")]
    public class UserExternalProcedureRecordDateRangeReportController : Controller
    {
        private readonly IUserExternalProcedureRecordService _userExternalProcedureRecordService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _converter;

        public UserExternalProcedureRecordDateRangeReportController(
            IUserExternalProcedureRecordService userExternalProcedureRecordService,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            IConverter converter
            )
        {
            _userExternalProcedureRecordService = userExternalProcedureRecordService;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
            _converter = converter;
        }

        /// <summary>
        /// Vista principal donde se genera el reporte de expedientes de trámites externos
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene el reporte de expedientes de trámites externos por rango de fechas
        /// </summary>
        /// <param name="startDate">Fec. Inicio</param>
        /// <param name="endDate">Fec. Fin</param>
        /// <returns>Retorna un reporte den formato EXCEL</returns>
        [HttpGet("excel/get")]
        public async Task GetUserExternalProcedureRecordDateRangeReportExcel(string startDate = null, string endDate = null)
        {
            DateTime? endDateUtc = null;
            DateTime? startDateUtc = null;

            if (endDate != null)
            {
                endDateUtc = ConvertHelpers.DatepickerToUtcDateTime(endDate);
            }

            if (startDate != null)
            {
                startDateUtc = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            }

            IEnumerable<UserExternalProcedureRecord> userExternalProcedureRecords = null;

            if (endDateUtc != null && startDateUtc != null)
            {
                userExternalProcedureRecords = await _userExternalProcedureRecordService.GetUserExternalProcedureRecordsByDate(startDateUtc.Value, endDateUtc.Value);
            }
            else if (endDateUtc != null)
            {
                userExternalProcedureRecords = await _userExternalProcedureRecordService.GetUserExternalProcedureRecordsByEndDate(endDateUtc.Value);
            }
            else if (startDateUtc != null)
            {
                userExternalProcedureRecords = await _userExternalProcedureRecordService.GetUserExternalProcedureRecordsByStartDate(startDateUtc.Value);
            }
            else
            {
                userExternalProcedureRecords = await _userExternalProcedureRecordService.GetUserExternalProcedureRecords();
            }

            using (var memoryStream = new MemoryStream())
            {
                using (var xlWorkbook = new XLWorkbook())
                {
                    var worksheet = xlWorkbook.Worksheets.Add("REPOEXPETRAMEXTERANGFECH");

                    worksheet.BoldThickBorderedCell("A2").Value = "FECHA DE INICIO";
                    worksheet.BoldThinBorderedCell("B2").Value = startDate;
                    worksheet.BoldThickBorderedCell("D2").Value = "FECHA DE FIN";
                    worksheet.BoldThinBorderedCell("E2").Value = endDate;

                    worksheet.BoldThickBorderedCell("A4").Value = "Nº";
                    worksheet.BoldThickBorderedCell("B4").Value = "FECHA RECIBIDO";
                    worksheet.BoldThickBorderedCell("C4").Value = "DOCUMENTO";
                    worksheet.BoldThickBorderedCell("D4").Value = "REMITENTE";
                    worksheet.BoldThickBorderedCell("E4").Value = "FOLIO";
                    worksheet.BoldThickBorderedCell("F4").Value = "ASUNTO";
                    worksheet.BoldThickBorderedCell("G4").Value = "DERIVADO A";
                    worksheet.BoldThickBorderedCell("H4").Value = "FECHA DE RECIBIDO - FIRMA";

                    worksheet.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    worksheet.Style.Alignment.WrapText = true;

                    var rowNumber = 5;

                    foreach (var userExternalProcedureRecord in userExternalProcedureRecords)
                    {
                        worksheet.ThinBorderedCell("A" + rowNumber).Value = userExternalProcedureRecord.UserExternalProcedure.GeneratedId;
                        worksheet.ThinBorderedCell("B" + rowNumber).Value = userExternalProcedureRecord.ParsedCreatedAt;
                        worksheet.ThinBorderedCell("C" + rowNumber).Value = userExternalProcedureRecord.UserExternalProcedure.ExternalProcedure.Name;
                        worksheet.ThinBorderedCell("D" + rowNumber).Value = userExternalProcedureRecord.UserExternalProcedure.ExternalUser.FullName;
                        worksheet.ThinBorderedCell("E" + rowNumber).Value = userExternalProcedureRecord.Pages;
                        worksheet.ThinBorderedCell("F" + rowNumber).Value = userExternalProcedureRecord.Subject;
                        worksheet.ThinBorderedCell("G" + rowNumber).Value = userExternalProcedureRecord.UserExternalProcedure.Dependency?.Name;
                        worksheet.ThinBorderedCell("H" + rowNumber).Value = "";
                        worksheet.Row(rowNumber).Height = 100;
                        rowNumber++;
                    }

                    worksheet.Columns(1, 10).AdjustToContents(0.0, 75.0);
                    xlWorkbook.SaveAs(memoryStream);
                }

                var fileName = HttpUtility.UrlEncode($"Reporte-Expedientes Trámites Externos-Rango Fechas.xlsx");
                memoryStream.Position = 0;
                Response.ContentType = ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.XLSX;
                Response.Headers["Content-Disposition"] = $"attachment;filename=\"{fileName}\"";
                Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                await memoryStream.CopyToAsync(HttpContext.Response.Body);
            }
        }

        [HttpGet("pdf/get")]
        public async Task<IActionResult> GetUserExternalProcedureRecordDateRangeReportPdf(string startDate = null, string endDate = null)
        {
            DateTime? endDateUtc = null;
            DateTime? startDateUtc = null;

            if (endDate != null)
            {
                endDateUtc = ConvertHelpers.DatepickerToUtcDateTime(endDate);
            }

            if (startDate != null)
            {
                startDateUtc = ConvertHelpers.DatepickerToUtcDateTime(startDate);
            }

            IEnumerable<UserExternalProcedureRecord> userExternalProcedureRecords = null;

            if (endDateUtc != null && startDateUtc != null)
            {
                userExternalProcedureRecords = await _userExternalProcedureRecordService.GetUserExternalProcedureRecordsByDate(startDateUtc.Value, endDateUtc.Value);
            }
            else if (endDateUtc != null)
            {
                userExternalProcedureRecords = await _userExternalProcedureRecordService.GetUserExternalProcedureRecordsByEndDate(endDateUtc.Value);
            }
            else if (startDateUtc != null)
            {
                userExternalProcedureRecords = await _userExternalProcedureRecordService.GetUserExternalProcedureRecordsByStartDate(startDateUtc.Value);
            }
            else
            {
                userExternalProcedureRecords = await _userExternalProcedureRecordService.GetUserExternalProcedureRecords();
            }

            var model = new PdfReportViewModel
            {
                Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                StartDate = startDate,
                EndDate = endDate,
                UserExternalProcedureRecords = userExternalProcedureRecords.Select(x => new UserExternalProcedureRecordViewModel
                {
                    GeneratedId = x.GeneratedId,
                    DateReceived = x.ParsedCreatedAt,
                    Document = x.UserExternalProcedure.ExternalProcedure.Name,
                    Sender = x.UserExternalProcedure.ExternalUser.FullName,
                    Fol = x.Pages,
                    Matter = x.Subject,
                    DerivedTo = x.UserExternalProcedure.Dependency?.Name,
                    ReceivedDate = ""
                }).ToList()
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"Reporte de Expedientes Trámites Externos"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/UserInternalProcedureDateRangeReport/Pdf/PdfReport.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _converter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", $"Reporte de Expedientes Trámites Externos.pdf");

        }
    }
}
