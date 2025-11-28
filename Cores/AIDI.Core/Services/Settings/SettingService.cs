using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Databases.Districts;
using AIDI.Model.Databases.Fields;
using AIDI.Model.Databases.Provinces;
using AIDI.Model.Databases.Settings;
using AIDI.Model.Systems.Permissions;
using AIDI.Model.Systems.UserConcurrentlies;
using Dapper;

namespace AIDI.Core.Services.Fields
{
    public interface ISettingService : IEntityService<SettingModel>
    {
        int GetLockUpdateCalendarAfterDay();

        int GetDistanceFromTimeToTimeCalendarMinute();

        int GetDistanceFromTimeCurrentTimeCalendarMinute();

        int GetAllowInviteUserCalendarBeforeDay();
    }
    public class SettingService : EntityService<SettingModel>, ISettingService
    {
        private readonly ICacheService _iCacheService;

        public SettingService() { }

        public SettingService(IDbConnection db) : base(db) { }

        public SettingService(ICacheService iCacheService)
        {
            _iCacheService = iCacheService;
        }

        public int GetAllowInviteUserCalendarBeforeDay()
        {
            int value = _connection.Query<int?>("SELECT AllowInviteUserCalendarBeforeDays FROM Settings").FirstOrDefault() ?? 0;

            return value;
        }

        public int GetDistanceFromTimeCurrentTimeCalendarMinute()
        {
            int value = _connection.Query<int?>("SELECT DistanceFromTimeCurrentTimeCalendarMinute FROM Settings").FirstOrDefault() ?? 0;

            return value;
        }

        public int GetDistanceFromTimeToTimeCalendarMinute()
        {
            int value = _connection.Query<int?>("SELECT DistanceFromTimeToTimeCalendarMinute FROM Settings").FirstOrDefault() ?? 0;

            return value;
        }

        public int GetLockUpdateCalendarAfterDay()
        {
            int value = _connection.Query<int?>("SELECT LockUpdateCalendarAfterDays FROM Settings").FirstOrDefault() ?? 0;

            return value;
        }
    }
}
