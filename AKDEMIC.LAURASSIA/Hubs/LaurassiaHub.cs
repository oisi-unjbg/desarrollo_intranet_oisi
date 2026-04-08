// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.LAURASSIA.Hubs
{
    public class LaurassiaHub : Hub
    {
        private readonly AkdemicContext dbContext;
        private static readonly TimeSpan _disconnectThreshold = TimeSpan.FromSeconds(10);
        static HashSet<(string, string, DateTime, Guid?)> _currentConnections = new HashSet<(string, string, DateTime, Guid?)>();

        public LaurassiaHub(AkdemicContext _dbContext)
        {
            dbContext = _dbContext;
        }

        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();
            await Clients.All.SendAsync("UserConnected", Context.UserIdentifier);
            return;
        }

        public async Task<string> SaveConnection(Guid? s)
        {
            try
            {
                var userid = Context.UserIdentifier;
                var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == userid);
                _currentConnections.Add((Context.UserIdentifier, Context.ConnectionId, DateTime.UtcNow.ToDefaultTimeZone(), s));
                await dbContext.SaveChangesAsync();
                await Clients.All.SendAsync("Connect", Context.ConnectionId, Context.UserIdentifier, DateTime.UtcNow.ToDefaultTimeZone());
                return Context.ConnectionId;
            }
            catch (Exception ex)
            {
                await Clients.All.SendAsync("ErrorConnect", ex, Clients, Context.ConnectionId);
                return null;
            }
        }


        public override async Task OnDisconnectedAsync(Exception ex)
        {
            try
            {
                await base.OnDisconnectedAsync(ex);
                var objConnection = _currentConnections.FirstOrDefault(x => x.Item2 == Context.ConnectionId);
                _currentConnections.Remove(objConnection);
                var userId = Context.UserIdentifier;
                await dbContext.SaveChangesAsync();
                Thread.Sleep(_disconnectThreshold);
                var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == userId);
                var local = DateTime.UtcNow.ToDefaultTimeZone().AddSeconds(-10);
                var CantConnection = _currentConnections.ToList().Count(x => x.Item1 == userId);
                if (CantConnection == 0 && user != null)
                {
                    await Clients.All.SendAsync("UserDisconnected", Context.UserIdentifier);
                }
            }
            catch (Exception cx)
            {
                await base.OnDisconnectedAsync(ex);
                await Clients.All.SendAsync("ErrorHub", cx, ex, Context.ConnectionId, Context.UserIdentifier);
            }
        }
    }
}
