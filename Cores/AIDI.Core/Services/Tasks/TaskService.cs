using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Databases.Tasks;
using Dapper;

namespace AIDI.Core.Services.Fields
{


    public interface ITaskService : IEntityService<TaskModel>
    {
        string Create(TaskModel task, IDbTransaction iDBTransaction = null);

        TaskModel Get(string id, string userId);

        string Update(TaskModel task, IDbTransaction iDBTransaction = null);

        bool Delete(string id, IDbTransaction iDBTransaction = null);

        bool Abort(string id, IDbTransaction iDBTransaction = null);

        bool Revoke(string id, IDbTransaction iDBTransaction = null);

        TaskServiceResult GetList(TaskLoad taskLoad, string userId);

        bool UpdateTaskStatus(string id, int status, IDbTransaction iDBTransaction = null);

        bool AcceptTask(string id, IDbTransaction iDBTransaction = null);

        bool UpdateAfterConfirmExtend(string TaskId, DateTime? TimeExtend, bool isTaskWork = false, IDbTransaction iDBTransaction = null);

        bool Assign(string TaskDocumentID, IDbTransaction iDBTransaction = null);

        bool UpdateTaskDocument(string TaskID, string TaskDocumentID, IDbTransaction iDBTransaction = null);


        TaskModel GetForWorker(string id);
    }


    public class TaskService : EntityService<TaskModel>, ITaskService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public TaskService(IDbConnection db) : base(db) { }

        public TaskService(ICacheService iCacheService, ICore2Context iCore2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
            _iCore2Context = iCore2Context;
        }

        public bool Abort(string id, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction("UPDATE Tasks SET [Status] = @Status WHERE ID = @ID", new
            {
                Status = (int)TaskConstants.Statuses.Cancelled,
                ID = id
            }, iDBTransaction);

            return execute > 0 ? true : false;
        }

        public bool Revoke(string id, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction("UPDATE Tasks SET [Status] = @Status WHERE ID = @ID", new
            {
                Status = (int)TaskConstants.Statuses.Revoke,
                ID = id
            }, iDBTransaction);

            return execute > 0;
        }

