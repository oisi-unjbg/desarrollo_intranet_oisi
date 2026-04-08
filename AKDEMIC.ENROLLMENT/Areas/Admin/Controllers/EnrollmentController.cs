using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENROLLMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentViewModels;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using Microsoft.AspNetCore.Identity;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.CORE.Options;
using Microsoft.Extensions.Options;
using AKDEMIC.CORE.Services;
using System.IO;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENROLLMENT.ViewModels.PdfViewModels;
using Microsoft.AspNetCore.Hosting;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Mvc.Rendering;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENROLLMENT.Model;
using AKDEMIC.ENROLLMENT.Areas.Student.Models.EnrollmentViewModels;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/matricula")]
    public class EnrollmentController : BaseController
    {
        private IWebHostEnvironment _hostingEnvironment;
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private readonly IAcademicHistoryService _academicHistoryService;
        private readonly IStudentService _studentService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly ITmpEnrollmentService _tmpEnrollmentService;
        private readonly ISectionService _sectionService;
        private readonly IAdminEnrollmentService _adminEnrollmentService;
        private readonly IEnrollmentTurnService _enrollmentTurnService;
        private readonly IEnrollmentReservationService _enrollmentReservationService;
        private readonly IPaymentService _paymentService;
        private readonly AkdemicContext _context;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IAcademicSummariesService _academicSummariesService;
        private readonly IConfigurationService _configurationService;

        public EnrollmentController(
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager,
            IOptions<CloudStorageCredentials> storageCredentials,
            IStudentService studentService,
            ITmpEnrollmentService tmpEnrollmentService,
            ITermService termService,
            IStudentSectionService studentSectionService,
            IAcademicHistoryService academicHistoryService,
            IAcademicYearCourseService academicYearCourseService,
            ISectionService sectionService,
            IAdminEnrollmentService adminEnrollmentService,
            IEnrollmentTurnService enrollmentTurnService,
            IWebHostEnvironment hostingEnvironment,
            IConverter converter,
            IViewRenderService viewRenderService,
            IEnrollmentReservationService enrollmentReservationService,
            IPaymentService paymentService,
            AkdemicContext context,
            IAcademicSummariesService academicSummariesService,
            IConfigurationService configurationService
        ) : base(dataTablesService, userManager, termService)
        {
            _storageCredentials = storageCredentials;
            _academicHistoryService = academicHistoryService;
            _studentService = studentService;
            _studentSectionService = studentSectionService;
            _academicYearCourseService = academicYearCourseService;
            _tmpEnrollmentService = tmpEnrollmentService;
            _sectionService = sectionService;
            _adminEnrollmentService = adminEnrollmentService;
            _enrollmentTurnService = enrollmentTurnService;
            _paymentService = paymentService;
            _hostingEnvironment = hostingEnvironment;
            _dinkConverter = converter;
            _viewRenderService = viewRenderService;
            _enrollmentReservationService = enrollmentReservationService;
            _academicSummariesService = academicSummariesService;
            _context = context;
            _configurationService = configurationService;
        }

        /// <summary>
        /// Vista inicial de la matricula regular de administrador
        /// </summary>
        /// <returns></returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Retorna la lista de alumnos disponibles para matricularse segun los filtros indicados
        /// </summary>
        /// <param name="term">Id del periodo académico</param>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la carrera</param>
        /// <param name="type">Estado del estudiante</param>
        /// <param name="search">Texto a buscar en el código o nombres del alumno</param>
        /// <returns></returns>
        [HttpGet("alumnos/get")]
        public async Task<IActionResult> GetStudents(Guid term, Guid faculty, Guid career, int? type, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentService.GetStudentsWithCreditsDataDatatable(sentParameters, term, faculty, career, type, search, null, User);
            return Ok(result);
        }

        /// <summary>
        /// Retorna una lista de alumnos a mostrar en el Select2 en base al texto ingresado
        /// </summary>
        /// <param name="term">Texto a buscar en el código o nombres del alumno</param>
        /// <returns></returns>
        [HttpGet("buscar")]
        public async Task<IActionResult> Search(string term)
        {
            var students = await _studentService.SearchStudentByTerm(term, null, User, false);
            return Ok(new { items = students });
        }

        /// <summary>
        /// Retorna la lista de cursos matriculados de un alumno en base a su id y periodo académico
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns></returns>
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
        /// Vista de matrícula de un alumno específico
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns></returns>
        [HttpGet("alumno/editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var term = await _termService.GetActiveTerm();
            if (term == null)
                term = new Term();

            var terms = await _termService.GetAll();
            var selectTerms = terms
                .Where(x => x.Status != ConstantHelpers.TERM_STATES.FINISHED)
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Number)
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name,
                    Selected = x.Status == ConstantHelpers.TERM_STATES.ACTIVE
                }).ToList();

            var student = await _studentService.GetStudentWithCareerAndUser(id);

            if (!student.StatusIsActive)
            {
                ErrorToastMessage($"El estudiante {student.User.UserName} tiene estado {student.StatusString.ToUpper()} y no podrá matricularse");
                return RedirectToAction("Index");
            }

            var studentSections = await _studentSectionService.GetAll(id, term.Id);
            var enrollmentTurn = await _enrollmentTurnService.GetByStudentIdAndTerm(id, term.Id);
            var hasCourses = studentSections.Any();

            var maxCredits = enrollmentTurn != null ? enrollmentTurn.CreditsLimit : await _enrollmentTurnService.GetStudentCreditsWithoutTurn(id);
            var credits = await _studentService.GetApprovedCreditsByStudentId(id);

            var enrollmentPeriodFinished = term.EnrollmentEndDate < DateTime.UtcNow || term.EnrollmentStartDate > DateTime.UtcNow;
            if (User.IsInRole(ConstantHelpers.ROLES.SUPERADMIN)) enrollmentPeriodFinished = false;

            var hasLimitExceeded = await _academicHistoryService.IsTryHigherThan(id, 4);

            var isLocked = enrollmentTurn != null && enrollmentTurn.SpecialEnrollment ? false
                : hasLimitExceeded || enrollmentPeriodFinished;

            var hasReservation = await _enrollmentReservationService.ValidateStudentReservationExist(term.Id, id);
            var lastSummary = await _academicSummariesService.GetLastTermSanctionedByStudentId(id);

            var model = new EditViewModel
            {
                Id = student.Id,
                Picture = student.User.Picture,
                FullName = student.User.FullName,
                StudentCode = student.User.UserName,
                Career = student.Career.Name,
                Term = term.Name,
                TermId = term.Id,
                AcademicYear = student.CurrentAcademicYear,
                HasEnrolledCourses = hasCourses,
                MaxCredits = maxCredits,
                Terms = selectTerms,
                Curriculum = student.Curriculum.Code,
                ApprovedCredits = credits,
                CurriculumId = student.CurriculumId,
                IsLockedOut = hasReservation ? true : isLocked,
                AcademicProgram = student.AcademicProgramId.HasValue ? student.AcademicProgram.Name : "",
                CareerNumber = student.CareerNumber,
                //Careers = new List<string>(),
                HasReservation = hasReservation,
                HasTryLimitExceeded = hasLimitExceeded,
                EnrollmentPeriodFinished = enrollmentPeriodFinished,
                LastTerm = lastSummary == null ? "-" : lastSummary.Term.Name,
                Status = ConstantHelpers.Student.States.VALUES.ContainsKey(student.Status) ?
                ConstantHelpers.Student.States.VALUES[student.Status] : "-",
                Condition = ConstantHelpers.Student.Condition.VALUES.ContainsKey(student.Condition) ?
                ConstantHelpers.Student.Condition.VALUES[student.Condition] : "-",
            };

            if (student.Status == ConstantHelpers.Student.States.SANCTIONED)
            {
                model.IsSanctioned = true;
                model.IsLockedOut = true;
            }

            if (student.Status == ConstantHelpers.Student.States.RESIGNATION)
            {
                model.IsResigned = true;
                model.IsLockedOut = true;
            }

            //if (student.CareerNumber != 1)
            //{
            //    var students = await _studentService.GetByDni(student.User.Document);
            //    students = students.OrderBy(x => x.CareerNumber).ToList();

            //    foreach (var item in students)
            //    {
            //        //if (item.Id == student.Id) continue;
            //        model.Careers.Add($"{item.CareerNumber}.- {item.Career.Code} - {item.Career.Name}");
            //    }
            //}

            var enrollmentPaymentMethod = byte.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));
            if (enrollmentPaymentMethod == 2)
            {
                var paymentsPaid = await _paymentService.WereProceduresPaid(student.UserId);
                if (!paymentsPaid) model.ShowProforma = true;
            }

            return View(model);
        }

        /// <summary>
        /// Retorna la lista de cursos disponibles para matricularse de un alumno según el periodo
        /// </summary>
        /// <param name="id">Id del alumno</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns></returns>
        [HttpGet("alumno/{id}/cursos-disponibles")]
        public async Task<IActionResult> GetAvailableCourses(Guid id, Guid? termId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _academicYearCourseService.GetAvailableCoursesStudentDatatable(sentParameters, id, termId);
            return Ok(result);
        }

        /// <summary>
        /// Listado de carreras estudiadas por un alumno y el código de alumno usado
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns></returns>
        [HttpGet("alumno/{id}/carreras")]
        public async Task<IActionResult> GetStudentCareers(Guid id)
        {
            var student = await _studentService.GetStudentWithCareerAndUser(id);

            if (!string.IsNullOrEmpty(student.User.Document))
            {
                var students = await _studentService.GetByDni(student.User.Document);

                var result = students
                    .OrderBy(x => x.CareerNumber)
                    .Select(x => new
                    {
                        number = x.CareerNumber,
                        code = x.User.UserName,
                        career = $"{x.Career.Code} - {x.Career.Name}"
                    })
                    .ToList();

                return Ok(result);
            }

            var resultStudent = new List<object>
            {
                new
                {
                    number = student.CareerNumber,
                    code = student.User.UserName,
                    career = $"{student.Career.Code} - {student.Career.Name}"
                }
            };

            return Ok(resultStudent);
        }

        /// <summary>
        /// Valida si el estudiante podrá matricularse de manera regular segun el número de intento en sus cursos pendientes
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns></returns>
        [HttpGet("alumno/{id}/validar/estado")]
        public async Task<IActionResult> ValidateEnrollment(Guid id)
        {
            //Si tiene algun curso que va a llevar por 5ta vez o mas
            var isLocked = await _academicHistoryService.IsTryHigherThan(id, 4);
            return Ok(isLocked);
        }

        /// <summary>
        /// Retorna la lista de pagos del estudiante relacionados a su matrícula
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns></returns>
        [HttpGet("alumno/{id}/conceptos")]
        public async Task<IActionResult> GetStudentEnrollmentConcepts(Guid id)
        {
            var result = await _paymentService.GetStudentEnrollmentPaymentsDatatable(id);
            return Ok(result);
        }

        /// <summary>
        /// Regenera los pagos de matrícula del alumno según la configuracion de pagos
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet("alumno/{id}/conceptos/actualizar")]
        public async Task<IActionResult> UpdateStudentEnrollmentConcepts(Guid id)
        {
            await _paymentService.UpdateStudentEnrollmentPayments(id);
            return Ok();
        }

        /// <summary>
        /// Obtiene el horario de clases del alumno según los cursos seleccionados
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns></returns>
        [HttpGet("alumno/{id}/horario")]
        public async Task<IActionResult> GetStudentSchedule(Guid id, Guid? termId)
        {
            if (!termId.HasValue || termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                termId = term.Id;
            }
            var result = await _tmpEnrollmentService.GetStudentDataFullCalendar(id, termId.Value);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la lista de cursos seleccionados para la matricula del estudiante
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns></returns>
        [HttpGet("alumno/{id}/cursos")]
        public async Task<IActionResult> GetStudentTmpEnrollments(Guid id, Guid? termId)
        {
            if (!termId.HasValue || termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                termId = term.Id;
            }
            var result = await _tmpEnrollmentService.GetStudentDataDatatableClientSide(id, termId.Value);
            return Ok(result);
        }

        /// <summary>
        /// Retorna la lista de cursos matriculados del alumno para usuarios anónimos
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet("alumno/{id}/cursos-matriculados")]
        public async Task<IActionResult> GetStudentCourses(Guid id, Guid? termId)
        {
            if (!termId.HasValue || termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                termId = term.Id;
            }
            var result = await _studentSectionService.GetStudentSectionDatatableClientSide(id, termId.Value);
            return Ok(result);
        }

        /// <summary>
        /// Vista informativa sobre la matrícula de un estudiante
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <returns></returns>
        [AllowAnonymous]
        [HttpGet("alumno/{studentId}/detalle-cursos-matriculados")]
        public async Task<IActionResult> DetailStudentCourses(Guid studentId)
        {
            var term = await _termService.GetActiveTerm();
            if (term == null)
                term = new Term();

            var student = await _studentService.GetStudentWithCareerAndUser(studentId);
            var studentSections = await _studentSectionService.GetAll(studentId, term.Id);
            var enrollmentTurn = await _enrollmentTurnService.GetByStudentIdAndTerm(studentId, term.Id);
            var hasCourses = studentSections.Any();

            var maxCredits = enrollmentTurn != null ? enrollmentTurn.CreditsLimit : await _enrollmentTurnService.GetStudentCreditsWithoutTurn(studentId);
            var credits = await _studentService.GetApprovedCreditsByStudentId(studentId);


            var model = new EditViewModel
            {
                Id = student.Id,
                Picture = student.User.Picture,
                FullName = student.User.FullName,
                StudentCode = student.User.UserName,
                Career = student.Career.Name,
                Term = term.Name,
                TermId = term.Id,
                AcademicYear = student.CurrentAcademicYear,
                HasEnrolledCourses = hasCourses,
                MaxCredits = maxCredits,
                Curriculum = student.Curriculum.Code,
                ApprovedCredits = credits,
                CurriculumId = student.CurriculumId,
                AcademicProgram = student.AcademicProgramId.HasValue ? student.AcademicProgram.Name : ""
            };

            return View(model);

        }

        /// <summary>
        /// Lista las secciones disponibles de un curso
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <param name="courseId">Id del curso</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns></returns>
        [HttpGet("curso/{courseId}/secciones/{studentId}/{termId}")]
        public async Task<IActionResult> GetCourseSections(Guid studentId, Guid courseId, Guid? termId)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            if (!termId.HasValue || termId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                termId = term.Id;
            }
            var data = await _sectionService.GetStudentAvailableSectionsDatatable(sentParameters, studentId, courseId, termId.Value);

            //var result = GetDataTablePaginationObject(data.coun, data);
            return Ok(data);
        }

        /// <summary>
        /// Obtiene los datos básicos del curso seleccionado
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <param name="courseId">Id del curso</param>
        /// <returns></returns>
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
        /// Crea la matrícula temporal del estudiante en una sección
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <param name="sectionId">Id de la sección</param>
        /// <returns></returns>
        [HttpPost("alumno/seccion/asignar")]
        public async Task<IActionResult> CreateTmpEnrollment(Guid studentId, string sectionId)
        {
            if (string.IsNullOrEmpty(sectionId)) return BadRequest("Debe seleccionar una sección");

            var identifiers = sectionId.Split('|');
            var tmpEnrollment = new TmpEnrollment();

            if (identifiers.Count() == 2)
            {
                tmpEnrollment.SectionId = new Guid(identifiers[0]);
                if (new Guid(identifiers[1]) != Guid.Empty)
                    tmpEnrollment.SectionGroupId = new Guid(identifiers[1]);
                tmpEnrollment.StudentId = studentId;
            }
            else if (identifiers.Count() == 1)
            {
                tmpEnrollment.SectionId = new Guid(identifiers[0]);
                tmpEnrollment.StudentId = studentId;
            }
            else return BadRequest("Ocurrió un error con la sección seleccionada");

            var result = await _tmpEnrollmentService.Insert(tmpEnrollment);

            if (!result.Item1) return BadRequest(result.Item2);
            var section = await _sectionService.GetWithCourseTermCareer(tmpEnrollment.SectionId);
            return Ok(section.CourseTerm.CourseId);
        }

        /// <summary>
        /// Elimina la matrícula temporal del estudiante de una sección 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("alumno/seccion/eliminar")]
        public async Task<IActionResult> DeleteStudentSection(Guid id)
        {
            var tmpEnrollment = await _tmpEnrollmentService.Get(id);
            var section = await _sectionService.GetWithCourseTermCareer(tmpEnrollment.SectionId);

            await _tmpEnrollmentService.DeleteById(id);
            return Ok(section.CourseTerm.CourseId);
        }

        /// <summary>
        /// Confirma la matrícula temporal del estudiante y se registra la matrícula final
        /// </summary>
        /// <param name="model">Modelo con los parámetro de id del estudiante y periodo a confirmar</param>
        /// <returns></returns>
        [HttpPost("alumno/confirmar")]
        public async Task<IActionResult> ConfirmEnrollment(ConfirmViewModel model)
        {
            if (!model.TermId.HasValue || model.TermId == Guid.Empty)
            {
                var term = await _termService.GetActiveTerm();
                model.TermId = term.Id;
            }
            var userId = _userManager.GetUserId(User);
            var result = await _studentSectionService.ConfirmEnrollment(model.Id, model.TermId.Value, userId);

            if (!result.Item1) return BadRequest(result.Item2);

            return Ok();
        }

        /// <summary>
        /// Retorna la lista de observaciones del estudiante
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns></returns>
        [HttpGet("observaciones/{id}")]
        public async Task<IActionResult> GetAdminObservations(Guid id)
        {
            var term = await _termService.GetActiveTerm();
            var paginationParameter = GetDataTablePaginationParameter();
            var result = await _adminEnrollmentService.GetDataDatatableClientSide(id, term.Id);
            return Ok(result);
        }

        /// <summary>
        /// Descarga el archivo adjunto de una observación del estudiante
        /// </summary>
        /// <param name="id">Id de la observación</param>
        /// <returns></returns>
        [HttpGet("observaciones/{id}/descargar")]
        public async Task DownloadAdminEnrollment(Guid id)
        {
            var file = await _adminEnrollmentService.FindById(id);
            string path = file.FileUrl;
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                await storage.TryDownload(mem, "", path);

                // Download file
                var fileName = Path.GetFileName(path);
                var text = $"inline;filename=\"{fileName.Normalize().Replace(' ', '_')}\"";
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }

        /// <summary>
        /// Imprime la ficha de matrícula de un estudiante matriculado
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <param name="pronabec">Indica si será del tipo pronabec o no</param>
        /// <returns></returns>
        [HttpGet("reporte/{studentId}")]
        [HttpGet("reporte/{studentId}/{termId}")]
        public async Task<IActionResult> EnrollmentReport(Guid studentId, Guid termId, bool pronabec = false)
        {
            var enrollmentPaymentMethod = byte.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));

            var urlAbsolute = Url.GenerateLink(nameof(EnrollmentController.DetailStudentCourses), "Enrollment", Request.Scheme, new { studentId });
            var template = await _studentSectionService.GetEnrollmentReportTemplate(studentId, termId, qrUrl: urlAbsolute);

            if (enrollmentPaymentMethod == 2)
            {
                var student = await _studentService.Get(studentId);
                var paymentsPaid = await _paymentService.WereProceduresPaid(student.UserId);

                if (!paymentsPaid)
                {
                    var title = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PROFORMA_TITLE_TEXT);
                    var footer = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PROFORMA_FOOTER_TEXT);

                    var model = new ProformaViewModel
                    {
                        AdmissionTerm = template.AdmissionTerm,
                        StudentName = template.StudentName,
                        StudentCode = template.StudentCode,
                        SchoolName = template.SchoolName,
                        Semester = template.Semester,
                        TitleText = title,
                        FooterText = footer,
                        PrintingDate = DateTime.Now.ToString("dd/MM/yyyy")
                    };
                    model.InstitutionLogo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

                    model.Courses = template.Courses
                        .Select(tmp => new ProformaCourseViewModel
                        {
                            Cicle = tmp.AcademicYear,
                            Credits = tmp.Credits,
                            CourseCode = tmp.CourseCode,
                            CourseName = tmp.CourseName,
                            Section = tmp.Section,
                            Times = int.Parse(tmp.Try)
                        })
                        .ToList();
                    model.Courses = model.Courses.OrderBy(x => x.Cicle).ThenBy(x => x.CourseCode).ToList();


                    model.Procedures = new List<ProformaProcedureViewModel>();
                    var term = await _termService.GetActiveTerm();

                    var payments = await _context.Payments
                        .Where(x => x.TermId == term.Id && x.UserId == student.UserId && (x.Type == CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.ENROLLMENT || x.Type == CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT))
                        .IgnoreQueryFilters()
                        .Select(x => new
                        {
                            procedureId = x.ConceptId,
                            name = x.Description,
                            cost = x.Total
                        }).ToListAsync();

                    var result = payments
                        .Select(x => new ProformaProcedureViewModel
                        {
                            Name = x.name,
                            Cost = x.cost
                        }).ToList();

                    model.Procedures.AddRange(result);

                    var globalSettings2 = new DinkToPdf.GlobalSettings
                    {
                        DPI = 290,
                        ColorMode = DinkToPdf.ColorMode.Color,
                        Orientation = DinkToPdf.Orientation.Portrait,
                        PaperSize = DinkToPdf.PaperKind.A4,
                        Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 }
                    };
                    var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Student/Views/Enrollment/Proforma.cshtml", model);
                    var cssPtah = Path.Combine(_hostingEnvironment.WebRootPath, @"css/pages/pdf/enrollmentreport.css");

                    var objectSettings2 = new DinkToPdf.ObjectSettings
                    {
                        PagesCount = true,
                        HtmlContent = viewToString,
                        WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = cssPtah },
                    };

                    var pdf2 = new DinkToPdf.HtmlToPdfDocument()
                    {
                        GlobalSettings = globalSettings2,
                        Objects = { objectSettings2 }
                    };
                    var fileByte2 = _dinkConverter.Convert(pdf2);

                    HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                    return File(fileByte2, "application/pdf", $"{model.StudentCode} Proforma Matricula.pdf");
                }
            }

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
                Margins = margin,
                DPI = 290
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

            return File(fileByte, "application/pdf", $"{template.StudentCode} Ficha Matricula.pdf");
        }

        /// <summary>
        /// Imprime la ficha de cursos extraordinarios del estudiante
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <param name="termId">Id del periodo académico</param>
        /// <returns></returns>
        [HttpGet("reporte/extraordinario/{studentId}")]
        [HttpGet("reporte/extraordinario/{studentId}/{termId}")]
        public async Task<IActionResult> EnrollmentExtraordinaryReport(Guid studentId, Guid termId)
        {
            var template = await _studentSectionService.GetEnrollmentReportTemplate(studentId, termId, isExtraordinaryReport: true);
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
                Margins = margin,
                DPI = 290
            };

            DinkToPdf.ObjectSettings objectSettings;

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

            //HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            //return File(fileByte, "application/pdf", "Reporte matricula.pdf");
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Retorna el historial académico del alumno y los cursos pendientes segun su malla
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns></returns>
        [HttpGet("alumno/{id}/historial-academico")]
        public async Task<IActionResult> GetCurriculumCourses(Guid id)
        {

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _academicYearCourseService.GetCurriculumCoursesDatatable(sentParameters, id);

            return Ok(result);
        }

        private byte[] GenerateQR(string informationQR)
        {
            var qr = $"{informationQR}";
            var qrGenerator = new QRCoder.QRCodeGenerator();
            var qrCodeData = qrGenerator.CreateQrCode(qr, QRCoder.QRCodeGenerator.ECCLevel.Q);
            var qrCode = new QRCoder.PngByteQRCode(qrCodeData);
            //var stream = new MemoryStream();
            //qrCode.GetGraphic(5).Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
            ////System.IO.File.WriteAllBytes("D:\\QR.png",imageBytes);
            //return stream.ToArray();
            return qrCode.GetGraphic(5);
        }
    }
}
