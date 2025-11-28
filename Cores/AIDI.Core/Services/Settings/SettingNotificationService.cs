using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Settings;
using AIDI.Model.Databases.Settings;
using Dapper;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AIDI.Core.Services.Settings
{
    public interface ISettingNotificationService
    {
        SettingsNotification GetSettingByKey(string key);

        Dictionary<string, string> GetSettingsByMutipleKey(string[] keys);

        Dictionary<string, List<SettingsNotification>> GetListSettings(string[] contentTypes, int SettingType = (int)SettingsNotificationConstants.Setting.SystemConfig);

        bool ChangeStatusByKey(string key, bool isActive);

        SettingsNotification GetSettingNotiByKey(string key);

        bool UpdateValue(string key, string value);

        bool UpdateMultiple(List<UpdateValueSettingJS> payload);

        List<SettingsNotification> SettingsByKeys(List<string> keys);

        bool UpdateBackupValue(string key, string value, string timeType);
    }
    public class SettingNotificationService : ISettingNotificationService
    {
        private readonly ICore2Context _iCore2Context;
        public SettingNotificationService(ICore2Context iCore2Context) 
        {
            _iCore2Context = iCore2Context;
        }
        public SettingsNotification GetSettingByKey(string key)
        {
            SettingsNotification setting = _iCore2Context.Query<SettingsNotification>(@"
               SELECT * FROM SettingsNotification WHERE [Key]=@Key AND IsActive = 1
            ",
            new
            {
                Key = key
            }).FirstOrDefault();

            return setting;
        }

        //public Dictionary<string, string> GetSettingsByMutipleKey(string[] keys)
        //{
        //    string keysStr = string.Join(", ", keys.Select(key => $"'{key}'"));
        //    List<SettingsNotification> settings = _iCore2Context.Query<SettingsNotification>($@"
        //        SELECT [Key], Value 
        //        FROM SettingsNotification 
        //        WHERE [Key] IN ({keysStr}) AND IsActive = 1
        //    ").ToList();
        //    Dictionary<string, string> settingsDict = settings.ToDictionary(x => x.Key, x => x.Value);
        //    return settingsDict;
        //}

        public Dictionary<string, string> GetSettingsByMutipleKey(string[] keys)
        {
            string sql = @"
                SELECT [Key], Value
                FROM SettingsNotification
                WHERE [Key] IN @Keys
                  AND IsActive = 1;
            ";

            List<SettingsNotification> settings = _iCore2Context.Query<SettingsNotification>(
                sql,
                new
                {
                    Keys = keys
                }
            ).ToList();

            Dictionary<string, string> settingsDict = settings.ToDictionary(x => x.Key, x => x.Value);
            return settingsDict;
        }

        //public Dictionary<string, List<SettingsNotification>> GetListSettings(string[] contentTypes, int SettingType = (int)SettingsNotificationConstants.Setting.SystemConfig) 
        //{
        //    string keysStr =  string.Join(", ", contentTypes.Select(key => $"'{key}'"));
        //    List<SettingsNotification> settings = _iCore2Context.Query<SettingsNotification>($@"
        //        SELECT * FROM SettingsNotification WHERE ContentType IN ({keysStr}) AND SettingType = @SettingType
        //    ", new { SettingType }).ToList();

        //    Dictionary<string, List<SettingsNotification>> groupedSetting = settings.GroupBy(s => s.ContentType ?? "UnKnown").ToDictionary(g => g.Key, g => g.ToList());
        //    return groupedSetting;

        //}

        public Dictionary<string, List<SettingsNotification>> GetListSettings(
            string[] contentTypes,
            int SettingType = (int)SettingsNotificationConstants.Setting.SystemConfig
        )
        {
            string sql = @"
                SELECT *
                FROM SettingsNotification
                WHERE ContentType IN @ContentTypes
                  AND SettingType = @SettingType;
            ";

            List<SettingsNotification> settings = _iCore2Context.Query<SettingsNotification>(
                sql,
                new
                {
                    ContentTypes = contentTypes,
                    SettingType
                }
            ).ToList();

            Dictionary<string, List<SettingsNotification>> groupedSetting = settings
                .GroupBy(s => s.ContentType ?? "UnKnown")
                .ToDictionary(g => g.Key, g => g.ToList());

            return groupedSetting;
        }


        //public bool ChangeStatusByKey(string key, bool isActive)
        //{
        //    if (string.IsNullOrEmpty(key)) return false;
        //    int execute = _iCore2Context.Execute($@"
        //        UPDATE SettingsNotification
        //        SET IsActive = {!isActive}, UpdatedAt = @UpdatedAt
        //        WHERE [KEY] = '{key}'
        //    ", new { UpdatedAt = DateTime.Now });

        //    return execute > 0;
        //}

        public bool ChangeStatusByKey(string key, bool isActive)
        {
            if (string.IsNullOrEmpty(key))
                return false;

            string sql = @"
                UPDATE SettingsNotification
                SET 
                    IsActive = @IsActive,
                    UpdatedAt = @UpdatedAt
                WHERE [Key] = @Key;
            ";

            int execute = _iCore2Context.Execute(sql, new
            {
                IsActive = !isActive,
                UpdatedAt = DateTime.Now,
                Key = key               
            });

            return execute > 0;
        }


        public SettingsNotification GetSettingNotiByKey(string key)
        {
            SettingsNotification setting = _iCore2Context.Query<SettingsNotification>(@"
               SELECT * FROM SettingsNotification WHERE [Key]=@Key
            ",
            new
            {
                Key = key
            }).FirstOrDefault();

            return setting;
        }

        //public bool UpdateValue(string key, string value)
        //{
        //    if (string.IsNullOrEmpty(key)) return false;
        //    int execute = _iCore2Context.Execute($@"
        //        UPDATE SettingsNotification
        //        SET Value = '{value}', UpdatedAt = @UpdatedAt
        //        WHERE [KEY] = '{key}'
        //    ", new { UpdatedAt = DateTime.Now });

        //    return execute > 0;
        //}

        public bool UpdateValue(string key, string value)
        {
            if (string.IsNullOrEmpty(key))
                return false;

            string sql = @"
                UPDATE SettingsNotification
                SET 
                    Value = @Value,
                    UpdatedAt = @UpdatedAt
                WHERE [Key] = @Key;
            ";

            int execute = _iCore2Context.Execute(sql, new
            {
                Value = value,        
                UpdatedAt = DateTime.Now,
                Key = key
            });

            return execute > 0;
        }


        public bool UpdateBackupValue(string key, string value, string timeType)
        {
            if (string.IsNullOrEmpty(key)) return false;
            int execute = _iCore2Context.Execute($@"
                UPDATE SettingsNotification
                SET Value = '{value}', UpdatedAt = @UpdatedAt, TimeType = @TimeType
                WHERE [KEY] = '{key}'
            ", new { UpdatedAt = DateTime.Now, TimeType = timeType });

            return execute > 0;
        }

        //public bool UpdateMultiple(List<UpdateValueSettingJS> payload)
        //{
        //    var opts = new JsonSerializerOptions
        //    {
        //        WriteIndented = true,
        //        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        //        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        //        Converters = { new JsonStringEnumConverter() }
        //    };
        //    string json = JsonSerializer.Serialize(payload, opts);

        //    int execute = _iCore2Context.Execute($@"
        //        DECLARE @json nvarchar(max) = N'{json}';
        //        ;WITH J AS (
        //            SELECT * FROM OPENJSON(@json) WITH ([key] nvarchar(100), [value] nvarchar(100), isActive bit)
        //        )
        //        UPDATE S
        //        SET S.Value = J.value,
        //            S.IsActive = J.isActive,
        //            S.UpdatedAt = @UpdatedAt
        //        FROM SettingsNotification S
        //        JOIN J ON J.[Key] = S.[key]
        //    ", new
        //    {
        //       UpdatedAt = DateTime.Now
        //    });

        //    return execute > 0;
        //}

        public bool UpdateMultiple(List<UpdateValueSettingJS> payload)
        {
            var opts = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                Converters = { new JsonStringEnumConverter() }
            };

            string json = JsonSerializer.Serialize(payload, opts);

            string sql = @"
                ;WITH J AS (
                    SELECT * 
                    FROM OPENJSON(@Json)
                    WITH ([key] nvarchar(100), [value] nvarchar(100), isActive bit)
                )
                UPDATE S
                SET 
                    S.Value = J.value,
                    S.IsActive = J.isActive,
                    S.UpdatedAt = @UpdatedAt
                FROM SettingsNotification S
                JOIN J ON J.[Key] = S.[key];
            ";

            int execute = _iCore2Context.Execute(sql, new
            {
                Json = json,             // ✅ chỉ cần param, không DECLARE lại
                UpdatedAt = DateTime.Now
            });

            return execute > 0;
        }



        //public List<SettingsNotification> SettingsByKeys(List<string> keys)
        //{
        //    string keysStr = string.Join(", ", keys.Select(key => $"'{key}'"));
        //    List<SettingsNotification> settingsNotifications = _iCore2Context.Query<SettingsNotification>($@"
        //        SELECT * FROM SettingsNotification WHERE [KEY] IN ({keysStr})
        //    ").ToList();
        //    return settingsNotifications;
        //}

        public List<SettingsNotification> SettingsByKeys(List<string> keys)
        {
            string sql = @"
                SELECT *
                FROM SettingsNotification
                WHERE [Key] IN @Keys;
            ";

            List<SettingsNotification> settingsNotifications = _iCore2Context.Query<SettingsNotification>(
                sql,
                new
                {
                    Keys = keys
                }
            ).ToList();

            return settingsNotifications;
        }

    }
}
