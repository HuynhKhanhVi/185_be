using AIDI.Core.Languages;
using AIDI.Core.Services.Fields;
using AIDI.Core.Services.Notifications;
using AIDI.Core.Services.TaskUserService;
using AIDI.Core.Services.TaskWork;
using AIDI.Core.SignalR;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Notifications;
using AIDI.Model.Databases.TaskJobs;
using AIDI.Model.Databases.Tasks;
using AIDI.Model.Databases.TaskUsers;
using AIDI.Model.Databases.TaskWorks;
using Dapper;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.TaskJobs
{
    public interface ITaskJobService
    {
        // Define methods for the task job service here
        void ScheduleDeadlineWarning(string taskId, DateTime fromTime, DateTime deadline, bool isTaskWork = false);
        void DeleteSchedule(string taskId);
    }

    public class TaskJobInsertModel
    {
        public string TaskID { get; set; }
        public string JobId { get; set; }
        public DateTime Deadline { get; set; }
        public int Status { get; set; }
        public int Type { get; set; }
    }
    public class TaskJobService : ITaskJobService
    {
        private readonly ICore2Context _iCore2Context;
        private readonly ITaskService _iTaskService;
        private readonly INotificationService _iNotificationService;
        private readonly ITaskUserService _iTaskUserService;
        private readonly ITaskWorkService _iTaskWorkService;
        private readonly ISignalRHelperService _iSignalRHelperService;
        public TaskJobService(
            ICore2Context iCore2Context,
            ITaskService iTaskService,
            INotificationService iNotificationService,
            ITaskUserService iTaskUserService,
            ITaskWorkService iTaskWorkService,
            ISignalRHelperService signalRHelperService
            )
        {
            _iCore2Context = iCore2Context;
            _iTaskService = iTaskService;
            _iNotificationService = iNotificationService;
            _iTaskUserService = iTaskUserService;
            _iTaskWorkService = iTaskWorkService;
            _iSignalRHelperService = signalRHelperService;
        }

        // Hàm này gọi khi tạo hoặc cập nhật Task
        public void ScheduleDeadlineWarning(string taskId, DateTime fromTime, DateTime deadline, bool isTaskWork = false)
        {
            // 1. Xoá job cũ (nếu có)
            List<TaskJob> oldTaskJobs = _iCore2Context.Query<TaskJob>("select * from TaskJobs where TaskID = @TaskID And Status = 0", new
            {
                TaskID = taskId
            }).ToList();

            if (oldTaskJobs != null && oldTaskJobs.Count() > 0)
            {

                _iCore2Context.Execute(@"UPDATE TaskJobs SET Status = 1 WHERE JobId in 
                (select JobId from TaskJobs where TaskID = @TaskID And Status = 0)", new { TaskID = taskId });

                for (int i = 0; i < oldTaskJobs.Count(); i++)
                {
                    Hangfire.BackgroundJob.Delete(oldTaskJobs[i].JobId);
                }
            }

            // 2. Tạo job mới
            var delay = deadline - DateTime.Now;
            if (delay.TotalSeconds < 0) delay = TimeSpan.FromSeconds(1); // tránh lỗi delay âm
            string jobIdDeadline = Hangfire.BackgroundJob.Schedule(() => NotifyDeadline(taskId, 1, isTaskWork), delay);

            // Lấy cấu hình phần trăm cảnh báo từ hệ thống
            float PercentWarningDeadline = _iCore2Context.Query<float>("select PercentTaskWarningDeadline from SystemConfig").FirstOrDefault();

            // Tính thời gian cảnh báo dựa trên phần trăm
            TimeSpan total = deadline - fromTime;
            double percent = (100 - PercentWarningDeadline) / 100.0;
            var warningTime = fromTime + TimeSpan.FromTicks((long)(total.Ticks * percent));
            var delayWarning = warningTime - DateTime.Now;
            if (delayWarning.TotalSeconds < 0) delayWarning = TimeSpan.FromSeconds(1); // tránh lỗi delay âm
            string jobIdDeadlineWarning = Hangfire.BackgroundJob.Schedule(() => NotifyDeadline(taskId, 2, isTaskWork), delayWarning);

            var jobsToInsert = new List<TaskJobInsertModel>
                    {
                        new TaskJobInsertModel {
                            TaskID = taskId,
                            JobId = jobIdDeadlineWarning,
                            Deadline = warningTime,
                            Status = (int)TaskJobsContanst.Statuses.Active,
                            Type = (int)TaskJobsContanst.Type.WarningDeadline },
                        new TaskJobInsertModel {
                            TaskID = taskId,
                            JobId = jobIdDeadline,
                            Deadline = deadline,
                            Status = (int)TaskJobsContanst.Statuses.Active,
                            Type = (int)TaskJobsContanst.Type.Deadline }
                    };


            // 3. Lưu vào bảng TaskJobs
            DataTable dt = new DataTable();
            //if (oldTaskJobs != null || oldTaskJobs.Any())
            //{
            dt.Columns.Add("TaskID", typeof(string));
            dt.Columns.Add("JobId", typeof(string));
            dt.Columns.Add("Deadline", typeof(DateTime));
            dt.Columns.Add("Status", typeof(int));
            dt.Columns.Add("Type", typeof(int));

            foreach (var job in jobsToInsert)
            {
                dt.Rows.Add(
                    job.TaskID ?? (object)DBNull.Value,
                    job.JobId ?? (object)DBNull.Value,
                    job.Deadline,
                    job.Status,
                    job.Type
                );
            }
            //}


            var parameters = new DynamicParameters();
            parameters.Add("@TaskJobs", dt.AsTableValuedParameter("dbo.TaskJobType"));

            int rowsAffected = _iCore2Context.Execute("dbo.SP_InsertTaskJobs", parameters, commandType: CommandType.StoredProcedure);
        }

        public void DeleteSchedule(string taskId)
        {
            List<string> listTaskJobID = _iCore2Context.Query<string>("select JobId from TaskJobs where TaskID = @TaskID", new
            {
                TaskID = taskId
            }).ToList();

            if (listTaskJobID != null)
            {
                // Cập nhật trạng thái job đã hoàn thành

                for (int i = 0; i < listTaskJobID.Count(); i++)
                {
                    _iCore2Context.Execute("Delete TaskJobs WHERE JobId = @JobId", new { JobId = listTaskJobID[i] });
                    Hangfire.BackgroundJob.Delete(listTaskJobID[i]);
                }

            }
        }

        [Hangfire.AutomaticRetry(Attempts = 3)]
        public void NotifyDeadline(string taskId, int type, bool isTaskWork = false) // Type = 1: Deadline, type = 2: Warning Deadline
        {
            // Lấy task từ DB, gửi cảnh báo
            TaskModel task = new TaskModel();
            TaskWorkModel taskWork = new TaskWorkModel();

            if (!isTaskWork)
            {
                task = _iTaskService.GetForWorker(taskId);
            }
            else
            {
                taskWork = _iTaskWorkService.GetForWorker(taskId);
            }

            if (!isTaskWork && task == null) return;
            if (isTaskWork && taskWork == null) return;

            IEnumerable<TaskUserModel> taskUser = _iTaskUserService.GetByTaskId(isTaskWork ? taskWork.ID : task.ID, isTaskWork);


            // Thêm vào bảng thông báo
            List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
            List<string> listUser = new List<string>();

            if (type == 1)
            {
                _iCore2Context.Execute(@"update" + (isTaskWork ? " TaskWorks " : " Tasks ") + " set IsLate = 1 where ID = @TaskID", new { TaskID = isTaskWork ? taskWork.ID : task.ID });
            }

            DateTime now = DateTime.Now;

            // Tạo thông báo cho tất cả người nhận việc
            foreach (var item in taskUser)
            {
                string notiID = Guid.NewGuid().ToString();
                NotificationCreateJS objNoti = new NotificationCreateJS
                {
                    ID = notiID,
                    Title = type == 1 ? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskOutOfDeadlineTitle.Replace("{0}", isTaskWork ? "đầu việc" : "công việc")) : LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskWarningDeadlineTitle.Replace("{0}", isTaskWork ? "đầu việc" : "công việc")),
                    Content = type == 1 ?
                        LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskOutOfDeadline.Replace("{0}", isTaskWork ? $"{taskWork.Name}" : $"{task.Name}")).Replace("{1}", isTaskWork ? $"{taskWork.ToTime:HH:mm dd/MM/yyyy}" : $"{task.ToTime:HH:mm dd/MM/yyyy}") :
                        LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskWarningDeadline.Replace("{0}", isTaskWork ? $"{taskWork.Name}" : $"{task.Name}")).Replace("{1}", isTaskWork ? $"{taskWork.ToTime:HH:mm dd/MM/yyyy}" : $"{task.ToTime:HH:mm dd/MM/yyyy}"),
                    Type = (int)NotificationsConstants.Type.Task,
                    RefID = isTaskWork ? taskWork.ID : task.ID,
                    Time = now,
                    From = null,
                    To = item.UserID, // Giả sử item là user nhận thông báo, sửa thành `item.UserID` nếu cần
                    UniqueKey = FunctionConstants.Task
                };

                notificationCreateJS.Add(objNoti);

                object objSendNoti = new NotificationCreateJS
                {
                    ID = notiID,
                    Title = type == 1 ? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskOutOfDeadlineTitle).Replace("{0}", isTaskWork ? "đầu việc" : "công việc") : LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskWarningDeadlineTitle).Replace("{0}", isTaskWork ? "đầu việc" : "công việc"),
                    Content = type == 1 ?
                    LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskOutOfDeadline).Replace("{0}", isTaskWork ? $"{taskWork.Name}" : $"{task.Name}").Replace("{1}", isTaskWork ? $"{taskWork.ToTime:HH:mm dd/MM/yyyy}" : $"{task.ToTime:HH:mm dd/MM/yyyy}") :
                    LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskWarningDeadline).Replace("{0}", isTaskWork ? $"{taskWork.Name}" : $"{task.Name}").Replace("{1}", isTaskWork ? $"{taskWork.ToTime:HH:mm dd/MM/yyyy}" : $"{task.ToTime:HH:mm dd/MM/yyyy}"),
                    Type = (int)NotificationsConstants.Type.Task,
                    RefID = isTaskWork ? taskWork.ID : task.ID,
                    Time = now,
                    From = null,
                    To = null,
                    UniqueKey = FunctionConstants.Task
                };

                _iSignalRHelperService.SendSingleNotification(item.UserID, objSendNoti);
            }
            string notiCreatedByID = Guid.NewGuid().ToString();
            // Tạo thông báo cho người giao việc
            notificationCreateJS.Add(new NotificationCreateJS
            {
                ID = notiCreatedByID,
                Title = type == 1 ? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskOutOfDeadlineTitle).Replace("{0}", isTaskWork ? "đầu việc" : "công việc") : LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskWarningDeadlineTitle).Replace("{0}", isTaskWork ? "đầu việc" : "công việc"),
                Content = type == 1 ?
                    LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskOutOfDeadline).Replace("{0}", isTaskWork ? $"{taskWork.Name}" : $"{task.Name}").Replace("{1}", isTaskWork ? $"{taskWork.ToTime:HH:mm dd/MM/yyyy}" : $"{task.ToTime:HH:mm dd/MM/yyyy}") :
                    LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskWarningDeadline).Replace("{0}", isTaskWork ? $"{taskWork.Name}" : $"{task.Name}").Replace("{1}", isTaskWork ? $"{taskWork.ToTime:HH:mm dd/MM/yyyy}" : $"{task.ToTime:HH:mm dd/MM/yyyy}"),
                Type = (int)NotificationsConstants.Type.Task,
                RefID = isTaskWork ? taskWork.ID : task.ID,
                Time = now,
                From = null,
                To = isTaskWork ? taskWork.CreatedBy : task.CreatedBy, // gửi riêng cho người tạo task
                UniqueKey = FunctionConstants.Task
            });

            // Obj cho việc gửi thông báo
            object objSendOutSideNoti = new NotificationCreateJS
            {
                ID = notiCreatedByID,
                Title = type == 1 ? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskOutOfDeadlineTitle).Replace("{0}", isTaskWork ? "đầu việc" : "công việc") : LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskWarningDeadlineTitle).Replace("{0}", isTaskWork ? "đầu việc" : "công việc"),
                Content = type == 1 ?
                    LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskOutOfDeadline).Replace("{0}", isTaskWork ? $"{taskWork.Name}" : $"{task.Name}").Replace("{1}", isTaskWork ? $"{taskWork.ToTime:HH:mm dd/MM/yyyy}" : $"{task.ToTime:HH:mm dd/MM/yyyy}") :
                    LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskWarningDeadline).Replace("{0}", isTaskWork ? $"{taskWork.Name}" : $"{task.Name}").Replace("{1}", isTaskWork ? $"{taskWork.ToTime:HH:mm dd/MM/yyyy}" : $"{task.ToTime:HH:mm dd/MM/yyyy}"),
                Type = (int)NotificationsConstants.Type.Task,
                RefID = isTaskWork ? taskWork.ID : task.ID,
                Time = now,
                From = null,
                To = null,
                UniqueKey = FunctionConstants.Task
            };

            _iNotificationService.CreateBatch(notificationCreateJS);

            // Gửi thông báo
            _iSignalRHelperService.SendSingleNotification(isTaskWork ? taskWork.CreatedBy : task.CreatedBy, objSendOutSideNoti);

            // Cập nhật trạng thái job (hoặc lưu log tuỳ ý)

            string taskJobID = _iCore2Context.Query<string>("select JobId from TaskJobs where TaskID = @TaskID And Status = 0", new
            {
                TaskID = isTaskWork ? taskWork.ID : task.ID
            }).FirstOrDefault();

            if (taskJobID != null)
            {
                // Cập nhật trạng thái job đã hoàn thành
                _iCore2Context.Execute("UPDATE TaskJobs SET Status = 2 WHERE JobId = @JobId", new { JobId = taskJobID });
            }
        }
    }
}
