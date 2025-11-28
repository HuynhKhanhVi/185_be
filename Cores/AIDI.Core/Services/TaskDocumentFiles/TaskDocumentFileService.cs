using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.TaskDocumentFile;
using AIDI.Model.Databases.TaskFiles;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.TaskDocumentFiles
{
    public interface ITaskDocumentFileService
    {
        bool CreateBatch(List<TaskDocumentFileModel> taskFileModels, IDbTransaction iDBTransaction = null, string taskResultID = null);

        bool SaveDocumentSigned(List<TaskDocumentFileModel> taskFileModels, IDbTransaction iDBTransaction = null, string taskResultID = null);

        IEnumerable<TaskDocumentFileModel> Getlist(string id, string taskID);
    }
    public class TaskDocumentFileService: ITaskDocumentFileService
    {
        private readonly ICore2Context _iCore2Context;
        public TaskDocumentFileService(ICore2Context iCore2Context) {
            _iCore2Context = iCore2Context;
        }
        public bool CreateBatch(List<TaskDocumentFileModel> taskFileModels, IDbTransaction iDBTransaction = null, string taskResultID = null)
        {
            if (taskFileModels == null || !taskFileModels.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("File", typeof(string));
            dt.Columns.Add("FileName", typeof(string));
            dt.Columns.Add("TaskID", typeof(string));
            dt.Columns.Add("TaskDocumentID", typeof(string));
            dt.Columns.Add("CreatedDate", typeof(DateTime));
            dt.Columns.Add("Size", typeof(decimal));
            dt.Columns.Add("Extension", typeof(string));
            dt.Columns.Add("IsDeleted", typeof(bool));
            dt.Columns.Add("Type", typeof(int));
            dt.Columns.Add("TypeFile", typeof(int));
            dt.Columns.Add("CreatedBy", typeof(string));
            dt.Columns.Add("isSinged", typeof(bool));

            foreach (var file in taskFileModels)
            {
                dt.Rows.Add(
                    Guid.NewGuid().ToString(),
                    file.File ?? (object)DBNull.Value,
                    file.FileName ?? (object)DBNull.Value,
                    file.TaskID ?? (object)DBNull.Value,
                    file.TaskDocumentID ?? (object)DBNull.Value,
                    file.CreatedDate ?? DateTime.Now,
                    file.Size ?? (object)DBNull.Value,
                    file.Extension ?? (object)DBNull.Value,
                    false,
                    file.Type,
                    file.TypeFile,
                    file.CreatedBy ?? (object)DBNull.Value,
                    false
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@TaskDocumentFiles", dt.AsTableValuedParameter("dbo.TaskDocumentFileType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction("dbo.SP_InsertTaskDocumentFiles", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }

        public bool SaveDocumentSigned(List<TaskDocumentFileModel> taskFileModels, IDbTransaction iDBTransaction = null, string taskResultID = null)
        {
            if (taskFileModels == null || !taskFileModels.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("File", typeof(string));
            dt.Columns.Add("FileName", typeof(string));
            dt.Columns.Add("TaskID", typeof(string));
            dt.Columns.Add("TaskDocumentID", typeof(string));
            dt.Columns.Add("CreatedDate", typeof(DateTime));
            dt.Columns.Add("Size", typeof(decimal));
            dt.Columns.Add("Extension", typeof(string));
            dt.Columns.Add("IsDeleted", typeof(bool));
            dt.Columns.Add("Type", typeof(int));
            dt.Columns.Add("TypeFile", typeof(int));
            dt.Columns.Add("CreatedBy", typeof(string));
            dt.Columns.Add("isSinged", typeof(bool));


            foreach (var file in taskFileModels)
            {
                dt.Rows.Add(
                    Guid.NewGuid().ToString(),
                    file.File ?? (object)DBNull.Value,
                    file.FileName ?? (object)DBNull.Value,
                    file.TaskID ?? (object)DBNull.Value,
                    file.TaskDocumentID ?? (object)DBNull.Value,
                    file.CreatedDate ?? DateTime.Now,
                    file.Size ?? (object)DBNull.Value,
                    file.Extension ?? (object)DBNull.Value,
                    false,
                    file.Type,
                    file.TypeFile,
                    file.CreatedBy ?? (object)DBNull.Value,
                    true
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@TaskDocumentFiles", dt.AsTableValuedParameter("dbo.TaskDocumentFileType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction("dbo.SP_InsertTaskDocumentFiles", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }

        public IEnumerable<TaskDocumentFileModel> Getlist(string id, string taskID)
        {
            IEnumerable<TaskDocumentFileModel> data = new List<TaskDocumentFileModel>();

            data = _iCore2Context.Query<TaskDocumentFileModel>(@"
                select * from TaskDocumentFiles 
                where TaskDocumentID = @ID 
                and isnull(IsDeleted, 0) = 0 
                and TaskID = @TaskID", new { ID = id, TaskID = taskID });

            return data;
        }
    }
}
