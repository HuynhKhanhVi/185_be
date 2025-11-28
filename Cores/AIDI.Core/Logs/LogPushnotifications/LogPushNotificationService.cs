using System.Data;
using AIDI.Model;
using Dapper;
using Microsoft.AspNetCore.Http;
using AIDI.Dapper.Interfaces;
using AIDI.Dapper;
using AIDI.Core.Hubs;
using Microsoft.AspNetCore.SignalR;
using System;
using AIDI.Define;
using AIDI.Model.Databases.Users;
using AIDI.Core.Services.Users;
using FluentFTP.Helpers;
using Newtonsoft.Json.Linq;
using AIDI.Model.Databases.LogPushNotifications;

namespace AIDI.Core.LogManipulations.Logs
{
    public interface ILogPushNotificationService : IEntityService<LogPushNotificationModel>
    {
        void SaveLog(string token, string content, int status, DateTime createdDate);

        void SaveLog(LogPushNotificationModel logPushNotificationModel);
    }

    public class LogPushNotificationService : EntityService<LogPushNotificationModel>, ILogPushNotificationService
    {
        private readonly IAIDIContext _coreContext;

        public LogPushNotificationService() { }

        public LogPushNotificationService(IDbConnection db) : base(db) { }

        public LogPushNotificationService(IAIDIContext coreContext)
        {
            _coreContext = coreContext;
        }

        public void SaveLog(string token, string content, int status, DateTime createdDate)
        {
            string sql = " INSERT INTO LOGPUSHNOTIFICATIONS (TOKEN, CONTENT, STATUS, CREATEDDATE) VALUES (@TOKEN, @CONTENT, @STATUS, @CREATEDDATE) ";

            _coreContext.Execute(sql, new
            {
                TOKEN = token,
                STATUS = status,
                DATETIME = createdDate,
                CONTENT = content
            });
        }

        public void SaveLog(LogPushNotificationModel logPushNotificationModel)
        {
            string sql = " INSERT INTO LOGPUSHNOTIFICATIONS (TOKEN, CONTENT, STATUS, CREATEDDATE) VALUES (@TOKEN, @CONTENT, @STATUS, @CREATEDDATE) ";

            _coreContext.Execute(sql, new
            {
                TOKEN = logPushNotificationModel.TOKEN,
                STATUS = logPushNotificationModel.STATUS,
                DATETIME = logPushNotificationModel.CREATEDDATE,
                MESSAGE = logPushNotificationModel.CONTENT
            });
        }
    }
}
