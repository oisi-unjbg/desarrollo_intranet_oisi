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
using AKDEMIC.LAURASSIA.Hubs;
using AKDEMIC.LAURASSIA.ViewModels.Forum;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using static AKDEMIC.LAURASSIA.Helpers.MessageHelpers;

namespace AKDEMIC.LAURASSIA.Controllers.Web.Course
{
    //[EnableCors("CorsPolicy")]
    [Route("web/forum")]
    public class ForumController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public ForumController(IStringLocalizer<SharedResource> sharedLocalizer,
            AkdemicContext context,
            IActionContextAccessor accessor,
            UserManager<ApplicationUser> userManager,
            IHubContext<LaurassiaHub> chatHubContext,
            IOptions<CloudStorageCredentials> storageCredentials,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _storageCredentials = storageCredentials;
        }

        [Authorize]
        public async Task<IActionResult> Index(Guid? s)
        {

            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s.Value) && !User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            if (User.IsInRole(ConstantHelpers.ROLE_TEACHER) || User.IsInRole(ConstantHelpers.ROLE_MANAGER) || User.IsInRole(ConstantHelpers.ROLE_MANAGER_LAURASSIA) || User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
            {
                return RedirectToAction(nameof(IndexTeacher), new { s });
            }

            if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
            {
                return View();
            }

            return RedirectToAction(nameof(AccountController.Login), "Account");
        }

