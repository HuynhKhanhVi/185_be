using AIDI.Core.Services.PushNotifications;
using AIDI.Define;
using AIDI.JS.Chats;
using AIDI.JS.Notifications;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AIDI.Core.SignalR
{
    public interface ISignalRHelperService
    {
        Task SendMessage(string userId, string msg);
        Task SendMessageToList(IEnumerable<string> userIds, object msg);
        Task SendNotification(IEnumerable<string> userIds, object msg);
        Task SendSingleNotification(string userId, object msg);
        Task SendNotificationForLogout(string userId, string msg);
        Task SendNotificationForLoadAvatar(string userId, string msg);
        Task SendHistoryToList(IEnumerable<string> userIds, object msg);
        Task SendChatToList(IEnumerable<string> userIds, object msg);
        Task SendMaintenance(IEnumerable<string> userIds, object msg);
        Task SendPushNotification(IEnumerable<string> userIds, object msg);
        Task SendReloadCalendar(IEnumerable<string> userIds, object msg);
        Task SendReloadNotification(string userId, object msg);

    }

    public class SignalRHelperService : ISignalRHelperService
    {
        private readonly IHubContext<SignalRServices, IHubClient> _hubContext;
        private readonly IPushNotificationService _iPushNotificationService;

        public SignalRHelperService(IHubContext<SignalRServices, IHubClient> hubContext, IPushNotificationService iPushNotificationService)
        {
            _hubContext = hubContext;
            _iPushNotificationService = iPushNotificationService;
        }

        public async Task SendMessage(string userId, string msg)
        {
            var userConnections = SignalRServices.GetConnectionsByUser(userId);

            if (!userConnections.Any()) return;

            var tasks = userConnections
                .Select(connId => _hubContext.Clients.Client(connId).ChatMessage(msg));

            await Task.WhenAll(tasks);
        }

        public async Task SendNotification(IEnumerable<string> userIds, object msg)
        {
            var allConnectionIds = userIds
                .SelectMany(userId => SignalRServices.GetConnectionsByUser(userId))
                .Distinct()
                .ToList();

            if (!allConnectionIds.Any()) return;

            var tasks = allConnectionIds
                .Select(connId => _hubContext.Clients.Client(connId).Notify(msg));

            await Task.WhenAll(tasks);
        }

        public async Task SendMessageToList(IEnumerable<string> userIds, object msg)
        {
            var allConnectionIds = userIds
                .SelectMany(userId => SignalRServices.GetConnectionsByUser(userId))
                .Distinct()
                .ToList();

            if (!allConnectionIds.Any()) return;

            var tasks = allConnectionIds
                .Select(connId => _hubContext.Clients.Client(connId).ChatMessage(msg));

            await Task.WhenAll(tasks);
        }

        public async Task SendHistoryToList(IEnumerable<string> userIds, object msg)
        {
            var allConnectionIds = userIds
                .SelectMany(userId => SignalRServices.GetConnectionsByUser(userId))
                .Distinct()
                .ToList();

            if (!allConnectionIds.Any()) return;

            var tasks = allConnectionIds
                .Select(connId => _hubContext.Clients.Client(connId).SeenHistory(msg));

            await Task.WhenAll(tasks);
        }

        public async Task SendSingleNotification(string userId, object msg)
        {
            var userConnections = SignalRServices.GetConnectionsByUser(userId);

            if (!userConnections.Any()) return;

            var tasks = userConnections
                .Select(connId => _hubContext.Clients.Client(connId).Notify(msg));

            await Task.WhenAll(tasks);
        }

        public async Task SendNotificationForLogout(string userId, string msg) 
        {
            var userConnections = SignalRServices.GetConnectionsByUser(userId);

            if (!userConnections.Any()) return;

            var tasks = userConnections
                .Select(connId => _hubContext.Clients.Client(connId).NotifyLogout(msg));

            await Task.WhenAll(tasks);
        }

        public async Task SendNotificationForLoadAvatar(string userId, string msg)
        {
            var userConnections = SignalRServices.GetConnectionsByUser(userId);

            if (!userConnections.Any()) return;

            var tasks = userConnections
                .Select(connId => _hubContext.Clients.Client(connId).NotifyLoadAvatar(msg));

            await Task.WhenAll(tasks);
        }

        public async Task SendChatToList(IEnumerable<string> userIds, object msg)
        {
            var allConnectionIds = userIds
                .SelectMany(userId => SignalRServices.GetConnectionsByUser(userId))
                .Distinct()
                .ToList();

            if (!allConnectionIds.Any()) return;

            var tasks = allConnectionIds
                .Select(connId => _hubContext.Clients.Client(connId).Chat(msg));

            ChatMessageCreateJS chatMessageCreateJS = msg as ChatMessageCreateJS;

            if (chatMessageCreateJS != null)
            {
                _iPushNotificationService.SendByUserIDs(userIds.ToList(), (int)NotificationsConstants.Type.Chats, "Tin nhắn", chatMessageCreateJS.Content, chatMessageCreateJS);
            }

            await Task.WhenAll(tasks);
        }

        public async Task SendMaintenance(IEnumerable<string> userIds, object msg)
        {
            var allConnectionIds = userIds
                .SelectMany(userId => SignalRServices.GetConnectionsByUser(userId))
                .Distinct()
                .ToList();

            if (!allConnectionIds.Any()) return;

            var tasks = allConnectionIds
                .Select(connId => _hubContext.Clients.Client(connId).Maintenance(msg));

            await Task.WhenAll(tasks);
        }

        public async Task SendPushNotification(IEnumerable<string> userIds, object msg)
        {
            var allConnectionIds = userIds
                .SelectMany(userId => SignalRServices.GetConnectionsByUser(userId))
                .Distinct()
                .ToList();

            if (!allConnectionIds.Any()) return;

            var tasks = allConnectionIds
                .Select(connId => _hubContext.Clients.Client(connId).PushNotification(msg));
            await Task.WhenAll(tasks);
        }

        public async Task SendReloadCalendar(IEnumerable<string> userIds, object msg)
        {
            var allConnectionIds = userIds
                .SelectMany(userId => SignalRServices.GetConnectionsByUser(userId))
                .Distinct()
                .ToList();

            if (!allConnectionIds.Any()) return;

            var tasks = allConnectionIds
                .Select(connId => _hubContext.Clients.Client(connId).ReloadCalendar(msg));
            await Task.WhenAll(tasks);
        }

        public async Task SendReloadNotification(string userId, object msg)
        {
            var userConnections = SignalRServices.GetConnectionsByUser(userId);

            if (!userConnections.Any()) return;

            var tasks = userConnections
                .Select(connId => _hubContext.Clients.Client(connId).ReloadNotification(userId, msg));

            await Task.WhenAll(tasks);
        }
    }
}
