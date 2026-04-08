// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.TUTORING.Areas.Report.ViewModels.IrregularStudentsViewModels;
using AKDEMIC.TUTORING.Controllers;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;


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
    [Route("reporte/alumnos-irregulares")]
    public class IrregularStudentsController : BaseController
    {
        private readonly IStudentSectionService _studentSectionService;
        private readonly ICareerService _careerService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IViewRenderService _viewRenderService;
        private readonly IConverter _dinkConverter;

        public IrregularStudentsController(
            IDataTablesService dataTablesService,
            ITermService termService,
            ICareerService careerService,
            IStudentSectionService studentSectionService,
            IWebHostEnvironment hostingEnvironment,
            IViewRenderService viewRenderService,
            IConverter dinkConverter
        ) : base(termService, dataTablesService)
        {
            _studentSectionService = studentSectionService;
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
        public async Task<IActionResult> GetIrregularStudentsDatatable(int? time = null, string search = null, Guid? careerId = null, int? academicyear = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var term = await _termService.GetActiveTerm();
            var result = await _studentSectionService.GetIrregularStudentsDatatable(sentParameters, term.Id, careerId, time, academicyear, search, User);

            return Ok(result);
        }


        [HttpGet("get-excel")]
        public async Task<IActionResult> GetIrregularStudentsExportExcel(int? time = null, string search = null, Guid? careerId = null, int? academicyear = null)
        {
            var term = await _termService.GetActiveTerm();
            var result = await _studentSectionService.GetIrregularStudentsExportData(term.Id, careerId, time, academicyear, search, User);
            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();

            var model = new IrregularStudentViewModel
            {
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month].ToLower(),
                Year = $"{normalizedDate.Year}",
                Term = term.Name,
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js\lib\jsbarcode\JsBarcode.all.min.js"),
                Result = result.Select(x => new StudentViewModel
                {
                    Id = x.StudentSectionId,
                    Username = x.UserName,
                    Name = x.FullName,
                    Phone = x.PhoneNumber,
                    Email = x.Email,
                    CurriculumCode = x.StudentCurriculumCode,
                    SecttionCode = x.SectionCode,
                    Course = x.CourseName,
                    Career = x.AcademicProgramCareerName,
                    AcademicProgram = x.AcademicProgram,
                    Try = ConstantHelpers.Student.COURSE_ATTEMPTS.NAMES[x.Try],
                    CurrentAcademicYear = x.CurrentAcademicYear.ToString(),
                    Faculty = x.StudentFacultyName,
                    Dni = x.Dni,
                    Sex = ConstantHelpers.SEX.VALUES.ContainsKey(x.Sex) ? ConstantHelpers.SEX.VALUES[x.Sex] : "-"
                }).OrderBy(x => x.Name).ToList()
            };

            var dt = new System.Data.DataTable
            {
                TableName = "Alumnos Irregulares"
            };

            dt.Columns.Add("Codigo");
            dt.Columns.Add("Nombre");
            dt.Columns.Add("Modalidad");
            dt.Columns.Add("Plan");
            dt.Columns.Add("Curso");
            dt.Columns.Add("Seccion");
            dt.Columns.Add("Telefono");
            dt.Columns.Add("Correo");
            dt.Columns.Add("Facultad");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Programa Académico");
            dt.Columns.Add("Ciclo");
            dt.Columns.Add("Dni");
            dt.Columns.Add("Sexo");

            foreach (var item in model.Result)
            {
                dt.Rows.Add(item.Username, item.Name, item.Try, item.CurriculumCode,
                    item.Course, item.SecttionCode, item.Phone, item.Email, item.Faculty, item.Career, item.AcademicProgram, item.CurrentAcademicYear, item.Dni, item.Sex);
            }

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            var fileName = $"Reporte de Alumnos Irregulares.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                //ws.AddHeaderToWorkSheet($"Listado de Alumnos Irregulares {term.Name}", img);
                ws.AddHeaderToWorkSheet($"Listado de Alumnos Irregulares {term.Name}", null);

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("get-pdf")]
        public async Task<IActionResult> GetIrregularStudentsExportPdf(int? time = null, string search = null, Guid? careerId = null, int? academicyear = null)
        {
            var term = await _termService.GetActiveTerm();
            var result = await _studentSectionService.GetIrregularStudentsExportData(term.Id, careerId, time, academicyear, search, User);
            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();
            var careerName = "";
            if (careerId.HasValue)
            {
                var careerClass = await _careerService.Get(careerId.Value);
                careerName = careerClass.Name;
            }

            var model = new IrregularStudentViewModel()
            {
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month].ToLower(),
                Year = $"{normalizedDate.Year}",
                Term = term.Name,
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Time = time != 0 ? time.ToString() : "",
                Career = careerName,
                AcademicYear = academicyear != null ? academicyear.ToString() : "",
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js\lib\jsbarcode\JsBarcode.all.min.js"),
                Result = result.Select(x => new StudentViewModel
                {
                    Id = x.StudentSectionId,
                    Username = x.UserName,
                    Name = x.FullName,
                    Phone = x.PhoneNumber,
                    Email = x.Email,
                    CurriculumCode = x.StudentCurriculumCode,
                    SecttionCode = x.SectionCode,
                    Course = x.CourseName,
                    Career = x.AcademicProgramCareerName,
                    Try = ConstantHelpers.Student.COURSE_ATTEMPTS.NAMES[x.Try],
                }).OrderBy(x => x.Name).ToList()
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE DE ALUMNOS IRREGULARES"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/IrregularStudents/PDF/IrregularStudentPdf.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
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

            return File(fileByte, "application/pdf", "Reporte_irregulares.pdf");
        }

    }
}
