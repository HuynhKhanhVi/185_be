using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.Model.Databases.Alerts;
using AIDI.Model.Databases.Assets;
using AIDI.Model.Databases.Calendars;
using AIDI.Model.Databases.Districts;
using AIDI.Model.Databases.Folders;
using AIDI.Model.Databases.Provinces;
using AIDI.Model.Systems.Permissions;
using AIDI.Model.Systems.UserConcurrentlies;
using Dapper;

namespace AIDI.Core.Services.Assets
{
    public interface IAlertService : IEntityService<AlertModel>
    {
        string Create(AlertModel alert);

        List<string> Creates(List<AlertModel> alerts);
    }

    public class AlertService : EntityService<AlertModel>, IAlertService
    {
        private readonly ICacheService _iCacheService;

        public AlertService() { }

        public AlertService(IDbConnection db) : base(db) { }

        public AlertService(ICacheService iCacheService)
        {
            _iCacheService = iCacheService;
        }

        public string Create(AlertModel alert)
        {
            string id = string.IsNullOrEmpty(alert.ID) ? Guid.NewGuid().ToString() : alert.ID;  

            int execute = _connection.Execute("INSERT INTO Alerts (ID, [Title], [Content], UserIDTo, UserIDFrom, IsRead, [Type], CreatedDate, CreatedBy) VALUES (ID, [Title], [Content], UserIDTo, UserIDFrom, IsRead, [Type], CreatedDate, CreatedBy)", new
            {
                ID = id,
                Title = alert.Title,
                Content = alert.Content,
                UserIDTo = alert.UserIDTo,
                UserIDFrom = alert.UserIDFrom,
                IsRead = alert.IsRead,
                Type = alert.Type,
                CreatedDate = alert.CreatedDate,
                CreatedBy = alert.CreatedBy
            });

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public List<string> Creates(List<AlertModel> alerts)
        {
            throw new NotImplementedException();
        }
    }
}
