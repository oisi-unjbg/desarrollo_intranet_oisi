using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.EnrolledStudent;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Model;
using AKDEMIC.ENROLLMENT.ViewModels.PdfViewModels;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Templates.Student;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Bogus.Extensions;
using ClosedXML.Excel;
using CsvHelper;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Report.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," +
        ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.ACADEMIC_RECORD + "," +
        ConstantHelpers.ROLES.REPORT_QUERIES + "," +
        ConstantHelpers.ROLES.DEAN + "," +
        ConstantHelpers.ROLES.ADMINISTRATIVE_ASSISTANT + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR_GENERAL + "," +
        ConstantHelpers.ROLES.SPORT + "," +
        ConstantHelpers.ROLES.VICERRECTOR)]
    [Area("Report")]
    [Route("reporte/matricula-alumnos")]
    public class EnrolledStudentController : BaseController
    {
        private IWebHostEnvironment _hostingEnvironment;
        private readonly IConverter _dinkConverter;
        private readonly IViewRenderService _viewRenderService;
        private readonly IFacultyService _facultyService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly ICareerService _careerService;
        private readonly IStudentService _studentService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly ICourseService _courseService;
        private readonly ICourseTermService _courseTermService;
        private readonly ISectionService _sectionService;
        private readonly IAcademicProgramService _academicProgramService;
        private readonly ITermService _termService;
        private readonly IAcademicProgramCurriculumService _academicProgramCurriculumService;
        private readonly AkdemicContext _context;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly IDepartmentService _departmentService;
        private readonly IDistrictService _districtService;
        private readonly IProvinceService _provinceService;
        private readonly IEnrollmentTurnService _enrollmentTurnService;
        private readonly IAcademicSummariesService _academicSummariesService;
        private readonly IPaymentService _paymentService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IAdminEnrollmentService _adminEnrollmentService;

        protected IConfiguration _configuration;

        public EnrolledStudentController(
            UserManager<ApplicationUser> userManager, AkdemicContext context,
            IStudentSectionService studentSectionService,
            IFacultyService facultyService,
            ITeacherSectionService teacherSectionService,
            ICareerService careerService,
            IDataTablesService dataTablesService,
            ICourseService courseService,
            ICourseTermService courseTermService,
            ISectionService sectionService,
            IAcademicProgramCurriculumService academicProgramCurriculumService,
            IAcademicProgramService academicProgramService,
            ITermService termService,
            IStudentService studentService,
            IAcademicYearCourseService academicYearCourseService,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment hostingEnvironment,
            IDepartmentService departmentService,
            IDistrictService districtService,
            IProvinceService provinceService,
            IEnrollmentTurnService enrollmentTurnService,
            IAcademicSummariesService academicSummariesService,
            IConfigurationService configurationService,
            IConfiguration configuration,
            IPaymentService paymentService,
            IAdminEnrollmentService adminEnrollmentService,
            IOptions<CloudStorageCredentials> storageCredentials
            ) : base(userManager, dataTablesService, configurationService)
        {
            _academicProgramCurriculumService = academicProgramCurriculumService;
            _academicProgramService = academicProgramService;
            _termService = termService;
            _studentService = studentService;
            _studentSectionService = studentSectionService;
            _courseService = courseService;
            _courseTermService = courseTermService;
            _sectionService = sectionService;
            _hostingEnvironment = hostingEnvironment;
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _facultyService = facultyService;
            _teacherSectionService = teacherSectionService;
            _careerService = careerService;
            _context = context;
            _academicYearCourseService = academicYearCourseService;
            _departmentService = departmentService;
            _districtService = districtService;
            _provinceService = provinceService;
            _enrollmentTurnService = enrollmentTurnService;
            _academicSummariesService = academicSummariesService;
            _paymentService = paymentService;
            _adminEnrollmentService = adminEnrollmentService;

            _configuration = configuration;
            _storageCredentials = storageCredentials;
        }
        /// <summary>
        /// Vista inicial de reportes de estudiantes matriculados, aqui se listarán todos los estudiantes matriculados por periodo
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista completa de estudiantes matriculados en el periodo académico indicado
        /// </summary>
        /// <param name="term">Id del periodo académico</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="year">Ciclo académico del estudiante</param>
        /// <param name="type">Estado del estudiante</param>
        /// <param name="cycle">Ciclo académico del estudiante</param>
        /// <param name="search">Término a filtrar en estudiantes</param>
        /// <returns>Lista de estudiantes matriculados</returns>
        [HttpGet("alumnos/get")]
        public async Task<IActionResult> GetStudents(Guid term, Guid faculty, Guid career, Guid? campus, int year, int? type, int? cycle, string search)
        {
            if (term == Guid.Empty)
            {
                term = (await GetActiveTermId()).Value;
            }
            var userId = _userManager.GetUserId(User);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetStudentDatatableEnrolledStudent(sentParameters, User, userId, term, faculty, career, year, type, null, cycle, campus, search);

            return Ok(result);
        }

        /// <summary>
        /// Vista inicial del reporte de matriculados por sección
        /// </summary>
        /// <returns>Vista de reporte de secciones</returns>
        [HttpGet("seccion")]
        public IActionResult SectionReport()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de secciones con alumnos matriculados
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="academicProgramId">Id del programa académico</param>
        /// <param name="curriculumId">Id del plan de estudios</param>
        /// <param name="searchValue">Término a filtrar</param>
        /// <param name="academicYear">Ciclo académico del curso</param>
        /// <returns>Lista de secciones</returns>
        [HttpGet("secciones/datatable")]
        public async Task<IActionResult> SectionDatatable(Guid termId, Guid? facultyId, Guid? careerId, Guid? academicProgramId, Guid? curriculumId, string searchValue, byte? academicYear)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentSectionService.GetEnrolledSectionsByTermDatatable(sentParameters, termId, facultyId, careerId, academicProgramId, curriculumId, searchValue, User, academicYear);
            return Ok(result);
        }
        /// <summary>
        /// Vista del detalle de la sección, se muestra la información general y la lista de estudiantes matriculados
        /// </summary>
        /// <param name="sectionId">Id de la sección</param>
        /// <returns>Vista de detalle de la sección</returns>
        [HttpGet("seccion/{sectionId}/matriculados")]
        public async Task<IActionResult> SectionEnrolledReport(Guid sectionId)
        {
            var sectionCourse = await _sectionService.GetWithIncludes(sectionId);
            var model = new SectionViewModel
            {
                Faculty = sectionCourse.CourseTerm.Course.Career.Faculty.Name,
                Career = sectionCourse.CourseTerm.Course.Career.Name,
                Course = $"{sectionCourse.CourseTerm.Course.Code} - {sectionCourse.CourseTerm.Course.Name}",
                Term = sectionCourse.CourseTerm.Term.Name,
                Section = sectionCourse.Code,
                Credits = sectionCourse.CourseTerm.Course.Credits.ToString(),
                Semester = "",
                Vacancies = sectionCourse.Vacancies,
                EnrolledStudents = sectionCourse.StudentSections.Count(),
            };
            ViewBag.SectionId = sectionId;
            return View(model);
        }
        /// <summary>
        /// Retorna la lista de matriculados en la sección seleccionada
        /// </summary>
        /// <param name="sectionId">Id de la sección</param>
        /// <param name="searchValue">Término a filtrar en estudiantes</param>
        /// <returns>Lista estudiantes</returns>
        [HttpGet("seccion/{sectionId}/matriculados/datatable")]
        public async Task<IActionResult> SectionEnrolledReportDatatable(Guid sectionId, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentSectionService.GetEnrolledStudentsBySectionDatatable(sentParameters, sectionId, searchValue);
            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte PDF detallado de matriculados de una sección
        /// </summary>
        /// <param name="sectionId">Id de la sección</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("seccion/{sectionId}/matriculados/pdf")]
        public async Task<IActionResult> SectionEnrolledReportPDF(Guid sectionId)
        {
            var sectionCourse = await _sectionService.GetWithIncludes(sectionId);
            var teachersSection = await _teacherSectionService.GetListBySectionId(sectionId);
            var academicYearCourses = await _academicYearCourseService.GetAllAcademicYearCoursesByCourseId(sectionCourse.CourseTerm.CourseId);

            var sectionDetail = new SectionViewModel
            {
                Term = sectionCourse.CourseTerm.Term.Name,
                Teachers = teachersSection.Select(x => x.Teacher.User.FullName).ToList(),
                Faculty = sectionCourse.CourseTerm.Course.Career.Faculty.Name,
                Career = sectionCourse.CourseTerm.Course.Career.Name,
                Course = $"{sectionCourse.CourseTerm.Course.Code} - {sectionCourse.CourseTerm.Course.Name}",
                Modality = sectionCourse.CourseTerm.Term.IsSummer ? "NIVELACIÓN" : "REGULAR",
                Section = sectionCourse.Code,
                Credits = sectionCourse.CourseTerm.Course.Credits.ToString(),
                Level = "",
                Semester = string.Join(", ", academicYearCourses.Select(x => (ConstantHelpers.ACADEMIC_YEAR.TEXT.ContainsKey(x.AcademicYear) ? ConstantHelpers.ACADEMIC_YEAR.TEXT[x.AcademicYear].ToUpper() : "Sin Asignar")))
            };

            var stundetSections = await _studentSectionService.GetAllBySectionIdWithIncludes(sectionId);

            var enrolledStudents = stundetSections
                .Select(x => new EnrolledStudentViewModel
                {
                    UserName = x.Student.User.UserName,
                    FullName = x.Status == ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN ? $"{x.Student.User.FullName} (RET.)" : x.Student.User.FullName,
                    Try = x.Try,
                    Modality = x.Section.IsDirectedCourse ? "DIRIGIDO" :
                        ConstantHelpers.Student.COURSE_ATTEMPTS.NAMES.ContainsKey(x.Try) ? ConstantHelpers.Student.COURSE_ATTEMPTS.NAMES[x.Try] : "REGULAR"
                })
                .OrderBy(x => x.FullName)
                .ToList();

            var model = new SectionEnrolledReportPDFViewModel
            {
                SectionDetail = sectionDetail,
                EnrolledStudents = enrolledStudents,
                Type = 1, //seccion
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
                DocumentTitle = $"REPORTE DE MATRICULADOS POR SECCIÓN"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/EnrolledStudent/Pdf/SectionEnrolledReportPDF.cshtml", model);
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
            return File(fileByte, "application/pdf", $"Reporte Matriculados Seccion {sectionCourse.CourseTerm.Course.Code}-{sectionCourse.Code}.pdf");
        }
        /// <summary>
        /// Genera el reporte Excel de estudiantes matriculados en una sección
        /// </summary>
        /// <param name="sectionId">Id de la sección</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("seccion/{sectionId}/matriculados/excel")]
        public async Task<IActionResult> SectionEnrolledReportExcel(Guid sectionId)
        {
            var students = await _studentSectionService.GetAllBySectionIdWithIncludes(sectionId);

            var enrolledStudents = students
                .Select(x => new EnrolledStudentViewModel
                {
                    UserName = x.Student.User.UserName,
                    FullName = x.Status == ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN ? $"{x.Student.User.FullName} (RET.)" : x.Student.User.FullName,
                    Try = x.Try,
                    Modality = x.Section.IsDirectedCourse ? "DIRIGIDO" :
                        ConstantHelpers.Student.COURSE_ATTEMPTS.NAMES.ContainsKey(x.Try) ? ConstantHelpers.Student.COURSE_ATTEMPTS.NAMES[x.Try] : "REGULAR"
                })
                .OrderBy(x => x.FullName)
                .ToList();

            var dt = new DataTable
            {
                TableName = "REPORTE"
            };

            dt.Columns.Add("#");
            dt.Columns.Add("Código");
            dt.Columns.Add("Estudiante");
            dt.Columns.Add("Modalidad");

            var count = 1;
            foreach (var student in enrolledStudents)
            {
                dt.Rows.Add(
                    count,
                    student.UserName,
                    student.FullName,
                    student.Modality);
                count++;
            }

            dt.AcceptChanges();

            var fileName = $"Reporte Matriculados Seccion.xlsx";

            var section = await _sectionService.GetWithIncludes(sectionId);
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);

                ws.Row(1).InsertRowsAbove(2);
                ws.Cell(1, 1).Value = $"CURSO: {section.CourseTerm.Course.FullName.ToUpper()}";
                ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                ws.Range($"A1:D1").Merge();

                ws.Cell(2, 1).Value = $"GRUPO: {section.Code.ToUpper()}";
                ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                ws.Range($"A2:D2").Merge();

                ws.Columns().AdjustToContents();

                ws.AddHeaderToWorkSheet("REPORTE DE MATRICULADOS SECCION", null, 4);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);

                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Genera el reporte CSV de estudiantes matriculados en una sección
        /// </summary>
        /// <param name="sectionId">Id de la sección</param>
        /// <returns>Documento CSV</returns>
        [HttpGet("seccion/{sectionId}/matriculados/csv")]
        public async Task<IActionResult> SectionEnrolledReportCsv(Guid sectionId)
        {
            var students = await _studentSectionService.GetAllBySectionIdWithIncludes(sectionId);

            var enrolledStudents = students
                .Select(x => new EnrolledStudentViewModel
                {
                    UserName = x.Student.User.UserName,
                    FullName = x.Status == ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN ? $"{x.Student.User.FullName} (RET.)" : x.Student.User.FullName,
                    Try = x.Try,
                    Modality = x.Section.IsDirectedCourse ? "DIRIGIDO" :
                        ConstantHelpers.Student.COURSE_ATTEMPTS.NAMES.ContainsKey(x.Try) ? ConstantHelpers.Student.COURSE_ATTEMPTS.NAMES[x.Try] : "REGULAR"
                })
                .OrderBy(x => x.FullName)
                .ToList();

            var dt = new DataTable
            {
                TableName = "REPORTE"
            };

            dt.Columns.Add("#");
            dt.Columns.Add("Código");
            dt.Columns.Add("Estudiante");
            dt.Columns.Add("Modalidad");

            var count = 1;
            foreach (var student in enrolledStudents)
            {
                dt.Rows.Add(
                    count,
                    student.UserName,
                    student.FullName,
                    student.Modality);
                count++;
            }

            dt.AcceptChanges();

            var fileName = $"Reporte Matriculados Seccion.csv";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                //ws.AddHeaderToWorkSheet("REPORTE DE MATRICULADOS", model.Image);
                ws.AddHeaderToWorkSheet("REPORTE DE MATRICULADOS SECCION", null, 4);

                var lastCellAddress = ws.RangeUsed().LastCell().Address;

                var rows = ws.Rows(1, lastCellAddress.RowNumber)
                    .Select(r => string.Join(",", r.Cells(1, lastCellAddress.ColumnNumber)
                            .Select(cell =>
                            {
                                var cellValue = cell.GetValue<string>();
                                return cellValue.Contains(",") ? $"\"{cellValue}\"" : cellValue;
                            })));

                var sb = new StringBuilder();
                foreach (var line in rows)
                    sb.AppendLine(line);

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", fileName);
            }
        }
        /// <summary>
        /// Retorna la lista completa de matriculas en un periodo académico específico filtrada por el usuario
        /// </summary>
        /// <param name="term">Id del periodo</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la carrera</param>
        /// <param name="academicProgram">Id del programa académico</param>
        /// <param name="plan">Id del plan</param>
        /// <param name="course">Id del curso</param>
        /// <param name="section">Id de la sección</param>
        /// <returns>Objeto con la lista de matriculas</returns>
        [HttpGet("alumnos-seccion/get")]
        public async Task<IActionResult> GetStudentSection(Guid term, Guid faculty, Guid career, Guid academicProgram, Guid plan, Guid course, Guid section)
        {
            if (term == Guid.Empty)
            {
                term = (await GetActiveTermId()).Value;
            }
            var userId = _userManager.GetUserId(User);
            var sentParameters = _dataTablesService.GetSentParameters();

            var result = await _studentService.GetStudentDatatableEnrolledBySectionsStudent(sentParameters, User, userId, term, faculty, career, academicProgram, plan, course, section);

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de cursos filtrada por el usuario para el elemento Select2 en la vista
        /// </summary>
        /// <param name="termId">Id del periodo</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="academicProgramId">Id del programa académico</param>
        /// <param name="curriculumId">Id del plan de estudios</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de cursos</returns>
        [HttpGet("cursos/get")]
        public async Task<IActionResult> GetCourses(Guid termId, Guid facultyId, Guid academicProgramId, Guid? curriculumId, string search)
        {
            //para los cursos
            var courses = await _courseService.GetCoursesSelect2ClientSide(termId, facultyId, academicProgramId, curriculumId, search);
            return Ok(courses);
        }
        /// <summary>
        /// Retorna la lista de secciones de un curso en el formato para elementos Select2
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="courseId">Id del curso</param>
        /// <returns>Objeto con la lista de secciones</returns>
        [HttpGet("secciones/get")]
        public async Task<IActionResult> GetSections(Guid termId, Guid courseId)
        {
            //para buscar las secciones
            var courses = await _sectionService.GetSectionsByTermIdSelect2ClientSide(termId, courseId);
            return Ok(courses);
        }
        /// <summary>
        /// Retorna la lista de programas académicos en el formato para elementos Select2
        /// </summary>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns>Objeto con la lista de programas</returns>
        [HttpGet("programas-academicos/get")]
        public async Task<IActionResult> GetAcademicPrograms(Guid careerId, Guid? termId)
        {
            if (!termId.HasValue) termId = (await _termService.GetActiveTerm()).Id;

            //var programs = await _academicProgramService.GetAllByCareer(careerId);

            var result = await _context.AcademicPrograms
                .Where(x => x.CareerId == careerId && x.Courses.Any(y => y.CourseTerms.Any(z => z.TermId == termId)))
                .Select(x => new
                {
                    id = x.Id,
                    text = $"{x.Code} - {x.Name}"
                }).ToListAsync();

            result = result.OrderBy(x => x.text).ToList();

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de planes de estudio en el formato para elementos Select2
        /// </summary>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Objeto con la lista de programas</returns>
        [HttpGet("planes/get")]
        public async Task<IActionResult> GetCurriculums(Guid careerId)
        {
            var plans = await _academicProgramCurriculumService.GetByAcademicProgramIdSelect2ClientSide(careerId, Guid.Empty);
            return Ok(plans);
        }

        /// <summary>
        /// Genera el reporte Excel de matriculados en el periodo académico según los filtros del usuario
        /// </summary>
        /// <param name="term">Id del periodo</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="year">Ciclo académico</param>
        /// <param name="type">Estaddo del estudiante</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("reporte-excel")]
        public async Task<IActionResult> DownloadExcelReport(Guid term, Guid faculty, Guid career, Guid? campus, int? year, int? type)
        {
            var userId = _userManager.GetUserId(User);
            var students = await _studentService.GetEnrolledStudentsExcelReport(User, userId, term, faculty, career, year, type, null, campus);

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
            dt.Columns.Add("Plan");
            dt.Columns.Add("Ciclo");
            dt.Columns.Add("Créditos");
            dt.Columns.Add("Sexo");
            dt.Columns.Add("Edad");
            dt.Columns.Add("Departamento");
            dt.Columns.Add("Provincia");
            dt.Columns.Add("Distrito");

            foreach (var item in students.OrderBy(x => x.Career).ThenBy(x => x.Name).ToList())
                dt.Rows.Add(item.Code, item.Document, item.Name, item.Faculty, item.Career, item.AcademicProgram, item.Curriculum, item.AcademicYear, item.Credits, item.Sex, item.Age, item.Department, item.Province, item.District);

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Reporte Matriculados.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Estudiantes Matriculados", null, 14);
                //ws.AddHeaderToWorkSheet("Listado de Estudiantes Matriculados", img, 14);

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Genera el reporte en formato PDF de estudiantes matriculados
        /// </summary>
        /// <param name="termId">Id del periodo</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="studentAcademicYear">Ciclo académico del estudiante</param>
        /// <param name="status">Estado del estudiante</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte-pdf")]
        public async Task<IActionResult> DownloadPdfReport(Guid termId, Guid facultyId, Guid careerId, Guid? campusId, int? studentAcademicYear, int? status)
        {
            var term = await _termService.Get(termId);
            var faculty = await _facultyService.Get(facultyId);
            var career = await _careerService.Get(careerId);
            var students = await _studentService.GetEnrolledStudentBytermId(termId, facultyId, careerId, studentAcademicYear, status, campusId);

            var model = new ReportPdfViewModel
            {
                Faculty = faculty is null ? "-" : faculty.Name,
                AcademicProgram = career is null ? "-" : career.Name,
                Term = term.Name,
                AcademicYear = studentAcademicYear is null ? "-" : ConstantHelpers.Galery.SequenceOrder.SEQUENCEORDER[studentAcademicYear.Value],
                Students = new List<ReportPdFDetailViewModel>()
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

            foreach (var student in students)
            {
                model.Students.Add(new ReportPdFDetailViewModel
                {
                    Code = student.User.UserName,
                    Name = student.User.FullName,
                    Document = student.User.Document,
                    Career = student.Career.Name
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

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/EnrolledStudent/Pdf/ReportEnrolledPdf.cshtml", model);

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

            return File(fileByte, "application/pdf", "Reporte Matriculados.pdf");
        }
        /// <summary>
        /// Genera el reporte de estudiantes matriculados con los campos del siries en formato Excel
        /// </summary>
        /// <param name="term">Id del periodo académico</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="year">Ciclo académico del estudiante</param>
        /// <returns>Documento Excel</returns>
        [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
        [HttpGet("reporte-siries")]
        public async Task<IActionResult> DownloadSiriesExcelReport(Guid term, Guid faculty, Guid career, Guid? campus, int? year)
        {
            var students = await _studentService.GetStudentsExcelSiriesReport(User, term, faculty, career, campus, year);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Número");
            dt.Columns.Add("Validación");
            dt.Columns.Add("Código");
            dt.Columns.Add("Tipo de Documento");
            dt.Columns.Add("Número de Documento");
            dt.Columns.Add("Apellido Paterno");
            dt.Columns.Add("Apellido Materno");
            dt.Columns.Add("Nombres");
            dt.Columns.Add("Género");
            dt.Columns.Add("Fecha de Nacimiento");

            dt.Columns.Add("Departamento");
            dt.Columns.Add("Provincia");
            dt.Columns.Add("Distrito");
            dt.Columns.Add("Dirección");

            dt.Columns.Add("¿Discapit.?");
            dt.Columns.Add("Tipo de Discapacidad");

            dt.Columns.Add("Periodo de Matrícula");
            dt.Columns.Add("Local");
            dt.Columns.Add("Facultad");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Programa Académico");
            dt.Columns.Add("Escala de Pago");
            dt.Columns.Add("Ciclo");
            dt.Columns.Add("Nota Promedio Ponderado");
            dt.Columns.Add("Nota Promedio Acumulado");
            dt.Columns.Add("Periodo de Ingreso");
            dt.Columns.Add("Primer Periodo Matrícula");
            dt.Columns.Add("Movilidad");
            dt.Columns.Add("Identidad Étnica");
            dt.Columns.Add("Correo Institucional");
            dt.Columns.Add("Correo Personal");
            dt.Columns.Add("Teléfono");
            dt.Columns.Add("Celular");
            dt.Columns.Add("Modalidad de Estudios");
            dt.Columns.Add("Nro de Créditos Acumulados");
            dt.Columns.Add("Fecha Matrícula");

            var count = 1;
            foreach (var item in students)
            {
                dt.Rows.Add(count, "", item.UserName, item.DocumentType, item.Document, item.PaternalSurname, item.MaternalSurname, item.Name, item.Sex, item.BirthDate, item.Department, item.Province, item.District, item.Address, item.HasDisability, "", item.EnrolledTerm, item.Campus, item.Faculty, item.Career, item.AcademicProgram, "", item.AcademicYear, item.AverageGrade, item.AverageGradeCumulative, item.AdmissionTerm, item.FirstTerm, "NO", "NO CUENTA CON INFORMACIÓN", item.InstitutionalEmail, item.PersonalEmail, item.Phone, item.Cellphone, "A distancia", item.TotalCredits, item.EnrollmentDate);
                count++;
            }

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Reporte Siries Matriculados.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Estudiantes Matriculados", null, 36);
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Genera el reporte de estudiantes matriculados con los campos requeridos por la Sunedu en formato Excel
        /// </summary>
        /// <param name="term">Id del periodo</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="year">Ciclo académico del estudiante</param>
        /// <returns>Documento Excel</returns>
        [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
        [HttpGet("reporte-sunedu")]
        public async Task<IActionResult> DownloadSuneduExcelReport(Guid term, Guid faculty, Guid career, Guid? campus, int? year)
        {
            var termData = await _termService.Get(term);
            var students = await _studentService.GetStudentsSuneduReport(User, term, faculty, career, campus, year);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("CODIGO_LOCAL");
            dt.Columns.Add("PERIODO_LECTIVO");
            dt.Columns.Add("TIPO_PERIODO");
            dt.Columns.Add("PERIODO_ACADEMICO");
            dt.Columns.Add("CODIGO_FACULTAD_UNIDAD");
            dt.Columns.Add("CODIGO_PROGRAMA");
            dt.Columns.Add("CAMBIO_PROGRAMA");
            dt.Columns.Add("CODIGO_PROGRAMA_ANTERIOR");
            dt.Columns.Add("FECHA_CAMBIO_PROGRAMA");
            dt.Columns.Add("TIPO_DOCUMENTO");
            dt.Columns.Add("NRO_DOCUMENTO");
            dt.Columns.Add("CODIGO_ESTUDIANTE");
            dt.Columns.Add("CICLO_ACADEMICO");
            dt.Columns.Add("MODALIDAD_ESTUDIO");
            dt.Columns.Add("FECHA DE MATRÍCULA");
            dt.Columns.Add("CODIGO_ESCALA_PAGO");
            dt.Columns.Add("PORCENTAJE_DESCUENTO");
            dt.Columns.Add("TIENE_BECA");
            dt.Columns.Add("TIPO_BECA");
            dt.Columns.Add("OTRA_BECA");
            dt.Columns.Add("PORCENTAJE_CUBIERTO");

            var count = 1;
            foreach (var item in students)
            {
                dt.Rows.Add(item.CampusCode, 1, 1, item.Term, item.FacultyCode, item.AcademicProgramCode, 0, "", "", item.DocumentType, item.Document, item.UserName, item.AcademicYear, 3, item.EnrollmentDate, "", "", 0, "", "", "");
                count++;
            }

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"MATRICULADOS SUNEDU.xlsx";
            if (termData != null) fileName = $"MATRICULADOS {termData.Name} SUNEDU.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                //ws.AddHeaderToWorkSheet("Listado de Estudiantes Matriculados", img, 5);
                ws.AddHeaderToWorkSheet("Listado de Estudiantes Matriculados", null, 21);
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Genera el reporte CSV de matriculados en el periodo académico según los filtros del usuario
        /// </summary>
        /// <param name="term">Id del periodo</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="year">Ciclo académico</param>
        /// <param name="type">Estaddo del estudiante</param>
        /// <returns>Documento CSV</returns>
        [HttpGet("reporte-csv")]
        public async Task<IActionResult> DownloadCsvReport(Guid term, Guid faculty, Guid career, Guid? campus, int? year, int? type)
        {
            var userId = _userManager.GetUserId(User);
            var students = await _studentService.GetEnrolledStudentsExcelReport(User, userId, term, faculty, career, year, type, null, campus);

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
            dt.Columns.Add("Plan");
            dt.Columns.Add("Ciclo");
            dt.Columns.Add("Créditos");
            dt.Columns.Add("Sexo");
            dt.Columns.Add("Edad");
            dt.Columns.Add("Departamento");
            dt.Columns.Add("Provincia");
            dt.Columns.Add("Distrito");

            foreach (var item in students.OrderBy(x => x.Career).ThenBy(x => x.Name).ToList())
                dt.Rows.Add(item.Code, item.Document, item.Name, item.Faculty, item.Career, item.AcademicProgram, item.Curriculum, item.AcademicYear, item.Credits, item.Sex, item.Age, item.Department, item.Province, item.District);

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Reporte Matriculados.csv";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                //ws.AddHeaderToWorkSheet("Listado de Estudiantes Matriculados", null, 14);

                var lastCellAddress = ws.RangeUsed().LastCell().Address;

                var test = ws.Rows(1, lastCellAddress.RowNumber)
                    .Select(r => string.Join(",", r.Cells(1, lastCellAddress.ColumnNumber)
                            .Select(cell =>
                            {
                                var cellValue = cell.GetValue<string>();
                                return cellValue.Contains(",") ? $"\"{cellValue}\"" : cellValue;
                            })));

                var sb = new StringBuilder();
                foreach (var line in test)
                    sb.AppendLine(line);

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                return File(Encoding.UTF8.GetBytes(sb.ToString()), "text/csv", fileName);
            }
        }


        /// <summary>
        /// Retorna la vista del reporte de mención de estudiantes
        /// </summary>
        /// <returns>Vista del reporte de mención</returns>
        [HttpGet("mencion")]
        public IActionResult MentionReport() => View();
        /// <summary>
        /// Genera el reporte de estudiantes por mención del periodo académico y escuela seleccionados por el usuario en formato PDF
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("mencion/download")]
        public async Task<IActionResult> MentionReportPDF(Guid? termId, Guid? facultyId, Guid? careerId)
        {
            if (termId == null || facultyId == null || careerId == null)
                return BadRequest("Debe seleccionar todas las opciones para generar un reporte");

            var model = await _academicProgramService.GetAcademicProgramsReportData(termId.Value, facultyId.Value, careerId.Value);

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
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 15, Left = 10, Right = 10 }
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/ReportEnrollment/MentionReport.cshtml", model);
            var cssPtah = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/admin/reportenrollment/generalReport.css");

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = cssPtah },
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

            return File(fileByte, "application/pdf", "Reporte.pdf");
        }
        /// <summary>
        /// Retorna la vista del reporte detallado de estudiantes matriculados por escuela profesional
        /// </summary>
        /// <returns>Vista del reporte detallado de matriculados</returns>
        [HttpGet("detallado")]
        public IActionResult DetailedReport()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de escuelas profesionales y el total de estudiantes matriculados en el periodo
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns>Lista de escuelas</returns>
        [HttpGet("detallado/get")]
        public async Task<IActionResult> GetDetailedReport(Guid termId)
        {
            var result = await _careerService.GetDetailReport(termId, User);
            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte PDF de estudiantes matriculados de la escuela profesional con la lista de cursos matriculados por cadda uno
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("detallado/pdf/{termId}/{careerId}")]
        public async Task<IActionResult> DetailedReportPdf(Guid termId, Guid careerId)
        {
            var term = await _termService.Get(termId);

            var modelT = await _careerService.GetList(careerId);

            var model = modelT
                .Select(x => new DetailedReportPdfViewModel
                {
                    Code = x.Code,
                    Career = x.Name
                }).FirstOrDefault();

            model.Term = term.Name;

            var studentSectionsT = await _studentSectionService.GetByCareerIdAndTermId(careerId, termId);
            var studentSections = studentSectionsT
                .Select(x => new StudentSectionViewModel
                {
                    UserName = x.Student.User.UserName,
                    FullName = x.Student.User.FullName,
                    AcademicYear = x.Student.CurrentAcademicYear.ToString().PadLeft(2, '0'),
                    AcademicYearInt = x.Student.CurrentAcademicYear,
                    Year = x.Student.CurrentAcademicYear / 2,

                    Code = x.Section.CourseTerm.Course.Code,
                    Course = x.Section.CourseTerm.Course.Name,
                    Section = x.Section.Code,
                    Credits = x.Section.CourseTerm.Course.Credits
                })
                .ToList();

            var students = studentSections
                .GroupBy(x => new { x.UserName, x.FullName, x.AcademicYear, x.AcademicYearInt })
                .Select(x => new StudentViewModel
                {
                    UserName = x.Key.UserName,
                    FullName = x.Key.FullName,
                    AcademicYear = x.Key.AcademicYear,
                    Year = x.Key.AcademicYearInt <= 0 ? 1 : (int)Math.Round(x.Key.AcademicYearInt / 2.0M, MidpointRounding.AwayFromZero),
                    Sections = x
                        .Select(y => new StudentSectionViewModel
                        {
                            Code = y.Code,
                            Course = y.Course,
                            Section = y.Section,
                            Credits = y.Credits
                        }).OrderBy(y => y.Code).ToList()
                })
                .OrderBy(x => x.AcademicYear)
                .ThenBy(x => x.FullName)
                .ToList();

            model.Students = students;
            model.StudentSections = studentSections;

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
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 8, Left = 5, Right = 5 },
                DocumentTitle = $"Reporte Estudiantes Matriculados"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/EnrolledStudent/Pdf/DetailedReportPdf.cshtml", model);
            //var rightfooter = "Página [page]";

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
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
            var filename = $"{globalSettings.DocumentTitle}.pdf";

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf", filename);
        }

        [HttpGet("detallado/excel/{termId}/{careerId}")]
        public async Task<IActionResult> DetailedReportExcel(Guid termId, Guid careerId)
        {
            var term = await _termService.Get(termId);
            var career = await _careerService.Get(careerId);

            var data = await _studentSectionService.GetByCareerIdAndTermId(careerId, termId);
            var studentSections = data
                .Select(x => new StudentSectionViewModel
                {
                    UserName = x.Student.User.UserName,
                    FullName = x.Student.User.FullName,
                    AcademicYear = x.Student.CurrentAcademicYear.ToString().PadLeft(2, '0'),
                    AcademicYearInt = x.Student.CurrentAcademicYear,
                    Year = x.Student.CurrentAcademicYear / 2,

                    Code = x.Section.CourseTerm.Course.Code,
                    Course = x.Section.CourseTerm.Course.Name,
                    Section = x.Section.Code,
                    Credits = x.Section.CourseTerm.Course.Credits
                })
                .ToList();

            var students = studentSections
                .GroupBy(x => new { x.UserName, x.FullName, x.AcademicYear, x.AcademicYearInt })
                .Select(x => new StudentViewModel
                {
                    UserName = x.Key.UserName,
                    FullName = x.Key.FullName,
                    AcademicYear = x.Key.AcademicYear,
                    Year = x.Key.AcademicYearInt <= 0 ? 1 : (int)Math.Round(x.Key.AcademicYearInt / 2.0M, MidpointRounding.AwayFromZero),
                    Sections = x
                        .Select(y => new StudentSectionViewModel
                        {
                            Code = y.Code,
                            Course = y.Course,
                            Section = y.Section,
                            Credits = y.Credits
                        }).OrderBy(y => y.Code).ToList()
                })
                .OrderBy(x => x.AcademicYear)
                .ThenBy(x => x.FullName)
                .ToList();

            using (var wb = new XLWorkbook())
            {
                var ws = wb.AddWorksheet("Reporte Matriculados");

                ws.Cell(2, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                ws.Cell(2, 1).Style.Font.FontSize = 12;
                ws.Cell(2, 1).Style.Font.Bold = true;
                ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Range($"A2:H2").Merge();

                ws.Cell(3, 1).Value = $"REPORTE DE ESTUDIANTES MATRICULADOS {term.Name}";
                ws.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Range($"A3:H3").Merge();

                ws.Cell(6, 1).Value = "Código";
                ws.Cell(6, 1).Style.Font.FontSize = 11;
                ws.Cell(6, 1).Style.Font.Bold = true;
                ws.Cell(6, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 1).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 2).Value = "Apellidos y Nombres";
                ws.Cell(6, 2).Style.Font.FontSize = 11;
                ws.Cell(6, 2).Style.Font.Bold = true;
                ws.Cell(6, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 2).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 3).Value = "Año";
                ws.Cell(6, 3).Style.Font.FontSize = 11;
                ws.Cell(6, 3).Style.Font.Bold = true;
                ws.Cell(6, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 3).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 3).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 4).Value = "Ciclo";
                ws.Cell(6, 4).Style.Font.FontSize = 11;
                ws.Cell(6, 4).Style.Font.Bold = true;
                ws.Cell(6, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 4).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 4).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 5).Value = "Curso";
                ws.Cell(6, 5).Style.Font.FontSize = 11;
                ws.Cell(6, 5).Style.Font.Bold = true;
                ws.Cell(6, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 5).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 5).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 6).Value = "Sec";
                ws.Cell(6, 6).Style.Font.FontSize = 11;
                ws.Cell(6, 6).Style.Font.Bold = true;
                ws.Cell(6, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 6).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 6).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 6).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 7).Value = "Nombre del Curso";
                ws.Cell(6, 7).Style.Font.FontSize = 11;
                ws.Cell(6, 7).Style.Font.Bold = true;
                ws.Cell(6, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 7).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 7).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 7).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 8).Value = "Cred.";
                ws.Cell(6, 8).Style.Font.FontSize = 11;
                ws.Cell(6, 8).Style.Font.Bold = true;
                ws.Cell(6, 8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 8).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 8).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 8).Style.Border.OutsideBorderColor = XLColor.Black;

                var index = 7;

                foreach (var item in students)
                {
                    ws.Cell(index, 1).Value = item.UserName;
                    ws.Cell(index, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Cell(index, 2).Value = item.FullName;

                    ws.Cell(index, 3).Value = item.Year;
                    ws.Cell(index, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Cell(index, 4).Value = item.AcademicYear;
                    ws.Cell(index, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    foreach (var section in item.Sections)
                    {
                        ws.Cell(index, 5).Value = section.Code;
                        ws.Cell(index, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell(index, 6).Value = section.Section;
                        ws.Cell(index, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        ws.Cell(index, 7).Value = section.Course;

                        ws.Cell(index, 8).Value = section.Credits;
                        ws.Cell(index, 8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                        index++;
                    }

                    ws.Cell(index, 7).Value = "Total Créditos";
                    ws.Cell(index, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

                    ws.Cell(index, 8).Value = item.Sections.Sum(x => x.Credits);
                    ws.Cell(index, 8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    index++;
                }

                ws.Columns().AdjustToContents();
                ws.Rows().AdjustToContents();

                var fileName = $"REPORTE ESTUDIANTES {career.Code} - {term.Name} - .xlsx";

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);

                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Retorna la vista de matriculados en el último periodo finalizado
        /// </summary>
        /// <returns>Vista de matriculado último periodo</returns>
        [HttpGet("ultimo-periodo")]
        public IActionResult EnrolledLastTerm() => View();
        /// <summary>
        /// Retorna la lista de estudiantes matriculados en el último periodo según los filtros del usuario
        /// </summary>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="searchValue">Término a filtrar en nombres</param>
        /// <returns>Lista de estudiantes</returns>
        [HttpGet("ultimo-periodo-get")]
        public async Task<IActionResult> ReportEnrolledStudentLastTerm(Guid facultyId, Guid careerId, string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetEnrolledStudentLastTermDatatable(parameters, facultyId, careerId, searchValue);
            return Ok(result);
        }
        /// <summary>
        /// Vista del reporte de estudiantes con créditos ampliados en sus matrículas
        /// </summary>
        /// <returns>Vista de estudiantes con créditos ampliados</returns>
        [HttpGet("creditos-ampliados")]
        public IActionResult ExtraCredits()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de estudiantes con créditos ampliados en un periodo académico según los filtros del usuario
        /// </summary>
        /// <param name="term">Id del periodo</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="year">Ciclo académico</param>
        /// <param name="type">Estado del estudiante</param>
        /// <param name="cycle">Ciclo del estudiante</param>
        /// <returns>Lista de estudiantes</returns>
        [HttpGet("creditos-ampliados/alumnos/get")]
        public async Task<IActionResult> GetExtraCreditStudents(Guid term, Guid faculty, Guid career, int year, int? type, int? cycle)
        {
            if (term == Guid.Empty)
            {
                term = (await GetActiveTermId()).Value;
            }
            var userId = _userManager.GetUserId(User);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetStudentDatatableEnrolledExtraCreditStudent(sentParameters, User, userId, term, faculty, career, year, type, null, cycle);

            return Ok(result);
        }
        /// <summary>
        /// Retorna la vista del reporte de alumnos matriculados por curso
        /// </summary>
        /// <returns>Vista del reporte de matriculados por curso</returns>
        [HttpGet("curso")]
        public IActionResult CourseReport()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de cursos con alumnos matriculados y según los filtros ingresados por el usuario
        /// </summary>
        /// <param name="termId">Periodo académico</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="academicProgramId">Id del programa académico</param>
        /// <param name="curriculumId">Id del plan de estudios</param>
        /// <param name="searchValue">Término a filtrar en cursos</param>
        /// <param name="academicYear">Ciclo académico del curso</param>
        /// <returns>Objeto con la lista de cursos</returns>
        [HttpGet("curso/datatable")]
        public async Task<IActionResult> CourseDatatable(Guid termId, Guid? facultyId, Guid? careerId, Guid? academicProgramId, Guid? curriculumId, string searchValue, byte? academicYear)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentSectionService.GetEnrolledCoursesByTermDatatable(sentParameters, termId, facultyId, careerId, academicProgramId, curriculumId, searchValue, User, academicYear);
            return Ok(result);
        }

        [HttpGet("curso/reporte-excel")]
        public async Task<IActionResult> CourseReportExcel(Guid termId, Guid? facultyId, Guid? careerId, Guid? academicProgramId, Guid? curriculumId, string searchValue, byte? academicYear)
        {
            var data = await _studentSectionService.GetEnrolledCoursesByTermData(termId, facultyId, careerId, academicProgramId, curriculumId, searchValue, User, academicYear);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Ciclo");
            dt.Columns.Add("Código");
            dt.Columns.Add("Curso");
            dt.Columns.Add("Área");
            dt.Columns.Add("Facultad");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Programa Académico");
            dt.Columns.Add("N° Estudiantes");

            foreach (var item in data.OrderBy(x => x.AcademicYear).ThenBy(x => x.Course).ToList())
                dt.Rows.Add(item.AcademicYear, item.Code, item.Course, item.Area, item.Faculty, item.Career, item.AcademicProgram, item.Students);

            dt.AcceptChanges();

            var fileName = $"Reporte Cursos con Estudiantes Matriculados.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Estudiantes Matriculados", null, 7);

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Retorna la vista detalle del alumnos matriculados en un curso específico
        /// </summary>
        /// <param name="courseId">Id del curso por periodo académico</param>
        /// <returns>Vista del detalle de matriculados en un curso</returns>
        [HttpGet("curso/{courseId}/matriculados")]
        public async Task<IActionResult> CourseEnrolledReport(Guid courseId)
        {
            var course = await _courseTermService.GetCourseTermWithTermAndSections(courseId);
            var model = new SectionViewModel
            {
                Faculty = course.Course.Career.Faculty.Name,
                Career = course.Course.Career.Name,
                Course = $"{course.Course.Name}",
                Modality = course.Term.IsSummer ? "Nivelacion" : course.Term.Name,
                Section = course.Course.Code,
                Credits = course.Course.Credits.ToString(),
                Semester = ""
            };
            ViewBag.CourseId = courseId;
            return View(model);
        }
        /// <summary>
        /// Retorna la lista de estudiantes matriculados en un curso con la información de la sección correspondiente
        /// </summary>
        /// <param name="courseId">Id del curso por periodo académico</param>
        /// <param name="searchValue">Término a filtrar en los estudiantes</param>
        /// <returns>Lista de estudiantes del curso</returns>
        [HttpGet("curso/{courseId}/matriculados/datatable")]
        public async Task<IActionResult> CourseEnrolledReportDatatable(Guid courseId, string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentSectionService.GetEnrolledStudentsByCourseDatatable(sentParameters, courseId, searchValue);
            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte de alumnos matriculados en el curso seleccionado en formato PDF
        /// </summary>
        /// <param name="courseId">Id del curso por periodo académico</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("curso/{courseId}/matriculados/pdf")]
        public async Task<IActionResult> CourseEnrolledReportPDF(Guid courseId)
        {
            var course = await _courseTermService.GetCourseTermWithTermAndSections(courseId);
            var academicYearCourses = await _academicYearCourseService.GetAllAcademicYearCoursesByCourseId(course.CourseId);

            var SectionDetail = new SectionViewModel
            {
                Faculty = course.Course.Career.Faculty.Name,
                Career = course.Course.Career.Name,
                Course = $"{course.Course.Name}",
                Modality = course.Term.IsSummer ? "Nivelacion" : course.Term.Name,
                Section = course.Course.Code,
                Credits = course.Course.Credits.ToString(),
                Semester = string.Join(", ", academicYearCourses.Select(x => (ConstantHelpers.ACADEMIC_YEAR.TEXT.ContainsKey(x.AcademicYear) ? ConstantHelpers.ACADEMIC_YEAR.TEXT[x.AcademicYear].ToUpper() : "Sin Asignar"))),
                Term = course.Term.Name ?? "",
                Teachers = new List<string>()
            };

            var students = await _studentSectionService.GetEnrolledStudentsByCourse(courseId);

            var enrolledStudents = students
                .Select(x => new EnrolledStudentViewModel
                {
                    UserName = x.Student.User.UserName,
                    FullName = x.Status == ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN ? $"{x.Student.User.FullName} (RET.)" : x.Student.User.FullName,
                    Modality = x.Section.IsDirectedCourse ? "DIRIGIDO" :
                        ConstantHelpers.Student.COURSE_ATTEMPTS.NAMES.ContainsKey(x.Try) ? ConstantHelpers.Student.COURSE_ATTEMPTS.NAMES[x.Try] : "REGULAR"
                }).OrderBy(x => x.FullName).ToList();

            var model = new SectionEnrolledReportPDFViewModel
            {
                SectionDetail = SectionDetail,
                Type = 2, //curso
                EnrolledStudents = enrolledStudents,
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
                DocumentTitle = $"REPORTE DE MATRICULADOS POR SECCIÓN"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/EnrolledStudent/Pdf/SectionEnrolledReportPDF.cshtml", model);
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
            return File(fileByte, "application/pdf");
        }
        /// <summary>
        /// Genera el reporte de alumnos matriculados en el curso seleccionado en formato Excel
        /// </summary>
        /// <param name="courseId">Id del curso por periodo académico</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("curso/{courseId}/matriculados/excel")]
        public async Task<IActionResult> CourseEnrolledReportExcel(Guid courseId)
        {
            var studentSections = await _studentSectionService.GetEnrolledStudentsByCourse(courseId);

            var enrolledStudents = studentSections
                .Select(x => new EnrolledStudentViewModel
                {
                    UserName = x.Student.User.UserName,
                    FullName = x.Status == ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN ? $"{x.Student.User.FullName} (RET.)" : $"{x.Student.User.FullName}",
                    Modality = x.Section.IsDirectedCourse ? "DIRIGIDO" :
                        ConstantHelpers.Student.COURSE_ATTEMPTS.NAMES.ContainsKey(x.Try) ? ConstantHelpers.Student.COURSE_ATTEMPTS.NAMES[x.Try] : "REGULAR"
                }).OrderBy(x => x.FullName).ToList();

            var dt = new DataTable
            {
                TableName = "REPORTE"
            };

            dt.Columns.Add("#");
            dt.Columns.Add("Código");
            dt.Columns.Add("Estudiante");
            dt.Columns.Add("Modalidad");

            var count = 1;
            foreach (var student in enrolledStudents)
            {
                dt.Rows.Add(
                    count,
                    student.UserName,
                    student.FullName,
                    student.Modality);
                count++;
            }

            dt.AcceptChanges();

            var fileName = $"REPORTE DE MATRICULADOS POR SECCIÓN.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                //ws.AddHeaderToWorkSheet("REPORTE DE MATRICULADOS POR SECCIÓN", model.Image);
                ws.AddHeaderToWorkSheet("REPORTE DE MATRICULADOS POR SECCIÓN", null);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Genera la ficha de matrícula del estudiante en formato PDF
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte/{studentId}")]
        [HttpGet("reporte/{studentId}/{termId}")]
        public async Task<IActionResult> EnrollmentReport(Guid studentId, Guid termId)
        {
            var urlAbsolute = Url.GenerateLink(nameof(Admin.Controllers.EnrollmentController.DetailStudentCourses), "Enrollment", Request.Scheme, new { studentId, area = "Admin" });
            var template = await _studentSectionService.GetEnrollmentReportTemplate(studentId, termId, qrUrl: urlAbsolute, includeExtraordinaryEvaluations: true);

            template.Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + GeneralHelpers.GetTheme() + "/logo-report.png");

            var orientation = DinkToPdf.Orientation.Portrait;
            if (ConstantHelpers.GENERAL.Institution.Value == ConstantHelpers.Institution.UNJBG)
                orientation = DinkToPdf.Orientation.Portrait;

            var margin = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 15, Right = 15 };
            if (ConstantHelpers.GENERAL.Institution.Value == ConstantHelpers.Institution.UNJBG)
                margin = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = orientation,
                PaperSize = DinkToPdf.PaperKind.Letter,
                Margins = margin,
                DPI = 300,
            };

            var objectSettings = new DinkToPdf.ObjectSettings();

            if (ConstantHelpers.GENERAL.Institution.Value == ConstantHelpers.Institution.UNJBG)
            {
                template.PrintingDate = DateTime.UtcNow.ToDefaultTimeZone().ToString("dddd, dd MMMM yyyy", new CultureInfo("es-PE"));
                var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Pdf/EnrollmentReportUNJBG.cshtml", template);

                objectSettings = new DinkToPdf.ObjectSettings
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
            }
            else
            {
                var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Pdf/EnrollmentReport.cshtml", template);
                var cssPtah = Path.Combine(_hostingEnvironment.WebRootPath, @"css/pages/pdf/enrollmentreport.css");

                objectSettings = new DinkToPdf.ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = cssPtah }
                };
            }

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);

            //HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            //return File(fileByte, "application/pdf", $"{template.StudentCode} - Ficha Matricula {template.Semester}.pdf");
            return File(fileByte, "application/pdf");
        }
        /// <summary>
        /// Retorna la vista del reporte de estudiantes matriculados por lugar de origen
        /// </summary>
        /// <returns>Vista del reporte de matriculados por origen</returns>
        [HttpGet("por-origen")]
        public IActionResult ReportByOrigin()
            => View();

        /// <summary>
        /// Retorna la lista detallada de estudiantes con la información de su matricula y lugar de origen
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="deparment">Id del departamento</param>
        /// <param name="province">Id de la provincia</param>
        /// <param name="district">Id del distrito</param>
        /// <param name="careersId">Id de la escuela</param>
        /// <returns>Objeto con la lista de estudiantes</returns>
        [HttpGet("por-origen/get")]
        public async Task<IActionResult> GetReportByOrigin(Guid termId, Guid deparment, Guid province, Guid district, string careersId)
        {
            var sentParameter = _dataTablesService.GetSentParameters();
            var selectedcareers = JsonConvert.DeserializeObject<List<Guid>>(careersId);
            var result = await _studentService.GetOriginStudent(selectedcareers, sentParameter, termId, deparment, province, district);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de departamentos, provincias y distritos con la cantidad total de alumnos matriculados en cada uno
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="deparment">Id del departamento</param>
        /// <param name="province">Id de la provincia</param>
        /// <param name="district">Id del distrito</param>
        /// <param name="careersId">Id de la escuela</param>
        /// <returns>Objeto con la lista de de departamentos, provincias y distritos con el total de matriculados</returns>
        [HttpGet("por-origen/get-datable")]
        public async Task<IActionResult> GetReportByOriginDatatable(Guid termId, Guid deparment, Guid province, Guid district, string careersId)
        {
            var selectedcareers = JsonConvert.DeserializeObject<List<Guid>>(careersId);
            var result = await _studentService.GetOriginStudentDatatable(selectedcareers, termId, deparment, province, district, User);
            var model = result
                .Select(x => new ReportOriginDatatableViewModel
                {
                    DepartmentName = x.DepartmentName,
                    Provinces = x.Provinces.Select(y => new ProvinceOriginViewModel
                    {
                        ProvinceName = y.ProvinceName,
                        Districts = y.Districts.Select(z => new DistrictOriginViewModel
                        {
                            DistrictName = z.DistrictName,
                            Total = z.Total,
                            Students = z.Students.Select(q => new StudentReportOriginViewModel
                            {
                                Code = q.Code,
                                Name = q.Name,
                                Email = q.Email,
                                PhoneNumber = q.PhoneNumber,
                                Province = q.Province,
                                Department = q.Department,
                                Career = q.Career,
                                District = q.District
                            }).OrderBy(x => x.Name).ToList()
                        }).OrderBy(x => x.DistrictName).ToList()
                    }).OrderBy(x => x.ProvinceName).ToList()
                }).OrderBy(x => x.DepartmentName);

            return PartialView("/Areas/Report/Views/EnrolledStudent/Partials/ReportByOriginDatatable.cshtml", model);
        }

        /// <summary>
        /// Genera el reporte en formato Excel de los estudiantes con la información de su ubicación
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="deparment">Id del departamento</param>
        /// <param name="province">Id de la provincia</param>
        /// <param name="district">Id del distrito</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("por-origen/reporte-excel")]
        public async Task<IActionResult> GetReportByOriginUniquePdfExcel(Guid termId, Guid deparment, Guid province, Guid district, string careerId)
        {
            var userId = _userManager.GetUserId(User);
            var selectedcareers = JsonConvert.DeserializeObject<List<Guid>>(careerId);
            var data = await _studentService.GetOriginStudentReportUniqe(selectedcareers, termId, deparment, province, district);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Estudiante");
            dt.Columns.Add("Correo");
            dt.Columns.Add("Telefono");
            dt.Columns.Add("Departamento");
            dt.Columns.Add("Provincia");
            dt.Columns.Add("Distrito");

            foreach (var item in data)
                dt.Rows.Add(item.Code, item.Name, item.Email, item.PhoneNumber, item.Department, item.Province, item.District);

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
            var fileName = $"Reporte de Matriculados por Origen.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Estudiantes Matriculados", null);
                //ws.AddHeaderToWorkSheet("Listado de Estudiantes Matriculados", img);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Genera el reporte en formato PDF de los estudiantes con la información de su ubicación
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="deparment">Id del departamento</param>
        /// <param name="province">Id de la provincia</param>
        /// <param name="district">Id del distrito</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("por-origen/reporte-pdf")]
        public async Task<IActionResult> GetReportByOriginUniquePdf(Guid termId, Guid deparment, Guid province, Guid district, string careerId)
        {
            var term = await _termService.Get(termId);
            var department = await _departmentService.Get(deparment);
            var provinces = await _provinceService.Get(province);
            var districts = await _districtService.Get(district);
            var selectedcareers = JsonConvert.DeserializeObject<List<Guid>>(careerId);
            var listCareer = "";
            foreach (var item in selectedcareers)
            {
                var career = await _careerService.Get(item);
                listCareer = listCareer + career.Name + ", ";
            }
            var data = await _studentService.GetOriginStudentReportUniqe(selectedcareers, termId, deparment, province, district, User);

            var model = new ReportByOriginPdfViewModel
            {
                Department = department is null ? "-" : department.Name,
                Province = provinces is null ? "-" : provinces.Name,
                District = districts is null ? "-" : districts.Name,
                Career = listCareer,
                Term = term.Name,
                Students = new List<ReportByOriginPdFDetailViewModel>()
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

            foreach (var student in data)
            {
                model.Students.Add(new ReportByOriginPdFDetailViewModel
                {
                    Code = student.Code,
                    Name = student.Name,
                    Email = student.Email,
                    Phone = student.PhoneNumber,
                    Department = student.Department,
                    Province = student.Province,
                    District = student.District,
                });
            }

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE DE MATRICULADOS POR ORIGEN"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/EnrolledStudent/Pdf/OriginReportUniquePdf.cshtml", model);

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

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "Reporte_matriculados.pdf");
        }

        /// <summary>
        /// Reporte en formato PDF de los departamentos, provincias y distritos con el total de alumnos matriculados por cada uno
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="deparment">Id del departamento</param>
        /// <param name="province">Id de la provincia</param>
        /// <param name="district">Id del distrito</param>
        /// <param name="careerId">Id de la carrera</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("por-origen/reporte-pdf-datatable")]
        public async Task<IActionResult> GetReportByOriginUniqueDatatablePdf(Guid termId, Guid deparment, Guid province, Guid district, string careerId)
        {
            var term = await _termService.Get(termId);
            var department = await _departmentService.Get(deparment);
            var provinces = await _provinceService.Get(province);
            var districts = await _districtService.Get(district);
            var selectedcareers = JsonConvert.DeserializeObject<List<Guid>>(careerId);
            var listCareer = "";
            foreach (var item in selectedcareers)
            {
                var career = await _careerService.Get(item);
                if (selectedcareers.IndexOf(item) == selectedcareers.Count - 1)
                    listCareer = listCareer + career.Name;
                else
                    listCareer = listCareer + career.Name + ", ";
            }
            var data = await _studentService.GetOriginStudentDatatable(selectedcareers, termId, deparment, province, district, User);

            var model = new ReportByOriginPdfViewModel
            {
                Department = department is null ? "-" : department.Name,
                Province = provinces is null ? "-" : provinces.Name,
                District = districts is null ? "-" : districts.Name,
                Career = listCareer,
                Term = term.Name,
                Model = data
                .Select(x => new ReportOriginDatatableViewModel
                {
                    DepartmentName = x.DepartmentName,
                    Provinces = x.Provinces.Select(y => new ProvinceOriginViewModel
                    {
                        ProvinceName = y.ProvinceName,
                        Districts = y.Districts.Select(z => new DistrictOriginViewModel
                        {
                            DistrictName = z.DistrictName,
                            Total = z.Total,
                            Students = z.Students.Select(q => new StudentReportOriginViewModel
                            {
                                Code = q.Code,
                                Name = q.Name,
                                Email = q.Email,
                                PhoneNumber = q.PhoneNumber,
                                Province = q.Province,
                                Department = q.Department,
                                Career = q.Career,
                                District = q.District
                            }).OrderBy(x => x.Name).ToList()
                        }).OrderBy(x => x.DistrictName).ToList()
                    }).OrderBy(x => x.ProvinceName).ToList()
                }).OrderBy(x => x.DepartmentName)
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
                DocumentTitle = $"REPORTE DE MATRICULADOS POR ORIGEN"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/EnrolledStudent/Partials/OriginReportUniqueDatatablePdf.cshtml", model);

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

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "Reporte_matriculados.pdf");
        }
        /// <summary>
        /// Genera el reporte de matriculados por cada género en los diferentes distritos, provincias y departamentos
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("por-origen/pdf")]
        public async Task<IActionResult> GetReportByOriginPdf(Guid termId)
        {
            var data = await _studentService.GetOriginStudentReport(termId, User);

            var model = new ReportByOriginCareerViewModel
            {
                Data = data.OrderBy(x => x.Career).ToList()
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
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 15, Left = 10, Right = 10 }
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/EnrolledStudent/Pdf/OriginReportPDF.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8"/*, UserStyleSheet = cssPtah */},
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

            return File(fileByte, "application/pdf", "Reporte.pdf");
        }
        /// <summary>
        /// Retorna la vista inicial del reporte de alumnos matriculados por género
        /// </summary>
        /// <returns>Vista del reporte por género</returns>
        [HttpGet("por-genero")]
        public IActionResult ReportByStudentSex()
                => View();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="termId"></param>
        /// <returns></returns>
        [HttpGet("por-genero/pdf")]
        public async Task<IActionResult> GetReportBySexPdf(Guid termId)
        {
            var model = await _studentService.GetStudentSexReport(termId, User);

            //data.Details = data.Details.Where(x => x.CareerCode != "07" && x.CareerCode != "08").ToList();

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
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 15, Left = 10, Right = 10 }
            };

            //return View("/Areas/Report/Views/EnrolledStudent/Pdf/StudentSexReportPDF.cshtml", data);
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Report/Views/EnrolledStudent/Pdf/StudentSexReportPDF.cshtml", model);

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8"/*, UserStyleSheet = cssPtah */},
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

            return File(fileByte, "application/pdf", "Reporte matriculados por genero.pdf");
        }
        /// <summary>
        /// Vista del reporte de estudiantes matriculados en su segunda carrera
        /// </summary>
        /// <returns>Vista del reporte de matriculados en su segunda carrera</returns>
        [HttpGet("segunda-escuela")]
        public IActionResult SecondCareerReport()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de estudiantes matriculados en su segunda carrera según los filtros del usuario
        /// </summary>
        /// <param name="term">Id del periodo académico</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="cycle">Ciclo académico del estudiante</param>
        /// <returns>Objecto con la lista de estudiantes matriculados en su segunda carrera</returns>
        [HttpGet("segunda-escuela/alumnos/get")]
        public async Task<IActionResult> GetStudentsSecondCareer(Guid term, Guid faculty, Guid career, int? cycle)
        {
            if (term == Guid.Empty)
            {
                term = (await GetActiveTermId()).Value;
            }
            var userId = _userManager.GetUserId(User);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetStudentSecondCareerDatatable(sentParameters, User, userId, term, faculty, career, null, cycle);

            return Ok(result);
        }
        /// <summary>
        /// Retorna la vista del reporte de estudiantes matriculados en dos escuelas a la vez
        /// </summary>
        /// <returns>Vista del reporte de matriculados en dos escuelas</returns>
        [HttpGet("matriculados-dos-escuelas")]
        public IActionResult EnrolledMultipleCareersReport()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de estudiantes matriculados en dos escuelas a la vez en un periodo específico y según los filtros del usuario
        /// </summary>
        /// <param name="term">Id del periodo académico</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="cycle">Ciclo académico del estudiante</param>
        /// <param name="search">Término a filtrar en nombres</param>
        /// <returns>Objeto con la lista de estudiantes matriculados en dos escuelas</returns>
        [HttpGet("matriculados-dos-escuelas/alumnos/get")]
        public async Task<IActionResult> GetStudentsEnrolledMultipleCareers(Guid term, Guid faculty, Guid career, int? cycle, string search)
        {
            if (term == Guid.Empty) term = (await GetActiveTermId()).Value;

            var userId = _userManager.GetUserId(User);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetStudentsEnrolledMultipleCareersDatatable(sentParameters, User, userId, term, faculty, career, null, cycle, search);

            return Ok(result);
        }

        /// <summary>
        /// Retorna la lista de escuelas matriculadas por un estudiante en un periodo específico
        /// </summary>
        /// <param name="document">Documento de identidad del estudiante</param>
        /// <param name="term">Id del periodo académico</param>
        /// <returns>Lista de escuelas matriculadas</returns>
        [HttpGet("matriculados-dos-escuelas/{document}/carreras")]
        public async Task<IActionResult> GetStudentCareers(string document, Guid term)
        {
            var students = await _studentService.GetStudentsByDniAndTerm(document, term);

            var list = new List<StudentCareerViewModel>();
            foreach (var student in students)
            {
                var credits = await _studentSectionService.GetTotalCreditsByStudentAndTerm(student.Id, term);

                list.Add(new StudentCareerViewModel
                {
                    CareerNumber = student.CareerNumber,
                    Career = $"{student.Career.Code} - {student.Career.Name}",
                    UserName = student.User.UserName,
                    Credits = credits
                });
            }

            var result = list
                .OrderBy(x => x.CareerNumber)
                .Select(x => new
                {
                    number = x.CareerNumber,
                    code = x.UserName,
                    career = $"{x.Career}",
                    credits = x.Credits
                }).ToList();

            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte de estudiantes matriculados en dos escuelas en formato Excel. Brinda información básica del ciclo y creditos matriculados en cada una de ellas
        /// </summary>
        /// <param name="term">Id del periodo académico</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="cycle">Ciclo académico del estudiante</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("matriculados-dos-escuelas/reporte-excel")]
        public async Task<IActionResult> GetStudentsEnrolledMultipleCareersExcel(Guid term, Guid faculty, Guid career, int? cycle)
        {
            var userId = _userManager.GetUserId(User);
            var data = await _studentService.GetStudentsEnrolledMultipleCareersData(User, userId, term, faculty, career, null, cycle);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Documento");
            dt.Columns.Add("Estudiante");
            dt.Columns.Add("Matrículas");
            dt.Columns.Add("Cod. Matrícula 1");
            dt.Columns.Add("Escuela Profesional 1");
            dt.Columns.Add("Ciclo 1");
            dt.Columns.Add("Créditos 1");
            dt.Columns.Add("Cod. Matrícula 2");
            dt.Columns.Add("Escuela Profesional 2");
            dt.Columns.Add("Ciclo 2");
            dt.Columns.Add("Créditos 2");

            foreach (var item in data)
                dt.Rows.Add(item.Document, item.FullName, item.Quantity, item.Career1UserName, item.Career1Name, item.Career1AcademicYear, item.Career1Credits, item.Career2UserName, item.Career2Name, item.Career2AcademicYear, item.Career2Credits);

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
            var fileName = $"Reporte de Matriculados Dos Escuelas.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Estudiantes Matriculados", null, 11);
                //ws.AddHeaderToWorkSheet("Listado de Estudiantes Matriculados", img);

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Retorna la vista del reporte de estudiantes matriculados por rangos de edades
        /// </summary>
        /// <returns>Vista del reporte de matriculados por edad</returns>
        [HttpGet("por-edad")]
        public IActionResult ReportByAgeRange() => View();
        /// <summary>
        /// Retorna la lista de rangos de edades con los totales de alumnos matriculados
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Objeto con la lista de rangos de edades</returns>
        [HttpGet("por-edad/get")]
        public async Task<IActionResult> GetStudentsByAgeRange(Guid termId, Guid? careerId)
        {
            var ageRanges = new List<AgeRangeViewModel>
            {
                new AgeRangeViewModel { Age1 = 0, Age2 = 14, AgeRange = "Menores"},
                new AgeRangeViewModel { Age1 = 15, Age2 = 15, AgeRange = "15"},
                new AgeRangeViewModel { Age1 = 16, Age2 = 16, AgeRange = "16"},
                new AgeRangeViewModel { Age1 = 17, Age2 = 17, AgeRange = "17"},
                new AgeRangeViewModel { Age1 = 18, Age2 = 18, AgeRange = "18"},
                new AgeRangeViewModel { Age1 = 19, Age2 = 19, AgeRange = "19"},
                new AgeRangeViewModel { Age1 = 20, Age2 = 20, AgeRange = "20"},
                new AgeRangeViewModel { Age1 = 21, Age2 = 21, AgeRange = "21"},
                new AgeRangeViewModel { Age1 = 22, Age2 = 22, AgeRange = "22"},
                new AgeRangeViewModel { Age1 = 23, Age2 = 23, AgeRange = "23"},
                new AgeRangeViewModel { Age1 = 24, Age2 = 24, AgeRange = "24"},
                new AgeRangeViewModel { Age1 = 25, Age2 = 25, AgeRange = "25"},
                new AgeRangeViewModel { Age1 = 26, Age2 = 26, AgeRange = "26"},
                new AgeRangeViewModel { Age1 = 27, Age2 = 27, AgeRange = "27"},
                new AgeRangeViewModel { Age1 = 28, Age2 = 28, AgeRange = "28"},
                new AgeRangeViewModel { Age1 = 29, Age2 = 29, AgeRange = "29"},
                new AgeRangeViewModel { Age1 = 30, Age2 = 30, AgeRange = "30"},
                new AgeRangeViewModel { Age1 = 31, Age2 = 31, AgeRange = "31"},
                new AgeRangeViewModel { Age1 = 32, Age2 = 32, AgeRange = "32"},
                new AgeRangeViewModel { Age1 = 33, Age2 = 33, AgeRange = "33"},
                new AgeRangeViewModel { Age1 = 34, Age2 = 34, AgeRange = "34"},
                new AgeRangeViewModel { Age1 = 35, Age2 = 99, AgeRange = "Otros"},
            };

            var students = await _studentService.GetStudentsBirthData(termId, careerId, User);

            var studentsAge = students
                .Select(x =>
                x.Date > DateTime.UtcNow.AddYears(-(DateTime.UtcNow.Year - x.Year))
                ? DateTime.UtcNow.Year - x.Year - 1
                : DateTime.UtcNow.Year - x.Year)
                .ToList();

            foreach (var item in ageRanges)
            {
                item.Count = studentsAge.Count(x => item.Age1 <= x && x <= item.Age2);
            }

            var result = new
            {
                Chart = new
                {
                    Name = "Cant. Estudiantes",
                    Data = ageRanges
                    .Select(x => new object[] {
                        x.AgeRange,
                        x.Count
                    }).ToList()
                },

                Table = ageRanges
                    .Select(x => new
                    {
                        range = x.AgeRange,
                        count = x.Count
                    }).ToList()
            };

            return Ok(result);
        }
        /// <summary>
        /// Retorna la vista del reporte de estudiantes matriculados que no estudiaron el periodo pasado y se consideran reingresantes
        /// </summary>
        /// <returns>Vista del reporte de reingresantes</returns>
        [HttpGet("reingresantes")]
        public IActionResult ReEnrolledStudents()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de estudiantes reingresantes según los filtros del usuario
        /// </summary>
        /// <param name="term">Id del periodo académico</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de estudiantes reingresantes</returns>
        [HttpGet("reingresantes/get")]
        public async Task<IActionResult> GetReEnrolledStudents(Guid term, Guid? faculty, Guid? career, string search)
        {
            if (term == Guid.Empty) term = (await GetActiveTermId()).Value;

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetReEnrolledStudentsDatatable(sentParameters, term, faculty, career, User, search);

            return Ok(result);
        }
        /// <summary>
        /// Método privado usado para generar el código QR en base al texto enviado
        /// </summary>
        /// <param name="informationQR">Texto a convertir en código QR</param>
        /// <returns>Arreglo de bytes</returns>
        private byte[] GenerateQR(string informationQR)
        {
            var qr = $"{informationQR}";
            var qrGenerator = new QRCoder.QRCodeGenerator();
            var qrCodeData = qrGenerator.CreateQrCode(qr, QRCoder.QRCodeGenerator.ECCLevel.Q);
            var qrCode = new QRCoder.PngByteQRCode(qrCodeData);
            //var stream = new MemoryStream();
            //qrCode.GetGraphic(5).Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
            //return stream.ToArray();
            return qrCode.GetGraphic(5);
        }
        /// <summary>
        /// Retorna la vista del reporte del estado de pagos de matrícula de los estudiantes
        /// </summary>
        /// <returns>Vista del reporte de estados</returns>
        [HttpGet("estado-pagos")]
        public IActionResult PostPaymentEnrolledStudents()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de estudiantes con el estado de sus deudas de matrícula
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <param name="year">Ciclo del estudiante</param>
        /// <param name="search">Término a filtrar en nombres</param>
        /// <param name="status">Estado de los pagos</param>
        /// <returns>Objeto con la lista de estudiantes filtrada</returns>
        [HttpGet("estado-pagos/get")]
        public async Task<IActionResult> GetPostPaymentEnrolledStudents(Guid termId, Guid? facultyId, Guid? careerId, int? year, string search, int status)
        {
            if (termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null) term = await _termService.GetLastTerm();

                termId = term != null ? term.Id : Guid.Empty;
            }
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetPostPaymentEnrolledStudentDatatable(sentParameters, User, termId, facultyId, careerId, year, status, search);

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de deudas de matrícula de un estudiante
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="studentId">Id del estudiante</param>
        /// <returns>Lista de deudas de matrícula</returns>
        [HttpGet("estado-pagos/pagos/get")]
        public async Task<IActionResult> GetStudentPostPayments(Guid termId, Guid studentId)
        {
            if (termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null) term = await _termService.GetLastTerm();

                termId = term != null ? term.Id : Guid.Empty;
            }
            var student = await _studentService.Get(studentId);
            var payments = await _paymentService.GetAllByUser(student.UserId);

            var result = payments
                .Where(x => x.Type == ConstantHelpers.PAYMENT.TYPES.ENROLLMENT
                || x.Type == ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT)
                .Select(x => new
                {
                    description = x.Description,
                    status = x.PaymentDate.HasValue ? "Pagado" : "Por pagar",
                    total = x.Total
                }).ToList();
            return Ok(result);
        }

        [HttpGet("estado-pagos/reporte-excel")]
        public async Task<IActionResult> ExcelReport(Guid termId, Guid? facultyId, Guid? careerId, int? year, string search, int status)
        {
            var students = await _studentService.GetPostPaymentEnrolledStudentData(User, termId, facultyId, careerId, year, status, search);

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Código");
            dt.Columns.Add("Nombre completo");
            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("Plan");
            dt.Columns.Add("Ciclo");
            dt.Columns.Add("Créditos");
            dt.Columns.Add("Estado");

            foreach (var item in students.OrderBy(x => x.Career).ThenBy(x => x.Name).ToList())
                dt.Rows.Add(item.Code, item.Name, item.Career, item.Curriculum, item.AcademicYear, item.Credits, item.Paid ? "Pagado" : "Por pagar");

            dt.AcceptChanges();

            var fileName = $"Reporte de Estado Pagos.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Listado de Estudiantes Matrículados y Estado de Pago", null, 7);
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
