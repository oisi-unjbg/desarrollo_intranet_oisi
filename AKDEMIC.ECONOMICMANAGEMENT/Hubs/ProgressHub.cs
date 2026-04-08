//using Microsoft.AspNet.SignalR;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Hubs
{
    public class ProgressHub : Hub
    {
        public string msg = "Initializing and Preparing...";
        public int count = 0;
        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();
            await Clients.Caller.SendAsync("connected");
            await Task.CompletedTask;
        }

        public async Task SendProgress(int count)
        {
            await Clients.User(Context.UserIdentifier).SendAsync("ReceiveNotification", count);
        }

        //public async Task GetProgress()
        //{
        //    await Clients.Caller.SendAsync("ReceiveNotification", count);
        //}
    }
}
