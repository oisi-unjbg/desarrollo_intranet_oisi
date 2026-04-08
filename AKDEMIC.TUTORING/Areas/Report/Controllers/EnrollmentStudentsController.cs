// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.TUTORING.Areas.Report.ViewModels.EnrollmentStudentsViewModels;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Hosting;
using System.Data;
using System.Linq;

namespace AKDEMIC.TUTORING.Areas.Report.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.TUTORING_ADMIN + "," +
        ConstantHelpers.ROLES.TUTORING_COORDINATOR + "," +
        ConstantHelpers.ROLES.REPORT_QUERIES + "," +
        ConstantHelpers.ROLES.TUTORING_FACULTY_COORDINATOR + "," +
        ConstantHelpers.ROLES.TUTORING_COORDINADOR_ADMIN)]
    [Area("Report")]
    [Route("reporte/alumnos-matriculados")]
    public class EnrollmentStudentsController : BaseController
    {
        private readonly IStudentService _studentService;
        private readonly ICareerService _careerService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IViewRenderService _viewRenderService;
        private readonly IConverter _dinkConverter;

        public EnrollmentStudentsController(
            IDataTablesService dataTablesService,
            ITermService termService,
            IStudentService studentService,
            ICareerService careerService,
            IWebHostEnvironment hostingEnvironment,
            IViewRenderService viewRenderService,
            IConverter dinkConverter
        ) : base(termService, dataTablesService)
        {
            _studentService = studentService;
            _careerService = careerService;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetStudents(Guid termId, Guid? careerId = null, int? cycle = null, string search = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetTutoringReportEnrolledStudentDatatable(sentParameters, termId, careerId, cycle, search, User);

            return Ok(result);
        }


        [HttpGet("reporte-excel")]
        public async Task<IActionResult> DownloadExcelReport(Guid termId, Guid? careerId = null, int? year = null)
        {
            var students = await _studentService.GetEnrolledTutoringStudentsExcelData(termId, careerId, year, User);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("DNI");
            dt.Columns.Add("Nombre completo");
            dt.Columns.Add("Facultad");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Programa Académico");
            dt.Columns.Add("Ciclo");
            dt.Columns.Add("Créditos");
            dt.Columns.Add("Sexo");
            dt.Columns.Add("Edad");
            dt.Columns.Add("Departamento");
            dt.Columns.Add("Provincia");
            dt.Columns.Add("Distrito");

            foreach (var item in students)
                dt.Rows.Add(item.Code, item.Document, item.Name, item.Faculty, item.Career, item.AcademicProgram, item.AcademicYear, item.Credits, item.Sex, item.Age, item.Department, item.Province, item.District);

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Reporte de Estudiantes Matriculados.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Estudiantes Matriculados", img, 13);

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("reporte-pdf")]
        public async Task<IActionResult> DownloadPdfReport(Guid termId, Guid? careerId = null, int? studentAcademicYear = null)
        {
            var term = await _termService.Get(termId);

            var students = await _studentService.GetEnrolledTutoringStudentsPdfData(termId, careerId, studentAcademicYear,  User);

            string careerText = "-";

            if (careerId != null)
            {
                var career = await _careerService.Get(careerId.Value);
                careerText = career.Name;
            }

            var model = new EnrollmentPdfViewModel
            {
                Career = careerText,
                Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                Term = term.Name,
                AcademicYear = (studentAcademicYear == 0 || studentAcademicYear is null) ? "-" : ConstantHelpers.Galery.SequenceOrder.SEQUENCEORDER[studentAcademicYear.Value],
                Students = students
            };

            model.Students = model.Students.OrderBy(x => x.Career).ThenBy(x => x.Name).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE DE MATRICULADOS POR CICLO ESPECIFICO"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/EnrollmentStudents/PDF/ReportEnrolledPdf.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", LoadImages = true },
                FooterSettings = {
                    FontName = "Arial",
                    FontSize = 9,
                    Line = false,
                    Left = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                    Center = "",
                    Right = "Pág: [page]/[toPage]"
                }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "Reporte_matriculados.pdf");
        }
    }
}
