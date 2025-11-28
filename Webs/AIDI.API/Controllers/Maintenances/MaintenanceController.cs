using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Maintenances;
using AIDI.Core.Services.Notifications;
using AIDI.Core.SignalR;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Maintenances;
using AIDI.JS.Notifications;
using AIDI.Model.Config;
using AIDI.Model.Databases.Maintenances;
using AIDI.Model.Databases.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static AIDI.Define.LanguageConstants.KeyFiles;

namespace AIDI.API.Controllers.Maintenances
{
    public class MaintenanceController : CMSController
    {
        private readonly IMaintenanceAllowdUsersService _iMaintenanceAllowdUsersService;
        private readonly IMaintenanceLogsService _iMaintenanceLogsService;
        private readonly ILogActionService _iLogActionService;
        private readonly ICore2Context _iCore2Context;
        private readonly IMaintenanceSessionsService _iMaintenanceSessionsService;
        private readonly ISignalRHelperService _iSignalRHelperService;
        private readonly IMaintenanceJobsService _iMaintenanceJobsService;
        private readonly INotificationService _iNotificationService;

        public MaintenanceController(
            IHttpContextAccessor accessor,
            IMaintenanceAllowdUsersService iMaintenanceAllowdUsersService,
            IMaintenanceLogsService iMaintenanceLogsService,
            ILogActionService iLogActionService,
            ICore2Context iCore2Context,
            IMaintenanceSessionsService iMaintenanceSessionsService,
            ISignalRHelperService iSignalRHelperService,
            IMaintenanceJobsService iMaintenanceJobsService,
            INotificationService iNotificationService

        ) : base(accessor)
        {
            _iMaintenanceAllowdUsersService = iMaintenanceAllowdUsersService;
            _iMaintenanceLogsService = iMaintenanceLogsService;
            _iLogActionService = iLogActionService;
            _iCore2Context = iCore2Context;
            _iMaintenanceSessionsService = iMaintenanceSessionsService;
            _iSignalRHelperService = iSignalRHelperService;
            _iMaintenanceJobsService = iMaintenanceJobsService;
            _iNotificationService = iNotificationService;
        }

        /// <summary>
        /// Tạo phiên bảo trì
        /// </summary>
        [HttpPost("Create")]
        [Authorize(FunctionConstants.SettingsMaintenance, ActionConstants.Add)]
        public async Task<IActionResult> Create([FromBody] MaintenanceCreateRequestJS maintenanceCreateRequestJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userId = CurrentUser.UserID;

                if (maintenanceCreateRequestJS.MaintenanceType == (int)MaintenanceConstants.MaintenanceType.Scheduled)
                {
                    MaintenanceSessionsModel checkEmergency = _iMaintenanceSessionsService.CheckEmergency();
                    if (checkEmergency != null)
                    {
                        return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.HasActiveRecord, headerLanguage),
                            data: resultJs);
                    }

