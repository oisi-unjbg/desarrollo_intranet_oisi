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
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.LAURASSIA.Utils;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Identity.Client.Extensions.Msal;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace AKDEMIC.LAURASSIA.Controllers
{
    [Authorize]
    [Route("job")]
    public class JobController : BaseController
    {
        public JobController(
            AkdemicContext context,
            IActionContextAccessor accessor,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IWebHostEnvironment hostingEnvironment,
            UserManager<ApplicationUser> userManager) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
        }

        #region correccion archivos homework/studenthomework
        [HttpGet("corregir-tareas-grupales/{homeworkId}")]
        public async Task<IActionResult> FixHomeworkStudents(Guid homeworkId)
        {
            var homework = await _context.Homeworks.Include(x => x.Content).Where(x => x.Id == homeworkId).FirstOrDefaultAsync();

            if (homework == null || !homework.IsGroup)
                return Ok("No necesita.");

            var homeworkStudents = await _context.HomeworkStudents.Include(x => x.HomeworkStudentFiles).Include(x => x.RubricItemStudents).Where(x => x.HomeworkId == homeworkId).ToListAsync();

            var groups = await _context.VGroups.Where(x => x.SectionId == homework.Content.SectionId).ToListAsync();

            for (var i = 0; i < groups.Count; i++)
            {
                var users = await _context.VGroupUsers.Where(x => x.VGroupId == groups[i].Id && x.User.UserRoles.Any(y => y.Role.Name == "Alumnos")).Select(x => x.UserId).ToListAsync();

                var oneWithZero = "";
                var oneWithHomeworks = false;
                var homeworkStudentsId = new List<Guid>();

                for (var j = 0; j < users.Count; j++)
                {
                    var homeworkStudent = homeworkStudents.Where(x => x.StudentId == users[j]).Select(x => x.Id).ToList();

                    if (homeworkStudent.Count == 0)
                    {
                        oneWithZero = users[j];
                    }
                    else
                    {
                        oneWithHomeworks = true;
                        homeworkStudentsId = homeworkStudent;
                    }
                }

                if (oneWithHomeworks && !string.IsNullOrEmpty(oneWithZero))
                {
                    for (var k = 0; k < homeworkStudentsId.Count; k++)
                    {
                        var homeworkStudent = homeworkStudents.Where(x => x.Id == homeworkStudentsId[k]).First();

                        var newHomeworkStudent = new HomeworkStudent()
                        {
                            Date = homeworkStudent.Date,
                            Feedback = homeworkStudent.Feedback,
                            HomeworkId = homeworkStudent.HomeworkId,
                            QualificationDate = homeworkStudent.QualificationDate,
                            QualificationTeacherId = homeworkStudent.QualificationTeacherId,
                            Score = homeworkStudent.Score,
                            StudentId = oneWithZero
                        };

                        await _context.HomeworkStudents.AddAsync(newHomeworkStudent);

                        for (var l = 0; l < homeworkStudent.HomeworkStudentFiles.Count; l++)
                        {
                            var newHomeworkStudentFile = new HomeworkStudentFile()
                            {
                                HomeworkStudentId = newHomeworkStudent.Id,
                                FileName = homeworkStudent.HomeworkStudentFiles.ElementAt(l).FileName,
                                FileUrl = homeworkStudent.HomeworkStudentFiles.ElementAt(l).FileUrl,
                            };

                            await _context.HomeworkStudentFiles.AddAsync(newHomeworkStudentFile);
                        }

                        if (homeworkStudent.RubricItemStudents.Count > 0)
                        {
                            for (var l = 0; l < homeworkStudent.RubricItemStudents.Count; l++)
                            {
                                var newRubricItemStudent = new RubricItemStudent()
                                {
                                    HomeworkStudentId = newHomeworkStudent.Id,
                                    Feedback = homeworkStudent.RubricItemStudents.ElementAt(l).Feedback,
                                    RubricItemId = homeworkStudent.RubricItemStudents.ElementAt(l).RubricItemId,
                                    Score = homeworkStudent.RubricItemStudents.ElementAt(l).Score
                                };

                                await _context.RubricItemStudents.AddAsync(newRubricItemStudent);
                            }
                        }
                    }
                }
            }

            await _context.SaveChangesAsync();
            return Ok("Corregido");
        }

        #endregion

        #region borrar recursos

        [HttpGet("actividades/tareas/borrar/{homeworkId}")]
        public async Task<IActionResult> DeleteHomework(Guid homeworkId)
        {
            try
            {
                var homework = await _context.Homeworks.Include(x => x.Content).Where(x => x.Id == homeworkId).FirstOrDefaultAsync();

                var files = await _context.HomeworkFiles.Where(x => x.HomeworkId == homeworkId).ToListAsync();
                _context.HomeworkFiles.RemoveRange(files);

                var hsFiles = await _context.HomeworkStudentFiles.Where(x => x.HomeworkStudent.HomeworkId == homeworkId).ToListAsync();
                _context.HomeworkStudentFiles.RemoveRange(hsFiles);

                var items2 = await _context.RubricItemStudents.Where(x => x.HomeworkStudent.HomeworkId == homeworkId).ToListAsync();
                _context.RubricItemStudents.RemoveRange(items2);

                var feedbackFiles = await _context.HomeworkStudentFeedbackFiles.Where(x => x.HomeworkStudent.HomeworkId == homeworkId).ToListAsync();
                _context.HomeworkStudentFeedbackFiles.RemoveRange(feedbackFiles);

                var homeworkStudents = await _context.HomeworkStudents.Where(x => x.HomeworkId == homeworkId).ToListAsync();
                _context.HomeworkStudents.RemoveRange(homeworkStudents);

                var items3 = await _context.RubricItemDetails.Where(x => x.RubricItem.HomeworkId == homeworkId).ToListAsync();
                _context.RubricItemDetails.RemoveRange(items3);

                var rubrics = await _context.RubricItems.Where(x => x.HomeworkId == homeworkId).ToListAsync();
                _context.RubricItems.RemoveRange(rubrics);

                var calendar = await _context.Calendars.FirstOrDefaultAsync(x => x.SectionId == homework.Content.SectionId && x.Title == homework.Title && x.DateBegin == homework.DateBegin);
                if (calendar != null)
                {
                    _context.Calendars.Remove(calendar);
                }

                var annoucement = await _context.SectionAnnouncements.FirstOrDefaultAsync(x => x.HomeworkId == homework.Id);
                if (annoucement != null)
                {
                    _context.SectionAnnouncements.Remove(annoucement);
                }

                _context.Homeworks.Remove(homework);

                await _context.SaveChangesAsync();

                return Ok("Tarea borrada");
            }
            catch (Exception)
            {
                return BadRequest("Ocurrió un error.");
            }
        }

        [HttpGet("actividades/examenes/borrar/{examId}")]
        public async Task<IActionResult> DeleteExam(Guid examId)
        {
            try
            {
                var exam = await _context.VExams.FirstOrDefaultAsync(x => x.Id == examId);

                if (exam == null)
                    return Ok("No se encontró el examen.");

                var feedbacks = await _context.VExamFeedbacks.Where(x => x.VExamId == examId).ToListAsync();
                _context.VExamFeedbacks.RemoveRange(feedbacks);

                var announcements = await _context.SectionAnnouncements.Where(x => x.VExamId == examId).ToListAsync();
                _context.SectionAnnouncements.RemoveRange(announcements);

                var calendars = await _context.Calendars.Where(x => x.Url.Contains(exam.Id.ToString())).ToListAsync();
                _context.Calendars.RemoveRange(calendars);

                var examelements = await _context.Elements.Where(x => x.VExamDetail.VExamId == examId).ToListAsync();
                _context.Elements.RemoveRange(examelements);

                var logs = await _context.QualificationLogs.Where(x => x.VExamDetail.VExamId == examId).ToListAsync();
                _context.QualificationLogs.RemoveRange(logs);

                var examDetails = await _context.VExamDetails.Where(x => x.ExamResolution.ExamStudent.VExamId == examId).ToListAsync();
                _context.VExamDetails.RemoveRange(examDetails);

                var examResolutions = await _context.ExamResolutions.Where(x => x.ExamStudent.VExamId == examId).ToListAsync();
                _context.ExamResolutions.RemoveRange(examResolutions);

                var examStudents = await _context.VExamStudents.Where(x => x.VExamId == examId).ToListAsync();
                _context.VExamStudents.RemoveRange(examStudents);

                var recoveries = await _context.RecoveryExamStudents.Where(x => x.ExamId == examId).ToListAsync();
                _context.RecoveryExamStudents.RemoveRange(recoveries);

                var segments = await _context.ExamSegments.Where(x => x.VExamId == examId).ToListAsync();
                _context.ExamSegments.RemoveRange(segments);

                var questions = await _context.VQuestions.Where(x => x.VExamId == examId).ToListAsync();

                foreach (var question in questions)
                {
                    var Alternatives = await _context.Alternatives.Where(x => x.VQuestionId == question.Id).ToListAsync();
                    _context.Alternatives.RemoveRange(Alternatives);

                    var SubQuestions = await _context.SubQuestions.Where(x => x.VQuestionId == question.Id).ToListAsync();
                    _context.SubQuestions.RemoveRange(SubQuestions);

                    var Numbers = await _context.Numbers.Where(x => x.VQuestionId == question.Id).ToListAsync();
                    _context.Numbers.RemoveRange(Numbers);

                    var choices = await _context.Choices.Where(x => x.GroupChoice.VQuestionId == question.Id).ToListAsync();
                    _context.Choices.RemoveRange(choices);

                    var GroupChoices = await _context.GroupChoices.Where(x => x.VQuestionId == question.Id).ToListAsync();
                    _context.GroupChoices.RemoveRange(GroupChoices);

                    var SubImagens = await _context.SubImages.Where(x => x.VQuestionId == question.Id).ToListAsync();
                    _context.SubImages.RemoveRange(SubImagens);

                    var AlternativeCalculateds = await _context.CalculatedAlternatives.Where(x => x.VQuestionId == question.Id).ToListAsync();
                    _context.CalculatedAlternatives.RemoveRange(AlternativeCalculateds);

                    var Variables = await _context.Variables.Where(x => x.VQuestionId == question.Id).ToListAsync();
                    _context.Variables.RemoveRange(Variables);

                    var SubInputs = await _context.SubInputs.Where(x => x.VQuestionId == question.Id).ToListAsync();
                    _context.SubInputs.RemoveRange(SubInputs);

                    var details = await _context.QuestionRubricDetails.Where(x => x.QuestionRubric.VQuestionId == question.Id).ToListAsync();
                    _context.QuestionRubricDetails.RemoveRange(details);

                    var students = await _context.QuestionRubricStudents.Where(x => x.QuestionRubric.VQuestionId == question.Id).ToListAsync();
                    _context.QuestionRubricStudents.RemoveRange(students);

                    var questionRubrics = await _context.QuestionRubrics.Where(x => x.VQuestionId == question.Id).ToListAsync();
                    _context.QuestionRubrics.RemoveRange(questionRubrics);
                }

                _context.VQuestions.RemoveRange(questions);
                _context.VExams.Remove(exam);
                await _context.SaveChangesAsync();
                return Ok("Examen borrado");
            }
            catch (Exception)
            {
                return BadRequest("Ocurrió un error.");
            }
        }

        [HttpGet("actividades/foros/borrar/{forumId}")]
        public async Task<IActionResult> DeleteForum(Guid forumId)
        {
            try
            {
                var childFiles = await _context.VForumChildFiles.Where(x => x.VForumChild.VForumId == forumId).ToListAsync();
                _context.VForumChildFiles.RemoveRange(childFiles);

                var children = await _context.VForumChildren.Where(x => x.VForumId == forumId).ToListAsync();
                _context.VForumChildren.RemoveRange(children);

                var files = await _context.VForumFiles.Where(x => x.VForumId == forumId).ToListAsync();
                _context.VForumFiles.RemoveRange(files);

                var forum = await _context.VForums.Where(x => x.Id == forumId).FirstAsync();
                _context.VForums.Remove(forum);

                await _context.SaveChangesAsync();
                return Ok("Foro borrado");
            }
            catch (Exception)
            {
                return BadRequest("Ocurrió un error.");
            }
        }

        [HttpGet("actividades/tareas/borrar/seccion/{sectionId}")]
        public async Task<IActionResult> DeleteHomeworkSection(Guid sectionId)
        {
            try
            {
                var homeworks = await _context.Homeworks.Where(x => x.Content.SectionId == sectionId).ToListAsync();

                foreach (var homework in homeworks)
                {
                    var homeworkId = homework.Id;

                    var files = await _context.HomeworkFiles.Where(x => x.HomeworkId == homeworkId).ToListAsync();
                    _context.HomeworkFiles.RemoveRange(files);

                    var hsFiles = await _context.HomeworkStudentFiles.Where(x => x.HomeworkStudent.HomeworkId == homeworkId).ToListAsync();
                    _context.HomeworkStudentFiles.RemoveRange(hsFiles);

                    var items2 = await _context.RubricItemStudents.Where(x => x.HomeworkStudent.HomeworkId == homeworkId).ToListAsync();
                    _context.RubricItemStudents.RemoveRange(items2);

                    var feedbackFiles = await _context.HomeworkStudentFeedbackFiles.Where(x => x.HomeworkStudent.HomeworkId == homeworkId).ToListAsync();
                    _context.HomeworkStudentFeedbackFiles.RemoveRange(feedbackFiles);

                    var homeworkStudents = await _context.HomeworkStudents.Where(x => x.HomeworkId == homeworkId).ToListAsync();
                    _context.HomeworkStudents.RemoveRange(homeworkStudents);

                    var items3 = await _context.RubricItemDetails.Where(x => x.RubricItem.HomeworkId == homeworkId).ToListAsync();
                    _context.RubricItemDetails.RemoveRange(items3);

                    var rubrics = await _context.RubricItems.Where(x => x.HomeworkId == homeworkId).ToListAsync();
                    _context.RubricItems.RemoveRange(rubrics);

                    var calendar = await _context.Calendars.FirstOrDefaultAsync(x => x.SectionId == sectionId && x.Title == homework.Title && x.DateBegin == homework.DateBegin);
                    if (calendar != null)
                    {
                        _context.Calendars.Remove(calendar);
                    }

                    var annoucement = await _context.SectionAnnouncements.FirstOrDefaultAsync(x => x.HomeworkId == homework.Id);
                    if (annoucement != null)
                    {
                        _context.SectionAnnouncements.Remove(annoucement);
                    }
                }

                _context.Homeworks.RemoveRange(homeworks);
                await _context.SaveChangesAsync();

                return Ok($"{homeworks.Count()} tareas borradas.");
            }
            catch (Exception)
            {
                return BadRequest("Ocurrió un error.");
            }
        }

        [HttpGet("actividades/examenes/borrar/seccion/{sectionId}")]
        public async Task<IActionResult> DeleteExamSection(Guid sectionId)
        {
            try
            {
                var exams = await _context.VExams.Where(x => x.Content.SectionId == sectionId).ToListAsync();

                foreach (var exam in exams)
                {
                    var examId = exam.Id;

                    var feedbacks = await _context.VExamFeedbacks.Where(x => x.VExamId == examId).ToListAsync();
                    _context.VExamFeedbacks.RemoveRange(feedbacks);

                    var announcements = await _context.SectionAnnouncements.Where(x => x.VExamId == examId).ToListAsync();
                    _context.SectionAnnouncements.RemoveRange(announcements);

                    var calendars = await _context.Calendars.Where(x => x.Url.Contains(exam.Id.ToString())).ToListAsync();
                    _context.Calendars.RemoveRange(calendars);

                    var examelements = await _context.Elements.Where(x => x.VExamDetail.VExamId == examId).ToListAsync();
                    _context.Elements.RemoveRange(examelements);

                    var logs = await _context.QualificationLogs.Where(x => x.VExamDetail.VExamId == examId).ToListAsync();
                    _context.QualificationLogs.RemoveRange(logs);

                    var examDetails = await _context.VExamDetails.Where(x => x.ExamResolution.ExamStudent.VExamId == examId).ToListAsync();
                    _context.VExamDetails.RemoveRange(examDetails);

                    var examResolutions = await _context.ExamResolutions.Where(x => x.ExamStudent.VExamId == examId).ToListAsync();
                    _context.ExamResolutions.RemoveRange(examResolutions);

                    var examStudents = await _context.VExamStudents.Where(x => x.VExamId == examId).ToListAsync();
                    _context.VExamStudents.RemoveRange(examStudents);

                    var recoveries = await _context.RecoveryExamStudents.Where(x => x.ExamId == examId).ToListAsync();
                    _context.RecoveryExamStudents.RemoveRange(recoveries);

                    var segments = await _context.ExamSegments.Where(x => x.VExamId == examId).ToListAsync();
                    _context.ExamSegments.RemoveRange(segments);

                    var questions = await _context.VQuestions.Where(x => x.VExamId == examId).ToListAsync();

                    foreach (var question in questions)
                    {
                        var Alternatives = await _context.Alternatives.Where(x => x.VQuestionId == question.Id).ToListAsync();
                        _context.Alternatives.RemoveRange(Alternatives);

                        var SubQuestions = await _context.SubQuestions.Where(x => x.VQuestionId == question.Id).ToListAsync();
                        _context.SubQuestions.RemoveRange(SubQuestions);

                        var Numbers = await _context.Numbers.Where(x => x.VQuestionId == question.Id).ToListAsync();
                        _context.Numbers.RemoveRange(Numbers);

                        var choices = await _context.Choices.Where(x => x.GroupChoice.VQuestionId == question.Id).ToListAsync();
                        _context.Choices.RemoveRange(choices);

                        var GroupChoices = await _context.GroupChoices.Where(x => x.VQuestionId == question.Id).ToListAsync();
                        _context.GroupChoices.RemoveRange(GroupChoices);

                        var SubImagens = await _context.SubImages.Where(x => x.VQuestionId == question.Id).ToListAsync();
                        _context.SubImages.RemoveRange(SubImagens);

                        var AlternativeCalculateds = await _context.CalculatedAlternatives.Where(x => x.VQuestionId == question.Id).ToListAsync();
                        _context.CalculatedAlternatives.RemoveRange(AlternativeCalculateds);

                        var Variables = await _context.Variables.Where(x => x.VQuestionId == question.Id).ToListAsync();
                        _context.Variables.RemoveRange(Variables);

                        var SubInputs = await _context.SubInputs.Where(x => x.VQuestionId == question.Id).ToListAsync();
                        _context.SubInputs.RemoveRange(SubInputs);

                        var details = await _context.QuestionRubricDetails.Where(x => x.QuestionRubric.VQuestionId == question.Id).ToListAsync();
                        _context.QuestionRubricDetails.RemoveRange(details);

                        var students = await _context.QuestionRubricStudents.Where(x => x.QuestionRubric.VQuestionId == question.Id).ToListAsync();
                        _context.QuestionRubricStudents.RemoveRange(students);

                        var questionRubrics = await _context.QuestionRubrics.Where(x => x.VQuestionId == question.Id).ToListAsync();
                        _context.QuestionRubrics.RemoveRange(questionRubrics);
                    }

                    _context.VQuestions.RemoveRange(questions);
                }

                _context.VExams.RemoveRange(exams);
                await _context.SaveChangesAsync();
                return Ok($"{exams.Count()} examenes borrados");
            }
            catch (Exception)
            {
                return BadRequest("Ocurrió un error.");
            }
        }

        [HttpGet("actividades/foros/borrar/seccion/{sectionId}")]
        public async Task<IActionResult> DeleteForumSection(Guid sectionId)
        {
            try
            {
                var childFiles = await _context.VForumChildFiles.Where(x => x.VForumChild.VForum.Content.SectionId == sectionId).ToListAsync();
                _context.VForumChildFiles.RemoveRange(childFiles);

                var children = await _context.VForumChildren.Where(x => x.VForum.Content.SectionId == sectionId).ToListAsync();
                _context.VForumChildren.RemoveRange(children);

                var files = await _context.VForumFiles.Where(x => x.VForum.Content.SectionId == sectionId).ToListAsync();
                _context.VForumFiles.RemoveRange(files);

                var forums = await _context.VForums.Where(x => x.Content.SectionId == sectionId).ToListAsync();
                _context.VForums.RemoveRange(forums);

                await _context.SaveChangesAsync();
                return Ok($"{forums.Count()} foros borrados.");
            }
            catch (Exception)
            {
                return BadRequest("Ocurrió un error.");
            }
        }

        [HttpGet("actividades/otros/borrar/seccion/{sectionId}")]
        public async Task<IActionResult> DeleteOthersSection(Guid sectionId)
        {
            try
            {
                var announcements = await _context.SectionAnnouncements.Where(x => x.SectionId == sectionId).ToListAsync();
                _context.SectionAnnouncements.RemoveRange(announcements);

                var calendars = await _context.Calendars.Where(x => x.SectionId == sectionId).ToListAsync();
                _context.Calendars.RemoveRange(calendars);

                var groupMessages = await _context.VMessageGroups.Where(x => x.VGroup.SectionId == sectionId).ToListAsync();
                _context.VMessageGroups.RemoveRange(groupMessages);

                var groupFiles = await _context.VGroupFiles.Where(x => x.VGroup.SectionId == sectionId).ToListAsync();
                _context.VGroupFiles.RemoveRange(groupFiles);

                var groupUsers = await _context.VGroupUsers.Where(x => x.VGroup.SectionId == sectionId).ToListAsync();
                _context.VGroupUsers.RemoveRange(groupUsers);

                var groups = await _context.VGroups.Where(x => x.SectionId == sectionId).ToListAsync();
                _context.VGroups.RemoveRange(groups);

                var vcRecs = await _context.VirtualClassRecordings.Where(x => x.VirtualClass.Content.SectionId == sectionId).ToListAsync();
                _context.VirtualClassRecordings.RemoveRange(vcRecs);

                var vcStudents = await _context.VirtualClassStudents.Where(x => x.VirtualClass.Content.SectionId == sectionId).ToListAsync();
                _context.VirtualClassStudents.RemoveRange(vcStudents);

                var vcLogs = await _context.VirtualClassLogs.Where(x => x.VirtualClass.Content.SectionId == sectionId).ToListAsync();
                _context.VirtualClassLogs.RemoveRange(vcLogs);

                var vcs = await _context.VirtualClass.Where(x => x.Content.SectionId == sectionId).ToListAsync();
                _context.VirtualClass.RemoveRange(vcs);

                var classes = await _context.Classes.Where(x => x.VirtualClassId != null && x.SectionId == sectionId).ToListAsync();
                foreach (var @class in classes)
                {
                    @class.VirtualClassId = null;
                }

                var otherQuaStudents = await _context.OtherQualificationStudents.Where(x => x.StudentSection.SectionId == sectionId).ToListAsync();
                _context.OtherQualificationStudents.RemoveRange(otherQuaStudents);

                var otherQuas = await _context.OtherQualifications.Where(x => x.SectionId == sectionId).ToListAsync();
                _context.OtherQualifications.RemoveRange(otherQuas);

                var messages = await _context.Messages.Where(x => x.Chat.SectionId == sectionId).ToListAsync();
                _context.Messages.RemoveRange(messages);

                var chats = await _context.Chats.Where(x => x.SectionId == sectionId).ToListAsync();
                _context.Chats.RemoveRange(chats);

                var resources = await _context.Resources.Where(x => x.Content.SectionId == sectionId).ToListAsync();
                _context.Resources.RemoveRange(resources);

                var readings = await _context.Readings.Where(x => x.Content.SectionId == sectionId).ToListAsync();
                _context.Readings.RemoveRange(readings);

                var contents = await _context.Contents.Where(x => x.SectionId == sectionId).ToListAsync();
                _context.Contents.RemoveRange(contents);

                await _context.SaveChangesAsync();
                return Ok($"Recursos borrados.");
            }
            catch (Exception)
            {
                return BadRequest("Ocurrió un error.");
            }
        }

        #endregion

        [HttpGet("examenes/corregir-calificacion/{examId}")]
        public async Task<IActionResult> FixScoreExams(Guid examId)
        {
            try
            {
                var exam = await _context.VExams.Where(x => x.Id == examId).FirstOrDefaultAsync();

                if (exam == null)
                {
                    return Ok("Examen no encontrado.");
                }

                var resolutions = await _context.ExamResolutions.Include(x => x.ExamStudent).Where(x => x.ExamStudent.VExamId == examId).ToListAsync();

                foreach (var resolution in resolutions)
                {
                    var examDetails = await _context.VExamDetails.Include(x => x.VQuestion).Where(x => x.ExamResolutionId == resolution.Id).OrderByDescending(x => x.PointsObtained).ToListAsync();
                    var questionsId = examDetails.Select(x => x.VQuestionId).ToList();

                    var examQuestions = await _context.VQuestions.Where(x => x.VExamId == resolution.ExamStudent.VExamId && questionsId.Any(y => y == x.Id)).ToListAsync();

                    decimal pointsObtained = 0;

                    for (var i = 0; i < examQuestions.Count; i++)
                    {
                        var question = examDetails.Where(x => x.VQuestionId == examQuestions[i].Id).First();
                        pointsObtained += question.PointsObtained;
                    }

                    resolution.Points = pointsObtained;
                    if (examQuestions.Count() == 0)
                    {
                        resolution.PointsBase20 = 0;
                    }
                    else
                    {
                        resolution.PointsBase20 = pointsObtained * 20 / examQuestions.Select(x => x.Value).Sum();
                    }
                }

                await _context.SaveChangesAsync();
                return Ok("Exámenes corregido");
            }
            catch (Exception e)
            {
                return Ok(e.Message);
            }
        }


        [HttpGet("examenes/recalificar/{examId}")]
        public async Task<IActionResult> ReRate(Guid examId)
        {
            try
            {
                var exam = await _context.VExams.Where(x => x.Id == examId).FirstOrDefaultAsync();

                if (exam == null)
                {
                    return Ok("Examen no encontrado.");
                }

                var resolutions = await _context.ExamResolutions.Include(x => x.ExamStudent).Where(x => x.ExamStudent.VExamId == examId).ToListAsync();

                foreach (var resolution in resolutions)
                {
                    var examDetails = await _context.VExamDetails.Include(x => x.VQuestion).Include(x => x.Elements).Where(x => x.ExamResolutionId == resolution.Id).OrderByDescending(x => x.PointsObtained).ToListAsync();
                    var questionsId = examDetails.Select(x => x.VQuestionId).ToList();

                    var examQuestions = await _context.VQuestions.Where(x => x.VExamId == resolution.ExamStudent.VExamId && questionsId.Any(y => y == x.Id)).ToListAsync();

                    decimal pointsObtained = 0;

                    for (var i = 0; i < examQuestions.Count; i++)
                    {
                        var examDetail = examDetails.Where(x => x.VQuestionId == examQuestions[i].Id).First();

                        switch (examDetail.VQuestion.Type)
                        {
                            case "EN":
                                break;
                            case "SC":
                            case "TF":
                                if (examDetail.Option != null)
                                {
                                    var alternative = await _context.Alternatives.FirstOrDefaultAsync(x => x.Id == Guid.Parse(examDetail.Option));
                                    if (alternative != null && alternative.IsValid)
                                    {
                                        examDetail.PointsObtained = examDetail.VQuestion.Value;
                                    }
                                    else
                                    {
                                        examDetail.PointsObtained = 0;
                                    }
                                }
                                break;
                            //case "MC":
                            //    examDetail.PointsObtained = 0;
                            //    var validanswers = 0;
                            //    var invalidanswers = 0;
                            //    var validPercentage = 0M;
                            //    var invalidPercentage = 0M;

                            //    var alternatives = await _context.Alternatives.Where(x => x.VQuestionId == examDetail.VQuestionId).ToListAsync();
                            //    if (examDetail.Elements.Count() > 0)
                            //    {
                            //        for (var k = 0; k < examDetail.Elements.Count; k++)
                            //        {
                            //            var alt = alternatives.Where(x => x.Id == Guid.Parse(examDetail.Elements.ElementAt(k).Option)).FirstOrDefault();
                            //            if (alt != null && alt.IsValid)
                            //            {
                            //                validanswers++;
                            //                validPercentage = validPercentage + alt.Percentage;
                            //            }
                            //            else
                            //            {
                            //                invalidanswers++;
                            //                invalidPercentage = invalidPercentage + (alt == null ? 0 : alt.Percentage);
                            //            }
                            //        }
                            //    }

                            //break;
                            case "PA":

                                examDetail.PointsObtained = 0;

                                var cont = 0;
                                var distractors = 0;
                                var subQuestions = await _context.SubQuestions.Where(x => x.VQuestionId == examDetail.VQuestionId).ToListAsync();
                                if (examDetail.Elements != null)
                                {
                                    for (var k = 0; k < subQuestions.Count; k++)
                                    {
                                        if (examDetail.Elements.ElementAt(k).Option != "" && examDetail.Elements.ElementAt(k).Option != "-" && Guid.Parse(examDetail.Elements.ElementAt(k).Option) == subQuestions[k].Id)
                                        {
                                            cont++;
                                        }
                                        if (string.IsNullOrWhiteSpace(subQuestions[k].Answer))
                                        {
                                            distractors++;
                                        }
                                    }
                                }

                                examDetail.PointsObtained = cont * (examDetail.VQuestion.Value) / (subQuestions.Count - distractors);

                                break;

                        }

                        if (examDetail.PointsObtained == 0)
                        {
                            examDetail.FeedbackObtained = examDetail.VQuestion.FeedbackLow;
                        }
                        else if (examDetail.PointsObtained == examDetail.VQuestion.Value)
                        {
                            examDetail.FeedbackObtained = examDetail.VQuestion.FeedbackHigh;
                        }
                        else
                        {
                            examDetail.FeedbackObtained = examDetail.VQuestion.FeedbackMedium;
                        }

                        pointsObtained += examDetail.PointsObtained;
                    }

                    resolution.Points = pointsObtained;
                    if (examQuestions.Count() == 0)
                    {
                        resolution.PointsBase20 = 0;
                    }
                    else
                    {
                        resolution.PointsBase20 = pointsObtained * 20 / examQuestions.Select(x => x.Value).Sum();
                    }
                }

                await _context.SaveChangesAsync();
                return Ok("Exámenes corregido");
            }
            catch (Exception e)
            {
                return Ok(e.Message);
            }
        }

        /// <summary>
        /// New patch
        /// </summary>
        /// <returns></returns>
        [HttpGet("videoconferencias/integracion")]
        public async Task<IActionResult> SetIntegration()
        {
            var vcs = await _context.VirtualClass.Where(x => x.Integration == 0).ToListAsync();
            var count = 0;
            foreach (var vc in vcs)
            {
                if (vc.Identifier == "1" && vc.JoinUrl != null && vc.JoinUrl.Contains("meet"))
                {
                    vc.Identifier = vc.RegisterUrl;
                    vc.Integration = Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.MEET;
                    count++;
                }
                else if (vc.Identifier != "0" && vc.JoinUrl != null && vc.JoinUrl.Contains("zoom.us"))
                {
                    vc.Integration = Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM;
                    count++;
                }
                else if (vc.Identifier != "0" && vc.JoinUrl == "")
                {
                    vc.Integration = Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX;
                    count++;
                }

                if (vc.Identifier == "0")
                {
                    vc.Identifier = null;
                    vc.Integration = Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.NONE;
                }
            }

            await _context.SaveChangesAsync();

            return Ok($"{count} vcs corregidas de {vcs.Count()}");
        }
        [HttpGet("videoconferencias/grabaciones")]
        public async Task<IActionResult> SetRecordings()
        {
            var recordings = await _context.VirtualClassRecordings.Where(x => x.DownloadUrl == null).ToListAsync();
            var count = 0;
            foreach (var recording in recordings)
            {
                recording.DownloadUrl = recording.PlayUrl;
                count++;
            }
            await _context.SaveChangesAsync();

            return Ok($"{count} grabaciones corregidas de {recordings.Count()}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>

        [HttpGet("examenes/producto/agregar-rubrica")]
        public async Task<IActionResult> SetRubric()
        {
            var questions = await _context.VQuestions.Include(x => x.QuestionRubrics).Where(x => x.Type == "EN").ToListAsync();

            var rubrics = new List<QuestionRubric>();

            var count1 = 0;

            foreach (var question in questions)
            {
                if (question.QuestionRubrics == null || question.QuestionRubrics.Count() == 0)
                {
                    var rubric = new QuestionRubric()
                    {
                        Description = "Total",
                        Score = question.Value,
                        VQuestionId = question.Id
                    };

                    count1++;

                    rubrics.Add(rubric);
                }
            }

            await _context.QuestionRubrics.AddRangeAsync(rubrics);

            await _context.SaveChangesAsync();

            rubrics = await _context.QuestionRubrics.ToListAsync();

            var examDetails = await _context.VExamDetails.Include(x => x.QuestionRubricStudents).Where(x => x.VQuestion.Type == "EN").ToListAsync();

            var rubricStudents = new List<QuestionRubricStudent>();

            var count2 = 0;

            foreach (var detail in examDetails)
            {
                if (detail.QuestionRubricStudents == null || detail.QuestionRubricStudents.Count() == 0)
                {
                    var rubricStudent = new QuestionRubricStudent()
                    {
                        QuestionRubricId = rubrics.First(x => x.VQuestionId == detail.VQuestionId).Id,
                        Score = detail.PointsObtained,
                        VExamDetailId = detail.Id
                    };

                    count2++;

                    rubricStudents.Add(rubricStudent);
                }
            }

            await _context.QuestionRubricStudents.AddRangeAsync(rubricStudents);

            await _context.SaveChangesAsync();

            return Ok($"{count1} rúbricas creadas, {count2} rúbricas asignadas a respuestas");
        }

        [HttpGet("videoconferencias/integracion/multiple")]
        public async Task<IActionResult> SetSiteName()
        {

            ///
            /// pmesut
            /// unsch
            /// unf
            ///

            var credentials = await _context.VirtualClassCredentials.ToListAsync();

            foreach (var credential in credentials)
            {
                if (Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.HasZoom())
                {
                    credential.Site = "1";
                }

                if (Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.HasWebex())
                {
                    credential.Site = "2";
                }

                if (Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.HasMeet())
                {
                    credential.Site = "3";
                }
                if (Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.HasBBB())
                {
                    credential.Site = "4";
                }
            }

            await _context.SaveChangesAsync();

            return Ok(credentials.Count());
        }

        [HttpGet("examenes/producto/multiples-archivos")]
        public async Task<IActionResult> SetFiles()
        {
            var details = await _context.VExamDetails.Where(x => x.FileUrl != null).ToListAsync();
            var elements = new List<Element>();

            for (var i = 0; i < details.Count; i++)
            {
                elements.Add(new Element()
                {
                    VExamDetailId = details[i].Id,
                    Option = details[i].FileUrl,
                    Index = 0
                });

                details[i].FileUrl = null;
            }

            await _context.Elements.AddRangeAsync(elements);

            await _context.SaveChangesAsync();

            return Ok($"{details.Count} archivos corregidos");
        }

        [HttpGet("actualizar-utc")]
        public async Task<IActionResult> UTCUpdate()
        {
            try
            {
                var calendars = await _context.Calendars.ToListAsync();

                for (var i = 0; i < calendars.Count; i++)
                {
                    calendars[i].DateBegin = calendars[i].DateBegin.AddHours(5);
                    if (calendars[i].DateEnd.HasValue)
                        calendars[i].DateEnd = calendars[i].DateEnd.Value.AddHours(5);
                }

                var consults = await _context.Consults.ToListAsync();

                for (var i = 0; i < consults.Count; i++)
                {
                    if (consults[i].DateCreated.HasValue)
                        consults[i].DateCreated = consults[i].DateCreated.Value.AddHours(5);
                }

                var contests = await _context.Contests.ToListAsync();

                for (var i = 0; i < contests.Count; i++)
                {
                    contests[i].InscriptionStart = contests[i].InscriptionStart.AddHours(5);
                    contests[i].InscriptionEnd = contests[i].InscriptionEnd.AddHours(5);
                    contests[i].PublishDate = contests[i].PublishDate.AddHours(5);
                }

                var contestStudents = await _context.ContestStudents.ToListAsync();

                for (var i = 0; i < contestStudents.Count; i++)
                {
                    if (contestStudents[i].ApprobedDatetime.HasValue)
                        contestStudents[i].ApprobedDatetime = contestStudents[i].ApprobedDatetime.Value.AddHours(5);
                }

                var forums = await _context.VForums.ToListAsync();

                for (var i = 0; i < forums.Count; i++)
                {
                    forums[i].DateBegin = forums[i].DateBegin.AddHours(5);
                    forums[i].DateEnd = forums[i].DateEnd.AddHours(5);
                }

                var forumChildren = await _context.VForumChildren.ToListAsync();

                for (var i = 0; i < forumChildren.Count; i++)
                {
                    forumChildren[i].DateRegister = forumChildren[i].DateRegister.AddHours(5);
                    forumChildren[i].QualificationDate = forumChildren[i].QualificationDate.AddHours(5);
                }

                var generalAnnouncements = await _context.GeneralAnnouncements.ToListAsync();

                for (var i = 0; i < generalAnnouncements.Count; i++)
                {
                    generalAnnouncements[i].DateBegin = generalAnnouncements[i].DateBegin.AddHours(5);
                    generalAnnouncements[i].DateEnd = generalAnnouncements[i].DateEnd.AddHours(5);
                }

                var groupFiles = await _context.VGroupFiles.ToListAsync();

                for (var i = 0; i < groupFiles.Count; i++)
                {
                    groupFiles[i].DateTime = groupFiles[i].DateTime.AddHours(5);
                }

                var homeworks = await _context.Homeworks.ToListAsync();

                for (var i = 0; i < homeworks.Count; i++)
                {
                    homeworks[i].DateBegin = homeworks[i].DateBegin.AddHours(5);
                    homeworks[i].DateEnd = homeworks[i].DateEnd.AddHours(5);
                }

                var homeworkStudents = await _context.HomeworkStudents.ToListAsync();

                for (var i = 0; i < homeworkStudents.Count; i++)
                {
                    homeworkStudents[i].Date = homeworkStudents[i].Date.AddHours(5);
                    if (homeworkStudents[i].QualificationDate.HasValue)
                        homeworkStudents[i].QualificationDate = homeworkStudents[i].QualificationDate.Value.AddHours(5);
                }

                var news = await _context.News.ToListAsync();

                for (var i = 0; i < news.Count; i++)
                {
                    news[i].DateTime = news[i].DateTime.AddHours(5);
                }

                var qualificationLogs = await _context.QualificationLogs.ToListAsync();

                for (var i = 0; i < qualificationLogs.Count; i++)
                {
                    qualificationLogs[i].DateTime = qualificationLogs[i].DateTime.AddHours(5);
                }

                var sectionAnnouncements = await _context.SectionAnnouncements.ToListAsync();

                for (var i = 0; i < sectionAnnouncements.Count; i++)
                {
                    sectionAnnouncements[i].DateBegin = sectionAnnouncements[i].DateBegin.AddHours(5);
                    sectionAnnouncements[i].DateEnd = sectionAnnouncements[i].DateEnd.AddHours(5);
                }

                var virtualClasses = await _context.VirtualClass.ToListAsync();

                for (var i = 0; i < virtualClasses.Count; i++)
                {
                    virtualClasses[i].Start = virtualClasses[i].Start.AddHours(5);
                    virtualClasses[i].End = virtualClasses[i].End.AddHours(5);
                }

                var virtualClassDetails = await _context.VirtualClassDetails.ToListAsync();

                for (var i = 0; i < virtualClassDetails.Count; i++)
                {
                    virtualClassDetails[i].Start = virtualClassDetails[i].Start.AddHours(5);
                    virtualClassDetails[i].End = virtualClassDetails[i].End.AddHours(5);
                }

                var virtualClassLogs = await _context.VirtualClassLogs.ToListAsync();

                for (var i = 0; i < virtualClassLogs.Count; i++)
                {
                    virtualClassLogs[i].Start = virtualClassLogs[i].Start.AddHours(5);
                    virtualClassLogs[i].End = virtualClassLogs[i].End.AddHours(5);
                }

                var virtualClassRecordings = await _context.VirtualClassRecordings.ToListAsync();

                for (var i = 0; i < virtualClassRecordings.Count; i++)
                {
                    virtualClassRecordings[i].Start = virtualClassRecordings[i].Start.AddHours(5);
                    virtualClassRecordings[i].End = virtualClassRecordings[i].End.AddHours(5);
                }

                var examResolutions = await _context.ExamResolutions.ToListAsync();

                for (var i = 0; i < examResolutions.Count; i++)
                {
                    examResolutions[i].ReceivedDate = examResolutions[i].ReceivedDate.AddHours(5);
                    examResolutions[i].StartDate = examResolutions[i].StartDate.AddHours(5);
                }

                var exams = await _context.VExams.ToListAsync();

                for (var i = 0; i < exams.Count; i++)
                {
                    exams[i].DateBegin = exams[i].DateBegin.AddHours(5);
                    exams[i].DateEnd = exams[i].DateEnd.AddHours(5);
                }

                await _context.SaveChangesAsync();

                return Ok($"Fechas corregidas");
            }
            catch (Exception)
            {
                return Ok("Ocurrió un error.");
            }
        }





        #region excel
        /// <summary>
        /// Generación de excel para carga de alumnos en aula virtual no integrado
        /// </summary>
        /// <returns></returns>
        [HttpGet("generar-excel/laurassia/alumnos")]
        public async Task<IActionResult> ExcelStudents()
        {
            var students = await _context.Students.Select(x => new
            {
                psurname = x.User.PaternalSurname,
                msurname = x.User.MaternalSurname,
                names = x.User.Name,
                username = x.User.UserName
            }).ToListAsync();

            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            var package = new ExcelPackage();

            var nextRow = 1;

            var ws = package.Workbook.Worksheets.Add($"Alumnos");

            ws.Cells[$"A{nextRow}"].Value = "Correo";
            ws.Cells[$"B{nextRow}"].Value = "Apellido Paterno";
            ws.Cells[$"C{nextRow}"].Value = "Apellido Materno";
            ws.Cells[$"D{nextRow}"].Value = "Nombres";
            ws.Cells[$"E{nextRow}"].Value = "NombreUsuario";
            ws.Cells[$"F{nextRow}"].Value = "Contraseña";

            ws.Cells[$"A{nextRow}:F{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
            ws.Cells[$"A{nextRow}:F{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.LightSkyBlue);
            ws.Cells[$"A{nextRow}:F{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow}:F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            for (var i = 0; i < students.Count; i++)
            {
                nextRow++;

                ws.Cells[$"A{nextRow}"].Value = $"{students[i].username}@{CORE.Helpers.GeneralHelpers.GetTheme()}.edu.pe";
                ws.Cells[$"B{nextRow}"].Value = students[i].psurname;
                ws.Cells[$"C{nextRow}"].Value = students[i].msurname;
                ws.Cells[$"D{nextRow}"].Value = students[i].names;
                ws.Cells[$"E{nextRow}"].Value = students[i].username;
                ws.Cells[$"F{nextRow}"].Value = students[i].username;
            }

            ws.Cells[$"G1"].Value = "6d4ee98e-ee7a-42a3-9ab6-531cd9c8178d";
            ws.Cells[$"G1"].Style.Font.Color.SetColor(Color.White);
            ws.Column(7).Hidden = true;

            ws.DefaultColWidth = 0;

            ws.Column(1).Width = 25;
            ws.Column(2).Width = 25;
            ws.Column(3).Width = 25;
            ws.Column(4).Width = 25;
            ws.Column(5).Width = 25;
            ws.Column(6).Width = 25;

            return File(package.GetAsByteArray(), contentType, "Plantilla Alumnos.xlsx");
        }

        /// <summary>
        /// Generación de excel para carga de docentes en aula virtual no integrado
        /// </summary>
        /// <returns></returns>
        [HttpGet("generar-excel/laurassia/docentes")]
        public async Task<IActionResult> ExcelTeachers()
        {
            var teachers = await _context.Teachers.Select(x => new
            {
                psurname = x.User.PaternalSurname,
                msurname = x.User.MaternalSurname,
                names = x.User.Name,
                username = x.User.UserName
            }).ToListAsync();

            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            var package = new ExcelPackage();

            var nextRow = 1;

            var ws = package.Workbook.Worksheets.Add($"Docentes");

            ws.Cells[$"A{nextRow}"].Value = "Correo";
            ws.Cells[$"B{nextRow}"].Value = "Apellido Paterno";
            ws.Cells[$"C{nextRow}"].Value = "Apellido Materno";
            ws.Cells[$"D{nextRow}"].Value = "Nombres";
            ws.Cells[$"E{nextRow}"].Value = "NombreUsuario";
            ws.Cells[$"F{nextRow}"].Value = "Contraseña";

            ws.Cells[$"A{nextRow}:F{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
            ws.Cells[$"A{nextRow}:F{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.LightSkyBlue);
            ws.Cells[$"A{nextRow}:F{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow}:F{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            for (var i = 0; i < teachers.Count; i++)
            {
                nextRow++;

                ws.Cells[$"A{nextRow}"].Value = $"{teachers[i].username}@{CORE.Helpers.GeneralHelpers.GetTheme()}.edu.pe";
                ws.Cells[$"B{nextRow}"].Value = teachers[i].psurname;
                ws.Cells[$"C{nextRow}"].Value = teachers[i].msurname;
                ws.Cells[$"D{nextRow}"].Value = teachers[i].names;
                ws.Cells[$"E{nextRow}"].Value = teachers[i].username;
                ws.Cells[$"F{nextRow}"].Value = teachers[i].username;
            }

            ws.Cells[$"G1"].Value = "6d4ee98e-ee7a-42a3-9ab6-531cd9c8178d";
            ws.Cells[$"G1"].Style.Font.Color.SetColor(Color.White);
            ws.Column(7).Hidden = true;

            ws.DefaultColWidth = 0;

            ws.Column(1).Width = 25;
            ws.Column(2).Width = 25;
            ws.Column(3).Width = 25;
            ws.Column(4).Width = 25;
            ws.Column(5).Width = 25;
            ws.Column(6).Width = 25;

            return File(package.GetAsByteArray(), contentType, "Plantilla Docentes.xlsx");
        }

        /// <summary>
        /// Generación de excel para carga de cursos en aula virtual no integrado
        /// </summary>
        /// <returns></returns>
        [HttpGet("generar-excel/laurassia/cursos")]
        public async Task<IActionResult> ExcelCourses()
        {
            var courses = await _context.Courses.Select(x => new
            {
                code = x.Code,
                name = x.Name,
                area = x.Area.Name,
                faculty = x.Career.Faculty.Name,
                department = x.Career.Name,
                type = x.CourseType.Name,
                cycle = x.AcademicYearCourses.Select(y => y.AcademicYear).FirstOrDefault()
            }).ToListAsync();

            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            var package = new ExcelPackage();

            var nextRow = 1;

            var ws = package.Workbook.Worksheets.Add($"Cursos");

            ws.Cells[$"A{nextRow}"].Value = "Código";
            ws.Cells[$"B{nextRow}"].Value = "Nombre";
            ws.Cells[$"C{nextRow}"].Value = "Área";
            ws.Cells[$"D{nextRow}"].Value = "Facultad";
            ws.Cells[$"E{nextRow}"].Value = "Especialidad";
            ws.Cells[$"F{nextRow}"].Value = "Tipo";
            ws.Cells[$"G{nextRow}"].Value = "Ciclo";

            ws.Cells[$"A{nextRow}:G{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
            ws.Cells[$"A{nextRow}:G{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.LightSkyBlue);
            ws.Cells[$"A{nextRow}:G{nextRow}"].Style.Font.Bold = true;
            ws.Cells[$"A{nextRow}:G{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

            for (var i = 0; i < courses.Count; i++)
            {
                nextRow++;

                ws.Cells[$"A{nextRow}"].Value = courses[i].code;
                ws.Cells[$"B{nextRow}"].Value = courses[i].name;
                ws.Cells[$"C{nextRow}"].Value = courses[i].area;
                ws.Cells[$"D{nextRow}"].Value = courses[i].faculty;
                ws.Cells[$"E{nextRow}"].Value = courses[i].department;
                ws.Cells[$"F{nextRow}"].Value = courses[i].type.Trim().ToUpper() == "OBLIGATORIO" ? 1 : 0;
                ws.Cells[$"G{nextRow}"].Value = courses[i].cycle;
            }

            ws.Cells[$"I1"].Value = "27bb888d-ec35-4fd7-81ea-a72a8d72af92";
            ws.Cells[$"I1"].Style.Font.Color.SetColor(Color.White);
            ws.Column(8).Hidden = true;

            ws.DefaultColWidth = 0;

            ws.Column(1).Width = 25;
            ws.Column(2).Width = 25;
            ws.Column(3).Width = 25;
            ws.Column(4).Width = 25;
            ws.Column(5).Width = 25;
            ws.Column(6).Width = 25;
            ws.Column(7).Width = 25;

            return File(package.GetAsByteArray(), contentType, "Plantilla Cursos.xlsx");
        }

        /// <summary>
        /// Generación de excel para carga de secciones en aula virtual no integrado
        /// </summary>
        /// <returns></returns>
        [HttpGet("generar-excel/laurassia/secciones")]
        public async Task<IActionResult> ExcelSections()
        {
            try
            {
                var teacherSections = await _context.TeacherSections.Where(x => x.Section.CourseTerm.Term.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE).Select(x => new
                {
                    sectionCode = x.Section.Code,
                    courseCode = x.Section.CourseTerm.Course.Code,
                    username = x.Teacher.User.UserName
                }).ToListAsync();

                var studentSections = await _context.StudentSections.Where(x => x.Section.CourseTerm.Term.Status == CORE.Helpers.ConstantHelpers.TERM_STATES.ACTIVE).Select(x => new
                {
                    sectionCode = x.Section.Code,
                    courseCode = x.Section.CourseTerm.Course.Code,
                    username = x.Student.User.UserName
                }).ToListAsync();

                var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
                var package = new ExcelPackage();

                var nextRow = 1;

                var ws = package.Workbook.Worksheets.Add($"Secciones");

                ws.Cells[$"A{nextRow}"].Value = "Código Sección";
                ws.Cells[$"B{nextRow}"].Value = "Código Curso";
                ws.Cells[$"C{nextRow}"].Value = "Código Usuario";

                ws.Cells[$"A{nextRow}:C{nextRow}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                ws.Cells[$"A{nextRow}:C{nextRow}"].Style.Fill.BackgroundColor.SetColor(Color.LightSkyBlue);
                ws.Cells[$"A{nextRow}:C{nextRow}"].Style.Font.Bold = true;
                ws.Cells[$"A{nextRow}:C{nextRow}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                for (var i = 0; i < teacherSections.Count; i++)
                {
                    nextRow++;

                    ws.Cells[$"A{nextRow}"].Value = teacherSections[i].sectionCode;
                    ws.Cells[$"B{nextRow}"].Value = teacherSections[i].courseCode;
                    ws.Cells[$"C{nextRow}"].Value = teacherSections[i].username;
                }

                for (var i = 0; i < studentSections.Count; i++)
                {
                    nextRow++;

                    ws.Cells[$"A{nextRow}"].Value = studentSections[i].sectionCode;
                    ws.Cells[$"B{nextRow}"].Value = studentSections[i].courseCode;
                    ws.Cells[$"C{nextRow}"].Value = studentSections[i].username;
                }

                ws.Cells[$"D1"].Value = "690a3115-657e-46c1-b3e7-8872cdc7a38b";
                ws.Cells[$"D1"].Style.Font.Color.SetColor(Color.White);
                ws.Column(4).Hidden = true;

                ws.DefaultColWidth = 0;

                ws.Column(1).Width = 25;
                ws.Column(2).Width = 25;
                ws.Column(3).Width = 25;

                return File(package.GetAsByteArray(), contentType, "Plantilla Secciones.xlsx");
            }
            catch (Exception e)
            {
                return BadRequest(e);
            }
        }

        #endregion excel
    }
}
