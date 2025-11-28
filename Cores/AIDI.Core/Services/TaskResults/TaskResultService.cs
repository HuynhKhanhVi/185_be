using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Tasks;
using AIDI.Model.Databases;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;

namespace AIDI.Core.Services.TaskResults
{
    public interface ITaskResultService
    {
        string Create(CreateTaskResult taskResult, IDbTransaction iDBTransaction = null);

        IEnumerable<TaskResult> GetByTaskId(string taskId, bool isTaskWork);

        IEnumerable<TaskResult> GetPendingByTaskId(string taskId, bool isTaskWork);

        TaskResult Get(string id);

        bool ReturnTaskResult(ConfirmTask confirmTask, IDbTransaction iDBTransaction = null);

        bool UpdateTaskResult(ConfirmTask confirmTask, IDbTransaction iDBTransaction = null);

        bool UpdateTaskWorkResult(ConfirmTaskWork confirmTask, IDbTransaction iDBTransaction = null);

        bool ReturnTaskWorkResult(ConfirmTaskWork confirmTask, IDbTransaction iDBTransaction = null);
    }
    public class TaskResultService : ITaskResultService
    {
        private readonly ICore2Context _iCore2Context;
        public TaskResultService(ICore2Context core2Context)
        {
            _iCore2Context = core2Context;
        }

        public string Create(CreateTaskResult taskResult, IDbTransaction iDBTransaction = null)
        {
            string id = string.IsNullOrEmpty(taskResult.ID) ? Guid.NewGuid().ToString() : taskResult.ID;

            int execute = _iCore2Context.ExecuteWithTransaction(@"INSERT INTO TaskResult (ID, TaskID, TaskWorkID, Content, CreatedBy, IsLate, TaskUserID) VALUES (@ID, @TaskID, @TaskWorkID, @Content, @CreatedBy, @IsLate, @TaskUserID)", new
            {
                ID = id,
                TaskID = taskResult.TaskID,
                TaskWorkID = taskResult.TaskWorkID,
                Content = taskResult.Content,
                CreatedBy = taskResult.CreatedBy,
                IsLate = taskResult.IsLate,
                TaskUserID = taskResult.TaskUserID
            }, iDBTransaction);

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }


        public IEnumerable<TaskResult> GetByTaskId(string id, bool isTaskWork)
        {
            IEnumerable<TaskResult> data = _iCore2Context.Query<TaskResult>(@"
                        SELECT TR.*, TW.[Name] as TaskWorkName, u.FullName, t.[Name] as TaskName, SF.[File] as avatar, D.[Name] as DepartmentName
                        FROM TaskResult TR
                        left join TaskWorks TW on TR.TaskWorkID = TW.ID
                        LEFT JOIN Tasks T on TR.TaskID = T.ID
                        LEFT JOIN TaskUsers TU ON  TU.ID = TR.TaskUserID
                        LEFT JOIN Departments D on D.ID = TU.DepartmentID
                        JOIN Users U ON U.ID = TR.CREATEDBY 
                        LEFT JOIN Staffs ST on U.ID = ST.UserID
						LEFT JOIN StaffFiles SF on SF.StaffID = ST.ID AND ISNULL(SF.IsDeleted, 0) = 0
                        WHERE 
                         " + (isTaskWork ? " TR.TaskWorkID" : " TR.TaskID ") + " = @ID order by TR.CreateDate desc",
                         new
                         {
                             ID = id
                         });
            return data;
        }

        public IEnumerable<TaskResult> GetPendingByTaskId(string id, bool isTaskWork)
        {
            IEnumerable<TaskResult> data = _iCore2Context.Query<TaskResult>(@"SELECT TR.*, TW.[Name] as TaskWorkName, u.FullName, t.[Name] as TaskName 
                        FROM TaskResult TR
                        left join TaskWorks TW on TR.TaskWorkID = TW.ID
                        LEFT JOIN Tasks T on TR.TaskID = T.ID
                        JOIN Users U ON U.ID = TR.CREATEDBY WHERE 
                         " + (isTaskWork ? " TR.TaskWorkID" : " TR.TaskID ") + " = @ID AND TR.[Status] = 0 order by TR.CreateDate desc",
                         new
                         {
                             ID = id
                         });
            return data;
        }