        // Index de foro para profesores
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA + "," + ConstantHelpers.ROLE_SUPERVISOR)]
        [HttpGet("teacher")]
        public async Task<IActionResult> IndexTeacher(Guid s)
        {
            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
            return View();
        }

        [HttpGet("details")]
        [Authorize]
        public async Task<IActionResult> ForumDetails(Guid? f, Guid s)
        {
            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            if (User.IsInRole(ConstantHelpers.ROLE_TEACHER) || User.IsInRole(ConstantHelpers.ROLE_SUPER) || User.IsInRole(ConstantHelpers.ROLE_MANAGER) || User.IsInRole(ConstantHelpers.ROLE_MANAGER_LAURASSIA) || User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
            {
                return RedirectToAction(nameof(ForumDetailsTeacher), new { f, s });
            }

            if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
            {
                var forum = await _context.VForums.AsNoTracking().FirstOrDefaultAsync(x => x.Id == f);

                if (forum.DateBegin > DateTime.UtcNow || !forum.Show)
                {
                    return RedirectToAction(nameof(ForumController.Index), "Forum", new { s });
                }

                return View(user);
            }

            return RedirectToAction(nameof(AccountController.Login), "Account");
        }

        // Detalle del foro para profesores
        [HttpGet("teacher/detail")]
        public async Task<IActionResult> ForumDetailsTeacher(Guid s)
        {
            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            return View(user);
        }

        [HttpGet("teacher/add")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> AddForum(Guid s, Guid? f)
        {
            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
            return View();
        }

        [HttpPost("teacher/add")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> AddForum(ForumViewModel viewModel)
        {
            try
            {
                if (viewModel.DateBegin >= viewModel.DateEnd)
                {
                    return BadRequest(new { title = _sharedLocalizer["ErrorMessageAlert"].Value, message = _sharedLocalizer["ErrorDate"].Value });
                }

                var user = await GetCurrentUserAsync();
                var courseUnitId = await _context.Contents.Where(x => x.Id == viewModel.ContentId).Select(x => x.CourseUnitId).FirstAsync();

                VForum objForum = null;
                Calendar objCalendar = null;

                if (!viewModel.Id.HasValue)
                {
                    objCalendar = new Calendar();
                    await _context.Calendars.AddAsync(objCalendar);
                    objForum = new VForum() { Show = true };
                    await _context.VForums.AddAsync(objForum);
                }
                else
                {
                    objForum = await _context.VForums.FirstOrDefaultAsync(x => x.Id == viewModel.Id);
                    objCalendar = await _context.Calendars.FirstOrDefaultAsync(x => x.SectionId == viewModel.SectionId && x.Title == objForum.Name && x.DateBegin == objForum.DateBegin);
                }

                if (objCalendar == null)
                {
                    objCalendar = new Calendar();
                    await _context.Calendars.AddAsync(objCalendar);
                }

                objCalendar.UserId = user.Id;
                objCalendar.Title = viewModel.Title;
                objCalendar.DateEnd = viewModel.DateEnd.ToUtcDateTime();
                objCalendar.DateBegin = viewModel.DateBegin.ToUtcDateTime();
                objCalendar.SectionId = viewModel.SectionId;
                objCalendar.ClassName = ConstantHelpers.CLASS_CALENDAR_PRIV;
                objCalendar.Url = $"/web/forum/details?f={objForum.Id}&s={viewModel.SectionId}";

                //objForum.UnitId = courseUnitId;
                objForum.Name = viewModel.Title;
                objForum.DateEnd = viewModel.DateEnd.ToUtcDateTime();
                objForum.DateBegin = viewModel.DateBegin.ToUtcDateTime();
                objForum.ContentId = viewModel.ContentId;
                objForum.Show = viewModel.Show;
                objForum.MaxComments = viewModel.MaxComments;
                objForum.QualificationMode = viewModel.Qualification;
                objForum.Description = viewModel.Description;
                objForum.TeacherId = user.Id;

                if (viewModel.Files != null)
                {
                    var storage = new CloudStorageService(_storageCredentials);

                    var files = Request.Form.Files;

                    for (var i = 0; i < viewModel.Files.Count; i++)
                    {
                        VForumFile forumFile;

                        if (!viewModel.Files[i].Id.HasValue)
                        {
                            var file = files.FirstOrDefault(x => x.FileName == viewModel.Files[i].Name);

                            if (file != null)
                            {
                                if (file.Length < ConstantHelpers.MAX_CONTENTLENGTH)
                                {
                                    var extension = Path.GetExtension(file.FileName);
                                    var path = await storage.UploadFile(file.OpenReadStream(), ConstantHelpers.CONTENT_FORUMS, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);

                                    forumFile = new VForumFile
                                    {
                                        FileUrl = path,
                                        FileName = file.FileName,
                                        VForumId = objForum.Id
                                    };

                                    await _context.VForumFiles.AddAsync(forumFile);
                                }
                            }
                        }
                        else
                        {
                            forumFile = await _context.VForumFiles.Where(x => x.Id == viewModel.Files[i].Id).FirstAsync();

                            if (viewModel.Files[i].Deleted)
                            {
                                _context.VForumFiles.Remove(forumFile);
                            }
                        }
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

        [HttpGet("get")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> GetForum(Guid? f, Guid s)
        {
            try
            {
                var forums = !f.HasValue ? 0 : await _context.VForumChildren.Where(x => x.VForumId == f).CountAsync();
                if (f.HasValue)
                {
                    var forum = await _context.VForums.AsNoTracking().Where(x => x.Id == f).Select(x => new
                    {
                        id = x.Id,
                        title = x.Name,
                        description = x.Description,
                        dateBegin = x.DateBegin.ToDefaultTimeZone(),
                        dateBeginString = x.DateBegin.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        dateEnd = x.DateEnd.ToDefaultTimeZone(),
                        dateEndString = x.DateEnd.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        contentId = x.ContentId,
                        sectionId = x.Content.SectionId,
                        show = x.Show,
                        maxComments = x.MaxComments,
                        hasLimit = x.MaxComments.HasValue,
                        qualification = x.QualificationMode,
                        files = x.VForumFiles.Select(y => new
                        {
                            id = y.Id,
                            url = y.FileUrl,
                            name = y.FileName
                        }).ToList(),
                        canEdit = forums == 0
                    }).FirstOrDefaultAsync();
                    return Ok(forum);
                }
                else
                {
                    var forum = new
                    {
                        id = "",
                        title = "",
                        sectionId = s,
                        show = true,
                        canEdit = true,
                        contentId = "",
                        description = "",
                        qualification = true,
                        files = new List<object>(),
                        dateBegin = DateTime.UtcNow.ToDefaultTimeZone(),
                        dateEnd = DateTime.UtcNow.ToDefaultTimeZone().AddDays(7),
                        dateBeginString = DateTime.UtcNow.ToDefaultTimeZone().ToString("dd/MM/yyyy HH:mm"),
                        dateEndString = DateTime.UtcNow.ToDefaultTimeZone().AddDays(7).ToString("dd/MM/yyyy HH:mm")
                    };
                    return Ok(forum);
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["ConexionErrorMessageAlert"]);
                return BadRequest(null);
            }
        }

        //~~~~~~~~~~~~~~~~~~~~ in-house services

        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        [HttpGet("detail")]
        public async Task<IActionResult> ForumDetail(Guid f)
        {
            try
            {
                var forumChilds = await _context.VForumChildren.Where(x => x.VForumId == f && x.VForumChildParentId == null).CountAsync();
                var pages = new List<int>();
                for (var i = 0; i < Math.Ceiling(1.0 * forumChilds / 5); i++)
                {
                    pages.Add(i + 1);
                }

                var now = DateTime.UtcNow;
                var result = _context.VForums.Where(x => x.Id == f).Select(x => new
                {
                    ForumId = x.Id,
                    x.Name,
                    x.Content.SectionId,
                    Course = x.Content.Section.CourseTerm.Course.Name,
                    OwnerTeacher = x.Teacher == null ? null : $"{x.Teacher.FullName}",
                    Mensaje = x.Description,
                    DateBegin = $"{x.DateBegin.ToDefaultTimeZone().Day} {x.DateBegin.ToDefaultTimeZone():MMMM}, {string.Format("{0:t}", x.DateBegin.ToDefaultTimeZone())}",
                    DateEnd = $"{x.DateEnd.ToDefaultTimeZone().Day} {x.DateEnd.ToDefaultTimeZone():MMMM}, {string.Format("{0:t}", x.DateEnd.ToDefaultTimeZone())}",
                    Editable = now < x.DateEnd && now > x.DateBegin,
                    x.MaxComments,
                    files = x.VForumFiles.Select(y => new
                    {
                        id = y.Id,
                        url = y.FileUrl,
                        name = y.FileName
                    }).ToList(),
                    pages,
                    count = forumChilds
                }).FirstOrDefault();
                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Body = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                });
            }
        }

        // Listar foros de estudiante y Profesor
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        [HttpGet("list")]
        public async Task<IActionResult> ListForums(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var userId = user.Id;
                var now = DateTime.UtcNow;

                if (await IsNotInSectionAsync(userId, s) && !User.IsInRole(Helpers.ConstantHelpers.ROLE_SUPERVISOR))
                {
                    return BadRequest();
                }

                if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
                {
                    var data = await _context.VForums.Include(x => x.Content.Section).Include(x => x.Content.CourseUnit).Where(x => x.Content.SectionId == s && x.Show).ToListAsync();

                    var result = data.Select(x => new
                    {
                        ForumId = x.Id,
                        x.Name,
                        UnidadName = x.Content.CourseUnit.Name,
                        x.Content.SectionId,
                        Answers = _context.VForumChildren.Count(y => y.VForumId == x.Id).ToString(),
                        DateEnd = x.DateEnd.ToDefaultTimeZone(),
                        DateBegin = x.DateBegin.ToDefaultTimeZone(),
                        DateStartView = $"{ConvertHelpers.ToShortDateString(x.DateBegin.ToDefaultTimeZone())} {string.Format("{0:t}", x.DateBegin.ToDefaultTimeZone())}",
                        DateEndView = $"{ConvertHelpers.ToShortDateString(x.DateEnd.ToDefaultTimeZone())} {string.Format("{0:t}", x.DateEnd.ToDefaultTimeZone())}",
                        isEnded = x.DateEnd < now || x.DateBegin > now
                    });
                    return Ok(result);
                }
                else
                {
                    var data = await _context.VForums.Include(x => x.Content.Section).Include(x => x.Content.CourseUnit).Where(x => x.Content.SectionId == s).ToListAsync();

                    var result = data.Select(x => new
                    {
                        ForumId = x.Id,
                        x.Name,
                        UnidadName = x.Content.CourseUnit.Name,
                        x.Content.SectionId,
                        owner = x.CreatedBy == user.UserName || x.CreatedBy == user.Email,
                        x.Show,
                        Answers = _context.VForumChildren.Count(y => y.VForumId == x.Id).ToString(),
                        DateEnd = x.DateEnd.ToDefaultTimeZone(),
                        DateBegin = x.DateBegin.ToDefaultTimeZone(),
                        DateStartView = $"{ConvertHelpers.ToShortDateString(x.DateBegin.ToDefaultTimeZone())} {string.Format("{0:t}", x.DateBegin.ToDefaultTimeZone())}",
                        DateEndView = $"{ConvertHelpers.ToShortDateString(x.DateEnd.ToDefaultTimeZone())} {string.Format("{0:t}", x.DateEnd.ToDefaultTimeZone())}",
                        isEnded = x.DateEnd < now || x.DateBegin > now
                    });
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        // Listar foros de estudiante
        [Authorize(Roles = ConstantHelpers.ROLE_STUDENT)]
        [HttpGet("student/list")]
        public async Task<IActionResult> ListStudentForums(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var now = DateTime.UtcNow;
                var result = await _context.VForums
                    .Include(x => x.Content.Section)
                    .Where(x => x.Content.SectionId == s && x.Show && now < x.DateEnd && now > x.DateBegin)
                    .Select(x => new
                    {
                        ForumId = x.Id,
                        x.Name,
                        UnidadName = x.Content.CourseUnit.Name,
                        SectionId = x.Content.SectionId,
                        Answers = _context.VForumChildren.Where(y => y.Id == x.Id) != null ? _context.VForumChildren.Count(y => y.VForumId == x.Id).ToString() : "0",
                        DateEnd = x.DateEnd.ToDefaultTimeZone(),
                        DateBegin = x.DateBegin.ToDefaultTimeZone(),
                        DateEndView = $"{ConvertHelpers.ToShortDateString(x.DateEnd.ToDefaultTimeZone())} {String.Format("{0:t}", x.DateEnd.ToDefaultTimeZone())}"
                    }).ToListAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Body = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                });
            }
        }

        //Listar foros de profesor
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("teacher/list")]
        public async Task<IActionResult> ListTeacherForums(Guid s)
        {
            try
            {
                var result = await _context.VForums.Include(x => x.Content.Section).Where(x => x.Content.SectionId == s).Select(x => new
                {
                    ForumId = x.Id,
                    x.Name,
                    UnidadName = x.Content.CourseUnit.Name,
                    x.Content.SectionId,
                    x.Show,
                    Answers = x.VForumChild.Where(y => y.VForumId == x.Id) != null ? x.VForumChild.Count(y => y.VForumId == x.Id).ToString() : "0",
                    DateEnd = x.DateEnd.ToDefaultTimeZone(),
                    DateBegin = x.DateBegin.ToDefaultTimeZone(),
                    DateEndView = $"{ConvertHelpers.ToShortDateString(x.DateEnd.ToDefaultTimeZone())} {String.Format("{0:t}", x.DateEnd.ToDefaultTimeZone())}",
                }).ToListAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Body = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                });
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        [HttpGet("listall")]
        public async Task<IActionResult> GetForums(Guid s)
        {
            try
            {
                var result = await _context.Sections.Where(x => x.Id == s).Select(x => new
                {
                    x.CourseTerm.Course.Name
                }).FirstOrDefaultAsync();

                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Body = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                });
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        [HttpGet("scores")]
        public IActionResult ListForumsQualification() => View();

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("delete")]
        public async Task<ActionResult> DeleteForum(Guid f)
        {
            try
            {
                var forum = await _context.VForums.Include(x => x.Content).FirstOrDefaultAsync(x => x.Id == f);
                if (forum != null)
                {
                    var forumchild = await _context.VForumChildren.FirstOrDefaultAsync(x => x.VForumId == f);
                    if (forumchild != null)
                    {
                        return BadRequest(new
                        {
                            ItsOk = false,
                            Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                            Message = _sharedLocalizer["MessageErrorDeleteForum"].Value
                        });
                    }

                    var calendar = await _context.Calendars.FirstOrDefaultAsync(x => x.SectionId == forum.Content.SectionId && x.Title == forum.Name && x.DateBegin == forum.DateBegin);
                    if (calendar != null)
                    {
                        _context.Calendars.Remove(calendar);
                    }

                    var forumFiles = await _context.VForumFiles.Where(x => x.VForumId == f).ToListAsync();
                    _context.VForumFiles.RemoveRange(forumFiles);

                    _context.VForums.Remove(forum);
                    await _context.SaveChangesAsync();
                }

                return Ok(new
                {
                    ItsOk = true,
                    Title = _sharedLocalizer["SuccesMessageAlert"].Value,
                    Message = _sharedLocalizer["DeleteConfirm"].Value
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageHelpers.MessageType.Error, "Error", _sharedLocalizer["DeleteError"]);
                return RedirectToAction(nameof(Index));
            }
        }

        //Listara las respuestas del foro de los usuarios
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        [HttpGet("answers/list")]
        public ActionResult ListForumStudent(Guid f, int? page)
        {
            try
            {
                if (page == null)
                {
                    page = 0;
                }

                var result = _context.VForumChildren
                    .Where(x => x.VForumId == f && x.VForumChildParentId == null)
                    .OrderByDescending(x => x.DateRegister)
                    .Skip(page.Value * 5).Take(5)
                    .Select(x => new
                    {
                        ForumChildId = x.Id,
                        ForumId = x.VForumId,
                        UserId = x.StudentId,
                        Photo = x.Student.Picture,
                        UserName = $"{x.Student.FullName}",
                        Date = x.DateRegister,
                        x.Score,
                        x.Rated,
                        Mensaje = x.Description,

                        Files = x.VForumChildFiles.Select(y => new
                        {
                            id = y.Id,
                            url = y.FileUrl,
                            name = y.FileName
                        }).ToList(),
                        Answers = x.VForumChilds.Select(y => new
                        {
                            ForumChildId = y.Id,
                            UserId = y.StudentId,
                            Photo = y.Student.Picture,
                            UserName = $"{y.Student.FullName}",
                            Date = y.DateRegister,
                            y.Score,
                            y.Rated,
                            Mensaje = y.Description,
                        }).OrderByDescending(y => y.Date).ToList()
                    }).ToList();

                var data = result.Select(x => new
                {
                    x.ForumChildId,
                    x.ForumId,
                    x.UserId,
                    x.Photo,
                    x.UserName,
                    DateView = $"{x.Date.ToDefaultTimeZone().Day} {x.Date.ToDefaultTimeZone():MMMM}, {string.Format("{0:t}", x.Date.ToDefaultTimeZone())}",
                    Date = x.Date.ToDefaultTimeZone(),
                    x.Score,
                    x.Rated,
                    x.Mensaje,
                    x.Files,
                    Answers = x.Answers.Select(y => new
                    {
                        y.ForumChildId,
                        y.UserId,
                        y.Photo,
                        y.UserName,
                        Date = y.Date.ToDefaultTimeZone(),
                        DateView = $"{y.Date.ToDefaultTimeZone().Day} {y.Date.ToDefaultTimeZone():MMMM}, {string.Format("{0:t}", y.Date.ToDefaultTimeZone())}",
                        y.Score,
                        y.Rated,
                        y.Mensaje
                    }).ToList()

                }).ToList();

                return Ok(data);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(ex);
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER_STUDENT + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpPost("answer/add")]
        public async Task<IActionResult> AnswerForumSubmit(ForumChildViewModel viewModel)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                if (string.IsNullOrEmpty(viewModel.Message))
                {
                    return BadRequest(new
                    {
                        Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                        Body = _sharedLocalizer["Error"].Value,
                    });
                }

                if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
                {
                    var now = DateTime.UtcNow.ToDefaultTimeZone();

                    var forum = await _context.VForums.Where(x => x.Id == viewModel.ForumId).FirstOrDefaultAsync();

                    if (now > forum.DateEnd)
                    {
                        return BadRequest(new
                        {
                            Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                            Body = _sharedLocalizer["El foro ha vencido"].Value,
                            Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                        });
                    }

                    if (forum.MaxComments != null)
                    {
                        var comments = await _context.VForumChildren.Where(x => x.VForumId == viewModel.ForumId && x.StudentId == user.Id).CountAsync();
                        if (comments >= forum.MaxComments)
                        {
                            return BadRequest(new
                            {
                                Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                                Body = _sharedLocalizer["Ha superado el límite de respuestas permitidas"].Value,
                                Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                            });
                        }
                    }
                }

                var obj = new VForumChild
                {
                    Description = viewModel.Message,
                    DateRegister = DateTime.UtcNow,
                    VForumId = viewModel.ForumId,
                    VForumChildParentId = viewModel.ParentId,
                    StudentId = user.Id
                };

                await _context.VForumChildren.AddAsync(obj);

                #region files

                var storage = new CloudStorageService(_storageCredentials);

                var files = Request.Form.Files;

                if (viewModel.Files != null)
                {
                    for (var i = 0; i < viewModel.Files.Count; i++)
                    {
                        VForumChildFile forumChildFile;

                        if (!viewModel.Files[i].Id.HasValue)
                        {
                            var file = files.FirstOrDefault(x => x.FileName == viewModel.Files[i].Name);

                            if (file != null)
                            {
                                if (file.Length < ConstantHelpers.MAX_CONTENTLENGTH)
                                {
                                    var extension = Path.GetExtension(file.FileName);
                                    var path = await storage.UploadFile(file.OpenReadStream(), ConstantHelpers.CONTENT_FORUMS, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);

                                    forumChildFile = new VForumChildFile
                                    {
                                        FileUrl = path,
                                        FileName = file.FileName,
                                        VForumChildId = obj.Id
                                    };

                                    await _context.VForumChildFiles.AddAsync(forumChildFile);
                                }
                            }
                        }
                    }
                }

                #endregion

                await _context.SaveChangesAsync();
                var result = await _context.VForumChildren.Where(x => x.Id == obj.Id).Select(x => new
                {
                    x.Id,
                    ForumId = x.Id,
                    UserId = x.StudentId,
                    Photo = x.Student.Picture,
                    UserName = $"{x.Student.FullName}",
                    DateView = $"{x.DateRegister.ToDefaultTimeZone().Day} {x.DateRegister.ToDefaultTimeZone():MMMM}, {string.Format("{0:t}", x.DateRegister.ToDefaultTimeZone())}",
                    Date = x.DateRegister.ToDefaultTimeZone(),
                    Mensaje = x.Description,
                    Files = x.VForumChildFiles.Select(y => new
                    {
                        id = y.Id,
                        url = y.FileUrl,
                        name = y.FileName
                    }).ToList()
                }).FirstOrDefaultAsync(x => x.Id == obj.Id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Body = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                });
            }
        }

        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpGet("answer/delete")]
        public async Task<IActionResult> AnswerForumDelete(Guid ForumChildId)
        {
            try
            {
                var forumChild = await _context.VForumChildren.FirstOrDefaultAsync(x => x.Id == ForumChildId);
                if (forumChild != null)
                {
                    var forumChildFiles = await _context.VForumChildFiles.Where(x => x.VForumChildId == ForumChildId).ToListAsync();
                    _context.VForumChildFiles.RemoveRange(forumChildFiles);
                    _context.VForumChildren.Remove(forumChild);
                    await _context.SaveChangesAsync();
                }
                return Ok();
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }


        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER_STUDENT + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        [HttpPost("comment/add")]
        public async Task<IActionResult> AddComment(Guid f, string m)
        {
            try
            {
                var now = DateTime.UtcNow;

                if (User.IsInRole(Helpers.ConstantHelpers.ROLE_STUDENT))
                {
                    var forumEnd = await _context.VForums.Where(x => x.Id == f).Select(x => x.DateEnd).FirstOrDefaultAsync();

                    if (now > forumEnd)
                    {
                        return BadRequest(new
                        {
                            Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                            Body = _sharedLocalizer["El foro ha vencido"].Value,
                            Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                        });
                    }
                }

                var user = await GetCurrentUserAsync();

                var obj = new VForumChild
                {
                    Description = m,
                    DateRegister = now,
                    VForumId = f,
                    StudentId = user.Id
                };

                await _context.VForumChildren.AddAsync(obj);
                await _context.SaveChangesAsync();

                var data = await _context.VForumChildren.Include(x => x.Student).ToListAsync();

                var result = data.Select(x => new
                {
                    x.Id,
                    ForumId = x.VForumId,
                    UserId = x.StudentId,
                    UserName = $"{x.Student.FullName}",
                    DateView = $"{x.DateRegister.ToDefaultTimeZone().Day} {x.DateRegister.ToDefaultTimeZone():MMMM}, {String.Format("{0:t}", x.DateRegister.ToDefaultTimeZone())}",
                    Date = x.DateRegister.ToDefaultTimeZone(),
                    Mensaje = x.Description
                }).FirstOrDefault(x => x.Id == obj.Id);

                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new
                {
                    Title = _sharedLocalizer["ErrorMessageAlert"].Value,
                    Body = _sharedLocalizer["ConexionErrorMessageAlert"].Value,
                    Cancel = _sharedLocalizer["ListAllTestCancelButton"].Value
                });
            }
        }

        [HttpPost("saveQualification")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER + "," + ConstantHelpers.ROLE_MANAGER + "," + ConstantHelpers.ROLE_MANAGER_LAURASSIA)]
        public async Task<IActionResult> SaveQualification(QualificationViewModel viewModel)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var forumComment = await _context.VForumChildren.FirstAsync(x => x.Id == viewModel.F);
                forumComment.Score = viewModel.Q.HasValue ? viewModel.Q.Value : 0;
                forumComment.Rated = true;
                forumComment.QualificationDate = DateTime.UtcNow;
                forumComment.QualificationTeacherId = user.Id;
                await _context.SaveChangesAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("descarga/{id}")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> DownloadForumFile(Guid id)
        {
            try
            {
                var forum = await _context.VForumFiles.Where(x => x.Id == id).Select(x => new
                {
                    url = x.FileUrl,
                    name = x.FileName
                }).FirstOrDefaultAsync();

                if (forum == null)
                {
                    return Ok("Este archivo ha sido eliminado");
                }

                var storage = new CloudStorageService(_storageCredentials);

                var file = await storage.DownloadImage(ConstantHelpers.CONTENT_FORUMS, forum.url);
                var extension = Path.GetExtension(forum.url);
                var contentType = extension == ".pdf" ? "application/pdf" : "application/octet-stream";
                return File(file.ToArray(), contentType, forum.name.FileFormat());
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return null;
            }
        }

        [HttpGet("descarga-todo/{forumId}")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> DownloadForumFiles(Guid forumId)
        {
            try
            {
                var forumFiles = await _context.VForumFiles.Where(x => x.VForumId == forumId).Select(x => new
                {
                    fileReference = x.FileUrl,
                    fileName = x.FileName
                }).ToListAsync();

                var storage = new CloudStorageService(_storageCredentials);

                if (forumFiles.Count == 1)
                {
                    var forumFile = forumFiles.First();

                    var file = await storage.DownloadImage(ConstantHelpers.CONTENT_FORUMS, forumFile.fileReference);
                    var extension = Path.GetExtension(forumFile.fileReference);
                    var contentType = extension == ".pdf" ? "application/pdf" : "application/octet-stream";
                    return File(file.ToArray(), contentType, forumFile.fileName.FileFormat());
                }

                else
                {
                    var vforum = await _context.VForums.Where(x => x.Id == forumId).Select(x => x.Name).FirstOrDefaultAsync();

                    byte[] archiveFile;

                    var mUnitFiles = await storage.DownloadFilesInBulk(ConstantHelpers.CONTENT_FORUMS, forumFiles.Select(x => x.fileReference).ToList(), forumFiles.Select(x => x.fileName).ToList());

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

                    vforum = vforum.Replace("/", "_");

                    return File(archiveFile, "application/zip", $"{vforum}.zip");
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return null;
            }
        }

        [HttpGet("child-file/descarga/{id}")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> DownloadForumChildrenFile(Guid id)
        {
            try
            {
                var forumChildFile = await _context.VForumChildFiles.Where(x => x.Id == id).Select(x => new
                {
                    fileReference = x.FileUrl,
                    fileName = x.FileName
                }).FirstOrDefaultAsync();

                var storage = new CloudStorageService(_storageCredentials);
                var file = await storage.DownloadImage(ConstantHelpers.CONTENT_FORUMS, forumChildFile.fileReference);
                var extension = Path.GetExtension(forumChildFile.fileReference);
                var contentType = extension == ".pdf" ? "application/pdf" : "application/octet-stream";

                return File(file.ToArray(), contentType, forumChildFile.fileName.FileFormat());
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }
    }
}
