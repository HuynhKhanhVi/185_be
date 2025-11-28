using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.JS.Tasks;
using AIDI.Model.Databases.TaskFiles;
using Dapper;

namespace AIDI.Core.Services.TaskFiles
{
    public interface ITaskFileService : IEntityService<TaskFileModel>
    {
        IEnumerable<TaskFileModel> GetByTaskId(string taskId, bool isTaskWork = false);

        void DeleteByTask(string taskId);

        bool Deletes(List<string> ids);

        bool CreateBatch(List<TaskFileModel> taskFileModels, IDbTransaction iDBTransaction = null, string taskResultID = null);

        bool DeleteBatch(List<string> taskFileIds, IDbTransaction iDBTransaction = null);
    }
    public class TaskFileService : EntityService<TaskFileModel>, ITaskFileService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public TaskFileService() { }

        public TaskFileService(IDbConnection db) : base(db) { }

        public TaskFileService(ICacheService iCacheService, ICore2Context iCore2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
        }

        public void DeleteByTask(string taskId)
        {
            _connection.Execute("UPDATE TaskFiles SET IsDeleted = 1 WHERE taskId = @taskId", new
            {
                taskId = taskId
            });
        }

        public bool Deletes(List<string> ids)
        {
            int execute = _connection.Execute($"UPDATE TaskFiles SET IsDeleted = 1 WHERE ID IN ({string.Join(", ", ids.Select(p => "'" + p + "'"))})", new
            {

            });

            return execute == ids.Count ? true : false;
        }

        public IEnumerable<TaskFileModel> GetByTaskId(string taskId, bool isTaskWork = false)
        {
            IEnumerable<TaskFileModel> taskFiles = _connection.Query<TaskFileModel>($@"
                    SELECT TF.*, TW.[Name] as TaskWorkName, u.FullName, t.[Name] as TaskName FROM TaskFiles TF
                    left join TaskWorks TW on TF.TaskWorkID = TW.ID
                    LEFT JOIN Tasks T on TF.TaskID = T.ID
                    JOIN Users U ON U.ID = TF.CREATEDBY  WHERE " + (isTaskWork ? " TF.TaskWorkID " : " TF.TaskID ") + " = @taskId AND ISNULL(TF.IsDeleted, 0) = 0", new
            {
                taskId = taskId
            });

            return taskFiles;
        }

        public bool CreateBatch(List<TaskFileModel> taskFileModels, IDbTransaction iDBTransaction = null, string taskResultID = null)
        {
            if (taskFileModels == null || !taskFileModels.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("File", typeof(string));
            dt.Columns.Add("FileName", typeof(string));
            dt.Columns.Add("TaskID", typeof(string));
            dt.Columns.Add("TaskWorkID", typeof(string));
            dt.Columns.Add("CreatedDate", typeof(DateTime));
            dt.Columns.Add("Size", typeof(decimal));
            dt.Columns.Add("Extension", typeof(string));
            dt.Columns.Add("IsDeleted", typeof(bool));
            dt.Columns.Add("IsResult", typeof(bool));
            dt.Columns.Add("CreatedBy", typeof(string));
            dt.Columns.Add("TaskResultID", typeof(string));
            dt.Columns.Add("Type", typeof(int));
            dt.Columns.Add("IsShare", typeof(bool));

            foreach (var file in taskFileModels)
            {
                dt.Rows.Add(
                    Guid.NewGuid().ToString(),
                    file.File ?? (object)DBNull.Value,
                    file.FileName ?? (object)DBNull.Value,
                    file.TaskID ?? (object)DBNull.Value,
                    file.TaskWorkID ?? (object)DBNull.Value,
                    file.CreatedDate ?? DateTime.Now,
                    file.Size ?? (object)DBNull.Value,
                    file.Extension ?? (object)DBNull.Value,
                    false,
                    file.IsResult ?? false,
                    file.CreatedBy ?? (object)DBNull.Value,
                    taskResultID ?? (object)DBNull.Value,
                    file.Type,
                    file.IsShare
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@TaskFiles", dt.AsTableValuedParameter("dbo.TaskFileType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction("dbo.SP_InsertTaskFiles", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }

        public bool DeleteBatch(List<string> taskFileIds, IDbTransaction iDBTransaction = null)
        {
            if (taskFileIds == null || !taskFileIds.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));

            foreach (var id in taskFileIds)
            {
                dt.Rows.Add(id);
            }

            var parameters = new DynamicParameters();
            parameters.Add("@TaskFileIDs", dt.AsTableValuedParameter("dbo.TaskFileIDType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction("dbo.SP_DeleteTaskFiles", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }
    }
}
