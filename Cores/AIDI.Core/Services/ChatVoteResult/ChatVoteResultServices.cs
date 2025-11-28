using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.ChatVoteResults;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.ChatVoteResult
{
    public interface IChatVoteResultServices
    {
        bool CreateBatch(List<ChatVoteResultModel> chatVoteResultModels, IDbTransaction iDBTransaction = null);
        bool DeleteVoteResult(string userID);
        dynamic GetByVoteID(string voteID);

    }
    public class ChatVoteResultServices : IChatVoteResultServices
    {
        private readonly ICore2Context _iCore2Context;
        public ChatVoteResultServices(
            ICore2Context iCore2Context
            )
        {
            _iCore2Context = iCore2Context;
        }

        public bool CreateBatch(List<ChatVoteResultModel> chatVoteResultModels, IDbTransaction iDBTransaction = null)
        {
            if (chatVoteResultModels == null || !chatVoteResultModels.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("ChatID", typeof(string));
            dt.Columns.Add("VoteID", typeof(string));
            dt.Columns.Add("UserID", typeof(string));
            dt.Columns.Add("OptionID", typeof(string));
            dt.Columns.Add("CreatedBy", typeof(string));

            foreach (var voteResult in chatVoteResultModels)
            {
                dt.Rows.Add(
                    Guid.NewGuid().ToString(),
                    voteResult.ChatID ?? (object)DBNull.Value,
                    voteResult.VoteID,
                    voteResult.UserID ?? (object)DBNull.Value,
                    voteResult.OptionID ?? (object)DBNull.Value,
                    voteResult.CreatedBy
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@ChatVoteResults", dt.AsTableValuedParameter("dbo.ChatVoteResultType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction("dbo.SP_InsertChatVoteResult", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }

        public bool DeleteVoteResult(string userID)
        {
            return _iCore2Context.Execute(
                               @"delete ChatVoteResult where UserID = @UserID"
                , new { UserID = userID }) > 0;
        }

        public dynamic GetByVoteID(string voteID)
        {
            return _iCore2Context.Query<dynamic>(@"
                SELECT 
                CVO.ID,
                CVO.OptionName,
                (
                    SELECT 
                        U.ID, 
                        U.FullName, 
                        SF.[File] AS Avatar,  
                        CVR.CreatedDate
                    FROM ChatVoteResult CVR
                    LEFT JOIN Users U ON CVR.UserID = U.ID
		            LEFT JOIN Staffs S ON S.UserID = U.ID
		            LEFT JOIN StaffFiles SF ON SF.StaffID = S.ID AND ISNULL(SF.IsDeleted,0) = 0 AND SF.TypeFile = 0
                    WHERE CVR.OptionID = CVO.ID
                    FOR JSON PATH
                ) AS Voters
            FROM ChatVoteOptions CVO
            WHERE CVO.VoteID = @VoteID",
               new { VoteID = voteID }).ToList();
        }
    }
}
