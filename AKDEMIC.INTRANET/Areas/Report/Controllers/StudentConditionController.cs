// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.INTRANET.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.INTRANET.Areas.Report.ViewModels.StudentConditionViewModels;
using Microsoft.AspNetCore.Hosting;
using System.Linq;
using DinkToPdf.Contracts;

namespace AKDEMIC.INTRANET.Areas.Report.Controllers
{
    [Area("Report")]
    [Route("reporte/estudiantes-condicion")]
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.INTRANET_ADMIN + "," +
        ConstantHelpers.ROLES.ACADEMIC_RECORD
    )]
    public class StudentConditionController : BaseController
    {
        private readonly ITermService _termService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IStudentService _studentService;
        private readonly IConverter _converter;
        private readonly IViewRenderService _viewRenderService;

        public StudentConditionController(
            IDataTablesService dataTablesService,
            ITermService termService,
            IWebHostEnvironment webHostEnvironment,
            IStudentService studentService,
            IConverter converter,
            IViewRenderService viewRenderService
            ) : base(dataTablesService)
        {
            _termService = termService;
            _webHostEnvironment = webHostEnvironment;
            _studentService = studentService;
            _converter = converter;
            _viewRenderService = viewRenderService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid termId, byte? condition)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetStudentConditionReportDatatable(sentParameters, termId, condition);
            return Ok(result);
        }

        [HttpGet("get-excel")]
        public async Task<IActionResult> GetExcel(Guid termId, byte? condition)
        {
            var result = await _studentService.GetStudentConditionReport(termId, condition);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Usuario");
            dt.Columns.Add("Nombre Completo");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Ciclo");
            dt.Columns.Add("Condición");

            foreach (var item in result)
                dt.Rows.Add(
                    item.UserName,
                    item.FullName,
                    item.Career,
                    item.AcademicYear,
                    item.Condition
                );

            dt.AcceptChanges();

            var fileName = $"Estudiantes por condición.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de estudiantes", null);

                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("get-pdf")]
        public async Task<IActionResult> GetPdf(Guid termId, byte? condition)
        {
            var term = await _termService.Get(termId);
            var result = await _studentService.GetStudentConditionReport(termId, condition);

            var model = new ReportPdfViewModel
            {
                Term = term.Name,
                Logo = Path.Combine(_webHostEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png"),
                Students = result.Select(x => new StudentConditionViewModel
                {
                    AcademicYear = x.AcademicYear,
                    Career = x.Career,
                    Condition = x.Condition,
                    FullName = x.FullName,
                    UserName = x.UserName
                })
                .ToList()
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/StudentCondition/PdfReport.cshtml", model);

            var pdf = new DinkToPdf.HtmlToPdfDocument
            {
                GlobalSettings = new DinkToPdf.GlobalSettings
                {
                    DPI = 290,
                    ColorMode = DinkToPdf.ColorMode.Color,
                    Orientation = DinkToPdf.Orientation.Portrait,
                    PaperSize = DinkToPdf.PaperKind.A4,
                    Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 }
                },
                Objects = {
                    new DinkToPdf.ObjectSettings
                    {
                        PagesCount = true,
                        HtmlContent = viewToString,
                        FooterSettings =
                        {
                            FontSize = 10,
                            Right = "Pág: [page]/[toPage]"
                        },
                        WebSettings = { DefaultEncoding = "utf-8" },
                    }
                }
            };

            var fileByte2 = _converter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte2, "application/pdf", $"Estudiantes Egresados.pdf");
        }
    }
}
