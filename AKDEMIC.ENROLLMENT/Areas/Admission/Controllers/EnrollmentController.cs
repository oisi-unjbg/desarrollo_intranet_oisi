using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.CareerViewModels;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.ReportStudentAdmittedViewModels;
using AKDEMIC.ENROLLMENT.Areas.Admission.Models.EnrollmentViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using DinkToPdf;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace AKDEMIC.ENROLLMENT.Areas.Admission.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR)]
    [Area("Admission")]
    [Route("matricula/admision")]
    public class EnrollmentController : BaseController
    {
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private IWebHostEnvironment _hostingEnvironment;
        private readonly ICareerService _careerService;
        private readonly IStudentService _studentService;
        private readonly IEntrantEnrollmentService _entrantEnrollmentService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly ICourseTermService _courseTermService;
        private readonly ISectionService _sectionService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly IClassScheduleService _classScheduleService;
        private readonly ITmpEnrollmentService _tmpEnrollmentService;
        public EnrollmentController(UserManager<ApplicationUser> userManager, IConverter dinkConverter, IViewRenderService viewRenderService, IWebHostEnvironment environment,
            ITermService termService, IDataTablesService dataTablesService,
            ICareerService careerService,
            IStudentService studentService,
            IEntrantEnrollmentService entrantEnrollmentService,
            IAcademicYearCourseService academicYearCourseService,
            ICourseTermService courseTermService,
            ISectionService sectionService,
            IStudentSectionService studentSectionService,
            IClassScheduleService classScheduleService,
            ITmpEnrollmentService tmpEnrollmentService) : base(
            userManager, termService, dataTablesService)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
            _careerService = careerService;
            _studentService = studentService;
            _entrantEnrollmentService = entrantEnrollmentService;
            _academicYearCourseService = academicYearCourseService;
            _courseTermService = courseTermService;
            _sectionService = sectionService;
            _studentSectionService = studentSectionService;
            _classScheduleService = classScheduleService;
            _tmpEnrollmentService = tmpEnrollmentService;
        }

        /// <summary>
        /// Retorna la vista inicial del controlador
        /// </summary>
        /// <returns>Index del controlador</returns>
        public async Task<IActionResult> Index()
        {
            //var admissionType = await GetConfigurationValue(ConstantHelpers.CONFIGURATION.ADMISSION);
            var term = await _termService.GetActiveTerm();

            if (term == null)
                return View("ErrorMessage", "No presenta un periodo académico activo, no se puede realizar la matrícula");

            var test1 = term.EnrollmentStartDate <= DateTime.Today;
            var test2 = DateTime.Today <= term.EnrollmentEndDate;

            var model = new IndexViewModel
            {
                Term = term.Name,
                IsEnrollmentPhase = term.EnrollmentStartDate <= DateTime.Today && DateTime.Today <= term.EnrollmentEndDate
            };

            //return (admissionType != null && int.Parse(admissionType) == 1) ? View("RegularEnrollment", model) : View(model);
            return View(model);
        }
        /// <summary>
        /// Retorna la lista de escuelas disponibles para matricular según la información del usuario
        /// </summary>
        /// <returns>Objeto con la lista de escuelas</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetCareers()
        {
            var term = await GetActiveTerm();

            if (DateTime.Today < term.EnrollmentStartDate || term.EnrollmentEndDate < DateTime.Today) return BadRequest("No se encuentra dentro del periodo de matrícula");
            var userId = _userManager.GetUserId(User);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _careerService.GetCareersDatatable(sentParameters, term.Id, User, userId);

            return Ok(result);
        }

        [HttpGet("carrera/alumnos/get")]
        public async Task<IActionResult> GetCareerStudents(Guid careerId)
        {
            var termId = await GetActiveTermId();
            if (!termId.HasValue)
                return BadRequest("No presenta periodo académico activo");

            var result = await _studentService.GetEntrantStudentsEnrolledDatatable(careerId, termId.Value, string.Empty);
            return Ok(result);
        }

        /// <summary>
        /// Retorna la lista de escuelas de una facultad específica
        /// </summary>
        /// <param name="facultyId">Id de la facultad</param>
        /// <returns>Obbjeto con la lista de escuelas</returns>
        [HttpGet("get/{facultyId}")]
        public async Task<IActionResult> GetCareers(Guid facultyId)
        {
            var term = await GetActiveTerm();

            if (DateTime.Today < term.EnrollmentStartDate || term.EnrollmentEndDate < DateTime.Today) return BadRequest("No se encuentra dentro del periodo de matrícula");

            var userId = _userManager.GetUserId(User);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _careerService.GetCareers2Datatable(sentParameters, term.Id, User, userId, facultyId);

            return Ok(result);
        }

        /// <summary>
        /// Retorna la lista completa de estudiantes ingresantes con su información de cursos matriculados
        /// </summary>
        /// <returns>Objeto con la lista de estudiantes</returns>
        [HttpGet("alumnos/get")]
        public async Task<IActionResult> GetStudents()
        {
            var term = await GetActiveTerm();

            var result = await _studentService.GetAllStudentWithData(term.Id);

            return Ok(result);
        }

        /// <summary>
        /// Retorna la lista de ingresantes de una escuela
        /// </summary>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Listado de estudiantes</returns>
        [HttpGet("alumnos/get/{careerId}")]
        public async Task<IActionResult> GetPostulants(Guid careerId)
        {
            var term = await GetActiveTerm();

            var result = await _studentService.GetAllPostulants(term.Id, careerId, CORE.Helpers.ConstantHelpers.Student.States.ENTRANT);

            return Ok(result);
        }
        /// <summary>
        /// Método para inicializar el proceso de matrícula de una escuela, los ingresantes serán matriculados al azar en las diferentes secciones disponibles
        /// </summary>
        /// <param name="model">Objeto con la información de la escuela</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("iniciar")]
        public async Task<IActionResult> CreateSections(NewEnrollmentViewModel model)
        {
            var termId = await GetActiveTermId();

            if (!termId.HasValue)
                return BadRequest("No presenta periodo académico activo");

            if ((await _entrantEnrollmentService.GetAllEntrantEnrollments()).Any(ee =>
                ee.CareerId == model.CareerId && ee.TermId == termId))
                return BadRequest("Ya se ha iniciado un proceso de matrícula");

            //obtener estudiantes y ordenarlos
            var qry = _studentService.GetStudentOrdered(CORE.Helpers.ConstantHelpers.Student.States.ENTRANT, model.CareerId);
            qry = model.SortBy == 1 ? qry.OrderBy(p => Guid.NewGuid()) : qry.OrderBy(p => p.User.PaternalSurname).ThenBy(p => p.User.MaternalSurname).ThenBy(p => p.User.Name);
            var students = await qry.ToListAsync();

            //Asumimos que todos tienen la misma curricula por ahora
            var curriculums = students.Select(x => x.CurriculumId).ToHashSet();

            foreach (var curriculum in curriculums)
            {
                var academicYearCourses = await _academicYearCourseService.GetAcademicYearsByCurriculumIdAndAcademicYear(curriculum, 1);

                if (academicYearCourses.Count() == 0)
                    return BadRequest("La malla curricular no presenta cursos de primer ciclo");

                foreach (var course in academicYearCourses)
                {
                    var courseTerm = await _courseTermService.GetFirstByCourseAndeTermId(course.CourseId, termId.Value);

                    //validar que exista CourseTerm
                    if (courseTerm == null)
                        return BadRequest("Debe realizar la gestión del curso y sus secciones antes de realizar la matrícula");
                }
            }

            var observations = new List<string>();
            var studentSections = new List<StudentSection>();
            var tmpEnrollments = new List<TmpEnrollment>();

            foreach (var curriculum in curriculums)
            {
                var courses = await _academicYearCourseService.GetAcademicYearsByCurriculumIdAndAcademicYear(curriculum, 1);

                foreach (var course in courses)
                {
                    var sections = await _sectionService.GetSectionWithStudentSection(course.CourseId, termId);

                    sections.ForEach(x => x.StudentsCount = x.StudentSections.Count);

                    var currentSection = 0;
                    var studentsToEnroll = students.Where(x => x.CurriculumId == curriculum).ToList();

                    foreach (var student in studentsToEnroll)
                    {
                        var enrolled = false;
                        var sectionTries = 0;
                        var sectionIndex = currentSection;

                        while (!enrolled && sectionTries < sections.Count)
                        {
                            var section = sections[sectionIndex];
                            var vacancies = sections[sectionIndex].Vacancies - sections[sectionIndex].StudentsCount;

                            if (vacancies > 0)
                            {
                                //var intersection = studentSections
                                //   .Where(ss => ss.StudentId == student.Id && ss.Section.CourseTerm.Term.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE && ss.Section.CourseTermId != section.CourseTermId)
                                //   .Any(ss => ss.Section.ClassSchedules
                                //       .Any(cs => section.ClassSchedules
                                //           .Any(scs => scs.WeekDay == cs.WeekDay && ((scs.StartTime <= cs.StartTime && cs.StartTime < scs.EndTime) || (scs.StartTime < cs.EndTime && cs.EndTime <= scs.EndTime) || (cs.StartTime <= scs.EndTime && scs.EndTime < cs.EndTime) || (cs.StartTime < scs.EndTime && scs.EndTime <= cs.EndTime)))
                                //       )
                                //   );

                                //if (!intersection)
                                //{
                                studentSections.Add(new StudentSection
                                {
                                    SectionId = section.Id,
                                    StudentId = student.Id
                                });

                                tmpEnrollments.Add(new TmpEnrollment
                                {
                                    SectionId = section.Id,
                                    StudentId = student.Id
                                });

                                sections[sectionIndex].StudentsCount++;
                                enrolled = true;
                                //}
                            }

                            sectionIndex++;
                            sectionTries++;
                            if (sectionIndex >= sections.Count) sectionIndex = 0;
                        }

                        currentSection++;

                        if (currentSection >= sections.Count)
                            currentSection = 0;

                        if (!enrolled)
                            observations.Add($"El estudiante {student.User.UserName} no pudo matricularse en el curso {course.Course.FullName}");
                    }
                }
            }

            if (studentSections.Any())
            {
                await _studentSectionService.InsertSeveral(studentSections);
                await _tmpEnrollmentService.InsertRange(tmpEnrollments);
            }

            //var curriculum = students.FirstOrDefault().CurriculumId;

            //var coursesIds = await _academicYearCourseService.GetCourseId(model.CareerId, curriculum);

            //if (coursesIds.Count() == 0) return BadRequest("La malla curricular no presenta cursos de primer ciclo");

            //foreach (var courseId in coursesIds)
            //{
            //    var courseTerm = await _courseTermService.GetcourseTermEnrollemtn(courseId, termId);

            //    //validar que exista CourseTerm
            //    if (courseTerm == null) return BadRequest("Debe realizar la gestión del curso y sus secciones antes de realizar la matrícula");
            //}


            //var observations = new List<string>();

            //PROPUESTA UNO
            //foreach (var student in students)
            //{
            //    var studentSections = new List<StudentSection>();

            //    foreach (var courseId in coursesIds)
            //    {
            //        var enrolled = false;

            //        var sections = await _context.Sections
            //            .Where(s => s.CourseTerm.TermId == termId &&
            //                    s.CourseTerm.CourseId == courseId &&
            //                    s.StudentSections.Count < s.Vacancies).ToListAsync();
            //        var availableSectionsCount = sections.Count;

            //        var sectionOrder = 0;

            //        while (!enrolled && sectionOrder < sections.Count)
            //        {
            //            var section = sections[sectionOrder];
            //            var vacancies = section.Vacancies;

            //            if (vacancies > 0)
            //            {
            //                var intersection = studentSections
            //                   .Where(ss => ss.StudentId == student.Id && ss.Section.CourseTerm.Term.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE && ss.Section.CourseTermId != section.CourseTermId)
            //                   .Any(ss => ss.Section.ClassSchedules
            //                       .Any(cs => section.ClassSchedules
            //                           .Any(scs => scs.WeekDay == cs.WeekDay && ((scs.StartTime <= cs.StartTime && cs.StartTime < scs.EndTime) || (scs.StartTime < cs.EndTime && cs.EndTime <= scs.EndTime) || (cs.StartTime <= scs.EndTime && scs.EndTime < cs.EndTime) || (cs.StartTime < scs.EndTime && scs.EndTime <= cs.EndTime)))
            //                       )
            //                   );

            //                if (!intersection)
            //                {
            //                    studentSections.Add(new StudentSection
            //                    {
            //                        SectionId = section.Id,
            //                        StudentId = student.Id
            //                    });

            //                    enrolled = true;
            //                }
            //            }

            //            sectionOrder++;
            //        }

            //        if (!enrolled)
            //        {
            //            //guardar alumno q no se pudo matricular automaticamente
            //            observations.Add($"El estudiante {student.User.UserName} no pudo matricularse en el curso {courseId}");
            //        }
            //    }

            //    if (studentSections.Any())
            //    {
            //        await _context.StudentSections.AddRangeAsync(studentSections);
            //        await _context.SaveChangesAsync();
            //    }
            //}

            //var courses = await _academicYearCourseService.GetCourseEnrollment(model.CareerId, 1);

            ////PROPUESTA DOS
            //foreach (var course in courses)
            //{
            //    var sections = await _sectionService.GetSectionWithStudentSection(course.CourseId, termId);

            //    sections.ForEach(x => x.StudentsCount = x.StudentSections.Count);

            //    var currentSection = 0;

            //    var studentSections = new List<StudentSection>();

            //    var studentsToEnroll = students;

            //    foreach (var student in students)
            //    {
            //        var enrolled = false;
            //        var sectionTries = 0;
            //        var sectionIndex = currentSection;

            //        while (!enrolled && sectionTries < sections.Count)
            //        {
            //            var section = sections[sectionIndex];
            //            var vacancies = sections[sectionIndex].Vacancies - sections[sectionIndex].StudentsCount;

            //            if (vacancies > 0)
            //            {
            //                var intersection = studentSections
            //                   .Where(ss => ss.StudentId == student.Id && ss.Section.CourseTerm.Term.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE && ss.Section.CourseTermId != section.CourseTermId)
            //                   .Any(ss => ss.Section.ClassSchedules
            //                       .Any(cs => section.ClassSchedules
            //                           .Any(scs => scs.WeekDay == cs.WeekDay && ((scs.StartTime <= cs.StartTime && cs.StartTime < scs.EndTime) || (scs.StartTime < cs.EndTime && cs.EndTime <= scs.EndTime) || (cs.StartTime <= scs.EndTime && scs.EndTime < cs.EndTime) || (cs.StartTime < scs.EndTime && scs.EndTime <= cs.EndTime)))
            //                       )
            //                   );

            //                if (!intersection)
            //                {
            //                    studentSections.Add(new StudentSection
            //                    {
            //                        SectionId = section.Id,
            //                        StudentId = student.Id
            //                    });

            //                    sections[sectionIndex].StudentsCount++;

            //                    enrolled = true;
            //                }
            //            }

            //            sectionIndex++;
            //            sectionTries++;
            //            if (sectionIndex >= sections.Count) sectionIndex = 0;
            //        }

            //        currentSection++;
            //        if (currentSection >= sections.Count) currentSection = 0;
            //        if (!enrolled) observations.Add($"El estudiante {student.User.UserName} no pudo matricularse en el curso {course.Course.FullName}");
            //    }

            //    if (studentSections.Any())
            //    {
            //        await _studentSectionService.InsertSeveral(studentSections);
            //    }
            //}

            await _entrantEnrollmentService.InsertEntrantEnrollment(new EntrantEnrollment
            {
                CareerId = model.CareerId,
                TermId = termId.Value
            });


            return Ok();

        }
        /// <summary>
        /// Retorna la vista con la lista de ingresantes matriculados de la escuela indicada
        /// </summary>
        /// <param name="id">Id de la escuela</param>
        /// <returns>Vista de ingresantes matriculados de la escuela</returns>
        [HttpGet("alumnos/{id}")]
        public async Task<IActionResult> Students(Guid id)
        {
            var termId = await GetActiveTermId();

            var model = (await _entrantEnrollmentService.GetAllWithData(id, termId))
                .Select(ee => new StudentsViewModel
                {
                    TermId = ee.TermId,
                    Term = ee.Term.Name,
                    CareerId = ee.CareerId,
                    Career = ee.Career.Name,
                    Faculty = ee.Career.Faculty.Name
                }).FirstOrDefault();

            return View(model);
        }
        /// <summary>
        /// Retorna la lista de ingresantes de la escuela indicada matriculados en el periodo actual
        /// </summary>
        /// <param name="id">Id de la escuela</param>
        /// <returns>Lista de ingresantes matriculados</returns>
        [HttpGet("alumnos/{id}/get")]
        public async Task<IActionResult> GetStudents(Guid id, string search)
        {
            var termId = await GetActiveTermId();
            if (!termId.HasValue)
                return BadRequest("No presenta periodo académico activo");

            var result = await _studentService.GetEntrantStudentsEnrolledDatatable(id, termId.Value, search);
            return Ok(result);
        }
        /// <summary>
        /// Retorna el detalle de cursos matriculados de uno de los ingresantes
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Objeto con los cursos matriculados</returns>
        [HttpGet("alumnos/detalle/{id}")]
        public async Task<IActionResult> StudentSectionsDetail(Guid id)
        {
            var termId = await GetActiveTermId();

            var result = await _studentSectionService.GetStudnetSectionDetail(id, termId);


            return Ok(result);
        }
        /// <summary>
        /// Retorna la vista de edición de matrícula de un ingresante específico
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Vista de matrícula de estudiante</returns>
        [HttpGet("alumnos/editar/{id}")]
        public async Task<IActionResult> EditStudentSections(Guid id)
        {
            var model = (await _studentService.GetAllStudentWithDataIn(id))
                .Select(s => new EditStudentViewModel
                {
                    CareerId = s.CareerId,
                    Career = s.Career.Name,
                    StudentId = s.Id,
                    StudentName = s.User.FullName,
                    Faculty = s.Career.Faculty.Name
                }).FirstOrDefault();

            return View(model);
        }
        /// <summary>
        /// Retorna el horario del estudiante según su matrícula en formato FullCalendar
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Objeto con la información del horario</returns>
        [HttpGet("alumnos/editar/{id}/horario")]
        public async Task<IActionResult> GetStudentSchedule(Guid id)
        {
            var termId = await GetActiveTermId();
            var result = await _classScheduleService.GetStudentScheduleEnrollment(id, termId);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de cursos disponibles para el estudiantes indicando tambien los cursos matriculados
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Lista de cursos disponibles</returns>
        [HttpGet("alumnos/editar/{id}/cursos")]
        public async Task<IActionResult> GetStudentCourses(Guid id)
        {
            var termId = await GetActiveTermId();
            var student = await _studentService.Get(id);
            var qry = await _academicYearCourseService.GetStudentCourse(student.CareerId, id, termId);
            return Ok(qry);
        }
        /// <summary>
        /// Retorna la lista de secciones del curso indicado, se mostrará tambien si existen cruces o esta seleccionada
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <param name="courseId">Id del curso</param>
        /// <returns>Lista de secciones</returns>
        [HttpGet("alumnos/editar/{studentId}/curso/{courseId}/secciones")]
        public async Task<IActionResult> GetCourseSections(Guid studentId, Guid courseId)
        {
            var termId = await GetActiveTermId();
            //var studentSchedules = await _classScheduleService.GetStudentSchedules(studentId, termId);
            //var result = await _sectionService.GetCoruseSections(studentSchedules, studentId, courseId, termId);

            var sentParameters = _dataTablesService.GetSentParameters();
            var data = await _sectionService.GetStudentAvailableSectionsDatatable(sentParameters, studentId, courseId, termId.Value);

            return Ok(data);
        }
        /// <summary>
        /// Método para registrar la matrícula del estudiante en la sección indicada
        /// </summary>
        /// <param name="id">Id de la sección</param>
        /// <param name="StudentId">Id del estudiante</param>
        /// <returns></returns>
        [HttpPost("alumnos/editar/curso/secciones")]
        public async Task<IActionResult> CreateStudentSection(Guid id, Guid StudentId)
        {
            var section = await _sectionService.GetStudentSectionWithClassCourse(id);

            var usedCredits = await _studentSectionService.GetUsedCredits(StudentId, CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE, section.CourseTermId);
            //VALIDAR
            if (usedCredits + section.CourseTerm.Course.Credits > 18) return BadRequest("Excede el máximo de créditos disponibles");

            var vacancies = section.Vacancies - section.StudentSections.Count;
            if (vacancies <= 0) return BadRequest("La sección no presenta vacantes disponibles");

            var intersection = await _studentSectionService.GetIntersection(StudentId, ConstantHelpers.TERM_STATES.ACTIVE, section.CourseTermId, section.ClassSchedules);
            if (intersection) return BadRequest("Presenta un cruce con otro curso");

            var activeSections = await _studentSectionService.GetActiveSections(section.CourseTermId, StudentId);
            if (activeSections.Count != 0) await _studentSectionService.DeleteRange(activeSections);

            var studentSection = new StudentSection
            {
                SectionId = id,
                StudentId = StudentId
            };

            await _studentSectionService.Insert(studentSection);

            var tmpEnrollment = new TmpEnrollment
            {
                SectionId = id,
                StudentId = StudentId
            };

            await _tmpEnrollmentService.Insert(tmpEnrollment);

            return Ok();
        }
        /// <summary>
        /// Genera el reporte en formato PDF de todos los cursos matriculados por cada ingresante de una escuela específica
        /// </summary>
        /// <param name="careerId">Id de la escuela</param>
        /// <returns>Documento PDF</returns>
        [Route("reporteIngresantesMatriculados/{careerId}")]
        public async Task<IActionResult> DetailReportInscriptionPdf(Guid careerId)
        {
            try
            {
                var listStudentCourses = (await _studentSectionService.GetAllWithDataByCareerAndStatus(careerId, ConstantHelpers.TERM_STATES.ACTIVE))
                    .Select(x => new StudentCoursesViewModel
                    {
                        Code = x.Student.User.UserName,
                        FullName = $"{x.Student.User.PaternalSurname} {x.Student.User.MaternalSurname} {x.Student.User.Name}",
                        Year = "1",
                        Cicle = "01",
                        Course = x.Section.CourseTerm.Course.Code,
                        Section = x.Section.Code,
                        NameCourse = x.Section.CourseTerm.Course.Name,
                        Credits = x.Section.CourseTerm.Course.Credits
                    }).ToList();

                var termsName = (await _termService.GetTermsStatus(ConstantHelpers.TERM_STATES.ACTIVE))
                    .Select(x => new
                    {
                        title = x.Name
                    }).FirstOrDefault();

                var career = (await _careerService.GetCareerFacultyById(careerId))
                    .Select(x => new CareerViewModel
                    {
                        Name = x.Name,
                        Faculty = new Faculty { Name = x.Faculty.Name }
                    }).FirstOrDefault();

                var Settings = new GlobalSettings
                {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 10, Bottom = 0, Left = 0, Right = 10 },
                };
                var img = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");
                var model = new StudentAdmittedViewModel
                {
                    ListStudentCourses = listStudentCourses,
                    Logo = img,
                    TermName = termsName.title,
                    Career = career,
                };
                var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Pdf/ReportInscriptionStudent.cshtml", model);
                var cssPtah = Path.Combine(_hostingEnvironment.WebRootPath, @"css/pages/pdf/inscriptionreport.css");


                var objectSettings = new ObjectSettings()
                {
                    PagesCount = true,
                    HtmlContent = viewToString,
                    WebSettings =
                    {
                        DefaultEncoding = "utf-8",
                        UserStyleSheet = cssPtah
                    }
                };

                var pdf = new HtmlToPdfDocument()
                {
                    GlobalSettings = Settings,
                    Objects = { objectSettings }
                };

                var fileByte = _dinkConverter.Convert(pdf);

                HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

                return File(fileByte, "application/pdf", "Reporte de estudiantes matriculados.pdf");
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        /// <summary>
        /// Método para eliminar la matrícula del estudiante en la sección indicada
        /// </summary>
        /// <param name="id">Id de la matrícula en la sección</param>
        /// <returns></returns>
        [HttpPost("alumnos/editar/curso/secciones/eliminar")]
        public async Task<IActionResult> DeleteStudentSection(Guid id)
        {
            var studentSection = await _studentSectionService.Get(id);
            var tmpEnrollments = await _tmpEnrollmentService.GetByStudentAndSection(studentSection.StudentId, studentSection.SectionId);

            if (studentSection != null)
                await _studentSectionService.Delete(studentSection);

            if (tmpEnrollments != null)
                await _tmpEnrollmentService.Delete(tmpEnrollments);

            return Ok();
        }
        /// <summary>
        /// Método para finalizar la matrícula de ingresantes de una escuela profesional. Una vez finalizado ya no podrán realizarse cambios
        /// </summary>
        /// <param name="id">Id de la escuela profesional</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("finalizar")]
        public async Task<IActionResult> FinishEnrollment(Guid id)
        {
            var termId = await GetActiveTermId();

            var enrollment = await _entrantEnrollmentService.GetEnrollmentByTermidAndCareerId(id, termId);

            if (enrollment == null)
            {
                return BadRequest("Información inválida");
            }

            if (enrollment.Finished)
            {
                return BadRequest("Ya finalizó la matrícula de esta escuela");
            }

            enrollment.Finished = true;

            await _entrantEnrollmentService.UpdateEntrantEnrollment(enrollment);

            return Ok();
        }

    }
}