        public TaskResult Get(string id)
        {
            TaskResult taskResult = _iCore2Context.Query<TaskResult>("select * from TaskResult where ID = @ID and [Status] = 0", new { ID = id }).FirstOrDefault();
            return taskResult;
        }

        public bool ReturnTaskResult(ConfirmTask confirmTask, IDbTransaction iDBTransaction = null)
        {
            //int execute = _iCore2Context.ExecuteWithTransaction(@"UPDATE TaskResult SET Status = @Status, ConfirmBy = @UserID, ConfirmContent = @ConfirmContent, IsLate = @IsLate, ConfirmDate = @ConfirmDate  WHERE ID = @ID", new
            //{
            //    ID = confirmTask.ID,
            //    Status = confirmTask.Status,
            //    UserID = confirmTask.ConfirmBy,
            //    ConfirmContent = confirmTask.ConfirmContent,
            //    IsLate = confirmTask.IsLate,
            //    ConfirmDate = confirmTask.ConfirmDate.ToString("yyyy-MM-dd HH:mm:ss")
            //}, iDBTransaction);

            var sql = new StringBuilder(@"UPDATE TaskResult SET");

            sql.AppendLine(@" [Status] = 2,");
            sql.AppendLine(@" ConfirmBy = @ConfirmBy,");

            sql.AppendLine(@" ConfirmContent = CASE ID");
            foreach (var task in confirmTask.TaskRejects)
            {
                var reasonEscaped = task.Reason.Replace("'", "''"); // escape dấu nháy đơn
                sql.AppendLine($@" WHEN '{task.ID}' THEN N'{reasonEscaped}'");
            }
            sql.AppendLine(@" ELSE ConfirmContent END,");

            //sql.AppendLine(@" IsLate = @IsLate,");
            sql.AppendLine(@" ConfirmDate = @ConfirmDate");

            sql.AppendLine(@" WHERE TaskID = @TaskID and [Status] = 0 AND ID IN (" +
                string.Join(",", confirmTask.TaskRejects.Select(t => $"'{t.ID}'")) + ");");

            // Thực thi 1 lần duy nhất trong transaction
            int execute = _iCore2Context.ExecuteWithTransaction(sql.ToString(), new
            {
                ConfirmBy = confirmTask.ConfirmBy, // sửa tên biến khớp với @ConfirmBy
                IsLate = confirmTask.IsLate,
                ConfirmDate = confirmTask.ConfirmDate.ToString("yyyy-MM-dd HH:mm:ss"),
                TaskID = confirmTask.TaskID
            }, iDBTransaction);

            return execute > 0;
        }

        public bool ReturnTaskWorkResult(ConfirmTaskWork confirmTask, IDbTransaction iDBTransaction = null)
        {
            //int execute = _iCore2Context.ExecuteWithTransaction(@"UPDATE TaskResult SET Status = @Status, ConfirmBy = @UserID, ConfirmContent = @ConfirmContent, IsLate = @IsLate, ConfirmDate = @ConfirmDate  WHERE ID = @ID", new
            //{
            //    ID = confirmTask.ID,
            //    Status = confirmTask.Status,
            //    UserID = confirmTask.ConfirmBy,
            //    ConfirmContent = confirmTask.ConfirmContent,
            //    IsLate = confirmTask.IsLate,
            //    ConfirmDate = confirmTask.ConfirmDate.ToString("yyyy-MM-dd HH:mm:ss")
            //}, iDBTransaction);

            var sql = new StringBuilder(@"UPDATE TaskResult SET");

            sql.AppendLine(@" [Status] = 2,");
            sql.AppendLine(@" ConfirmBy = @ConfirmBy,");

            sql.AppendLine(@" ConfirmContent = CASE ID");
            foreach (var task in confirmTask.TaskRejects)
            {
                var reasonEscaped = task.Reason.Replace("'", "''"); // escape dấu nháy đơn
                sql.AppendLine($@" WHEN '{task.ID}' THEN N'{reasonEscaped}'");
            }
            sql.AppendLine(@" ELSE ConfirmContent END,");

            //sql.AppendLine(@" IsLate = @IsLate,");
            sql.AppendLine(@" ConfirmDate = @ConfirmDate");

            sql.AppendLine(@" WHERE TaskWorkID = @TaskWorkID and [Status] = 0 AND ID IN (" +
                string.Join(",", confirmTask.TaskRejects.Select(t => $"'{t.ID}'")) + ");");

            // Thực thi 1 lần duy nhất trong transaction
            int execute = _iCore2Context.ExecuteWithTransaction(sql.ToString(), new
            {
                ConfirmBy = confirmTask.ConfirmBy, // sửa tên biến khớp với @ConfirmBy
                IsLate = confirmTask.IsLate,
                ConfirmDate = confirmTask.ConfirmDate.ToString("yyyy-MM-dd HH:mm:ss"),
                TaskWorkID = confirmTask.TaskWorkID
            }, iDBTransaction);

            return execute > 0;
        }

