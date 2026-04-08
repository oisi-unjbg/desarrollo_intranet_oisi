using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Laurassia;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.ChatViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.JOBEXCHANGE.Hubs;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Laurassia.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    [Route("admin/chat")]
    public class ChatController : BaseController
    {
        private readonly IChatService _chatService;
        private readonly IEmailSender _emailSender;
        private readonly IMessageService _messageService;
        private readonly ISectionService _sectionService;
        private readonly ISelect2Service _select2Service;
        private readonly IHubContext<AkdemicHub> _hubContext;

        public ChatController(
            IUserService userService,
            IChatService chatService,
            IMessageService messageService,
            IEmailSender emailSender,
            ISectionService sectionService,
            ISelect2Service select2Service,
            IHubContext<AkdemicHub> hubContext,
            UserManager<ApplicationUser> _userManager
        ) : base(_userManager, userService)
        {
            _select2Service = select2Service;
            _chatService = chatService;
            _messageService = messageService;
            _sectionService = sectionService;
            _emailSender = emailSender;
            _hubContext = hubContext;
        }

        /// <summary>
        /// Obtiene una vista inicial del chat
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene los usuarios conectados al chat
        /// </summary>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpGet("getConnectedUsers")]
        public async Task<IActionResult> GetUsers(string search)
        {
            var userId = _userManager.GetUserId(User);
            var result = await _chatService.ChatList(userId, UserHandler.ConnectedIds,search);

            ChatViewModel cvm = new ChatViewModel()
            {
                ActualUserId = userId,
                ConnectedUsers = result
            };
            return Ok(cvm);
        }

        /// <summary>
        /// Envia el mensaje
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros del nuevo mensaje</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpPost("send")]
        public async Task<IActionResult> SendMessage(SendingMessage model)
        {
            //Si ya existe un chat, agregar el mensaje a ese chat
            //Si no , crear el chat con el nuevo mensaje
            var userId = _userManager.GetUserId(User);
            var oldChat = await _chatService.SingleOrDefaultByConditions(userId, model.RecivingId);

            var message = new Message
            {
                Contenido = model.message,
                Fecha = DateTime.Now,
                Nombre = false.ToString(),
                UserId = userId,
            };

            if (oldChat != null) //Existe el chat, agregamos solo el mensaje
            {
                message.ChatId = oldChat.Id;
                await _messageService.Insert(message);
                return Ok();
            }
            else //No existe el chat, creamos el chat y agregamos el mensaje
            {
                var firstSection = await _sectionService.First();
                var chat = new Chat
                {
                    EmisorId = userId,
                    ReceptorId = model.RecivingId,
                    Mensaje = new List<Message>(),
                    SectionId = firstSection.Id
                };
                chat.Mensaje.Add(message);
                await _chatService.Insert(chat);
                return Ok();
            }
        }
        /// <summary>
        /// Obtiene una lista de usuarios por filtros
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <param name="rolename">Nombre del rol</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("users/get")]
        public async Task<IActionResult> GetUsersSelect2(string searchValue, string rolename)
        {
            var requestParameters = _select2Service.GetRequestParameters();
            var users = await _userService.GetUsersByRoleNameSelect2(requestParameters, rolename, searchValue);
            return Ok(users);
        }
        /// <summary>
        /// Obtiene el usuario especificado
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpGet("getUser/{id}")]
        public async Task<IActionResult> GetUser(string id)
        {
            var user = await _userService.Get(id);
            var userId = _userManager.GetUserId(User);

            var resultuser = new ConnectedUsersViewModels
            {
                Id = user.Id,
                User = $"{user.UserName} : {user.FullName}",
                IsConnected = UserHandler.ConnectedIds.Any(y => y == user.Id && user.Id != userId),
                userImg = (user.Picture == null) ? "../images/demo/user.png" : "/imagenes/" + user.Picture
            };

            return Ok(resultuser);
        }

        [HttpPost("enviar-correo")]
        public async Task<IActionResult> SendEmail(string receptorId, string subject, string message)
        {
            var receptorUser = await _userService.Get(receptorId);

            if (receptorUser == null)
                return BadRequest("Sucedio un error");

            if (string.IsNullOrEmpty(subject))
                return BadRequest("Debe especificar un asunto");

            if (string.IsNullOrEmpty(message))
                return BadRequest("Debe especificar un mensaje");

            if (string.IsNullOrEmpty(receptorUser.Email))
                return BadRequest("Debe especificar un destinatario");

            if (message.Length > 500)
                return BadRequest("El mensaje supera los 500 caracteres");
            try
            {
                _emailSender.SendEmail(receptorUser.Email, subject, message, AKDEMIC.JOBEXCHANGE.Helpers.ConstantHelpers.Project.NAME);
                //Si ya existe un chat, agregar el mensaje a ese chat
                //Si no , crear el chat con el nuevo mensaje
                var userId = _userManager.GetUserId(User);
                var oldChat = await _chatService.SingleOrDefaultByConditions(userId, receptorUser.Id);

                var messageEntity = new Message
                {
                    Contenido = "Se ha enviado un nuevo correo, revise su bandeja de entrada",
                    Fecha = DateTime.Now,
                    Nombre = false.ToString(),
                    UserId = userId,
                };

                if (oldChat != null) //Existe el chat, agregamos solo el mensaje
                {
                    messageEntity.ChatId = oldChat.Id;
                    await _messageService.Insert(messageEntity);
                    return Ok();
                }
                else //No existe el chat, creamos el chat y agregamos el mensaje
                {
                    var firstSection = await _sectionService.First();
                    var chat = new Chat
                    {
                        EmisorId = userId,
                        ReceptorId = receptorUser.Id,
                        Mensaje = new List<Message>(),
                        SectionId = firstSection.Id
                    };
                    chat.Mensaje.Add(messageEntity);
                    await _chatService.Insert(chat);
                    return Ok();
                }
            }
            catch (Exception)
            {
                return BadRequest("no se pudo enviar el correo");
            }


        }

        /// <summary>
        /// Obtiene todos los mensajes del usuario especificado
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns>Retorna un Código de Estado HTTP 200 o Código de Estado HTTP 400</returns>
        [HttpGet("get/{id}")]
        public async Task<IActionResult> GetMessages(string id)
        {
            var userId = _userManager.GetUserId(User);

            //Para teneder los enviados o recibidos , solo deberiamos cambiar el orden del receptor o emisor
            var sendedChats = await _chatService.GetFromUsers(id, userId);

            var sendedModel = new List<ObtainMessagesViewModel>();

            if (sendedChats != null)
            {
                sendedModel = sendedChats.Mensaje
                    .Select(y => new ObtainMessagesViewModel
                    {
                        MessageDate = y.Fecha,
                        isSend = true,
                        message = y.Contenido
                    }).Take(10).ToList();
            }



            var recievedChats = await _chatService.GetFromUsers(userId, id);
            var recievedModel = new List<ObtainMessagesViewModel>();
            if (recievedChats != null)
            {
                recievedModel = recievedChats.Mensaje
                    .Select(y => new ObtainMessagesViewModel
                    {
                        MessageDate = y.Fecha,
                        isSend = false,
                        message = y.Contenido
                    }).Take(10).ToList();
            }

            List<ObtainMessagesViewModel> allMessages = new List<ObtainMessagesViewModel>();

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
