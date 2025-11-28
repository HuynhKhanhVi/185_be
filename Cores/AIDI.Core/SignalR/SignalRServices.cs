using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AIDI.Core.Authorize;

namespace AIDI.Core.SignalR
{
    public interface IHubClient
    {
        Task BroadcastMessage(string msg);
        Task BroadcastMessage(string userId, string msg);
        Task LstClientConnect(string msg);
        Task ChatMessage(object message);
        Task SeenHistory(object message);
        Task Notify(object notificationData);
        Task NotifyLogout(string notificationData);
        Task NotifyLoadAvatar(string notificationData);
        Task Chat(object message);
        Task Maintenance(object msg);
        Task PushNotification(object msg);
        Task Typing(string chatId, string userId, bool isTyping);
        Task ReloadCalendar(object msg);
        Task ReloadNotification(string userId, object msg);
    }

    [Authorize]
    public class SignalRServices : Hub<IHubClient>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IServiceProvider _serviceProvider;

        private static readonly ConcurrentDictionary<string, string> _lstClientConnect = new();

        public SignalRServices(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public override Task OnConnectedAsync()
        {
            try
            {
                var connectId = Context.ConnectionId;
                var userId = Context.GetHttpContext()?.Request.Query["userID"].ToString();

                if (!string.IsNullOrEmpty(userId))
                {
                    _lstClientConnect.TryAdd(connectId, userId);

                    // Reload danh sách đăng nhập
                    string jsonData = JsonConvert.SerializeObject(_lstClientConnect.ToList());
                    Clients.All.LstClientConnect(jsonData);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SignalR] OnConnectedAsync error: {ex.Message}");
            }

            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception? exception)
        {
            _lstClientConnect.TryRemove(Context.ConnectionId, out _);
            string jsonData = JsonConvert.SerializeObject(_lstClientConnect.ToList());
            Clients.All.LstClientConnect(jsonData);
            return base.OnDisconnectedAsync(exception);
        }

        //public async Task JoinTaskGroup(string taskId)
        //{
        //    await Groups.AddToGroupAsync(Context.ConnectionId, taskId);
        //}

        //public async Task LeaveTaskGroup(string taskId)
        //{
        //    await Groups.RemoveFromGroupAsync(Context.ConnectionId, taskId);
        //}

        public static List<string> GetConnectionsByUser(string userId)
        {
            return _lstClientConnect
                .Where(x => x.Value == userId)
                .Select(x => x.Key)
                .ToList();
        }

        public static IReadOnlyDictionary<string, string> GetListConnection()
        {
            return _lstClientConnect;
        }

        // Khi user bắt đầu nhập
        public async Task SendTypingToList(IEnumerable<string> userIds, string chatId, string userId, bool isTyping)
        {
            var allConnectionIds = userIds
                .SelectMany(uid => SignalRServices.GetConnectionsByUser(uid))
                .Distinct()
                .ToList();

            if (!allConnectionIds.Any()) return;

            var tasks = allConnectionIds
                //.Where(connId => _lstClientConnect.TryGetValue(connId, out var uid) && uid != userId)
                .Select(connId => Clients.Client(connId).Typing(chatId, userId, isTyping));

            await Task.WhenAll(tasks);
        }
    }
}
