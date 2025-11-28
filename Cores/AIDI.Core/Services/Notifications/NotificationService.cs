using AIDI.Core.Services.PushNotifications;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.JS.Notifications;
using AIDI.Model.Databases.Notifications;
using AIDI.Model.Databases.TaskFiles;
using AIDI.Model.Databases.Tasks;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace AIDI.Core.Services.Notifications
{
    public interface INotificationService : IEntityService<NotificationModel>
    {
        // Define methods for notification service here
        object GetList(NotificationJS notificationJS);

        bool CreateBatch(List<NotificationCreateJS> notificationCreateJs);

        bool Read(string notiId);

        bool ReadAll(string userID);

        bool ReadByRefId(string refId, string userId);

        NotificationCreateJS Get(string id);
    }
    public class NotificationService : EntityService<NotificationModel>, INotificationService
    {
        private readonly ICore2Context _iCore2Context;
        private readonly IPushNotificationService _iPushNotificationService;

        public NotificationService(ICore2Context core2Context, IPushNotificationService iPushNotificationService)
        {
            _iCore2Context = core2Context;
            _iPushNotificationService = iPushNotificationService;
        }

        public object GetList(NotificationJS notificationJS)
        {
            string query = @"EXEC SP_GetListNotifications @Page, @PageSize, @OrderBy, @Type, @To;
                            select count(id) from Notifications where IsRead = 0 and [To]= @To";
            //IEnumerable<NotificationModel> data = _iCore2Context.Query<NotificationModel>(query, new
            //{
            //    Page = notificationJS.Page,
            //    PageSize = notificationJS.PageSize,
            //    OrderBy = notificationJS.OrderBy,
            //    Type = notificationJS.Type,
            //    To = notificationJS.To
            //});

            var multi = _connection.QueryMultiple(query, new
            {
                Page = notificationJS.Page,
                PageSize = notificationJS.PageSize,
                OrderBy = notificationJS.OrderBy,
                Type = notificationJS.Type,
                To = notificationJS.To
            });

            var result = new
            {
                Notifications = multi.Read<NotificationModel>(),
                Count = multi.Read<int>().FirstOrDefault()
            };

            return result;
        }

        public bool CreateBatch(List<NotificationCreateJS> notificationCreateJs)
        {
            if (notificationCreateJs == null || !notificationCreateJs.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("Title", typeof(string));
            dt.Columns.Add("Content", typeof(string));
            dt.Columns.Add("Type", typeof(int));
            dt.Columns.Add("RefID", typeof(string));
            dt.Columns.Add("Time", typeof(DateTime));
            dt.Columns.Add("From", typeof(string));
            dt.Columns.Add("To", typeof(string));
            dt.Columns.Add("UniqueKey", typeof(string));
            dt.Columns.Add("MetaData", typeof(string));

            foreach (var noti in notificationCreateJs)
            {
                string ID = string.IsNullOrEmpty(noti.ID) ? Guid.NewGuid().ToString() : noti.ID;
                dt.Rows.Add(
                    ID,
                    noti.Title,
                    noti.Content,
                    noti.Type,
                    noti.RefID,
                    noti.Time,
                    noti.From ?? (object)DBNull.Value,
                    noti.To,
                    noti.UniqueKey,
                    noti.MetaData ?? (object)DBNull.Value
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@NotificationsType", dt.AsTableValuedParameter("dbo.NotificationsType"));

            int rowsAffected = _iCore2Context.Execute("dbo.SP_InsertNotifications", parameters, commandType: CommandType.StoredProcedure);

            try
            {
                NotificationCreateJS notificationCreateJSItem = _iCore2Context.Query<NotificationCreateJS>("SELECT TOP 1 * FROM Notifications WHERE RefID = @RefID", new
                {
                    RefID = notificationCreateJs[0].RefID
                }).FirstOrDefault();

                if (notificationCreateJSItem != null)
                {
                    List<NotificationCreateJS> notificationCreateJSList = notificationCreateJs.Where(p => !string.IsNullOrEmpty(p.To)).ToList();

                    _iPushNotificationService.SendByUserIDs(notificationCreateJSList.Select(p => p.To).ToList(), notificationCreateJSItem.Type, notificationCreateJSItem.Title, notificationCreateJSItem.Content, notificationCreateJSItem);
                }
            }
            catch { }

            return rowsAffected > 0;
        }

        public bool Read(string notiId)
        {
            if (string.IsNullOrEmpty(notiId))
                return false;

            string query = "UPDATE Notifications SET IsRead = 1 WHERE Id = @NotiId";
            int rowsAffected = _iCore2Context.Execute(query, new { NotiId = notiId });

            return rowsAffected > 0;
        }

        public bool ReadAll(string userID)
        {
            if (string.IsNullOrEmpty(userID))
                return false;

            string query = "UPDATE Notifications SET IsRead = 1 WHERE [To] = @UserID";
            int rowsAffected = _iCore2Context.Execute(query, new { UserID = userID });

            return rowsAffected > 0;
        }

        public bool ReadByRefId(string refId, string userId)
        {
            if (string.IsNullOrEmpty(refId) || string.IsNullOrEmpty(userId))
                return false;

            string query = "UPDATE Notifications SET IsRead = 1 WHERE RefID = @RefID AND [To] = @To";

                int rowsAffected = _iCore2Context.Execute(query, new { RefID = refId, To = userId });

            return rowsAffected > 0;
        }

        public NotificationCreateJS Get(string id)
        {
            NotificationCreateJS notificationCreateJS = _iCore2Context.Query<NotificationCreateJS>("SELECT * FROM Notifications WHERE ID = @ID", new
            {
                ID = id
            }).FirstOrDefault();

            return notificationCreateJS;
        }
    }
}
