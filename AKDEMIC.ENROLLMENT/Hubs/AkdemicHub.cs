using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.ENROLLMENT.Hubs
{
    [Authorize]
    public class AkdemicHub : Hub
    {
        private readonly AkdemicContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;

        public AkdemicHub(AkdemicContext dbContext, UserManager<ApplicationUser> userManager)
        {
            _dbContext = dbContext;
            _userManager = userManager;
        }

        public async Task SendMessage(string recievingUser, string message)
        {
            string userId = _userManager.GetUserId(Context.User);
            if (UserHandler.ConnectedIds.Any(x => x == recievingUser))
            {
                await Clients.User(recievingUser).SendAsync("ReceiveMessageSupport", userId, message);
            }
        }
        public async Task SendMessageToSupport(string message)
        {
            var user = await _userManager.GetUserAsync(Context.User);
            var admin = await _dbContext.Users.FirstOrDefaultAsync(x => x.UserName == ConstantHelpers.ROLES.SUPERADMIN);
            await Clients.User(admin.Id).SendAsync("ReceiveMessage", user.Id, message, user.UserName, user.Dni);
        }
        public async Task OnConectedUser()
        {
            var connectedUser = await _userManager.GetUserAsync(Context.User);
            if (!UserHandler.ConnectedIds.Any(x => x == connectedUser.Id))
            {
                UserHandler.ConnectedIds.Add(connectedUser.Id);
            }
            await Clients.All.SendAsync("UserHasBeenConnected", connectedUser);
        }

        public override async Task OnConnectedAsync()
        {
            string userid = Context.UserIdentifier;
            var user = _dbContext.Users.FirstOrDefault(x => x.Id == userid);
            user.IsActive = true;
            await _dbContext.SaveChangesAsync();
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception ex)
        {
            string userid = Context.UserIdentifier;
            var user = _dbContext.Users.FirstOrDefault(x => x.Id == userid);
            user.IsActive = false;
            await _dbContext.SaveChangesAsync();
            await Clients.All.SendAsync("UserHasBeenDisconnected", userid);
            await base.OnDisconnectedAsync(ex);
        }
    }
    public static class UserHandler
    {
        public static List<string> ConnectedIds = new List<string>();
    }
}
