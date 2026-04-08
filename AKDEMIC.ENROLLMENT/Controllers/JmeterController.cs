// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Student.Models;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Implementations;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Bogus.Extensions.Extras;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.ENROLLMENT.Controllers
{
    [AllowAnonymous]
    [Route("jmeter")]
    public class JmeterController : BaseController
    {
        private readonly AkdemicContext _context;
        private readonly IEnrollmentTurnService _enrollmentTurnService;
        private readonly IAcademicSummariesService _academicSummariesService;
        private readonly IRandomPasswordService _randomPasswordService;
        private readonly IClassScheduleService _classScheduleService;
        private readonly ITmpEnrollmentService _tmpEnrollmentService;
        private readonly IConfigurationService _configurationService;
        private readonly IGradeRegistrationService _gradeRegistrationService;
        private readonly IAcademicHistoryService _academicHistoryService;
        private readonly IStudentSectionService _studentSectionService;
        private readonly IUserService _userService;
        private readonly IPaymentService _paymentService;

        public JmeterController(AkdemicContext context,
            IClassScheduleService classScheduleService,
            ITmpEnrollmentService tmpEnrollmentService,
            IEnrollmentTurnService enrollmentTurnService,
            IAcademicSummariesService academicSummariesService,
            IRandomPasswordService randomPasswordService,
            IConfigurationService configurationService,
            IGradeRegistrationService gradeRegistrationService,
            IAcademicHistoryService academicHistoryService,
            IStudentSectionService studentSectionService,
            IUserService userService,
            IPaymentService paymentService,
            UserManager<ApplicationUser> userManager,
            ITermService termService) : base(userManager, termService)
        {
            _context = context;
            _enrollmentTurnService = enrollmentTurnService;
            _academicSummariesService = academicSummariesService;
            _randomPasswordService = randomPasswordService;
            _classScheduleService = classScheduleService;
            _tmpEnrollmentService = tmpEnrollmentService;
            _configurationService = configurationService;
            _gradeRegistrationService = gradeRegistrationService;
            _academicHistoryService = academicHistoryService;
            _studentSectionService = studentSectionService;
            _userService = userService;
            _paymentService = paymentService;
        }

        private async Task<EnrollmentErrowViewModel> ValidateAcess()
        {
            var term = await GetActiveTerm();
            var error = new EnrollmentErrowViewModel();

            if (term == null)
            {
                error.Message = $"No se encuentra dentro del periodo de matrícula.";
                return error;
            }

            if (term.PreEnrollmentStartDate > DateTime.UtcNow || DateTime.UtcNow > term.PreEnrollmentEndDate)
            {
                error.Message = $"No se encuentra dentro de las fechas para visualizar cursos hábiles.";
                return error;
            }

            return null;
        }

        [HttpGet("cursos-habiles-estudiante")]
        public async Task<IActionResult> JmeterGetAvailableCourses(string username)
        {
            var error = await ValidateAcess();
            if (error != null) return BadRequest(error);

            var irregularDissaprovedCoursesLimit = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.IRREGULAR_DISAPPROVED_COURSES_LIMIT));
            var academicYearDispersion = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ACADEMIC_YEAR_DISPERSION));
            var summerTryCounts = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.SUMMER_COURSE_COUNTS_TRY));

            var term = await GetActiveTerm();

            var student = await _context.Students
                .Where(x => x.User.UserName == username)
                .Include(x => x.User)
                .Include(x => x.Career)
                .FirstOrDefaultAsync();

            if (student.Status == ConstantHelpers.Student.States.SANCTIONED)
                return BadRequest(error);

            var enrollmentTurn = await _enrollmentTurnService.GetByStudentIdAndTerm(student.Id, term.Id);

            if (enrollmentTurn == null)
                return BadRequest($"No presenta un turno para la matricula del periodo {term.Name}.");

            var summaries = await _academicSummariesService.GetAllByStudent(student.Id);

            var model = new EnrollmentViewModel
            {
                Id = student.Id,
                FullName = student.User.FullName,
                StudentCode = student.User.UserName,
                CareerId = student.CareerId,
                Career = student.Career.Name,
                Term = term.Name,
                AcademicYear = student.CurrentAcademicYear,
                WeightedGrade = summaries.Any() ?
                        summaries
                            .Select(x => new
                            {
                                term = x.Term.Name,
                                weightedAverageGrade = x.WeightedAverageGrade
                            })
                            .OrderByDescending(x => x.term)
                            .FirstOrDefault()
                            .weightedAverageGrade : -1,
                CurriculumId = student.CurriculumId,
                MaxCredits = enrollmentTurn != null ? enrollmentTurn.CreditsLimit : await _enrollmentTurnService.GetStudentCreditsWithoutTurn(student.Id)
            };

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
                    HasSections = x.Course.CourseTerms.Any(y => y.TermId == term.Id)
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

            model.AvailableCourses = model.AvailableCourses.OrderBy(x => x.AcademicYear).ToList();

            return Ok(model);
        }

        [HttpGet("horario-estudiante")]
        public async Task<IActionResult> JmeterGetStudentSchedule(string username)
        {
            var term = await GetActiveTerm();
            var user = await _context.Users.FirstOrDefaultAsync(x => x.UserName == username);
            var result = await _classScheduleService.GetAllWithData(term.Id, user.Id);
            return Ok(result);
        }

        [HttpGet("cursos-estudiante")]
        public async Task<IActionResult> JmeterGetStudentCourses(string username)
        {
            var term = await GetActiveTerm();
            var user = await _context.Users.FirstOrDefaultAsync(x => x.UserName == username);
            var result = await _tmpEnrollmentService.GetAllWithData(user.Id, term.Id);
            return Ok(result);
        }

        [HttpGet("genera-matricula-temporal")]
        public async Task<IActionResult> CreateTmpEnrollments()
        {
            var irregularDissaprovedCoursesLimit = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.IRREGULAR_DISAPPROVED_COURSES_LIMIT));
            var academicYearDispersion = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ACADEMIC_YEAR_DISPERSION));
            var summerTryCounts = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.SUMMER_COURSE_COUNTS_TRY));

            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);
            var students = await _context.Students
                .Where(x => x.Status == ConstantHelpers.Student.States.REGULAR
                && !x.TmpEnrollments.Any(y => y.Section.CourseTerm.TermId == term.Id))
                .Select(x => new
                {
                    x.Id,
                    x.CurriculumId,
                    CareerCode = x.Career.Code,
                    x.AcademicProgramId,
                    x.CareerId,
                    x.CurrentAcademicYear,
                    StudentCode = x.User.UserName
                }).ToListAsync();

            var tmpEnrollments = new List<TmpEnrollment>();
            foreach (var student in students)
            {
                if (tmpEnrollments.Count == 1000)
                {
                    break;
                }
                var academicHistories = await _context.AcademicHistories
                    .Where(x => x.StudentId == student.Id && !x.Withdraw)
                    .Select(x => new
                    {
                        x.CourseId,
                        x.Approved,
                        TermNumber = x.Term.Number,
                        TermIsSummer = x.Term.IsSummer,
                        x.Type
                    }).ToListAsync();

                var academicYearCooursesQry = _context.AcademicYearCourses
                    .Where(x => x.CurriculumId == student.CurriculumId)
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
                        HasSections = x.Course.CourseTerms.Any(y => y.TermId == term.Id)
                    }).ToListAsync();

                var approvedCredits = academicYearCourses.Where(x => academicHistories.Any(y => y.CourseId == x.CourseId && y.Approved)).Sum(x => x.Credits);

                var query = academicYearCourses
                    .Where(x => !academicHistories.Any(ah => ah.CourseId == x.CourseId && ah.Approved));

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

                var hashQry = academicHistories.AsQueryable();
                hashQry = hashQry
                        .Where(x => x.Type != ConstantHelpers.AcademicHistory.Types.EXTRAORDINARY_EVALUATION
                        && x.Type != ConstantHelpers.AcademicHistory.Types.REEVALUATION
                        && x.Type != ConstantHelpers.AcademicHistory.Types.DEFERRED);

                if (!summerTryCounts)
                    hashQry = hashQry.Where(x => !x.TermIsSummer);

                var academicHistoriesHash = hashQry.Select(x => x.CourseId).ToList();

                var availableCourses = query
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
                        AcademicProgram = a.AcademicProgramId.HasValue ? a.AcademicProgramName : "--",
                        Curriculum = a.curriculum
                    }).ToList();

                if (term.IsSummer)
                {
                    var coursesToRemove = availableCourses.Where(x => x.AcademicYear >= student.CurrentAcademicYear && x.Time == 1).ToList();
                    foreach (var item in coursesToRemove)
                    {
                        availableCourses.Remove(item);
                    }
                }

                if (availableCourses.Where(x => x.Time > 1).Count() > irregularDissaprovedCoursesLimit)
                {
                    foreach (var item in availableCourses.Where(x => x.Time == 1).ToList())
                    {
                        availableCourses.Remove(item);
                    }
                }

                {
                    if (availableCourses.Any(x => x.Time >= 4))
                    {
                        if (term.IsSummer)
                        {
                            availableCourses.Clear();
                        }
                        else
                        {
                            availableCourses = availableCourses.Where(x => x.Time >= 4).ToList();
                        }
                    }
                }

                availableCourses = availableCourses.Where(x => x.HasSections).ToList();
                availableCourses = availableCourses.OrderBy(x => x.AcademicYear).ToList();

                if (availableCourses.Any())
                {
                    var course = availableCourses.FirstOrDefault();
                    var section = _context.Sections
                        .Where(x => x.CourseTerm.TermId == term.Id && x.CourseTerm.CourseId == course.Id && !x.IsDirectedCourse)
                        .FirstOrDefault();

                    if (section == null)
                        continue;

                    var tmpEnrollment = new TmpEnrollment
                    {
                        SectionId = section.Id,
                        StudentId = student.Id
                    };
                    tmpEnrollments.Add(tmpEnrollment);
                }
            }

            await _context.TmpEnrollments.AddRangeAsync(tmpEnrollments);
            await _context.SaveChangesAsync();

            return Ok($"Se generaron {tmpEnrollments.Count} matrículas temporales");
        }

        [HttpGet("genera-matricula")]
        public async Task<IActionResult> CreateEnrollments()
        {
            var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);

            var student = await _context.Students
                .Where(x => x.TmpEnrollments.Any(y => y.Section.CourseTerm.TermId == term.Id)
                && !x.StudentSections.Any(y => y.Section.CourseTerm.TermId == term.Id))
                .Select(x => new
                {
                    x.Id,
                    x.Status,
                    x.CurriculumId,
                    x.CareerNumber,
                    x.CurrentAcademicYear,
                    x.FirstEnrollmentTermId,
                    x.UserId,
                    x.User.Document,
                    x.User.UserName
                })
                .FirstOrDefaultAsync();

            if (student == null)
                return BadRequest("No hay alumno pendiente de matricula");

            var irregularDissaprovedCoursesLimit = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.IRREGULAR_DISAPPROVED_COURSES_LIMIT));
            var summerTryCounts = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Enrollment.SUMMER_COURSE_COUNTS_TRY));

            var turn = await _enrollmentTurnService.GetByStudentIdAndTerm(student.Id, term.Id);

            if (turn != null && turn.IsConfirmed)
                return BadRequest("Su matrícula ya fue confirmada. No puede ser modificada.");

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
                //var isRepeating = false;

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
                        {
                            //se prioriza la 3ra matricula por sobre otros jalados
                            if (requiredCourses.Any(x => x.Time == 3))
                            {
                                var requiredDisapprovedCourses = requiredCourses.Where(x => x.Time == 3).ToList();
                                if (!requiredDisapprovedCourses.All(rc => tmpStudentSections.Any(tmp => tmp.CourseId == rc.Id))) return BadRequest("Es obligatorio matricularse en los cursos de 3ra matrícula");
                            }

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

                    if (pendingPrerequisites.Count > 0 || optionalPendingPrerequisites)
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
            //await _studentSectionService.InsertSeveral(newStudentSections);
            await _context.StudentSections.AddRangeAsync(newStudentSections);

            if (turn != null)
            {
                turn.IsConfirmed = true;
                turn.ConfirmationDate = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            #region Carga Procedimientos
            var enrollmentPaymentMethod = byte.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Enrollment.ENROLLMENT_PAYMENT_METHOD));
            if (enrollmentPaymentMethod == 2)
            {
                await _paymentService.UpdateStudentEnrollmentPayments(student.Id);
            }
            #endregion

            var studentStatusHash = new HashSet<int>()
                {
                    ConstantHelpers.Student.States.RESERVED,
                    ConstantHelpers.Student.States.SANCTIONED,
                    ConstantHelpers.Student.States.DESERTION,
                    ConstantHelpers.Student.States.NONPRESENTED,
                    ConstantHelpers.Student.States.NOENROLLMENT,
                };

            //if (studentStatusHash.Contains(student.Status))
            //    student.Status = ConstantHelpers.Student.States.IRREGULAR;

            //if (!student.FirstEnrollmentTermId.HasValue)
            //{
            //    student.FirstEnrollmentTermId = term.Id;
            //    student.FirstEnrollmentDate = DateTime.UtcNow;
            //}

            await _context.SaveChangesAsync();
            return Ok($"Matriculado {student.UserName}");
        }

        [HttpGet("registro-notas")]
        public async Task<IActionResult> CreateGrades()
        {
            var sectionId = Guid.Parse("08daba98-a49e-42c4-8fc0-b06e1d47b4fa");

            var userId = _userService.GetUserIdByClaim(User);

            var section = await _context.Sections.Where(x => x.Id == sectionId)
                .Include(x => x.CourseTerm)
                .FirstOrDefaultAsync();

            var evaluations = await _context.Evaluations.Where(x => x.CourseTermId == section.CourseTermId).ToListAsync();
            var studentSections = await _context.StudentSections.Where(x => x.SectionId == section.Id && x.Status != ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).ToListAsync();
            var studentsId = studentSections.Select(x => x.StudentId).ToList();
            var hasMeritOrder = await _context.AcademicSummaries.Where(x => studentsId.Contains(x.StudentId) && x.TermId == section.CourseTerm.TermId).AnyAsync(y => y.MeritOrder > 0);

            var academicHistoriesCount = await _context.AcademicHistories.CountAsync(x => x.SectionId == section.Id && studentsId.Contains(x.StudentId));
            var hasAcademicHistories = academicHistoriesCount >= studentsId.Count();
            var evaluationReport = await _context.EvaluationReports.Where(x => x.SectionId == section.Id).FirstOrDefaultAsync();

            foreach (var studentSection in studentSections)
            {
                foreach (var eva in evaluations)
                {
                    Random random = new Random();
                    var tryParseGrade = random.Next(0, 20);

                    var grade = new Grade
                    {
                        Attended = false,
                        Value = tryParseGrade,
                        EvaluationId = eva.Id,
                        StudentSectionId = studentSection.Id,
                    };

                    await _context.Grades.AddAsync(grade);
                    await _context.SaveChangesAsync();

                    await RecalculateFinalGradeTest(studentSection.Id);
                }
            }

            foreach (var eva in evaluations)
            {
                var gradeRegistration = await _gradeRegistrationService.GetByFilters(section.Id, eva.Id, userId);

                if (gradeRegistration == null)
                {
                    gradeRegistration = new GradeRegistration
                    {
                        Date = DateTime.UtcNow,
                        EvaluationId = eva.Id,
                        SectionId = section.Id,
                        TeacherId = userId,
                        WasLate = false,
                        WasPublished = true
                    };
                    await _gradeRegistrationService.Insert(gradeRegistration);
                }
                else
                {
                    gradeRegistration.Date = DateTime.UtcNow;
                    gradeRegistration.WasPublished = true;
                    gradeRegistration.WasLate = false;
                    await _gradeRegistrationService.Update(gradeRegistration);
                }
            }

            return Ok();
        }

        public async Task RecalculateFinalGradeTest(Guid studentSectionId)
        {
            var evaluationsByUnitConfi = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TeacherManagement.EVALUATIONS_BY_UNIT);
            var evaluationsByUnit = Convert.ToBoolean(evaluationsByUnitConfi);
            var studentSection = await _context.StudentSections.Where(x => x.Id == studentSectionId).FirstOrDefaultAsync();

            if (studentSection.Status == ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN) return;

            var section = await _context.Sections
                  .Where(x => x.Id == studentSection.SectionId)
                  .Select(x => new
                  {
                      x.Id,
                      x.CourseTerm.TermId,
                      x.CourseTerm.CourseId,
                      x.CourseTermId
                  }).FirstOrDefaultAsync();

            var finalGrade = 0M;
            var grades = await _context.Grades
                .Where(x => x.StudentSectionId == studentSection.Id)
                .Select(x => new
                {
                    x.EvaluationId,
                    x.Value,
                    x.Evaluation.Percentage
                })
                .Take(3)
                .ToListAsync();

            if (evaluationsByUnit)
            {
                var courseUnits = await _context.CourseUnits
                    .Where(x => x.CourseSyllabus.TermId == section.TermId && x.CourseSyllabus.CourseId == section.CourseId)
                    .OrderBy(x => x.WeekNumberStart)
                    .Select(x => new
                    {
                        x.AcademicProgressPercentage,
                        Evaluations = x.Evaluations
                            .Select(y => new
                            {
                                y.Id,
                                y.Percentage
                            }).ToList()
                    }).ToListAsync();

                var areEquivalent = courseUnits.All(x => x.AcademicProgressPercentage == 0);
                var unitsPorcentage = courseUnits.Sum(x => x.AcademicProgressPercentage) * 1.0M;

                foreach (var courseUnit in courseUnits)
                {
                    var evaluationCalc = 0M;
                    var evaluationTotalPercentage = courseUnit.Evaluations.Sum(x => x.Percentage) * 1.0M;

                    foreach (var evaluation in courseUnit.Evaluations)
                    {
                        var gradeByEvaluation = grades.Where(x => x.EvaluationId == evaluation.Id).Select(x => x.Value).FirstOrDefault();
                        evaluationCalc += gradeByEvaluation * evaluation.Percentage / evaluationTotalPercentage;
                    }

                    if (areEquivalent) finalGrade += evaluationCalc / courseUnits.Count();
                    else finalGrade += evaluationCalc * courseUnit.AcademicProgressPercentage / unitsPorcentage;
                }
            }
            else
            {
                var totalPercentage = await _context.Evaluations
                    .Where(x => x.CourseTerm.TermId == section.TermId && x.CourseTerm.CourseId == section.CourseId)
                    .SumAsync(x => x.Percentage);

                if (totalPercentage == 0)
                    totalPercentage = 1;

                var gradesSum = grades.Sum(x => x.Value * x.Percentage);
                finalGrade = gradesSum / totalPercentage;
            }

            studentSection.FinalGrade = (int)Math.Round(finalGrade, 0, MidpointRounding.AwayFromZero);

            var substituteExam = await _context.SubstituteExams
                .Where(x => x.Status == ConstantHelpers.SUBSTITUTE_EXAM_STATUS.EVALUATED
                && x.StudentId == studentSection.StudentId && x.CourseTermId == section.CourseTermId)
                .FirstOrDefaultAsync();

            if (substituteExam != null)
                studentSection.FinalGrade = (int)(studentSection.FinalGrade > substituteExam.ExamScore ? studentSection.FinalGrade : substituteExam.ExamScore.Value);

            await _context.SaveChangesAsync();
        }

        [HttpGet("creacion-usuarios-dummy-random")]
        public async Task<IActionResult> CreateUserRandomTest()
        {
            var random = _randomPasswordService.GeneratePassword();
            var userName = $"TEST{random}";
            var dni = "44448888";
            var name = "CHRIZ97";
            var paternalSurname = "CHRIZ97";
            var maternalSurname = "CHRIZ97";

            var userExist = await _context.Users
                .IgnoreQueryFilters()
                .AnyAsync(x => x.UserName == userName);

            if (userExist)
                return BadRequest($"Ya existe el usuario {userName}");

            var email = $"{userName}@prueba.enc.edu.pe";

            var user = new ApplicationUser
            {
                UserName = userName,
                NormalizedUserName = userName.ToUpper(),
                RelationId = "MIDO-TEST",
                Dni = dni,
                BirthDate = DateTime.UtcNow.AddYears(-20),
                Name = name,
                PaternalSurname = paternalSurname,
                MaternalSurname = maternalSurname,
                FullName = $"{paternalSurname} {maternalSurname} {name}",
                Sex = ConstantHelpers.SEX.MALE,
                Type = 97,
                Document = dni,
                Email = email,
                NormalizedEmail = email.ToUpper(),
                IsActive = true,
                IsLockedOut = false,
            };

            user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, "Midori2022");

            var role = await _context.Roles
                .Where(x => x.Name == ConstantHelpers.ROLES.LANGUAGE_STUDENTS)
                .FirstOrDefaultAsync();

            if (role == null)
                return BadRequest();

            var userRole = new ApplicationUserRole
            {
                RoleId = role.Id,
                UserId = user.Id
            };

            await _context.Users.AddAsync(user);
            await _context.UserRoles.AddAsync(userRole);

            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpGet("creacion-usuarios-dummy")]
        public async Task<IActionResult> CreateUserTest()
        {
            Random rnd = new Random();
            var random = rnd.Next(100000, 999999);
            var userName = $"TEST{random}";
            var dni = "44448888";
            var name = "CHRIZ97";
            var paternalSurname = "CHRIZ97";
            var maternalSurname = "CHRIZ97";

            var userExist = await _context.Users
                .IgnoreQueryFilters()
                .AnyAsync(x => x.UserName == userName);

            if (userExist)
                return BadRequest($"Ya existe el usuario {userName}");

            var email = $"{userName}@prueba.enc.edu.pe";

            var user = new ApplicationUser
            {
                UserName = userName,
                NormalizedUserName = userName.ToUpper(),
                RelationId = "MIDO-TEST",
                Dni = dni,
                BirthDate = DateTime.UtcNow.AddYears(-20),
                Name = name,
                PaternalSurname = paternalSurname,
                MaternalSurname = maternalSurname,
                FullName = $"{paternalSurname} {maternalSurname} {name}",
                Sex = ConstantHelpers.SEX.MALE,
                Type = 97,
                Document = dni,
                Email = email,
                NormalizedEmail = email.ToUpper(),
                IsActive = true,
                IsLockedOut = false,
            };

            user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, "Midori2022");

            var role = await _context.Roles
                .Where(x => x.Name == ConstantHelpers.ROLES.LANGUAGE_STUDENTS)
                .FirstOrDefaultAsync();

            if (role == null)
                return BadRequest();

            var userRole = new ApplicationUserRole
            {
                RoleId = role.Id,
                UserId = user.Id
            };

            await _context.Users.AddAsync(user);
            await _context.UserRoles.AddAsync(userRole);

            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
