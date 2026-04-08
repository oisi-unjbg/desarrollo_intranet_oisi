using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.ReportEnrollmentViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.ENROLLMENT.Model;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using ClosedXML.Excel;
using DinkToPdf.Contracts;
using DocumentFormat.OpenXml.Drawing.Charts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," +
        ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_RECORD + "," +
        ConstantHelpers.ROLES.REPORT_QUERIES + "," +
        ConstantHelpers.ROLES.DEAN + "," +
        ConstantHelpers.ROLES.VICERRECTOR)]
    [Area("Admin")]
    [Route("admin/reporte_matriculados")]
    public class ReportEnrollmentController : BaseController
    {
        private IWebHostEnvironment _hostingEnvironment;
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly IStudentService _studentService;
        private readonly IAcademicSummariesService _academicSummariesService;
        private readonly ICareerService _careerService;
        private readonly IFacultyService _facultyService;
        private readonly IDeanFacultyService _deanFacultyService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public ReportEnrollmentController(
            UserManager<ApplicationUser> userManager,
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            IWebHostEnvironment environment,
            IConfigurationService configurationService,
            IDataTablesService dataTablesService,
            IStudentSectionService studentSectionService,
            IAcademicSummariesService academicSummariesService,
            ITermService termService,
            ICareerService careerService,
            IStudentService studentService,
            IFacultyService facultyService,
            IApplicationTermService applicationTermService,
            IDeanFacultyService deanFacultyService,
            IOptions<CloudStorageCredentials> storageCredentials

        ) : base(userManager, termService, dataTablesService, applicationTermService, configurationService)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
            _studentSectionService = studentSectionService;
            _academicSummariesService = academicSummariesService;
            _careerService = careerService;
            _studentService = studentService;
            _facultyService = facultyService;
            _deanFacultyService = deanFacultyService;
            _storageCredentials = storageCredentials;
        }
        /// <summary>
        /// Retorna el reporte de matriculados para el administrador
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de escuelas profesionales y el número de matriculados en un periodo específico
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="onlyWithStudents">Flag para mostrar solo escuelas con matriculados</param>
        /// <returns>Objeto con la lista de escuelas</returns>
        [HttpGet("getReport")]
        public async Task<IActionResult> GetReport(Guid? termId, Guid? campusId, bool onlyWithStudents = false)
        {
            var sentParameters = _dataTablesService.GetSentParameters();

            if (termId == null)
                termId = await GetActiveTermId();

            var result = await _careerService.GetEnrolledStudentsByCareer(sentParameters, User, termId, campusId, onlyWithStudents);

            return Ok(result);
        }

        /// <summary>
        /// Retorna el reporte en formato PDF de matriculados por cada escuela en un periodo académico
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns>Documento PDF</returns>
        [Route("reporteDetallado")]
        public async Task<IActionResult> DetailReport(Guid termId, Guid? campusId)
        {
            try
            {
                var term = await _termService.Get(termId);
                if (term == null) term = await _termService.GetActiveTerm();

                var model = new ReportViewModel();

                var query = _studentService.GetActiveStudents();

                var qryCareers = await _careerService.GetAllWithData();
                var qryFaculties = await _facultyService.GetAllWithCareers();

                if (User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_SECRETARY))
                {
                    var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                    if (!string.IsNullOrEmpty(userId))
                    {
                        qryCareers = qryCareers
                            .Where(x => x.AcademicCoordinatorId == userId || x.CareerDirectorId == userId || x.AcademicSecretaryId == userId);

                        qryFaculties = qryFaculties
                           .Where(x => x.Careers.Any(y => y.AcademicCoordinatorId == userId || y.CareerDirectorId == userId || y.AcademicSecretaryId == userId)).ToList();
                    }
                }
                if (User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.DEAN) || User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.DEAN_SECRETARY))
                {
                    var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    if (!string.IsNullOrEmpty(userId))
                    {
                        query = query.Where(x => x.Career.Faculty.DeanId == userId || x.Career.Faculty.SecretaryId == userId);
                        qryFaculties = qryFaculties
                            .Where(x => x.Careers.Any(y => y.Faculty.DeanId == userId)).ToList();
                    }
                }

                var careers = qryCareers.ToList();
                var faculties = qryFaculties.ToList();

                if (User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR))
                {
                    var careersHashset = careers.Select(x => x.Id).ToHashSet();
                    query = query.Where(x => careersHashset.Contains(x.CareerId));
                }

                //var students = await query
                //    .Where(x => x.StudentSections.Any(ss => ss.Section.CourseTerm.TermId == term.Id))
                //    .Select(x => x.CareerId)
                //    .ToListAsync();

                var students = await _studentService.GetFacultyStudentsEnrolled(term.Id);
                if (campusId.HasValue && campusId != Guid.Empty)
                    students = students.Where(x => x.CampusId == campusId).ToList();

                var facultiesModels = faculties
                            .Select(x => new FacultyViewModel
                            {
                                Faculty = x.Name,
                                Total = careers.Count(c => c.FacultyId == x.Id),
                                CareersViewModel = careers
                                .Where(c => c.FacultyId == x.Id)
                                .Select(y => new CareerViewModel
                                {
                                    Career = y.Name,
                                    Total = students.Where(s => s.Career.Id == y.Id).Count()
                                }).ToList()
                            }).ToList();

                var pages = facultiesModels.Count();

                pages += facultiesModels.Sum(x => x.CareersViewModel.Count);

                pages /= 13;

                var facultiesRes = pages % 13;
                if (pages == 0)
                {
                    pages++;
                }

                if (facultiesRes != 0)
                {
                    pages++;
                }

                var logoConfiguration = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_LOGO_PATH);
                var logoBase64 = "";

                if (!string.IsNullOrEmpty(logoConfiguration))
                {
                    using (var mem = new MemoryStream())
                    {
                        var storage = new CloudStorageService(_storageCredentials);
                        await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION, logoConfiguration);

                        Path.GetExtension(logoConfiguration);
                        logoBase64 = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(mem.ToArray()));
                    }
                }
                else
                    logoBase64 = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

                model = new ReportViewModel
                {
                    Faculties = facultiesModels,
                    Term = term.Name,
                    Pages = pages,
                    Date = DateTime.UtcNow.ToString("dd/MM/yyyy"),
                    Logo = logoBase64,
                    SubheaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUBHEADER_TEXT),
                    HeaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_HEADER_TEXT),
                    SuperiorText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUPERIOR_TEXT)
                };

                var globalSettings = new DinkToPdf.GlobalSettings
                {
                    ColorMode = DinkToPdf.ColorMode.Color,
                    Orientation = DinkToPdf.Orientation.Portrait,
                    PaperSize = DinkToPdf.PaperKind.A4,
                    Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 15, Left = 10, Right = 10 }
                };
                var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/ReportEnrollment/DetailReport.cshtml", model);
                var cssPtah = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/admin/reportenrollment/detailReport.css");

                var objectSettings = new DinkToPdf.ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = cssPtah },
                    FooterSettings = {
                        FontName = "Arial",
                        FontSize = 9,
                        Line = false,
                        Left = $"{DateTime.UtcNow.ToDefaultTimeZone():dd/MM/yyyy} {DateTime.UtcNow.ToDefaultTimeZone().ToLongTimeString()}",
                        Right ="Página [page]"
                    }
                };

                var pdf = new DinkToPdf.HtmlToPdfDocument()
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };
                var fileByte = _dinkConverter.Convert(pdf);

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                return File(fileByte, "application/pdf", $"Reporte Matriculados por Escuela {term.Name}.pdf");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        /// <summary>
        /// Retorna el reporte en formato PDF del total de matriculados por cada facultad 
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="onlyWithStudents">Flag de solo facultades con matriculados</param>
        /// <returns>Documento PDF</returns>
        [Route("reporteGeneral")]
        public async Task<IActionResult> GeneralReport(Guid termId, Guid? campusId, bool onlyWithStudents = false)
        {
            var term = await _termService.Get(termId);
            if (term == null) term = await _termService.GetActiveTerm();

            var faculties = await _facultyService.GetAll();

            if (User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) || User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_SECRETARY))
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (!string.IsNullOrEmpty(userId))
                {
                    var qryCareers = await _careerService.GetCareerByUserCoordinatorId(userId);

                    var careers = qryCareers.Select(x => x.Id).ToHashSet();
                    var facultiesFilter = qryCareers.Select(x => x.FacultyId).ToHashSet();
                    faculties = faculties.Where(x => facultiesFilter.Contains(x.Id)).ToList();
                }
            }
            if (User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.DEAN) || User.IsInRole(CORE.Helpers.ConstantHelpers.ROLES.DEAN_SECRETARY))
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!string.IsNullOrEmpty(userId))
                    faculties = faculties.Where(x => x.Careers.Any(y => y.Faculty.DeanId == userId || y.Faculty.SecretaryId == userId)).ToList();
            }

            var students = await _studentService.GetFacultyStudentsEnrolled(term.Id);
            if (campusId.HasValue && campusId != Guid.Empty)
                students = students.Where(x => x.CampusId == campusId).ToList();

            var facultiesModel = faculties
                .OrderBy(x => x.Code)
                .Select(x => new FacultyViewModel
                {
                    FacultyCode = x.Code,
                    Faculty = x.Name,
                    Total = students.Where(y => y.Career.Faculty.Id == x.Id).Count()
                }).ToList();

            if (onlyWithStudents)
                facultiesModel = facultiesModel.Where(x => x.Total > 0).ToList();

            var logoConfiguration = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_LOGO_PATH);
            var logoBase64 = "";

            if (!string.IsNullOrEmpty(logoConfiguration))
            {
                using (var mem = new MemoryStream())
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    await storage.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.GENERAL_INFORMATION, logoConfiguration);

                    Path.GetExtension(logoConfiguration);
                    logoBase64 = string.Format("data:image/png;base64,{0}", Convert.ToBase64String(mem.ToArray()));
                }
            }
            else
                logoBase64 = Path.Combine(_hostingEnvironment.WebRootPath, @"images/themes/" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");


            var model = new ReportViewModel
            {
                Faculties = facultiesModel,
                Term = term.Name,
                Date = DateTime.UtcNow.ToString("dd/MM/yyyy"),
                Logo = logoBase64,
                SubheaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUBHEADER_TEXT),
                HeaderText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_HEADER_TEXT),
                SuperiorText = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.DOCUMENT_SUPERIOR_TEXT)
            };

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 15, Left = 10, Right = 10 }
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/ReportEnrollment/GeneralReport.cshtml", model);
            //var cssPtah = Path.Combine(_hostingEnvironment.WebRootPath, @"css/areas/admin/reportenrollment/generalReport.css");

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8"/*, UserStyleSheet = cssPtah*/ },
                FooterSettings = {
                    FontName = "Arial",
                    FontSize = 9,
                    Line = false,
                    Left = $"{DateTime.UtcNow.ToDefaultTimeZone():dd/MM/yyyy} {DateTime.UtcNow.ToDefaultTimeZone().ToLongTimeString()}",
                    Right ="Página [page]"
                }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", $"Reporte Matriculados por Facultad {term.Name}.pdf");

        }
        /// <summary>
        /// Retorna la vista del reporte de estudiantes matriculados por plan de estudios
        /// </summary>
        /// <returns>Vista del reporte de matriculados por plan</returns>
        [HttpGet("plan-de-estudio")]
        public IActionResult EnrolledStudentsByCurriculum()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de planes de estudio y el total de matriculados
        /// </summary>
        /// <param name="curriculums">Lista de planes a mostrar</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Lista de planes</returns>
        [HttpGet("plan-de-estudio/get")]
        public async Task<IActionResult> GetEnrolledStudentsByCurriculum(string curriculums, Guid termId, Guid careerId)
        {
            var selectedCurriculums = JsonConvert.DeserializeObject<List<Guid>>(curriculums);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentSectionService.GetEnrolledStudentsByCurriculumDatatable(sentParameters, selectedCurriculums, careerId, termId);
            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte de matriculados por plan de estudio en formato PDF
        /// </summary>
        /// <param name="curriculums">Lista de planes de estudio a mostrar</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("plan-de-estudio/reporte-pdf")]
        public async Task<IActionResult> GetEnrolledStudentsByCurriculumPdf(string curriculums, Guid termId)
        {
            var selectedCurriculums = JsonConvert.DeserializeObject<List<Guid>>(curriculums);
            var data = await _studentSectionService.GetEnrolledStudentsByCurriculum(selectedCurriculums, termId);

            var model = new AcademicSummaryByCareerDetailViewModel();
            var auxterm = await _termService.Get(termId);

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


            model.Term = auxterm?.Name ?? "";
            model.Details = data
                .Select(x => new AcademicSummaryByCareerViewModel
                {
                    Career = x.Curriculum,
                    Semester1 = x.Semester1,
                    Semester2 = x.Semester2,
                    Semester3 = x.Semester3,
                    Semester4 = x.Semester4,
                    Semester5 = x.Semester5,
                    Semester6 = x.Semester6,
                    Semester7 = x.Semester7,
                    Semester8 = x.Semester8,
                    Semester9 = x.Semester9,
                    Semester10 = x.Semester10,
                    Semester11 = x.Semester11,
                    Semester12 = x.Semester12,
                    Semester13 = x.Semester13,
                    Semester14 = x.Semester14,
                    Semester15 = x.Semester15,
                }).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE DE MATRICULADOS POR PLAN DE ESTUDIOS"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/ReportEnrollment/Partials/EnrolledStudentsByCurriculumPdf.cshtml", model);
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
                        Right = "Pag: [page]/[toPage]"
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", $"Reporte Matriculados por Plan {model.Term}.pdf");
        }
        /// <summary>
        /// Retorna la vista del reporte de matriculados por ciclo académico en todas las escuelas
        /// </summary>
        /// <returns>Vista del reporte de matriculados por ciclo en el periodo</returns>
        [HttpGet("por-periodo-academico")]
        public IActionResult EnrolledStudentsByterm()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de escuelas profesionales y el número de matriculados por cada ciclo académico
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns>Lista de escuelas</returns>
        [HttpGet("getEnrolledByTerm")]
        public async Task<IActionResult> GetEnrolledStudentsByTerm(Guid termId)
        {
            var parameteres = _dataTablesService.GetSentParameters();
            var result = await _academicSummariesService.GetAcademicSummariesByTermIdDatatable(parameteres, termId, User);
            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte en Excel de las escuelas y el número de matriculados por cada ciclo académico
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns>Documento</returns>
        [HttpGet("getEnrolledByTermEXCEl")]
        public async Task<IActionResult> GetEnrolledStudentsByTermExcel(Guid termId)
        {
            var result = await _academicSummariesService.GetAcademicSummariesByTermIdData(termId);

            var model = new AcademicSummaryByCareerDetailViewModel();
            var auxterm = await _termService.Get(termId);
            model.Term = auxterm?.Name ?? "";
            model.Details = result.Select(x => new AcademicSummaryByCareerViewModel
            {
                Career = x.Career,
                Semester1 = x.AcademicYears[0].Quantity,
                Semester2 = x.AcademicYears[1].Quantity,
                Semester3 = x.AcademicYears[2].Quantity,
                Semester4 = x.AcademicYears[3].Quantity,
                Semester5 = x.AcademicYears[4].Quantity,
                Semester6 = x.AcademicYears[5].Quantity,
                Semester7 = x.AcademicYears[6].Quantity,
                Semester8 = x.AcademicYears[7].Quantity,
                Semester9 = x.AcademicYears[8].Quantity,
                Semester10 = x.AcademicYears[9].Quantity,
                Semester11 = x.AcademicYears[10].Quantity,
                Semester12 = x.AcademicYears[11].Quantity,
                Semester13 = x.AcademicYears[12].Quantity,
                Semester14 = x.AcademicYears[13].Quantity,
                Semester15 = x.AcademicYears[14].Quantity,
            }).ToList();

            var dt = new System.Data.DataTable
            {
                TableName = "Matriculados por Periodo"
            };

            dt.Columns.Add("Escuela Profesional");
            dt.Columns.Add("01");
            dt.Columns.Add("02");
            dt.Columns.Add("03");
            dt.Columns.Add("04");
            dt.Columns.Add("05");
            dt.Columns.Add("06");
            dt.Columns.Add("07");
            dt.Columns.Add("08");
            dt.Columns.Add("09");
            dt.Columns.Add("10");
            dt.Columns.Add("11");
            dt.Columns.Add("12");
            dt.Columns.Add("13");
            dt.Columns.Add("14");
            dt.Columns.Add("15");

            foreach (var item in model.Details)
            {
                dt.Rows.Add(item.Career, item.Semester1, item.Semester2, item.Semester3,
                    item.Semester4, item.Semester5, item.Semester6, item.Semester7, item.Semester8,
                    item.Semester9, item.Semester10, item.Semester11, item.Semester12,
                    item.Semester13, item.Semester14, item.Semester15);
            }

            dt.AcceptChanges();

            var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            var fileName = $"Reporte de Estudiantes Matriculados.xlsx";
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet($"Listado de Estudiantes Matriculados {model.Term}", null);
                //ws.AddHeaderToWorkSheet($"Listado de Estudiantes Matriculados {model.term}", img);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        /// <summary>
        /// Genera el reporte en PDF de las escuelas y el número de matriculados por cada ciclo académico
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("getEnrolledByTermPDF")]
        public async Task<IActionResult> GetEnrolledStudentsByTermPDF(Guid termId)
        {
            var result = await _academicSummariesService.GetAcademicSummariesByTermIdData(termId);

            var model = new AcademicSummaryByCareerDetailViewModel();
            var auxterm = await _termService.Get(termId);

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

            model.Term = auxterm?.Name ?? "";
            model.Details = result.Select(x => new AcademicSummaryByCareerViewModel
            {
                Career = x.Career,
                Semester1 = x.AcademicYears[0].Quantity,
                Semester2 = x.AcademicYears[1].Quantity,
                Semester3 = x.AcademicYears[2].Quantity,
                Semester4 = x.AcademicYears[3].Quantity,
                Semester5 = x.AcademicYears[4].Quantity,
                Semester6 = x.AcademicYears[5].Quantity,
                Semester7 = x.AcademicYears[6].Quantity,
                Semester8 = x.AcademicYears[7].Quantity,
                Semester9 = x.AcademicYears[8].Quantity,
                Semester10 = x.AcademicYears[9].Quantity,
                Semester11 = x.AcademicYears[10].Quantity,
                Semester12 = x.AcademicYears[11].Quantity,
                Semester13 = x.AcademicYears[12].Quantity,
                Semester14 = x.AcademicYears[13].Quantity,
                Semester15 = x.AcademicYears[14].Quantity,
            }).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE DE MATRICULADOS POR PERIODO ACADÉMICO"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/ReportEnrollment/EnrolledStudentsByTermPDF.cshtml", model);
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
                        Right = "Pag: [page]/[toPage]"
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            return File(fileByte, "application/pdf", $"Reporte Matriculados por Periodo {model.Term}.pdf");
        }
        /// <summary>
        /// Retorna la vista del reporte de estudiantes matriculados por sección. Se muestran los totales por sección en los cursos de los planes de estudio indicados
        /// </summary>
        /// <returns>Vista del reporte de matriculados por grupo</returns>
        [HttpGet("grupos")]
        public IActionResult EnrolledStudentsByGroup()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de cursos y sus secciones con la cantidad de matriculados de los planes de estudio indicados
        /// </summary>
        /// <param name="curriculums">Lista de planes de estudios</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Objeto con la lista de cursos</returns>
        [HttpGet("grupos/get")]
        public async Task<IActionResult> GetEnrolledStudentsByGroup(string curriculums, Guid termId, Guid careerId)
        {
            var selectedCurriculums = JsonConvert.DeserializeObject<List<Guid>>(curriculums);
            var listnewModel = new List<EnrolledByGroupsDataViewModel>();
            foreach (var item in selectedCurriculums)
            {
                var newModel = await GetEnrolleStudentsByGroupData(item, termId, careerId);
                listnewModel.Add(newModel);
            }

            listnewModel = listnewModel.OrderBy(x => x.Curriculum.Year).ThenBy(x => x.Curriculum.Code).ToList();

            return PartialView("/Areas/Admin/Views/ReportEnrollment/Partials/_EnrolledStudentsByGroupTable.cshtml", listnewModel);
        }
        /// <summary>
        /// Genera el reporte de matriculados por sección en formato Excel
        /// </summary>
        /// <param name="curriculums">Lista de planes de estudios</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Documento Excel</returns>
        [HttpGet("grupos/get/excel")]
        public async Task<IActionResult> GetEnrolledStudentsByGroupEXCEL(string curriculums, Guid termId, Guid careerId)
        {
            var selectedCurriculums = JsonConvert.DeserializeObject<List<Guid>>(curriculums);
            var details = new List<EnrolledByGroupsDataViewModel>();
            foreach (var item in selectedCurriculums)
            {
                var model = await GetEnrolleStudentsByGroupData(item, termId, careerId);
                details.Add(model);
            }

            var sheets = new List<System.Data.DataTable>();

            foreach (var data in details)
            {
                var dt = new System.Data.DataTable();
                var isLetter = !string.IsNullOrEmpty(data.Curriculum.Code) && char.IsLetter(data.Curriculum.Code[0]);

                dt.TableName = isLetter ? $"{data.Curriculum.Code}" : $"_{data.Curriculum.Code}";

                dt.Columns.Add("SEMESTRE ACADÉMICO");
                dt.Columns.Add("COD");
                dt.Columns.Add("NOMBRE CURSO");
                dt.Columns.Add("ESP");
                dt.Columns.Add("NOMBRE ESP");

                foreach (var code in data.Codes)
                    dt.Columns.Add(code.Description);

                dt.Columns.Add("TOTAL");

                foreach (var row in data.StudentSectionByGroup)
                {
                    var tpm = new List<string>
                    {
                        row.strAcademicYear,
                        row.CourseCode,
                        row.CourseName,
                        row.Esp,
                        row.AcademicProgram
                    };

                    foreach (var item in data.Codes)
                    {
                        var sectionvm = row.Sections.FirstOrDefault(x => x.Code == item.Description);
                        if (sectionvm != null)
                        {
                            tpm.Add($"{sectionvm.students}");
                        }
                        else
                        {
                            tpm.Add("0");
                        }
                    }

                    tpm.Add($"{row.Sections.Sum(x => x.students)}");

                    dt.Rows.Add(tpm.ToArray());
                }

                dt.AcceptChanges();

                sheets.Add(dt);
            }

            var fileName = $"Reporte matriculados por grupos.xlsx";
            using (var wb = new XLWorkbook())
            {
                foreach (var dt in sheets)
                {
                    wb.Worksheets.Add(dt);
                    var ws = wb.Worksheet(dt.TableName);
                    ws.AddHeaderToWorkSheet($"Reporte matriculados por grupos", null, dt.Columns.Count);
                    ws.Columns().AdjustToContents();
                }

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Genera el reporte de matriculados por sección en formato PDF
        /// </summary>
        /// <param name="curriculums">Lista de planes de estudios</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("grupos/get/pdf")]
        public async Task<IActionResult> GetEnrolledStudentsByGroupPDF(string curriculums, Guid termId, Guid careerId)
        {
            var selectedCurriculums = JsonConvert.DeserializeObject<List<Guid>>(curriculums);
            var details = new List<EnrolledByGroupsDataViewModel>();
            foreach (var item in selectedCurriculums)
            {
                var data = await GetEnrolleStudentsByGroupData(item, termId, careerId);
                details.Add(data);
            }

            var auxterm = await _termService.Get(termId);
            var career = (await _careerService.GetCareerFacultyById(careerId)).FirstOrDefault();

            var detailsOrd = details.OrderBy(x => x.Curriculum.Year).ThenBy(x => x.Curriculum.Code).ToList();

            var model = new EnrolledByGroupsDataReportViewModel
            {
                Details = detailsOrd,
                Term = auxterm.Name,
                Faculty = career.Faculty.Name,
                Career = career.Name,
                PrintingDate = $"{DateTime.Now:dd/MM/yyyy} {DateTime.Now.ToLongTimeString()}"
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
                DocumentTitle = $"REPORTE DE MATRICULADOS POR GRUPOS"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/ReportEnrollment/Partials/EnrolledStudentsByGroupPDF.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = {
                        FontName = "Arial",
                        FontSize = 9,
                        Line = false,
                        Left = $"{DateTime.UtcNow.ToDefaultTimeZone():dd/MM/yyyy} {DateTime.UtcNow.ToDefaultTimeZone().ToLongTimeString()}",
                        Right ="Página [page]"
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
        /// Retorna el reporte de estudiantes matriculados por modalidad en cada uno de los cursos de la escuela
        /// </summary>
        /// <returns>Vista del reporte de matriculados por modalidad</returns>
        [HttpGet("por-modalidad")]
        public IActionResult EnrolledStudentsByModality()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de cursos de la escuela con el total de matriculados por cada modalidad (regular, 3ra matrícula, etc)
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Objeto con la lista de cursos</returns>
        [HttpGet("getEnrolledByModality")]
        public async Task<IActionResult> GetEnrolledStudentsByModality(Guid termId, Guid careerId)
        {
            var parameteres = _dataTablesService.GetSentParameters();
            var result = await _studentSectionService.GetEnrolledStudentsByModalityDatatable(parameteres, termId, careerId);
            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte en formato PDF de los cursos de la escuela y el total de matriculados por cada modalidad
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("getEnrolledByModalityPDF")]
        public async Task<IActionResult> GetEnrolledStudentsByModalityPDF(Guid termId, Guid careerId)
        {
            var auxterm = await _termService.Get(termId);
            var auxCarrer = (await _careerService.GetCareerFacultyById(careerId)).FirstOrDefault();

            var result = await _studentSectionService.GetEnrolledStudentsByModalityData(termId, careerId);

            var model = new AcademicSummaryByModalityDetailViewModel
            {
                Term = auxterm.Name,
                Career = auxCarrer.Name,
                Faculty = auxCarrer.Faculty.Name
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

            model.Details = result.Select(x => new AcademicSummaryByModalityViewModel
            {
                intAcademicYear = x.intAcademicYear,
                CourseName = x.CourseName,
                CourseCode = x.CourseCode,
                GroupName = x.GroupName,
                Regular = x.Regular,
                Observed = x.Observed,
                Reserved = x.Reserved,
                Third = x.Third,
                Fourth = x.Fourth,
                Fifth = x.Fifth,
                Sixth = x.Sixth,
                Seventh = x.Seventh,
                Eighth = x.Eighth,
                Ninth = x.Ninth,
                Tenth = x.Tenth,
                Eleventh = x.Eleventh,
                Twelfth = x.Twelfth,
                Thirteenth = x.Thirteenth,
                Fourteenth = x.Fourteenth,
                Fifteenth = x.Fifteenth,
                Dir = x.Dir,
                Esp = x.Esp,
            }).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE DE MATRICULADOS POR MODALIDAD"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/ReportEnrollment/Partials/EnrolledStudentsByModalityPDF.cshtml", model);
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
                        Right = "Pag: [page]/[toPage]"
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
        /// Método privado para la generación del obbjeto con la información de matriculados por sección de los cursos del plan de estudios
        /// </summary>
        /// <param name="curriculums">Id del plan de estudios</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Modelo con la lista de cursos y matriculados</returns>
        private async Task<EnrolledByGroupsDataViewModel> GetEnrolleStudentsByGroupData(Guid curriculums, Guid termId, Guid careerId)
        {
            var result = await _studentSectionService.GetEnrolledStudentsByGroupData(termId, careerId, curriculums);

            var students = result.StudentSectionByGroup
                            .Select(x => new CourseTermsViewModel
                            {
                                AcademicYear = x.AcademicYear,
                                CourseCode = x.CourseCode,
                                CourseName = x.CourseName,
                                Esp = x.Esp,
                                AcademicProgram = x.AcademicProgram,
                                Sections = x.Sections.Select(y => new SectionDataViewModel
                                {
                                    Code = y.Code,
                                    students = y.students
                                }).ToList(),
                            }).ToList();

            var newlist = new List<CourseTermsViewModel>();

            students.ForEach(item =>
            {
                var a = newlist.FirstOrDefault(x => x.AcademicYear == item.AcademicYear && x.CourseCode == item.CourseCode && x.CourseName == item.CourseName);
                if (a != null)
                    newlist[newlist.IndexOf(a)].Sections.AddRange(item.Sections.Where(c => c.students > 0));
                else
                {
                    if (item.Sections.Where(c => c.students > 0).Count() > 0)
                    {
                        var newItem = new CourseTermsViewModel
                        {
                            AcademicYear = item.AcademicYear,
                            CourseCode = item.CourseCode,
                            CourseName = item.CourseName,
                            Esp = item.Esp,
                            AcademicProgram = item.AcademicProgram,
                            Sections = item.Sections.Where(c => c.students > 0).ToList()
                        };
                        newlist.Add(newItem);
                    }
                }
            });
            newlist = newlist.OrderBy(x => x.AcademicYear).ThenBy(x => x.CourseCode).ThenBy(x => x.CourseName).ToList();
            var sectionsWithStudents = newlist.SelectMany(x => x.Sections.Select(x => x.Code).ToList()).Distinct().ToList();
            result.Codes = result.Codes.Where(x => sectionsWithStudents.Any(y => y == x.Description)).ToList();

            var curriculumView = new CurriculumViewModel()
            {
                Year = result.Curriculum.Year,
                TextCurriculum = result.Curriculum.TextCurriculum,
                Code = result.Curriculum.Code
            };
            var newModel = new EnrolledByGroupsDataViewModel
            {
                Codes = result.Codes,
                StudentSectionByGroup = newlist,
                Curriculum = curriculumView
            };
            return newModel;
        }
        /// <summary>
        /// Retorna la vista del reporte de estudiantes matriculados por cada ciclo académico en las diferentes escuelas
        /// </summary>
        /// <returns>Vista del reporte de matriculados por semestre</returns>
        [HttpGet("por-semestre")]
        public IActionResult EnrolledStudentsByCycle()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de escuelas profesionales y la cantidad de estudiantes matriculados por cada ciclo académico de la misma
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <returns>Objeto con la lista de escuelas</returns>
        [HttpGet("getEnrolledByCycle")]
        public async Task<IActionResult> GetEnrolledStudentsByCycle(Guid termId, Guid facultyId)
        {
            var parameteres = _dataTablesService.GetSentParameters();
            var result = await _academicSummariesService.GetAcademicSummariesByCycleDatatable(parameteres, termId, User, facultyId);
            return Ok(result);
        }
        /// <summary>
        /// Genera el reporte de estudiantes matriculados por ciclo académico en formato PDF
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="facultyId">Id de la facultad</param>
        /// <returns>Documento PDF</returns>
        [HttpGet("getEnrolledByCyclePDF")]
        public async Task<IActionResult> GetEnrolledStudentsByCyclePDF(Guid termId, Guid facultyId)
        {
            var term = await _termService.Get(termId);
            var result = await _academicSummariesService.GetAcademicSummariesByCycleData(term.Id, User, facultyId);

            var model = new AcademicSummaryByCareerDetailViewModel
            {
                Term = term.Name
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

            model.Details = result
                //.Where(x => x.Career.ToUpper() != "ADMINISTRACION" && x.Career.ToUpper() != "ENFERMERIA")
                .Select(x => new AcademicSummaryByCareerViewModel
                {
                    Faculty = x.Faculty,
                    Career = x.Career,
                    AcademicProgram = x.AcademicProgram,
                    SS = 0,
                    Semester1 = x.AcademicYears[0].Quantity,
                    Semester2 = x.AcademicYears[1].Quantity,
                    Semester3 = x.AcademicYears[2].Quantity,
                    Semester4 = x.AcademicYears[3].Quantity,
                    Semester5 = x.AcademicYears[4].Quantity,
                    Semester6 = x.AcademicYears[5].Quantity,
                    Semester7 = x.AcademicYears[6].Quantity,
                    Semester8 = x.AcademicYears[7].Quantity,
                    Semester9 = x.AcademicYears[8].Quantity,
                    Semester10 = x.AcademicYears[9].Quantity,
                    Semester11 = x.AcademicYears[10].Quantity,
                    Semester12 = x.AcademicYears[11].Quantity,
                    Semester13 = x.AcademicYears[12].Quantity,
                    Semester14 = x.AcademicYears[13].Quantity,
                    Semester15 = x.AcademicYears[14].Quantity,
                }).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 10, Left = 5, Right = 5 },
                DocumentTitle = $"REPORTE DE MATRICULADOS POR ESCUELA Y CICLO"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/ReportEnrollment/Partials/EnrolledStudentsByCyclePDF.cshtml", model);
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = {
                        FontName = "Arial",
                        FontSize = 9,
                        Line = false,
                        Left = $"{DateTime.UtcNow.ToDefaultTimeZone():dd/MM/yyyy} {DateTime.UtcNow.ToDefaultTimeZone().ToLongTimeString()}",
                        Right ="Página [page]"
                    }
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "MATRICULADOS POR ESCUELA Y CICLO.pdf");
        }
        /// <summary>
        /// Retorna el número total de matriculados en un periodo específico
        /// </summary>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns>Valor entero</returns>
        [HttpGet("get-total-matriculados")]
        public async Task<IActionResult> GetTotalEnrolled(Guid? termId, Guid? campusId)
        {
            if (!termId.HasValue)
            {
                var term = await _termService.GetActiveTerm();
                if (term == null) term = await _termService.GetLastTerm();

                if (term != null)
                    termId = term.Id;
                else termId = Guid.Empty;
            }

            var result = await _termService.GetTotalStudentsEnrolled(termId.Value, campusId);
            return Ok(result);
        }
    }
}
