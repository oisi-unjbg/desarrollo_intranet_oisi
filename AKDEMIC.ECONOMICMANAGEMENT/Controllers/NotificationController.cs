using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ECONOMICMANAGEMENT.Hubs;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.CORE.Structs;
using AKDEMIC.CORE.Services;

namespace AKDEMIC.ECONOMICMANAGEMENT.Controllers
{
    [Authorize]
    [Route("notificaciones")]
    public class NotificationController : BaseController
    {
        private readonly ICommunicationService _communicationService;
        private readonly IUserNotificationService _userNotificationService;

        public NotificationController(
            UserManager<ApplicationUser> userManager,
            IHubContext<AkdemicHub> hubContext,
            ICommunicationService communicationService,
            IUserNotificationService userNotificationService
        ) : base(userManager, hubContext)
        {
            _communicationService = communicationService;
            _userNotificationService = userNotificationService;
        }
        /// <summary>
        /// Retoorna la lista de notificaciones recibidas por el usuario
        /// </summary>
        /// <returns>Retorna la lista de notificaciones del usuario</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetUserNotifications()
        {
            var user = await _userManager.GetUserAsync(User);
            var notificationRequestParameters = new CommunicationStructs.NotificationRequestParameters
            {
                UserId = user.Id,
                Page = _communicationService.GetNotificationPage(),
                Records = _communicationService.GetNotificationRecords()
            };
            var result = _userNotificationService.GetUserNotificationsCommunication(notificationRequestParameters);

            return Ok(result);
        }
        /// <summary>
        /// Retorna la cantidad de notificaciones leídas
        /// </summary>
        /// <returns>Cantidad de notificaciones leídas</returns>
        [HttpGet("leidas/cantidad/get")]
        public async Task<IActionResult> GetReadNotificationsCount()
        {
            var user = await _userManager.GetUserAsync(User);
            var pending = await _userNotificationService.CountReadUserNotifications(user.Id);

            return Ok(pending);
        }
        /// <summary>
        /// Retorna la cantidad de notificaciones no leídas
        /// </summary>
        /// <returns>Cantidad de notificaciones no leídas</returns>
        [HttpGet("noleidas/cantidad/get")]
        public async Task<IActionResult> GetUnreadNotificationsCount()
        {
            var user = await _userManager.GetUserAsync(User);
            var pending = await _userNotificationService.CountUnreadUserNotifications(user.Id);

            return Ok(pending);
        }
    }
}
