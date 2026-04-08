using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.StudentEquivalenceViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Report.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.ADMINISTRATIVE_ASSISTANT + "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_RECORD + "," + ConstantHelpers.ROLES.REPORT_QUERIES + "," + ConstantHelpers.ROLES.DEAN + "," + ConstantHelpers.ROLES.VICERRECTOR)]
    [Area("Report")]
    [Route("reporte/alumnos-equivalencia")]
    public class StudentEquivalenceController : BaseController
    {
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly ITermService _termService;
        private readonly IStudentService _studentService;
        private readonly IFacultyService _facultyService;
        private readonly ICareerService _careerService;
        private readonly IAcademicHistoryService _academicHistoryService;
        private readonly IStudentObservationService _studentObservationService;

        public StudentEquivalenceController(IDataTablesService dataTablesService, IViewRenderService viewRenderService,
                IConverter dinkConverter, IWebHostEnvironment hostingEnvironment, ITermService termService, IStudentService studentService,
                IFacultyService facultyService, ICareerService careerService,
                IAcademicHistoryService academicHistoryService,
                IStudentObservationService studentObservationService) : base(dataTablesService)
        {
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _hostingEnvironment = hostingEnvironment;
            _termService = termService;
            _studentService = studentService;

            _facultyService = facultyService;
            _careerService = careerService;
            _academicHistoryService = academicHistoryService;
            _studentObservationService = studentObservationService;
        }
        /// <summary>
        /// Retorna la vista del reporte de estudiantes a los que se les ha realizado una equivalencia
        /// </summary>
        /// <returns>Vista del reporte de estudiantes con equivalencias</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de estudiantes que han tenido una equivalencia según los filtros del usuario
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Lista de estudiantes con equivalencia</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid termId, Guid facultyId, Guid careerId, string search)
        {
            if (termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null) await _termService.GetLastTerm();
                termId = term.Id;
            }

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetStudentsByRecognitionDatatable(sentParameters, termId, facultyId, careerId, search, User);
            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte en formato PDF de los estudiantes con equivalencias
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte/pdf")]
        public async Task<IActionResult> PdfReport(Guid termId, Guid facultyId, Guid careerId)
        {
            if (termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null) await _termService.GetLastTerm();
                termId = term.Id;
            }

            var students = await _studentService.GetStudentsByEquivalenceData(termId, facultyId, careerId);

            var model = new StudentEquivalencePdfReportViewModel();
            model.Logo = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            if (facultyId != Guid.Empty) model.Faculty = (await _facultyService.Get(facultyId)).Name;
            else model.Faculty = "Mostrar Todas";

            if (careerId != Guid.Empty) model.Career = (await _careerService.Get(careerId)).Name;
            else model.Career = "Mostrar Todas";

            model.Term = (await _termService.Get(termId)).Name;

            model.Students = students
                .Select(x => new StudentEquivalenceViewModel
                {
                    Code = x.Code,
                    Name = x.Name,
                    Faculty = x.Faculty,
                    Career = x.Career,
                    AcademicYear = x.AcademicYear
                }).OrderBy(x => x.Name).ToList();

            //return View(model);

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                DocumentTitle = $"Reporte Estudiantes Equivalencia"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/StudentEquivalence/Pdf/PdfReport.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);
            var filename = $"{globalSettings.DocumentTitle}.pdf";

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", filename);
        }


        [HttpGet("reporte-pdf/{termId}/{studentId}")]
        public async Task<IActionResult> StudentEquivalenceReport(Guid termId, Guid studentId)
        {
            var student = await _studentService.GetStudentWithCareerAndUser(studentId);
            var term = await _termService.Get(termId);
            var observation = (await _studentObservationService.GetStudentObservations(termId, studentId, ConstantHelpers.OBSERVATION_TYPES.EQUIVALENCE)).FirstOrDefault();

            var model = new StudentCoursesReportViewModel
            {
                Career = student.Career.Name,
                Faculty = student.Career.Faculty.Name,
                Date = observation != null ? observation.CreatedAt.ToLocalDateFormat() : "",
                Curriculum = student.Curriculum.Code,
                FullName = student.User.FullName,
                UserName = student.User.UserName,
                Term = term.Name
            };

            var courses = await _academicHistoryService.GetCourseEquivalenceDataByStudent(studentId, termId);

            model.Courses = courses
                .Select(x => new CourseEquivalenceViewModel
                {
                    CourseCode = x.CourseCode,
                    CourseName = x.CourseName,
                    Grade = x.Grade,
                    Type = $"{x.Year} - {x.Type}",
                    OldCourseCode = x.OldCourseCode,
                    OldCourseName = x.OldCourseName,
                    Date = x.Date
                })
                .ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                //ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                DocumentTitle = $"{student.User.UserName.ToUpper()} - FICHA ADECUACION",
                DPI = 290,
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/StudentEquivalence/Pdf/StudentEquivalenceReport.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = {
                    FontName = "Arial",
                    FontSize = 8,
                    Line = true,
                    Left = $"Fecha de Impresión: {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                    Right = "[page]/[toPage]"

                }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);
            var filename = $"{globalSettings.DocumentTitle}.pdf";

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", filename);
        }
    }
}
