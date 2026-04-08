// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.StudentWithdrawnViewModels;

namespace AKDEMIC.ENROLLMENT.Areas.Report.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.ADMINISTRATIVE_ASSISTANT + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_RECORD + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.DEAN + "," + ConstantHelpers.ROLES.VICERRECTOR)]
    [Area("Report")]
    [Route("reporte/retiro-cursos")]
    public class StudentWithdrawnController : BaseController
    {
        private readonly IStudentSectionService _studentSectionService;
        private readonly ICareerService _careerService;
        private readonly IFacultyService _facultyService;
        private readonly IConfigurationService _configurationService;
        private readonly ITermService _termService;

        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public StudentWithdrawnController(IDataTablesService dataTablesService,
            IStudentSectionService studentSectionService,
            ICareerService careerService,
            IFacultyService facultyService,
            ITermService termService,
            IConfigurationService configurationService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            IOptions<CloudStorageCredentials> storageCredentials) : base(dataTablesService)
        {
            _studentSectionService = studentSectionService;
            _careerService = careerService;
            _facultyService = facultyService;
            _configurationService = configurationService;
            _termService = termService;

            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
            _storageCredentials = storageCredentials;
        }
        /// <summary>
        /// Vista inicial del reporte de retiros de curso realizados en un periodo académico
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de retiros de curso del periodo según los filtros del usuario
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="courseId">Id del curso</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de retiros</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid termId, Guid? facultyId, Guid? careerId, Guid? courseId, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentSectionService.GetStudentWithdrawnDatatable(sentParameters, termId, facultyId, careerId, courseId, search, User);
            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte de alumnos retirados de cursos en formato Excel
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="courseId">Id del curso</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("excel")]
        public async Task<IActionResult> SectionEnrolledReportExcel(Guid termId, Guid? facultyId, Guid? careerId, Guid? courseId, string search)
        {
            var students = await _studentSectionService.GetStudentWithdrawnData(termId, facultyId, careerId, courseId, search, User);

            var dt = new DataTable
            {
                TableName = "REPORTE"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Estudiante");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Cod. Curso");
            dt.Columns.Add("Curso");
            dt.Columns.Add("Sección");

            foreach (var student in students)
            {
                dt.Rows.Add(
                    student.UserName,
                    student.FullName,
                    student.Career,
                    student.Code,
                    student.Course,
                    student.Section);
            }

            dt.AcceptChanges();

            var fileName = $"REPORTE DE RETIROS DE CURSO.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                //ws.AddHeaderToWorkSheet("REPORTE DE MATRICULADOS", model.Image);
                ws.AddHeaderToWorkSheet("REPORTE DE RETIROS DE CURSO", null);

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Genera el reporte de alumnos retirados de cursos en formato PDF
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="courseId">Id del curso</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("pdf")]
        public async Task<IActionResult> SectionEnrolledReportPdf(Guid termId, Guid? facultyId, Guid? careerId, Guid? courseId, string search)
        {
            var students = await _studentSectionService.GetStudentWithdrawnData(termId, facultyId, careerId, courseId, search, User);

            var careerName = "-";
            if (careerId.HasValue && careerId != Guid.Empty)
                careerName = (await _careerService.Get(careerId.Value)).Name;

            var facultyName = "-";
            if (facultyId.HasValue && facultyId != Guid.Empty)
                facultyName = (await _facultyService.Get(facultyId.Value)).Name;

            var model = new ReportPdfViewModel
            {
                Faculty = facultyName,
                Career = careerName,
                Term = (await _termService.Get(termId)).Name,
                Students = students
                    .Select(x => new ReportPdfDetailViewModel
                    {
                        Code = x.UserName,
                        Career = x.Career,
                        FullName = x.FullName,
                        CourseCode = x.Code,
                        CourseName = x.Course,
                        Section = x.Section
                    }).ToList()
            };

            var logoConfiguration = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_LOGO_PATH);
            if (!string.IsNullOrEmpty(logoConfiguration))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION, logoConfiguration);

                    var extension = Path.GetExtension(logoConfiguration);
                    extension = extension.Replace(".", "");
                    model.Logo = $"data:image/{extension};base64,{Convert.ToBase64String(mem.ToArray())}";
                }
            }
            else
                model.Logo = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            model.SubheaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUBHEADER_TEXT);
            model.HeaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_HEADER_TEXT);
            model.SuperiorText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUPERIOR_TEXT);

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE DE RETIROS DE CURSO"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/StudentWithdrawn/ReportPdf.cshtml", model);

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

            return File(fileByte, "application/pdf", "Reporte Retiros Curso.pdf");
        }

    }
}
