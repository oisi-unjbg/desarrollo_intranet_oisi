// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.LAURASSIA.Utils;
using AKDEMIC.LAURASSIA.ViewModels.Qualification;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace AKDEMIC.LAURASSIA.Controllers.Web.Course
{
    //[EnableCors("CorsPolicy")]
    [Route("web/qualification")]
    public class QualificationController : BaseController
    {
        private readonly IStudentSectionService _studentSectionService;
        private readonly IDataTablesService _dataTablesService;
        private readonly ITemporalGradeService _temporalGradeService;
        private readonly IGradeService _gradeService;
        private readonly IGradeRegistrationService _gradeRegistrationService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        public QualificationController(
            AkdemicContext context,
            IActionContextAccessor accessor,
            IStudentSectionService studentSectionService,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<SharedResource> sharedLocalizer,
            ITemporalGradeService temporalGradeService,
            IGradeRegistrationService gradeRegistrationService,
            IGradeService gradeService,
            IDataTablesService dataTablesService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _temporalGradeService = temporalGradeService;
            _studentSectionService = studentSectionService;
            _dataTablesService = dataTablesService;
            _storageCredentials = storageCredentials;
            _gradeService = gradeService;
            _gradeRegistrationService = gradeRegistrationService;
        }


        [HttpGet("obtener-evaluaciones-calificar")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_TEACHER_MANAGER_SUPERVISOR)]
        public async Task<IActionResult> GetEvaluations(Guid s, Guid c)
        {
            try
            {
                var result = await _context.VExams.Where(x => x.Content.SectionId == s).Select(x => new
                {
                    EvaluationId = x.Id,
                    x.Title,
                    Unidad = x.Content.CourseUnit.Name,
                    x.Show,
                    ExpireDate = $"{x.DateEnd.ToDefaultTimeZone().Day} {x.DateEnd.ToDefaultTimeZone():MMMM} {x.DateEnd.ToDefaultTimeZone().Year}",
                    dateEnd = $"{x.DateEnd.ToDefaultTimeZone().Day}/{x.DateEnd.ToDefaultTimeZone():MM}/{x.DateEnd.ToDefaultTimeZone().Year} {x.DateEnd.ToDefaultTimeZone().ToString("HH:mm")}",
                    isEnded = false
                }).ToListAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }


        [HttpGet("obtener-tareas-calificar")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_TEACHER_MANAGER_SUPERVISOR)]
        public async Task<IActionResult> GetHomeworks(Guid s, Guid c)
        {
            try
            {
                var now = DateTime.UtcNow;
                var user = await GetCurrentUserAsync();
                var result = await _context.Homeworks
                    .AsNoTracking()
                    .Where(x => x.Content.SectionId == s)
                    .OrderBy(x => x.DateBegin)
                    .Select(x => new
                    {
                        id = x.Id,
                        title = x.Title,
                        content = x.Content,
                        unidad = x.Content.CourseUnit.Name,
                        state = (now > x.DateBegin && now < x.DateEnd) ? "ACT" : "INA",
                        dateBegin = $"{x.DateBegin.ToDefaultTimeZone().Day}/{x.DateBegin.ToDefaultTimeZone():MM}/{x.DateBegin.ToDefaultTimeZone().Year} {x.DateBegin.ToDefaultTimeZone().ToString("HH:mm")}",
                        dateEnd = $"{x.DateEnd.ToDefaultTimeZone().Day}/{x.DateEnd.ToDefaultTimeZone():MM}/{x.DateEnd.ToDefaultTimeZone().Year} {x.DateEnd.ToDefaultTimeZone().ToString("HH:mm")}",
                        isEnded = false
                    }).ToListAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }


        [HttpGet("obtener-foros-calificar")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_TEACHER_MANAGER_SUPERVISOR)]
        public async Task<IActionResult> GetForums(Guid s, Guid c)
        {
            try
            {
                var data = await _context.VForums.Include(x => x.Content.Section).Include(x => x.Content.CourseUnit).Where(x => x.Content.SectionId == s).ToListAsync();

                var result = data.Select(x => new
                {
                    ForumId = x.Id,
                    x.Name,
                    UnidadName = x.Content.CourseUnit.Name,
                    SectionId = x.Content.SectionId,
                    x.Show,
                    Answers =
                    _context.VForumChildren.Where(y => y.VForumId == x.Id) != null
                        ? _context.VForumChildren.Count(y => y.VForumId == x.Id).ToString()
                        : "0",
                    DateEnd = x.DateEnd.ToDefaultTimeZone(),
                    DateBegin = x.DateBegin.ToDefaultTimeZone(),
                    DateStartView = $"{AKDEMIC.LAURASSIA.Helpers.ConvertHelpers.ToShortDateString(x.DateBegin.ToDefaultTimeZone())} {string.Format("{0:t}", x.DateBegin.ToDefaultTimeZone())}",
                    DateEndView = $"{AKDEMIC.LAURASSIA.Helpers.ConvertHelpers.ToShortDateString(x.DateEnd.ToDefaultTimeZone())} {string.Format("{0:t}", x.DateEnd.ToDefaultTimeZone())}",
                    isEnded = false
                });
                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        //vista de publicacion notas a intranet
        [HttpGet("publish-grade")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> PublishGrade(Guid s)
        {
            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
            return View();
        }

        [HttpGet("publish-grade-configuration")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> PublishGradeConfiguration(Guid e)
        {
            var evaluation = await _context.Evaluations.Where(x => x.Id == e).FirstOrDefaultAsync();
            var viewModel = new PublishGradeViewModel
            {
                Title = evaluation.Name,
                Percentaje = evaluation.Percentage
            };

            return View(viewModel);
        }

        [HttpPost("previsualization")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> Previsualization(List<PrevisualizationDataViewModel> data, Guid s)
        {
            try
            {
                var listDataViewPrevisualization = new List<DataViewPrevisualization>();
                var studentSections = await _context.StudentSections.Include(x => x.Student.User).Where(x => x.SectionId == s && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).ToListAsync();
                //1 = evaluaciones
                //2 = foros
                //3 = participaciones
                //4 = tareas
                var e_data = data.Where(x => x.Type == 1).Select(x => new
                {
                    x.ActivityId,
                    x.Percent
                }).ToList();

                var f_data = data.Where(x => x.Type == 2).Select(x => new
                {
                    x.ActivityId,
                    x.Percent,

                }).ToList();

                var oc_data = data.Where(x => x.Type == 3).Select(x => new
                {
                    x.ActivityId,
                    x.Percent,

                }).ToList();

                var t_data = data.Where(x => x.Type == 4).Select(x => new
                {
                    x.ActivityId,
                    x.Percent
                }).ToList();

                var _examResolutions = await _context.ExamResolutions.Where(x => x.State != "DE").Select(x => new
                {
                    vexamId = x.ExamStudent.VExamId,
                    unitId = x.ExamStudent.VExam.Content.CourseUnitId,
                    score = (decimal?)x.PointsBase20,
                    userId = x.ExamStudent.StudentId,
                    examId = x.ExamStudent.VExamId
                }).ToListAsync();

                var _homeworkStudents = await _context.HomeworkStudents.AsNoTracking().Select(x => new
                {
                    unitId = x.Homework.Content.CourseUnit,
                    score = x.Score,
                    userId = x.StudentId,
                    homeworkId = x.HomeworkId
                }).ToListAsync();

                var _forumChildren = await _context.VForumChildren.AsNoTracking().Select(x => new
                {
                    unitId = x.VForum.Content.CourseUnitId,
                    score = x.Score,
                    userId = x.StudentId,
                    forumId = x.VForumId,
                    rated = x.Rated,

                }).ToListAsync();

                var _otherCalifications = await _context.OtherQualificationStudents.Include(x => x.StudentSection.Student.User).AsNoTracking().Select(x => new
                {
                    x.Id,
                    x.StudentSectionId,
                    x.StudentSection.Student.UserId,
                    x.OtherQualificationId,
                    x.Score

                }).ToListAsync();

                //otras-calificaciones
                if (oc_data.Count > 0)
                {
                    for (var i = 0; i < oc_data.Count; i++)
                    {
                        foreach (var ss in studentSections)
                        {
                            decimal? score = _otherCalifications.Where(x => x.UserId == ss.Student.UserId && x.OtherQualificationId == oc_data[i].ActivityId).OrderByDescending(x => x.Score).Select(x => x.Score).FirstOrDefault();
                            if (listDataViewPrevisualization.Any(x => x.UserId == ss.Student.UserId))
                            {
                                var currentScore = listDataViewPrevisualization.Where(x => x.UserId == ss.Student.UserId).FirstOrDefault();
                                var scoreCalculated = score.HasValue ? Math.Round(score.Value * (oc_data[i].Percent / 100), 2) : 0;
                                currentScore.Score += scoreCalculated;
                                currentScore.AcumulativeScore += score.HasValue ? $"({score.Value}*{oc_data[i].Percent}%) +" : $"(0 *{oc_data[i].Percent}%) +";
                            }
                            else
                            {
                                listDataViewPrevisualization.Add(new DataViewPrevisualization
                                {
                                    StudentSectionId = ss.Id,
                                    UserId = ss.Student.UserId,
                                    FullName = ss.Student.User.FullName,
                                    Score = score.HasValue ? Math.Round(score.Value * (oc_data[i].Percent / 100), 2) : 0,
                                    AcumulativeScore = score.HasValue ? $"({score.Value}*{oc_data[i].Percent}%) +" : $"(0 *{oc_data[i].Percent}%) +"

                                });
                            }
                        }
                    }

                }

                //foros
                if (f_data.Count > 0)
                {
                    var forums = await _context.VForums.AsNoTracking().Where(x => f_data.Select(s => s.ActivityId).ToList().Contains(x.Id)).ToListAsync();
                    //foros
                    for (var i = 0; i < forums.Count; i++)
                    {
                        foreach (var ss in studentSections)
                        {
                            if (forums[i].QualificationMode)
                            {
                                decimal? score = _forumChildren.Where(x => x.userId == ss.Student.UserId && x.forumId == forums[i].Id).OrderByDescending(x => x.score).Select(x => x.score).FirstOrDefault();
                                if (listDataViewPrevisualization.Any(x => x.UserId == ss.Student.UserId))
                                {
                                    var currentScore = listDataViewPrevisualization.Where(x => x.UserId == ss.Student.UserId).FirstOrDefault();
                                    var scoreCalculated = score.HasValue ? Math.Round(score.Value * (f_data.Where(z => z.ActivityId == forums[i].Id).Select(o => o.Percent).FirstOrDefault() / 100), 2) : 0;
                                    currentScore.Score += scoreCalculated;
                                    currentScore.AcumulativeScore += score.HasValue ? $"({score.Value}*{f_data.Where(z => z.ActivityId == forums[i].Id).Select(o => o.Percent).FirstOrDefault()}%) +" : $"(0 *{f_data.Where(z => z.ActivityId == forums[i].Id).Select(o => o.Percent).FirstOrDefault()}%) +";
                                }
                                else
                                {
                                    listDataViewPrevisualization.Add(new DataViewPrevisualization
                                    {
                                        StudentSectionId = ss.Id,
                                        UserId = ss.Student.UserId,
                                        FullName = ss.Student.User.FullName,
                                        Score = score.HasValue ? Math.Round(score.Value * (f_data.Where(z => z.ActivityId == forums[i].Id).Select(o => o.Percent).FirstOrDefault() / 100), 2) : 0,
                                        AcumulativeScore = score.HasValue ? $"({score.Value}*{f_data.Where(z => z.ActivityId == forums[i].Id).Select(o => o.Percent).FirstOrDefault()}%) +" : $"(0 *{f_data.Where(z => z.ActivityId == forums[i].Id).Select(o => o.Percent).FirstOrDefault()}%) +"

                                    });
                                }

                            }
                            else
                            {
                                var filter = _forumChildren.Where(x => x.userId == ss.Student.UserId && x.forumId == forums[i].Id && x.rated).ToList();
                                var score = filter.Count == 0 ? (decimal?)null : filter.Sum(x => x.score) / filter.Count();
                                if (listDataViewPrevisualization.Any(x => x.UserId == ss.Student.UserId))
                                {
                                    var currentScore = listDataViewPrevisualization.Where(x => x.UserId == ss.Student.UserId).FirstOrDefault();
                                    var scoreCalculated = score.HasValue ? Math.Round(score.Value * (f_data.Where(z => z.ActivityId == forums[i].Id).Select(o => o.Percent).FirstOrDefault() / 100), 2) : 0;
                                    currentScore.Score += scoreCalculated;
                                    currentScore.AcumulativeScore += score.HasValue ? $"({score.Value}*{f_data.Where(z => z.ActivityId == forums[i].Id).Select(o => o.Percent).FirstOrDefault()}%) +" : $"(0 *{f_data.Where(z => z.ActivityId == forums[i].Id).Select(o => o.Percent).FirstOrDefault()}%) +";
                                }
                                else
                                {
                                    listDataViewPrevisualization.Add(new DataViewPrevisualization
                                    {
                                        UserId = ss.Student.UserId,
                                        StudentSectionId = ss.Id,
                                        FullName = ss.Student.User.FullName,
                                        Score = score.HasValue ? Math.Round(score.Value * (f_data.Where(z => z.ActivityId == forums[i].Id).Select(o => o.Percent).FirstOrDefault() / 100), 2) : 0,
                                        AcumulativeScore = score.HasValue ? $"({score.Value}*{f_data.Where(z => z.ActivityId == forums[i].Id).Select(o => o.Percent).FirstOrDefault()}%) +" : $"(0 *{f_data.Where(z => z.ActivityId == forums[i].Id).Select(o => o.Percent).FirstOrDefault()}%) +"
                                    });
                                }

                            }
                        }
                    }

                }


                //evaluacion

                for (var i = 0; i < e_data.Count; i++)
                {
                    foreach (var ss in studentSections)
                    {
                        var score = _examResolutions.Where(x => x.userId == ss.Student.UserId && x.examId == e_data[i].ActivityId).OrderByDescending(x => x.score).Select(x => x.score).FirstOrDefault();
                        if (listDataViewPrevisualization.Any(x => x.UserId == ss.Student.UserId))
                        {
                            var currentScore = listDataViewPrevisualization.Where(x => x.UserId == ss.Student.UserId).FirstOrDefault();
                            var scoreCalculated = score.HasValue ? Math.Round(score.Value * (e_data[i].Percent / 100), 2) : 0;
                            currentScore.Score += scoreCalculated;
                            currentScore.AcumulativeScore += score.HasValue ? $"({score.Value}*{e_data[i].Percent}%) +" : $"(0 *{e_data[i].Percent}%) +";
                        }
                        else
                        {
                            listDataViewPrevisualization.Add(new DataViewPrevisualization
                            {
                                StudentSectionId = ss.Id,
                                UserId = ss.Student.UserId,
                                FullName = ss.Student.User.FullName,
                                Score = score.HasValue ? Math.Round(score.Value * (e_data[i].Percent / 100), 2) : 0,
                                AcumulativeScore = score.HasValue ? $"({score.Value}*{e_data[i].Percent}%) +" : $"(0 *{e_data[i].Percent}%) +"
                            });
                        }

                    }
                }


                //tareas
                for (var i = 0; i < t_data.Count; i++)
                {
                    foreach (var ss in studentSections)
                    {
                        var score = _homeworkStudents.Where(x => x.userId == ss.Student.UserId && x.homeworkId == t_data[i].ActivityId).OrderByDescending(x => x.score).Select(x => x.score).FirstOrDefault();
                        if (listDataViewPrevisualization.Any(x => x.UserId == ss.Student.UserId))
                        {
                            var currentScore = listDataViewPrevisualization.Where(x => x.UserId == ss.Student.UserId).FirstOrDefault();
                            var scoreCalculated = score.HasValue ? Math.Round(score.Value * (t_data[i].Percent / 100), 2) : 0;
                            currentScore.Score += scoreCalculated;
                            currentScore.AcumulativeScore += score.HasValue ? $"({score.Value}*{t_data[i].Percent}%) +" : $"(0 *{t_data[i].Percent}%) +";
                        }
                        else
                        {
                            listDataViewPrevisualization.Add(new DataViewPrevisualization
                            {
                                StudentSectionId = ss.Id,
                                UserId = ss.Student.UserId,
                                FullName = ss.Student.User.FullName,
                                Score = score.HasValue ? Math.Round(score.Value * (t_data[i].Percent / 100), 2) : 0,
                                AcumulativeScore = score.HasValue ? $"({score.Value}*{t_data[i].Percent}%) +" : $"(0 *{t_data[i].Percent}%) +"
                            });
                        }
                    }
                }
                foreach (var item in listDataViewPrevisualization)
                {
                    item.AcumulativeScore = item.AcumulativeScore.Remove(item.AcumulativeScore.Length - 1);
                }
                return Ok(listDataViewPrevisualization);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpPost("publish-grades")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> PublishGrades(List<PublishGradeDataViewModel> data, Guid s, Guid EvaluationId)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                if (!(await _context.TeacherSections.AnyAsync(x => x.SectionId == s && x.TeacherId == user.Id)))
                {
                    return BadRequest("No tiene acceso a la información de esta sección.");
                }

                var _evaluation = await _context.Evaluations.Where(x => x.Id == EvaluationId).FirstOrDefaultAsync();

                var currentTemporalGrades = await _temporalGradeService.GetAllByFilters(s, EvaluationId);
                var newTemporalGrades = new List<TemporalGrade>();

                var sectionGrades = await _gradeService.GetGradesBySectionId(s);

                foreach (var item in data)
                {
                    var studentSection = await _context.StudentSections.Where(x => x.Id == item.StudentSectionId && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).FirstOrDefaultAsync();

                    if (sectionGrades.Any(x => x.EvaluationId == EvaluationId && x.StudentSectionId == studentSection.Id))
                        continue;

                    var grade = currentTemporalGrades.FirstOrDefault(x => x.StudentSectionId == studentSection.Id);

                    if (grade != null)
                    {
                        grade.Attended = true;
                        grade.Value = item.Score;
                        grade.CreatorIP = "";
                    }
                    else
                    {
                        grade = new TemporalGrade
                        {
                            Evaluation = _evaluation,
                            StudentSectionId = studentSection.Id,
                            Attended = true,
                            Value = item.Score,
                            CreatorIP = ""
                        };

                        newTemporalGrades.Add(grade);
                    }
                }

                await _temporalGradeService.InsertRange(newTemporalGrades);

                var gradeRegistration = await _gradeRegistrationService.GetByFilters(s, EvaluationId, user.Id);
                if (gradeRegistration == null)
                {
                    gradeRegistration = new GradeRegistration
                    {
                        Date = DateTime.UtcNow,
                        EvaluationId = EvaluationId,
                        SectionId = s,
                        TeacherId = user.Id
                    };
                    await _gradeRegistrationService.Insert(gradeRegistration);
                }
                else
                {
                    gradeRegistration.Date = DateTime.UtcNow;
                    await _gradeRegistrationService.Update(gradeRegistration);
                }
                return Ok();
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> Index(Guid s)
        {
            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            if (User.IsInRole(Helpers.ConstantHelpers.ROLE_TEACHER) || User.IsInRole(Helpers.ConstantHelpers.ROLE_MANAGER) || User.IsInRole(Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA))
            {
                return RedirectToAction(nameof(IndexProfessor), "Qualification", new { s });
            }

            if (User.IsInRole(Helpers.ConstantHelpers.ROLE_STUDENT))
            {
                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                return View();
            }

            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        [HttpGet("list")]
        public async Task<IActionResult> ListQualification(Guid s)
        {
            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
            return View();
        }

        [HttpGet("teacher")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_TEACHER + "," + Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> IndexProfessor(Guid s)
        {
            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            return View(user);
        }

        [HttpGet("GetDataQuali")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> GetDataQuali(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                var exams = _context.VExams.Where(x => x.Content.SectionId == s).Select(x => new
                {
                    ExamId = x.Id,
                    NombreExam = x.Title,
                    Unit = x.Content.CourseUnit.Name,
                    DateEnd = x.DateEnd.ToDefaultTimeZone(),
                    ExamStudent = _context.ExamResolutions
                                    .Where(y => y.ExamStudent.VExamId == x.Id && y.ExamStudent.StudentId == user.Id && y.State != "DE")
                                    .OrderByDescending(y => y.PointsBase20)
                                    .FirstOrDefault()
                }).ToList();
                var _exams = exams.Select(x => new
                {
                    x.ExamId,
                    x.NombreExam,
                    x.Unit,
                    Clicked = false,
                    Score = x.DateEnd > DateTime.UtcNow.ToDefaultTimeZone() ? _sharedLocalizer["InProcess"].Value : x.ExamStudent != null ? x.ExamStudent.PointsBase20.ToString("0.00") : "-"
                }).ToList();
                return Ok(_exams);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(null);
            }
        }

        [HttpGet("ListForumQualification")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_TEACHER + "," + Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> ListForumQualification(Guid f, Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var forum = await _context.VForums.FirstOrDefaultAsync(x => x.Id == f);
                if (forum == null)
                {
                    return BadRequest();
                }

                var forumchildren = await _context.VForumChildren.Where(x => x.VForumId == f).Select(x => new { x.StudentId, x.Rated, x.Score }).ToListAsync();

                var data = await _context.StudentSections.Where(x => x.SectionId == s && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Select(x => new
                {
                    userId = x.Student.UserId,
                    fullname = x.Student.User.FullName,
                    code = x.Student.User.UserName
                }).ToListAsync();

                var result = data.Select(x => new
                {
                    x.userId,
                    fullname = x.fullname,
                    Code = x.code,
                    Qualification = (forumchildren.FirstOrDefault(y => y.StudentId == x.userId) == null) ? 0 :
                    forum.QualificationMode == true
                    ? forumchildren.Where(y => y.StudentId == x.userId).OrderByDescending(y => y.Rated).ThenByDescending(y => y.Score).First().Score
                    : forumchildren.Where(y => y.StudentId == x.userId && y.Rated).Count() == 0 ? 0 : forumchildren.Where(y => y.StudentId == x.userId && y.Rated).Sum(y => y.Score) / forumchildren.Where(y => y.StudentId == x.userId && y.Rated).Count(),
                    State = (forumchildren.FirstOrDefault(y => y.StudentId == x.userId) == null) ? _sharedLocalizer["NotTaken"].Value : (forumchildren.FirstOrDefault(y => y.StudentId == x.userId && y.Rated) == null) ? _sharedLocalizer["NotRated"].Value : _sharedLocalizer["Rated"].Value,
                }).OrderBy(x => x.fullname).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("ListHomeworkQualification")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> ListBySection(Guid s)
        {
            try
            {
                var now = DateTime.UtcNow;
                var user = await GetCurrentUserAsync();
                if (User.IsInRole(Helpers.ConstantHelpers.ROLE_STUDENT))
                {
                    var data = await _context.Homeworks.AsNoTracking().Where(x => x.Content.SectionId == s)
                        .OrderBy(x => x.Content.CourseUnit.Number)
                        .ThenBy(x => x.DateBegin)
                        .Select(x => new
                        {
                            id = x.Id,
                            title = x.Title,
                            content = x.Content,
                            attempts = x.Attempts,
                            unit = x.Content.CourseUnit.Name,
                            score = 0,
                            state = (now > x.DateBegin && now < x.DateEnd) ? "ACT" : "INA",
                            dateBegin = x.DateBegin.ToDefaultTimeZone().ToString("dd/MM/yyyy"),
                            dateEnd = x.DateEnd.ToDefaultTimeZone().ToString("dd/MM/yyyy"),
                            homeworkstds = _context.HomeworkStudents
                        .Where(y => y.HomeworkId == x.Id && y.StudentId == user.Id)
                        .OrderBy(y => y.Date)
                        .Select(y => new
                        {
                            id = y.Id,
                            score = y.Score,
                            feedback = y.Feedback,
                            homeworkFeedbackFile = y.HomeworkStudentFeedbackFiles.Select(x => (Guid?)x.Id).FirstOrDefault(),
                            y.Date,
                            rubric = string.Join("", _context.RubricItemStudents
                                        .Where(z => z.HomeworkStudentId == y.Id).AsQueryable()
                                    .Select(z => $"{z.RubricItem.Description}: {z.Score.ToString("0.00")}/{z.RubricItem.Score.ToString("0.00")}</br>")
                                    .ToList()),
                        }).ToList()
                        }).ToListAsync();
                    return Ok(data);
                }
                var result = await _context.Homeworks.AsNoTracking()
                    .Where(x => x.Content.SectionId == s)
                    .OrderByDescending(x => x.DateEnd)
                    .Select(x => new
                    {
                        id = x.Id,
                        title = x.Title,
                        content = x.Content,
                        unit = x.Content.CourseUnit.Name,
                        state = (now > x.DateBegin && now < x.DateEnd) ? "ACT" : "INA",
                        enable = true,
                        dateBegin = $"{x.DateBegin.ToDefaultTimeZone().Day}/{x.DateBegin.ToDefaultTimeZone():MM}/{x.DateBegin.ToDefaultTimeZone().Year}",
                        dateEnd = $"{x.DateEnd.ToDefaultTimeZone().Day}/{x.DateEnd.ToDefaultTimeZone():MM}/{x.DateEnd.ToDefaultTimeZone().Year} {x.DateEnd.ToString("HH:mm")}",
                    }).ToListAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("liststudentsqualifications")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_TEACHER + "," + Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> ListStudentsQualifications(Guid e, Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var exam = await _context.VExams.Include(x => x.RecoveryExamStudents).ThenInclude(x => x.Student).FirstOrDefaultAsync(x => x.Id == e);
                if (exam == null)
                {
                    return BadRequest();
                }

                var examstudents = await _context.VExamStudents.Include(x => x.ExamResolutions).Where(x => x.VExamId == e).Select(x => new
                {
                    state = x.State,
                    studentId = x.StudentId,
                    resolutions = x.ExamResolutions.Select(y => new
                    {
                        state = y.State,
                        points = y.PointsBase20
                    }).ToList()
                }).ToListAsync();
                if (!User.IsInRole(Helpers.ConstantHelpers.ROLE_MANAGER) && !User.IsInRole(Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA))
                {
                    examstudents = examstudents/*.Where(x => x.state != "NR")*/.Select(x => new
                    {
                        x.state,
                        x.studentId,
                        resolutions = x.resolutions.Where(x => x.state != "DE").ToList()
                    }).ToList();
                }
                var studentSections = await _context.StudentSections.Where(x => x.SectionId == s && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).OrderBy(x => x.Student.User.FullName).Select(x => new
                {
                    userId = x.Student.UserId,
                    fullname = x.Student.User.FullName,
                    code = x.Student.User.UserName,
                }).ToListAsync();

                var result = studentSections.Select(x => new
                {
                    x.userId,
                    x.fullname,
                    x.code,
                    ExamId = e,
                    Qualification =
                        examstudents?.FirstOrDefault(y => y.studentId == x.userId) != null && examstudents?.FirstOrDefault(y => y.studentId == x.userId)?.resolutions != null ?
                        examstudents?.FirstOrDefault(y => y.studentId == x.userId)?.resolutions?.Where(t => t.state != "DE").Count() > 0 ?
                        examstudents?.FirstOrDefault(y => y.studentId == x.userId)?.resolutions?.Where(t => t.state != "DE")?.Max(t => t.points).ToString("0.00")
                        : 0.ToString("0.00")
                        : 0.ToString("0.00"),
                    State =
                        examstudents?.FirstOrDefault(y => y.studentId == x.userId)?.resolutions?.Where(z => z.state == "DE").FirstOrDefault() != null ? "Eliminado" :
                        examstudents?.FirstOrDefault(y => y.studentId == x.userId)?.state == "RA" ? _sharedLocalizer["Rated"].Value :
                        examstudents?.FirstOrDefault(y => y.studentId == x.userId)?.resolutions?.Where(z => z.state == "PC").FirstOrDefault() != null ? _sharedLocalizer["NotRated"].Value :
                        examstudents?.FirstOrDefault(y => y.studentId == x.userId)?.state == "NR" ? "No enviado" :
                        _sharedLocalizer["NotTaken"].Value,
                    Clicked = false,
                    Type = 1
                }).OrderBy(x => x.fullname).ToList();

                if (exam.IsRecovery)
                {
                    result = result.Where(x => exam.RecoveryExamStudents.Any(y => y.Student.UserId == x.userId)).ToList();
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return new JsonResult(null);
            }
        }

        [HttpGet("GetExamsStudent")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_TEACHER_MANAGER_SUPERVISOR)]
        public async Task<IActionResult> GetExamsStudent(Guid e, string st)
        {
            try
            {
                var exam = await _context.VExams.FirstOrDefaultAsync(x => x.Id == e);
                if (exam == null)
                {
                    return BadRequest();
                }

                var preguntas = await _context.VQuestions.Where(x => x.VExamId == e).ToListAsync();

                var query = _context.ExamResolutions
                    .Where(x => x.ExamStudent.StudentId == st && x.ExamStudent.VExamId == e)
                    .Include(x => x.ExamStudent.VExam)
                    .Include(x => x.Details)
                    .OrderBy(x => x.ReceivedDate).AsQueryable();

                if (!User.IsInRole(Helpers.ConstantHelpers.ROLE_MANAGER) && !User.IsInRole(Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA))
                {
                    query = query.Where(x => x.State != "DE");
                }

                var examserver = await query.ToListAsync();

                var exams = examserver
                    .Select(x => new
                    {
                        Date = x.StartDate.ToDefaultTimeZone().ToString("yyyy/MM/dd HH:mm:ss"),
                        State = x.State == "PC" ? "Por calificar" :
                                x.State == "NR" ? _sharedLocalizer["NotRated"].Value :
                                x.State == "DE" ? _sharedLocalizer["Eliminado"].Value :
                                                  _sharedLocalizer["Rated"].Value,
                        Duration = x.Duration.ToString(@"hh\:mm\:ss"),
                        Score = x.PointsBase20.ToString("0.00"),
                        ExamId = x.ExamStudentId,
                        ExamResolutionId = x.Id,
                        StudentId = x.ExamStudent.StudentId,
                        HasProductQuestions = x.Details.Any(y => y.Type == "EN" && !y.IsQualified) || (preguntas.Any(u => u.Type == "EN") && (x.State == "NR" || x.State == "PC")),
                        canCorrect = x.Details.Any(y => y.Type == "EN" && y.IsQualified) && DateTime.UtcNow <= x.ExamStudent.VExam.DateEnd.AddDays(15)
                    }).ToList();
                return Ok(exams);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("ListQuestion")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_TEACHER + "," + Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> ListQuestion(Guid r)
        {
            try
            {
                var student = await _context.ExamResolutions.Where(x => x.Id == r).Select(x => new
                {
                    code = x.ExamStudent.Student.UserName,
                    name = x.ExamStudent.Student.FullName
                }).FirstOrDefaultAsync();

                var questions = await _context.VExamDetails.Where(x => x.ExamResolutionId == r && x.VQuestion.Type == "EN").Select(x => new
                {
                    date = x.VQuestion.CreatedAt,
                    id = x.Id,
                    fileVal = "",
                    answerOpenQlf = "0.00",
                    text = x.Text,
                    //fileUrl = string.IsNullOrEmpty(x.FileUrl) ? "" : $"/archivos/{x.FileUrl}",
                    score = x.PointsObtained.ToString("0.00"), // "0.00",
                    SustentFileUrl = string.IsNullOrEmpty(x.SustentFileUrl) ? "" : $"/archivos/{x.SustentFileUrl}",
                    question = new
                    {
                        id = x.VQuestionId,
                        value = x.VQuestion.Value,
                        elements = x.Elements.Select(z => new
                        {
                            z.Index,
                            Option = x.Type == "EN" ? $"/archivos/{z.Option}" : z.Option,
                        }).OrderBy(y => y.Index).ToList(),
                        description = x.VQuestion.Description,
                        rubricType = x.VQuestion.RubricType,
                        rubrics = x.VQuestion.QuestionRubrics.Select(y => new
                        {
                            id = y.Id,
                            score = y.Score,
                            deleted = false,
                            description = y.Description,
                            detailId = y.QuestionRubricStudents.Where(z => z.VExamDetailId == x.Id).Select(z => z.QuestionRubricDetailId).FirstOrDefault(),
                            qualification = y.QuestionRubricStudents.Where(z => z.VExamDetailId == x.Id).Select(z => z.Score).FirstOrDefault(),
                            details = y.QuestionRubricDetails.OrderBy(z => z.Score).Select(z => new
                            {
                                id = z.Id,
                                score = z.Score,
                                deleted = false,
                                description = z.Description,
                                rubricItemId = z.QuestionRubricId
                            }).ToList()
                        }).ToList(),
                    }
                }).OrderBy(x => x.date).ToListAsync();

                return Ok(new { questions, student });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return new JsonResult(null);
            }
        }

        [HttpGet("RateExam")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_TEACHER + "," + Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public IActionResult RateExam() => View();

        [HttpPost("RateExam")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> RateExam(QuestionScore question, Guid sectionId, Guid r)
        {
            var examResolution = _context.ExamResolutions.Include(x => x.ExamStudent).FirstOrDefault(x => x.Id == r);
            try
            {
                var questionStates = await _context.VExamDetails.Include(x => x.QualificationLogs).Where(x => x.ExamResolutionId == examResolution.Id).ToListAsync();

                var url = Url.Action("ListQualification", "Qualification", new { e = examResolution.ExamStudent.VExamId, s = sectionId }, protocol: Request.Scheme);

                if (examResolution.State != "PC" && examResolution.State != "RF" && examResolution.State != "NR")
                {
                    return Json(new
                    {
                        ItsOk = false,
                        Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                        Message = _sharedLocalizer["EvaluationNotValidRateError"].Value,
                        Url = url
                    });
                }
                var sum = 0M;
                var tot = 0M;
                var index = 0;
                decimal preScore = 0;

                var objQuestionState = questionStates.OrderByDescending(x => x.UpdatedAt).FirstOrDefault(x => x.VQuestionId == question.QuestionId);

                var objQuestion = _context.VQuestions.FirstOrDefault(x => x.Id == question.QuestionId);
                var fb = "";
                if (question.AnswerOpenQlf > objQuestion.Value)
                {
                    question.AnswerOpenQlf = objQuestion.Value;
                }
                if (question.AnswerOpenQlf == objQuestion.Value)
                {
                    fb = objQuestion.FeedbackHigh;
                }
                else if (question.AnswerOpenQlf == 0)
                {
                    fb = objQuestion.FeedbackLow;
                }
                else
                {
                    fb = objQuestion.FeedbackMedium;
                }
                if (objQuestionState == null)
                {
                    objQuestionState = new VExamDetail();
                }

                preScore += objQuestionState.PointsObtained;

                objQuestionState.FileUrl = question.Feedback;
                objQuestionState.FeedbackObtained = fb;
                objQuestionState.PointsObtained = question.AnswerOpenQlf.Value;
                objQuestionState.MaxPoints = objQuestion.Value;
                foreach (var questionstate in questionStates)
                {
                    questionstate.IsQualified = true;
                    _context.VExamDetails.Update(questionstate);
                }
                objQuestionState.IsQualified = true;
                sum += question.AnswerOpenQlf.Value;
                tot += objQuestion.Value;
                //
                if (Request.Form.Files != null)
                    if (Request.Form.Files.Count > 0)
                    {
                        foreach (var file in Request.Form.Files)
                        {
                            var extension = Path.GetExtension(file.FileName);
                            var storage = new CloudStorageService(_storageCredentials);
                            objQuestionState.SustentFileUrl = await storage.UploadFile(file.OpenReadStream(), AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.CONTENT_EVALUATIONS, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);
                        }
                    }

                if (objQuestionState.Id == Guid.Empty)
                {
                    objQuestionState.ExamResolutionId = examResolution.Id;
                    objQuestionState.VQuestionId = question.QuestionId;
                    objQuestionState.StudentId = examResolution.ExamStudent.StudentId;
                    objQuestionState.VExamId = examResolution.ExamStudent.VExamId;
                    await _context.VExamDetails.AddAsync(objQuestionState);
                }
                else
                {
                    _context.VExamDetails.Update(objQuestionState);
                }
                index++;

                var log = new QualificationLog()
                {
                    UserId = (await GetCurrentUserAsync()).Id,
                    DateTime = DateTime.UtcNow,
                    VExamDetailId = objQuestionState.Id,
                    Value = objQuestionState.PointsObtained
                };

                await _context.QualificationLogs.AddAsync(log);

                var rubricStudents = await _context.QuestionRubricStudents.Where(x => x.VExamDetailId == objQuestionState.Id).ToListAsync();
                _context.QuestionRubricStudents.RemoveRange(rubricStudents);

                for (var i = 0; i < question.Rubrics.Count; i++)
                {
                    await _context.QuestionRubricStudents.AddAsync(new QuestionRubricStudent()
                    {
                        Score = question.Rubrics[i].Score,
                        VExamDetailId = question.Rubrics[i].VExamDetailId,
                        QuestionRubricDetailId = question.Rubrics[i].QuestionRubricDetailId,
                        QuestionRubricId = question.Rubrics[i].QuestionRubricId
                    });
                }

                decimal parameter = 20;
                var preguntas = await _context.VExamDetails.Include(x => x.VQuestion).Where(x => x.ExamResolutionId == examResolution.Id).Select(x => new
                {
                    value = x.VQuestion.Value,
                    id = x.VQuestionId
                }).Distinct().ToListAsync();


                if (examResolution.State == "PC" || examResolution.State == "NR")
                {
                    examResolution.Points = examResolution.Points + sum;
                    examResolution.PointsBase20 = examResolution.Points / preguntas.Sum(x => x.value) * parameter;
                }
                else
                {
                    examResolution.Points = examResolution.Points - preScore + sum;
                    examResolution.PointsBase20 = examResolution.Points / preguntas.Sum(x => x.value) * parameter;
                }

                examResolution.ExamStudent.State = "RA";
                examResolution.State = "RF";
                _context.VExamStudents.Update(examResolution.ExamStudent);
                _context.ExamResolutions.Update(examResolution);
                await _context.SaveChangesAsync();
                return Json(new
                {
                    ItsOk = true,
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Message = _sharedLocalizer["SupportTextSuccesMessageAlert"].Value,
                    Url = url
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                var url2 = Url.Action("RateExam", "Qualification", new { e = examResolution.ExamStudent.VExamId, r = r, s = sectionId });
                return Json(new
                {
                    ItsOk = false,
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Message = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Url = url2
                });
            }
        }

        [HttpPost("RestoreProductScores")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> ChangeStateToCorrect(Guid r)
        {
            try
            {
                var examResolution = await _context.ExamResolutions
                    .Include(x => x.ExamStudent)
                    .Include(x => x.Details)
                    .FirstOrDefaultAsync(x => x.Id == r);

                var questions = await _context.VQuestions.Where(x => x.VExamId == examResolution.ExamStudent.VExamId && x.Type == "EN").ToListAsync();


                var sum = 0M;
                foreach (var item in questions)
                {
                    var objQuestionDetail = examResolution.Details.OrderByDescending(x => x.UpdatedAt).FirstOrDefault(x => x.VQuestionId == item.Id);
                    var objQuestion = _context.VQuestions.FirstOrDefault(x => x.Id == item.Id);

                    if (objQuestionDetail == null)
                    {
                        objQuestionDetail = new VExamDetail();
                    }
                    sum += objQuestionDetail.PointsObtained;
                    objQuestionDetail.FeedbackObtained = "";
                    objQuestionDetail.PointsObtained = 0M;
                    objQuestionDetail.MaxPoints = objQuestion.Value;
                    foreach (var questionstate in examResolution.Details)
                    {
                        questionstate.IsQualified = false;
                        _context.VExamDetails.Update(questionstate);
                    }
                    objQuestionDetail.IsQualified = false;

                    if (objQuestionDetail.Id == Guid.Empty)
                    {
                        objQuestionDetail.ExamResolutionId = examResolution.Id;
                        objQuestionDetail.VQuestionId = item.Id;
                        objQuestionDetail.StudentId = examResolution.ExamStudent.StudentId;
                        objQuestionDetail.VExamId = examResolution.ExamStudent.VExamId;
                        await _context.VExamDetails.AddAsync(objQuestionDetail);
                    }
                    else
                    {
                        _context.VExamDetails.Update(objQuestionDetail);
                    }
                }
                decimal parameter = 20;

                var preguntas = await _context.VQuestions.Where(x => x.VExamId == examResolution.ExamStudent.VExamId).ToListAsync();
                examResolution.Points = examResolution.Points - sum;
                examResolution.PointsBase20 = examResolution.Points / preguntas.Sum(x => x.Value) * parameter;
                examResolution.ExamStudent.State = "PC";
                examResolution.State = "PC";
                _context.ExamResolutions.Update(examResolution);
                _context.VExamStudents.Update(examResolution.ExamStudent);
                await _context.SaveChangesAsync();
                return new JsonResult(new
                {
                    Type = "Success",
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Body = _sharedLocalizer["RestoreConfirm"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value,
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return new JsonResult(new
                {
                    Type = "Error",
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Body = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                });
            }
        }

        [HttpGet("ExamStudent")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_STUDENT)]
        public async Task<IActionResult> ExamStudent(Guid e)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var scores = _context.ExamResolutions
                   .Where(x => x.ExamStudent.StudentId == user.Id && x.ExamStudent.VExamId == e && x.State != "DE")
                   .OrderByDescending(z => z.ReceivedDate)
                   .Select(z => new
                   {
                       ExamResolutionId = z.Id,
                       TotalPointsObtained2 = z.ExamStudent.VExam.DateEnd > DateTime.UtcNow ? -1 : z.PointsBase20,
                       Duration = z.Duration.ToString(@"hh\:mm\:ss"),
                       StartDate = z.StartDate.ToDefaultTimeZone().ToString("yyyy/MM/dd HH:mm:ss"),
                       State = z.ExamStudent.VExam.DateEnd > DateTime.UtcNow ? _sharedLocalizer["InProcess"].Value : z.ExamStudent.State == "NR" ? _sharedLocalizer["NotRated"].Value : _sharedLocalizer["Rated"].Value,
                       canShowAnswers = z.ExamStudent.VExam.DateEnd <= DateTime.UtcNow && z.State == "RF"
                   }).ToList();
                return Ok(scores);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpPost("addEvaluation")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> AddEvaluation([FromBody] AddEvaluationViewModel viewModel)
        {
            try
            {
                if (viewModel.Id == "" || viewModel.Id == null)
                {
                    var Exam1 = new VExam
                    {
                        Title = viewModel.N,
                        Description = viewModel.N,
                        DateBegin = DateTime.UtcNow,
                        DateEnd = DateTime.UtcNow,
                        LongTime = new TimeSpan(0, 0, 0, 0, 0),
                        Show = true,
                        Attempts = 1
                    };
                    await _context.VExams.AddAsync(Exam1);
                    var Announcement1 = new SectionAnnouncement
                    {
                        Title = viewModel.N,
                        Content = viewModel.N,
                        DateBegin = DateTime.UtcNow,
                        DateEnd = DateTime.UtcNow,
                        SectionId = viewModel.S,
                        State = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ESTADO_INACTIVO,
                        UserId = (await GetCurrentUserAsync()).Id,
                        VExam = Exam1,
                    };
                    await _context.SectionAnnouncements.AddAsync(Announcement1);
                    Announcement1.VExamId = Exam1.Id;
                    await _context.SaveChangesAsync();
                }
                else
                {
                    var Exam = await _context.VExams.FirstOrDefaultAsync(x => x.Id.ToString() == viewModel.Id);
                    Exam.Title = viewModel.N;
                    Exam.Description = viewModel.N;
                    await _context.SaveChangesAsync();
                }

                return new ObjectResult(new { Type = "Success", Title = _sharedLocalizer["SuccesMessageAlert"].Value, Message = _sharedLocalizer["SuccessMessageBody"].Value, Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return new ObjectResult(new { Type = "Error", Title = _sharedLocalizer["ErrorMessageAlert"].Value, Message = _sharedLocalizer["DeleteError"].Value });
            }
        }

        [HttpPost("deleteEvaluation")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> DeleteEvaluation([FromBody] DeleteEvaluationViewModel viewModel)
        {
            try
            {
                var Exam = await _context.VExams.FirstOrDefaultAsync(x => x.Id == viewModel.E);
                var Announcement = await _context.SectionAnnouncements.FirstOrDefaultAsync(x => x.VExamId == viewModel.E);
                if (Exam != null)
                {
                    var ExamStudents = await _context.VExamStudents.Where(x => x.VExamId == Exam.Id).ToListAsync();
                    foreach (var ES in ExamStudents)
                    {
                        _context.VExamStudents.Remove(ES);
                    }

                    await _context.SaveChangesAsync();
                }
                _context.VExams.Remove(Exam);
                _context.SectionAnnouncements.Remove(Announcement);
                await _context.SaveChangesAsync();
                return new ObjectResult(new { Type = "Success", Title = _sharedLocalizer["SuccesMessageAlert"].Value, Message = _sharedLocalizer["SuccessMessageBody"].Value, Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return new ObjectResult(new { Type = "Error", Title = _sharedLocalizer["ErrorMessageAlert"].Value, Message = _sharedLocalizer["DeleteError"].Value });
            }
        }

        [HttpGet("ListAllEvaluationsProfessor")]
        [Authorize(Roles = Helpers.ConstantHelpers.ROLE_TEACHER + "," + Helpers.ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> ListAllEvaluationsProfessor(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s) && !User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                var result = await _context.VExams.Where(x => x.Content.SectionId == s).OrderBy(x => x.Content.CourseUnit.Number).ThenBy(x => x.DateBegin).Select(x => new
                {
                    EvaluationId = x.Id,
                    x.Title,
                    Unidad = x.Content.CourseUnit.Name,
                    x.Show,
                    ExpireDate = $"{x.DateEnd.ToDefaultTimeZone().Day} {x.DateEnd.ToDefaultTimeZone():MMMM} {x.DateEnd.ToDefaultTimeZone().Year}",
                    dateEnd = $"{x.DateEnd.ToDefaultTimeZone().Day}/{x.DateEnd.ToDefaultTimeZone():MM}/{x.DateEnd.ToDefaultTimeZone().Year} {x.DateEnd.ToDefaultTimeZone().ToString("HH:mm")}",
                    isEnded = x.DateEnd < DateTime.UtcNow
                }).ToListAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return
                    BadRequest(
                        new
                        {
                            Title = _sharedLocalizer["ErrorMessageAlert"],
                            Body = _sharedLocalizer["ConexionErrorMessageAlert"],
                            Cancel = _sharedLocalizer["ListAllTestCancelButton"]
                        });
            }
        }

        [HttpGet("listForums")]
        [Authorize(Roles = AKDEMIC.LAURASSIA.Helpers.ConstantHelpers.ROLE_STUDENT)]
        public async Task<IActionResult> ListForums(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                var forums = await _context.VForums.AsNoTracking().Where(x => x.Content.SectionId == s).OrderBy(x => x.DateBegin).Select(x => new
                {
                    id = x.Id,
                    mode = x.QualificationMode,
                    forumChilren = _context.VForumChildren.Where(y => y.StudentId == user.Id && y.VForumId == x.Id).OrderByDescending(y => y.Score).ToList(),
                    unitId = x.Content.CourseUnitId
                }).ToListAsync();

                var forumChildren = forums.Select(x => new
                {
                    unitId = x.unitId,
                    forumId = x.id,
                    mode = x.mode,
                    noTaken = x.forumChilren.FirstOrDefault() == null,
                    noRated = x.forumChilren.FirstOrDefault(y => !y.Rated) != null,
                    scores = x.forumChilren.Where(y => y.Rated).ToList()
                }).ToList();

                var scores = forumChildren.Select(x => new
                {
                    unitId = x.unitId,
                    forumId = x.forumId,
                    noTaken = x.noTaken,
                    noRated = x.noRated,
                    value = x.scores.Count == 0 ? (decimal?)null : x.noTaken ? 0 : x.mode ? x.scores.First().Score : x.scores.Sum(y => y.Score) / x.scores.Count()
                }).ToList();

                var _result = await _context.VForums.Where(x => x.Content.SectionId == s)
                    .OrderBy(x => x.Content.CourseUnit.Number)
                    .ThenBy(x => x.DateBegin)
                    .Select(x => new
                    {
                        Id = x.Id,
                        EvaluationId = x.Id,
                        x.Name,
                        x.DateEnd,
                        unit = x.Content.CourseUnit.Name,
                    }).ToListAsync();

                var result = _result.Select(x => new
                {
                    EvaluationId = x.EvaluationId,
                    Name = x.Name,
                    Unit = x.unit,
                    Qualification = scores.First(y => y.forumId == x.Id).noTaken ? 0 : scores.First(y => y.forumId == x.Id).value,
                    State = x.DateEnd > DateTime.UtcNow ? _sharedLocalizer["InProcess"].Value : scores.First(y => y.forumId == x.Id).noTaken ? _sharedLocalizer["NotTaken"].Value : scores.First(y => y.forumId == x.Id).noRated ? _sharedLocalizer["NotRated"].Value : _sharedLocalizer["Rated"].Value,
                }).ToList();

                return new JsonResult(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return new JsonResult(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"],
                    Body = _sharedLocalizer["ConexionErrorMessageAlert"],
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"]
                });
            }
        }

        [HttpGet("select-unidades")]
        public async Task<IActionResult> GetUnitsSelect(Guid s)
        {
            try
            {
                var termId = Request.Cookies["Term"];

                if (termId == null)
                {
                    termId = await _context.Terms.Where(x => x.Status == 1).Select(x => x.Id.ToString()).FirstOrDefaultAsync();
                }

                var courses = await _context.Sections.Where(x => x.Id == s).Select(x => x.CourseTerm.CourseId).ToListAsync();
                var syllabus = await _context.CourseSyllabus.Where(x => x.TermId.ToString() == termId && courses.Contains(x.CourseId)).Select(x => x.Id).ToListAsync();
                var units = await _context.CourseUnits.Where(x => syllabus.Contains(x.CourseSyllabusId))
                    .Select(x => new
                    {
                        id = x.Id,
                        text = x.Name,
                    }).Distinct()
                    .ToListAsync();
                return Ok(units);

            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpPost("guardar-otra-calificacion")]
        public async Task<IActionResult> SaveOtherCalification(Guid s, Guid UnitId, string Name)
        {
            try
            {
                var sectionParticipation = new OtherQualification()
                {
                    SectionId = s,
                    CourseUnitId = UnitId,
                    Name = Name
                };
                await _context.OtherQualifications.AddAsync(sectionParticipation);
                await _context.SaveChangesAsync();

                return new JsonResult(new
                {
                    Type = "Success",
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Message = _sharedLocalizer["UnitSuccess"].Value
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return new JsonResult(
                    new
                    {
                        Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                        Body = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                        Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                    });
            }
        }

        [HttpPost("editar-otra-calificacion")]
        public async Task<IActionResult> SaveOtherCalification(Guid otherqualificationId, string Name, Guid UnitId)
        {
            try
            {
                var otherqualification = await _context.OtherQualifications.Where(x => x.Id == otherqualificationId).FirstOrDefaultAsync();
                otherqualification.Name = Name;
                otherqualification.CourseUnitId = UnitId;
                await _context.SaveChangesAsync();
                return new JsonResult(new
                {
                    Type = "Success",
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Message = _sharedLocalizer["UnitSuccess"].Value
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return new JsonResult(
                    new
                    {
                        Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                        Body = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                        Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                    });
            }
        }

        [HttpPost("eliminar-otra-calificacion")]
        public async Task<IActionResult> DeleteOtherCalification(Guid id)
        {
            try
            {
                var otherqualification = await _context.OtherQualifications.Where(x => x.Id == id).FirstOrDefaultAsync();
                if (otherqualification != null)
                {
                    var verification = await _context.OtherQualificationStudents.Where(x => x.OtherQualificationId == otherqualification.Id).FirstOrDefaultAsync();
                    if (verification != null)
                    {
                        return new JsonResult(
                        new
                        {
                            Type = "Error",
                            Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                            Body = "Existen registros relacionados con la evaluación",
                            Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                        });
                    }
                    _context.OtherQualifications.Remove(otherqualification);
                    await _context.SaveChangesAsync();
                }
                return new JsonResult(new
                {
                    Type = "Success",
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Message = _sharedLocalizer["UnitSuccess"].Value
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return new JsonResult(
                    new
                    {
                        Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                        Body = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                        Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                    });
            }

        }

        [HttpGet("listparticipations")]
        public async Task<IActionResult> ListParticipations(Guid s)
        {
            try
            {
                var result = await _context.OtherQualifications
                    .AsNoTracking()
                    .Where(x => x.SectionId == s)
                    .OrderBy(x => x.CourseUnit.Number)
                    .ThenBy(x => x.Name)
                    .Select(x => new
                    {
                        name = x.Name,
                        unidadName = x.CourseUnit.Name,
                        sectionId = x.SectionId,
                        id = x.Id,
                    })
                    .ToListAsync();

                return new JsonResult(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("ListOtherEvaluations")]
        [Authorize]
        public async Task<IActionResult> ListOtherEvaluations(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                var others = await _context.OtherQualifications.Where(x => x.SectionId == s).Select(x => new
                {
                    id = x.Id,
                    name = x.Name,
                    unit = x.CourseUnit.Name,
                    unitIndex = x.CourseUnit.Number
                }).OrderBy(x => x.unitIndex).ThenBy(x => x.name).ToListAsync();

                var qualifications = await _context.OtherQualificationStudents.Where(x => x.OtherQualification.SectionId == s && x.StudentSection.Student.UserId == user.Id).Select(x => new
                {
                    otherQualificationId = x.OtherQualificationId,
                    score = x.Score.ToString("0.00")
                }).ToListAsync();

                var result = others.Select(x => new
                {
                    name = x.name,
                    unit = x.unit,
                    qualification = qualifications.Where(y => y.otherQualificationId == x.id).Select(y => y.score).FirstOrDefault()
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("participation/detail")]
        public async Task<IActionResult> ParticipationDetail(Guid? p)
        {
            if (p == null)
                return BadRequest();

            try
            {
                var user = await GetCurrentUserAsync();
                var sectionPart = await _context.OtherQualifications
                    .Include(x => x.Section.CourseTerm.Course)
                    .Include(x => x.CourseUnit).FirstOrDefaultAsync(x => x.Id == p);
                var result = new
                {
                    name = sectionPart.Name,
                    unidadName = sectionPart.CourseUnit.Name,
                    unidadId = sectionPart.CourseUnitId,
                    sectionId = sectionPart.SectionId,
                    id = sectionPart.Id,
                    course = sectionPart.Section.CourseTerm.Course.Name
                };

                return new JsonResult(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return new JsonResult(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"],
                    Body = _sharedLocalizer["ConexionErrorMessageAlert"],
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"]
                });
            }
        }

        [HttpGet("participationscore")]
        public IActionResult ParticipationScore() => View();

        [Authorize]
        [HttpGet("ListParticipationStudents")]
        public async Task<IActionResult> GetParticipationStudents(Guid? p)
        {
            if (p == null)
                return BadRequest();
            try
            {
                var user = await GetCurrentUserAsync();
                var sectionPart = await _context.OtherQualifications.FirstOrDefaultAsync(x => x.Id == p);
                var studentSectionParts = await _context.OtherQualificationStudents.Where(x => x.OtherQualificationId == sectionPart.Id).ToListAsync();

                var query = await _context.StudentSections.Include(x => x.Student.User).Where(x => x.SectionId == sectionPart.SectionId && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).OrderBy(x => x.Student.User.FullName).ToListAsync();
                if (query == null)
                {
                    return BadRequest();
                }

                var result = query.Select(x => new
                {
                    x.Student.UserId,
                    x.Student.User.Name,
                    x.Id,
                    LastName = x.Student.User.PaternalSurname,
                    MLastName = x.Student.User.MaternalSurname,
                    Code = x.Student.User.UserName,
                    score = studentSectionParts.FirstOrDefault(y => y.StudentSectionId == x.Id)?.Score.ToString("0.00") ?? 0.ToString("0.00"),
                }).ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpPost("guardar-participacion")]
        public async Task<IActionResult> SaveParticipationScores(IEnumerable<ParticipationScoreVm> questionScore, Guid participationId)
        {
            try
            {
                var sectionPart = await _context.OtherQualifications.FirstOrDefaultAsync(x => x.Id == participationId);
                foreach (var item in questionScore)
                {
                    var existStudent = await _context.OtherQualificationStudents.FirstOrDefaultAsync(x => x.OtherQualificationId == sectionPart.Id && x.StudentSectionId == item.StudentSectionId);

                    var score = item.Score / 100;
                    if (existStudent != null)
                    {
                        existStudent.Score = score;
                        _context.OtherQualificationStudents.Update(existStudent);
                    }
                    else
                    {
                        var sectionStudentParticipation = new OtherQualificationStudent()
                        {
                            StudentSectionId = item.StudentSectionId,
                            Score = score,
                            OtherQualificationId = sectionPart.Id
                        };
                        await _context.OtherQualificationStudents.AddAsync(sectionStudentParticipation);
                    }
                }
                await _context.SaveChangesAsync();

                return Json(new
                {
                    ItsOk = true,
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Message = _sharedLocalizer["SupportTextSuccesMessageAlert"].Value,
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return Json(new
                {
                    ItsOk = false,
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Message = _sharedLocalizer["ConexionErrorMessageAlert"].Value
                });
            }
        }

        [HttpGet("downloadResults")]
        public async Task<IActionResult> DownloadResults(Guid sectionId)
        {
            try
            {
                const string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                var teacher = await _context.TeacherSections.Where(x => x.SectionId == sectionId).Select(x => x.Teacher.User.FullName).ToListAsync();
                var sections_students = await _context.StudentSections.AsNoTracking().Where(x => x.SectionId == sectionId && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Select(x => new
                {
                    userId = x.Student.User.Id,
                    username = x.Student.User.UserName,
                    fullName = x.Student.User.FullName,
                    name = x.Student.User.Name,
                    surname = $"{x.Student.User.PaternalSurname} {(x.Student.User.MaternalSurname == null || x.Student.User.MaternalSurname == "" ? "" : x.Student.User.MaternalSurname)}"
                }).OrderBy(x => x.fullName).ToListAsync();

                var studentsId = sections_students.Select(x => x.userId).ToList();

                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                var package = new ExcelPackage();

                var section = await _context.Sections.AsNoTracking().Where(x => x.Id == sectionId).Select(x => new
                {
                    x.Code,
                    x.CourseTerm.Course,
                    faculty = x.CourseTerm.Course.Career == null ? "" : x.CourseTerm.Course.Career.Faculty.Name
                }).FirstOrDefaultAsync();

                var ws = package.Workbook.Worksheets.Add($"{section.Code}-{section.Course.Code}");

                var nextRow = 2;
                var columns = 6;
                var columnNumber = 6;

                var termId = Request.Cookies["Term"];

                if (termId == null)
                {
                    termId = await _context.Terms.Where(x => x.Status == 1).Select(x => x.Id.ToString()).FirstOrDefaultAsync();
                }

                var courseSyllabus = await _context.CourseSyllabus.AsNoTracking().FirstOrDefaultAsync(x => x.CourseId == section.Course.Id && termId == x.TermId.ToString());
                var courseUnits = await _context.CourseUnits.AsNoTracking().Where(x => x.CourseSyllabusId == courseSyllabus.Id).OrderBy(x => x.Number).ToListAsync();

                var course_exams = await _context.VExams.AsNoTracking().Include(x=>x.Content.CourseUnit).Where(x => x.Content.SectionId == sectionId).OrderBy(x => x.Content.CourseUnit.Number).ThenBy(x => x.DateBegin).ToListAsync();
                var course_forums = await _context.VForums.AsNoTracking().Include(x => x.Content.CourseUnit).Where(x => x.Content.SectionId == sectionId).OrderBy(x => x.Content.CourseUnit.Number).ThenBy(x => x.DateBegin).ToListAsync();
                var course_homeworks = await _context.Homeworks.AsNoTracking().Include(x => x.Content.CourseUnit).Where(x => x.Content.SectionId == sectionId).OrderBy(x => x.Content.CourseUnit.Number).ThenBy(x => x.DateBegin).ToListAsync();
                var course_other_qualification = await _context.OtherQualifications.AsNoTracking().OrderBy(x => x.CourseUnit.Number).ThenBy(x => x.Name).Where(x => x.SectionId == sectionId).ToListAsync();

                var _examResolutions = await _context.ExamResolutions.Where(x => x.State != "DE").AsNoTracking().Select(x => new
                {
                    vexamId = x.ExamStudent.VExamId,
                    unitId = x.ExamStudent.VExam.Content.CourseUnitId,
                    score = (decimal?)x.PointsBase20,
                    userId = x.ExamStudent.StudentId,
                    examId = x.ExamStudent.VExamId
                }).ToListAsync();

                var examResolutions = _examResolutions.Where(x => course_exams.Any(y => y.Id == x.vexamId)).ToList();

                var _homeworkStudents = await _context.HomeworkStudents.AsNoTracking().Select(x => new
                {
                    unitId = x.Homework.Content.CourseUnitId,
                    score = x.Score,
                    userId = x.StudentId,
                    homeworkId = x.HomeworkId
                }).ToListAsync();

                var homeworkStudents = _homeworkStudents.Where(x => course_homeworks.Any(y => y.Id == x.homeworkId)).ToList();

                var _forumChildren = await _context.VForumChildren.AsNoTracking().Select(x => new
                {
                    unitId = x.VForum.Content.CourseUnitId,
                    score = x.Score,
                    userId = x.StudentId,
                    forumId = x.VForumId,
                    rated = x.Rated
                }).ToListAsync();

                var forumChildren = _forumChildren.Where(x => course_forums.Any(y => y.Id == x.forumId)).ToList();

                var _otherQualificationStudents = await _context.OtherQualificationStudents.AsNoTracking().Select(x => new
                {
                    otherQualificationId = x.OtherQualificationId,
                    unitId = x.OtherQualification.CourseUnitId,
                    userId = x.StudentSection.Student.UserId,
                    score = x.Score

                }).ToListAsync();

                var otherQualificationStudents = _otherQualificationStudents.Where(x => course_other_qualification.Any(y => y.Id == x.otherQualificationId)).ToList();

                columns += course_exams.Count + course_forums.Count + course_homeworks.Count + courseUnits.Count + course_other_qualification.Count;

                #region format

                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 14;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "VICERRECTORADO ACADÉMICO";
                nextRow++;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 14;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "OFICINA DE TECNOLOGÍAS DE LA INFORMACIÓN";
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                nextRow += 3;

                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 14;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = "Libro de Calificaciones Plataforma";
                ws.Cells[$"B{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow += 2;

                ws.Cells[$"B{nextRow}:D{nextRow}"].Style.Font.Size = 14;
                ws.Cells[$"B{nextRow}:D{nextRow}"].Merge = true;
                ws.Cells[$"B{nextRow}:D{nextRow}"].Value = "PROFESOR";
                ws.Cells[$"B{nextRow}:D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;

                ws.Cells[$"E{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 14;
                ws.Cells[$"E{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                ws.Cells[$"E{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = string.Join("; ", teacher);
                ws.Cells[$"E{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;

                ws.Cells[$"B{nextRow}:D{nextRow}"].Style.Font.Size = 14;
                ws.Cells[$"B{nextRow}:D{nextRow}"].Merge = true;
                ws.Cells[$"B{nextRow}:D{nextRow}"].Value = "CURSO / CICLO";
                ws.Cells[$"B{nextRow}:D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"E{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 14;
                ws.Cells[$"E{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                ws.Cells[$"E{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = section.Course.Name.Trim().ToUpper() + "-" + section.Course.Code.Trim().ToUpper() + "-" + section.Code.Trim().ToUpper();
                ws.Cells[$"E{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow++;

                ws.Cells[$"B{nextRow}:D{nextRow}"].Style.Font.Size = 14;
                ws.Cells[$"B{nextRow}:D{nextRow}"].Merge = true;
                ws.Cells[$"B{nextRow}:D{nextRow}"].Value = "ESCUELA PROFESIONAL";
                ws.Cells[$"B{nextRow}:D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                ws.Cells[$"E{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.Font.Size = 14;
                ws.Cells[$"E{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Merge = true;
                ws.Cells[$"E{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Value = section.faculty;
                ws.Cells[$"E{nextRow}:{EpPlusExtension.GetWord(columns)}{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                nextRow += 3;

                ws.Cells[$"B{nextRow}"].Value = "#";
                ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"B{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"B{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"B{nextRow}"].Style.Font.Bold = true;

                ws.Cells[$"C{nextRow}"].Value = "Cod";
                ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"C{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"C{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"C{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"C{nextRow}"].Style.Font.Bold = true;

                ws.Cells[$"D{nextRow}"].Value = "Apellido(s)";
                ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"D{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"D{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"D{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"D{nextRow}"].Style.Font.Bold = true;

                ws.Cells[$"E{nextRow}"].Value = "Nombre";
                ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                ws.Cells[$"E{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                ws.Cells[$"E{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"E{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                ws.Cells[$"E{nextRow}"].Style.Font.Bold = true;

                #endregion

                if (sections_students.Count > 0)
                {
                    var titlesRow = nextRow;
                    nextRow++;

                    for (var i = 0; i < sections_students.Count(); i++)
                    {
                        var student = sections_students[i];

                        ws.Cells[$"B{nextRow}"].Value = i + 1;
                        ws.Cells[$"B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        ws.Cells[$"C{nextRow}"].Value = student.username;
                        ws.Cells[$"C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        ws.Cells[$"C{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        ws.Cells[$"D{nextRow}"].Value = student.surname;
                        ws.Cells[$"D{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        ws.Cells[$"D{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        ws.Cells[$"E{nextRow}"].Value = student.name;
                        ws.Cells[$"E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        ws.Cells[$"E{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);

                        nextRow++;
                    }

                    nextRow++;

                    var scores = new List<List<decimal?>>();

                    var data = new ScoresData()
                    {
                        Average = new List<decimal>(),
                        Units = new List<ScoreUnit>()
                    };

                    for (var k = 0; k < courseUnits.Count; k++)
                    {
                        var unitData = new ScoreUnit();

                        unitData.Index = courseUnits[k].Number;

                        var exams = course_exams.Where(x => x.Content.CourseUnitId == courseUnits[k].Id).ToList();

                        for (var i = 0; i < exams.Count; i++)
                        {
                            var list = new List<decimal?>();
                            foreach (var userId in studentsId)
                            {
                                var score = examResolutions.Where(x => x.userId == userId && x.examId == exams[i].Id).OrderByDescending(x => x.score).Select(x => x.score).FirstOrDefault();
                                list.Add(score);
                            }
                            scores.Add(list);
                        }

                        unitData.Exams = scores;
                        scores = new List<List<decimal?>>();

                        var homeworks = course_homeworks.Where(x => x.Content.CourseUnitId == courseUnits[k].Id).ToList();
                        for (var i = 0; i < homeworks.Count; i++)
                        {
                            var list = new List<decimal?>();
                            foreach (var userId in studentsId)
                            {
                                var score = homeworkStudents.Where(x => x.userId == userId && x.homeworkId == homeworks[i].Id).OrderByDescending(x => x.score).Select(x => x.score).FirstOrDefault();
                                list.Add(score);
                            }
                            scores.Add(list);
                        }

                        unitData.Homeworks = scores;
                        scores = new List<List<decimal?>>();

                        var forums = course_forums.Where(x => x.Content.CourseUnitId == courseUnits[k].Id).ToList();
                        for (var i = 0; i < forums.Count; i++)
                        {
                            var list = new List<decimal?>();
                            foreach (var userId in studentsId)
                            {
                                if (forums[i].QualificationMode)
                                {
                                    decimal? score = forumChildren.Where(x => x.userId == userId && x.forumId == forums[i].Id).OrderByDescending(x => x.score).Select(x => x.score).FirstOrDefault();
                                    list.Add(score);
                                }
                                else
                                {
                                    var filter = forumChildren.Where(x => x.userId == userId && x.forumId == forums[i].Id && x.rated).ToList();
                                    var score = filter.Count == 0 ? (decimal?)null : filter.Sum(x => x.score) / filter.Count();
                                    list.Add(score);
                                }
                            }
                            scores.Add(list);
                        }

                        unitData.Forums = scores;
                        scores = new List<List<decimal?>>();


                        var otherqualifications = course_other_qualification.Where(x => x.CourseUnitId == courseUnits[k].Id).ToList();
                        for (var i = 0; i < otherqualifications.Count; i++)
                        {
                            var list = new List<decimal?>();
                            foreach (var userId in studentsId)
                            {
                                decimal? score = otherQualificationStudents.Where(x => x.userId == userId && x.otherQualificationId == otherqualifications[i].Id).OrderByDescending(x => x.score).Select(x => x.score).FirstOrDefault();
                                list.Add(score);
                            }
                            scores.Add(list);
                        }

                        unitData.OtherQualifications = scores;
                        scores = new List<List<decimal?>>();

                        var average = new List<decimal>();

                        for (var j = 0; j < studentsId.Count; j++)
                        {
                            var sumE = unitData.Exams.Select(x => x[j]).Where(x => x.HasValue).Select(x => x.Value).Sum();
                            var countE = unitData.Exams.Select(x => x[j]).Count();
                            var avgE = sumE == 0 || countE == 0 ? 0 : sumE / countE;

                            var sumH = unitData.Homeworks.Select(x => x[j]).Where(x => x.HasValue).Select(x => x.Value).Sum();
                            var countH = unitData.Homeworks.Select(x => x[j]).Count();
                            var avgH = sumH == 0 || countH == 0 ? 0 : sumH / countH;

                            var sumF = unitData.Forums.Select(x => x[j]).Where(x => x.HasValue).Select(x => x.Value).Sum();
                            var countF = unitData.Forums.Select(x => x[j]).Count();
                            var avgF = sumF == 0 || countF == 0 ? 0 : sumF / countF;

                            var sumOC = unitData.OtherQualifications.Select(x => x[j]).Where(x => x.HasValue).Select(x => x.Value).Sum();
                            var countOC = unitData.OtherQualifications.Select(x => x[j]).Count();
                            var avgOC = sumOC == 0 || countOC == 0 ? 0 : sumOC / countOC;

                            average.Add((avgE + avgF + avgH + avgOC) / 4);
                        }

                        unitData.Average = average;
                        data.Units.Add(unitData);
                    }

                    data.Average = new List<decimal>();

                    for (var j = 0; j < studentsId.Count; j++)
                    {
                        var sum = data.Units.Select(x => x.Average[j]).Sum();
                        var avg = sum == 0 ? 0 : sum / courseUnits.Count;
                        data.Average.Add(avg);
                    }

                    var colName = "";
                    var content = 0;

                    var examCount = 0;
                    var forumCount = 0;
                    var otherCount = 0;
                    var homeworkCount = 0;

                    for (var i = 0; i < data.Units.Count; i++)
                    {
                        var items = data.Units[i].Exams.Count + data.Units[i].Homeworks.Count + data.Units[i].Forums.Count + data.Units[i].OtherQualifications.Count - 1;

                        if (items >= 0)
                        {
                            ws.Cells[$"{EpPlusExtension.GetWord(columnNumber)}{titlesRow - 1}:{EpPlusExtension.GetWord(columnNumber + items)}{titlesRow - 1}"].Merge = true;
                            ws.Cells[$"{EpPlusExtension.GetWord(columnNumber)}{titlesRow - 1}:{EpPlusExtension.GetWord(columnNumber + items)}{titlesRow - 1}"].Value = $"Unidad {data.Units[i].Index}";
                            ws.Cells[$"{EpPlusExtension.GetWord(columnNumber)}{titlesRow - 1}:{EpPlusExtension.GetWord(columnNumber + items)}{titlesRow - 1}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"{EpPlusExtension.GetWord(columnNumber)}{titlesRow - 1}:{EpPlusExtension.GetWord(columnNumber + items)}{titlesRow - 1}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"{EpPlusExtension.GetWord(columnNumber)}{titlesRow - 1}:{EpPlusExtension.GetWord(columnNumber + items)}{titlesRow - 1}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            ws.Cells[$"{EpPlusExtension.GetWord(columnNumber)}{titlesRow - 1}:{EpPlusExtension.GetWord(columnNumber + items)}{titlesRow - 1}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                            ws.Cells[$"{EpPlusExtension.GetWord(columnNumber)}{titlesRow - 1}:{EpPlusExtension.GetWord(columnNumber + items)}{titlesRow - 1}"].Style.Font.Bold = true;
                        }

                        for (var j = 0; j < data.Units[i].Exams.Count; j++)
                        {
                            colName = EpPlusExtension.GetWord(columnNumber);
                            ws.Cells[$"{colName}{titlesRow}"].Value = $"E{j + 1 + examCount}";
                            ws.Cells[$"{colName}{titlesRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"{colName}{titlesRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"{colName}{titlesRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            ws.Cells[$"{colName}{titlesRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                            ws.Cells[$"{colName}{titlesRow}"].Style.Font.Bold = true;
                            content = titlesRow + 1;
                            for (var k = 0; k < studentsId.Count; k++)
                            {
                                var value = data.Units[i].Exams[j][k].HasValue ? data.Units[i].Exams[j][k].Value : 0;
                                ws.Cells[$"{colName}{content}"].Value = value;
                                ws.Cells[$"{colName}{content}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                ws.Cells[$"{colName}{content}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                content++;
                            }
                            columnNumber++;
                        }

                        examCount += data.Units[i].Exams.Count;

                        for (var j = 0; j < data.Units[i].Homeworks.Count; j++)
                        {
                            colName = EpPlusExtension.GetWord(columnNumber);
                            ws.Cells[$"{colName}{titlesRow}"].Value = $"T{j + 1 + homeworkCount}";
                            ws.Cells[$"{colName}{titlesRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"{colName}{titlesRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"{colName}{titlesRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            ws.Cells[$"{colName}{titlesRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                            ws.Cells[$"{colName}{titlesRow}"].Style.Font.Bold = true;
                            content = titlesRow + 1;
                            for (var k = 0; k < studentsId.Count; k++)
                            {
                                var value = data.Units[i].Homeworks[j][k].HasValue ? data.Units[i].Homeworks[j][k].Value : 0;
                                ws.Cells[$"{colName}{content}"].Value = value;
                                ws.Cells[$"{colName}{content}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                ws.Cells[$"{colName}{content}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                content++;
                            }
                            columnNumber++;
                        }

                        homeworkCount += data.Units[i].Homeworks.Count;

                        for (var j = 0; j < data.Units[i].Forums.Count; j++)
                        {
                            colName = EpPlusExtension.GetWord(columnNumber);
                            ws.Cells[$"{colName}{titlesRow}"].Value = $"F{j + 1 + forumCount}";
                            ws.Cells[$"{colName}{titlesRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"{colName}{titlesRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"{colName}{titlesRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            ws.Cells[$"{colName}{titlesRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                            ws.Cells[$"{colName}{titlesRow}"].Style.Font.Bold = true;
                            content = titlesRow + 1;
                            for (var k = 0; k < studentsId.Count; k++)
                            {
                                var value = data.Units[i].Forums[j][k].HasValue ? data.Units[i].Forums[j][k].Value : 0;
                                ws.Cells[$"{colName}{content}"].Value = value;
                                ws.Cells[$"{colName}{content}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                ws.Cells[$"{colName}{content}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                content++;
                            }
                            columnNumber++;
                        }

                        forumCount += data.Units[i].Forums.Count;

                        for (var j = 0; j < data.Units[i].OtherQualifications.Count; j++)
                        {
                            colName = EpPlusExtension.GetWord(columnNumber);
                            ws.Cells[$"{colName}{titlesRow}"].Value = $"OC{j + 1 + otherCount}";
                            ws.Cells[$"{colName}{titlesRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                            ws.Cells[$"{colName}{titlesRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                            ws.Cells[$"{colName}{titlesRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            ws.Cells[$"{colName}{titlesRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                            ws.Cells[$"{colName}{titlesRow}"].Style.Font.Bold = true;
                            content = titlesRow + 1;
                            for (var k = 0; k < studentsId.Count; k++)
                            {
                                var value = data.Units[i].OtherQualifications[j][k].HasValue ? data.Units[i].OtherQualifications[j][k].Value : 0;
                                ws.Cells[$"{colName}{content}"].Value = value;
                                ws.Cells[$"{colName}{content}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                                ws.Cells[$"{colName}{content}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                                content++;
                            }
                            columnNumber++;
                        }

                        otherCount += data.Units[i].OtherQualifications.Count;
                    }
                }

                ws.Column(1).Width = 5;
                ws.Column(2).Width = 7;
                ws.Column(3).Width = 15;
                ws.Column(4).Width = 30;
                ws.Column(5).Width = 30;
                if (sections_students.Count > 0)
                {
                    for (var i = 6; i <= columns; i++)
                    {
                        ws.Column(i).Width = 20;
                    }
                }

                var notes = course_exams.Count + course_forums.Count + course_homeworks.Count + course_other_qualification.Count;
                if (notes > 0)
                {
                    for (var i = 0; i < notes; i++)
                    {
                        ws.Column(6 + i).Width = 10;
                    }
                }

                for (var i = 0; i < columns - notes; i++)
                {
                    ws.Column(6 + notes + i).Width = 10;
                }

                for (var i = 0; i < course_exams.Count; i++)
                {
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Value = $"E{i + 1}";
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Style.Font.Bold = true;

                    ws.Cells[$"C{nextRow}:E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:E{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:E{nextRow}"].Value = course_exams[i].Title;
                    ws.Cells[$"C{nextRow}:E{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    nextRow++;
                }
                for (var i = 0; i < course_homeworks.Count; i++)
                {
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Value = $"T{i + 1}";
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Style.Font.Bold = true;

                    ws.Cells[$"C{nextRow}:E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:E{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:E{nextRow}"].Value = course_homeworks[i].Title;
                    ws.Cells[$"C{nextRow}:E{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    nextRow++;
                }
                for (var i = 0; i < course_forums.Count; i++)
                {
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Value = $"F{i + 1}";
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Style.Font.Bold = true;

                    ws.Cells[$"C{nextRow}:E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:E{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:E{nextRow}"].Value = course_forums[i].Name;
                    ws.Cells[$"C{nextRow}:E{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    nextRow++;
                }
                for (var i = 0; i < course_other_qualification.Count; i++)
                {
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Value = $"OC{i + 1}";
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.Yellow);
                    ws.Cells[$"B{nextRow}:B{nextRow}"].Style.Font.Bold = true;

                    ws.Cells[$"C{nextRow}:E{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                    ws.Cells[$"C{nextRow}:E{nextRow}"].Merge = true;
                    ws.Cells[$"C{nextRow}:E{nextRow}"].Value = course_other_qualification[i].Name;
                    ws.Cells[$"C{nextRow}:E{nextRow}"].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                    nextRow++;
                }

                return File(package.GetAsByteArray(), XlsxContentType, "Reporte de Notas.xlsx");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return StatusCode(500);
            }
        }

        [HttpGet("unidades")]
        public async Task<IActionResult> GetUnits(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                var termId = Request.Cookies["Term"];

                if (termId == null)
                {
                    termId = await _context.Terms.Where(x => x.Status == 1).Select(x => x.Id.ToString()).FirstOrDefaultAsync();
                }

                var course = await _context.Sections.Include(x => x.CourseTerm.Course).FirstAsync(x => x.Id == s);

                var courseSyllabus = await _context.CourseSyllabus.FirstOrDefaultAsync(x => x.CourseId == course.CourseTerm.CourseId && termId == x.TermId.ToString());

                var courseUnits = await _context.CourseUnits.Where(x => x.CourseSyllabusId == courseSyllabus.Id).OrderBy(x => x.Number).ToListAsync();

                var exams = await _context.ExamResolutions
                    .Where(x => x.ExamStudent.StudentId == user.Id && x.ExamStudent.VExam.Content.SectionId == s && x.ExamStudent.VExam.DateEnd < DateTime.UtcNow && x.State != "DE")
                    .OrderByDescending(x => x.PointsBase20)
                    .Select(x => new
                    {
                        unitId = x.ExamStudent.VExam.Content.CourseUnitId,
                        score = x.PointsBase20.ToString("00.00"),
                        value = x.PointsBase20
                    }).ToListAsync();

                var homeworks = await _context.HomeworkStudents.Where(x => x.StudentId == user.Id && x.Homework.Content.SectionId == s).Select(x => new
                {
                    unitId = x.Homework.Content.CourseUnitId,
                    score = x.QualificationTeacherId == null ? "00.00" : x.Score.Value.ToString("00.00"),
                    value = x.QualificationTeacherId == null ? 0 : decimal.Parse(x.Score.ToString()),
                }).ToListAsync();

                var forums = await _context.VForums.Where(x => x.Content.SectionId == s).Select(x => new
                {
                    id = x.Id,
                    mode = x.QualificationMode,
                    forumChilren = _context.VForumChildren.Where(y => y.StudentId == user.Id && y.VForumId == x.Id).OrderByDescending(y => y.Score).ToList(),
                    unitId = x.Content.CourseUnitId
                }).ToListAsync();

                var forumChildren = forums.Select(x => new
                {
                    unitId = x.unitId,
                    forumId = x.id,
                    mode = x.mode,
                    noTaken = x.forumChilren.FirstOrDefault() == null,
                    noRated = x.forumChilren.FirstOrDefault(y => !y.Rated) != null,
                    scores = x.forumChilren.Where(y => y.Rated).ToList()
                }).ToList();

                var scores = forumChildren.Select(x => new
                {
                    unitId = x.unitId,
                    forumId = x.forumId,
                    noTaken = x.noTaken,
                    noRated = x.noRated,
                    score = x.noTaken ? "0.00" : x.mode ? x.scores.First().Score.ToString("0.00") : (x.scores.Sum(y => y.Score) / x.scores.Count()).ToString("0.00"),
                    value = x.noTaken ? 0 / 1 : x.mode ? x.scores.First().Score : x.scores.Sum(y => y.Score) / x.scores.Count()
                }).ToList();

                var __units = await _context.CourseUnits.AsNoTracking().Where(x => x.CourseSyllabusId == courseSyllabus.Id).Select(x => new
                {
                    Name = x.Name,
                    Id = x.Id,
                }).ToListAsync();

                var _units = __units.Select(x => new
                {
                    name = x.Name,
                    exams = exams.Where(y => y.unitId == x.Id).Select(y => y.value).ToList(),
                    forums = scores.Where(y => y.unitId == x.Id).Select(y => y.value).ToList(),
                    homeworks = homeworks.Where(y => y.unitId == x.Id).Select(y => y.value).ToList(),
                }).ToList();


                var _units2 = _units.Select(x => new
                {
                    name = x.name,
                    exams = x.exams.Count == 0 ? 0 : x.exams.Average(),
                    forums = x.forums.Count == 0 ? 0 : x.forums.Average(),
                    homeworks = x.homeworks.Count == 0 ? 0 : x.homeworks.Average()
                }).ToList();

                var _units3 = _units2.Select(x => new
                {
                    name = x.name,
                    exams = x.exams.ToString("0.00"),
                    forums = x.forums.ToString("0.00"),
                    homeworks = x.homeworks.ToString("0.00"),
                    average = (x.exams + x.forums + x.homeworks) / 3
                }).ToList();

                var units = _units3.Select(x => new
                {
                    x.name,
                    x.exams,
                    x.homeworks,
                    x.forums,
                    average = x.average.ToString("0.00")
                }).ToList();

                var final = _units3.Select(x => x.average).Average().ToString("0.00");

                return Ok(new JsonResult(new
                {
                    units,
                    final
                }));
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(null);
            }
        }

        [HttpPost("DeleteStudentAttempt")]
        public async Task<IActionResult> DeleteStudentAttempt(Guid resolutionId)
        {
            try
            {
                var resolution = await _context.ExamResolutions.Include(x => x.ExamStudent).FirstOrDefaultAsync(x => x.Id == resolutionId);
                var exastudent = await _context.ExamResolutions.Where(x => x.ExamStudentId == resolution.ExamStudentId && x.State != "DE" && x.Id != resolutionId).ToListAsync();

                if (exastudent.Count() > 0 && exastudent.Any(x => x.State == "PC"))
                {
                    resolution.ExamStudent.State = "PC";
                }
                else if (exastudent.Count() > 0)
                {
                    resolution.ExamStudent.State = "RA";
                }
                else
                {
                    resolution.ExamStudent.State = "NR";
                }

                resolution.State = "DE";
                await _context.SaveChangesAsync();
                return new JsonResult(new
                {
                    Type = "Success",
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Body = _sharedLocalizer["DeleteConfirm"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value,
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return new JsonResult(new
                {
                    Type = "Error",
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Body = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                });
            }
        }

        [HttpPost("RecoverStudentAttempt")]
        public async Task<IActionResult> RecoverStudentAttempt(Guid resolutionId)
        {
            try
            {
                var resolution = await _context.ExamResolutions.Include(x => x.ExamStudent).FirstOrDefaultAsync(x => x.Id == resolutionId);
                var examStudent = await _context.ExamResolutions.Where(x => x.Id == resolutionId).Select(x => x.ExamStudent).FirstOrDefaultAsync();

                examStudent.State = "RA";
                resolution.State = "RF";
                await _context.SaveChangesAsync();
                return new JsonResult(new
                {
                    Type = "Success",
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Body = "El examen ha sido recuperado",
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value,
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return new JsonResult(new
                {
                    Type = "Error",
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Body = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                });
            }
        }

        [HttpGet("get-units")]
        public async Task<IActionResult> GetData(Guid s)
        {
            try
            {
                var parameters = _dataTablesService.GetSentParameters();

                var section = await _context.Sections.Include(x => x.CourseTerm.Course).FirstAsync(x => x.Id == s);
                var query = _context.Evaluations.Include(x => x.Grades).ThenInclude(x => x.StudentSection).Where(x => x.CourseTermId == section.CourseTermId).AsQueryable();
                var recordsFiltered = await query.CountAsync();

                var data = await query
                    .Skip(parameters.PagingFirstRecord)
                    .Take(parameters.RecordsPerDraw)
                      .Select(x => new
                      {
                          x.Id,
                          evaluationName = x.Name,
                          evaluationPercentage = $"{x.Percentage}%",
                          unitName = x.CourseUnit.Name,
                          x.CourseUnitId,
                          group = new
                          {
                              name = $"Unidad {x.CourseUnit.Number} - PORCENTAJE : {x.CourseUnit.AcademicProgressPercentage}%",
                              id = x.CourseUnitId
                          },
                          hasGrades = x.Grades.Where(x => x.StudentSection.SectionId == s).Count() > 0
                      })
                      .OrderBy(x => x.unitName)
                      .ToListAsync();

                var recordsTotal = data.Count;

                return Ok(new DataTablesStructs.ReturnedData<object>
                {
                    Data = data,
                    DrawCounter = parameters.DrawCounter,
                    RecordsFiltered = recordsFiltered,
                    RecordsTotal = recordsTotal
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        #region MODELS
        public class DeleteEvaluationViewModel
        {
            public Guid E { get; set; }
        }
        public class AddEvaluationViewModel
        {
            public Guid S { get; set; }
            public string N { get; set; }
            public string Id { get; set; }
        }
        public class ChartDataModel
        {
            public List<string> Label { get; set; }
            public List<decimal?> Value { get; set; }
            public ChartDataModel()
            {
                Label = new List<string>();
                Value = new List<decimal?>();
            }
        }
        public class ParticipationScoreVm
        {
            public string UserId { get; set; }
            public Guid StudentSectionId { get; set; }
            public decimal Score { get; set; }
        }

        public class QuestionRubricStudentViewModel
        {
            public decimal Score { get; set; }
            public Guid VExamDetailId { get; set; }
            public Guid QuestionRubricId { get; set; }
            public Guid? QuestionRubricDetailId { get; set; }
        }
        public class QuestionScore
        {
            public string Feedback { get; set; }
            public Guid QuestionId { get; set; }
            public decimal? AnswerOpenQlf { get; set; }
            public IFormFile AnswerOpenQlfFile { get; set; }
            public List<QuestionRubricStudentViewModel> Rubrics { get; set; }
        }
        private class ScoreUnit
        {
            public List<List<decimal?>> Exams { get; set; }
            public List<List<decimal?>> Homeworks { get; set; }
            public List<List<decimal?>> Forums { get; set; }
            public List<List<decimal?>> OtherQualifications { get; set; }
            public List<decimal> Average { get; set; }
            public int Index { get; set; }
        }
        public class SaveEvaluationViewModel
        {
            public Guid St { get; set; }
            public Guid S { get; set; }
            public Guid E { get; set; }
            public decimal? Q { get; set; }
        }
        public class ListQualifications
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public string SecondName { get; set; }
            public string LastName { get; set; }
            public string MLastName { get; set; }
            public string Code { get; set; }
            public string Qualification { get; set; }
            public string State { get; set; }
        }
        private class ScoresData
        {
            public List<ScoreUnit> Units { get; set; }
            public List<decimal> Average { get; set; }
        }
        #endregion
    }
}
