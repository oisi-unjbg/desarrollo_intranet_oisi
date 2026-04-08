// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.LAURASSIA.Services.Turnitin;
using AKDEMIC.LAURASSIA.Services.Turnitin.Models;
using AKDEMIC.LAURASSIA.ViewModels.Homework;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using static AKDEMIC.LAURASSIA.Helpers.ConstantHelpers;
using static AKDEMIC.LAURASSIA.Helpers.MessageHelpers;
using IEmailSender = AKDEMIC.LAURASSIA.Services.Email.IEmailSender;

namespace AKDEMIC.LAURASSIA.Controllers.Web.Course
{
    [Route("web/homework")]
    public class HomeworkController : BaseController
    {
        private readonly IEmailSender _emailSender;
        private readonly ITurnitinService _turnitinService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public HomeworkController(
            AkdemicContext context,
            IEmailSender emailSender,
            IActionContextAccessor accessor,
            ITurnitinService turnitinService,
            IWebHostEnvironment hostingEnvironment,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<SharedResource> sharedLocalizer,
            IOptions<CloudStorageCredentials> storageCredentials) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _emailSender = emailSender;
            _turnitinService = turnitinService;
            _storageCredentials = storageCredentials;
        }

        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> Index(Guid s)
        {
            try
            {
                if (User.IsInRole(ConstantHelpers.ROLE_TEACHER))
                {
                    return RedirectToAction(nameof(IndexTeacher), "Homework", new { s });
                }
                else if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
                {
                    var user = await GetCurrentUserAsync();

                    if (await IsNotInSectionAsync(user.Id, s))
                    {
                        return RedirectToAction(nameof(HomeController.Index), "Home");
                    }
                    return View();
                }
                else
                {
                    return View();
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
        }

        [HttpGet("teacher")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> IndexTeacher(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                var model = new HomeworkViewModel
                {
                    DateBegin = DateTime.UtcNow.ToDefaultTimeZone(),
                    DateEnd = DateTime.UtcNow.ToDefaultTimeZone()
                };
                return View(model);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction(nameof(CourseController.Index), "Course", new { s });
            }
        }

        [HttpGet("teacher/add")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> AddHomework(Guid s)
        {
            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
            return View();
        }

        [HttpGet("get")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> GetHomework(Guid? h, Guid s)
        {
            try
            {
                if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
                {
                    var user = await GetCurrentUserAsync();

                    var homeworkStudents = await _context.HomeworkStudents.Where(x => x.HomeworkId == h && x.StudentId == user.Id).OrderBy(x => x.Date).Select(x => new
                    {
                        date = $"{x.Date.ToDefaultTimeZone().Day} {_sharedLocalizer["of"]} {x.Date.ToDefaultTimeZone().ToString("MMMM")} {_sharedLocalizer["Del"]} {x.Date.ToDefaultTimeZone().Year} {x.Date.ToDefaultTimeZone().ToString("hh:mm tt", System.Globalization.CultureInfo.InvariantCulture)}",
                        id = x.Id
                    }).ToListAsync();

                    var userGroup = await _context.VGroupUsers.Where(x => x.UserId == user.Id && x.VGroup.SectionId == s && x.VGroup.State == ConstantHelpers.ESTADO_ACTIVO).Select(x => x.VGroupId).FirstOrDefaultAsync();

                    var studentsInGroup = await _context.VGroupUsers.Where(x => x.UserId != user.Id && x.VGroupId == userGroup && x.User.UserRoles.Any(y => y.Role.Name == "Alumnos")).Select(x => new
                    {
                        name = x.User.FullName,
                        username = x.User.UserName
                    }).ToListAsync();

                    var homework = await _context.Homeworks.AsNoTracking().Where(x => x.Id == h).Select(x => new
                    {
                        id = x.Id,
                        show = x.Show,
                        title = x.Title,
                        attempts = x.Attempts,
                        turnitin = x.Turnitin,
                        isRecovery = x.IsRecovery,
                        dateEnd = x.DateEnd.ToDefaultTimeZone(),
                        sectionId = x.Content.SectionId,
                        dateBegin = x.DateBegin.ToDefaultTimeZone(),
                        description = x.Description,
                        fileExtension = x.FileExtension,
                        dateBeginString = x.DateBegin.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        fileExtensionFilter = ConstantHelpers.EXTENSION_FILES.EXTENSIONS[x.FileExtension],
                        recoveryStudents = x.RecoveryHomeworkStudents.Select(y => y.StudentId).ToList(),
                        dateEndString = $"{x.DateEnd.ToDefaultTimeZone().Day} {_sharedLocalizer["of"]} {x.DateEnd.ToDefaultTimeZone().ToString("MMMM")} {_sharedLocalizer["Del"]} {x.DateEnd.ToDefaultTimeZone().Year} {x.DateEnd.ToDefaultTimeZone().ToString("hh:mm tt", System.Globalization.CultureInfo.InvariantCulture)}",
                        files = x.HomeworkFiles.Select(y => new
                        {
                            id = y.Id,
                            url = y.FileUrl,
                            name = y.FileName
                        }).ToList(),
                        isGroup = x.IsGroup,
                        rubricType = x.RubricType,
                        previousFiles = homeworkStudents,
                        studentsInGroup = studentsInGroup,
                        rubrics = x.RubricItems.Select(y => new
                        {
                            id = y.Id,
                            description = y.Description,
                            score = y.Score.ToString("0.00"),
                            details = y.RubricItemDetails.OrderBy(z => z.Score).Select(z => new
                            {
                                id = z.Id,
                                score = z.Score,
                                description = z.Description,
                                rubricItemId = z.RubricItemId
                            }).ToList()
                        }).ToList()
                    }).FirstOrDefaultAsync();
                    return Ok(homework);
                }
                else
                {
                    var homeworks = !h.HasValue ? 0 : await _context.HomeworkStudents.Where(x => x.HomeworkId == h).CountAsync();
                    if (h.HasValue)
                    {
                        var homework = await _context.Homeworks.AsNoTracking().Where(x => x.Id == h).Select(x => new
                        {
                            id = x.Id,
                            show = x.Show,
                            title = x.Title,
                            turnitin = x.Turnitin,
                            description = x.Description,
                            isRecovery = x.IsRecovery,
                            dateBegin = x.DateBegin.ToDefaultTimeZone(),
                            dateBeginString = x.DateBegin.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                            dateEnd = x.DateEnd.ToDefaultTimeZone(),
                            dateEndString = x.DateEnd.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                            contentId = x.ContentId,
                            attempts = x.Attempts,
                            sectionId = x.Content.SectionId,
                            fileExtension = x.FileExtension,
                            recoveryStudents = x.RecoveryHomeworkStudents.Select(y => y.StudentId).ToList(),
                            files = x.HomeworkFiles.Select(y => new
                            {
                                id = y.Id,
                                url = y.FileUrl,
                                name = y.FileName
                            }).ToList(),
                            canEdit = homeworks == 0,
                            isGroup = x.IsGroup,
                            rubricType = x.RubricType,
                            rubrics = x.RubricItems.Select(y => new
                            {
                                id = y.Id,
                                score = y.Score,
                                deleted = false,
                                description = y.Description,
                                details = y.RubricItemDetails.OrderBy(z => z.Score).Select(z => new
                                {
                                    id = z.Id,
                                    score = z.Score,
                                    deleted = false,
                                    description = z.Description,
                                    rubricItemId = z.RubricItemId
                                }).ToList()
                            }).ToList()
                        }).FirstOrDefaultAsync();
                        return Ok(homework);
                    }
                    else
                    {
                        var homework = new
                        {
                            id = "",
                            title = "",
                            attempts = 1,
                            show = true,
                            sectionId = s,
                            canEdit = true,
                            contentId = "",
                            isGroup = false,
                            description = "",
                            fileExtension = 0,
                            turnitin = false,
                            isRecovery = false,
                            files = new List<object>(),
                            recoveryStudents = new List<object>(),
                            rubricType = ConstantHelpers.HOMEWORK_TYPE_RUBRIC.BASIC,
                            dateBegin = DateTime.UtcNow.ToDefaultTimeZone(),
                            dateEnd = DateTime.UtcNow.ToDefaultTimeZone().AddDays(7),
                            dateBeginString = DateTime.UtcNow.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                            dateEndString = DateTime.UtcNow.ToDefaultTimeZone().AddDays(7).ToString("dd/MM/yyyy HH:mm"),
                            rubrics = new List<object>(){
                                new {
                                    id = "",
                                    score = 20,
                                    description = "Total",
                                    details = new List<object>()
                                }
                            }
                        };
                        return Ok(homework);
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["ConexionErrorMessageAlert"]);
                return BadRequest(null);
            }
        }

        [HttpPost("teacher/add")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> AddHomework(HomeworkViewModel viewModel)
        {
            try
            {
                if (viewModel.DateBegin >= viewModel.DateEnd)
                {
                    return BadRequest(new { title = _sharedLocalizer["ErrorMessageAlert"].Value, message = _sharedLocalizer["ErrorDate"].Value });
                }

                if (viewModel.IsGroup)
                {
                    var students = await _context.StudentSections.Where(x => x.SectionId == viewModel.SectionId && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Select(x => x.Student.UserId).ToListAsync();
                    var userGroups = await _context.VGroupUsers.Where(x => x.VGroup.SectionId == viewModel.SectionId && x.VGroup.State == ConstantHelpers.ESTADO_ACTIVO && x.User.UserRoles.Any(y => y.Role.Name == "Alumnos")).GroupBy(x => x.UserId).Select(x => new
                    {
                        userId = x.Key,
                        groups = x.Count()
                    }).ToListAsync();

                    if (userGroups.Any(x => x.groups != 1))
                    {
                        return BadRequest(new { title = _sharedLocalizer["ErrorMessageAlert"].Value, message = "Existe algun alumno que pertenece a mas de un grupo" });
                    }

                    var studentsInGroup = students.Where(x => userGroups.Any(y => y.userId == x)).Count();

                    if (studentsInGroup != students.Count)
                    {
                        return BadRequest(new { title = _sharedLocalizer["ErrorMessageAlert"].Value, message = "Existe algun alumno que no tiene un grupo. Aseguresé que sus grupos se encuentren activos." });
                    }
                }

                var user = await GetCurrentUserAsync();
                var courseUnitId = await _context.Contents.Where(x => x.Id == viewModel.ContentId).Select(x => x.CourseUnitId).FirstAsync();

                Homework objHomework = null;
                Calendar objCalendar = null;
                SectionAnnouncement objAnnoucement = null;

                if (!viewModel.Id.HasValue)
                {
                    objCalendar = new Calendar();
                    await _context.Calendars.AddAsync(objCalendar);
                    objHomework = new Homework() { Show = true };
                    await _context.Homeworks.AddAsync(objHomework);
                    objAnnoucement = new SectionAnnouncement();
                    await _context.SectionAnnouncements.AddAsync(objAnnoucement);

                    var recoveryStudents = await _context.RecoveryHomeworkStudents.Where(x => x.HomeworkId == viewModel.Id).ToListAsync();
                    _context.RecoveryHomeworkStudents.RemoveRange(recoveryStudents);
                }
                else
                {
                    objHomework = await _context.Homeworks.FirstOrDefaultAsync(x => x.Id == viewModel.Id);
                    objAnnoucement = await _context.SectionAnnouncements.FirstOrDefaultAsync(x => x.HomeworkId == viewModel.Id);
                    objCalendar = await _context.Calendars.FirstOrDefaultAsync(x => x.SectionId == viewModel.SectionId && x.Title == objHomework.Title && x.DateBegin == objHomework.DateBegin);
                }

                if (objCalendar == null)
                {
                    objCalendar = new Calendar();
                    await _context.Calendars.AddAsync(objCalendar);
                }

                if (objAnnoucement == null)
                {
                    objAnnoucement = new SectionAnnouncement();
                    await _context.SectionAnnouncements.AddAsync(objAnnoucement);
                }

                objCalendar.UserId = user.Id;
                objCalendar.Title = viewModel.Title;
                objCalendar.DateEnd = viewModel.DateEnd.ToUtcDateTime();
                objCalendar.DateBegin = viewModel.DateBegin.ToUtcDateTime();
                objCalendar.SectionId = viewModel.SectionId;
                objCalendar.ClassName = ConstantHelpers.CLASS_CALENDAR_PRIV;
                objCalendar.Url = $"/web/homework/upload?h={objHomework.Id}&s={viewModel.SectionId}";

                objAnnoucement.State = viewModel.Show ? "ACT" : "INA";
                objAnnoucement.UserId = user.Id;
                objAnnoucement.Title = viewModel.Title;
                objAnnoucement.DateEnd = viewModel.DateEnd.ToUtcDateTime();
                objAnnoucement.HomeworkId = objHomework.Id;
                objAnnoucement.Content = viewModel.Description;
                objAnnoucement.DateBegin = viewModel.DateBegin.ToUtcDateTime();
                objAnnoucement.SectionId = viewModel.SectionId;

                //objHomework.UnitId = courseUnitId;
                objHomework.Title = viewModel.Title;
                objHomework.Turnitin = viewModel.Turnitin;
                objHomework.Attempts = viewModel.Attempts;
                objHomework.IsGroup = viewModel.IsGroup;
                objHomework.DateEnd = viewModel.DateEnd.ToUtcDateTime();
                objHomework.DateBegin = viewModel.DateBegin.ToUtcDateTime();
                objHomework.ContentId = viewModel.ContentId;
                objHomework.Show = viewModel.Show;
                objHomework.IsRecovery = viewModel.IsRecovery;
                objHomework.RubricType = viewModel.RubricType;
                objHomework.Description = viewModel.Description;
                objHomework.FileExtension = viewModel.FileExtension;

                if (viewModel.Files != null)
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    var files = Request.Form.Files;

                    for (var i = 0; i < viewModel.Files.Count; i++)
                    {
                        HomeworkFile homeworkFile;

                        if (!viewModel.Files[i].Id.HasValue)
                        {
                            var file = files.FirstOrDefault(x => x.FileName == viewModel.Files[i].Name);

                            if (file != null)
                            {
                                if (file.Length < ConstantHelpers.MAX_CONTENTLENGTH)
                                {
                                    var extension = Path.GetExtension(file.FileName);
                                    var path = await storage.UploadFile(file.OpenReadStream(), ConstantHelpers.CONTENT_HOMEWORKS, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);

                                    homeworkFile = new HomeworkFile
                                    {
                                        FileUrl = path,
                                        FileName = file.FileName,
                                        HomeworkId = objHomework.Id
                                    };

                                    await _context.HomeworkFiles.AddAsync(homeworkFile);
                                }
                            }
                        }
                        else
                        {
                            homeworkFile = await _context.HomeworkFiles.Where(x => x.Id == viewModel.Files[i].Id).FirstAsync();

                            if (viewModel.Files[i].Deleted)
                            {
                                _context.HomeworkFiles.Remove(homeworkFile);
                            }
                        }
                    }
                }

                if (viewModel.Rubrics.Count > 0)
                {
                    for (var i = 0; i < viewModel.Rubrics.Count; i++)
                    {
                        RubricItem rubricItem = null;

                        if (viewModel.Rubrics[i].Id.HasValue)
                        {
                            rubricItem = await _context.RubricItems.FirstAsync(x => x.Id == viewModel.Rubrics[i].Id);

                            if (viewModel.Rubrics[i].Deleted)
                            {
                                var details = await _context.RubricItemDetails.Where(x => x.RubricItemId == viewModel.Rubrics[i].Id).ToListAsync();
                                _context.RubricItemDetails.RemoveRange(details);
                                _context.RubricItems.Remove(rubricItem);
                                continue;
                            }
                        }
                        else
                        {
                            rubricItem = new RubricItem
                            {
                                HomeworkId = objHomework.Id
                            };
                            await _context.RubricItems.AddAsync(rubricItem);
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
                                RubricItemDetail rubricItemDetail = null;

                                if (viewModel.Rubrics[i].Details[j].Id.HasValue)
                                {
                                    rubricItemDetail = await _context.RubricItemDetails.FirstOrDefaultAsync(x => x.Id == viewModel.Rubrics[i].Details[j].Id);

                                    if (viewModel.Rubrics[i].Details[j].Deleted)
                                    {
                                        _context.RubricItemDetails.Remove(rubricItemDetail);
                                        continue;
                                    }
                                }
                                else
                                {
                                    rubricItemDetail = new RubricItemDetail
                                    {
                                        RubricItemId = rubricItem.Id
                                    };
                                    await _context.RubricItemDetails.AddAsync(rubricItemDetail);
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

                if (viewModel.IsRecovery)
                {
                    foreach (var item in viewModel.RecoveryStudents)
                    {
                        var recoveryStudent = new RecoveryHomeworkStudent
                        {
                            StudentId = item,
                            HomeworkId = viewModel.Id.Value
                        };
                        await _context.RecoveryHomeworkStudents.AddAsync(recoveryStudent);
                    }
                }

                await _context.SaveChangesAsync();

                return Ok(new { title = _sharedLocalizer["SuccesMessageAlert"].Value, message = _sharedLocalizer["SupportTextSuccesMessageAlert"].Value });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new { title = _sharedLocalizer["ErrorMessageAlert"].Value, message = _sharedLocalizer["ConexionErrorMessageAlert"].Value });
            }
        }

        [HttpGet("upload")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> UploadHomework(Guid s, Guid h)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                var homework = await _context.Homeworks.AsNoTracking().FirstOrDefaultAsync(x => x.Id == h);

                if (homework == null)
                {
                    SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], "La tarea fue eliminada o ya no existe.");
                    return RedirectToAction(nameof(CourseController.Index), "Course", new { s });
                }

                if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
                {

                    if (homework.DateEnd < DateTime.UtcNow || homework.DateBegin > DateTime.UtcNow || !homework.Show)
                    {
                        return RedirectToAction(nameof(HomeworkController.Index), "Homework", new { s });
                    }

                    return View();
                }
                else
                {
                    return RedirectToAction(nameof(HomeworkController.AddHomework), "Homework", new { s, h });
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction(nameof(CourseController.Index), "Course", new { s });
            }
        }

        [HttpGet("turnitin/url/{homeworkStudentId}")]
        public async Task<IActionResult> TurnitinURL(Guid homeworkStudentId)
        {
            var user = await GetCurrentUserAsync();
            var hs = await _context.HomeworkStudents.Where(x => x.Id == homeworkStudentId).Select(x => new
            {
                submissionId = x.SubmissionId.Value,
                firstName = x.Student.Name,
                lastName = x.Student.PaternalSurname
            }).FirstAsync();

            if (User.IsInRole(Helpers.ConstantHelpers.ROLE_STUDENT))
            {
                var info = await _turnitinService.CreateViewerLaunch(hs.submissionId, user.Id, "LEARNER", hs.firstName, hs.lastName);
                return Redirect(info.viewer_url);
            }
            else
            {
                var info = await _turnitinService.CreateViewerLaunch(hs.submissionId, user.Id, "INSTRUCTOR", hs.firstName, hs.lastName);
                return Redirect(info.viewer_url);
            }
        }

        [HttpPost("upload")]
        [Authorize(Roles = ConstantHelpers.ROLE_STUDENT)]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> UploadHomework(HomeworkStudentViewModel model)
        {
            try
            {
                var homework = await _context.Homeworks.Include(x => x.Content).AsNoTracking().FirstOrDefaultAsync(x => x.Id == model.HomeworkId);

                if (homework == null)
                {
                    return BadRequest(new { title = _sharedLocalizer["ErrorMessageAlert"].Value, message = _sharedLocalizer["TextRequiredMessageAlert"].Value });
                }

                if (homework.DateEnd < DateTime.UtcNow)
                {
                    return BadRequest(new { title = _sharedLocalizer["ErrorMessageAlert"].Value, message = _sharedLocalizer["HomeworkInalidDate"].Value });
                }

                var user = await GetCurrentUserAsync();

                CreateSubmissionResponse submission = new CreateSubmissionResponse();

                if (homework.Turnitin)
                {
                    submission = await _turnitinService.CreateSubmission(homework.Title, user.Id, user.Email, user.Name, user.PaternalSurname);
                    if (submission == null)
                    {
                        await _turnitinService.AcceptEULA(user.Id);
                        submission = await _turnitinService.CreateSubmission(homework.Title, user.Id, user.Email, user.Name, user.PaternalSurname);

                        if (submission == null)
                        {
                            return BadRequest(new { title = _sharedLocalizer["ErrorMessageAlert"].Value, message = "Error al solicitar el envío de tarea." });
                        }
                    }

                    if (submission.status == "CREATED")
                    {
                        var upload = await _turnitinService.UploadSubmission(submission.id.Value, Request.Form.Files.First());

                        if (upload == null)
                        {
                            return BadRequest(new { title = _sharedLocalizer["ErrorMessageAlert"].Value, message = "No se pudo enviar el archivo." });
                        }
                    }
                    else
                    {
                        return BadRequest(new { title = _sharedLocalizer["ErrorMessageAlert"].Value, message = "Error inesperado." });
                    }
                }

                var attempts = await _context.HomeworkStudents.Where(x => x.StudentId == user.Id && x.HomeworkId == homework.Id).ToListAsync();

                if (attempts.Count >= homework.Attempts)
                {
                    return BadRequest(new { title = _sharedLocalizer["ErrorMessageAlert"].Value, message = _sharedLocalizer["HomeworkTextInfo"].Value });
                }

                var uploadedFiles = new List<HomeworkStudentFilesViewModel>();

                if (model.Files != null)
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    var files = Request.Form.Files;

                    for (var i = 0; i < model.Files.Count; i++)
                    {
                        var file = files.FirstOrDefault(x => x.FileName == model.Files[i].Name);

                        if (file != null)
                        {
                            if (file.Length < ConstantHelpers.MAX_CONTENTLENGTH)
                            {
                                var extension = Path.GetExtension(file.FileName).ToLower();

                                if (homework.FileExtension != ConstantHelpers.EXTENSION_FILES.ALL)
                                {
                                    var filter = ConstantHelpers.EXTENSION_FILES.EXTENSIONS[homework.FileExtension];

                                    if (!filter.Contains(extension))
                                    {
                                        continue;
                                    }
                                }

                                var path = await storage.UploadFile(file.OpenReadStream(), ConstantHelpers.CONTENT_HOMEWORKS, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);

                                uploadedFiles.Add(new HomeworkStudentFilesViewModel()
                                {
                                    Name = file.FileName,
                                    Url = path
                                });
                            }
                            else
                            {
                                return BadRequest(new { title = _sharedLocalizer["ErrorMessageAlert"].Value, message = string.Format(_sharedLocalizer["HomeworkTextErrorWeight"].Value, ConstantHelpers.MAX_CONTENTLENGTHMB), ok = _sharedLocalizer["ButtonOkMessageAlert"].Value });
                            }
                        }
                    }
                }

                if (model.Files != null)
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    if (homework.IsGroup)
                    {
                        var userGroup = await _context.VGroupUsers
                            .Where(x => x.UserId == user.Id && x.VGroup.SectionId == homework.Content.SectionId && x.VGroup.State == ConstantHelpers.ESTADO_ACTIVO)
                            .Select(x => x.VGroupId)
                            .FirstOrDefaultAsync();

                        var studentsInGroup = await _context.VGroupUsers
                            .Where(x => x.VGroupId == userGroup && x.User.UserRoles.Any(y => y.Role.Name == "Alumnos"))
                            .Select(x => x.UserId)
                            .ToListAsync();

                        for (var i = 0; i < studentsInGroup.Count; i++)
                        {
                            var homeworkStudent = new HomeworkStudent
                            {
                                HomeworkId = homework.Id,
                                StudentId = studentsInGroup[i],
                                Date = DateTime.UtcNow
                            };

                            if (homework.Turnitin)
                            {
                                homeworkStudent.SubmissionId = submission.id;
                                homeworkStudent.SubmissionStatus = Turnitin.Status.Created;
                            }

                            await _context.HomeworkStudents.AddAsync(homeworkStudent);

                            for (var j = 0; j < uploadedFiles.Count; j++)
                            {
                                var homeworkStudentFile = new HomeworkStudentFile()
                                {
                                    FileName = uploadedFiles[j].Name,
                                    FileUrl = uploadedFiles[j].Url,
                                    HomeworkStudentId = homeworkStudent.Id
                                };
                                await _context.HomeworkStudentFiles.AddAsync(homeworkStudentFile);
                            }
                        }
                    }
                    else
                    {
                        var homeworkStudent = new HomeworkStudent
                        {
                            StudentId = user.Id,
                            HomeworkId = homework.Id,
                            Date = DateTime.UtcNow
                        };

                        if (homework.Turnitin)
                        {
                            homeworkStudent.SubmissionId = submission.id;
                            homeworkStudent.SubmissionStatus = Turnitin.Status.Created;
                        }

                        await _context.HomeworkStudents.AddAsync(homeworkStudent);

                        for (var i = 0; i < uploadedFiles.Count; i++)
                        {
                            var homeworkStudentFile = new HomeworkStudentFile()
                            {
                                FileName = uploadedFiles[i].Name,
                                FileUrl = uploadedFiles[i].Url,
                                HomeworkStudentId = homeworkStudent.Id
                            };
                            await _context.HomeworkStudentFiles.AddAsync(homeworkStudentFile);
                        }
                    }

                    await _context.SaveChangesAsync();

                    return Ok(new { title = _sharedLocalizer["SuccesMessageAlert"].Value, message = _sharedLocalizer["HomeworkTextSuccess"].Value, ok = _sharedLocalizer["ButtonOkMessageAlert"].Value });
                }
                else
                {
                    return BadRequest(new { title = _sharedLocalizer["ErrorMessageAlert"].Value, message = string.Format(_sharedLocalizer["HomeworkTextErrorWeight"].Value, ConstantHelpers.MAX_CONTENTLENGTHMB), ok = _sharedLocalizer["ButtonOkMessageAlert"].Value });
                }

            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new { title = _sharedLocalizer["ErrorMessageAlert"].Value, message = _sharedLocalizer["ConexionErrorMessageAlert"].Value, ok = _sharedLocalizer["ButtonOkMessageAlert"].Value });
            }
        }

        [HttpGet("uploads")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER_MANAGER_SUPERVISOR)]
        public async Task<IActionResult> ListHomeworkUpload(Guid h, Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                var obj = await _context.Homeworks.FirstOrDefaultAsync(x => x.Id == h);
                var model = new HomeworkViewModel();
                return View(model);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction(nameof(Index), new { s });
            }
        }

        [HttpGet("list")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> ListHomeworks(Guid s)
        {
            try
            {
                var now = DateTime.UtcNow;
                var user = await GetCurrentUserAsync();
                var query = _context.Homeworks.AsNoTracking().Where(x => x.Content.SectionId == s).OrderBy(x => x.Content.CourseUnit.Number).ThenBy(x => x.DateBegin).AsQueryable();


                if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
                {
                    query = query.Where(x => !x.IsRecovery || (x.IsRecovery && x.RecoveryHomeworkStudents.Any(y => y.Student.UserId == user.Id)));

                    var data = await query
                        .Where(x => x.Show)
                        .Select(x => new
                        {
                            id = x.Id,
                            title = x.Title,
                            content = x.Content,
                            attempts = x.Attempts,
                            isGroup = x.IsGroup,
                            unidad = x.Content.CourseUnit.Name,
                            description = x.Description,
                            dateBegin = x.DateBegin.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                            dateEnd = x.DateEnd.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                            homeworkstds = _context.HomeworkStudents.Where(y => y.HomeworkId == x.Id && y.StudentId == user.Id).Count(),
                            isEnded = x.DateEnd < now || x.DateBegin > now
                        }).ToListAsync();


                    return Ok(data);
                }
                var result = await query
                    .Select(x => new
                    {
                        id = x.Id,
                        title = x.Title,
                        isGroup = x.IsGroup,
                        content = x.Content,
                        unidad = x.Content.CourseUnit.Name,
                        owner = x.CreatedBy == user.UserName || x.CreatedBy == user.Email,
                        description = x.Description,
                        dateBegin = x.DateBegin.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        dateEnd = x.DateEnd.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        isEnded = x.DateEnd < now || x.DateBegin > now
                    }).ToListAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("rubrica/importar")]
        public async Task<IActionResult> GetRubricsToImport(Guid s)
        {
            var homeworks = await _context.Homeworks.Where(x => x.Content.SectionId == s).OrderBy(x => x.Title).Select(x => new
            {
                id = x.Id,
                name = x.Title,
                rubricType = x.RubricType,
                rubrics = x.RubricItems.Select(y => new
                {
                    id = y.Id,
                    score = y.Score,
                    description = y.Description,
                    details = y.RubricItemDetails.Select(z => new
                    {
                        id = z.Id,
                        score = z.Score,
                        description = z.Description,
                        rubricItemId = z.RubricItemId
                    }).ToList()
                }).ToList()
            }).ToListAsync();

            return Ok(homeworks);
        }

        [HttpGet("list/uploads")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_SUPER + "," + ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + ConstantHelpers.ROLE_SUPERVISOR)]
        public async Task<IActionResult> ListHomeworksUpload(Guid s, Guid h)
        {
            try
            {
                var homeworkStudents = await _context.HomeworkStudents.Where(x => x.HomeworkId == h).OrderByDescending(x => x.Score).ToListAsync();

                for (var i = 0; i < homeworkStudents.Count; i++)
                {
                    var hs = homeworkStudents[i];
                    if (hs.SubmissionId != null)
                    {
                        if (hs.SubmissionStatus == Turnitin.Status.Created)
                        {
                            var status = await _turnitinService.GetSumissionInfo(hs.SubmissionId.Value);
                            if (status.status == "COMPLETE")
                            {
                                hs.SubmissionStatus = Turnitin.Status.Uploaded;
                                await _turnitinService.GenerateSimilarityReport(hs.SubmissionId.Value);
                            }
                        }
                        else if (hs.SubmissionStatus == Turnitin.Status.Uploaded)
                        {
                            var status = await _turnitinService.GetSimilarityInfo(hs.SubmissionId.Value);
                            if (status != null)
                            {
                                if (status.status == "COMPLETE")
                                {
                                    hs.SubmissionStatus = Turnitin.Status.Complete;
                                }
                            }
                        }
                    }
                }

                await _context.SaveChangesAsync();

                var query = await _context.StudentSections.Where(x => x.SectionId == s && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Select(x => new
                {
                    homeworkId = h,
                    id = x.Student.UserId,
                    name = x.Student.User.FullName,
                    code = x.Student.User.UserName
                }).OrderBy(x => x.name).ToListAsync();

                var result = query.Select(x => new
                {
                    x.homeworkId,
                    x.id,
                    x.name,
                    x.code,
                    homeworkStudent = homeworkStudents.FirstOrDefault(y => y.StudentId == x.id)
                }).ToList();

                var list = result.Select(x => new
                {
                    x.homeworkId,
                    x.id,
                    x.name,
                    x.code,
                    qualification = x.homeworkStudent == null ? "-" : x.homeworkStudent.Score == null ? "-" : x.homeworkStudent.Score.Value.ToString("0.00"),
                    State = x.homeworkStudent == null ? _sharedLocalizer["NotTaken"].Value : x.homeworkStudent.Score == null ? _sharedLocalizer["NotRated"].Value : _sharedLocalizer["Rated"].Value,
                    Clicked = false,
                }).ToList();
                return Ok(list);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("GetHomeworksStudent")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + Helpers.ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + ConstantHelpers.ROLE_SUPERVISOR)]
        public async Task<IActionResult> GetHomeworksStudent(Guid h, string st)
        {
            try
            {
                var homeworks = await _context.HomeworkStudents.Where(x => x.StudentId == st && x.HomeworkId == h).OrderBy(x => x.Date).Select(x => new
                {
                    id = x.Id,
                    date = x.Date.ToDefaultTimeZone().ToString("yyyy/MM/dd HH:mm:ss"),
                    state = x.QualificationTeacherId == null ? _sharedLocalizer["NotRated"].Value : _sharedLocalizer["Rated"].Value,
                    score = x.QualificationTeacherId == null ? "-" : x.Score.Value.ToString("0.00"),
                    feedback = x.Feedback,
                    submissionStatus = x.SubmissionStatus,
                    files = x.HomeworkStudentFiles.OrderBy(y => y.FileName).Select(y => new
                    {
                        id = y.Id,
                        url = y.FileUrl,
                        name = y.FileName
                    }).ToList(),
                    homeworkFeedbackFile = x.HomeworkStudentFeedbackFiles.Select(x => (Guid?)x.Id).FirstOrDefault()
                }).ToListAsync();
                return Ok(homeworks);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("scores/list")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> ListScores(Guid h)
        {
            try
            {
                var scores = await _context.RubricItemStudents.Where(x => x.HomeworkStudentId == h).Select(x => new
                {
                    id = x.Id,
                    rubricId = x.RubricItemId,
                    score = x.Score,
                    rubricItemDetailId = x.RubricItemDetailId,
                    feedback = x.Feedback
                }).ToListAsync();

                var feedback = await _context.HomeworkStudents.Where(x => x.Id == h).Select(x => x.Feedback).FirstOrDefaultAsync();

                return Ok((scores, feedback));
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("delete")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> DeleteHomework(Guid h, Guid s)
        {
            try
            {
                var homework = await _context.Homeworks.FirstOrDefaultAsync(x => x.Id == h);

                var url = Url.Action(nameof(IndexTeacher), "Homework", new { s }, protocol: Request.Scheme);

                if (homework == null)
                {

                    return Ok(new { Title = _sharedLocalizer["SuccesMessageAlert"].Value, Message = _sharedLocalizer["DeleteConfirm"].Value, Url = url });
                }

                var homeworkstudents = await _context.HomeworkStudents.Where(x => x.HomeworkId == h).ToListAsync();

                if (homeworkstudents.Count != 0)
                {
                    return BadRequest(new
                    {
                        Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                        Message = _sharedLocalizer["Hay tareas enviadas"].Value,
                        Cancel = _sharedLocalizer["ButtonCancelMessageAlert"].Value
                    });
                }

                var annoucement = await _context.SectionAnnouncements.FirstOrDefaultAsync(x => x.HomeworkId == h);
                var calendar = await _context.Calendars.FirstOrDefaultAsync(x => x.SectionId == s && x.Title == homework.Title && x.DateBegin == homework.DateBegin);
                var rubrics = await _context.RubricItems.Where(x => x.HomeworkId == h).ToListAsync();
                var files = await _context.HomeworkFiles.Where(x => x.HomeworkId == h).ToListAsync();

                if (homework.IsRecovery)
                {
                    var recoveryStudents = await _context.RecoveryHomeworkStudents.Where(x => x.HomeworkId == h).ToListAsync();
                    _context.RecoveryHomeworkStudents.RemoveRange(recoveryStudents);
                }

                _context.HomeworkFiles.RemoveRange(files);

                foreach (var r in rubrics)
                {
                    _context.RubricItems.Remove(r);
                    var items = await _context.RubricItemDetails.Where(x => x.RubricItemId == r.Id).ToListAsync();
                    _context.RubricItemDetails.RemoveRange(items);
                };

                _context.RubricItems.RemoveRange(rubrics);

                if (calendar != null)
                {
                    _context.Calendars.Remove(calendar);
                }

                if (annoucement != null)
                {
                    _context.SectionAnnouncements.Remove(annoucement);
                }

                _context.Homeworks.Remove(homework);

                await _context.SaveChangesAsync();

                return Ok(new { Title = _sharedLocalizer["SuccesMessageAlert"].Value, Message = _sharedLocalizer["DeleteConfirm"].Value, Url = url });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new { Title = _sharedLocalizer["ErrorMessageAlert"].Value, Message = _sharedLocalizer["MessageErrorDeleteHomework"].Value });
            }
        }

        [HttpPost("scores/save")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> AddStudentHomeworkScore(StudentHomeworkScore studentScore)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var homework = await _context.Homeworks.FirstOrDefaultAsync(x => x.Id == studentScore.H);
                var homeWorkStudent = await _context.HomeworkStudents.Include(x => x.HomeworkStudentFeedbackFiles).Where(x => x.Id == studentScore.HomeworkStudentId).FirstOrDefaultAsync();

                if (homeWorkStudent == null)
                {
                    return BadRequest(new
                    {
                        Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                        Message = "No se pudo encontrar este registro"
                    });
                }

                homeWorkStudent.Score = studentScore.Score;
                homeWorkStudent.Feedback = studentScore.Feedback;
                homeWorkStudent.QualificationTeacherId = user.Id;
                homeWorkStudent.QualificationDate = DateTime.UtcNow;

                var feedbackFiles = await _context.HomeworkStudentFeedbackFiles.Where(x => x.HomeworkStudentId == studentScore.HomeworkStudentId).ToListAsync();

                _context.HomeworkStudentFeedbackFiles.RemoveRange(feedbackFiles);

                if (homework.IsGroup)
                {
                    var vGroupId = await _context.VGroupUsers.Where(x => x.UserId == homeWorkStudent.StudentId && x.VGroup.SectionId == studentScore.S).Select(x => x.VGroupId).FirstOrDefaultAsync();

                    var usersId = await _context.VGroupUsers.Where(x => x.VGroupId == vGroupId && x.User.UserRoles.Any(y => y.Role.Name == "Alumnos")).Select(x => x.UserId).ToListAsync();

                    var homeworkStudentIds = await _context.HomeworkStudents.Where(x => x.HomeworkId == studentScore.H && (usersId.Any(y => y == x.StudentId) || x.StudentId == homeWorkStudent.StudentId)).Select(x => x.Id).ToListAsync();

                    feedbackFiles = await _context.HomeworkStudentFeedbackFiles.Where(x => homeworkStudentIds.Any(y => y == x.HomeworkStudentId)).ToListAsync();

                    _context.HomeworkStudentFeedbackFiles.RemoveRange(feedbackFiles);
                }

                feedbackFiles = new List<HomeworkStudentFeedbackFile>();

                if (Request.Form.Files != null && Request.Form.Files.Count() > 0)
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    var files = Request.Form.Files;

                    var file = files.FirstOrDefault(x => x.FileName == studentScore.File.Name);

                    if (file != null)
                    {
                        if (file.Length < ConstantHelpers.MAX_CONTENTLENGTH)
                        {
                            var extension = Path.GetExtension(file.FileName).ToLower();

                            var path = await storage.UploadFile(file.OpenReadStream(), ConstantHelpers.CONTENT_HOMEWORKS, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);

                            feedbackFiles.Add(new HomeworkStudentFeedbackFile()
                            {
                                FileName = file.FileName,
                                FileUrl = path
                            });
                        }
                    }
                }

                homeWorkStudent.HomeworkStudentFeedbackFiles = feedbackFiles;

                if (homework.IsGroup)
                {
                    var vGroupId = await _context.VGroupUsers.Where(x => x.UserId == homeWorkStudent.StudentId && x.VGroup.SectionId == studentScore.S).Select(x => x.VGroupId).FirstOrDefaultAsync();

                    var usersId = await _context.VGroupUsers.Where(x => x.VGroupId == vGroupId && x.User.UserRoles.Any(y => y.Role.Name == "Alumnos")).Select(x => x.UserId).ToListAsync();

                    var homeworkStudents = await _context.HomeworkStudents.Where(x => x.HomeworkId == studentScore.H && (usersId.Any(y => y == x.StudentId) || x.StudentId == homeWorkStudent.StudentId)).ToListAsync();

                    foreach (var hstudent in homeworkStudents)
                    {
                        hstudent.Score = studentScore.Score;
                        hstudent.Feedback = studentScore.Feedback;
                        hstudent.QualificationDate = DateTime.UtcNow;
                        hstudent.QualificationTeacherId = user.Id;
                        hstudent.HomeworkStudentFeedbackFiles = feedbackFiles;

                        foreach (var rubric in studentScore.Scores)
                        {
                            var rubricItemStudent = await _context.RubricItemStudents.FirstOrDefaultAsync(x => x.RubricItemId == rubric.Id && x.HomeworkStudentId == hstudent.Id);

                            if (rubricItemStudent == null)
                            {
                                rubricItemStudent = new RubricItemStudent
                                {
                                    Score = rubric.Value,
                                    RubricItemId = rubric.Id,
                                    HomeworkStudentId = hstudent.Id,
                                    RubricItemDetailId = rubric.RubricDetailId
                                };
                                await _context.RubricItemStudents.AddAsync(rubricItemStudent);
                            }
                            else
                            {
                                rubricItemStudent.Score = rubric.Value;
                                rubricItemStudent.RubricItemDetailId = rubric.RubricDetailId;
                            }
                        }
                    }
                }
                else
                {
                    foreach (var rubric in studentScore.Scores)
                    {
                        var rubricItemStudent = await _context.RubricItemStudents.FirstOrDefaultAsync(x => x.RubricItemId == rubric.Id && x.HomeworkStudentId == homeWorkStudent.Id);

                        if (rubricItemStudent == null)
                        {
                            rubricItemStudent = new RubricItemStudent
                            {
                                Score = rubric.Value,
                                RubricItemId = rubric.Id,
                                HomeworkStudentId = homeWorkStudent.Id,
                                RubricItemDetailId = rubric.RubricDetailId
                            };
                            await _context.RubricItemStudents.AddAsync(rubricItemStudent);
                        }
                        else
                        {
                            rubricItemStudent.Score = rubric.Value;
                            rubricItemStudent.RubricItemDetailId = rubric.RubricDetailId;
                        }
                    }
                }

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Message = _sharedLocalizer["SupportTextSuccesMessageAlert"].Value
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Message = _sharedLocalizer["ConexionErrorMessageAlert"].Value
                });
            }
        }

        [HttpGet("descarga/{id}")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task DownloadHomeworkFile(Guid id)
        {
            var homework = await _context.HomeworkFiles.Where(x => x.Id == id).Select(x => new
            {
                url = x.FileUrl,
                name = x.FileName
            }).FirstOrDefaultAsync();

            using var mem = new MemoryStream();
            var storage = new CloudStorageService(_storageCredentials);
            await storage.TryDownload(mem, "", homework.url);
            var fileName = Path.GetFileName(homework.name);
            var text = $"inline;filename=\"{fileName.Normalize().FileFormat().Replace(' ', '_')}\"";

            HttpContext.Features.Get<IHttpBodyControlFeature>().AllowSynchronousIO = true;

            HttpContext.Response.Headers["Content-Disposition"] = text;
            mem.Position = 0;
            mem.CopyTo(HttpContext.Response.Body);
        }

        [HttpGet("descarga-todo/{homeworkId}")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> DownloadHomeworkFiles(Guid homeworkId)
        {
            try
            {
                var homeworkFiles = await _context.HomeworkFiles.Where(x => x.HomeworkId == homeworkId).Select(x => new
                {
                    fileReference = x.FileUrl,
                    fileName = x.FileName
                }).ToListAsync();

                var storage = new CloudStorageService(_storageCredentials);

                if (homeworkFiles.Count == 1)
                {
                    var homeworkFile = homeworkFiles.First();

                    var file = await storage.DownloadImage(ConstantHelpers.CONTENT_HOMEWORKS, homeworkFile.fileReference);
                    var extension = Path.GetExtension(homeworkFile.fileReference);
                    var contentType = extension == ".pdf" ? "application/pdf" : "application/octet-stream";
                    return File(file.ToArray(), contentType, homeworkFile.fileName.FileFormat());
                }
                else
                {
                    var homework = await _context.Homeworks.Where(x => x.Id == homeworkId).Select(x => x.Title).FirstOrDefaultAsync();

                    byte[] archiveFile;

                    var mUnitFiles = await storage.DownloadFilesInBulk(ConstantHelpers.CONTENT_HOMEWORKS, homeworkFiles.Select(x => x.fileReference).ToList(), homeworkFiles.Select(x => x.fileName).ToList());

                    using (var archiveStream = new MemoryStream())
                    {
                        using (var archive = new ZipArchive(archiveStream, ZipArchiveMode.Create, true))
                        {
                            foreach (var file in mUnitFiles)
                            {
                                var zipArchiveEntry = archive.CreateEntry(file.Item1, CompressionLevel.Fastest);
                                using (var zipStream = zipArchiveEntry.Open())
                                    zipStream.Write(file.Item2.ToArray(), 0, file.Item2.ToArray().Length);
                            }
                        }
                        archiveFile = archiveStream.ToArray();
                    }

                    homework = homework.Replace("/", "_");

                    return File(archiveFile, "application/zip", $"{homework}.zip");
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return null;
            }
        }

        [HttpGet("alumno/descarga/{id}")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> DownloadHomeworkStudentFiles(Guid id)
        {
            try
            {
                var homeworkStudentFiles = await _context.HomeworkStudentFiles.Where(x => x.HomeworkStudentId == id).Select(x => new
                {
                    fileReference = x.FileUrl,
                    fileName = x.FileName
                }).ToListAsync();

                var storage = new CloudStorageService(_storageCredentials);

                if (homeworkStudentFiles.Count == 1)
                {
                    var homeworkFile = homeworkStudentFiles.First();

                    var file = await storage.DownloadImage(ConstantHelpers.CONTENT_HOMEWORKS, homeworkFile.fileReference);
                    var extension = Path.GetExtension(homeworkFile.fileReference);
                    var contentType = extension == ".pdf" ? "application/pdf" : "application/octet-stream";
                    return File(file.ToArray(), contentType, homeworkFile.fileName.FileFormat());
                }
                else
                {
                    var student = await _context.HomeworkStudents.Where(x => x.Id == id).Select(x => x.Student.UserName).FirstOrDefaultAsync();

                    byte[] archiveFile;

                    var mUnitFiles = await storage.DownloadFilesInBulk(ConstantHelpers.CONTENT_HOMEWORKS, homeworkStudentFiles.Select(x => x.fileReference).ToList(), homeworkStudentFiles.Select(x => x.fileName).ToList());

                    using (var archiveStream = new MemoryStream())
                    {
                        using (var archive = new ZipArchive(archiveStream, ZipArchiveMode.Create, true))
                        {
                            foreach (var file in mUnitFiles)
                            {
                                var zipArchiveEntry = archive.CreateEntry(file.Item1, CompressionLevel.Fastest);
                                using (var zipStream = zipArchiveEntry.Open())
                                    zipStream.Write(file.Item2.ToArray(), 0, file.Item2.ToArray().Length);
                            }
                        }
                        archiveFile = archiveStream.ToArray();
                    }

                    return File(archiveFile, "application/zip", $"{student}.zip");
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("alumno/descarga-uno/{id}")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> DownloadHomeworkStudentFile(Guid id)
        {
            try
            {
                var homeworkStudentFile = await _context.HomeworkStudentFiles.Where(x => x.Id == id).Select(x => new
                {
                    fileReference = x.FileUrl,
                    fileName = x.FileName
                }).FirstOrDefaultAsync();

                var storage = new CloudStorageService(_storageCredentials);
                var file = await storage.DownloadImage(ConstantHelpers.CONTENT_HOMEWORKS, homeworkStudentFile.fileReference);
                var extension = Path.GetExtension(homeworkStudentFile.fileReference);
                var contentType = extension == ".pdf" ? "application/pdf" : "application/octet-stream";

                if (extension == ".pdf")
                {
                    Response.Headers.Add("Content-Disposition", $"inline; filename=\"{homeworkStudentFile.fileName.FileFormat()}\"");
                    return File(file.ToArray(), contentType);
                }
                else
                {
                    return File(file.ToArray(), contentType, homeworkStudentFile.fileName.FileFormat());
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("alumno/previsualizar/{id}")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> PreviewHomeworkStudentFile(Guid id)
        {
            try
            {
                var homeworkStudentFile = await _context.HomeworkStudentFiles.Where(x => x.Id == id).Select(x => new
                {
                    fileReference = x.FileUrl,
                    fileName = x.FileName
                }).FirstOrDefaultAsync();

                var storage = new CloudStorageService(_storageCredentials);

                var file = await storage.DownloadImage(ConstantHelpers.CONTENT_HOMEWORKS, homeworkStudentFile.fileReference);
                var extension = Path.GetExtension(homeworkStudentFile.fileReference);
                var contentType = extension == ".pdf" ? "application/pdf" : "application/octet-stream";

                if (extension == ".pdf")
                {
                    Response.Headers.Add("Content-Disposition", "inline; filename=" + "Archivo.pdf");
                    return File(file.ToArray(), contentType);
                }
                else
                {
                    return File(file.ToArray(), contentType, homeworkStudentFile.fileName.FileFormat());
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("alumno/descarga-todo/{homeworkId}")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> DownloadAllHomeworkStudentFiles(Guid homeworkId)
        {
            try
            {
                var homework = await _context.Homeworks.Where(x => x.Id == homeworkId).Select(x => x.Title).FirstOrDefaultAsync();

                var result = await _context.HomeworkStudentFiles.Where(x => x.HomeworkStudent.HomeworkId == homeworkId).Select(x => new
                {
                    student = $"{x.HomeworkStudent.Student.UserName} - {x.HomeworkStudent.Student.FullName}",
                    date = x.HomeworkStudent.Date.ToString("yyyy-MM-dd HH.mm"),
                    fileUrl = x.FileUrl,
                    fileName = x.FileName
                }).ToListAsync();

                var homeworkStudentFiles = result.Select(x => new
                {
                    fileReference = x.fileUrl,
                    fileName = $"{x.student}/{x.date}/{x.fileName}"
                }).ToList();

                byte[] archiveFile;

                var storage = new CloudStorageService(_storageCredentials);

                var mUnitFiles = await storage.DownloadFilesInBulk(ConstantHelpers.CONTENT_HOMEWORKS, homeworkStudentFiles.Select(x => x.fileReference).ToList(), homeworkStudentFiles.Select(x => x.fileName).ToList());

                using (var archiveStream = new MemoryStream())
                {
                    using (var archive = new ZipArchive(archiveStream, ZipArchiveMode.Create, true))
                    {
                        foreach (var file in mUnitFiles)
                        {
                            var zipArchiveEntry = archive.CreateEntry(file.Item1, CompressionLevel.Fastest);
                            using (var zipStream = zipArchiveEntry.Open())
                                zipStream.Write(file.Item2.ToArray(), 0, file.Item2.ToArray().Length);
                        }
                    }
                    archiveFile = archiveStream.ToArray();
                }

                homework = homework.Replace("/", "_");

                return File(archiveFile, "application/zip", $"{homework}.zip");
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("alumno/descarga-sustento/{id}")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> DownloadHomeworkStudentFeedbackFile(Guid id)
        {
            try
            {
                var homeworkStudentFile = await _context.HomeworkStudentFeedbackFiles.Where(x => x.Id == id).Select(x => new
                {
                    fileReference = x.FileUrl,
                    fileName = x.FileName
                }).FirstOrDefaultAsync();

                var storage = new CloudStorageService(_storageCredentials);
                var file = await storage.DownloadImage(ConstantHelpers.CONTENT_HOMEWORKS, homeworkStudentFile.fileReference);
                var extension = Path.GetExtension(homeworkStudentFile.fileReference);
                var contentType = extension == ".pdf" ? "application/pdf" : "application/octet-stream";

                if (extension == ".pdf")
                {
                    Response.Headers.Add("Content-Disposition", $"inline; filename=\"{homeworkStudentFile.fileName.FileFormat()}\"");
                    return File(file.ToArray(), contentType);
                }
                else
                {
                    return File(file.ToArray(), contentType, homeworkStudentFile.fileName.FileFormat());
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }
    }
}
