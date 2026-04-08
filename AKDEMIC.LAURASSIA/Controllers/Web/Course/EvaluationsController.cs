// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.LAURASSIA.Attributes;
using AKDEMIC.LAURASSIA.Extensions;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.LAURASSIA.Services.ProctorU;
using AKDEMIC.LAURASSIA.ViewModels.Evaluations;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;

namespace AKDEMIC.LAURASSIA.Controllers.Web.Course
{
    [NoCacheAttribute]
    [Authorize]
    //[EnableCors("CorsPolicy")]
    [Route("web/evaluations")]
    public class EvaluationsController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly IProctorUService _proctorUService;

        public EvaluationsController(
            IStringLocalizer<SharedResource> sharedLocalizer,
            AkdemicContext context,
            IActionContextAccessor accessor,
            IProctorUService proctorUService,
            IOptions<CloudStorageCredentials> storageCredentials,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _storageCredentials = storageCredentials;
            _proctorUService = proctorUService;
        }

        #region v2

        [HttpGet("list")]
        public async Task<IActionResult> GetEvaluations(Guid s)
        {
            var query = _context.VExams.Where(x => x.Content.SectionId == s).AsNoTracking();

            if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
            {
                query = query.Where(x => x.Show);
                query = query.Where(x => x.VQuestions.Count() > 0);

                var now = DateTime.UtcNow;
                query = query.Where(x => x.DateEnd >= now && now >= x.DateBegin);
            }

            query = query.OrderBy(x => x.DateBegin);

            if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
            {
                var user = await GetCurrentUserAsync();
                var studentAttempts = await _context.ExamResolutions.Where(x => x.ExamStudent.StudentId == user.Id && x.ExamStudent.VExam.Content.SectionId == s && x.State != "DE").Select(x => x.ExamStudent.VExamId).ToListAsync();

                var data = await query.Select(x => new
                {
                    id = x.Id,
                    name = x.Title,
                    state = x.Show,
                    unit = x.Content.CourseUnit.Name,
                    attempts = x.Attempts == -1 ? -1 : x.Attempts - (studentAttempts.Where(y => y == x.Id).Count()),
                    isEnabled = x.Show,
                    end = x.DateEnd.ToDefaultTimeZone().ToString("dd MMMM yyyy HH:mm")
                }).ToListAsync();

                return Ok(data);
            }
            else
            {
                var data = await query.Select(x => new
                {
                    id = x.Id,
                    name = x.Title,
                    state = x.Show,
                    unit = x.Content.CourseUnit.Name,
                    attempts = x.Attempts,
                    isEnabled = x.Show,
                    end = x.DateEnd.ToDefaultTimeZone().ToString("dd MMMM yyyy HH:mm")
                }).ToListAsync();

                return Ok(data);
            }
        }

        #endregion v2

        #region Import Questions
        [HttpGet("tipos-pregunta/get")]
        public ActionResult GetQuestionTypes()
        {
            var list = new List<object>
            {
                new { id = "MC", text = _sharedLocalizer["EvaluationAddQuestionsLabelMCOption"].Value },
                new { id = "SC", text = _sharedLocalizer["EvaluationAddQuestionsLabelSCOption"].Value },
                new { id = "TF", text = _sharedLocalizer["EvaluationAddQuestionsLabelTrueorFalse"].Value },
                new { id = "PA", text = _sharedLocalizer["EvaluationAddQuestionsLabelPairing"].Value },
                new { id = "NU", text = _sharedLocalizer["Numeric"].Value },
                new { id = "LW", text = _sharedLocalizer["LostWord"].Value },
                //list.Add(new { id = "DT", text = _sharedLocalizer["DragDropOverText"].Value });
                //list.Add(new { id = "DI", text = _sharedLocalizer["DragDropOverImage"].Value });
                new { id = "CA", text = _sharedLocalizer["Calculated"].Value },
                //list.Add(new { id = "IE", text = _sharedLocalizer["DragDropTextOverImage"].Value });
                new { id = "EN", text = _sharedLocalizer["Essay"].Value }
            };

            return Ok(list);
        }

        [HttpGet("periodos")]
        public async Task<IActionResult> GetTerms()
        {
            var result = await _context.Terms.AsNoTracking().Where(x => x.Year >= 2020).Select(x => new
            {
                id = x.Id,
                text = x.Name
            }).OrderBy(x => x.text).ToListAsync();
            return Ok(result);
        }

