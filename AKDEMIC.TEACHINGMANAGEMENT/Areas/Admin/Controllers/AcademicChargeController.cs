using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Templates.Section;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Templates.ClassSchedule;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.AcademicChangeViewMdel;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using AKDEMIC.TEACHINGMANAGEMENT.Model;
using ClosedXML.Excel;
using DinkToPdf;
using DinkToPdf.Contracts;
using iTextSharp.text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NuGet.Packaging;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management.Automation;
using System.Reflection;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," +
        ConstantHelpers.ROLES.CAREER_DIRECTOR + "," +
        ConstantHelpers.ROLES.DEAN + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.MANAGEMENT_SUPPORT + "," +
        ConstantHelpers.ROLES.ACADEMIC_ASSISTANT + "," +
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY + "," +
        ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," +
        ConstantHelpers.ROLES.ACADEMIC_RECORD + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_COORDINATOR + "," +
        ConstantHelpers.ROLES.OTI_SUPPORT + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_GENERAL)]
    [Area("Admin")]
    [Route("admin/academiccharge")]
    public class AcademicChargeController : BaseController
    {
        private readonly AppCustomSettings _appConfig;
        private readonly AkdemicContext _context;
        private readonly IConverter _dinkConverter;
        private readonly IFacultyService _facultyService;
        private readonly ITextSharpService _textSharpService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IViewRenderService _viewRenderService;
        private readonly ITeacherService _teacherService;
        private readonly IUserService _userService;
        private readonly IExtraTeachingLoadService _extraTeachingLoadService;
        private readonly ICareerService _careerService;
        private readonly IWorkerLaborInformationService _workerLaborInformationService;
        private readonly IWorkerLaborConditionService _workerLaborConditionService;
        private readonly IWorkerLaborCategoryService _workerLaborCategoryService;
        private readonly IAcademicDepartmentService _academicDepartmentService;
        private readonly ITeacherScheduleService _teacherScheduleService;
        private readonly IClassScheduleService _classScheduleService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly ISectionService _sectionService;
        private readonly ITeacherSectionService _teacherSectionService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ITeacherAcademicChargeService _teacherAcademicChargeService;
        private readonly INonTeachingLoadService _nonTeachingLoadService;
        private readonly IDataTablesService _dataTablesService;
        protected ReportSettings _reportSettings;

        public AcademicChargeController(
            IOptions<AppCustomSettings> optionsAccessor,
            AkdemicContext context,
            IConverter dinkConverter,
            IFacultyService facultyService,
            ITextSharpService textSharpService,
            IWebHostEnvironment environment,
            IViewRenderService viewRenderService,
            UserManager<ApplicationUser> userManager,
            ITermService termService,
            ITeacherService teacherService, IDataTablesService dataTablesService,
            IUserService userService,
            IExtraTeachingLoadService extraTeachingLoadService,
            ICareerService careerService,
            IWorkerLaborInformationService workerLaborInformationService,
            IWorkerLaborConditionService workerLaborConditionService,
            IWorkerLaborCategoryService workerLaborCategoryService,
            IAcademicDepartmentService academicDepartmentService,
            ITeacherScheduleService teacherScheduleService,
            IClassScheduleService classScheduleService,
            IAcademicYearCourseService academicYearCourseService,
            ISectionService sectionService,
            INonTeachingLoadService nonTeachingLoadService,
            IConfigurationService configurationService,
            ITeacherSectionService teacherSectionService,
            IWebHostEnvironment webHostEnvironment,
            ITeacherAcademicChargeService teacherAcademicChargeService,
            IOptionsSnapshot<ReportSettings> reportSettings
        ) : base(userManager, termService, configurationService)
        {
            _careerService = careerService;
            _context = context;
            _dinkConverter = dinkConverter;
            _facultyService = facultyService;
            _textSharpService = textSharpService;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
            _teacherService = teacherService;
            _userService = userService;
            _extraTeachingLoadService = extraTeachingLoadService;
            _workerLaborInformationService = workerLaborInformationService;
            _workerLaborConditionService = workerLaborConditionService;
            _workerLaborCategoryService = workerLaborCategoryService;
            _academicDepartmentService = academicDepartmentService;
            _teacherScheduleService = teacherScheduleService;
            _classScheduleService = classScheduleService;
            _academicYearCourseService = academicYearCourseService;
            _sectionService = sectionService;
            _teacherSectionService = teacherSectionService;
            _webHostEnvironment = webHostEnvironment;
            _teacherAcademicChargeService = teacherAcademicChargeService;
            _nonTeachingLoadService = nonTeachingLoadService;
            _dataTablesService = dataTablesService;
            if (optionsAccessor == null) throw new ArgumentNullException(nameof(optionsAccessor));
            _appConfig = optionsAccessor.Value;
            _reportSettings = reportSettings.Value;
        }

        #region --- JSON ---

        /// <summary>
        /// Listado de docentes en base a su condición(opcional).
        /// </summary>
        /// <param name="id">codigo de la condición.</param>
        /// <returns>Retorna el 
        /// 
        /// para su uso en la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetTeachers(Guid termId, Guid? careerId, byte? status, string search, Guid? academicDepartmentId, byte? sex, bool viewAll)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var term = new Term();
            if (termId == Guid.Empty)
                term = await _termService.GetActiveTerm();
            else
                term = await _termService.Get(termId);
            if (term == null)
                term = new Term();

            if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_COORDINATOR) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_SECRETARY))
            {
                var user = await _userService.GetUserByClaim(User);
                var result = await _teacherService.GetAllByTermandCareer2(sentParameters, term.Id, careerId, user.Id, status, search, academicDepartmentId, null, sex, viewAll);
                return Ok(result);
            }
            if (User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN_SECRETARY))
            {
                var resultdean = await _teacherService.GetAllByTermandCareer2(sentParameters, term.Id, careerId, null, status, search, academicDepartmentId, User, sex, viewAll);
                return Ok(resultdean);
            }

            var result2 = await _teacherService.GetAllByTermandCareer2(sentParameters, term.Id, careerId, null, status, search, academicDepartmentId, null, sex, viewAll);
            return Ok(result2);
        }

        [HttpGet("get-excel")]
        public async Task<IActionResult> DownloadExcel(Guid termId, Guid? careerId, byte? status, string search, Guid? academicDepartmentId, byte? sex, bool viewAll)
        {
            var query = _context.Teachers.AsNoTracking();

            if (careerId.HasValue && careerId.Value != Guid.Empty)
                query = query.Where(x => x.AcademicDepartment.CareerId == careerId);

            if (academicDepartmentId.HasValue && academicDepartmentId != Guid.Empty)
                query = query.Where(x => x.AcademicDepartmentId == academicDepartmentId);

            if (sex.HasValue && sex != 0)
                query = query.Where(x => x.User.Sex == sex);

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (User.IsInRole(ConstantHelpers.ROLES.DEAN) || User.IsInRole(ConstantHelpers.ROLES.DEAN_SECRETARY))
            {
                query = query.Where(x => x.AcademicDepartment.Career.Faculty.DeanId == userId || x.AcademicDepartment.Career.Faculty.SecretaryId == userId);
            }

            if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY))
            {
                query = query.Where(x => x.AcademicDepartment.AcademicDepartmentDirectorId == userId || x.AcademicDepartment.AcademicDepartmentSecretaryId == userId);
            }

            if (User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) || User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR))
            {
                query = query.Where(x => x.AcademicDepartment.Career.AcademicCoordinatorId == userId || x.AcademicDepartment.Career.CareerDirectorId == userId);
            }

            var tecSchedules = await _context.TeacherSchedules.Where(x => x.ClassSchedule.Section.CourseTerm.TermId == termId && x.ClassSchedule.Section.TeachingLoadEnabled)
                .Select(
                    x => new
                    {
                        x.TeacherId,
                        ClassSchedule = new
                        {
                            x.ClassSchedule.SessionType,
                            x.ClassSchedule.EndTimeText,
                            x.ClassSchedule.StartTimeText
                        }
                    }
                )
                .ToListAsync();

            if (!viewAll)
                query = query.Where(x => x.TeacherSchedules.Any(y => y.ClassSchedule.Section.CourseTerm.TermId == termId) || x.TeacherSections.Any(y => y.Section.CourseTerm.TermId == termId && y.Section.IsDirectedCourse));


            var pedagogical_hour_time_configuration = await _context.Configurations.Where(x => x.Key == ConstantHelpers.Configuration.Enrollment.PEDAGOGICAL_HOUR_TIME).FirstOrDefaultAsync();
            int.TryParse(pedagogical_hour_time_configuration.Value, out var pedagogical_hour_time);

            var dataDB = await query
                .Select(x => new
                {
                    id = x.User.Id,
                    academicDepartment = x.AcademicDepartment.Name ?? "-",
                    userName = x.User.UserName,
                    fullname = x.User.FullName,
                    condition = x.User.WorkerLaborInformation.WorkerLaborCondition.Name ?? "",
                    dedication = x.TeacherDedication.Name,
                    email = x.User.Email,
                    phoneNumber = x.User.PhoneNumber,
                    academicCharge = _context.TeacherAcademicCharges.Where(y => y.TeacherId == x.UserId && y.TermId == termId).Select(y => new { y.Id, y.IsValidated, y.Observation }).FirstOrDefault(),
                    directedCourses = x.TeacherSections.Where(y => y.Section.IsDirectedCourse && y.Section.CourseTerm.TermId == termId && y.Section.TeachingLoadEnabled).Select(y => y.Section.CourseTerm.Course.TheoreticalHours + y.Section.CourseTerm.Course.PracticalHours).ToList()
                })
                .ToListAsync();

            var data = dataDB
                .Select(x => new
                {
                    x.id,
                    x.academicDepartment,
                    x.userName,
                    x.fullname,
                    x.condition,
                    x.dedication,
                    x.email,
                    x.phoneNumber,
                    x.academicCharge,
                    hours = (((tecSchedules
                                    .Where(y => y.TeacherId == x.id)
                                    .Select(s => new
                                    {
                                        teoricHours = s.ClassSchedule.SessionType == ConstantHelpers.SESSION_TYPE.THEORY ? DateTime.ParseExact(s.ClassSchedule.EndTimeText, ConstantHelpers.FORMATS.TIME, CultureInfo.InvariantCulture).TimeOfDay.Subtract(DateTime.ParseExact(s.ClassSchedule.StartTimeText, ConstantHelpers.FORMATS.TIME, CultureInfo.InvariantCulture).TimeOfDay).TotalMinutes : 0,
                                        practicalHours = s.ClassSchedule.SessionType == ConstantHelpers.SESSION_TYPE.PRACTICE ? DateTime.ParseExact(s.ClassSchedule.EndTimeText, ConstantHelpers.FORMATS.TIME, CultureInfo.InvariantCulture).TimeOfDay.Subtract(DateTime.ParseExact(s.ClassSchedule.StartTimeText, ConstantHelpers.FORMATS.TIME, CultureInfo.InvariantCulture).TimeOfDay).TotalMinutes : 0,
                                        seminarHours = s.ClassSchedule.SessionType == ConstantHelpers.SESSION_TYPE.SEMINAR ? DateTime.ParseExact(s.ClassSchedule.EndTimeText, ConstantHelpers.FORMATS.TIME, CultureInfo.InvariantCulture).TimeOfDay.Subtract(DateTime.ParseExact(s.ClassSchedule.StartTimeText, ConstantHelpers.FORMATS.TIME, CultureInfo.InvariantCulture).TimeOfDay).TotalMinutes : 0,
                                    }).Sum(y => y.teoricHours + y.practicalHours + y.seminarHours)) / pedagogical_hour_time) + Convert.ToDouble(x.directedCourses.Sum() / 2)).ToString("0.0")
                })
                .ToList();

            var dt = new DataTable
            {
                TableName = "Reporte"
            };

            dt.Columns.Add("Nombre Completo");
            dt.Columns.Add("Usuario");
            dt.Columns.Add("Departamento Académico");
            dt.Columns.Add("Correo Electrónico");
            dt.Columns.Add("Condición");
            dt.Columns.Add("Dedicación");
            dt.Columns.Add("Horas por Semana");
            dt.Columns.Add("Estado");

            foreach (var item in data)
                dt.Rows.Add(item.fullname, item.userName, item.academicDepartment, item.email, item.condition, item.dedication, item.hours, item.academicCharge is null || !item.academicCharge.IsValidated ? "Pendiente" : "Validado");

            dt.AcceptChanges();

            var fileName = $"Carga Académica.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var ws = wb.Worksheet(dt.TableName);
                ws.AddHeaderToWorkSheet("Carga Académica", null);

                ws.Rows().AdjustToContents();
                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        #endregion --- JSON ---

        /// <summary>
        /// Retorna la vista inicial con el listado de docentes para la carga lectiva.
        /// </summary>
        /// <returns>Returno la vista inicial</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Valida la carga academica del docente del periodo seleccionado
        /// </summary>
        /// <param name="model">Objeto con los datos de la carga academica</param>
        /// <returns>Rerturna on Ok</returns>
        [HttpPost("validar-carga-academica")]
        public async Task<IActionResult> ValidateTeacherAcademicCharge(TeacherAcademicChargeViewModel model)
        {
            var entity = new TeacherAcademicCharge();

            if (model.Id.HasValue)
                entity = await _teacherAcademicChargeService.Get(model.Id.Value);

            entity.IsValidated = model.IsValidated;
            entity.Observation = model.IsValidated ? null : model.Observation;
            entity.TeacherId = model.TeacherId;
            entity.TermId = model.TermId;
            entity.ValidationDateTime = DateTime.UtcNow;

            if (model.Id.HasValue)
            {
                await _teacherAcademicChargeService.Update(entity);
            }
            else
            {
                await _teacherAcademicChargeService.Insert(entity);
            }

            return Ok();
        }

        [HttpGet("vaidar-carga-academica/get")]
        public async Task<IActionResult> GetvalidateTeacherAcademicCharge(Guid id)
        {
            var entity = await _teacherAcademicChargeService.Get(id);
            return Ok(entity);
        }

        /// <summary>
        /// Reporte de la carga academica del docente formato PDF.
        /// </summary>
        /// <param name="termId">Id del periodo</param>
        /// <param name="teacherId">Id del docente</param>
        /// <returns>Retorna un PDF</returns>
        [Route("carga-academica/{teacherId}")]
        public async Task<IActionResult> Report(Guid termId, string teacherId)
        {
            var model = new ReportCoreViewModel();

            model.HeaderText = _reportSettings.ReportHeaderText;

            var term = await _termService.Get(termId);

            if (term is null)
            {
                term = await _termService.GetActiveTerm();
            }

            var teacherAcademicChargue = await _context.TeacherAcademicCharges.Where(x => x.TeacherId == teacherId && x.TermId == termId)
                .FirstOrDefaultAsync();

            if (teacherAcademicChargue == null)
            {
                model.Status = "Pendiente";
            }
            else
            {
                model.Observation = teacherAcademicChargue.Observation;

                if (teacherAcademicChargue.IsValidated)
                {
                    model.Status = "Validado";
                }
                else
                {
                    model.Status = "Pendiente";
                }
            }

            model.Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");
            model.academicYear = term.Year;
            model.cycle = term.Number;
            model.term = term.Name;

            int.TryParse(term.Number, out var termNumber);

            model.TermNumber = termNumber;

            var teacher = await _teacherService.GetAsync(teacherId);
            teacher.User = await _userService.Get(teacherId);

            ///////////////////////////////////
            if (teacher.AcademicDepartmentId.HasValue && teacher.AcademicDepartmentId != Guid.Empty)
            {
                var academicdepartment = await _academicDepartmentService.Get(teacher.AcademicDepartmentId.Value);
                if (academicdepartment != null)
                {
                    model.academicDepartment = academicdepartment.Name;
                    var faculty = await _facultyService.Get(academicdepartment.FacultyId);
                    model.facultyTeacher = faculty.Name;
                }
            }

            if (teacher.CareerId.HasValue)
            {
                var teachercareer = await _careerService.Get(teacher.CareerId.Value);
                model.careerTeacher = teachercareer.Name;
            }

            ///////////////////////////////////
            model.fullName = teacher.User.FullName;
            model.teachercode = teacher.User.UserName;

            if (teacher.TeacherDedicationId.HasValue)
            {
                model.dedication = await _context.TeacherDedication.Where(x => x.Id == teacher.TeacherDedicationId).Select(x => x.Name).FirstOrDefaultAsync();
            }

            model.condition = "Sin Asignar";
            model.category = "Sin Asignar";
            model.teacherName = teacher.User.FullName;
            var workerLaborInformation = await _workerLaborInformationService.GetByUserId(teacherId);

            int.TryParse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.PEDAGOGICAL_HOUR_TIME), out int pedagogical_hour_time);

            if (workerLaborInformation != null)
            {
                if (workerLaborInformation.WorkerLaborConditionId.HasValue)
                    workerLaborInformation.WorkerLaborCondition = await _workerLaborConditionService.Get(workerLaborInformation.WorkerLaborConditionId.Value);

                if (workerLaborInformation.WorkerLaborCategoryId.HasValue)
                    workerLaborInformation.WorkerLaborCategory = await _workerLaborCategoryService.GetAsync(workerLaborInformation.WorkerLaborCategoryId.Value);

                if (workerLaborInformation.WorkerLaborCategory != null)
                    model.category = workerLaborInformation.WorkerLaborCategory.Name;

                if (workerLaborInformation.WorkerLaborCondition != null)
                    model.condition = workerLaborInformation.WorkerLaborCondition.Name;

                if (workerLaborInformation.AcademicDepartmentId.HasValue)
                {
                    var academicDepartment = await _academicDepartmentService.Get(workerLaborInformation.AcademicDepartmentId.Value);
                    model.academicDepartment = academicDepartment.Name;

                    var academicDepartmentDirector = await _context.Users.Where(x => x.Id == academicDepartment.AcademicDepartmentDirectorId).Select(x => x.FullName).FirstOrDefaultAsync();
                    var facultyAcademicDepartment = await _context.Faculties.Where(x => x.Id == academicDepartment.FacultyId).FirstOrDefaultAsync();

                    model.AcademicDepartmentDirector = academicDepartmentDirector;

                    if (facultyAcademicDepartment != null)
                    {
                        model.facultyTeacher = facultyAcademicDepartment.Name;
                        var dean = await _context.Users.Where(x => x.Id == facultyAcademicDepartment.DeanId).Select(x => x.FullName).FirstOrDefaultAsync();
                        model.DeanFaculty = dean;
                    }
                }
            }
            else
            {
                model.academicDepartment = string.IsNullOrEmpty(model.academicDepartment) ? "-" : model.academicDepartment;
                model.facultyTeacher = string.IsNullOrEmpty(model.facultyTeacher) ? "-" : model.facultyTeacher;
            }

            var degree = await _context.WorkerBachelorDegrees.Where(x => x.UserId == teacher.UserId).OrderByDescending(x => x.CreatedAt).FirstOrDefaultAsync();
            var title = await _context.WorkerProfessionalTitles.Where(x => x.UserId == teacher.UserId).OrderByDescending(x => x.CreatedAt).FirstOrDefaultAsync();
            var master = await _context.WorkerMasterDegrees.Where(x => x.UserId == teacher.UserId).OrderByDescending(x => x.CreatedAt).FirstOrDefaultAsync();
            var doctoral = await _context.WorkerDoctoralDegrees.Where(x => x.UserId == teacher.UserId).OrderByDescending(x => x.CreatedAt).FirstOrDefaultAsync();

            model.TeacherTitle = title?.Name;

            if (doctoral != null)
            {
                model.HighestAcademicDegree = "Grado de Doctor:";
                model.HighestAcademicDegreeDescription = doctoral.Specialty;
            }
            else if (master != null)
            {
                model.HighestAcademicDegree = "Grado de Magíster:";
                model.HighestAcademicDegreeDescription = master.Name;

            }
            else if (degree != null)
            {
                model.HighestAcademicDegree = "Grado Académico:";
                model.HighestAcademicDegreeDescription = degree.Name;
            }

            var sections = await _teacherScheduleService.GetAllAsTemplateA(term.Id, teacherId);

            Int16 cont = 0;
            Decimal sumatot = 0M;

            foreach (var sect in sections)
            {
                cont++;

                var sectionToAdd = new SectionViewModel
                {
                    SectionId = sect.SectionId,
                    counter = "L" + cont,
                    course = sect.Course,
                    CourseCode = sect.CourseCode,
                    CourseName = sect.CourseName,
                    section = sect.Section,
                    classroom = sect.Classroom,
                    career = sect.Career,
                    AcademicYears = sect.AcademicYear,
                    students = sect.Students,
                    hourPractice = sect.PracticalHours.ToString("0.00"),
                    hourPracticeNumber = sect.PracticalHours,
                    hourTeoric = sect.TeoricHours.ToString("0.00"),
                    hourTeoricNumber = sect.TeoricHours,
                    AcademicProgramCode = sect.AcademicProgramCode,
                    FacultyCode = sect.FacultyCode,

                    SeminarHours = sect.SeminarHours,
                    SeminarHoursText = sect.SeminarHours.ToString("0.00"),

                    VirtualHours = sect.VirtualHours,
                    VirtualHoursText = sect.VirtualHours.ToString("0.00"),

                    totalHoursNumber = (sect.PracticalHours + sect.TeoricHours + sect.VirtualHours + sect.SeminarHours),

                    totalHours = (sect.PracticalHours + sect.TeoricHours + sect.VirtualHours + sect.SeminarHours).ToString("0.00"),
                    CourseTermModality = sect.CourseTermModality,
                };

                if (sect.TeachingLoadEnabled)
                    sumatot += (Decimal)(sect.PracticalHours + sect.TeoricHours + sect.VirtualHours + sect.SeminarHours);

                if (!sect.TeachingLoadEnabled)
                {
                    sectionToAdd.hourPractice = "0.00";
                    sectionToAdd.hourPracticeNumber = 0;

                    sectionToAdd.hourTeoric = "0.00";
                    sectionToAdd.hourTeoricNumber = 0;

                    sectionToAdd.SeminarHoursText = "0.00";
                    sectionToAdd.SeminarHours = 0;

                    sectionToAdd.VirtualHoursText = "0.00";
                    sectionToAdd.VirtualHours = 0;

                    sectionToAdd.totalHoursNumber = 0;
                    sectionToAdd.totalHours = "0.00";
                }

                model.Sections.Add(sectionToAdd);
            }

            var extraTeachingLoad = await _extraTeachingLoadService.GetExtraTeachingLoad(term.Id, teacherId);

            if (extraTeachingLoad != null)
            {
                if (extraTeachingLoad.EvaluationHours != 0)
                {
                    model.Sections.Add(new SectionViewModel
                    {
                        course = "HORAS DE EVALUACIÓN",
                        AcademicYears = "-",
                        students = 0,
                        SectionId = Guid.NewGuid(),
                        section = "-",
                        turn = "-",
                        career = "-",
                        CourseTermModality = "-",
                        totalHoursNumber = (double)extraTeachingLoad.EvaluationHours,
                        totalHours = extraTeachingLoad.EvaluationHours.ToString("0.00")
                    });

                    sumatot += extraTeachingLoad.EvaluationHours;
                }

                if (extraTeachingLoad.OtherAcademicActivities != 0)
                {
                    model.Sections.Add(new SectionViewModel
                    {
                        course = "OTRAS ACTIVIDADES ACADÉMICAS",
                        AcademicYears = "-",
                        students = 0,
                        SectionId = Guid.NewGuid(),
                        section = "-",
                        turn = "-",
                        career = "-",
                        CourseTermModality = "-",
                        totalHoursNumber = (double)extraTeachingLoad.OtherAcademicActivities,
                        totalHours = extraTeachingLoad.OtherAcademicActivities.ToString("0.00")
                    });

                    sumatot += extraTeachingLoad.OtherAcademicActivities;
                }
            }

            model.totalHorasLectivas = sumatot.ToString("0.00");
            model.totalHoras = sumatot;
            var nonActivities = await _nonTeachingLoadService.GetAll(teacherId, termId: term.Id);

            sumatot = 0;
            foreach (var na in nonActivities)
            {
                cont++;

                var hours = (decimal)na.NonTeachingLoadSchedules.Sum(x => (x.EndTime.ToLocalTimeSpanUtc().Subtract(x.StartTime.ToLocalTimeSpanUtc()).TotalHours));

                if (ConstantHelpers.GENERAL.Institution.Value == ConstantHelpers.Institution.UNJBG)
                {
                    if (na.TeachingLoadType.Category == ConstantHelpers.TEACHING_LOAD.CATEGORY.COMPLEMENTARY)
                    {
                        hours = (decimal)(na.NonTeachingLoadSchedules.Sum(x => (x.EndTime.ToLocalTimeSpanUtc().Subtract(x.StartTime.ToLocalTimeSpanUtc()).TotalMinutes) / (double)pedagogical_hour_time));
                    }
                }

                model.NonActivities.Add(new NonActivityViewModel
                {
                    TeachingLoadTypeId = na.TeachingLoadTypeId,
                    Resolution = na.Resolution,
                    Location = na.Location,
                    StartDate = na.StartDate.HasValue ? na.StartDate.Value.ToLocalDateFormat() : " ",
                    EndDate = na.EndDate.HasValue ? na.EndDate.Value.ToLocalDateFormat() : " ",
                    Category = na.TeachingLoadType.Category,
                    Name = na.Name,
                    Unit = na.TeachingLoadType.Name,
                    Hours = hours.ToString("0.00"),
                    Monday = na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Monday).Sum(x => (x.EndTime.ToLocalTimeSpanUtc().Subtract(x.StartTime.ToLocalTimeSpanUtc()).TotalHours)).ToString("0.00"),
                    Tuesday = na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Tuesday).Sum(x => (x.EndTime.ToLocalTimeSpanUtc().Subtract(x.StartTime.ToLocalTimeSpanUtc()).TotalHours)).ToString("0.00"),
                    Wednesday = na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Wednesday).Sum(x => (x.EndTime.ToLocalTimeSpanUtc().Subtract(x.StartTime.ToLocalTimeSpanUtc()).TotalHours)).ToString("0.00"),
                    Thursday = na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Thursday).Sum(x => (x.EndTime.ToLocalTimeSpanUtc().Subtract(x.StartTime.ToLocalTimeSpanUtc()).TotalHours)).ToString("0.00"),
                    Friday = na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Friday).Sum(x => (x.EndTime.ToLocalTimeSpanUtc().Subtract(x.StartTime.ToLocalTimeSpanUtc()).TotalHours)).ToString("0.00"),
                    Saturday = na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Saturday).Sum(x => (x.EndTime.ToLocalTimeSpanUtc().Subtract(x.StartTime.ToLocalTimeSpanUtc()).TotalHours)).ToString("0.00"),

                    MondayRange = string.Join("<br>", na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Monday).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()}-{x.EndTime.ToLocalDateTimeFormatUtc()}").ToArray()),
                    TuesdayRange = string.Join("<br>", na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Tuesday).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()}-{x.EndTime.ToLocalDateTimeFormatUtc()}").ToArray()),
                    WednesdayRange = string.Join("<br>", na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Wednesday).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()}-{x.EndTime.ToLocalDateTimeFormatUtc()}").ToArray()),
                    ThursdayRange = string.Join("<br>", na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Thursday).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()}-{x.EndTime.ToLocalDateTimeFormatUtc()}").ToArray()),
                    FridayRange = string.Join("<br>", na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Friday).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()}-{x.EndTime.ToLocalDateTimeFormatUtc()}").ToArray()),
                    SaturdayRange = string.Join("<br>", na.NonTeachingLoadSchedules.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.WeekDay) == DayOfWeek.Saturday).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()}-{x.EndTime.ToLocalDateTimeFormatUtc()}").ToArray()),
                });
                sumatot += hours;
            }

            model.totalHorasNoLectivas = sumatot.ToString("0.00");
            model.totalHoras += sumatot;
            model.Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            //Schedule Parameters
            model.ScheduleParameters = new List<(TimeSpan, TimeSpan, string)>();
            int start_time = 7;
            int end_time = 23;

            for (int i = start_time; i < end_time; i++)
            {
                model.ScheduleParameters.Add((new TimeSpan(0, i, 0, 0, 0), new TimeSpan(0, i + 1, 0, 0), $"{i:00}.00 - {i + 1:00}.00"));
            }

            var restes = await _classScheduleService.GetAllAsModelA(term.Id, teacherId);
            var nonActivitesSchedules = nonActivities.SelectMany(x => x.NonTeachingLoadSchedules).ToList();

            var schedules = new List<ClassScheduleTemplateA>();

            schedules.AddRange(restes);
            schedules.AddRange(nonActivitesSchedules.Select(x => new ClassScheduleTemplateA
            {
                //SectionId = item.SectionId,
                Code = x.NonTeachingLoad.Name,
                EndTime = x.EndTime,
                StartTime = x.StartTime,
                WeekDay = x.WeekDay,
                //ClassroomType = item.ClassroomType,
                TeachingLoadEnabled = true
            }).ToList());

            var hourlySchedule = new List<ClassScheduleTemplateA>();

            foreach (var item in schedules)
            {
                var hourStarTime = item.StartTime.Hours;
                var hourEndTime = item.EndTime.Minutes > 0 ? item.EndTime.Hours + 1 : item.EndTime.Hours;

                var hourStarTimeLocal = item.StartTime.ToLocalTimeSpanUtc().Hours;
                var hourEndTimeLocal = item.EndTime.Minutes > 0 ? item.EndTime.ToLocalTimeSpanUtc().Hours + 1 : item.EndTime.ToLocalTimeSpanUtc().Hours;

                var totalParts = hourEndTimeLocal - hourStarTimeLocal;
                if (totalParts > 1)
                {
                    var tpmTimeSpam = new TimeSpan(hourStarTime, 0, 0);

                    for (int i = 0; i < totalParts; i++)
                    {
                        var startTime = new TimeSpan();
                        var entTime = new TimeSpan();

                        if (i == 0)
                        {
                            tpmTimeSpam = tpmTimeSpam.Add(TimeSpan.FromHours(1));
                            startTime = item.StartTime;
                            entTime = tpmTimeSpam;
                        }
                        else if (i != totalParts - 1)
                        {
                            startTime = tpmTimeSpam;
                            tpmTimeSpam = tpmTimeSpam.Add(TimeSpan.FromHours(1));
                            entTime = tpmTimeSpam;
                        }
                        else
                        {
                            startTime = tpmTimeSpam;
                            entTime = item.EndTime;
                        }

                        hourlySchedule.Add(new REPOSITORY.Repositories.Intranet.Templates.ClassSchedule.ClassScheduleTemplateA
                        {
                            SectionId = item.SectionId,
                            Code = item.Code,
                            EndTime = entTime,
                            StartTime = startTime,
                            WeekDay = item.WeekDay,
                            ClassroomType = item.ClassroomType,
                            TeachingLoadEnabled = item.TeachingLoadEnabled
                        });
                    }
                }
                else
                {
                    hourlySchedule.Add(new REPOSITORY.Repositories.Intranet.Templates.ClassSchedule.ClassScheduleTemplateA
                    {
                        SectionId = item.SectionId,
                        Code = item.Code,
                        EndTime = item.EndTime,
                        StartTime = item.StartTime,
                        WeekDay = item.WeekDay,
                        ClassroomType = item.ClassroomType,
                        TeachingLoadEnabled = item.TeachingLoadEnabled
                    });
                }
            }

            model.ClassSchedules = hourlySchedule
                .Where(x => x.TeachingLoadEnabled)
                .Select(x => new ClassSchedule
                {
                    StartTime = x.StartTime,
                    StartTimeLocal = x.StartTime.ToLocalTimeSpanUtc(),
                    Code = x.Code,
                    EndTime = x.EndTime,
                    EndTimeLocal = x.EndTime.ToLocalTimeSpanUtc(),
                    //TimeText = x.TimeText,
                    SectionId = x.SectionId,
                    TimeText = $"{x.StartTime.ToLocalDateTimeFormatUtc()} - {x.EndTime.ToLocalDateTimeFormatUtc()}",
                    WeekDay = x.WeekDay,
                    SessionType = x.SessionType,
                    ClassroomType = x.ClassroomType,
                    TeachingLoadEnabled = x.TeachingLoadEnabled
                })
                .ToList();

            var earlyShiftEnd = await _configurationService.GetByKey(ConstantHelpers.Configuration.TeacherManagement.EARLY_SHIFT_END);
            var lateShiftEnd = await _configurationService.GetByKey(ConstantHelpers.Configuration.TeacherManagement.LATE_SHIFT_END);
            var nightShiftEnd = await _configurationService.GetByKey(ConstantHelpers.Configuration.TeacherManagement.NIGHT_SHIFT_END);

            var shifts = new List<Tuple<TimeSpan, string>>();
            if (earlyShiftEnd != null && !string.IsNullOrEmpty(earlyShiftEnd.Value))
                shifts.Add(new Tuple<TimeSpan, string>(ConvertHelpers.TimepickerToTimeSpan(earlyShiftEnd.Value), "M"));

            if (lateShiftEnd != null && !string.IsNullOrEmpty(lateShiftEnd.Value))
                shifts.Add(new Tuple<TimeSpan, string>(ConvertHelpers.TimepickerToTimeSpan(lateShiftEnd.Value), "T"));

            if (nightShiftEnd != null && !string.IsNullOrEmpty(nightShiftEnd.Value))
                shifts.Add(new Tuple<TimeSpan, string>(ConvertHelpers.TimepickerToTimeSpan(nightShiftEnd.Value), "N"));

            model.Sections = model.Sections
                //.GroupBy(x => new { x.section, x.classroom, x.course, x.career })
                .GroupBy(x => x.SectionId)
                .Select(x => new SectionViewModel
                {
                    SectionId = x.Key,
                    course = x.Select(y => y.course).FirstOrDefault(),
                    section = x.Select(y => y.section).FirstOrDefault(),
                    classroom = x.Select(y => y.classroom).FirstOrDefault(),
                    CourseCode = x.Select(y => y.CourseCode).FirstOrDefault(),
                    CourseName = x.Select(y => y.CourseName).FirstOrDefault(),
                    AcademicProgramCode = x.Select(y => y.AcademicProgramCode).FirstOrDefault(),
                    FacultyCode = x.Select(y => y.FacultyCode).FirstOrDefault(),
                    //course = x.Key.course,
                    //section = x.Key.section,
                    //classroom = x.Key.classroom,
                    AcademicYears = x.Select(x => x.AcademicYears).FirstOrDefault(),
                    career = x.Select(y => y.career).FirstOrDefault(),
                    year = term.Year,
                    students = x.Select(y => y.students).FirstOrDefault(),
                    hourPractice = x.Select(y => y.hourPracticeNumber).Sum().ToString("0.00"),
                    hourTeoric = x.Select(y => y.hourTeoricNumber).Sum().ToString("0.00"),
                    totalHours = x.Select(y => y.totalHoursNumber).Sum().ToString("0.00"),
                    turn = GetClassShift(model.ClassSchedules.Where(z => z.SectionId == x.Select(y => y.SectionId).FirstOrDefault())
                    .Select(x => x.StartTimeLocal).FirstOrDefault(), shifts),
                    CourseTermModality = x.Select(y => y.CourseTermModality).FirstOrDefault(),
                    ClassSchedules = restes.Where(y => y.SectionId == x.Key)
                    .Select(y => new ClassSchedule
                    {
                        ClassroomType = y.ClassroomType,
                        StartTime = y.StartTime,
                        StartTimeLocal = y.StartTime.ToLocalTimeSpanUtc(),
                        Code = y.Code,
                        EndTime = y.EndTime,
                        EndTimeLocal = y.EndTime.ToLocalTimeSpanUtc(),
                        SectionId = y.SectionId,
                        TimeText = $"{y.StartTime.ToLocalDateTimeFormatUtc()} - {y.EndTime.ToLocalDateTimeFormatUtc()}",
                        WeekDay = y.WeekDay,
                        SessionType = y.SessionType,
                        TotalHours = y.EndTime.ToLocalDateTimeUtc().TimeOfDay.Subtract(y.StartTime.ToLocalDateTimeUtc().TimeOfDay).TotalMinutes / pedagogical_hour_time,
                        SectionGroup = y.SectionGroup,
                        SectionGroupStudentsCount = y.SectionGroupStudentsCount
                    })
                    .ToList()
                })
                .ToList();

            model.AuthoritySignature = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.IntranetManagement.DOCUMENT_ACADEMIC_CHARGE);

            var globalSettings = new DinkToPdf.GlobalSettings();

            var objectSettings = new List<DinkToPdf.ObjectSettings>();

            globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 15, Left = 5, Right = 5 },
                DocumentTitle = $"Reporte Carga Académica",
            };
            var footerSettings = new DinkToPdf.FooterSettings
            {
                FontName = "Arial",
                FontSize = 6,
                Spacing = 10,
                Line = true,
                Left = $"Fecha de impresion: {DateTime.UtcNow.ToLocalDateTimeFormat()}",
                //Right = "Pág. [page]",
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/AcademicCharge/ReportUNJBG.cshtml", model);
            var partialview = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/AcademicCharge/_ReportUNJBG.cshtml", model);


            objectSettings.Add(new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = footerSettings
            });

            objectSettings.Add(new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = partialview,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = footerSettings
            });

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings
            };

            pdf.Objects.AddRange(objectSettings);

            var fileByte = _dinkConverter.Convert(pdf);

            fileByte = _textSharpService.RemoveEmptyPages(fileByte, 2000);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene la carga académica de los docentes
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="academicDepartmentId">Identificado del departamento académico</param>
        /// <returns>Archivo en formato PDF</returns>
        [HttpGet("carga-academica-general/{termId}")]
        public async Task<IActionResult> GeneralAcademicCharge(Guid termId, Guid? academicDepartmentId)
        {
            var model = new Report3ViewModel();
            var term = await _termService.Get(termId);

            model.HeaderText = _reportSettings.GeneralAcademicChargeHeaderText;

            model.image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");
            model.Year = term.Year;
            model.Cycle = term.Number;
            model.Term = term.Name;

            ///////////////////////////////////

            ///////////////////////////////////

            var rest = new List<REPOSITORY.Repositories.Enrollment.Templates.TeacherSection.TeacherSectionTemplateC>();
            if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
            {
                var user = await _userService.GetUserByClaim(User);
                var result = await _teacherSectionService.GetAllAsModelCByTermId(term.Id, null, null, null, User, academicDepartmentId);
                rest = result.ToList();

                if (academicDepartmentId.HasValue && academicDepartmentId != Guid.Empty)
                {
                    var auxAD = await _context.AcademicDepartments.Where(x => x.Id == academicDepartmentId).Select(x => x.Name).FirstOrDefaultAsync();
                    model.AcademicDepartment = auxAD;
                }
                else
                {
                    var auxAD = await _context.AcademicDepartments.Where(x => x.AcademicDepartmentDirectorId == user.Id).Select(x => x.Name).ToListAsync();
                    model.AcademicDepartment = string.Join(", ", auxAD);
                }
            }

            model.List = rest.Select(x => new Report3Row
            {
                HT = x.HT,
                HP = x.HP,
                HS = x.HS,
                HV = x.HV,
                Group = x.Group,
                Cycle = x.Cycle,
                AcademicDepartment = x.AcademicDepartment,
                Category = x.Category,
                Condition = x.Condition,
                Course = x.Course,
                Grade = x.Grade,
                Teacher = x.Teacher,
                TotalHours = x.TotalHours,
                Turn = x.Turn,
                NumberStudents = x.NumberStudents,
            }).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"Reporte Distribucion de Carga Académica"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/AcademicCharge/GeneralAcademicChargeReport.cshtml", model);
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
            return File(fileByte, "application/pdf");
        }

        [HttpGet("carga-academica-general-excel/{termId}")]
        public async Task<IActionResult> GeneralAcademicChargeEXCEL(Guid termId, Guid? academicDepartmentId)
        {
            var model = new Report3ViewModel();
            var term = await _termService.Get(termId);

            model.HeaderText = _reportSettings.GeneralAcademicChargeExcelHeaderText;

            model.Year = term.Year;
            model.Cycle = term.Number;
            model.Term = term.Name;

            ///////////////////////////////////

            ///////////////////////////////////

            var rest = new List<REPOSITORY.Repositories.Enrollment.Templates.TeacherSection.TeacherSectionTemplateC>();
            if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
            {
                var user = await _userService.GetUserByClaim(User);
                var result = await _teacherSectionService.GetAllAsModelCByTermId(term.Id, null, null, null, User, academicDepartmentId);
                rest = result.ToList();

                if (academicDepartmentId.HasValue && academicDepartmentId != Guid.Empty)
                {
                    var auxAD = await _context.AcademicDepartments.Where(x => x.Id == academicDepartmentId).Select(x => x.Name).FirstOrDefaultAsync();
                    model.AcademicDepartment = auxAD;
                }
                else
                {
                    var auxAD = await _context.AcademicDepartments.Where(x => x.AcademicDepartmentDirectorId == user.Id).Select(x => x.Name).ToListAsync();
                    model.AcademicDepartment = string.Join(", ", auxAD);
                }
            }

            model.List = rest.Select(x => new Report3Row
            {
                HT = x.HT,
                HP = x.HP,
                HS = x.HS,
                HV = x.HV,
                Group = x.Group,
                Cycle = x.Cycle,
                AcademicDepartment = x.AcademicDepartment,
                Category = x.Category,
                Condition = x.Condition,
                Course = x.Course,
                Grade = x.Grade,
                Teacher = x.Teacher,
                TotalHours = x.TotalHours,
                Turn = x.Turn,
                NumberStudents = x.NumberStudents,
            }).ToList();

            var dt = new DataTable
            {
                TableName = $"Usuarios Evaluados"
            };

            dt.Columns.Add("DOCENTE");
            dt.Columns.Add("CATEGORIA,CONDICIÓN O TIPO");
            dt.Columns.Add("DEDIDACIÓN");
            dt.Columns.Add("COMPONENTE CURRICULAR");
            dt.Columns.Add("CICLO");
            dt.Columns.Add("HT");
            dt.Columns.Add("HP");
            dt.Columns.Add("HS");
            dt.Columns.Add("HV");
            dt.Columns.Add("GRUPO");
            dt.Columns.Add("Nº ESTUDIANTES");
            dt.Columns.Add("DEP. ACADÉMICO");
            dt.Columns.Add("TOTAL HORAS CARGA ACADÉMICA");
            dt.Columns.Add("OBS.");

            foreach (var item in model.List)
            {
                dt.Rows.Add(
                    item.Teacher,
                    item.Category,
                    item.Grade,
                    item.Course,
                    item.Cycle,
                    item.HT,
                    item.HP,
                    item.HS,
                    item.HV,
                    item.Section,
                    item.NumberStudents,
                    item.AcademicDepartment,
                    item.TotalHours,
                    string.Empty
                    );
            }

            dt.AcceptChanges();
            string fileName = $"Carga Académica General.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt);
                var worksheet = wb.Worksheet(dt.TableName);
                var name = "CARGA ACADÉMICA GENERAL";

                if (!string.IsNullOrEmpty(model.AcademicDepartment))
                {
                    name += $" ({model.AcademicDepartment})";
                }

                worksheet.AddHeaderToWorkSheet("CARGA ACADÉMICA GENERAL", null, 14);
                worksheet.Rows().AdjustToContents();
                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }

        }
        private void CopyPages(PdfDocument from, PdfDocument to)
        {
            for (int i = 0; i < from.PageCount; i++)
            {
                to.AddPage(from.Pages[i]);
            }
        }

        /// <summary>
        /// Detalle de la distribución de horarios a las secciones aperturadas
        /// </summary>
        /// <param name="termId">Id del periodo academico</param>
        /// <param name="careerId">Id de la carrera</param>
        /// <param name="curriculumId">Id del plan de estudio</param>
        /// <returns>Devuelve un archivo en formato PDF</returns>
        [Route("carga-horaria/{termId}/")]
        [Route("carga-horaria/{termId}/{careerId}")]
        [Route("carga-horaria/{termId}/{careerId}/{curriculumId}")]

        /// <summary>
        /// Detalle de la distribución de horarios a las secciones aperturadas
        /// </summary>
        /// <param name="termId">Id del periodo academico</param>
        /// <param name="careerId">Id de la carrera</param>
        /// <param name="curriculumId">Id del plan de estudio</param>
        /// <returns>Devuelve un archivo en formato EXCEL</returns>
        public async Task<IActionResult> AcademicCharge(Guid termId, Guid? careerId = null, Guid? curriculumId = null)
        {
            var model = new Report3ViewModel();
            var term = await _termService.Get(termId);

            model.image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");
            model.Year = term.Year;
            model.Cycle = term.Name;
            model.Curriculum = "Todos";
            model.HeaderText = _reportSettings.AcademicChargeHeaderText;

            var rest = new List<REPOSITORY.Repositories.Enrollment.Templates.TeacherSection.TeacherSectionTemplateC>();
            if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) ||
                User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_SECRETARY))
            {
                var user = await _userService.GetUserByClaim(User);
                var result = await _teacherSectionService.GetAllAsModelCByTermId(term.Id, careerId, null, null, User, null, curriculumId);
                rest = result.ToList();

                if (careerId.HasValue && careerId != Guid.Empty)
                {
                    var auxcareer = (await _careerService.GetCareerFacultyById(careerId.Value)).FirstOrDefault();
                    model.Faculty = auxcareer.Faculty.Name;
                    model.Career = auxcareer.Name;
                }
                else
                {
                    var careersByClaim = await _careerService.GetCareersByClaim(User);
                    var faculties = careersByClaim.Select(x => x.Faculty.Name).Distinct().ToList();
                    var careers = careersByClaim.Select(x => x.Name).ToList();

                    model.Career = string.Join(", ", careers);
                    model.Faculty = string.Join(",", faculties);
                }
            }
            else
            {
                var result = await _teacherSectionService.GetAllAsModelCByTermId(term.Id, careerId, null, null, null, null, curriculumId);
                rest = result.ToList();

                if (careerId.HasValue && careerId != Guid.Empty)
                {
                    var auxcareer = (await _careerService.GetCareerFacultyById(careerId.Value)).FirstOrDefault();
                    model.Faculty = auxcareer.Faculty.Name;
                    model.Career = auxcareer.Name;
                }
            }


            if (curriculumId.HasValue && curriculumId != Guid.Empty)
            {
                var curriculum = await _context.Curriculums.Where(x => x.Id == curriculumId).FirstOrDefaultAsync();
                model.Curriculum = curriculum.Name;
            }

            model.List = rest.Select(x => new Report3Row
            {
                HT = x.HT,
                HP = x.HP,
                HS = x.HS,
                HV = x.HV,
                Group = x.Group,
                Cycle = x.Cycle,
                AcademicDepartment = x.AcademicDepartment,
                Category = x.Category,
                Condition = x.Condition,
                Course = x.Course,
                CourseCode = x.CourseCode,
                CourseArea = x.CourseArea,
                CourseName = x.CourseName,
                Grade = x.Grade,
                Teacher = x.Teacher,
                TotalHours = x.TotalHours,
                Turn = x.Turn,
                Credits = x.Credits,
                NumberStudents = x.NumberStudents,
                ClassRoom = x.ClassRoom,
                Monday = string.Join(" / ", x.SessionTypes
                                    .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.MONDAY)
                                    .Select(y => y.StartTime.ToLocalDateTimeFormatUtc() + " - " + y.EndTime.ToLocalDateTimeFormatUtc())
                                    .ToList()),
                Tuesday = string.Join(" / ", x.SessionTypes
                                    .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.TUESDAY)
                                    .Select(y => y.StartTime.ToLocalDateTimeFormatUtc() + " - " + y.EndTime.ToLocalDateTimeFormatUtc())
                                    .ToList()),
                Wednesday = string.Join(" / ", x.SessionTypes
                                    .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.WEDNESDAY)
                                    .Select(y => y.StartTime.ToLocalDateTimeFormatUtc() + " - " + y.EndTime.ToLocalDateTimeFormatUtc())
                                    .ToList()),
                Thursday = string.Join(" / ", x.SessionTypes
                                    .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.THURSDAY)
                                    .Select(y => y.StartTime.ToLocalDateTimeFormatUtc() + " - " + y.EndTime.ToLocalDateTimeFormatUtc())
                                    .ToList()),
                Friday = string.Join(" / ", x.SessionTypes
                                    .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.FRIDAY)
                                    .Select(y => y.StartTime.ToLocalDateTimeFormatUtc() + " - " + y.EndTime.ToLocalDateTimeFormatUtc())
                                    .ToList()),
                Saturday = string.Join(" / ", x.SessionTypes
                                    .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.SATURDAY)
                                    .Select(y => y.StartTime.ToLocalDateTimeFormatUtc() + " - " + y.EndTime.ToLocalDateTimeFormatUtc())
                                    .ToList())
            }).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"Horario de Sesiones de Aprendizaje"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/AcademicCharge/AcademicCharge.cshtml", model);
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
        [Route("carga-horaria/excel/{termId}/")]
        [Route("carga-horaria/excel/{termId}/{careerId}/{curriculumId}")]
        public async Task<IActionResult> PrintAcademicChargeExcelDataTable(Guid termId, Guid? careerId = null, Guid? curriculumId = null)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                AcademicChargeCreateHeaderRow(worksheet);
                try
                {
                    await LoadAcademicChargePatternInformation(worksheet, termId, careerId, curriculumId);
                }
                catch (Exception e)
                {
                    return BadRequest(e.Message);
                }

                worksheet.RangeUsed();

                Response.Cookies.Append("fileDownload", "true", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddHours(1) });

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "horario_sesiones_aprendizaje" + DateTime.Now.ToString("dd/MM") + ".xlsx");
                }
            }
        }

        [Route("asignaturas/excel/{termId}/")]
        [Route("asignaturas/excel/{termId}/{careerId}")]
        [Route("asignaturas/excel/{termId}/{careerId}/{curriculumId}")]
        public async Task<IActionResult> PrintCoursesExcelDataTable(Guid termId, Guid? careerId = null, Guid? curriculumId = null)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                CoursesCreateHeaderRow(worksheet);
                try
                {
                    await LoadCoursesPatternInformation(worksheet, termId, careerId, curriculumId);
                }
                catch (Exception e)
                {
                    return BadRequest(e.Message);
                }

                worksheet.RangeUsed();

                Response.Cookies.Append("fileDownload", "true", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddHours(1) });

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Carga_academica_escuelas_profesionales_" + DateTime.Now.ToString("dd/MM") + ".xlsx");
                }
            }
        }

        [Route("asignaturas/{termId}/")]
        [Route("asignaturas/{termId}/{careerId}")]
        [Route("asignaturas/{termId}/{careerId}/{curriculumId}")]
        public async Task<IActionResult> CoursesReport(Guid termId, Guid? careerId = null, Guid? curriculumId = null)
        {
            var model = new Report2ViewModel();
            var term = await _termService.Get(termId);

            model.HeaderText = _reportSettings.CoursesReportHeaderText;

            if (term == null)
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            model.image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");
            model.Year = term.Year;
            model.Cycle = term.Number;
            model.Curriculum = "Todos";
            ///////////////////////////////////

            ///////////////////////////////////
            //var academicYearCourses = await _academicYearCourseService.GetTuplesCourseIdAndAcademicYear();
            var rest = new List<SectionTemplateA>();
            if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) ||
                User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_SECRETARY))
            {
                var result = await _sectionService.GetAllByTermIdAsModelA(term.Id, careerId, null, null, User, curriculumId);
                rest = result.ToList();

                if (careerId.HasValue && careerId != Guid.Empty)
                {
                    var auxcareer = (await _careerService.GetCareerFacultyById(careerId.Value)).FirstOrDefault();
                    model.Faculty = auxcareer.Faculty.Name;
                    model.Career = auxcareer.Name;
                }
                else
                {
                    var careersByClaim = await _careerService.GetCareersByClaim(User);
                    var faculties = careersByClaim.Select(x => x.Faculty.Name).Distinct().ToList();
                    var careers = careersByClaim.Select(x => x.Name).ToList();

                    model.Career = string.Join(", ", careers);
                    model.Faculty = string.Join(",", faculties);
                }

            }
            else
            {
                var result = await _sectionService.GetAllByTermIdAsModelA(term.Id, careerId, null, null, null, curriculumId);
                rest = result.ToList();

                if (careerId.HasValue && careerId != Guid.Empty)
                {
                    var auxcareer = (await _careerService.GetCareerFacultyById(careerId.Value)).FirstOrDefault();
                    model.Faculty = auxcareer.Faculty.Name;
                    model.Career = auxcareer.Name;
                }
            }

            if (curriculumId.HasValue && curriculumId != Guid.Empty)
            {
                var curriculum = await _context.Curriculums.Where(x => x.Id == curriculumId).FirstOrDefaultAsync();
                model.Curriculum = curriculum.Name;
            }

            model.List = rest.Select(x => new Report2Row
            {
                Course = x.Course,
                Cycle = x.Cycle,
                TheoricalHours = x.TheoricalHours,
                SeminarHours = x.SeminarHours,
                VirtualHours = x.VirtualHours,
                PracticalHours = x.PracticalHours,
                TotalHours = x.TotalHours,
                Group = x.Group,
                Turn = "",
                NumberStudents = x.NumberStudents,
                PlantTeacher = x.PlantTeacher,
                TeacherFromAnotherSchool = x.TeacherFromAnotherSchool,
                SchoolOfOrigin = x.SchoolOfOrigin,
                IsElective = x.IsElective,
                AcademicDepartment = x.AcademicDepartment,//
                Faculty = x.Faculty,//

                Teachers = x.Teacher,
                AcademicDepartments = x.AcademicDepartmentTeacher
            }).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"Reporte de Asignaturas"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/AcademicCharge/Report2.cshtml", model);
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
        protected static void CoursesCreateHeaderRow(IXLWorksheet worksheet)
        {
            const int position = 4;
            var column = 0;

            worksheet.Column(++column).Width = 5;
            SetHeaderRowStyle(worksheet, "#", column, position);

            worksheet.Column(++column).Width = 40;
            SetHeaderRowStyle(worksheet, "ESCUELA PROFESIONAL", column, position);

            worksheet.Column(++column).Width = 50;
            SetHeaderRowStyle(worksheet, "NOMBRE DEL COMPONENTE CURRICULAR", column, position);

            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "CICLO", column, position);

            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "TIPO", column, position);

            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "HT", column, position);

            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "HV", column, position);

            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "HS", column, position);

            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "HP", column, position);

            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "TH", column, position);

            worksheet.Column(++column).Width = 50;
            SetHeaderRowStyle(worksheet, "GRUPO", column, position);

            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "TURNO", column, position);

            worksheet.Column(++column).Width = 10;
            SetHeaderRowStyle(worksheet, "N° ESTUDIANTES", column, position);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "NOMBRE DEL DOCENTE", column, position);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "DEPARTAMENTO ACADÉMICO", column, position);

            worksheet.SheetView.FreezeRows(position);
        }
        private async Task LoadCoursesPatternInformation(IXLWorksheet worksheet, Guid termId, Guid? careerId, Guid? curriculumId)
        {
            var term = await _termService.Get(termId);

            var model = new Report2ViewModel();

            model.HeaderText = _reportSettings.LoadCoursesPatternInformationHeaderText;

            var rest = new List<SectionTemplateA>();
            if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) ||
                User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_SECRETARY))
            {
                var user = await _userService.GetUserByClaim(User);
                var result = await _sectionService.GetAllByTermIdAsModelA(term.Id, careerId, null, null, User, curriculumId);
                rest = result.ToList();


                if (careerId.HasValue && careerId != Guid.Empty)
                {
                    var auxcareer = (await _careerService.GetCareerFacultyById(careerId.Value)).FirstOrDefault();
                    model.Faculty = auxcareer.Faculty.Name;
                    model.Career = auxcareer.Name;
                }
                else
                {
                    var careersByClaim = await _careerService.GetCareersByClaim(User);
                    var faculties = careersByClaim.Select(x => x.Faculty.Name).Distinct().ToList();
                    var careers = careersByClaim.Select(x => x.Name).ToList();

                    model.Career = string.Join(", ", careers);
                    model.Faculty = string.Join(",", faculties);
                }
            }
            else
            {
                var result = await _sectionService.GetAllByTermIdAsModelA(term.Id, careerId, null, null, null, curriculumId);
                rest = result.ToList();

                if (careerId.HasValue && careerId != Guid.Empty)
                {
                    var auxcareer = (await _careerService.GetCareerFacultyById(careerId.Value)).FirstOrDefault();
                    model.Faculty = auxcareer.Faculty.Name;
                    model.Career = auxcareer.Name;
                }
                else
                {
                    model.Career = "Todas";
                    model.Faculty = "Todas";
                }
            }

            model.List = rest.Select(x => new Report2Row
            {
                Course = x.Course,
                Cycle = x.Cycle,
                PracticalHours = x.PracticalHours,
                TotalHours = x.TotalHours,
                VirtualHours = x.VirtualHours,
                SeminarHours = x.SeminarHours,
                TheoricalHours = x.TheoricalHours,
                IsElective = x.IsElective,
                Group = x.Group,
                Turn = "",
                NumberStudents = x.NumberStudents,
                PlantTeacher = x.PlantTeacher,
                TeacherFromAnotherSchool = x.TeacherFromAnotherSchool,
                SchoolOfOrigin = x.SchoolOfOrigin,
                AcademicDepartment = x.AcademicDepartment,//
                Faculty = x.Faculty,//
                Career = x.Career,

                Teachers = x.Teacher,
                AcademicDepartments = x.AcademicDepartmentTeacher
            }).ToList();

            //DETAILS
            worksheet.Column(2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            worksheet.Cell(1, 2).Value = "Facultad";
            worksheet.Cell(1, 2).Style.Font.Bold = true;

            worksheet.Column(3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            worksheet.Cell(1, 3).Value = model.Faculty;

            worksheet.Column(2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            worksheet.Cell(2, 2).Value = "Escuela Profesional";
            worksheet.Cell(2, 2).Style.Font.Bold = true;

            worksheet.Column(3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            worksheet.Cell(2, 3).Value = model.Career;
            //worksheet.Cell(2, 1).Style.Font.Bold = true;

            var row = 5;
            const int Counter = 1;
            const int CAREER = 2;
            const int COURSE = 3;
            const int CYCLE = 4;
            const int TYPE = 5;
            //const int HT = 4;
            //const int HP = 5;
            //const int HL = 6;
            const int THEORICAL_HOURS = 6;
            const int VIRUTAL_HOURS = 7;
            const int SEMINAR_HOURS = 8;
            const int PRACTICAL_HOURS = 9;
            const int TOTAL_HOURS = 10;
            const int GROUP = 11;
            const int TURN = 12;
            const int NUMBER_STUDENTS = 13;
            const int TEACHER = 14;
            const int ACADEMIC_DEPARTMENT = 15;

            var countr = 1;
            if (model.List != null)
                foreach (var item in model.List)
                {
                    if (item != null)
                    {
                        SetInformationStyle(worksheet, row, Counter, (countr).ToString());
                        SetInformationStyle(worksheet, row, CAREER, item.Career);
                        SetInformationStyle(worksheet, row, COURSE, item.Course);
                        SetInformationStyle(worksheet, row, CYCLE, item.Cycle);
                        SetInformationStyle(worksheet, row, TYPE, item.IsElective ? "E" : "O");
                        SetInformationStyle(worksheet, row, THEORICAL_HOURS, item.TheoricalHours.ToString());
                        SetInformationStyle(worksheet, row, VIRUTAL_HOURS, item.VirtualHours.ToString());
                        SetInformationStyle(worksheet, row, SEMINAR_HOURS, item.SeminarHours.ToString());
                        SetInformationStyle(worksheet, row, PRACTICAL_HOURS, item.PracticalHours.ToString());
                        SetInformationStyle(worksheet, row, TOTAL_HOURS, item.TotalHours.ToString());
                        SetInformationStyle(worksheet, row, GROUP, item.Group);
                        SetInformationStyle(worksheet, row, TURN, item.Turn);
                        SetInformationStyle(worksheet, row, NUMBER_STUDENTS, item.NumberStudents.ToString());
                        SetInformationStyle(worksheet, row, TEACHER, string.Join(Environment.NewLine, item.Teachers));
                        SetInformationStyle(worksheet, row, ACADEMIC_DEPARTMENT, string.Join(Environment.NewLine, item.AcademicDepartments));
                        row++;
                        countr++;
                    }
                }
        }
        protected static void AcademicChargeCreateHeaderRow(IXLWorksheet worksheet)
        {
            const int position = 4;
            var column = 0;

            worksheet.Column(++column).Width = 5;
            SetHeaderRowStyle(worksheet, "#", column, position);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "CÓDIGO", column, position);

            worksheet.Column(++column).Width = 50;
            SetHeaderRowStyle(worksheet, "ÁREA CURRICULAR", column, position);
            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "CICLO", column, position);

            worksheet.Column(++column).Width = 50;
            SetHeaderRowStyle(worksheet, "GRUPO", column, position);

            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "TURNO", column, position);

            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "N° AULA", column, position);

            worksheet.Column(++column).Width = 10;
            SetHeaderRowStyle(worksheet, "N° ESTUDIANTES", column, position);

            worksheet.Column(++column).Width = 60;
            SetHeaderRowStyle(worksheet, "COMPONENTE CURRICULAR", column, position);

            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "HT", column, position);

            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "HP", column, position);

            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "HS", column, position);

            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "HV", column, position);

            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "CR", column, position);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "LUNES", column, position);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "MARTES", column, position);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "MIÉRCOLES", column, position);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "JUEVES", column, position);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "VIERNES", column, position);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "SÁBADO", column, position);

            worksheet.Column(++column).Width = 30;
            SetHeaderRowStyle(worksheet, "DOCENTE", column, position);

            worksheet.SheetView.FreezeRows(position);
        }
        private async Task LoadAcademicChargePatternInformation(IXLWorksheet worksheet, Guid termId, Guid? careerId, Guid? curriculumId)
        {
            var term = await _termService.Get(termId);

            var model = new Report3ViewModel();

            var rest = new List<REPOSITORY.Repositories.Enrollment.Templates.TeacherSection.TeacherSectionTemplateC>();
            if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) ||
                User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_SECRETARY))
            {
                var user = await _userService.GetUserByClaim(User);
                var result = await _teacherSectionService.GetAllAsModelCByTermId(term.Id, careerId, null, null, User, null, curriculumId);
                rest = result.ToList();

                if (careerId.HasValue && careerId != Guid.Empty)
                {
                    var auxcareer = (await _careerService.GetCareerFacultyById(careerId.Value)).FirstOrDefault();
                    model.Faculty = auxcareer.Faculty.Name;
                    model.Career = auxcareer.Name;
                }
                else
                {
                    var careersByClaim = await _careerService.GetCareersByClaim(User);
                    var faculties = careersByClaim.Select(x => x.Faculty.Name).Distinct().ToList();
                    var careers = careersByClaim.Select(x => x.Name).ToList();

                    model.Career = string.Join(", ", careers);
                    model.Faculty = string.Join(",", faculties);
                }
            }
            else
            {
                var result = await _teacherSectionService.GetAllAsModelCByTermId(term.Id, careerId, null, null, null, null, curriculumId);
                rest = result.ToList();

                if (careerId.HasValue && careerId != Guid.Empty)
                {
                    var auxcareer = (await _careerService.GetCareerFacultyById(careerId.Value)).FirstOrDefault();
                    model.Faculty = auxcareer.Faculty.Name;
                    model.Career = auxcareer.Name;
                }
                else
                {
                    model.Career = "Todas";
                    model.Faculty = "Todas";
                }
            }



            model.List = rest.Select(x => new Report3Row
            {
                HT = x.HT,
                HP = x.HP,
                HV = x.HV,
                HS = x.HS,
                Group = x.Group,
                Cycle = x.Cycle,
                AcademicDepartment = x.AcademicDepartment,
                Category = x.Category,
                Condition = x.Condition,
                Course = x.Course,
                CourseCode = x.CourseCode,
                CourseArea = x.CourseArea,
                CourseName = x.CourseName,
                Grade = x.Grade,
                Teacher = x.Teacher,
                TotalHours = x.TotalHours,
                Turn = x.Turn,
                NumberStudents = x.NumberStudents,
                ClassRoom = x.ClassRoom,
                Monday = string.Join(" / ", x.SessionTypes
                                    .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.MONDAY)
                                    .Select(y => y.StartTime.ToLocalDateTimeFormatUtc() + " - " + y.EndTime.ToLocalDateTimeFormatUtc())
                                    .ToList()),
                Tuesday = string.Join(" / ", x.SessionTypes
                                    .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.TUESDAY)
                                    .Select(y => y.StartTime.ToLocalDateTimeFormatUtc() + " - " + y.EndTime.ToLocalDateTimeFormatUtc())
                                    .ToList()),
                Wednesday = string.Join(" / ", x.SessionTypes
                                    .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.WEDNESDAY)
                                    .Select(y => y.StartTime.ToLocalDateTimeFormatUtc() + " - " + y.EndTime.ToLocalDateTimeFormatUtc())
                                    .ToList()),
                Thursday = string.Join(" / ", x.SessionTypes
                                    .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.THURSDAY)
                                    .Select(y => y.StartTime.ToLocalDateTimeFormatUtc() + " - " + y.EndTime.ToLocalDateTimeFormatUtc())
                                    .ToList()),
                Friday = string.Join(" / ", x.SessionTypes
                                    .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.FRIDAY)
                                    .Select(y => y.StartTime.ToLocalDateTimeFormatUtc() + " - " + y.EndTime.ToLocalDateTimeFormatUtc())
                                    .ToList()),
                Saturday = string.Join(" / ", x.SessionTypes
                                    .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.SATURDAY)
                                    .Select(y => y.StartTime.ToLocalDateTimeFormatUtc() + " - " + y.EndTime.ToLocalDateTimeFormatUtc())
                                    .ToList())
            }).ToList();

            //DETAILS
            worksheet.Column(2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            worksheet.Cell(1, 2).Value = "Facultad";
            worksheet.Cell(1, 2).Style.Font.Bold = true;

            worksheet.Column(3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            worksheet.Cell(1, 3).Value = model.Faculty;

            worksheet.Column(2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            worksheet.Cell(2, 2).Value = "Escuela Profesional";
            worksheet.Cell(2, 2).Style.Font.Bold = true;

            worksheet.Column(3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            worksheet.Cell(2, 3).Value = model.Career;
            //worksheet.Cell(2, 1).Style.Font.Bold = true;

            var row = 5;
            const int Counter = 1;
            const int COURSE_CODE = 2;
            const int COURSE_AREA = 3;
            const int CYCLE = 4;
            const int GROUP = 5;
            const int TURN = 6;
            const int CLASSROOM = 7;
            const int NUMBER_STUDENTS = 8;
            const int COURSE_NAME = 9;
            const int HT = 10;
            const int HP = 11;
            const int HS = 12;
            const int HV = 13;
            const int CR = 14;
            const int MONDAY = 15;
            const int TUESDAY = 16;
            const int WEDNESDAY = 17;
            const int THURSDAY = 18;
            const int FRIDAY = 19;
            const int SATURDAY = 20;
            const int TEACHER = 21;

            var countr = 1;
            if (model.List != null)
                foreach (var item in model.List)
                {
                    if (item != null)
                    {
                        SetInformationStyle(worksheet, row, Counter, (countr).ToString());

                        SetInformationStyle(worksheet, row, COURSE_AREA, item.CourseArea);
                        SetInformationStyle(worksheet, row, COURSE_CODE, $"'{item.CourseCode}");
                        SetInformationStyle(worksheet, row, CLASSROOM, item.ClassRoom.ToString());
                        SetInformationStyle(worksheet, row, COURSE_NAME, item.CourseName);
                        SetInformationStyle(worksheet, row, CR, item.Credits.ToString());
                        SetInformationStyle(worksheet, row, MONDAY, item.Monday.ToString());
                        SetInformationStyle(worksheet, row, TUESDAY, item.Tuesday.ToString());
                        SetInformationStyle(worksheet, row, WEDNESDAY, item.Wednesday.ToString());
                        SetInformationStyle(worksheet, row, THURSDAY, item.Thursday.ToString());
                        SetInformationStyle(worksheet, row, FRIDAY, item.Friday.ToString());
                        SetInformationStyle(worksheet, row, SATURDAY, item.Saturday.ToString());
                        SetInformationStyle(worksheet, row, TEACHER, item.Teacher);
                        SetInformationStyle(worksheet, row, CYCLE, item.Cycle);
                        SetInformationStyle(worksheet, row, HT, item.HT.ToString());
                        SetInformationStyle(worksheet, row, HP, item.HP.ToString());
                        SetInformationStyle(worksheet, row, HS, item.HS.ToString());
                        SetInformationStyle(worksheet, row, HV, item.HV.ToString());
                        SetInformationStyle(worksheet, row, GROUP, item.Group);
                        SetInformationStyle(worksheet, row, TURN, item.Turn);
                        SetInformationStyle(worksheet, row, NUMBER_STUDENTS, item.NumberStudents.ToString());
                        row++;
                        countr++;
                    }
                }
        }
        /// <summary>
        /// Detalle de la distribucion de las horas asignadas a las secciones 
        /// </summary>
        /// <param name="termId">Id del periodo</param>
        /// <param name="careerId">Id de la carrera</param>
        /// <param name="curriculumId">Id del plan de estudio</param>
        /// <returns>Devuelve un archivo en formato EXCEL</returns>
        [Route("distribucion-horaria/excel/{termId}/")]
        [Route("distribucion-horaria/excel/{termId}/{careerId}")]
        [Route("distribucion-horaria/excel/{termId}/{careerId}/{curriculumId}")]
        public async Task<IActionResult> PrintAcademicDistributionExcelDataTable(Guid termId, Guid? careerId = null, Guid? curriculumId = null)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Reporte");

                AcademicDistributionCreateHeaderRow(worksheet);
                try
                {
                    await LoadAcademicDistributionPatternInformation(worksheet, termId, careerId, curriculumId);
                }
                catch (Exception e)
                {
                    return BadRequest(e.Message);
                }

                worksheet.RangeUsed();

                Response.Cookies.Append("fileDownload", "true", new CookieOptions { Expires = DateTimeOffset.UtcNow.AddHours(1) });

                using (var memoryStream = new MemoryStream())
                {
                    workbook.SaveAs(memoryStream);
                    return File(memoryStream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "consolidado_distribución_carga_académica_docente" + DateTime.Now.ToString("dd/MM") + ".xlsx");
                }
            }
        }
        /// <summary>
        /// Detalle de la distribucion de las horas asignadas a las seccioneS
        /// </summary>
        /// <param name="termId">Id del periodo</param>
        /// <param name="careerId">Id de la carrera</param>
        /// <param name="curriculumId">Id del plan de estudio</param>
        /// <returns>Devuelve un archivo en formato PDF</returns>
        [Route("distribucion-horaria/{termId}/")]
        [Route("distribucion-horaria/{termId}/{careerId}")]
        [Route("distribucion-horaria/{termId}/{careerId}/{curriculumId}")]
        public async Task<IActionResult> Report3(Guid termId, Guid? careerId = null, Guid? curriculumId = null)
        {
            var model = new Report3ViewModel();
            var term = await _termService.Get(termId);

            model.HeaderText = _reportSettings.Report3HeaderText;

            model.image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");
            model.Year = term.Year;
            model.Cycle = term.Name;
            model.Curriculum = "Todos";

            ///////////////////////////////////

            ///////////////////////////////////

            var rest = new List<REPOSITORY.Repositories.Enrollment.Templates.TeacherSection.TeacherSectionTemplateC>();
            if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) ||
                User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_SECRETARY))
            {
                var user = await _userService.GetUserByClaim(User);
                var result = await _teacherSectionService.GetAllAsModelCByTermId(term.Id, careerId, null, null, User, null, curriculumId);
                rest = result.ToList();

                if (careerId.HasValue && careerId != Guid.Empty)
                {
                    var auxcareer = (await _careerService.GetCareerFacultyById(careerId.Value)).FirstOrDefault();
                    model.Faculty = auxcareer.Faculty.Name;
                    model.Career = auxcareer.Name;
                }
                else
                {
                    var careersByClaim = await _careerService.GetCareersByClaim(User);
                    var faculties = careersByClaim.Select(x => x.Faculty.Name).Distinct().ToList();
                    var careers = careersByClaim.Select(x => x.Name).ToList();

                    model.Career = string.Join(", ", careers);
                    model.Faculty = string.Join(",", faculties);
                }
            }
            else
            {
                var result = await _teacherSectionService.GetAllAsModelCByTermId(term.Id, careerId, null, null, null, null, curriculumId);
                rest = result.ToList();

                if (careerId.HasValue && careerId != Guid.Empty)
                {
                    var auxcareer = (await _careerService.GetCareerFacultyById(careerId.Value)).FirstOrDefault();
                    model.Faculty = auxcareer.Faculty.Name;
                    model.Career = auxcareer.Name;
                }
            }

            if (curriculumId.HasValue && curriculumId != Guid.Empty)
            {
                var currciulum = await _context.Curriculums.Where(x => x.Id == curriculumId).FirstOrDefaultAsync();
                model.Curriculum = currciulum.Code;
            }

            model.List = rest.Select(x => new Report3Row
            {
                HT = x.HT,
                HP = x.HP,
                HS = x.HS,
                HV = x.HV,
                Group = x.Group,
                Cycle = x.Cycle,
                AcademicDepartment = x.AcademicDepartment,
                Category = x.Category,
                Condition = x.Condition,
                Course = x.Course,
                Grade = x.Grade,
                Teacher = x.Teacher,
                TotalHours = x.TotalHours,
                Turn = x.Turn,
                NumberStudents = x.NumberStudents,
            }).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"Reporte Distribucion de Carga Académica"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/AcademicCharge/Report3.cshtml", model);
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
        protected static void AcademicDistributionCreateHeaderRow(IXLWorksheet worksheet)
        {
            const int position = 4;
            var column = 0;

            worksheet.Column(++column).Width = 5;
            SetHeaderRowStyle(worksheet, "#", column, position);

            worksheet.Column(++column).Width = 30;
            SetHeaderRowStyle(worksheet, "APELLIDOS Y NOMBRES DEL DOCENTE", column, position);

            worksheet.Column(++column).Width = 30;
            SetHeaderRowStyle(worksheet, "CATEGORIA, CONDICION O TIPO", column, position);

            worksheet.Column(++column).Width = 30;
            SetHeaderRowStyle(worksheet, "DEDICACION", column, position);

            worksheet.Column(++column).Width = 30;
            SetHeaderRowStyle(worksheet, "COMPONENTES CURRICULARES", column, position);

            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "CICLO", column, position);

            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "HT", column, position);

            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "HP", column, position);

            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "HS", column, position);

            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "HV", column, position);

            worksheet.Column(++column).Width = 50;
            SetHeaderRowStyle(worksheet, "GRUPO", column, position);

            worksheet.Column(++column).Width = 6;
            SetHeaderRowStyle(worksheet, "TURNO", column, position);

            worksheet.Column(++column).Width = 10;
            SetHeaderRowStyle(worksheet, "N° ESTUDIANTES", column, position);

            worksheet.Column(++column).Width = 40;
            SetHeaderRowStyle(worksheet, "ESCUELA A LA QUE BRINDA SERVICIOS", column, position);

            worksheet.Column(++column).Width = 20;
            SetHeaderRowStyle(worksheet, "TOTAL DE HORAS CARGA ACADEMICA", column, position);

            worksheet.Column(++column).Width = 40;
            SetHeaderRowStyle(worksheet, "OBS.", column, position);

            worksheet.SheetView.FreezeRows(position);
        }
        private async Task LoadAcademicDistributionPatternInformation(IXLWorksheet worksheet, Guid termId, Guid? careerId, Guid? curriculumId)
        {
            var term = await _termService.Get(termId);

            var model = new Report3ViewModel();
            var rest = new List<REPOSITORY.Repositories.Enrollment.Templates.TeacherSection.TeacherSectionTemplateC>();
            if (User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_COORDINATOR) ||
                User.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY) ||
                User.IsInRole(ConstantHelpers.ROLES.ACADEMIC_SECRETARY))
            {
                var user = await _userService.GetUserByClaim(User);
                var result = await _teacherSectionService.GetAllAsModelCByTermId(term.Id, careerId, null, null, User, null, curriculumId);
                rest = result.ToList();

                if (careerId.HasValue && careerId != Guid.Empty)
                {
                    var auxcareer = (await _careerService.GetCareerFacultyById(careerId.Value)).FirstOrDefault();
                    model.Faculty = auxcareer.Faculty.Name;
                    model.Career = auxcareer.Name;
                }
                else
                {
                    var careersByClaim = await _careerService.GetCareersByClaim(User);
                    var faculties = careersByClaim.Select(x => x.Faculty.Name).Distinct().ToList();
                    var careers = careersByClaim.Select(x => x.Name).ToList();

                    model.Career = string.Join(", ", careers);
                    model.Faculty = string.Join(",", faculties);
                }
            }
            else
            {
                var result = await _teacherSectionService.GetAllAsModelCByTermId(term.Id, careerId, null, null, null, null, curriculumId);
                rest = result.ToList();

                if (careerId.HasValue && careerId != Guid.Empty)
                {
                    var auxcareer = (await _careerService.GetCareerFacultyById(careerId.Value)).FirstOrDefault();
                    model.Faculty = auxcareer.Faculty.Name;
                    model.Career = auxcareer.Name;
                }
                else
                {
                    model.Career = "Todas";
                    model.Faculty = "Todas";
                }
            }
            model.List = rest.Select(x => new Report3Row
            {
                Teacher = x.Teacher,
                Category = x.Category,
                Grade = x.Grade,
                Course = x.Course,
                Cycle = x.Cycle,
                HT = x.HT,
                HP = x.HP,
                HS = x.HS,
                HV = x.HV,
                Group = x.Group,
                Turn = x.Turn,
                NumberStudents = x.NumberStudents,
                AcademicDepartment = x.AcademicDepartment,
                TotalHours = x.TotalHours,
                Condition = x.Condition,
            }).ToList();


            //DETAILS
            worksheet.Column(2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            worksheet.Cell(1, 2).Value = "Facultad";
            worksheet.Cell(1, 2).Style.Font.Bold = true;

            worksheet.Column(3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            worksheet.Cell(1, 3).Value = model.Faculty;

            worksheet.Column(2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            worksheet.Cell(2, 2).Value = "Escuela Profesional";
            worksheet.Cell(2, 2).Style.Font.Bold = true;

            worksheet.Column(3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
            worksheet.Cell(2, 3).Value = model.Career;
            //worksheet.Cell(2, 1).Style.Font.Bold = true;

            var row = 5;
            const int Counter = 1;
            const int TEACHER = 2;
            const int CATEGORY = 3;
            const int GRADE = 4;
            const int COURSE = 5;
            const int CYCLE = 6;
            const int HT = 7;
            const int HP = 8;
            const int HS = 9;
            const int HV = 10;
            const int GROUP = 11;
            const int TURN = 12;
            const int NUMBER_STUDENTS = 13;
            const int ACADEMIC_DEPARTAMENT = 14;
            const int TOTAL_HOURS = 15;
            const int OBSERVATIONS = 16;
            //const int CONDITION = 15;

            var countr = 1;
            if (model.List != null)
                foreach (var item in model.List)
                {
                    if (item != null)
                    {
                        SetInformationStyle(worksheet, row, Counter, (countr).ToString());

                        SetInformationStyle(worksheet, row, TEACHER, item.Teacher);
                        SetInformationStyle(worksheet, row, CATEGORY, item.Category);
                        SetInformationStyle(worksheet, row, GRADE, item.Grade);
                        SetInformationStyle(worksheet, row, COURSE, item.Course);
                        SetInformationStyle(worksheet, row, CYCLE, item.Cycle);
                        SetInformationStyle(worksheet, row, HT, item.HT.ToString());
                        SetInformationStyle(worksheet, row, HP, item.HP.ToString());
                        SetInformationStyle(worksheet, row, HS, item.HS.ToString());
                        SetInformationStyle(worksheet, row, HV, item.HV.ToString());
                        SetInformationStyle(worksheet, row, GROUP, item.Group);
                        SetInformationStyle(worksheet, row, TURN, item.Turn);
                        SetInformationStyle(worksheet, row, NUMBER_STUDENTS, item.NumberStudents.ToString());
                        SetInformationStyle(worksheet, row, ACADEMIC_DEPARTAMENT, item.AcademicDepartment);
                        SetInformationStyle(worksheet, row, TOTAL_HOURS, item.TotalHours.ToString());
                        SetInformationStyle(worksheet, row, OBSERVATIONS, "");
                        row++;
                        countr++;
                    }
                }
        }
        protected static void SetHeaderRowStyle(IXLWorksheet worksheet, string headerName, int column, int? position = 1)
        {
            var fillColor = XLColor.FromArgb(0x0c618c);
            var outsideBorderColor = XLColor.FromArgb(0x55acd8);
            var fontColor = XLColor.White;
            const XLBorderStyleValues outsideBorder = XLBorderStyleValues.Thin;
            const XLAlignmentHorizontalValues alignmentHorizontal = XLAlignmentHorizontalValues.Left;

            worksheet.Column(column).Style.Alignment.Horizontal = alignmentHorizontal;
            worksheet.Cell(position.Value, column).Value = headerName;
            worksheet.Cell(position.Value, column).Style.Font.Bold = true;
            worksheet.Cell(position.Value, column).Style.Font.FontColor = fontColor;
            worksheet.Cell(position.Value, column).Style.Fill.BackgroundColor = fillColor;
            worksheet.Cell(position.Value, column).Style.Border.OutsideBorder = outsideBorder;
            worksheet.Cell(position.Value, column).Style.Border.OutsideBorderColor = outsideBorderColor;
        }
        protected static void SetInformationStyle(IXLWorksheet worksheet, int row, int column, string data)
        {
            const XLBorderStyleValues outsideBorder = XLBorderStyleValues.Thin;
            var outsideBorderColor = XLColor.FromArgb(0x55acd8);

            worksheet.Cell(row, column).Value = data;
            worksheet.Cell(row, column).Style.Border.OutsideBorder = outsideBorder;
            worksheet.Cell(row, column).Style.Border.OutsideBorderColor = outsideBorderColor;
        }
        private async Task<IActionResult> ReportFormat1(Guid termId, ENTITIES.Models.Generals.Teacher teacher, ReportCoreViewModel model)
        {
            var rest = await _teacherSectionService.GetAllAsModelCByTermId(termId, teacher.CareerId, teacherId: teacher.UserId);
            model.List = rest.Select(x => new Report3Row
            {
                ClassRoomName = x.ClassRoomName,
                HT = x.HT,
                HP = x.HP,
                HS = x.HS,
                HV = x.HV,
                Group = x.Group,
                Cycle = x.Cycle,
                AcademicDepartment = x.AcademicDepartment,
                Category = x.Category,
                Condition = x.Condition,
                Course = x.Course,
                Grade = x.Grade,
                CourseCode = x.CourseCode,
                CareerCode = x.CareerCode,
                CourseArea = x.CourseArea,
                CourseName = x.CourseName,
                Teacher = x.Teacher,
                TotalHours = x.TotalHours,
                Turn = x.Turn,
                NumberStudents = x.NumberStudents,
                Section = x.Section,
                SessionTypeTemplates = x.SessionTypes.Select(y => new SessionTypeTemplate
                {
                    WeekDay = y.WeekDay,
                    Duration = y.Duration.ToString("0.00"),
                    Range = $"{y.StartTime.ToLocalDateTimeUtc():HH:mm} - {y.EndTime.ToLocalDateTimeUtc():HH:mm}",
                    SessionType = y.SessionType
                }).ToList(),
                Monday = string.Join(" / ", x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.MONDAY)
                                .Select(y => ($"{y.StartTime.ToLocalDateTimeUtc():HH:mm} - {y.EndTime.ToLocalDateTimeUtc():HH:mm}"))
                                .ToList()),
                Tuesday = string.Join(" / ", x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.TUESDAY)
                                .Select(y => ($"{y.StartTime.ToLocalDateTimeUtc():HH:mm} - {y.EndTime.ToLocalDateTimeUtc():HH:mm}"))
                                .ToList()),
                Wednesday = string.Join(" / ", x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.WEDNESDAY)
                                .Select(y => ($"{y.StartTime.ToLocalDateTimeUtc():HH:mm} - {y.EndTime.ToLocalDateTimeUtc():HH:mm}"))
                                .ToList()),
                Thursday = string.Join(" / ", x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.THURSDAY)
                                .Select(y => ($"{y.StartTime.ToLocalDateTimeUtc():HH:mm} - {y.EndTime.ToLocalDateTimeUtc():HH:mm}"))
                                .ToList()),
                Friday = string.Join(" / ", x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.FRIDAY)
                                .Select(y => ($"{y.StartTime.ToLocalDateTimeUtc():HH:mm} - {y.EndTime.ToLocalDateTimeUtc():HH:mm}"))
                                .ToList()),
                Saturday = string.Join(" / ", x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.SATURDAY)
                                .Select(y => ($"{y.StartTime.ToLocalDateTimeUtc():HH:mm} - {y.EndTime.ToLocalDateTimeUtc():HH:mm}"))
                                .ToList()),
                /////////////////////////////
                SessionTypeMonday = x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.TUESDAY)
                                .Select(y => y.SessionType)
                                .FirstOrDefault(),
                SessionTypeTuesday = x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.TUESDAY)
                                .Select(y => y.SessionType)
                                .FirstOrDefault(),
                SessionTypeWednesday = x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.WEDNESDAY)
                                .Select(y => y.SessionType)
                                .FirstOrDefault(),
                SessionTypeThursday = x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.THURSDAY)
                                .Select(y => y.SessionType)
                                .FirstOrDefault(),
                SessionTypeFriday = x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.FRIDAY)
                                .Select(y => y.SessionType)
                                .FirstOrDefault(),
                SessionTypeSaturday = x.SessionTypes
                                .Where(y => y.WeekDay == ConstantHelpers.WEEKDAY.SATURDAY)
                                .Select(y => y.SessionType)
                                .FirstOrDefault(),
                SessionTypes = x.SessionTypes
                                .Select(y => y.SessionType)
                                .ToList(),
            }).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 15, Left = 5, Right = 5 },
                DocumentTitle = $"Reporte Carga Académica",
            };
            var footerSettings = new DinkToPdf.FooterSettings
            {
                FontName = "Arial",
                FontSize = 6,
                Spacing = 10,
                Line = true,
                Left = "\nFecha de impresion: " + DateTime.UtcNow.ToLocalDateFormat(),
                //Right = "Pág. [page]",
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/AcademicCharge/ReportUNJBG.cshtml", model);
            var partialview = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/AcademicCharge/_ReportUNJBG.cshtml", "");
            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = footerSettings
            };
            var objectSettingsPartial = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = partialview,
                WebSettings = { DefaultEncoding = "utf-8" },
                FooterSettings = footerSettings
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var pdf2 = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettingsPartial }
            };

            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            var fileByte = _dinkConverter.Convert(pdf);
            byte[] fileByte2 = _dinkConverter.Convert(pdf2);


            var mainPdf = PdfReader.Open(new MemoryStream(fileByte), PdfDocumentOpenMode.Import);
            var partialPdf = PdfReader.Open(new MemoryStream(fileByte2), PdfDocumentOpenMode.Import);


            MemoryStream stream = new MemoryStream();
            using (PdfDocument outPdf = new PdfDocument())
            {
                outPdf.Info.Title = "Acta de Notas";
                CopyPages(mainPdf, outPdf);
                CopyPages(partialPdf, outPdf);

                outPdf.Save(stream, false);
            }

            byte[] bytes = stream.ToArray();

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            //return File(bytes, "application/pdf", "Acta de Notas.pdf");
            return File(bytes, "application/pdf");
        }
        private async Task<IActionResult> StandardFormat(Guid termId, ENTITIES.Models.Generals.Teacher teacher, ReportCoreViewModel model)
        {
            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"Carga Académica de {model.teacherName}"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/AcademicCharge/Report.cshtml", model);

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

            return File(fileByte, "application/pdf");
        }
        private string GetClassShift(TimeSpan startTime, List<Tuple<TimeSpan, string>> shifts)
        {
            foreach (var item in shifts)
            {
                if (startTime < item.Item1)
                    return item.Item2;
            }

            return "-";
        }

        /// <summary>
        /// Reporte de los horarios por curso / seccion asignado a los docentes en base a un periodo academico
        /// </summary>
        /// <param name="termId">Id del periodo</param>
        /// <param name="academicDepartmentId">Id del departamento académico</param>
        /// <param name="viewAll">Parametro de ver todos</param>
        /// <returns>Devuelve un archivo en formato EXCEL</returns>
        [HttpGet("reporte-consolidado-carga-academica-excel")]
        public async Task<IActionResult> GetConsolidatedAcademicLoadReportExcel(Guid termId, Guid? academicDepartmentId, bool viewAll)
        {
            var result = await _teacherSectionService.GetConsolidatedAcademicLoadReport(termId, academicDepartmentId, viewAll);
            var img = Path.Combine(_webHostEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var fileName = $"Reporte de Consolidado de Carga Académica.xlsx";

            using (var wb = new XLWorkbook())
            {
                var ws = wb.AddWorksheet("Reporte Consolidado");

                var mergeRangeColumn = 'I';

                //if (!string.IsNullOrEmpty(img))
                //{
                //    using (var memoryStream = new MemoryStream(System.IO.File.ReadAllBytes(img)))
                //    {
                //        ws.AddPicture(memoryStream).MoveTo(ws.Cell("A1")).Scale(0.5);
                //    }
                //}

                ws.Cell(2, 1).Value = CORE.Helpers.GeneralHelpers.GetInstitutionName().ToUpper();
                ws.Cell(2, 1).Style.Font.FontSize = 12;
                ws.Cell(2, 1).Style.Font.Bold = true;
                ws.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Range($"A2:{mergeRangeColumn}2").Merge();

                if (academicDepartmentId.HasValue && academicDepartmentId != Guid.Empty)
                {
                    var academicDepartment = await _context.AcademicDepartments.Where(x => x.Id == academicDepartmentId).FirstOrDefaultAsync();
                    ws.Cell(3, 1).Value = $"Reporte Consolidado de Carga Académica ({academicDepartment.Name})";
                }

                else
                {
                    ws.Cell(3, 1).Value = "Reporte Consolidado de Carga Académica ";

                }
                ws.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Range($"A3:{mergeRangeColumn}3").Merge();

                ws.Cell(6, 1).Value = "Departamento Académico";
                ws.Cell(6, 1).Style.Font.FontSize = 11;
                ws.Cell(6, 1).Style.Font.Bold = true;
                ws.Cell(6, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 1).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 2).Value = "Nombre del Docente";
                ws.Cell(6, 2).Style.Font.FontSize = 11;
                ws.Cell(6, 2).Style.Font.Bold = true;
                ws.Cell(6, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 2).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 3).Value = "Curso";
                ws.Cell(6, 3).Style.Font.FontSize = 11;
                ws.Cell(6, 3).Style.Font.Bold = true;
                ws.Cell(6, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 3).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 3).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 4).Value = "Sección";
                ws.Cell(6, 4).Style.Font.FontSize = 11;
                ws.Cell(6, 4).Style.Font.Bold = true;
                ws.Cell(6, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 4).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 4).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 5).Value = "Lunes";
                ws.Cell(6, 5).Style.Font.FontSize = 11;
                ws.Cell(6, 5).Style.Font.Bold = true;
                ws.Cell(6, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 5).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 5).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 6).Value = "Martes";
                ws.Cell(6, 6).Style.Font.FontSize = 11;
                ws.Cell(6, 6).Style.Font.Bold = true;
                ws.Cell(6, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 6).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 6).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 6).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 7).Value = "Miércoles";
                ws.Cell(6, 7).Style.Font.FontSize = 11;
                ws.Cell(6, 7).Style.Font.Bold = true;
                ws.Cell(6, 7).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 7).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 7).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 7).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 8).Value = "Jueves";
                ws.Cell(6, 8).Style.Font.FontSize = 11;
                ws.Cell(6, 8).Style.Font.Bold = true;
                ws.Cell(6, 8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 8).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 8).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 8).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 9).Value = "Viernes";
                ws.Cell(6, 9).Style.Font.FontSize = 11;
                ws.Cell(6, 9).Style.Font.Bold = true;
                ws.Cell(6, 9).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 9).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 9).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 9).Style.Border.OutsideBorderColor = XLColor.Black;

                ws.Cell(6, 10).Value = "Sábado";
                ws.Cell(6, 10).Style.Font.FontSize = 11;
                ws.Cell(6, 10).Style.Font.Bold = true;
                ws.Cell(6, 10).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                ws.Cell(6, 10).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                ws.Cell(6, 10).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(6, 10).Style.Border.OutsideBorderColor = XLColor.Black;


                var index = 7;
                foreach (var item in result)
                {
                    var toAdd = item.Details.Count();
                    var toMergue = index + toAdd - 1;
                    ws.Cell(index, 1).Value = item.AcademicDepartment;
                    ws.Range(index, 1, toMergue, 1).Merge();
                    ws.Range(index, 1, toMergue, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Range(index, 1, toMergue, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range(index, 1, toMergue, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    ws.Range(index, 1, toMergue, 1).Style.Border.OutsideBorderColor = XLColor.Black;

                    ws.Cell(index, 2).Value = item.Teacher;
                    ws.Range(index, 2, toMergue, 2).Merge();
                    ws.Range(index, 2, toMergue, 2).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Range(index, 2, toMergue, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    ws.Range(index, 2, toMergue, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    ws.Range(index, 2, toMergue, 2).Style.Border.OutsideBorderColor = XLColor.Black;

                    foreach (var detail in item.Details)
                    {
                        ws.Cell(index, 3).Value = detail.Course;
                        ws.Cell(index, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Cell(index, 3).Style.Border.OutsideBorderColor = XLColor.Black;

                        ws.Cell(index, 4).Value = detail.Section;
                        ws.Cell(index, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Cell(index, 4).Style.Border.OutsideBorderColor = XLColor.Black;

                        ws.Cell(index, 5).Value = detail.Monday;
                        ws.Cell(index, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Cell(index, 5).Style.Border.OutsideBorderColor = XLColor.Black;

                        ws.Cell(index, 6).Value = detail.Tuesday;
                        ws.Cell(index, 6).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Cell(index, 6).Style.Border.OutsideBorderColor = XLColor.Black;

                        ws.Cell(index, 7).Value = detail.Wednesday;
                        ws.Cell(index, 7).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Cell(index, 7).Style.Border.OutsideBorderColor = XLColor.Black;

                        ws.Cell(index, 8).Value = detail.Thursday;
                        ws.Cell(index, 8).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Cell(index, 8).Style.Border.OutsideBorderColor = XLColor.Black;

                        ws.Cell(index, 9).Value = detail.Friday;
                        ws.Cell(index, 9).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Cell(index, 9).Style.Border.OutsideBorderColor = XLColor.Black;

                        ws.Cell(index, 10).Value = detail.Staurday;
                        ws.Cell(index, 10).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        ws.Cell(index, 10).Style.Border.OutsideBorderColor = XLColor.Black;
                        index++;
                    }
                }

                ws.Cells().Style.Alignment.WrapText = true;
                ws.Columns().AdjustToContents();
                ws.Rows().AdjustToContents();


                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
        /// <summary>
        /// Reporte de los horarios por curso / seccion asignado a los docentes en base a un periodo academico
        /// </summary>
        /// <param name="termId">Id del periodo</param>
        /// <param name="academicDepartmentId">Id del departamento académico</param>
        /// <param name="viewAll">Parametro de ver todos</param>
        /// <returns>Devuelve un archivo en formato PDF</returns>
        [HttpGet("reporte-consolidado-carga-academica-pdf")]
        public async Task<IActionResult> GetConsolidatedAcademicLoadReportPdf(Guid termId, Guid? academicDepartmentId, bool viewAll)
        {
            var result = await _teacherSectionService.GetConsolidatedAcademicLoadReport(termId, academicDepartmentId, viewAll);
            var model = new ReportConsolidatedViewModel
            {
                Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                Consolidated = result,
                AcademicDepartment = "Todos"
            };

            model.HeaderText = _reportSettings.GetConsolidatedAcademicLoadReportPdfHeaderText;

            if (academicDepartmentId.HasValue && academicDepartmentId != Guid.Empty)
            {
                var academicDepartment = await _context.AcademicDepartments.Where(x => x.Id == academicDepartmentId).FirstOrDefaultAsync();
                model.AcademicDepartment = academicDepartment.Name;
            }

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"Reporte Carga Académica"
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/AcademicCharge/ReportConsolidated.cshtml", model);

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

        [HttpGet("reporte-secciones-horarios-incompletos-pdf")]
        public async Task<IActionResult> SectionIncompleteSchedulesPDF(Guid termId, Guid? careerId, Guid? curriculumId)
        {
            var model = await _sectionService.GetSectionIncompleteSchedulesTemplate(termId, careerId, curriculumId, User);

            model.Img = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/AcademicCharge/SectionIncompleteSchedulesPDF.cshtml", model);

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings =
                {
                    ColorMode = DinkToPdf.ColorMode.Color,
                    Orientation = DinkToPdf.Orientation.Landscape,
                    PaperSize = DinkToPdf.PaperKind.A4,
                    Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                    DocumentTitle = $"Horarios Pendientes"
                },
                Objects = {
                        new DinkToPdf.ObjectSettings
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
                    }
                }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            return File(fileByte, "application/pdf");
        }

        [HttpGet("reporte-secciones-horarios-incompletos-excel")]
        public async Task<IActionResult> SectionIncompleteSchedulesEXCEL(Guid termId, Guid? careerId, Guid? curriculumId)
        {
            var model = await _sectionService.GetSectionIncompleteSchedulesTemplate(termId, careerId, curriculumId, User);
            string fileName = $"Listados de horarios pendientes.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add("Secciones");
                var worksheet = wb.Worksheet("Secciones");
                var mergeRangeColumn = 'N';

                worksheet.Cell(2, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                worksheet.Cell(2, 1).Style.Font.FontSize = 12;
                worksheet.Cell(2, 1).Style.Font.Bold = true;
                worksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A2:{mergeRangeColumn}2").Merge();

                worksheet.Cell(3, 1).Value = $"Listado de horarios pendientes";
                worksheet.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A3:{mergeRangeColumn}3").Merge();

                worksheet.Cell(5, 1).Value = "Periodo Académico";
                worksheet.Cell(5, 1).Style.Font.Bold = true;
                worksheet.Cell(5, 1).Style.Font.FontSize = 11;
                worksheet.Cell(5, 2).Value = model.Term ?? "Todos";

                worksheet.Cell(6, 1).Value = "Escuela Profesional";
                worksheet.Cell(6, 1).Style.Font.Bold = true;
                worksheet.Cell(6, 1).Style.Font.FontSize = 11;
                worksheet.Cell(6, 2).Value = model.Career ?? "Todas";

                worksheet.Cell(7, 1).Value = "Plan de Estudio";
                worksheet.Cell(7, 1).Style.Font.Bold = true;
                worksheet.Cell(7, 1).Style.Font.FontSize = 11;
                worksheet.Cell(7, 2).Value = string.IsNullOrEmpty(model.Curriculum) ? "Todos" : $"'{model.Curriculum}";

                //Table
                worksheet.Cell(9, 1).Value = "Código";
                worksheet.Cell(9, 1).Style.Font.Bold = true;
                worksheet.Cell(9, 1).Style.Font.FontSize = 12;
                worksheet.Cell(9, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(9, 1).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(9, 1).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(9, 2).Value = "Curso";
                worksheet.Cell(9, 2).Style.Font.Bold = true;
                worksheet.Cell(9, 2).Style.Font.FontSize = 12;
                worksheet.Cell(9, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(9, 2).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(9, 2).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(9, 3).Value = "Sección";
                worksheet.Cell(9, 3).Style.Font.Bold = true;
                worksheet.Cell(9, 3).Style.Font.FontSize = 12;
                worksheet.Cell(9, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(9, 3).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(9, 3).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(9, 4).Value = "Matriculados";
                worksheet.Cell(9, 4).Style.Font.Bold = true;
                worksheet.Cell(9, 4).Style.Font.FontSize = 12;
                worksheet.Cell(9, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(9, 4).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(9, 4).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(9, 5).Value = "HT";
                worksheet.Cell(9, 5).Style.Font.Bold = true;
                worksheet.Cell(9, 5).Style.Font.FontSize = 12;
                worksheet.Cell(9, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(9, 5).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(9, 5).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(9, 6).Value = "HP";
                worksheet.Cell(9, 6).Style.Font.Bold = true;
                worksheet.Cell(9, 6).Style.Font.FontSize = 12;
                worksheet.Cell(9, 6).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(9, 6).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(9, 6).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(9, 7).Value = "CRED.";
                worksheet.Cell(9, 7).Style.Font.Bold = true;
                worksheet.Cell(9, 7).Style.Font.FontSize = 12;
                worksheet.Cell(9, 7).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(9, 7).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(9, 7).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(9, 8).Value = "Lunes";
                worksheet.Cell(9, 8).Style.Font.Bold = true;
                worksheet.Cell(9, 8).Style.Font.FontSize = 12;
                worksheet.Cell(9, 8).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(9, 8).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(9, 8).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(9, 9).Value = "Martes";
                worksheet.Cell(9, 9).Style.Font.Bold = true;
                worksheet.Cell(9, 9).Style.Font.FontSize = 12;
                worksheet.Cell(9, 9).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(9, 9).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(9, 9).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(9, 10).Value = "Miércoles";
                worksheet.Cell(9, 10).Style.Font.Bold = true;
                worksheet.Cell(9, 10).Style.Font.FontSize = 12;
                worksheet.Cell(9, 10).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(9, 10).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(9, 10).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(9, 11).Value = "Jueves";
                worksheet.Cell(9, 11).Style.Font.Bold = true;
                worksheet.Cell(9, 11).Style.Font.FontSize = 12;
                worksheet.Cell(9, 11).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(9, 11).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(9, 11).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(9, 12).Value = "Viernes";
                worksheet.Cell(9, 12).Style.Font.Bold = true;
                worksheet.Cell(9, 12).Style.Font.FontSize = 12;
                worksheet.Cell(9, 12).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(9, 12).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(9, 12).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(9, 13).Value = "Sábado";
                worksheet.Cell(9, 13).Style.Font.Bold = true;
                worksheet.Cell(9, 13).Style.Font.FontSize = 12;
                worksheet.Cell(9, 13).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(9, 13).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(9, 13).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(9, 14).Value = "Docente(s)";
                worksheet.Cell(9, 14).Style.Font.Bold = true;
                worksheet.Cell(9, 14).Style.Font.FontSize = 12;
                worksheet.Cell(9, 14).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(9, 14).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(9, 14).Style.Fill.BackgroundColor = XLColor.LightGray;

                var start = 10;

                foreach (var item in model.Sections)
                {
                    worksheet.Cell(start, 1).Value = $"'{item.CourseCode}";
                    worksheet.Cell(start, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 1).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 1).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 2).Value = item.Course;
                    worksheet.Cell(start, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 2).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 2).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 3).Value = item.Section;
                    worksheet.Cell(start, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 3).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 3).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 3).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 4).Value = item.Enrolled;
                    worksheet.Cell(start, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 4).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 4).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 4).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 5).Value = item.TheoricalHours;
                    worksheet.Cell(start, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 5).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 5).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 5).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 6).Value = item.PracticalHours;
                    worksheet.Cell(start, 6).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 6).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 6).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 6).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 7).Value = item.Credits;
                    worksheet.Cell(start, 7).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 7).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 7).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 7).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 8).Value = string.Join(Environment.NewLine, item.Schedules.Where(x => x.WeekDay == ConstantHelpers.WEEKDAY.MONDAY).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()} - {x.EndTime.ToLocalDateTimeFormatUtc()} ({x.Duration}h) ({ConstantHelpers.SESSION_TYPE.VALUES[x.SessionType].Take(1).FirstOrDefault()}) {(x.SectionGroupId.HasValue ? $"(Sub Grupo {x.SectionGroup})" : "")}").ToList());
                    worksheet.Cell(start, 8).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 8).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 8).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 8).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 9).Value = string.Join(Environment.NewLine, item.Schedules.Where(x => x.WeekDay == ConstantHelpers.WEEKDAY.TUESDAY).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()} - {x.EndTime.ToLocalDateTimeFormatUtc()} ({x.Duration}h) ({ConstantHelpers.SESSION_TYPE.VALUES[x.SessionType].Take(1).FirstOrDefault()}) {(x.SectionGroupId.HasValue ? $"(Sub Grupo {x.SectionGroup})" : "")}").ToList());
                    worksheet.Cell(start, 9).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 9).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 9).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 9).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 10).Value = string.Join(Environment.NewLine, item.Schedules.Where(x => x.WeekDay == ConstantHelpers.WEEKDAY.WEDNESDAY).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()} - {x.EndTime.ToLocalDateTimeFormatUtc()} ({x.Duration}h) ({ConstantHelpers.SESSION_TYPE.VALUES[x.SessionType].Take(1).FirstOrDefault()}) {(x.SectionGroupId.HasValue ? $"(Sub Grupo {x.SectionGroup})" : "")}").ToList());
                    worksheet.Cell(start, 10).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 10).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 10).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 10).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 11).Value = string.Join(Environment.NewLine, item.Schedules.Where(x => x.WeekDay == ConstantHelpers.WEEKDAY.THURSDAY).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()} - {x.EndTime.ToLocalDateTimeFormatUtc()} ({x.Duration}h) ({ConstantHelpers.SESSION_TYPE.VALUES[x.SessionType].Take(1).FirstOrDefault()}) {(x.SectionGroupId.HasValue ? $"(Sub Grupo {x.SectionGroup})" : "")}").ToList());
                    worksheet.Cell(start, 11).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 11).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 11).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 11).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 12).Value = string.Join(Environment.NewLine, item.Schedules.Where(x => x.WeekDay == ConstantHelpers.WEEKDAY.FRIDAY).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()} - {x.EndTime.ToLocalDateTimeFormatUtc()} ({x.Duration}h) ({ConstantHelpers.SESSION_TYPE.VALUES[x.SessionType].Take(1).FirstOrDefault()}) {(x.SectionGroupId.HasValue ? $"(Sub Grupo {x.SectionGroup})" : "")}").ToList());
                    worksheet.Cell(start, 12).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 12).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 12).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 12).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 13).Value = string.Join(Environment.NewLine, item.Schedules.Where(x => x.WeekDay == ConstantHelpers.WEEKDAY.SATURDAY).Select(x => $"{x.StartTime.ToLocalDateTimeFormatUtc()} - {x.EndTime.ToLocalDateTimeFormatUtc()} ({x.Duration}h) ({ConstantHelpers.SESSION_TYPE.VALUES[x.SessionType].Take(1).FirstOrDefault()}) {(x.SectionGroupId.HasValue ? $"(Sub Grupo {x.SectionGroup})" : "")}").ToList());
                    worksheet.Cell(start, 13).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 13).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 13).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 13).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 14).Value = string.Join(Environment.NewLine, item.Teachers);
                    worksheet.Cell(start, 14).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 14).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 14).Style.Font.FontSize = 11;

                    start++;
                }

                worksheet.Columns().AdjustToContents();
                worksheet.Rows().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("reporte-horarios-sin-asignar-pdf")]
        public async Task<IActionResult> UnassignedSchedulesPDF(Guid termId, Guid? careerId, Guid? curriculumId)
        {
            var model = await _classScheduleService.GetUnassignedSchedulesReportTemplate(termId, careerId, curriculumId, User);

            model.Img = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png");

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Admin/Views/AcademicCharge/UnassignedSchedulesPDF.cshtml", model);

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings =
                {
                    ColorMode = DinkToPdf.ColorMode.Color,
                    Orientation = DinkToPdf.Orientation.Landscape,
                    PaperSize = DinkToPdf.PaperKind.A4,
                    Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                    DocumentTitle = $"Horarios sin asignar"
                },
                Objects = {
                        new DinkToPdf.ObjectSettings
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
                    }
                }
            };

            var fileByte = _dinkConverter.Convert(pdf);

            return File(fileByte, "application/pdf");
        }

        [HttpGet("reporte-horarios-sin-asignar-excel")]
        public async Task<IActionResult> UnassignedSchedulesEXCEL(Guid termId, Guid? careerId, Guid? curriculumId)
        {
            var model = await _classScheduleService.GetUnassignedSchedulesReportTemplate(termId, careerId, curriculumId, User);
            string fileName = $"Listado de horarios sin asignar.xlsx";

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add("Secciones");
                var worksheet = wb.Worksheet("Secciones");
                var mergeRangeColumn = 'G';

                worksheet.Cell(2, 1).Value = GeneralHelpers.GetInstitutionName().ToUpper();
                worksheet.Cell(2, 1).Style.Font.FontSize = 12;
                worksheet.Cell(2, 1).Style.Font.Bold = true;
                worksheet.Cell(2, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(2, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A2:{mergeRangeColumn}2").Merge();

                worksheet.Cell(3, 1).Value = $"Listado de horarios pendientes";
                worksheet.Cell(3, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Cell(3, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                worksheet.Range($"A3:{mergeRangeColumn}3").Merge();

                worksheet.Cell(5, 1).Value = "Periodo Académico";
                worksheet.Cell(5, 1).Style.Font.Bold = true;
                worksheet.Cell(5, 1).Style.Font.FontSize = 11;
                worksheet.Cell(5, 2).Value = model.Term ?? "Todos";

                worksheet.Cell(6, 1).Value = "Escuela Profesional";
                worksheet.Cell(6, 1).Style.Font.Bold = true;
                worksheet.Cell(6, 1).Style.Font.FontSize = 11;
                worksheet.Cell(6, 2).Value = model.Career ?? "Todas";

                worksheet.Cell(7, 1).Value = "Plan de Estudio";
                worksheet.Cell(7, 1).Style.Font.Bold = true;
                worksheet.Cell(7, 1).Style.Font.FontSize = 11;
                worksheet.Cell(7, 2).Value = string.IsNullOrEmpty(model.Curriculum) ? "Todos" : $"'{model.Curriculum}";

                //Table
                worksheet.Cell(9, 1).Value = "Escuela Profesional";
                worksheet.Cell(9, 1).Style.Font.Bold = true;
                worksheet.Cell(9, 1).Style.Font.FontSize = 12;
                worksheet.Cell(9, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(9, 1).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(9, 1).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(9, 2).Value = "Plan de Estudio";
                worksheet.Cell(9, 2).Style.Font.Bold = true;
                worksheet.Cell(9, 2).Style.Font.FontSize = 12;
                worksheet.Cell(9, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(9, 2).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(9, 2).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(9, 3).Value = "Ciclo";
                worksheet.Cell(9, 3).Style.Font.Bold = true;
                worksheet.Cell(9, 3).Style.Font.FontSize = 12;
                worksheet.Cell(9, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(9, 3).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(9, 3).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(9, 4).Value = "Código";
                worksheet.Cell(9, 4).Style.Font.Bold = true;
                worksheet.Cell(9, 4).Style.Font.FontSize = 12;
                worksheet.Cell(9, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(9, 4).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(9, 4).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(9, 5).Value = "Curso";
                worksheet.Cell(9, 5).Style.Font.Bold = true;
                worksheet.Cell(9, 5).Style.Font.FontSize = 12;
                worksheet.Cell(9, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(9, 5).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(9, 5).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(9, 6).Value = "Sección";
                worksheet.Cell(9, 6).Style.Font.Bold = true;
                worksheet.Cell(9, 6).Style.Font.FontSize = 12;
                worksheet.Cell(9, 6).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(9, 6).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(9, 6).Style.Fill.BackgroundColor = XLColor.LightGray;

                worksheet.Cell(9, 7).Value = "Horarios";
                worksheet.Cell(9, 7).Style.Font.Bold = true;
                worksheet.Cell(9, 7).Style.Font.FontSize = 12;
                worksheet.Cell(9, 7).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                worksheet.Cell(9, 7).Style.Border.OutsideBorderColor = XLColor.Black;
                worksheet.Cell(9, 7).Style.Fill.BackgroundColor = XLColor.LightGray;

                var start = 10;

                foreach (var item in model.Sections)
                {
                    worksheet.Cell(start, 1).Value = $"'{item.Career}";
                    worksheet.Cell(start, 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 1).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 1).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 2).Value = $"'{item.Curriculum}";
                    worksheet.Cell(start, 2).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 2).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 2).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 2).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 3).Value = item.AcademicYear;
                    worksheet.Cell(start, 3).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 3).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 3).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 3).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 4).Value = $"'{item.CourseCode}";
                    worksheet.Cell(start, 4).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 4).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 4).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 4).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 5).Value = $"'{item.Course}";
                    worksheet.Cell(start, 5).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 5).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 5).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 5).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 6).Value = item.Section;
                    worksheet.Cell(start, 6).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 6).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 6).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 6).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    worksheet.Cell(start, 7).Value = string.Join(Environment.NewLine, item.Schedules.OrderBy(x => x.WeekDay).ThenBy(x => x.StartTime.ToLocalTimeSpanUtc()).Select(x => $"{ConstantHelpers.WEEKDAY.VALUES[x.WeekDay]} ({ConstantHelpers.SESSION_TYPE.VALUES[x.SessionType].Take(1).FirstOrDefault()}) {x.StartTime.ToLocalDateTimeFormatUtc()} - {x.EndTime.ToLocalDateTimeFormatUtc()}").ToList());
                    worksheet.Cell(start, 7).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Cell(start, 7).Style.Border.OutsideBorderColor = XLColor.Black;
                    worksheet.Cell(start, 7).Style.Font.FontSize = 11;
                    worksheet.Cell(start, 7).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;

                    start++;
                }

                worksheet.Columns().AdjustToContents();
                worksheet.Rows().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }

        [HttpGet("resumen-docente-excel")]
        public async Task<IActionResult> SummaryTeachingAcademicLoadExcel()
        {
            var teachingLoadTypes = await _context.TeachingLoadTypes.ToListAsync();

            var pedagogical_hour_time_configuration = await _context.Configurations.Where(x => x.Key == ConstantHelpers.Configuration.Enrollment.PEDAGOGICAL_HOUR_TIME).FirstOrDefaultAsync();
            if (pedagogical_hour_time_configuration is null)
            {
                pedagogical_hour_time_configuration = new Configuration
                {
                    Key = ConstantHelpers.Configuration.Enrollment.PEDAGOGICAL_HOUR_TIME,
                    Value = ConstantHelpers.Configuration.Enrollment.DEFAULT_VALUES[ConstantHelpers.Configuration.Enrollment.PEDAGOGICAL_HOUR_TIME]
                };

                await _context.AddAsync(pedagogical_hour_time_configuration);
                await _context.SaveChangesAsync();
            }

            int.TryParse(pedagogical_hour_time_configuration.Value, out var pedagogical_hour_time);

            var result = await _context.Teachers
                .Where(x => x.TeacherSections.Any(y => y.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE) || x.NonTeachingLoads.Any(y => y.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE))
                .Select(x => new
                {
                    x.User.Document,
                    x.User.PaternalSurname,
                    x.User.MaternalSurname,
                    x.User.Name,
                    Faculty = x.AcademicDepartment.Faculty.Name,
                    AcademicDepartment = x.AcademicDepartment.Name,
                    Category = x.User.WorkerLaborInformation.WorkerLaborCategory.Name,
                    Dedication = x.TeacherDedication.Name,
                    Condition = x.User.WorkerLaborInformation.WorkerLaborCondition.Name,
                    Position = "DOCENTE",
                    HighestAcademicDegree = x.User.WorkerDoctoralDegrees.Any() ? "Doctor" : x.User.WorkerMasterDegrees.Any() ? "Maestro" : x.User.WorkerBachelorDegrees.Any() ? "Bachiller" : "",
                    MentionOfTheDegree = x.User.WorkerDoctoralDegrees.Any() ? x.User.WorkerDoctoralDegrees.Select(y => y.Specialty).FirstOrDefault() : x.User.WorkerMasterDegrees.Any() ? x.User.WorkerMasterDegrees.Select(y => y.Specialty).FirstOrDefault() : x.User.WorkerBachelorDegrees.Any() ? x.User.WorkerBachelorDegrees.Select(y => y.Specialty).FirstOrDefault() : "",
                    JobTitle = "",
                    Sections = x.TeacherSections.Where(y => y.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE)
                        .Select(y => new
                        {
                            y.Section.TeachingLoadEnabled,
                            y.Section.CourseTerm.Course.Code,
                            y.Section.CourseTerm.Course.Name,
                            Schedules = y.Section.ClassSchedules.Where(z => z.TeacherSchedules.Any(ts => ts.TeacherId == x.UserId)).Select(z => new
                            {
                                z.StartTime,
                                z.EndTime,
                                z.SessionType
                            }).ToList()
                        })
                        .ToList(),
                    NonTeachingLoad = x.NonTeachingLoads.Where(y => y.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE)
                        .Select(y => new
                        {
                            y.TeachingLoadTypeId,
                            Schedules = y.NonTeachingLoadSchedules
                            .Select(z => new
                            {
                                z.StartTime,
                                z.EndTime
                            }).ToList()
                        })
                        .ToList()
                })
                .ToListAsync();


            var datatable = new DataTable
            {
                TableName = "Docentes"
            };

            datatable.Columns.Add("Nro");
            datatable.Columns.Add("Documento");
            datatable.Columns.Add("Apellido Paterno");
            datatable.Columns.Add("Apellido Materno");
            datatable.Columns.Add("Nombres");
            datatable.Columns.Add("Facultad");
            datatable.Columns.Add("Departamento Académico");
            datatable.Columns.Add("Categoria");
            datatable.Columns.Add("Dedicación");
            datatable.Columns.Add("Condición");
            datatable.Columns.Add("Cargo");
            datatable.Columns.Add("Grado Académico más alto");
            datatable.Columns.Add("Mención del grado");
            datatable.Columns.Add("Titulo Profesional");
            datatable.Columns.Add("Número de cursos asignados al periodo");
            datatable.Columns.Add("Nombre de asignaturas");
            datatable.Columns.Add("TOTAL DEDICACIÓN SEMANAL");
            datatable.Columns.Add("TOTAL LECTIVA");
            datatable.Columns.Add("CLASES TEÓRICAS");
            datatable.Columns.Add("CLASES PRÁCTICAS");
            datatable.Columns.Add("TOTAL NO LECTIVA");

            foreach (var item in teachingLoadTypes)
            {
                datatable.Columns.Add($"{item.Name}");
            }

            var fileName = $"RESUMEN DOCENTE.xlsx";

            var index = 1;

            foreach (var item in result)
            {
                var theoricalHours = item.Sections.Where(x => x.TeachingLoadEnabled).Sum(x => x.Schedules.Where(y => y.SessionType == ConstantHelpers.SESSION_TYPE.THEORY).Select(y => y.EndTime.ToLocalTimeSpanUtc().Subtract(y.StartTime.ToLocalTimeSpanUtc()).TotalMinutes / (double)pedagogical_hour_time).Sum());
                var practicalHours = item.Sections.Where(x => x.TeachingLoadEnabled).Sum(x => x.Schedules.Where(y => y.SessionType == ConstantHelpers.SESSION_TYPE.PRACTICE).Select(y => y.EndTime.ToLocalTimeSpanUtc().Subtract(y.StartTime.ToLocalTimeSpanUtc()).TotalMinutes / (double)pedagogical_hour_time).Sum());
                var nonTeachingHours = item.NonTeachingLoad.Sum(x => x.Schedules.Select(y => y.EndTime.ToLocalTimeSpanUtc().Subtract(y.StartTime.ToLocalTimeSpanUtc()).TotalMinutes / 60).Sum());

                var values = new List<object>
                {
                    index,
                    item.Document,
                    item.PaternalSurname,
                    item.MaternalSurname,
                    item.Name,
                    item.Faculty,
                    item.AcademicDepartment,
                    item.Category,
                    item.Dedication,
                    item.Condition,
                    item.Position,
                    item.HighestAcademicDegree,
                    item.MentionOfTheDegree,
                    item.JobTitle,
                    item.Sections.Count(),
                    string.Join(Environment.NewLine, item.Sections.Select(y=>$"{y.Code}-{y.Name}").ToList()),
                    Math.Round((theoricalHours + practicalHours + nonTeachingHours),2,MidpointRounding.AwayFromZero),
                    Math.Round((theoricalHours + practicalHours),2,MidpointRounding.AwayFromZero),
                    Math.Round(theoricalHours,2,MidpointRounding.AwayFromZero),
                    Math.Round(practicalHours,2,MidpointRounding.AwayFromZero),
                    Math.Round(nonTeachingHours, 2, MidpointRounding.AwayFromZero),
                };

                foreach (var loadType in teachingLoadTypes)
                {
                    var hourLoadtype = item.NonTeachingLoad.Where(x => x.TeachingLoadTypeId == loadType.Id).Sum(x => x.Schedules.Select(y => y.EndTime.ToLocalTimeSpanUtc().Subtract(y.StartTime.ToLocalTimeSpanUtc()).TotalMinutes / 60).Sum());
                    values.Add(Math.Round(hourLoadtype, 2, MidpointRounding.AwayFromZero));
                }

                datatable.Rows.Add(values.ToArray());

                index++;
            }

            datatable.AcceptChanges();

            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(datatable);
                var ws = wb.Worksheet(datatable.TableName);
                ws.AddHeaderToWorkSheet("Resumen de Docentes", null);

                ws.Rows().AdjustToContents();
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
