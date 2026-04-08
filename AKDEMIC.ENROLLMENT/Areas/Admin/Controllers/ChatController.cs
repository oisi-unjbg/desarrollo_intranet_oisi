using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.ChatViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Hubs;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Laurassia.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + ConstantHelpers.ROLES.ACADEMIC_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/chat")]
    public class ChatController : BaseController
    {
        private readonly IChatService _chatService;
        private readonly IMessageService _messageService;
        private readonly ISectionService _sectionService;
        private readonly ISelect2Service _select2Service;
        private readonly IHubContext<AkdemicHub> _hubContext;
        private readonly AkdemicContext _context;
        public ChatController(
            IUserService userService,
            IChatService chatService,
            IMessageService messageService,
            ISectionService sectionService,
            ISelect2Service select2Service,
            IHubContext<AkdemicHub> hubContext,
            UserManager<ApplicationUser> _userManager,
            AkdemicContext context
        ) : base(_userManager, userService)
        {
            _select2Service = select2Service;
            _chatService = chatService;
            _messageService = messageService;
            _sectionService = sectionService;
            _hubContext = hubContext;
            _context = context;
        }
        /// <summary>
        /// Retorna la vista inicial de chats
        /// </summary>
        /// <returns>Index del controlador</returns>
        [HttpGet]
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de usuarios que participaron en un chat
        /// </summary>
        /// <param name="search">Término para filtrar los nombres de usuarios</param>
        /// <returns>Lista de usuarios</returns>
        [HttpGet("getConnectedUsers")]
        public async Task<IActionResult> GetUsers(string search)
        {
            var userId = _userManager.GetUserId(User);

            var chats = _context.SupportMessages.AsNoTracking()
                .Include(x => x.SupportChat.Emisor)
                .Include(x => x.SupportChat.Receptor)
                .Where(x => x.Description != null)
                .Where(x => x.Fecha.Day == DateTime.UtcNow.Day)
                .Where(x => x.SupportChat.EmisorId == userId || x.SupportChat.ReceptorId == userId);

            var messages = await _context.SupportMessages
                .AsNoTracking()
                .Where(x => x.Description != null && x.Fecha.Day == DateTime.UtcNow.Day).Select(x => new
                {
                    x.Fecha,
                    x.Description,
                    admin = x.SupportChat.EmisorId == userId ? true : false,
                    userId = x.SupportChat.EmisorId == userId ? x.SupportChat.ReceptorId : x.SupportChat.EmisorId
                })
                .OrderByDescending(x => x.Fecha)
            .ToListAsync();

            if (!string.IsNullOrEmpty(search))
            {
                chats = chats.Where(x => x.SupportChat.Emisor.FullName.Contains(search) ||
                                         x.SupportChat.Receptor.FullName.Contains(search) ||
                                         x.SupportChat.Emisor.UserName.Contains(search) ||
                                         x.SupportChat.Receptor.UserName.Contains(search));
            }

            var chat2 = await chats.OrderByDescending(x => x.Fecha).ToListAsync();

            var applicationUsers = new List<ApplicationUser>();

            foreach (var chat in chat2)
            {
                if (chat.SupportChat.EmisorId == userId)
                {
                    applicationUsers.Add(chat.SupportChat.Receptor);
                }

                if (chat.SupportChat.ReceptorId == userId)
                {
                    applicationUsers.Add(chat.SupportChat.Emisor);
                }
            }
            applicationUsers = applicationUsers.Where(x => x.Id != userId).ToList();

            var _result = applicationUsers.Distinct()
                .Select(x => new
                {
                    id = x.Id,
                    Count = 1,
                    dni = x.Dni,
                    IsConnected = x.IsActive,
                    User = x.UserName + ": " + x.FullName,
                    last = messages.Where(y => y.userId == x.Id).FirstOrDefault(),
                    date = messages.Where(y => y.userId == x.Id).Select(y => y.Fecha).FirstOrDefault()
                })
                .ToList();

            var result = _result.Select(x => new
            {
                x.id,
                x.dni,
                x.User,
                x.Count,
                x.IsConnected,
                admin = x.last == null ? false : x.last.admin,
                lastMsg = x.last == null ? "" : x.last.Description,
                date = x.last == null ? DateTime.Now : x.last.Fecha
            }).ToList();

            var model = new ChatViewModel()
            {
                ActualUserId = userId,
                ConnectedUsers = result
            };
            return Ok(model);
        }
        /// <summary>
        /// Método para el envío de un nuevo mensaje
        /// </summary>
        /// <param name="model">Parámetros del mensaje</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("send")]
        public async Task<IActionResult> SendMessage(SendingMessage model)
        {
            //Si ya existe un chat, agregar el mensaje a ese chat
            //Si no , crear el chat con el nuevo mensaje
            string userId = _userManager.GetUserId(User);
            //var admin = await _userService.GetByUserName(ConstantHelpers.ROLES.SUPERADMIN);

            var query = _context.SupportChats.AsQueryable();

            if (userId != null)
            {
                query = query.Where(x => x.EmisorId == userId);
            }

            if (model.RecivingId != null)
            {
                query = query.Where(x => x.ReceptorId == model.RecivingId);
            }

            var oldChat = await query.FirstOrDefaultAsync();

            var message = new SupportMessage
            {
                Description = model.message,
                Fecha = DateTime.UtcNow,
                UserId = userId,
            };

            if (oldChat != null) //Existe el chat, agregamos solo el mensaje
            {
                message.SupportChatId = oldChat.Id;
                await _context.SupportMessages.AddAsync(message);
                await _context.SaveChangesAsync();
                return Ok();
            }
            else //No existe el chat, creamos el chat y agregamos el mensaje
            {
                var chat = new SupportChat
                {
                    EmisorId = userId,
                    ReceptorId = model.RecivingId,
                    Mensaje = new List<SupportMessage>(),
                };
                chat.Mensaje.Add(message);
                await _context.SupportChats.AddAsync(chat);
                await _context.SaveChangesAsync();
                return Ok();
            }
        }
        /// <summary>
        /// Retorna la lista de estudiantes
        /// </summary>
        /// <param name="searchValue">Término a filtrar en los nombres</param>
        /// <returns>Lista de estudiantes</returns>
        [HttpGet("alumnos/get")]
        public async Task<IActionResult> GetUsersSelect2(string searchValue)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var users = await _userService.GetUsersByRoleNameSelect2(requestParameters, ConstantHelpers.ROLES.STUDENTS, searchValue);
            return Ok(users);
        }
        /// <summary>
        /// Obtiene la información del usuario indicado
        /// </summary>
        /// <param name="id">Id del usuario</param>
        /// <returns>Información del usuario</returns>
        [HttpGet("getUser/{id}")]
        public async Task<IActionResult> GetUser(string id)
        {
            var user = await _userService.Get(id);
            var userId = _userManager.GetUserId(User);

            var resultuser = new ConnectedUsersViewModels
            {
                Id = user.Id,
                Dni = user.Dni,
                User = user.FullName,
                Username = user.UserName,
                IsConnected = UserHandler.ConnectedIds.Any(y => y == user.Id && user.Id != userId),
                //userImg = (user.Picture == null) ? "../images/demo/user.png" : "/imagenes/" + user.Picture
            };

            return Ok(resultuser);
        }
        /// <summary>
        /// Retorna la lista de mensajes específicos de un chat con un usuario
        /// </summary>
        /// <param name="id">Id del usuario receptor</param>
        /// <returns>Lista de mensajes</returns>
        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetMessages(string id)
        {
            var userId = _userManager.GetUserId(User);

            //Para obtener los mensajes enviados o recibidos , solo deberiamos cambiar el orden del receptor o emisor
            var sendedChats = await _context.SupportChats
                   .Include(x => x.Mensaje)
                   .FirstOrDefaultAsync(x => x.ReceptorId == id && x.EmisorId == userId);
            var sendedModel = new List<ObtainMessagesViewModel>();

            if (sendedChats != null)
            {
                sendedModel = sendedChats.Mensaje
                    .Where(x => x.Description != null)
                    .OrderByDescending(x => x.Fecha)
                    .Select(y => new ObtainMessagesViewModel
                    {
                        MessageDate = y.Fecha,
                        isSend = true,
                        message = y.Description
                    }).Take(10).ToList();
            }

            var recievedChats = await _context.SupportChats
                 .Include(x => x.Mensaje)
                 .FirstOrDefaultAsync(x => x.ReceptorId == userId && x.EmisorId == id);

            var recievedModel = new List<ObtainMessagesViewModel>();
            if (recievedChats != null)
            {
                recievedModel = recievedChats.Mensaje
                    .Where(x => x.Description != null)
                    .OrderByDescending(x => x.Fecha)
                    .Select(y => new ObtainMessagesViewModel
                    {
                        MessageDate = y.Fecha,
                        isSend = false,
                        message = y.Description
                    }).Take(10).ToList();
            }

            var allMessages = new List<ObtainMessagesViewModel>();

            if (sendedModel != null && recievedModel != null)
            {
                allMessages = sendedModel.Union(recievedModel).OrderBy(x => x.MessageDate).ToList();
            }
            else
            {
                if (sendedModel == null && recievedModel == null)
                {
                    allMessages = null;
                }
                else if (sendedModel == null)
                {
                    allMessages = (recievedModel).OrderBy(x => x.MessageDate).ToList();
                }
                else if (recievedModel == null)
                {
                    allMessages = (sendedModel).OrderBy(x => x.MessageDate).ToList();
                }
            }

            return Ok(allMessages);
        }
    }
}
