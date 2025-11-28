using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.ChatRemindUsers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.ChatRemindUsers
{
    public interface IChatRemindUserServices
    {
        ChatRemindUserModel GetByUserID_RemindID(string userID, string remindID);
        string Create(ChatRemindUserModel chatRemindUserModel, IDbTransaction iDbTransaction);
        bool Update(string chatRemindUserID, bool type, IDbTransaction iDbTransaction);
        string GetUserAcceptRemind(string chatID, string remindID);

    }
    public class ChatRemindUserServices : IChatRemindUserServices
    {
        private readonly ICore2Context _iCore2Context;
        public ChatRemindUserServices(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public ChatRemindUserModel GetByUserID_RemindID(string userID, string remindID)
        {
            return _iCore2Context.Query<ChatRemindUserModel>(@"select * from ChatRemindUsers where ChatRemindID = @ChatRemindID and UserID = @UserID", new
            {
                ChatRemindID = remindID,
                UserID = userID
            }).FirstOrDefault();
        }

        public string Create(ChatRemindUserModel chatRemindUserModel, IDbTransaction iDbTransaction)
        {
            string ID = chatRemindUserModel.ID ?? Guid.NewGuid().ToString();
            bool excute = _iCore2Context.ExecuteWithTransaction($@"
                insert into ChatRemindUsers (ID, ChatID, ChatRemindID, UserID, [Type], CreatedBy) 
                values (@ID, @ChatID, @ChatRemindID, @UserID, @Type, @CreatedBy)
            ", new
            {
                ID,
                ChatID = chatRemindUserModel.ChatID,
                ChatRemindID = chatRemindUserModel.ChatRemindID,
                UserID = chatRemindUserModel.UserID,
                Type = chatRemindUserModel.Type,
                CreatedBy = chatRemindUserModel.CreatedBy
            }, iDbTransaction) > 0;
            return excute ? ID : "";
        }

        public bool Update(string chatRemindUserID, bool type, IDbTransaction iDbTransaction)
        {
            bool excute = _iCore2Context.ExecuteWithTransaction($@"
                update ChatRemindUsers 
	                set [Type] = @Type,
	                ModifiedDate = GETDATE()
                where ID = @ID 
            ", new
            {
                ID = chatRemindUserID,
                Type = type,
            }, iDbTransaction) > 0;
            return excute;
        }

        public string GetUserAcceptRemind(string chatID, string remindID)
        {
            return _iCore2Context.Query<string>(@"
    
                SELECT STRING_AGG(UserID, ',') AS UserIDs
                FROM ChatRemindUsers
                WHERE ChatID = @chatID
                  AND [Type] = 1
                  AND ChatRemindID = @remindID;
                ", new { chatID, remindID }).FirstOrDefault();
        }
    }
}
