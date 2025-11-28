using System;
using System.Collections.Generic;
using System.Data;
using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.TaskChats;
using Dapper;

namespace AIDI.Core.Services.TaskUserService
{
    public interface ITaskChatService : IEntityService<TaskChatModel>
    {
        string Create(TaskChatModel taskUserModel);

        bool Delete(string id, string taskId);

        bool DeleteByTaskId(string taskId);

        IEnumerable<TaskChatModel> GetByTaskId(string taskId);

        bool SeenChat(string chatID, string seenBy);
    }
    public class TaskChatService : EntityService<TaskChatModel>, ITaskChatService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public TaskChatService() { }

        public TaskChatService(IDbConnection db) : base(db) { }

        public TaskChatService(ICacheService iCacheService, ICore2Context iCore2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
        }

        public string Create(TaskChatModel taskChatModel)
        {
            string id = string.IsNullOrEmpty(taskChatModel.ID) ? Guid.NewGuid().ToString() : taskChatModel.ID;

            int execute = _connection.Execute(@"INSERT INTO TaskChats (ID, FromUserID, ToUserID, [Content], TaskID, ReplyToID) VALUES (@ID, @FromUserID, @ToUserID,@Content, @TaskID, @ReplyToID)", new
            {
                ID = id,
                FromUserID = taskChatModel.FromUserID,
                ToUserID = taskChatModel.ToUserID,
                Content = taskChatModel.Content,
                TaskID = taskChatModel.TaskID,
                ReplyToID = taskChatModel.ReplyToID
            });

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public bool Delete(string id, string taskId)
        {
            int execute = _connection.Execute("UPDATE TaskChats SET IsDeleted = 1 WHERE ID = @ID AND TaskID = @TaskId", new
            {
                ID = id,
                TaskId = taskId
            });

            return execute > 0 ? true : false;
        }

        public bool DeleteByTaskId(string taskId)
        {
            int execute = _connection.Execute("UPDATE TaskChats SET IsDeleted = 1 WHERE TaskID = @TaskId", new
            {
                TaskId = taskId
            });

            return execute > 0 ? true : false;
        }

        public IEnumerable<TaskChatModel> GetByTaskId(string taskId)
        {
            IEnumerable<TaskChatModel> taskUser = _connection.Query<TaskChatModel>(
                @"SELECT TC.*, U.FullName, R.Name As RoleName, SF.[File] As Avatar FROM TaskChats TC 
                         left JOIN Users U ON U.ID = TC.FromUserID
                         left JOIN Staffs S on S.UserID = U.ID 
						 left JOIN StaffFiles SF (NOLOCK) ON S.ID = SF.StaffID AND SF.TypeFile = 0 AND ISNULL(SF.IsDeleted, 0) = 0 
                         left JOIN TaskUsers TU ON TU.TaskID = TC.TaskID AND TU.UserID = TC.FromUserID
                         left join UserConcurrentlies UC on UC.UserID = U.ID AND UC.DepartmentID = TU.DepartmentID
                         left join Roles R On R.id = UC.RoleID
                        WHERE TC.TaskID = @TaskId 
                        AND ISNULL(TC.IsDeleted,0) = 0
                        ORDER BY TC.CreatedDate ASC",
                new
                {
                    TaskId = taskId
                });

            return taskUser;
        }

        public bool SeenChat(string chatID, string seenBy)
        {
            int result = _iCore2Context.Execute(@" Update TaskChats set SeenBy = @SeenBy where ID = @ID", new
            {
                ID = chatID,
                SeenBy = seenBy
            });

            return result > 0;
        }
    }
}
