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
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.LAURASSIA.Attributes;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.LAURASSIA.Services.BigBlueButton;
using AKDEMIC.LAURASSIA.Services.Teams;
using AKDEMIC.LAURASSIA.Services.WebEx;
using AKDEMIC.LAURASSIA.Services.WebEx.Models;
using AKDEMIC.LAURASSIA.Services.Zoom;
using AKDEMIC.LAURASSIA.ViewModels.Unit;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client.Extensions.Msal;

namespace AKDEMIC.LAURASSIA.Controllers.Web.Course
{
    //[EnableCors("CorsPolicy")]
    [EnableCors("Google")]
    [Route("web/unit")]
    public class UnitController : BaseController
    {
        private readonly IZoomService _zoomService;
        private readonly IWebExService _webExService;
        private readonly ITeamService _teamService;
        private readonly IBigBlueButtonService _bigBlueButonService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public UnitController(
            AkdemicContext context,
            IZoomService zoomService,
            IWebExService webExService,
            ITeamService teamService,
            IActionContextAccessor accessor,
            IWebHostEnvironment hostingEnvironment,
            UserManager<ApplicationUser> userManager,
            IBigBlueButtonService bigBlueButonService,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _zoomService = zoomService;
            _webExService = webExService;
            _teamService = teamService;
            _storageCredentials = storageCredentials;
            _bigBlueButonService = bigBlueButonService;
        }

        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> Index(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s) && !User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                if (User.IsInRole(ConstantHelpers.ROLE_TEACHER) || User.IsInRole(ConstantHelpers.ROLE_MANAGER) || User.IsInRole(ConstantHelpers.ROLE_MANAGER_LAURASSIA) || User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                {
                    return RedirectToAction(nameof(IndexProfessor), "Unit", new { s });
                }
                else
                {
                    return View();
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction("Index", "Course");
            }
        }

