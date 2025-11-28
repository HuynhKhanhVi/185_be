using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace AIDI.Core.Hubs
{
    public class GmailHub : Hub
    {
        public override Task OnConnectedAsync()
        {
            var email = Context.GetHttpContext()?.Request.Query["gmail"].ToString()?.Trim().ToLower();
            Console.WriteLine($"🔗 Socket connected: {Context.ConnectionId}, Email: {email}");

            if (!string.IsNullOrEmpty(email))
            {
                ConnectedEmails.TryAdd(email, new List<string>());
                ConnectedEmails[email].Add(Context.ConnectionId);
            }

            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception exception)
        {
            foreach (var kvp in ConnectedEmails)
            {
                kvp.Value.Remove(Context.ConnectionId);
                if (kvp.Value.Count == 0)
                    ConnectedEmails.TryRemove(kvp.Key, out _);
            }

            Console.WriteLine($"🔌 Socket disconnected: {Context.ConnectionId}");
            return base.OnDisconnectedAsync(exception);
        }

        public static ConcurrentDictionary<string, List<string>> ConnectedEmails = new();
    }
}
