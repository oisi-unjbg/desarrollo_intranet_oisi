using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using AKDEMIC.INSTITUTIONALWELFARE.Helpers;
using AKDEMIC.INSTITUTIONALWELFARE.Hubs;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;

namespace AKDEMIC.INSTITUTIONALWELFARE.Controllers
{
    [Authorize]
    [Route("notification")]
    public class NotificationController : BaseController
    {
        private readonly IUserNotificationService _userNotificationService;

        public NotificationController(IUserService userService,
            IHubContext<AkdemicHub> hubContext, 
            IUserNotificationService userNotificationService) : base(userService, hubContext)
        {
            _userNotificationService = userNotificationService;
        }

        [HttpGet("get/{count?}")]
        public async Task<IActionResult> GetNotifications(int? count)
        {
            var user = await GetCurrentUserAsync();
            var userNotifications = await _userNotificationService.GetUserNotifications(user.Id, count ?? 0);
            var pending = await _userNotificationService.CountUnreadUserNotifications(user.Id);
            var result = userNotifications
                .Select(x => new
                {
                    id = x.Id,
                    text = x.Notification.Text,
                    state_text = x.Notification.State ?? "",
                    background_state_class = ConstantHelpers.NOTIFICATIONS.COLORS.LABELS[x.Notification.BackgroundStateClass],
                    url = x.Notification.Url,
                    date = x.Notification.SendDate.ElapsedTime(),
                    _date = x.Notification.SendDate.ToLocalTime(),
                    readed = x.IsRead
                });

            return Ok(new { result, pending });
        }

        [HttpGet("noreaded/count/get")]
        public async Task<IActionResult> GetCountNoReadedNotifications()
        {
            var user = await GetCurrentUserAsync();
            var pending = await _userNotificationService.CountUnreadUserNotifications(user.Id);

            return Ok(pending);
        }
    }
}