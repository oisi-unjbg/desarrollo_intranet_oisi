using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Student.Models;
using AKDEMIC.ENROLLMENT.Areas.Student.Models.EnrollmentViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.ENROLLMENT.Model;
using AKDEMIC.ENROLLMENT.ViewModels.HomeViewModels;
using AKDEMIC.ENROLLMENT.ViewModels.PdfViewModels;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;

namespace AKDEMIC.ENROLLMENT.Areas.Student.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.STUDENTS + ", " + CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN)]
    [Area("Student")]
    [Route("matricula")]
    public class EnrollmentController : BaseController
    {
        private IWebHostEnvironment _hostingEnvironment;
        public IConverter _dinkConverter { get; }
        private readonly IViewRenderService _viewRenderService;
        private readonly IStudentService _studentService;
        private readonly IAcademicHistoryService _academicHistoryService;
        private readonly IPaymentService _paymentService;
        private readonly IEnrollmentTurnService _enrollmentTurnService;
        private readonly IAcademicYearCourseService _academicYearCourseService;
        private readonly ITmpEnrollmentService _tmpEnrollmentService;
        private readonly ISectionService _sectionService;
        private readonly IClassScheduleService _classScheduleService;
        private readonly IProcedureService _procedureService;
        private readonly IConceptService _conceptService;
        private readonly IEnrollmentConceptService _enrollmentConceptService;
        private readonly ICourseService _courseService;
        private readonly ICareerParallelCourseService _careerParallelCourseService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly IProcedureDependencyService _procedureDependencyService;
        private readonly IUserProcedureService _userProcedureService;
        private readonly IUserService _userService;
        private readonly AkdemicContext _context;
        private readonly IEnrollmentSurveyStudentService _enrollmentSurveyStudentService;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IBeginningAnnouncementService _beginningAnnouncementService;
        private readonly IUserAnnouncementService _userAnnouncementService;
        private readonly IAdminEnrollmentService _adminEnrollmentService;
        private readonly IEnrollmentFeeService _enrollmentFeeService;

        public EnrollmentController(
            IConverter dinkConverter,
            IViewRenderService viewRenderService,
            ITermService termService,
            IWebHostEnvironment environment,
            IConfigurationService configurationService,
            UserManager<ApplicationUser> userManager,
            IStudentService studentService,
            IAcademicHistoryService academicHistoryService,
            IPaymentService paymentService,
            IEnrollmentTurnService enrollmentTurnService,
            IAcademicYearCourseService academicYearCourseService,
            ITmpEnrollmentService tmpEnrollmentService,
            ISectionService sectionService,
            IClassScheduleService classScheduleService,
            IProcedureService procedureService,
            IConceptService conceptService,
            IEnrollmentConceptService enrollmentConceptService,
            ICourseService courseService,
            ICareerParallelCourseService careerParallelCourseService,
            IStudentSectionService studentSectionService,
            IProcedureDependencyService procedureDependencyService,
            IUserProcedureService userProcedureService,
            IDataTablesService dataTablesService,
            IUserService userService,
            IEnrollmentSurveyStudentService enrollmentSurveyStudentService,
            IBeginningAnnouncementService beginningAnnouncementService,
            IUserAnnouncementService userAnnouncementService,
            IAdminEnrollmentService adminEnrollmentService,
            AkdemicContext context,
            SignInManager<ApplicationUser> signInManager,
            IEnrollmentFeeService enrollmentFeeService
        ) : base(userManager, dataTablesService, termService, configurationService)
        {
            _dinkConverter = dinkConverter;
            _viewRenderService = viewRenderService;
            _hostingEnvironment = environment;
            _studentService = studentService;
            _academicHistoryService = academicHistoryService;
            _paymentService = paymentService;
            _enrollmentTurnService = enrollmentTurnService;
            _academicYearCourseService = academicYearCourseService;
            _tmpEnrollmentService = tmpEnrollmentService;
            _sectionService = sectionService;
            _classScheduleService = classScheduleService;
            _procedureService = procedureService;
            _conceptService = conceptService;
            _enrollmentConceptService = enrollmentConceptService;
            _courseService = courseService;
            _careerParallelCourseService = careerParallelCourseService;
            _studentSectionService = studentSectionService;
            _procedureDependencyService = procedureDependencyService;
            _userProcedureService = userProcedureService;
            _userService = userService;
            _enrollmentSurveyStudentService = enrollmentSurveyStudentService;
            _context = context;
            _signInManager = signInManager;
            _beginningAnnouncementService = beginningAnnouncementService;
            _userAnnouncementService = userAnnouncementService;
            _adminEnrollmentService = adminEnrollmentService;
            _enrollmentFeeService = enrollmentFeeService;
        }

        [TempData]
        public bool Validated { get; set; }

        [TempData]
        public string Address { get; set; }
        /// <summary>
        /// Retorna la vista inicial de matrícula del alumno
        /// </summary>
        /// <returns>Index del controlador</returns>
        public async Task<IActionResult> Index()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            var term = await GetActiveTerm();
            if (term == null) return View("Error", new EnrollmentErrowViewModel { Message = $"No se encuentra dentro del periodo de matrícula." });

            if (term.EnrollmentEndDate < DateTime.UtcNow && (DateTime.UtcNow < term.ComplementaryEnrollmentStartDate || term.ComplementaryEnrollmentEndDate < DateTime.UtcNow))
                return RedirectToAction(nameof(this.Information));

            var userId = _userManager.GetUserId(User);
            var user = await _userManager.GetUserAsync(User);
            var student = await _studentService.GetStudentByUser(userId);
            var enrollmentTurn = await _context.EnrollmentTurns.Where(x => x.StudentId == student.Id && x.TermId == term.Id).FirstOrDefaultAsync();
            var requireInformationUpdate = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.REQUIRE_STUDENT_INFORMATION_UPDATE));
            var beginning = await _beginningAnnouncementService.GetBeginningAnnouncements(ConstantHelpers.ANNOUNCEMENT.SYSTEM.ENROLLMENT, User);
            var userannouncement = await _userAnnouncementService.GetActive(userId);
            var profileViewModel = new ProfileViewModel(requireInformationUpdate ? user.FirstTime : false, user.Email, user.PhoneNumber);

            var limitEnrollmentToCampus = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.LIMIT_ENROLLMENT_TO_STUDENT_CAMPUS));
            #region Access Validations

            if ((term.EnrollmentStartDate > DateTime.UtcNow || DateTime.UtcNow > term.EnrollmentEndDate)
                && (term.ComplementaryEnrollmentStartDate > DateTime.UtcNow || DateTime.UtcNow > term.ComplementaryEnrollmentEndDate))
                return View("Error", new EnrollmentErrowViewModel
                {
                    Message = $"No se encuentra dentro del periodo de matrícula {term.Name}.",
                    Profile = profileViewModel,
                    BeginningAnnouncements = beginning,
                    UserAnnouncement = userannouncement
                });


            var config1 = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.InstitutionalWelfareManagement.STUDENT_INFORMATION_VISIBILITY));
            var config2 = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.InstitutionalWelfareManagement.INSTITUTIONAL_WELFARE_SURVEY_VISIBILITY));

            if (config1 || config2)
            {
                //Tiene tuno y esta dentro del turno
                if (enrollmentTurn != null && DateTime.UtcNow >= enrollmentTurn.Time)
                {
                    //Tiene ficha socioeconomica
                    if (student.StudentInformation != null)
                    {
                        //El periodo de la ficha es el actual, pero en el turno no esta como actualizado
                        if (student.StudentInformation.TermId == term.Id && !enrollmentTurn.WasStudentInformationUpdated)
                        {
                            enrollmentTurn.WasStudentInformationUpdated = true;
                            await _enrollmentTurnService.Update(enrollmentTurn);
                        }
                    }
                    else
                    {
                        return RedirectToAction(nameof(Areas.Student.Controllers.StudentInformationController.Index), "StudentInformation", new { area = "Student" });
                    }
                }
            }

            var enrollmentPaymentMethod = byte.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));
            var paymentsPaid = await _paymentService.WereProceduresPaid(userId);

            if (enrollmentPaymentMethod == 1) //Pago previo a matricula
            {
                if (!paymentsPaid)
                    return View("Error", new EnrollmentErrowViewModel
                    {
                        Message = $"Debe realizar el pago correspondiente de matrícula antes de ingresar al sistema a matricularse.",
                        Profile = profileViewModel,
                        BeginningAnnouncements = beginning,
                        UserAnnouncement = userannouncement,
                        HasPendingPayments = true
                    });
            }

            var otherPaymentsPaid = await _paymentService.WereOtherProceduresPaid(userId);
            if (!otherPaymentsPaid)
                return View("Error", new EnrollmentErrowViewModel
                {
                    Message = $"Presenta una deuda. Debe realizar el pago correspondiente antes de ingresar al sistema a matricularse.",
                    Profile = profileViewModel,
                    BeginningAnnouncements = beginning,
                    UserAnnouncement = userannouncement,
                    HasPendingPayments = true
                });

            if (enrollmentTurn == null)
            {
                if (await _context.AdminEnrollments.AnyAsync(x => x.StudentId == student.Id && x.TermId == term.Id && x.WasApplied))
                    return RedirectToAction(nameof(this.Information));

                return View("Error", new EnrollmentErrowViewModel
                {
                    Message = $"No presenta un turno para la matricula del periodo {term.Name}.",
                    Profile = profileViewModel,
                    BeginningAnnouncements = beginning,
                    UserAnnouncement = userannouncement
                });
            }

            if (!enrollmentTurn.IsOnline)
            {
                if (enrollmentTurn.IsConfirmed) return RedirectToAction(nameof(this.Information));

                var errorMessage = $"No cuenta con acceso a la matrícula online. Por favor consulte el calendario académico. Por último, comuníquese con el coordinador de su escuela.";
                return View("Error", new EnrollmentErrowViewModel
                {
                    Message = errorMessage,
                    Profile = profileViewModel,
                    BeginningAnnouncements = beginning,
                    UserAnnouncement = userannouncement
                });
            }

            if (DateTime.UtcNow < enrollmentTurn.Time)
            {
                var turnTime = enrollmentTurn.Time;
                turnTime = DateTime.SpecifyKind(turnTime, DateTimeKind.Utc);
                return View("Error",
                    new EnrollmentErrowViewModel
                    {
                        Message = $"Usted podrá acceder a la matrícula {term.Name} a partir del día ",
                        Time = turnTime.ToDefaultTimeZone().ToString("o"),
                        Profile = profileViewModel,
                        BeginningAnnouncements = beginning,
                        UserAnnouncement = userannouncement
                    });
            }
            #endregion

            var enabledPreEnrollmentSurvey = Guid.TryParse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.PRE_ENROLLMENT_SURVEY), out var preEnrollmentSurvey);

            if (enabledPreEnrollmentSurvey)
            {
                var surveyUser = await _context.SurveyUsers.Where(x => x.SurveyId == preEnrollmentSurvey && x.UserId == student.UserId).FirstOrDefaultAsync();
                if (surveyUser is null)
                {
                    surveyUser = new ENTITIES.Models.Intranet.SurveyUser
                    {
                        UserId = student.UserId,
                        SurveyId = preEnrollmentSurvey,
                        IsGraduated = false
                    };

                    await _context.SurveyUsers.AddAsync(surveyUser);
                    await _context.SaveChangesAsync();
                }

                if (!surveyUser.DateTime.HasValue)
                {
                    var url = Flurl.Url.Combine(CORE.Helpers.GeneralHelpers.GetApplicationRoute(CORE.Helpers.ConstantHelpers.Solution.Intranet), "encuestas", "responder", $"{surveyUser.Id}");
                    return Redirect(url);
                }
            }

            var model = new EnrollmentViewModel
            {
                Id = student.Id,
                FullName = student.User.FullName,
                StudentCode = student.User.UserName,
                CareerId = student.CareerId,
                Career = student.Career.Name,
                Term = term.Name,
                AcademicYear = student.CurrentAcademicYear,
                CurriculumId = student.CurriculumId,
                Curriculum = student.Curriculum.Name,
                UserId = student.UserId,
                Profile = profileViewModel,
                BeginningAnnouncements = beginning,
                UserAnnouncement = userannouncement,
                Document = student.User.Document
            };

            #region Verificacion Reniec
            //if (TempData.Peek("Validated") == null || (bool)TempData.Peek("Validated") == false)
            //{
            //    var dni = new string(s.User.Document.Where(c => !char.IsWhiteSpace(c)).ToArray());
            //    var userInfo = await _userService.GetReniecUserByDni(dni);
            //    model.Base64Img = userInfo.Picture;
            //    model.Address = userInfo.Address.Substring(0, userInfo.Address.Length / 2);

            //    Address = userInfo.Address;

            //    return View("Verification", model);
            //}
            #endregion

            var irregularDissaprovedCoursesLimit = await GetIntConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.IRREGULAR_DISAPPROVED_COURSES_LIMIT);
            var academicYearDispersion = await GetIntConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ACADEMIC_YEAR_DISPERSION);
            var summerTryCounts = bool.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SUMMER_COURSE_COUNTS_TRY));

            var academicHistories = await _context.AcademicHistories
            .Where(x => x.StudentId == model.Id && !x.Withdraw)
            .Select(x => new
            {
                x.CourseId,
                x.Approved,
                TermNumber = x.Term.Number,
                TermIsSummer = x.Term.IsSummer,
                x.Type
            }).ToListAsync();

            var academicYearCooursesQry = _context.AcademicYearCourses
                .Where(x => x.CurriculumId == model.CurriculumId)
                .AsNoTracking();

            academicYearCooursesQry = academicYearCooursesQry.Where(x => !x.Course.AcademicProgramId.HasValue || x.Course.AcademicProgramId == student.AcademicProgramId || x.Course.AcademicProgram.Code == "00");

            var academicYearCourses = await academicYearCooursesQry
                .Select(x => new
                {
                    x.CourseId,
                    x.AcademicYear,
                    x.Course.AcademicProgramId,
                    AcademicProgramCode = x.Course.AcademicProgramId.HasValue ? x.Course.AcademicProgram.Code : "--",
                    AcademicProgramName = x.Course.AcademicProgramId.HasValue ? x.Course.AcademicProgram.Name : "--",
                    PreRequisites = x.PreRequisites
                        .Select(x => new
                        {
                            x.CourseId,
                            x.Course.Code,
                            x.IsOptional
                        }).ToList(),
                    CourseCode = x.Course.Code,
                    CourseName = x.Course.Name,
                    x.Course.Credits,
                    x.IsElective,
                    x.RequiredCredits,
                    curriculum = x.Curriculum.Code,
                    HasSections = x.Course.CourseTerms.Any(y => y.TermId == term.Id),
                    //HasSectionInCampus = x.Course.CourseTerms.Where(y => y.TermId == term.Id).Any(y => y.Sections.Any(z => z.sc))
                }).ToListAsync();

            var approvedCredits = academicYearCourses.Where(x => academicHistories.Any(y => y.CourseId == x.CourseId && y.Approved)).Sum(x => x.Credits);

            var query = academicYearCourses
                .Where(x => !academicHistories.Any(ah => ah.CourseId == x.CourseId && ah.Approved));

            if (!enrollmentTurn.SpecialEnrollment)
                query = query.Where(x => x.AcademicYear <= model.AcademicYear + academicYearDispersion);

            var parallelCoursesLimit = await _context.CareerParallelCourses
                    .Where(x => x.CareerId == student.CareerId && x.AcademicYear == student.CurrentAcademicYear && x.AppliesForStudents)
                    .FirstOrDefaultAsync();

            if (parallelCoursesLimit != null)
            {
                query = query.Where(x =>
                ((x.PreRequisites.Where(p => !p.IsOptional).All(p => academicHistories.Any(h => h.CourseId == p.CourseId && h.Approved))
                && (!x.PreRequisites.Where(p => p.IsOptional).Any() || x.PreRequisites.Where(p => p.IsOptional).Any(p => academicHistories.Any(h => h.CourseId == p.CourseId && h.Approved))))
                || x.AcademicYear <= parallelCoursesLimit.AcademicYear)
                && x.RequiredCredits <= approvedCredits);
            }
            else query = query
                    .Where(x => x.PreRequisites.Where(x => !x.IsOptional).All(p => academicHistories.Any(h => h.CourseId == p.CourseId && h.Approved))
                    && (!x.PreRequisites.Where(p => p.IsOptional).Any() || x.PreRequisites.Where(x => x.IsOptional).Any(p => academicHistories.Any(h => h.CourseId == p.CourseId && h.Approved)))
                    && x.RequiredCredits <= approvedCredits);

            var tmpEnrollments = await _tmpEnrollmentService.GetCoursesIdByStudentAndTermId(model.Id, term.Id);

            var hashQry = academicHistories.AsQueryable();
            hashQry = hashQry
                    .Where(x => x.Type != ConstantHelpers.AcademicHistory.Types.EXTRAORDINARY_EVALUATION
                    && x.Type != ConstantHelpers.AcademicHistory.Types.REEVALUATION
                    && x.Type != ConstantHelpers.AcademicHistory.Types.DEFERRED);

            if (!summerTryCounts)
                hashQry = hashQry.Where(x => !x.TermIsSummer);

            var academicHistoriesHash = hashQry.Select(x => x.CourseId).ToList();

            model.AvailableCourses = query
                .Select(a => new CourseViewModel
                {
                    Id = a.CourseId,
                    Code = a.CourseCode,
                    Name = a.CourseName,
                    Credits = a.Credits,
                    AcademicYear = a.AcademicYear,
                    Time = academicHistoriesHash.Count(ah => a.CourseId == ah) + 1,
                    HasSections = a.HasSections, // si tiene courseterm = tiene secciones creadas
                    IsElective = a.IsElective,
                    IsSelected = tmpEnrollments.Any(x => x == a.CourseId),
                    AcademicProgram = a.AcademicProgramId.HasValue ? a.AcademicProgramName : "--",
                    Curriculum = a.curriculum
                }).ToList();

            if (term.IsSummer)
            {
                var coursesToRemove = model.AvailableCourses.Where(x => x.Time == 1).ToList();
                foreach (var item in coursesToRemove)
                {
                    model.AvailableCourses.Remove(item);
                } 
            }

            if (model.AvailableCourses.Where(x => x.Time > 1).Count() > irregularDissaprovedCoursesLimit)
            {
                foreach (var item in model.AvailableCourses.Where(x => x.Time == 1).ToList())
                {
                    model.AvailableCourses.Remove(item);
                }
            }

            {
                if (model.AvailableCourses.Any(x => x.Time >= 4))
                {
                    if (term.IsSummer)
                    {
                        model.AvailableCourses.Clear();
                    }
                    else
                    {
                        model.AvailableCourses = model.AvailableCourses.Where(x => x.Time >= 4).ToList();
                    }
                }
            }

            model.AvailableCourses = model.AvailableCourses.Where(x => x.HasSections).ToList();
            if (limitEnrollmentToCampus)
            {
                var schedules = await _context.ClassSchedules
                    .Where(x => x.Section.CourseTerm.TermId == term.Id && x.Section.CourseTerm.Course.AcademicYearCourses.Any(y => y.CurriculumId == student.CurriculumId))
                    .Select(x => new
                    {
                        x.Section.CourseTerm.CourseId,
                        x.Classroom.Building.CampusId
                    }).ToListAsync();
                var availableCoursesInCampus = schedules.Where(x => x.CampusId == student.CampusId).Select(x => x.CourseId).ToHashSet();

                model.AvailableCourses = model.AvailableCourses.Where(x => availableCoursesInCampus.Contains(x.Id)).ToList();
            }
            model.AvailableCourses = model.AvailableCourses.OrderBy(x => x.AcademicYear).ToList();

            var hasStudentSections = await _context.StudentSections
                .Where(ss => ss.Section.CourseTerm.TermId == term.Id
                && ss.StudentId == student.Id
                && !ss.Section.IsDirectedCourse)
                .AnyAsync();

            model.IsConfirmed = enrollmentTurn.IsConfirmed || hasStudentSections;
            model.IsReceived = enrollmentTurn.IsReceived;
            model.MaxCredits = enrollmentTurn.CreditsLimit;

            if (model.IsConfirmed) model.WereProceduresPaid = paymentsPaid;

            if (model.WereProceduresPaid)
                model.NoEnrollmentPayments = (await _paymentService.GetUserEnrollmentPayments(userId)).Count == 0;

            ViewData["paymentMethod"] = enrollmentPaymentMethod;

            model.HasDirectedCourses = await _context.DirectedCourseStudents.AnyAsync(x => x.StudentId == student.Id && x.DirectedCourse.TermId == term.Id)
               || await _context.ExtraordinaryEvaluationStudents.AnyAsync(x => x.StudentId == student.Id && x.ExtraordinaryEvaluation.TermId == term.Id);

            model.AllowEnrollmentReset = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ALLOW_STUDENT_ENROLLMENT_RESET));

            var time = stopwatch.Elapsed.ToString();
            return View(model);
        }
        /// <summary>
        /// Método privado que retorna el Id del usuario actual o el enviado si no es nulo
        /// </summary>
        /// <param name="uId">Id de usuario</param>
        /// <returns>Id de usuario final</returns>
        private string GetUserIdByParameter(string uId)
        {
            string userId;
            if (string.IsNullOrEmpty(uId))
            {
                userId = _userManager.GetUserId(User);
            }
            else
            {
                userId = uId;
            }

            return userId;
        }
        /// <summary>
        /// Método para actualizar la información básica del estudiante como número de teléfono y correo
        /// </summary>
        /// <param name="model">Parámetros del estudiante</param>
        /// <returns>Código de estado HTTP</returns>
        [Route("datos/post")]
        [HttpPost]
        public async Task<IActionResult> PersonalInformation(UpdateinformationViewModel model)
        {
            var user = await GetCurrentUserAsync();
            user.PhoneNumber = model.PhoneNumber;
            user.Email = string.IsNullOrEmpty(model.Email) ? "" : model.Email;
            user.NormalizedEmail = _userManager.NormalizeEmail(model.Email);
            user.FirstTime = false;

            await _userService.Update(user);

            //await _signInManager.SignOutAsync();
            return Ok();
        }
        /// <summary>
        /// Retorna la vista de verificación del estudiante
        /// </summary>
        /// <param name="text">Texto a comparar con la dirección</param>
        /// <returns>Vista de verificación</returns>
        [HttpPost("verificacion")]
        public async Task<IActionResult> Verificate(string text)
        {
            var userId = _userManager.GetUserId(User);
            var term = await GetActiveTerm();
            var s = await _studentService.GetStudentByUser(userId);

            var address = (string)TempData.Peek("Address");

            if (!string.IsNullOrEmpty(address) && text.ToUpper() == address.ToUpper())
            {
                Validated = true;
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Intento Inválido");

            var model = new EnrollmentViewModel
            {
                Id = s.Id,
                FullName = s.User.FullName,
                StudentCode = s.User.UserName,
                CareerId = s.CareerId,
                Career = s.Career.Name,
                Term = term.Name,
                AcademicYear = s.CurrentAcademicYear,
                CurriculumId = s.CurriculumId
            };

            return View("Verification", model);
        }
        /// <summary>
        /// Retorna el horario del estudiante en formato FullCalendar
        /// </summary>
        /// <returns>Horario del estudiante</returns>
        [HttpGet("alumno/horario")]
        [HttpGet("alumno/horario/{uid}")]
        public async Task<IActionResult> GetStudentSchedule(string uId = null)
        {
            var term = await GetActiveTerm();
            var userId = GetUserIdByParameter(uId);
            var turn = await _context.EnrollmentTurns.FirstOrDefaultAsync(x => x.Student.UserId == userId && x.TermId == term.Id);


            if (turn != null && !turn.IsConfirmed)
            {
                //data de tmpenrollment
                var result = await _classScheduleService.GetAllWithData(term.Id, userId);
                return Ok(result);
            }
            else
            {
                //data de studentsections
                var result = await _classScheduleService.GetStudentSectionsSchedule(term.Id, userId);
                return Ok(result);
            }
        }

        /// <summary>
        /// Retorna los cursos matriculados del estudiante
        /// </summary>
        /// <returns>Lista de cursos matriculados</returns>
        [HttpGet("alumno/cursos")]
        [HttpGet("alumno/cursos/{uId}")]
        public async Task<IActionResult> GetStudentCourses(string uId = null)
        {
            var term = await GetActiveTerm();

            var userId = _userManager.GetUserId(User);
            if (!string.IsNullOrEmpty(uId)) userId = uId;

            var turn = await _context.EnrollmentTurns.FirstOrDefaultAsync(x => x.Student.UserId == userId && x.TermId == term.Id);

            if (turn != null && !turn.IsConfirmed)
            {
                var tmpEnrollments = await _context.TmpEnrollments
               .Where(x => x.Student.UserId == userId && x.Section.CourseTerm.TermId == term.Id)
               .Select(x => new
               {
                   id = x.Id,
                   code = x.Section.CourseTerm.Course.Code,
                   course = x.Section.CourseTerm.Course.Name,
                   section = x.Section.Code,
                   vacancies = x.Section.Vacancies,
                   studentSections = x.Section.StudentSections.Count,
                   credits = x.Section.CourseTerm.Course.Credits
               }).ToListAsync();

                var result = tmpEnrollments
                    .Select(x => new
                    {
                        x.id,
                        x.code,
                        x.course,
                        x.section,
                        vacancies = x.vacancies - x.studentSections < 0 ? 0 : x.vacancies - x.studentSections,
                        x.credits,
                        confirmed = turn == null ? true : turn.IsConfirmed
                    }).ToList();

                return Ok(result);
            }
            else
            {
                var studentSections = await _context.StudentSections
                    .Where(x => x.Student.UserId == userId && x.Section.CourseTerm.TermId == term.Id && !x.Section.IsDirectedCourse)
                    .Select(x => new
                    {
                        id = x.Id,
                        code = x.Section.CourseTerm.Course.Code,
                        course = x.Section.CourseTerm.Course.Name,
                        section = x.Section.Code,
                        vacancies = x.Section.Vacancies,
                        studentSections = x.Section.StudentSections.Count,
                        credits = x.Section.CourseTerm.Course.Credits
                    }).ToListAsync();

                var result = studentSections
                    .Select(x => new
                    {
                        x.id,
                        x.code,
                        x.course,
                        x.section,
                        vacancies = x.vacancies - x.studentSections < 0 ? 0 : x.vacancies - x.studentSections,
                        x.credits,
                        confirmed = turn == null ? true : turn.IsConfirmed
                    }).ToList();

                return Ok(result);
            }
        }
        /// <summary>
        /// Retorna la lista de deudas de matrícula del estudiante
        /// </summary>
        /// <param name="uId">Id de usuario</param>
        /// <returns>Lista de deudas</returns>
        [HttpGet("alumno/tramites")]
        [HttpGet("alumno/tramites/{uId}")]
        public async Task<IActionResult> GetStudentProcedures(string uId = null)
        {
            var term = await GetActiveTerm();

            var enrollmentPaymentMethod = byte.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));
            if (enrollmentPaymentMethod != 2) return Ok();

            var summerTryCounts = bool.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.SUMMER_COURSE_COUNTS_TRY));

            var userId = _userManager.GetUserId(User);
            if (!string.IsNullOrEmpty(uId)) userId = uId;
            var student = await _context.Students
                .Where(x => x.UserId == userId)
                .Select(x => new
                {
                    x.Id,
                    x.Status,
                    x.AdmissionTypeId,
                    AdmissionTypeAbbrev = x.AdmissionType.Abbreviation,
                    x.CareerId,
                    x.CurriculumId,
                    x.Condition,
                    x.CurrentAcademicYear,
                    x.EnrollmentFeeId
                }).FirstOrDefaultAsync();
            var procedures = new List<ProcedureViewModel>();
            var enrollmentTurn = await _context.EnrollmentTurns.FirstOrDefaultAsync(x => x.TermId == term.Id && x.StudentId == student.Id);
            var hasAdminEnrollment = await _context.AdminEnrollments.AnyAsync(x => x.StudentId == student.Id && x.TermId == term.Id && x.WasApplied);
            var hasStudentSections = await _context.StudentSections.AnyAsync(x => x.StudentId == student.Id && x.Section.CourseTerm.TermId == term.Id);
            if ((hasAdminEnrollment && hasStudentSections) || (enrollmentTurn != null && enrollmentTurn.IsConfirmed))
            {
                var payments = await _context.Payments
                    .Where(x => x.UserId == userId && x.TermId == term.Id && (x.Type == ConstantHelpers.PAYMENT.TYPES.ENROLLMENT || x.Type == ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT))
                    .Select(x => new
                    {
                        procedureId = x.ConceptId,
                        name = x.Description,
                        cost = x.Total
                    })
                    .ToListAsync();

                return Ok(payments);
            }

            var createRegularConcept = true;

            //var isExempted = exemptedStudents.Contains(student.Id);
            var isExempted = false;
            var isExtemporaneous = term.ComplementaryEnrollmentStartDate.Date <= DateTime.UtcNow.Date && DateTime.UtcNow.Date <= term.ComplementaryEnrollmentEndDate.Date;

            var academicHistories = await _academicHistoryService.GetByStudentId(student.Id);
            academicHistories = academicHistories.Where(x => !x.Withdraw).ToList();

            var hashQry = academicHistories.AsQueryable();
            hashQry = hashQry
                    .Where(x => x.Type != ConstantHelpers.AcademicHistory.Types.EXTRAORDINARY_EVALUATION
                    && x.Type != ConstantHelpers.AcademicHistory.Types.REEVALUATION
                    && x.Type != ConstantHelpers.AcademicHistory.Types.DEFERRED);

            if (!summerTryCounts)
                hashQry = hashQry.Where(x => !x.Term.IsSummer);

            var academicHistoryCount = hashQry.Select(x => x.CourseId).ToList();

            var tmpCourses = (await _tmpEnrollmentService.GetAllByStudentAndTermId(student.Id, term.Id))
                .Select(ss => new
                {
                    code = ss.Section.CourseTerm.Course.Code,
                    course = ss.Section.CourseTerm.Course.Name,
                    credits = ss.Section.CourseTerm.Course.Credits,
                    Time = academicHistoryCount.Count(x => x == ss.Section.CourseTerm.CourseId) + 1
                }).ToList();

            var disaprovedCourses = tmpCourses.Where(x => x.Time > 1).ToList();
            var totalCredits = tmpCourses.Sum(x => x.credits);

            var enrollmentConcepts = await _enrollmentConceptService.GetAllIncludeConcept();

            var regularTerm = await _context.Terms
                .Where(x => x.Status == ConstantHelpers.TERM_STATES.FINISHED && (x.Number == "1" || x.Number == "2"))
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Number)
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .FirstOrDefaultAsync();

            if (disaprovedCourses.Count > 0)
            {
                createRegularConcept = true;

                {
                    var disapprovedCourseConcepts = await _context.DisapprovedCourseConcepts.IgnoreQueryFilters().Include(x => x.Concept).ToListAsync();
                    var disapprovedProcedures = new List<ProcedureViewModel>();

                    foreach (var item in disaprovedCourses)
                    {
                        var concept = disapprovedCourseConcepts.FirstOrDefault(x => x.Try == item.Time && x.AdmissionTypeId == student.AdmissionTypeId);
                        if (concept == null)
                            concept = disapprovedCourseConcepts.FirstOrDefault(x => x.Try == item.Time && !x.AdmissionTypeId.HasValue);
                        if (concept == null) continue;

                        var total = isExempted ? 0.00M : concept.IsCostPerCredit ? item.credits * concept.Concept.Amount : concept.Concept.Amount;
                        disapprovedProcedures.Add(new ProcedureViewModel
                        {
                            ProcedureId = concept.Concept.Id,
                            Name = concept.Concept.Description,
                            Cost = total
                        });
                    }

                    disapprovedProcedures = disapprovedProcedures
                        .GroupBy(x => new { x.ProcedureId, x.Name })
                        .Select(x => new ProcedureViewModel
                        {
                            ProcedureId = x.Key.ProcedureId,
                            Name = $"{x.Key.Name} X{x.Count()}",
                            Cost = x.Sum(y => y.Cost)
                        }).ToList();

                    procedures.AddRange(disapprovedProcedures);
                }
            }

            if (isExtemporaneous)
            {
                var extemporaneousEnrollmentModality = byte.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXTEMPORANEOUS_ENROLLMENT_MODALITY));
                //Se reempllaza al pago regular por lo que ya no se creará
                if (extemporaneousEnrollmentModality == 2) createRegularConcept = false;

                var conceptId = Guid.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXTEMPORANEOUS_ENROLLMENT_SURCHARGE_PROCEDURE));

                var extemporaneousConcept = enrollmentConcepts
                    .OrderByDescending(x => x.CareerId)
                    .ThenByDescending(x => x.AdmissionTypeId)
                    .FirstOrDefault(x => (!x.CareerId.HasValue || x.CareerId == student.CareerId)
                    && (!x.AdmissionTypeId.HasValue || x.AdmissionTypeId == student.AdmissionTypeId)
                    && x.Type == ConstantHelpers.EnrollmentConcept.Type.EXTEMPORANEOUS_ENROLLMENT_CONCEPT);
                if (extemporaneousConcept != null) conceptId = extemporaneousConcept.ConceptId;

                var concept = await _conceptService.GetConcept(conceptId);
                var total = isExempted ? 0.00M : concept.Amount;

                procedures.Add(new ProcedureViewModel
                {
                    ProcedureId = concept.Id,
                    Name = concept.Description,
                    Cost = total
                });
            }

            if (createRegularConcept && tmpCourses.Count > 0)
            {
                if (student.Status == ConstantHelpers.Student.States.ENTRANT)
                {
                    var regularConceptId = Guid.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ADMISSION_ENROLLMENT_PROCEDURE));

                    var enrollmentSpecialConcepts = await _enrollmentConceptService.GetByTypeIncludeConcept(ConstantHelpers.EnrollmentConcept.Type.ADMISSION_ENROLLMENT_CONCEPT);
                    var specialConcept = enrollmentSpecialConcepts
                        .OrderByDescending(x => x.CareerId)
                        .ThenByDescending(x => x.AdmissionTypeId)
                        .ThenByDescending(x => x.Condition)
                        .FirstOrDefault(x => (!x.CareerId.HasValue || x.CareerId == student.CareerId)
                        && (!x.AdmissionTypeId.HasValue || x.AdmissionTypeId == student.AdmissionTypeId)
                        && (!x.Condition.HasValue || x.Condition == student.Condition));
                    if (specialConcept != null) regularConceptId = specialConcept.ConceptId;

                    var regularConcept = await _conceptService.GetConcept(regularConceptId);

                    if (regularConcept != null)
                    {
                        procedures.Add(new ProcedureViewModel
                        {
                            ProcedureId = regularConcept.Id,
                            Name = isExtemporaneous ? regularConcept.Description + " (ext.)" : regularConcept.Description,
                            Cost = regularConcept.Amount
                        });
                    }
                }
                else if (totalCredits < 12)
                {
                    var enrollmentSpecialConcepts = await _enrollmentConceptService.GetByTypeIncludeConcept(ConstantHelpers.EnrollmentConcept.Type.LESS_THAN_TWELVE_CREDITS_ENROLLMENT);
                    var specialConcept = enrollmentSpecialConcepts
                        .OrderByDescending(x => x.CareerId)
                        .ThenByDescending(x => x.AdmissionTypeId)
                        .ThenByDescending(x => x.Condition)
                        .FirstOrDefault(x => (!x.CareerId.HasValue || x.CareerId == student.CareerId)
                        && (!x.AdmissionTypeId.HasValue || x.AdmissionTypeId == student.AdmissionTypeId)
                        && (!x.Condition.HasValue || x.Condition == student.Condition));
                    if (specialConcept != null)
                    {
                        var irregularConcept = await _conceptService.GetConcept(specialConcept.ConceptId);


                        if (irregularConcept != null)
                        {
                            var amount = irregularConcept.Amount;
                            procedures.Add(new ProcedureViewModel
                            {
                                ProcedureId = irregularConcept.Id,
                                Name = $"{irregularConcept.Description}",
                                Cost = amount
                            });
                        }
                    }
                    else
                    {
                        var irregularModality = int.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SPECIAL_ENROLLMENT_MODALITY));

                        switch (irregularModality)
                        {
                            case 1:
                            default:
                                var irregularConceptId = Guid.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SPECIAL_ENROLLMENT_PROCEDURE));
                                var irregularConcept = await _conceptService.GetConcept(irregularConceptId);

                                if (irregularConcept != null)
                                {
                                    var amount = irregularConcept.Amount;
                                    procedures.Add(new ProcedureViewModel
                                    {
                                        ProcedureId = irregularConcept.Id,
                                        Name = $"{irregularConcept.Description}",
                                        Cost = amount
                                    });
                                }

                                break;

                            case 2:
                                var irregularCreditCost = decimal.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.SPECIAL_ENROLLMENT_CREDIT_COST));
                                procedures.Add(new ProcedureViewModel
                                {
                                    ProcedureId = Guid.Empty,
                                    Name = $"Pago por matrícula especial por ciclo menor a 12 créditos",
                                    Cost = totalCredits * irregularCreditCost
                                });
                                break;
                        }
                    }
                }
                else
                {
                    if (student.Status == ConstantHelpers.Student.States.UNBEATEN || student.Status == ConstantHelpers.Student.States.HIGH_PERFORMANCE)
                    {
                        var exonerateUnbeatenStudents = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXONERATE_REGULAR_STUDENTS_FROM_PAYMENT));

                        if (!exonerateUnbeatenStudents)
                        {
                            var unbeatenConceptId = Guid.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.UNBEATEN_STUDENT_ENROLLMENT_PROCEDURE));

                            var enrollmentSpecialConcepts = await _enrollmentConceptService.GetByTypeIncludeConcept(CORE.Helpers.ConstantHelpers.EnrollmentConcept.Type.UNBEATEN_ENROLLMENT_CONCEPT);
                            var specialConcept = enrollmentSpecialConcepts
                                .OrderByDescending(x => x.CareerId)
                                .ThenByDescending(x => x.AdmissionTypeId)
                                .ThenByDescending(x => x.Condition)
                                .FirstOrDefault(x => (!x.CareerId.HasValue || x.CareerId == student.CareerId)
                                && (!x.AdmissionTypeId.HasValue || x.AdmissionTypeId == student.AdmissionTypeId)
                                && (!x.Condition.HasValue || x.Condition == student.Condition));
                            if (specialConcept != null) unbeatenConceptId = specialConcept.ConceptId;

                            var unbeatenConcept = await _context.Concepts.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == unbeatenConceptId);
                            procedures.Add(new ProcedureViewModel
                            {
                                ProcedureId = unbeatenConcept.Id,
                                Name = isExtemporaneous ? unbeatenConcept.Description + " (ext.)" : unbeatenConcept.Description,
                                Cost = unbeatenConcept.Amount
                            });
                        }
                    }
                    else
                    {
                        var regularConceptId = Guid.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.REGULAR_ENROLLMENT_PROCEDURE));

                        var enrollmentSpecialConcepts = await _enrollmentConceptService.GetByTypeIncludeConcept(ConstantHelpers.EnrollmentConcept.Type.REGULAR_ENROLLMENT_CONCEPT);
                        var specialConcept = enrollmentSpecialConcepts
                            .OrderByDescending(x => x.CareerId)
                            .ThenByDescending(x => x.AdmissionTypeId)
                            .ThenByDescending(x => x.Condition)
                            .FirstOrDefault(x => (!x.CareerId.HasValue || x.CareerId == student.CareerId)
                            && (!x.AdmissionTypeId.HasValue || x.AdmissionTypeId == student.AdmissionTypeId)
                            && (!x.Condition.HasValue || x.Condition == student.Condition));
                        if (specialConcept != null) regularConceptId = specialConcept.ConceptId;

                        var regularConcept = await _conceptService.GetConcept(regularConceptId);

                        if (regularConcept != null)
                        {
                            procedures.Add(new ProcedureViewModel
                            {
                                ProcedureId = regularConcept.Id,
                                Name = isExtemporaneous ? regularConcept.Description + " (ext.)" : regularConcept.Description,
                                Cost = regularConcept.Amount
                            });
                        }
                    }
                }
            }

            var additionalConcepts = enrollmentConcepts.Where(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.REGULAR_ADDITIONAL_CONCEPT
            && (!x.Condition.HasValue || x.Condition == student.Condition)).ToList();
            var replacementConcepts = enrollmentConcepts.Where(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.REGULAR_ADDITIONAL_CONCEPT_REPLACEMENT).ToList();

            if (student.Status == ConstantHelpers.Student.States.ENTRANT)
            {
                additionalConcepts = enrollmentConcepts.Where(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.ADMISSION_ADDITIONAL_CONCEPT
                && (!x.Condition.HasValue || x.Condition == student.Condition)).ToList();
                replacementConcepts = enrollmentConcepts.Where(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.ADMISSION_ADDITIONAL_CONCEPT_REPLACEMENT).ToList();
            }

            foreach (var item in additionalConcepts)
            {
                if (replacementConcepts.Any(x => x.ConceptToReplaceId == item.ConceptId && x.CareerId == student.CareerId))
                {
                    var conceptReplace = replacementConcepts.FirstOrDefault(x => x.ConceptToReplaceId == item.ConceptId && x.CareerId == student.CareerId);

                    procedures.Add(new ProcedureViewModel
                    {
                        ProcedureId = conceptReplace.ConceptId,
                        Name = conceptReplace.Concept.Description,
                        Cost = conceptReplace.Concept.Amount
                    });
                }
                else
                {
                    procedures.Add(new ProcedureViewModel
                    {
                        ProcedureId = item.ConceptId,
                        Name = item.Concept.Description,
                        Cost = item.Concept.Amount
                    });
                }
            }

            var enableExtraPayment = bool.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENABLE_ADDITIONAL_PAYMENT_FOR_EXTRA_ACADEMIC_YEARS));
            if (enableExtraPayment)
            {
                var academicYearsEnrolled = await _context.AcademicSummaries
                    .Where(x => x.StudentId == student.Id && x.CurriculumId == student.CurriculumId
                    && !x.Term.IsSummer && !x.WasWithdrawn)
                    .CountAsync();
                var curriculumAcademicYears = await _context.AcademicYearCourses.Where(x => x.CurriculumId == student.CurriculumId).OrderByDescending(x => x.AcademicYear).Select(x => x.AcademicYear).FirstOrDefaultAsync();
                var gracePeriod = int.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.EXTRA_ACADEMIC_YEARS_GRACE_PERIOD));

                if (academicYearsEnrolled + 1 > curriculumAcademicYears + gracePeriod)
                {
                    var conceptId = Guid.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ADDITIONAL_PAYMENT_FOR_EXTRA_ACADEMIC_YEARS_CONCEPT));

                    var extraEnrollmentConcepts = enrollmentConcepts.Where(x => x.Type == ConstantHelpers.EnrollmentConcept.Type.EXTRA_ENROLLMENT_CONCEPT).ToList();
                    var extraConcept = extraEnrollmentConcepts
                        .OrderByDescending(x => x.CareerId)
                        .ThenByDescending(x => x.AdmissionTypeId)
                        .FirstOrDefault(x => (!x.CareerId.HasValue || x.CareerId == student.CareerId)
                        && (!x.AdmissionTypeId.HasValue || x.AdmissionTypeId == student.AdmissionTypeId));
                    if (extraConcept != null) conceptId = extraConcept.ConceptId;

                    var concept = await _conceptService.GetConcept(conceptId);
                    var amount = concept.Amount;

                    procedures.Add(new ProcedureViewModel
                    {
                        ProcedureId = concept.Id,
                        Name = concept.Description,
                        Cost = amount
                    });
                }
            }

            if (student.EnrollmentFeeId.HasValue)
            {
                var enableEnrollmentFees = bool.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.ENABLE_ENROLLMENT_FEES));
                if (enableEnrollmentFees)
                {
                    var allSpecialDetails = await _context.SpecialEnrollmentFeeDetails
                        .Where(x => x.TermId == term.Id)
                        .ToListAsync();

                    var enrollmentFee = await _context.EnrollmentFees
                        .Where(x => x.Id == student.EnrollmentFeeId)
                        .Select(x => new
                        {
                            x.EnrollmentFeeTerm.CreditCost,
                            x.EnrollmentFeeTerm.CreditCostConceptId,
                            x.EnrollmentFeeTerm.ConceptId
                        })
                        .FirstOrDefaultAsync();

                    if (allSpecialDetails.Any(x => x.MinCredits <= totalCredits && totalCredits <= x.MaxCredits && x.FeeNumber == 1))
                    {
                        var detail = allSpecialDetails.FirstOrDefault(x => x.MinCredits <= totalCredits && totalCredits <= x.MaxCredits && x.FeeNumber == 1);

                        var concept = await _context.Concepts.FindAsync(enrollmentFee.CreditCostConceptId);
                        var totalToPay = totalCredits * enrollmentFee.CreditCost;
                        var totalFees = allSpecialDetails.Where(x => x.MinCredits <= totalCredits && totalCredits <= x.MaxCredits).Count();

                        var total = Math.Round(totalToPay / totalFees, 2, MidpointRounding.AwayFromZero);
                        if (detail.FeeNumber == 1 && totalFees == 3)
                        {
                            var extraAmount = totalToPay - (total * 3);
                            total += extraAmount;
                        }

                        procedures.Add(new ProcedureViewModel
                        {
                            ProcedureId = concept.Id,
                            Name = $"{concept.Description} - Cuota {detail.FeeNumber}",
                            Cost = total
                        });
                    }
                    else
                    {
                        var detail = await _context.EnrollmentFeeDetails
                            .Where(x => x.TermId == term.Id && x.EnrollmentFeeId == student.EnrollmentFeeId && x.FeeNumber == 1)
                            .FirstOrDefaultAsync();

                        if (detail != null)
                        {
                            var concept = await _context.Concepts.FindAsync(enrollmentFee.ConceptId);
                            var total = detail.Amount;

                            procedures.Add(new ProcedureViewModel
                            {
                                ProcedureId = concept.Id,
                                Name = $"{concept.Description} - Cuota {detail.FeeNumber}",
                                Cost = total
                            });
                        }
                    }
                }
            }

            var result = procedures
            .Where(x => x.Cost > 0)
            .Select(x => new
            {
                procedureId = x.ProcedureId,
                name = /*isExtemporaneous ? x.Name + " (mat. ext.)" : */x.Name,
                cost = x.Cost// + extraCost solo ira en el base
            })
            .ToList();

            return Ok(result);
        }
        /// <summary>
        /// Retorna las secciones disponibles del curso seleccionado en el periodo activo, valida cruces con el horario del estudiante
        /// </summary>
        /// <param name="id">Id del curso</param>
        /// <returns>Lista de horarios de un curso</returns>
        [AllowAnonymous]
        [HttpGet("curso/secciones/{id}")]
        public async Task<IActionResult> GetCourseSections(Guid id)
        {
            var term = await GetActiveTerm();
            var userId = _userManager.GetUserId(User);
            var sentParameters = _dataTablesService.GetSentParameters();

            var student = await _studentService.GetStudentByUser(userId);

            //var result = await _sectionService.GetCourseSectionsDataTable(sentParameters, term.Id, id, userId);
            var result = await _sectionService.GetStudentAvailableSectionsDatatable(sentParameters, student.Id, id, term.Id);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la información básica del curso seleccionado
        /// </summary>
        /// <param name="id">Id del curso</param>
        /// <param name="uId">Id de usuario</param>
        /// <returns>Información del curso</returns>
        [HttpGet("curso/informacion/{id}")]
        [HttpGet("curso/informacion/{id}/{uId}")]
        public async Task<IActionResult> GetCourseInformation(Guid id, string uId = null)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            var userId = GetUserIdByParameter(uId);
            var student = await _studentService.GetStudentByUser(userId);

            var result = await _courseService.GetWithAcademicHistory(id, student.Id, student.CurriculumId);

            var time = stopwatch.Elapsed.ToString();
            return Ok(result);
        }

        /// <summary>
        /// Metodo para registrar al estudiante en la seccion indicada
        /// </summary>
        /// <param name="id">Id de la seccion</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("alumno/seccion/asignar")]
        public async Task<IActionResult> CreateTmpEnrollment(string id)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(id)) return BadRequest("Debe seleccionar una sección");

            var student = await _studentService.GetStudentByUser(userId);
            var termId = await GetActiveTermId();
            var enrollmentTurn = await _context.EnrollmentTurns.Where(x => x.StudentId == student.Id && x.TermId == termId)
                .AsNoTracking().FirstOrDefaultAsync();
            if (enrollmentTurn != null && enrollmentTurn.IsConfirmed) return BadRequest("Su matrícula ya fue confirmada, no puede modificarla");

            var identifiers = id.Split('|');
            var tmpEnrollment = new TmpEnrollment();

            if (identifiers.Count() == 2)
            {
                tmpEnrollment.SectionId = new Guid(identifiers[0]);
                if (new Guid(identifiers[1]) != Guid.Empty)
                    tmpEnrollment.SectionGroupId = new Guid(identifiers[1]);
                tmpEnrollment.StudentId = student.Id;
            }
            else if (identifiers.Count() == 1)
            {
                tmpEnrollment.SectionId = new Guid(identifiers[0]);
                tmpEnrollment.StudentId = student.Id;
            }
            else return BadRequest("Ocurrió un error con la sección seleccionada");

            var result = await _tmpEnrollmentService.Insert(tmpEnrollment);

            if (!result.Item1) return BadRequest(result.Item2);
            return Ok();
        }

        /// <summary>
        /// Metodo utilizado para eliminar la sección relacionada al estudiante
        /// </summary>
        /// <param name="id">Id de la relación entre estudiante y sección</param>
        /// <returns>Id del curso removido</returns>
        [HttpPost("alumno/seccion/eliminar")]
        public async Task<IActionResult> DeleteStudentSection(Guid id)
        {
            var userId = _userManager.GetUserId(User);
            var term = await GetActiveTerm();

            var turn = await _context.EnrollmentTurns
                .Where(x => x.Student.UserId == userId && x.TermId == term.Id)
                .FirstOrDefaultAsync();
            if (turn.IsConfirmed) return BadRequest("Su matrícula ya fue confirmada. No puede ser modificada");

            var courseId = await _context.TmpEnrollments
                .Where(x => x.Id == id)
                .Select(x => x.Section.CourseTerm.CourseId)
                .FirstOrDefaultAsync();

            await _tmpEnrollmentService.DeleteById(id);
            return Ok(courseId);
        }
        /// <summary>
        /// Método para confirmar la matrícula del estudiante, marca su matrícula como finalizada y genera los pagos correspondientes de ser necesario
        /// </summary>
        /// <returns>Código de estaddo HTTP</returns>
        [HttpPost("alumno/confirmar")]
        public async Task<IActionResult> ConfirmEnrollment()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();
            var userId = _userManager.GetUserId(User);

            var irregularDissaprovedCoursesLimit = await GetIntConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.IRREGULAR_DISAPPROVED_COURSES_LIMIT);
            var summerTryCounts = bool.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.SUMMER_COURSE_COUNTS_TRY));

            var term = await GetActiveTerm();
            var student = await _context.Students
                .Include(x => x.Curriculum)
                .Include(x => x.Career)
                .Include(x => x.User)
                .Include(x => x.AdmissionType)
                .FirstOrDefaultAsync(x => x.UserId == userId);
            var turn = await _enrollmentTurnService.GetByStudentIdAndTerm(student.Id, term.Id);

            if (turn.IsConfirmed)
            {
                return BadRequest("Su matrícula ya fue confirmada. No puede ser modificada.");
            }

            var academicHistories = await _academicHistoryService.GetByStudentId(student.Id);
            academicHistories = academicHistories.Where(x => !x.Withdraw).ToList();

            var hashQry = academicHistories.AsQueryable();
            hashQry = hashQry
                    .Where(x => x.Type != ConstantHelpers.AcademicHistory.Types.EXTRAORDINARY_EVALUATION
                    && x.Type != ConstantHelpers.AcademicHistory.Types.REEVALUATION
                    && x.Type != ConstantHelpers.AcademicHistory.Types.DEFERRED);

            if (!summerTryCounts)
                hashQry = hashQry.Where(x => !x.Term.IsSummer);

            var academicHistoryCount = hashQry.Select(x => x.CourseId).ToList();

            var studentSections = await _studentSectionService.GetAllWithDataByStudentIdAndTermId(term.Id, student.Id);

            var tmpStudentSections = (await _tmpEnrollmentService.GetAllByStudentAndTermId(student.Id, term.Id))
               .Select(te => new
               {
                   te.SectionId,
                   te.Section.Code,
                   te.StudentId,
                   te.Section.CourseTerm.CourseId,
                   CourseName = te.Section.CourseTerm.Course.Name,
                   CourseCode = te.Section.CourseTerm.Course.Code,
                   Time = academicHistoryCount.Count(x => x == te.Section.CourseTerm.CourseId) + 1,
                   te.Section.CourseTerm.Course.Credits,
                   te.IsParallelCourse,
                   te.SectionGroupId
               }).ToList();

            if (tmpStudentSections.Count == 0) return BadRequest("Debe matricularse en por lo menos un curso");

            var directedCourses = await _studentSectionService.GetAllWithDataByStudentIdAndTermId(term.Id, student.Id, true);

            if (tmpStudentSections.Sum(x => x.Credits) > turn.CreditsLimit) return BadRequest("Excede el máximo de créditos disponibles");

            if (student.Status == ConstantHelpers.Student.States.ENTRANT)
            {
                var requireAllCourses = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.REQUIRE_ALL_COURSES_FOR_ENTRANTS));
                if (requireAllCourses)
                {
                    var courses = await _context.AcademicYearCourses
                    .Where(x => x.CurriculumId == student.CurriculumId && x.AcademicYear <= 1 && !x.IsElective)
                    .Select(x => x.CourseId).ToListAsync();

                    if (courses.Any(x => !tmpStudentSections.Any(y => y.CourseId == x) && !academicHistories.Any(y => y.CourseId == x)))
                        return BadRequest("Debe matricularse en todos los cursos de primer ciclo");
                }
            }

            if (!term.IsSummer)
            {
                var historyApprovedCourseId = academicHistories.Where(x => x.Approved).Select(x => x.CourseId).ToHashSet();

                var academicYearCourses = await _context.AcademicYearCourses
                    .Where(x => x.CurriculumId == student.CurriculumId && x.AcademicYear <= student.CurrentAcademicYear
                    && !historyApprovedCourseId.Contains(x.CourseId) && x.Course.CourseTerms.Any(y => y.TermId == term.Id))
                    .Select(x => new
                    {
                        x.CourseId,
                        x.Course.Code,
                        x.Course.Name,
                        x.AcademicYear,
                        x.Course.Credits,
                        PreRequisites = x.PreRequisites.ToList()
                    })
                    .ToListAsync();

                var requiredCourses = academicYearCourses
                  .Where(ayc => ayc.PreRequisites.All(p => academicHistories.Any(h => h.CourseId == p.CourseId && h.Approved)))
                  .Select(a => new CourseViewModel
                  {
                      Id = a.CourseId,
                      Code = a.Code,
                      Name = a.Name,
                      Credits = a.Credits,
                      AcademicYear = a.AcademicYear,
                      Time = academicHistoryCount.Count(x => x == a.CourseId) + 1
                  }).ToList();

                if (requiredCourses.Any(x => x.Time > 1))
                {
                    //si cuenta con 4ta solo se le validaran esos cursos pues no puede llevar otros
                    if (requiredCourses.Any(x => x.Time >= 4))
                    {
                        if (requiredCourses.Any(x => x.Time >= 4))
                        {
                            var requiredDisapprovedCourses = requiredCourses.Where(x => x.Time >= 4).ToList();
                            if (!requiredDisapprovedCourses.All(rc => tmpStudentSections.Any(tmp => tmp.CourseId == rc.Id))) return BadRequest("Es obligatorio matricularse en los cursos de 4ta matrícula o superior");
                        }
                    }
                    else
                    {
                        if (requiredCourses.Any(x => x.Time == 3))
                        {
                            var requiredDisapprovedCourses = requiredCourses.Where(x => x.Time == 3).ToList();
                            if (!requiredDisapprovedCourses.All(rc => tmpStudentSections.Any(tmp => tmp.CourseId == rc.Id))) return BadRequest("Es obligatorio matricularse en los cursos de 3ra matrícula");
                        }
                    }

                    if (requiredCourses.Where(x => x.Time > 1).Count() > irregularDissaprovedCoursesLimit)
                    {
                        foreach (var item in requiredCourses.Where(x => x.Time == 1).ToList())
                            requiredCourses.Remove(item);

                        if (!tmpStudentSections.All(tmp => requiredCourses.Any(ac => tmp.CourseId == ac.Id))) return BadRequest("Debe matricularse solo en los cursos desaprobados");
                    }
                }
            }

            /////////////////////////////

            var toAdd = tmpStudentSections.Where(ts => studentSections.All(ss => ss.SectionId != ts.SectionId)).ToList();
            var toRemove = studentSections.Where(ss => tmpStudentSections.All(ts => ts.SectionId != ss.SectionId)).ToList();
            //await _studentSectionService.DeleteRange(toRemove);
            _context.StudentSections.RemoveRange(toRemove);

            var newStudentSections = new List<StudentSection>();
            foreach (var item in toAdd)
            {
                if (item.IsParallelCourse)
                {
                    var prerequisites = await _context.AcademicYearCoursePreRequisites
                        .Where(x => x.AcademicYearCourse.CourseId == item.CourseId && x.AcademicYearCourse.CurriculumId == student.CurriculumId)
                        .Select(x => new
                        {
                            x.CourseId,
                            x.Course.Code,
                            x.IsOptional
                        }).ToListAsync();

                    //var pendingPrerequisites = prerequisites.Where(x => academicHistories.Where(y => y.CourseId == x.CourseId).All(y => !y.Approved)).ToList();

                    var pendingPrerequisites = prerequisites
                     .Where(x => !x.IsOptional
                     && !academicHistories.Any(y => y.CourseId == x.CourseId && y.Approved)
                     && !tmpStudentSections.Any(y => y.CourseId == x.CourseId)
                     && !directedCourses.Any(y => y.Section.CourseTerm.CourseId == x.CourseId)
                     ).ToList();

                    var optionalPendingPrerequisites = prerequisites.Where(x => x.IsOptional).Any() ? !prerequisites
                        .Where(x => x.IsOptional)
                        .Any(x =>
                        academicHistories.Any(y => y.CourseId == x.CourseId && y.Approved)
                        || tmpStudentSections.Any(y => y.CourseId == x.CourseId)
                        || directedCourses.Any(y => y.Section.CourseTerm.CourseId == x.CourseId)
                        ) : false;

                    if (student.Curriculum.Code == "05" && student.Career.Code == "27" && item.CourseCode == "037")
                    {
                        var pendingRequiredCourses = pendingPrerequisites.Where(x => x.Code != "028" && x.Code != "029").ToList();
                        var electiveCourses = prerequisites.Where(x => x.Code == "028" || x.Code == "029").ToList();

                        if (pendingRequiredCourses.Count > 0 && !pendingPrerequisites.All(x => tmpStudentSections.Any(y => y.CourseId == x.CourseId)))
                            return BadRequest($"Debe matricularse en los cursos requeridos para llevar en paralelo el curso {item.CourseCode}.");
                        if (electiveCourses.Count > 0 && !electiveCourses.Any(x => academicHistories.Any(y => y.Approved && x.CourseId == y.CourseId))
                            && !electiveCourses.Any(x => tmpStudentSections.Any(y => y.CourseId == x.CourseId)))
                            return BadRequest($"Debe matricularse en los cursos requeridos para llevar en paralelo el curso {item.CourseCode}.");
                    }
                    else if (student.Curriculum.Code == "06" && student.Career.Code == "22" && item.CourseCode == "054")
                    {
                        var pendingRequiredCourses = pendingPrerequisites.Where(x => x.Code != "046" && x.Code != "047").ToList();
                        var electiveCourses = prerequisites.Where(x => x.Code == "046" || x.Code == "047").ToList();

                        if (pendingRequiredCourses.Count > 0 && !pendingPrerequisites.All(x => tmpStudentSections.Any(y => y.CourseId == x.CourseId)))
                            return BadRequest($"Debe matricularse en los cursos requeridos para llevar en paralelo el curso {item.CourseCode}.");
                        if (electiveCourses.Count > 0 && !electiveCourses.Any(x => academicHistories.Any(y => y.Approved && x.CourseId == y.CourseId))
                            && !electiveCourses.Any(x => tmpStudentSections.Any(y => y.CourseId == x.CourseId)))
                            return BadRequest($"Debe matricularse en los cursos requeridos para llevar en paralelo el curso {item.CourseCode}.");
                    }
                    else if (student.Curriculum.Code == "05" && student.Career.Code == "03"
                        && (item.CourseCode == "078" || item.CourseCode == "079"
                    || item.CourseCode == "080" || item.CourseCode == "081"))
                    {
                        var pendingRequiredCourses = pendingPrerequisites.Where(x => x.Code != "066" && x.Code != "067" && x.Code != "065" && x.Code != "064").ToList();
                        var electiveCourses = prerequisites.Where(x => x.Code == "066" || x.Code == "067" || x.Code == "065" || x.Code == "064").ToList();

                        if (pendingRequiredCourses.Count > 0 && !pendingPrerequisites.All(x => tmpStudentSections.Any(y => y.CourseId == x.CourseId)))
                            return BadRequest($"Debe matricularse en los cursos requeridos para llevar en paralelo el curso {item.CourseCode}.");
                        if (electiveCourses.Count > 0 && !electiveCourses.Any(x => academicHistories.Any(y => y.Approved && x.CourseId == y.CourseId))
                            && !electiveCourses.Any(x => tmpStudentSections.Any(y => y.CourseId == x.CourseId)))
                            return BadRequest($"Debe matricularse en los cursos requeridos para llevar en paralelo el curso {item.CourseCode}.");
                    }
                    else if (pendingPrerequisites.Count > 0 || optionalPendingPrerequisites)
                        return BadRequest($"Debe matricularse en los cursos requeridos para llevar en paralelo el curso {item.CourseCode}.");
                }

                var section = await _context.Sections
                    .Where(x => x.Id == item.SectionId)
                    .Select(x => new
                    {
                        x.Vacancies,
                        StudentSections = x.StudentSections.Count
                    }).FirstOrDefaultAsync();

                var available = (section.Vacancies - section.StudentSections) > 0;
                if (!available) return BadRequest($"No existen cupos disponibles en la sección {item.Code} del curso {item.CourseCode}.");

                newStudentSections.Add(new StudentSection { SectionId = item.SectionId, StudentId = item.StudentId, Try = academicHistoryCount.Where(x => x == item.CourseId).Count() + 1, SectionGroupId = item.SectionGroupId });
            }
            await _context.StudentSections.AddRangeAsync(newStudentSections);

            turn.IsConfirmed = true;
            turn.ConfirmationDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            #region Carga Procedimientos
            var enrollmentPaymentMethod = byte.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));
            if (enrollmentPaymentMethod == 2)
            {
                await _paymentService.UpdateStudentEnrollmentPayments(student.Id);
            }
            #endregion

            var studentStatusHash = new HashSet<int>()
                {
					//CORE.Helpers.ConstantHelpers.Student.States.ENTRANT,
					//CORE.Helpers.ConstantHelpers.Student.States.REGULAR,
					//CORE.Helpers.ConstantHelpers.Student.States.IRREGULAR,
					//CORE.Helpers.ConstantHelpers.Student.States.REPEATER,
					//CORE.Helpers.ConstantHelpers.Student.States.TRANSFER,
					//CORE.Helpers.ConstantHelpers.Student.States.UNBEATEN,
					//CORE.Helpers.ConstantHelpers.Student.States.NOENROLLMENT,
					//CORE.Helpers.ConstantHelpers.Student.States.OBSERVED,
					CORE.Helpers.ConstantHelpers.Student.States.RESERVED,
                    CORE.Helpers.ConstantHelpers.Student.States.SANCTIONED,
                    CORE.Helpers.ConstantHelpers.Student.States.DESERTION,
                    CORE.Helpers.ConstantHelpers.Student.States.NONPRESENTED,
                    CORE.Helpers.ConstantHelpers.Student.States.NOENROLLMENT,
                };

            if (studentStatusHash.Contains(student.Status)) student.Status = CORE.Helpers.ConstantHelpers.Student.States.IRREGULAR;
            if (!student.FirstEnrollmentTermId.HasValue)
            {
                student.FirstEnrollmentTermId = term.Id;
                student.FirstEnrollmentDate = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            var time = stopwatch.Elapsed.ToString();
            return Ok();
        }
        /// <summary>
        /// Genera la ficha de matrícula del estudiante en formato PDF
        /// </summary>
        /// <returns>Documento PDF</returns>
        [HttpGet("ficha")]
        public async Task<IActionResult> EnrollmentReport()
        {
            var userId = _userManager.GetUserId(User);

            var enrollmentPaymentMethod = byte.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));
            var paymentsPaid = await _paymentService.WereProceduresPaid(userId);
            if (!paymentsPaid)
            {
                ErrorToastMessage("Debe realizar el pago correspondiente primero");
                return RedirectToAction("Index", "Home", new { area = "" });
            }

            var student = await _studentService.GetStudentByUser(userId);

            var urlAbsolute = Url.GenerateLink(nameof(Admin.Controllers.EnrollmentController.DetailStudentCourses), "Enrollment", Request.Scheme, new { studentId = student.Id, area = "Admin" });

            var template = await _studentSectionService.GetEnrollmentReportTemplate(student.Id, qrUrl: urlAbsolute, includeExtraordinaryEvaluations: true);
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

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "Ficha Matricula.pdf");
        }
        /// <summary>
        /// Genera la ficha de matrícula del estudiante indicado por Id
        /// </summary>
        /// <param name="studentId">Id del estudiante</param>
        /// <returns>Documento PDF</returns>
        [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN)]
        [HttpGet("ficha/{studentId}")]
        public async Task<IActionResult> EnrollmentReport(Guid studentId)
        {
            var urlAbsolute = Url.GenerateLink(nameof(Admin.Controllers.EnrollmentController.DetailStudentCourses), "Enrollment", Request.Scheme, new { studentId = studentId, area = "Admin" });

            var template = await _studentSectionService.GetEnrollmentReportTemplate(studentId, qrUrl: urlAbsolute, includeExtraordinaryEvaluations: true);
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

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "Ficha Matricula.pdf");
        }
        /// <summary>
        /// Imprime la proforma de matrícula a ser presentada posteriormente por el estudiante
        /// </summary>
        /// <returns>Documento PDF</returns>
        [HttpGet("proforma")]
        public async Task<IActionResult> ProformaReport()
        {
            var term = await GetActiveTerm();
            var userId = _userManager.GetUserId(User);

            var student = await _studentService.GetStudentByUser(userId);
            var admissionTerm = await _termService.Get(student.AdmissionTermId);

            var title = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PROFORMA_TITLE_TEXT);
            var footer = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PROFORMA_FOOTER_TEXT);
            var summerTryCounts = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.SUMMER_COURSE_COUNTS_TRY));

            var model = new ProformaViewModel
            {
                AdmissionTerm = admissionTerm.Name,
                StudentName = student.User.FullName,
                StudentCode = student.User.UserName,
                SchoolName = student.Career.Name,
                Semester = term.Name,
                TitleText = title,
                FooterText = footer,
                PrintingDate = DateTime.Now.ToString("dd/MM/yyyy"),
            };

            var academicHistories = await _academicHistoryService.GetByStudentId(student.Id);

            var hashQry = academicHistories.AsQueryable();
            hashQry = hashQry
                    .Where(x => x.Type != ConstantHelpers.AcademicHistory.Types.EXTRAORDINARY_EVALUATION
                    && x.Type != ConstantHelpers.AcademicHistory.Types.REEVALUATION
                    && x.Type != ConstantHelpers.AcademicHistory.Types.DEFERRED);

            if (!summerTryCounts)
                hashQry = hashQry.Where(x => !x.Term.IsSummer);

            var academicHistoryTries = hashQry.Select(x => x.CourseId).ToList();
            model.InstitutionLogo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}/logo-report.png");

            model.Courses = (await _tmpEnrollmentService.GetAllByStudentAndTermId(student.Id, term.Id))
                .Select(tmp => new ProformaCourseViewModel
                {
                    Cicle = tmp.Section.CourseTerm.Course.AcademicYearCourses
                        .Where(ayc => ayc.CourseId == tmp.Section.CourseTerm.CourseId
                        && ayc.CurriculumId == student.CurriculumId)
                        .Select(ayc => ayc.AcademicYear).FirstOrDefault(),
                    Credits = tmp.Section.CourseTerm.Course.Credits,
                    CourseCode = tmp.Section.CourseTerm.Course.Code,
                    CourseName = tmp.Section.CourseTerm.Course.Name,
                    Section = tmp.Section.Code,
                    Times = academicHistoryTries.Where(x => x == tmp.Section.CourseTerm.CourseId).Count() + 1
                })
                .ToList();

            model.Courses = model.Courses.OrderBy(x => x.Cicle).ThenBy(x => x.CourseCode).ToList();

            model.Procedures = new List<ProformaProcedureViewModel>();

            var totalCredits = model.Courses.Sum(x => x.Credits);

            var disaprovedCourses = model.Courses.Where(x => x.Times > 1).ToList();

            var payments = await _context.Payments
                .Where(x => x.TermId == term.Id && x.UserId == userId && (x.Type == CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.ENROLLMENT || x.Type == CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT))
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

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                DPI = 290,
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 }
            };
            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Student/Views/Enrollment/Proforma.cshtml", model);
            var cssPtah = Path.Combine(_hostingEnvironment.WebRootPath, @"css/pages/pdf/enrollmentreport.css");

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                PagesCount = true,
                HtmlContent = viewToString,
                WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = cssPtah },
            };

            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);

            HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";

            return File(fileByte, "application/pdf", "Proforma Matricula.pdf");
        }
        /// <summary>
        /// Método que elimina la matrícula actual del estudiante y le habilita nuevamente la opción de poder matricularse
        /// </summary>
        /// <returns>Redirecciona al Index del controlador</returns>
        [HttpGet("rehacer-matricula")]
        public async Task<IActionResult> ResetEnrollment()
        {
            var term = await GetActiveTerm();
            var userId = _userManager.GetUserId(User);

            var enrollmentPaymentMethod = byte.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));

            if (enrollmentPaymentMethod == 2) //Pago posterior matricula
            {
                var payments = await _context.Payments
                    .Where(x => x.TermId == term.Id && x.UserId == userId
                    && (x.Type == ConstantHelpers.PAYMENT.TYPES.ENROLLMENT || x.Type == ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT))
                    .ToListAsync();

                if (payments.Count != 0 && payments.Any(x => x.Status == CORE.Helpers.ConstantHelpers.PAYMENT.STATUS.PAID))
                {
                    ErrorToastMessage("Las deudas de matrícula ya fueron pagadas");
                    return RedirectToAction("Index");
                }

                _context.Payments.RemoveRange(payments);
            }

            var student = await _studentService.GetStudentByUser(userId);
            var enrollmentTurn = await _enrollmentTurnService.GetByStudentIdAndTerm(student.Id, term.Id);

            enrollmentTurn.IsConfirmed = false;
            enrollmentTurn.ConfirmationDate = null;

            var studentSections = await _context.StudentSections
                .Where(ss => ss.Section.CourseTerm.TermId == term.Id
                && ss.StudentId == student.Id
                && !ss.Section.IsDirectedCourse)
                .ToListAsync();

            _context.StudentSections.RemoveRange(studentSections);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
        /// <summary>
        /// Vista informativa del estudiante donde se muestran los cursos matriculados y su horario
        /// </summary>
        /// <param name="uId">Id del usuario</param>
        /// <returns>Vista informativa de matrícula</returns>
        [HttpGet("informacion")]
        public async Task<IActionResult> Information(string uId = null)
        {
            var term = await GetActiveTerm();
            if (term == null) return RedirectToAction(nameof(this.Index));

            var userId = GetUserIdByParameter(uId);
            var student = await _studentService.GetStudentByUser(userId);
            var enrollmentTurn = await _enrollmentTurnService.GetByStudentIdAndTerm(student.Id, term.Id);

            if (((term.StartDate <= DateTime.UtcNow && DateTime.UtcNow <= term.EnrollmentEndDate)
            || (term.ComplementaryEnrollmentStartDate <= DateTime.UtcNow && DateTime.UtcNow <= term.ComplementaryEnrollmentEndDate))
            && enrollmentTurn != null && !enrollmentTurn.IsConfirmed)
            {
                return RedirectToAction(nameof(this.Index));
            }

            var model = new EnrollmentViewModel
            {
                Id = student.Id,
                FullName = student.User.FullName,
                StudentCode = student.User.UserName,
                CareerId = student.CareerId,
                Career = student.Career.Name,
                Term = term.Name,
                AcademicYear = student.CurrentAcademicYear,
                CurriculumId = student.CurriculumId,
                UserId = student.UserId,
                Document = student.User.Document
            };


            if (enrollmentTurn != null)
            {
                model.IsConfirmed = enrollmentTurn.IsConfirmed;
                model.IsReceived = enrollmentTurn.IsReceived;
                model.MaxCredits = enrollmentTurn.CreditsLimit;
            }
            else
            {
                model.IsConfirmed = await _studentSectionService.HasStudentSections(student.Id, term.Id);
                model.MaxCredits = await _enrollmentTurnService.GetStudentCreditsWithoutTurn(student.Id);
            }

            if (model.IsConfirmed)
            {
                var paymentspaid = await _paymentService.WereProceduresPaid(userId);
                model.WereProceduresPaid = paymentspaid;
            }

            var enrollmentPaymentMethod = byte.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));
            ViewData["paymentMethod"] = enrollmentPaymentMethod;

            return View(model);
        }

        #region Helpers

        /// <summary>
        /// Valida el acceso al sistema de matricula del alumno, cumpliendo con las fechas establecidas 
        /// </summary>
        /// <returns>Objeto con los errores encontrados</returns>
        private async Task<EnrollmentErrowViewModel> ValidateAcess(string userId)
        {
            var term = await GetActiveTerm();
            var error = new EnrollmentErrowViewModel();

            if (term == null)
            {
                error.Message = $"No se encuentra dentro del periodo de matrícula.";
                return error;
            }

            if ((term.EnrollmentStartDate > DateTime.UtcNow || DateTime.UtcNow > term.EnrollmentEndDate) && (term.ComplementaryEnrollmentStartDate > DateTime.UtcNow || DateTime.UtcNow > term.ComplementaryEnrollmentEndDate))
            {
                error.Message = $"No se encuentra dentro del periodo de matrícula {term.Name}.";
                return error;
            }

            var student = await _studentService.GetStudentByUser(userId);
            var turn = await _enrollmentTurnService.GetByStudentIdAndTerm(student.Id, term.Id);

            if (turn == null)
            {
                error.Message = $"No presenta un turno para la matricula del periodo {term.Name}.";
                return error;
            }

            var enrollmentPaymentMethod = byte.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));

            if (enrollmentPaymentMethod == 1) //Pago previo a matricula
            {
                var pendingPayments = await _paymentService.WereProceduresPaid(userId);

                if (pendingPayments)
                {
                    error.Message = $"Debe realizar el pago correspondiente de matrícula antes de ingresar al sistema a matricularse.";
                    return error;
                }

                if (term.ComplementaryEnrollmentStartDate <= DateTime.UtcNow && DateTime.UtcNow <= term.ComplementaryEnrollmentEndDate)
                {
                    var extemporaneousPayment = await _paymentService.WereProceduresPaid(userId);

                    error.Message = $"Debe realizar el pago correspondiente de matrícula extemporánea antes de ingresar al sistema a matricularse.";
                    return error;
                }
            }

            if (DateTime.UtcNow >= turn.Time) return null;

            var time = turn.Time;
            time = DateTime.SpecifyKind(time, DateTimeKind.Utc);
            var culture = new CultureInfo("es-PE");
            var test = time.ToDefaultTimeZone();

            error.Message = $"Usted podrá acceder a la matrícula {term.Name} a partir del día ";
            error.Time = test.ToString("o");

            return error;

        }

        #endregion
        /// <summary>
        /// Retorna la vista de matrícula como administrador, permite acceder a la matrícula de estudiantes usando su Id
        /// </summary>
        /// <param name="uId">Id de usuario</param>
        /// <returns>Vista de matrícula</returns>
        [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN)]
        [HttpGet("{uId}")]
        public async Task<IActionResult> AdminIndex(string uId = null)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Restart();

            var term = await GetActiveTerm();
            if (term != null && term.EnrollmentEndDate < DateTime.UtcNow && (DateTime.UtcNow < term.ComplementaryEnrollmentStartDate || term.ComplementaryEnrollmentEndDate < DateTime.UtcNow))
                return RedirectToAction(nameof(this.Information));

            var userId = GetUserIdByParameter(uId);

            var error = await ValidateAcess(userId);
            if (error != null) return View("Error", error);

            var student = await _studentService.GetStudentByUser(userId);

            var model = new EnrollmentViewModel
            {
                Id = student.Id,
                FullName = student.User.FullName,
                StudentCode = student.User.UserName,
                CareerId = student.CareerId,
                Career = student.Career.Name,
                Term = term.Name,
                AcademicYear = student.CurrentAcademicYear,
                CurriculumId = student.CurriculumId,
                UserId = student.UserId
            };

            #region Verificacion Reniec
            //if (TempData.Peek("Validated") == null || (bool)TempData.Peek("Validated") == false)
            //{
            //    var dni = new string(s.User.Document.Where(c => !char.IsWhiteSpace(c)).ToArray());
            //    var userInfo = await _userService.GetReniecUserByDni(dni);
            //    model.Base64Img = userInfo.Picture;
            //    model.Address = userInfo.Address.Substring(0, userInfo.Address.Length / 2);

            //    Address = userInfo.Address;

            //    return View("Verification", model);
            //}
            #endregion

            var irregularDissaprovedCoursesLimit = await GetIntConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.IRREGULAR_DISAPPROVED_COURSES_LIMIT);
            var academicYearDispersion = await GetIntConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ACADEMIC_YEAR_DISPERSION);
            var summerTryCounts = bool.Parse(await GetConfigurationValue(ConstantHelpers.Configuration.Enrollment.SUMMER_COURSE_COUNTS_TRY));

            //var academicHistories = await _academicHistoryService.GetByStudentId(model.Id);
            var enrollmentTurn = await _enrollmentTurnService.GetByStudentIdAndTerm(model.Id, term.Id);

            var academicHistories = await _context.AcademicHistories
                .Where(x => x.StudentId == model.Id)
                .Select(x => new
                {
                    x.CourseId,
                    x.Approved,
                    TermNumber = x.Term.Number,
                    x.Term.IsSummer,
                    x.Type
                }).ToListAsync();


            var hashQry = academicHistories.AsQueryable();
            hashQry = hashQry
                    .Where(x => x.Type != ConstantHelpers.AcademicHistory.Types.EXTRAORDINARY_EVALUATION
                    && x.Type != ConstantHelpers.AcademicHistory.Types.REEVALUATION
                    && x.Type != ConstantHelpers.AcademicHistory.Types.DEFERRED);

            if (!summerTryCounts)
                hashQry = hashQry.Where(x => !x.IsSummer);

            var academicHistoryTries = hashQry.Select(x => x.CourseId).ToList();
            var academicYearCourses = await _academicYearCourseService.GetAll(model.CurriculumId);

            var query = academicYearCourses
                .Where(x => !academicHistories.Any(ah => ah.CourseId == x.CourseId && ah.Approved)
                && x.PreRequisites.All(p => academicHistories.Any(h => h.CourseId == p.CourseId && h.Approved))
                );

            if (!enrollmentTurn.SpecialEnrollment)
                query = query.Where(x => x.AcademicYear <= model.AcademicYear + academicYearDispersion);

            query = query.Where(x => !x.Course.AcademicProgramId.HasValue || (x.Course.AcademicProgramId.HasValue && (x.Course.AcademicProgramId == student.AcademicProgramId || x.Course.AcademicProgram.Code == "00")));

            var tmpEnrollments = await _tmpEnrollmentService.GetCoursesIdByStudentAndTermId(model.Id, term.Id);

            var sections = await _context.Sections
                .Where(x => x.CourseTerm.TermId == term.Id)
                .Select(x => x.CourseTerm.CourseId)
                .ToListAsync();

            model.AvailableCourses = query
                .Select(a => new CourseViewModel
                {
                    Id = a.Course.Id,
                    Code = a.Course.Code,
                    Name = a.Course.Name,
                    Credits = a.Course.Credits,
                    AcademicYear = a.AcademicYear,
                    Time = academicHistoryTries.Count(x => x == a.CourseId) + 1,
                    HasSections = sections.Contains(a.CourseId),
                    IsElective = a.IsElective,
                    IsSelected = tmpEnrollments.Any(x => x == a.CourseId),
                    AcademicProgram = a.Course.AcademicProgramId.HasValue ? a.Course.AcademicProgram.Name : "00"
                })
                .ToList();

            if (term.IsSummer)
            {
                var coursesToRemove = model.AvailableCourses.Where(x => x.AcademicYear >= model.AcademicYear && x.Time == 1).ToList();
                foreach (var item in coursesToRemove)
                {
                    model.AvailableCourses.Remove(item);
                }
            }

            if (model.AvailableCourses.Where(x => x.Time > 1).Count() > irregularDissaprovedCoursesLimit)
            {
                foreach (var item in model.AvailableCourses.Where(x => x.Time == 1).ToList())
                {
                    model.AvailableCourses.Remove(item);
                }
            }

            if (model.AvailableCourses.Any(x => x.Time >= 4))
            {
                if (term.IsSummer)
                {
                    model.AvailableCourses.Clear();
                }
                else
                {
                    model.AvailableCourses = model.AvailableCourses.Where(x => x.Time >= 4).ToList();
                }
            }

            model.AvailableCourses = model.AvailableCourses.OrderBy(x => x.AcademicYear).ToList();

            model.IsConfirmed = false;
            model.IsReceived = false;
            model.MaxCredits = enrollmentTurn.CreditsLimit;

            if (model.IsConfirmed)
            {
                bool paymentspaid = await _paymentService.WereProceduresPaid(userId);

                model.WereProceduresPaid = paymentspaid;
            }

            var enrollmentPaymentMethod = byte.Parse(await GetConfigurationValue(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));
            ViewData["paymentMethod"] = enrollmentPaymentMethod;

            var time = stopwatch.Elapsed.ToString();
            return View("Index", model);
        }
        /// <summary>
        /// Retorna la lista de pagos pendientes de matrícula del estudiante
        /// </summary>
        /// <returns>Lista de pagos</returns>
        [HttpGet("pagos-pendientes/get")]
        public async Task<IActionResult> GetPendingDebts()
        {
            var userId = _userService.GetUserIdByClaim(User);
            var payments = await _paymentService.GetAllByUser(userId, CORE.Helpers.ConstantHelpers.PAYMENT.STATUS.PENDING);
            //payments = payments.Where(x => x.Type == CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT || x.Type == CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.ENROLLMENT).ToList();

            var result = payments.Select(x => new
            {
                type = CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.DESCRIPTION[x.Type],
                code = x.ConceptId.HasValue ? x.Concept.Code : "-",
                concept = x.Description,
                import = x.Total,
                discount = x.Discount,
                issueDate = x.IssueDate.ToShortDateString()
            }).ToList();

            return Ok(result);
        }
        /// <summary>
        /// Retorna la lista de deudas del estudiante en formato PDF
        /// </summary>
        /// <returns>Documento PDF</returns>
        [HttpGet("pagos-pendientes/pdf")]
        public async Task<IActionResult> EnrollmentPaymentsPdf()
        {
            var userId = _userService.GetUserIdByClaim(User);
            var student = await _studentService.GetStudentByUser(userId);
            var term = await _termService.GetActiveTerm();

            var model = new ReportPdfViewModel
            {
                Image = Path.Combine(_hostingEnvironment.WebRootPath, @"images\themes\" + CORE.Helpers.GeneralHelpers.GetTheme() + "/logo-report.png"),
                Term = term != null ? term.Name.ToUpper() : "-",
                UserName = student.User.UserName.ToUpper(),
                FullName = student.User.FullName.ToUpper(),
                Career = student.Career.Name.ToUpper()
            };

            var payments = await _paymentService.GetAllByUser(userId, CORE.Helpers.ConstantHelpers.PAYMENT.STATUS.PENDING);
            payments = payments.Where(x => x.Type == CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.EXTEMPORANEOUS_ENROLLMENT || x.Type == CORE.Helpers.ConstantHelpers.PAYMENT.TYPES.ENROLLMENT).ToList();

            model.Payments = payments
                .Select(x => new PaymentViewModel
                {
                    Code = x.ConceptId.HasValue ? x.Concept.Code : "-",
                    Description = x.Description,
                    Amount = x.Total
                }).ToList();

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 5, Bottom = 5, Left = 5, Right = 5 },
                DocumentTitle = $"ESCALA DE MATRICULA"
            };

            var viewToString = await _viewRenderService.RenderToStringAsync("/Areas/Student/Views/Enrollment/PaymentsPdf.cshtml", model);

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

            return File(fileByte, "application/pdf", $"{model.UserName} - PAGOS.pdf");
        }
        /// <summary>
        /// Método privado para generar el código QR mostrado en los documentos PDF
        /// </summary>
        /// <param name="informationQR">Texto a convertir en QR</param>
        /// <returns>Arreglo de bytes del código</returns>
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
