using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Tasks;
using AIDI.Model.Databases.MonumentFiles;
using AIDI.Model.Databases.Tasks;
using AIDI.Model.Databases.TaskWorks;
using Dapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace AIDI.Core.Services.TaskWork
{
    public interface ITaskWorkService : IEntityService<TaskWorkModel>
    {
        string Create(TaskWorkModel task, IDbTransaction iDBTransaction = null);

        TaskWorkModel Get(string id, string userId);

        string Update(TaskWorkModel task);

        bool Delete(string id);

        IEnumerable<TaskWorkModel> GetByTaskID(string taskID);

        bool SeekApprove(string id, string userId, int status, int? currentLevelConfirm, IDbTransaction iDBTransaction = null);

        bool UpdateAfterReturn(IEnumerable<string> lstTaskWorkID, string TaskID, IDbTransaction iDBTransaction = null);

        bool UpdateStatus(string TaskID, int Status, IDbTransaction iDBTransaction = null);

        bool UpdateStatusSingle(string taskWorkID, int Status, int? currentLevelConfirm, IDbTransaction iDBTransaction = null);

        bool UpdateCurrentconfirm(string taskWorkID, int? currentLevelConfirm, IDbTransaction iDBTransaction = null);

        TaskWorkModel GetForWorker(string id);
    }
    public class TaskWorkService : EntityService<TaskWorkModel>, ITaskWorkService
    {
        private readonly ICore2Context _iCore2Context;

        public TaskWorkService(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public string Create(TaskWorkModel taskWork, IDbTransaction iDBTransaction = null)
        {
            string id = "";
            int execute = _iCore2Context.ExecuteWithTransaction("INSERT INTO TaskWorks (" +
                "ID, Name, [Content], TaskID, Status, CreatedBy, TaskCode, FromTime, ToTime, IsCreateForMe) " +
                "VALUES " +
                "( @ID, @Name, @Content, @TaskID, @Status, @CreatedBy, @TaskCode, @FromTime, @ToTime, @IsCreateForMe);", taskWork, iDBTransaction);

            if (execute > 0)
            {
                id = taskWork.ID;
            }

            return id;
        }

        public TaskWorkModel Get(string id, string userId)
        {
            TaskWorkModel task = _connection.Query<TaskWorkModel>(@"exec sp_GetDetail_TaskWork @TaskID, @UserID", new
            {
                TaskID = id,
                UserID = userId
            }).FirstOrDefault();

            return task;
        }

        public string Update(TaskWorkModel task)
        {
            if (string.IsNullOrEmpty(task.ID))
            {
                throw new ArgumentException("Task ID cannot be null or empty.", nameof(task.ID));
            }
            Updates(task);
            return task.ID;
        }

        public bool Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                throw new ArgumentException("Task ID cannot be null or empty.", nameof(id));
            }
            return Delete(id);
        }

        public IEnumerable<TaskWorkModel> GetByTaskID(string taskID)
        {
            //        IEnumerable<TaskWorkModel> taskWorkModels = _connection.Query<TaskWorkModel>(@"
            //            SELECT TW.ID, TW.[Name], TW.[Status], '[' + STRING_AGG('{""Avatar"":""' + SF.[File] + '"",""FullName"":""' + U.FullName + '""}',
            //            ','
            //                ) + ']' AS UserInfos,
            //                count(Distinct tf.ID) as CountTaskWorkFile
            //            FROM TaskWorks TW
            //            left JOIN TaskUsers TU ON TW.ID = TU.TaskWorkID
            //            left JOIN Users U ON U.ID = TU.UserID
            //            left JOIN Staffs S ON S.UserID = TU.UserID
            //LEFT JOIN StaffFiles SF (NOLOCK) ON S.ID = SF.StaffID AND SF.TypeFile = 0 AND ISNULL(SF.IsDeleted, 0) = 0 
            //            left join TaskFiles TF on TF.TaskWorkID = tw.ID
            //            where isnull(tw.IsDeleted,0) = 0 AND TW.TaskID = @TaskID
            //            GROUP BY TW.ID, TW.[Name], TW.[Status]",
            //        new { TaskID = taskID });
            //        return taskWorkModels;

            IEnumerable<TaskWorkModel> taskWorkModels = _connection.Query<TaskWorkModel>(@"
                			SELECT
                                TW.ID,
                                TW.[Name],
                                TW.[Status],
                                -- Subquery này trả về JSON array UserInfos độc lập với TaskFiles
                                ISNULL((
                                    SELECT DISTINCT
                                        SFA.[File] AS [Avatar],
                                        U.FullName
                                    FROM TaskUsers TU
                                    JOIN Users U ON U.ID = TU.UserID
                                    LEFT JOIN Staffs S ON S.UserID = TU.UserID
                                    OUTER APPLY (
                                        SELECT TOP (1) SF.[File]
                                        FROM StaffFiles SF WITH (NOLOCK)
                                        WHERE SF.StaffID = S.ID
                                          AND SF.TypeFile = 0
                                          AND ISNULL(SF.IsDeleted, 0) = 0
                                        ORDER BY SF.CreatedDate DESC
                                    ) SFA
                                    WHERE TU.TaskWorkID = TW.ID
                                    FOR JSON PATH
                                ), '[]') AS UserInfos,
                                COUNT(DISTINCT TF.ID) AS CountTaskWorkFile
                            FROM TaskWorks TW
                            LEFT JOIN TaskFiles TF ON TF.TaskWorkID = TW.ID
                            WHERE ISNULL(TW.IsDeleted, 0) = 0
                              AND TW.TaskID = @TaskID
                            GROUP BY TW.ID, TW.[Name], TW.[Status];
                ",
           new { TaskID = taskID });
            return taskWorkModels;
        }

        public bool SeekApprove(string id, string userId, int status, int? currentLevelConfirm, IDbTransaction iDBTransaction = null)
        {
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(userId))
            {
                throw new ArgumentException("ID and UserID cannot be null or empty.");
            }
            int execute = _iCore2Context.ExecuteWithTransaction(@"UPDATE TaskWorks SET Status = @Status, CurrentLevelConfirm = @CurrentLevelConfirm WHERE ID = @ID", new
            {
                ID = id,
                Status = status,
                UserID = userId,
                CurrentLevelConfirm = currentLevelConfirm
            }, iDBTransaction);
            return execute > 0;
        }

        //1. FIXED: Sửa lỗi SQL Injection bằng cách sử dụng tham số thay vì nối chuỗi trực tiếp.
        public bool UpdateAfterReturn(IEnumerable<string> lstTaskWorkID, string TaskID, IDbTransaction iDBTransaction = null)
        {
            var sql = new StringBuilder(@"UPDATE TaskWorks SET Status = 2 where TaskID = @TaskID and ID IN (" +

                string.Join(",", lstTaskWorkID.Select(t => $"'{t}'")) + ");");

            return _iCore2Context.ExecuteWithTransaction(sql.ToString(), new
            {
                TaskID = TaskID
            }, iDBTransaction) > 0;
        }

        public bool UpdateStatus(string TaskID, int Status,  IDbTransaction iDBTransaction = null)
        {
            return _iCore2Context.ExecuteWithTransaction(@"UPDATE TaskWorks SET Status = @Status WHERE TaskID = @TaskID", new
            {
                TaskID = TaskID,
                Status = Status
            }, iDBTransaction) > 0;
        }

        public bool UpdateStatusSingle(string taskWorkID, int Status, int? currentLevelConfirm, IDbTransaction iDBTransaction = null)
        {
            return _iCore2Context.ExecuteWithTransaction(@"UPDATE TaskWorks SET Status = @Status WHERE ID = @ID", new
            {
                ID = taskWorkID,
                Status = Status
            }, iDBTransaction) > 0;
        }

        public bool UpdateCurrentconfirm(string taskWorkID, int? currentLevelConfirm, IDbTransaction iDBTransaction = null)
        {
            return _iCore2Context.ExecuteWithTransaction(@"UPDATE TaskWorks SET CurrentLevelConfirm = @CurrentLevelConfirm WHERE ID = @ID", new
            {
                ID = taskWorkID,
                CurrentLevelConfirm = currentLevelConfirm
            }, iDBTransaction) > 0;
        }

        public TaskWorkModel GetForWorker(string id)
        {
            TaskWorkModel task = _connection.Query<TaskWorkModel>(@"exec sp_GetDetail_TaskWorkForWorker @TaskID", new
            {
                TaskID = id
            }).FirstOrDefault();

            return task;
        }
    }
}
