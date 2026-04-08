// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Google.Apis.Util;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Controllers.Api
{
    [Route("api/notificaciones")]
    [Authorize]
    public class NotificationController : Controller
    {
        private readonly INotificationService _notificationService;
        private readonly IUserNotificationService _userNotificationService;
        private readonly UserManager<ApplicationUser> _userManager;

        public NotificationController(
            INotificationService notificationService,
            IUserNotificationService userNotificationService,
            UserManager<ApplicationUser> userManager)

        {
            _notificationService = notificationService;
            _userNotificationService = userNotificationService;
            _userManager = userManager;
        }

        [HttpGet("ultimas-get")]
        public async Task<IActionResult> GetAttendanceByTeacher()
        {
            var user = await _userManager.GetUserAsync(User);
            var usernotifications = await _userNotificationService.GetUserNotificationsByFilters(user.Id, null, 10);
            return Ok(usernotifications);
        }
    }
}
