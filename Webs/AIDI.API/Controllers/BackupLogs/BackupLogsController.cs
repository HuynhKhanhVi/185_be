using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Backups;
using AIDI.Core.Services.Settings;
using AIDI.Define;
using AIDI.JS.BackupLogs;
using AIDI.Model.Config;
using AIDI.Model.Databases.Backups;
using AIDI.Model.Systems.Backups;
using Backup.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Threading;

namespace AIDI.API.Controllers.BackupLogs
{
    public class BackupLogsController : CMSController
    {
        private readonly IBackupsService _iBackupsService;
        private readonly IRabbitMQService _iRabbitMQService;
        private readonly IRabbitMQServiceBackupService _iRabbitMQServiceBackupService;
        private RabbitMQModel _rabbitMQModelBackup;
        private readonly IAppSettings _iAppSettings;
        private readonly ISettingNotificationService _iSettingNotificationService;
        public BackupLogsController(
            IHttpContextAccessor accessor,
            IRabbitMQService iRabbitMQService,
            IRabbitMQServiceBackupService iRabbitMQServiceBackupService,
            IBackupsService iBackupsService,
            IAppSettings iAppSettings,
            ISettingNotificationService iSettingNotificationService
        ) : base(accessor)
        {
            _iBackupsService = iBackupsService;
            _iRabbitMQService = iRabbitMQService;
            _iRabbitMQServiceBackupService = iRabbitMQServiceBackupService;
            _iAppSettings = iAppSettings;
            _iSettingNotificationService = iSettingNotificationService;
            _rabbitMQModelBackup = iRabbitMQServiceBackupService.Create();
        }

        [HttpPost("BackupNow")]
        [Authorize]
        public IActionResult BackupNow()
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                Thread.Sleep(5000);

                IBasicProperties iBasicProperties = _rabbitMQModelBackup.IModel.CreateBasicProperties();
                iBasicProperties.ReplyTo = "a";
                iBasicProperties.CorrelationId = Guid.NewGuid().ToString();

                _iRabbitMQServiceBackupService.Publish(_iAppSettings.RabbitMQ.Channels.Backup, JsonConvert.SerializeObject(new RabbitMQBackupModel
                {
                    Type =  RabbitMQBackupConstants.Types.BackupNow,
                    UserID = CurrentUser.UserID
                }), false, iBasicProperties);

                return ResponseServerExtension.Success(this,
                    message: "Sao lưu thành công",
                    data: resultJs);
            }
            catch (Exception ex)
            {                                            
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpPost("BackupSchedule")]
        [Authorize]
        public IActionResult BackupSchedule([FromBody] BackupSetupJS setupJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                if (string.IsNullOrEmpty(setupJS.Time)) 
                {
                    return ResponseServerExtension.Failure(this,
                            message: "Thời gian không được trống",
                            data: resultJs);
                }

                if (string.IsNullOrEmpty(setupJS.TimeType)) 
                {
                    return ResponseServerExtension.Failure(this,
                                message: "Loại thời gian không được trống",
                                data: resultJs);
                }

                _iSettingNotificationService.UpdateBackupValue("backup", setupJS.Time, setupJS.TimeType);

                Thread.Sleep(5000);

                IBasicProperties iBasicProperties = _rabbitMQModelBackup.IModel.CreateBasicProperties();
                iBasicProperties.ReplyTo = "a";
                iBasicProperties.CorrelationId = Guid.NewGuid().ToString();

                _iRabbitMQServiceBackupService.Publish(_iAppSettings.RabbitMQ.Channels.Backup, JsonConvert.SerializeObject(new RabbitMQBackupModel
                {
                    Time = setupJS.Time,
                    TimeType = setupJS.TimeType,
                    Type = RabbitMQBackupConstants.Types.BackupSchedule
                }), false, iBasicProperties);

                return ResponseServerExtension.Success(this,
                    message: "Thiết lập sao lưu thành công",
                    data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpPost("Restore")]
        [Authorize]
        public IActionResult Restore([FromBody] RestoreSetupJS setupJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                if (string.IsNullOrEmpty(setupJS.BackupID))
                {
                    return ResponseServerExtension.Failure(this,
                            message: "ID không được trống",
                            data: resultJs);
                }

                Thread.Sleep(5000);

                IBasicProperties iBasicProperties = _rabbitMQModelBackup.IModel.CreateBasicProperties();
                iBasicProperties.ReplyTo = "a";
                iBasicProperties.CorrelationId = Guid.NewGuid().ToString();

                _iRabbitMQServiceBackupService.Publish(_iAppSettings.RabbitMQ.Channels.Backup, JsonConvert.SerializeObject(new RabbitMQBackupModel
                {
                    Type = RabbitMQBackupConstants.Types.Restore,
                    BackupID = setupJS.BackupID,
                    UserID = CurrentUser.UserID,
                    Reasons = setupJS.Reasons
                }), false, iBasicProperties);

                return ResponseServerExtension.Success(this,
                    message: "Khôi phục dữ liệu thành công",
                    data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Danh sách sao lưu
        /// </summary>
        [HttpPost("List")]
        [Authorize]
        public IActionResult Lists([FromBody] BackupViewJS payload)
        {
            try
            {
                payload.Page = payload.Page > 1 ? payload.Page : 1;
                payload.PageSize = payload.PageSize > 1 ? payload.PageSize : PageSizeConstants.RATING;

                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Tuple<List<BackupLogsModel>, int> data = _iBackupsService.getList(payload);

                List<BackupLogsModel> backups = data.Item1;
                int total = data.Item2;

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    backups,
                    total
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Danh sách lịch sử sao lưu
        /// </summary>
        [HttpPost("History")]
        [Authorize]
        public IActionResult History([FromBody] BackupViewJS payload)
        {
            try
            {
                payload.Page = payload.Page > 1 ? payload.Page : 1;
                payload.PageSize = payload.PageSize > 1 ? payload.PageSize : PageSizeConstants.RATING;

                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Tuple<List<BackupLogsModel>, int> data = _iBackupsService.getHistory(payload);

                List<BackupLogsModel> backups = data.Item1;
                int total = data.Item2;

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    backups,
                    total
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
    }
}
