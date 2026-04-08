// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.LAURASSIA.Helpers;
using AKDEMIC.LAURASSIA.Hubs;
using AKDEMIC.LAURASSIA.ViewModels.Chat;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AKDEMIC.LAURASSIA.Controllers.Web.Course
{
    //[EnableCors("CorsPolicy")]
    [Authorize]
    [Route("web/chat")]
    public class ChatController : BaseController
    {
        private readonly IHubContext<LaurassiaHub> _laurassiaHubContext;

        public ChatController(AkdemicContext context,
            IActionContextAccessor accessor,
                              UserManager<ApplicationUser> userManager,
                              IStringLocalizer<SharedResource> sharedLocalizer,
                              IHubContext<LaurassiaHub> laurassiaHubContext,
            IWebHostEnvironment hostingEnvironment) : base(accessor, hostingEnvironment, context, sharedLocalizer, userManager)
        {
            _laurassiaHubContext = laurassiaHubContext;
        }

        public async Task<IActionResult> Index(Guid s)
        {
            var user = await GetCurrentUserAsync();

            if (await IsNotInSectionAsync(user.Id, s))
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            if (User.IsInRole(ConstantHelpers.ROLE_TEACHER) || User.IsInRole(ConstantHelpers.ROLE_STUDENT))
            {
                if (await IsNotInSectionAsync(user.Id, s))
                {
                    return RedirectToAction(nameof(HomeController.Index), "Home");
                }
                return View(user);
            }
            else
            {
                return RedirectToAction("Index", "Course");
            }
        }

        //~~~~~~~~~~~~~~~~~~~~ in-house services

        [HttpGet("get")]
        public async Task<IActionResult> GetChat(string ct, Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var userId = user.Id;
                var chat = await _context.Chats.Where(x => x.SectionId == s && ((x.ReceptorId == ct && x.EmisorId == userId) || (x.EmisorId == ct && x.ReceptorId == userId))).FirstOrDefaultAsync();

                if (chat == null)
                {
                    chat = new Chat
                    {
                        EmisorId = userId,
                        ReceptorId = ct,
                        SectionId = s
                    };

                    await _context.Chats.AddAsync(chat);
                    await _context.SaveChangesAsync();
                }

                return Ok(new
                {
                    ChatId = chat.Id,
                    EmisorId = userId,
                    ReceptorId = chat.EmisorId == userId ? chat.ReceptorId : chat.EmisorId,
                    chat.SectionId
                });
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("create")]
        public async Task<IActionResult> NewChat(string ct, Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var userId = user.Id;
                var chat = new Chat
                {
                    EmisorId = userId,
                    ReceptorId = ct,
                    SectionId = s
                };

                await _context.Chats.AddAsync(chat);
                await _context.SaveChangesAsync();

                return Ok(chat);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("message/list")]
        public async Task<IActionResult> GetRecentMessages(Guid ch)
        {
            try
            {
                var User = await GetCurrentUserAsync();
                var UserId = User.Id;
                var Chat = await _context.Chats.FirstOrDefaultAsync(x => x.Id == ch);

                if (Chat == null)
                {
                    return Ok();
                }

                var data = await _context.Messages.Include(x => x.User).Where(x => x.ChatId == Chat.Id).Take(ConstantHelpers.DEFAULT_MESSAGEPAGE_SIZE).ToListAsync();

                var result = data.Select(x => new
                {
                    MensajeId = x.Id,
                    x.Contenido,
                    Nombre = $"{x.User.Name} {x.User.PaternalSurname}",
                    Date = x.Fecha.ToDefaultTimeZone(),
                    Time = $"{x.Fecha.ToDefaultTimeZone().Day} {_sharedLocalizer["of"]} {x.Fecha.ToDefaultTimeZone():MMMM} {_sharedLocalizer["Del"]} {x.Fecha.ToDefaultTimeZone().Year} {x.Fecha.ToDefaultTimeZone().ToString("hh:mm tt", CultureInfo.InvariantCulture)}",
                    x.UserId,
                    Foto = x.User.Picture == null ? Url.Content("~/images/layout/icons/profile/default-profile.svg") : $"../archivos/{x.User.Picture}"
                }).OrderBy(x => x.Date).ToList();

                if (result.Count() < ConstantHelpers.DEFAULT_MESSAGEPAGE_SIZE)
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

        [HttpGet("message/past/list")]
        public async Task<IActionResult> GetOlderMessages(Guid ch, int cant = 0)
        {
            try
            {
                //var User = await GetCurrentUserAsync();
                //var UserId = User.Id;
                var Chat = await _context.Chats.FirstOrDefaultAsync(x => x.Id == ch);

                if (Chat != null)
                {
                    var _result = await _context.Messages.Where(x => x.ChatId == Chat.Id).OrderByDescending(x => x.Fecha).Skip(cant).Take(ConstantHelpers.DEFAULT_MESSAGEPAGE_SIZE).Select(x => new
                    {
                        MensajeId = x.Id,
                        x.Contenido,
                        Nombre = $"{x.User.Name} {x.User.PaternalSurname}",
                        Date = x.Fecha.ToDefaultTimeZone(),
                        //Time = x.Fecha.Day + " " + _sharedLocalizer["of"] + " " + x.Fecha.ToString("MMMM") + " " + _sharedLocalizer["Del"] + " " + x.Fecha.Year + " " + x.Fecha.ToString("hh:mm tt", CultureInfo.InvariantCulture),
                        x.UserId,
                        Foto = x.User.Picture == null ? Url.Content("~/images/layout/icons/profile/default-profile.svg") : $"../archivos/{x.User.Picture}"
                    }).ToListAsync();

                    var result = _result.Select(x => new
                    {
                        x.MensajeId,
                        x.Contenido,
                        x.Nombre,
                        Date = x.Date.ToDefaultTimeZone(),
                        Time = x.Date.ToDefaultTimeZone().Day + " " + _sharedLocalizer["of"] + " " + x.Date.ToDefaultTimeZone().ToString("MMMM") + " " + _sharedLocalizer["Del"] + " " + x.Date.ToDefaultTimeZone().Year + " " + x.Date.ToDefaultTimeZone().ToString("hh:mm tt", CultureInfo.InvariantCulture),
                        x.UserId,
                        x.Foto
                    }).ToList();

                    if (result.Count() < ConstantHelpers.DEFAULT_MESSAGEPAGE_SIZE)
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

        [HttpPost("message/post")]
        public async Task<IActionResult> SendMessage(MessageViewModel viewModel)
        {
            try
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == viewModel.EmisorId);
                var now = DateTime.UtcNow.ToDefaultTimeZone();

                if (user == null) { return BadRequest(); }

                var chat = await _context.Chats.Include(x => x.Section.CourseTerm.Course).FirstOrDefaultAsync(x => x.SectionId == viewModel.SectionId && ((x.ReceptorId == viewModel.ReceptorId && x.EmisorId == viewModel.EmisorId) || (x.EmisorId == viewModel.ReceptorId && x.ReceptorId == viewModel.EmisorId)));

                if (chat == null || chat.Id != viewModel.ChatId)
                {
                    return BadRequest();
                }

                await _laurassiaHubContext.Clients
                                    .User(viewModel.ReceptorId).SendAsync("NewMessage", viewModel.EmisorId, viewModel.Message, now, $"{user.Name} {user.PaternalSurname}",
                                                                            user.Picture == null ? Url.Content("~/images/layout/icons/profile/default-profile.svg") : $"../archivos/{user.Picture}", chat.Id,
                                                                            now.ToString("hh:mm tt", CultureInfo.InvariantCulture),
                                                                            $"{now.Day} {_sharedLocalizer["of"]} {now.ToString("MMMM")} {_sharedLocalizer["Del"]} {now.Year} {now.ToString("hh:mm tt", CultureInfo.InvariantCulture)}",
                                                                            Url.GenerateLink(nameof(Index), "Chat", Request.Scheme, new { s = chat.SectionId, ch = user.Id }),
                                                                            $"{_sharedLocalizer["In"]} <strong>{chat.Section.CourseTerm.Course.Name} {chat.Section.Code}</strong>");
                await _laurassiaHubContext.Clients
                                     .User(user.Id).SendAsync("SuccessSend", viewModel.EmisorId, viewModel.Message, now, $"{user.Name} {user.PaternalSurname}",
                                                                            user.Picture == null ? Url.Content("~/images/layout/icons/profile/default-profile.svg") : $"../archivos/{user.Picture}", chat.Id, now.ToString("hh:mm tt", CultureInfo.InvariantCulture),
                                                                            $"{now.Day} {_sharedLocalizer["of"]} {now.ToString("MMMM")} {_sharedLocalizer["Del"]} {now.Year} {now.ToString("hh:mm tt", CultureInfo.InvariantCulture)}");

                var mensaje = new Message { UserId = viewModel.EmisorId, Contenido = viewModel.Message, Nombre = user.Name + " " + user.PaternalSurname + " " + user.MaternalSurname, Fecha = now, ChatId = viewModel.ChatId };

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

        [HttpGet("section/students")]
        public async Task<IActionResult> GetStudentSection(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var userId = user.Id;

                if (_context.StudentSections.Include(x => x.Student.User).FirstOrDefault(x => x.SectionId == s && x.Student.UserId == user.Id && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN) == null &&
                    _context.TeacherSections.Include(x => x.Teacher.User).FirstOrDefault(x => x.SectionId == s && x.Teacher.UserId == user.Id) == null)
                {
                    return BadRequest();
                }

                var _students = await _context.StudentSections.Include(x => x.Student.User).Where(x => x.SectionId == s && x.Student.UserId != user.Id && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN).ToListAsync();
                var messages = await _context.Messages.AsNoTracking().Include(h => h.Chat).Where(y => y.Chat.SectionId == s).ToListAsync();
                var chats = await _context.Chats.AsNoTracking().Where(x => x.SectionId == s).ToListAsync();

                var students = _students.Select(x => new
                {
                    x.Student.UserId,
                    Nombre = $"{x.Student.User.FullName}",
                    ChatId = chats.FirstOrDefault(z => ((z.EmisorId == userId && z.ReceptorId == x.Student.UserId) || (z.ReceptorId == userId && z.EmisorId == x.Student.UserId)))?.Id ?? Guid.Empty,
                    State = x.Student.User.IsActive,
                    LMessage = messages.Where(y => ((y.Chat.EmisorId == userId && y.Chat.ReceptorId == x.Student.UserId)
                                            || (y.Chat.ReceptorId == userId && y.Chat.EmisorId == x.Student.UserId)))
                                                                   .Select(z => new
                                                                   {
                                                                       MensajeId = z.Id,
                                                                       Fecha = z.Fecha.ToDefaultTimeZone(),
                                                                       LastMessage = z.Contenido,
                                                                       DateLastMsg = z.Fecha.ToDefaultTimeZone(),
                                                                       TimeLastMsg = z.Fecha.ToDefaultTimeZone().ToString("hh:mm tt", CultureInfo.InvariantCulture) ?? ""
                                                                   }).OrderByDescending(y => y.Fecha).ThenByDescending(y => y.MensajeId)?.FirstOrDefault() ?? new { MensajeId = Guid.NewGuid(), Fecha = new DateTime(1, 1, 1), LastMessage = _sharedLocalizer["SendMessageLabel"].Value, DateLastMsg = new DateTime(1, 1, 1), TimeLastMsg = "" }
                });

                return Ok(students);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("section/teachers")]
        public async Task<IActionResult> GetTeacherSection(Guid s)
        {
            try
            {
                var user = await GetCurrentUserAsync();
                var userId = user.Id;

                if (_context.StudentSections.Include(x => x.Student.User).FirstOrDefault(x => x.SectionId == s && x.Student.UserId == user.Id && x.Status != CORE.Helpers.ConstantHelpers.STUDENT_SECTION_STATES.WITHDRAWN) == null &&
                    _context.TeacherSections.Include(x => x.Teacher.User).FirstOrDefault(x => x.SectionId == s && x.Teacher.UserId == user.Id) == null)
                {
                    return BadRequest();
                }

                var _teachers = await _context.TeacherSections.Include(x => x.Teacher.User).Where(x => x.SectionId == s && x.TeacherId != user.Id).ToListAsync();
                var messages = await _context.Messages.AsNoTracking().Include(h => h.Chat).Where(y => y.Chat.SectionId == s).ToListAsync();
                var chats = await _context.Chats.AsNoTracking().Where(x => x.SectionId == s).ToListAsync();

                var teachers = _teachers.Select(x => new
                {
                    x.Teacher.UserId,
                    Nombre = $"{x.Teacher.User.FullName}",
                    ChatId = chats.FirstOrDefault(z => ((z.EmisorId == user.Id && z.ReceptorId == x.Teacher.User.Id) || (z.ReceptorId == user.Id && z.EmisorId == x.Teacher.User.Id)))?.Id ?? Guid.Empty,
                    State = x.Teacher.User.IsActive,
                    LMessage = messages.Where(y => ((y.Chat.EmisorId == userId && y.Chat.ReceptorId == x.Teacher.User.Id) || (y.Chat.ReceptorId == userId && y.Chat.EmisorId == x.Teacher.User.Id)))
                                                                   .Select(z => new
                                                                   {
                                                                       MensajeId = z.Id,
                                                                       Fecha = z.Fecha.ToDefaultTimeZone(),
                                                                       LastMessage = z.Contenido,
                                                                       DateLastMsg = z.Fecha.ToDefaultTimeZone(),
                                                                       TimeLastMsg = z.Fecha.ToDefaultTimeZone().ToString("hh:mm tt", CultureInfo.InvariantCulture) ?? ""
                                                                   }).OrderByDescending(y => y.Fecha).ThenByDescending(y => y.MensajeId)?.FirstOrDefault() ?? new { MensajeId = Guid.NewGuid(), Fecha = new DateTime(1, 1, 1), LastMessage = _sharedLocalizer["SendMessageLabel"].Value, DateLastMsg = new DateTime(1, 1, 1), TimeLastMsg = "" }
                });

                return Ok(teachers);
            }
            catch (Exception ex)
            {
                LogMessage(ex);
                return BadRequest(ex.Message);
            }
        }
    }
}
