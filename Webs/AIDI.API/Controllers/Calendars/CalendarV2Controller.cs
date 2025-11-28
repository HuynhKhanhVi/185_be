using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Filters;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.CalendarJobs;
using AIDI.Core.Services.Calendars;
using AIDI.Core.Services.Notifications;
using AIDI.Core.Services.Roles;
using AIDI.Core.Services.Settings;
using AIDI.Core.Services.Staffs;
using AIDI.Core.Services.Users;
using AIDI.Core.SignalR;
using AIDI.Core.Utils;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Calendars;
using AIDI.JS.CloudCDNs;
using AIDI.JS.Notifications;
using AIDI.Model.Config;
using AIDI.Model.Databases.CalendarFiles;
using AIDI.Model.Databases.CalendarJoins;
using AIDI.Model.Databases.Calendars;
using AIDI.Model.Databases.Settings;
using AIDI.Model.Databases.Users;
using AIDI.Model.Systems.CloudCDNs;
using AIDI.ViewModel.Staffs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AIDI.API.Controllers.Calendars
{
    public class CalendarV2Controller : CMSController
    {
        private ICore2Context _iCore2Context;
        private IUserService _iUserService;
        private ILogActionService _iLogActionService;
        private ICalendarService _iCalendarService;
        private ISettingNotificationService _iSettingNotificationService;
        private INotificationService _iNotificationService;
        private ISignalRHelperService _iSignalRHelperService;
        private ICalendarJobService _iCalendarJobService;
        private IRoleService _iRoleService;
        private IStaffService _iStaffService;
        public CalendarV2Controller(
            IHttpContextAccessor accessor, 
            ICore2Context iCore2Context, 
            IUserService iUserService,
            ILogActionService iLogActionService, 
            ICalendarService iCalendarService,            
            INotificationService iNotificationService,
            ISignalRHelperService iSignalRHelperService,
            ICalendarJobService iCalendarJobService, 
            ISettingNotificationService iSettingNotificationService, 
            IRoleService iRoleService,
            IStaffService iStaffService) : base(accessor)
        {
            _iCore2Context = iCore2Context;
            _iUserService = iUserService;
            _iLogActionService = iLogActionService;
            _iCalendarService = iCalendarService;
            _iSettingNotificationService = iSettingNotificationService;
            _iNotificationService = iNotificationService;
            _iSignalRHelperService = iSignalRHelperService;
            _iCalendarJobService = iCalendarJobService;
            _iRoleService = iRoleService;
            _iStaffService = iStaffService;
        }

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

                CalendarModel calendar = _iCalendarService.GetByIdV2(calendarJS.ID);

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

                bool execute = _iCalendarService.DeleteByIdV2(calendarJS.ID);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.DeleteFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.Calendar, ActionConstants.Delete), LogActionConstants.Content.Calendar.Delete(userID, calendarJS.ID), DateTime.Now, HttpContext, calendarJS.ID);

                List<int> types = new List<int>
                {
                    (int)CalendarJobsConstants.Type.NotifyUpcomingEvents,
                    (int)CalendarJobsConstants.Type.NotifyStartEvents,
                    (int)CalendarJobsConstants.Type.LockEventAfterFinish,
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

                CalendarModel calendar = _iCalendarService.GetByIdV2(calendarId);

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

                bool execute = _iCalendarService.CancelV2(calendarJS);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.CalendarNotCancel, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.Calendar, ActionConstants.Calendar.Cancel), LogActionConstants.Content.Calendar.Cancel(userID, calendarJS.ID), DateTime.Now, HttpContext, calendarJS.ID);

                List<int> types = new List<int>
                {
                    (int)CalendarJobsConstants.Type.NotifyUpcomingEvents,
                    (int)CalendarJobsConstants.Type.NotifyStartEvents,
                    (int)CalendarJobsConstants.Type.LockEventAfterFinish,
                };

                _iCalendarJobService.CancelJob(calendarJS.ID, types);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                if (resultJs.status == (int)ResponseServerStatusCodeConstants.Success && calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                {
                    List<UserModel> userModels = _iUserService.GetAllUsersButDiffCreatedBy(calendar.CreatedBy);
                    List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                    List<string> listUser = new List<string>();

                    foreach (UserModel item in userModels)
                    {
                        string notiID = Guid.NewGuid().ToString();
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarCancelContent, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{calendar.Name}"),
                            Type = (int)NotificationsConstants.Type.CalendarVersion2,
                            RefID = calendarId,
                            Time = DateTime.Now,
                            From = userID,
                            To = item.ID,
                            UniqueKey = FunctionConstants.Calendar
                        };

                        notificationCreateJS.Add(objNoti);
                        listUser.Add(item.ID);

                        NotificationCreateJS objSendNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarCancelContent, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{calendar.Name}"),
                            Type = (int)NotificationsConstants.Type.CalendarVersion2,
                            RefID = calendarId,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = FunctionConstants.Calendar
                        };
                        // Gửi thông báo
                        _iSignalRHelperService.SendSingleNotification(item.ID, objSendNoti);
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

                CalendarModel calendar = _iCalendarService.GetByIdV2(calendarId);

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
                bool execute = _iCalendarService.CancelUndoV2(calendarJS);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.NotCancelFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.Calendar, ActionConstants.Calendar.CancelUndo), LogActionConstants.Content.Calendar.CancelUndo(userID, calendarJS.ID), DateTime.Now, HttpContext, calendarJS.ID);

                List<int> types = new List<int>
                {
                    (int)CalendarJobsConstants.Type.NotifyUpcomingEvents,
                    (int)CalendarJobsConstants.Type.NotifyStartEvents,
                    (int)CalendarJobsConstants.Type.LockEventAfterFinish,
                };

                _iCalendarJobService.CancelJob(calendarJS.ID, types);

                // Cron Job
                if (calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                {
                    _iCalendarJobService.LockEventAfterEndDateVersion2(calendarId, calendar.ToTime.Value);
                }
                _iCalendarJobService.NotifyUpcomingEvents(calendarId, calendar.FromTime.Value, (int)CalendarConstants.Version.Verion_2);
                _iCalendarJobService.NotifyStartEvents(calendarId, calendar.FromTime.Value, (int)CalendarConstants.Version.Verion_2);
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                if (resultJs.status == (int)ResponseServerStatusCodeConstants.Success && calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                {
                    List<UserModel> userModels = _iUserService.GetAllUsersButDiffCreatedBy(calendar.CreatedBy);
                    List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();

                    foreach (UserModel item in userModels)
                    {
                        string notiID = Guid.NewGuid().ToString();
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarUndoCancelContent, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{calendar.Name}"),
                            Type = (int)NotificationsConstants.Type.CalendarVersion2,
                            RefID = calendarId,
                            Time = DateTime.Now,
                            From = userID,
                            To = item.ID,
                            UniqueKey = FunctionConstants.Calendar
                        };

                        notificationCreateJS.Add(objNoti);

                        NotificationCreateJS objSendNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarUndoCancelContent, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{calendar.Name}"),
                            Type = (int)NotificationsConstants.Type.CalendarVersion2,
                            RefID = calendarId,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = FunctionConstants.Calendar
                        };

                        // Gửi thông báo
                        _iSignalRHelperService.SendSingleNotification(item.ID, objSendNoti);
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

                CalendarModel calendar = _iCalendarService.GetByIdV2(calendarId);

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

                bool execute = _iCalendarService.UpdateEventTimeV2(calendarId, updateTimeEventCalendarJS.FromTime.ToString(), updateTimeEventCalendarJS.ToTime.ToString(), userID);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.UpdateEventTimeFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.Calendar, ActionConstants.Calendar.UpdateEventTime), LogActionConstants.Content.Calendar.Update(userID, calendarId), DateTime.Now, HttpContext, calendarId);
                List<int> types = new List<int>
                {
                    (int)CalendarJobsConstants.Type.NotifyUpcomingEvents,
                    (int)CalendarJobsConstants.Type.NotifyStartEvents,
                    (int)CalendarJobsConstants.Type.LockEventAfterFinish,
                };

                _iCalendarJobService.CancelJob(calendarId, types);
                // Cron Job
                if (calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                {
                    _iCalendarJobService.LockEventAfterEndDateVersion2(calendarId, updateTimeEventCalendarJS.ToTime);
                }
                _iCalendarJobService.NotifyUpcomingEvents(calendarId, updateTimeEventCalendarJS.FromTime, (int)CalendarConstants.Version.Verion_2);
                _iCalendarJobService.NotifyStartEvents(calendarId, updateTimeEventCalendarJS.FromTime, (int)CalendarConstants.Version.Verion_2);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                if (resultJs.status == (int)ResponseServerStatusCodeConstants.Success && calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                {
                    List<UserModel> userModels = _iUserService.GetAllUsersButDiffCreatedBy(calendar.CreatedBy);
                    List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();

                    foreach (UserModel item in userModels)
                    {
                        string notiID = Guid.NewGuid().ToString();
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarChangeTimeContent, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{calendar.Name}"),
                            Type = (int)NotificationsConstants.Type.CalendarVersion2,
                            RefID = calendarId,
                            Time = DateTime.Now,
                            From = userID,
                            To = item.ID,
                            UniqueKey = FunctionConstants.Calendar
                        };

                        notificationCreateJS.Add(objNoti);

                        NotificationCreateJS objSendNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarChangeTimeContent, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{calendar.Name}"),
                            Type = (int)NotificationsConstants.Type.CalendarVersion2,
                            RefID = calendarId,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = FunctionConstants.Calendar
                        };

                        // Gửi thông báo
                        _iSignalRHelperService.SendSingleNotification(item.ID, objSendNoti);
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

                CalendarModel calendar = _iCalendarService.GetByIdV2(id);

                StaffViewModel createdBy = null;
                string roleByUser = null;

                int typeUserJoin = 0;
                int typeAccept = 0;
                string refuseContentJoin = "";
                bool isHiddenEdit = false;
                bool isHiddenRemove = false;
                bool isTurnOnLock = false;
                bool isHiddenCancel = false;
                bool isHiddenAllButton = false;
                bool isUndoCancel = false;

                if (calendar != null)
                {
                    if (calendar.IsCanceled) isHiddenAllButton = true;
                    if (calendar.IsLocked) isHiddenAllButton = true;
                    if (calendar.IsDeleted ?? false) isHiddenAllButton = true;

                    createdBy = _iStaffService.GetDetailByUser(calendar.CreatedBy);

                    roleByUser = _iRoleService.GetRoleNameByUserID(calendar.CreatedBy);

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

                    isHiddenEdit = calendar.FromTime.HasValue && DateTime.Now >= calendar.FromTime.Value;
                    if (userId == calendar.CreatedBy)
                    {
                        typeUserJoin = calendar.JoinType == (int)CalendarConstants.JoinTypes.Personal ? 3 : 1;

                        if (!isHiddenAllButton)
                        {
                            //isHiddenRemove = (calendar.FromTime.Value - DateTime.Now).TotalMinutes < deleteCalendarBeforeMinutesParse
                            //                || calendarJoins.Any(p => p.DepartmentID != null);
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
                        typeUserJoin = 2;
                        isHiddenRemove = true;
                        isHiddenEdit = true;
                    }
                }

                resultJs.data = new
                {
                    createdBy,
                    calendar,
                    typeUserJoin,
                    typeAccept,
                    refuseContentJoin,
                    roleByUser,
                    isHiddenEdit,
                    isHiddenCancel,
                    isTurnOnLock,
                    isHiddenRemove,
                    isHiddenAllButton,
                    isUndoCancel,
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
        public async Task<IActionResult> Create([FromBody] CreateCalendarV2JS createCalendarJS)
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

                CalendarModel calendar = new CalendarModel
                {
                    ID = calendarId,
                    Name = createCalendarJS.Name,
                    Type = createCalendarJS.Type,
                    Description = createCalendarJS.Description,
                    FromTime = createCalendarJS.FromTime,
                    ToTime = createCalendarJS.ToTime,
                    JoinType = createCalendarJS.JoinType,
                    CreatedBy = userID,
                    CreatedDate = DateTime.Now
                };

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        string _calendarId = _iCalendarService.CreateV2(calendar, iDBTransaction);
                        bool resultCalendarFile = true;
                        bool resultCalendarJoin = true;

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

                //Cron Job
                if (calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                {
                    _iCalendarJobService.LockEventAfterEndDateVersion2(calendarId, calendar.ToTime.Value);
                }

                _iCalendarJobService.NotifyUpcomingEvents(calendarId, calendar.FromTime.Value, (int)CalendarConstants.Version.Verion_2);

                _iCalendarJobService.NotifyStartEvents(calendarId, calendar.FromTime.Value, (int)CalendarConstants.Version.Verion_2);

                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.Calendar, ActionConstants.Create), LogActionConstants.Content.Calendar.Create(userID, calendarId), DateTime.Now, HttpContext, calendarId);

                // notifications
                #region Notifications & SignalR
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                if (resultJs.status == (int)ResponseServerStatusCodeConstants.Success && calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                {
                    List<UserModel> userModels = _iUserService.GetAllUsersButDiffCreatedBy(calendar.CreatedBy);
                    List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                    List<string> listUser = new List<string>();
                    string type = calendar.Type == (int)CalendarConstants.Types.Meeting ? "họp" : calendar.Type == (int)CalendarConstants.Types.Collaborate ? "Công tác" : "Khác";
                    string content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignV2, headerLanguage)
                            .Replace("{0}", $"{roleName}")
                            .Replace("{1}", $"{type}")
                            .Replace("{2}", $"{calendar.Name}")
                            .Replace("{3}", $"{calendar.FromTime?.ToString("HH:mm dd/MM/yyyy")}");
                    foreach (UserModel item in userModels)
                    {
                        string notiID = Guid.NewGuid().ToString();
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                            Content = content,
                            Type = (int)NotificationsConstants.Type.CalendarVersion2,
                            RefID = calendarId,
                            Time = DateTime.Now,
                            From = userID,
                            To = item.ID,
                            UniqueKey = FunctionConstants.Calendar
                        };

                        notificationCreateJS.Add(objNoti);
                        listUser.Add(item.ID);

                        NotificationCreateJS objSendNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                            Content = content,
                            Type = (int)NotificationsConstants.Type.CalendarVersion2,
                            RefID = calendarId,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = FunctionConstants.Calendar
                        };

                        // Gửi thông báo
                        _iSignalRHelperService.SendSingleNotification(item.ID, objSendNoti);
                    }
                    NotificationCreateJS objSendNotiPush = new NotificationCreateJS
                    {
                        Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                        Content = content,
                        Type = (int)NotificationsConstants.Type.CalendarVersion2,
                        RefID = calendarId,
                        Time = DateTime.Now,
                        From = CurrentUser.UserID,
                        To = null
                    };
                    _iNotificationService.CreateBatch(notificationCreateJS);
                    _iSignalRHelperService.SendReloadCalendar(listUser, objSendNotiPush);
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
        public async Task<IActionResult> Update([FromBody] UpdateCalendarV2JS updateCalendarJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userID = CurrentUser.UserID;

                string roleName = _iRoleService.GetRoleNameByUserID(userID);

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string calendarId = updateCalendarJS.ID;

                CalendarModel calendar = _iCalendarService.GetByIdV2(calendarId);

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

                bool isStarted = calendar.FromTime.HasValue && DateTime.Now >= calendar.FromTime.Value;
                bool isEnded = calendar.ToTime.HasValue && DateTime.Now > calendar.ToTime.Value;
                if (isStarted || isEnded)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.FromEventTimeOutOfDate, headerLanguage), data: resultJs);
                }

                if (isEnded && calendar.IsLocked)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.ToTimeOutOfDate, headerLanguage), data: resultJs);
                }

                // ==== Các logic giữ nguyên theo settings ==== //
                //SettingsNotification settingsLock = _iSettingNotificationService.GetSettingByKey(SettingsNotificationConstants.Keys.LockCalendarAfterDays);
                //if (settingsLock != null) 
                //{
                //    int lockUpdateCalendarAfterDay = int.Parse(settingsLock.Value);

                //    if ((lockUpdateCalendarAfterDay <= 0 || DateTime.Now > calendar.ToTime?.AddDays(lockUpdateCalendarAfterDay)) && calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                //    {
                //        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.ToTimeAfterDay, headerLanguage).Replace("{0}", lockUpdateCalendarAfterDay.ToString()), data: resultJs);
                //    }
                //}

                // ==== Kiểm tra thời gian hợp lệ ====
                if (updateCalendarJS.FromTime > updateCalendarJS.ToTime)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.FromTimeThanToTime, headerLanguage), data: resultJs);
                }
                #endregion

                CalendarModel calendarUpdate = new CalendarModel
                {
                    ID = calendarId,
                    Name = updateCalendarJS.Name,
                    Type = updateCalendarJS.Type,
                    Description = updateCalendarJS.Description,
                    FromTime = updateCalendarJS.FromTime,
                    ToTime = updateCalendarJS.ToTime,
                    JoinType = updateCalendarJS.JoinType,
                    ModifiedBy = userID,
                    ModifiedDate = DateTime.Now
                };

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        // update calendar
                        bool execute = _iCalendarService.UpdateV2(calendarUpdate, iDBTransaction);
                        //int oldJoinType = (int)(CalendarConstants.JoinTypes)calendar.JoinType;
                        //int newJoinType = (int)(CalendarConstants.JoinTypes)updateCalendarJS.JoinType;

                        //bool shouldDelete = oldJoinType != (int)newJoinType;

                        if (execute)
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
                    (int)CalendarJobsConstants.Type.NotifyUpcomingEvents,
                    (int)CalendarJobsConstants.Type.NotifyStartEvents,
                    (int)CalendarJobsConstants.Type.LockEventAfterFinish,
                };

                _iCalendarJobService.CancelJob(calendarId, types);
                // Cron Job
                if (calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                {
                    _iCalendarJobService.LockEventAfterEndDateVersion2(calendarId, updateCalendarJS.ToTime.Value);
                }
                _iCalendarJobService.NotifyUpcomingEvents(calendarId, updateCalendarJS.FromTime.Value, (int)CalendarConstants.Version.Verion_2);

                _iCalendarJobService.NotifyStartEvents(calendarId, updateCalendarJS.FromTime.Value, (int)CalendarConstants.Version.Verion_2);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                // notifications
                if (resultJs.status == (int)ResponseServerStatusCodeConstants.Success && calendar.JoinType != (int)CalendarConstants.JoinTypes.Personal)
                {
                    List<UserModel> userModels = _iUserService.GetAllUsersButDiffCreatedBy(calendar.CreatedBy);
                    List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                    List<string> listUser = new List<string>();

                    foreach (UserModel item in userModels)
                    {
                        string notiID = Guid.NewGuid().ToString();
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarUpdateContent, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{calendar.Name}"),
                            Type = (int)NotificationsConstants.Type.CalendarVersion2,
                            RefID = calendarId,
                            Time = DateTime.Now,
                            From = userID,
                            To = item.ID,
                            UniqueKey = FunctionConstants.Calendar
                        };

                        notificationCreateJS.Add(objNoti);

                        NotificationCreateJS objSendNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle, headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarUpdateContent, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{calendar.Name}"),
                            Type = (int)NotificationsConstants.Type.CalendarVersion2,
                            RefID = calendarId,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = FunctionConstants.Calendar
                        };

                        // Gửi thông báo
                        _iSignalRHelperService.SendSingleNotification(item.ID, objSendNoti);
                    }

                    _iNotificationService.CreateBatch(notificationCreateJS);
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

                CalendarModel calendar = _iCalendarService.GetByIdV2(calendarJS.ID);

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

                bool execute = _iCalendarService.LockV2(calendarJS);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.LockFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.Calendar, ActionConstants.Calendar.Lock), LogActionConstants.Content.Calendar.Lock(userID, calendarJS.ID), DateTime.Now, HttpContext, calendarJS.ID);

                List<int> types = new List<int>
                {
                    (int)CalendarJobsConstants.Type.NotifyUpcomingEvents,
                    (int)CalendarJobsConstants.Type.NotifyStartEvents,
                    (int)CalendarJobsConstants.Type.LockEventAfterFinish,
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

                List<CalendarModel> calendars = _iCalendarService.GetListCalendarDayV2(joinType, type, day, userID);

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

                List<CalendarModel> calendars = _iCalendarService.GetListCalendarMonthV2(joinType, type, year, month, userID);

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

                List<CalendarModel> calendars = _iCalendarService.GetListCalendarWeekV2(joinType, type, fromDate, toDate, userID);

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
