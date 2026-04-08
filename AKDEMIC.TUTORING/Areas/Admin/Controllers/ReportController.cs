using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.Admin.ViewModels.ReportViewModels;
using AKDEMIC.TUTORING.Controllers;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TUTORING_ADMIN + "," + ConstantHelpers.ROLES.TUTORING_COORDINATOR+","+ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.TUTORING_COORDINADOR_ADMIN)]
    [Area("Admin")]
    [Route("admin/reportes")]
    public class ReportController : BaseController
    {
        public IConverter _dinkConverter { get; }
        private readonly IStudentSectionService _studentSectionService;
        private IHostingEnvironment _hostingEnvironment;
        private readonly IViewRenderService _viewRenderService;
        private readonly ICareerService _careerService;
        private readonly IStudentService _studentService;
        private readonly IFacultyService _facultyService;
        private readonly ITeacherService _teacherService;
        private readonly ITutoringCoordinatorService _tutoringCoordinatorService;
        public ReportController(
            IDataTablesService dataTablesService,
            IConverter dinkConverter,
            ITermService term,
            IUserService userService,
            IStudentSectionService studentSectionService,
            IHostingEnvironment hostingEnvironment,
            IViewRenderService viewRenderService,
            ICareerService careerService,
            IStudentService studentService,
            IFacultyService facultyService,
            ITutoringCoordinatorService tutoringCoordinatorService,
            UserManager<ApplicationUser> userManager,
            ITeacherService teacherService) : base(term, userService, dataTablesService, userManager)
        {
            _studentSectionService = studentSectionService;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _careerService = careerService;
            _studentService = studentService;
            _facultyService = facultyService;
            _teacherService = teacherService;
            _tutoringCoordinatorService = tutoringCoordinatorService;
        }

        /// <summary>
        /// Obtiene la vista inicial de reportes
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        #region REPORTE DE ALUMNOS IRREGULARES

        /// <summary>
        /// Obtiene una lista de estudiantes irregulares matriculados según los filtros
        /// </summary>
        /// <param name="time">Cantidad de intentos</param>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="career">Identificador de la escuela profesional</param>
        /// <param name="academicyear">Ciclo académico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetIrregularStudents(int? time = null, string search = null, Guid? career = null, int? academicyear = null)
        {
            var sentParameters = GetDatatableSentParameters();
            var term = await _termService.GetActiveTerm();
            var result = await _studentSectionService.GetIrregularStudents(sentParameters, time, search, career, User, academicyear);
            //var result = await _tutorService.GetTutorsByTermDatatable(sentParameters, term.Id, search, careerId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el reporte de alumnos irregulares según los filtros
        /// </summary>
        /// <param name="time">Cantidad de intentos</param>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="career">Identificador de la escuela profesional</param>
        /// <param name="academicyear">Ciclo académico</param>
        /// <returns>Retorna un archivo en Excel</returns>
        [HttpGet("get-excel")]
        public async Task<IActionResult> GetIrregularStudentsExportExcel(int? time = null, string search = null, Guid? career = null, int? academicyear = null)
        {
            var result = await _studentSectionService.GetIrregularStudentsExport(time, search, career, User, academicyear);
            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();
            var term = await GetActiveTerm();
            var model = new IrregularStudentViewModel()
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


        /// <summary>
        /// Obtiene el reporte de alumnos irregulares según los filtros
        /// </summary>
        /// <param name="time">Cantidad de intentos</param>
        /// <param name="search">Texto de busqueda</param>
        /// <param name="career">Identificador de la escuela profesional</param>
        /// <param name="academicyear">Ciclo académico</param>
        /// <returns>Retorna un archivo en PDF</returns>
        [HttpGet("get-pdf")]
        public async Task<IActionResult> GetIrregularStudentsExportPdf(int? time = null, string search = null, Guid? career = null, int? academicyear = null)
        {
            var result = await _studentSectionService.GetIrregularStudentsExport(time, search, career, User, academicyear);
            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();
            var term = await GetActiveTerm();
            var careerName = "";
            if(career.HasValue)
            {
               var careerClass = await _careerService.Get(career.Value);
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
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/Report/Partials/IrregularStudentPdf.cshtml", model);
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


        #endregion

        #region REPORTE DE ALUMNOS MATRICULADOS

        /// <summary>
        /// Obtiene la vista inicial de los alumnos matriculados regulares
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet("alumnos-matriculados")]
        public IActionResult EnrollmentStudent()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de los estudiantes matriculados según los filtros
        /// </summary>
        /// <param name="term">Identificador del periodo académico</param>
        /// <param name="career">Identificador de la escuela profesional</param>
        /// <param name="cycle">Ciclo académico</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("alumnos-matriculados/get")]
        public async Task<IActionResult> GetStudents(Guid term, Guid? career = null, int? cycle = null, string search = null)
        {
            if (term == Guid.Empty)
            {
                term = (await GetActiveTermId()).Value;
            }
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetStudentDatatableEnrollentTutoring(sentParameters, User, term, career, cycle, search);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene un reporte de los alumnos matriculados según los filtros
        /// </summary>
        /// <param name="term">Identificador del periodo académico</param>
        /// <param name="career">Identificador de la escuela profesional</param>
        /// <param name="year">Ciclo académico</param>
        /// <returns>Retorna un reporte en formato excel</returns>
        [HttpGet("alumnos-matriculados/reporte-excel")]
        public async Task<IActionResult> DownloadExcelReport(Guid term, Guid? career = null, int? year = null)
        {
            var students = await _studentService.GetEnrolledTutoringStudentsExcelReport(User, term, career, year);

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

            foreach (var item in students.OrderBy(x => x.Career).ThenBy(x => x.Name).ToList())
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

        /// <summary>
        /// Obtiene un reporte de los alumnos matriculados según los filtros
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="studentAcademicYear">Ciclo académico</param>
        /// <returns>Retorna un reporte en formato PDF</returns>
        [HttpGet("alumnos-matriculados/reporte-pdf")]
        public async Task<IActionResult> DownloadPdfReport(Guid termId, Guid? careerId = null, int? studentAcademicYear = null)
        {
            var term = await _termService.Get(termId);

            var students = await _studentService.GetEnrolledTutoringStudentBytermId(User, termId, careerId, studentAcademicYear);

            string career = "-";

            if (User.IsInRole(ConstantHelpers.ROLES.TUTORING_COORDINATOR))
            {
                var user = await _userManager.GetUserAsync(User);

                career = await _tutoringCoordinatorService.GetCareerByUserId(user.Id);
            }

            var model = new EnrollmentPdfViewModel
            {
                Career = career,
                Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                Term = term.Name,
                AcademicYear = (studentAcademicYear == 0 || studentAcademicYear is null) ? "-" : ConstantHelpers.Galery.SequenceOrder.SEQUENCEORDER[studentAcademicYear.Value],
                Students = new List<EnrollmentPdFDetailViewModel>()
            };

            foreach (var student in students)
            {
                model.Students.Add(new EnrollmentPdFDetailViewModel
                {
                    Code = student.User.UserName,
                    Name = student.User.FullName,
                    Document = student.User.Document,
                    Career = student.Career.Name,
                    AcademicYear = student.CurrentAcademicYear.ToString()
                });
            }

            model.Students = model.Students.OrderBy(x => x.Career).ThenBy(x => x.Name).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE DE MATRICULADOS POR CICLO ESPECIFICO"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/Report/Pdf/ReportEnrolledPdf.cshtml", model);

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
        #endregion
    }
}
