using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Settings;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Settings;
using AIDI.Model.Config;
using AIDI.Model.Databases.Settings;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AIDI.API.Controllers.Settings
{
    public class SettingNotificationController : CMSController
    {
        private ICore2Context _iCore2Context;
        private ISettingNotificationService _iSettingNotificationService;

        public SettingNotificationController(IHttpContextAccessor accessor, ICore2Context iCore2Context, ISettingNotificationService iSettingNofiticationService) : base(accessor)
        {
            _iCore2Context = iCore2Context;
            _iSettingNotificationService = iSettingNofiticationService;
        }

        /// <summary>
        /// Lấy toàn bộ notification settings
        /// </summary>
        [HttpGet("GetList")]
        [Authorize]
        public IActionResult GetList()
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                List<SettingsNotification> settings = _iCore2Context.Query<SettingsNotification>("SELECT * FROM SettingsNotification", new { }).ToList();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new { settings };
                return this.Success(LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return this.Failure(ex.ToString());
            }
        }

        /// <summary>
        /// Lấy 1 notification setting theo key
        /// </summary>
        [HttpGet("GetByKey")]
        [Authorize]
        public IActionResult GetByKey(string key)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                SettingsNotification setting = _iCore2Context.Query<SettingsNotification>("SELECT * FROM SettingsNotification WHERE [Key]=@Key", new { Key = key }).FirstOrDefault();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                if (setting == null)
                {
                    return this.Failure("Not found");
                }
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new { setting };
                return this.Success(LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return this.Failure(ex.ToString());
            }
        }

        /// <summary>
        /// Lấy nhiều setting cùng lúc
        /// </summary>
        [HttpPost("GetSettingsByMutipleKey")]
        [Authorize]
        public IActionResult GetSettingsByMutipleKey(string[] keys)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                Dictionary<string, string> setting = _iSettingNotificationService.GetSettingsByMutipleKey(keys);
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                if (setting == null)
                {
                    return this.Failure("Not found");
                }
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new { setting };
                return this.Success(LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return this.Failure(ex.ToString());
            }
        }

        /// <summary>
        /// Cập nhật hoặc thêm mới notification settings
        /// </summary>
        [HttpPut("Update")]
        [Authorize]
        public IActionResult Update([FromBody] List<SettingsNotification> settings)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                if (settings == null || !settings.Any())
                    return this.Failure("No settings provided");
                foreach (var item in settings)
                {
                    if (string.IsNullOrWhiteSpace(item.Key) || string.IsNullOrWhiteSpace(item.Type) || string.IsNullOrWhiteSpace(item.Value))
                        return this.Failure($"Invalid setting: {item.Key}");
                    var exist = _iCore2Context.Query<SettingsNotification>("SELECT * FROM SettingsNotification WHERE [Key]=@Key", new { Key = item.Key }).FirstOrDefault();
                    if (exist != null)
                    {
                        item.Id = exist.Id;
                        item.UpdatedAt = DateTime.UtcNow;
                        _iCore2Context.Update(item);
                    }
                    else
                    {
                        item.UpdatedAt = DateTime.UtcNow;
                        _iCore2Context.Insert(item);
                    }
                }
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = null;
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                return this.Success(LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.UpdateSuccessfully, headerLanguage), resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return this.Failure(ex.ToString());
            }
        }

        /// <summary>
        /// Lấy danh sách setting theo nội dung loại
        /// </summary>
        [HttpPost("GetSettingsByContentType")]
        [Authorize]
        public IActionResult GetSettingsByContentType([FromBody] SettingPayload settingJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                Dictionary<string, List<SettingsNotification>> setting = _iSettingNotificationService.GetListSettings(settingJS.contentTypes, settingJS.settingType);
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                if (setting == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Settings.NotFound, headerLanguage), data: resultJs);
                }
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new { setting };
                return this.Success(LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return this.Failure(ex.ToString());
            }
        }

        /// <summary>
        /// Thay đổi trạng thái
        /// </summary>
        [HttpPatch("ChangeStatus")]
        [Authorize]
        public IActionResult ChangeStatus(string key)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                if (string.IsNullOrEmpty(key))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Settings.NotFound, headerLanguage), data: resultJs);
                }

                SettingsNotification data = _iSettingNotificationService.GetSettingNotiByKey(key);
                if (data == null) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Settings.NotFound, headerLanguage), data: resultJs);
                }

                bool execute = _iSettingNotificationService.ChangeStatusByKey(key, data.IsActive);
                if (!execute) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Settings.ChangeStatusFailure, headerLanguage), data: resultJs);
                }
                resultJs.data = null;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Settings.ChangeStatusSuccessFully, headerLanguage), data: resultJs);
            }
            catch (Exception ex) 
            {
                LogServerService.LogError(ex.ToString());
                return this.Failure(ex.ToString());
            }
        }

        /// <summary>
        /// Thay đổi giá trị
        /// </summary>
        [HttpPatch("ChangeValue")]
        [Authorize]
        public IActionResult ChangeValue(string key, string value)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                if (string.IsNullOrEmpty(key))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Settings.NotFound, headerLanguage), data: resultJs);
                }

                SettingsNotification data = _iSettingNotificationService.GetSettingNotiByKey(key);
                if (data == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Settings.NotFound, headerLanguage), data: resultJs);
                }

                bool execute = _iSettingNotificationService.UpdateValue(key, value);
                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Settings.UpdateFailure, headerLanguage), data: resultJs);
                }
                resultJs.data = null;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Settings.UpdateSuccessFully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return this.Failure(ex.ToString());
            }
        }

        /// <summary>
        /// Thay đổi nhiều giá trị
        /// </summary>
        [HttpPut("UpdateValue")]
        [Authorize]
        public IActionResult UpdateValue([FromBody] List<UpdateValueSettingJS> updateJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                List<SettingsNotification> checks = _iSettingNotificationService.SettingsByKeys(updateJS.Select(x => x.Key).ToList());
                if (checks.Count != updateJS.Count) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Settings.NotFound, headerLanguage), data: resultJs);
                }
                bool execute = _iSettingNotificationService.UpdateMultiple(updateJS);
                if (!execute) {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Settings.UpdateFailure, headerLanguage), data: resultJs);
                }
                resultJs.data = null;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Settings.UpdateSuccessFully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return this.Failure(ex.ToString());
            }
        }
    }
}
