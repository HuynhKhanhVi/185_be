using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Databases.TaskDocumentConfirms;
using AIDI.Model.Databases.TaskLevel;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.TaskDocumentConfirms
{
    public interface ITaskDocumentConfirmServices
    {
        IEnumerable<TaskDocumentConfirmModel> GetListByTaskDocumentID(string taskDocumentID);
        string Create(TaskDocumentConfirmModel taskConfirmModel, IDbTransaction iDBTransaction = null);
        bool CreateBatch(List<TaskDocumentConfirmModel> taskConfirmModel, IDbTransaction iDBTransaction = null);
        TaskDocumentConfirmModel GetByCreator(string taskID, string userID);
    }
    public class TaskDocumentConfirmServices : ITaskDocumentConfirmServices
    {
        private readonly ICore2Context _iCore2Context;
        public TaskDocumentConfirmServices(ICore2Context core2Context)
        {
            _iCore2Context = core2Context;
        }

        public string Create(TaskDocumentConfirmModel taskConfirmModel, IDbTransaction iDBTransaction = null)

        {
            string id = string.IsNullOrEmpty(taskConfirmModel.ID) ? Guid.NewGuid().ToString() : taskConfirmModel.ID;

            int execute = _iCore2Context.ExecuteWithTransaction(@"
                INSERT INTO TaskDocumentConfirm (
                                ID,
                                TaskID,
                                TaskWorkID,
                                TaskDocumentID,
                                ConfirmContent,
                                ConfirmDate,
                                ConfirmBy,
                                Status
                            )
                            VALUES (
                                @ID,
                                @TaskID,
                                @TaskWorkID,
                                @TaskDocumentID,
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
                TaskDocumentID = taskConfirmModel.TaskDocumentID,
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

        public bool CreateBatch(List<TaskDocumentConfirmModel> taskConfirmModel, IDbTransaction iDBTransaction = null)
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
                    string.IsNullOrEmpty(model.TaskDocumentID) ? (object)DBNull.Value : model.TaskDocumentID,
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

        public IEnumerable<TaskDocumentConfirmModel> GetListByTaskDocumentID(string taskDocumentID)
        {
            return _iCore2Context.Query<TaskDocumentConfirmModel>(@"
                select TDC.*, A.FullName as ConfirmName, SF.[File] as avatar, dbo.fn_GetTopRoleNameByUserID(A.ID) as RoleName
                from TaskDocumentConfirm TDC
                join Users A on TDC.ConfirmBy = A.ID
                left join Staffs ST on ST.UserID = A.ID
                left join StaffFiles SF on SF.StaffID = ST.ID AND ISNULL(SF.IsDeleted, 0) = 0 and SF.TypeFile = 0
                where TDC.TaskDocumentID = @TaskDocumentID
                order by TDC.ConfirmDate desc
            ", new { TaskDocumentID = taskDocumentID });
        }

        public TaskDocumentConfirmModel GetByCreator(string taskID, string userID)
        {
            return _iCore2Context.Query<TaskDocumentConfirmModel>(@"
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