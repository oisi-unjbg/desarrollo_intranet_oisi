using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Web;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserInternalProcedureDateRangeReportViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserInternalProcedureDateRangeReportViewModels.PdfViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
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
    [Route("admin/tramites/internos/usuarios/reportes/fechas")]
    public class UserInternalProcedureDateRangeReportController : Controller
    {
        public IConverter _converter { get; }
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IViewRenderService _viewRenderService;
        private readonly IUserInternalProcedureService _userInternalProcedureService;

        public UserInternalProcedureDateRangeReportController(
            IConverter converter,
            IWebHostEnvironment hostingEnvironment,
            IViewRenderService viewRenderService,
            IUserInternalProcedureService userInternalProcedureService
        )
        {
            _converter = converter;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _userInternalProcedureService = userInternalProcedureService;
        }

        /// <summary>
        /// Vista donde se genera el reporte de trámites internos por rango de fechas
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index()
        {
            var userInternalProcedureDateRangeReportViewModel = new UserInternalProcedureDateRangeReportViewModel
            {
                InternalProcedurePriorityValues = ConstantHelpers.INTERNAL_PROCEDURES.PRIORITY.VALUES.ToStringString(),
                UserInternalProcedureStatusValues = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.VALUES.ToStringString()
            };


            return View(userInternalProcedureDateRangeReportViewModel);
        }

        /// <summary>
        /// Obtiene un reporte donde se listan los trámites internos en formato PDF
        /// </summary>
        /// <param name="startDate">Fec. Inicio</param>
        /// <param name="endDate">Fec. Fin</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [HttpGet("pdf/get")]
        public async Task<IActionResult> GetUserInternalProcedureDateRangeReportPDF(string startDate = null, string endDate = null)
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

            IEnumerable<UserInternalProcedure> userInternalProcedures = null;

            if (endDateUtc != null && startDateUtc != null)
            {
                userInternalProcedures = await _userInternalProcedureService.GetUserInternalProceduresByDate(startDateUtc.Value, endDateUtc.Value);
            }
            else if (endDateUtc != null)
            {
                userInternalProcedures = await _userInternalProcedureService.GetUserInternalProceduresByEndDate(endDateUtc.Value);
            }
            else if (startDateUtc != null)
            {
                userInternalProcedures = await _userInternalProcedureService.GetUserInternalProceduresByStartDate(startDateUtc.Value);
            }
            else
            {
                userInternalProcedures = await _userInternalProcedureService.GetUserInternalProcedures();
            }

            var userInternalProcedureViewModels = new List<UserInternalProcedureViewModel>();

            foreach (var userInternalProcedure in userInternalProcedures)
            {
                userInternalProcedureViewModels.Add(new UserInternalProcedureViewModel
                {
                    Status = userInternalProcedure.Status,
                    DependencyViewModel = (userInternalProcedure.Dependency != null ? new DependencyViewModel
                    {
                        Name = userInternalProcedure.Dependency.Name
                    } : null),
                    InternalProcedureViewModel = (userInternalProcedure.InternalProcedure != null ? new InternalProcedureViewModel
                    {
                        Code = userInternalProcedure.InternalProcedure.Code,
                        Duration = userInternalProcedure.Duration,
                        Subject = userInternalProcedure.InternalProcedure.Subject
                    } : null),
                    UserViewModel = (userInternalProcedure.User != null ? new UserViewModel
                    {
                        FullName = userInternalProcedure.User.FullName
                    } : null),
                });
            }

            var model = new ReportViewModel
            {
                EndDate = endDate,
                StartDate = startDate,
                UserInternalProcedureViewModels = userInternalProcedureViewModels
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

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Admin/Views/UserInternalProcedureDateRangeReport/Pdf/Report.cshtml", model);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/admin/userinternalproceduredaterangereport/pdf/report.css");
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
            var fileDownloadName = HttpUtility.UrlEncode($"Reporte-Trámites Internos-Rango Fechas.pdf");

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }

        /// <summary>
        /// Obtiene un reporte donde se listan los trámites internos en formato EXCEL
        /// </summary>
        /// <param name="startDate">Fec. Inicio</param>
        /// <param name="endDate">Fec. Fin</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("excel/get")]
        public async Task GetUserInternalProcedureDateRangeReportExcel(string startDate = null, string endDate = null)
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

            IEnumerable<UserInternalProcedure> userInternalProcedures = null;

            if (endDateUtc != null && startDateUtc != null)
            {
                userInternalProcedures = await _userInternalProcedureService.GetUserInternalProceduresByDate(startDateUtc.Value, endDateUtc.Value);
            }
            else if (endDateUtc != null)
            {
                userInternalProcedures = await _userInternalProcedureService.GetUserInternalProceduresByEndDate(endDateUtc.Value);
            }
            else if (startDateUtc != null)
            {
                userInternalProcedures = await _userInternalProcedureService.GetUserInternalProceduresByStartDate(startDateUtc.Value);
            }
            else
            {
                userInternalProcedures = await _userInternalProcedureService.GetUserInternalProcedures();
            }

            using (var memoryStream = new MemoryStream())
            {
                using (var xlWorkbook = new XLWorkbook())
                {
                    var worksheet = xlWorkbook.Worksheets.Add("REPOTRAMINTERANGFECH");

                    worksheet.BoldThickBorderedCell("A2").Value = "FECHA DE INICIO";
                    worksheet.BoldThinBorderedCell("B2").Value = startDate;
                    worksheet.BoldThickBorderedCell("D2").Value = "FECHA DE FIN";
                    worksheet.BoldThinBorderedCell("E2").Value = endDate;

                    worksheet.BoldThickBorderedCell("A4").Value = "ASUNTO DEL TRÁMITE";
                    worksheet.BoldThickBorderedCell("B4").Value = "NOMBRE DEL REMITENTE";
                    worksheet.BoldThickBorderedCell("C4").Value = "DEPENDENCIA ACTUAL";
                    worksheet.BoldThickBorderedCell("D4").Value = "ESTADO";
                    worksheet.BoldThickBorderedCell("E4").Value = "CÓDIGO";
                    worksheet.BoldThickBorderedCell("F4").Value = "DURACIÓN";
                    worksheet.BoldThickBorderedCell("G4").Value = "FECHA DE SOLICITUD";

                    worksheet.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    worksheet.Style.Alignment.WrapText = true;

                    var cellNumber = 5;

                    foreach (var userInternalProcedure in userInternalProcedures)
                    {
                        worksheet.ThinBorderedCell("A" + cellNumber).Value = userInternalProcedure.InternalProcedure.Subject;
                        worksheet.ThinBorderedCell("B" + cellNumber).Value = userInternalProcedure.User.FullName;
                        worksheet.ThinBorderedCell("C" + cellNumber).Value = userInternalProcedure.Dependency?.Name;
                        worksheet.ThinBorderedCell("D" + cellNumber).Value = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.VALUES[userInternalProcedure.Status];
                        worksheet.ThinBorderedCell("E" + cellNumber).Value = userInternalProcedure.InternalProcedure.Code;
                        worksheet.ThinBorderedCell("F" + cellNumber).Value = userInternalProcedure.Duration;
                        worksheet.ThinBorderedCell("G" + cellNumber).Value = userInternalProcedure.ParsedCreatedAt;
                        cellNumber++;
                    }

                    worksheet.Columns(1, 10).AdjustToContents(0.0, 75.0);
                    xlWorkbook.SaveAs(memoryStream);
                }

                var fileName = HttpUtility.UrlEncode($"Reporte-Trámites Internos-Rango Fechas.xlsx");
                memoryStream.Position = 0;
                Response.ContentType = ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.XLSX;
                Response.Headers["Content-Disposition"] = $"attachment;filename=\"{fileName}\"";
                Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                await memoryStream.CopyToAsync(HttpContext.Response.Body);
            }
        }
    }
}
