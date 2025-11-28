using AIDI.Core.PushNotifications;
using AIDI.Core.Services;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Hubs
{
    public interface IExampleHub
    {
        Task Send();
    }

    public class ExampleHub : Hub<IExampleHub>
    {
        public override Task OnConnectedAsync()
        {
            Microsoft.AspNetCore.Http.HttpContext httpContext = Context.GetHttpContext();

            if (httpContext != null)
            {
                string userId = httpContext.Request.Query["userId"];

                if (!string.IsNullOrEmpty(userId))
                {
                    Groups.AddToGroupAsync(Context.ConnectionId, userId);
                }
            }

            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception exception)
        {
            Microsoft.AspNetCore.Http.HttpContext httpContext = Context.GetHttpContext();

            if (httpContext != null)
            {
                string userId = httpContext.Request.Query["userId"];

                if (!string.IsNullOrEmpty(userId))
                {
                    Groups.RemoveFromGroupAsync(Context.ConnectionId, userId);
                }
            }

            return base.OnDisconnectedAsync(exception);
        }

        public async Task Send()
        {
            await Clients.All.Send();
        }
    }
}
