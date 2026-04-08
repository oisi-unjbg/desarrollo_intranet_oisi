using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.ADMISSION.Models;
using AKDEMIC.ADMISSION.ViewModels.ChatViewModels;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Laurassia.Interfaces;
using AKDEMIC.WEBSERVICE.Services.Chat.Methods;
using AKDEMIC.WEBSERVICE.Services.Chat.Models.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.ADMISSION.Controllers
{
    [Authorize]
    [Route("chat")] 
    public class ChatController : Controller
    {

        private readonly AkdemicContext _context;
        private readonly IUserService _userService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;

        public ChatController(
       
            AkdemicContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<ApplicationRole> roleManager,
             IUserService userService
            )
        {  
            _context = context;
            _userManager=userManager;
            _roleManager=roleManager;
            _userService=userService;
        }
        public IActionResult Chat()
        {
            var model = new ChatUserModel { UserId = _userManager.GetUserId(User) };              
            return View(model);
        }
        [HttpGet("getUserConection")]
        public async Task<IActionResult> GetUserOnConnected()
        {

            //var connectedUser = await _userManager.GetUserAsync(User);
            //if (!UserHandler.ConnectedIds.Any(x => x == connectedUser.Id))
            //{
            //    UserHandler.ConnectedIds.Add(connectedUser.Id);
            //}
            //var resultuser = new ConnectedUsersViewModels
            //{
            //    Id = connectedUser.Id,
            //    User = connectedUser.FullName
            //};
            //foreach (var item in UserHandler.ConnectedIds)
            //{
            //    if (item != connectedUser.Id)
            //    {
            //        await _hubContext.Clients.Users(item).SendAsync("UserHasBeenConnected", resultuser);
            //    }

            //}

            return Ok();
        }

        [HttpPost("send")]
      
        public async Task<IActionResult> SendMessage(SendingMessage model)
        {
            ////Si ya existe un chat, agregar el mensaje a ese chat
            ////Si no , crear el chat con el nuevo mensaje
            var userId = _userManager.GetUserId(User);
            var user = await _userService.Get(userId);
            var roles = new List<string>() { ConstantHelpers.ROLES.CHAT_MANAGER };
            var admins = await _userService.GetUsersByRolesSelect2ClientSide(roles);
            var admin = (string)admins.FirstOrDefault().Id;

            var chat = ChatAPI.AddChat(new AddChatRequest
            {
                UserId = user.Id,
                FullName = String.IsNullOrEmpty(user.FullName) ? $"{user.PaternalSurname.ToUpper()} {user.MaternalSurname.ToUpper()} {user.Name.ToUpper()}" : user.FullName
            });
            var resultReponse  = ChatAPI.AddMessage(new AddMessageRequest
            {
                ChatId= chat.result.Id.Value,
                DateTime=DateTime.UtcNow,
                Text=model.message,
                UserId=userId,
                File = model.File,                
            });

            //return Ok(new ObtainPersonalizedReponseViewModel{
            //    UserId = userId ,
            //    FullName = String.IsNullOrEmpty(user.FullName) ? $"{user.PaternalSurname.ToUpper()} {user.MaternalSurname.ToUpper()} {user.Name.ToUpper()}" : user.FullName ,
            //    Text = resultReponse.result.text
            //});
            return Ok(new ObtainPersonalizedReponseViewModel
            {
                UserId = userId,
                FullName = String.IsNullOrEmpty(user.FullName) ? $"{user.PaternalSurname.ToUpper()} {user.MaternalSurname.ToUpper()} {user.Name.ToUpper()}" : user.FullName,
                Text = resultReponse.result.text
            });
        }
        //[HttpGet("get-messages")]
        //public IActionResult Messages()
        //{
        //    var userId = _userManager.GetUserId(User);
        //    var chats = ChatAPI.GetChats(userId);
        //    var messages = ChatAPI.GetMessages(chats.result.FirstOrDefault().id);
        //    return Ok(messages.result);
        //}
        [HttpGet("get")]
        public async Task<IActionResult> GetMessages()
        {
            var roles = new List<string>() { ConstantHelpers.ROLES.CHAT_MANAGER };
            var admins = await _userService.GetUsersByRolesSelect2ClientSide(roles);
            var admin = (string)admins.FirstOrDefault().Id;
            var userId = _userManager.GetUserId(User);

            //cambiar
            var chatSended = ChatAPI.GetChatsByUser(userId);
            var mssagesResult = chatSended.result.Count() > 0 ? ChatAPI.GetMessages(chatSended.result.FirstOrDefault().id) : null;
            //Para teneder los enviados o recibidos , solo deberiamos cambiar el orden del receptor o emisor

            var messagesModel = new List<ObtainMessagesViewModel>();

            if (mssagesResult?.result != null)
            {
                messagesModel = mssagesResult.result
                    .Where(x => x.text!=null)               
                    .Select(y => new ObtainMessagesViewModel
                    {
                        MessageDate = y.datetime,
                        isSend = y.userId == userId,
                        message = y.text,
                        fileName = y.fileName,
                        isImage = y.isImage
                    }).ToList();
            }

            return Ok(messagesModel);
        }
    }
}