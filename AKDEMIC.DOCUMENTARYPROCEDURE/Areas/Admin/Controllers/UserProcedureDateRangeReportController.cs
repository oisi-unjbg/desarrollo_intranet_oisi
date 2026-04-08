using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Web;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserProcedureDateRangeReportViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserProcedureDateRangeReportViewModels.PdfViewModels;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using ClosedXML.Excel;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.DOCUMENT_RECEPTION + "," + ConstantHelpers.ROLES.OFFICE + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/tramites/usuarios/reportes/fechas")]
    public class UserProcedureDateRangeReportController : Controller
    {
        public IConverter _converter { get; }
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IViewRenderService _viewRenderService;
        private readonly IUserProcedureService _userProcedureService;

        public UserProcedureDateRangeReportController(IConverter converter, IWebHostEnvironment hostingEnvironment, IViewRenderService viewRenderService, IUserProcedureService userProcedureService)
        {
            _converter = converter;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _userProcedureService = userProcedureService;
        }

        /// <summary>
        /// Vista principal donde se genera el reporte de los trámites TUPA por rango de fechas
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index()
        {
            var userProcedureDateRangeReportViewModel = new UserProcedureDateRangeReportViewModel
            {
                PaymentStatusValues = ConstantHelpers.PAYMENT.STATUS.VALUES.ToStringString(),
                UserProcedureStatusValues = ConstantHelpers.USER_PROCEDURES.STATUS.VALUES.ToStringString()
            };

            return View(userProcedureDateRangeReportViewModel);
        }

        /// <summary>
        /// Obtiene el reporte de los trámites TUPA generados por rango de fechas
        /// </summary>
        /// <param name="startDate">Fec. Inicio</param>
        /// <param name="endDate">Fec. Fin</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("pdf/get")]
        public async Task<IActionResult> GetUserProcedureDateRangeReportPDF(string startDate = null, string endDate = null)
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

            IEnumerable<UserProcedure> userProcedures = null;

            if (endDateUtc != null && startDateUtc != null)
            {
                userProcedures = await _userProcedureService.GetUserProceduresByDate(startDateUtc.Value, endDateUtc.Value);
            }
            else if (endDateUtc != null)
            {
                userProcedures = await _userProcedureService.GetUserProceduresByEndDate(endDateUtc.Value);
            }
            else if (startDateUtc != null)
            {
                userProcedures = await _userProcedureService.GetUserProceduresByStartDate(startDateUtc.Value);
            }
            else
            {
                userProcedures = await _userProcedureService.GetUserProcedures();
            }

            var userProcedureViewModels = new List<UserProcedureViewModel>();

            foreach (var userProcedure in userProcedures)
            {
                userProcedureViewModels.Add(new UserProcedureViewModel
                {
                    Comment = userProcedure.Comment,
                    DNI = userProcedure.DNI,
                    Status = userProcedure.Status,
                    DependencyViewModel = (userProcedure.Dependency != null ? new DependencyViewModel
                    {
                        Name = userProcedure.Dependency.Name
                    } : null),
                    PaymentViewModel = userProcedure.Payment != null ? new PaymentViewModel
                    {
                        Discount = userProcedure.Payment.Discount,
                        IgvAmount = userProcedure.Payment.IgvAmount,
                        Quantity = userProcedure.Payment.Quantity,
                        SubTotal = userProcedure.Payment.SubTotal,
                        Total = userProcedure.Payment.Total
                    } : null,
                    ProcedureViewModel = (userProcedure.Procedure != null ? new ProcedureViewModel
                    {
                        Name = userProcedure.Procedure.Name
                    } : null),
                    TermViewModel = (userProcedure.Term != null ? new TermViewModel
                    {
                        Name = userProcedure.Term.Name
                    } : null),
                    UserViewModel = (userProcedure.User != null ? new UserViewModel
                    {
                        FullName = userProcedure.User.FullName
                    } : null),
                });
            }

            var model = new ReportViewModel
            {
                EndDate = endDate,
                StartDate = startDate,
                UserProcedureViewModels = userProcedureViewModels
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

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Admin/Views/UserProcedureDateRangeReport/Pdf/Report.cshtml", model);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/admin/userproceduredaterangereport/pdf/report.css");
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
            var fileDownloadName = HttpUtility.UrlEncode($"Reporte-Trámites TUPA-Rango Fechas.pdf");

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }

        /// <summary>
        /// Obtiene el reporte de los trámites TUPA generados por rango de fechas
        /// </summary>
        /// <param name="startDate">Fec. Inicio</param>
        /// <param name="endDate">Fec. Fin</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("excel/get")]
        public async Task GetUserProcedureDateRangeReportExcel(string startDate = null, string endDate = null)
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

            IEnumerable<UserProcedure> userProcedures = null;

            if (endDateUtc != null && startDateUtc != null)
            {
                userProcedures = await _userProcedureService.GetUserProceduresByDate(startDateUtc.Value, endDateUtc.Value);
            }
            else if (endDateUtc != null)
            {
                userProcedures = await _userProcedureService.GetUserProceduresByEndDate(endDateUtc.Value);
            }
            else if (startDateUtc != null)
            {
                userProcedures = await _userProcedureService.GetUserProceduresByStartDate(startDateUtc.Value);
            }
            else
            {
                userProcedures = await _userProcedureService.GetUserProcedures();
            }

            using (var memoryStream = new MemoryStream())
            {
                using (var xlWorkbook = new XLWorkbook())
                {
                    var worksheet = xlWorkbook.Worksheets.Add("REPOTRAMTUPARANGFECH");

                    worksheet.BoldThickBorderedCell("A2").Value = "FECHA DE INICIO";
                    worksheet.BoldThinBorderedCell("B2").Value = startDate;
                    worksheet.BoldThickBorderedCell("D2").Value = "FECHA DE FIN";
                    worksheet.BoldThinBorderedCell("E2").Value = endDate;

                    worksheet.BoldThickBorderedCell("A4").Value = "NOMBRE DEL TRÁMITE";
                    worksheet.BoldThickBorderedCell("B4").Value = "NOMBRE DEL SOLICITANTE";
                    worksheet.BoldThickBorderedCell("C4").Value = "DEPENDENCIA ACTUAL";
                    worksheet.BoldThickBorderedCell("D4").Value = "ESTADO";
                    worksheet.BoldThickBorderedCell("E4").Value = "PERIODO ACADÉMICO";
                    worksheet.BoldThickBorderedCell("F4").Value = "ESTADO DEL PAGO";
                    worksheet.BoldThickBorderedCell("G4").Value = "TOTAL";
                    worksheet.BoldThickBorderedCell("H4").Value = "DURACIÓN";
                    worksheet.BoldThickBorderedCell("I4").Value = "FECHA DE SOLICITUD";

                    worksheet.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    worksheet.Style.Alignment.WrapText = true;

                    var cellNumber = 5;

                    foreach (var userProcedure in userProcedures)
                    {
                        worksheet.ThinBorderedCell("A" + cellNumber).Value = userProcedure.Procedure.Name;
                        worksheet.ThinBorderedCell("B" + cellNumber).Value = userProcedure.User.FullName;
                        worksheet.ThinBorderedCell("C" + cellNumber).Value = userProcedure.Dependency?.Name;
                        worksheet.ThinBorderedCell("D" + cellNumber).Value = ConstantHelpers.USER_PROCEDURES.STATUS.VALUES[userProcedure.Status];
                        worksheet.ThinBorderedCell("E" + cellNumber).Value = userProcedure.Term?.Name;
                        worksheet.ThinBorderedCell("F" + cellNumber).Value = userProcedure.Payment?.Status != null ? ConstantHelpers.PAYMENT.STATUS.VALUES[(int)userProcedure.Payment?.Status] : null;
                        worksheet.ThinBorderedCell("G" + cellNumber).Value = userProcedure.Payment?.Total;
                        worksheet.ThinBorderedCell("H" + cellNumber).Value = userProcedure.Procedure.Duration;
                        worksheet.ThinBorderedCell("I" + cellNumber).Value = userProcedure.ParsedCreatedAt;
                        cellNumber++;
                    }

                    worksheet.Columns(1, 10).AdjustToContents(0.0, 75.0);
                    xlWorkbook.SaveAs(memoryStream);
                }

                var fileName = HttpUtility.UrlEncode($"Reporte-Trámites TUPA-Rango Fechas.xlsx");
                memoryStream.Position = 0;
                Response.ContentType = ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.XLSX;
                Response.Headers["Content-Disposition"] = $"attachment;filename=\"{fileName}\"";
                Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                await memoryStream.CopyToAsync(HttpContext.Response.Body);
            }
        }
    }
}
