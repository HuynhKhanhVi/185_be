using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.CalendarJoins;
using AIDI.Core.Services.Calendars;
using AIDI.Core.Services.Notifications;
using AIDI.Core.Services.Roles;
using AIDI.Core.Services.Settings;
using AIDI.Core.Services.Users;
using AIDI.Core.SignalR;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Calendars;
using AIDI.JS.Notifications;
using AIDI.Model.Databases.CalendarJobs;
using AIDI.Model.Databases.CalendarJoins;
using AIDI.Model.Databases.Calendars;
using AIDI.Model.Databases.Settings;
using AIDI.Model.Databases.Users;
using Dapper;
using Google.Protobuf.WellKnownTypes;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.CalendarJobs
{
    public class InsertCalendarJobModel
    {
        public string CalendarID { get; set; }
        public string JobId { get; set; }
        public DateTime Deadline { get; set; }
        public int Status { get; set; }
        public int Type { get; set; }
    }
    public interface ICalendarJobService
    {
        // Cron Job chuyển sang mặc định là tự động không lý do cho những user nào không xác nhận
        void AutoRejectUnconfirmedUsers(string calendarId, DateTime FromTime, int Version);

        // Cron Job tự khóa sau mấy ngày nếu như event kết thúc và user chưa khóa
        void LockEventAfterEndDate(string calendarId, DateTime ToTime);

        // Cron Job thông báo sắp đến Lịch
        void NotifyUpcomingEvents(string calendarId, DateTime FromTime, int Version);

        void NotifyStartEvents(string calendarId, DateTime FromTime, int Version);

        void LockEventAfterEndDateVersion2(string calendarId, DateTime ToTime);

        void CancelJob(string calendarId, List<int> Type);
    }
    public class CalendarJobService : ICalendarJobService
    {
        private readonly ICore2Context _iCore2Context;
        private readonly INotificationService _iNotificationService;
        private readonly ISignalRHelperService _iSignalRHelperService;
        private readonly ICalendarService _iCalendarService;
        private readonly ICalendarJoinService _iCalendarJoinService;
        private readonly IUserService _iUserService;
        private readonly ISettingNotificationService _iSettingNotificationService;
        private readonly IRoleService _iRoleService;

        public CalendarJobService(
             ICore2Context iCore2Context,
             INotificationService iNotificationService,
             ISignalRHelperService iSignalRHelperService,
             ICalendarService iCalendarService,
             ICalendarJoinService iCalendarJoinService,
             IUserService iUserService,
             ISettingNotificationService iSettingNotificationService,
             IRoleService iRoleService
        ) 
        {
            _iCore2Context = iCore2Context;
            _iNotificationService = iNotificationService;
            _iSignalRHelperService = iSignalRHelperService;
            _iCalendarService = iCalendarService;
            _iCalendarJoinService = iCalendarJoinService;
            _iUserService = iUserService;
            _iSettingNotificationService = iSettingNotificationService;
            _iRoleService = iRoleService;
        }

        public void AutoRejectUnconfirmedUsers(string calendarId, DateTime FromTime, int Version)
        {
            CalendarModel calendar = Version == (int)CalendarConstants.Version.Verion_1 ?
                _iCalendarService.GetById(calendarId) : _iCalendarService.GetByIdV2(calendarId);

            if (calendar != null)
            {
                // tạo job mới
                TimeSpan delayStart = FromTime - DateTime.Now;
                if (delayStart.TotalSeconds <= 0) delayStart = TimeSpan.FromSeconds(1);
                string jobIdDeadline = Hangfire.BackgroundJob.Schedule(() => CheckUserNotConfirmed(calendarId, Version), delayStart);

                InsertCalendarJobModel model = new InsertCalendarJobModel
                {
                    CalendarID = calendarId,
                    Deadline = FromTime,
                    JobId = jobIdDeadline,
                    Status = (int)CalendarJobsConstants.Status.Active,
                    Type = (int)CalendarJobsConstants.Type.AutoRejectUnconfirmedUsers
                };
                _saveToCalendarJob(model);
            }
        }

        public void LockEventAfterEndDate(string calendarId, DateTime ToTime)
        {
            // lấy setting
            SettingsNotification setting = _iSettingNotificationService.GetSettingByKey(SettingsNotificationConstants.Keys.LockCalendarAfterDays);

            if (setting != null) 
            {
                int lockSetting = int.Parse(setting.Value);

                // Tính thời điểm chạy
                DateTime runTime = ToTime.AddDays(lockSetting);
                TimeSpan delay = runTime - DateTime.Now;
                if (delay.TotalSeconds <= 0) delay = TimeSpan.FromSeconds(1);
                string jobIdLock = Hangfire.BackgroundJob.Schedule(() => LockEventAfterDay(calendarId), delay);
                InsertCalendarJobModel model = new InsertCalendarJobModel
                {
                    CalendarID = calendarId,
                    Deadline = runTime,
                    JobId = jobIdLock,
                    Status = (int)CalendarJobsConstants.Status.Active,
                    Type = (int)CalendarJobsConstants.Type.LockEventAfterEndDate
                };
                _saveToCalendarJob(model);
            }
        }

        public void LockEventAfterEndDateVersion2(string calendarId, DateTime ToTime)
        {
            List<CalendarJobsModel> oldCalendarJob = _getCalendarJobs(calendarId, (int)CalendarJobsConstants.Type.LockEventAfterFinish);

            TimeSpan delay = ToTime - DateTime.Now;
            if (delay.TotalSeconds <= 0) delay = TimeSpan.FromSeconds(1);
            string jobIdLock = Hangfire.BackgroundJob.Schedule(() => LockEventAfterFinish(calendarId), delay);
            InsertCalendarJobModel model = new InsertCalendarJobModel
            {
                CalendarID = calendarId,
                Deadline = ToTime,
                JobId = jobIdLock,
                Status = (int)CalendarJobsConstants.Status.Active,
                Type = (int)CalendarJobsConstants.Type.LockEventAfterFinish
            };
            _saveToCalendarJob(model);
        }

        public void NotifyUpcomingEvents(string calendarId, DateTime FromTime, int Version)
        {
            // lấy setting
            SettingsNotification setting = _iSettingNotificationService.GetSettingByKey(SettingsNotificationConstants.Keys.ReminderBefore);
            if (setting != null)
            {
                // Parse mảng phút từ setting
                int[] result = JsonConvert.DeserializeObject<int[]>(setting.Value);
                if (result == null || result.Length == 0) return;

                // Sắp xếp giảm dần để xử lý
                var sortedMinutes = result.OrderByDescending(x => x).ToList();

                TimeSpan timeLeft = FromTime - DateTime.Now;
                double minutesLeft = timeLeft.TotalMinutes;

                int minMinute = sortedMinutes.Min();

                // Nếu thời gian còn lại nhỏ hơn số nhỏ nhất => bắn thông báo ngay
                if (minutesLeft < minMinute)
                {
                    int ceilValue = (int)Math.Ceiling(minutesLeft);
                    Notify(calendarId, $"{ceilValue} phút", Version, true);
                    return;
                }

                // Lọc ra mốc hợp lệ:
                // - mốc <= thời gian còn lại
                // - thời điểm thông báo vẫn ở tương lai
                var validReminders = sortedMinutes
                    .Where(m => m <= minutesLeft &&
                                (FromTime - TimeSpan.FromMinutes(m) > DateTime.Now))
                    .OrderByDescending(m => m)
                    .Select(m => (Offset: TimeSpan.FromMinutes(m), Label: $"{m} phút"))
                    .ToList();

                foreach (var (offset, label) in validReminders)
                {
                    DateTime notifyTime = FromTime - offset;
                    TimeSpan delay = notifyTime - DateTime.Now;
                    if (delay.TotalSeconds <= 0) delay = TimeSpan.FromSeconds(1);

                    string jobId = Hangfire.BackgroundJob.Schedule(
                        () => Notify(calendarId, label, Version, false),
                        delay
                    );

                    InsertCalendarJobModel jobModel = new InsertCalendarJobModel
                    {
                        CalendarID = calendarId,
                        Deadline = notifyTime,
                        JobId = jobId,
                        Status = (int)CalendarJobsConstants.Status.Active,
                        Type = (int)CalendarJobsConstants.Type.NotifyUpcomingEvents
                    };

                    _saveToCalendarJob(jobModel);
                }
            }
        }

        public void NotifyStartEvents(string calendarId, DateTime FromTime, int Version)
        {
            var delay = FromTime - DateTime.Now;
            if (delay.TotalSeconds <= 0) delay = TimeSpan.FromSeconds(1);
            string jobId = Hangfire.BackgroundJob.Schedule(() => NotifyStart(calendarId, Version), delay);

            InsertCalendarJobModel model = new InsertCalendarJobModel
            {
                CalendarID = calendarId,
                Deadline = FromTime,
                JobId = jobId,
                Status = (int)CalendarJobsConstants.Status.Active,
                Type = (int)CalendarJobsConstants.Type.NotifyStartEvents
            };
            _saveToCalendarJob(model);
        }

        public void CancelJob(string calendarId, List<int> Type)
        {
            var typesStr = string.Join(", ", Type); // "2, 3, 4" System.Data.SqlClient.SqlException: 'Incorrect syntax near '`'.'
            List<CalendarJobsModel> oldCalendarJob = _iCore2Context.Query<CalendarJobsModel>($@"
                SELECT * FROM CalendarJobs WHERE CalendarID = @CalendarID AND [Status] = 0 AND [Type] IN ({typesStr})
            ", new
            {
                CalendarID = calendarId,
            }).ToList();

            if (oldCalendarJob != null && oldCalendarJob.Count > 0)
            {
                var idsStr = string.Join(", ", oldCalendarJob.Select(x => $"'{x.ID}'"));
                _iCore2Context.Execute($@"
                    UPDATE CalendarJobs
                    SET [Status] = 1
                    WHERE ID IN ({idsStr})
                ");

                foreach (CalendarJobsModel item in oldCalendarJob)
                {
                    Hangfire.BackgroundJob.Delete(item.JobId);
                }
            }
        }

        private void _saveToCalendarJob(InsertCalendarJobModel model)
        {
            // lưu vào bảng calendar job
            DataTable dt = new DataTable();
            dt.Columns.Add("CalendarID", typeof(string));
            dt.Columns.Add("JobId", typeof(string));
            dt.Columns.Add("Deadline", typeof(DateTime));
            dt.Columns.Add("Status", typeof(int));
            dt.Columns.Add("Type", typeof(int));

            dt.Rows.Add(
               model.CalendarID ?? (object)DBNull.Value,
               model.JobId ?? (object)DBNull.Value,
               model.Deadline,
               model.Status,
               model.Type
            );
            var parameters = new DynamicParameters();
            parameters.Add("@CalendarJobs", dt.AsTableValuedParameter("dbo.CalendarJobType"));
            int rowsAffected = _iCore2Context.Execute("dbo.SP_InsertCalendarJobs", parameters, commandType: CommandType.StoredProcedure);
        }

        private List<CalendarJobsModel> _getCalendarJobs(string calendarId, int type)
        {
            List<CalendarJobsModel> oldCalendarJob = _iCore2Context.Query<CalendarJobsModel>(@"
                SELECT * FROM CalendarJobs WHERE CalendarID = @CalendarID AND Type = @Type AND Status = 0
            ", new
            {
                CalendarID = calendarId,
                Type = type
            }).ToList();

            return oldCalendarJob;
        }

        [Hangfire.AutomaticRetry(Attempts = 3)]
        public void CheckUserNotConfirmed(string calendarId, int Version)
        {
            try
            {
                // Khai báo
                List<CalendarJoinModel> listUserNotConfirmed = new List<CalendarJoinModel>();
                CalendarModel calendar = _iCalendarService.GetById(calendarId);
                List<CalendarJoinModel> calendarJoins = _iCalendarJoinService.GetByCalendar(calendarId);
                List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                List<string> listUser = new List<string>();

                if (calendarJoins.Count > 0)
                {
                    foreach (CalendarJoinModel item in calendarJoins)
                    {
                        // Tìm user chưa xác nhận lời mời
                        if (!item.RefuseDated.HasValue && !item.AcceptDated.HasValue)
                        {
                            listUserNotConfirmed.Add(item);
                            listUser.Add(item.UserID);
                        }
                    }
                    // update sang từ chối không lý do
                    if (listUserNotConfirmed.Count > 0)
                    {
                        string idsStr = string.Join(", ", listUserNotConfirmed.Select(x => $"'{x.UserID}'"));
                        _iCore2Context.Execute($@"
                              UPDATE {tableName(Version)}
                              SET 
                                AcceptType = @AcceptType,
                                RefuseDated = @RefuseDated
                              WHERE CalendarID = @CalendarID AND UserID IN ({idsStr})  
                        ", new
                        {
                            CalendarID = calendarId,
                            RefuseDated = DateTime.Now,
                            AcceptType = (int)CalendarJoinConstants.AcceptTypes.Refuse,
                        });
                    }
                    string title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle);
                    string idsJoin = string.Join(", ", listUser.Select(x => $"'{x}'"));
                    string contentTemplate = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarRefuseNoReasonContent);
                    List<UserModel> listUsers = _iCore2Context.Query<UserModel>($@"
                        SELECT * FROM Users WHERE ID IN ({idsJoin})
                    ").ToList();
                    string fullNames = string.Join(", ", listUsers.Select(x => $"{x.FullName}"));
                    string content = contentTemplate.Replace("{0}", fullNames).Replace("{1}", calendar.Name);
                    string notiID = Guid.NewGuid().ToString();
                    // Tạo thông báo cho người tạo
                    var noti = new NotificationCreateJS
                    {
                        ID = notiID,
                        Title = title,
                        Content = content,
                        Type = Version == (int)CalendarConstants.Version.Verion_2 ? (int)NotificationsConstants.Type.Calendar : (int)NotificationsConstants.Type.CalendarVersion2,
                        RefID = calendarId,
                        Time = DateTime.Now,
                        From = "System",
                        To = calendar.CreatedBy,
                        UniqueKey = FunctionConstants.Calendar
                    };
                    notificationCreateJS.Add(noti);
                    _iNotificationService.CreateBatch(notificationCreateJS);
                    NotificationCreateJS realtimeNoti = new NotificationCreateJS
                    {
                        ID = notiID,
                        Title = title,
                        Content = content,
                        Type = Version == (int)CalendarConstants.Version.Verion_2 ? (int)NotificationsConstants.Type.Calendar : (int)NotificationsConstants.Type.CalendarVersion2,
                        RefID = calendarId,
                        Time = DateTime.Now,
                        From = null,
                        To = null,
                        UniqueKey = FunctionConstants.Calendar
                    };
                    _iSignalRHelperService.SendSingleNotification(calendar.CreatedBy, realtimeNoti);

                    // Cập nhật trạng thái job (hoặc lưu log tuỳ ý)
                    string calendarJobID = _iCore2Context.Query<string>("select JobId from CalendarJobs where CalendarID = @CalendarID And Status = 0 And [Type] = @Type", new
                    {
                        CalendarID = calendarId,
                        Type = (int)CalendarJobsConstants.Type.AutoRejectUnconfirmedUsers,
                    }).FirstOrDefault();

                    if (calendarJobID != null)
                    {
                        // Cập nhật trạng thái Job đã hoàn thành
                        _iCore2Context.Execute("UPDATE CalendarJobs SET Status = 2 WHERE JobId = @JobId", new { JobId = calendarJobID });
                    }
                }
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
            }
        }

        [Hangfire.AutomaticRetry(Attempts = 3)]
        public void LockEventAfterDay(string calendarId) 
        {
            try
            {
                CalendarModel calendar = _iCalendarService.GetById(calendarId);

                if (calendar != null)
                {
                    if (!calendar.IsLocked)
                    {
                        CalendarActionJS calendarPayload = new CalendarActionJS { ID = calendarId };
                        bool isLocked = _iCalendarService.Lock(calendarPayload);

                        if (isLocked)
                        {
                            // Cập nhật trạng thái job (hoặc lưu log tuỳ ý)

                            string calendarJobID = _iCore2Context.Query<string>("select JobId from CalendarJobs where CalendarID = @CalendarID And Status = 0 And [Type] = @Type", new
                            {
                                CalendarID = calendarId,
                                Type = (int)CalendarJobsConstants.Type.LockEventAfterEndDate,
                            }).FirstOrDefault();

                            if (calendarJobID != null)
                            {
                                // Cập nhật trạng thái Job đã hoàn thành
                                _iCore2Context.Execute("UPDATE CalendarJobs SET Status = 2 WHERE JobId = @JobId", new { JobId = calendarJobID });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
            }
        }

        [Hangfire.AutomaticRetry(Attempts = 3)]
        public void LockEventAfterFinish(string calendarId)
        {
            try
            {
                CalendarModel calendar = _iCalendarService.GetByIdV2(calendarId);

                if (calendar != null)
                {
                    if (!calendar.IsLocked)
                    {
                        CalendarActionJS calendarPayload = new CalendarActionJS { ID = calendarId };
                        bool isLocked = _iCalendarService.LockV2(calendarPayload);

                        if (isLocked)
                        {
                            // Cập nhật trạng thái job (hoặc lưu log tuỳ ý)

                            string calendarJobID = _iCore2Context.Query<string>("select JobId from CalendarJobs where CalendarID = @CalendarID And Status = 0 And [Type] = @Type", new
                            {
                                CalendarID = calendarId,
                                Type = (int)CalendarJobsConstants.Type.LockEventAfterFinish,
                            }).FirstOrDefault();

                            if (calendarJobID != null)
                            {
                                // Cập nhật trạng thái Job đã hoàn thành
                                _iCore2Context.Execute("UPDATE CalendarJobs SET Status = 2 WHERE JobId = @JobId", new { JobId = calendarJobID });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
            }
        }

        public void NotifyEventUpcoming(string calendarId, string label, bool isFast = false)
        {
            try
            {
                CalendarModel calendar = _iCalendarService.GetById(calendarId);
                if (calendar != null)
                {
                    List<CalendarJoinModel> calendarJoins = _iCalendarJoinService.GetByCalendar(calendarId);
                    string title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle);
                    string contentTemplate = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarNotifyComingEventContent)
                        .Replace("{0}", calendar.Name).Replace("{1}", label).Replace("{2}", calendar.FromTime?.ToString("HH:mm dd/MM/yyyy"));

                    if (calendarJoins.Count > 0)
                    {
                        calendarJoins.Add(new CalendarJoinModel
                        {
                            UserID = calendar.CreatedBy
                        });
                        List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                        List<string> listUserIds = new List<string>();
                        foreach (CalendarJoinModel item in calendarJoins)
                        {
                            if (item.AcceptDated.HasValue || (!item.AcceptDated.HasValue && !item.RefuseDated.HasValue))
                            {
                                if (!listUserIds.Contains(item.UserID))
                                {
                                    string notiID = Guid.NewGuid().ToString();
                                    NotificationCreateJS noti = new NotificationCreateJS
                                    {
                                        ID = notiID,
                                        Title = title,
                                        Content = contentTemplate,
                                        Type = (int)NotificationsConstants.Type.Calendar,
                                        RefID = calendarId,
                                        Time = DateTime.Now,
                                        From = calendar.CreatedBy,
                                        To = item.UserID,
                                        UniqueKey = FunctionConstants.Calendar
                                    };
                                    notificationCreateJS.Add(noti);
                                    listUserIds.Add(item.UserID);

                                    NotificationCreateJS realtimeNoti = new NotificationCreateJS
                                    {
                                        ID = notiID,
                                        Title = title,
                                        Content = contentTemplate,
                                        Type = (int)NotificationsConstants.Type.Calendar,
                                        RefID = calendarId,
                                        Time = DateTime.Now,
                                        From = calendar.CreatedBy,
                                        To = null,
                                        UniqueKey = FunctionConstants.Calendar
                                    };

                                    _iSignalRHelperService.SendSingleNotification(item.UserID, realtimeNoti);
                                }
                            }
                        }
                        if (notificationCreateJS.Count > 0)
                        {
                            NotificationCreateJS realtimeNoti = new NotificationCreateJS
                            {
                                Title = title,
                                Content = contentTemplate,
                                Type = (int)NotificationsConstants.Type.Calendar,
                                RefID = calendarId,
                                Time = DateTime.Now,
                                From = calendar.CreatedBy,
                                To = null
                            };
                            _iNotificationService.CreateBatch(notificationCreateJS);
                            _iSignalRHelperService.SendPushNotification(listUserIds, realtimeNoti);
                            if (!isFast)
                            {
                                // Cập nhật trạng thái job (hoặc lưu log tuỳ ý)

                                string calendarJobID = _iCore2Context.Query<string>("select JobId from CalendarJobs where CalendarID = @CalendarID And Status = 0 And [Type] = @Type", new
                                {
                                    CalendarID = calendarId,
                                    Type = CalendarJobsConstants.Type.NotifyUpcomingEvents,
                                }).FirstOrDefault();

                                if (calendarJobID != null)
                                {
                                    // Cập nhật trạng thái Job đã hoàn thành
                                    _iCore2Context.Execute("UPDATE CalendarJobs SET Status = 2 WHERE JobId = @JobId", new { JobId = calendarJobID });
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
            }
        }

        public void NotifyStartEvent(string calendarId)
        {
            try
            {
                CalendarModel calendar = _iCalendarService.GetById(calendarId);
                if (calendar != null)
                {
                    List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                    List<string> listUserIds = new List<string>();
                    string roleName = _iRoleService.GetRoleNameByUserID(calendar.CreatedBy);
                    List<CalendarJoinModel> calendarJoins = _iCalendarJoinService.GetByCalendar(calendarId);
                    string type = calendar.Type == (int)CalendarConstants.Types.Meeting ? "họp" : calendar.Type == (int)CalendarConstants.Types.Collaborate ? "công tác" : "khác";
                    string title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle);
                    string contentTemplate = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarNotifyStartEventContent)
                        .Replace("{0}", type).Replace("{1}", calendar.Name).Replace("{2}", roleName);
                    if (calendarJoins.Count > 0)
                    {
                        calendarJoins.Add(new CalendarJoinModel
                        {
                            UserID = calendar.CreatedBy
                        });
                        foreach (CalendarJoinModel item in calendarJoins)
                        {
                            if (item.AcceptDated.HasValue || (!item.AcceptDated.HasValue && !item.RefuseDated.HasValue))
                            {
                                if (!listUserIds.Contains(item.UserID))
                                {
                                    string notiID = Guid.NewGuid().ToString();
                                    NotificationCreateJS noti = new NotificationCreateJS
                                    {
                                        ID = notiID,
                                        Title = title,
                                        Content = contentTemplate,
                                        Type = (int)NotificationsConstants.Type.Calendar,
                                        RefID = calendarId,
                                        Time = DateTime.Now,
                                        From = calendar.CreatedBy,
                                        To = item.UserID,
                                        UniqueKey = FunctionConstants.Calendar
                                    };
                                    notificationCreateJS.Add(noti);
                                    listUserIds.Add(item.UserID);

                                    NotificationCreateJS realtimeNoti = new NotificationCreateJS
                                    {
                                        ID = notiID,
                                        Title = title,
                                        Content = contentTemplate,
                                        Type = (int)NotificationsConstants.Type.Calendar,
                                        RefID = calendarId,
                                        Time = DateTime.Now,
                                        From = calendar.CreatedBy,
                                        To = null,
                                        UniqueKey = FunctionConstants.Calendar
                                    };

                                    _iSignalRHelperService.SendSingleNotification(item.UserID, realtimeNoti);

                                }
                            }
                        }
                    }
                    if (notificationCreateJS.Count > 0)
                    {
                        NotificationCreateJS realtimeNoti = new NotificationCreateJS
                        {
                            Title = title,
                            Content = contentTemplate,
                            Type = (int)NotificationsConstants.Type.Calendar,
                            RefID = calendarId,
                            Time = DateTime.Now,
                            From = calendar.CreatedBy,
                            To = null
                        };
                        bool execute = _iNotificationService.CreateBatch(notificationCreateJS);
                        if (execute) 
                        {
                            _iSignalRHelperService.SendPushNotification(listUserIds, realtimeNoti);
                            // Cập nhật trạng thái job (hoặc lưu log tuỳ ý)
                            string calendarJobID = _iCore2Context.Query<string>("select JobId from CalendarJobs where CalendarID = @CalendarID And Status = 0 And [Type] = @Type", new
                            {
                                CalendarID = calendarId,
                                Type = CalendarJobsConstants.Type.NotifyStartEvents,
                            }).FirstOrDefault();

                            if (calendarJobID != null)
                            {
                                // Cập nhật trạng thái Job đã hoàn thành
                                _iCore2Context.Execute("UPDATE CalendarJobs SET Status = 2 WHERE JobId = @JobId", new { JobId = calendarJobID });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
            }
        }

        public void NotifyStartEventAllUser(string calendarId)
        {
            try
            {
                CalendarModel calendar = _iCalendarService.GetByIdV2(calendarId);
                if (calendar != null)
                {
                    List<UserModel> users = _iUserService.GetAllUsers();
                    List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                    List<string> listUserIds = new List<string>();
                    string type = calendar.Type == (int)CalendarConstants.Types.Meeting ? "họp" : calendar.Type == (int)CalendarConstants.Types.Collaborate ? "công tác" : "khác"; 
                    string roleName = _iRoleService.GetRoleNameByUserID(calendar.CreatedBy);
                    string title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle);
                    string contentTemplate = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarNotifyStartEventContent)
                        .Replace("{0}", type).Replace("{1}", calendar.Name).Replace("{2}", roleName);

                    foreach (UserModel item in users)
                    {
                        if (!listUserIds.Contains(item.ID))
                        {
                            string notiID = Guid.NewGuid().ToString();
                            NotificationCreateJS noti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = title,
                                Content = contentTemplate,
                                Type = (int)NotificationsConstants.Type.CalendarVersion2,
                                RefID = calendarId,
                                Time = DateTime.Now,
                                From = calendar.CreatedBy,
                                To = item.ID,
                                UniqueKey = FunctionConstants.Calendar
                            };
                            notificationCreateJS.Add(noti);
                            listUserIds.Add(item.ID);

                            NotificationCreateJS realtimeNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = title,
                                Content = contentTemplate,
                                Type = (int)NotificationsConstants.Type.CalendarVersion2,
                                RefID = calendarId,
                                Time = DateTime.Now,
                                From = calendar.CreatedBy,
                                To = null,
                                UniqueKey = FunctionConstants.Calendar
                            };


                            _iSignalRHelperService.SendSingleNotification(item.ID, realtimeNoti);
                        }
                            
                    }
                    NotificationCreateJS realtimeNotiPush = new NotificationCreateJS
                    {
                        Title = title,
                        Content = contentTemplate,
                        Type = (int)NotificationsConstants.Type.CalendarVersion2,
                        RefID = calendarId,
                        Time = DateTime.Now,
                        From = calendar.CreatedBy,
                        To = null
                    };
                    _iNotificationService.CreateBatch(notificationCreateJS);
                    _iSignalRHelperService.SendPushNotification(listUserIds, realtimeNotiPush);
                    // Cập nhật trạng thái job (hoặc lưu log tuỳ ý)

                    string calendarJobID = _iCore2Context.Query<string>("select JobId from CalendarJobs where CalendarID = @CalendarID And Status = 0 And [Type] = @Type", new
                    {
                        CalendarID = calendarId,
                        Type = CalendarJobsConstants.Type.NotifyStartEvents,
                    }).FirstOrDefault();

                    if (calendarJobID != null)
                    {
                        // Cập nhật trạng thái Job đã hoàn thành
                        _iCore2Context.Execute("UPDATE CalendarJobs SET Status = 2 WHERE JobId = @JobId", new { JobId = calendarJobID });
                    }
                }
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
            }
        }

        public void NotifyEventUpcomingAllUser(string calendarId, string label, bool isFast)
        {
            try
            {
                CalendarModel calendar = _iCalendarService.GetByIdV2(calendarId);
                if (calendar != null)
                {
                    List<UserModel> users = _iUserService.GetAllUsers();
                    string title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarAssignTitle);
                    string contentTemplate = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.CalendarNotifyComingEventContent)
                        .Replace("{0}", calendar.Name).Replace("{1}", label).Replace("{2}", calendar.FromTime?.ToString("HH:mm dd/MM/yyyy"));

                    if (users.Count > 0)
                    {
                        List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                        List<string> listUserIds = new List<string>();
                        foreach (UserModel item in users)
                        {
                            if (!listUserIds.Contains(item.ID))
                            {
                                string notiID = Guid.NewGuid().ToString();

                                NotificationCreateJS noti = new NotificationCreateJS
                                {
                                    ID = notiID,
                                    Title = title,
                                    Content = contentTemplate,
                                    Type = (int)NotificationsConstants.Type.CalendarVersion2,
                                    RefID = calendarId,
                                    Time = DateTime.Now,
                                    From = calendar.CreatedBy,
                                    To = item.ID,
                                    UniqueKey = FunctionConstants.Calendar
                                };
                                notificationCreateJS.Add(noti);
                                listUserIds.Add(item.ID);

                                NotificationCreateJS realtimeNoti = new NotificationCreateJS
                                {
                                    ID = notiID,
                                    Title = title,
                                    Content = contentTemplate,
                                    Type = (int)NotificationsConstants.Type.CalendarVersion2,
                                    RefID = calendarId,
                                    Time = DateTime.Now,
                                    From = calendar.CreatedBy,
                                    To = null,
                                    UniqueKey = FunctionConstants.Calendar
                                };


                                _iSignalRHelperService.SendSingleNotification(item.ID, realtimeNoti);
                            }
                        }
                        NotificationCreateJS realtimeNotiPush = new NotificationCreateJS
                        {
                            Title = title,
                            Content = contentTemplate,
                            Type = (int)NotificationsConstants.Type.CalendarVersion2,
                            RefID = calendarId,
                            Time = DateTime.Now,
                            From = calendar.CreatedBy,
                            To = null
                        };
                        _iNotificationService.CreateBatch(notificationCreateJS);
                        _iSignalRHelperService.SendPushNotification(listUserIds, realtimeNotiPush);
                        // Cập nhật trạng thái job (hoặc lưu log tuỳ ý)

                        if (!isFast) 
                        {
                            string calendarJobID = _iCore2Context.Query<string>("select JobId from CalendarJobs where CalendarID = @CalendarID And Status = 0 And [Type] = @Type", new
                            {
                                CalendarID = calendarId,
                                Type = CalendarJobsConstants.Type.NotifyUpcomingEvents,
                            }).FirstOrDefault();

                            if (calendarJobID != null)
                            {
                                // Cập nhật trạng thái Job đã hoàn thành
                                _iCore2Context.Execute("UPDATE CalendarJobs SET Status = 2 WHERE JobId = @JobId", new { JobId = calendarJobID });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
            }
        }

        private string tableName(int Version)
        {
            string calendarJoinTable = Version == (int)CalendarConstants.Version.Verion_2 ? "CalendarJoinsV2" : "CalendarJoins";
            return calendarJoinTable;
        }

        [Hangfire.AutomaticRetry(Attempts = 3)]
        public void Notify(string calendarId, string label, int Version, bool isFast = false)
        {
            if (Version == (int)CalendarConstants.Version.Verion_1) NotifyEventUpcoming(calendarId, label, isFast);
            else NotifyEventUpcomingAllUser(calendarId, label, isFast);
        }

        [Hangfire.AutomaticRetry(Attempts = 3)]
        public void NotifyStart(string calendarId, int Version)
        {
            if (Version == (int)CalendarConstants.Version.Verion_1) NotifyStartEvent(calendarId);
            else NotifyStartEventAllUser(calendarId);
        }
    }
}
