using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.ENTITIES.Models;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.AspNetCore.Authorization;

namespace AKDEMIC.ECONOMICMANAGEMENT.Hubs
{
    [Authorize]
    public class AkdemicHub : Hub
    {
        private readonly AkdemicContext _context;

        public AkdemicHub(AkdemicContext context)
        {
            _context = context;
        }

        public override async Task OnConnectedAsync()
        {
            await base.OnConnectedAsync();

            try
            {
                await _context.Connections.AddAsync(new Connection
                {
                    UserId = Context.UserIdentifier,
                    Code = Context.ConnectionId
                });
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {

            }
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            await base.OnDisconnectedAsync(exception);

            try
            {
                var connection = await _context.Connections.FirstOrDefaultAsync(x => x.Code == Context.ConnectionId);

                _context.Connections.Remove(connection);
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {

            }
        }
    }
}
