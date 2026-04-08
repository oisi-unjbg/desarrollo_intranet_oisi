// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.LAURASSIA.Hubs;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AKDEMIC.LAURASSIA.Controllers.Web.Admin
{
    [Authorize]
    [Route("web/admin/messages")]
    public class MessageController : BaseController
    {
        private readonly IHubContext<LaurassiaHub> _laurassiaHubContext;

        public MessageController(
            AkdemicContext context,
            IActionContextAccessor accessor,
                              UserManager<ApplicationUser> userManager,
                              IStringLocalizer<SharedResource> sharedLocalizer,
                              IHubContext<LaurassiaHub> laurassiaHubContext,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _laurassiaHubContext = laurassiaHubContext;
        }

        public async Task<IActionResult> Index()
        {
            var user = await GetCurrentUserAsync();
            return View(user);
        }

        //~~~~~~~~~~~~~~~~~~~~ in-house services

        [HttpGet("get")]
        public async Task<IActionResult> GetChat(string ct)
        {
            try
            {
                var User = await GetCurrentUserAsync();
                var receptor = await _context.Users.FirstOrDefaultAsync(x => x.Id == ct);
                var coursetype = await _context.CourseTypes.FirstOrDefaultAsync();
                var course = await _context.Courses.FirstOrDefaultAsync(x => x.Code == "CHATS");
                var courseterm = await _context.CourseTerms.FirstOrDefaultAsync(x => x.Course.Code == "CHATS");
                var section = await _context.Sections.FirstOrDefaultAsync(x => x.Code == "CHATS");
                var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);

                if (course == null)
                {
                    course = new ENTITIES.Models.Enrollment.Course
                    {
                        Name = "CHATS",
                        Code = "CHATS",
                        CourseTypeId = coursetype.Id,
                    };

                    await _context.Courses.AddAsync(course);
                }

                if (courseterm == null)
                {
                    courseterm = new CourseTerm
                    {
                        CourseId = course.Id,
                        TermId = term.Id
                    };

                    await _context.CourseTerms.AddAsync(courseterm);
                }

                if (section == null)
                {

                    section = new Section
                    {
                        Code = "CHATS",
                        CourseTermId = courseterm.Id,
                    };

                    await _context.Sections.AddAsync(section);
                    await _context.SaveChangesAsync();
                }

                var UserId = User.Id;

                var chat = await _context.Chats.FirstOrDefaultAsync(x => (x.EmisorId == User.Id && x.ReceptorId == ct) || (x.ReceptorId == User.Id && x.EmisorId == ct));

                if (chat != null)
                {
                    return Ok(new
                    {
                        chat.Id,
                        UserId = chat.EmisorId == User.Id ? chat.ReceptorId : chat.EmisorId,
                        Nombre = $"{receptor.FullName}",
                        State = receptor.IsActive,
                        //Role = receptor.Role
                    });
                }


                chat = new Chat
                {
                    EmisorId = UserId,
                    ReceptorId = ct,
                    SectionId = section.Id
                };

                await _context.Chats.AddAsync(chat);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    chat.Id,
                    UserId = chat.EmisorId == User.Id ? chat.ReceptorId : chat.EmisorId,
                    Nombre = $"{receptor.FullName}",
                    State = receptor.IsActive,
                    //Role = receptor.Role
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("create")]
        public async Task<IActionResult> NewChat(string ct)
        {
            try
            {
                var receptor = await _context.Users.FirstOrDefaultAsync(x => x.Id == ct);
                var User = await GetCurrentUserAsync();
                var coursetype = await _context.CourseTypes.FirstOrDefaultAsync();
                var course = await _context.Courses.FirstOrDefaultAsync(x => x.Code == "CHATS");
                var courseterm = await _context.CourseTerms.FirstOrDefaultAsync(x => x.Course.Code == "CHATS");
                var section = await _context.Sections.FirstOrDefaultAsync(x => x.Code == "CHATS");
                var term = await _context.Terms.FirstOrDefaultAsync(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE);

                if (course == null)
                {
                    course = new ENTITIES.Models.Enrollment.Course
                    {
                        Name = "CHATS",
                        Code = "CHATS",
                        CourseTypeId = coursetype.Id,
                    };

                    await _context.Courses.AddAsync(course);
                }

                if (courseterm == null)
                {
                    courseterm = new CourseTerm
                    {
                        CourseId = course.Id,
                        TermId = term.Id
                    };

                    await _context.CourseTerms.AddAsync(courseterm);
                }

                if (section == null)
                {

                    section = new Section
                    {
                        Code = "CHATS",
                        CourseTermId = courseterm.Id,
                    };

                    await _context.Sections.AddAsync(section);
                    await _context.SaveChangesAsync();
                }

                var UserId = User.Id;

                var chat = await _context.Chats.FirstOrDefaultAsync(x => (x.EmisorId == User.Id && x.ReceptorId == ct) || (x.ReceptorId == User.Id && x.EmisorId == ct));

                if (chat != null)
                {
                    return Ok(new
                    {
                        chat.Id,
                        UserId = chat.EmisorId == User.Id ? chat.ReceptorId : chat.EmisorId,
                        Nombre = $"{receptor.FullName}",
                        State = receptor.IsActive,
                        //Role = receptor.Role
                    });
                }

                chat = new Chat
                {
                    EmisorId = UserId,
                    ReceptorId = ct,
                    SectionId = section.Id
                };

                await _context.Chats.AddAsync(chat);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    chat.Id,
                    UserId = chat.EmisorId == User.Id ? chat.ReceptorId : chat.EmisorId,
                    Nombre = $"{receptor.FullName}",
                    State = receptor.IsActive,
                    //receptor.Role
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetRecentMessages(Guid ch)
        {
            try
            {
                var User = await GetCurrentUserAsync();
                var UserId = User.Id;
                var Chat = await _context.Chats.FirstOrDefaultAsync(x => x.Id == ch);

                if (Chat == null)
                {
                    return Ok(null);
                }

                var result = _context.Messages.Where(x => x.ChatId == Chat.Id).OrderByDescending(x => x.Fecha).ThenByDescending(x => x.Id).Take(20).Select(x => new
                {
                    x.Id,
                    x.Contenido,
                    Nombre = $"{x.User.FullName}",
                    Date = x.Fecha.ToDefaultTimeZone(),
                    Time = $"{x.Fecha.ToDefaultTimeZone().Day} {_sharedLocalizer["of"]} {x.Fecha.ToDefaultTimeZone().ToString("MMMM")} {_sharedLocalizer["Del"]} {x.Fecha.ToDefaultTimeZone().Year} {x.Fecha.ToDefaultTimeZone().ToString("hh:mm tt", CultureInfo.InvariantCulture)}",
                    x.UserId,
                    Foto = x.User.Picture ?? null
                }).OrderBy(x => x.Id).ThenBy(x => x.Date);

                if (result.Count() < 20)
                {
                    return Ok(new { messages = result, catnRmng = false });
                }
                return Ok(new { messages = result, catnRmng = true });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("past/list")]
        public async Task<IActionResult> GetOlderMessages(Guid ch, int cant = 0)
        {
            try
            {
                var User = await GetCurrentUserAsync();
                var UserId = User.Id;
                var Chat = await _context.Chats.FirstOrDefaultAsync(x => x.Id == ch);

                if (Chat != null)
                {
                    var result = _context.Messages.Where(x => x.ChatId == Chat.Id).OrderByDescending(x => x.Id).ThenByDescending(x => x.Fecha).Skip(cant).Take(20).Select(x => new
                    {
                        x.Id,
                        x.Contenido,
                        Nombre = $"{x.User.FullName}",
                        Date = x.Fecha.ToDefaultTimeZone(),
                        Time = x.Fecha.ToDefaultTimeZone().Day + " " + _sharedLocalizer["of"] + " " + x.Fecha.ToDefaultTimeZone().ToString("MMMM") + " " + _sharedLocalizer["Del"] + " " + x.Fecha.ToDefaultTimeZone().Year + " " + x.Fecha.ToDefaultTimeZone().ToString("hh:mm tt", CultureInfo.InvariantCulture),
                        x.UserId,
                        Foto = x.User.Picture ?? null
                    });

                    if (result.Count() < 20)
                    {
                        return Ok(new { messages = result, catnRmng = false });
                    }
                    return Ok(new { messages = result, catnRmng = true });
                }
                return Ok(null);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetLastestMessages(string q)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var Role = await _context.Roles.FirstOrDefaultAsync(x => x.Name == ConstantHelpers.ROLES.TEACHERS);
                var SRole = await _context.UserRoles.FirstOrDefaultAsync(x => x.RoleId == Role.Id && x.UserId == user.Id);

                var query = _context.Chats.AsQueryable().AsNoTracking();

                if (!string.IsNullOrEmpty(q))
                {
                    foreach (string f in q.Split(new String[] { " " }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        query = query.Where(x => x.Receptor.Name.Contains(f) || x.Receptor.PaternalSurname.Contains(f) || x.Receptor.MaternalSurname.Contains(f));
                    }
                }

                var messages = query.Include(h => h.Receptor)
                                    .Include(h => h.Emisor)
                                    .Where(y => y.EmisorId == user.Id || y.ReceptorId == user.Id)
                                    .Select(x => new
                                    {
                                        x.Id,
                                        UserId = x.EmisorId == user.Id ? x.ReceptorId : x.EmisorId,
                                        Nombre = x.EmisorId == user.Id ? $"{x.Receptor.PaternalSurname} {x.Receptor.MaternalSurname} {x.Receptor.Name}" : $"{x.Emisor.PaternalSurname} {x.Emisor.MaternalSurname} {x.Emisor.Name}",
                                        State = x.EmisorId == user.Id ? x.Receptor.IsActive : x.Emisor.IsActive,
                                        //Role = x.EmisorId == user.Id ? x.Receptor.Role : x.Emisor.Role,
                                    });

                return Ok(messages);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("students/get")]
        public async Task<IActionResult> GetStudentSection(string q, int c = 0)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var userId = user.Id;

                var query = _context.StudentSections.AsQueryable().Include(x => x.Student.User).Where(x => x.Student.User.Id != user.Id && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN);

                if (!string.IsNullOrEmpty(q))
                {
                    foreach (var f in q.Split(new string[] { " " }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        query = query.Where(x => x.Student.User.UserName.Contains(f) || x.Student.User.UserName.StartsWith(f) ||
                                                 x.Student.User.Name.Contains(f) || x.Student.User.Name.StartsWith(f) ||
                                                 x.Student.User.PaternalSurname.Contains(f) || x.Student.User.PaternalSurname.StartsWith(f) ||
                                                 x.Student.User.MaternalSurname.Contains(f) || x.Student.User.MaternalSurname.StartsWith(f));
                    }
                }


                var result = query.Select(x => new
                {
                    UserId = x.StudentId,
                    Nombre = x.Student.User.FullName,
                    State = x.Student.User.IsActive,
                })
                .Distinct()
                .Skip(c).Take(20);

                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("teachers/get")]
        public async Task<IActionResult> GetTeacherSection(string q, int c = 0)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var userId = user.Id;

                var query = _context.TeacherSections.AsQueryable().Include(x => x.Teacher).Where(x => x.TeacherId != user.Id);

                if (!string.IsNullOrEmpty(q))
                {
                    foreach (var f in q.Split(new String[] { " " }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        query = query.Where(x => (x.Teacher.User.UserName.Contains(f) || x.Teacher.User.UserName.StartsWith(f)) ||
                                                 (x.Teacher.User.FullName.Contains(f) || x.Teacher.User.FullName.StartsWith(f)) ||
                                                 (x.Teacher.User.PaternalSurname.Contains(f) || x.Teacher.User.PaternalSurname.StartsWith(f)) ||
                                                 (x.Teacher.User.MaternalSurname.Contains(f) || x.Teacher.User.MaternalSurname.StartsWith(f)));
                    }
                }

                var result = query.Select(x => new
                {
                    UserId = x.TeacherId,
                    Nombre = x.Teacher.User.FullName,
                    State = x.Teacher.User.IsActive
                })
                .Distinct()
                .Skip(c).Take(20);

                return Ok(result);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("post")]
        public async Task<IActionResult> SendMessage([FromBody] ViewModels.Message.MessageViewModel message)
        {
            try
            {
                var section = await _context.Sections.FirstOrDefaultAsync(x => x.Code == "CHATS");
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == message.EmisorId);
                var now = DateTime.UtcNow.ToDefaultTimeZone();

                if (user == null) { return BadRequest(); }

                var chat = await _context.Chats.Include(x => x.Section.CourseTerm.Course).FirstOrDefaultAsync(x => x.SectionId == section.Id && ((x.ReceptorId == message.ReceptorId && x.EmisorId == message.EmisorId) || (x.EmisorId == message.ReceptorId && x.ReceptorId == message.EmisorId)));

                if (chat == null || chat.Id != message.ChatId)
                {
                    return BadRequest();
                }

                await _laurassiaHubContext.Clients
                                          .User(message.ReceptorId)
                                          .SendAsync("NewMessage", message.EmisorId, message.Message, now, $"{user.Name} {user.PaternalSurname}",
                                                                            user.Picture ?? Url.Content("~/images/layout/icons/profile/default-profile.svg"), chat.Id,
                                                                            now.ToString("hh:mm tt", CultureInfo.InvariantCulture),
                                                                            $"{now.Day} {_sharedLocalizer["of"]} {now.ToString("MMMM")} {_sharedLocalizer["Del"]} {now.Year} {now.ToString("hh:mm tt", CultureInfo.InvariantCulture)}",
                                                                            Url.GenerateLink(nameof(Index), "Chat", Request.Scheme, new { s = chat.SectionId, ch = user.Id }),
                                                                            $"{_sharedLocalizer["In"]} <strong>{chat.Section.CourseTerm.Course.Name} {chat.Section.Code}</strong>");
                await _laurassiaHubContext.Clients
                                    .User(user.Id)
                                    .SendAsync("SuccessSend", message.EmisorId, message.Message, now, $"{user.Name} {user.PaternalSurname}",
                                                                            user.Picture ?? Url.Content("~/images/layout/icons/profile/default-profile.svg"), chat.Id, now.ToString("hh:mm tt", CultureInfo.InvariantCulture),
                                                                            $"{now.Day} {_sharedLocalizer["of"]} {now.ToString("MMMM")} {_sharedLocalizer["Del"]} {now.Year} {now.ToString("hh:mm tt", CultureInfo.InvariantCulture)}");

                var mensaje = new Message { UserId = message.EmisorId, Contenido = message.Message, Nombre = $"{user.Name} {user.PaternalSurname} {user.MaternalSurname}", Fecha = now, ChatId = message.ChatId };

                await _context.Messages.AddAsync(mensaje);
                await _context.SaveChangesAsync().ConfigureAwait(false);

                return Ok();
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(ex.Message);
            }
        }
    }
}
