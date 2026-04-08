using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Academic.ViewModels.ThirdEnrollmentViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Academic.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.ACADEMIC_RECORD)]
    [Area("Academic")]
    [Route("academico/alumnos-4ta-matricula")]
    public class FourthEnrollmentController : BaseController
    {
        private readonly IStudentSectionService _studentSectionService;
        private readonly ITermService _termService;
        private readonly ICareerService _careerService;
        private readonly IFacultyService _facultyService;
        private readonly IConfigurationService _configurationService;
        private readonly IAcademicHistoryService _academicHistoryService;

        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public FourthEnrollmentController(UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IStudentSectionService studentSectionService,
            ITermService termService,
            ICareerService careerService,
            IFacultyService facultyService,
            IConfigurationService configurationService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            IAcademicHistoryService academicHistoryService,
            IOptions<CloudStorageCredentials> storageCredentials) : base(userManager, dataTablesService)
        {
            _studentSectionService = studentSectionService;
            _termService = termService;
            _careerService = careerService;
            _facultyService = facultyService;
            _configurationService = configurationService;
            _academicHistoryService = academicHistoryService;

            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
            _storageCredentials = storageCredentials;
        }
        /// <summary>
        /// Vista inicial de alumnos con 4ta matrícula
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de alumnos con matrícula por 4ta vez en un periodo específico
        /// </summary>
        /// <param name="term">Id del periodo académico</param>
        /// <param name="faculty">Id de la facultadd</param>
        /// <param name="career">Id de la carrera</param>
        /// <param name="search">Término a filtrar en estudiantes</param>
        /// <returns>Lista de alumnos filtrada</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetStudents(Guid term, Guid faculty, Guid career, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            if (term == Guid.Empty)
                term = (await _termService.GetActiveTerm()).Id;

            var result = await _studentSectionService.GetStudentsFourthEnrollmentDatatable(sentParameters, term, faculty, career, search, User);

            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte Excel de alumnos matriculados por 4ta vez
        /// </summary>
        /// <param name="term">Id del periodo académico</param>
        /// <param name="faculty">Id de la facultadd</param>
        /// <param name="career">Id de la carrera</param>
        /// <param name="search">Término a filtrar en estudiantes</param>
        /// <returns>Documento Excel de alumnos</returns>
        //[HttpGet("reporte-excel")]
        //public async Task<IActionResult> Excel(Guid term, Guid faculty, Guid career, string search)
        //{
        //    var termData = await _termService.Get(term);
        //    var students = await _studentSectionService.GetStudentsFourthEnrollmentData(term, faculty, career, search, User);

        //    var dt = new DataTable
        //    {
        //        TableName = "Reporte"
        //    };

        //    dt.Columns.Add("Código");
        //    dt.Columns.Add("Estudiante");
        //    //dt.Columns.Add("Facultad");
        //    dt.Columns.Add("Escuela Profesional");
        //    dt.Columns.Add("Ciclo");
        //    dt.Columns.Add("Curso");
        //    dt.Columns.Add("Intento");
        //    dt.Columns.Add("Correo institucional");
        //    dt.Columns.Add("Teléfono");

        //    foreach (var item in students)
        //    {
        //        dt.Rows.Add(item.Code, item.Name, /*item.Faculty,*/ item.Career, item.AcademicYear, item.Course, item.Try, item.Email, item.PhoneNumber);
        //    }

        //    dt.AcceptChanges();

        //    string fileName = $"Reporte 4ta Matricula ({termData.Name}).xlsx";

        //    using (var wb = new XLWorkbook())
        //    {
        //        //Add DataTable in worksheet  
        //        wb.Worksheets.Add(dt);
        //        var ws = wb.Worksheet(dt.TableName);
        //        //ws.AddHeaderToWorkSheet("REPORTE DE MATRICULADOS", model.Image);
        //        ws.AddHeaderToWorkSheet("REPORTE DE MATRICULADOS POR CUARTA VEZ", null, 6);

        //        using (var stream = new MemoryStream())
        //        {
        //            wb.SaveAs(stream);
        //            //Return xlsx Excel File  
        //            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

        //            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        //        }
        //    }
        //}

        [HttpGet("reporte-excel")]
        public async Task<IActionResult> ExcelReport(Guid term, Guid faculty, Guid career, string search)
        {
            var termData = await _termService.Get(term);
            var students = await _studentSectionService.GetStudentsFourthEnrollmentData(term, faculty, career, search, User);

            var fileName = $"{termData.Name} - REPORTE MATRICULA 4TA.xlsx";

            using (var wb = new XLWorkbook())
            {
                var ws = wb.AddWorksheet("Reporte Consolidado");

                ws.Cell(2, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                ws.Cell(2, 1).Style.Font.FontSize = 12;
                ws.Cell(2, 1).Style.Font.Bold = true;
                ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Range($"A2:M2").Merge();

                ws.Cell(3, 1).Value = "REPORTE DE MATRICULADOS POR CUARTA VEZ";
                ws.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Range($"A3:M3").Merge();

                ws.Cell(6, 1).Value = "Código";
                ws.Cell(6, 1).Style.Font.FontSize = 11;
                ws.Cell(6, 1).Style.Font.Bold = true;
                ws.Cell(6, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 1).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 2).Value = "Estudiante";
                ws.Cell(6, 2).Style.Font.FontSize = 11;
                ws.Cell(6, 2).Style.Font.Bold = true;
                ws.Cell(6, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 2).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 3).Value = "Correo Institucional";
                ws.Cell(6, 3).Style.Font.FontSize = 11;
                ws.Cell(6, 3).Style.Font.Bold = true;
                ws.Cell(6, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 3).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 3).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 4).Value = "Teléfono";
                ws.Cell(6, 4).Style.Font.FontSize = 11;
                ws.Cell(6, 4).Style.Font.Bold = true;
                ws.Cell(6, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 4).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 4).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 5).Value = "Escuela Profesional";
                ws.Cell(6, 5).Style.Font.FontSize = 11;
                ws.Cell(6, 5).Style.Font.Bold = true;
                ws.Cell(6, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 5).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 5).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 6).Value = "Ciclo";
                ws.Cell(6, 6).Style.Font.FontSize = 11;
                ws.Cell(6, 6).Style.Font.Bold = true;
                ws.Cell(6, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 6).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 6).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 6).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 7).Value = "Curso";
                ws.Cell(6, 7).Style.Font.FontSize = 11;
                ws.Cell(6, 7).Style.Font.Bold = true;
                ws.Cell(6, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 7).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 7).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 7).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 8).Value = "Intento 1";
                ws.Cell(6, 8).Style.Font.FontSize = 11;
                ws.Cell(6, 8).Style.Font.Bold = true;
                ws.Cell(6, 8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 8).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 8).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 8).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 9).Value = "Nota 1";
                ws.Cell(6, 9).Style.Font.FontSize = 11;
                ws.Cell(6, 9).Style.Font.Bold = true;
                ws.Cell(6, 9).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 9).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 9).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 9).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 10).Value = "Intento 2";
                ws.Cell(6, 10).Style.Font.FontSize = 11;
                ws.Cell(6, 10).Style.Font.Bold = true;
                ws.Cell(6, 10).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 10).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 10).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 10).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 11).Value = "Nota 2";
                ws.Cell(6, 11).Style.Font.FontSize = 11;
                ws.Cell(6, 11).Style.Font.Bold = true;
                ws.Cell(6, 11).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 11).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 11).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 11).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 12).Value = "Intento 3";
                ws.Cell(6, 12).Style.Font.FontSize = 11;
                ws.Cell(6, 12).Style.Font.Bold = true;
                ws.Cell(6, 12).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 12).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 12).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 12).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 13).Value = "Nota 3";
                ws.Cell(6, 13).Style.Font.FontSize = 11;
                ws.Cell(6, 13).Style.Font.Bold = true;
                ws.Cell(6, 13).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 13).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 13).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 13).Style.Border.OutsideBorderColor = XLColor.Black;

                var index = 7;

                var grouped = students
                    .GroupBy(x => new { x.AcademicYear, x.Career, x.Faculty, x.Code, x.Name, x.Email, x.PhoneNumber })
                    .Select(x => new
                    {
                        x.Key.Code,
                        x.Key.Name,
                        x.Key.Email,
                        x.Key.PhoneNumber,
                        x.Key.Career,
                        x.Key.AcademicYear,
                        Courses = x.Select(y => new
                        {
                            y.Course,
                            y.FirstTryTerm,
                            y.FirstTryGrade,
                            y.SecondTryTerm,
                            y.SecondTryGrade,
                            y.ThirdTryTerm,
                            y.ThirdTryGrade
                        }).ToList()
                    }).ToList();

                grouped = grouped.OrderBy(x => x.Name).ToList();

                foreach (var item in grouped)
                {
                    var toAdd = item.Courses.Count();
                    var toMergue = index + toAdd - 1;

                    ws.Cell(index, 1).SetValue(item.Code);
                    if (index != toMergue) ws.Range(index, 1, toMergue, 1).Merge();
                    ws.Range(index, 1, toMergue, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range(index, 1, toMergue, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    ws.Range(index, 1, toMergue, 1).Style.Border.OutsideBorderColor = XLColor.Black;

                    ws.Cell(index, 2).Value = item.Name;
                    if (index != toMergue) ws.Range(index, 2, toMergue, 2).Merge();
                    ws.Range(index, 2, toMergue, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range(index, 2, toMergue, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    ws.Range(index, 2, toMergue, 2).Style.Border.OutsideBorderColor = XLColor.Black;

                    ws.Cell(index, 3).Value = item.Email;
                    if (index != toMergue) ws.Range(index, 3, toMergue, 3).Merge();
                    ws.Range(index, 3, toMergue, 3).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range(index, 3, toMergue, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    ws.Range(index, 3, toMergue, 3).Style.Border.OutsideBorderColor = XLColor.Black;

                    ws.Cell(index, 4).SetValue(item.PhoneNumber);
                    if (index != toMergue) ws.Range(index, 4, toMergue, 4).Merge();
                    ws.Range(index, 4, toMergue, 4).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range(index, 4, toMergue, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    ws.Range(index, 4, toMergue, 4).Style.Border.OutsideBorderColor = XLColor.Black;

                    ws.Cell(index, 5).Value = item.Career;
                    if (index != toMergue) ws.Range(index, 5, toMergue, 5).Merge();
                    ws.Range(index, 5, toMergue, 5).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range(index, 5, toMergue, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    ws.Range(index, 5, toMergue, 5).Style.Border.OutsideBorderColor = XLColor.Black;

                    ws.Cell(index, 6).Value = item.AcademicYear;
                    if (index != toMergue) ws.Range(index, 6, toMergue, 6).Merge();
                    ws.Range(index, 6, toMergue, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Range(index, 6, toMergue, 6).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range(index, 6, toMergue, 6).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    ws.Range(index, 6, toMergue, 6).Style.Border.OutsideBorderColor = XLColor.Black;

                    foreach (var detail in item.Courses)
                    {
                        ws.Cell(index, 7).Value = detail.Course;
                        ws.Cell(index, 7).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Cell(index, 7).Style.Border.OutsideBorderColor = XLColor.Black;

                        ws.Cell(index, 8).SetValue(detail.FirstTryTerm);
                        ws.Cell(index, 8).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Cell(index, 8).Style.Border.OutsideBorderColor = XLColor.Black;

                        ws.Cell(index, 9).Value = detail.FirstTryGrade;
                        ws.Cell(index, 9).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Cell(index, 9).Style.Border.OutsideBorderColor = XLColor.Black;
                        ws.Cell(index, 9).Style.NumberFormat.NumberFormatId = 2;

                        ws.Cell(index, 10).SetValue(detail.SecondTryTerm);
                        ws.Cell(index, 10).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Cell(index, 10).Style.Border.OutsideBorderColor = XLColor.Black;

                        ws.Cell(index, 11).Value = detail.SecondTryGrade;
                        ws.Cell(index, 11).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Cell(index, 11).Style.Border.OutsideBorderColor = XLColor.Black;
                        ws.Cell(index, 11).Style.NumberFormat.NumberFormatId = 2;

                        ws.Cell(index, 12).SetValue(detail.ThirdTryTerm);
                        ws.Cell(index, 12).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Cell(index, 12).Style.Border.OutsideBorderColor = XLColor.Black;

                        ws.Cell(index, 13).Value = detail.ThirdTryGrade;
                        ws.Cell(index, 13).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Cell(index, 13).Style.Border.OutsideBorderColor = XLColor.Black;
                        ws.Cell(index, 13).Style.NumberFormat.NumberFormatId = 2;

                        index++;
                    }
                }

                //ws.Cells().Style.Alignment.WrapText = true;
                ws.Columns().AdjustToContents();
                ws.Rows().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);

                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Genera el reporte PDF de estudiantes con 4ta matrícula
        /// </summary>
        /// <param name="term">Id del periodo académico</param>
        /// <param name="faculty">Id de la facultadd</param>
        /// <param name="career">Id de la carrera</param>
        /// <param name="search">Término a filtrar en estudiantes</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte-pdf")]
        public async Task<IActionResult> DownloadPdfReport(Guid term, Guid faculty, Guid career, string search)
        {
            var termData = await _termService.Get(term);
            var students = await _studentSectionService.GetStudentsFourthEnrollmentData(term, faculty, career, search, User);

            var careerName = "-";
            if (career != Guid.Empty)
                careerName = (await _careerService.Get(career)).Name;

            var facultyName = "-";
            if (faculty != Guid.Empty)
                facultyName = (await _facultyService.Get(faculty)).Name;

            var model = new ReportPdfViewModel
            {
                Faculty = facultyName,
                Career = careerName,
                Term = termData.Name,
                Students = students
                    .Select(x => new ReportPdfDetailViewModel
                    {
                        Code = x.Code,
                        AcademicYear = x.AcademicYear,
                        Career = x.Career,
                        FullName = x.Name,
                        Course = x.Course,
                        Email = x.Email,
                        PhoneNumber = x.PhoneNumber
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
                DocumentTitle = $"REPORTE DE MATRICULADOS POR CUARTA VEZ"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Academic/Views/FourthEnrollment/ReportPdf.cshtml", model);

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

            return File(fileByte, "application/pdf", "Reporte Cuarta Matricula.pdf");
        }

        [HttpGet("historial/get")]
        public async Task<IActionResult> GetStudentCourseHistory(Guid termId, Guid studentId, Guid courseId)
        {
            Term term;
            if (termId == Guid.Empty) term = await _termService.GetActiveTerm();
            else term = await _termService.Get(termId);

            var summerCountsTry = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.SUMMER_COURSE_COUNTS_TRY));

            var academicHistories = await _academicHistoryService.GetAcademicHistoriesByStudent(studentId);
            if (!summerCountsTry)
                academicHistories = academicHistories.Where(x => !x.Term.IsSummer).ToList();

            var courseHistory = academicHistories
                .Where(x => x.CourseId == courseId && x.Term.StartDate < term.StartDate)
                .OrderBy(x => x.Term.StartDate)
                .Select(x => new
                {
                    term = x.Term.Name,
                    x.Try,
                    grade = x.Grade
                }).ToList();

            return Ok(courseHistory);
        }
    }
}
