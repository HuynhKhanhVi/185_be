using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases;
using AIDI.Model.Databases.ChatAwaitConfirms;
using AIDI.Model.Databases.TaskFiles;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.ChatAwaitConfirms
{
    public interface IChatAwaitConfirmServices
    {
        bool CreateBatch(List<ChatAwaitConfirmModel> chatAwaitConfirmModels, IDbTransaction iDBTransaction = null);
        IEnumerable<ChatAwaitConfirmModel> GetAwaitConfirmByChatId(string chatId);
        bool ConfirmJoinGroup(string chatAwaitConfirmId, int status, IDbTransaction iDBTransaction = null);
        ChatAwaitConfirmModel GetDetail(string id);
    }
    public class ChatAwaitConfirmServices : IChatAwaitConfirmServices
    {
        private readonly ICore2Context _iCore2Context;
        public ChatAwaitConfirmServices(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public IEnumerable<ChatAwaitConfirmModel> GetAwaitConfirmByChatId(string chatId)
        {
            return _iCore2Context.Query<ChatAwaitConfirmModel>(@"
                select * from ChatAwaitConfirm (nolock)
                where ChatID = @chatId and [Status] = 1",
                               new { chatId = chatId });
        }

        public ChatAwaitConfirmModel GetDetail(string id)
        {
            return _iCore2Context.Query<ChatAwaitConfirmModel>(
                @"select * from ChatAwaitConfirm where ID= @ID", new
                {
                    ID = id
                }).FirstOrDefault();
        } 

        public bool CreateBatch(List<ChatAwaitConfirmModel> chatAwaitConfirmModels, IDbTransaction iDBTransaction = null)
        {
            if (chatAwaitConfirmModels == null || !chatAwaitConfirmModels.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("ChatID", typeof(string));
            dt.Columns.Add("Status", typeof(int));
            dt.Columns.Add("CreatedBy", typeof(string));
            dt.Columns.Add("UserID", typeof(string));

            foreach (var file in chatAwaitConfirmModels)
            {
                dt.Rows.Add(
                    Guid.NewGuid().ToString(),
                    file.ChatID ?? (object)DBNull.Value,
                    file.Status ?? (object)DBNull.Value,
                    file.CreatedBy ?? (object)DBNull.Value,
                    file.UserID ?? (object)DBNull.Value
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@ChatAwaitConfirm", dt.AsTableValuedParameter("dbo.ChatAwaitConfirmType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction("dbo.SP_InsertChatAwaitConfirm", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }

        public bool ConfirmJoinGroup(string chatAwaitConfirmId, int status, IDbTransaction iDBTransaction = null)
        {
            return _iCore2Context.ExecuteWithTransaction(@"
                 update ChatAwaitConfirm set [Status] = @Status where ID = @ID and [Status] = 1",
                                               new { ID = chatAwaitConfirmId, Status = status }, iDBTransaction) > 0;
        }
    }
}
