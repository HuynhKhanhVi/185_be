using AIDI.Dapper.Interfaces;
using AIDI.JS.Tasks;
using System;
using System.Data;
using AIDI.Model.Databases;
using AIDI.Model.Databases.TaskExtend;
using System.Linq;
using System.Collections.Generic;

namespace AIDI.Core.Services.TaskExtend
{
    public interface ITaskExtendService
    {
        string Create(CreateTaskExtendJS task, IDbTransaction iDBTransaction = null);
        bool ConfirmExtend(ConfirmTaskExtentJS confirmTaskExtent, IDbTransaction iDBTransaction = null);
        TaskExtendModel Get(string id);

        TaskExtendModel GetExtendNotConfirm(string taskID, bool isTaskWork);

        IEnumerable<TaskExtendModel> GetList(string taskID, bool isTaskWork);

        bool checkExist(string taskID, bool isTaskWork);

    }
    public class TaskExtendService : ITaskExtendService
    {
        private readonly ICore2Context _iCore2Context;

        public TaskExtendService(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public IEnumerable<TaskExtendModel> GetList(string taskID, bool isTaskWork)
        {
            IEnumerable<TaskExtendModel> data = _iCore2Context.Query<TaskExtendModel>(@"
                select * from TaskExtend where " + (isTaskWork ? @" TaskWorkID " : @" TaskID ") + " = @TaskID and IsResult = 0", new { TaskID = taskID });

            return data;
        }

        public string Create(CreateTaskExtendJS task, IDbTransaction iDBTransaction = null)
        {
            string id = string.IsNullOrEmpty(task.ID) ? Guid.NewGuid().ToString() : task.ID;

            int execute = _iCore2Context.ExecuteWithTransaction(@"INSERT INTO TaskExtend 
                    (ID, TaskID, TaskWorkID, [Content], TimeExtend, UserExtend)
                    VALUES (@ID, @TaskID, @TaskWorkID, @Content, @TimeExtend, @UserExtend)",
            new
            {
                ID = task.ID,
                TaskID = task.TaskID,
                TaskWorkID = task.TaskWorkID,
                Content = task.Content,
                TimeExtend = task.TimeExtend,
                UserExtend = task.UserExtend
            }, iDBTransaction);

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public bool ConfirmExtend(ConfirmTaskExtentJS confirmTaskExtent, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction(@"UPDATE TaskExtend 
                    SET IsResult = @IsResult, ContentConfirm = @ContentConfirm, TimeExtendConfirm = @TimeConfirm, UserConfirm = @UserConfirm 
                    WHERE TaskID = @TaskID and TimeExtendConfirm is null", new
            {
                IsResult = confirmTaskExtent.IsResult,
                ContentConfirm = confirmTaskExtent.ContentConfirm,
                TimeConfirm = confirmTaskExtent.TimeConfirm,
                UserConfirm = confirmTaskExtent.UserConfirm,
                TaskID = confirmTaskExtent.TaskID
            }, iDBTransaction);
            return execute > 0;
        }

        public TaskExtendModel Get(string id)
        {
            TaskExtendModel taskExtend = _iCore2Context.Query<TaskExtendModel>("SELECT * FROM TaskExtend WHERE ID = @ID", new { ID = id }).FirstOrDefault();
            return taskExtend;
        }

        public bool checkExist(string taskID, bool isTaskWork) {
            return _iCore2Context.Query<int>(@"select count(1) from TaskExtend where TimeExtendConfirm is null and " + (isTaskWork ? @" TaskWorkID " : @"TaskID ") +  "= @TaskID", new { TaskID  = taskID}).FirstOrDefault() > 0;
        }

        public TaskExtendModel GetExtendNotConfirm(string taskID, bool isTaskWork) { 
            return _iCore2Context.Query<TaskExtendModel>(@"
                select * from TaskExtend where "+(  isTaskWork ? @" TaskWorkID " : @" TaskID ") + " = @TaskID and TimeExtendConfirm is null", new { TaskID = taskID }).FirstOrDefault();
        }
    }
}
