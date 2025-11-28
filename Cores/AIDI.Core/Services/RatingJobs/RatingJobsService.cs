using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Departments;
using AIDI.Core.Services.Notifications;
using AIDI.Core.Services.RatingParticipants;
using AIDI.Core.Services.RatingParticipantsExclude;
using AIDI.Core.Services.Ratings;
using AIDI.Core.Services.Settings;
using AIDI.Core.Services.UserConcurrentlies;
using AIDI.Core.SignalR;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Notifications;
using AIDI.Model.Databases.RatingJobs;
using AIDI.Model.Databases.RatingParticipants;
using AIDI.Model.Databases.Ratings;
using AIDI.Model.Databases.Settings;
using AIDI.Model.Databases.Users;
using Hangfire;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.RatingJobs
{
    public class InsertRatingJobModel
    {
        public string RatingID { get; set; }
        public string JobID { get; set; }
        public DateTime Deadline { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int Status { get; set; }
        public int Type { get; set; }
    }

    public interface IRatingJobsService
    {
        void ScheduleDailyCalculation(string ratingId, DateTime toTime);

        void TurnOffFrameBySetting(string ratingId, DateTime toTime);

        void Cancel(string ratingId, int type);

        void NotiRankingDeadlineWarningTime(string ratingId, DateTime toTime);

        // làm tạm
        bool Final(string ratingId, bool Primary);
    }

    public class RatingJobsService : IRatingJobsService
    {
        private readonly ICore2Context _iCore2Context;
        private readonly IRatingsService _iRatingsService;
        private readonly IDepartmentService _iDepartmentService;
        private readonly IRatingParticipantsService _iRatingParticipantsService;
        private readonly ISettingNotificationService _iSettingNotificationService;
        private readonly IUserConcurrentlyService _iUserConcurrentlyService;
        private readonly IRatingParticipantsExcludeService _iRatingParticipantsExcludeService;
        private readonly INotificationService _iNotificationService;
        private readonly ISignalRHelperService _iSignalRHelperService;

        public RatingJobsService(
            ICore2Context iCore2Context,
            IRatingsService iRatingsService,
            IDepartmentService iDepartmentService,
            IRatingParticipantsService iRatingParticipantsService,
            IUserConcurrentlyService iUserConcurrentlyService,
            ISettingNotificationService iSettingNotificationService,
            IRatingParticipantsExcludeService iRatingParticipantsExcludeService,
            INotificationService iNotificationService,
            ISignalRHelperService iSignalRHelperService
        )
        {
            _iCore2Context = iCore2Context;
            _iRatingsService = iRatingsService;
            _iDepartmentService = iDepartmentService;
            _iUserConcurrentlyService = iUserConcurrentlyService;
            _iRatingParticipantsService = iRatingParticipantsService;
            _iSettingNotificationService = iSettingNotificationService;
            _iRatingParticipantsExcludeService = iRatingParticipantsExcludeService;
            _iSignalRHelperService = iSignalRHelperService;
            _iNotificationService = iNotificationService;
        }

        public void ScheduleDailyCalculation(string ratingId, DateTime toTime)
        {
            try
            {
                string jobId = $"RankingDaily_{ratingId}";
                Hangfire.RecurringJob.AddOrUpdate(jobId, () => RunDailyRanking(ratingId, toTime), "0 0 * * *",
                new Hangfire.RecurringJobOptions
                {
                    TimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time"),
                    QueueName = "critical",
                    MisfireHandling = MisfireHandlingMode.Relaxed
                });
                InsertRatingJobModel model = new InsertRatingJobModel
                {
                    RatingID = ratingId,
                    Deadline = toTime,
                    JobID = jobId,
                    Status = (int)RatingJobsConstant.Status.Active,
                    Type = (int)RatingJobsConstant.Type.ScheduleEveryDay,
                };

                _saveRatingJob(model);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
            }
        }

        public void TurnOffFrameBySetting(string ratingId, DateTime toTime)
        {
            try
            {
                SettingsNotification setting = _iSettingNotificationService.GetSettingByKey(SettingsNotificationConstants.Keys.AllowDisplayFrame);

                if (setting != null)
                {
                    int allowDisplayFrameSetting = int.Parse(setting.Value);

                    DateTime runTime = toTime.AddMonths(allowDisplayFrameSetting);
                    TimeSpan delay = runTime - DateTime.Now;
                    if (delay.TotalSeconds <= 0) delay = TimeSpan.FromSeconds(1);
                    string jobId = Hangfire.BackgroundJob.Schedule(() => TurnOffRatingFrame(ratingId), delay);

                    InsertRatingJobModel model = new InsertRatingJobModel
                    {
                        RatingID = ratingId,
                        Deadline = runTime,
                        JobID = jobId,
                        Status = (int)RatingJobsConstant.Status.Active,
                        Type = (int)RatingJobsConstant.Type.DisableFrame,
                    };

                    _saveRatingJob(model);
                }
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
            }
        }

        public void NotiRankingDeadlineWarningTime(string ratingId, DateTime toTime)
        {
            try
            {
                // lấy setting
                SettingsNotification setting = _iSettingNotificationService.GetSettingByKey(SettingsNotificationConstants.Keys.RankingDeadlineWarningTime);

                if (setting != null)
                {
                    int daysBefore = int.Parse(setting.Value);

                    DateTime runTime = toTime.AddDays(-daysBefore);

                    TimeSpan delay = runTime - DateTime.Now;
                    if (delay.TotalSeconds <= 0) delay = TimeSpan.FromSeconds(1);

                    string jobId = Hangfire.BackgroundJob.Schedule(() => SendRankingDeadlineWarning(ratingId), delay);

                    InsertRatingJobModel model = new InsertRatingJobModel
                    {
                        RatingID = ratingId,
                        Deadline = runTime,
                        JobID = jobId,
                        Status = (int)RatingJobsConstant.Status.Active,
                        Type = (int)RatingJobsConstant.Type.SendRankingDeadlineWarning,
                    };

                    _saveRatingJob(model);
                }
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
            }
        }

        private void _saveRatingJob(InsertRatingJobModel model)
        {
            _iCore2Context.Execute($@"
                INSERT INTO RatingJobs (ID, RatingID, JobID, Deadline, CreatedDate, Status, Type)
                       VALUES (NEWID(), @RatingID, @JobID, @Deadline, @CreatedDate, @Status, @Type)
            ", model);
        }

        private RatingJobsModel _getRatingJobById(string ratingId, int type)
        {
            RatingJobsModel data = _iCore2Context.Query<RatingJobsModel>($@"
                SELECT * FROM RatingJobs WHERE RatingID = @RatingID AND Type = @Type
            ", new { RatingID = ratingId, Type = type }).FirstOrDefault();

            return data;
        }

        private void _updateRatingJob(string jobId, int status)
        {
            _iCore2Context.Execute($@"
                UPDATE RatingJobs 
                       SET Status = @Status 
                       WHERE JobID = @JobID
            ", new
            {
                JobID = jobId,
                Status = status
            });
        }

        // làm tạm
        public bool Final(string ratingId, bool Primary)
        {
            try
            {
                if (ratingId == null) return false;

                var rating = _iRatingsService.GetRating(ratingId);
                if (rating == null) return false;

                var currentParticipants = _iRatingParticipantsService.GetByRatingId(ratingId);
                var currentExcludes = _iRatingParticipantsExcludeService.GetRatingParticipantExclude(ratingId);

                var depts = _iDepartmentService.GetListDepartments();
                var users = _iUserConcurrentlyService.GetByDepartmentsNotDelete(depts.Select(d => d.ID).ToList());

                var validUserIds = users?.Select(u => u.UserID).ToHashSet() ?? new HashSet<string>();
                var validDeptIds = depts?.Select(d => d.ID).ToHashSet() ?? new HashSet<string>();

                // 1. Cleanup Participants
                var invalidParticipants = currentParticipants
                    .Where(p =>
                        (!string.IsNullOrEmpty(p.UserID) && !validUserIds.Contains(p.UserID)) ||
                        (!string.IsNullOrEmpty(p.DepartmentID) && !validDeptIds.Contains(p.DepartmentID))
                    ).ToList();

                foreach (var p in invalidParticipants)
                {
                    _iRatingParticipantsService.DeleteNotTransaction(p.ID);
                }

                // 2. Cleanup Excludes
                var invalidExcludes = currentExcludes
                    .Where(e => !validUserIds.Contains(e.ID))
                    .ToList();

                foreach (var ex in invalidExcludes)
                {
                    _iRatingParticipantsExcludeService.DeleteNotTransaction(ratingId, ex.ID);
                }

                // 3. Add user mới
                var excludeUserIds = currentExcludes?.Select(e => e.ID).ToHashSet() ?? new HashSet<string>();

                var newUsers = users
                    .Where(u => !excludeUserIds.Contains(u.UserID) &&
                                !currentParticipants.Any(c => c.UserID == u.UserID && c.DepartmentID == u.DepartmentID))
                    .ToList();

                if (newUsers.Any())
                {
                    var toAdd = newUsers.Select(u => new RatingParticipantsModel
                    {
                        ID = Guid.NewGuid().ToString(),
                        RatingID = ratingId,
                        DepartmentID = u.DepartmentID,
                        UserID = u.UserID
                    }).ToList();

                    _iRatingParticipantsService.CreateNotTransaction(toAdd);
                }

                // 4. Snapshot & Calculate
                _iRatingsService.SnapShotRatingTaskResults(ratingId);
                _iRatingsService.CalculatePersonalResults(ratingId);
                _iRatingsService.CalculateDepartmentResults(ratingId);

                // 5. Chốt sổ
                _iRatingsService.UpdateFinal(ratingId);
                if (Primary)
                {
                    _iRatingsService.UpdateFrameStatus(ratingId, 1);
                }

                // notifications
                List<RatingParticipantsModel> currentUsers = _iRatingParticipantsService.GetByRatingId(ratingId);
                string title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.RatingTitle);
                string content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.RatingFinishedContent).Replace("{0}", rating.Title);
                List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                List<string> listUser = new List<string>();

                List<UserModel> directors = _iCore2Context.Query<UserModel>($@"select u.* from Users u
                        join Roles r on u.RoleID = r.ID and r.IsDirector = 1 and ISNULL(u.IsDeleted, 0) = 0").ToList();

                if (directors.Any())
                {
                    foreach (var director in directors)
                    {
                        currentUsers.Add(new RatingParticipantsModel
                        {
                            UserID = director.ID
                        });
                    }
                }

                foreach (var user in currentUsers)
                {
                    if (!notificationCreateJS.Any(x => x.To == user.UserID))
                    {
                        string notiID = Guid.NewGuid().ToString();
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = title,
                            Content = content,
                            Type = (int)NotificationsConstants.Type.Rating,
                            RefID = ratingId,
                            Time = DateTime.Now,
                            From = "System",
                            To = user.UserID,
                            UniqueKey = FunctionConstants.Rankings
                        };

                        notificationCreateJS.Add(objNoti);

                        NotificationCreateJS objSendNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = title,
                            Content = content,
                            Type = (int)NotificationsConstants.Type.Rating,
                            RefID = ratingId,
                            Time = DateTime.Now,
                            From = "System",
                            To = null,
                            UniqueKey = FunctionConstants.Rankings
                        };
                        // Gửi thông báo
                        _iSignalRHelperService.SendSingleNotification(user.UserID, objSendNoti);
                    }
                }

                _iNotificationService.CreateBatch(notificationCreateJS);

                // 6. Hủy job
                var data = _getRatingJobById(ratingId, (int)RatingJobsConstant.Type.ScheduleEveryDay);
                if (data != null)
                {
                    Hangfire.RecurringJob.RemoveIfExists(data.JobID);
                    _updateRatingJob(data.JobID, (int)RatingJobsConstant.Status.Finished);
                }

                return true;
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return false;
            }
        }

        [Hangfire.AutomaticRetry(Attempts = 3)]
        public void RunDailyRanking(string ratingId, DateTime toTime)
        {
            try
            {
                var rating = _iRatingsService.GetRating(ratingId);
                if (rating == null) return;

                var currentParticipants = _iRatingParticipantsService.GetByRatingId(ratingId);
                var currentExcludes = _iRatingParticipantsExcludeService.GetRatingParticipantExclude(ratingId);

                var depts = _iDepartmentService.GetListDepartments();
                var users = _iUserConcurrentlyService.GetByDepartmentsNotDelete(depts.Select(d => d.ID).ToList());

                var validUserIds = users?.Select(u => u.UserID).ToHashSet() ?? new HashSet<string>();
                var validDeptIds = depts?.Select(d => d.ID).ToHashSet() ?? new HashSet<string>();

                // 1. Cleanup Participants (users & departments đã bị xoá)
                var invalidParticipants = currentParticipants
                    .Where(p =>
                        (!string.IsNullOrEmpty(p.UserID) && !validUserIds.Contains(p.UserID)) ||
                        (!string.IsNullOrEmpty(p.DepartmentID) && !validDeptIds.Contains(p.DepartmentID))
                    ).ToList();

                foreach (var p in invalidParticipants)
                {
                    _iRatingParticipantsService.DeleteNotTransaction(p.ID);
                }

                // 2. Cleanup Excludes (users đã bị xoá)
                var invalidExcludes = currentExcludes
                    .Where(e => !validUserIds.Contains(e.ID)) // e.ID = UserID
                    .ToList();

                foreach (var ex in invalidExcludes)
                {
                    _iRatingParticipantsExcludeService.DeleteNotTransaction(ratingId, ex.ID);
                }

                // 3. Add user mới (không exclude + chưa có trong participants)
                var excludeUserIds = currentExcludes?.Select(e => e.ID).ToHashSet() ?? new HashSet<string>();

                var newUsers = users
                    .Where(u => !excludeUserIds.Contains(u.UserID) &&
                                !currentParticipants.Any(c => c.UserID == u.UserID && c.DepartmentID == u.DepartmentID))
                    .ToList();

                if (newUsers.Any())
                {
                    var toAdd = newUsers.Select(u => new RatingParticipantsModel
                    {
                        ID = Guid.NewGuid().ToString(),
                        RatingID = ratingId,
                        DepartmentID = u.DepartmentID,
                        UserID = u.UserID
                    }).ToList();

                    _iRatingParticipantsService.CreateNotTransaction(toAdd);
                }

                // 4. Snapshot & Calculate
                _iRatingsService.SnapShotRatingTaskResults(ratingId);
                _iRatingsService.CalculatePersonalResults(ratingId);
                _iRatingsService.CalculateDepartmentResults(ratingId);

                // 5. Nếu hết hạn thì finalize
                if (DateTime.Now.Date >= toTime.Date)
                {
                    _iRatingsService.UpdateFinal(ratingId);
                    if (rating.Primary) _iRatingsService.UpdateFrameStatus(ratingId, 1);

                    // notifications
                    List<RatingParticipantsModel> currentUsers = _iRatingParticipantsService.GetByRatingId(ratingId);
                    string title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.RatingTitle);
                    string content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.RatingFinishedContent).Replace("{0}", rating.Title);
                    List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                    List<string> listUser = new List<string>();

                    List<UserModel> directors = _iCore2Context.Query<UserModel>($@"select u.* from Users u
                        join Roles r on u.RoleID = r.ID and r.IsDirector = 1 and ISNULL(u.IsDeleted, 0) = 0").ToList();

                    if (directors.Any())
                    {
                        foreach (var director in directors)
                        {
                            currentUsers.Add(new RatingParticipantsModel
                            {
                                UserID = director.ID
                            });
                        }
                    }

                    foreach (var user in currentUsers)
                    {
                        if (!notificationCreateJS.Any(x => x.To == user.UserID))
                        {
                            string notiID = Guid.NewGuid().ToString();
                            NotificationCreateJS objNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = title,
                                Content = content,
                                Type = (int)NotificationsConstants.Type.Rating,
                                RefID = ratingId,
                                Time = DateTime.Now,
                                From = "System",
                                To = user.UserID,
                                UniqueKey = FunctionConstants.Rankings
                            };

                            notificationCreateJS.Add(objNoti);

                            NotificationCreateJS objSendNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = title,
                                Content = content,
                                Type = (int)NotificationsConstants.Type.Rating,
                                RefID = ratingId,
                                Time = DateTime.Now,
                                From = "System",
                                To = null,
                                UniqueKey = FunctionConstants.Rankings
                            };
                            // Gửi thông báo
                            _iSignalRHelperService.SendSingleNotification(user.UserID, objSendNoti);
                        }
                    }

                    _iNotificationService.CreateBatch(notificationCreateJS);

                    // finish job recurring
                    var data = _getRatingJobById(ratingId, (int)RatingJobsConstant.Type.ScheduleEveryDay);
                    if (data != null)
                    {
                        Hangfire.RecurringJob.RemoveIfExists(data.JobID);
                        _updateRatingJob(data.JobID, (int)RatingJobsConstant.Status.Finished);
                    }
                }
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
            }
        }

        [Hangfire.AutomaticRetry(Attempts = 3)]
        public void TurnOffRatingFrame(string ratingId)
        {
            try
            {
                bool isUpdate = _iRatingsService.UpdateFrameStatus(ratingId, 0);

                if (isUpdate)
                {
                    int turnOffFramePersonal = _iRatingsService.ChangeStatusFrameByUser(null, ratingId, null, "Personal", false);

                    if (turnOffFramePersonal > 0)
                    {
                        int turnOffFrameDept = _iRatingsService.ChangeStatusFrameByUser(null, ratingId, null, "Department", false);
                    }

                    RatingJobsModel data = _getRatingJobById(ratingId, (int)RatingJobsConstant.Type.DisableFrame);
                    if (data != null)
                    {
                        _updateRatingJob(data.JobID, (int)RatingJobsConstant.Status.Finished);
                    }
                }
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
            }
        }

        [Hangfire.AutomaticRetry(Attempts = 3)]
        public void SendRankingDeadlineWarning(string ratingId)
        {
            try
            {
                // get users participant
                RatingModel rating = _iRatingsService.GetRating(ratingId);
                List<RatingParticipantsModel> users = _iRatingParticipantsService.GetByRatingId(ratingId);

                if (rating != null && users != null) 
                {
                    string title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.RatingTitle);
                    string content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.RatingWarningContent).Replace("{0}", rating.Title);
                    List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                    List<string> listUser = new List<string>();

                    foreach (var user in users) 
                    {
                        if (!notificationCreateJS.Any(x => x.To == user.UserID))
                        {
                            string notiID = Guid.NewGuid().ToString();
                            NotificationCreateJS objNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = title,
                                Content = content,
                                Type = (int)NotificationsConstants.Type.Rating,
                                RefID = ratingId,
                                Time = DateTime.Now,
                                From = "System",
                                To = user.UserID,
                                UniqueKey = FunctionConstants.Rankings
                            };
                            notificationCreateJS.Add(objNoti);

                            NotificationCreateJS objSendNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = title,
                                Content = content,
                                Type = (int)NotificationsConstants.Type.Rating,
                                RefID = ratingId,
                                Time = DateTime.Now,
                                From = "System",
                                To = null,
                                UniqueKey = FunctionConstants.Rankings
                            };
                            // Gửi thông báo
                            _iSignalRHelperService.SendSingleNotification(user.UserID, objSendNoti);
                        }
                    }

                    _iNotificationService.CreateBatch(notificationCreateJS);

                    // finished job
                    RatingJobsModel data = _getRatingJobById(ratingId, (int)RatingJobsConstant.Type.SendRankingDeadlineWarning);
                    if (data != null)
                    {
                        _updateRatingJob(data.JobID, (int)RatingJobsConstant.Status.Finished);
                    }
                }
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
            }
        }

        public void Cancel(string ratingId, int type)
        {
            RatingJobsModel data = _getRatingJobById(ratingId, type);
            if (data != null)
            {
                Hangfire.RecurringJob.RemoveIfExists(data.JobID);
                _updateRatingJob(data.JobID, (int)RatingJobsConstant.Status.Canceled);
            }
        }

    }
}