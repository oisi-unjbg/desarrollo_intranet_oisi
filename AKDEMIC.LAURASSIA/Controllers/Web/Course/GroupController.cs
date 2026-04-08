// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.LAURASSIA.Hubs;
using AKDEMIC.LAURASSIA.ViewModels.Group;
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
    [Route("web/group")]
    public class GroupController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public GroupController(AkdemicContext context,
                               IActionContextAccessor accessor,
                               UserManager<ApplicationUser> userManager,
                               IStringLocalizer<SharedResource> sharedLocalizer,
                               IHubContext<LaurassiaHub> chatHubContext,
                               IOptions<CloudStorageCredentials> storageCredentials,
                               IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager, chatHubContext)
        {
            _storageCredentials = storageCredentials;
        }


        public async Task<IActionResult> Index(Guid s)
        {
            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            if (User.IsInRole(ConstantHelpers.ROLES.STUDENTS))
            {
                return View();
            }
            else
            {
                return RedirectToAction(nameof(IndexTeacher), new { s });
            }
        }

        [HttpGet("teacher")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> IndexTeacher(Guid s)
        {
            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
            return View();
        }

        [HttpGet("chat")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> ChatGroup(Guid s, Guid gr)
        {
            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            var User = await GetCurrentUserAsync();
            var UserId = User.Id;

            var GroupUser = _context.VGroupUsers.FirstOrDefault(x => x.VGroupId == gr && x.UserId == UserId);
            if (GroupUser != null)
            {
                return View(User);
            }

            return RedirectToAction(nameof(Index), new { s });
        }

        [HttpGet("add")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> AddGroup(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                //Alumnos de la seccion en grupo
                var studentsInGroup = await _context.VGroupUsers
                    .Where(x => x.VGroup.SectionId == s)
                    .Select(x => x.UserId).ToListAsync();

                //Alumnos que no tienen grupo en esta seccion
                var students = await _context.StudentSections
                    .Where(x => x.SectionId == s && !studentsInGroup.Contains(x.Student.UserId) && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN)
                    .Select(x => new ListUserModel
                    {
                        id = x.Student.UserId,
                        text = $"{x.Student.User.RawFullName}"
                    })
                    .ToListAsync();

                var model = new GroupViewModel
                {
                    SectionId = s,
                    ListUsers = students
                };
                return View(model);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return View();
            }
        }

        [HttpPost("add")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> AddGroup([FromForm] GroupViewModel model)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, model.SectionId))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                if (model.Users == null || model.Users.Count() == 0)
                {
                    SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["No ha seleccionado miembros para el grupo"]);
                    return RedirectToAction(nameof(Index), new { s = model.SectionId });
                }

                var obj = new VGroup
                {
                    Name = model.Name,
                    Description = model.Description,
                    DateCreated = DateTime.UtcNow,
                    State = model.State == true ? ConstantHelpers.ESTADO_ACTIVO : ConstantHelpers.ESTADO_INACTIVO,
                    SectionId = model.SectionId
                };

                await _context.VGroups.AddAsync(obj);

                if (model.Users != null)
                {
                    foreach (var item in model.Users)
                    {
                        var a = new VGroupUser
                        {
                            VGroupId = obj.Id,
                            UserId = item
                        };
                        await _context.VGroupUsers.AddAsync(a);
                    }
                }

                var listTeachers = await _context.TeacherSections.Where(x => x.SectionId == model.SectionId).Select(x => x.Teacher.UserId).ToListAsync();
                foreach (var item in listTeachers)
                {
                    var teacher = new VGroupUser
                    {
                        VGroupId = obj.Id,
                        UserId = item
                    };

                    await _context.VGroupUsers.AddAsync(teacher);
                }
                await _context.SaveChangesAsync();
                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["SuccessMessageBody"]);
                return RedirectToAction(nameof(Index), new { s = model.SectionId });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return RedirectToAction(nameof(Index), new { s = model.SectionId });
            }
        }

        [HttpGet("edit")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> EditGroup(Guid gr, Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                var group = await _context.VGroups.FirstOrDefaultAsync(x => x.Id == gr);

                if (group == null)
                {
                    return RedirectToAction(nameof(Index), new { s });
                }
                var now = DateTime.UtcNow;

                //Alumnos que han subido tarea, de alguna que sea grupal y este pendiente
                var userIdHomeWork = await _context.HomeworkStudents
                    .Where(x => x.Homework.Content.SectionId == s && x.Homework.IsGroup
                    && (now > x.Homework.DateBegin && now < x.Homework.DateEnd))
                    .Select(x => x.StudentId)
                    .ToListAsync();

                //Alumnos en el grupo actualmente
                var studentsInCurrentGroup = await _context.VGroupUsers
                    .Where(x => x.VGroup.SectionId == s && x.VGroupId == group.Id && x.User.UserRoles.Any(y => y.Role.Name == "Alumnos"))
                    .Select(x => x.UserId).ToListAsync();

                if (studentsInCurrentGroup.Any(x => userIdHomeWork.Contains(x)))
                {
                    SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], "Existe alguna tarea pendiente, donde un miembro de este grupo ha enviado la tarea");
                    return RedirectToAction(nameof(IndexTeacher), new { s });
                }

                //Alumnos que tienen grupo, pero no estan en este grupo
                var studentsInGroup = await _context.VGroupUsers
                    .Where(x => x.VGroup.SectionId == s && x.VGroupId != group.Id)
                    .Select(x => x.UserId).ToListAsync();

                //Alumnos que no tienen grupo en esta seccion y/o esten en el grupo 
                var students = await _context.StudentSections
                    .Where(x => x.SectionId == s && !studentsInGroup.Contains(x.Student.UserId) && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN)
                    .Select(x => new ListUserModel
                    {
                        id = x.Student.UserId,
                        text = $"{x.Student.User.RawFullName}",
                        selected = _context.VGroupUsers.FirstOrDefault(y => y.VGroupId == gr && y.UserId == x.Student.UserId) != null ? true : false
                    })
                    .ToListAsync();

                var model = new EditGroupViewModel
                {
                    GroupId = group.Id,
                    SectionId = s,
                    Description = group.Description,
                    Name = group.Name,
                    State = group.State == ConstantHelpers.ESTADO_ACTIVO ? true : false
                };

                var teachers = await _context.TeacherSections.Where(x => x.SectionId == s).Select(x => x.Teacher.UserId).ToListAsync();

                var temp = students.Where(x => teachers.Any(y => y != x.id));

                model.ListUsers = temp;

                return View(model);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return View();
            }
        }

        [HttpPost("edit")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> EditGroup([FromForm] EditGroupViewModel model)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, model.SectionId))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                if (model.Users == null || model.Users.Count() == 0)
                {
                    SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["No ha seleccionado miembros para el grupo"]);
                    return RedirectToAction(nameof(Index), new { s = model.SectionId });
                }

                var obj = _context.VGroups.Include(x => x.VGroupUser).FirstOrDefault(x => x.Id == model.GroupId);

                var now = DateTime.UtcNow;

                //Alumnos que han subido tarea, de alguna que sea grupal y este pendiente
                var userIdHomeWork = await _context.HomeworkStudents
                    .Where(x => x.Homework.Content.SectionId == model.SectionId && x.Homework.IsGroup
                    && (now > x.Homework.DateBegin && now < x.Homework.DateEnd))
                    .Select(x => x.StudentId)
                    .ToListAsync();

                //Alumnos en el grupo actualmente
                var studentsInCurrentGroup = await _context.VGroupUsers
                    .Where(x => x.VGroup.SectionId == model.SectionId && x.VGroupId == obj.Id && x.User.UserRoles.Any(y => y.Role.Name == "Alumnos"))
                    .Select(x => x.UserId).ToListAsync();

                if (studentsInCurrentGroup.Any(x => userIdHomeWork.Contains(x)))
                {
                    SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], "Existe alguna tarea grupal pendiente, donde un miembro de este grupo ha enviado la tarea");
                    return RedirectToAction(nameof(IndexTeacher), new { s = model.SectionId });
                }

                obj.Name = model.Name;
                obj.Description = model.Description;
                obj.State = model.State == true ? ConstantHelpers.ESTADO_ACTIVO : ConstantHelpers.ESTADO_INACTIVO;

                _context.RemoveRange(obj.VGroupUser);
                await _context.SaveChangesAsync();

                if (model.Users != null)
                {
                    foreach (var item in model.Users)
                    {
                        var a = new VGroupUser
                        {
                            VGroupId = obj.Id,
                            UserId = item
                        };
                        await _context.VGroupUsers.AddAsync(a);
                    }
                    await _context.SaveChangesAsync();
                }

                var currentTeachers = await _context.VGroupUsers.Where(x => x.VGroupId == obj.Id).Select(x => x.UserId).ToListAsync();
                var listTeachers = await _context.TeacherSections.Include(x => x.Teacher.User).Where(x => x.SectionId == model.SectionId).Select(x => x.Teacher.UserId).ToListAsync();

                foreach (var item in listTeachers)
                {
                    if (!currentTeachers.Any(x => x == item))
                    {
                        var teacher = new VGroupUser
                        {
                            VGroupId = obj.Id,
                            UserId = item
                        };
                        await _context.VGroupUsers.AddAsync(teacher);
                    }
                }

                await _context.SaveChangesAsync();

                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["SuccessMessageBody"]);
                return RedirectToAction(nameof(Index), new { s = model.SectionId });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["ConexionErrorMessageAlert"]);
                return RedirectToAction(nameof(IndexTeacher), new { s = model.SectionId });
            }
        }

        [HttpGet("delete")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> DeleteGroup(Guid gr, Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();

                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }

                var Group = await _context.VGroups.FirstOrDefaultAsync(x => x.Id == gr);

                var now = DateTime.UtcNow;

                //Alumnos que han subido tarea, de alguna que sea grupal y este pendiente
                var userIdHomeWork = await _context.HomeworkStudents
                    .Where(x => x.Homework.Content.SectionId == s && x.Homework.IsGroup
                    && (now > x.Homework.DateBegin && now < x.Homework.DateEnd))
                    .Select(x => x.StudentId)
                    .ToListAsync();

                //Alumnos en el grupo actualmente
                var studentsInCurrentGroup = await _context.VGroupUsers
                    .Where(x => x.VGroup.SectionId == s && x.VGroupId == gr && x.User.UserRoles.Any(y => y.Role.Name == "Alumnos"))
                    .Select(x => x.UserId).ToListAsync();

                if (studentsInCurrentGroup.Any(x => userIdHomeWork.Contains(x)))
                {
                    SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], "Existe alguna tarea grupal pendiente, donde un miembro de este grupo ha enviado la tarea");
                    return RedirectToAction(nameof(IndexTeacher), new { s = s });
                }

                if (Group != null)
                {
                    var groupFiles = await _context.VGroupFiles.Where(x => x.VGroupId == gr).ToListAsync();
                    _context.VGroupFiles.RemoveRange(groupFiles);

                    var messageGroups = await _context.VMessageGroups.Where(x => x.VGroupId == gr).ToListAsync();
                    _context.VMessageGroups.RemoveRange(messageGroups);

                    var groupUsers = await _context.VGroupUsers.Where(x => x.VGroupId == gr).ToListAsync();
                    _context.VGroupUsers.RemoveRange(groupUsers);
                    _context.VGroups.Remove(Group);
                    await _context.SaveChangesAsync();
                }
                SweetMessage(MessageType.Success, _sharedLocalizer["SuccesMessageAlert"], _sharedLocalizer["DeleteConfirm"]);
                return RedirectToAction(nameof(Index), new { s });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                SweetMessage(MessageType.Error, _sharedLocalizer["ErrorMessageAlert"], _sharedLocalizer["DeleteError"]);
                return RedirectToAction(nameof(Index), new { s });
            }
        }

        //~~~~~~~~~~~~~~~~~~~~ in-house services

        [HttpGet("get")]
        [Authorize]
        public async Task<IActionResult> GroupDetail(Guid gr)
        {
            try
            {
                var User = await GetCurrentUserAsync();
                var UserId = User.Id;

                if (_context.VGroupUsers.FirstOrDefault(x => x.VGroupId == gr && x.UserId == UserId) == null)
                {
                    return BadRequest();
                }

                var result = _context.VGroups.Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.SectionId,
                    x.State,
                    DateCreated = x.DateCreated.ToString()
                }).FirstOrDefault(x => x.Id == gr);

                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("list")]
        [Authorize(Roles = ConstantHelpers.ROLE_ALL)]
        public async Task<IActionResult> ListGroups(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var userId = user.Id;

                if (await IsNotInSectionAsync(userId, s))
                {
                    return BadRequest();
                }

                if (User.IsInRole(ConstantHelpers.ROLE_STUDENT))
                {
                    var result = _context.VGroups.Where(x => x.SectionId == s && x.VGroupUser.Any(y => y.UserId == userId)).Select(x => new
                    {
                        VGroupId = x.Id,
                        x.Description,
                        x.Name,
                        Date = x.DateCreated.ToDefaultTimeZone().ToString(),
                        x.State
                    }).ToList();
                    return Ok(result);
                }
                else
                {
                    var result = _context.VGroups
                        .Where(x => x.SectionId == s)
                        .Select(x => new
                        {
                            VGroupId = x.Id,
                            x.Description,
                            x.Name,
                            Date = x.DateCreated.ToDefaultTimeZone().ToString(),
                            x.State
                        }).ToList();
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("user/list")]
        [Authorize]
        public async Task<IActionResult> GetUserGroups(Guid gr)
        {
            try
            {
                var User = await GetCurrentUserAsync();
                var UserId = User.Id;

                if (_context.VGroupUsers.FirstOrDefault(x => x.UserId == UserId && x.VGroupId == gr) == null)
                {
                    return BadRequest();
                }
                var group = await _context.VGroups.FirstOrDefaultAsync(x => x.Id == gr);

                var listTeachers = await _context.TeacherSections
                                               .Include(x => x.Teacher.User)
                                               .Where(x => x.SectionId == group.SectionId)
                                               .Select(x => x.Teacher.UserId)
                                               .ToListAsync();

                var allUsers = await _context.VGroupUsers
                    .Where(x => x.VGroupId == gr)
                    .Select(x => new
                    {
                        UserId = x.UserId,
                        Name = x.User.FullName,
                        State = x.User.IsActive,
                    }).ToListAsync();

                var users = allUsers.Where(x => !listTeachers.Any(y => y == x.UserId)).ToList();

                return Ok(users);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("message/list")]
        [Authorize]
        public async Task<IActionResult> GetMessages(Guid gr, int cant = 0)
        {
            try
            {
                var User = await GetCurrentUserAsync();
                var UserId = User.Id;

                if (_context.VGroupUsers.FirstOrDefault(y => y.UserId == UserId && y.VGroupId == gr) == null)
                {
                    return BadRequest();
                }

                var group = await _context.VGroups.FirstOrDefaultAsync(x => x.Id == gr);

                var students = _context.StudentSections.Include(x => x.Student.User).Where(x => x.SectionId == group.SectionId && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Select(x => new
                {
                    UserId = x.Student.User.Id
                });
                var teachers = _context.TeacherSections.Include(x => x.Teacher.User).Where(x => x.SectionId == group.SectionId).Select(x => new
                {
                    UserId = x.Teacher.User.Id
                });

                var users = students.Union(teachers).ToList();

                var result = _context.VMessageGroups.Include(x => x.User).Where(x => x.VGroupId == gr).OrderByDescending(x => x.Date).ThenByDescending(x => x.Id).Skip(cant).Take(ConstantHelpers.DEFAULT_GROUP_MESSAGEPAGE_SIZE).ToList()
                    .Select(x => new
                    {
                        MessageGroupId = x.Id,
                        EmisorId = x.UserId,
                        Name = $"{x.User.Name} {x.User.PaternalSurname}",
                        Message = x.Content,
                        Date = x.Date.ToDefaultTimeZone(),
                        DateString = x.Date.ToDefaultTimeZone().ToString(),
                        Time = $"{x.Date.ToDefaultTimeZone().Day} {_sharedLocalizer["of"]} {x.Date.ToDefaultTimeZone().ToString("MMMM")} {_sharedLocalizer["Del"]} {x.Date.ToDefaultTimeZone().Year} {x.Date.ToDefaultTimeZone().ToString("hh:mm tt", CultureInfo.InvariantCulture)}",
                        Foto = x.User.Picture ?? null
                    }).OrderBy(x => x.Date).ThenBy(x => x.Date).ToList();

                var messages = result.Where(x => users.Any(y => y.UserId == x.EmisorId)).ToList();

                if (messages != null)
                {
                    if (messages.Count() < ConstantHelpers.DEFAULT_GROUP_MESSAGEPAGE_SIZE)
                    {
                        return Ok(new { messages, catnRmng = false });
                    }
                    return Ok(new { messages, catnRmng = true });
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpPost("message/post")]
        [Authorize]
        public async Task<IActionResult> SendMessage(MessageViewModel viewModel)
        {
            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == viewModel.EmisorId);
                var now = DateTime.UtcNow.ToDefaultTimeZone();

                if (user == null)
                {
                    return BadRequest();
                }

                var groupuser = _context.VGroupUsers.Include(x => x.VGroup.Section.CourseTerm.Course).FirstOrDefault(y => y.UserId == viewModel.EmisorId && y.VGroupId == viewModel.GroupId);

                if (groupuser == null || groupuser.VGroup.Id != viewModel.GroupId || groupuser.VGroup.SectionId != viewModel.SectionId)
                {
                    return BadRequest();
                }

                var group = await _context.VGroups.FirstOrDefaultAsync(x => x.Id == viewModel.GroupId);

                var students = _context.StudentSections.Include(x => x.Student.User).Where(x => x.SectionId == group.SectionId && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).Select(x => new
                {
                    UserId = x.Student.User.Id
                });
                var teachers = _context.TeacherSections.Include(x => x.Teacher.User).Where(x => x.SectionId == group.SectionId).Select(x => new
                {
                    UserId = x.Teacher.User.Id
                });

                var users = students.Union(teachers).ToList();

                var temp = await _context.VGroupUsers.Include(x => x.User).Where(x => x.VGroupId == viewModel.GroupId && x.UserId != viewModel.EmisorId).Select(x => x.UserId).ToListAsync();

                var ListUsers = temp.Where(x => users.Any(y => y.UserId == x)).ToList();

                await _chatHubContext.Clients.Users(ListUsers).SendAsync("NewMessageG", viewModel.EmisorId, viewModel.Message,
                                                                                 $"{_sharedLocalizer["In"]} <strong>{groupuser.VGroup.Name}</strong> - <span>{groupuser.VGroup.Section.CourseTerm.Course.Name} / {groupuser.VGroup.Section.Code}</span>", now, $"{user.Name} {user.PaternalSurname}",
                                                                                 user.Picture ?? Url.Content("~/images/layout/icons/profile/default-profile.svg"), viewModel.GroupId,
                                                                                 $"{now.Day} {_sharedLocalizer["of"]} {now.ToString("MMMM")} {_sharedLocalizer["Del"]} {now.Year} {now.ToString("hh:mm tt", CultureInfo.InvariantCulture)}",
                                                                                 Url.GenerateLink(nameof(ChatGroup), "Group", Request.Scheme, new { s = viewModel.SectionId, gr = groupuser.VGroupId }));

                await _chatHubContext.Clients.User(user.Id).SendAsync("SuccessSendG", viewModel.EmisorId, viewModel.Message, now, $"{user.Name} {user.PaternalSurname}",
                                                                                 user.Picture ?? Url.Content("~/images/layout/icons/profile/default-profile.svg"), groupuser.VGroupId,
                                                                                 $"{now.Day} {_sharedLocalizer["of"]} {now.ToString("MMMM")} {_sharedLocalizer["Del"]} {now.Year} {now.ToString("hh:mm tt", CultureInfo.InvariantCulture)}");

                var mensaje = new VMessageGroup { Content = viewModel.Message, Date = now, Name = $"{user.FullName}", VGroupId = viewModel.GroupId, UserId = viewModel.EmisorId };
                await _context.VMessageGroups.AddAsync(mensaje).ConfigureAwait(false);
                await _context.SaveChangesAsync().ConfigureAwait(false);

                return Ok();
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("teacher/list")]
        [Authorize(Roles = ConstantHelpers.ROLE_TEACHER)]
        public async Task<IActionResult> ListGroupsProfessor(Guid s)
        {
            try
            {
                var User = await GetCurrentUserAsync();
                var UserId = User.Id;

                if (_context.TeacherSections.FirstOrDefault(x => x.TeacherId == UserId && x.SectionId == s) == null)
                {
                    return BadRequest();
                }

                var result = _context.VGroupUsers.Include(x => x.VGroup).Where(x => x.UserId == UserId && x.VGroup.SectionId == s && x.VGroup.State == ConstantHelpers.ESTADO_ACTIVO).OrderByDescending(x => x.VGroup.DateCreated).ThenByDescending(x => x.VGroup.Id).ToList().Select(x => new
                {
                    x.VGroupId,
                    x.VGroup.Description,
                    x.VGroup.Name,
                    Date = x.VGroup.DateCreated.ToDefaultTimeZone().ToString(),
                    x.VGroup.State
                });

                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpGet("file/list")]
        [Authorize]
        public async Task<IActionResult> GetFileGroups(Guid gr, int cant = 0)
        {
            try
            {
                var User = await GetCurrentUserAsync();
                var UserId = User.Id;

                if (_context.VGroupUsers.FirstOrDefault(x => x.UserId == UserId && x.VGroupId == gr) == null)
                {
                    return BadRequest();
                }

                var result = _context.VGroupFiles.Include(x => x.VGroup).Include(x => x.User).Where(x => x.VGroupId == gr && x.VGroup.State == ConstantHelpers.ESTADO_ACTIVO)
                                               .OrderByDescending(x => x.Id).ThenByDescending(x => x.DateTime).Skip(cant).Take(ConstantHelpers.DEFAULT_GROUP_FILEPAGE_SIZE)
                                               .ToList().Select(x => new
                                               {
                                                   x.Id,
                                                   UserName = $"{x.User.Name} {x.User.PaternalSurname}",
                                                   DateTime = $"{x.DateTime.ToDefaultTimeZone().Day} {_sharedLocalizer["of"]} {x.DateTime.ToDefaultTimeZone().ToString("MMMM")} {_sharedLocalizer["Del"]} {x.DateTime.ToDefaultTimeZone().Year} {x.DateTime.ToDefaultTimeZone().ToString("hh:mm tt", CultureInfo.InvariantCulture)}",
                                                   FileName = x.NameFile,
                                                   Url = x.FileUrl,
                                                   Reference = x.FileName,
                                                   Description = x.Description,
                                                   Owner = x.UserId == UserId
                                               }).ToList();

                if (result == null)
                {
                    return BadRequest();
                }

                if (result.Count() < ConstantHelpers.DEFAULT_GROUP_FILEPAGE_SIZE)
                {
                    return Ok(new { files = result, catnRmng = false });
                }

                return Ok(new { files = result, catnRmng = true });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest();
            }
        }

        [HttpPost("file/post")]
        [Authorize]
        [DisableRequestSizeLimit]
        public async Task<IActionResult> SaveUploadedFile(Guid? gr, string Description)
        {
            try
            {
                if (Request.Form.Files.Count > 0)
                {
                    var file = Request.Form.Files["file"];

                    if (file == null || gr == null)
                    {
                        return BadRequest();
                    }

                    var User = await GetCurrentUserAsync();
                    var UserId = User.Id;
                    var GroupUser = _context.VGroupUsers.Include(x => x.User).Include(x => x.VGroup.Section.CourseTerm.Course).FirstOrDefault(x => x.VGroupId == gr && x.UserId == UserId);
                    var extension = Path.GetExtension(file.FileName);

                    if (file.Length <= ConstantHelpers.MAX_CONTENTLENGTH && GroupUser != null)
                    {
                        var objGroupFile = new VGroupFile();

                        var storage = new CloudStorageService(_storageCredentials);
                        var path = await storage.UploadFile(file.OpenReadStream(), ConstantHelpers.CONTENT_FILEGROUPS, extension, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.LAURASSIA);

                        objGroupFile.Id = Guid.NewGuid();
                        objGroupFile.VGroupId = GroupUser.VGroupId;
                        objGroupFile.UserId = UserId;
                        objGroupFile.Description = Description;
                        objGroupFile.FileName = file.FileName;
                        objGroupFile.FileUrl = path;
                        objGroupFile.NameFile = file.FileName;
                        objGroupFile.DateTime = DateTime.UtcNow;
                        objGroupFile.UserName = $"{GroupUser.User.Name} {GroupUser.User.PaternalSurname}";

                        var ListUsers = _context.VGroupUsers.Include(x => x.User).Where(x => x.VGroupId == gr && x.UserId != UserId).Select(x => x.UserId).ToList();

                        var ListUsersOwner = new List<string>() { UserId };

                        await _chatHubContext.Clients.Users(ListUsers).SendAsync(
                            "NewFileUpload",
                            objGroupFile.Id.ToString(),
                            objGroupFile.UserName,
                            $"{objGroupFile.DateTime.ToDefaultTimeZone().Day} {_sharedLocalizer["of"]} {objGroupFile.DateTime.ToDefaultTimeZone().ToString("MMMM")} {_sharedLocalizer["Del"]} {objGroupFile.DateTime.ToDefaultTimeZone().Year} {objGroupFile.DateTime.ToDefaultTimeZone().ToString("hh:mm tt", CultureInfo.InvariantCulture)}",
                            objGroupFile.NameFile,
                            objGroupFile.FileName,
                            objGroupFile.Description,
                            objGroupFile.VGroupId,
                            objGroupFile.FileUrl,
                            false);

                        await _chatHubContext.Clients.Users(ListUsersOwner).SendAsync(
                            "NewFileUpload",
                            objGroupFile.Id.ToString(),
                            objGroupFile.UserName,
                            $"{objGroupFile.DateTime.ToDefaultTimeZone().Day} {_sharedLocalizer["of"]} {objGroupFile.DateTime.ToDefaultTimeZone().ToString("MMMM")} {_sharedLocalizer["Del"]} {objGroupFile.DateTime.ToDefaultTimeZone().Year} {objGroupFile.DateTime.ToDefaultTimeZone().ToString("hh:mm tt", CultureInfo.InvariantCulture)}",
                            objGroupFile.NameFile,
                            objGroupFile.FileName,
                            objGroupFile.Description,
                            objGroupFile.VGroupId,
                            objGroupFile.FileUrl,
                            true);

                        await _context.VGroupFiles.AddAsync(objGroupFile);
                        await _context.SaveChangesAsync();
                        return Ok(new { Title = _sharedLocalizer["SuccesMessageAlert"].Value, Message = _sharedLocalizer["SuccessFileMessageBody"].Value });
                    }
                }
                return BadRequest(new { Title = _sharedLocalizer["ErrorMessageAlert"].Value, Message = string.Format(_sharedLocalizer["ErrorFileMessageBody"].Value, ConstantHelpers.MAX_CONTENTLENGTHMB) });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new { Title = _sharedLocalizer["ErrorMessageAlert"].Value, Message = _sharedLocalizer["ConexionErrorMessageAlert"] });
            }
        }

        [HttpGet("file/download")]
        [Authorize]
        public async Task<IActionResult> DownloadFile(Guid grf)
        {
            var GroupFile = _context.VGroupFiles.Include(x => x.User).FirstOrDefault(x => x.Id == grf);
            if (GroupFile == null)
            {
                return BadRequest(new { Title = _sharedLocalizer["ErrorMessageAlert"].Value, Message = _sharedLocalizer["ConexionErrorMessageAlert"] });
            }

            var storage = new CloudStorageService(_storageCredentials);
            var file = await storage.DownloadImage(ConstantHelpers.CONTENT_HOMEWORKS, GroupFile.FileUrl);
            var extension = Path.GetExtension(GroupFile.FileUrl);
            var contentType = "application/octet-stream";

            return File(file.ToArray(), contentType, GroupFile.FileName.FileFormat());
        }

        [Authorize]
        [HttpPost("file/eliminar")]
        public async Task<IActionResult> DeleteFile(Guid id)
        {
            try
            {
                var gf = _context.VGroupFiles.FirstOrDefault(x => x.Id == id);
                if (gf != null)
                {
                    var ListUsers = await _context.VGroupUsers.Where(x => x.VGroupId == gf.VGroupId).Select(x => x.UserId).ToListAsync();
                    var storage = new CloudStorageService(_storageCredentials);
                    await storage.TryDelete(gf.NameFile, ConstantHelpers.CONTENT_FILEGROUPS);
                    _context.VGroupFiles.Remove(gf);
                    await _context.SaveChangesAsync();
                    await _chatHubContext.Clients.Users(ListUsers).SendAsync("DeleteFile", id, gf.VGroupId);
                }
                return Ok(new { Title = _sharedLocalizer["SuccesMessageAlert"].Value, Message = _sharedLocalizer["DeleteConfirm"] });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(new { Title = _sharedLocalizer["ErrorMessageAlert"].Value, Message = _sharedLocalizer["ConexionErrorMessageAlert"] });
            }
        }
    }
}
