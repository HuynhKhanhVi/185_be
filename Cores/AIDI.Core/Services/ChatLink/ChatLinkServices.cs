using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.ChatFiles;
using AIDI.Model.Databases.ChatLinks;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.ChatLink
{
    public interface IChatLinkServices
    {
        bool CreateBatch(List<ChatLinkModel> chatLinkModels, IDbTransaction iDBTransaction = null);
    }
    public class ChatLinkServices : IChatLinkServices
    {
        private readonly ICore2Context _iCore2Context;
        public ChatLinkServices(ICore2Context iCore2Context) { _iCore2Context = iCore2Context; }

        public bool CreateBatch(List<ChatLinkModel> chatLinkModels, IDbTransaction iDBTransaction = null)
        {
            if (chatLinkModels == null || !chatLinkModels.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("Link", typeof(string));
            dt.Columns.Add("MessageID", typeof(string));
            dt.Columns.Add("ChatID", typeof(string));
            dt.Columns.Add("CreatedDate", typeof(DateTime));
            dt.Columns.Add("CreatedBy", typeof(string));

            foreach (var link in chatLinkModels)
            {
                dt.Rows.Add(
                    link.Link ?? (object)DBNull.Value,
                    link.MessageID ?? (object)DBNull.Value,
                    link.ChatID ?? (object)DBNull.Value,
                    link.CreatedDate,
                    link.CreatedBy
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@ChatLinks", dt.AsTableValuedParameter("dbo.ChatLinkType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction("dbo.SP_InsertLinkFiles", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }
    }
}
