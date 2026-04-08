using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserExternalProcedureDependencyReportViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserExternalProcedureDependencyReportViewModels.PdfViewModels;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.DOCUMENT_RECEPTION + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/tramites/externos/usuarios/reportes/dependencias")]
    public class UserExternalProcedureDependencyReportController : Controller
    {
        public IConverter _converter { get; }
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IViewRenderService _viewRenderService;
        private readonly IDependencyService _dependencyService;
        private readonly IUserService _userService;
        private readonly AkdemicContext _context;
        private readonly IUserExternalProcedureService _userExternalProcedureService;

        public UserExternalProcedureDependencyReportController(
            IConverter converter,
            IWebHostEnvironment hostingEnvironment,
            IViewRenderService viewRenderService,
            IDependencyService dependencyService,
            IUserService userService,
            AkdemicContext context,
            IUserExternalProcedureService userExternalProcedureService
            )
        {
            _converter = converter;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _dependencyService = dependencyService;
            _userService = userService;
            _context = context;
            _userExternalProcedureService = userExternalProcedureService;
        }

        /// <summary>
        /// Vista principal donde se muestra los reportes de trámites externos por depednencia
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public async Task<IActionResult> Index()
        {
            if (User.IsInRole(ConstantHelpers.ROLES.DEPENDENCY))
            {
                var user = await _userService.GetUserByClaim(User);
                var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

                var hasDependency = userClaimsDB.Any(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID);
                if (!hasDependency)
                    return BadRequest("No pertenece a ninguna Dependencia");

                var userDependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
                var dependencyClaimId = await _dependencyService.Get(Guid.Parse(userDependencyId));
                return RedirectToAction("Detail", "UserExternalProcedureDependencyReport", new { @did = dependencyClaimId.Id });
            }
            return View();
        }

        /// <summary>
        /// Obtiene el detalle del reporte del trámite externo por dependencia
        /// </summary>
        /// <param name="did">Identificador de la dependencia</param>
        /// <returns>Retorna la vista</returns>
        [Route("detalle/{did}")]
        public async Task<IActionResult> Detail(Guid did)
        {
            var dependency = await _dependencyService.Get(did);

            var userExternalProcedureDependencyReportViewModel = new UserExternalProcedureDependencyReportViewModel
            {
                DependencyViewModel = new ViewModels.UserExternalProcedureDependencyReportViewModels.DependencyViewModel
                {
                    Id = dependency.Id,
                    Name = dependency.Name
                },
                PaymentStatusValues = ConstantHelpers.PAYMENT.STATUS.VALUES.ToStringString(),
                UserExternalProcedureStatusValues = ConstantHelpers.USER_EXTERNAL_PROCEDURES.STATUS.VALUES.ToStringString()
            };

            return View(userExternalProcedureDependencyReportViewModel);
        }

        /// <summary>
        /// Obtiene el reporte de trámites externos por dependencia
        /// </summary>
        /// <param name="did">Identificador de la dependencia</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [Route("dependencias/{did}/pdf/get")]
        [HttpGet]
        public async Task<IActionResult> GetUserExternalProcedureReportPDFByDependency(Guid did)
        {
            var dependency = await _dependencyService.Get(did);
            var userExternalProcedures = await _userExternalProcedureService.GetUserExternalProceduresByDependency(did);
            var userExternalProcedureViewModels = new List<UserExternalProcedureViewModel>();

            foreach (var userExternalProcedure in userExternalProcedures)
            {
                userExternalProcedureViewModels.Add(new UserExternalProcedureViewModel
                {
                    Status = userExternalProcedure.Status,
                    ParsedCreatedAt = userExternalProcedure.ParsedCreatedAt,
                    PaymentViewModel = userExternalProcedure.Payment != null ? new PaymentViewModel
                    {
                        Discount = userExternalProcedure.Payment.Discount,
                        IgvAmount = userExternalProcedure.Payment.IgvAmount,
                        Quantity = userExternalProcedure.Payment.Quantity,
                        SubTotal = userExternalProcedure.Payment.SubTotal,
                        Total = userExternalProcedure.Payment.Total
                    } : null,
                    ExternalProcedureViewModel = (userExternalProcedure.ExternalProcedure != null ? new ExternalProcedureViewModel
                    {
                        Name = userExternalProcedure.ExternalProcedure.Name
                    } : null),
                    ExternalUserViewModel = (userExternalProcedure.ExternalUser != null ? new ExternalUserViewModel
                    {
                        FullName = userExternalProcedure.ExternalUser.FullName
                    } : null),
                    TermViewModel = (userExternalProcedure.Term != null ? new TermViewModel
                    {
                        Name = userExternalProcedure.Term.Name
                    } : null)
                });
            }

            var model = new ReportViewModel
            {
                Img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                DependencyViewModel = new ViewModels.UserExternalProcedureDependencyReportViewModels.PdfViewModels.DependencyViewModel
                {
                    Name = dependency.Name
                },
                UserExternalProcedureViewModels = userExternalProcedureViewModels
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

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Admin/Views/UserExternalProcedureDependencyReport/Pdf/Report.cshtml", model);
            //var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/admin/userexternalproceduredependencyreport/pdf/report.css");
            var objectSettings = new ObjectSettings
            {
                HtmlContent = htmlContent,
                PagesCount = true,
                WebSettings = { DefaultEncoding = "UTF-8"/*, UserStyleSheet = userStyleSheet*/ }
            };

            var htmlToPdfDocument = new HtmlToPdfDocument
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileContents = _converter.Convert(htmlToPdfDocument);
            var fileDownloadName = HttpUtility.UrlEncode($"Reporte-Trámites Externos-Dependencia-{dependency.Name}.pdf");

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }


        /// <summary>
        /// Obtiene el reporte de trámites externos por dependencia
        /// </summary>
        /// <param name="did">Identificador de la dependencia</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("dependencias/{did}/excel/get")]
        public async Task GetUserExternalProcedureReportExcelByProcedure(Guid did)
        {
            var dependency = await _dependencyService.Get(did);
            var userExternalProcedures = await _userExternalProcedureService.GetUserExternalProceduresByDependency(did);

            using (var memoryStream = new MemoryStream())
            {
                using (var xlWorkbook = new XLWorkbook())
                {
                    var worksheet = xlWorkbook.Worksheets.Add($"REPOTRAMEXTEDEPE");

                    worksheet.BoldThickBorderedCell("A2").Value = "DEPENDENCIA ACTUAL";
                    worksheet.BoldThinBorderedCell("B2").Value = dependency.Name;

                    worksheet.BoldThickBorderedCell("A4").Value = "NOMBRE DEL TRÁMITE";
                    worksheet.BoldThickBorderedCell("B4").Value = "NOMBRE DEL SOLICITANTE";
                    worksheet.BoldThickBorderedCell("C4").Value = "ESTADO";
                    worksheet.BoldThickBorderedCell("D4").Value = "PERIODO ACADÉMICO";
                    worksheet.BoldThickBorderedCell("E4").Value = "ESTADO DEL PAGO";
                    worksheet.BoldThickBorderedCell("F4").Value = "TOTAL";
                    worksheet.BoldThickBorderedCell("G4").Value = "FECHA DE SOLICITUD";

                    worksheet.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    worksheet.Style.Alignment.WrapText = true;

                    var cellNumber = 5;

                    foreach (var userExternalProcedure in userExternalProcedures)
                    {
                        worksheet.ThinBorderedCell("A" + cellNumber).Value = userExternalProcedure.ExternalProcedure.Name;
                        worksheet.ThinBorderedCell("B" + cellNumber).Value = userExternalProcedure.ExternalUser.FullName;
                        worksheet.ThinBorderedCell("C" + cellNumber).Value = ConstantHelpers.USER_EXTERNAL_PROCEDURES.STATUS.VALUES[userExternalProcedure.Status];
                        worksheet.ThinBorderedCell("D" + cellNumber).Value = userExternalProcedure.Term?.Name;
                        worksheet.ThinBorderedCell("E" + cellNumber).Value = userExternalProcedure.Payment?.Status != null ? ConstantHelpers.PAYMENT.STATUS.VALUES[(int)userExternalProcedure.Payment?.Status] : null;
                        worksheet.ThinBorderedCell("F" + cellNumber).Value = userExternalProcedure.Payment?.Total;
                        worksheet.ThinBorderedCell("G" + cellNumber).Value = userExternalProcedure.ParsedCreatedAt;
                        cellNumber++;
                    }

                    worksheet.Columns(1, 10).AdjustToContents(0.0, 75.0);
                    xlWorkbook.SaveAs(memoryStream);
                }

                var fileName = HttpUtility.UrlEncode($"Reporte-Trámites Externos-Dependencia-{dependency.Name}.xlsx");
                memoryStream.Position = 0;
                Response.ContentType = ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.XLSX;
                Response.Headers["Content-Disposition"] = $"attachment;filename=\"{fileName}\"";
                Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                await memoryStream.CopyToAsync(HttpContext.Response.Body);
            }
        }
    }
}
