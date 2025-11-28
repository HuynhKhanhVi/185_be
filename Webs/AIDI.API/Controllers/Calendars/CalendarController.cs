using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.CloudCDNs;
using AIDI.Core.Extensions;
using AIDI.Core.Filters;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Assets;
using AIDI.Core.Services.CalendarFiles;
using AIDI.Core.Services.CalendarJobs;
using AIDI.Core.Services.CalendarJoins;
using AIDI.Core.Services.Calendars;
using AIDI.Core.Services.Fields;
using AIDI.Core.Services.Notifications;
using AIDI.Core.Services.Roles;
using AIDI.Core.Services.Settings;
using AIDI.Core.Services.Staffs;
using AIDI.Core.Services.UserConcurrentlies;
using AIDI.Core.Services.Users;
using AIDI.Core.SignalR;
using AIDI.Core.Utils;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Calendars;
using AIDI.JS.CloudCDNs;
using AIDI.JS.Notifications;
using AIDI.JS.Tasks;
using AIDI.Model.Config;
using AIDI.Model.Databases.CalendarFiles;
using AIDI.Model.Databases.CalendarJoins;
using AIDI.Model.Databases.Calendars;
using AIDI.Model.Databases.Settings;
using AIDI.Model.Databases.UserConcurrentlies;
using AIDI.Model.Databases.Users;
using AIDI.Model.Systems.CloudCDNs;
using AIDI.ViewModel.Staffs;
using IdentityServer4.Test;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySqlX.XDevAPI.Relational;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AIDI.API.Controllers.Calendars
{
    public class CalendarController : CMSController
    {
        private ICore2Context _iCore2Context;
        private IUserService _iUserService;
        private ILogActionService _iLogActionService;
        private IWebHostEnvironment _iWebHostEnvironment;
        private ICalendarService _iCalendarService;
        private ICalendarFileService _iCalendarFileService;
        private ICalendarJoinService _iCalendarJoinService;
        private IUserConcurrentlyService _iUserConcurrentlyService;
        private IStaffService _iStaffService;
        private ISettingService _iSettingService;
        private IAlertService _iAlertService;
        private ICloudCDNUploadQueueService _iCloudCDNUploadQueueService;
        private IRoleService _iRoleService;
        private ISettingNotificationService _iSettingNotificationService;
        private INotificationService _iNotificationService;
        private ISignalRHelperService _iSignalRHelperService;
        private ICalendarJobService _iCalendarJobService;

        public CalendarController(IHttpContextAccessor accessor, 
            ICore2Context iCore2Context, IUserService iUserService, 
            ILogActionService iLogActionService, IWebHostEnvironment iWebHostEnvironment, 
            ICalendarService iCalendarService, ICalendarFileService iCalendarFileService, 
            ICalendarJoinService iCalendarJoinService, IUserConcurrentlyService iUserConcurrentlyService, 
            IStaffService iStaffService, ISettingService iSettingService, IAlertService iAlertService, 
            ICloudCDNUploadQueueService iCloudCDNUploadQueueService, IRoleService iRoleService, ISettingNotificationService iSettingNotificationService,
            INotificationService iNotificationService,
            ISignalRHelperService iSignalRHelperService,
            ICalendarJobService iCalendarJobService
        ) : base(accessor)
        {
            _iCore2Context = iCore2Context;
            _iUserService = iUserService;
            _iLogActionService = iLogActionService;
            _iWebHostEnvironment = iWebHostEnvironment;
            _iCalendarService = iCalendarService;
            _iCalendarFileService = iCalendarFileService;
            _iCalendarJoinService = iCalendarJoinService;
            _iUserConcurrentlyService = iUserConcurrentlyService;
            _iStaffService = iStaffService;
            _iSettingService = iSettingService;
            _iAlertService = iAlertService;
            _iCloudCDNUploadQueueService = iCloudCDNUploadQueueService;
            _iRoleService = iRoleService;
            _iSettingNotificationService = iSettingNotificationService;
            _iNotificationService = iNotificationService;
            _iSignalRHelperService = iSignalRHelperService;
            _iCalendarJobService = iCalendarJobService;
        }
        int Version = (int)CalendarConstants.Version.Verion_1;
        /// <summary>
        /// Xóa lịch
        /// </summary>
        [HttpPost("Delete")]
        [Authorize(FunctionConstants.Calendar, ActionConstants.Delete)]
        public IActionResult Delete(CalendarActionJS calendarJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userID = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                CalendarModel calendar = _iCalendarService.GetById(calendarJS.ID);

                if (calendar == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.NotExist, headerLanguage), data: resultJs);
                }

                if (calendar.IsLocked) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.CalendarIsLocked, headerLanguage), data: resultJs);
                }

                if (calendar.CreatedBy != userID)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.UserNotRole, headerLanguage), data: resultJs);
                }

                // setting delete
                SettingsNotification settings = _iSettingNotificationService.GetSettingByKey(SettingsNotificationConstants.Keys.DeleteCalendarBeforeMinutes);

                if (settings != null) 
                {
                    int settingMinutes = int.Parse(settings.Value);

                    bool notCanDelete = calendar.FromTime.HasValue &&
                          DateTime.Now >= calendar.FromTime.Value.AddMinutes(-settingMinutes);

                    if (notCanDelete)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.CannotDelete, headerLanguage), data: resultJs);
                    }
                }

                List<CalendarJoinModel> calendarJoin = _iCalendarJoinService.GetByCalendarsUser(calendarJS.ID, userID); // Fix Version

                if (calendarJoin.Count > 0 || calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.DeleteFailure, headerLanguage), data: resultJs);
                }

                bool execute = _iCalendarService.DeleteById(calendarJS.ID);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.DeleteFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.Calendar, ActionConstants.Delete), LogActionConstants.Content.Calendar.Delete(userID, calendarJS.ID), DateTime.Now, HttpContext, calendarJS.ID);

                List<int> types = new List<int>
                {
                    (int)CalendarJobsConstants.Type.AutoRejectUnconfirmedUsers,
                    (int)CalendarJobsConstants.Type.LockEventAfterEndDate,
                    (int)CalendarJobsConstants.Type.NotifyUpcomingEvents,
                    (int)CalendarJobsConstants.Type.NotifyStartEvents,
                };

                _iCalendarJobService.CancelJob(calendarJS.ID, types);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.DeleteSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Chấp nhận tham gia
        /// </summary>
        [HttpPut("Accept")]
        [ValidateModel]
        [Authorize(FunctionConstants.Calendar, ActionConstants.Edit)]
        public IActionResult Accept([FromBody] CalendarActionJS acceptCalendarJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string roleName = _iRoleService.GetRoleNameByUserID(userId);

                CalendarModel calendar = _iCalendarService.GetById(acceptCalendarJS.ID);

                if (calendar == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.NotExist, headerLanguage), data: resultJs);
                }

                if (calendar.IsLocked)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.CalendarIsLocked, headerLanguage), data: resultJs);
                }

                if (calendar.IsCanceled)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.EventCanceled, headerLanguage), data: resultJs);
                }

                if (DateTime.Now >= calendar.FromTime.Value)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.FromTimeAcceptOutOfDate, headerLanguage), data: resultJs);
                }

                CalendarJoinModel calendarJoin = _iCalendarJoinService.GetByCalendarUser(acceptCalendarJS.ID, userId); // fix version

                if (calendarJoin == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.UserNotExistCalendar, headerLanguage), data: resultJs);
                }

                if (calendarJoin.RefuseDated.HasValue && !calendarJoin.AcceptDated.HasValue)
                {
                    SettingsNotification settings = _iSettingNotificationService.GetSettingByKey(SettingsNotificationConstants.Keys.ChangeConfirmCalendarBeforeMinutes);
                    if (settings != null) 
                    {
                        int settingMinutes = int.Parse(settings.Value);

                        bool canEdit = DateTime.Now <= calendar.FromTime.Value.AddMinutes(-settingMinutes);

                        if (!canEdit)
                        {
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.CannotUpdate, headerLanguage), data: resultJs);
                        }
                    }
                }

                if (calendarJoin.RefuseDated.HasValue && calendarJoin.AcceptDated.HasValue) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.OutOfTurn, headerLanguage), data: resultJs);
                }

                if (calendarJoin.AcceptType == (int)CalendarJoinConstants.AcceptTypes.Accept)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.UserAccepted, headerLanguage), data: resultJs);
                }

                bool execute = _iCalendarJoinService.Accept(acceptCalendarJS.ID, userId);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.AcceptFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.Calendar, ActionConstants.Calendar.Accept), LogActionConstants.Content.Calendar.Accept(userId, acceptCalendarJS.ID), DateTime.Now, HttpContext, acceptCalendarJS.ID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                if (resultJs.status == (int)ResponseServerStatusCodeConstants.Success && calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                {
                    List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                    UserModel user = _iUserService.Get(userId);
                    string type = calendar.Type == (int)CalendarConstants.Types.Meeting ? "họp" : calendar.Type == (int)CalendarConstants.Types.Collaborate ? "công tác" : "khác";
                    string content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAcceptContent, headerLanguage)
                        .Replace("{0}", $"{user.FullName}")
                        .Replace("{1}", $"{type}")
                        .Replace("{2}", $"{calendar.Name}")
                        .Replace("{3}", $"{calendar.FromTime?.ToString("HH:mm dd/MM/yyyy")}");
                    string notiID = Guid.NewGuid().ToString();
                    NotificationCreateJS objNoti = new NotificationCreateJS
                    {
                        ID = notiID,
                        Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                        Content = content,
                        Type = (int)NotificationsConstants.Type.Calendar,
                        RefID = calendar.ID,
                        Time = DateTime.Now,
                        From = userId,
                        To = calendar.CreatedBy,
                        UniqueKey = FunctionConstants.Calendar
                    };

                    notificationCreateJS.Add(objNoti);

                    NotificationCreateJS objSendNoti = new NotificationCreateJS
                    {
                        ID = notiID,
                        Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                        Content = content,
                        Type = (int)NotificationsConstants.Type.Calendar,
                        RefID = calendar.ID,
                        Time = DateTime.Now,
                        From = CurrentUser.UserID,
                        To = null,
                        UniqueKey = FunctionConstants.Calendar
                    };

                    _iNotificationService.CreateBatch(notificationCreateJS);
                    // Gửi thông báo
                    _iSignalRHelperService.SendSingleNotification(calendar.CreatedBy, objSendNoti);
                }

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.AcceptSuccessfully, headerLanguage), data: resultJs); ;
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Từ chối tham gia
        /// </summary>
        [HttpPut("Refuse")]
        [ValidateModel]
        [Authorize(FunctionConstants.Calendar, ActionConstants.Edit)]
        public IActionResult  Refuse([FromBody] RefuseCalendarJS refuseCalendarJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string roleName = _iRoleService.GetRoleNameByUserID(userId);

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                CalendarModel calendar = _iCalendarService.GetById(refuseCalendarJS.ID);

                if (calendar == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.NotExist, headerLanguage), data: resultJs);
                }

                if (calendar.IsLocked)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.CalendarIsLocked, headerLanguage), data: resultJs);
                }

                if (calendar.IsCanceled)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.EventCanceled, headerLanguage), data: resultJs);
                }

                if (DateTime.Now >= calendar.FromTime.Value)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.FromTimeAcceptOutOfDate, headerLanguage), data: resultJs);
                }

                CalendarJoinModel calendarJoin = _iCalendarJoinService.GetByCalendarUser(refuseCalendarJS.ID, userId); // fix version

                if (calendarJoin == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.UserNotExistCalendar, headerLanguage), data: resultJs);
                }

                if (calendarJoin.AcceptDated.HasValue && !calendarJoin.RefuseDated.HasValue) 
                {
                    SettingsNotification settings = _iSettingNotificationService.GetSettingByKey(SettingsNotificationConstants.Keys.ChangeConfirmCalendarBeforeMinutes);

                    if (settings != null)
                    {
                        int settingMinutes = int.Parse(settings.Value);

                        bool canEdit = DateTime.Now <= calendar.FromTime.Value.AddMinutes(-settingMinutes);

                        if (!canEdit)
                        {
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.CannotUpdate, headerLanguage), data: resultJs);
                        }
                    }
                }

                if (calendarJoin.RefuseDated.HasValue && calendarJoin.AcceptDated.HasValue)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.OutOfTurn, headerLanguage), data: resultJs);
                }

                if (calendarJoin.AcceptType == (int)CalendarJoinConstants.AcceptTypes.Refuse)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.UserRefused, headerLanguage), data: resultJs);
                }

                bool execute = _iCalendarJoinService.Refuse(refuseCalendarJS.ID, userId, refuseCalendarJS.RefuseContent); // fix version

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.RefuseFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.Calendar, ActionConstants.Calendar.Refuse), LogActionConstants.Content.Calendar.Refuse(userId, refuseCalendarJS.ID), DateTime.Now, HttpContext, refuseCalendarJS.ID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                if (resultJs.status == (int)ResponseServerStatusCodeConstants.Success && calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                {
                    List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                    UserModel user = _iUserService.Get(userId);
                    string type = calendar.Type == (int)CalendarConstants.Types.Meeting ? "họp" : calendar.Type == (int)CalendarConstants.Types.Collaborate ? "Công tác" : "Khác";
                    string content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarRefuseContent, headerLanguage)
                        .Replace("{0}", $"{user.FullName}")
                        .Replace("{1}", $"{type}")
                        .Replace("{2}", $"{calendar.Name}")
                        .Replace("{3}", $"{calendar.FromTime?.ToString("HH:mm dd/MM/yyyy")}");
                    string notiID = Guid.NewGuid().ToString();
                    NotificationCreateJS objNoti = new NotificationCreateJS
                    {
                        ID = notiID,
                        Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                        Content = content,
                        Type = (int)NotificationsConstants.Type.Calendar,
                        RefID = calendar.ID,
                        Time = DateTime.Now,
                        From = userId,
                        To = calendar.CreatedBy,
                        UniqueKey = FunctionConstants.Calendar
                    };

                    notificationCreateJS.Add(objNoti);

                    NotificationCreateJS objSendNoti = new NotificationCreateJS
                    {
                        ID = notiID,
                        Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                        Content = content,
                        Type = (int)NotificationsConstants.Type.Calendar,
                        RefID = calendar.ID,
                        Time = DateTime.Now,
                        From = CurrentUser.UserID,
                        To = null,
                        UniqueKey = FunctionConstants.Calendar
                    };

                    _iNotificationService.CreateBatch(notificationCreateJS);
                    // Gửi thông báo
                    _iSignalRHelperService.SendSingleNotification(calendar.CreatedBy, objSendNoti);
                }

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.RefuseSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Hoàn tác hủy lịch
        /// </summary>
        [HttpPatch("UndoCancel")]
        [ValidateModel]
        [Authorize(FunctionConstants.Calendar, ActionConstants.Edit)]
        public IActionResult UndoCancel([FromBody] CalendarActionJS calendarJS) 
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userID = CurrentUser.UserID;

                string calendarId = calendarJS.ID;

                string roleName = _iRoleService.GetRoleNameByUserID(userID);

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                CalendarModel calendar = _iCalendarService.GetById(calendarJS.ID);

                if (calendar == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.NotExist, headerLanguage), data: resultJs);
                }

                if (calendar.IsLocked)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.CalendarIsLocked, headerLanguage), data: resultJs);
                }

                if (calendar.CreatedBy != userID)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.UserNotRole, headerLanguage), data: resultJs);
                }

                if (calendar.CancelUndoDate.HasValue) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.CanceledUndo, headerLanguage), data: resultJs);
                }

                SettingsNotification undoSetting = _iSettingNotificationService.GetSettingByKey(SettingsNotificationConstants.Keys.UndoCalendarBeforeMinutes);
                if (undoSetting != null)
                {
                    int undoMinutes = int.Parse(undoSetting.Value);
                    DateTime now = DateTime.Now;
                    DateTime startTime = calendar.FromTime.Value;

                    bool canUndo = now <= startTime.AddMinutes(-undoMinutes);

                    if (!canUndo)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.NotCancelUndo, headerLanguage).Replace("{0}", undoMinutes.ToString()), data: resultJs);
                    }
                }
                
                bool execute = _iCalendarService.CancelUndo(calendarJS);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.NotCancelFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.Calendar, ActionConstants.Calendar.CancelUndo), LogActionConstants.Content.Calendar.CancelUndo(userID, calendarJS.ID), DateTime.Now, HttpContext, calendarJS.ID);
                // Cron Job
                if (calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                {
                    List<CalendarJoinModel> listCalendarJoin = _iCalendarJoinService.GetByCalendar(calendarJS.ID);
                    if (listCalendarJoin.Count > 1 || (listCalendarJoin.Count == 1 && listCalendarJoin[0].UserID == userID))
                    {
                        _iCalendarJobService.AutoRejectUnconfirmedUsers(calendarId, calendar.FromTime.Value, Version);
                    }
                    _iCalendarJobService.LockEventAfterEndDate(calendarId, calendar.ToTime.Value);
                }
                _iCalendarJobService.NotifyUpcomingEvents(calendarId, calendar.FromTime.Value, Version);
                _iCalendarJobService.NotifyStartEvents(calendarId, calendar.FromTime.Value, Version);
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                if (resultJs.status == (int)ResponseServerStatusCodeConstants.Success && calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                {
                    List<CalendarJoinModel> calendarJoinModels = _iCalendarJoinService.GetByCalendar(calendarId);
                    List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                    foreach (CalendarJoinModel item in calendarJoinModels)
                    {
                        string notiID = Guid.NewGuid().ToString();
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarUndoCancelContent, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{calendar.Name}"),
                            Type = (int)NotificationsConstants.Type.Calendar,
                            RefID = calendarId,
                            Time = DateTime.Now,
                            From = userID,
                            To = item.UserID,
                            UniqueKey = FunctionConstants.Calendar
                        };

                        if (!notificationCreateJS.Any(x => x.To == item.UserID))
                        {
                            notificationCreateJS.Add(objNoti);
                        }

                        NotificationCreateJS objSendNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarUndoCancelContent, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{calendar.Name}"),
                            Type = (int)NotificationsConstants.Type.Calendar,
                            RefID = calendarId,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = FunctionConstants.Calendar
                        };

                        // Gửi thông báo
                        _iSignalRHelperService.SendSingleNotification(item.UserID, objSendNoti);
                    }

                    _iNotificationService.CreateBatch(notificationCreateJS);
                }

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.CalendarIsCanceled, headerLanguage), data: resultJs);

            }
            catch (Exception ex) 
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Hủy sự kiện
        /// </summary>
        [HttpPatch("Cancel")]
        [ValidateModel]
        [Authorize(FunctionConstants.Calendar, ActionConstants.Edit)]
        public IActionResult Cancel([FromBody] CancelCalendarJS calendarJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userID = CurrentUser.UserID;

                string roleName = _iRoleService.GetRoleNameByUserID(userID);

                string calendarId = calendarJS.ID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                CalendarModel calendar = _iCalendarService.GetById(calendarJS.ID);

                if (calendar == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.NotExist, headerLanguage), data: resultJs);
                }

                if (calendar.IsLocked)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.CalendarIsLocked, headerLanguage), data: resultJs);
                }

                if (calendar.CreatedBy != userID)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.UserNotRole, headerLanguage), data: resultJs);
                }

                // setting cancel
                SettingsNotification settings = _iSettingNotificationService.GetSettingByKey(SettingsNotificationConstants.Keys.CancelCalendarAfterMinutes);

                if (settings != null) 
                {
                    int settingMinutes = int.Parse(settings.Value);

                    bool notCanCancel = DateTime.Now >= calendar.FromTime.Value.AddMinutes(settingMinutes);

                    if (notCanCancel)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.CannotCancel, headerLanguage), data: resultJs);
                    }
                }

                bool execute = _iCalendarService.Cancel(calendarJS);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.CalendarNotCancel, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.Calendar, ActionConstants.Calendar.Cancel), LogActionConstants.Content.Calendar.Cancel(userID, calendarJS.ID), DateTime.Now, HttpContext, calendarJS.ID);

                List<int> types = new List<int>
                {
                    (int)CalendarJobsConstants.Type.AutoRejectUnconfirmedUsers,
                    (int)CalendarJobsConstants.Type.LockEventAfterEndDate,
                    (int)CalendarJobsConstants.Type.NotifyUpcomingEvents,
                    (int)CalendarJobsConstants.Type.NotifyStartEvents,
                };

                _iCalendarJobService.CancelJob(calendarJS.ID, types);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                if (resultJs.status == (int)ResponseServerStatusCodeConstants.Success && calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                {
                    List<CalendarJoinModel> calendarJoinModels = _iCalendarJoinService.GetByCalendar(calendarId);
                    List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();

                    foreach (CalendarJoinModel item in calendarJoinModels)
                    {

                        string notiID = Guid.NewGuid().ToString();
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarCancelContent, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{calendar.Name}"),
                            Type = (int)NotificationsConstants.Type.Calendar,
                            RefID = calendarId,
                            Time = DateTime.Now,
                            From = userID,
                            To = item.UserID,
                            UniqueKey = FunctionConstants.Calendar
                        };

                        if (!notificationCreateJS.Any(x => x.To == item.UserID))
                        {
                            notificationCreateJS.Add(objNoti);
                        }

                        NotificationCreateJS objSendNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarCancelContent, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{calendar.Name}"),
                            Type = (int)NotificationsConstants.Type.Calendar,
                            RefID = calendarId,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = FunctionConstants.Calendar
                        };

                        // Gửi thông báo
                        _iSignalRHelperService.SendSingleNotification(item.UserID, objSendNoti);
                    }

                    _iNotificationService.CreateBatch(notificationCreateJS);
                }
                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.CalendarIsCanceled, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Khóa sự kiện
        /// </summary>
        [HttpPatch("Lock")]
        [ValidateModel]
        [Authorize(FunctionConstants.Calendar, ActionConstants.Edit)]
        public IActionResult Lock([FromBody] CalendarActionJS calendarJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userID = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                CalendarModel calendar = _iCalendarService.Get(calendarJS.ID);

                if (calendar == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.NotExist, headerLanguage), data: resultJs);
                }

                // setting lock
                if (calendar.CreatedBy != userID)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.UserNotRole, headerLanguage), data: resultJs);
                }

                SettingsNotification settings = _iSettingNotificationService.GetSettingByKey(SettingsNotificationConstants.Keys.LockCalendarAfterDays);
                if (settings != null)
                {
                    int settingDays = int.Parse(settings.Value);

                    DateTime now = DateTime.Now;
                    DateTime endTime = calendar.ToTime ?? now;

                    bool isAllowToLock = endTime <= now && (settingDays <= 0 || now <= endTime.AddDays(settingDays));

                    if (!isAllowToLock)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.CannotLock, headerLanguage), data: resultJs);
                    }
                }

                bool execute = _iCalendarService.Lock(calendarJS);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.LockFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.Calendar, ActionConstants.Calendar.Lock), LogActionConstants.Content.Calendar.Lock(userID, calendarJS.ID), DateTime.Now, HttpContext, calendarJS.ID);

                List<int> types = new List<int>
                {
                    (int)CalendarJobsConstants.Type.AutoRejectUnconfirmedUsers,
                    (int)CalendarJobsConstants.Type.LockEventAfterEndDate,
                    (int)CalendarJobsConstants.Type.NotifyUpcomingEvents,
                    (int)CalendarJobsConstants.Type.NotifyStartEvents,
                };

                _iCalendarJobService.CancelJob(calendarJS.ID, types);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.LockSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Thay đổi thời gian tham gia
        /// </summary>
        [HttpPatch("ChangeEventTime")]
        [ValidateModel]
        [Authorize(FunctionConstants.Calendar, ActionConstants.Edit)]
        public IActionResult ChangeEventTime([FromBody] UpdateTimeEventCalendarJS updateTimeEventCalendarJS) 
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userID = CurrentUser.UserID;
                string roleName = _iRoleService.GetRoleNameByUserID(userID);
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string calendarId = updateTimeEventCalendarJS.ID;

                CalendarModel calendar = _iCalendarService.GetById(calendarId);

                if (calendar == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.NotExist, headerLanguage), data: resultJs);
                }

                if (calendar.IsLocked)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.CalendarIsLocked, headerLanguage), data: resultJs);
                }

                if (calendar.IsCanceled)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.EventCanceled, headerLanguage), data: resultJs);
                }

                // Check events from time
                if (DateTime.Now >= calendar.FromTime.Value)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.FromEventTimeOutOfDate, headerLanguage), data: resultJs);
                }

                if (updateTimeEventCalendarJS.FromTime > updateTimeEventCalendarJS.ToTime)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.FromTimeThanToTime, headerLanguage), data: resultJs);
                }

                if (updateTimeEventCalendarJS.FromTime < DateTime.Now)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.FromTimeCannotUpdateEventTime, headerLanguage), data: resultJs);
                }

                bool execute = _iCalendarService.UpdateEventTime(calendarId, updateTimeEventCalendarJS.FromTime.ToString(), updateTimeEventCalendarJS.ToTime.ToString(), userID);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.UpdateEventTimeFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.Calendar, ActionConstants.Calendar.UpdateEventTime), LogActionConstants.Content.Calendar.Update(userID, calendarId), DateTime.Now, HttpContext, calendarId);
                List<int> types = new List<int>
                {
                    (int)CalendarJobsConstants.Type.AutoRejectUnconfirmedUsers,
                    (int)CalendarJobsConstants.Type.LockEventAfterEndDate,
                    (int)CalendarJobsConstants.Type.NotifyUpcomingEvents,
                    (int)CalendarJobsConstants.Type.NotifyStartEvents,
                };

                _iCalendarJobService.CancelJob(calendarId, types);
                // Cron Job
                if (calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                {
                    List<CalendarJoinModel> listCalendarJoin = _iCalendarJoinService.GetByCalendar(updateTimeEventCalendarJS.ID);
                    if (listCalendarJoin.Count > 1 || (listCalendarJoin.Count == 1 && listCalendarJoin[0].UserID == userID))
                    {
                        _iCalendarJobService.AutoRejectUnconfirmedUsers(calendarId, updateTimeEventCalendarJS.FromTime, Version);
                    }
                    _iCalendarJobService.LockEventAfterEndDate(calendarId, updateTimeEventCalendarJS.ToTime);
                }
                _iCalendarJobService.NotifyUpcomingEvents(calendarId, updateTimeEventCalendarJS.FromTime, Version);
                _iCalendarJobService.NotifyStartEvents(calendarId, updateTimeEventCalendarJS.FromTime, Version);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                if (resultJs.status == (int)ResponseServerStatusCodeConstants.Success && calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                {
                    List<CalendarJoinModel> calendarJoinModels = _iCalendarJoinService.GetByCalendar(calendarId); // fix version
                    List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                    List<string> listUser = new List<string>();

                    foreach (CalendarJoinModel item in calendarJoinModels)
                    {
                        string notiID = Guid.NewGuid().ToString();

                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarChangeTimeContent, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{calendar.Name}"),
                            Type = (int)NotificationsConstants.Type.Calendar,
                            RefID = calendarId,
                            Time = DateTime.Now,
                            From = userID,
                            To = item.UserID,
                            UniqueKey = FunctionConstants.Calendar
                        };

                        if (!notificationCreateJS.Any(x => x.To == item.UserID))
                        {
                            notificationCreateJS.Add(objNoti);
                        }

                        NotificationCreateJS objSendNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarChangeTimeContent, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{calendar.Name}"),
                            Type = (int)NotificationsConstants.Type.Calendar,
                            RefID = calendarId,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = FunctionConstants.Calendar
                        };

                        // Gửi thông báo
                        _iSignalRHelperService.SendSingleNotification(item.UserID, objSendNoti);
                    }

                    

                    _iNotificationService.CreateBatch(notificationCreateJS);
                }

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.UpdateEventTimeSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex) 
            { 
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Lấy chi tiết lịch
        /// </summary>
        [HttpGet("Detail")]
        [Authorize(FunctionConstants.Calendar, ActionConstants.View)]
        public IActionResult Detail(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                CalendarModel calendar = _iCalendarService.GetById(id);

                List<CalendarFileModel> calendarFiles = new List<CalendarFileModel>();

                List<CalendarJoinModel> calendarJoins = new List<CalendarJoinModel>();

                List<CalendarJoinModel> calendarJoineds = new List<CalendarJoinModel>();

                List<CalendarJoinModel> calendarRefuses = new List<CalendarJoinModel>();

                List<CalendarJoinModel> calendarNotYets = new List<CalendarJoinModel>();

                List<CalendarJoinModel> departmentsJoin = new List<CalendarJoinModel>();

                List<CalendarJoinModel> usersJoin = new List<CalendarJoinModel>();


                StaffViewModel createdBy = null;
                string roleByUser = null;

                int typeUserJoin = 0;
                int typeAccept = 0;
                string refuseContentJoin = "";
                int totalUserJoin = 0;
                bool isHiddenEdit = false;
                bool isHiddenChangeDecision = false;
                bool isHiddenRemove = false;
                bool isTurnOnLock = false;
                bool isHiddenCancel = false;
                bool isHiddenAllButton = false;
                bool isUndoCancel = false;
                bool isHiddenParticipant = false;

                if (calendar != null)
                {
                    if (calendar.IsCanceled) isHiddenAllButton = true;
                    if (calendar.IsLocked) isHiddenAllButton = true;
                    if (calendar.IsDeleted ?? false) isHiddenAllButton = true;

                    calendarFiles = _iCalendarFileService.GetByCalendar(id);

                    calendarJoins = _iCalendarJoinService.GetByCalendar(id);

                    totalUserJoin = calendarJoins.Count;

                    createdBy = _iStaffService.GetDetailByUser(calendar.CreatedBy);

                    roleByUser = _iRoleService.GetRoleNameByUserID(calendar.CreatedBy);

                    if (calendar.JoinType == (int)CalendarConstants.JoinTypes.Department) 
                    {
                        departmentsJoin = _iCalendarJoinService.GetDepartmentJoinByCalendar(id, userId);
                    }

                    if (calendar.JoinType == (int)CalendarConstants.JoinTypes.User)
                    {
                        usersJoin = _iCalendarJoinService.GetUserJoinByCalendar(id, userId);
                    }

                    string[] strKeys = new string[]
                        {
                            SettingsNotificationConstants.Keys.DeleteCalendarBeforeMinutes,
                            SettingsNotificationConstants.Keys.LockCalendarAfterDays,
                            SettingsNotificationConstants.Keys.CancelCalendarAfterMinutes,
                            SettingsNotificationConstants.Keys.ChangeConfirmCalendarBeforeMinutes,
                            SettingsNotificationConstants.Keys.UndoCalendarBeforeMinutes,
                        };

                    Dictionary<string, string> settings = _iSettingNotificationService.GetSettingsByMutipleKey(strKeys);
                    var settingDelete = settings.GetValueOrDefault(SettingsNotificationConstants.Keys.DeleteCalendarBeforeMinutes) ?? "0";
                    var settingLock = settings.GetValueOrDefault(SettingsNotificationConstants.Keys.LockCalendarAfterDays) ?? "0";
                    var settingCancel = settings.GetValueOrDefault(SettingsNotificationConstants.Keys.CancelCalendarAfterMinutes) ?? "0";
                    var settingCancelUndo = settings.GetValueOrDefault(SettingsNotificationConstants.Keys.UndoCalendarBeforeMinutes) ?? "0";

                    // parse keys
                    int deleteCalendarBeforeMinutesParse = int.Parse(settingDelete);
                    int lockCalendarAfterDaysParse = int.Parse(settingLock);
                    int cancelCalendarAfterMinutesParse = int.Parse(settingCancel);
                    int cancelUndoCalendarAfterMinutesParse = int.Parse(settingCancelUndo);

                    isHiddenEdit = calendar.ToTime.HasValue && DateTime.Now >= calendar.ToTime.Value.AddDays(lockCalendarAfterDaysParse);
                    calendarJoineds = calendarJoins.Where(p => p.AcceptType == (int)CalendarJoinConstants.AcceptTypes.Accept).ToList();
                    if (userId == calendar.CreatedBy)
                    {
                        calendarRefuses = calendarJoins.Where(p => p.AcceptType == (int)CalendarJoinConstants.AcceptTypes.Refuse).ToList();
                        calendarNotYets = calendarJoins.Where(p => (p.AcceptType ?? (int)CalendarJoinConstants.AcceptTypes.NotYet) == (int)CalendarJoinConstants.AcceptTypes.NotYet).ToList();

                        typeUserJoin = calendar.JoinType == (int)CalendarConstants.JoinTypes.Personal ? 3 : 1;

                        if (!isHiddenAllButton)
                        {
                            isHiddenRemove = (calendar.FromTime.Value - DateTime.Now).TotalMinutes < deleteCalendarBeforeMinutesParse
                                            || calendarJoins.Any(p => p.UserID != null);
                            isTurnOnLock = calendar.ToTime.HasValue &&
                                               DateTime.Now >= calendar.ToTime.Value &&
                                               (lockCalendarAfterDaysParse <= 0 || DateTime.Now < calendar.ToTime.Value.AddDays(lockCalendarAfterDaysParse));
                            isHiddenCancel = DateTime.Now >= calendar.FromTime?.AddMinutes(cancelCalendarAfterMinutesParse);
                        }
                        else
                        {
                            isUndoCancel = !calendar.CancelUndoDate.HasValue && DateTime.Now <= calendar.FromTime?.AddMinutes(-cancelUndoCalendarAfterMinutesParse);
                        }
                    }
                    else
                    {
                        CalendarJoinModel calendarJoin = calendarJoins.FirstOrDefault(p => p.UserID == userId);
                        
                        if (calendarJoin != null)
                        {
                            typeUserJoin = 2;

                            typeAccept = calendarJoin.AcceptType ?? 0;

                            refuseContentJoin = calendarJoin.RefuseContent;

                            isHiddenChangeDecision = calendarJoin.AcceptDated.HasValue && calendarJoin.RefuseDated.HasValue;

                            isHiddenRemove = true;

                            SettingsNotification confirmSettings = _iSettingNotificationService.GetSettingByKey(SettingsNotificationConstants.Keys.ChangeConfirmCalendarBeforeMinutes);
                            bool canConfirm = false;
                            if (confirmSettings != null)
                            {
                                int settingMinutes = int.Parse(confirmSettings.Value);

                                canConfirm = DateTime.Now <= calendar.FromTime.Value.AddMinutes(-settingMinutes);
                            }
                            

                            isHiddenParticipant = !canConfirm;
                        }
                    }
                }

                resultJs.data = new
                {
                    createdBy,
                    calendar,
                    calendarFiles,
                    calendarJoineds,
                    calendarRefuses,
                    calendarNotYets,
                    typeUserJoin,
                    typeAccept,
                    refuseContentJoin,
                    totalUserJoin,
                    roleByUser,
                    isHiddenEdit,
                    departmentsJoin,
                    usersJoin,
                    isHiddenChangeDecision,
                    isHiddenCancel,
                    isTurnOnLock,
                    isHiddenRemove,
                    isHiddenAllButton,
                    isUndoCancel,
                    isHiddenParticipant,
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
        /// Tạo lịch
        /// </summary>
        [HttpPost("Create")]
        [ValidateModel]
        [Authorize(FunctionConstants.Calendar, ActionConstants.Add)]
        public async Task<IActionResult> Create([FromForm] CreateCalendarJS createCalendarJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string userID = CurrentUser.UserID;
                string roleName = _iRoleService.GetRoleNameByUserID(userID);
                string calendarId = Guid.NewGuid().ToString();

                if (createCalendarJS.FromTime > createCalendarJS.ToTime)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.FromTimeThanToTime, headerLanguage), data: resultJs);
                }
                // setting delete
                SettingsNotification settingCalendarMinStartTimeFromNow = _iSettingNotificationService.GetSettingByKey(SettingsNotificationConstants.Keys.CalendarMinStartTimeFromNow);
                SettingsNotification settingCalendarMinEventDurationMinutes = _iSettingNotificationService.GetSettingByKey(SettingsNotificationConstants.Keys.CalendarMinEventDurationMinutes);
                if (settingCalendarMinEventDurationMinutes != null)
                {
                    int settingMinEventDurationMinutes = int.Parse(settingCalendarMinEventDurationMinutes.Value);
                    // setting
                    if ((createCalendarJS.ToTime.Value - createCalendarJS.FromTime.Value).TotalMinutes < settingMinEventDurationMinutes)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.ToTimeSmallFromTime, headerLanguage).Replace("{0}", settingMinEventDurationMinutes.ToString()), data: resultJs);
                    }
                }

                if (settingCalendarMinStartTimeFromNow != null)
                {
                    int settingMinStartTime = int.Parse(settingCalendarMinStartTimeFromNow.Value);

                    // setting
                    if ((createCalendarJS.FromTime.Value - DateTime.Now).TotalMinutes < settingMinStartTime)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.FromTimeSmallCurrentTime, headerLanguage).Replace("{0}", settingMinStartTime.ToString()), data: resultJs);
                    }
                }

                List<CalendarJoinModel> calendarJoins = new List<CalendarJoinModel>();

                List<CalendarFileModel> calendarFiles = new List<CalendarFileModel>();

                try
                {
                    List<IFormFile> files = Request.Form.Files.ToList();

                    if (files.Count > 0) 
                    {
                        string extensionFile = "";

                        for (int i = 0; i < files.Count(); i++)
                        {
                            extensionFile = Path.GetExtension(files[i].FileName);

                            if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionFile) != null)
                            {
                                if (!FileUtil.CheckSizeImage(files[i]))
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
                                }
                            }
                            else if (Constants.EXTENSION_FILE_SOUNDS.FirstOrDefault(p => p == extensionFile) != null)
                            {
                                if (!FileUtil.CheckSizeSound(files[i]))
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_SOUND_SIZE_MB_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
                                }
                            }
                            else if (Constants.EXTENSION_FILE_VIDEOS.FirstOrDefault(p => p == extensionFile) != null)
                            {
                                if (!FileUtil.CheckSizeVideo(files[i]))
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_VIDEO_SIZE_MB_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
                                }
                            }
                            else if (Constants.EXTENSION_FILE_DOCUMENTS.FirstOrDefault(p => p == extensionFile) != null)
                            {
                                if (!FileUtil.CheckSizeDocument(files[i]))
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_DOCUMENT_SIZE_MB_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
                                }
                            }
                            else
                            {
                                string message = CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_INVALID();

                                return ResponseServerExtension.Failure(this, message: message);
                            }
                        }

                        DateTime dateTimeNow = DateTime.Now;

                        int year = dateTimeNow.Year;
                        int month = dateTimeNow.Month;
                        int day = dateTimeNow.Day;
                        string folder = "";

                        ResponseUploadFileModel responseUploadFile = null;
                        UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();

                        for (int i = 0; i < files.Count(); i++)
                        {
                            folder = PathConstant.Calendar.File.Replace("{0}", calendarId);

                            //file = FileUtil.SaveFileImage(files[i], _iWebHostEnvironment.WebRootPath, folder);
                            uploadFileJS.File = files[i];
                            uploadFileJS.IsPrivate = true;
                            uploadFileJS.Folder = folder;
                            responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);
                            if (responseUploadFile.Status == 200)
                            {
                                calendarFiles.Add(new CalendarFileModel
                                {
                                    ID = Guid.NewGuid().ToString(),
                                    CalendarID = calendarId,
                                    File = responseUploadFile.Data.Path,
                                    FileName = responseUploadFile.Data.Name,
                                    Size = FileUtil.GetSizeKB(files[i]),
                                    Extension = FileUtil.GetExtension(files[i]),
                                    Type = (int)CalendarFilesConstants.CalendarFilesType.System,
                                });
                            }
                            else
                            {
                                return ResponseServerExtension.Failure(this, message: responseUploadFile.Message ?? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.UploadFileFailure, headerLanguage), data: resultJs);
                            }
                        }
                    }
                }
                catch
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.CreateFailure, headerLanguage), data: resultJs);
                }

                if (createCalendarJS.FileShares != null)
                {
                    if (createCalendarJS.FileShares.Count > 0)
                    {
                        for (int i = 0; i < createCalendarJS.FileShares.Count(); i++)
                        {
                            var item = createCalendarJS.FileShares[i];
                            calendarFiles.Add(new CalendarFileModel
                            {
                                ID = Guid.NewGuid().ToString(),
                                CalendarID = calendarId,
                                File = item.filePath,
                                FileName = item.name,
                                Extension = item.extension,
                                Size = item.size,
                                Type = (int)CalendarFilesConstants.CalendarFilesType.Share,
                            });
                        }
                    }
                }

                if (createCalendarJS.JoinIDs != null && createCalendarJS.JoinIDs.Count > 0) 
                {
                    if (createCalendarJS.JoinType == (int)CalendarConstants.JoinTypes.Department)
                    {
                        List<UserConcurrentlyModel> userConcurrentlies = _iUserConcurrentlyService.GetByDepartments(createCalendarJS.JoinIDs);

                        for (int i = 0; i < userConcurrentlies.Count; i++)
                        {
                            calendarJoins.Add(new CalendarJoinModel
                            {
                                ID = Guid.NewGuid().ToString(),
                                CalendarID = calendarId,
                                UserID = userConcurrentlies[i].UserID,
                                DepartmentID = userConcurrentlies[i].DepartmentID
                            });
                        }
                    }
                    
                }
                if (createCalendarJS.UserIDs != null && createCalendarJS.UserIDs.Count > 0)
                {
                    if (createCalendarJS.JoinType == (int)CalendarConstants.JoinTypes.User)
                    {
                        for (int i = 0; i < createCalendarJS.UserIDs.Count; i++)
                        {
                            calendarJoins.Add(new CalendarJoinModel
                            {
                                ID = Guid.NewGuid().ToString(),
                                CalendarID = calendarId,
                                UserID = createCalendarJS.UserIDs[i].id,
                                DepartmentID = createCalendarJS.UserIDs[i].departmentId
                            });
                        }
                    }
                }
                if (createCalendarJS.JoinIDs == null && createCalendarJS.UserIDs == null)
                {
                    if (createCalendarJS.JoinType == (int)CalendarConstants.JoinTypes.Department || createCalendarJS.JoinType == (int)CalendarConstants.JoinTypes.User)
                    {
                        calendarJoins.Add(new CalendarJoinModel
                        {
                            ID = Guid.NewGuid().ToString(),
                            CalendarID = calendarId,
                            UserID = userID,
                            AcceptType = (int)CalendarJoinConstants.AcceptTypes.Accept,
                            AcceptDated = DateTime.Now,
                        });
                    }
                }

                CalendarModel calendar = new CalendarModel
                    {
                        ID = calendarId,
                        Name = createCalendarJS.Name,
                        Type = createCalendarJS.Type,
                        Description = createCalendarJS.Description,
                        FromTime = createCalendarJS.FromTime,
                        ToTime = createCalendarJS.ToTime,
                        Link = createCalendarJS.Link,
                        Place = createCalendarJS.Place,
                        JoinType = createCalendarJS.JoinType,
                        CreatedBy = userID,
                        CreatedDate = DateTime.Now
                    };

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        string _calendarId = _iCalendarService.Create(calendar, iDBTransaction);
                        bool resultCalendarFile = true;
                        bool resultCalendarJoin = true;

                        if (calendarFiles.Count > 0)
                        {
                            resultCalendarFile = _iCalendarFileService.Create(calendarFiles, iDBTransaction);
                        }

                        if (calendarJoins.Count > 0)
                        {
                            resultCalendarJoin = _iCalendarJoinService.Create(calendarJoins, iDBTransaction);
                        }

                        if (!string.IsNullOrEmpty(_calendarId) && resultCalendarFile && resultCalendarJoin)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.CreateFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.CreateFailure, headerLanguage), data: resultJs);
                    }
                }
                // Cron Job
                if (calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                {
                    if (createCalendarJS.JoinIDs != null || createCalendarJS.UserIDs != null)
                    {
                        _iCalendarJobService.AutoRejectUnconfirmedUsers(calendarId, calendar.FromTime.Value, Version);
                    }
                    _iCalendarJobService.LockEventAfterEndDate(calendarId, calendar.ToTime.Value);
                }

                _iCalendarJobService.NotifyUpcomingEvents(calendarId, calendar.FromTime.Value, Version);

                _iCalendarJobService.NotifyStartEvents(calendarId, calendar.FromTime.Value, Version);

                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.Calendar, ActionConstants.Create), LogActionConstants.Content.Calendar.Create(userID, calendarId), DateTime.Now, HttpContext, calendarId);

                // notifications
                #region Notifications & SignalR
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                if (resultJs.status == (int)ResponseServerStatusCodeConstants.Success && calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                {
                    List<CalendarJoinModel> calendarJoinModels = _iCalendarJoinService.GetByCalendar(calendarId);
                    List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                    List<string> listUser = new List<string>();
                    string type = calendar.Type == (int)CalendarConstants.Types.Meeting ? "họp" : calendar.Type == (int)CalendarConstants.Types.Collaborate ? "Công tác" : "Khác";
                    string content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssign, headerLanguage)
                            .Replace("{0}", $"{roleName}")
                            .Replace("{1}", $"{type}")
                            .Replace("{2}", $"{calendar.Name}")
                            .Replace("{3}", $"{calendar.FromTime?.ToString("HH:mm dd/MM/yyyy")}");
                    
                    foreach (CalendarJoinModel item in calendarJoinModels.Where(x => x.UserID != userID)) 
                    {
                        if (!listUser.Contains(item.UserID)) 
                        {
                            string notiID = Guid.NewGuid().ToString();
                            NotificationCreateJS objNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                                Content = content,
                                Type = (int)NotificationsConstants.Type.Calendar,
                                RefID = calendarId,
                                Time = DateTime.Now,
                                From = userID,
                                To = item.UserID,
                                UniqueKey = FunctionConstants.Calendar
                            };
                            notificationCreateJS.Add(objNoti);
                            listUser.Add(item.UserID);

                            NotificationCreateJS objSendNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                                Content = content,
                                Type = (int)NotificationsConstants.Type.Calendar,
                                RefID = calendarId,
                                Time = DateTime.Now,
                                From = CurrentUser.UserID,
                                To = null,
                                UniqueKey = FunctionConstants.Calendar
                            };

                            // Gửi thông báo
                            _iSignalRHelperService.SendSingleNotification(item.UserID, objSendNoti);
                        }
                    }

                    NotificationCreateJS objSendRealTime = new NotificationCreateJS
                    {
                        Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                        Content = content,
                        Type = (int)NotificationsConstants.Type.Calendar,
                        RefID = calendarId,
                        Time = DateTime.Now,
                        From = CurrentUser.UserID,
                        To = null,
                        UniqueKey = FunctionConstants.Calendar
                    };

                    _iNotificationService.CreateBatch(notificationCreateJS);
                    _iSignalRHelperService.SendReloadCalendar(listUser, objSendRealTime);
                }
                #endregion

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.CreateSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }   

        /// <summary>
        /// Sửa lịch
        /// </summary>
        [HttpPost("Update")]
        [ValidateModel]
        [Authorize(FunctionConstants.Calendar, ActionConstants.Edit)]
        public async Task<IActionResult> Update([FromForm] UpdateCalendarJS updateCalendarJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userID = CurrentUser.UserID;

                string roleName = _iRoleService.GetRoleNameByUserID(userID);

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string calendarId = updateCalendarJS.ID;

                CalendarModel calendar = _iCalendarService.GetById(calendarId);

                #region validate
                if (calendar == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.NotExist, headerLanguage), data: resultJs);
                }

                // Nếu bị khóa → luôn chặn
                if (calendar.IsLocked)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.CalendarIsLocked, headerLanguage), data: resultJs);
                }

                // Nếu bị huỷ → luôn chặn
                if (calendar.IsCanceled)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.EventCanceled, headerLanguage), data: resultJs);
                }

                List<IFormFile> filesCheck = Request.Form.Files.ToList();

                // ==== Kiểm tra loại update ==== //
                bool isUploadFileOnly =
                    updateCalendarJS.Name == calendar.Name &&
                    updateCalendarJS.Description == calendar.Description &&
                    updateCalendarJS.FromTime == calendar.FromTime &&
                    updateCalendarJS.ToTime == calendar.ToTime &&
                    (filesCheck != null && filesCheck.Any());

                bool isStarted = calendar.FromTime.HasValue && DateTime.Now >= calendar.FromTime.Value;
                bool isEnded = calendar.ToTime.HasValue && DateTime.Now > calendar.ToTime.Value;

                // Nếu đã bắt đầu hoặc kết thúc, không phải upload thì cấm
                if ((isStarted || isEnded) && !isUploadFileOnly)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.FromEventTimeOutOfDate, headerLanguage), data: resultJs);
                }

                // Nếu đã kết thúc và bị lock, thì upload cũng không được
                if (isEnded && calendar.IsLocked)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.ToTimeOutOfDate, headerLanguage), data: resultJs);
                }

                // ==== Các logic giữ nguyên theo settings ==== //
                SettingsNotification settingsLock = _iSettingNotificationService.GetSettingByKey(SettingsNotificationConstants.Keys.LockCalendarAfterDays);
                if (settingsLock != null) 
                {
                    int lockUpdateCalendarAfterDay = int.Parse(settingsLock.Value);
                    if (lockUpdateCalendarAfterDay > 0)
                    {
                        if (DateTime.Now > calendar.ToTime?.AddDays(lockUpdateCalendarAfterDay) && calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                        {
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.ToTimeAfterDay, headerLanguage).Replace("{0}", lockUpdateCalendarAfterDay.ToString()), data: resultJs);
                        }
                    }
                }
                //bool isInviteSetting = (updateCalendarJS.JoinIDs != null && updateCalendarJS.JoinIDs.Any())
                //    || (updateCalendarJS.UserIDs != null && updateCalendarJS.UserIDs.Any())
                //    || (updateCalendarJS.DeletedJoinIDs != null && updateCalendarJS.DeletedJoinIDs.Any())
                //    || (updateCalendarJS.DeletedUserIDs != null && updateCalendarJS.DeletedUserIDs.Any());

                bool isInviteSetting = (updateCalendarJS.JoinIDs != null && updateCalendarJS.JoinIDs.Any())
                    || (updateCalendarJS.UserIDs != null && updateCalendarJS.UserIDs.Any());
                if (isInviteSetting) 
                {
                    SettingsNotification allowInviteSetting = _iSettingNotificationService.GetSettingByKey(SettingsNotificationConstants.Keys.AllowCalendarInviteBeforeDays);
                    if (allowInviteSetting != null) 
                    {
                        int allowInviteSettingParse = int.Parse(allowInviteSetting.Value);
                        DateTime startTime = calendar.FromTime.Value;
                        bool canInvite = DateTime.Now <= startTime.AddDays(-allowInviteSettingParse);
                        if (!canInvite)
                        {
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.InviteUserFromTimeOutOfDate, headerLanguage), data: resultJs);
                        }
                    }
                }

                // ==== Kiểm tra thời gian hợp lệ ====
                if (updateCalendarJS.FromTime > updateCalendarJS.ToTime)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.FromTimeThanToTime, headerLanguage), data: resultJs);
                }
                #endregion

                #region declare list
                List<CalendarJoinModel> calendarJoins = new List<CalendarJoinModel>();

                // notification user delete
                List<CalendarJoinModel> deletedJoins = new List<CalendarJoinModel>();
                List<string> userDeletedJoins = new List<string>();

                List<CalendarJoinModel> calendarJoinsOriginal = new List<CalendarJoinModel>();

                List<CalendarFileModel> calendarFiles = new List<CalendarFileModel>();
                #endregion

                // upload file clound new
                try
                {
                    List<IFormFile> files = Request.Form.Files.ToList();
                    if (files.Count > 0)
                    {
                        string extensionFile = "";

                        for (int i = 0; i < files.Count(); i++)
                        {
                            extensionFile = Path.GetExtension(files[i].FileName);

                            if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionFile) != null)
                            {
                                if (!FileUtil.CheckSizeImage(files[i]))
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
                                }
                            }
                            else if (Constants.EXTENSION_FILE_SOUNDS.FirstOrDefault(p => p == extensionFile) != null)
                            {
                                if (!FileUtil.CheckSizeSound(files[i]))
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_SOUND_SIZE_MB_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
                                }
                            }
                            else if (Constants.EXTENSION_FILE_VIDEOS.FirstOrDefault(p => p == extensionFile) != null)
                            {
                                if (!FileUtil.CheckSizeVideo(files[i]))
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_VIDEO_SIZE_MB_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
                                }
                            }
                            else if (Constants.EXTENSION_FILE_DOCUMENTS.FirstOrDefault(p => p == extensionFile) != null)
                            {
                                if (!FileUtil.CheckSizeDocument(files[i]))
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_DOCUMENT_SIZE_MB_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
                                }
                            }
                            else
                            {
                                string message = CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_INVALID();

                                return ResponseServerExtension.Failure(this, message: message);
                            }
                        }

                        DateTime dateTimeNow = DateTime.Now;

                        int year = dateTimeNow.Year;
                        int month = dateTimeNow.Month;
                        int day = dateTimeNow.Day;
                        string folder = "";

                        ResponseUploadFileModel responseUploadFile = null;
                        UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();

                        for (int i = 0; i < files.Count(); i++)
                        {
                            folder = PathConstant.Calendar.File.Replace("{0}", calendarId);
                            uploadFileJS.File = files[i];
                            uploadFileJS.IsPrivate = true;
                            uploadFileJS.Folder = folder;
                            responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);
                            if (responseUploadFile.Status == 200)
                            {
                                calendarFiles.Add(new CalendarFileModel
                                {
                                    ID = Guid.NewGuid().ToString(),
                                    CalendarID = calendarId,
                                    File = responseUploadFile.Data.Path,
                                    FileName = responseUploadFile.Data.Name,
                                    Size = FileUtil.GetSizeKB(files[i]),
                                    Extension = FileUtil.GetExtension(files[i]),
                                    Type = (int)CalendarFilesConstants.CalendarFilesType.System,
                                });
                            }
                            else
                            {
                                return ResponseServerExtension.Failure(this, message: responseUploadFile.Message ?? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.UploadFileFailure, headerLanguage), data: resultJs);
                            }
                        }
                    }
                }
                catch
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.CreateFailure, headerLanguage), data: resultJs);
                }
                // end upload file clound new

                // save originals calendar join
                if (calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                {
                    List<CalendarJoinModel> listCalendarJoin = _iCalendarJoinService.GetByCalendar(updateCalendarJS.ID);
                    for (int i = 0; i < listCalendarJoin.Count; i++)
                    {
                        calendarJoinsOriginal.Add(new CalendarJoinModel
                        {
                            ID = listCalendarJoin[i].ID,
                            CalendarID = calendarId,
                            UserID = listCalendarJoin[i].UserID,
                            DepartmentID = listCalendarJoin[i].DepartmentID
                        });
                    }
                    if (updateCalendarJS.DeletedJoinIDs != null)
                    {
                        if (updateCalendarJS.DeletedJoinIDs.Count > 0)
                        {
                            List<CalendarJoinModel> calendarJoinDepartment = _iCalendarJoinService.GetByDepartmentIds(updateCalendarJS.DeletedJoinIDs, updateCalendarJS.ID);
                            foreach (CalendarJoinModel item in calendarJoinDepartment)
                            {
                                if (!userDeletedJoins.Contains(item.UserID))
                                {
                                    deletedJoins.Add(new CalendarJoinModel
                                    {
                                        ID = item.ID,
                                        CalendarID = calendarId,
                                        UserID = item.UserID,
                                        DepartmentID = item.DepartmentID
                                    });
                                    userDeletedJoins.Add(item.UserID);
                                }
                            }
                        }
                    }

                    if (updateCalendarJS.DeletedUserIDs != null)
                    {
                        if (updateCalendarJS.DeletedUserIDs.Count > 0)
                        {

                            foreach (UserItem item in updateCalendarJS.DeletedUserIDs)
                            {
                                CalendarJoinModel cj = _iCalendarJoinService.GetByUserId(item.id, calendarId, item.departmentId);
                                if (!userDeletedJoins.Contains(item.id))
                                {
                                    deletedJoins.Add(new CalendarJoinModel
                                    {
                                        ID = cj.ID,
                                        CalendarID = calendarId,
                                        UserID = cj.UserID,
                                        DepartmentID = cj.DepartmentID
                                    });
                                    userDeletedJoins.Add(item.id);
                                }
                            }
                        }
                    }
                }

                // file share new
                if (updateCalendarJS.FileShares != null)
                {
                    if (updateCalendarJS.FileShares.Count > 0)
                    {
                        for (int i = 0; i < updateCalendarJS.FileShares.Count(); i++)
                        {
                            var item = updateCalendarJS.FileShares[i];
                            calendarFiles.Add(new CalendarFileModel
                            {
                                ID = Guid.NewGuid().ToString(),
                                CalendarID = calendarId,
                                File = item.filePath,
                                FileName = item.name,
                                Extension = item.extension,
                                Size = item.size,
                                Type = (int)CalendarFilesConstants.CalendarFilesType.Share,
                            });
                        }
                    }
                }
                // end file share new

                // join new
                if (updateCalendarJS.JoinIDs != null)
                {
                    if (updateCalendarJS.JoinIDs.Count > 0 && updateCalendarJS.JoinType == (int)CalendarConstants.JoinTypes.Department)
                    {
                        List<UserConcurrentlyModel> userConcurrentlies = _iUserConcurrentlyService.GetByDepartments(updateCalendarJS.JoinIDs);
                        for (int i = 0; i < userConcurrentlies.Count; i++)
                        {
                            calendarJoins.Add(new CalendarJoinModel
                            {
                                ID = Guid.NewGuid().ToString(),
                                CalendarID = calendarId,
                                UserID = userConcurrentlies[i].UserID,
                                DepartmentID = userConcurrentlies[i].DepartmentID
                            });
                        }
                    }
                }

                if (updateCalendarJS.UserIDs != null)
                {
                    if (updateCalendarJS.UserIDs.Count > 0 && updateCalendarJS.JoinType == (int)CalendarConstants.JoinTypes.User)
                    {
                        for (int i = 0; i < updateCalendarJS.UserIDs.Count; i++)
                        {
                            UserItem user = updateCalendarJS.UserIDs[i];
                            calendarJoins.Add(new CalendarJoinModel
                            {
                                ID = Guid.NewGuid().ToString(),
                                CalendarID = calendarId,
                                UserID = user.id,
                                DepartmentID = user.departmentId
                            });
                        }
                    }
                }
                // end join new

                CalendarModel calendarUpdate = new CalendarModel
                    {
                        ID = calendarId,
                        Name = updateCalendarJS.Name,
                        Type = updateCalendarJS.Type,
                        Description = updateCalendarJS.Description,
                        FromTime = updateCalendarJS.FromTime,
                        ToTime = updateCalendarJS.ToTime,
                        Link = updateCalendarJS.Link,
                        Place = updateCalendarJS.Place,
                        JoinType = updateCalendarJS.JoinType,
                        ModifiedBy = userID,
                        ModifiedDate = DateTime.Now
                    };

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction()) 
                {
                    try
                    {
                        // update calendar
                        bool execute = _iCalendarService.Update(calendarUpdate, iDBTransaction);
                        bool executeDeleteUser = true,
                            executeDeleteDepartment = true,
                            executeCalendarJoin = true,
                            executeDeleteLocal = true,
                            executeDeleteShare = true,
                            executeCalendarFile = true,
                            executeDeleteJoin = true;

                        int oldJoinType = (int)(CalendarConstants.JoinTypes)calendar.JoinType;
                        int newJoinType = (int)(CalendarConstants.JoinTypes)updateCalendarJS.JoinType;

                        bool shouldDelete = oldJoinType != (int)newJoinType;
                        bool shouldAddJoin = updateCalendarJS.UserIDs == null || updateCalendarJS.JoinIDs == null;
                        List<CalendarJoinModel> listCalendarJoin = _iCalendarJoinService.GetByCalendar(updateCalendarJS.ID);

                        if (shouldDelete)
                        {
                            executeDeleteJoin = _iCalendarJoinService.DeleteByCalendar(calendarId, userID, iDBTransaction);
                        }

                        if (updateCalendarJS.UserIDs == null && updateCalendarJS.DeletedUserIDs != null && listCalendarJoin.Count <= updateCalendarJS.DeletedUserIDs.Count)
                        {
                            calendarJoins.Add(new CalendarJoinModel
                            {
                                ID = Guid.NewGuid().ToString(),
                                CalendarID = calendarId,
                                UserID = userID,
                                AcceptType = (int)CalendarJoinConstants.AcceptTypes.Accept,
                                AcceptDated = DateTime.Now,
                            });
                        }

                        if (updateCalendarJS.JoinIDs == null && updateCalendarJS.DeletedJoinIDs != null && listCalendarJoin.Count <= updateCalendarJS.DeletedJoinIDs.Count)
                        {
                            calendarJoins.Add(new CalendarJoinModel
                            {
                                ID = Guid.NewGuid().ToString(),
                                CalendarID = calendarId,
                                UserID = userID,
                                AcceptDated = DateTime.Now,
                                AcceptType = (int)CalendarJoinConstants.AcceptTypes.Accept
                            });
                        }

                        // delete users join
                        if (updateCalendarJS.DeletedUserIDs != null)
                        {
                            if (updateCalendarJS.DeletedUserIDs.Count > 0)
                            {
                                executeDeleteUser = _iCalendarJoinService.DeleteByUserIds(updateCalendarJS.DeletedUserIDs, calendarId, userID, iDBTransaction);
                            }
                        }
                        // delete departments join
                        if (updateCalendarJS.DeletedJoinIDs != null)
                        {
                            if (updateCalendarJS.DeletedJoinIDs.Count > 0)
                            {
                                executeDeleteDepartment = _iCalendarJoinService.DeleteByDepartmentIds(updateCalendarJS.DeletedJoinIDs, calendarId, userID, iDBTransaction);
                            }
                        }
                        // calendar join new
                        if (calendarJoins.Count > 0)
                        {
                            executeCalendarJoin = _iCalendarJoinService.Create(calendarJoins, iDBTransaction);
                        }

                        // file local
                        if (updateCalendarJS.FileDeleteLocalIds?.Count > 0)
                        {
                            executeDeleteLocal = _iCalendarFileService.Deletes(updateCalendarJS.FileDeleteLocalIds, iDBTransaction);
                        }

                        // file share
                        if (updateCalendarJS.FileDeleteShareIds?.Count > 0)
                        {
                            executeDeleteShare = _iCalendarFileService.Deletes(updateCalendarJS.FileDeleteShareIds, iDBTransaction);
                        }

                        // calendar file
                        if (calendarFiles.Count > 0) 
                        {
                            executeCalendarFile = _iCalendarFileService.Create(calendarFiles, iDBTransaction);
                        }

                        if (execute && executeDeleteUser && executeDeleteDepartment && executeCalendarJoin && executeDeleteLocal && executeDeleteShare && executeCalendarFile && executeDeleteJoin)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.UpdateFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.UpdateFailure, headerLanguage), data: resultJs);
                    }
                }

                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.Calendar, ActionConstants.Update), LogActionConstants.Content.Calendar.Update(userID, calendarId), DateTime.Now, HttpContext, calendarId);
                List<int> types = new List<int>
                {
                    (int)CalendarJobsConstants.Type.AutoRejectUnconfirmedUsers,
                    (int)CalendarJobsConstants.Type.NotifyUpcomingEvents,
                    (int)CalendarJobsConstants.Type.NotifyStartEvents,
                    (int)CalendarJobsConstants.Type.LockEventAfterEndDate,
                };

                _iCalendarJobService.CancelJob(updateCalendarJS.ID, types);
                // Cron Job
                if (calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                {
                    List<CalendarJoinModel> listCalendarJoin = _iCalendarJoinService.GetByCalendar(updateCalendarJS.ID);
                    if (listCalendarJoin.Count > 1 || (listCalendarJoin.Count == 1 && listCalendarJoin[0].UserID == userID))
                    {
                        _iCalendarJobService.AutoRejectUnconfirmedUsers(calendarId, calendar.FromTime.Value, Version);
                    }
                    _iCalendarJobService.LockEventAfterEndDate(calendarId, updateCalendarJS.ToTime.Value);
                }
                _iCalendarJobService.NotifyUpcomingEvents(calendarId, updateCalendarJS.FromTime.Value, Version);

                _iCalendarJobService.NotifyStartEvents(calendarId, calendar.FromTime.Value, Version);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                // notifications
                if (resultJs.status == (int)ResponseServerStatusCodeConstants.Success && calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                {
                    // noti thông báo cho user mới mời
                    if (calendarJoins.Count > 0) 
                    {
                        List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                        List<string> listUser = new List<string>();
                        foreach (CalendarJoinModel item in calendarJoins)
                        {
                            string notiID = Guid.NewGuid().ToString();
                            NotificationCreateJS objNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                                Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssign, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{calendar.Name}"),
                                Type = (int)NotificationsConstants.Type.Calendar,
                                RefID = calendarId,
                                Time = DateTime.Now,
                                From = userID,
                                To = item.UserID,
                                UniqueKey = FunctionConstants.Calendar
                            };

                            if (!notificationCreateJS.Any(x => x.To == item.UserID))
                            {
                                notificationCreateJS.Add(objNoti);
                            }


                            NotificationCreateJS objSendNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                                Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssign, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{calendar.Name}"),
                                Type = (int)NotificationsConstants.Type.Calendar,
                                RefID = calendarId,
                                Time = DateTime.Now,
                                From = CurrentUser.UserID,
                                To = null,
                                UniqueKey = FunctionConstants.Calendar
                            };


                            // Gửi thông báo
                            _iSignalRHelperService.SendSingleNotification(item.UserID, objSendNoti);
                        }

                        _iNotificationService.CreateBatch(notificationCreateJS);
                    }

                    // noti xóa phòng ban tham gia và người bị xóa
                    if (userDeletedJoins.Count > 0 && deletedJoins.Count > 0)
                    {
                        List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                        foreach(CalendarJoinModel item in deletedJoins)
                        {
                            string notiID = Guid.NewGuid().ToString();

                            NotificationCreateJS objNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                                Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarDeleteContent, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{calendar.Name}"),
                                Type = (int)NotificationsConstants.Type.Calendar,
                                RefID = calendarId,
                                Time = DateTime.Now,
                                From = userID,
                                To = item.UserID,
                                UniqueKey = FunctionConstants.Calendar
                            };
                            notificationCreateJS.Add(objNoti);
                            NotificationCreateJS objSendNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                                Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarDeleteContent, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{calendar.Name}"),
                                Type = (int)NotificationsConstants.Type.Calendar,
                                RefID = calendarId,
                                Time = DateTime.Now,
                                From = CurrentUser.UserID,
                                To = null,
                                UniqueKey = FunctionConstants.Calendar
                            };

                            _iSignalRHelperService.SendSingleNotification(item.UserID, objSendNoti);
                        }

                        _iNotificationService.CreateBatch(notificationCreateJS);
                    }

                    List<string> calendarJoinIds = calendarJoins.Where(x => x.UserID != calendar.CreatedBy).Select(x => x.UserID).ToList();
                    // Lọc ra user cũ còn giữ lại
                    List<CalendarJoinModel> remainingOldUsers = calendarJoinsOriginal
                        .Where(j => !userDeletedJoins.Contains(j.UserID) && !calendarJoinIds.Contains(j.UserID) && j.UserID != calendar.CreatedBy)
                        .ToList();
                    // noti thông báo cập nhật 
                    if (remainingOldUsers.Count > 0) 
                    {
                        List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                        List<string> listUser = new List<string>();
                        List<CalendarJoinModel> filterCalendarJoinWithDeleteIds = new List<CalendarJoinModel>();
                        foreach (CalendarJoinModel item in remainingOldUsers)
                        {
                            string notiID = Guid.NewGuid().ToString();
                            NotificationCreateJS objNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                                Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarUpdateContent, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{calendar.Name}"),
                                Type = (int)NotificationsConstants.Type.Calendar,
                                RefID = calendarId,
                                Time = DateTime.Now,
                                From = userID,
                                To = item.UserID,
                                UniqueKey = FunctionConstants.Calendar
                            };

                            if (!notificationCreateJS.Any(x => x.To == item.UserID))
                            {
                                notificationCreateJS.Add(objNoti);
                            }

                            NotificationCreateJS objSendNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                                Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarUpdateContent, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{calendar.Name}"),
                                Type = (int)NotificationsConstants.Type.Calendar,
                                RefID = calendarId,
                                Time = DateTime.Now,
                                From = CurrentUser.UserID,
                                To = null,
                                UniqueKey = FunctionConstants.Calendar
                            };
                            // Gửi thông báo
                            _iSignalRHelperService.SendNotification(listUser, objSendNoti);
                        }

                        
                        _iNotificationService.CreateBatch(notificationCreateJS);
                    }
                }

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.UpdateSuccessfully, headerLanguage), data: resultJs); ;
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Lấy lịch ngày
        /// </summary>
        [HttpGet("GetCalendarDay")]
        [Authorize(FunctionConstants.Calendar, ActionConstants.View)]
        public IActionResult GetListCalendarDay(int joinType, int type, string day)
        {
            try   
            {
                ResultJs resultJs = new ResultJs();

                string userID = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<CalendarModel> calendars = _iCalendarService.GetListCalendarDay(joinType, type, day, userID);

                resultJs.data = new
                {
                    calendars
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
        /// Lấy lịch tháng
        /// </summary>
        [HttpGet("GetCalendarMonth")]
        [Authorize(FunctionConstants.Calendar, ActionConstants.View)]
        public IActionResult GetCalendarMonth(int joinType, int type, int year, int month)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userID = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<CalendarModel> calendars = _iCalendarService.GetListCalendarMonth(joinType, type, year, month, userID);

                resultJs.data = new
                {
                    calendars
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
        /// Lấy lịch tuần
        /// </summary>
        [HttpGet("GetCalendarWeek")]
        [Authorize(FunctionConstants.Calendar, ActionConstants.View)]
        public IActionResult GetCalendarWeek(int joinType, int type, string fromDate, string toDate)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userID = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<CalendarModel> calendars = _iCalendarService.GetListCalendarWeek(joinType, type, fromDate, toDate, userID);

                resultJs.data = new
                {
                    calendars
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
    }
}
