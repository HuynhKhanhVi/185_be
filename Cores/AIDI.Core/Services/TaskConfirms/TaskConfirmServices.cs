using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Databases.TaskConfirms;
using AIDI.Model.Databases.TaskLevel;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.TaskConfirms
{
    public interface ITaskConfirmServices
    {
        IEnumerable<TaskConfirmModel> GetListByTaskResultID(string taskResultID);
        string Create(TaskConfirmModel taskConfirmModel, IDbTransaction iDBTransaction = null);
        bool CreateBatch(List<TaskConfirmModel> taskConfirmModel, IDbTransaction iDBTransaction = null);
        TaskConfirmModel GetByCreator(string taskID, string userID);
    }
    public class TaskConfirmServices : ITaskConfirmServices
    {
        private readonly ICore2Context _iCore2Context;
        public TaskConfirmServices(ICore2Context core2Context)
        {
            _iCore2Context = core2Context;
        }

        public string Create(TaskConfirmModel taskConfirmModel, IDbTransaction iDBTransaction = null)

        {
            string id = string.IsNullOrEmpty(taskConfirmModel.ID) ? Guid.NewGuid().ToString() : taskConfirmModel.ID;

            int execute = _iCore2Context.ExecuteWithTransaction(@"
                INSERT INTO TaskConfirm (
                                ID,
                                TaskID,
                                TaskWorkID,
                                TaskResultID,
                                ConfirmContent,
                                ConfirmDate,
                                ConfirmBy,
                                Status
                            )
                            VALUES (
                                @ID,
                                @TaskID,
                                @TaskWorkID,
                                @TaskResultID,
                                @ConfirmContent,
                                @ConfirmDate,
                                @ConfirmBy,
                                @Status
                            );
            ", new
            {
                ID = id,
                TaskID = taskConfirmModel.TaskID,
                TaskWorkID = taskConfirmModel.TaskWorkID,
                TaskResultID = taskConfirmModel.TaskResultID,
                ConfirmContent = taskConfirmModel.ConfirmContent,
                ConfirmDate = taskConfirmModel.ConfirmDate,
                ConfirmBy = taskConfirmModel.ConfirmBy,
                Status = taskConfirmModel.Status
            }, iDBTransaction);

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public bool CreateBatch(List<TaskConfirmModel> taskConfirmModel, IDbTransaction iDBTransaction = null)
        {
            if (taskConfirmModel == null || !taskConfirmModel.Any())
                return false;

            // Tạo DataTable tương ứng với TaskUserType trong SQL Server
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));  // Chuyển thành string để khớp với varchar(50)
            dt.Columns.Add("TaskID", typeof(string));
            dt.Columns.Add("TaskWorkID", typeof(string));
            dt.Columns.Add("TaskResultID", typeof(string));
            dt.Columns.Add("ConfirmContent", typeof(string));
            dt.Columns.Add("ConfirmDate", typeof(DateTime));
            dt.Columns.Add("ConfirmBy", typeof(string));
            dt.Columns.Add("Status", typeof(int));

            // Duyệt danh sách để thêm dữ liệu vào DataTable
            foreach (var model in taskConfirmModel)
            {
                dt.Rows.Add(
                    Guid.NewGuid().ToString(),  // ID là string (varchar(50))
                    string.IsNullOrEmpty(model.TaskID) ? (object)DBNull.Value : model.TaskID,
                    string.IsNullOrEmpty(model.TaskWorkID) ? (object)DBNull.Value : model.TaskWorkID,
                    string.IsNullOrEmpty(model.TaskResultID) ? (object)DBNull.Value : model.TaskResultID,
                    string.IsNullOrEmpty(model.ConfirmContent) ? (object)DBNull.Value : model.ConfirmContent,
                    model.ConfirmDate,
                    string.IsNullOrEmpty(model.ConfirmBy) ? (object)DBNull.Value : model.ConfirmBy,
                    model.Status
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@TaskConfirmTypes", dt.AsTableValuedParameter("dbo.TaskConfirmType"));

            try
            {
                int rowsAffected = _iCore2Context.ExecuteWithTransaction(
                    "SP_InsertTaskConfirms", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Batch insert ERROR: " + ex.Message);
                // Nên log kỹ hơn: exception, stack trace, trạng thái transaction...
                throw;
            }

        }

        public TaskLevelModel GetCurrentLevel(string taskID)
        {
            TaskLevelModel result = _iCore2Context.Query<TaskLevelModel>(@"
                select MAX([Level]) , *  from TaskLevel 
                where  TaskID = @TaskID
                group by ID, TaskID, TaskWorkID, CreatedBy, CreatorLevel, [Level] 
                
            ", new { TaskID = taskID }).FirstOrDefault();

            return result;
        }

        public IEnumerable<TaskConfirmModel> GetListByTaskResultID(string taskResultID) { 
            return _iCore2Context.Query<TaskConfirmModel>(@"
                select TC.*, A.FullName as ConfirmName, SF.[File] as avatar, dbo.fn_GetTopRoleNameByUserID(A.ID) as RoleName
                from TaskConfirm TC
                left join Users A on TC.ConfirmBy = A.ID and ISNULL(a.IsDeleted,0) = 0
                left join Staffs ST on ST.UserID = A.ID
                left join StaffFiles SF on SF.StaffID = ST.ID AND ISNULL(SF.IsDeleted, 0) = 0 and SF.TypeFile = 0
                where TC.TaskResultID = @TaskResultID
                order by TC.ConfirmDate desc
            ", new { TaskResultID = taskResultID }); }

        public TaskConfirmModel GetByCreator(string taskID, string userID)
        {
            return _iCore2Context.Query<TaskConfirmModel>(@"
                select * from TaskConfirm where 
                TaskID = @TaskID
                and ConfirmBy = @UserID
                order by ConfirmDate desc
                ", new
            {
                TaskID = taskID,
                UserID = userID
            }).FirstOrDefault();
        }
    }
}
