using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Notifications;
using AIDI.Core.SignalR;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Notifications;
using AIDI.Model.Databases.Maintenances;
using AIDI.Model.Databases.Users;
using Hangfire;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AIDI.Core.Services.Maintenances
{
    public class InsertMaintenanceJobModel
    {
        public string MaintenanceID { get; set; }
        public string JobID { get; set; }
        public DateTime Deadline { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int Status { get; set; }
        public int Type { get; set; }

    }
    public interface IMaintenanceJobsService
    {
        void ScheduleRunMaintenance(string maintenanceId, DateTime startTime, string token);
        void ScheduleFinishMaintenance(string maintenanceId, DateTime endTime, string token);
        void Cancel(string maintenanceId, int type);
        void ScheduleNotifyBeforeMaintenance(string maintenanceId, DateTime startTime);

    }
    public class MaintenanceJobsService : IMaintenanceJobsService
    {
        private readonly ICore2Context _iCore2Context;
        private readonly IMaintenanceSessionsService _iMaintenanceSessionsService;
        private readonly IMaintenanceAllowdUsersService _iMaintenanceAllowdUsersService;
        private readonly INotificationService _iNotificationService;
        private readonly ISignalRHelperService _iSignalRHelperService;

        public MaintenanceJobsService(
           ICore2Context iCore2Context,
           IMaintenanceSessionsService iMaintenanceSessionsService,
           IMaintenanceAllowdUsersService iMaintenanceAllowdUsersService,
           INotificationService iNotificationService,
            ISignalRHelperService iSignalRHelperService
        )
        {
            _iCore2Context = iCore2Context;
            _iMaintenanceSessionsService = iMaintenanceSessionsService;
            _iMaintenanceAllowdUsersService = iMaintenanceAllowdUsersService;
            _iSignalRHelperService = iSignalRHelperService;
            _iNotificationService = iNotificationService;
        }

        public void ScheduleFinishMaintenance(string maintenanceId, DateTime endTime, string token)
        {
            try
            {
                TimeSpan delay = endTime - DateTime.Now;
                if (delay.TotalSeconds <= 0) delay = TimeSpan.FromSeconds(1);

                string jobId = BackgroundJob.Schedule(() => FinishMaintenanceCallback(maintenanceId, token), delay);

                InsertMaintenanceJobModel model = new InsertMaintenanceJobModel()
                {
                    MaintenanceID = maintenanceId,
                    JobID = jobId,
                    Status = (int)MaintenanceConstants.Status.Active,
                    Type = (int)MaintenanceConstants.Type.ScheduleFinish,
                    Deadline = endTime,
                };

                _saveMaintenanceJob(model);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
            }
        }

        public void ScheduleRunMaintenance(string maintenanceId, DateTime startTime, string token)
        {
            try
            {
                TimeSpan delay = startTime - DateTime.Now;
                if (delay.TotalSeconds <= 0) delay = TimeSpan.FromSeconds(1);

                string jobId = BackgroundJob.Schedule(() => RunMaintenanceCallback(maintenanceId, token), delay);

                InsertMaintenanceJobModel model = new InsertMaintenanceJobModel()
                {
                    MaintenanceID = maintenanceId,
                    JobID = jobId,
                    Status = (int)MaintenanceConstants.Status.Active,
                    Type = (int)MaintenanceConstants.Type.ScheduleRunStartTime,
                    Deadline = startTime,
                };

                _saveMaintenanceJob(model);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
            }
        }
         
        public void ScheduleNotifyBeforeMaintenance(
                string maintenanceId,
                DateTime startTime)
        {
            try
            {
                int notifyBeforeMinutes = 60;
                DateTime notifyTime = startTime.AddMinutes(-notifyBeforeMinutes);

                double minutesLeft = (startTime - DateTime.Now).TotalMinutes;
                if (minutesLeft <= notifyBeforeMinutes + 5)
                {
                    NotifyBeforeMaintenanceCallback(maintenanceId, startTime);
                    return;
                }

                // Ngược lại -> schedule tới notifyTime
                TimeSpan delay = notifyTime - DateTime.Now;

                string jobId = BackgroundJob.Schedule(
                    () => NotifyBeforeMaintenanceCallback(maintenanceId, startTime),
                    delay
                );

                InsertMaintenanceJobModel model = new InsertMaintenanceJobModel()
                {
                    MaintenanceID = maintenanceId,
                    JobID = jobId,
                    Status = (int)MaintenanceConstants.Status.Active,
                    Type = (int)MaintenanceConstants.Type.NotifyBeforeStartTime,
                    Deadline = notifyTime,
                };

                _saveMaintenanceJob(model);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
            }
        }

        // call back
        private void _saveMaintenanceJob(InsertMaintenanceJobModel model)
        {
            _iCore2Context.Execute($@"
                INSERT INTO MaintenanceJobs (ID, MaintenanceID, JobID, Deadline, CreatedDate, Status, Type)
                       VALUES (NEWID(), @MaintenanceID, @JobID, @Deadline, @CreatedDate, @Status, @Type)
            ", model);
        }

        private void _updateMaintenanceJob(string jobId, int status)
        {
            _iCore2Context.Execute($@"
                UPDATE MaintenanceJobs 
                       SET Status = @Status 
                       WHERE JobID = @JobID
            ", new
            {
                JobID = jobId,
                Status = status
            });
        }

        private MaintenanceJobsModel _getMaintenanceJobById(string maintenanceId, int type)
        {
            MaintenanceJobsModel data = _iCore2Context.Query<MaintenanceJobsModel>($@"
                SELECT * FROM MaintenanceJobs WHERE MaintenanceID = @MaintenanceID AND Type = @Type
            ", new { MaintenanceID = maintenanceId, Type = type }).FirstOrDefault();

            return data;
        }

        [Hangfire.AutomaticRetry(Attempts = 3)]
        public void RunMaintenanceCallback(string maintenanceId, string token)
        {
            try
            {
                MaintenanceSessionsModel checkEmergency = _iMaintenanceSessionsService.CheckEmergency();
                if (checkEmergency != null)
                {
                    // finish & cancel reason
                    _iMaintenanceSessionsService.TurnOnOrOffMaintenance(maintenanceId, false, "Tắt bị động do trùng lịch khẩn cấp", true);
                    // update job start, end to finish
                    var jobStart = _getMaintenanceJobById(maintenanceId, (int)MaintenanceConstants.Type.ScheduleRunStartTime);
                    var jobEnd = _getMaintenanceJobById(maintenanceId, (int)MaintenanceConstants.Type.ScheduleFinish);

                    if (jobStart != null && jobEnd != null)
                    {
                        _updateMaintenanceJob(jobStart.JobID, (int)MaintenanceConstants.Status.Finished);
                        _updateMaintenanceJob(jobEnd.JobID, (int)MaintenanceConstants.Status.Canceled);
                        Hangfire.BackgroundJob.Delete(jobEnd.JobID);
                    }
                    return;
                }

                MaintenanceSessionsModel data = _iMaintenanceSessionsService.GetById(maintenanceId);
                if (data != null)
                {
                    // active
                    _iMaintenanceSessionsService.TurnOnOrOffMaintenance(maintenanceId, true);
                    //_saveEnableOrDisable(token, false);
                    _iMaintenanceSessionsService.LogoutAll(data.CreatedBy);
                    List<string> listUser = new List<string>();
                    List<UserModel> usersAll = _iCore2Context.Query<UserModel>(
                        "EXEC SP_GetListUserDropdownWithInfo @FullRole",
                        new { FullRole = 1 }
                        ).ToList();

                    foreach (var user in usersAll)
                    {
                        if (!listUser.Contains(user.ID))
                        {
                            listUser.Add(user.ID);
                        }
                    }
                    _iSignalRHelperService.SendMaintenance(listUser, new
                    {
                        id = maintenanceId,
                        active = 1,
                        countdown = false,
                    });
                    _iCore2Context.Execute($@"UPDATE MaintenanceSessions SET IsCountDown = 0 WHERE ID = @ID", new { ID = maintenanceId });

                    // finishJob
                    var jobStart = _getMaintenanceJobById(maintenanceId, (int)MaintenanceConstants.Type.ScheduleRunStartTime);

                    if (jobStart != null)
                    {
                        _updateMaintenanceJob(jobStart.JobID, (int)MaintenanceConstants.Status.Finished);
                    }
                    return;
                }
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
            }
        }

        [Hangfire.AutomaticRetry(Attempts = 3)]
        public void FinishMaintenanceCallback(string maintenanceId, string token)
        {
            try
            {
                MaintenanceSessionsModel data = _iMaintenanceSessionsService.GetById(maintenanceId);
                if (data != null)
                {
                    _iMaintenanceSessionsService.TurnOnOrOffMaintenance(maintenanceId, false, "", true);
                    //_saveEnableOrDisable(token, true);

                    string dateNewPart = data.EndTime.Value.ToString("dd/MM/yyyy");
                    string timeNewPart = data.EndTime.Value.ToString("HH:mm");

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
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            Title = title,
                            Content = content,
                            Type = (int)NotificationsConstants.Type.System,
                            RefID = maintenanceId,
                            Time = DateTime.Now,
                            From = "System",
                            To = user.ID,
                            UniqueKey = FunctionConstants.SettingsMaintenance
                        };

                        if (!listUser.Contains(user.ID))
                        {
                            notificationCreateJS.Add(objNoti);
                            listUser.Add(user.ID);
                        }
                    }

                    NotificationCreateJS objSendNoti = new NotificationCreateJS
                    {
                        Title = title,
                        Content = content,
                        Type = (int)NotificationsConstants.Type.System,
                        RefID = maintenanceId,
                        Time = DateTime.Now,
                        From = "System",
                        To = null,
                        UniqueKey = FunctionConstants.SettingsMaintenance
                    };

                    _iNotificationService.CreateBatch(notificationCreateJS);
                    // Gửi thông báo
                    _iSignalRHelperService.SendNotification(listUser, objSendNoti);

                    var job = _getMaintenanceJobById(maintenanceId, (int)MaintenanceConstants.Type.ScheduleFinish);

                    if (job != null)
                    {
                        _updateMaintenanceJob(job.JobID, (int)MaintenanceConstants.Status.Finished);
                    }
                    return;
                }
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
            }
        }

        [Hangfire.AutomaticRetry(Attempts = 3)]
        public void NotifyBeforeMaintenanceCallback(string maintenanceId, DateTime startTime)
        {
            try
            {
                MaintenanceSessionsModel checkEmergency = _iMaintenanceSessionsService.CheckEmergency();
                if (checkEmergency == null)
                {
                    string dateNewPart = startTime.ToString("dd/MM/yyyy");
                    string timeNewPart = startTime.ToString("HH:mm");

                    string title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.MaintenanceExtendTitle);

                    string content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.MaintenanceUpcomingContent)
                        .Replace("{0}", $"{timeNewPart} {dateNewPart}");

                    List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                    List<string> listUser = new List<string>();
                    List<UserModel> usersAll = _iCore2Context.Query<UserModel>(
                        "EXEC SP_GetListUserDropdownWithInfo @FullRole",
                        new { FullRole = 1 }
                        ).ToList();

                    foreach (var user in usersAll)
                    {
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            Title = title,
                            Content = content,
                            Type = (int)NotificationsConstants.Type.System,
                            RefID = maintenanceId,
                            Time = DateTime.Now,
                            From = "System",
                            To = user.ID,
                            UniqueKey = FunctionConstants.SettingsMaintenance
                        };

                        if (!listUser.Contains(user.ID))
                        {
                            notificationCreateJS.Add(objNoti);
                            listUser.Add(user.ID);
                        }
                    }

                    NotificationCreateJS objSendNoti = new NotificationCreateJS
                    {
                        Title = title,
                        Content = content,
                        Type = (int)NotificationsConstants.Type.System,
                        RefID = maintenanceId,
                        Time = DateTime.Now,
                        From = "System",
                        To = null,
                        UniqueKey = FunctionConstants.SettingsMaintenance
                    };

                    _iNotificationService.CreateBatch(notificationCreateJS);
                    // Gửi thông báo
                    _iSignalRHelperService.SendNotification(listUser, objSendNoti);

                    _iSignalRHelperService.SendMaintenance(listUser, new 
                    {
                        startTime,
                        id = maintenanceId,
                        active = 0,
                        countdown = true,
                    });

                    _iCore2Context.Execute($@"UPDATE MaintenanceSessions SET IsCountDown = 1 WHERE ID = @ID", new {ID = maintenanceId });

                    var job = _getMaintenanceJobById(maintenanceId, (int)MaintenanceConstants.Type.NotifyBeforeStartTime);

                    if (job != null)
                    {
                        _updateMaintenanceJob(job.JobID, (int)MaintenanceConstants.Status.Finished);
                    }
                    return;
                }
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
            }
        }

        private void _saveEnableOrDisable(string token, bool isActive)
        {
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
                        IsEnabled = isActive
                    };
                    _disableOrEnableUser(obj, token);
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
                        IsEnabled = isActive
                    };
                    _disableOrEnableUser(obj, token);
                }
            }
        }

        private async void _disableOrEnableUser(AllowedUserJS obj, string token)
        {
            await _iMaintenanceSessionsService.DisableOrEnableUserAsync(obj, token);
        }

        public void Cancel(string maintenanceId, int type)
        {
            var job = _getMaintenanceJobById(maintenanceId, type);

            if (job != null)
            {
                _updateMaintenanceJob(job.JobID, (int)MaintenanceConstants.Status.Canceled);

                Hangfire.BackgroundJob.Delete(job.JobID);
            }
        }
    }
}
