using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Tutoring;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.Tutor.ViewModels.TutoringStudentViewModels;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.TUTORING.Helpers;
using AutoMapper;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AKDEMIC.TUTORING.Areas.Tutor.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TUTOR + "," + ConstantHelpers.ROLES.TUTORING_COORDINATOR + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TUTORING_ADMIN + "," + ConstantHelpers.ROLES.TUTORING_COORDINADOR_ADMIN)]
    [Area("Tutor")]
    [Route("tutor/tutorados")]
    public class TutoringStudentController : BaseController
    {
        private readonly IMapper _mapper;
        private readonly ITermService _termService;
        private readonly IConverter _dinkConverter;
        private readonly ITutorService _tutorService;
        private readonly ICareerService _careerService;
        private IHostingEnvironment _hostingEnvironment;
        private readonly IStudentService _studentService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly Services.Email.IEmailSender _emailSender;
        private readonly ITutoringStudentService _tutoringStudentService;
        private readonly ITutoringMessageService _tutoringMessageService;
        private readonly IStudentInformationService _studentInformationService;
        private readonly IAcademicHistoryDocumentService _academicHistoryDocumentService;
        private readonly IClassScheduleService _classScheduleService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly IGradeService _gradeService;
        private readonly IClassStudentService _classStudentService;
        private readonly ITutoringSessionStudentService _tutoringSessionStudentService;
        private readonly ITutoringSessionProblemService _tutoringSessionProblemService;

        public TutoringStudentController(
            IMapper mapper,
            IConverter dinkConverter,
            IUserService userService,
            ITermService termService,
            ITutorService tutorService,
            ICareerService careerService,
            IStudentService studentService,
            IViewRenderService viewRenderService,
            IAcademicYearCourseService academicYearCourseService,
            IDataTablesService dataTablesService,
            IHostingEnvironment hostingEnvironment,
            Services.Email.IEmailSender emailSender,
            ITutoringStudentService tutoringStudentService,
            ITutoringMessageService tutoringMessageService,
            IStudentInformationService studentInformationService,
            IClassScheduleService classScheduleService,
            IStudentSectionService studentSectionService,
            IGradeService gradeService,
            IAcademicHistoryDocumentService academicHistoryDocumentService,
            IClassStudentService classStudentService,
            ITutoringSessionStudentService tutoringSessionStudentService,
            ITutoringSessionProblemService tutoringSessionProblemService) : base(termService, userService, dataTablesService)
        {
            _mapper = mapper;
            _emailSender = emailSender;
            _termService = termService;
            _tutorService = tutorService;
            _careerService = careerService;
            _dinkConverter = dinkConverter;
            _studentService = studentService;
            _academicYearCourseService = academicYearCourseService;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = hostingEnvironment;
            _tutoringMessageService = tutoringMessageService;
            _tutoringStudentService = tutoringStudentService;
            _studentInformationService = studentInformationService;
            _academicHistoryDocumentService = academicHistoryDocumentService;
            _classScheduleService = classScheduleService;
            _studentSectionService = studentSectionService;
            _gradeService = gradeService;
            _classStudentService = classStudentService;
            _tutoringSessionStudentService = tutoringSessionStudentService;
            _tutoringSessionProblemService = tutoringSessionProblemService;
        }

        /// <summary>
        /// Obtiene la vista inicial de los tutorados del tutor logeado
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [Authorize(Roles = ConstantHelpers.ROLES.TUTOR)]
        public async Task<IActionResult> Index()
        {
            var user = await GetCurrentUserAsync();

            var tutor = await _tutorService.GetWithData(user.Id);
            ViewBag.Career = tutor.Career.Name;

            return View();
        }

        /// <summary>
        /// Obtiene el detalle del tutorado
        /// </summary>
        /// <param name="id">Identificador del tutorado</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Detail(Guid id, Guid termId)
        {
            //if (id == Guid.Empty)
            //    return BadRequest($"Id {id} inválido.");
            //var tutoringStudent = await _tutoringStudentService.GetWithData(id, termId);
            //if (tutoringStudent == null)
            //    return BadRequest($"Tutorado con id '{id}' no encontrado.");
            var model = await _studentService.GetStudentinformationById(id);
            var result = _mapper.Map<StudentViewModel>(model);

            var term = await _termService.Get(termId);
            result.CurrentTermId = termId;
            result.CurrentTerm = term.Name;

            var studentSections = await _studentSectionService.GetByStudentAndTerm(termId, id);
            result.Disapproved = studentSections.Any(x => x.Try == 2);
            result.Risk = studentSections.Any(x => x.Try > 2);

            var user = await GetCurrentUserAsync();
            var tutoringStudents = await _tutoringStudentService.GetAllAssignedToTutor(user.Id, null, termId);
            var studentsIds = tutoringStudents.OrderBy(x => x.Student.CurrentAcademicYear).Select(x => x.StudentId).ToList();
            var studentIndex = studentsIds.IndexOf(id);
            if (studentIndex - 1 >= 0)
                result.PrevStudentId = studentsIds.ElementAt(studentIndex - 1);
            if (studentIndex + 1 < studentsIds.Count)
                result.NextStudentId = studentsIds.ElementAt(studentIndex + 1);

            return View(result);
        }

        /// <summary>
        /// Obtiene los datos generales del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("detalle/{id}/datos-generales")]
        public async Task<IActionResult> _GeneralData(Guid id)
        {
            var model = await _studentService.GetStudentGeneralDataById(id);
            var result = _mapper.Map<GeneralDataViewModel>(model);

            return PartialView(result);
        }

        /// <summary>
        /// Obtiene la situación académica del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("detalle/{id}/situacion-academica")]
        public async Task<IActionResult> _CurriculumProgress(Guid id)
        {
            var file = await _academicHistoryDocumentService.GetByStudentId(id);
            var model = new CurriculumProgressViewModel
            {
                Id = id,
                HasFile = file != null
            };
            return PartialView(model);
        }

        /// <summary>
        /// Obtiene una lista de la los cursos de la situación académica del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("detalle/{id}/situacion-academica/cursos")]
        public async Task<IActionResult> GetCurriculumCourses(Guid id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _academicYearCourseService.GetCurriculumCoursesDatatable(sentParameters, id);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de los cursos electivos de la situación académica del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("detalle/{id}/situacion-academica/electivos")]
        public async Task<IActionResult> GetCurriculumElectives(Guid id)
        {
            var result = await _academicYearCourseService.GetAcademicSituationElectiveByStudentId(id);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de los  cursos electivos en formato para una tabla
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("detalle/{id}/historial-academico/electivos")]
        public async Task<IActionResult> GetCurriculumElectives2(Guid id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _academicYearCourseService.GetCurriculumElectivesDatatable(sentParameters, id);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista parcial de la situación académica del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("detalle/{id}/estudiante/situacion")]
        public IActionResult _StudentSituation(Guid id)
        {
            return PartialView(id);
        }

        /// <summary>
        /// Obtiene la vista parcial del horario del estudiante
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("detalle/{id}/horario")]
        public IActionResult _Schedule(Guid id)
        {
            return PartialView();
        }

        /// <summary>
        /// Obtiene el detalle del horario del estudiante para el periodo académico activo
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("detalle/{id}/horario/get")]
        public async Task<IActionResult> GetSchedule(Guid id, Guid termId)
        {
            var result = await _classScheduleService.GetSchedule(id, termId);
            return Ok(result);
        }

        /// <summary>
        /// Retorna la lista de cursos matriculados en un periodo con la información sobre su asistencia
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <param name="termId">Id del periodo</param>
        /// <returns>Objeto con la lista de cursos</returns>
        [HttpGet("detalle/{id}/horario/cursos")]
        public async Task<IActionResult> GetCoursesAssistance(Guid id, Guid termId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentSectionService.GetCoursesAssistanceByStudentAndTermDatatable(sentParameters, id, termId);
            return Ok(result);
        }
        /// <summary>
        /// Retorna el detalle de asistencias del alumno en un curso específico
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <param name="sectionId">Id de la sección</param>
        /// <returns>Objeto con la lista de asistencias</returns>
        [HttpGet("detalle/{id}/horario/detalle")]
        public async Task<IActionResult> GetCoursesAssistanceDetail(Guid id, Guid sectionId)
        {
            var data = await _classStudentService.GetClassStudentsByStudentSection(id, sectionId);
            var result = data
                .Where(x => x.IsAbsent)
                .Select(x => new
                {
                    x.Class.WeekNumber,
                    x.Class.ClassNumber,
                    date = x.Class.StartTime.ToLocalDateFormat(),
                    //weekDay = CORE.Helpers.ConstantHelpers.WEEKDAY.VALUES[((int)x.Class.StartTime.ToDefaultTimeZone().DayOfWeek) - 1],
                    weekDay = CORE.Helpers.ConstantHelpers.WEEKDAY.VALUES[(int)x.Class.StartTime.ToDefaultTimeZone().DayOfWeek - 1 < 0 ? 6 : (int)x.Class.StartTime.ToDefaultTimeZone().DayOfWeek - 1],
                    startTime = x.Class.StartTime.ToLocalDateTimeFormat(),
                    endTime = x.Class.EndTime.ToLocalDateTimeFormat(),
                    //isAbsent = x.IsAbsent
                }).ToList();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la lista de los estudiantes tutorados según los filtros
        /// </summary>
        /// <param name="term">Identificador del periodo académico</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetTutoringStudents(Guid? term = null, string search = null)
        {
            var sentParameters = GetDatatableSentParameters();
            var user = await GetCurrentUserAsync();
            var result = await _tutoringStudentService.GetTutoringStudentsDatatable(sentParameters, user.Id, term, search);
            return Ok(result);
        }

        /// <summary>
        /// Función privada que valida el correo electrónico
        /// </summary>
        /// <param name="email">Texto del correo electrónico</param>
        /// <returns>Retorna true o false</returns>
        private bool ValidationEmail(string email)
        {
            String expresion;
            expresion = "\\w+([-+.']\\w+)*@\\w+([-.]\\w+)*\\.\\w+([-.]\\w+)*";
            if (Regex.IsMatch(email, expresion))
            {
                if (Regex.Replace(email, expresion, String.Empty).Length == 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Crea un mensaje de tutorado y envia un correo electronico
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros para el mensaje</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("mensaje/enviar/post")]
        public async Task<IActionResult> SendMessage(TutoringStudentMessageViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var userAsync = await GetCurrentUserAsync();
            var term = await GetActiveTerm();
            var tutoringStudent = await _tutoringStudentService.GetWithData(model.StudentId, model.TermId);
            if (string.IsNullOrEmpty(tutoringStudent.Student.User.Email))
                return BadRequest("El Tutorado no tiene correo, contáctece con el administrador.");
            if (!ValidationEmail(tutoringStudent.Student.User.Email))
                return BadRequest("El Tutorado no tiene el correo con el formato correspondiente.");
            try
            {
                await _emailSender.SendEmailTutorToTutoringStudentAsync(tutoringStudent.Student.User.Email, tutoringStudent.Student.User.Name, userAsync.Name, model.Title, model.Body);
            }
            catch(Exception ex)
            {
                return BadRequest($"No se ha podido enviar el correo a {tutoringStudent.Student.User.Email}");
            }

            var tutoringMessage = new TutoringMessage
            {
                Message = model.Body,
                Title = model.Title,
                TutorId = userAsync.Id,
                TutoringStudentStudentId = tutoringStudent.StudentId,
                TutoringStudentTermId = term.Id
            };
            await _tutoringMessageService.Insert(tutoringMessage);
            return Ok();
        }

        /// <summary>
        /// Obtiene la información del tutorado según los filtros en un formato PDF
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un archivo PDF</returns>
        [HttpGet("{termId}/pdf-student")]
        public async Task<IActionResult> ExportPdfStudent(Guid termId, string search = null)
        {
            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();


            var term = await _termService.Get(termId);


            var user = await GetCurrentUserAsync();

            var tutor = await _tutorService.GetWithData(user.Id);
            var result = await _tutoringStudentService.GetTutoringStudentsPdf(termId, search, null, user.Id);

            var model = new ExportPdfTutoringStudentViewModel()
            {
                Career = tutor.Career.Name,
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month],
                Year = $"{normalizedDate.Year}",
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js\lib\jsbarcode\JsBarcode.all.min.js"),
                TermName = term.Name,
                Result = result.Select(x => new TutoringStudentPdfViewModel
                {
                    Name = x.Student.User.FullName,
                    Dni = x.Student.User.Dni,
                    Username = x.Student.User.UserName,
                    Sede = x.Student.Campus.Name,
                    Career = x.Student.Career.Name,
                    CurrentAcademicYear = x.Student.CurrentAcademicYear.ToString(),
                    Term = term.Name,
                    AdmissionTerm = x.Student.AdmissionTerm.Name
                }).OrderBy(x => x.Name).ToList()

            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/TutoringStudent.cshtml", model);
            var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css\pages\pdf\statsreport.css");

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 }
            };

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8",
                    UserStyleSheet = cssPath,
                    EnableJavascript = true
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            //HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf");
        }

        [HttpGet("detalle/{id}/matriculas")]
        public IActionResult _StudentSections(Guid id)
        {
            return PartialView();
        }
        /// <summary>
        /// Retorna la lista de cursos matriculados del estudiante en el periodo indicado
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <param name="termId">Id del periodo académica</param>
        /// <returns>Objeto con la lista de cursos matriculados</returns>
        [HttpGet("detalle/{id}/matriculas/get")]
        public async Task<IActionResult> GetStudentSections(Guid id, Guid termId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetEnrolledCoursesDatatable(sentParameters, id, termId);
            return Ok(result);
        }

        [HttpGet("detalle/{id}/matriculas/notas/get")]
        public async Task<IActionResult> GetStudentSections(Guid studentSectionId)
        {
            var result = await _gradeService.GetStudentGradesDatatable(studentSectionId);
            return Ok(result);
        }

        [HttpGet("detalle/{id}/reportes")]
        public async Task<IActionResult> _Reports(Guid id, Guid termId)
        {
            var grades = await _gradeService.GetGradesByStudentAndTerm(id, termId);
            var term = await _termService.Get(termId);

            var absences = await _studentSectionService.GetStudentHigherAbsencePercentage(id, termId);
            var model = new ReportViewModel
            {
                HigherGrade = grades.Any() ? grades.OrderByDescending(x => x.Value).FirstOrDefault().Value : -1,
                LowerGrade = grades.Any() ? grades.OrderBy(x => x.Value).FirstOrDefault().Value : -1,
                TermMinGrade = term.MinGrade,
                AbsencePercentage = absences,
                DisapprovedGrades = grades.Where(x => x.Value < term.MinGrade).Count()
            };
            return PartialView(model);
        }
        [HttpGet("detalle/{id}/reportes/ultimos-promedios/get")]
        public async Task<IActionResult> GetStudentAverageGradesReport(Guid id)
        {
            var result = await _studentService.GetAverageGradesByStudentReport(id);
            return Ok(result);
        }

        [HttpGet("detalle/{id}/sesiones")]
        public async Task<IActionResult> _Sessions(Guid id)
        {
            return PartialView();
        }
        [HttpGet("detalle/{id}/sesiones/get")]
        public async Task<IActionResult> GetTutoringSessions(Guid id, Guid termId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _tutoringSessionStudentService.GetStudentSessionsDatatable(sentParameters, id, termId);
            return Ok(result);
        }
        [HttpGet("detalle/{id}/problemas")]
        public async Task<IActionResult> _Problems(Guid id)
        {
            return PartialView();
        }
        [HttpGet("detalle/{id}/problemas/get")]
        public async Task<IActionResult> GetTutoringSessionProblems(Guid id, Guid termId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _tutoringSessionProblemService.GetStudentSessionProblemsDatatable(sentParameters, id, termId);
            return Ok(result);
        }
    }
}