        public string Create(TaskModel task, IDbTransaction iDBTransaction = null)
        {
            string id = string.IsNullOrEmpty(task.ID) ? Guid.NewGuid().ToString() : task.ID;

            int execute = _iCore2Context.ExecuteWithTransaction("INSERT INTO Tasks (ID, [Name], FromTime, ToTime, [Content], [Status], CreatedDate, CreatedBy, ParentID, TaskCode) VALUES (@ID, @Name, @FromTime, @ToTime, @Content, @Status, @CreatedDate, @CreatedBy, @ParentID, @TaskCode)", new
            {
                ID = task.ID,
                Name = task.Name,
                FromTime = task.FromTime,
                ToTime = task.ToTime,
                Content = task.Content,
                Status = task.Status,
                CreatedDate = task.CreatedDate,
                CreatedBy = task.CreatedBy,
                ParentID = task.ParentID,
                TaskCode = task.TaskCode
            }, iDBTransaction);

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public string Update(TaskModel task, IDbTransaction iDBTransaction = null)
        {
            string id = string.IsNullOrEmpty(task.ID) ? Guid.NewGuid().ToString() : task.ID;

            int execute = _iCore2Context.ExecuteWithTransaction("UPDATE Tasks SET [Name] = @Name, FromTime = @FromTime, ToTime = @ToTime, [Content] = @Content WHERE ID = @ID", new
            {
                ID = task.ID,
                Name = task.Name,
                FromTime = task.FromTime,
                ToTime = task.ToTime,
                Content = task.Content,
            }, iDBTransaction);

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public bool Delete(string id, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction("UPDATE Tasks SET IsDeleted = 1 WHERE ID = @ID", new
            {
                ID = id
            }, iDBTransaction);

            return execute > 0;
        }

        public TaskModel Get(string id, string userId)
        {
            TaskModel task = _connection.Query<TaskModel>(@"exec sp_GetDetail_Task @TaskID, @UserID", new
            {
                TaskID = id,
                UserID = userId
            }).FirstOrDefault();

            return task;
        }

        public TaskServiceResult GetList(TaskLoad taskLoad, string userId)
        {

            string query = @"EXEC SP_GetListTask @FromTime, @ToTime, @Status, @Page, @PageSize, @OrderBy, @UserID, @ViewType, @AssignerIDs, @RecipientIDs, @DepartmentIDs, @IsChart, @SearchKey; EXEC SP_GetCountTask @FromTime, @ToTime,@UserID, @ViewType, @AssignerIDs, @RecipientIDs, @DepartmentIDs, @SearchKey";

            //string query = $"EXEC SP_GetListTask '{string.Format("{0:yyyy-MM-dd}", taskLoad.FromTime)}'," +
            //    $" '{string.Format("{0:yyyy-MM-dd}", taskLoad.ToTime)}', " +
            //    $" {taskLoad.Status}," +
            //    $" {taskLoad.Page}," +
            //    $" {taskLoad.PageSize}," +
            //    $" null;" +
            //    $" EXEC SP_GetCountTask @FromDate, @ToDate";
            string assignerJson = (taskLoad.AssignerIDs != null && taskLoad.AssignerIDs.Count > 0) ? System.Text.Json.JsonSerializer.Serialize(taskLoad.AssignerIDs) : null;
            string recipientJson = (taskLoad.RecipientIDs != null && taskLoad.RecipientIDs.Count > 0) ? System.Text.Json.JsonSerializer.Serialize(taskLoad.RecipientIDs) : null;
            string departmentJson = (taskLoad.DepartmentIDs != null && taskLoad.DepartmentIDs.Count > 0) ? System.Text.Json.JsonSerializer.Serialize(taskLoad.DepartmentIDs) : null;

            var multi = _connection.QueryMultiple(query, new
            {
                FromTime = string.Format("{0:yyyy-MM-dd}", taskLoad.FromTime),
                ToTime = string.Format("{0:yyyy-MM-dd}", taskLoad.ToTime),
                Status = taskLoad.Status,
                Page = taskLoad.Page,
                PageSize = taskLoad.PageSize,
                OrderBy = taskLoad.OrderBy,
                UserID = userId,
                ViewType = taskLoad.ViewType,
                AssignerIDs = assignerJson,
                RecipientIDs = recipientJson,
                DepartmentIDs = departmentJson,
                IsChart = taskLoad.IsChart,
                SearchKey = taskLoad.SearchKey,
            });

            var result = new TaskServiceResult
            {
                Tasks = multi.Read<TaskModel>(),
                CountByStatus = multi.Read<CountTaskByStatus>()
            };

            return result;

        }

        public bool UpdateTaskStatus(string id, int status, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction("UPDATE Tasks SET Status = @Status WHERE ID = @ID", new
            {
                ID = id,
                Status = status
            }, iDBTransaction);
            return execute > 0;
        }

        public bool AcceptTask(string id, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction(@"UPDATE Tasks SET Status = @Status WHERE ID = @TaskID", new
            {
                Status = (int)TaskConstants.Statuses.InProgress,
                TaskID = id
            }, iDBTransaction);
            return execute > 0;
        }

        public bool UpdateAfterConfirmExtend(string TaskId, DateTime? TimeExtend, bool isTaskWork = false, IDbTransaction iDBTransaction = null)
        {
            int excute = _iCore2Context.ExecuteWithTransaction(@"declare @isLated bit = 0

                    select @isLated = 
                    (
                    case when @TimeExtend < GETDATE()
                    then 1
                    else 0
                    end
                    )
                    from " + (isTaskWork ? @" TaskWorks " : @" Tasks ") + @"
                    where ID = @TaskID

                    update " + (isTaskWork ? @" TaskWorks " : @" Tasks ") + @" set IsLate = @isLated, ToTime = @TimeExtend where ID = @TaskID", new
            {
                TimeExtend = TimeExtend,
                TaskID = TaskId
            }, iDBTransaction);

            return excute > 0;
        }

        public bool Assign(string TaskID, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction(@"update Tasks set [Status] = 1 where ID = @TaskID", new
            {
                TaskID = TaskID
            }, iDBTransaction);

            return execute > 0;
        }

        public TaskModel GetForWorker(string id)
        {
            TaskModel task = _connection.Query<TaskModel>(@"exec sp_GetDetail_Task_ForWorker @TaskID", new
            {
                TaskID = id,
            }).FirstOrDefault();

            return task;
        }

        public bool UpdateTaskDocument(string TaskID, string TaskDocumentID, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction(@"update TaskDocuments set TaskID = @TaskID where ID = @TaskDocumentID", new
            {
                TaskID = TaskID,
                TaskDocumentID = TaskDocumentID
            }, iDBTransaction);

            return execute > 0;
        }

    }
}
