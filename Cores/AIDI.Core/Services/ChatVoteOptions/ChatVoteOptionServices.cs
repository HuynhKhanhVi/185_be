using AIDI.Dapper.Interfaces;
using AIDI.JS.Chats;
using AIDI.Model.Databases.ChatVote;
using AIDI.Model.Databases.ChatVoteOptions;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.ChatVoteOptions
{
    public interface IChatVoteOptionServices
    {
        bool CreateBatch(List<ChatVoteOptionModel> chatVoteOptionModels, IDbTransaction iDBTransaction = null);
    }
    public class ChatVoteOptionServices : IChatVoteOptionServices
    {
        private readonly ICore2Context _iCore2Context;
        public ChatVoteOptionServices(
            ICore2Context iCore2Context
            )
        {
            _iCore2Context = iCore2Context;
        }

        public bool CreateBatch(List<ChatVoteOptionModel> chatVoteOptionModels, IDbTransaction iDBTransaction = null)
        {
            if (chatVoteOptionModels == null || !chatVoteOptionModels.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("VoteID", typeof(string));
            dt.Columns.Add("OptionName", typeof(string));
            dt.Columns.Add("CreatedBy", typeof(string));
            dt.Columns.Add("ChatID", typeof(string));

            foreach (var mess in chatVoteOptionModels)
            {
                dt.Rows.Add(
                    Guid.NewGuid().ToString(),
                    mess.VoteID ?? (object)DBNull.Value,
                    mess.OptionName,
                    mess.CreatedBy ?? (object)DBNull.Value,
                    mess.ChatID
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@ChatVoteOptions", dt.AsTableValuedParameter("dbo.ChatVoteOptionType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction("dbo.SP_InsertChatVoteOptions", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }

    }
}
