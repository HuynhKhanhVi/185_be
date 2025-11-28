using AIDI.Dapper.Interfaces;
using AIDI.JS.Chats;
using AIDI.Model.Databases.ChatUser;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.ChatUser
{
    public interface IChatUserService
    {
        IEnumerable<ChatUserModels> GetByChatID(string chatID);
        ChatUserModels GetDetailByChatIDUserID(string chatID, string userID);
        IEnumerable<string> GetUserIDByChatID(string chatID);
        string Create(ChatUserModels chatUserModels, IDbTransaction iDBTransaction = null);
        bool CreateBatch(List<ChatUserJS> chatUserJS, IDbTransaction iDBTransaction = null);
        bool ChooseRoleGroup(string chatID, string userID, int role, IDbTransaction iDBTransaction = null);
        bool LeaveGroup(string chatID, string userID, IDbTransaction iDBTransaction = null);
        IEnumerable<ChatUserModels> GetUserByChatID(string chatID);
    }
    public class ChatUserService : IChatUserService
    {
        private readonly ICore2Context _iCore2Context;
        public ChatUserService(ICore2Context iCore2Context) { _iCore2Context = iCore2Context; }

        public IEnumerable<ChatUserModels> GetByChatID(string chatID)
        {
            return _iCore2Context.Query<ChatUserModels>(
                @"select * from ChatUsers where isnull(IsMuted,0) = 0 and ChatID = @ChatID", new { ChatID = chatID });
        }

        public ChatUserModels GetDetailByChatIDUserID(string chatID, string userID)
        {
            return _iCore2Context.Query<ChatUserModels>(
                               @"select * from ChatUsers where ChatID = @ChatID and UserID = @UserID", new { ChatID = chatID, UserID = userID }).FirstOrDefault();
        }

        public IEnumerable<string> GetUserIDByChatID(string chatID)
        {
            return _iCore2Context.Query<string>(
                @"select UserID from ChatUsers where isnull(IsMuted,0) = 0 and ChatID = @ChatID", new { ChatID = chatID });
        }

        public IEnumerable<ChatUserModels> GetUserByChatID(string chatID)
        {
            return _iCore2Context.Query<ChatUserModels>(
                @"select CU.*, U.FullName as [Name], SF.[File] as Avatar
                from ChatUsers CU
                left join Users U on U.ID = CU.UserID
                left join Staffs S on S.UserID = U.ID
                left join StaffFiles SF on SF.StaffID = S.ID and Sf.TypeFile = 0 and isnull(SF.IsDeleted, 0) = 0
                where isnull(IsMuted,0) = 0 and ChatID = @ChatID", new { ChatID = chatID });
        }
        public string Create(ChatUserModels chatUserModels, IDbTransaction iDBTransaction = null)
        {
            string ID = chatUserModels.ID ?? Guid.NewGuid().ToString();

            bool excute = _iCore2Context.ExecuteWithTransaction(@"
                    insert into ChatUsers (@ID, @UserID, [Role],AddBy, ChatID)
                values (@ID, @UserID, @Role,@AddBy, @ChatID)",
                                       chatUserModels, iDBTransaction) > 0;

            return excute ? ID : null;
        }

        public bool CreateBatch(List<ChatUserJS> chatUserJS, IDbTransaction iDBTransaction = null)
        {
            if (chatUserJS == null || !chatUserJS.Any())
                return false;

            // Tạo DataTable tương ứng với TaskUserType trong SQL Server
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));  // Chuyển thành string để khớp với varchar(50)
            dt.Columns.Add("UserID", typeof(string));
            dt.Columns.Add("Role", typeof(int));
            dt.Columns.Add("AddBy", typeof(string));
            dt.Columns.Add("ChatID", typeof(string));

            // Duyệt danh sách để thêm dữ liệu vào DataTable
            foreach (var model in chatUserJS)
            {
                dt.Rows.Add(
                    model.ID ?? Guid.NewGuid().ToString(),  // ID là string (varchar(50))
                    string.IsNullOrEmpty(model.UserID) ? (object)DBNull.Value : model.UserID,
                    model.Role,
                    model.AddBy,
                    model.ChatID
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@ChatUser", dt.AsTableValuedParameter("dbo.ChatUserType"));

            try
            {
                int rowsAffected = _iCore2Context.ExecuteWithTransaction(
                    "SP_InsertChatUser", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Batch insert ERROR: " + ex.Message);
                // Nên log kỹ hơn: exception, stack trace, trạng thái transaction...
                throw;
            }

        }

        public bool ChooseRoleGroup(string chatID, string userID, int role, IDbTransaction iDBTransaction = null)
        {
            return _iCore2Context.ExecuteWithTransaction(@"update ChatUsers set [Role] = @Role where ChatID = @ChatID and UserID = @UserID",
                new { ChatID = chatID, UserID = userID, Role = role }, iDBTransaction) > 0;
        }

        public bool LeaveGroup(string chatID, string userID, IDbTransaction iDBTransaction = null)
        {
            return _iCore2Context.ExecuteWithTransaction(@"delete from ChatUsers where ChatID = @ChatID and UserID = @UserID",
                               new { ChatID = chatID, UserID = userID }, iDBTransaction) > 0;
        }
    }
}
