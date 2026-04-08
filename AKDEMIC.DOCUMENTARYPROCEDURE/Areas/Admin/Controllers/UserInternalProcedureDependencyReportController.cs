using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserInternalProcedureDependencyReportViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserInternalProcedureDependencyReportViewModels.PdfViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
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
    [Authorize(Roles = ConstantHelpers.ROLES.DEPENDENCY + "," + ConstantHelpers.ROLES.DOCUMENT_RECEPTION + "," + ConstantHelpers.ROLES.OFFICE + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/tramites/internos/usuarios/reportes/dependencias")]
    public class UserInternalProcedureDependencyReportController : Controller
    {
        public IConverter _converter { get; }
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IUserService _userService;
        private readonly AkdemicContext _context;
        private readonly IViewRenderService _viewRenderService;
        private readonly IDependencyService _dependencyService;
        private readonly IUserInternalProcedureService _userInternalProcedureService;

        public UserInternalProcedureDependencyReportController(
            IConverter converter,
            IWebHostEnvironment hostingEnvironment,
            IUserService userService,
            AkdemicContext context,
            IViewRenderService viewRenderService,
            IDependencyService dependencyService,
            IUserInternalProcedureService userInternalProcedureService
        )
        {
            _converter = converter;
            _hostingEnvironment = hostingEnvironment;
            _userService = userService;
            _context = context;
            _viewRenderService = viewRenderService;
            _dependencyService = dependencyService;
            _userInternalProcedureService = userInternalProcedureService;
        }

        /// <summary>
        /// Vista principal donde se listan los reportes de trámites internos por dependencia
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
                return RedirectToAction("Detail", "UserInternalProcedureDependencyReport", new { @did = dependencyClaimId.Id });
            }
            return View();
        }

        /// <summary>
        /// Obtiene la vista detalle de los trámites internos por dependencia
        /// </summary>
        /// <param name="did">Identificador de la dependencia</param>
        /// <returns>Retorna la vista</returns>
        [Route("detalle/{did}")]
        public async Task<IActionResult> Detail(Guid did)
        {
            var dependency = await _dependencyService.Get(did);

            var userInternalProcedureDependencyReportViewModel = new UserInternalProcedureDependencyReportViewModel
            {
                DependencyViewModel = new ViewModels.UserInternalProcedureDependencyReportViewModels.DependencyViewModel
                {
                    Id = dependency.Id,
                    Name = dependency.Name
                },
                InternalProcedurePriorityValues = ConstantHelpers.INTERNAL_PROCEDURES.PRIORITY.VALUES.ToStringString(),
                UserInternalProcedureStatusValues = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.VALUES.ToStringString()
            };

            return View(userInternalProcedureDependencyReportViewModel);
        }

        /// <summary>
        /// Obtiene el reporte en formato PDF de los trámites internos por dependencia
        /// </summary>
        /// <param name="did">Identificador de la dependencia</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [Route("dependencias/{did}/pdf/get")]
        [HttpGet]
        public async Task<IActionResult> GetUserInternalProcedureReportPDFByDependency(Guid did)
        {
            var dependency = await _dependencyService.Get(did);
            var userInternalProcedures = await _userInternalProcedureService.GetUserInternalProceduresByDependency(did);
            var userInternalProcedureViewModels = new List<UserInternalProcedureViewModel>();

            foreach (var userInternalProcedure in userInternalProcedures)
            {
                userInternalProcedureViewModels.Add(new UserInternalProcedureViewModel
                {
                    Status = userInternalProcedure.Status,
                    ParsedCreatedAt = userInternalProcedure.ParsedCreatedAt,
                    ParsedUpdatedAt = userInternalProcedure.ParsedUpdatedAt,
                    ParsedFinishAt = userInternalProcedure.ParsedFinishAt,
                    InternalProcedureViewModel = (userInternalProcedure.InternalProcedure != null ? new InternalProcedureViewModel
                    {
                        Code = userInternalProcedure.InternalProcedure.Code,
                        Duration = userInternalProcedure.Duration,
                        Subject = userInternalProcedure.InternalProcedure.Subject,
                        ParsedCreatedAt = userInternalProcedure.ParsedCreatedAt,
                        ParsedUpdatedAt = userInternalProcedure.ParsedUpdatedAt,
                        ParsedFinishAt = userInternalProcedure.ParsedFinishAt
                    } : null),
                    UserViewModel = (userInternalProcedure.User != null ? new UserViewModel
                    {
                        FullName = userInternalProcedure.User.FullName
                    } : null)
                });
            }

            var model = new ReportViewModel
            {
                Img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                DependencyViewModel = new ViewModels.UserInternalProcedureDependencyReportViewModels.PdfViewModels.DependencyViewModel
                {
                    Name = dependency.Name
                },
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

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Admin/Views/UserInternalProcedureDependencyReport/Pdf/Report.cshtml", model);
            //var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/admin/userinternalproceduredependencyreport/report.css");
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
            var fileDownloadName = HttpUtility.UrlEncode($"Reporte-Trámites Internos-Dependencia-{dependency.Name}.pdf");

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }

        /// <summary>
        /// Obtiene el reporte en formato EXCEL de los trámites internos por dependencia
        /// </summary>
        /// <param name="did">Identificador de la dependencia</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("dependencias/{did}/excel/get")]
        public async Task GetUserInternalProcedureReportExcelByProcedure(Guid did)
        {
            var dependency = await _dependencyService.Get(did);
            var userInternalProcedures = await _userInternalProcedureService.GetUserInternalProceduresByDependency(did);

            using (var memoryStream = new MemoryStream())
            {
                using (var xlWorkbook = new XLWorkbook())
                {
                    var worksheet = xlWorkbook.Worksheets.Add($"REPOTRAMINTEDEPE");

                    worksheet.BoldThickBorderedCell("A2").Value = "DEPENDENCIA ACTUAL";
                    worksheet.BoldThinBorderedCell("B2").Value = dependency.Name;

                    worksheet.BoldThickBorderedCell("A4").Value = "ASUNTO DEL TRÁMITE";
                    worksheet.BoldThickBorderedCell("B4").Value = "NOMBRE DEL REMITENTE";
                    worksheet.BoldThickBorderedCell("C4").Value = "ESTADO";
                    worksheet.BoldThickBorderedCell("D4").Value = "CÓDIGO";
                    worksheet.BoldThickBorderedCell("E4").Value = "DURACIÓN";
                    worksheet.BoldThickBorderedCell("F4").Value = "FECHA DE SOLICITUD";
                    worksheet.BoldThickBorderedCell("G4").Value = "FECHA DE RECEPCIÓN";
                    worksheet.BoldThickBorderedCell("H4").Value = "FECHA LÍMITE";

                    worksheet.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    worksheet.Style.Alignment.WrapText = true;

                    var cellNumber = 5;

                    foreach (var userInternalProcedure in userInternalProcedures)
                    {
                        worksheet.ThinBorderedCell("A" + cellNumber).Value = userInternalProcedure.InternalProcedure.Subject;
                        worksheet.ThinBorderedCell("B" + cellNumber).Value = userInternalProcedure.User.FullName;
                        worksheet.ThinBorderedCell("C" + cellNumber).Value = ConstantHelpers.USER_INTERNAL_PROCEDURES.STATUS.VALUES[userInternalProcedure.Status];
                        worksheet.ThinBorderedCell("D" + cellNumber).Value = userInternalProcedure.InternalProcedure.Code;
                        worksheet.ThinBorderedCell("E" + cellNumber).Value = userInternalProcedure.Duration;
                        worksheet.ThinBorderedCell("F" + cellNumber).Value = userInternalProcedure.ParsedCreatedAt;
                        worksheet.ThinBorderedCell("G" + cellNumber).Value = userInternalProcedure.ParsedUpdatedAt;
                        worksheet.ThinBorderedCell("H" + cellNumber).Value = userInternalProcedure.ParsedFinishAt;

                        cellNumber++;
                    }

                    worksheet.Columns(1, 10).AdjustToContents(0.0, 75.0);
                    xlWorkbook.SaveAs(memoryStream);
                }

                var fileName = HttpUtility.UrlEncode($"Reporte-Trámites Internos-Dependencia-{dependency.Name}.xlsx");
                memoryStream.Position = 0;
                Response.ContentType = ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.XLSX;
                Response.Headers["Content-Disposition"] = $"attachment;filename=\"{fileName}\"";
                Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                await memoryStream.CopyToAsync(HttpContext.Response.Body);
            }
        }
    }
}
