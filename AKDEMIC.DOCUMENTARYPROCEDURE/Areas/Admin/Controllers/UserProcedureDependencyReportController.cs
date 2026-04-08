using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Web;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserProcedureDependencyReportViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserProcedureDependencyReportViewModels.PdfViewModels;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using ClosedXML.Excel;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.DOCUMENT_RECEPTION + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/tramites/usuarios/reportes/dependencias")]
    public class UserProcedureDependencyReportController : Controller
    {
        public IConverter _converter { get; }
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IViewRenderService _viewRenderService;
        private readonly IDependencyService _dependencyService;
        private readonly IUserProcedureService _userProcedureService;

        public UserProcedureDependencyReportController(IConverter converter, IWebHostEnvironment hostingEnvironment, IViewRenderService viewRenderService, IDependencyService dependencyService, IUserProcedureService userProcedureService)
        {
            _converter = converter;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _dependencyService = dependencyService;
            _userProcedureService = userProcedureService;
        }

        /// <summary>
        /// Vista donde se genera el reporte de trámites TUPA por dependencias
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// OBtiene el detalle de los trámites TUPa por dependencia
        /// </summary>
        /// <param name="did">Identificador de la dependencia</param>
        /// <returns>Retorna la vista</returns>
        [Route("detalle/{did}")]
        public async Task<IActionResult> Detail(Guid did)
        {
            var dependency = await _dependencyService.Get(did);

            var userProcedureDependencyReportViewModel = new UserProcedureDependencyReportViewModel
            {
                DependencyViewModel = new ViewModels.UserProcedureDependencyReportViewModels.DependencyViewModel
                {
                    Id = dependency.Id,
                    Name = dependency.Name
                },
                PaymentStatusValues = ConstantHelpers.PAYMENT.STATUS.VALUES.ToStringString(),
                UserProcedureStatusValues = ConstantHelpers.USER_PROCEDURES.STATUS.VALUES.ToStringString()
            };

            return View(userProcedureDependencyReportViewModel);
        }

        /// <summary>
        /// Obtiene el reporte donde se encuentra el listado de trámites TUPA 
        /// </summary>
        /// <param name="did">Identificador de la dependencia</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [Route("dependencias/{did}/pdf/get")]
        [HttpGet]
        public async Task<IActionResult> GetUserProcedureReportPDFByDependency(Guid did)
        {
            var dependency = await _dependencyService.Get(did);
            var userProcedures = await _userProcedureService.GetUserProceduresByDependency(did);
            var userProcedureViewModels = new List<UserProcedureViewModel>();

            foreach (var userProcedure in userProcedures)
            {
                userProcedureViewModels.Add(new UserProcedureViewModel
                {
                    DNI = userProcedure.DNI,
                    Status = userProcedure.Status,
                    Comment = userProcedure.Comment,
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
                    } : null)
                });
            }

            var model = new ReportViewModel
            {
                DependencyViewModel = new ViewModels.UserProcedureDependencyReportViewModels.PdfViewModels.DependencyViewModel
                {
                    Name = dependency.Name
                },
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

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Admin/Views/UserProcedureDependencyReport/Pdf/Report.cshtml", model);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/admin/userproceduredependencyreport/pdf/report.css");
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
            var fileDownloadName = HttpUtility.UrlEncode($"Reporte-Trámites TUPA-Dependencia-{dependency.Name}.pdf");

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }

        /// <summary>
        /// Obtiene el reporte donde se encuentra el listado de trámites TUPA 
        /// </summary>
        /// <param name="did">Identificador de la dependencia</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("dependencias/{did}/excel/get")]
        public async Task GetUserProcedureReportExcelByProcedure(Guid did)
        {
            var dependency = await _dependencyService.Get(did);
            var userProcedures = await _userProcedureService.GetUserProceduresByDependency(did);

            using (var memoryStream = new MemoryStream())
            {
                using (var xlWorkbook = new XLWorkbook())
                {
                    var worksheet = xlWorkbook.Worksheets.Add($"REPOTRAMTUPADEPE");

                    worksheet.BoldThickBorderedCell("A2").Value = "DEPENDENCIA ACTUAL";
                    worksheet.BoldThinBorderedCell("B2").Value = dependency.Name;

                    worksheet.BoldThickBorderedCell("A4").Value = "NOMBRE DEL TRÁMITE";
                    worksheet.BoldThickBorderedCell("B4").Value = "NOMBRE DEL SOLICITANTE";
                    worksheet.BoldThickBorderedCell("C4").Value = "ESTADO";
                    worksheet.BoldThickBorderedCell("D4").Value = "PERIODO ACADÉMICO";
                    worksheet.BoldThickBorderedCell("E4").Value = "ESTADO DEL PAGO";
                    worksheet.BoldThickBorderedCell("F4").Value = "TOTAL";
                    worksheet.BoldThickBorderedCell("G4").Value = "DURACIÓN";
                    worksheet.BoldThickBorderedCell("H4").Value = "FECHA DE SOLICITUD";

                    worksheet.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    worksheet.Style.Alignment.WrapText = true;

                    var cellNumber = 5;

                    foreach (var userProcedure in userProcedures)
                    {
                        worksheet.ThinBorderedCell("A" + cellNumber).Value = userProcedure.Procedure.Name;
                        worksheet.ThinBorderedCell("B" + cellNumber).Value = userProcedure.User.FullName;
                        worksheet.ThinBorderedCell("C" + cellNumber).Value = ConstantHelpers.USER_PROCEDURES.STATUS.VALUES[userProcedure.Status];
                        worksheet.ThinBorderedCell("D" + cellNumber).Value = userProcedure.Term?.Name;
                        worksheet.ThinBorderedCell("E" + cellNumber).Value = userProcedure.Payment?.Status != null ? ConstantHelpers.PAYMENT.STATUS.VALUES[(int)userProcedure.Payment?.Status] : null;
                        worksheet.ThinBorderedCell("F" + cellNumber).Value = userProcedure.Payment?.Total;
                        worksheet.ThinBorderedCell("G" + cellNumber).Value = userProcedure.Procedure.Duration;
                        worksheet.ThinBorderedCell("H" + cellNumber).Value = userProcedure.ParsedCreatedAt;
                        cellNumber++;
                    }

                    worksheet.Columns(1, 10).AdjustToContents(0.0, 75.0);
                    xlWorkbook.SaveAs(memoryStream);
                }

                var fileName = HttpUtility.UrlEncode($"Reporte-Trámites TUPA-Dependencia-{dependency.Name}.xlsx");
                memoryStream.Position = 0;
                Response.ContentType = ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.XLSX;
                Response.Headers["Content-Disposition"] = $"attachment;filename=\"{fileName}\"";
                Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                await memoryStream.CopyToAsync(HttpContext.Response.Body);
            }
        }
    }
}