        [HttpGet("buscar-preguntas/get")]
        public async Task<IActionResult> SearchQuestions(Guid? termId, Guid sectionId, Guid examId, Guid? examId2, string description, string type)
        {
            var query = _context.VQuestions.AsNoTracking();

            var user = await GetCurrentUserAsync();

            query = query.Where(x => x.VExam.Content.Section.TeacherSections.Any(y => y.Teacher.UserId == user.Id));

            query = query.Where(x => x.VExamId != examId);

            if (termId.HasValue)
            {
                query = query.Where(x => x.VExam.Content.Section.CourseTerm.TermId == termId);
            }

            if (examId2.HasValue)
            {
                query = query.Where(x => x.VExam.Id == examId2);
            }

            if (!string.IsNullOrEmpty(description))
            {
                query = query.Where(x => x.Description.ToUpper().Contains(description.ToUpper()));
            }

            if (!string.IsNullOrEmpty(type))
            {
                query = query.Where(x => x.Type.ToUpper() == type.ToUpper());
            }

            var data = await query.OrderBy(x => x.CreatedAt).Select(x => new
            {
                Id = x.Id,
                x.ExamSegmentId,
                x.Description,
                x.Value,
                x.Count,
                x.FeedbackHigh,
                x.FeedbackLow,
                x.FeedbackMedium,
                CreatedDate = x.CreatedAt,
                x.ImageRoute,
                x.Type,
                x.Format,
                x.W,
                x.H,
                x.A,
                Alternatives = x.Alternatives.Select(y => new
                {
                    AlternativeId = y.Id,
                    QuestionId = y.VQuestionId,
                    IsValid = y.IsValid,
                    y.Description,
                    y.Percentage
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
            }).ToListAsync();

            #region dataclient

            var dataclient = data.Select(x => new
            {
                vistaprevia = true,
                preview = false,
                TypeName = GetQuestionType(x.Type),
                Id = x.Id,
                x.ExamSegmentId,
                x.Description,
                x.Value,
                x.Count,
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
                #region  alternatives
                ValidAlternatives = x.Alternatives?.Count(t => t.IsValid),
                AlternativesNegativePercentage = x.Alternatives?.Count(t => t.Percentage < 0),
                Alternatives = x.Alternatives?.Select(y => new
                {
                    AlternativeId = y.AlternativeId,
                    QuestionId = y.QuestionId,
                    IsValid = false,
                    y.Description
                }).ToList(),
                #endregion

                #region  subquestions
                SubQuestions = x.SubQuestions?.Select(y => new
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
                GroupChoices = x.GroupChoices?.Select(y => new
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
                SubInputs = x.SubInputs?.Select(y => new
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
                SubImagens = x.SubImagens?.Select(y => new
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
                AlternativesCalculated = x.AlternativesCalculated?.Select(y => new
                {
                    AlternativeCalculatedId = y.AlternativeCalculatedId,
                    y.Formula,
                    y.Error
                }).ToList(),
                #endregion
                #region variables calculated
                VariablesCalculated = x.VariablesCalculated?.Select(y => new
                {
                    VariablesCalculatedId = y.VariablesCalculatedId,
                    y.Max,
                    y.Min
                }).ToList(),
                #endregion
                #region calculated
                Variables = x.Variables?.Select(y => new
                {
                    VariableId = y.VariableId,
                    y.Min,
                    y.Max,
                    y.Name
                }).ToList(),
                #endregion
            }).OrderBy(x => x.CreatedDate).ToList();

            #endregion dataclient

            return Ok(dataclient);
        }

        [HttpPost("importar-pregunta")]
        public async Task<IActionResult> ImportQuestion(ImportQuestionsViewModel model)
        {
            var examStundent = await _context.VExamStudents.FirstOrDefaultAsync(x => x.VExamId == model.ExamId);

            if (examStundent != null)
            {
                return BadRequest();
            }

            var exam = await _context.VExams.Where(x => x.Id == model.ExamId).FirstAsync();

            for (var i = 0; i < model.QuestionIds.Count; i++)
            {
                var questionId = model.QuestionIds[i];

                var _question = await _context.VQuestions.Where(x => x.Id == questionId).FirstAsync();

                var question = new VQuestion()
                {
                    A = _question.A,
                    H = _question.H,
                    W = _question.W,
                    ImageRoute = _question.ImageRoute,
                    Count = _question.Count,
                    Description = _question.Description,
                    FeedbackHigh = _question.FeedbackHigh,
                    FeedbackLow = _question.FeedbackLow,
                    FeedbackMedium = _question.FeedbackMedium,
                    Format = _question.Format,
                    VExamId = model.ExamId,
                    Value = _question.Value,
                    Type = _question.Type,
                    Duration = _question.Duration,
                    RubricType = _question.RubricType
                };

                if (exam.TimePerQuestion)
                {
                    if (!question.Duration.HasValue)
                    {
                        question.Duration = TimeSpan.FromMinutes(1);
                    }
                }
                else
                {
                    question.Duration = null;
                }

                await _context.VQuestions.AddAsync(question);

                var alternatives = await _context.Alternatives.Where(x => x.VQuestionId == questionId).ToListAsync();

                foreach (var item in alternatives)
                {
                    var alternative = new Alternative()
                    {
                        Description = item.Description,
                        IsValid = item.IsValid,
                        VQuestionId = question.Id,
                        Percentage = item.Percentage,
                        Image = item.Image
                    };

                    await _context.Alternatives.AddAsync(alternative);
                }

                var SubQuestions = await _context.SubQuestions.Where(x => x.VQuestionId == questionId).ToListAsync();

                foreach (var item in SubQuestions)
                {
                    var subq = new SubQuestion()
                    {
                        Description = item.Description,
                        VQuestionId = question.Id,
                        Answer = item.Answer
                    };

                    await _context.SubQuestions.AddAsync(subq);
                }

                var Numbers = await _context.Numbers.Where(x => x.VQuestionId == questionId).ToListAsync();

                foreach (var item in Numbers)
                {
                    var num = new Number()
                    {
                        VQuestionId = question.Id,
                        Answer = item.Answer,
                        Error = item.Error
                    };

                    await _context.Numbers.AddAsync(num);
                }

                var SubImagens = await _context.SubImages.Where(x => x.VQuestionId == questionId).ToListAsync();

                foreach (var item in SubImagens)
                {
                    var subi = new SubImage()
                    {
                        A = item.A,
                        H = item.H,
                        W = item.W,
                        X = item.X,
                        Y = item.Y,
                        VQuestionId = question.Id,
                        ImageRoute = item.ImageRoute
                    };

                    await _context.SubImages.AddAsync(subi);
                }

                var SubInputs = await _context.SubInputs.Where(x => x.VQuestionId == questionId).ToListAsync();

                foreach (var item in SubInputs)
                {
                    var subi = new SubInput()
                    {
                        A = item.A,
                        H = item.H,
                        W = item.W,
                        X = item.X,
                        Y = item.Y,
                        VQuestionId = question.Id,
                        Answer = item.Answer
                    };

                    await _context.SubInputs.AddAsync(subi);
                }

                var AlternativeCalculateds = await _context.CalculatedAlternatives.Where(x => x.VQuestionId == questionId).ToListAsync();

                foreach (var item in AlternativeCalculateds)
                {
                    var ca = new CalculatedAlternative()
                    {
                        VQuestionId = question.Id,
                        Calification = item.Calification,
                        Error = item.Error,
                        Formula = item.Formula
                    };

                    await _context.CalculatedAlternatives.AddAsync(ca);
                }

                var Variables = await _context.Variables.Where(x => x.VQuestionId == questionId).ToListAsync();

                foreach (var item in Variables)
                {
                    var var = new Variable()
                    {
                        VQuestionId = question.Id,
                        Min = item.Min,
                        Max = item.Max,
                        Name = item.Name
                    };

                    await _context.Variables.AddAsync(var);
                }

                var GroupChoices = await _context.GroupChoices.Where(x => x.VQuestionId == questionId).ToListAsync();

                foreach (var item in GroupChoices)
                {
                    var gc = new GroupChoice()
                    {
                        VQuestionId = question.Id,
                        Group = item.Group
                    };

                    await _context.GroupChoices.AddAsync(gc);

                    var Choices = await _context.Choices.Where(x => x.GroupChoiceId == item.Id).ToListAsync();

                    foreach (var item2 in Choices)
                    {
                        var var = new Choice()
                        {
                            GroupChoiceId = gc.Id,
                            Description = item2.Description,
                            Selected = item2.Selected,
                        };

                        await _context.Choices.AddAsync(var);
                    }
                }



                var rubrics = await _context.QuestionRubrics.Where(x => x.VQuestionId == questionId).ToListAsync();

                foreach (var item in rubrics)
                {
                    var rubric = new QuestionRubric()
                    {
                        VQuestionId = question.Id,
                        Description = item.Description,
                        Score = item.Score
                    };

                    await _context.QuestionRubrics.AddAsync(rubric);

                    var rubricDetails = await _context.QuestionRubricDetails.Where(x => x.QuestionRubricId == item.Id).ToListAsync();

                    foreach (var item2 in rubricDetails)
                    {
                        var var = new QuestionRubricDetail()
                        {
                            QuestionRubricId = rubric.Id,
                            Score = item2.Score,
                            Description = item2.Description
                        };

                        await _context.QuestionRubricDetails.AddAsync(var);
                    }
                }
            }

            await _context.SaveChangesAsync();

            return Ok();
        }

        [HttpGet("buscar-examenes/get")]
        public async Task<IActionResult> SearchExams(Guid? termId, Guid? sectionId, Guid examId, string description)
        {
            var query = _context.VExams.AsNoTracking();

            var user = await GetCurrentUserAsync();

            query = query.Where(x => x.Content.Section.TeacherSections.Any(y => y.Teacher.UserId == user.Id));

            query = query.Where(x => x.Id != examId);

            if (termId.HasValue)
            {
                query = query.Where(x => x.Content.Section.CourseTerm.TermId == termId);
            }

            if (sectionId.HasValue)
            {
                query = query.Where(x => x.Content.SectionId == sectionId);
            }

            if (!string.IsNullOrEmpty(description))
            {
                query = query.Where(x => x.Title.ToUpper().Contains(description.ToUpper()));
            }

            var data = await query.OrderBy(x => x.DateBegin).Select(x => new
            {
                id = x.Id,
                description = x.Title,
                questions = x.VQuestions.Count(),
                section = x.Content.Section.Code,
                datetime = x.DateBegin.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm")
            }).ToListAsync();

            return Ok(data);
        }

        [HttpGet("buscar-examenes/secciones/get")]
        public async Task<IActionResult> SearchSections(Guid? termId)
        {
            var query = _context.Sections.AsNoTracking();

            var user = await GetCurrentUserAsync();

            query = query.Where(x => x.TeacherSections.Any(y => y.Teacher.UserId == user.Id));

            if (termId.HasValue)
            {
                query = query.Where(x => x.CourseTerm.TermId == termId);
            }

            var data = await query.Select(x => new
            {
                id = x.Id,
                text = $"{x.CourseTerm.Course.Code} {x.CourseTerm.Course.Name} {x.Code}"
            }).ToListAsync();

            return Ok(data);
        }

        [HttpPost("importar-examen/{fromExamId}/{toExamId}")]
        public async Task<IActionResult> ImportExam(Guid fromExamId, Guid toExamId)
        {
            var examStundent = await _context.VExamStudents.FirstOrDefaultAsync(x => x.VExamId == toExamId);

            if (examStundent != null)
            {
                return BadRequest();
            }

            var exam = await _context.VExams.Where(x => x.Id == toExamId).FirstAsync();

            var questions = await _context.VQuestions.Where(x => x.VExamId == fromExamId).ToListAsync();

            for (var i = 0; i < questions.Count; i++)
            {
                var _question = questions[i];
                var questionId = _question.Id;

                var question = new VQuestion()
                {
                    A = _question.A,
                    H = _question.H,
                    W = _question.W,
                    ImageRoute = _question.ImageRoute,
                    Count = _question.Count,
                    Description = _question.Description,
                    FeedbackHigh = _question.FeedbackHigh,
                    FeedbackLow = _question.FeedbackLow,
                    FeedbackMedium = _question.FeedbackMedium,
                    Format = _question.Format,
                    VExamId = toExamId,
                    Value = _question.Value,
                    Type = _question.Type,
                    RubricType = _question.RubricType
                };


                if (exam.TimePerQuestion)
                {
                    if (!question.Duration.HasValue)
                    {
                        question.Duration = TimeSpan.FromMinutes(1);
                    }
                }
                else
                {
                    question.Duration = null;
                }

                await _context.VQuestions.AddAsync(question);

                var alternatives = await _context.Alternatives.Where(x => x.VQuestionId == questionId).ToListAsync();

                foreach (var item in alternatives)
                {
                    var alternative = new Alternative()
                    {
                        Description = item.Description,
                        IsValid = item.IsValid,
                        VQuestionId = question.Id,
                        Percentage = item.Percentage,
                        Image = item.Image
                    };

                    await _context.Alternatives.AddAsync(alternative);
                }

                var SubQuestions = await _context.SubQuestions.Where(x => x.VQuestionId == questionId).ToListAsync();

                foreach (var item in SubQuestions)
                {
                    var subq = new SubQuestion()
                    {
                        Description = item.Description,
                        VQuestionId = question.Id,
                        Answer = item.Answer
                    };

                    await _context.SubQuestions.AddAsync(subq);
                }

                var Numbers = await _context.Numbers.Where(x => x.VQuestionId == questionId).ToListAsync();

                foreach (var item in Numbers)
                {
                    var num = new Number()
                    {
                        VQuestionId = question.Id,
                        Answer = item.Answer,
                        Error = item.Error
                    };

                    await _context.Numbers.AddAsync(num);
                }

                var SubImagens = await _context.SubImages.Where(x => x.VQuestionId == questionId).ToListAsync();

                foreach (var item in SubImagens)
                {
                    var subi = new SubImage()
                    {
                        A = item.A,
                        H = item.H,
                        W = item.W,
                        X = item.X,
                        Y = item.Y,
                        VQuestionId = question.Id,
                        ImageRoute = item.ImageRoute
                    };

                    await _context.SubImages.AddAsync(subi);
                }

                var SubInputs = await _context.SubInputs.Where(x => x.VQuestionId == questionId).ToListAsync();

                foreach (var item in SubInputs)
                {
                    var subi = new SubInput()
                    {
                        A = item.A,
                        H = item.H,
                        W = item.W,
                        X = item.X,
                        Y = item.Y,
                        VQuestionId = question.Id,
                        Answer = item.Answer
                    };

                    await _context.SubInputs.AddAsync(subi);
                }

                var AlternativeCalculateds = await _context.CalculatedAlternatives.Where(x => x.VQuestionId == questionId).ToListAsync();

                foreach (var item in AlternativeCalculateds)
                {
                    var ca = new CalculatedAlternative()
                    {
                        VQuestionId = question.Id,
                        Calification = item.Calification,
                        Error = item.Error,
                        Formula = item.Formula
                    };

                    await _context.CalculatedAlternatives.AddAsync(ca);
                }

                var Variables = await _context.Variables.Where(x => x.VQuestionId == questionId).ToListAsync();

                foreach (var item in Variables)
                {
                    var var = new Variable()
                    {
                        VQuestionId = question.Id,
                        Min = item.Min,
                        Max = item.Max,
                        Name = item.Name
                    };

                    await _context.Variables.AddAsync(var);
                }

                var GroupChoices = await _context.GroupChoices.Where(x => x.VQuestionId == questionId).ToListAsync();

                foreach (var item in GroupChoices)
                {
                    var gc = new GroupChoice()
                    {
                        VQuestionId = question.Id,
                        Group = item.Group
                    };

                    await _context.GroupChoices.AddAsync(gc);

                    var Choices = await _context.Choices.Where(x => x.GroupChoiceId == item.Id).ToListAsync();

                    foreach (var item2 in Choices)
                    {
                        var var = new Choice()
                        {
                            GroupChoiceId = gc.Id,
                            Description = item2.Description,
                            Selected = item2.Selected,
                        };

                        await _context.Choices.AddAsync(var);
                    }
                }

                var rubrics = await _context.QuestionRubrics.Where(x => x.VQuestionId == questionId).ToListAsync();

                foreach (var item in rubrics)
                {
                    var rubric = new QuestionRubric()
                    {
                        VQuestionId = question.Id,
                        Description = item.Description,
                        Score = item.Score
                    };

                    await _context.QuestionRubrics.AddAsync(rubric);

                    var rubricDetails = await _context.QuestionRubricDetails.Where(x => x.QuestionRubricId == item.Id).ToListAsync();

                    foreach (var item2 in rubricDetails)
                    {
                        var var = new QuestionRubricDetail()
                        {
                            QuestionRubricId = rubric.Id,
                            Score = item2.Score,
                            Description = item2.Description
                        };

                        await _context.QuestionRubricDetails.AddAsync(var);
                    }
                }
            }

            await _context.SaveChangesAsync();

            return Ok();
        }

        #endregion

        //Vista de crear examen de profesor
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("AddEvaluation")]
        public async Task<IActionResult> AddEvaluation(Guid s, Guid? e)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                var model = new NewExamViewModel();
                if (e.HasValue)
                {
                    var obj = await _context.VExams.FirstOrDefaultAsync(x => x.Id == e);
                    var examStudents = await _context.VExamStudents.Where(x => x.VExamId == e).CountAsync();
                    if (obj != null)
                    {
                        model.ExamId = obj.Id;
                        model.Title = obj.Title;
                        model.Description = obj.Description;
                        model.ContentId = obj.ContentId;
                        model.DateBegin = obj.DateBegin.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm");
                        model.DateEnd = obj.DateEnd.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm");
                        model.Minutes = (Int32)obj.LongTime.TotalMinutes;
                        model.Attempts = obj.Attempts;
                        model.Show = obj.Show;
                        model.TimePerQuestion = obj.TimePerQuestion;
                        model.IsShuffle = obj.IsShuffle;
                        model.CanEditDates = obj.DateEnd >= DateTime.UtcNow;
                        model.CanEdit = examStudents == 0 ? true : false;
                        return View(model);
                    }
                }
                model.CanEdit = true;
                model.CanEditDates = true;
                model.DateBegin = DateTime.UtcNow.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm");
                model.DateEnd = DateTime.UtcNow.ToDefaultTimeZone().AddDays(7).ToString("dd/MM/yyyy HH:mm");
                return View(model);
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
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("AddQuestions")]
        public async Task<IActionResult> AddQuestions(Guid s)
        {
            var user = await GetCurrentUserAsync();

            if (User.IsInRole(ConstantHelpers.ROLE_SUPERVISOR) || User.IsInRole(ConstantHelpers.ROLE_SUPER))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            if (await IsNotInSectionAsync(user.Id, s))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
            return View();
        }

        [HttpGet("Index")]
        public async Task<IActionResult> Index(Guid? e, Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                if (e == null)
                {
                    return RedirectToAction("Index", "Home");
                }

                if (User.IsInRole(ConstantHelpers.ROLE_TEACHER) || User.IsInRole(ConstantHelpers.ROLE_MANAGER) || User.IsInRole(ConstantHelpers.ROLE_MANAGER_LAURASSIA))
                {
                    return RedirectToAction("AddEvaluation", "Evaluations", new { s, e });
                }

                if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
                {
                    HttpContext.Response.Cookies.Append("ExamState", "OnProgress", new CookieOptions() { Expires = DateTime.UtcNow.ToDefaultTimeZone().AddMinutes(2.00) });
                    var evaluation = await _context.VExams.Where(x => x.Id == e.Value).Include(x => x.VQuestions).FirstOrDefaultAsync();
                    if (!evaluation.Show)
                    {
                        SweetMessage(MessageHelpers.MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], "La evaluación no se encuentra disponible");
                        return RedirectToAction("Index", "Home");
                    }
                    if (!(evaluation.DateBegin <= DateTime.UtcNow && DateTime.UtcNow <= evaluation.DateEnd))
                    {
                        SweetMessage(MessageHelpers.MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], "No se encuentra en el rango de tiempo para dar la evaluación");
                        return RedirectToAction("Index", "Home");
                    }

                    if (evaluation.DateEnd < DateTime.UtcNow)
                    {
                        SweetMessage(MessageHelpers.MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], "El tiempo de evaluación ha finalizado.");
                        return RedirectToAction("Index", "Home");
                    }
                    if (evaluation.VQuestions == null || evaluation.VQuestions.Count() < 0)
                    {
                        SweetMessage(MessageHelpers.MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], "El exámen no cuenta con preguntas.");
                        return RedirectToAction("Index", "Home");
                    }

                    var now = DateTime.UtcNow;

                    var examStudent = await _context.VExamStudents.Where(x => x.StudentId == user.Id && x.VExamId == e.Value).FirstOrDefaultAsync();

                    if (examStudent == null)
                    {
                        examStudent = new VExamStudent
                        {
                            VExamId = e.Value,
                            State = "NR",
                            StudentId = user.Id
                        };
                        await _context.VExamStudents.AddAsync(examStudent);
                    }

                    var tries = await _context.ExamResolutions.Where(x => x.ExamStudentId == examStudent.Id && x.State != "DE" && x.State != "NR").CountAsync();

                    if (evaluation.Attempts > 0 && tries >= evaluation.Attempts)
                    {
                        SweetMessage(MessageHelpers.MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], "Ha llegado al límite de intentos de la evaluación.");
                        return RedirectToAction("Index", "Home");
                    }

                    var examResolution = await _context.ExamResolutions.Where(x => x.ExamStudentId == examStudent.Id && x.State == "NR").FirstOrDefaultAsync();

                    if (examResolution == null)
                    {
                        examResolution = new ExamResolution
                        {
                            StartDate = now,
                            State = "NR",
                            ExamStudentId = examStudent.Id,
                            IpAddress = GetRequestIP()
                        };
                        await _context.ExamResolutions.AddAsync(examResolution);
                    }
                    else
                    {
                        examResolution = examStudent.ExamResolutions.OrderByDescending(x => x.StartDate).FirstOrDefault(x => x.State == "NR");
                    }

                    if (examResolution.StartDate.Add(evaluation.LongTime) < now)
                    {
                        examResolution.ReceivedDate = examResolution.StartDate.Add(evaluation.LongTime);
                        examResolution.State = "RF";
                        await _context.SaveChangesAsync();

                        return RedirectToAction("Index", "Evaluations", new { s, e });
                    }

                    await _context.SaveChangesAsync();

                    ViewBag.ResolutionId = examResolution.Id;

                    return View();
                }

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction("Index", "Home");
            }
        }
        //Vista de examenes en la seccion de alumno
        [HttpGet("ListAllTests")]
        public async Task<IActionResult> ListAllTests(Guid s)
        {
            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
            {
                return View(user);
            }
            else
            {
                return RedirectToAction("ListAllTestsProfessor", "Evaluations", new { s });
            }
        }
        //Vista de examenes en la seccion de profesor
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("ListAllTestsProfessor")]
        public async Task<IActionResult> ListAllTestsProfessor(Guid s)
        {
            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
            return View();
        }

        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        [HttpGet("ListExamAnswers")]
        public async Task<IActionResult> ListExamAnswers(Guid r, string st)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var s = await _context.ExamResolutions.Where(x => x.Id == r).Select(x => x.ExamStudent.VExam.Content.SectionId).FirstOrDefaultAsync();

                if (User.IsInRole(ConstantHelpers.ROLE_STUDENT) || User.IsInRole(ConstantHelpers.ROLE_TEACHER))
                {
                    if (await IsNotInSectionAsync(user.Id, s))
                    {
                        return RedirectToAction(nameof(HomeController.Index), "Home");
                    }
                }

                if (st == null)
                {
                    st = (await GetCurrentUserAsync()).Id;
                }

                var examR = await _context.ExamResolutions.Where(x => x.Id == r).Select(x => new ExamResolution
                {
                    Duration = x.Duration,
                    ExamStudentId = x.ExamStudentId,
                    Id = x.Id,
                    MaxPoints = x.MaxPoints,
                    ReceivedDate = x.ReceivedDate.ToDefaultTimeZone(),
                    StartDate = x.StartDate.ToDefaultTimeZone(),
                    State = x.State,
                    IpAddress = x.IpAddress,
                    ExamStudent = new VExamStudent
                    {
                        Student = new ApplicationUser
                        {
                            FullName = x.ExamStudent.Student.FullName
                        },
                        VExam = new VExam
                        {
                            DateEnd = x.ExamStudent.VExam.DateEnd
                        }
                    },
                    Points = x.Points,
                    PointsBase20 = x.PointsBase20
                }).FirstOrDefaultAsync();

                if (examR == null)
                {
                    return RedirectToAction("Index", "Course", new { s });
                }

                if (examR.ReceivedDate > examR.ExamStudent.VExam.DateEnd.AddMinutes(1))
                {
                    SweetMessage(MessageHelpers.MessageType.Info, "Atención", "El examen fue entregado fuera del plazo establecido.");
                }

                return View(examR);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageHelpers.MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["ScheduleIndexData"]);
                return Redirect(Request.Headers["Referer"].ToString());
            }
        }
        //----------------------------------------------------------------------------------------
        [HttpGet("GetExamDetail2")]
        public async Task<IActionResult> GetExamDetail2(Guid? e)
        {
            try
            {
                if (!e.HasValue)
                {
                    return Ok(new
                    {
                        Error = "Error",
                        DateBegin = DateTime.UtcNow.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        DateEnd = DateTime.UtcNow.ToDefaultTimeZone().AddDays(7).ToString("dd/MM/yyyy HH:mm")
                    });
                }

                var user = await GetCurrentUserAsync();

                var val2 = await _context.VExams.FirstOrDefaultAsync(x => x.Id == e);
                if (val2 == null)
                {
                    return BadRequest();
                }

                var data = await _context.VExams.Include(x => x.Content.CourseUnit).Where(x => x.Id == e).ToListAsync();
                var result = data.Select(x => new
                {
                    ExamId = x.Id,
                    x.Title,
                    Unit = x.Content.CourseUnit.Name,
                    UnitId = x.Content.CourseUnit.Id,
                    x.Description,
                    contentId = x.ContentId,
                    DateBegin = x.DateBegin.ToDefaultTimeZone().ToString("dddd") + " " + x.DateBegin.ToDefaultTimeZone().Day + " " + x.DateBegin.ToDefaultTimeZone().ToString("MMMM") + " , " + x.DateBegin.ToDefaultTimeZone().Year,
                    DateBeginO = x.DateBegin.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                    DateEnd = x.DateEnd.ToDefaultTimeZone().ToString("dddd") + " " + x.DateEnd.ToDefaultTimeZone().Day + " " + x.DateEnd.ToDefaultTimeZone().ToString("MMMM") + " , " + x.DateEnd.ToDefaultTimeZone().Year,
                    DateEndO = x.DateEnd.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                    LongTime = x.LongTime.ToString(),
                    x.Attempts,
                    Minutes = x.LongTime.TotalMinutes,
                    State = x.Show,
                    x.IsShuffle,
                    CanEditDates = x.DateEnd >= DateTime.UtcNow,
                    FeedBacksExam = GetFeedbackbyId(x.Id),
                    CanEditBeginDate = x.DateBegin > DateTime.UtcNow
                }).FirstOrDefault(x => x.ExamId == e);
                return new JsonResult(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageHelpers.MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["ScheduleIndexData"]);
                return new JsonResult(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"],
                    Body = _sharedLocalizer["ConexionErrorMessageAlert"],
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"]
                });
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("GetExamDetail")]
        public async Task<IActionResult> GetExamDetail(Guid? e)
        {
            try
            {
                if (!e.HasValue)
                {
                    return Ok(new
                    {
                        Error = "Error",
                        DateBegin = DateTime.UtcNow.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        DateEnd = DateTime.UtcNow.ToDefaultTimeZone().AddDays(7).ToString("dd/MM/yyyy HH:mm")
                    });
                }

                var query = await _context.VExams.AsNoTracking().Where(x => x.Id == e).Select(x => new
                {
                    ExamId = x.Id,
                    x.Title,
                    Unit = x.Content.CourseUnit.Name,
                    UnitId = x.Content.CourseUnit.Id,
                    x.Description,
                    contentId = x.ContentId,
                    DateBegin = x.DateBegin,
                    DateEnd = x.DateEnd,
                    LongTime = x.LongTime,
                    x.Attempts,
                    Minutes = x.LongTime.TotalMinutes,
                    x.Show,
                    x.IsShuffle,
                    x.QuestionPaging,
                    x.QuestionLimit,
                    x.GoBack,
                    x.TimePerQuestion,
                    recoveryStudents = x.RecoveryExamStudents.Select(y => y.StudentId).ToList(),
                    x.IsRecovery,
                    FeedBacksExam = x.VExamFeedback.Select(y => new FeedBackExam
                    {
                        Text = y.Text,
                        FeedBackExamId = y.Id,
                        End = y.End,
                        Start = y.Start
                    }).ToList(),
                    questions = x.VQuestions.Count()
                }).ToListAsync();

                var examStudents = await _context.VExamStudents.Where(x => x.VExamId == e).CountAsync();

                var data = query.Select(x => new
                {
                    ExamId = x.ExamId,
                    x.Title,
                    Unit = x.Unit,
                    UnitId = x.UnitId,
                    x.Description,
                    contentId = x.contentId,
                    DateBegin = x.DateBegin.ToDefaultTimeZone().ToString("dddd") + " " + x.DateBegin.ToDefaultTimeZone().Day + " " + x.DateBegin.ToDefaultTimeZone().ToString("MMMM") + " , " + x.DateBegin.ToDefaultTimeZone().Year,
                    DateBeginO = x.DateBegin.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                    DateEnd = x.DateEnd.ToDefaultTimeZone().ToString("dddd") + " " + x.DateEnd.ToDefaultTimeZone().Day + " " + x.DateEnd.ToDefaultTimeZone().ToString("MMMM") + " , " + x.DateEnd.ToDefaultTimeZone().Year,
                    DateEndO = x.DateEnd.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                    LongTime = x.LongTime.ToString(),
                    x.Attempts,
                    Minutes = x.LongTime.TotalMinutes,
                    x.Show,
                    x.QuestionLimit,
                    x.IsShuffle,
                    x.QuestionPaging,
                    x.GoBack,
                    x.TimePerQuestion,
                    x.recoveryStudents,
                    x.IsRecovery,
                    CanEditDates = x.DateEnd >= DateTime.UtcNow,
                    canEdit = examStudents == 0 ? true : false,
                    FeedBacksExam = x.FeedBacksExam,
                    CanEditBeginDate = x.DateBegin > DateTime.UtcNow,
                    questions = x.questions
                }).FirstOrDefault();

                return new JsonResult(data);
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
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("GetTest")]
        public async Task<IActionResult> GetTest(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var query = await _context.Sections.FirstOrDefaultAsync(x => x.TeacherSections.FirstOrDefault(y => y.TeacherId == user.Id) != null && x.Id == s);
                if (query == null && !User.IsInRole(ConstantHelpers.ROLE_MANAGER) && !User.IsInRole(ConstantHelpers.ROLE_MANAGER_LAURASSIA))
                {
                    return new JsonResult(null);
                }

                var data = await _context.VExams.Include(x => x.Content.CourseUnit).Where(x => x.Content.SectionId == s).ToListAsync();
                var result = data.Select(x => new
                {
                    ExamId = x.Id,
                    x.Title,
                    Descripcion = x.Description,
                    Unidad = x.Content.CourseUnit.Name,
                    DateBegin = x.DateBegin.ToDefaultTimeZone().ToString("dddd") + " " + x.DateBegin.ToDefaultTimeZone().Day + " " + x.DateBegin.ToDefaultTimeZone().ToString("MMMM") + " , " + x.DateBegin.ToDefaultTimeZone().Year,
                    DateEnd = x.DateEnd.ToDefaultTimeZone().ToString("dddd") + " " + x.DateEnd.ToDefaultTimeZone().Day + " " + x.DateEnd.ToDefaultTimeZone().ToString("MMMM") + " , " + x.DateEnd.ToDefaultTimeZone().Year,
                    CanEditDates = x.DateEnd > DateTime.UtcNow,
                    LongTime = x.LongTime.ToString()
                });
                return new JsonResult(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return new JsonResult(null);
            }
        }
        [HttpPost("DeleteFeedBack")]
        public async Task<IActionResult> DeleteFeedBack([FromBody] FeedBackExam Feedback)
        {
            try
            {
                var FeedBack = _context.VExamFeedbacks.FirstOrDefault(x => x.Id == Feedback.FeedBackExamId.Value);
                _context.VExamFeedbacks.Remove(FeedBack);
                await _context.SaveChangesAsync();
                return new JsonResult(new
                {
                    Type = "Success",
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Body = _sharedLocalizer["SuccesSubmitEvaluationMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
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
        [HttpPost("AddEvaluation")]
        public async Task<IActionResult> AddEvaluation(NewExamViewModel model)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                if (model.ExamId.HasValue)
                {
                    var exam = await _context.VExams.FirstOrDefaultAsync(x => x.Id == model.ExamId);

                    if (exam != null)
                    {
                        var content_2 = await _context.Contents.Where(z => z.Id == model.ContentId).FirstOrDefaultAsync();

                        var temp = await _context.Calendars.FirstOrDefaultAsync(x => x.Title == exam.Title && x.Url.Contains(model.SectionId.ToString()));
                        var announcement = await _context.SectionAnnouncements.FirstOrDefaultAsync(x => x.VExamId == model.ExamId.Value);

                        exam.DateBegin = model.DateBegin.ToDateTime().ToUtcDateTime();
                        exam.LongTime = TimeSpan.FromMinutes(model.Minutes);
                        exam.Attempts = model.Attempts;
                        exam.DateEnd = model.DateEnd.ToDateTime().ToUtcDateTime();
                        exam.Title = model.Title;
                        exam.Description = string.IsNullOrEmpty(model.Description) ? "" : model.Description;
                        exam.ContentId = model.ContentId;
                        //exam.UnitId = content_2.CourseUnitId;
                        exam.Show = model.Show;
                        exam.IsShuffle = model.IsShuffle;
                        exam.QuestionPaging = model.QuestionPaging;
                        exam.GoBack = model.GoBack;
                        exam.IsRecovery = model.IsRecovery;
                        exam.TimePerQuestion = model.TimePerQuestion;
                        exam.QuestionLimit = model.QuestionLimit;
                        exam.VExamFeedback = new List<VExamFeedback>();

                        var recoveryStudents = await _context.RecoveryExamStudents.Where(x => x.ExamId == model.ExamId).ToListAsync();
                        _context.RecoveryExamStudents.RemoveRange(recoveryStudents);

                        if (model.RecoveryStudents != null)
                        {
                            foreach (var item in model.RecoveryStudents)
                            {
                                var recoveryStudent = new RecoveryExamStudent
                                {
                                    StudentId = item,
                                    ExamId = model.ExamId.Value
                                };
                                await _context.RecoveryExamStudents.AddAsync(recoveryStudent);
                            }
                            await _context.SaveChangesAsync();
                        }

                        var feeds = await _context.VExamFeedbacks.Where(x => x.VExamId == model.ExamId).ToListAsync();
                        _context.VExamFeedbacks.RemoveRange(feeds);

                        if (model.FeedBacksExam != null)
                        {
                            foreach (var item in model.FeedBacksExam)
                            {
                                var feed = new VExamFeedback
                                {
                                    Text = item.Text,
                                    End = item.End,
                                    Start = item.Start == null ? 0 : item.Start,
                                    VExamId = model.ExamId.Value
                                };
                                await _context.VExamFeedbacks.AddAsync(feed);
                            }
                            await _context.SaveChangesAsync();
                        }

                        var questions = await _context.VQuestions.Where(x => x.VExamId == model.ExamId).ToListAsync();

                        if (model.TimePerQuestion)
                        {
                            var minutes = 0;
                            for (var i = 0; i < questions.Count(); i++)
                            {
                                questions[i].ExamSegmentId = null;
                                if (questions[i].Duration == null)
                                {
                                    questions[i].Duration = new TimeSpan(0, 10, 0);
                                }
                                minutes += (int)questions[i].Duration.Value.TotalMinutes;
                            }

                            exam.LongTime = new TimeSpan(0, minutes, 0);

                            var segments = await _context.ExamSegments.Where(x => x.VExamId == model.ExamId).ToListAsync();
                            _context.ExamSegments.RemoveRange(segments);
                        }
                        else
                        {
                            for (var i = 0; i < questions.Count(); i++)
                            {
                                questions[i].Duration = null;
                            }
                        }

                        if (model.Show)
                        {
                            if (temp == null)
                            {
                                temp = new Calendar();
                                await _context.Calendars.AddAsync(temp);
                            }
                            temp.DateBegin = exam.DateBegin;
                            temp.DateEnd = exam.DateEnd;
                            temp.Title = model.Title;
                            temp.UserId = user.Id;
                            temp.SectionId = model.SectionId;
                            temp.ClassName = ConstantHelpers.CLASS_CALENDAR_PRIV;
                            temp.Url = $"/web/evaluations/index?s={model.SectionId}";
                        }
                        else
                        {
                            if (temp != null)
                            {
                                _context.Calendars.Remove(temp);
                            }
                        }

                        if (announcement == null)
                        {
                            announcement = new SectionAnnouncement();
                            await _context.SectionAnnouncements.AddAsync(announcement);
                        }
                        announcement.DateBegin = exam.DateBegin;
                        announcement.DateEnd = exam.DateEnd;
                        announcement.State = "ACT";
                        announcement.SectionId = model.SectionId;
                        announcement.Title = model.Title;
                        announcement.UserId = user.Id;
                        announcement.Content = _sharedLocalizer["AnnocumentMessageExam"];

                        await _context.SaveChangesAsync();
                    }
                    var url2 = Url.Action("AddEvaluation", "Evaluations", new { e = exam.Id, s = model.SectionId });
                    return new JsonResult(new
                    {
                        Type = "Success",
                        Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                        Message = _sharedLocalizer["SuccessMessageBody"].Value,
                        Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value,
                        Url = url2
                    });
                }

                var content = await _context.Contents.Where(x => x.Id == model.ContentId).FirstOrDefaultAsync();
                var obj = new VExam
                {
                    Title = model.Title,
                    Description = string.IsNullOrEmpty(model.Description) ? "" : model.Description,
                    DateBegin = model.DateBegin.ToDateTime().ToUtcDateTime(),
                    DateEnd = model.DateEnd.ToDateTime().ToUtcDateTime(),
                    LongTime = TimeSpan.FromMinutes(model.Minutes),
                    Attempts = model.Attempts,
                    ContentId = model.ContentId,
                    //UnitId = content.CourseUnitId,
                    Show = model.Show,
                    IsShuffle = model.IsShuffle,
                    QuestionPaging = model.QuestionPaging,
                    TimePerQuestion = model.TimePerQuestion,
                    GoBack = model.GoBack,
                    IsRecovery = model.IsRecovery,
                    QuestionLimit = model.QuestionLimit
                };
                await _context.VExams.AddAsync(obj);

                var calendar = new Calendar
                {
                    DateBegin = obj.DateBegin,
                    DateEnd = obj.DateEnd,
                    Title = model.Title,
                    UserId = user.Id,
                    SectionId = model.SectionId,
                    ClassName = ConstantHelpers.CLASS_CALENDAR_PRIV,
                    Url = $"/web/evaluations/index?s={model.SectionId}"
                };
                await _context.Calendars.AddAsync(calendar);

                var announce = new SectionAnnouncement
                {
                    DateBegin = obj.DateBegin,
                    DateEnd = obj.DateEnd,
                    State = "ACT",
                    SectionId = model.SectionId,
                    Title = model.Title,
                    UserId = user.Id,
                    VExamId = obj.Id,
                    Content = _sharedLocalizer["AnnocumentMessageExam"]
                };
                await _context.SectionAnnouncements.AddAsync(announce);
                //await _context.SaveChangesAsync();

                if (model.FeedBacksExam != null)
                {
                    foreach (var item in model.FeedBacksExam)
                    {
                        var feed = new VExamFeedback();
                        await _context.VExamFeedbacks.AddAsync(feed);
                        feed.Text = item.Text;
                        feed.End = item.End;
                        feed.Start = item.Start == null ? 0 : item.Start;
                        feed.VExamId = obj.Id;
                    }
                }

                if (model.RecoveryStudents != null)
                {
                    foreach (var item in model.RecoveryStudents)
                    {
                        var recoveryStudent = new RecoveryExamStudent();
                        await _context.RecoveryExamStudents.AddAsync(recoveryStudent);
                        recoveryStudent.StudentId = item;
                        recoveryStudent.ExamId = obj.Id;
                    }
                }

                #region proctorU

                if (Helpers.ConstantHelpers.HasProctorUIntegration)
                {
                    var term = await _context.Contents.Where(x => x.Id == model.ContentId).Select(x => x.Section.CourseTerm.Term).Select(x => new
                    {
                        id = x.Id,
                        name = x.Name.Trim()
                    }).FirstOrDefaultAsync();
                    var course = await _context.Contents.Where(x => x.Id == model.ContentId).Select(x => x.CourseUnit.CourseSyllabus.Course.Name.Trim()).FirstOrDefaultAsync();
                    var result = await _proctorUService.EditTermExam(term.id, term.name, obj.Id, obj.Description, $"{Request.Scheme}://{Request.Host}/web/evaluations/index?s={model.SectionId}&e={obj.Id}", obj.DateBegin, obj.DateEnd, $"[{{\"first_name\":\"{user.Name}\", \"last_name\":\"{user.PaternalSurname} {user.MaternalSurname}\", \"email\":\"{user.Email}\"}}]", course, obj.Attempts == -1 ? 0 : obj.Attempts, model.Minutes, model.Show);
                }

                #endregion proctorU

                await _context.SaveChangesAsync();
                var url = Url.Action("AddEvaluation", "Evaluations", new { e = obj.Id, s = model.SectionId });

                return new JsonResult(new
                {
                    Type = "Success",
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Message = _sharedLocalizer["SuccessMessageBody"].Value,
                    Url = url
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
        //----------------------------------------------------------------------------------------
        [HttpPost("EvaluationState")]
        public async Task<JsonResult> EvaluationState(Guid? e)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                if (User.IsInRole(ConstantHelpers.ROLE_TEACHER))
                {
                    return new JsonResult(new
                    {
                        Date = DateTime.UtcNow.ToDefaultTimeZone(),
                        State = "Nothing To Do",
                        Message = "You Cannot do this",
                        Url = Url.Action("ListAllTestsProfessor", "Evaluations")
                    });
                }

                if (User.IsInRole(ConstantHelpers.ROLE_MANAGER) || User.IsInRole(ConstantHelpers.ROLE_MANAGER_LAURASSIA))
                {
                    return new JsonResult(new
                    {
                        Date = DateTime.UtcNow.ToDefaultTimeZone(),
                        State = "Nothing To Do",
                        Message = "You Cannot do this",
                        Url = Url.Action("ListAllTestsProfessor", "Evaluations")
                    });
                }

                if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
                {
                    var ExamStudent = _context.VExamStudents.Where(y => y.VExamId == e && y.StudentId == user.Id).LastOrDefault();
                    var examresol = _context.ExamResolutions.Where(x => x.ExamStudentId == ExamStudent.Id && x.State != "DE").LastOrDefault();
                    var datas = HttpContext.Request.Cookies["ExamState"];
                    if (datas == "OnProgress")
                    {
                        return new JsonResult(new
                        {
                            Date = DateTime.UtcNow.ToDefaultTimeZone(),
                            State = "onprogress",
                            Message = "You Cannot do this",
                            Url = Url.Action("ListAllTestsProfessor", "Evaluations")
                        });
                    }
                    else
                    {
                        Guid? idsection = _context.VExams.Include(x => x.Content).FirstOrDefault(x => x.Id == e).Content.SectionId;
                        return new JsonResult(new
                        {
                            Date = DateTime.UtcNow.ToDefaultTimeZone(),
                            State = "finished",
                            Message = "You Cannot do this",
                            Url = Url.Action("ListAllTests", "Evaluations") + "?s=" + idsection
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return new JsonResult(new
                {
                    Date = DateTime.UtcNow.ToDefaultTimeZone(),
                    State = "Error",
                    ex.Message,
                    Url = Url.Action("Login", "Account")
                });
            }
            return new JsonResult(new
            {
                Date = DateTime.UtcNow.ToDefaultTimeZone(),
                State = "finished",
                Message = "You Cannot do this",
                Url = Url.Action("Login", "Account")
            });
        }
        [HttpGet("ListAnswersExam")]
        public async Task<IActionResult> ListAnswersExam(Guid r, bool m)
        {
            try
            {
                var details = await _context.VExamDetails.Where(x => x.ExamResolutionId == r).OrderByDescending(x => x.UpdatedAt).Select(x => new
                {
                    x.ExamResolutionId,
                    QuestionId = x.VQuestionId,
                    ExamDetailId = x.Id,
                    x.Type,
                    fileUrl = x.VQuestion.ImageRoute,
                    x.Num,
                    x.Option,
                    x.Text,
                    x.IsQualified,
                    sustentFileUrl = string.IsNullOrEmpty(x.SustentFileUrl) ? "" : $"/archivos/{x.SustentFileUrl}",
                    CustomFeedback = x.FileUrl,
                    //studentfile = string.IsNullOrEmpty(x.FileUrl) ? "" : $"/archivos/{x.FileUrl}",
                    Elements = x.Elements.Select(z => new
                    {
                        z.VExamDetail.UpdatedAt,
                        z.Index,
                        Option = x.Type == "EN" ? $"/archivos/{z.Option}" : z.Option,
                    }).OrderByDescending(y => y.UpdatedAt).ThenBy(y => y.Index).ToList(),
                    Feedback = m ? "" : x.FeedbackObtained,
                    Score = m ? 0 : x.PointsObtained,
                    log = x.QualificationLogs.OrderByDescending(y => y.DateTime).Select(y => new
                    {
                        datetime = y.DateTime.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm:ss"),
                        user = y.User.FullName,
                        value = y.Value.ToString("0.00"),
                        vexamDetailId = y.VExamDetailId
                    }).FirstOrDefault(),
                    logs = x.QualificationLogs.Count()
                }).ToListAsync();
                return Ok(details);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return new JsonResult(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Body = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                });
            }
        }
        [HttpGet("ListAllEvaluationsProfessor")]
        public async Task<IActionResult> ListAllEvaluationsProfessor(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                var result = await _context.VExams.AsNoTracking().Where(x => x.Content.SectionId == s).Select(x => new
                {
                    EvaluationId = x.Id,
                    x.Title,
                    Unidad = x.Content.CourseUnit.Name,
                    x.Show,
                    x.Attempts,
                    IsEnable = x.Show,
                    Owner = x.CreatedBy == user.UserName || x.CreatedBy == user.Email,
                    ExpireDate = $"{x.DateEnd.ToDefaultTimeZone().Day} {x.DateEnd.ToDefaultTimeZone():MMMM}, {string.Format("{0:t}", x.DateEnd.ToDefaultTimeZone())}",
                }).ToListAsync();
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
        // Lista todas las evaluation de la sección
        [HttpGet("ListAllEvaluations")]
        public async Task<IActionResult> ListAllEvaluations(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                if (await _context.StudentSections.Include(x => x.Student).FirstOrDefaultAsync(x => x.Student.UserId == user.Id && x.SectionId == s && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN) != null ||
                    await _context.Sections.FirstOrDefaultAsync(x => x.Id == s && x.TeacherSections.FirstOrDefault(y => y.TeacherId == user.Id) == null) != null)
                {

                    var a = await _context.VExams.Where(x => x.Content.SectionId == s).ToListAsync();
                    var data = await _context.VExams.Include(x => x.Content.CourseUnit).Include(x => x.VExamStudent).Where(x => x.Content.SectionId == s && x.Show && x.VQuestions.Count() > 0 && (!x.IsRecovery || (x.IsRecovery && x.RecoveryExamStudents.Any(y => y.Student.UserId == user.Id)))).ToListAsync();

                    var data2 = data.Where(x => x.DateEnd >= DateTime.UtcNow && DateTime.UtcNow >= x.DateBegin && x.Show).ToList();

                    var numbersIntentsonDB = await _context.ExamResolutions.Where(y => y.ExamStudent.StudentId == user.Id && y.ExamStudent.VExam.Content.SectionId == s && y.State != "DE").Include(x => x.ExamStudent).ToListAsync();

                    var result = data2.Select(x => new
                    {
                        EvaluationId = x.Id,
                        x.Title,
                        Unidad = x.Content.CourseUnit.Name,
                        ExpireDate = $"{x.DateEnd.ToDefaultTimeZone().Day} {x.DateEnd.ToDefaultTimeZone():MMMM}, {string.Format("{0:t}", x.DateEnd.ToDefaultTimeZone())}",
                        DateBegin = x.DateBegin.ToDefaultTimeZone(),
                        x.Content.SectionId,
                        Attempts = x.Attempts == -1 ? 9999 : (x.Attempts - (numbersIntentsonDB.Count(f => f.ExamStudent.VExamId == x.Id && (f.State == "RF" || f.State == "PC")))),
                        isFinished = false,
                        IsStarted = false,
                        x.Show
                    });
                    return new JsonResult(result);
                }
                if (User.IsInRole(ConstantHelpers.ROLE_SUPER) || User.IsInRole(ConstantHelpers.ROLE_SUPERVISOR))
                {
                    var exams = await _context.VExams.Include(x => x.Content.Section.CourseTerm).Where(x => x.Content.SectionId == s).ToListAsync();

                    var result = (from obj in exams
                                  where obj.Content.SectionId == s
                                  select new
                                  {
                                      EvaluationId = obj.Id,
                                      obj.Title,
                                      Unidad = obj.Content.CourseUnit.Name,
                                      ExpireDate = $"{obj.DateEnd.ToDefaultTimeZone().Day} {obj.DateEnd.ToDefaultTimeZone():MMMM}, {string.Format("{0:t}", obj.DateEnd.ToDefaultTimeZone())}",
                                      DateBegin = obj.DateBegin.ToDefaultTimeZone(),
                                      obj.Content.SectionId,
                                      obj.Attempts,
                                      isFinished = false,
                                      IsStarted = false
                                  }).ToList();
                    return new JsonResult(result);
                }
                return new JsonResult(null);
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

        [HttpPost("DeleteEvaluation")]
        public async Task<IActionResult> DeleteEvaluation([FromBody] DeleteExamViewModel model)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                var exam = await _context.VExams.Include(x => x.VExamStudent).Include(x => x.Content).FirstOrDefaultAsync(x => x.Id == model.E);

                if (exam.VExamStudent.Count != 0)
                {
                    return BadRequest(new
                    {
                        Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                        Message = _sharedLocalizer["Hay exámenes resueltos"].Value,
                        Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value
                    });
                }

                var feedbacks = await _context.VExamFeedbacks.Where(x => x.VExamId == model.E).ToListAsync();
                _context.VExamFeedbacks.RemoveRange(feedbacks);

                var announcements = await _context.SectionAnnouncements.Where(x => x.VExamId == model.E).ToListAsync();
                _context.SectionAnnouncements.RemoveRange(announcements);

                var calendars = await _context.Calendars.Where(x => x.SectionId == exam.Content.SectionId && x.Url.Contains(exam.Id.ToString())).ToListAsync();
                _context.Calendars.RemoveRange(calendars);

                var examelements = await _context.Elements.Where(x => x.VExamDetail.VExamId == model.E).ToListAsync();
                _context.Elements.RemoveRange(examelements);

                var examResolutions = await _context.ExamResolutions.Where(x => x.ExamStudent.VExamId == model.E).ToListAsync();
                _context.ExamResolutions.RemoveRange(examResolutions);

                var examStudents = await _context.VExamStudents.Where(x => x.VExamId == model.E).ToListAsync();
                _context.VExamStudents.RemoveRange(examStudents);

                var recoveries = await _context.RecoveryExamStudents.Where(x => x.ExamId == model.E).ToListAsync();
                _context.RecoveryExamStudents.RemoveRange(recoveries);

                var segments = await _context.ExamSegments.Where(x => x.VExamId == model.E).ToListAsync();
                _context.ExamSegments.RemoveRange(segments);

                var questions = await _context.VQuestions.Where(x => x.VExamId == model.E).ToListAsync();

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

                    var questionRubrics = await _context.QuestionRubrics.Where(x => x.VQuestionId == question.Id).ToListAsync();

                    foreach (var rubric in questionRubrics)
                    {
                        var details = await _context.QuestionRubricDetails.Where(x => x.QuestionRubricId == rubric.Id).ToListAsync();
                        _context.QuestionRubricDetails.RemoveRange(details);

                        var students = await _context.QuestionRubricStudents.Where(x => x.QuestionRubricId == rubric.Id).ToListAsync();
                        _context.QuestionRubricStudents.RemoveRange(students);
                    }

                    _context.QuestionRubrics.RemoveRange(questionRubrics);
                }

                _context.VQuestions.RemoveRange(questions);
                _context.VExams.Remove(exam);
                await _context.SaveChangesAsync();

                var url = Url.Action("ListAllTestsProfessor", "Evaluations", new { s = model.S }, protocol: Request.Scheme);

                return new JsonResult(new
                {
                    Type = "Success",
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Body = _sharedLocalizer["DeleteConfirm"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value,
                    Url = url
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
        private List<FeedBackExam> GetFeedbackbyId(Guid Id)
        {
            var feedbacks = _context.VExamFeedbacks.Where(x => x.VExamId == Id).ToList();

            var TEMPFeedbacks = new List<FeedBackExam>();
            foreach (var dt in feedbacks)
            {
                var da = new FeedBackExam
                {
                    Text = dt.Text,
                    FeedBackExamId = dt.Id,
                    End = dt.End,
                    Start = dt.Start
                };
                TEMPFeedbacks.Add(da);
            }
            return TEMPFeedbacks;
        }
        // Devuelve el detalle de la evaluación + cronometro
        [HttpGet("EvaluationDetailTeacher")]
        public async Task<IActionResult> EvaluationDetailTeacher(Guid? e)
        {
            try
            {
                if (e == null) return Ok();
                var now = DateTime.UtcNow;
                var data = await _context.VExams.Where(x => x.Id == e).Select(x => new
                {
                    UnitId = x.Content.CourseUnitId,
                    x.GoBack,
                    x.IsRecovery,
                    x.TimePerQuestion,
                    x.LongTime,
                    ExamId = x.Id,
                    Nombre = x.Title,
                    x.Description,
                    x.QuestionPaging,
                    DateBegin = now,
                    DateEnd = x.DateEnd,
                    SectionId = x.Content.SectionId.ToString(),
                    Section = x.Content.Section.CourseTerm.Course.Name,
                }).FirstAsync();

                if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
                {
                    var exam = new
                    {
                        data.UnitId,
                        data.GoBack,
                        data.IsRecovery,
                        data.TimePerQuestion,
                        data.LongTime,
                        data.ExamId,
                        data.Nombre,
                        data.Description,
                        data.QuestionPaging,
                        data.DateBegin,
                        data.SectionId,
                        data.Section,
                        DateEnd = now.Add(data.LongTime) > data.DateEnd ? data.DateEnd : now.Add(data.LongTime),
                    };
                    return Ok(exam);
                }
                else
                {
                    var exam = new
                    {
                        data.UnitId,
                        data.GoBack,
                        data.IsRecovery,
                        data.TimePerQuestion,
                        data.LongTime,
                        data.ExamId,
                        data.Nombre,
                        data.Description,
                        data.QuestionPaging,
                        //data.DateBegin,
                        data.SectionId,
                        data.Section,
                        DateBegin = now,
                        DateEnd = now.Add(data.LongTime),
                    };
                    return Ok(exam);
                }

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
        // Devuelve el detalle de la evaluación de estudiantes
        [HttpGet("EvaluationDetail")]
        public async Task<IActionResult> EvaluationDetail(Guid e, string st, Guid? r)
        {
            try
            {
                if (e == Guid.Empty)
                {
                    return new JsonResult(new
                    {
                        Title = _sharedLocalizer["ErrorMessageAlert"],
                        Body = _sharedLocalizer["ConexionErrorMessageAlert"],
                        Cancel = _sharedLocalizer["ListAllTestCancelButton"]
                    });
                }

                var user = await GetCurrentUserAsync();
                if (st == null)
                {
                    st = user.Id;
                }

                var exam = _context.VExams.Include(y => y.Content.Section.CourseTerm.Course).FirstOrDefault(y => y.Id == e);

                var now = DateTime.UtcNow;
                var DateBegin = DateTime.UtcNow;

                double Percentage = 0;

                if (r.HasValue)
                {
                    DateBegin = await _context.ExamResolutions.Where(x => x.Id == r.Value).Select(x => x.StartDate).FirstAsync();
                }

                var DateEnd = DateBegin.Add(exam.LongTime);

                if (DateEnd > exam.DateEnd)
                {
                    DateEnd = exam.DateEnd;
                }

                if (r.HasValue)
                {
                    Percentage = 100.0 * now.Subtract(DateBegin).TotalSeconds / DateEnd.Subtract(DateBegin).TotalSeconds;
                }

                var Evaluation = new
                {
                    ExamId = exam.Id,
                    exam.Content.SectionId,
                    Section = exam.Content.Section.CourseTerm.Course.Name,
                    UnitId = exam.Content.CourseUnitId,
                    Nombre = exam.Title,
                    TimePerQuestion = exam.TimePerQuestion,
                    DateBegin = DateBegin,
                    LongTime = DateEnd.Subtract(now),
                    DateEnd = DateEnd,
                    exam.Description,
                    Percentage,
                    exam.GoBack,
                    exam.IsRecovery,
                    exam.QuestionPaging,
                    title = _sharedLocalizer["FiveMinutesLeftTitle"].Value,
                    text = _sharedLocalizer["FiveMinutesLeftMessage"].Value,
                    buttonOk = _sharedLocalizer["ButtonOkMessageAlert"].Value
                };
                return new JsonResult(Evaluation);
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

        [HttpGet("EvaluationFeedbacks")]
        public async Task<IActionResult> EvaluationFeedbacks(Guid e, Guid r)
        {
            try
            {
                var result = await _context.VExamFeedbacks.Where(x => x.VExamId == e).OrderByDescending(x => x.Start).ToListAsync();
                if (result.Count == 0)
                {
                    return Ok("");
                }

                var exam = await _context.ExamResolutions.FirstOrDefaultAsync(x => x.Id == r);
                var feedback = "";
                foreach (var fb in result)
                {
                    var value = exam.PointsBase20;
                    if (value >= fb.Start && value <= fb.End)
                    {
                        feedback = fb.Text;
                    }
                }
                return Ok(feedback);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        // Lista todas las todas preguntas de una evaluación
        [HttpGet("ListQuestions")]
        public async Task<IActionResult> ListQuestions(Guid e, bool p)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var evaluation = await _context.VExams.Select(x => new
                {
                    ExamId = x.Id,
                    x.Content.SectionId,
                    x.IsShuffle,
                    x.QuestionLimit,
                    x.DateEnd,
                    x.GoBack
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
                    Alternatives = User.IsInRole(ConstantHelpers.ROLE_STUDENT) && evaluation.IsShuffle && x.Type != "TF" ? x.Alternatives?.Select(y => new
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
                    SubQuestions = User.IsInRole(ConstantHelpers.ROLE_STUDENT) && evaluation.IsShuffle ?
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
                    GroupChoices = User.IsInRole(ConstantHelpers.ROLE_STUDENT) && evaluation.IsShuffle ?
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
                    SubInputs = User.IsInRole(ConstantHelpers.ROLE_STUDENT) && evaluation.IsShuffle ?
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
                    SubImagens = User.IsInRole(ConstantHelpers.ROLE_STUDENT) && evaluation.IsShuffle ?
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
                    AlternativesCalculated = User.IsInRole(ConstantHelpers.ROLE_STUDENT) && evaluation.IsShuffle ?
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
                    VariablesCalculated = User.IsInRole(ConstantHelpers.ROLE_STUDENT) && evaluation.IsShuffle ?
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
                    Variables = User.IsInRole(ConstantHelpers.ROLE_STUDENT) && evaluation.IsShuffle ?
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


                //preguntas guardadas

                var questionsDataInTry = await _context.VExamDetails
                    .Where(x => x.ExamResolution.ExamStudent.VExamId == e && x.StudentId == user.Id && x.ExamResolution.State == "NR")
                    .Select(x => new
                    {
                        id = x.VQuestionId,
                        hasText = x.Text != null,
                        hasOption = x.Option != null,
                        hasElements = x.Elements.Count() != 0,
                        x.CreatedAt
                    })
                    .Distinct()
                    .OrderBy(x => x.CreatedAt)
                    .ToListAsync();

                var questionsInTry = questionsDataInTry.Select(x => x.id).ToList();

                if (((User.IsInRole(ConstantHelpers.ROLE_STUDENT) && evaluation.DateEnd > DateTime.UtcNow) || p))
                {
                    // si hay preguntas guardadas, solo listar
                    if (questionsInTry.Count > 0)
                    {
                        dataclient = dataclient.Where(x => questionsInTry.Contains(x.QuestionId)).ToList();

                        for (var i = 0; i < questionsDataInTry.Count(); i++)
                        {
                            dataclient = dataclient.OrderByDescendingCondition(false, x => x.QuestionId == questionsDataInTry[i].id).ToList();
                        }

                        if (!evaluation.GoBack)
                        {
                            var index = 0;
                            for (var i = 0; i < questionsDataInTry.Count(); i++)
                            {
                                var q = questionsDataInTry[i];
                                if (q.hasElements || q.hasOption || q.hasText) index++;
                            }

                            if (index > 0) index--;

                            dataclient = dataclient.Skip(index).ToList();
                        }
                    }
                    else
                    {
                        var random = new Random();

                        var questions = data.Where(x => x.ExamSegmentId == null).Select(x => x.QuestionId).ToList();

                        //si hay secciones de examen

                        var segmentQuestions = data.Where(x => x.ExamSegmentId != null).GroupBy(x => x.ExamSegmentId).ToList();

                        for (var i = 0; i < segmentQuestions.Count; i++)
                        {
                            var count = segmentQuestions[i].Count();
                            var selectedQuestion = random.Next(0, count);
                            var id = segmentQuestions[i].ElementAt(selectedQuestion).QuestionId;

                            questions.Add(id);
                        }

                        dataclient = dataclient.Where(x => questions.Any(y => y == x.QuestionId)).ToList();

                        //si tiene barajar

                        if (evaluation.IsShuffle)
                        {
                            dataclient = dataclient.Shuffle().ToList();
                        }

                        //si tiene limite de preguntas

                        if (evaluation.QuestionLimit != null)
                        {
                            dataclient = dataclient.Take(evaluation.QuestionLimit.Value).ToList();
                        }

                        //guardar preguntas en DB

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
                }

                return Ok(dataclient);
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

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("ListSegments")]
        public async Task<IActionResult> ListSegments(Guid e)
        {
            var segments = await _context.VExams.Where(x => x.Id == e).Select(x => x.ExamSegments.Select(y => new
            {
                id = y.Id,
                name = y.Name,
                questions = y.VQuestions.Count(),
                examId = y.VExamId
            }).ToList()).FirstOrDefaultAsync();
            return Ok(segments);
        }

        [HttpPost("AddSegment")]
        public async Task<IActionResult> AddSegment(SegmentViewModel model)
        {
            var examStundent = await _context.VExamStudents.FirstOrDefaultAsync(x => x.VExamId == model.ExamId);
            if (examStundent != null)
            {
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Body = _sharedLocalizer["ErrorMessageAlertExam"].Value
                });
            }

            ExamSegment segment;

            if (model.Id.HasValue)
            {
                segment = await _context.ExamSegments.Where(x => x.Id == model.Id).FirstOrDefaultAsync();
            }
            else
            {
                segment = new ExamSegment();
                await _context.ExamSegments.AddAsync(segment);
            }

            segment.Name = model.Name;
            segment.VExamId = model.ExamId;
            await _context.SaveChangesAsync();

            return Ok(segment);
        }

        [HttpPost("DeleteSegment/{id}")]
        public async Task<IActionResult> DeleteSegment(Guid id)
        {
            var segment = await _context.ExamSegments.FirstOrDefaultAsync(x => x.Id == id);

            var examStundent = await _context.VExamStudents.FirstOrDefaultAsync(x => x.VExamId == segment.VExamId);
            if (examStundent != null)
            {
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Body = _sharedLocalizer["ErrorMessageAlertExam"].Value
                });
            }

            if (segment != null)
            {
                var questions = await _context.VQuestions.Where(x => x.ExamSegmentId == id).ToListAsync();

                for (var i = 0; i < questions.Count; i++)
                {
                    questions[i].ExamSegmentId = null;
                }

                _context.ExamSegments.Remove(segment);
                await _context.SaveChangesAsync();
            }
            return Ok();
        }

        [HttpPost("LinkQuestions")]
        public async Task<IActionResult> LinkQuestions(LinkQuestionsViewModel model)
        {
            var segment = await _context.ExamSegments.FirstOrDefaultAsync(x => x.Id == model.SegmentId);
            var examStundent = await _context.VExamStudents.FirstOrDefaultAsync(x => x.VExamId == segment.VExamId);
            if (examStundent != null)
            {
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Body = _sharedLocalizer["ErrorMessageAlertExam"].Value
                });
            }

            if (model.List == null)
                return Ok();

            for (var i = 0; i < model.List.Count; i++)
            {
                var question = await _context.VQuestions.Where(x => x.Id == model.List[i]).FirstOrDefaultAsync();

                if (question != null)
                {
                    if (question.ExamSegmentId == null)
                    {
                        question.ExamSegmentId = model.SegmentId;
                    }
                    else
                    {
                        question.ExamSegmentId = null;
                    }
                }
            }
            await _context.SaveChangesAsync();
            return Ok();
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("GetQuestion")]
        public async Task<IActionResult> GetQuestion(Guid q)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var question = _context.VQuestions.Where(x => x.Id == q).Select(x => new
                {
                    QuestionId = x.Id,
                    ExamId = x.VExamId,
                    x.Description,
                    x.Value,
                    x.FeedbackHigh,
                    x.FeedbackLow,
                    x.FeedbackMedium,
                    Duration = x.Duration == null ? (double?)null : x.Duration.Value.TotalMinutes,
                    CreatedDate = x.CreatedAt.ToDefaultTimeZone(),
                    ImageRoute = string.IsNullOrEmpty(x.ImageRoute) ? "" : $"/archivos/{x.ImageRoute}",
                    x.Type,
                    x.Format,
                    x.Count,
                    x.W,
                    x.H,
                    x.A,
                    x.RubricType,
                    file = string.IsNullOrEmpty(x.ImageRoute) ? "" : $"/archivos/{x.ImageRoute}",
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
                        y.IsValid,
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
                        IsDistractor = string.IsNullOrWhiteSpace(y.Answer)
                    }).ToList(),
                    Numbers = x.Numbers.Select(y => new
                    {
                        NumberId = y.Id,
                        y.Answer,
                        y.Error
                    }).ToList(),
                    GroupChoices = x.GroupChoices.Select(y => new
                    {
                        GroupChoiceId = y.Id,
                        y.Group,
                        Choices = y.Choices.Select(z => new
                        {
                            ChoiceId = z.Id,
                            z.GroupChoiceId,
                            z.Description,
                            z.Selected
                        }).ToList(),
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
                    SubInputs = x.SubInputs.Select(y => new
                    {
                        SubImageId = y.Id,
                        y.Answer,
                        y.X,
                        y.Y,
                        y.W,
                        y.H,
                        y.A
                    }).ToList(),
                    AlternativesCalculated = x.AlternativesCalculated.Select(y => new
                    {
                        AlternativeCalculatedId = y.Id,
                        QuestionId = q,
                        y.Formula,
                        y.Calification,
                        y.Error
                    }).ToList(),
                    VariablesCalculated = x.VariablesCalculated.Select(y => new
                    {
                        AlternativeId = y.Id,
                        y.Min,
                        y.Max
                    }).ToList(),
                    Variables = x.Variables.Select(y => new
                    {
                        VariableId = y.Id,
                        y.Min,
                        y.Max,
                        y.Name
                    }).ToList(),
                }).FirstOrDefault();
                return new JsonResult(question);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"],
                    Body = ex.StackTrace,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"]
                });
            }
        }
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("DeleteQuestion")]
        public async Task<IActionResult> DeleteQuestion(Guid q)
        {
            try
            {
                var question = await _context.VQuestions.Include(x => x.VExam.Content).FirstOrDefaultAsync(x => x.Id == q);

                if (question != null)
                {
                    var examStundent = await _context.VExamStudents.FirstOrDefaultAsync(x => x.VExamId == question.VExamId);
                    if (examStundent != null)
                    {
                        return new JsonResult(new { Type = "Error", Title = _sharedLocalizer["ErrorMessageAlert"].Value, Body = _sharedLocalizer["ErrorMessageAlertExam"].Value, Cancel = _sharedLocalizer["ButtonOkMessageAlert"].Value });
                    }

                    var user = await GetCurrentUserAsync();
                    {
                        var Alternatives = await _context.Alternatives.Where(x => x.VQuestionId == q).ToListAsync();
                        _context.Alternatives.RemoveRange(Alternatives);

                        var SubQuestions = await _context.SubQuestions.Where(x => x.VQuestionId == q).ToListAsync();
                        _context.SubQuestions.RemoveRange(SubQuestions);

                        var Numbers = await _context.Numbers.Where(x => x.VQuestionId == q).ToListAsync();
                        _context.Numbers.RemoveRange(Numbers);

                        var GroupChoices = await _context.GroupChoices.Where(x => x.VQuestionId == q).ToListAsync();
                        foreach (var option in GroupChoices)
                        {
                            var Choices = await _context.Choices.Where(x => x.GroupChoiceId == option.Id).ToListAsync();
                            _context.Choices.RemoveRange(Choices);
                        }
                        _context.GroupChoices.RemoveRange(GroupChoices);

                        var SubImagens = await _context.SubImages.Where(x => x.VQuestionId == q).ToListAsync();
                        _context.SubImages.RemoveRange(SubImagens);

                        var SubInputs = await _context.SubInputs.Where(x => x.VQuestionId == q).ToListAsync();
                        _context.SubInputs.RemoveRange(SubInputs);

                        var AlternativeCalculateds = await _context.CalculatedAlternatives.Where(x => x.VQuestionId == q).ToListAsync();
                        _context.CalculatedAlternatives.RemoveRange(AlternativeCalculateds);

                        var Variables = await _context.Variables.Where(x => x.VQuestionId == q).ToListAsync();
                        _context.Variables.RemoveRange(Variables);

                        var questionRubrics = await _context.QuestionRubrics.Where(x => x.VQuestionId == question.Id).ToListAsync();

                        foreach (var rubric in questionRubrics)
                        {
                            var details = await _context.QuestionRubricDetails.Where(x => x.QuestionRubricId == rubric.Id).ToListAsync();
                            _context.QuestionRubricDetails.RemoveRange(details);

                            var students = await _context.QuestionRubricStudents.Where(x => x.QuestionRubricId == rubric.Id).ToListAsync();
                            _context.QuestionRubricStudents.RemoveRange(students);
                        }

                        _context.QuestionRubrics.RemoveRange(questionRubrics);
                        _context.VQuestions.Remove(question);
                        await _context.SaveChangesAsync();

                        return new JsonResult(new
                        {
                            Type = "Success",
                            Title = _sharedLocalizer["SuccesMessageAlert"],
                            Message = _sharedLocalizer["UnitSuccess"]
                        });
                    }

                }
                return new JsonResult(null);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return new JsonResult(
                    new
                    {
                        Title = _sharedLocalizer["ErrorMessageAlert"],
                        Body = _sharedLocalizer["ConexionErrorMessageAlert"],
                        Cancel = _sharedLocalizer["ListAllTestCancelButton"]
                    });
            }
        }
        [HttpGet("ListAnswers")]
        public async Task<IActionResult> ListAnswers(Guid q)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var Question = await _context.VQuestions.Select(x => new
                {
                    QuestionId = x.Id,
                    x.VExam.Content.SectionId,
                    x.VExam.DateEnd,
                    Section = x.VExam.Content.Section.CourseTerm.Course.Name,
                    UnitId = x.VExam.Content.CourseUnitId,
                }).FirstOrDefaultAsync(x => x.QuestionId == q);
                if (Question == null)
                {
                    return new JsonResult(null);
                }

                if (Question.DateEnd > DateTime.UtcNow || await _context.StudentSections.Include(x => x.Student).FirstOrDefaultAsync(x => x.Student.UserId == user.Id && x.SectionId == Question.SectionId && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN) == null)
                {
                    return new JsonResult(null);
                }

                return Ok();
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
        [HttpGet("ExamSubmitResource")]
        public IActionResult ExamSubmitResource()
        {
            return new JsonResult(new
            {
                Title = _sharedLocalizer["SubmitEvaluationMessageAlert"].Value,
                Body = _sharedLocalizer["ConfirmSendExamBodyMessage"].Value,
                CancelButton = _sharedLocalizer["ListAllTestCancelButton"].Value
            });
        }
        //public static Stream GenerateStreamFromString(string data)
        //{
        //    var base64Data = System.Text.RegularExpressions.Regex.Match(data, @"data:image/(?<type>.+?),(?<data>.+)").Groups["data"].Value;
        //    var binData = Convert.FromBase64String(base64Data);
        //    var stream = new MemoryStream(binData);
        //    var Image = new System.Drawing.Bitmap(stream);
        //    return stream;
        //}
        private async Task<string> AddQuestionSC(AddQuestionTypeViewModel viewModel, VQuestion myQuestion)
        {
            try
            {
                if (viewModel == null || viewModel.Alternatives == null || viewModel.Alternatives.Count < 2)
                {
                    return "Error";
                }

                var hasValid = false;
                for (var i = 0; i < viewModel.Alternatives.Count; i++)
                {
                    if (viewModel.Alternatives[i].IsValid != null)
                    {
                        hasValid = true;
                    }
                }
                if (!hasValid)
                {
                    return "Error";
                }

                var alternatives = await _context.Alternatives.Where(x => x.VQuestionId == viewModel.QuestionId).ToListAsync();
                foreach (var a in alternatives)
                {
                    _context.Alternatives.Remove(a);
                }

                var files = Request.Form.Files.Where(x => x.Name.Contains("Alternatives")).ToList();
                for (var i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    var a = file.Name.Split("viewModel[Alternatives][").Last().Split("][File]").First();
                    var index = Int32.Parse(file.Name.Split("viewModel[Alternatives][").Last().Split("][File]").First());
                    if (file.Length <= ConstantHelpers.MAX_CONTENTLENGTH)
                    {
                        var extension = Path.GetExtension(file.FileName);
                        var storage = new CloudStorageService(_storageCredentials);
                        viewModel.Alternatives[index].Image = await storage.UploadFile(file.OpenReadStream(), ConstantHelpers.CONTENT_EVALUATIONS, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);
                    }
                }

                foreach (var alt in viewModel.Alternatives)
                {
                    var alternative = new Alternative
                    {
                        Description = string.IsNullOrEmpty(alt.Description) ? "" : alt.Description,
                        IsValid = alt.IsValid == null ? false : true,
                        VQuestionId = myQuestion.Id,
                        Image = alt.Image
                    };
                    myQuestion.Alternatives.Add(alternative);
                    await _context.Alternatives.AddAsync(alternative);
                }
                return "OK";
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return "Error";
            }
        }
        private async Task<string> AddQuestionMC(AddQuestionTypeViewModel viewModel, VQuestion myQuestion)
        {
            try
            {
                if (viewModel == null || viewModel.Alternatives == null || viewModel.Alternatives.Count < 2)
                {
                    return "Error";
                }
                var percentage = 0M;
                var hasValid = false;
                for (int i = 0; i < viewModel.Alternatives.Count; i++)
                {
                    if (viewModel.Alternatives[i].Description == "" || viewModel.Alternatives[i].Description == null)
                    {
                        return "Error";
                    }

                    if (viewModel.Alternatives[i].IsValid != null)
                    {
                        hasValid = true;
                    }
                    if (viewModel.Alternatives[i].Percentage >= 0)
                    {
                        percentage += viewModel.Alternatives[i].Percentage;
                    }
                }
                if (!hasValid)
                {
                    return "Error";
                }
                if (percentage <= 0)
                {
                    return "Error";
                }

                var alternatives = await _context.Alternatives.Where(x => x.VQuestionId == viewModel.QuestionId).ToListAsync();
                foreach (var a in alternatives)
                {
                    _context.Alternatives.Remove(a);
                }
                foreach (var alt in viewModel.Alternatives)
                {
                    var alternative = new Alternative
                    {
                        Description = alt.Description,
                        IsValid = alt.IsValid == null ? false : true,
                        VQuestion = myQuestion,
                        Percentage = alt.Percentage,
                    };
                    myQuestion.Alternatives.Add(alternative);
                    await _context.Alternatives.AddAsync(alternative);
                }
                return "OK";
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return "Error";
            }
        }
        private async Task<string> AddQuestionTF(AddQuestionTypeViewModel viewModel, VQuestion myQuestion)
        {
            try
            {
                if (viewModel == null || viewModel.Alternatives == null || viewModel.Alternatives.Count != 2)
                {
                    return "Error";
                }

                var hasValid = false;
                for (int i = 0; i < 2; i++)
                {
                    if (viewModel.Alternatives[i].IsValid != null)
                    {
                        hasValid = true;
                    }
                }

                if (!hasValid)
                {
                    return "Error";
                }

                foreach (var alternative in viewModel.Alternatives)
                {
                    if (alternative.AlternativeId != null)
                    {
                        var alternativetemp = _context.Alternatives.FirstOrDefault(x => x.Id == alternative.AlternativeId);
                        alternativetemp.Description = alternative.Description;
                        alternativetemp.IsValid = alternative.IsValid != null ? true : false;
                        alternativetemp.VQuestion = myQuestion;
                        alternativetemp.VQuestionId = myQuestion.Id;
                        _context.Alternatives.Update(alternativetemp);
                    }
                }
                bool tf = true;
                foreach (var alt in viewModel.Alternatives)
                {
                    if (alt.AlternativeId == null)
                    {
                        var alternative = new Alternative
                        {
                            IsValid = alt.IsValid != null ? true : false,
                            Description = tf ? "True" : "False",
                            VQuestion = myQuestion
                        };
                        alternative.VQuestion.Id = myQuestion.Id;
                        myQuestion.Alternatives.Add(alternative);
                        await _context.Alternatives.AddAsync(alternative);
                    }
                    tf = !tf;
                }
                return "OK";
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return "Error";
            }
        }
        private async Task<string> AddQuestionPA(AddQuestionTypeViewModel viewModel, VQuestion myQuestion)
        {
            try
            {
                if (viewModel == null || viewModel.SubQuestions == null || viewModel.SubQuestions.Count < 2)
                {
                    return "Error";
                }

                for (int i = 0; i < viewModel.SubQuestions.Count; i++)
                {
                    if (viewModel.SubQuestions[i].Description == "" || viewModel.SubQuestions[i].Answer == "")
                    {
                        return "Error";
                    }
                }
                var sqs = await _context.SubQuestions.Where(x => x.VQuestionId == viewModel.QuestionId).ToListAsync();
                foreach (SubQuestion s in sqs)
                {
                    _context.SubQuestions.Remove(s);
                }
                foreach (var alternative in viewModel.SubQuestions)
                {
                    if (alternative.SubQuestionId != null)
                    {
                        var alternativetemp = _context.SubQuestions.FirstOrDefault(x => x.Id == alternative.SubQuestionId);
                        alternativetemp.Description = alternative.Description;
                        alternativetemp.Answer = alternative.Answer ?? " ";
                        alternativetemp.VQuestion = myQuestion;
                        alternativetemp.VQuestionId = myQuestion.Id;
                        _context.SubQuestions.Update(alternativetemp);
                    }
                }
                foreach (var alternative in viewModel.SubQuestions)
                {
                    if (alternative.SubQuestionId == null)
                    {
                        var alt = new SubQuestion
                        {
                            Answer = alternative.Answer ?? " ",
                            Description = alternative.Description,
                            VQuestion = myQuestion
                        };
                        alt.VQuestion.Id = myQuestion.Id;
                        alternative.Answer = alternative.Answer ?? " ";
                        myQuestion.SubQuestions.Add(alt);
                        await _context.SubQuestions.AddAsync(alt);
                    }
                }
                return "OK";
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return "Error";
            }
        }
        private async Task<string> AddQuestionNU(AddQuestionTypeViewModel viewModel, VQuestion myQuestion)
        {
            try
            {
                #region validating Answers from the viewmodel
                if (viewModel == null || viewModel.Numbers == null || viewModel.Numbers.Count == 0)
                {
                    return "Error";
                }
                #endregion validating Answers 

                var numbers = await _context.Numbers.Where(x => x.VQuestionId == myQuestion.Id).ToListAsync();

                Number number;

                foreach (var item in viewModel.Numbers)
                {
                    if (item.NumberId == null)
                    {
                        number = new Number();
                        await _context.Numbers.AddAsync(number);
                    }
                    else
                    {
                        number = await _context.Numbers.FirstOrDefaultAsync(x => x.Id == item.NumberId.Value);
                        numbers.Remove(number);
                    }

                    number.Answer = Convert.ToDecimal(item.Answer.Value);
                    number.Error = Convert.ToDecimal(item.Error.Value);
                    number.VQuestion = myQuestion;
                }

                _context.Numbers.RemoveRange(numbers);

                return "OK";
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return "Error";
            }
        }
        private async Task<string> AddQuestionLW(AddQuestionTypeViewModel viewModel, VQuestion myQuestion)
        {
            try
            {
                #region validating Answers from the viewmodel
                var listerrorsSubgroup = new List<int>();
                if (viewModel.GroupChoices.Count != 0)
                {
                    for (int i = 0; i < viewModel.GroupChoices.Count; i++)
                    {
                        if (viewModel.GroupChoices[i].Choices.Count == 0)
                        {
                            listerrorsSubgroup.Add(i);
                        }
                        if (viewModel.GroupChoices[i].Choices.Count != 0)
                        {
                            int atLeastOne = 0;
                            foreach (var val in viewModel.GroupChoices[i].Choices)
                            {
                                if (val.Description == "" || val.Description == null)
                                {
                                    listerrorsSubgroup.Add(i);
                                }
                                if (val.Selected)
                                {
                                    atLeastOne++;
                                }
                            }
                            if (atLeastOne == 0)
                            {
                                listerrorsSubgroup.Add(i);
                            }
                        }
                    }
                }
                if (listerrorsSubgroup.Count != 0)
                {
                    return "Error";
                }
                #endregion validating Answers 
                #region Validated Answers Saved here
                #region Editing if there are some in db
                ///eliminar Group choice && choice if it exist
                #endregion Editing 
                if (viewModel.GroupChoices[0].GroupChoiceId == null)
                {
                    var gcs = await _context.GroupChoices.Where(x => x.VQuestionId == viewModel.QuestionId).ToListAsync();
                    foreach (var gc in gcs)
                    {
                        var cs = await _context.Choices.Where(x => x.GroupChoiceId == gc.Id).ToListAsync();
                        foreach (Choice c in cs)
                        {
                            _context.Choices.Remove(c);
                        }
                        _context.GroupChoices.Remove(gc);
                    }
                    await _context.SaveChangesAsync();
                }
                #region Saving new alternatives
                //myQuestion
                int index = 0;
                foreach (var gp in viewModel.GroupChoices)
                {
                    var gptemp = new GroupChoice();
                    if (gp.GroupChoiceId.HasValue)
                    {
                        gptemp = _context.GroupChoices.FirstOrDefault(x => x.Id == gp.GroupChoiceId);
                    }

                    gptemp.Group = index;
                    gptemp.VQuestionId = myQuestion.Id;
                    foreach (var choi in gp.Choices)
                    {
                        var choitemp = new Choice();
                        if (choi.ChoiceId.HasValue)
                        {
                            choitemp = _context.Choices.FirstOrDefault(x => x.Id == choi.ChoiceId.Value);
                        }

                        choitemp.Description = choi.Description;
                        choitemp.GroupChoiceId = gptemp.Id;
                        choitemp.GroupChoice = gptemp;
                        choitemp.Selected = choi.Selected;
                        choitemp.GroupChoice.Id = gptemp.Id;
                        if (!choi.ChoiceId.HasValue)
                        {
                            await _context.Choices.AddAsync(choitemp);
                        }
                        else
                        {
                            _context.Choices.Update(choitemp);
                        }

                        gptemp.Choices.Add(choitemp);
                    }
                    if (!gp.GroupChoiceId.HasValue)
                    {
                        await _context.GroupChoices.AddAsync(gptemp);
                    }
                    else
                    {
                        _context.GroupChoices.Update(gptemp);
                    }

                    myQuestion.GroupChoices.Add(gptemp);
                    index++;
                }
                #endregion Saving new alternatives 
                #endregion Validated Answer Were Saved here
                return "OK";
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return "Error";
            }
        }
        private async Task<string> AddQuestionDT(AddQuestionTypeViewModel viewModel, VQuestion myQuestion)
        {
            try
            {
                var listerrorsSubgroup = new List<int>();
                if (viewModel.GroupChoices.Count != 0)
                {
                    for (int i = 0; i < viewModel.GroupChoices.Count; i++)
                    {
                        if (viewModel.GroupChoices[i].Choices.Count == 0)
                        {
                            listerrorsSubgroup.Add(i);
                        }

                        if (viewModel.GroupChoices[i].Choices.Count != 0)
                        {
                            foreach (var val in viewModel.GroupChoices[i].Choices)
                            {
                                if (val.Description == "" || val.Description == null)
                                {
                                    listerrorsSubgroup.Add(i);
                                }
                            }
                        }
                    }
                }
                if (listerrorsSubgroup.Count != 0)
                {
                    return "Error";
                }
                var gcs = await _context.GroupChoices.Where(x => x.VQuestionId == viewModel.QuestionId).ToListAsync();
                foreach (var gc in gcs)
                {
                    var cs = await _context.Choices.Where(x => x.GroupChoiceId == gc.Id).ToListAsync();
                    foreach (var c in cs)
                    {
                        _context.Choices.Remove(c);
                    }
                    _context.GroupChoices.Remove(gc);
                }
                int index = 0;
                foreach (var gp in viewModel.GroupChoices)
                {
                    var gptemp = new GroupChoice();
                    if (gp.GroupChoiceId.HasValue)
                    {
                        gptemp = _context.GroupChoices.FirstOrDefault(x => x.Id == gp.GroupChoiceId);
                    }

                    gptemp.Group = index;
                    gptemp.VQuestionId = myQuestion.Id;
                    foreach (var choi in gp.Choices)
                    {
                        var choitemp = new Choice();
                        if (choi.ChoiceId.HasValue)
                        {
                            choitemp = _context.Choices.FirstOrDefault(x => x.Id == choi.ChoiceId.Value);
                        }

                        choitemp.Description = choi.Description;
                        choitemp.GroupChoiceId = gptemp.Id;
                        choitemp.GroupChoice = gptemp;
                        choitemp.Selected = true;
                        choitemp.GroupChoice.Id = gptemp.Id;
                        if (!choi.ChoiceId.HasValue)
                        {
                            await _context.Choices.AddAsync(choitemp);
                        }
                        else
                        {
                            _context.Choices.Update(choitemp);
                        }

                        gptemp.Choices.Add(choitemp);
                    }
                    if (!gp.GroupChoiceId.HasValue)
                    {
                        await _context.GroupChoices.AddAsync(gptemp);
                    }
                    else
                    {
                        _context.GroupChoices.Update(gptemp);
                    }

                    myQuestion.GroupChoices.Add(gptemp);
                    index++;
                }
                return "OK";
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return "Error";
            }
        }
        private async Task<string> AddQuestionDI(AddQuestionTypeViewModel viewModel, VQuestion myQuestion)
        {
            try
            {
                if (viewModel == null || viewModel.SubImagens == null || viewModel.SubImagens.Count < 2)
                {
                    return "Error";
                }

                int numberimageuploaded = 0;
                if (viewModel.ImageRoute.Length == 81 || viewModel.ImageRoute.Length == 82 || viewModel.ImageRoute.Length == 75)
                {
                    myQuestion.ImageRoute = viewModel.ImageRoute;
                }
                else
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    numberimageuploaded++;
                }
                var subImagens = await _context.SubImages.Where(x => x.VQuestionId == myQuestion.Id).ToListAsync();
                foreach (var i in subImagens)
                {
                    _context.SubImages.Remove(i);
                }
                await _context.SaveChangesAsync();

                foreach (var si in viewModel.SubImagens)
                {
                    var sitemp = new SubImage
                    {
                        VQuestionId = myQuestion.Id
                    };
                    int length = si.ImageRoute.Length;
                    if (si.ImageRoute.Length == 81 || si.ImageRoute.Length == 82 || si.ImageRoute.Length == 75)
                    {
                        sitemp.ImageRoute = si.ImageRoute;
                    }
                    else
                    {
                        var storage = new CloudStorageService(_storageCredentials);
                        numberimageuploaded++;
                    }
                    sitemp.X = si.X;
                    sitemp.Y = si.Y;
                    sitemp.H = si.H;
                    sitemp.W = si.W;
                    sitemp.A = si.A;
                    await _context.SubImages.AddAsync(sitemp);
                    myQuestion.SubImagens.Add(sitemp);
                }
                myQuestion.W = viewModel.W;
                myQuestion.H = viewModel.H;
                myQuestion.A = viewModel.A;
                return "OK";
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return "Error";
            }
        }
        private async Task<string> AddQuestionCA(AddQuestionTypeViewModel viewModel, VQuestion myQuestion)
        {
            try
            {
                var alternatives = await _context.CalculatedAlternatives.Where(x => x.VQuestionId == viewModel.QuestionId).ToListAsync();
                foreach (var a in alternatives)
                {
                    _context.CalculatedAlternatives.Remove(a);
                }
                var variables = await _context.Variables.Where(x => viewModel.Variables.Select(y => y.VariableId).Contains(x.Id)).ToListAsync();
                foreach (var a in variables)
                {
                    _context.Variables.Remove(a);
                }

                foreach (var si in viewModel.AlternativesCalc)
                {
                    var alterCalc = new CalculatedAlternative
                    {
                        Calification = si.Calification,
                        Formula = si.Formula,
                        Error = si.Error
                    };
                    await _context.CalculatedAlternatives.AddAsync(alterCalc);
                    myQuestion.AlternativesCalculated.Add(alterCalc);
                }
                foreach (var si in viewModel.Variables)
                {
                    var calc = new Variable
                    {
                        Max = si.Max,
                        Min = si.Min,
                        Name = si.Name
                    };
                    await _context.Variables.AddAsync(calc);
                    myQuestion.Variables.Add(calc);
                }
                myQuestion.Format = viewModel.Format;
                myQuestion.Count = viewModel.Count;
                return "OK";
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return ex.Message;
            }
        }
        private async Task<string> AddQuestionEN(AddQuestionTypeViewModel viewModel, VQuestion myQuestion)
        {
            try
            {
                if (viewModel.Rubrics.Count() > 0)
                {
                    for (var i = 0; i < viewModel.Rubrics.Count; i++)
                    {
                        QuestionRubric rubricItem = null;

                        if (viewModel.Rubrics[i].Id.HasValue)
                        {
                            rubricItem = await _context.QuestionRubrics.FirstAsync(x => x.Id == viewModel.Rubrics[i].Id);

                            if (viewModel.Rubrics[i].Deleted)
                            {
                                var details = await _context.QuestionRubricDetails.Where(x => x.QuestionRubricId == viewModel.Rubrics[i].Id).ToListAsync();
                                _context.QuestionRubricDetails.RemoveRange(details);
                                _context.QuestionRubrics.Remove(rubricItem);
                                continue;
                            }
                        }
                        else
                        {
                            rubricItem = new QuestionRubric
                            {
                                VQuestionId = myQuestion.Id
                            };
                            await _context.QuestionRubrics.AddAsync(rubricItem);
                        }

                        decimal value = 0;

                        if (viewModel.Rubrics[i].Score != null)
                        {
                            decimal.TryParse(viewModel.Rubrics[i].Score.Replace(".", ","), out value);
                        }

                        rubricItem.Score = value;

                        rubricItem.Description = viewModel.Rubrics[i].Description;

                        if (viewModel.RubricType == ConstantHelpers.HOMEWORK_TYPE_RUBRIC.ADVANCED)
                        {
                            for (var j = 0; j < viewModel.Rubrics[i].Details.Count; j++)
                            {
                                QuestionRubricDetail rubricItemDetail = null;

                                if (viewModel.Rubrics[i].Details[j].Id.HasValue)
                                {
                                    rubricItemDetail = await _context.QuestionRubricDetails.FirstOrDefaultAsync(x => x.Id == viewModel.Rubrics[i].Details[j].Id);

                                    if (viewModel.Rubrics[i].Details[j].Deleted)
                                    {
                                        _context.QuestionRubricDetails.Remove(rubricItemDetail);
                                        continue;
                                    }
                                }
                                else
                                {
                                    rubricItemDetail = new QuestionRubricDetail
                                    {
                                        QuestionRubricId = rubricItem.Id
                                    };
                                    await _context.QuestionRubricDetails.AddAsync(rubricItemDetail);
                                }

                                value = 0;
                                if (viewModel.Rubrics[i].Details[j].Score != null)
                                {
                                    decimal.TryParse(viewModel.Rubrics[i].Details[j].Score.Replace(".", ","), out value);
                                }
                                rubricItemDetail.Score = value;
                                rubricItemDetail.Description = viewModel.Rubrics[i].Details[j].Description;
                            }
                        }
                    }
                }

                return "OK";
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return ex.ToString();
            }
        }
        private async Task<string> AddQuestionIE(AddQuestionTypeViewModel viewModel, VQuestion myQuestion)
        {
            try
            {
                if (viewModel == null || viewModel.SubInputs == null || viewModel.SubInputs.Count < 2)
                {
                    return "Error";
                }

                int numberimageuploaded = 0;
                if (viewModel.ImageRoute.Length == 75 || viewModel.ImageRoute.Length == 82)
                {
                    myQuestion.ImageRoute = viewModel.ImageRoute;
                }
                else
                {
                    var storage = new CloudStorageService(_storageCredentials);
                    numberimageuploaded++;
                }
                var subInputs = await _context.SubInputs.Where(x => x.VQuestionId == myQuestion.Id).ToListAsync();
                foreach (var i in subInputs)
                {
                    _context.SubInputs.Remove(i);
                }
                await _context.SaveChangesAsync();

                foreach (var si in viewModel.SubInputs)
                {
                    var sitemp = new SubInput
                    {
                        VQuestionId = myQuestion.Id
                    };
                    sitemp.Answer = si.Answer;
                    sitemp.X = si.X;
                    sitemp.Y = si.Y;
                    sitemp.H = si.H;
                    sitemp.W = si.W;
                    sitemp.A = si.A;
                    await _context.SubInputs.AddAsync(sitemp);
                    myQuestion.SubInputs.Add(sitemp);
                }
                myQuestion.W = viewModel.W;
                myQuestion.H = viewModel.H;
                myQuestion.A = viewModel.A;
                return "OK";
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return "Error";
            }
        }

        [HttpPost("AddQuestion")]
        [DisableRequestSizeLimit]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> AddQuestion(AddQuestionTypeViewModel viewModel)
        {
            try
            {
                var examStundent = await _context.VExamStudents.FirstOrDefaultAsync(x => x.VExamId == viewModel.ExamId);
                if (examStundent != null)
                {
                    return new JsonResult(new { Type = "Error", Title = _sharedLocalizer["ErrorMessageAlert"].Value, Body = _sharedLocalizer["ErrorMessageAlertExam"].Value, Cancel = _sharedLocalizer["ButtonOkMessageAlert"].Value });
                }

                VQuestion myQuestion;
                if (viewModel.QuestionId.HasValue)
                {
                    myQuestion = await _context.VQuestions.FirstOrDefaultAsync(x => x.Id == viewModel.QuestionId);
                }
                else
                {
                    myQuestion = new VQuestion()
                    {
                        VExamId = viewModel.ExamId.Value,
                        Type = viewModel.Type,
                    };
                    await _context.VQuestions.AddAsync(myQuestion);
                }

                myQuestion.RubricType = viewModel.RubricType;
                myQuestion.Value = viewModel.Value.Value;
                myQuestion.Description = viewModel.Description;
                myQuestion.FeedbackLow = viewModel.FeedbackLow == null ? "" : viewModel.FeedbackLow;
                myQuestion.FeedbackHigh = viewModel.FeedbackHigh == null ? "" : viewModel.FeedbackHigh;
                myQuestion.FeedbackMedium = viewModel.FeedbackMedium == null ? "" : viewModel.FeedbackMedium;

                var message = "";
                switch (viewModel.Type)
                {
                    case "MC": message = await AddQuestionMC(viewModel, myQuestion); break;
                    case "SC": message = await AddQuestionSC(viewModel, myQuestion); break;
                    case "TF": message = await AddQuestionTF(viewModel, myQuestion); break;
                    case "PA": message = await AddQuestionPA(viewModel, myQuestion); break;
                    case "NU": message = await AddQuestionNU(viewModel, myQuestion); break;
                    case "LW": message = await AddQuestionLW(viewModel, myQuestion); break;
                    case "DT": message = await AddQuestionDT(viewModel, myQuestion); break;
                    case "DI": message = await AddQuestionDI(viewModel, myQuestion); break;
                    case "CA": message = await AddQuestionCA(viewModel, myQuestion); break;
                    case "EN": message = await AddQuestionEN(viewModel, myQuestion); break;
                    case "IE": message = await AddQuestionIE(viewModel, myQuestion); break;
                }

                if (viewModel.Duration != null)
                {
                    myQuestion.Duration = TimeSpan.FromMinutes(viewModel.Duration.Value);
                    var questions = await _context.VQuestions.Where(x => x.VExamId == viewModel.ExamId && x.Id != viewModel.QuestionId && x.Duration != null).Select(x => x.Duration).ToListAsync();
                    var minutes = questions.Select(x => x.Value.TotalMinutes).Sum() + viewModel.Duration.Value;
                    var exam = await _context.VExams.Where(x => x.Id == viewModel.ExamId).FirstOrDefaultAsync();
                    exam.LongTime = TimeSpan.FromMinutes(minutes);
                }

                if (viewModel.FileNeeded && Request.Form.Files.Count > 0 && Request.Form.Files.Any(x => x.Name == "viewModel[File]"))
                {
                    var file = Request.Form.Files.First(x => x.Name == "viewModel[File]");
                    if (file.Length <= ConstantHelpers.MAX_CONTENTLENGTH)
                    {
                        var extension = Path.GetExtension(file.FileName);
                        var storage = new CloudStorageService(_storageCredentials);
                        myQuestion.ImageRoute = await storage.UploadFile(file.OpenReadStream(), ConstantHelpers.CONTENT_EVALUATIONS, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);
                    }
                    else
                    {
                        return new JsonResult(new { Message = "Error" + viewModel.Type, title = _sharedLocalizer["ErrorMessageAlert"].Value, confirmacion = _sharedLocalizer["QuestionSaveDescription"].Value });
                    }
                }

                if (message == "OK")
                {
                    await _context.SaveChangesAsync();
                    return new JsonResult(new { Type = "Success", Message = _sharedLocalizer["SuccessMessageBody"].Value, title = _sharedLocalizer["SuccesMessageAlert"].Value, confirmacion = _sharedLocalizer["QuestionSaveDescription"].Value });
                }
                else
                {
                    return new JsonResult(new { Message = "Error" + viewModel.Type, title = _sharedLocalizer["ErrorMessageAlert"].Value, confirmacion = _sharedLocalizer["QuestionSaveDescription"].Value });
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return new JsonResult(new { Message = "Error" + viewModel.Type, title = _sharedLocalizer["ErrorMessageAlert"].Value, confirmacion = _sharedLocalizer["ErrorMessageAlert"].Value });
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("change-status")]
        public async Task<IActionResult> ChangeStatus(Guid e)
        {
            var exam = await _context.VExams.FirstOrDefaultAsync(x => x.Id == e);
            exam.Show = !exam.Show;
            await _context.SaveChangesAsync();
            return Ok(exam.Show);
        }

        [HttpPost("EndEvaluation")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> SaveProgress(Alldata datavm)
        {
            var now = DateTime.UtcNow;
            var user = await GetCurrentUserAsync();
            var isStudent = User.IsInRole(ConstantHelpers.ROLE_STUDENT);

            var exam = await _context.VExams.Where(x => x.Id == datavm.e).Select(x => new
            {
                id = x.Id,
                attempts = x.Attempts,
                sectionId = x.Content.SectionId,
                dateEnd = x.DateEnd,
                duration = x.LongTime
            }).FirstAsync();

            var examStudent = await _context.VExamStudents.Where(x => x.VExamId == datavm.e && x.StudentId == user.Id).Include(x => x.ExamResolutions).FirstOrDefaultAsync();

            if (examStudent == null)
            {
                examStudent = new VExamStudent
                {
                    VExamId = datavm.e.Value,
                    StudentId = user.Id,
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
                    ReceivedDate = now
                };
                await _context.ExamResolutions.AddAsync(examResolution);
            }

            examResolution.State = datavm.Mode ? "RF" : "NR";
            examResolution.ReceivedDate = now;
            examResolution.Duration = now.Subtract(examResolution.StartDate);

            if (isStudent && ((exam.dateEnd.AddMinutes(5) < now)))
            {
                await _context.SaveChangesAsync();

                return BadRequest(new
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
                    //await _context.VExamDetails.AddRangeAsync(vexamDetails);
                }

                for (var k = 0; k < datavm.data.Count; k++)
                {
                    var tem = datavm.data[k];

                    var question = await _context.VQuestions.FirstOrDefaultAsync(x => x.Id == tem.Idquestion);
                    float puntaje = 0;
                    //maxcalification += question.Value;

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
                    detail.StudentId = user.Id;
                    detail.VQuestionId = tem.Idquestion.Value;
                    detail.Type = tem.Type;
                    detail.UpdatedAt = now;
                    detail.ExamResolutionId = examResolution.Id;

                    #region tipos de pregunta
                    var validanswers = 0;
                    var invalidanswers = 0;
                    var validPercentage = 0M;
                    var invalidPercentage = 0M;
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
                    if (tem.Type == "MC")
                    {
                        var alternatives = await _context.Alternatives.Where(x => x.VQuestionId == tem.Idquestion).ToListAsync();
                        for (var i = 0; i < tem.Elements?.Count; i++)
                        {
                            if (tem.Elements[i] != null && tem.Elements[i] != "" && tem.Elements[i] != "-")
                            {
                                var alt = alternatives.Where(x => x.Id == Guid.Parse(tem.Elements[i])).FirstOrDefault();
                                if (alt != null && alt.IsValid)
                                {
                                    validanswers++;
                                    validPercentage = validPercentage + alt.Percentage;
                                }
                                else
                                {
                                    invalidanswers++;
                                    invalidPercentage = invalidPercentage + (alt == null ? 0 : alt.Percentage);
                                }
                            }
                        }

                        for (var i = 0; i < tem.Elements?.Count; i++)
                        {
                            detail.Elements.Add(new Element
                            {
                                Option = tem.Elements[i],
                                Index = i
                            });
                        }

                        var totalscore = (validPercentage + invalidPercentage) * question.Value;
                        puntaje = Convert.ToSingle((totalscore < 0 ? 0 : totalscore) / 100);
                        if (puntaje > Convert.ToSingle(question.Value))
                        {
                            puntaje = Convert.ToSingle(question.Value);
                        }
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
                    if (tem.Type == "PA")
                    {
                        var cont = 0;
                        var distractors = 0;
                        var subQuestions = await _context.SubQuestions.Where(x => x.VQuestionId == tem.Idquestion).ToListAsync();
                        if (tem.Elements != null)
                        {
                            for (var i = 0; i < subQuestions.Count; i++)
                            {
                                if (tem.Elements[i] != "" && tem.Elements[i] != "-" && Guid.Parse(tem.Elements[i]) == subQuestions[i].Id)
                                {
                                    cont++;
                                }
                                if (string.IsNullOrWhiteSpace(subQuestions[i].Answer))
                                {
                                    distractors++;
                                }
                            }
                        }

                        puntaje = cont * (float)(question.Value) / (subQuestions.Count - distractors);
                        {
                            for (var i = 0; i < tem.Elements?.Count; i++)
                            {
                                detail.Elements.Add(new Element
                                {
                                    Option = tem.Elements[i],
                                    Index = i
                                });
                            }
                        }
                    }
                    if (tem.Type == "NU")
                    {
                        var numbers = await _context.Numbers.Where(x => x.VQuestionId == tem.Idquestion).ToListAsync();
                        foreach (var num in numbers)
                        {
                            if (num.Answer + num.Error >= tem.Num && num.Answer - num.Error <= tem.Num)
                            {
                                puntaje = (float)(question.Value);
                            }
                        }
                        detail.Num = tem.Num.Value;
                    }
                    if (tem.Type == "LW")
                    {
                        var cont = 0;
                        var groupChoices = await _context.Choices.Include(x => x.GroupChoice).Where(x => x.GroupChoice.VQuestionId == tem.Idquestion).Where(x => x.Selected == true).ToListAsync();
                        if (tem.Elements != null)
                        {
                            for (var i = 0; i < groupChoices.Count; i++)
                            {
                                if (tem.Elements.Any(x => (x == "" || x == "-") ? false : Guid.Parse(x) == groupChoices[i].Id))
                                {
                                    cont++;
                                }
                            }
                        }

                        puntaje = cont * (float)(question.Value) / groupChoices.Count;
                        {
                            for (var i = 0; i < tem?.Elements?.Count; i++)
                            {
                                detail.Elements.Add(new Element
                                {
                                    Option = tem.Elements[i],
                                    Index = i
                                });
                            }
                        }
                    }
                    if (tem.Type == "DT")
                    {
                        var cont = 0;
                        var groupChoices = await _context.Choices.Include(x => x.GroupChoice).Where(x => x.GroupChoice.VQuestionId == tem.Idquestion && x.Selected == true).ToListAsync();
                        if (tem.Elements != null)
                        {
                            for (var i = 0; i < groupChoices.Count; i++)
                            {
                                if (tem.Elements[i] != null && tem.Elements[i] != "" && tem.Elements[i] != "-")
                                {
                                    if (Guid.Parse(tem.Elements[i]) == groupChoices[i].Id)
                                    {
                                        cont++;
                                    }
                                }
                            }
                        }

                        puntaje = cont * (float)(question.Value) / groupChoices.Count;
                        {
                            for (var i = 0; i < tem.Elements?.Count; i++)
                            {
                                detail.Elements.Add(new Element
                                {
                                    Option = tem.Elements[i],
                                    Index = i
                                });
                            }
                        }
                    }
                    if (tem.Type == "DI")
                    {
                        var cont = 0;
                        var subImagens = await _context.SubImages.Where(x => x.VQuestionId == tem.Idquestion).ToListAsync();
                        if (tem.Elements != null)
                        {
                            for (var i = 0; i < subImagens.Count; i++)
                            {
                                if (tem.Elements[i] != null && tem.Elements[i] != "" && tem.Elements[i] != "-")
                                {
                                    if (Guid.Parse(tem.Elements[i]) == subImagens[i].Id)
                                    {
                                        cont++;
                                    }
                                }
                            }
                        }

                        puntaje = cont * (float)(question.Value) / subImagens.Count;
                        {
                            for (var i = 0; i < tem.Elements?.Count; i++)
                            {
                                detail.Elements.Add(new Element
                                {
                                    Option = tem.Elements[i],
                                    Index = i
                                });
                            }
                        }
                    }
                    if (tem.Type == "IE")
                    {
                        var cont = 0;
                        var subInputs = await _context.SubInputs.Where(x => x.VQuestionId == tem.Idquestion).ToListAsync();
                        if (tem.Elements != null)
                        {
                            for (var i = 0; i < subInputs.Count; i++)
                            {
                                if (tem.Elements[i] != null && tem.Elements[i] != "" && tem.Elements[i] != "-")
                                {
                                    if (Guid.Parse(tem.Elements[i]) == subInputs[i].Id)
                                    {
                                        cont++;
                                    }
                                }
                            }
                        }

                        puntaje = cont * (float)(question.Value) / subInputs.Count;
                        {
                            for (var i = 0; i < tem.Elements?.Count; i++)
                            {
                                detail.Elements.Add(new Element
                                {
                                    Option = tem.Elements[i],
                                    Index = i
                                });
                            }
                        }
                    }
                    if (tem.Type == "CA")
                    {
                        var alternativesC = await _context.CalculatedAlternatives.Where(x => x.VQuestionId == tem.Idquestion).ToListAsync();
                        if (alternativesC.Count == 1)
                        {
                            if (tem.Option == "true")
                            {
                                puntaje = (float)(question.Value);
                            }
                            detail.Num = tem.Num.Value;
                        }
                        else
                        {
                            for (var i = 0; i < alternativesC.Count; i++)
                            {
                                if (tem.Option != null && tem.Option != "" && tem.Option != "-")
                                {
                                    if (alternativesC[i].Id == Guid.Parse(tem.Option))
                                    {
                                        puntaje = (float)(question.Value) * (float)alternativesC[i].Calification / 100;
                                    }
                                }
                            }

                            detail.Option = tem.Option;
                        }

                        for (var i = 0; i < tem.Elements?.Count; i++)
                        {
                            detail.Elements.Add(new Element
                            {
                                Option = tem.Elements[i],
                                Index = i
                            });
                        }
                    }
                    if (tem.Type == "EN")
                    {
                        if (tem.Idquestion != null)
                        {
                            detail.Text = tem.Textessay;
                            if (!isStudent && tem.Textessay != "")
                            {
                                puntaje += (float)(question.Value);
                            }
                        }

                        detail.IsQualified = false;
                        examStudent.State = datavm.Mode ? "PC" : "NR";
                        examResolution.State = datavm.Mode ? "PC" : "NR";
                    }

                    if (Request.Form.Files.Count > 0 && isStudent)
                    {
                        var files = Request.Form.Files.Where(x => x.Name.Contains($"datavm[data][{k}][files]"));

                        if (files.Count() > 0 && detail.Elements != null)
                        {
                            _context.Elements.RemoveRange(detail.Elements);
                        }

                        for (var f = 0; f < files.Count(); f++)
                        {
                            var extension = Path.GetExtension(files.ElementAt(f).FileName);
                            var storage = new CloudStorageService(_storageCredentials);

                            detail.Elements.Add(new Element
                            {
                                Option = await storage.UploadFile(files.ElementAt(f).OpenReadStream(), ConstantHelpers.CONTENT_EVALUATIONS, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA),
                                Index = f
                            });
                        }
                    }
                    #endregion

                    if (!isStudent)
                    {
                        PuntajexPregunta.Add(puntaje);
                    }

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
                var questions = await _context.VQuestions.Where(x => x.VExamId == exam.id).ToListAsync();
                var obtainedScore = 0M;
                var maxcalification = 0M;
                //var totalScore = 0M;
                foreach (var item in questions)
                {
                    var questiondetail = vexamDetails.Where(x => x.VQuestionId == item.Id).FirstOrDefault();
                    if (questiondetail != null)
                    {
                        obtainedScore += questiondetail.PointsObtained;
                        maxcalification += questiondetail.MaxPoints;
                        //totalScore += questiondetail.MaxPoints;
                    }
                }

                examResolution.Points = obtainedScore;
                examResolution.MaxPoints = maxcalification;
                examResolution.PointsBase20 = obtainedScore * 20 / maxcalification;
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
                if (isStudent)
                {
                    await _context.SaveChangesAsync();
                    Response.Cookies.Delete("ExamState");
                }
                return new JsonResult(new
                {
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Puntaje = !datavm.Mode ? "" : examResolution?.PointsBase20.ToString("0.00") ?? "0.00",
                    Puntajes = !datavm.Mode ? null : PuntajexPregunta,
                    Body = !datavm.Mode ? "Su examen ha sido guardado con éxito." : _sharedLocalizer["SuccesSubmitEvaluationMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value,
                    Url = isStudent ? Url.Action("Index", "Qualification", new { s = exam.sectionId }) : "",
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
        private protected string GetQuestionType(string qtype)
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

        [HttpGet("pregunta/{id}")]
        public async Task QuestionDownload(Guid id)
        {
            var question = await _context.VQuestions.Where(x => x.Id == id).Select(x => new
            {
                fileReference = x.ImageRoute,
                fileName = x.ImageRoute
            }).FirstOrDefaultAsync();

            using var mem = new MemoryStream();
            var storage = new CloudStorageService(_storageCredentials);
            await storage.TryDownload(mem, ConstantHelpers.CONTENT_EVALUATIONS, question.fileReference);
            var fileName = Path.GetFileName(question.fileName).FileFormat();
            var text = $"inline;filename=\"{fileName.Split("/").Last().Normalize().Replace(' ', '_')}\"";

            HttpContext.Features.Get<IHttpBodyControlFeature>().AllowSynchronousIO = true;

            HttpContext.Response.Headers["Content-Disposition"] = text;
            mem.Position = 0;
            mem.CopyTo(HttpContext.Response.Body);
        }
    }
}