        [HttpGet("teacher")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPER + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR)]
        public async Task<IActionResult> IndexProfessor(Guid s)
        {
            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            return View();
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER_STUDENT + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR)]
        [HttpGet("listbysection")]
        public async Task<IActionResult> GetUnits(Guid s)
        {
            try
            {
                var result = await _context.Contents.Where(x => x.SectionId == s).Select(x => new
                {
                    contentId = x.Id,
                    name = x.Name,
                    sectionId = s,
                    state = true
                }).ToListAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(null);
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR)]
        [HttpPost("guardar")]
        public async Task<IActionResult> SaveUnit(ContentViewModel model)
        {
            try
            {
                var termId = Guid.Empty;

                var cookie = Request.Cookies["Term"];

                if (cookie != null)
                {
                    termId = Guid.Parse(cookie);
                }

                if (termId == Guid.Empty)
                {
                    termId = await _context.Terms.Where(x => x.Status == 1).Select(x => x.Id).FirstOrDefaultAsync();
                }

                var courseId = await _context.Sections.Where(x => x.Id == model.SectionId).Select(x => x.CourseTerm.CourseId).FirstAsync();
                var courseSyllabus = await _context.CourseSyllabus.Where(x => x.TermId == termId && x.CourseId == courseId).FirstOrDefaultAsync();
                if (courseSyllabus == null)
                {
                    courseSyllabus = new CourseSyllabus()
                    {
                        CourseId = courseId,
                        TermId = termId,
                        Summary = "",
                        GraduateProfile = "",
                        Competences = "",
                        LearningAchievement = "",
                        TeachingMethodologicalStrategies = "",
                        MethodologicalLearningStrategies = "",
                        MethodologicalResearchStrategies = "",
                        MethodologicalStrategiesOfSocialResponsability = "",
                        VirtualTeachingMethodologicalStrategies = "",
                        LearningProductEntity = "",
                        LearningProductPresentationDate = "",
                        DidacticMaterials = "",
                        BasicBibliographicReferences = "",
                        ComplementaryBibliographicReferences = "",
                        ElectronicBibliographicReferences = "",
                        IntellectualProductionBibliographicReferences = "",
                        Raiting = ""
                    };
                    await _context.CourseSyllabus.AddAsync(courseSyllabus);
                    await _context.SaveChangesAsync();
                }

                CourseUnit courseUnit;

                if (model.Id.HasValue)
                {
                    courseUnit = await _context.CourseUnits.FirstAsync(x => x.Id == model.Id);
                }
                else
                {
                    courseUnit = new CourseUnit()
                    {
                        AcademicProgressPercentage = 0,
                        CourseSyllabusId = courseSyllabus.Id,
                        Number = 0,
                        WeekNumberEnd = 0,
                        WeekNumberStart = 0,
                        Weighing = 0
                    };
                    await _context.CourseUnits.AddAsync(courseUnit);
                }

                courseUnit.Name = model.Name;
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Text = _sharedLocalizer["SupportTextSuccesMessageAlert"].Value,
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Text = _sharedLocalizer["TextRequiredMessageAlert"].Value,
                    Title = _sharedLocalizer["ConexionErrorMessageAlert"].Value
                });
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR)]
        [HttpPost("eliminar/{id}")]
        public async Task<IActionResult> DeleteUnit(Guid id)
        {
            try
            {
                var unit = await _context.CourseUnits.FirstOrDefaultAsync(x => x.Id == id);

                if (unit != null)
                {
                    _context.CourseUnits.Remove(unit);
                    await _context.SaveChangesAsync();
                }

                return Ok(new
                {
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Message = _sharedLocalizer["SuccessMessageBody"].Value,
                    Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Message = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value
                });
            }
        }

        [Authorize]
        [HttpGet("{sectionId}/get")]
        public async Task<IActionResult> GetUnitsV2(Guid sectionId)
        {
            try
            {
                var termId = await _context.Sections.Where(x => x.Id == sectionId).Select(x => x.CourseTerm.TermId).FirstOrDefaultAsync();
                var courseId = await _context.Sections.Where(x => x.Id == sectionId).Select(x => x.CourseTerm.CourseId).FirstAsync();
                var courseSyllabusId = await _context.CourseSyllabus.Where(x => x.TermId == termId && x.CourseId == courseId).Select(x => x.Id).FirstOrDefaultAsync();

                var result = await _context.CourseUnits.Where(x => x.CourseSyllabusId == courseSyllabusId).OrderBy(x => x.Number).Select(x => new
                {
                    id = x.Id,
                    name = x.Name,
                    contents = x.Contents.Where(y => y.SectionId == sectionId).OrderBy(y => y.Index).Select(y => new
                    {
                        id = y.Id,
                        show = false,
                        name = y.Name,
                        description = y.Description,
                        courseUnitId = y.CourseUnitId
                    }).ToList()
                }).ToListAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [Authorize]
        [HttpGet("contenidos/{id}")]
        public async Task<IActionResult> GetContents(Guid id)
        {
            try
            {
                var user = (await GetCurrentUserAsync());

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
                    Owner = user.UserName == z.CreatedBy || user.Email == z.CreatedBy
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
                    Owner = user.UserName == z.CreatedBy || user.Email == z.CreatedBy
                }).ToListAsync();

                var homeworks = await _context.Homeworks.Where(x => x.ContentId == id && (User.IsInRole(ConstantHelpers.ROLE_TEACHER) || !x.IsRecovery || (x.IsRecovery && x.RecoveryHomeworkStudents.Any(y => y.Student.UserId == user.Id)))).Select(z => new ActivityViewModel
                {
                    Id = z.Id,
                    Name = z.Title,
                    SectionId = z.Content.SectionId,
                    ContentId = z.ContentId,
                    Activity = "homework",
                    Show = z.Show,
                    Date = z.DateBegin,
                    Owner = user.UserName == z.CreatedBy || user.Email == z.CreatedBy
                }).ToListAsync();

                var exams = await _context.VExams.Where(x => x.ContentId == id && (User.IsInRole(ConstantHelpers.ROLE_TEACHER) || !x.IsRecovery || (x.IsRecovery && x.RecoveryExamStudents.Any(y => y.Student.UserId == user.Id)))).Select(z => new ActivityViewModel
                {
                    Id = z.Id,
                    Name = z.Title,
                    SectionId = z.Content.SectionId,
                    ContentId = z.ContentId,
                    Activity = "exam",
                    Show = z.Show,
                    Date = z.DateBegin,
                    Owner = user.UserName == z.CreatedBy || user.Email == z.CreatedBy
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
                    Owner = user.UserName == z.CreatedBy || user.Email == z.CreatedBy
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
                    Owner = user.UserName == z.CreatedBy || user.Email == z.CreatedBy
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

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR)]
        [HttpPost("contenidos/guardar")]
        [RequestFormSizeLimit(valueCountLimit: 52428800)]
        public async Task<IActionResult> SaveContent(ContentViewModel model)
        {
            try
            {
                Content content;

                if (model.Id.HasValue)
                {
                    content = await _context.Contents.FirstAsync(x => x.Id == model.Id);
                }
                else
                {
                    content = new Content();
                    content.Index = (byte)await _context.Contents.Where(x => x.SectionId == model.SectionId && x.CourseUnitId == model.CourseUnitId).CountAsync();
                    await _context.Contents.AddAsync(content);
                }

                content.Name = model.Name;
                content.Description = model.Description;
                content.CourseUnitId = model.CourseUnitId;
                content.SectionId = model.SectionId;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Text = _sharedLocalizer["SupportTextSuccesMessageAlert"].Value,
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Text = _sharedLocalizer["TextRequiredMessageAlert"].Value,
                    Title = _sharedLocalizer["ConexionErrorMessageAlert"].Value
                });
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + Helpers.ConstantHelpers.ROLE_SUPERVISOR)]
        [HttpPost("contenidos/orden/guardar")]
        public async Task<IActionResult> SaveOrderContent(OrderContentsViewModel model)
        {
            var contents = await _context.Contents.Where(x => x.SectionId == model.SectionId && x.CourseUnitId == model.UnitId).ToListAsync();

            for (var i = 0; i < model.List.Count; i++)
            {
                var content = contents.Where(x => x.Id == model.List[i].Id).FirstOrDefault();

                if (content != null)
                {
                    content.Index = model.List[i].Index;
                }
            }

            await _context.SaveChangesAsync();

            return Ok();
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpPost("contenidos/eliminar/{id}")]
        public async Task<IActionResult> DeleteContent(Guid id)
        {
            try
            {
                var content = await _context.Contents
                    .Include(x => x.Homeworks)
                    .Include(x => x.VExams)
                    .Include(x => x.Readings)
                    .Include(x => x.Resources)
                    .Include(x => x.VirtualClasses)
                    .Include(x => x.VForums)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (content != null)
                {
                    if (content.Homeworks.Count != 0 || content.VExams.Count != 0 || content.Readings.Count != 0 || content.Readings.Count != 0 || content.Resources.Count != 0 || content.VirtualClasses.Count != 0 || content.VForums.Count != 0)
                    {
                        return BadRequest(new
                        {
                            Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                            Message = _sharedLocalizer["Hay actividades y/o archivos relacionados"].Value,
                            Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value
                        });
                    }

                    _context.Contents.Remove(content);
                    await _context.SaveChangesAsync();
                }

                return Ok(new
                {
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Message = _sharedLocalizer["SuccessMessageBody"].Value,
                    Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Message = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value
                });
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("credenciales-api/{integration}")]
        public async Task<IActionResult> GetCredentials(string integration)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var credential = await _context.VirtualClassCredentials.Where(x => x.Teacher.UserId == user.Id && x.Site == integration).Select(x => new
                {
                    id = x.Id,
                    email = x.Email,
                    password = x.Password,
                    isValid = true
                }).FirstOrDefaultAsync();

                if (credential == null)
                    return Ok(new
                    {
                        id = "",
                        email = "",
                        password = "",
                        isValid = false
                    });

                return Ok(credential);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        [HttpPost("credenciales-api/{integration}")]
        public async Task<IActionResult> SetCredentials(CredentialViewModel model)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                var credential = await _context.VirtualClassCredentials.Where(x => x.TeacherId == user.Id && x.Site == model.Integration.ToString()).FirstOrDefaultAsync();
                if (credential == null)
                {
                    credential = new VirtualClassCredential()
                    {
                        TeacherId = user.Id,
                        Site = model.Integration.ToString()
                    };
                    await _context.VirtualClassCredentials.AddAsync(credential);
                }
                credential.Password = model.Password;
                credential.Email = model.Email;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Text = "Credenciales guardadas correctamente.",
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpPost("recursos/guardar")]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> SaveResource(ResourceViewModel model)
        {
            try
            {
                var unitId = await _context.Contents.Where(x => x.Id == model.ContentId).Select(x => x.CourseUnitId).FirstOrDefaultAsync();
                var storage = new CloudStorageService(_storageCredentials);
                var files = Request.Form.Files;
                var extension = "";
                var returnurl = "";

                if (string.IsNullOrEmpty(model.Name))
                {
                    return BadRequest(new
                    {
                        Text = "El campo Nombre se encuentra vacío.",
                        Title = _sharedLocalizer["ErrorMessageAlert"].Value
                    });
                }

                switch (model.Activity)
                {
                    #region Unit

                    case "unit":

                        //var storage = new CloudStorageService(_storageCredentials);
                        Resource resource;

                        if (model.Type == CORE.Helpers.ConstantHelpers.Laurassia.Resource.File && files != null && files.Count() > 1)
                        {
                            var resources = new List<Resource>();
                            for (var i = 0; i < files.Count; i++)
                            {
                                var file = files[i];
                                resource = new Resource()
                                {
                                    ContentId = model.ContentId,
                                    Name = model.Name,
                                    Show = true,
                                    Type = model.Type,
                                    Url = await storage.UploadFile(file.OpenReadStream(), ConstantHelpers.CONTENT_CONTENT, Path.GetExtension(file.FileName).ToLower(), CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA)
                                };
                                resources.Add(resource);
                            }
                            await _context.Resources.AddRangeAsync(resources);
                        }
                        else
                        {
                            if (model.Id.HasValue)
                            {
                                resource = await _context.Resources.Where(x => x.Id == model.Id).FirstOrDefaultAsync();
                            }
                            else
                            {
                                resource = new Resource();
                                resource.Show = true;
                                await _context.Resources.AddAsync(resource);
                            }

                            resource.ContentId = model.ContentId;
                            resource.Type = model.Type;
                            resource.Name = model.Name;

                            if (model.Type == CORE.Helpers.ConstantHelpers.Laurassia.Resource.File && files != null && files.Count() > 0)
                            {
                                var file = files.First();
                                extension = Path.GetExtension(file.FileName).ToLower();
                                if (file.Length <= ConstantHelpers.MAX_CONTENTLENGTH && extension.Length > 1)
                                {
                                    var path = await storage.UploadFile(file.OpenReadStream(), ConstantHelpers.CONTENT_CONTENT, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);
                                    resource.Url = path;
                                }
                            }
                            else
                            {
                                resource.Url = model.Url;
                            }
                        }

                        await _context.SaveChangesAsync();
                        break;

                    #endregion Unit

                    #region Exam

                    case "exam":
                        VExam exam;
                        if (model.Id.HasValue)
                        {
                            exam = await _context.VExams.Where(x => x.Id == model.Id).FirstOrDefaultAsync();
                        }
                        else
                        {
                            exam = new VExam();
                            exam.Show = true;
                            await _context.VExams.AddAsync(exam);
                        }
                        exam.ContentId = model.ContentId;
                        //exam.UnitId = unitId;
                        exam.Title = model.Name;
                        exam.Attempts = 1;
                        exam.LongTime = new TimeSpan(1, 0, 0);
                        exam.DateBegin = DateTime.UtcNow;
                        exam.DateEnd = DateTime.UtcNow.AddMonths(1);
                        await _context.SaveChangesAsync();

                        returnurl = Url.Action("AddEvaluation", "Evaluations", new { s = model.SectionId, e = exam.Id });
                        break;

                    #endregion Exam

                    #region Homework

                    case "homework":
                        Homework homework;
                        if (model.Id.HasValue)
                        {
                            homework = await _context.Homeworks.Where(x => x.Id == model.Id).FirstOrDefaultAsync();
                        }
                        else
                        {
                            homework = new Homework();
                            homework.Show = true;
                            await _context.Homeworks.AddAsync(homework);
                        }

                        homework.ContentId = model.ContentId;
                        //homework.UnitId = unitId;
                        homework.Title = model.Name;
                        homework.Attempts = 1;
                        homework.IsGroup = false;
                        homework.Description = "";
                        homework.DateBegin = DateTime.UtcNow;
                        homework.DateEnd = DateTime.UtcNow.AddMonths(1);
                        homework.RubricItems = new List<RubricItem>() {
                            new RubricItem(){
                                Description = "Calificación total",
                                Score = 20
                            }
                        };
                        var userhomework = await GetCurrentUserAsync();
                        var objAnnoucement = new SectionAnnouncement();
                        objAnnoucement.Title = model.Name;
                        objAnnoucement.Content = string.IsNullOrEmpty(model.Description) ? model.Name : model.Description;
                        objAnnoucement.DateBegin = DateTime.UtcNow;
                        objAnnoucement.UserId = userhomework.Id;
                        objAnnoucement.DateEnd = DateTime.UtcNow.AddMonths(1);
                        objAnnoucement.State = "ACT";
                        objAnnoucement.SectionId = model.SectionId;
                        objAnnoucement.HomeworkId = homework.Id;
                        await _context.SectionAnnouncements.AddAsync(objAnnoucement);

                        await _context.SaveChangesAsync();
                        returnurl = Url.Action("AddHomework", "Homework", new { s = model.SectionId, h = homework.Id });
                        break;

                    #endregion Homework

                    #region Forum

                    case "forum":
                        VForum forum;
                        if (model.Id.HasValue)
                        {
                            forum = await _context.VForums.Where(x => x.Id == model.Id).FirstOrDefaultAsync();
                        }
                        else
                        {
                            forum = new VForum();
                            forum.Show = true;
                            await _context.VForums.AddAsync(forum);
                        }

                        forum.ContentId = model.ContentId;
                        //forum.UnitId = unitId;
                        forum.Name = model.Name;
                        forum.TeacherId = (await GetCurrentUserAsync()).Id;
                        forum.DateBegin = DateTime.UtcNow;
                        forum.DateEnd = DateTime.UtcNow.AddMonths(1);
                        forum.QualificationMode = true;
                        await _context.SaveChangesAsync();
                        returnurl = Url.Action("AddForum", "Forum", new { s = model.SectionId, f = forum.Id });
                        break;

                    #endregion Forum

                    #region Reading

                    case "reading":

                        var reading = new Reading()
                        {
                            ContentId = model.ContentId,
                            Title = model.Name,
                            Description = model.Description,
                            //UnitId = unitId,
                            Show = true,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };

                        //var files = Request.Form.Files;
                        if (files != null && files.Count() > 0)
                        {
                            var file = files.First();
                            extension = Path.GetExtension(file.FileName).ToLower();
                            if (file.Length < ConstantHelpers.MAX_CONTENTLENGTH && extension.Length > 1)
                            {
                                var path = await storage.UploadFile(file.OpenReadStream(), ConstantHelpers.CONTENT_CONTENT, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);
                                reading.Url = path;
                            }
                        }

                        await _context.Readings.AddAsync(reading);
                        await _context.SaveChangesAsync();
                        break;

                    #endregion Reading

                    case "class":

                        if (model.Minutes == null || model.Minutes == 0)
                        {
                            return BadRequest(new
                            {
                                Text = "Ingrese un valor numérico en minutos mayor que 0.",
                                Title = "Error",

                            });
                        }

                        var culture = Request.HttpContext.Features.Get<IRequestCultureFeature>().RequestCulture.Culture.Name;

                        var datetime = new DateTime();

                        if (model.Start.Length == 15)
                        {
                            model.Start = model.Start.Insert(11, "0");
                        }

                        model.Start = model.Start.Replace("  ", " ");

                        if (culture == "en")
                        {
                            datetime = DateTime.ParseExact(model.Start, "MM/dd/yyyy HH:mm", null);
                        }
                        else
                        {
                            datetime = DateTime.ParseExact(model.Start, "dd/MM/yyyy HH:mm", null);
                        }

                        var user = await GetCurrentUserAsync();

                        VirtualClass virtualClass;

                        await _context.SectionAnnouncements.AddAsync(new SectionAnnouncement
                        {
                            Title = model.Name,
                            Content = string.IsNullOrEmpty(model.Description) ? model.Name : model.Description,
                            DateBegin = datetime.ToUtcDateTime(),
                            UserId = user.Id,
                            DateEnd = datetime.ToUtcDateTime().AddMinutes(model.Minutes.Value),
                            State = "ACT",
                            SectionId = model.SectionId
                        });

                        var credentials = await _context.VirtualClassCredentials.Where(x => x.TeacherId == user.Id && x.Site == model.Integration.ToString()).FirstOrDefaultAsync();

                        if (credentials == null)
                        {
                            credentials = new VirtualClassCredential()
                            {
                                TeacherId = user.Id,
                                Email = user.Email,
                                Site = model.Integration.ToString()
                            };
                            await _context.VirtualClassCredentials.AddAsync(credentials);
                        }

                        switch (model.Integration)
                        {
                            case ConstantHelpers.Laurassia.VirtualClass.Integration.NONE:

                                #region NONE

                                virtualClass = new VirtualClass()
                                {
                                    ContentId = model.ContentId,
                                    Description = model.Description,
                                    JoinUrl = model.Url,
                                    Start = datetime.ToUtcDateTime(),
                                    End = datetime.ToUtcDateTime().AddMinutes(model.Minutes.Value),
                                    Name = model.Name,
                                    UserId = "",
                                    Identifier = null,
                                    VirtualClassCredentialId = credentials.Id,
                                    Integration = ConstantHelpers.Laurassia.VirtualClass.Integration.NONE,
                                    Show = true
                                };

                                await _context.VirtualClass.AddAsync(virtualClass);
                                await _context.SaveChangesAsync();

                                #endregion

                                break;

                            case ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX:

                                #region WEBEX

                                var greeting = await _context.Sections.Where(x => x.Id == model.SectionId).Select(x => $"{x.CourseTerm.Course.Code} {x.CourseTerm.Course.Name} {x.Code}").FirstOrDefaultAsync();

                                var students = await _context.StudentSections.Where(x => x.SectionId == model.SectionId && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Select(x => x.Student.User).Select(x => new
                                {
                                    email = x.Email,
                                    studentId = x.Id,
                                    first_name = x.Name,
                                    username = x.UserName,
                                    last_name = $"{x.PaternalSurname} {x.MaternalSurname}"
                                }).ToListAsync();

                                var config = new WebExCredential()
                                {
                                    Password = credentials.Password,
                                    WebExId = credentials.Email
                                };

                                var webexParams = new AddMeetingModel()
                                {
                                    Duration = model.Minutes.Value.ToString(),
                                    Name = model.Name,
                                    StartDate = datetime.ToString("MM/dd/yyyy HH:mm:ss"),
                                    MaxNumberUsers = students.Count + 1,
                                    Greeting = greeting,
                                    Attendees = students.Select(x => new Attendee
                                    {
                                        Email = $"{x.username}@{CORE.Helpers.GeneralHelpers.GetTheme()}.edu.pe",
                                        Name = $"{x.first_name} {x.last_name}"
                                    }).ToList()
                                };

                                var id = await _webExService.AddMeeting(config, webexParams);

                                virtualClass = new VirtualClass()
                                {
                                    ContentId = model.ContentId,
                                    Description = model.Description,
                                    JoinUrl = "",
                                    Start = datetime.ToUtcDateTime(),
                                    End = datetime.ToUtcDateTime().AddMinutes(model.Minutes.Value),
                                    Integration = Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX,
                                    Name = model.Name,
                                    UserId = "",
                                    Identifier = id,
                                    Show = true
                                };

                                if (string.IsNullOrEmpty(model.Url))
                                {
                                    virtualClass.VirtualClassCredentialId = credentials.Id;
                                }

                                await _context.VirtualClass.AddAsync(virtualClass);

                                var virtualClassStudents = new List<VirtualClassStudent>() {
                                    new VirtualClassStudent() {
                                        StudentId = user.Id,
                                        Email = user.Email,
                                        VirtualClassId = virtualClass.Id,
                                        Url = ""
                                    }
                                };

                                for (var i = 0; i < students.Count; i++)
                                {
                                    var student = students[i];
                                    var virtualClassStudent = new VirtualClassStudent()
                                    {
                                        StudentId = student.studentId,
                                        Email = student.email,
                                        VirtualClassId = virtualClass.Id,
                                        Url = ""
                                    };
                                    virtualClassStudents.Add(virtualClassStudent);
                                }

                                await _context.VirtualClassStudents.AddRangeAsync(virtualClassStudents);
                                await _context.SaveChangesAsync();

                                #endregion WEBEX

                                break;

                            case ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM:

                                #region ZOOM

                                var userId = await _zoomService.GetUserId(credentials.Email);

                                if (userId == null)
                                {
                                    return BadRequest(new
                                    {
                                        Text = _sharedLocalizer["Usuario no encontrado."].Value,
                                        Title = _sharedLocalizer["ConexionErrorMessageAlert"].Value
                                    });
                                }

                                var zoomParams = new Services.Zoom.Models.AddMeetingModel()
                                {
                                    UserId = userId,
                                    Name = model.Name,
                                    StartTime = datetime,
                                    Duration = model.Minutes.Value,
                                    Description = model.Description
                                };

                                var addMeetingResult = await _zoomService.AddMeeting(zoomParams);

                                virtualClass = new VirtualClass()
                                {
                                    UserId = userId,
                                    Name = model.Name,
                                    Start = datetime.ToUtcDateTime(),
                                    VirtualClassCredentialId = credentials.Id,
                                    Integration = Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM,
                                    Identifier = addMeetingResult.id,
                                    Description = model.Description,
                                    JoinUrl = addMeetingResult.join_url,
                                    End = datetime.ToUtcDateTime().AddMinutes(model.Minutes.Value),
                                    RegisterUrl = "",
                                    ContentId = model.ContentId,
                                    Show = true
                                };
                                await _context.VirtualClass.AddAsync(virtualClass);
                                await _context.SaveChangesAsync();

                                #endregion ZOOM

                                break;

                            case ConstantHelpers.Laurassia.VirtualClass.Integration.MEET:

                                #region MEET

                                virtualClass = new VirtualClass
                                {
                                    UserId = user.Id,
                                    Name = model.Name,
                                    Start = datetime.ToUtcDateTime(),
                                    VirtualClassCredentialId = credentials.Id,
                                    Integration = Helpers.ConstantHelpers.Laurassia.VirtualClass.Integration.MEET,
                                    Description = model.Description,
                                    End = datetime.ToUtcDateTime().AddMinutes(model.Minutes.Value),
                                    ContentId = model.ContentId,
                                    Identifier = model.GoogleId,
                                    JoinUrl = model.Hangout,
                                    Show = true
                                };

                                await _context.VirtualClass.AddAsync(virtualClass);
                                await _context.SaveChangesAsync();

                                #endregion MEET

                                break;

                            case ConstantHelpers.Laurassia.VirtualClass.Integration.BBB:

                                #region BBB

                                virtualClass = new VirtualClass()
                                {
                                    UserId = "",
                                    Name = model.Name,
                                    Start = datetime.ToUtcDateTime(),
                                    VirtualClassCredentialId = credentials.Id,
                                    Integration = ConstantHelpers.Laurassia.VirtualClass.Integration.BBB,
                                    Identifier = "",
                                    Description = model.Description,
                                    JoinUrl = "",
                                    End = datetime.ToUtcDateTime().AddMinutes(model.Minutes.Value),
                                    RegisterUrl = "",
                                    ContentId = model.ContentId,
                                    Show = true
                                };

                                await _context.VirtualClass.AddAsync(virtualClass);
                                await _context.SaveChangesAsync();

                                #endregion BBB

                                break;

                            case ConstantHelpers.Laurassia.VirtualClass.Integration.TEAMS:

                                #region TEAMS

                                var result = await _teamService.AddMeeting(credentials.Email, credentials.Password, datetime.ToUtcDateTime(), datetime.ToUtcDateTime().AddMinutes(model.Minutes.Value), model.Name);

                                virtualClass = new VirtualClass()
                                {
                                    UserId = "",
                                    Name = model.Name,
                                    Start = datetime.ToUtcDateTime(),
                                    VirtualClassCredentialId = credentials.Id,
                                    Integration = ConstantHelpers.Laurassia.VirtualClass.Integration.TEAMS,
                                    Identifier = result.Id,
                                    Description = model.Description,
                                    JoinUrl = result.JoinWebUrl,
                                    End = datetime.ToUtcDateTime().AddMinutes(model.Minutes.Value),
                                    RegisterUrl = "",
                                    ContentId = model.ContentId,
                                    Show = true
                                };

                                await _context.VirtualClass.AddAsync(virtualClass);
                                await _context.SaveChangesAsync();

                                #endregion BBB

                                break;
                        }

                        break;
                }

                return Ok(new
                {
                    url = returnurl,
                    Text = _sharedLocalizer["SupportTextSuccesMessageAlert"].Value,
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Text = _sharedLocalizer["TextRequiredMessageAlert"].Value,
                    Title = _sharedLocalizer["ConexionErrorMessageAlert"].Value
                });
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpPost("recursos/{activity}/visibilidad/{id}/{visible}")]
        public async Task<IActionResult> VisibilityResource(string activity, bool visible, Guid id)
        {
            switch (activity)
            {
                case "unit":
                    var unit = await _context.Resources.FirstOrDefaultAsync(x => x.Id == id);
                    if (unit != null) unit.Show = visible;
                    break;

                case "exam":
                    var exam = await _context.VExams.FirstOrDefaultAsync(x => x.Id == id);
                    if (exam != null) exam.Show = visible;
                    break;

                case "forum":
                    var forum = await _context.VForums.FirstOrDefaultAsync(x => x.Id == id);
                    if (forum != null) forum.Show = visible;
                    break;

                case "homework":
                    var homework = await _context.Homeworks.FirstOrDefaultAsync(x => x.Id == id);
                    if (homework != null) homework.Show = visible;
                    break;

                case "reading":
                    var reading = await _context.Readings.FirstOrDefaultAsync(x => x.Id == id);
                    if (reading != null) reading.Show = visible;
                    break;

                case "class":
                    var conference = await _context.VirtualClass.FirstOrDefaultAsync(x => x.Id == id);
                    if (conference != null) conference.Show = visible;
                    break;
            }

            await _context.SaveChangesAsync();

            return Ok();
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("recursos/buscar")]
        public async Task<IActionResult> SearchResource(Guid sectionId)
        {
            var termId = await _context.Sections.Where(x => x.Id == sectionId).Select(x => x.CourseTerm.TermId).FirstOrDefaultAsync();
            var courseId = await _context.Sections.Where(x => x.Id == sectionId).Select(x => x.CourseTerm.CourseId).FirstAsync();
            var courseSyllabusId = await _context.CourseSyllabus.Where(x => x.TermId == termId && x.CourseId == courseId).Select(x => x.Id).FirstOrDefaultAsync();

            var query = await _context.CourseUnits.Where(x => x.CourseSyllabusId == courseSyllabusId).OrderBy(x => x.Number).Select(x => new
            {
                id = x.Id,
                name = x.Name,
                contents = x.Contents.Where(y => y.SectionId == sectionId).OrderBy(y => y.Index).Select(y => new
                {
                    id = y.Id,
                    name = y.Name,
                    selected = false,
                    units = y.Resources.Select(z => new
                    {
                        Id = z.Id,
                        Name = z.Name,
                        Url = z.Url,
                        Activity = z.GetType().Name,
                        //Activity = "unit",
                        Date = z.CreatedAt.Value
                    }).OrderBy(z => z.Date).ToList(),
                    forums = y.VForums.Select(z => new
                    {
                        Id = z.Id,
                        Name = z.Name,
                        Url = "",
                        Activity = z.GetType().Name,
                        //Activity = "forum",
                        Date = z.DateBegin
                    }).OrderBy(z => z.Date).ToList(),
                    homeworks = y.Homeworks.Select(z => new
                    {
                        Id = z.Id,
                        Name = z.Title,
                        Url = "",
                        Activity = z.GetType().Name,
                        //Activity = "homework",
                        Date = z.DateBegin
                    }).OrderBy(z => z.Date).ToList(),
                    exams = y.VExams.Select(z => new
                    {
                        Id = z.Id,
                        Name = z.Title,
                        Url = "",
                        Activity = z.GetType().Name,
                        //Activity = "exam",
                        Date = z.DateBegin
                    }).OrderBy(z => z.Date).ToList(),
                    readings = y.Readings.Select(z => new
                    {
                        Id = z.Id,
                        Name = z.Title,
                        Url = "",
                        Activity = z.GetType().Name,
                        //Activity = "reading",
                        Date = z.CreatedAt.Value
                    }).OrderBy(z => z.Date).ToList()
                }).ToList()
            }).ToListAsync();

            var result = query.Select(x => new
            {
                id = x.id,
                name = x.name,
                contents = x.contents.Select(y => new
                {
                    id = y.id,
                    name = y.name,
                    selected = false,
                    resources = y.units.Union(y.forums).Union(y.homeworks).Union(y.exams).Union(y.readings).ToList()
                }).ToList()
            }).ToList();

            return Ok(result);
        }

        [HttpPost("importar-recursos")]
        public async Task<IActionResult> Import(ImportResourcesViewModel model)
        {
            var unitId = await _context.Contents.Where(x => x.Id == model.ContentId).Select(x => x.CourseUnitId).FirstAsync();
            var user = await GetCurrentUserAsync();

            for (var i = 0; i < model.Resources.Count; i++)
            {
                switch (model.Resources[i].Activity)
                {
                    case "Resource":
                        var _resource = await _context.Resources.FirstAsync(x => x.Id == model.Resources[i].Id);
                        await _context.Resources.AddAsync(new Resource()
                        {
                            Show = true,
                            Url = _resource.Url,
                            Type = _resource.Type,
                            Name = _resource.Name,
                            ContentId = model.ContentId
                        });
                        break;

                    case "VForum":
                        var _forum = await _context.VForums.Include(x => x.VForumFiles).FirstAsync(x => x.Id == model.Resources[i].Id);
                        await _context.VForums.AddAsync(new VForum()
                        {
                            Show = true,
                            //UnitId = unitId,
                            Name = _forum.Name,
                            TeacherId = user.Id,
                            DateEnd = _forum.DateEnd,
                            ContentId = model.ContentId,
                            DateBegin = _forum.DateBegin,
                            Description = _forum.Description,
                            QualificationMode = _forum.QualificationMode,
                            VForumFiles = _forum.VForumFiles.Select(x => new VForumFile
                            {
                                FileUrl = x.FileUrl,
                                FileName = x.FileName
                            }).ToList()
                        });
                        break;

                    case "Homework":
                        var _homework = await _context.Homeworks.Include(x => x.HomeworkFiles).Include(x => x.RubricItems).ThenInclude(x => x.RubricItemDetails).FirstAsync(x => x.Id == model.Resources[i].Id);
                        await _context.Homeworks.AddAsync(new Homework()
                        {
                            Show = true,
                            IsGroup = false,
                            //UnitId = unitId,
                            Title = _homework.Title,
                            DateEnd = _homework.DateEnd,
                            ContentId = model.ContentId,
                            Attempts = _homework.Attempts,
                            DateBegin = _homework.DateBegin,
                            RubricType = _homework.RubricType,
                            Description = _homework.Description,
                            FileExtension = _homework.FileExtension,
                            HomeworkFiles = _homework.HomeworkFiles.Select(x => new HomeworkFile
                            {
                                FileName = x.FileName,
                                FileUrl = x.FileUrl
                            }).ToList(),
                            RubricItems = _homework.RubricItems.Select(x => new RubricItem
                            {
                                Score = x.Score,
                                Description = x.Description,
                                RubricItemDetails = x.RubricItemDetails.Select(y => new RubricItemDetail
                                {
                                    Score = y.Score,
                                    Description = y.Description
                                }).ToList()
                            }).ToList()
                        });
                        break;

                    case "VExam":
                        var _exam = await _context.VExams
                            //.Include(x => x.ExamSegments)
                            .Include(x => x.VExamFeedback)
                            .Include(x => x.VQuestions).ThenInclude(x => x.Numbers)
                            .Include(x => x.VQuestions).ThenInclude(x => x.SubInputs)
                            .Include(x => x.VQuestions).ThenInclude(x => x.Variables)
                            .Include(x => x.VQuestions).ThenInclude(x => x.SubImagens)
                            .Include(x => x.VQuestions).ThenInclude(x => x.Alternatives)
                            .Include(x => x.VQuestions).ThenInclude(x => x.SubQuestions)
                            .Include(x => x.VQuestions).ThenInclude(x => x.VariablesCalculated)
                            .Include(x => x.VQuestions).ThenInclude(x => x.AlternativesCalculated)
                            .Include(x => x.VQuestions).ThenInclude(x => x.GroupChoices).ThenInclude(x => x.Choices)
                            .Include(x => x.VQuestions).ThenInclude(x => x.QuestionRubrics).ThenInclude(x => x.QuestionRubricDetails)
                            .FirstAsync(x => x.Id == model.Resources[i].Id);

                        await _context.VExams.AddAsync(new VExam()
                        {
                            Show = true,
                            //UnitId = unitId,
                            IsRecovery = false,
                            Title = _exam.Title,
                            GoBack = _exam.GoBack,
                            DateEnd = _exam.DateEnd,
                            LongTime = _exam.LongTime,
                            Attempts = _exam.Attempts,
                            IsShuffle = _exam.IsShuffle,
                            ContentId = model.ContentId,
                            DateBegin = _exam.DateBegin,
                            Description = _exam.Description,
                            QuestionLimit = _exam.QuestionLimit,
                            QuestionPaging = _exam.QuestionPaging,
                            VExamFeedback = _exam.VExamFeedback.Select(x => new VExamFeedback
                            {
                                End = x.End,
                                Text = x.Text,
                                Start = x.Start
                            }).ToList(),
                            VQuestions = _exam.VQuestions.Select(x => new VQuestion
                            {
                                A = x.A,
                                W = x.W,
                                H = x.H,
                                Type = x.Type,
                                Value = x.Value,
                                Format = x.Format,
                                ImageRoute = x.ImageRoute,
                                RubricType = x.RubricType,
                                FeedbackLow = x.FeedbackLow,
                                Description = x.Description,
                                FeedbackHigh = x.FeedbackHigh,
                                FeedbackMedium = x.FeedbackMedium,
                                Numbers = x.Numbers.Select(y => new Number
                                {
                                    Error = y.Error,
                                    Answer = y.Answer
                                }).ToList(),
                                SubInputs = x.SubInputs.Select(y => new SubInput
                                {
                                    A = y.A,
                                    W = y.W,
                                    H = y.H,
                                    X = y.X,
                                    Y = y.Y,
                                    Answer = y.Answer
                                }).ToList(),
                                Variables = x.Variables.Select(y => new Variable
                                {
                                    Min = y.Min,
                                    Max = y.Max,
                                    Name = y.Name
                                }).ToList(),
                                SubImagens = x.SubImagens.Select(y => new SubImage
                                {
                                    A = y.A,
                                    W = y.W,
                                    H = y.H,
                                    X = y.X,
                                    Y = y.Y,
                                    ImageRoute = y.ImageRoute
                                }).ToList(),
                                Alternatives = x.Alternatives.Select(y => new Alternative
                                {
                                    Image = y.Image,
                                    IsValid = y.IsValid,
                                    Percentage = y.Percentage,
                                    Description = y.Description
                                }).ToList(),
                                SubQuestions = x.SubQuestions.Select(y => new SubQuestion
                                {
                                    Answer = y.Answer,
                                    Description = y.Description
                                }).ToList(),
                                VariablesCalculated = x.VariablesCalculated.Select(y => new Calculated
                                {
                                    Min = y.Min,
                                    Max = y.Max
                                }).ToList(),
                                AlternativesCalculated = x.AlternativesCalculated.Select(y => new CalculatedAlternative
                                {
                                    Error = y.Error,
                                    Formula = y.Formula,
                                    Calification = y.Calification
                                }).ToList(),
                                GroupChoices = x.GroupChoices.Select(y => new GroupChoice
                                {
                                    Group = y.Group,
                                    Choices = y.Choices.Select(z => new Choice
                                    {
                                        Description = z.Description
                                    }).ToList()
                                }).ToList(),
                                QuestionRubrics = x.QuestionRubrics.Select(y => new QuestionRubric
                                {
                                    Score = y.Score,
                                    Description = y.Description,
                                    QuestionRubricDetails = y.QuestionRubricDetails.Select(z => new QuestionRubricDetail
                                    {
                                        Score = z.Score,
                                        Description = z.Description
                                    }).ToList()
                                }).ToList()
                            }).ToList()
                        });
                        break;

                    case "Reading":
                        var _reading = await _context.Readings.FirstAsync(x => x.Id == model.Resources[i].Id);
                        await _context.Readings.AddAsync(new Reading()
                        {
                            Show = true,
                            //UnitId = unitId,
                            Url = _reading.Url,
                            Title = _reading.Title,
                            ContentId = model.ContentId,
                            UpdatedAt = DateTime.UtcNow,
                            Description = _reading.Description
                        });
                        break;
                }
            }

            await _context.SaveChangesAsync();

            return Ok();
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpPost("recursos/{activity}/eliminar/{id}")]
        public async Task<IActionResult> DeleteResource(string activity, Guid id)
        {
            try
            {
                switch (activity)
                {
                    case "unit":
                        var unit = await _context.Resources.FirstOrDefaultAsync(x => x.Id == id);
                        if (unit != null)
                        {
                            _context.Resources.Remove(unit);
                            await _context.SaveChangesAsync();
                        }
                        break;

                    case "exam":
                        var exam = await _context.VExams.Include(x => x.VExamDetail).Include(x => x.VExamStudent).Include(x => x.Content).FirstOrDefaultAsync(x => x.Id == id);

                        if (exam.VExamStudent.Count != 0)
                        {
                            return BadRequest(new
                            {
                                Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                                Message = _sharedLocalizer["Hay exámenes resueltos"].Value,
                                Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value
                            });
                        }

                        if (exam != null)
                        {
                            var feedbacks = await _context.VExamFeedbacks.Where(x => x.VExamId == id).ToListAsync();
                            _context.VExamFeedbacks.RemoveRange(feedbacks);

                            var announcements = await _context.SectionAnnouncements.Where(x => x.VExamId == id).ToListAsync();
                            _context.SectionAnnouncements.RemoveRange(announcements);

                            var calendars = await _context.Calendars.Where(x => x.SectionId == exam.Content.SectionId && x.Url.Contains(exam.Id.ToString())).ToListAsync();
                            _context.Calendars.RemoveRange(calendars);

                            var examelements = await _context.Elements.Where(x => x.VExamDetail.VExamId == id).ToListAsync();
                            _context.Elements.RemoveRange(examelements);

                            var examResolutions = await _context.ExamResolutions.Where(x => x.ExamStudent.VExamId == id).ToListAsync();
                            _context.ExamResolutions.RemoveRange(examResolutions);

                            var examStudents = await _context.VExamStudents.Where(x => x.VExamId == id).ToListAsync();
                            _context.VExamStudents.RemoveRange(examStudents);

                            var segments = await _context.ExamSegments.Where(x => x.VExamId == id).ToListAsync();
                            _context.ExamSegments.RemoveRange(segments);

                            var recoveries = await _context.RecoveryExamStudents.Where(x => x.ExamId == id).ToListAsync();
                            _context.RecoveryExamStudents.RemoveRange(recoveries);

                            var questions = await _context.VQuestions.Where(x => x.VExamId == id).ToListAsync();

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
                        }
                        break;

                    case "forum":
                        var forum = await _context.VForums.Include(x => x.VForumChild).Where(x => x.Id == id).FirstAsync();

                        if (forum.VForumChild.Count != 0)
                        {
                            return BadRequest(new
                            {
                                Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                                Message = _sharedLocalizer["Hay comentarios en el foro"].Value,
                                Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value
                            });
                        }

                        if (forum != null)
                        {
                            _context.VForumChildren.RemoveRange(forum.VForumChild);

                            var files = await _context.VForumFiles.Where(x => x.VForumId == id).ToListAsync();
                            _context.VForumFiles.RemoveRange(files);

                            _context.VForums.Remove(forum);
                            await _context.SaveChangesAsync();
                        }
                        break;

                    case "homework":
                        var homework = await _context.Homeworks.Include(x => x.HomeworkStudent).Include(x => x.RubricItems).Include(x => x.Content).Include(x => x.HomeworkFiles).Where(x => x.Id == id).FirstAsync();

                        if (homework != null)
                        {
                            if (homework.HomeworkStudent.Count != 0)
                            {
                                return BadRequest(new
                                {
                                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                                    Message = _sharedLocalizer["Hay tareas enviadas"].Value,
                                    Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value
                                });
                            }

                            var announcements = await _context.SectionAnnouncements.Where(x => x.HomeworkId == id).ToListAsync();
                            _context.SectionAnnouncements.RemoveRange(announcements);

                            if (homework.IsRecovery)
                            {
                                var recoveryStudents = await _context.RecoveryHomeworkStudents.Where(x => x.Id == id).ToListAsync();
                                _context.RecoveryHomeworkStudents.RemoveRange(recoveryStudents);
                            }

                            _context.RubricItems.RemoveRange(homework.RubricItems);

                            var calendar = await _context.Calendars.FirstOrDefaultAsync(x => x.SectionId == homework.Content.SectionId && x.Title == homework.Title && x.DateBegin == homework.DateBegin);

                            if (calendar != null)
                            {
                                _context.Calendars.Remove(calendar);
                            }

                            if (homework.HomeworkFiles.Count > 0)
                            {
                                _context.HomeworkFiles.RemoveRange(homework.HomeworkFiles);
                            }

                            _context.Homeworks.Remove(homework);

                            await _context.SaveChangesAsync();
                        }
                        break;

                    case "reading":
                        var reading = await _context.Readings.Where(x => x.Id == id).FirstAsync();
                        if (reading != null)
                        {
                            _context.Readings.Remove(reading);
                            await _context.SaveChangesAsync();
                        }
                        break;

                    case "class":

                        var conference = await _context.VirtualClass.Include(x => x.Content).FirstOrDefaultAsync(x => x.Id == id);

                        if (conference != null)
                        {
                            var credential = await _context.VirtualClass.Where(x => x.Id == id).Select(x => x.VirtualClassCredential).FirstOrDefaultAsync();

                            if (conference.Identifier != "0" && credential != null)
                            {
                                switch (conference.Integration)
                                {
                                    case ConstantHelpers.Laurassia.VirtualClass.Integration.WEBEX:
                                        var config = new WebExCredential()
                                        {
                                            Password = credential.Password,
                                            WebExId = credential.Email
                                        };
                                        await _webExService.DeleteMeeting(config, conference.Identifier); break;

                                    case ConstantHelpers.Laurassia.VirtualClass.Integration.ZOOM:
                                        await _zoomService.DeleteMeeting(conference.Identifier); break;
                                    case ConstantHelpers.Laurassia.VirtualClass.Integration.MEET:
                                        break;
                                    case ConstantHelpers.Laurassia.VirtualClass.Integration.BBB:
                                        _bigBlueButonService.End(conference.Identifier, conference.JoinUrl);
                                        break;
                                    case ConstantHelpers.Laurassia.VirtualClass.Integration.TEAMS:
                                        await _teamService.DeleteMeeting(credential.Email, credential.Password, conference.Identifier);
                                        break;
                                    case ConstantHelpers.Laurassia.VirtualClass.Integration.NONE:
                                        break;
                                }
                            }

                            var conferenceStudents = await _context.VirtualClassStudents.Where(x => x.VirtualClassId == id).ToListAsync();
                            _context.VirtualClassStudents.RemoveRange(conferenceStudents);

                            var recordings = await _context.VirtualClassRecordings.Where(x => x.VirtualClassId == id).ToListAsync();
                            _context.VirtualClassRecordings.RemoveRange(recordings);

                            var logs = await _context.VirtualClassLogs.Where(x => x.VirtualClassId == id).ToListAsync();
                            _context.VirtualClassLogs.RemoveRange(logs);

                            var calendar = await _context.Calendars.FirstOrDefaultAsync(x => x.SectionId == conference.Content.SectionId && x.DateBegin == conference.Start && conference.Name == x.Title);

                            if (calendar != null)
                            {
                                _context.Calendars.Remove(calendar);
                            }

                            var sectionAnnouncement = await _context.SectionAnnouncements.FirstOrDefaultAsync(x => x.SectionId == conference.Content.SectionId && x.DateBegin == conference.Start && conference.Name == x.Title);

                            if (sectionAnnouncement != null)
                            {
                                _context.SectionAnnouncements.Remove(sectionAnnouncement);
                            }

                            var detail = await _context.VirtualClass.Where(x => x.Id == id).Select(x => x.VirtualClassDetail).FirstOrDefaultAsync();

                            if (detail != null)
                            {
                                _context.VirtualClassDetails.Remove(detail);
                            }

                            var @class = await _context.Classes.Where(x => x.VirtualClassId == conference.Id).FirstOrDefaultAsync();
                            if (@class != null)
                            {
                                @class.VirtualClassId = null;
                            }
                            _context.VirtualClass.Remove(conference);
                            await _context.SaveChangesAsync();
                        }

                        break;
                }

                return Ok(new
                {
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Message = _sharedLocalizer["SuccessMessageBody"].Value,
                    Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Message = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value
                });
            }
        }

        [Authorize]
        [HttpGet("archivo/{id}")]
        public async Task<IActionResult> DownloadFile(Guid id)
        {
            var resource = await _context.Resources.FirstAsync(x => x.Id == id);
            var storage = new CloudStorageService(_storageCredentials);

            var file = new MemoryStream();

            file = await storage.DownloadImage(ConstantHelpers.CONTENT_CONTENT, resource.Url);

            var name = new string(resource.Name.Where(c => char.IsLetter(c) || char.IsDigit(c)).ToArray());

            var extension = Path.GetExtension(resource.Url).ToLower();

            if (extension == ".pdf")
            {
                Response.Headers.Add("Content-Disposition", "inline; filename=" + $"{name.FileFormat()}{extension}");
                return File(file.ToArray(), "application/pdf");
            }
            else
            {
                Response.Headers.Add("Content-Disposition", "inline; filename=" + $"{name.FileFormat()}{extension}");
                return File(file.ToArray(), "application/octet-stream", $"{name.FileFormat()}{extension}");
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        [HttpGet("clases/get")]
        public async Task<IActionResult> GetClasses(Guid s)
        {
            var now = DateTime.UtcNow;
            var now2w = now.AddDays(14);

            var query = await _context.Classes.AsNoTracking().Where(x => x.SectionId == s && x.StartTime >= now && x.EndTime <= now2w).OrderBy(x => x.StartTime).ToListAsync();

            var data = query.Select(x => new
            {
                id = x.Id,
                text = $"{x.StartTime.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm")} - {x.EndTime.ToDefaultTimeZone().Subtract(x.StartTime).TotalMinutes} min",
                date = x.StartTime.ToDefaultTimeZone(),
                dateString = x.StartTime.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                minutes = x.EndTime.Subtract(x.StartTime).TotalMinutes,
                disabled = x.VirtualClassId != null || x.EndTime.Subtract(x.StartTime).TotalMinutes == 0
            }).ToList();

            return Ok(data);
        }

        [Authorize]
        [HttpGet("clases-virtuales/get")]
        public async Task<IActionResult> GetVirtualClasses(Guid s)
        {
            var classes = await _context.VirtualClass.Where(x => x.Content.SectionId == s).OrderBy(x => x.Start).Select(x => new
            {
                id = x.Id,
                name = x.Name,
                recordings = x.VirtualClassRecordings.OrderBy(y => y.VirtualClass.Name).Select(y => new
                {
                    id = y.Id,
                    name = y.VirtualClass.Name,
                    url = y.DownloadUrl
                }).ToList()
            }).ToListAsync();

            return Ok(classes);
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        [HttpPost("clases-virtuales/grabaciones/guardar")]
        public async Task<IActionResult> AddVirtualClassRecording(RecordingViewModel viewModel)
        {
            try
            {
                var recording = new VirtualClassRecording()
                {
                    //Name = viewModel.Name,
                    VirtualClassId = viewModel.VirtualClassId,
                    DownloadUrl = viewModel.Url,
                    PlayUrl = viewModel.Url
                };

                await _context.VirtualClassRecordings.AddAsync(recording);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Message = _sharedLocalizer["SuccessMessageBody"].Value,
                    Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Message = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value
                });
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        [HttpPost("clases-virtuales/grabaciones/eliminar/{id}")]
        public async Task<IActionResult> DeleteVirtualClassRecording(Guid id)
        {
            try
            {
                var recording = await _context.VirtualClassRecordings.Where(x => x.Id == id).FirstOrDefaultAsync();

                if (recording != null)
                {
                    _context.VirtualClassRecordings.Remove(recording);
                    await _context.SaveChangesAsync();
                }

                return Ok(new
                {
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Message = _sharedLocalizer["SuccessMessageBody"].Value,
                    Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Message = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value
                });
            }
        }
    }
}
