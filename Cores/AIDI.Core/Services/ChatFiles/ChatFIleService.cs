using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.ChatFiles;
using AIDI.Model.Databases.TaskFiles;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.ChatFiles
{
    public interface IChatFileService
    {
        bool CreateBatch(List<ChatFileModel> chatFileModels, IDbTransaction iDBTransaction = null);
    }
    public class ChatFileService : IChatFileService
    {
        private readonly ICore2Context _iCore2Context;
        public ChatFileService(ICore2Context iCore2Context) { _iCore2Context = iCore2Context; }

        public bool CreateBatch(List<ChatFileModel> chatFileModels, IDbTransaction iDBTransaction = null)
        {
            if (chatFileModels == null || !chatFileModels.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("File", typeof(string));
            dt.Columns.Add("FileName", typeof(string));
            dt.Columns.Add("MessageID", typeof(string));
            dt.Columns.Add("ChatID", typeof(string));
            dt.Columns.Add("CreatedDate", typeof(DateTime));
            dt.Columns.Add("Size", typeof(decimal));
            dt.Columns.Add("Extension", typeof(string));
            dt.Columns.Add("CreatedBy", typeof(string));

            foreach (var file in chatFileModels)
            {
                dt.Rows.Add(
                    file.File ?? (object)DBNull.Value,
                    file.FileName ?? (object)DBNull.Value,
                    file.MessageID ?? (object)DBNull.Value,
                    file.ChatID ?? (object)DBNull.Value,
                    file.CreatedDate,
                    file.Size,
                    file.Extension ?? (object)DBNull.Value,
                    file.CreatedBy ?? (object)DBNull.Value
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@ChatFiles", dt.AsTableValuedParameter("dbo.ChatFileType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction("dbo.SP_InsertChatFiles", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }
    }
}
