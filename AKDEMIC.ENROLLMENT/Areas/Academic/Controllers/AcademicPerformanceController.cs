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
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Academic.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.ACADEMIC_RECORD)]
    [Area("Academic")]
    [Route("academico/rendimiento-academico")]
    public class AcademicPerformanceController : BaseController
    {
        private readonly IStudentSectionService _studentSectionService;
        private readonly ITermService _termService;

        public AcademicPerformanceController(UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            ITermService termService,
            IStudentSectionService studentSectionService) : base(userManager, dataTablesService)
        {
            _studentSectionService = studentSectionService;
            _termService = termService;
        }

        /// <summary>
        /// Vista inicial del reporte de rendimiento académico
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna el reporte de rendimiento académico de los estudiantes
        /// </summary>
        /// <param name="term">Id del periodo académico</param>
        /// <param name="faculty">Id de la facultadd</param>
        /// <param name="career">Id de la carrera</param>
        /// <param name="search">Término a filtrar en estudiantes</param>
        /// <returns>Lista de estudiantes filtrada</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetStudents(Guid term, Guid faculty, Guid career)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            if (term == Guid.Empty)
                term = (await _termService.GetActiveTerm()).Id;

            var result = await _studentSectionService.GetAcademicPerformanceReportDatatable(sentParameters, term, faculty, career, User);
            return Ok(result);
        }

        /// <summary>
        /// Genera el reporte Excel de rendimiento académico de los estudiantes
        /// </summary>
        /// <param name="term">Id del periodo académico</param>
        /// <param name="faculty">Id de la facultadd</param>
        /// <param name="career">Id de la carrera</param>
        /// <returns>Documento Excel de estudiantes</returns>
        [HttpGet("reporte-excel")]
        public async Task<IActionResult> Excel(Guid term, Guid faculty, Guid career)
        {
            var termData = await _termService.Get(term);
            var students = await _studentSectionService.GetAcademicPerformanceReportData(term, faculty, career, User);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Invictos");
            dt.Columns.Add("Invictos %");
            dt.Columns.Add("1 Curso Jalado");
            dt.Columns.Add("1 Curso Jalado %");
            dt.Columns.Add("2 Cursos Jalados");
            dt.Columns.Add("2 Cursos Jalados %");
            dt.Columns.Add("3 o más cursos jalados");
            dt.Columns.Add("3 o más cursos jalados %");
            dt.Columns.Add("Reservados");
            dt.Columns.Add("Reservados %");
            dt.Columns.Add("TOTAL");

            foreach (var item in students)
            {
                dt.Rows.Add(item.Career, item.Unbeaten, $"{item.UnbeatenPercentage}%", item.OneDisapprovedCourse, $"{item.OneDisapprovedCoursePercentage}%", item.TwoDisapprovedCourse, $"{item.TwoDisapprovedCoursePercentage}%", item.ThreeDisapprovedCourse, $"{item.ThreeDisapprovedCoursePercentage}%", item.Reserve, $"{item.ReservePercentage}%", item.Total);
            }

            dt.AcceptChanges();

            var fileName = $"Rendimiento Academico de Estudiantes {termData.Name}.xlsx";
            using (var wb = new XLWorkbook())
            {
                //Add DataTable in worksheet  
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"REPORTE ACADÉMICO DE ESTUDIANTES {termData.Name}", null, 12);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    //Return xlsx Excel File  
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        ///// <summary>
        ///// Genera el reporte PDF de estudiantes con 3ra matrícula
        ///// </summary>
        ///// <param name="term">Id del periodo académico</param>
        ///// <param name="faculty">Id de la facultadd</param>
        ///// <param name="career">Id de la carrera</param>
        ///// <param name="search">Término a filtrar en estudiantes</param>
        ///// <returns>Documento PDF</returns>
        //[HttpGet("reporte-pdf")]
        //public async Task<IActionResult> DownloadPdfReport(Guid term, Guid faculty, Guid career, string search)
        //{
        //    var termData = await _termService.Get(term);
        //    var students = await _studentSectionService.GetStudentsThirdEnrollmentData(term, faculty, career, search, User);

        //    var careerName = "-";
        //    if (career != Guid.Empty)
        //        careerName = (await _careerService.Get(career)).Name;

        //    var facultyName = "-";
        //    if (faculty != Guid.Empty)
        //        facultyName = (await _facultyService.Get(faculty)).Name;

        //    var model = new ReportPdfViewModel
        //    {
        //        Faculty = facultyName,
        //        Career = careerName,
        //        Term = termData.Name,
        //        Students = students
        //            .Select(x => new ReportPdfDetailViewModel
        //            {
        //                Code = x.Code,
        //                AcademicYear = x.AcademicYear,
        //                Career = x.Career,
        //                FullName = x.Name,
        //                Course = x.Course,
        //                Email = x.Email,
        //                PhoneNumber = x.PhoneNumber
        //            }).ToList()
        //    };

        //    var logoConfiguration = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_LOGO_PATH);
        //    if (!string.IsNullOrEmpty(logoConfiguration))
        //    {
        //        using (var mem = new MemoryStream())
        //        {
        //            var storage = new CloudStorageService(_storageCredentials);
        //            await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION, logoConfiguration);

        //            var extension = Path.GetExtension(logoConfiguration);
        //            extension = extension.Replace(".", "");
        //            model.Logo = $"data:image/{extension};base64,{Convert.ToBase64String(mem.ToArray())}";
        //        }
        //    }
        //    else
        //        model.Logo = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

        //    model.SubheaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUBHEADER_TEXT);
        //    model.HeaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_HEADER_TEXT);
        //    model.SuperiorText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUPERIOR_TEXT);

        //    var globalSettings = new DinkToPdf.GlobalSettings
        //    {
        //        ColorMode = DinkToPdf.ColorMode.Color,
        //        Orientation = DinkToPdf.Orientation.Portrait,
        //        PaperSize = DinkToPdf.PaperKind.A4,
        //        Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
        //        DocumentTitle = $"REPORTE DE MATRICULADOS POR TERCERA VEZ"
        //    };

        //    var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Academic/Views/ThirdEnrollment/ReportPdf.cshtml", model);

        //    var objectSettings = new DinkToPdf.ObjectSettings
        //    {
        //        PagesCount = true,
        //        HtmlContent = viewToString,
        //        WebSettings = { DefaultEncoding = "utf-8" },
        //        FooterSettings = {
        //            FontName = "Arial",
        //            FontSize = 9,
        //            Line = false,
        //            Left = $"Fecha : {DateTime.UtcNow.ToLocalDateTimeFormat()}",
        //            Center = "",
        //            Right = "Pág: [page]/[toPage]"
        //        }
        //    };

        //    var pdf = new DinkToPdf.HtmlToPdfDocument()
        //    {
        //        GlobalSettings = globalSettings,
        //        Objects = { objectSettings }
        //    };

        //    var fileByte = _dinkConverter.Convert(pdf);

        //    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

        //    return File(fileByte, "application/pdf", "Reporte Tercera Matricula.pdf");
        //}
    }
}
