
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
using AIDI.Model.Databases.LogLogouts;

namespace AIDI.Core.Logs.LogLogins
{
    public interface ILogLogoutService : IEntityService<LogLogoutModel>
    {
        void SaveLog(string userId, string ip, string deviceId, string deviceName, string os, string buildId, string systemVersion, string version, DateTime createdDate, string createdBy);

        void SaveLog(LogLogoutModel logLoginModel);
    }

    public class LogLogoutService : EntityService<LogLogoutModel>, ILogLogoutService
    {
        public LogLogoutService() { }

        public LogLogoutService(IDbConnection db) : base(db) { }

        public void SaveLog(string userId, string ip, string deviceId, string deviceName, string os, string buildId, string systemVersion, string version, DateTime createdDate, string createdBy)
        {
            string sql = $@" INSERT INTO LOGLOGOUTS (USERID, [IP], DEVICEID, DEVICENAME, OS, SYSTEMVERSION, BUILDID, VERSION, CREATEDDATE, CREATEDBY)
                        VALUES (@USERID, @IP, @DEVICEID, @DEVICENAME, @OS, @SYSTEMVERSION, @BUILDID, @VERSION, @CREATEDDATE, @CREATEDBY)";

            _connection.Execute(sql, new
            {
                USERID = userId,
                IP = ip,
                DEVICEID = deviceId,
                DEVICENAME = deviceName,
                OS = os,
                SYSTEMVERSION = systemVersion,
                BUILDID = buildId,
                VERSION = version,
                CREATEDDATE = createdDate,
                CREATEDBY = createdBy
            });
        }

        public void SaveLog(LogLogoutModel logLoginModel)
        {
            string sql = $@" INSERT INTO LOGLOGOUTS (USERID, [IP], DEVICEID, DEVICENAME, OS, SYSTEMVERSION, BUILDID, VERSION, CREATEDDATE, CREATEDBY)
                        VALUES (@USERID, @IP, @DEVICEID, @DEVICENAME, @OS, @SYSTEMVERSION, @BUILDID, @VERSION, @CREATEDDATE, @CREATEDBY)";

            _connection.Execute(sql, new
            {
                USERID = logLoginModel.USERID,
                IP = logLoginModel.IP,
                DEVICEID = logLoginModel.DEVICEID,
                DEVICENAME = logLoginModel.DEVICENAME,
                OS = logLoginModel.OS,
                SYSTEMVERSION = logLoginModel.SYSTEMVERSION,
                BUILDID = logLoginModel.BUILDID,
                VERSION = logLoginModel.VERSION,
                CREATEDDATE = logLoginModel.CREATEDDATE,
                CREATEDBY = logLoginModel.CREATEDBY
            });
        }
    }
}
