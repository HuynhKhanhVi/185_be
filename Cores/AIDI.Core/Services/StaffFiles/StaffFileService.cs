using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.StaffFiles;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.StaffFiles
{
    public interface IStaffFileService
    {
        bool Create(StaffFileModel staffFile, IDbTransaction iDBTransaction = null);
        bool CreateBatch(List<StaffFileModel> staffFiles, IDbTransaction iDBTransaction = null);
        bool DeleteBatch(string staffID, List<int> staffFileIds, IDbTransaction iDBTransaction = null);
    }
    public class StaffFileService : IStaffFileService
    {
        private readonly ICore2Context _iCore2Context;
        public StaffFileService(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }
        public bool Create(StaffFileModel staffFile, IDbTransaction iDBTransaction = null)
        {
            string id = Guid.NewGuid().ToString();

            int execute = _iCore2Context.ExecuteWithTransaction(@" INSERT INTO StaffFiles (ID, [File], [FileName], StaffID, CreatedDate, CreatedBy, Size, Extension, IsDeleted, [Type], TypeFile) VALUES (@ID, @File, @FileName, @StaffID, GETDATE(), @CreatedBy, @Size, @Extension, 0, @Type, @TypeFile) ",
                new
                {
                    ID = id,
                    File = staffFile.File,
                    FileName = staffFile.FileName,
                    StaffID = staffFile.StaffID,
                    CreatedBy = staffFile.CreatedBy,
                    Size = staffFile.Size,
                    Extension = staffFile.Extension,
                    Type = staffFile.Type,
                    TypeFile = staffFile.TypeFile
                },
                iDBTransaction);
            return execute > 0;
        }

        public bool CreateBatch(List<StaffFileModel> staffFiles, IDbTransaction iDBTransaction = null)
        {
            if (staffFiles == null || !staffFiles.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("File", typeof(string));
            dt.Columns.Add("FileName", typeof(string));
            dt.Columns.Add("StaffID", typeof(string));
            dt.Columns.Add("CreatedDate", typeof(DateTime));
            dt.Columns.Add("Size", typeof(decimal));
            dt.Columns.Add("Extension", typeof(string));
            dt.Columns.Add("IsDeleted", typeof(bool));
            dt.Columns.Add("CreatedBy", typeof(string));
            dt.Columns.Add("Type", typeof(int));
            dt.Columns.Add("TypeFile", typeof(int));

            foreach (var file in staffFiles)
            {
                dt.Rows.Add(
                    Guid.NewGuid().ToString(),
                    file.File ?? (object)DBNull.Value,
                    file.FileName ?? (object)DBNull.Value,
                    file.StaffID ?? (object)DBNull.Value,
                    file.CreatedDate ?? DateTime.Now,
                    file.Size ?? (object)DBNull.Value,
                    file.Extension ?? (object)DBNull.Value,
                    false,
                    file.CreatedBy ?? (object)DBNull.Value,
                    file.Type,
                    file.TypeFile
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@StaffFiles", dt.AsTableValuedParameter("dbo.StaffFileType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction("dbo.SP_InsertStaffFiles", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }

        public bool DeleteBatch(string staffID, List<int> staffFileIds, IDbTransaction iDBTransaction = null)
        {
            if (staffFileIds == null || !staffFileIds.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("StaffID", typeof(string));
            dt.Columns.Add("TypeFile", typeof(int));

            foreach (var type in staffFileIds)
            {
                dt.Rows.Add(staffID, type);
            }

            var parameters = new DynamicParameters();
            parameters.Add("@StaffFileIDs", dt.AsTableValuedParameter("dbo.StaffFileIDType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction("dbo.SP_DeleteStaffFiles", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }
    }
}