                    if (!maintenanceCreateRequestJS.StartTime.HasValue || !maintenanceCreateRequestJS.EndTime.HasValue)
                    {
                        return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.StartEndTimeRequired, headerLanguage),
                            data: resultJs);
                    }

                    if (maintenanceCreateRequestJS.EndTime <= DateTime.Now)
                    {
                        return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.EndTimeMustBeGreaterNow, headerLanguage),
                            data: resultJs);
                    }

                    if (maintenanceCreateRequestJS.StartTime >= maintenanceCreateRequestJS.EndTime)
                    {
                        return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.StartTimeMoreThanEndTime, headerLanguage),
                            data: resultJs);
                    }

                    MaintenanceSessionsModel activeSession = _iMaintenanceSessionsService.CheckRecord(
                        maintenanceCreateRequestJS.StartTime,
                        maintenanceCreateRequestJS.EndTime
                    );
                    if (activeSession != null)
                    {
                        return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.HasRecordExist, headerLanguage),
                            data: resultJs);
                    }

                    var minLeadTimeMinutes = 60;
                    if (maintenanceCreateRequestJS.StartTime <= DateTime.Now.AddMinutes(minLeadTimeMinutes))
                    {
                        return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.StartTimeTooSoon, headerLanguage).Replace("{0}", $"{minLeadTimeMinutes}"),
                            data: resultJs);
                    }
                }
                else
                {
                    MaintenanceSessionsModel runningEmergency = _iMaintenanceSessionsService.CheckEmergency();
                    if (runningEmergency != null)
                    {
                        return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.HasActiveRecord, headerLanguage),
                            data: resultJs);
                    }

                    MaintenanceSessionsModel runningScheduled = _iMaintenanceSessionsService.CheckActiveScheduled();
                    if (runningScheduled != null)
                    {
                        return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.HasScheduledActive, headerLanguage),
                            data: resultJs);
                    }
                }
                string sessionId = Guid.NewGuid().ToString();

                DateTime? start = maintenanceCreateRequestJS.MaintenanceType == (int)MaintenanceConstants.MaintenanceType.Emergency
                    ? DateTime.Now
                    : maintenanceCreateRequestJS.StartTime;

                DateTime? end = maintenanceCreateRequestJS.MaintenanceType == (int)MaintenanceConstants.MaintenanceType.Emergency
                    ? null
                    : maintenanceCreateRequestJS.EndTime;

                var isActive = maintenanceCreateRequestJS.MaintenanceType == (int)MaintenanceConstants.MaintenanceType.Emergency
                    ? true
                    : (maintenanceCreateRequestJS.StartTime <= DateTime.Now ? true : false);

                MaintenanceSessionsModel payloadSession = new MaintenanceSessionsModel
                {
                    ID = sessionId,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    Description = maintenanceCreateRequestJS.Description,
                    EndTime = end,
                    StartTime = start,
                    IsActive = isActive,
                    IsFinished = false,
                    MaintenanceType = maintenanceCreateRequestJS.MaintenanceType
                };

                using (var tran = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool execSession = false;
                        bool execSessionLog = false;

                        execSession = _iMaintenanceSessionsService.Create(payloadSession, tran);

                        if (!execSession)
                        {
                            tran.Rollback();
                            return ResponseServerExtension.Failure(this,
                                message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.SettingFailure, headerLanguage),
                                data: resultJs);
                        }

                        MaintenanceLogsModel maintenanceLogsPayload = new MaintenanceLogsModel()
                        {
                            ID = Guid.NewGuid().ToString(),
                            MaintenanceSessionID = sessionId,
                            UserID = userId,
                            Action = "Start"
                        };
                        execSessionLog = _iMaintenanceLogsService.Create(maintenanceLogsPayload, tran);

                        if (execSession && execSessionLog)
                        {
                            tran.Commit();
                        }
                        else
                        {
                            tran.Rollback();
                            return ResponseServerExtension.Failure(this,
                                message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.SettingFailure, headerLanguage),
                                data: resultJs);
                        }
                    }
                    catch
                    {
                        tran.Rollback();
                        return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.SettingFailure, headerLanguage),
                            data: resultJs);
                    }
                }

                if (maintenanceCreateRequestJS.MaintenanceType == (int)MaintenanceConstants.MaintenanceType.Scheduled)
                {
                    if (isActive)
                    {
                        //_saveDisable(false);
                        //await _iMaintenanceSessionsService.LogoutAll();
                    }
                    else
                    {
                        // jobs
                        var request = HttpContext.Request;
                        var token = request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                        _iMaintenanceJobsService.ScheduleRunMaintenance(sessionId, payloadSession.StartTime.Value, token);
                        _iMaintenanceJobsService.ScheduleFinishMaintenance(sessionId, payloadSession.EndTime.Value, token);
                        _iMaintenanceJobsService.ScheduleNotifyBeforeMaintenance(sessionId, payloadSession.StartTime.Value);
                    }
                }
                else
                {
                    string title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.MaintenanceExtendTitle);

                    string content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.MaintenanceEmergencyContent);

                    List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                    List<string> listUser = new List<string>();
                    List<UserModel> usersAll = _iCore2Context.Query<UserModel>(
                        "EXEC SP_GetListUserDropdownWithInfo @FullRole",
                        new { FullRole = 1 }
                        ).ToList();

                    foreach (var user in usersAll)
                    {
                        string notiID = Guid.NewGuid().ToString();
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = title,
                            Content = content,
                            Type = (int)NotificationsConstants.Type.System,
                            RefID = sessionId,
                            Time = DateTime.Now,
                            From = "System",
                            To = user.ID,
                            UniqueKey = FunctionConstants.SettingsMaintenance
                        };

                        notificationCreateJS.Add(objNoti);

                        NotificationCreateJS objSendNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = title,
                            Content = content,
                            Type = (int)NotificationsConstants.Type.System,
                            RefID = sessionId,
                            Time = DateTime.Now,
                            From = "System",
                            To = null,
                            UniqueKey = FunctionConstants.SettingsMaintenance
                        };

                        _iSignalRHelperService.SendSingleNotification(user.ID, objSendNoti);
                    }
                    

                    _iNotificationService.CreateBatch(notificationCreateJS);
                    // Gửi thông báo
                    
                    await _iMaintenanceSessionsService.LogoutAll(payloadSession.CreatedBy);
                }

                _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.SettingsMaintenance, ActionConstants.Create), LogActionConstants.Content.SettingMaintenance.Create(userId, sessionId), DateTime.Now, HttpContext, sessionId);


                resultJs.data = null;

                return ResponseServerExtension.Success(this,
                    message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.SettingSuccessfully, headerLanguage),
                    data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Cập nhật phiên bảo trì
        /// </summary>
        [HttpPut("Update")]
        [Authorize(FunctionConstants.SettingsMaintenance, ActionConstants.Edit)]
        public IActionResult Update([FromBody] MaintenanceUpdateRequestJS updateJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userId = CurrentUser.UserID;

                MaintenanceSessionsModel oldSession = _iMaintenanceSessionsService.GetById(updateJS.ID);
                if (oldSession == null)
                {
                    return ResponseServerExtension.Failure(this,
                        message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.NotFound, headerLanguage),
                        data: resultJs);
                }

                if (oldSession.CreatedBy != userId)
                {
                    return ResponseServerExtension.Failure(this,
                        message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.NotUserRole, headerLanguage),
                        data: resultJs);
                }

                if (oldSession.IsFinished)
                {
                    return ResponseServerExtension.Failure(this,
                        message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.CannotUpdateFinished, headerLanguage),
                        data: resultJs);
                }

                MaintenanceSessionsModel newSession = oldSession;

                if (oldSession.MaintenanceType == (int)MaintenanceConstants.MaintenanceType.Scheduled)
                {
                    var emergency = _iMaintenanceSessionsService.CheckEmergency();
                    if (emergency != null && emergency.ID != oldSession.ID)
                    {
                        return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.HasActiveRecord, headerLanguage),
                            data: resultJs);
                    }

                    if (!oldSession.IsActive)
                    {
                        if (!updateJS.StartTime.HasValue || !updateJS.EndTime.HasValue)
                        {
                            return ResponseServerExtension.Failure(this,
                                message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.StartEndTimeRequired, headerLanguage),
                                data: resultJs);
                        }

                        if (updateJS.StartTime < DateTime.Now)
                        {
                            return ResponseServerExtension.Failure(this,
                                message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.StartTimeMoreThanNow, headerLanguage),
                                data: resultJs);
                        }

                        if (updateJS.EndTime <= DateTime.Now)
                        {
                            return ResponseServerExtension.Failure(this,
                                message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.EndTimeMustBeGreaterNow, headerLanguage),
                                data: resultJs);
                        }

                        if (updateJS.StartTime >= updateJS.EndTime)
                        {
                            return ResponseServerExtension.Failure(this,
                                message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.StartTimeMoreThanEndTime, headerLanguage),
                                data: resultJs);
                        }

                        var minLeadTimeMinutes = 60;
                        if (updateJS.StartTime <= DateTime.Now.AddMinutes(minLeadTimeMinutes))
                        {
                            return ResponseServerExtension.Failure(this,
                                message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.StartTimeTooSoon, headerLanguage).Replace("{0}", $"{minLeadTimeMinutes}"),
                                data: resultJs);
                        }

                        var overlap = _iMaintenanceSessionsService.CheckRecord(updateJS.StartTime, updateJS.EndTime, excludeId: oldSession.ID);
                        if (overlap != null)
                        {
                            return ResponseServerExtension.Failure(this,
                                message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.HasRecordExist, headerLanguage),
                                data: resultJs);
                        }

                        newSession.StartTime = updateJS.StartTime;
                        newSession.EndTime = updateJS.EndTime;
                    }
                    else
                    {
                        if (!updateJS.EndTime.HasValue || updateJS.EndTime <= DateTime.Now)
                        {
                            return ResponseServerExtension.Failure(this,
                                message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.EndTimeMustBeGreaterNow, headerLanguage),
                                data: resultJs);
                        }

                        newSession.EndTime = updateJS.EndTime;
                    }
                }
                else
                {
                    if (updateJS.EndTime.HasValue && updateJS.EndTime <= DateTime.Now)
                    {
                        return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.EndTimeMustBeGreaterNow, headerLanguage),
                            data: resultJs);
                    }

                    newSession.EndTime = updateJS.EndTime ?? oldSession.EndTime;
                }

                newSession.Description = updateJS.Description;
                newSession.UpdatedBy = userId;
                newSession.UpdatedDate = DateTime.Now;

                bool exec = _iMaintenanceSessionsService.Update(newSession);
                if (!exec)
                {
                    return ResponseServerExtension.Failure(this,
                        message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.UpdateFailure, headerLanguage),
                        data: resultJs);
                }

                // Nếu là Scheduled thì check job
                if (newSession.MaintenanceType == (int)MaintenanceConstants.MaintenanceType.Scheduled)
                {
                    var request = HttpContext.Request;
                    var token = request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                    // StartTime thay đổi
                    if (!oldSession.IsActive && oldSession.StartTime != newSession.StartTime)
                    {
                        _iMaintenanceJobsService.Cancel(newSession.ID, (int)MaintenanceConstants.Type.ScheduleRunStartTime);
                        _iMaintenanceJobsService.Cancel(newSession.ID, (int)MaintenanceConstants.Type.NotifyBeforeStartTime);
                        _iMaintenanceJobsService.ScheduleRunMaintenance(newSession.ID, newSession.StartTime.Value, token);
                        _iMaintenanceJobsService.ScheduleNotifyBeforeMaintenance(newSession.ID, newSession.StartTime.Value);
                    }

                    // EndTime thay đổi
                    if (oldSession.EndTime != newSession.EndTime)
                    {
                        _iMaintenanceJobsService.Cancel(newSession.ID, (int)MaintenanceConstants.Type.ScheduleFinish);
                        _iMaintenanceJobsService.ScheduleFinishMaintenance(newSession.ID, newSession.EndTime.Value, token);
                    }
                }

                // log action
                _iLogActionService.SaveLog(userId,
                    LogActionConstants.GenerateType(FunctionConstants.SettingsMaintenance, ActionConstants.Update),
                    LogActionConstants.Content.SettingMaintenance.Update(userId, updateJS.ID),
                    DateTime.Now, HttpContext, updateJS.ID);

                return ResponseServerExtension.Success(this,
                    message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.UpdateSuccessfully, headerLanguage),
                    data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Danh sách tài khoản
        /// </summary>
        [HttpGet("ListUserMapMaintenance")]
        [Authorize]
        public IActionResult ListUserMapMaintenance(int page = 1, int pageSize = 10, string keywords = "")
        {
            try
            {
                page = page > 1 ? page : 1;
                pageSize = pageSize > 1 ? pageSize : PageSizeConstants.MAINTENANCE;

                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                Tuple<List<MaintenanceUserViewJS>, int> data = _iMaintenanceSessionsService.ListUsersMapMaintenance(page, pageSize, keywords);

                List<MaintenanceUserViewJS> list = data.Item1;
                int total = data.Item2;

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    list,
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
        /// Danh sách phiên bảo trì
        /// </summary>
        [HttpGet("List")]
        [Authorize(FunctionConstants.SettingsMaintenance, ActionConstants.View)]
        public IActionResult ListMaintenance(int page = 1, int pageSize = 10, string keywords = "")
        {
            try
            {
                page = page > 1 ? page : 1;
                pageSize = pageSize > 1 ? pageSize : PageSizeConstants.MAINTENANCE;

                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                Tuple<List<MaintenanceViewJS>, int> data = _iMaintenanceSessionsService.ListMaintenance(page, pageSize, keywords);

                List<MaintenanceViewJS> list = data.Item1;
                int total = data.Item2;

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    list,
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
        /// Chi tiết bảo trì
        /// </summary>
        [HttpGet("DetailMaintenance")]
        [Authorize(FunctionConstants.SettingsMaintenance, ActionConstants.View)]
        public IActionResult DetailMaintenance(string sessionId)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                // check
                MaintenanceSessionsModel session = _iMaintenanceSessionsService.GetDetail(sessionId);
                if (session == null)
                {
                    return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.NotFound, headerLanguage),
                            data: resultJs);
                }

                if (session.CreatedBy != userId)
                {
                    return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.NotUserRole, headerLanguage),
                            data: resultJs);
                }

                resultJs.data = new
                {
                    session
                };

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Lấy phiên bảo trì đang hoạt động
        /// </summary>
        [HttpGet("GetMaintenanceActive")]
        public IActionResult GetMaintenanceActive()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                MaintenanceSessionsModel session = _iMaintenanceSessionsService.GetMaintenanceActive();

                resultJs.data = new
                {
                    session
                };

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Kết thúc phiên bảo trì
        /// </summary>
        [HttpPut("FinishMaintenanceManual")]
        [Authorize(FunctionConstants.SettingsMaintenance, ActionConstants.Edit)]
        public async Task<IActionResult> FinishMaintenanceManual([FromBody] MaintenanceFinishJS finishJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                var session = _iMaintenanceSessionsService.GetById(finishJS.SessionID);
                if (session == null)
                {
                    return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.NotFound, headerLanguage),
                            data: resultJs);
                }

                if (session.CreatedBy != userId)
                {
                    return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.NotUserRole, headerLanguage),
                            data: resultJs);
                }

                if (session.IsFinished)
                {
                    return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.CannotUpdateFinished, headerLanguage),
                            data: resultJs);
                }

                using (var tran = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool execUpdate = _iMaintenanceSessionsService.FinishMaintenanceManual(finishJS.SessionID, userId, finishJS.Results, tran);
                        MaintenanceLogsModel maintenanceLogsPayload = new MaintenanceLogsModel()
                        {
                            ID = Guid.NewGuid().ToString(),
                            MaintenanceSessionID = finishJS.SessionID,
                            UserID = userId,
                            Action = "Finish"
                        };
                        bool execCreateLog = _iMaintenanceLogsService.Create(maintenanceLogsPayload, tran);
                        if (execUpdate && execCreateLog)
                        {
                            tran.Commit();
                        }
                        else
                        {
                            tran.Rollback();
                            return ResponseServerExtension.Failure(this,
                                message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.FinishFailure, headerLanguage),
                                data: resultJs);
                        }
                    }
                    catch
                    {
                        tran.Rollback();
                        return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.FinishFailure, headerLanguage),
                            data: resultJs);
                    }
                }

                if (session.MaintenanceType == (int)MaintenanceConstants.MaintenanceType.Scheduled)
                {
                    var request = HttpContext.Request;
                    var token = request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                    _iMaintenanceJobsService.Cancel(finishJS.SessionID, (int)MaintenanceConstants.Type.ScheduleFinish);
                }

                //_saveDisable(true);

                string dateNewPart = DateTime.Now.ToString("dd/MM/yyyy");
                string timeNewPart = DateTime.Now.ToString("HH:mm");

                string title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.MaintenanceExtendTitle);

                string content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.MaintenanceFinishedContent)
                    .Replace("{0}", $"{timeNewPart} {dateNewPart}");

                List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                List<string> listUser = new List<string>();
                List<UserModel> usersAll = _iCore2Context.Query<UserModel>(
                    "EXEC SP_GetListUserDropdownWithInfo @FullRole",
                    new { FullRole = 1 }
                    ).ToList();

                foreach (var user in usersAll)
                {
                    if (!notificationCreateJS.Any(x => x.To == user.ID))
                    {
                        string notiID = Guid.NewGuid().ToString();
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = title,
                            Content = content,
                            Type = (int)NotificationsConstants.Type.System,
                            RefID = session.ID,
                            Time = DateTime.Now,
                            From = "System",
                            To = user.ID,
                            UniqueKey = FunctionConstants.SettingsMaintenance
                        };
                        notificationCreateJS.Add(objNoti);


                        NotificationCreateJS objSendNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = title,
                            Content = content,
                            Type = (int)NotificationsConstants.Type.System,
                            RefID = session.ID,
                            Time = DateTime.Now,
                            From = "System",
                            To = null,
                            UniqueKey = FunctionConstants.SettingsMaintenance
                        };
                        // Gửi thông báo
                        _iSignalRHelperService.SendSingleNotification(user.ID, objSendNoti);
                    }
                }

                _iNotificationService.CreateBatch(notificationCreateJS);

                _iMaintenanceJobsService.Cancel(session.ID, (int)MaintenanceConstants.Type.NotifyBeforeStartTime);

                _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.SettingsMaintenance, ActionConstants.Update), LogActionConstants.Content.SettingMaintenance.Finish(userId, finishJS.SessionID), DateTime.Now, HttpContext, finishJS.SessionID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this,
                    message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.FinishSuccessfully, headerLanguage),
                    data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Gia hạn phiên bảo trì
        /// </summary>
        [HttpPut("ExtendMaintenance")]
        [Authorize(FunctionConstants.SettingsMaintenance, ActionConstants.Edit)]
        public IActionResult ExtendMaintenance([FromBody] MaintenanceExtendJS updateJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                MaintenanceSessionsModel session = _iMaintenanceSessionsService.GetById(updateJS.ID);
                if (session == null)
                {
                    return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.NotFound, headerLanguage),
                            data: resultJs);
                }

                DateTime originalEndTime = session.StartTime.Value;

                if (session.CreatedBy != userId)
                {
                    return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.NotUserRole, headerLanguage),
                            data: resultJs);
                }

                if (session.IsFinished)
                {
                    return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.CannotUpdateFinished, headerLanguage),
                            data: resultJs);
                }

                if (updateJS.EndTime <= DateTime.Now)
                {
                    return ResponseServerExtension.Failure(this,
                        message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.EndTimeMustBeGreaterNow, headerLanguage),
                        data: resultJs);
                }

                if (session.StartTime >= updateJS.EndTime)
                {
                    return ResponseServerExtension.Failure(this,
                        message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.StartTimeMoreThanEndTime, headerLanguage),
                        data: resultJs);
                }

                bool exec = _iMaintenanceSessionsService.ExtendMaintenanceSession(updateJS.ID, userId, updateJS.EndTime, updateJS.ExtendReason);

                if (!exec)
                {
                    return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.ExtendFailure, headerLanguage),
                            data: resultJs);
                }

                // notification
                List<UserModel> usersAll = _iCore2Context.Query<UserModel>(
                    "EXEC SP_GetListUserDropdownWithInfo @FullRole",
                    new { FullRole = 1 }
                    ).ToList();

                string dateOldPart = originalEndTime.ToString("dd/MM/yyyy");
                string timeOldPart = originalEndTime.ToString("HH:mm");
                string dateNewPart = updateJS.EndTime.ToString("dd/MM/yyyy");
                string timeNewPart = updateJS.EndTime.ToString("HH:mm");
                string title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.MaintenanceExtendTitle);
                string content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.MaintenanceExtendContent)
                    .Replace("{0}", $"{dateOldPart} {timeOldPart}")
                    .Replace("{1}", $"{dateNewPart} {timeNewPart}");
                List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                List<string> listUser = new List<string>();

                foreach (var user in usersAll)
                {
                    
                    if (!notificationCreateJS.Any(x => x.To == user.ID))
                    {
                        string notiID = Guid.NewGuid().ToString();
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = title,
                            Content = content,
                            Type = (int)NotificationsConstants.Type.System,
                            RefID = updateJS.ID,
                            Time = DateTime.Now,
                            From = "System",
                            To = user.ID,
                            UniqueKey = FunctionConstants.SettingsMaintenance
                        };

                        notificationCreateJS.Add(objNoti);

                        NotificationCreateJS objSendNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = title,
                            Content = content,
                            Type = (int)NotificationsConstants.Type.System,
                            RefID = updateJS.ID,
                            Time = DateTime.Now,
                            From = "System",
                            To = null,
                            UniqueKey = FunctionConstants.SettingsMaintenance
                        };

                        // Gửi thông báo
                        _iSignalRHelperService.SendSingleNotification(user.ID, objSendNoti);
                    }
                }

                _iNotificationService.CreateBatch(notificationCreateJS);

                // job
                var request = HttpContext.Request;
                var token = request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
                _iMaintenanceJobsService.Cancel(updateJS.ID, (int)MaintenanceConstants.Type.ScheduleFinish);
                _iMaintenanceJobsService.ScheduleFinishMaintenance(updateJS.ID, updateJS.EndTime, token);
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this,
                    message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.ExtendSuccessfully, headerLanguage),
                    data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Danh sách các phiên bảo trì đã chạy
        /// </summary>
        [HttpGet("ListHistory")]
        [Authorize(FunctionConstants.SettingsMaintenance, ActionConstants.View)]
        public IActionResult ListHistory(int page = 1, int pageSize = 10)
        {
            try
            {
                page = page > 1 ? page : 1;
                pageSize = pageSize > 1 ? pageSize : PageSizeConstants.MAINTENANCE;

                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                Tuple<List<MaintenanceSessionsModel>, int> data = _iMaintenanceSessionsService.ListHistoryMaintenance(page, pageSize);

                List<MaintenanceSessionsModel> list = data.Item1;
                int total = data.Item2;

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    list,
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
        /// Cho phép tài khoản vào hệ thống khi bảo trì
        /// </summary>
        [HttpPut("AllowedUser")]
        [Authorize(FunctionConstants.SettingsMaintenance, ActionConstants.Edit)]
        public IActionResult AllowedUser([FromBody] MainTenanceAllowedUserJS updateJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userId = CurrentUser.UserID;

                if (!updateJS.AllowedUsers.Any())
                {
                    return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.UserListEmpty, headerLanguage),
                            data: resultJs);
                }

                bool exec = _iMaintenanceSessionsService.AllowedUser(updateJS.AllowedUsers, userId);

                if (!exec)
                {
                    return ResponseServerExtension.Failure(this,
                        message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.AllowedFailure, headerLanguage),
                        data: resultJs);
                }
                //MaintenanceSessionsModel checkActive = _iMaintenanceSessionsService.GetMaintenanceActive();
                //if (checkActive != null) 
                //{
                //    foreach (string u in updateJS.AllowedUsers)
                //    {
                //        AllowedUserJS item = new AllowedUserJS()
                //        {
                //            Id = u,
                //            IsEnabled = true
                //        };
                //        _disableOrEnableUser(item);
                //    }
                //}

                return ResponseServerExtension.Success(this,
                    message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.AllowedSuccessfully, headerLanguage),
                    data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Không cho phép user vào hệ thống khi bảo trì
        /// </summary>
        [HttpPut("DeleteAllowedUser")]
        [Authorize(FunctionConstants.SettingsMaintenance, ActionConstants.Delete)]
        public IActionResult DeleteAllowedUser([FromBody] MainTenanceAllowedUserJS updateJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userId = CurrentUser.UserID;

                if (!updateJS.AllowedUsers.Any())
                {
                    return ResponseServerExtension.Failure(this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.UserListEmpty, headerLanguage),
                            data: resultJs);
                }

                bool exec = _iMaintenanceSessionsService.DeletedUser(updateJS.AllowedUsers);

                if (!exec)
                {
                    return ResponseServerExtension.Failure(this,
                        message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.DeletedUserFailure, headerLanguage),
                        data: resultJs);
                }
                //MaintenanceSessionsModel checkActive = _iMaintenanceSessionsService.GetMaintenanceActive();
                //if (checkActive != null)
                //{
                //    foreach (string u in updateJS.AllowedUsers)
                //    {
                //        AllowedUserJS item = new AllowedUserJS()
                //        {
                //            Id = u,
                //            IsEnabled = false
                //        };
                //        _disableOrEnableUser(item);
                //    }
                //}

                return ResponseServerExtension.Success(this,
                    message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Maintenances.DeletedUserSuccessfully, headerLanguage),
                    data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Danh sách các phiên bảo trì đã chạy
        /// </summary>
        [HttpGet("GetAllowedUser")]
        [Authorize(FunctionConstants.SettingsMaintenance, ActionConstants.View)]
        public IActionResult GetAllowedUser()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<UserModel> users = _iMaintenanceAllowdUsersService.listUsers();

                resultJs.data = new
                {
                    users
                };

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Danh sách các phiên bảo trì đã chạy
        /// </summary>
        [HttpGet("GetAllowedUserById")]
        public IActionResult GetAllowedUserById(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                MaintenanceAllowedUsersModel user = _iMaintenanceAllowdUsersService.GetAllowedById(id);

                resultJs.data = new
                {
                    user
                };

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Danh sách các phiên bảo trì đã chạy
        /// </summary>
        [HttpGet("GetCountDown")]
        public IActionResult GetCountDown()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                MaintenanceSessionsModel session = _iMaintenanceSessionsService.GetCountDownTrue();


                resultJs.data = new
                {
                    session
                };

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        private void _saveDisable(bool active)
        {
            // Lấy danh sách allowed
            List<MaintenanceAllowedUsersModel> allowedUser = _iMaintenanceAllowdUsersService.getListAllowed();

            List<UserModel> notAllowedUsers = new List<UserModel>();

            if (allowedUser.Any())
            {
                List<UserModel> usersAll = _iCore2Context.Query<UserModel>(
                    "EXEC SP_GetListUserDropdownWithInfo @FullRole",
                    new { FullRole = 1 }
                    ).ToList();

                var allowedIds = allowedUser.Select(x => x.UserID).ToHashSet();

                notAllowedUsers = usersAll
                    .Where(u => !allowedIds.Contains(u.ID))
                    .ToList();

                foreach (UserModel u in notAllowedUsers)
                {
                    AllowedUserJS obj = new AllowedUserJS
                    {
                        Id = u.ID,
                        IsEnabled = active
                    };
                    _disableOrEnableUser(obj);
                }
            }
            else
            {
                notAllowedUsers = _iCore2Context.Query<UserModel>(
                    "EXEC SP_GetListUserDropdownWithInfo @FullRole",
                    new { FullRole = 1 }
                ).ToList();

                foreach (UserModel u in notAllowedUsers)
                {
                    AllowedUserJS obj = new AllowedUserJS
                    {
                        Id = u.ID,
                        IsEnabled = active
                    };
                    _disableOrEnableUser(obj);
                }
            }
        }

        private async void _disableOrEnableUser(AllowedUserJS obj)
        {
            var request = HttpContext.Request;
            var token = request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            await _iMaintenanceSessionsService.DisableOrEnableUserAsync(obj, token);
        }
    }
}