        public bool UpdateTaskResult(ConfirmTask confirmTask, IDbTransaction iDBTransaction = null)
        {
            var isReturn = confirmTask.Status == (int)TaskResultConstants.Statuses.Return;

            var sql = new StringBuilder(@"
                UPDATE TaskResult 
                SET 
                    [Status] = ");

            sql.Append(isReturn ? @" 3, " : "@Status,");
            sql.Append(@"
                    ConfirmBy = @UserID,
                    ConfirmContent = @ConfirmContent,
                    ConfirmDate = @ConfirmDate
                WHERE TaskID = @TaskID and [Status] = 0 ");

            sql.Append(!isReturn ? @" AND [Status] != 2 " : @" ");

            if (confirmTask.TaskRejects.Any() && confirmTask.TaskRejects.Count() > 0)
            {
                sql.AppendLine(@"  AND ID NOT IN (" +
                string.Join(",", confirmTask.TaskRejects.Select(t => $"'{t.ID}'")) + ");");
            }

            int execute = _iCore2Context.ExecuteWithTransaction(sql.ToString(), new
            {
                Status = confirmTask.Status,
                UserID = confirmTask.ConfirmBy,
                ConfirmContent = confirmTask.ConfirmContent,
                ConfirmDate = confirmTask.ConfirmDate.ToString("yyyy-MM-dd HH:mm:ss"),
                TaskID = confirmTask.TaskID
            }, iDBTransaction);

            return execute > 0;
        }

        public bool UpdateTaskWorkResult(ConfirmTaskWork confirmTask, IDbTransaction iDBTransaction = null)
        {
            var isReturn = confirmTask.Status == (int)TaskResultConstants.Statuses.Return;

            var sql = new StringBuilder(@"
                UPDATE TaskResult 
                SET 
                    [Status] = ");

            sql.Append(isReturn ? @" 3, " : "@Status,");
            sql.Append(@"
                    ConfirmBy = @UserID,
                    ConfirmContent = @ConfirmContent,
                    ConfirmDate = @ConfirmDate
                WHERE TaskWorkID = @TaskWorkID and [Status] = 0 ");

            sql.Append(!isReturn ? @" AND [Status] != 2 " : @" ");

            if (confirmTask.TaskRejects.Any() && confirmTask.TaskRejects.Count() > 0)
            {
                sql.AppendLine(@"  AND ID NOT IN (" +
                string.Join(",", confirmTask.TaskRejects.Select(t => $"'{t.ID}'")) + ");");
            }

            int execute = _iCore2Context.ExecuteWithTransaction(sql.ToString(), new
            {
                Status = confirmTask.Status,
                UserID = confirmTask.ConfirmBy,
                ConfirmContent = confirmTask.ConfirmContent,
                ConfirmDate = confirmTask.ConfirmDate.ToString("yyyy-MM-dd HH:mm:ss"),
                TaskWorkID = confirmTask.TaskWorkID
            }, iDBTransaction);

            return execute > 0;
        }

    }
}
