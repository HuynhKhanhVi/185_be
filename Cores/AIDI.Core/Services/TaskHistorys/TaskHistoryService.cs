using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.TaskHistories;
using Dapper;

namespace AIDI.Core.Services.TaskHistoryService
{
    public interface ITaskHistoryService : IEntityService<TaskHistoryModel>
    {
        TaskHistoryModel GetById(string id);

        string Create(TaskHistoryModel taskUserModel, IDbTransaction iDBTransaction = null);

        bool Delete(string id, string taskId);

        bool DeleteByTaskId(string taskId);

        IEnumerable<TaskHistoryModel> GetByTaskId(string taskId, bool isTaskWork = false);

        bool SeenHistoty(string historyID, string seenBy);
    }
    public class TaskHistoryService : EntityService<TaskHistoryModel>, ITaskHistoryService
    {
        private readonly ICore2Context _iCore2Context;

        public TaskHistoryService(ICore2Context iCore2Context) { _iCore2Context = iCore2Context; }

        public TaskHistoryService(IDbConnection db) : base(db) { }

        public TaskHistoryModel GetById(string id)
        {
            TaskHistoryModel taskUser = _connection.Query<TaskHistoryModel>("SELECT * FROM TaskHistories WHERE ID = @ID AND ISNULL(IsDeleted,0) = 0", new
            {
                ID = id
            }).FirstOrDefault();

            return taskUser;
        }

        public string Create(TaskHistoryModel taskHistoryModel, IDbTransaction iDBTransaction = null)
        {
            string id = string.IsNullOrEmpty(taskHistoryModel.ID) ? Guid.NewGuid().ToString() : taskHistoryModel.ID;

            int execute = _iCore2Context.ExecuteWithTransaction(@"INSERT INTO TaskHistories (ID, [Content], [Status], UserID, FullName, TaskID, TaskName, RoleID, RoleName,TaskWorkID, TaskWorkName, StatusDetail, Type) " +
                                                                "VALUES (@ID, @Content, @Status, @UserID, @FullName, @TaskID, @TaskName, @RoleID, @RoleName, @TaskWorkID, @TaskWorkName, @StatusDetail, @Type)", new
                                                                {
                                                                    ID = id,
                                                                    Content = taskHistoryModel.Content,
                                                                    Status = taskHistoryModel.Status,
                                                                    UserID = taskHistoryModel.UserID,
                                                                    FullName = taskHistoryModel.FullName,
                                                                    TaskID = taskHistoryModel.TaskID,
                                                                    TaskName = taskHistoryModel.TaskName,
                                                                    RoleID = taskHistoryModel.RoleID,
                                                                    TaskWorkID = taskHistoryModel.TaskWorkID,
                                                                    TaskWorkName = taskHistoryModel.TaskWorkName,
                                                                    RoleName = taskHistoryModel.RoleName,
                                                                    StatusDetail = taskHistoryModel.StatusDetail,
                                                                    Type = taskHistoryModel.Type
                                                                }, iDBTransaction);

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public bool Delete(string id, string taskId)
        {
            int execute = _connection.Execute("UPDATE TaskHistories SET IsDeleted = 1 WHERE ID = @ID AND TaskID = @TaskId", new
            {
                ID = id,
                TaskId = taskId
            });

            return execute > 0 ? true : false;
        }

        public bool DeleteByTaskId(string taskId)
        {
            int execute = _connection.Execute("UPDATE TaskHistories SET IsDeleted = 1 TaskID = @TaskId", new
            {
                TaskId = taskId
            });

            return execute > 0 ? true : false;
        }

        public IEnumerable<TaskHistoryModel> GetByTaskId(string taskId, bool isTaskWork = false)
        {
            IEnumerable<TaskHistoryModel> taskUser = _connection.Query<TaskHistoryModel>($"SELECT * FROM TaskHistories WHERE " + (isTaskWork ? " TaskWorkID" : " TaskID ") + " = @TaskId AND ISNULL(IsDeleted,0) = 0 ORDER BY CreatedDate DESC", new
            {
                TaskId = taskId
            });

            return taskUser;
        }

        public bool SeenHistoty(string historyID, string seenBy)
        {
            int result = _iCore2Context.Execute(@" Update TaskHistories set SeenBy = @SeenBy where ID = @ID", new
            {
                ID = historyID,
                SeenBy = seenBy
            });

            return result > 0;
        }
    }
}
