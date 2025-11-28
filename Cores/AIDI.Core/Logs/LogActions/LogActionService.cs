
using Microsoft.AspNetCore.Http;
using System;
using System.Data;
using AIDI.Model;
using AIDI.Dapper.Interfaces;
using AIDI.Dapper;
using AIDI.Core.Hubs;
using Microsoft.AspNetCore.SignalR;
using AIDI.Define;
using System.Threading.Tasks;
using Dapper;
using System.Collections.Generic;
using AIDI.Model.Databases.LogModels;
using Renci.SshNet.Messages;
using AIDI.Model.Databases.LogActions;
using AIDI.Core.Configurations;
using AIDI.Model.Config;
using AIDI.Core.Utils;

namespace AIDI.Core.Logs.LogActions
{
    public interface ILogActionService : IEntityService<LogActionModel>
    {
        void SaveLog(string userId, string type, string content, DateTime createdDate, HttpContext httpContext, string data, bool status = true);

        void SaveLog(string userId, string ip, string type, string content, string deviceId, string deviceName, string systemOS, string buildId, string systemVersion, string appVersion, DateTime createdDate, bool status = true);

        void SaveLog(LogActionModel logActionModel);
    }

    public class LogActionService : EntityService<LogActionModel>, ILogActionService
    {
        private readonly ICore2Context _iCore2Context;

        public LogActionService(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public LogActionService(IDbConnection db) : base(db) { }

        public void SaveLog(string userId, string ip, string type, string content, string deviceId, string deviceName, string systemOS, string buildId, string systemVersion, string appVersion, DateTime createdDate, bool status = true)
        {
            try
            {
                string sql = $@"INSERT INTO LogActions ([Type], [Content], UserID, DeviceID, DeviceName, SystemOS, BuildID, SystemVersion, AppVersion, IP, CreatedDate, [Status]) VALUES (@Type, @Content, @UserID, @DeviceID, @DeviceName, @SystemOS, @BuildID, @SystemVersion, @AppVersion, @IP, @CreatedDate, @Status)";

                _iCore2Context.Execute(sql, new
                {
                    UserID = userId,
                    IP = ip,
                    Type = type,
                    Content = content,
                    DeviceID = deviceId,
                    DeviceName = deviceName,
                    SystemOS = systemOS,
                    SystemVersion = systemVersion,
                    BuildID = buildId,
                    AppVersion = appVersion,
                    CreatedDate = createdDate,
                    Status = status
                });
            }
            catch { }
        }

        public void SaveLog(LogActionModel logActionModel)
        {
            try
            {
                string sql = $@"INSERT INTO LogActions ([Type], [Content], UserID, DeviceID, DeviceName, SystemOS, BuildID, SystemVersion, AppVersion, IP, CreatedDate, [Status]) VALUES (@Type, @Content, @UserID, @DeviceID, @DeviceName, @SystemOS, @BuildID, @SystemVersion, @AppVersion, @IP, @CreatedDate, @Status)";

                _iCore2Context.Execute(sql, new
                {
                    UserID = logActionModel.UserID,
                    IP = logActionModel.IP,
                    Type = logActionModel.Type,
                    Content = logActionModel.Content,
                    DeviceID = logActionModel.DeviceID,
                    DeviceName = logActionModel.DeviceName,
                    SystemOS = logActionModel.SystemOS,
                    SystemVersion = logActionModel.SystemVersion,
                    BuildID = logActionModel.BuildID,
                    AppVersion = logActionModel.AppVersion,
                    CreatedDate = logActionModel.CreatedDate,
                    Status = logActionModel.Status
                });
            }
            catch { }
        }

        public void SaveLog(string userId, string type, string content, DateTime createdDate, HttpContext httpContext, string data, bool status = true)
        {
            try
            {
                string ip = httpContext.GetIP();

                string appVersion = httpContext.Request.GetAppVersion();
                string deviceId = httpContext.Request.GetDeviceID();
                string deviceName = httpContext.Request.GetDeviceName();
                string systemVersion = httpContext.Request.GetSystemVersion();
                string systemOS = httpContext.Request.GetSystemOS();
                string buildId = httpContext.Request.GetBuildID();

                string sql = $@"INSERT INTO LogActions ([Type], [Content], UserID, DeviceID, DeviceName, SystemOS, BuildID, SystemVersion, AppVersion, IP, CreatedDate, Data, [Status]) VALUES (@Type, @Content, @UserID, @DeviceID, @DeviceName, @SystemOS, @BuildID, @SystemVersion, @AppVersion, @IP, @CreatedDate, @Data, @Status)";

                _iCore2Context.Execute(sql, new
                {
                    UserID = userId,
                    IP = ip,
                    Type = type,
                    Content = content,
                    DeviceID = deviceId,
                    DeviceName = deviceName,
                    SystemOS = systemOS,
                    SystemVersion = systemVersion,
                    BuildID = buildId,
                    AppVersion = appVersion,
                    CreatedDate = createdDate,
                    Data = data,
                    Status = status
                });
            }
            catch { }
        }
    }
}
