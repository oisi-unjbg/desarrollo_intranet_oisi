using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserProcedureReportViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserProcedureReportViewModels.PdfViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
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
    [Route("admin/tramites/usuarios/reportes")]
    public class UserProcedureReportController : Controller
    {
        public IConverter _converter { get; }
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IViewRenderService _viewRenderService;
        private readonly IProcedureTaskService _procedureTaskService;
        private readonly IProcedureService _procedureService;
        private readonly AkdemicContext _context;
        private readonly ITermService _termService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IUserProcedureService _userProcedureService;

        public UserProcedureReportController(
            IConverter converter,
            IWebHostEnvironment hostingEnvironment,
            IViewRenderService viewRenderService,
            IProcedureTaskService procedureTaskService,
            IProcedureService procedureService,
            AkdemicContext context,
            ITermService termService,
            IDataTablesService dataTablesService,
            IUserProcedureService userProcedureService)
        {
            _converter = converter;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _procedureTaskService = procedureTaskService;
            _procedureService = procedureService;
            _context = context;
            _termService = termService;
            _dataTablesService = dataTablesService;
            _userProcedureService = userProcedureService;
        }

        /// <summary>
        /// Obtiene la vista donde se listan trámites TUPA solicitados.
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la vista donde se detalla el trámite TUPA
        /// </summary>
        /// <param name="pid">Identificador del procedimiento</param>
        /// <returns>Retorna la vista</returns>
        [Route("detalle/{pid}")]
        public async Task<IActionResult> Detail(Guid pid)
        {
            var procedure = await _procedureService.GetProcedure(pid);

            var userProcedureReportViewModel = new UserProcedureReportViewModel
            {
                ProcedureViewModel = new ViewModels.UserProcedureReportViewModels.ProcedureViewModel
                {
                    Id = procedure.Id,
                    //FacultyId = procedure.FacultyId,
                    ProcedureCategoryId = procedure.ProcedureCategoryId,
                    ProcedureSubcategoryId = procedure.ProcedureSubcategoryId,
                    Name = procedure.Name,
                    //FacultyViewModel = (procedure.Faculty != null ? new FacultyViewModel
                    //{
                    //    Name = procedure.Faculty.Name
                    //} : null),
                    ProcedureCategoryViewModel = (procedure.ProcedureCategory != null ? new ViewModels.UserProcedureReportViewModels.ProcedureCategoryViewModel
                    {
                        Name = procedure.ProcedureCategory.Name
                    } : null),
                    ProcedureSubcategoryViewModel = (procedure.ProcedureSubcategory != null ? new ViewModels.UserProcedureReportViewModels.ProcedureSubcategoryViewModel
                    {
                        Name = procedure.ProcedureSubcategory.Name
                    } : null)
                },
                PaymentStatusValues = ConstantHelpers.PAYMENT.STATUS.VALUES.ToStringString(),
                UserProcedureStatusValues = ConstantHelpers.USER_PROCEDURES.STATUS.VALUES.ToStringString()
            };

            return View(userProcedureReportViewModel);
        }

        /// <summary>
        /// Obtiene el reporte donde se listan los tramites generados en base al procedimiento
        /// </summary>
        /// <param name="pid">Identificador del procedimiento</param>
        /// <returns>Retorna un archivo en formato PDF</returns>
        [Route("tramites/{pid}/pdf/get")]
        [HttpGet]
        public async Task<IActionResult> GetUserProcedureReportPDFByProcedure(Guid pid)
        {
            var procedure = await _procedureService.Get(pid);
            var userProcedures = await _userProcedureService.GetUserProceduresByProcedure(pid);
            var userProcedureViewModels = new List<UserProcedureViewModel>();

            foreach (var userProcedure in userProcedures)
            {
                userProcedureViewModels.Add(new UserProcedureViewModel
                {
                    DNI = userProcedure.DNI,
                    Status = userProcedure.Status,
                    Comment = userProcedure.Comment,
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
                ProcedureViewModel = new ViewModels.UserProcedureReportViewModels.PdfViewModels.ProcedureViewModel
                {
                    Name = procedure.Name,
                    Duration = procedure.Duration,
                    Score = procedure.Score,
                    ProcedureCategoryViewModel = (procedure.ProcedureCategory != null ? new ViewModels.UserProcedureReportViewModels.PdfViewModels.ProcedureCategoryViewModel
                    {
                        Name = procedure.ProcedureCategory.Name
                    } : null),
                    ProcedureSubcategoryViewModel = (procedure.ProcedureSubcategory != null ? new ViewModels.UserProcedureReportViewModels.PdfViewModels.ProcedureSubcategoryViewModel
                    {
                        Name = procedure.ProcedureSubcategory.Name
                    } : null)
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

            var htmlContent = await _viewRenderService.RenderToStringAsync(@"/Areas/Admin/Views/UserProcedureReport/Pdf/Report.cshtml", model);
            var userStyleSheet = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/admin/userprocedurereport/pdf/report.css");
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
            var fileDownloadName = HttpUtility.UrlEncode($"Reporte-Trámites TUPA.pdf");

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileContents, ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.PDF, fileDownloadName);
        }

        [HttpGet("{procedureId}/get-tramites-datatable")]
        public async Task<IActionResult> GetUserProceduresByProcedureDatatable(Guid procedureId, Guid termId, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _userProcedureService.GetUserProceduresReportDatatable(parameters, termId, procedureId, search);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el reporte donde se listan los tramites generados en base al procedimiento
        /// </summary>
        /// <param name="pid">Identificador del procedimiento</param>
        /// <returns>Retorna un archivo en formato EXCEL</returns>
        [HttpGet("tramites/{pid}/excel/get")]
        public async Task GetUserProcedureReportExcelByProcedure(Guid pid, Guid termId)
        {
            var procedure = await _procedureService.Get(pid);

            var activityTasks = await _procedureTaskService.GetProcedureTasks(pid);

            var automaticTask = activityTasks.Where(x => x.Type != ConstantHelpers.PROCEDURE_TASK.TYPE.DESCRIPTION).FirstOrDefault();

            var query = _context.UserProcedures
                .Where(x => x.ProcedureId == pid && x.TermId == termId)
                .Include(x => x.User)
                .Include(x => x.Dependency)
                .Include(x => x.Term)
                .Include(x => x.Payment)
                .Include(x => x.StudentUserProcedure)
                .Include(x => x.StudentUserProcedure.Curriculum)
                .Include(x => x.StudentUserProcedure.Course)
                .Include(x => x.StudentUserProcedure.AcademicProgram)
                .Include(x => x.StudentUserProcedure.Career)
                .Include(x => x.StudentUserProcedure.StudentSection.Section.CourseTerm.Course);

            var userProcedures = await query.ToListAsync();

            using (var memoryStream = new MemoryStream())
            {
                using (var xlWorkbook = new XLWorkbook())
                {
                    var worksheet = xlWorkbook.Worksheets.Add($"REPOTRAMTUPA");

                    worksheet.BoldThickBorderedCell("A2").Value = "TRÁMITE";
                    worksheet.BoldThinBorderedCell("B2").Value = procedure.Name;
                    worksheet.BoldThickBorderedCell("C2").Value = "CATEGORÍA";
                    worksheet.BoldThinBorderedCell("D2").Value = procedure.ProcedureCategory?.Name;
                    worksheet.BoldThickBorderedCell("E2").Value = "SUBCATEGORÍA";
                    worksheet.BoldThinBorderedCell("F2").Value = procedure.ProcedureSubcategory?.Name;
                    //worksheet.BoldThickBorderedCell("G2").Value = "PERIODO ACADÉMICO";
                    //worksheet.BoldThinBorderedCell("H2").Value = term.Name;

                    worksheet.BoldThickBorderedCell("A4").Value = "NOMBRE DEL SOLICITANTE";
                    worksheet.BoldThickBorderedCell("B4").Value = "DEPENDENCIA ACTUAL";
                    worksheet.BoldThickBorderedCell("C4").Value = "ESTADO";
                    worksheet.BoldThickBorderedCell("D4").Value = "PERIODO ACADÉMICO";
                    worksheet.BoldThickBorderedCell("E4").Value = "ESTADO DEL PAGO";
                    worksheet.BoldThickBorderedCell("F4").Value = "TOTAL";
                    worksheet.BoldThickBorderedCell("G4").Value = "FECHA DE SOLICITUD";

                    if (automaticTask.Type == ConstantHelpers.PROCEDURE_TASK.TYPE.ACTIVITY)
                    {
                        switch (automaticTask.ActivityType)
                        {
                            case ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.CAREER_TRANSFER:
                                worksheet.BoldThickBorderedCell("H4").Value = "ESCUELA PROFESIONAL";
                                break;
                            case ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.COURSE_WITHDRAWAL:
                                worksheet.BoldThickBorderedCell("H4").Value = "CURSO";
                                break;
                            //case ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.COURSE_WITHDRAWAL_MASSIVE:
                            //    worksheet.BoldThickBorderedCell("H4").Value = "CURSO";
                            //    break;
                            case ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.CHANGE_ACADEMIC_PROGRAM:
                                worksheet.BoldThickBorderedCell("H4").Value = "PROGRAMA ACADÉMICO";
                                break;
                            case ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.EXONERATED_COURSE:
                                worksheet.BoldThickBorderedCell("H4").Value = "CURSO";
                                break;
                            case ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.EXTRAORDINARY_EVALUATION:
                                worksheet.BoldThickBorderedCell("H4").Value = "CURSO";
                                break;
                            case ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.SUBSTITUTE_EXAM:
                                worksheet.BoldThickBorderedCell("H4").Value = "CURSO";
                                break;
                            case ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.GRADE_RECOVERY:
                                worksheet.BoldThickBorderedCell("H4").Value = "CURSO ";
                                break;
                        }
                    }

                    worksheet.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    worksheet.Style.Alignment.WrapText = true;

                    var cellNumber = 5;

                    foreach (var userProcedure in userProcedures)
                    {
                        worksheet.ThinBorderedCell("A" + cellNumber).Value = userProcedure.User.FullName;
                        worksheet.ThinBorderedCell("B" + cellNumber).Value = userProcedure.Dependency?.Name;
                        worksheet.ThinBorderedCell("C" + cellNumber).Value = ConstantHelpers.USER_PROCEDURES.STATUS.VALUES[userProcedure.Status];
                        worksheet.ThinBorderedCell("D" + cellNumber).Value = $"'{userProcedure.Term?.Name}";
                        worksheet.ThinBorderedCell("E" + cellNumber).Value = userProcedure.Payment?.Status != null ? ConstantHelpers.PAYMENT.STATUS.VALUES[(int)userProcedure.Payment?.Status] : null;
                        worksheet.ThinBorderedCell("F" + cellNumber).Value = userProcedure.Payment?.Total;
                        worksheet.ThinBorderedCell("G" + cellNumber).Value = userProcedure.ParsedCreatedAt;

                        if (automaticTask.Type == ConstantHelpers.PROCEDURE_TASK.TYPE.ACTIVITY)
                        {
                            switch (automaticTask.ActivityType)
                            {
                                case ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.CAREER_TRANSFER:
                                    worksheet.ThinBorderedCell("H" + cellNumber).Value = userProcedure.StudentUserProcedure?.Career?.Name;
                                    break;
                                case ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.COURSE_WITHDRAWAL:
                                    worksheet.ThinBorderedCell("H" + cellNumber).Value = userProcedure.StudentUserProcedure?.StudentSection?.Section?.CourseTerm?.Course?.FullName;
                                    break;
                                //case ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.COURSE_WITHDRAWAL_MASSIVE:
                                //    worksheet.ThinBorderedCell("H" + cellNumber).Value = userProcedure.StudentUserProcedure?.StudentSection?.Section?.CourseTerm?.Course?.FullName;
                                //    break;
                                case ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.CHANGE_ACADEMIC_PROGRAM:
                                    worksheet.ThinBorderedCell("H" + cellNumber).Value = userProcedure.StudentUserProcedure?.AcademicProgram?.Name;
                                    break;
                                case ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.EXONERATED_COURSE:
                                    worksheet.ThinBorderedCell("H" + cellNumber).Value = userProcedure.StudentUserProcedure?.Course?.FullName;
                                    break;
                                case ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.EXTRAORDINARY_EVALUATION:
                                    worksheet.ThinBorderedCell("H" + cellNumber).Value = userProcedure.StudentUserProcedure?.Course?.FullName;
                                    break;
                                case ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.SUBSTITUTE_EXAM:
                                    worksheet.ThinBorderedCell("H" + cellNumber).Value = userProcedure.StudentUserProcedure?.StudentSection?.Section?.CourseTerm?.Course?.FullName;
                                    break;
                                case ConstantHelpers.PROCEDURE_TASK.ACTIVITY_TYPE.GRADE_RECOVERY:
                                    worksheet.ThinBorderedCell("H" + cellNumber).Value = userProcedure.StudentUserProcedure?.StudentSection?.Section?.CourseTerm?.Course?.FullName;
                                    break;
                            }
                        }

                        cellNumber++;
                    }

                    worksheet.Columns(1, 10).AdjustToContents(0.0, 75.0);
                    xlWorkbook.SaveAs(memoryStream);
                }

                var fileName = HttpUtility.UrlEncode($"Reporte-Trámites TUPA.xlsx");
                memoryStream.Position = 0;
                Response.ContentType = ConstantHelpers.DOCUMENTS.MIME_TYPE.APPLICATION.XLSX;
                Response.Headers["Content-Disposition"] = $"attachment;filename=\"{fileName}\"";
                Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                await memoryStream.CopyToAsync(HttpContext.Response.Body);
            }
        }

        [HttpGet("datatable-tramite-consolidado/get")]
        public async Task<IActionResult> GetConsolidatedReportDatatable(int? year, Guid? categoryId, string roleId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            if (!year.HasValue)
                year = DateTime.UtcNow.Year;

            var result = await _procedureService.GetConsolidatedReportDatatable(parameters, categoryId, year, roleId);
            return Ok(result);
        }

        [HttpGet("tramites-consolidado-chart")]
        public async Task<IActionResult> GetConsolidatedReportChart(int year, Guid procedureId, int month)
        {
            var query = _context.UserProcedures
                .Where(x => x.CreatedAt.HasValue && x.CreatedAt.Value.Year == year && x.CreatedAt.Value.Month == month && x.ProcedureId == procedureId)
                .AsNoTracking();

            var procedures = await query
                .Select(x => new
                {
                    x.Id,
                    x.Procedure.Name,
                    x.Status
                })
                .ToListAsync();

            var result = new List<object>
            {
                new {
                    name = "SOLICITADOS",
                    y =  procedures.Count()
                },
                new {
                    name = "ATENDIDOS",
                    y =  procedures.Where(x=>x.Status == ConstantHelpers.USER_PROCEDURES.STATUS.FINALIZED).Count()
                },
                new {
                    name = "EN PROCESO",
                    y =  procedures.Count() - procedures.Where(x=>x.Status == ConstantHelpers.USER_PROCEDURES.STATUS.FINALIZED).Count()
                }
            };

            return Ok(result);
        }
    }
}
