// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.LAURASSIA.Extensions;
using AKDEMIC.LAURASSIA.ViewModels.Evaluations;
using AKDEMIC.LAURASSIA.ViewModels.Unit;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AKDEMIC.LAURASSIA.Controllers
{
    [Route("test")]
    public class TestController : BaseController
    {
        public TestController(
            AkdemicContext context,
            IActionContextAccessor accessor,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IWebHostEnvironment hostingEnvironment,
            UserManager<ApplicationUser> userManager) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
        }

        private string GetQuestionType(string qtype)
        {
            var result = "";
            if (qtype == "MC") result = _sharedLocalizer["EvaluationAddQuestionsLabelMCOption"];
            else if (qtype == "SC") result = _sharedLocalizer["EvaluationAddQuestionsLabelSCOption"];
            else if (qtype == "TF") result = _sharedLocalizer["EvaluationAddQuestionsLabelTrueorFalse"];
            else if (qtype == "PA") result = _sharedLocalizer["EvaluationAddQuestionsLabelPairing"];
            else if (qtype == "NU") result = _sharedLocalizer["Numeric"];
            else if (qtype == "LW") result = _sharedLocalizer["LostWord"];
            else if (qtype == "DT") result = _sharedLocalizer["DragDropOverText"];
            else if (qtype == "DI") result = _sharedLocalizer["DragDropOverImage"];
            else if (qtype == "CA") result = _sharedLocalizer["Calculated"];
            else if (qtype == "IE") result = _sharedLocalizer["DragDropTextOverImage"];
            else if (qtype == "EN") result = _sharedLocalizer["Essay"];
            else result = "";
            return result;
        }

        /// <summary>
        /// perfil
        /// </summary>
        /// <returns></returns>
        [HttpGet("usuario/perfil")]
        public async Task<IActionResult> Profile()
        {
            #region get test data

            var listStudents = await _context.StudentSections.Where(x => x.SectionId == new Guid("9fb9a112-e4a6-4a01-a54e-8c4264aa430a")).Select(x => x.Student.UserId).ToListAsync();

            if (listStudents.Count() == 0)
            {
                return Ok("No hay alumnos para probar.");
            }

            var random = new Random();

            var u = listStudents[random.Next(0, listStudents.Count())];

            #endregion

            var result = await _context.Users
                .Select(x => new
                {
                    id = x.Id,
                    firstName = x.Name,
                    firstSurname = x.PaternalSurname,
                    secondSurname = x.MaternalSurname,
                    birthday = x.BirthDate,
                    code = x.UserName,
                    email = x.Email
                }).FirstOrDefaultAsync(x => x.id == u);
            return new JsonResult(result);
        }

        /// <summary>
        /// Obtener recursos de un contenido
        /// </summary>
        /// <returns></returns>
        [HttpGet("alumno/unidades/cargar-recursos")]
        public async Task<IActionResult> LoadResources()
        {
            #region get test data

            var listContents = await _context.Contents.Select(x => x.Id).ToListAsync();

            if (listContents.Count() == 0)
            {
                return Ok("No hay contenidos para probar.");
            }

            var random = new Random();

            var id = listContents[random.Next(0, listContents.Count())];

            #endregion

            try
            {
                var resources = await _context.Resources.Where(x => x.ContentId == id).Select(z => new ActivityViewModel
                {
                    Id = z.Id,
                    Url = z.Url,
                    Type = z.Type,
                    Name = z.Name,
                    SectionId = z.Content.SectionId,
                    ContentId = z.ContentId,
                    Activity = "unit",
                    Show = z.Show,
                    Date = z.CreatedAt,
                    Owner = false
                }).ToListAsync();

                var forums = await _context.VForums.Where(x => x.ContentId == id).Select(z => new ActivityViewModel
                {
                    Id = z.Id,
                    Name = z.Name,
                    SectionId = z.Content.SectionId,
                    ContentId = z.ContentId,
                    Activity = "forum",
                    Show = z.Show,
                    Date = z.DateBegin,
                    Owner = false
                }).ToListAsync();

                var homeworks = await _context.Homeworks.Where(x => x.ContentId == id).Select(z => new ActivityViewModel
                {
                    Id = z.Id,
                    Name = z.Title,
                    SectionId = z.Content.SectionId,
                    ContentId = z.ContentId,
                    Activity = "homework",
                    Show = z.Show,
                    Date = z.DateBegin,
                    Owner = false
                }).ToListAsync();

                var exams = await _context.VExams.Where(x => x.ContentId == id).Select(z => new ActivityViewModel
                {
                    Id = z.Id,
                    Name = z.Title,
                    SectionId = z.Content.SectionId,
                    ContentId = z.ContentId,
                    Activity = "exam",
                    Show = z.Show,
                    Date = z.DateBegin,
                    Owner = false
                }).ToListAsync();
                var readings = await _context.Readings.Where(x => x.ContentId == id).Select(z => new ActivityViewModel
                {
                    Id = z.Id,
                    Name = z.Title,
                    SectionId = z.Content.SectionId,
                    ContentId = z.ContentId,
                    Activity = "reading",
                    Show = z.Show,
                    Date = z.CreatedAt.Value,
                    Owner = false
                }).ToListAsync();
                var classes = await _context.VirtualClass.Where(x => x.ContentId == id).Select(z => new ActivityViewModel
                {
                    Id = z.Id,
                    Name = z.Name,
                    SectionId = z.Content.SectionId,
                    ContentId = z.ContentId,
                    GoogleId = z.RegisterUrl,
                    Activity = "class",
                    Show = z.Show,
                    Date = z.Start,
                    Owner = false
                }).ToListAsync();

                var activites = resources.Union(forums).Union(homeworks).Union(exams).Union(readings).Union(classes).OrderBy(x => x.Date).ToList();

                return Ok(activites);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        /// <summary>
        /// Obtener pregunta de un examen
        /// </summary>
        /// <returns></returns>        
        [HttpGet("alumno/examen/cargar-preguntas")]
        public async Task<IActionResult> LoadQuestions()
        {
            #region get test data

            var listStudents = await _context.StudentSections.Where(x => x.SectionId == new Guid("9fb9a112-e4a6-4a01-a54e-8c4264aa430a")).Select(x => x.Student.UserId).ToListAsync();

            if (listStudents.Count() == 0)
            {
                return Ok("No hay alumnos para probar.");
            }

            var random = new Random();

            var u = listStudents[random.Next(0, listStudents.Count())];
            var e = new Guid("08dabe86-af43-4034-8a01-06802f72ff61");

            #endregion

            var user = await _context.Users.Where(x => x.Id == u).FirstAsync();
            var p = false;
            var evaluation = await _context.VExams.Select(x => new
            {
                ExamId = x.Id,
                x.Content.SectionId,
                x.IsShuffle,
                x.QuestionLimit,
                x.DateEnd
            }).FirstOrDefaultAsync(x => x.ExamId == e);

            if (evaluation == null)
            {
                return new JsonResult(null);
            }

            #region data

            var data = _context.VQuestions.Where(x => x.VExamId == e).Select(x => new
            {
                QuestionId = x.Id,
                x.ExamSegmentId,
                x.Description,
                x.Value,
                x.Count,
                Duration = x.Duration == null ? (double?)null : x.Duration.Value.TotalMinutes,
                x.FeedbackHigh,
                x.FeedbackLow,
                x.FeedbackMedium,
                CreatedDate = x.CreatedAt.ToDefaultTimeZone(),
                ImageRoute = string.IsNullOrEmpty(x.ImageRoute) ? "" : $"/archivos/{x.ImageRoute}",
                x.Type,
                x.Format,
                x.W,
                x.H,
                x.A,
                x.RubricType,

                option = (Guid?)null,
                essay = (string)null,

                Rubrics = x.QuestionRubrics.Select(y => new
                {
                    id = y.Id,
                    score = y.Score,
                    deleted = false,
                    description = y.Description,
                    details = y.QuestionRubricDetails.OrderBy(z => z.Score).Select(z => new
                    {
                        id = z.Id,
                        score = z.Score,
                        deleted = false,
                        description = z.Description,
                        rubricItemId = z.QuestionRubricId
                    }).ToList()
                }).ToList(),
                Alternatives = x.Alternatives.Select(y => new
                {
                    AlternativeId = y.Id,
                    QuestionId = y.VQuestionId,
                    IsValid = y.IsValid,
                    y.Description,
                    y.Percentage,
                    y.Image
                }).ToList(),

                SubQuestions = x.SubQuestions.Select(y => new
                {
                    SubQuestionId = y.Id,
                    QuestionId = y.VQuestionId,
                    y.Description,
                    y.Answer,
                    isDistractor = string.IsNullOrWhiteSpace(y.Answer)
                }).ToList(),
                Numbers = x.Numbers.Select(y => new
                {
                    NumberId = y.Id
                }).ToList(),
                GroupChoices = x.GroupChoices.Select(y => new
                {
                    GroupChoiceId = y.Id,
                    y.Group,
                    Choices = y.Choices.Select(z => new
                    {
                        ChoiceId = z.Id,
                        z.GroupChoiceId,
                        z.Description
                    }).ToList(),
                }).ToList(),
                SubInputs = x.SubInputs.Select(y => new
                {
                    SubInputId = y.Id,
                    y.Answer,
                    y.X,
                    y.Y,
                    y.W,
                    y.H,
                    y.A
                }).ToList(),
                SubImagens = x.SubImagens.Select(y => new
                {
                    SubImageId = y.Id,
                    y.ImageRoute,
                    y.X,
                    y.Y,
                    y.W,
                    y.H,
                    y.A
                }).ToList(),
                AlternativesCalculated = x.AlternativesCalculated.Select(y => new
                {
                    AlternativeCalculatedId = y.Id,
                    y.Formula,
                    y.Error
                }).ToList(),
                VariablesCalculated = x.VariablesCalculated.Select(y => new
                {
                    VariablesCalculatedId = y.Id,
                    y.Max,
                    y.Min
                }).ToList(),
                Variables = x.Variables.Select(y => new
                {
                    VariableId = y.Id,
                    y.Min,
                    y.Max,
                    y.Name
                }).ToList(),
            }).ToList();

            #endregion

            #region dataclient

            var dataclient = data.Select(x => new
            {
                TypeName = GetQuestionType(x.Type),
                QuestionId = x.QuestionId,
                x.ExamSegmentId,
                x.Description,
                x.Value,
                x.Count,
                x.Duration,
                x.FeedbackHigh,
                x.FeedbackLow,
                x.FeedbackMedium,
                x.CreatedDate,
                x.ImageRoute,
                x.Type,
                x.Format,
                x.W,
                x.H,
                x.A,
                x.RubricType,
                x.Rubrics,
                #region  alternatives
                ValidAlternatives = x.Alternatives?.Count(t => t.IsValid),
                AlternativesNegativePercentage = x.Alternatives?.Count(t => t.Percentage < 0),
                Alternatives = evaluation.IsShuffle && x.Type != "TF" ? x.Alternatives?.Select(y => new
                {
                    AlternativeId = y.AlternativeId,
                    QuestionId = y.QuestionId,
                    IsValid = false,
                    y.Description,
                    y.Image
                }).Shuffle().ToList() : x.Alternatives?.Select(y => new
                {
                    AlternativeId = y.AlternativeId,
                    QuestionId = y.QuestionId,
                    IsValid = false,
                    y.Description,
                    y.Image
                }).ToList(),
                #endregion

                #region  subquestions
                SubQuestions = evaluation.IsShuffle ?
                      x.SubQuestions?.Select(y => new
                      {
                          SubQuestionId = y.SubQuestionId,
                          QuestionId = y.QuestionId,
                          y.Description,
                          y.Answer,
                          isDistractor = y.isDistractor
                      }).ToList()
                  :
                      x.SubQuestions?.Select(y => new
                      {
                          SubQuestionId = y.SubQuestionId,
                          QuestionId = y.QuestionId,
                          y.Description,
                          y.Answer,
                          isDistractor = y.isDistractor
                      }).ToList(),
                #endregion
                //nmubers
                Numbers = x.Numbers?.Select(y => new
                {
                    NumberId = y.NumberId,
                }).ToList(),
                #region  choices
                GroupChoices = evaluation.IsShuffle ?
                      x.GroupChoices?.Select(y => new
                      {
                          GroupChoiceId = y.GroupChoiceId,
                          y.Group,
                          Choice = "",
                          Choices = y.Choices?.Select(z => new
                          {
                              ChoiceId = z.ChoiceId,
                              z.GroupChoiceId,
                              z.Description
                          }).ToList(),
                      }).ToList()
                  :
                       x.GroupChoices?.Select(y => new
                       {
                           GroupChoiceId = y.GroupChoiceId,
                           y.Group,
                           Choice = "",
                           Choices = y.Choices?.Select(z => new
                           {
                               ChoiceId = z.ChoiceId,
                               z.GroupChoiceId,
                               z.Description
                           }).ToList(),
                       }).ToList(),
                #endregion
                #region  inputs
                SubInputs = evaluation.IsShuffle ?
                      x.SubInputs?.Select(y => new
                      {
                          SubInputId = y.SubInputId,
                          y.Answer,
                          y.X,
                          y.Y,
                          y.W,
                          y.H,
                          y.A
                      }).Shuffle().ToList()
                  :
                      x.SubInputs?.Select(y => new
                      {
                          SubInputId = y.SubInputId,
                          y.Answer,
                          y.X,
                          y.Y,
                          y.W,
                          y.H,
                          y.A
                      }).ToList(),
                #endregion
                #region subimages
                SubImagens = evaluation.IsShuffle ?
                      x.SubImagens?.Select(y => new
                      {
                          SubImageId = y.SubImageId,
                          y.ImageRoute,
                          y.X,
                          y.Y,
                          y.W,
                          y.H,
                          y.A,

                      }).Shuffle().ToList()
                  :
                      x.SubImagens?.Select(y => new
                      {
                          SubImageId = y.SubImageId,
                          y.ImageRoute,
                          y.X,
                          y.Y,
                          y.W,
                          y.H,
                          y.A
                      }).ToList(),
                #endregion
                #region alternatives calculated
                AlternativesCalculated = evaluation.IsShuffle ?
                      x.AlternativesCalculated?.Select(y => new
                      {
                          AlternativeCalculatedId = y.AlternativeCalculatedId,
                          y.Formula,
                          y.Error
                      }).Shuffle().ToList()
                  :
                      x.AlternativesCalculated?.Select(y => new
                      {
                          AlternativeCalculatedId = y.AlternativeCalculatedId,
                          y.Formula,
                          y.Error
                      }).ToList(),
                #endregion
                #region variables calculated
                VariablesCalculated = evaluation.IsShuffle ?
                      x.VariablesCalculated?.Select(y => new
                      {
                          VariablesCalculatedId = y.VariablesCalculatedId,
                          y.Max,
                          y.Min
                      }).Shuffle().ToList()
                  :
                       x.VariablesCalculated?.Select(y => new
                       {
                           VariablesCalculatedId = y.VariablesCalculatedId,
                           y.Max,
                           y.Min
                       }).ToList(),
                #endregion
                #region calculated
                Variables = evaluation.IsShuffle ?
                      x.Variables?.Select(y => new
                      {
                          VariableId = y.VariableId,
                          y.Min,
                          y.Max,
                          y.Name
                      }).Shuffle().ToList()
                  :
                       x.Variables?.Select(y => new
                       {
                           VariableId = y.VariableId,
                           y.Min,
                           y.Max,
                           y.Name
                       }).ToList(),
                #endregion
            }).OrderBy(x => x.CreatedDate).ToList();

            #endregion dataclient

            if (evaluation.DateEnd > DateTime.UtcNow || p)
            {
                var questions = data.Where(x => x.ExamSegmentId == null).Select(x => x.QuestionId).ToList();
                var segmentQuestions = data.Where(x => x.ExamSegmentId != null).GroupBy(x => x.ExamSegmentId).ToList();

                for (var i = 0; i < segmentQuestions.Count; i++)
                {
                    var count = segmentQuestions[i].Count();
                    var selectedQuestion = random.Next(0, count);
                    var id = segmentQuestions[i].ElementAt(selectedQuestion).QuestionId;

                    questions.Add(id);
                }

                dataclient = dataclient.Where(x => questions.Any(y => y == x.QuestionId)).ToList();
            }

            var questionsInTry = await _context.VExamDetails
                .Where(x => x.ExamResolution.ExamStudent.VExamId == e && x.StudentId == user.Id && x.ExamResolution.State == "NR")
                .Select(x => x.VQuestionId)
                .Distinct()
            .ToListAsync();

            if (((evaluation.DateEnd > DateTime.UtcNow) || p) && evaluation.IsShuffle)
            {

                if (questionsInTry.Count > 0)
                {
                    dataclient = dataclient.Where(x => questionsInTry.Contains(x.QuestionId)).Shuffle().ToList();
                }
                else
                {
                    dataclient = dataclient.Shuffle().ToList();
                }
            }

            if (((evaluation.DateEnd > DateTime.UtcNow) || p) && evaluation.QuestionLimit != null)
            {
                dataclient = dataclient.Take(evaluation.QuestionLimit.Value).ToList();
            }

            if (((evaluation.DateEnd > DateTime.UtcNow) || p) && questionsInTry.Count == 0)
            {
                var r = await _context.ExamResolutions.Where(x => x.ExamStudent.StudentId == user.Id && x.ExamStudent.VExamId == e).OrderByDescending(x => x.CreatedAt).FirstOrDefaultAsync();

                if (r != null)
                {
                    for (var i = 0; i < dataclient.Count; i++)
                    {
                        await _context.VExamDetails.AddAsync(new VExamDetail()
                        {
                            ExamResolutionId = r.Id,
                            VQuestionId = dataclient[i].QuestionId,
                            VExamId = e,
                            UpdatedAt = DateTime.UtcNow,
                            StudentId = user.Id
                        });
                        await _context.SaveChangesAsync();
                    }
                }
            }

            return Ok(dataclient);

        }

        /// <summary>
        /// enviar examen
        /// </summary>
        /// <returns></returns>
        [HttpGet("alumno/examen/finalizar")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> SaveProgress()
        {
            var now = DateTime.UtcNow;
            var e = new Guid("08dabe86-af43-4034-8a01-06802f72ff61");

            var listStudents = await _context.StudentSections.Where(x => x.SectionId == new Guid("9fb9a112-e4a6-4a01-a54e-8c4264aa430a")).Select(x => x.Student.UserId).ToListAsync();
            var random = new Random();
            var u = listStudents[random.Next(0, listStudents.Count())];

            var _questions = await _context.VQuestions.Where(x => x.VExamId == e).Select(x => new
            {
                id = x.Id,
                type = x.Type,
                alternatives = x.Alternatives.Select(y => y.Id).ToList()
            }).ToListAsync();

            var datavm = new Alldata()
            {
                Mode = true,
                e = e,
                r = null,
                data = _questions.Select(x => new TempEvaluationViewModel()
                {
                    Idquestion = x.id,
                    Option = x.alternatives.Count() > 0 ? x.alternatives[random.Next(0, x.alternatives.Count())].ToString() : null
                }).ToList()
            };

            var exam = await _context.VExams.Where(x => x.Id == datavm.e).Select(x => new
            {
                id = x.Id,
                attempts = x.Attempts,
                sectionId = x.Content.SectionId,
                dateEnd = x.DateEnd,
                duration = x.LongTime
            }).FirstAsync();

            var examStudent = await _context.VExamStudents.Where(x => x.VExamId == datavm.e && x.StudentId == u).Include(x => x.ExamResolutions).FirstOrDefaultAsync();

            if (examStudent == null)
            {
                examStudent = new VExamStudent
                {
                    VExamId = datavm.e.Value,
                    StudentId = u,
                };
                await _context.VExamStudents.AddAsync(examStudent);
            }

            if (exam.attempts > 0 && examStudent.ExamResolutions?.Count(x => x.State != "DE" && x.State != "NR" && x.Id != datavm.r) >= exam.attempts)
            {
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Body = "Ha llegado al límite de intentos de la evaluación.",
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value,
                    Url = Url.Action("Index", "Qualification", new { s = exam.sectionId }),
                });
            }

            examStudent.State = "RA";

            var examResolution = await _context.ExamResolutions.Where(x => x.Id == datavm.r).FirstOrDefaultAsync();

            if (examResolution == null)
            {
                examResolution = new ExamResolution
                {
                    ExamStudentId = examStudent.Id,
                    IpAddress = GetRequestIP(),
                    StartDate = now
                };
                await _context.ExamResolutions.AddAsync(examResolution);
            }

            examResolution.State = datavm.Mode ? "RF" : "NR";
            examResolution.ReceivedDate = now;
            examResolution.Duration = now.Subtract(examResolution.StartDate);

            if (exam.dateEnd.AddMinutes(5) < now)
            {
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Body = "El tiempo de evaluación ha finalizado.",
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value,
                    Url = Url.Action("Index", "Qualification", new { s = exam.sectionId }),
                });
            }

            var PuntajexPregunta = new List<float>();

            float puntajeTotal = 0;

            var vexamDetails = await _context.VExamDetails.Include(x => x.Elements).Where(x => x.ExamResolutionId == examResolution.Id).ToListAsync();

            try
            {
                if (vexamDetails.Count() == 0)
                {
                    vexamDetails = new List<VExamDetail>();
                }

                for (var k = 0; k < datavm.data.Count; k++)
                {
                    var tem = datavm.data[k];

                    var question = await _context.VQuestions.FirstOrDefaultAsync(x => x.Id == tem.Idquestion);
                    float puntaje = 0;

                    var detail = vexamDetails.FirstOrDefault(x => x.VQuestionId == tem.Idquestion.Value);

                    if (detail == null)
                    {
                        detail = new VExamDetail();
                        await _context.VExamDetails.AddAsync(detail);
                    }
                    else
                    {
                        if (tem.Type != "EN")
                        {
                            _context.Elements.RemoveRange(detail.Elements);
                        }
                    }

                    if (detail.Elements == null)
                    {
                        detail.Elements = new List<Element>();
                    }

                    detail.VExamId = datavm.e.Value;
                    detail.StudentId = u;
                    detail.VQuestionId = tem.Idquestion.Value;
                    detail.Type = tem.Type;
                    detail.UpdatedAt = now;
                    detail.ExamResolutionId = examResolution.Id;

                    #region tipos de pregunta
                    var validanswers = 0;
                    var invalidanswers = 0;
                    if (tem.Type == "SC")
                    {
                        if (tem.Option != null && tem.Option != "" && tem.Option != "-")
                        {
                            var alternative = await _context.Alternatives.FirstOrDefaultAsync(x => x.Id == Guid.Parse(tem.Option));
                            if (alternative.IsValid)
                            {
                                puntaje = (float)(question.Value);
                            }

                        }
                        detail.Option = tem.Option;
                    }
                    if (tem.Type == "TF")
                    {
                        if (tem.Option != null && tem.Option != "" && tem.Option != "-")
                        {
                            var alternative = _context.Alternatives.FirstOrDefault(x => x.Id == Guid.Parse(tem.Option));
                            if (alternative.IsValid)
                            {
                                puntaje = (float)(question.Value);
                            }

                        }
                        detail.Option = tem.Option;
                    }
                    #endregion

                    #region feedback MC
                    var feedbackquestion = "";
                    if (puntaje == 0 && tem.Type != "MC")
                    {
                        feedbackquestion = question.FeedbackLow;
                    }
                    else if (puntaje == (float)question.Value && tem.Type != "MC")
                    {
                        feedbackquestion = question.FeedbackHigh;
                    }
                    else if (tem.Type != "MC")
                    {
                        feedbackquestion = question.FeedbackMedium;
                    }
                    else if (tem.Type == "MC" && validanswers == tem.Elements?.Count && invalidanswers == 0)
                    {
                        feedbackquestion = question.FeedbackHigh;
                    }
                    else if (tem.Type == "MC" && validanswers > 0 && validanswers <= tem.Elements?.Count && validanswers >= invalidanswers)
                    {
                        feedbackquestion = question.FeedbackMedium;
                    }
                    else
                    {
                        feedbackquestion = question.FeedbackLow;
                    }
                    #endregion

                    puntajeTotal += puntaje;
                    {
                        detail.PointsObtained = (Decimal)puntaje;//puntos obtenidos de la pregunta
                        detail.MaxPoints = question.Value;//puntaje total del valor de la pregunta
                        detail.FeedbackObtained = feedbackquestion;
                        vexamDetails.Add(detail);
                    }
                }


                #region ExamResolution set
                var maxcalification = 20;
                var questions = await _context.VQuestions.Where(x => x.VExamId == exam.id).ToListAsync();
                var obtainedScore = 0M;
                var totalScore = 0M;
                foreach (var item in questions)
                {
                    var questiondetail = vexamDetails.Where(x => x.VQuestionId == item.Id).FirstOrDefault();
                    if (questiondetail != null)
                    {
                        obtainedScore += questiondetail.PointsObtained;
                        totalScore += questiondetail.MaxPoints;
                    }
                }

                examResolution.Points = obtainedScore;
                examResolution.PointsBase20 = (decimal)obtainedScore / totalScore * maxcalification;
                examResolution.MaxPoints = maxcalification;
                examResolution.ExamStudentId = examStudent.Id;

                #endregion ExamResolution set

                var feedbacks = await _context.VExamFeedbacks.Where(x => x.VExamId == exam.id).ToListAsync();

                var feedback = "";
                if (feedbacks != null)
                {
                    foreach (var fb in feedbacks)
                    {
                        var value = examResolution.PointsBase20;
                        if (value >= fb.Start && value <= fb.End)
                        {
                            feedback = fb.Text;
                        }
                    }
                }

                var section = _context.Sections.FirstOrDefault(x => x.Id == exam.sectionId);
                await _context.SaveChangesAsync();
                Response.Cookies.Delete("ExamState");
                return new JsonResult(new
                {
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Puntaje = !datavm.Mode ? "" : examResolution?.PointsBase20.ToString("0.00") ?? "",
                    Puntajes = !datavm.Mode ? null : PuntajexPregunta,
                    Body = !datavm.Mode ? "Su examen ha sido guardado con éxito." : _sharedLocalizer["SuccesSubmitEvaluationMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value,
                    Url = Url.Action("Index", "Qualification", new { s = exam.sectionId }),
                    Feedback = feedback
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Body = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value,
                });
            }
        }
    }
}
