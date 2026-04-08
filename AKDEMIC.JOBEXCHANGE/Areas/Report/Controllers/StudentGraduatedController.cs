// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using System;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.JOBEXCHANGE.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;
using DinkToPdf.Contracts;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using System.Data;
using System.Linq;
using AKDEMIC.JOBEXCHANGE.Areas.Report.ViewModels.StudentGraduatedViewModels;


namespace AKDEMIC.JOBEXCHANGE.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR + "," + ConstantHelpers.ROLES.REPORT_QUERIES)]
    [Area("Report")]
    [Route("reporte/egresados")]
    public class StudentGraduatedController : BaseController
    {

        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IConverter _converter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IStudentService _studentService;
        private readonly IFacultyService _facultyService;
        private readonly ICareerService _careerService;
        private readonly IAcademicProgramService _academicProgramService;

        public StudentGraduatedController(
            IWebHostEnvironment webHostEnvironment,
            IConverter converter,
            IViewRenderService viewRenderService,
            IDataTablesService dataTablesService,
            IStudentService studentService,
            IFacultyService facultyService,
            ICareerService careerService,
            IAcademicProgramService academicProgramService,
            ITermService termService
        ) : base(termService)
        {
            _webHostEnvironment = webHostEnvironment;
            _converter = converter;
            _viewRenderService = viewRenderService;
            _dataTablesService = dataTablesService;
            _studentService = studentService;
            _facultyService = facultyService;
            _careerService = careerService;
            _academicProgramService = academicProgramService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<ActionResult> GetDatatable(string userName = null, string dni = null, string fullName = null, int? studentState = null, Guid? facultyId = null, Guid? careerId = null, Guid? academicProgramId = null, Guid? admissionTermId = null, Guid? graduationTermId = null, int? graduationYear = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetJobExchangeReportGraduatedDatatable(sentParameters, userName, dni, fullName, studentState, facultyId, careerId, academicProgramId, admissionTermId, graduationTermId, graduationYear, User);
            return Ok(result);
        }

        [HttpGet("perfil/{studentId}")]
        public async Task<IActionResult> StudentProfileDetail(Guid studentId)
        {
            var model = await _studentService.GetStudentProfileDetail(studentId);

            if (model == null)
                return RedirectToAction("Index", "StudentGraduated");

            return View(model);
        }

        [HttpGet("estudios/{studentId}")]
        public async Task<IActionResult> StudentStudiesDetail(Guid studentId)
        {
            var model = await _studentService.GetStudentStudiesDetail(studentId);

            if (model == null)
                return RedirectToAction("Index", "StudentGraduated");

            return View(model);
        }

        [HttpGet("excel")]
        public async Task<IActionResult> GetReportExcel(string userName = null, string dni = null, string fullName = null, int? studentState = null, Guid? facultyId = null, Guid? careerId = null, Guid? academicProgramId = null, Guid? admissionTermId = null, Guid? graduationTermId = null, int? graduationYear = null)
        {
            var data = await _studentService.GetJobExchangeReportGraduatedData(userName, dni, fullName, studentState, facultyId, careerId, academicProgramId, admissionTermId, graduationTermId, graduationYear, User);
            var defaultFilter = "Sin filtro";
            var userNameFilter = string.IsNullOrEmpty(userName) ? defaultFilter : userName;
            var dniFilter = string.IsNullOrEmpty(dni) ? defaultFilter : dni;
            var fullNameFilter = string.IsNullOrEmpty(fullName) ? defaultFilter : fullName;
            var studentStateFilter = studentState == null ? defaultFilter :
                        ConstantHelpers.Student.States.VALUES.ContainsKey(studentState.Value) ? ConstantHelpers.Student.States.VALUES[studentState.Value]
                        : "-";

            var facultyFilter = defaultFilter;
            var careerFilter = defaultFilter;
            var academicProgramFilter = defaultFilter;
            var admissionTermFilter = defaultFilter;
            var graduationTermFilter = defaultFilter;
            var graduationYearFilter = graduationYear == null ? defaultFilter : graduationYear.ToString();

            if (facultyId != null)
            {
                var faculty = await _facultyService.Get(facultyId.Value);
                if (faculty != null) facultyFilter = faculty.Name;
            }

            if (careerId != null)
            {
                var career = await _careerService.Get(careerId.Value);
                if (career != null) careerFilter = career.Name;
            }

            if (academicProgramId != null)
            {
                var academicProgram = await _academicProgramService.Get(academicProgramId.Value);
                if (academicProgram != null) academicProgramFilter = academicProgram.Name;
            }

            if (admissionTermId != null)
            {
                var admissionTerm = await _termService.Get(admissionTermId.Value);
                if (admissionTerm != null) admissionTermFilter = admissionTerm.Name;
            }

            if (graduationTermId != null)
            {
                var graduationTerm = await _termService.Get(graduationTermId.Value);
                if (graduationTerm != null) graduationTermFilter = graduationTerm.Name;
            }

            string fileName = "ReporteEgresados.xlsx";


            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("ConsolidadoEgresados");

                //Titulo
                worksheet.Cell("A1").Value = "Consolidado de Egresados";
                worksheet.Range("A1:Q1").Merge().Style.Font.SetBold().Font.FontSize = 16;
                worksheet.Range("A1:Q1").Merge().Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                //Filtros
                worksheet.Cell("A2").Value = $"CÓDIGO: {userNameFilter}";
                worksheet.Range("A2:D2").Merge();

                worksheet.Cell("A3").Value = $"DNI: {dniFilter}";
                worksheet.Range("A3:D3").Merge();

                worksheet.Cell("A4").Value = $"NOMBRES: {fullNameFilter}";
                worksheet.Range("A4:D4").Merge();

                worksheet.Cell("A5").Value = $"NIVEL DE ESTUDIO: {studentStateFilter}";
                worksheet.Range("A5:D5").Merge();

                worksheet.Cell("A6").Value = $"FACULTAD: {facultyFilter}";
                worksheet.Range("A6:D6").Merge();

                worksheet.Cell("A7").Value = $"ESCUELA PROFESIONAL: {careerFilter}";
                worksheet.Range("A7:D7").Merge();

                worksheet.Cell("A8").Value = $"PROGRAMA ACADÉMICO: {academicProgramFilter}";
                worksheet.Range("A8:D8").Merge();

                worksheet.Cell("A9").Value = $"PERIODO DE INGRESO: {admissionTermFilter}";
                worksheet.Range("A9:D9").Merge();

                worksheet.Cell("A10").Value = $"PERIODO DE EGRESO: {graduationTermFilter}";
                worksheet.Range("A10:D10").Merge();

                worksheet.Cell("A11").Value = $"AÑO DE EGRESO: {graduationYearFilter}";
                worksheet.Range("A11:D11").Merge();

                int skipRow = 13;

                //Header

                worksheet.Columns(1, 27).Width = 20;
                worksheet.Range("A12:AA12").Style.Font.Bold = true;
                worksheet.Range("A12:AA12").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                worksheet.Range("A12:AA12").Style.Font.FontColor = XLColor.White;
                worksheet.Range("A12:AA12").Style.Fill.BackgroundColor = XLColor.FromArgb(0x0c618c);
                worksheet.Range("A12:AA12").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Range("A12:AA12").Style.Border.OutsideBorderColor = XLColor.FromArgb(0x55acd8);

                worksheet.Cell(skipRow - 1, 1).Value = "Código";
                worksheet.Cell(skipRow - 1, 2).Value = "Apellido Paterno";
                worksheet.Cell(skipRow - 1, 3).Value = "Apellido Materno";
                worksheet.Cell(skipRow - 1, 4).Value = "Nombres";
                worksheet.Cell(skipRow - 1, 5).Value = "Dni";
                worksheet.Cell(skipRow - 1, 6).Value = "Facultad";
                worksheet.Cell(skipRow - 1, 7).Value = "Escuela Profesional";
                worksheet.Cell(skipRow - 1, 8).Value = "Programa Académico";
                worksheet.Cell(skipRow - 1, 9).Value = "Plan Curricular";
                worksheet.Cell(skipRow - 1, 10).Value = "Nivel de Estudio";

                worksheet.Cell(skipRow - 1, 11).Value = "Código de Sede";
                worksheet.Cell(skipRow - 1, 12).Value = "Sede";
                worksheet.Cell(skipRow - 1, 13).Value = "Periodo de Ingreso";
                worksheet.Cell(skipRow - 1, 14).Value = "Modalidad de Ingreso";
                worksheet.Cell(skipRow - 1, 15).Value = "Periodo lectivo 1ra matrícula";

                worksheet.Cell(skipRow - 1, 16).Value = "Fecha de 1ra matrícula";
                worksheet.Cell(skipRow - 1, 17).Value = "Periodo de Graduación";

                worksheet.Cell(skipRow - 1, 18).Value = "Fecha de Graduación";
                worksheet.Cell(skipRow - 1, 19).Value = "Nota promedio de egreso";

                worksheet.Cell(skipRow - 1, 20).Value = "Total de Créditos aprobados";
                worksheet.Cell(skipRow - 1, 21).Value = "Sexo";
                worksheet.Cell(skipRow - 1, 22).Value = "Telefono";
                worksheet.Cell(skipRow - 1, 23).Value = "Correo Electrónico";
                worksheet.Cell(skipRow - 1, 24).Value = "Dirección";
                worksheet.Cell(skipRow - 1, 25).Value = "Departamento";
                worksheet.Cell(skipRow - 1, 26).Value = "Provincia";
                worksheet.Cell(skipRow - 1, 27).Value = "Distrito";


                //Tabla 
                for (int i = 0; i < data.Count; i++)
                {
                    worksheet.Cell(skipRow + i, 1).Value = data[i].UserName;
                    worksheet.Cell(skipRow + i, 2).Value = data[i].PaternalSurname;
                    worksheet.Cell(skipRow + i, 3).Value = data[i].MaternalSurname;
                    worksheet.Cell(skipRow + i, 4).Value = data[i].Name;
                    worksheet.Cell(skipRow + i, 5).Value = data[i].Dni;
                    worksheet.Cell(skipRow + i, 6).Value = data[i].FacultyName;
                    worksheet.Cell(skipRow + i, 7).Value = data[i].CareerName;
                    worksheet.Cell(skipRow + i, 8).Value = data[i].AcademicProgramName;
                    worksheet.Cell(skipRow + i, 9).Value = data[i].CurriculumCode;
                    worksheet.Cell(skipRow + i, 10).Value = data[i].StudentState;

                    worksheet.Cell(skipRow + i, 11).Value = data[i].CampusCode;
                    worksheet.Cell(skipRow + i, 12).Value = data[i].CampusName;

                    worksheet.Cell(skipRow + i, 13).Value = $"'{data[i].AdmissionTermName}";
                    worksheet.Cell(skipRow + i, 13).DataType = XLDataType.Text;

                    worksheet.Cell(skipRow + i, 14).Value = data[i].AdmissionTypeName;

                    worksheet.Cell(skipRow + i, 15).Value = $"'{data[i].FirstEnrollmentTermName}";
                    worksheet.Cell(skipRow + i, 15).DataType = XLDataType.Text;

                    worksheet.Cell(skipRow + i, 16).Value = data[i].FirstEnrollmentDate;

                    worksheet.Cell(skipRow + i, 17).Value = $"'{data[i].GraduationTermName}";
                    worksheet.Cell(skipRow + i, 17).DataType = XLDataType.Text;

                    worksheet.Cell(skipRow + i, 18).Value = data[i].GraduationTermEndDate;
                    worksheet.Cell(skipRow + i, 19).Value = data[i].WeightedAverageCumulative;
                    worksheet.Cell(skipRow + i, 20).Value = data[i].TotalApprovedCredits;
                    worksheet.Cell(skipRow + i, 21).Value = data[i].Sex;
                    worksheet.Cell(skipRow + i, 22).Value = data[i].PhoneNumber;
                    worksheet.Cell(skipRow + i, 23).Value = data[i].Email;
                    worksheet.Cell(skipRow + i, 24).Value = data[i].Address;
                    worksheet.Cell(skipRow + i, 25).Value = data[i].Department;
                    worksheet.Cell(skipRow + i, 26).Value = data[i].Province;
                    worksheet.Cell(skipRow + i, 27).Value = data[i].District;
                }


                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    //Return xlsx Excel File  
                    Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }


        [HttpGet("pdf")]
        public async Task<IActionResult> GetReportPdf(string userName = null, string dni = null, string fullName = null, int? studentState = null, Guid? facultyId = null, Guid? careerId = null, Guid? academicProgramId = null, Guid? admissionTermId = null, Guid? graduationTermId = null, int? graduationYear = null)
        {
            var data = await _studentService.GetJobExchangeReportGraduatedData(userName, dni, fullName, studentState, facultyId, careerId, academicProgramId, admissionTermId, graduationTermId, graduationYear, User);

            var model = new StudentGraduatedPdfViewModel
            {
                Logo = Path.Combine(_webHostEnvironment.WebRootPath, $@"images/themes/{GeneralHelpers.GetTheme()}/logo-report.png"),
                Students = data
                    .Select(x => new StudentGraduatedInformationViewModel
                    {
                        UserName = x.UserName,
                        FullName = $"{x.PaternalSurname} {x.MaternalSurname} {x.Name}",
                        Dni = x.Dni,
                        CareerName = x.CareerName,
                        StudentState = x.StudentState,
                        GraduationTermName = x.GraduationTermName
                    })
                    .ToList()
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                DPI = 290,
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 }
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/StudentGraduated/Partials/_StudentGraduatedPDF.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte2 = _converter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte2, "application/pdf", $"ConsolidadoEgresados.pdf");
        }
    }
}
