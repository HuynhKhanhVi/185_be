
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

namespace AIDI.Core.Logs.LogLogins
{
    public interface ILogLoginService : IEntityService<LogLoginModel>
    {
        void SaveLog(string userId, string ip, string deviceId, string deviceName, string os, string buildId, string systemVersion, string version, DateTime loginDate);

        void SaveLog(LogLoginModel logLoginModel);
    }

    public class LogLoginService : EntityService<LogLoginModel>, ILogLoginService
    {
        private readonly ICore2Context _iCore2Context;

        public LogLoginService(ICore2Context iCore2Context) 
        {
            _iCore2Context = iCore2Context;
        }

        public LogLoginService(IDbConnection db) : base(db) { }

        public void SaveLog(string userId, string ip, string deviceId, string deviceName, string systemOs, string buildId, string systemVersion, string appVersion, DateTime loginDate)
        {
            try
            {
                string sql = $@"INSERT INTO LogLogins (IP, DeviceID, DeviceName, SystemVersion, UserID, LoginDate, SystemOS, BuildID, AppVersion) VALUES (@IP, @DeviceID, @DeviceName, @SystemVersion, @UserID, @LoginDate, @SystemOS, @BuildID, @AppVersion)";

                _iCore2Context.Execute(sql, new
                {
                    UserID = userId,
                    IP = ip,
                    DeviceID = deviceId,
                    DeviceName = deviceName,
                    SystemOS = systemOs,
                    SystemVersion = systemVersion,
                    BuildID = buildId,
                    AppVersion = appVersion,
                    LoginDate = loginDate
                });
            }
            catch { }
        }

        public void SaveLog(LogLoginModel logLoginModel)
        {
            try
            {
                string sql = $@"INSERT INTO LogLogins (IP, DeviceID, DeviceName, SystemVersion, UserID, LoginDate, SystemOS, BuildID, AppVersion) VALUES (@IP, @DeviceID, @DeviceName, @SystemVersion, @UserID, @LoginDate, @SystemOS, @BuildID, @AppVersion)";

                _iCore2Context.Execute(sql, new
                {
                    UserID = logLoginModel.UserID,
                    IP = logLoginModel.IP,
                    DeviceID = logLoginModel.DeviceID,
                    DeviceName = logLoginModel.DeviceName,
                    SystemOS = logLoginModel.SystemOS,
                    SystemVersion = logLoginModel.SystemVersion,
                    BuildID = logLoginModel.BuildID,
                    AppVersion = logLoginModel.AppVersion,
                    LoginDate = logLoginModel.LoginDate
                });
            }
            catch { }
        }
    }
}
