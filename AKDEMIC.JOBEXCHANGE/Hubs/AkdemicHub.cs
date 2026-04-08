using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AKDEMIC.JOBEXCHANGE.Hubs
{
    //[Authorize]
    public class AkdemicHub : Hub
    {
        private readonly AkdemicContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;
        private static readonly TimeSpan _disconnectThreshold = TimeSpan.FromSeconds(10);
        static HashSet<(string, string, DateTime, Guid?)> CurrentConnections = new HashSet<(string, string, DateTime, Guid?)>();

        public AkdemicHub(AkdemicContext dbContext, UserManager<ApplicationUser> userManager)
        {
            _dbContext = dbContext;
            _userManager = userManager;
        }

        public async Task SendMessage(string recievingUser, string message)
        {
            var userId = _userManager.GetUserId(Context.User);

            if (UserHandler.ConnectedIds.Any(x => x == recievingUser))
                await Clients.User(recievingUser).SendAsync("ReceiveMessage", userId, message);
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
            await base.OnConnectedAsync();
            return;
        }

        public override async Task OnDisconnectedAsync(Exception ex)
        {
            try
            {
                await base.OnDisconnectedAsync(ex);
                var objConnection = CurrentConnections.FirstOrDefault(x => x.Item2 == Context.ConnectionId);
                CurrentConnections.Remove(objConnection);
                var userId = Context.UserIdentifier;
                await _dbContext.SaveChangesAsync();
                Thread.Sleep(_disconnectThreshold);
                var user = await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == userId);
                var local = DateTime.UtcNow.ToDefaultTimeZone().AddSeconds(-10);
                var CantConnection = CurrentConnections.ToList().Count(x => x.Item1 == userId);
                if (CantConnection == 0 && user != null)
                {
                    await Clients.All.SendAsync("UserDisconnected", Context.UserIdentifier);
                    //user.IsActive = false;
                }
            }
            catch (Exception cx)
            {
                await base.OnDisconnectedAsync(ex);
                await Clients.All.SendAsync("ErrorHub", cx, ex, Context.ConnectionId, Context.UserIdentifier);
            }
        }
    }
    public static class UserHandler
    {
        public static List<string> ConnectedIds = new List<string>();
    }
}
