using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Tasks;
using AIDI.Model.Databases.TaskUsers;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace AIDI.Core.Services.TaskUserService
{
    public interface ITaskUserService : IEntityService<TaskUserModel>
    {


        string Create(TaskUserModel taskUserModel);

        bool Delete(string id, string taskId);

        bool DeleteByTaskId(string taskId);

        IEnumerable<TaskUserModel> GetByTaskId(string taskId, bool isTaskWork = false);

        bool CreateBatch(List<UserTaskJS> taskUserModels, string taskId, string taskWorkID = null, IDbTransaction iDBTransaction = null, bool? isTaskWorkForDepartment = null);

        bool DeleteBatch(List<string> taskUserIds, IDbTransaction iDBTransaction = null);

        TaskUserModel GetByTaskId_UserID(string taskId, string userId, string taskWork = null);

        TaskUserModel GetTaskUserFromDepartment(string taskId, string departmentId);

        bool SeekApproval(string Id, IDbTransaction iDBTransaction = null);

        bool CheckHasAcceptTask(string Id, string userId);

        bool AcceptTask(string id, string userId, IDbTransaction iDBTransaction = null, int checkLead = 0, string departmentID = null);

        bool AcceptTask_IsPOAD(string id, string departmentId, IDbTransaction iDBTransaction = null);

        IEnumerable<string> GetUserIDByTaskID(string taskID);

        bool UpdateAfterReturn(string taskID, IEnumerable<string> userIDs, IDbTransaction iDBTransaction = null);

        bool UpdateTaskUserFromDepartment(string departmentID, string taskID, IDbTransaction iDBTransaction = null);
    }
    public class TaskUserService : EntityService<TaskUserModel>, ITaskUserService
    {
        private readonly ICore2Context _iCore2Context;

        public TaskUserService(IDbConnection db) : base(db) { }

        public TaskUserService(ICore2Context iCore2Context) { _iCore2Context = iCore2Context; }

        public string Create(TaskUserModel taskUserModel)
        {
            string id = string.IsNullOrEmpty(taskUserModel.ID) ? Guid.NewGuid().ToString() : taskUserModel.ID;

            int execute = _connection.Execute("INSERT INTO TaskUsers (ID,DepartmentID, UserID, TaskID, TaskWorkID, [Status], [Type]) VALUES (@ID, @DepartmentID, @UserID, @TaskID, @TaskWorkID, @Status, @Type)", new
            {
                ID = id,
                DepartmentID = taskUserModel.DepartmentID,
                UserID = taskUserModel.UserID,
                TaskID = taskUserModel.TaskID,
                TaskWorkID = taskUserModel.TaskWorkID,
                Status = taskUserModel.Status,
                Type = taskUserModel.Type
            });

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public bool Delete(string id, string taskId)
        {
            int execute = _connection.Execute("UPDATE TaskUsers SET IsDeleted = 1 WHERE ID = @ID AND TaskID = @TaskId", new
            {
                ID = id,
                TaskId = taskId
            });

            return execute > 0 ? true : false;
        }

        public bool DeleteByTaskId(string taskId)
        {
            int execute = _connection.Execute("UPDATE TaskUsers SET IsDeleted = 1 WHERE TaskID = @TaskId", new
            {
                TaskId = taskId
            });

            return execute > 0 ? true : false;
        }

        public IEnumerable<TaskUserModel> GetByTaskId(string taskId, bool isTaskWork = false)
        {
            string query = @$"SELECT TU.*, D.Name as DepartmentName, U.FullName as UserName , R.[Name] as RoleName,  SF.[File] As Avatar
                            FROM TaskUsers TU
                            left join Departments D On D.ID = TU.DepartmentID 
                            left join Users U On U.ID = TU.UserID 
                            left join Staffs S on S.UserID = U.ID
							LEFT JOIN StaffFiles SF (NOLOCK) ON S.ID = SF.StaffID AND SF.TypeFile = 0 AND ISNULL(SF.IsDeleted, 0) = 0
                            left join UserConcurrentlies UC on UC.UserID = TU.UserID AND UC.DepartmentID = tu.DepartmentID 
                            left join Roles R On R.id = UC.RoleID
                            WHERE ISNULL(TU.IsDeleted,0) = 0 AND " + (isTaskWork ? "TU.TaskWorkID" : "TU.TaskID") + " = @TaskId ";

            IEnumerable<TaskUserModel> taskUser = _connection.Query<TaskUserModel>(query, new
            {
                TaskId = taskId
            });

            return taskUser;
        }

        public bool CreateBatch(List<UserTaskJS> taskUserModels, string taskId, string taskWorkID = null, IDbTransaction iDBTransaction = null, bool? isTaskWorkForDepartment = null)
        {
            if (taskUserModels == null || !taskUserModels.Any())
                return false;

            // Tạo DataTable tương ứng với TaskUserType trong SQL Server
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));  // Chuyển thành string để khớp với varchar(50)
            dt.Columns.Add("DepartmentID", typeof(string));
            dt.Columns.Add("UserID", typeof(string));
            dt.Columns.Add("TaskID", typeof(string));
            dt.Columns.Add("CreatedDate", typeof(DateTime));
            dt.Columns.Add("TaskWorkID", typeof(string));
            dt.Columns.Add("Status", typeof(int));
            dt.Columns.Add("Type", typeof(bool));
            dt.Columns.Add("IsDeleted", typeof(bool));
            dt.Columns.Add("FromDepartment", typeof(bool));

            // Duyệt danh sách để thêm dữ liệu vào DataTable
            foreach (var model in taskUserModels)
            {
                dt.Rows.Add(
                    Guid.NewGuid().ToString(),  // ID là string (varchar(50))
                    string.IsNullOrEmpty(model.DepartmentID) ? (object)DBNull.Value : model.DepartmentID,
                    string.IsNullOrEmpty(model.UserID) ? (object)DBNull.Value : model.UserID,
                    taskId ?? (object)DBNull.Value,
                    DateTime.Now,
                    taskWorkID ?? (object)DBNull.Value,
                    !string.IsNullOrEmpty(taskWorkID) ? (int)TaskUserConstants.Status.Received : (int)TaskUserConstants.Status.NotReceived,
                    model.Type != null ? model.Type : (object)DBNull.Value,
                    false,
                    isTaskWorkForDepartment

                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@TaskUsers", dt.AsTableValuedParameter("dbo.TaskUserType"));
            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 4000);

            try
            {
                // Log transaction state
                Console.WriteLine("Batch insert started: " + DateTime.Now);
                int rowsAffected = _iCore2Context.ExecuteWithTransaction(
                    "SP_InsertTaskUsers", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
                Console.WriteLine($"Batch insert finished: {rowsAffected} rows");
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Batch insert ERROR: " + ex.Message);
                // Nên log kỹ hơn: exception, stack trace, trạng thái transaction...
                throw;
            }

        }

        public bool DeleteBatch(List<string> taskUserIds, IDbTransaction iDBTransaction = null)
        {
            if (taskUserIds == null || !taskUserIds.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));

            foreach (var id in taskUserIds)
            {
                dt.Rows.Add(id);
            }

            var parameters = new DynamicParameters();
            parameters.Add("@TaskUserIDs", dt.AsTableValuedParameter("dbo.TaskFileIDType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction("dbo.SP_DeleteTaskUsers", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }

        // 1. FIX
        public TaskUserModel GetByTaskId_UserID(string taskId, string userId, string taskWork = null)
        {
            TaskUserModel taskUserModel = new TaskUserModel();
            taskUserModel = _iCore2Context.Query<TaskUserModel>(@"select * from TaskUsers
                            where TaskID = @TaskID and UserID = @UserID " + (!string.IsNullOrEmpty(taskWork) ? @" AND TaskWorkID= '" + taskWork + "' " : " AND TaskWorkID is null "), new
            {
                TaskID = taskId,
                UserID = userId
            }).FirstOrDefault();
            return taskUserModel;
        }

        public TaskUserModel GetTaskUserFromDepartment(string taskId, string departmentId)
        {
            TaskUserModel taskUserModel = _iCore2Context.Query<TaskUserModel>(@"
            select * from TaskUsers 
                where DepartmentID = @DepartmentID and TaskID = @TaskID
                        and [Type] = 0 and isnull(IsDeleted,0) = 0 ", new
            {
                TaskID = taskId,
                DepartmentID = departmentId
            }).FirstOrDefault();
            return taskUserModel;
        }

        public bool SeekApproval(string Id, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction("Update TaskUsers set Status = 2 where ID = @ID", new
            {
                ID = Id
            }, iDBTransaction);

            return execute > 0 ? true : false;
        }

        public bool CheckHasAcceptTask(string Id, string userId)
        {
            int checkLead = _iCore2Context.Query<int>(
                @"SELECT 1  
		            FROM UserConcurrentlies UC   
		            JOIN Roles R ON R.ID = UC.RoleID  
			            WHERE R.CanAssignTask = 1 
			            AND UC.UserID = @UserID 
			            AND DepartmentID IN 
				            (
					            SELECT DepartmentID FROM TaskUsers
					            WHERE [Type] = 0 
						            AND TaskID = @TaskID 
						            AND UserID IS NULL
				            )
			            ", new
                {
                    TaskID = Id,
                    UserID = userId
                }
        ).FirstOrDefault();

            if (checkLead > 0)
            {
                return false;
            }

            int count = _iCore2Context.Execute(@"select 1 from TaskUsers where TaskID = @ID and UserID = @UserID and Status = 1 ", new
            {
                ID = Id,
                UserID = userId
            });
            return count > 0;
        }

        public bool AcceptTask(string id, string userId, IDbTransaction iDBTransaction = null, int checkLead = 0, string departmentID = null)
        {
            //checkLead = 1 Phó giám đốc
            //checkLead = 2 Trưởng phòng
            //checkLead = 3 Nhân viên


            //if (checkLead == 1)
            //{
            //    execute = _iCore2Context.ExecuteWithTransaction(@" update TaskUsers set Status = @Status where TaskID = @TaskID and Status = 0 and DepartmentID = @DepartmentID ", new
            //    {
            //        TaskID = id,
            //        Status = (int)TaskUserConstants.Status.Received,
            //        UserID = userId,
            //        DepartmentID = departmentID
            //    }, iDBTransaction);
            //}
            //else if (checkLead == 2)
            //{
            //    execute = _iCore2Context.ExecuteWithTransaction(@" update TaskUsers set Status = @Status where TaskID = @TaskID and Status = 0 and DepartmentID = @DepartmentID ", new
            //    {
            //        TaskID = id,
            //        Status = (int)TaskUserConstants.Status.Received,
            //        UserID = userId,
            //        DepartmentID = departmentID
            //    }, iDBTransaction);
            //}
            //else
            //{
            //    execute = _iCore2Context.ExecuteWithTransaction(@"UPDATE TaskUsers SET Status = @Status WHERE TaskID = @TaskID AND UserID =@UserID", new
            //    {
            //        Status = (int)TaskUserConstants.Status.Received,
            //        TaskID = id,
            //        UserID = userId
            //    }, iDBTransaction);
            //}

            int execute = _iCore2Context.ExecuteWithTransaction(
                @" UPDATE TaskUsers
                    SET 
                        IsHeadDepartmentReceived = CASE 
                            WHEN @checkLead = 2 THEN 1  -- Trưởng phòng
                            ELSE IsHeadDepartmentReceived 
                        END,
                        IsViceDirectReceived = CASE 
                            WHEN @checkLead = 1 THEN 1  -- Phó giám đốc
                            ELSE IsViceDirectReceived 
                        END,
                        Status = CASE 
                            WHEN @checkLead = 3 THEN 1   -- Nhân viên
                            WHEN 
                                (@checkLead = 1 AND IsHeadDepartmentReceived = 1)  -- Nếu là phó giám đốc và trưởng phòng đã nhận thì Status = 1
                                OR
                                (@checkLead = 2 AND IsViceDirectReceived = 1)      -- Nếu là trưởng phòng và phó giám đốc đã nhận thì Status = 1
                            THEN 1 
                            ELSE Status 
                        END
                    WHERE TaskID = @TaskID 
                            AND DepartmentID = @DepartmentID 
                            AND (@checkLead != 3 
                                OR
                                (@checkLead = 3 AND UserID = @UserID) )
                            ",
                new
                {
                    TaskID = id,
                    Status = (int)TaskUserConstants.Status.Received,
                    UserID = userId,
                    DepartmentID = departmentID,
                    checkLead = checkLead
                }, iDBTransaction);


            return execute > 0;
        }

        public bool AcceptTask_IsPOAD(string id, string departmentId, IDbTransaction iDBTransaction = null)
        {
            return _iCore2Context.ExecuteWithTransaction(@"update TaskUsers set [Status] = 1 where TaskID = @ID AND DepartmentID = @DepartmentID",
                new { ID = id, DepartmentID = departmentId }, iDBTransaction) > 0;
        }

        public IEnumerable<string> GetUserIDByTaskID(string taskID)
        {
            IEnumerable<string> listUserID = _iCore2Context.Query<string>(@"SELECT UserID FROM TaskUsers WHERE TaskID = @TaskID AND ISNULL(IsDeleted,0) = 0", new
            {
                TaskID = taskID
            });
            return listUserID;
        }

        public bool UpdateAfterReturn(string taskID, IEnumerable<string> userIDs, IDbTransaction iDBTransaction = null)
        {
            //var sql = new StringBuilder(@"
            //    UPDATE TaskUsers 
            //    SET 
            //        [Status] = 1 where TaskID = @TaskID ");

            //sql.AppendLine(@" AND UserID IN (" +
            //    string.Join(",", userIDs.Select(t => $"'{t}'")) + ");");

            var sql = new StringBuilder(@"
                UPDATE TaskUsers 
                SET 
                    [Status] = 1 where  ");

            sql.AppendLine(@" ID IN (" +
                string.Join(",", userIDs.Select(t => $"'{t}'")) + ");");

            int execute = _iCore2Context.ExecuteWithTransaction(sql.ToString(), new
            {
                TaskID = taskID
            }, iDBTransaction);

            return execute > 0;
        }


        //public bool UpdateTaskworkStatus(string taskWorkID, IEnumerable<string> userIDs, IDbTransaction iDBTransaction = null)
        //{
        //    //var sql = new StringBuilder(@"
        //    //    UPDATE TaskUsers 
        //    //    SET 
        //    //        [Status] = 1 where TaskWorkID = @TaskWorkID ");

        //    //sql.AppendLine(@" AND UserID IN (" +
        //    //    string.Join(",", userIDs.Select(t => $"'{t}'")) + ");");

        //    var sql = new StringBuilder(@"
        //        UPDATE TaskUsers 
        //        SET 
        //            [Status] = 1 where  ");

        //    sql.AppendLine(@" ID IN (" +
        //        string.Join(",", userIDs.Select(t => $"'{t}'")) + ");");

        //    int execute = _iCore2Context.ExecuteWithTransaction(sql.ToString(), new
        //    {
        //        TaskWorkID = taskWorkID
        //    }, iDBTransaction);

        //    //int execute = _iCore2Context.ExecuteWithTransaction(@" update TaskUsers set [Status] = @Status where TaskWorkID = @TaskWorkID and UserID = @UserID ", 
        //    //    new {
        //    //        TaskWorkID = taskWorkID,
        //    //        UserID = userID,
        //    //        Status = status
        //    //    }, iDBTransaction);

        //    return execute > 0;
        //}

        public bool UpdateTaskUserFromDepartment(string departmentID, string taskID, IDbTransaction iDBTransaction = null)
        {
            return _iCore2Context.ExecuteWithTransaction(@"update TaskUsers set Status = 2 where DepartmentID = @DepartmentID and UserID is null and Type = 0 and TaskID = @TaskID ", new { DepartmentID = departmentID, TaskID = taskID }, iDBTransaction) > 0;
        }
    }
}
