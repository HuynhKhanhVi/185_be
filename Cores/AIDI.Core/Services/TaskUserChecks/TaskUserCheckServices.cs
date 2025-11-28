using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Tasks;
using AIDI.Model.Databases.TaskUserChecks;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.TaskUserChecks
{
    public interface ITaskUserCheckServices
    {
        bool CreateBatch(List<UserCheckTaskJS> taskUserModels, string taskId, IDbTransaction iDBTransaction = null);
        bool CheckExists(string taskId, string userId);
        bool UpdateStatus(string taskID, string userID, int status, IDbTransaction iDBTransaction = null);
        bool AssignedReview(string taskID, string userID, IDbTransaction iDBTransaction = null);
        string GetIDUserCheckByTaskID(string taskID);
        TaskUserCheckModel GetByTaskID(string taskID);
    }
    public class TaskUserCheckServices : ITaskUserCheckServices
    {
        private readonly ICore2Context _iCore2Context;
        public TaskUserCheckServices(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public bool CreateBatch(List<UserCheckTaskJS> taskUserModels, string taskId, IDbTransaction iDBTransaction = null)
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
            dt.Columns.Add("Status", typeof(int));
            dt.Columns.Add("IsDeleted", typeof(bool));
            dt.Columns.Add("CheckedDate", typeof(DateTime));
            dt.Columns.Add("IsForDepartment", typeof(bool));

            // Duyệt danh sách để thêm dữ liệu vào DataTable
            foreach (var model in taskUserModels)
            {
                dt.Rows.Add(
                    Guid.NewGuid().ToString(),  // ID là string (varchar(50))
                    string.IsNullOrEmpty(model.DepartmentID) ? (object)DBNull.Value : model.DepartmentID,
                    string.IsNullOrEmpty(model.UserID) ? (object)DBNull.Value : model.UserID,
                    taskId ?? (object)DBNull.Value,
                    DateTime.Now,
                    0,
                    false,
                    DBNull.Value,  // CheckedDate có thể là null nếu chưa kiểm tra
                    model.IsForDepartment
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@TaskUserChecks", dt.AsTableValuedParameter("dbo.TaskUserCheckType"));

            try
            {
                int rowsAffected = _iCore2Context.ExecuteWithTransaction(
                    "SP_InsertTaskUserChecks", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Batch insert ERROR: " + ex.Message);
                // Nên log kỹ hơn: exception, stack trace, trạng thái transaction...
                throw;
            }

        }

        public bool CheckExists(string taskId, string userId)
        {
            return _iCore2Context.Query<int>(
                "SELECT COUNT(1) FROM TaskUserChecks WHERE TaskID = @TaskID AND UserID = @UserID AND IsDeleted = 0",
                new { TaskID = taskId, UserID = userId }).FirstOrDefault() > 0;

        }

        public bool UpdateStatus(string taskID, string userID, int status, IDbTransaction iDBTransaction = null)
        {
            return _iCore2Context.ExecuteWithTransaction(
                @"UPDATE TaskUserChecks SET Status = @Status, CheckedDate = @CheckedDate WHERE TaskID = @TaskID AND UserID = @UserID AND IsDeleted = 0",
                new
                {
                    Status = status,
                    CheckedDate = DateTime.Now,
                    TaskID = taskID,
                    UserID = userID
                },
                iDBTransaction) > 0;
        }

        public bool AssignedReview(string taskID, string userID, IDbTransaction iDBTransaction = null)
        {
            return _iCore2Context.ExecuteWithTransaction(
                               @"update TaskUserChecks set UserID = @UserID where TaskID = @TaskID ",
                                              new
                                              {

                                                  TaskID = taskID,
                                                  UserID = userID
                                              },
                                                             iDBTransaction) > 0;
        }

        public string GetIDUserCheckByTaskID(string taskID)
        {
            return _iCore2Context.Query<string>(@"
                select UserID from TaskUserChecks where TaskID = @TaskID
        ", new { TaskID = taskID }).FirstOrDefault();
        }

        public TaskUserCheckModel GetByTaskID(string taskID)
        {
            return _iCore2Context.Query<TaskUserCheckModel>(@"
                select * from TaskUserChecks where TaskID = @taskID", new { taskID }).FirstOrDefault();
        }
    }
}
