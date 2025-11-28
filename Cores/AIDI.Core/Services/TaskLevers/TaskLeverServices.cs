using AIDI.Dapper.Interfaces;
using AIDI.JS.Tasks;
using AIDI.Model.Databases;
using AIDI.Model.Databases.TaskLevel;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.TaskLevers
{
    public interface ITaskLevelServices
    {
        // Define methods for task lever services here
        string Create(TaskLevelModel taskLeverModel, IDbTransaction iDBTransaction = null);
        bool CreateBatch(List<TaskLevelModel> taskUserModels, IDbTransaction iDBTransaction = null);
        TaskLevelModel GetCurrentLevel(string taskID, string departmentID = null);
    }
    public class TaskLevelServices : ITaskLevelServices
    {
        private readonly ICore2Context _iCore2Context;
        public TaskLevelServices(ICore2Context core2Context)
        {
            _iCore2Context = core2Context;
        }

        public string Create(TaskLevelModel taskLevelModel, IDbTransaction iDBTransaction = null)
        {
            string id = string.IsNullOrEmpty(taskLevelModel.ID) ? Guid.NewGuid().ToString() : taskLevelModel.ID;

            int execute = _iCore2Context.ExecuteWithTransaction(@"
                INSERT INTO TaskLevel (ID, TaskID, TaskWorkID, Level, CreatedBy, CreatorLevel)
                VALUES (@ID, @TaskID, @TaskWorkID, @Level, @CreatedBy, @CreatorLevel);

            ", new
            {
                ID = id,
                TaskID = taskLevelModel.TaskID,
                TaskWorkID = taskLevelModel.TaskWorkID,
                Level = taskLevelModel.Level,
                CreatedBy = taskLevelModel.CreatedBy,
                CreatorLevel = taskLevelModel.CreatorLevel
            }, iDBTransaction);

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public bool CreateBatch(List<TaskLevelModel> taskUserModels, IDbTransaction iDBTransaction = null)
        {
            if (taskUserModels == null || !taskUserModels.Any())
                return false;

            // Tạo DataTable tương ứng với TaskUserType trong SQL Server
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));  // Chuyển thành string để khớp với varchar(50)
            dt.Columns.Add("TaskID", typeof(string));
            dt.Columns.Add("TaskWorkID", typeof(string));
            dt.Columns.Add("Level", typeof(string));
            dt.Columns.Add("CreatedBy", typeof(string));
            dt.Columns.Add("CreatorLevel", typeof(int));
            dt.Columns.Add("DepartmentID", typeof(string)); // Thêm cột DepartmentID nếu cần thiết

            // Duyệt danh sách để thêm dữ liệu vào DataTable
            foreach (var model in taskUserModels)
            {
                dt.Rows.Add(
                    Guid.NewGuid().ToString(),  // ID là string (varchar(50))
                    string.IsNullOrEmpty(model.TaskID) ? (object)DBNull.Value : model.TaskID,
                    string.IsNullOrEmpty(model.TaskWorkID) ? (object)DBNull.Value : model.TaskWorkID,
                    model.Level,
                    model.CreatedBy,
                    model.CreatorLevel,
                    model.DepartmentID ?? (object)DBNull.Value
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@TaskLevelTypes", dt.AsTableValuedParameter("dbo.TaskLevelType"));

            try
            {
                int rowsAffected = _iCore2Context.ExecuteWithTransaction(
                    "SP_InsertTaskLevels", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Batch insert ERROR: " + ex.Message);
                // Nên log kỹ hơn: exception, stack trace, trạng thái transaction...
                throw;
            }

        }

        public TaskLevelModel GetCurrentLevel(string taskID, string departmentID = null)
        {

            TaskLevelModel result = _iCore2Context.Query<TaskLevelModel>(@"
                select top 1 *  from TaskLevel 
                where  TaskID = @TaskID  " + (!string.IsNullOrEmpty(departmentID) ? @"and DepartmentID = @DepartmentID " : "") +
                @"ORDER BY [Level] DESC, ID DESC
                
            ", new { TaskID = taskID, DepartmentID = departmentID }).FirstOrDefault();

            return result;
        }
    }
}
