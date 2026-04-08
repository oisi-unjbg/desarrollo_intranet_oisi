using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Coodinator.ViewModels.ExtemporaneousEnrollmentViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.ENROLLMENT.ViewModels.PdfViewModels;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace AKDEMIC.ENROLLMENT.Areas.Coodinator.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR)]
    [Area("Coordinator")]
    [Route("coodinador/matricula-extemporanea")]
    public class ExtemporaneousEnrollmentController : BaseController
    {
        private IWebHostEnvironment _hostingEnvironment;
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;

        private readonly IStudentService _studentService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly ITermService _termService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly ITmpEnrollmentService _tmpEnrollmentService;
        private readonly ICareerService _careerService;
        private readonly ISectionService _sectionService;
        private readonly IAdminEnrollmentService _adminEnrollmentService;
        private readonly IEnrollmentTurnService _enrollmentTurnService;
        private readonly IConfigurationService _configurationService;

        private readonly IUserProcedureService _userProcedureService;
        private readonly IConceptService _conceptService;
        private readonly AkdemicContext _context;


        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public ExtemporaneousEnrollmentController(IDataTablesService dataTablesService, UserManager<ApplicationUser> userManager, IConfigurationService configurationService,
            IOptions<CloudStorageCredentials> storageCredentials, IStudentService studentService, ITmpEnrollmentService tmpEnrollmentService,
            ICareerService careerService, ITermService termService, IStudentSectionService studentSectionService,
            IAcademicYearCourseService academicYearCourseService, ISectionService sectionService, IAdminEnrollmentService adminEnrollmentService,
            IEnrollmentTurnService enrollmentTurnService, IWebHostEnvironment hostingEnvironment, IConverter converter, IViewRenderService viewRenderService,
            IUserProcedureService userProcedureService, IConceptService conceptService, AkdemicContext context) : base(dataTablesService, userManager)
        {
            _storageCredentials = storageCredentials;

            _studentService = studentService;
            _studentSectionService = studentSectionService;
            _termService = termService;
            _academicYearCourseService = academicYearCourseService;
            _tmpEnrollmentService = tmpEnrollmentService;
            _careerService = careerService;
            _sectionService = sectionService;
            _adminEnrollmentService = adminEnrollmentService;
            _enrollmentTurnService = enrollmentTurnService;

            _hostingEnvironment = hostingEnvironment;
            _dinkConverter = converter;
            _viewRenderService = viewRenderService;

            _configurationService = configurationService;
            _userProcedureService = userProcedureService;
            _conceptService = conceptService;
            _context = context;
        }
        /// <summary>
        /// Vista inicial de la matrícula extemporanea como coordinador académico
        /// </summary>
        /// <returns>Index del controlador de matrícula extemporanea</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de estudiantes que han realizado un pago de matrícula extemporánea
        /// </summary>
        /// <param name="term">Id del periodo académico</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <param name="type">Estado del estudiante</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Objeto con la lista de estudiantes</returns>
        [HttpGet("alumnos/get")]
        public async Task<IActionResult> GetStudents(Guid term, Guid faculty, Guid career, int? type, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetStudentsWithExtemporaneousEnrollmentDatatable(sentParameters, term, faculty, career, search, User);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de cursos matrículados del estudiante en un periodo
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns>Lista de cursos matriculados</returns>
        [HttpGet("alumnos/detalle/{studentId}/{termId}")]
        public async Task<IActionResult> GetStudentSections(Guid studentId, Guid termId)
        {
            var studentSections = await _studentSectionService.GetAll(studentId, termId);
            var result = studentSections.Select(ss => new
            {
                code = ss.Section.CourseTerm.Course.Code,
                course = ss.Section.CourseTerm.Course.Name,
                section = ss.Section.Code,
                credits = ss.Section.CourseTerm.Course.Credits
            }).ToList();
            return Ok(result);
        }

        /// <summary>
        /// Vista de matrícula de un estudiante específico
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Vista de matrícula extemporánea</returns>
        [HttpGet("alumno/editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var term = await _termService.GetActiveTerm();

            var student = await _studentService.GetStudentWithCareerAndUser(id);

            var studentSections = await _studentSectionService.GetAll(id, term.Id);

            var enrollmentTurn = await _enrollmentTurnService.GetByStudentIdAndTerm(id, term.Id);

            var model = new EditViewModel
            {
                Id = student.Id,
                //Picture = string.IsNullOrEmpty(student.User.Picture) ? "/images/demo/user.png" : student.User.Picture,
                Picture = student.User.Picture,
                FullName = student.User.FullName,
                StudentCode = student.User.UserName,
                Career = student.Career.Name,
                Term = term.Name,
                AcademicYear = student.CurrentAcademicYear,
                HasEnrolledCourses = studentSections.Any(),
                MaxCredits = enrollmentTurn != null ? enrollmentTurn.CreditsLimit : 0.0M
            };

            return View(model);
        }
        /// <summary>
        /// Retorna la lista de cursos disponibles para el estudiante
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Lista de cursos disponibles</returns>
        [HttpGet("alumno/{id}/cursos-disponibles")]
        public async Task<IActionResult> GetAvailableCourses(Guid id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _academicYearCourseService.GetAvailableCoursesStudentDatatable(sentParameters, id);
            return Ok(result.Data);
        }
        /// <summary>
        /// Retorna el horario del estudiante según los cursos seleccionados en formato FullCalendar
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Objeto con el horario en formato FullCalendar</returns>
        [HttpGet("alumno/{id}/horario")]
        public async Task<IActionResult> GetStudentSchedule(Guid id)
        {
            var term = await _termService.GetActiveTerm();
            var result = await _tmpEnrollmentService.GetStudentDataFullCalendar(id, term.Id);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de cursos seleccionados para su matrícula
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Lista de cursos seleccionados</returns>
        [HttpGet("alumno/{id}/cursos")]
        public async Task<IActionResult> GetStudentTmpEnrollments(Guid id)
        {
            var term = await _termService.GetActiveTerm();
            var result = await _tmpEnrollmentService.GetStudentDataDatatableClientSide(id, term.Id);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de cursos matriculados y en los que se encuentra actualmente
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Lista de cursos matriculados</returns>
        [HttpGet("alumno/{id}/cursos-matriculados")]
        public async Task<IActionResult> GetStudentCourses(Guid id)
        {
            var term = await _termService.GetActiveTerm();
            var result = await _studentSectionService.GetStudentSectionDatatableClientSide(id, term.Id);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de secciones disponibles del curso. Aquí se indicaran las secciones seleccionadas o con cruce de horarios
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <param name="courseId">Id del curso</param>
        /// <returns>Lista de secciones disponibles</returns>
        [HttpGet("curso/{courseId}/secciones/{studentId}")]
        public async Task<IActionResult> GetCourseSections(Guid studentId, Guid courseId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var term = await _termService.GetActiveTerm();
            var data = await _sectionService.GetStudentAvailableSectionsDatatable(sentParameters, studentId, courseId, term.Id);

            //var result = GetDataTablePaginationObject(data.coun, data);
            return Ok(data);
        }
        /// <summary>
        /// Retorna los datos básicos del curso
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <param name="courseId">Id del curso</param>
        /// <returns>Objeto con la información del curso</returns>
        [HttpGet("curso/{courseId}/informacion/{studentId}")]
        public async Task<IActionResult> GetCourseInformation(Guid studentId, Guid courseId)
        {
            var student = await _studentService.Get(studentId);

            var academicYearCourse = await _academicYearCourseService
                .GetWithCourseAndCurriculum(courseId, student.CurriculumId);

            var result = new
            {
                code = academicYearCourse.Course.Code,
                course = academicYearCourse.Course.Name,
                curriculum = $"{academicYearCourse.Curriculum.Year}-{academicYearCourse.Curriculum.Code}",
                academicyear = academicYearCourse.AcademicYear
            };

            return Ok(result);
        }
        /// <summary>
        /// Método para registrar una nueva matrícula temporal del estudiante
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <param name="sectionId">Id de la sección</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("alumno/seccion/asignar")]
        public async Task<IActionResult> CreateTmpEnrollment(Guid studentId, Guid sectionId)
        {
            if (sectionId == null || sectionId == Guid.Empty) return BadRequest("Debe seleccionar una sección");

            var tmpEnrollment = new TmpEnrollment
            {
                SectionId = sectionId,
                StudentId = studentId
            };

            var result = await _tmpEnrollmentService.Insert(tmpEnrollment);

            if (!result.Item1)
                return BadRequest(result.Item2);

            return Ok();
        }
        /// <summary>
        /// Elimina una matrícula temporal del estudiante
        /// </summary>
        /// <param name="id">Id de la matrícula temporal</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("alumno/seccion/eliminar")]
        public async Task<IActionResult> DeleteStudentSection(Guid id)
        {
            await _tmpEnrollmentService.DeleteById(id);
            return Ok();
        }
        /// <summary>
        /// Método para confirmar la matrícula del estudiante, pasando las matrículas temporales a fijas
        /// </summary>
        /// <param name="model">Objeto con los parámetros del estudiante</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("alumno/confirmar")]
        public async Task<IActionResult> ConfirmEnrollment(ConfirmViewModel model)
        {
            var term = await _termService.GetActiveTerm();
            var userId = _userManager.GetUserId(User);
            var result = await _studentSectionService.ConfirmEnrollment(model.Id, term.Id, userId);

            if (!result.Item1) return BadRequest(result.Item2);

            var isIntegrated = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.General.INTEGRATED_SYSTEM));

            var student = _studentService.Get(model.Id);

            if (isIntegrated) await _userProcedureService.UpdateExtemporaneousEnrollment(model.Id);
            else await _conceptService.UpdateExtemporaneousEnrollmentConcept(model.Id);

            return Ok();
        }
        /// <summary>
        /// Retorna el historial de modificaciones de matrícula por parte de los administrativos
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Lista de cambios en la matrícula</returns>
        [HttpGet("observaciones/{id}")]
        public async Task<IActionResult> GetAdminObservations(Guid id)
        {
            var term = await _termService.GetActiveTerm();
            var paginationParameter = GetDataTablePaginationParameter();
            var result = await _adminEnrollmentService.GetDataDatatableClientSide(id, term.Id);
            return Ok(result);
        }
        /// <summary>
        /// Método para descargar el archivo relacionado a los cambios en la matrícula
        /// </summary>
        /// <param name="id">Id de la matrícula como administrador</param>
        /// <returns>Documento</returns>
        [HttpGet("observaciones/{id}/descargar")]
        public async Task DownloadAdminEnrollment(Guid id)
        {
            var file = await _adminEnrollmentService.FindById(id);

            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                var storageName = file.FileUrl.Split('/').Last();

                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.ADMIN_ENROLLMENT, storageName);

                // Download file
                var fileName = file.Filename;

                var text = $"attachment;filename=\"{fileName}\"";

                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                mem.CopyTo(HttpContext.Response.Body);
            }
        }

        /// <summary>
        /// Genera la ficha de matrícula en formato PDF del estudiante matriculado
        /// </summary>
        /// <param name="studentId"></param>
        /// <param name="termId"></param>
        /// <returns>Documento PDF</returns>
        [HttpGet("reporte/{studentId}")]
        [HttpGet("reporte/{studentId}/{termId}")]
        public async Task<IActionResult> EnrollmentReport(Guid studentId, Guid termId)
        {
            var urlAbsolute = Url.GenerateLink(nameof(Admin.Controllers.EnrollmentController.DetailStudentCourses), "Enrollment", Request.Scheme, new { studentId });
            var template = await _studentSectionService.GetEnrollmentReportTemplate(studentId, termId, qrUrl: urlAbsolute);
            template.Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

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
                Margins = margin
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
                    WebSettings = { DefaultEncoding = "utf-8" }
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

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "Reporte matricula.pdf");
        }

        /// <summary>
        /// Método privado para generar el código QR
        /// </summary>
        /// <param name="informationQR">Cadena de texto a convertir en QR</param>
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
    }
}
