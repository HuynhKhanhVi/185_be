using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.Chat;
using AIDI.Model.Databases.Users;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.Chats
{
    public interface IChatService
    {
        IEnumerable<ChatModels> GetList(string userID, int type);
        ChatModels GetDetal(string chatId);
        string Create(ChatModels chatModels, IDbTransaction iDBTransaction = null);
        bool UpdateChatName(string chatID, string newName, IDbTransaction iDBTransaction = null);
        string GetIdChatAI(string userID);
        IEnumerable<ChatAttackModel> GetChatAttack(string chatID, int messageType);
        bool RemoveGroup(string chatID, IDbTransaction iDBTransaction = null);
        ChatModels GetChatName(string chatID);
        UserModel GetUserName(string UserID);
        bool PinOrUnPinChat(string chatID, bool pin, IDbTransaction iDBTransaction = null);
        bool UpdateLinkChat(string chatId, string linkId);
    }
    public class ChatService : IChatService
    {
        private readonly ICore2Context _iCore2Context;
        public ChatService(ICore2Context iCore2Context) { _iCore2Context = iCore2Context; }
        public IEnumerable<ChatModels> GetList(string userID, int type)
        {
            return _iCore2Context.Query<ChatModels>(@"EXEC SP_GetListChatByUserID @UserID, @Type",
                new { UserID = userID, Type = type });
        }

        public ChatModels GetDetal(string chatId)
        {
            return _iCore2Context.Query<ChatModels>(@"
                select C.*,  CM.FullName    AS LastMessageSender from Chats C (nolock)
join ChatUsers CU on CU.ChatID = C.ID
 OUTER APPLY (    
        SELECT TOP 1 CM.Content, CM.CreatedDate, U.FullName, CM.EventType, CM.MessageType   
        FROM ChatMessages CM    
        JOIN Users U ON U.ID = CM.SenderID    
        WHERE CM.ChatID = C.ID    
        ORDER BY CM.CreatedDate DESC    
    ) CM  
where C.ID = @ChatId",
                new { ChatId = chatId }).FirstOrDefault();
        }

        public ChatModels GetChatName(string chatId)
        {
            return _iCore2Context.Query<ChatModels>(@"
                select C.* from Chats C (nolock)
                where C.ID = @ChatId",
                new { ChatId = chatId }).FirstOrDefault();
        }
        public UserModel GetUserName(string UserID)
        {
            return _iCore2Context.Query<UserModel>(@"
                select * from Users WHERE ID = @ID AND [Status] = 1 AND ISNULL(IsDeleted, 0) = 0",
                new { ID = UserID }).FirstOrDefault();
        }

        public string Create(ChatModels chatModels, IDbTransaction iDBTransaction = null)
        {
            string ID = chatModels.ID ?? Guid.NewGuid().ToString();

            bool excute = _iCore2Context.ExecuteWithTransaction(@"
                    insert into Chats (ID, [Name], [Type], CreatedBy, Avatar, IsAI, LinkId) values (@ID, @Name, @Type, @CreatedBy, @Avatar, @IsAI, @LinkId)",
                    chatModels,
                    iDBTransaction) > 0;

            return excute ? ID : null;
        }

        public bool UpdateLinkChat(string chatId, string linkId)
        {
            bool excute = _iCore2Context.Execute(@"
                    update chats set LinkId = @linkId where ID = @chatId",
                    new { chatId, linkId }) > 0;

            return excute;
        }

        public bool UpdateChatName(string chatID, string newName, IDbTransaction iDBTransaction = null)
        {
            return _iCore2Context.ExecuteWithTransaction(@"
                 UPDATE Chats SET [Name] = @newName WHERE ID = @chatID",
                               new { chatID, newName }, iDBTransaction) > 0;
        }

        public string GetIdChatAI(string userID)
        {
            return _iCore2Context.Query<string>(@"
                select top 1 ID from Chats where IsAI = 1 and CreatedBy = @UserID",
                               new { userID }).FirstOrDefault();
        }

        public IEnumerable<ChatAttackModel> GetChatAttack(string chatID, int messageType)
        {
            return _iCore2Context.Query<ChatAttackModel>(@"
               exec SP_GetAttackChat @ChatID, @MessageType",
                                              new { ChatID = chatID, MessageType = messageType });
        }

        public bool RemoveGroup(string chatID, IDbTransaction iDBTransaction = null)
        {
            return _iCore2Context.ExecuteWithTransaction(@"
                update Chats set IsDeleted = 1 where ID = @ChatID
        ", new { ChatID = chatID }, iDBTransaction) > 0;
        }

        public bool PinOrUnPinChat(string chatID, bool pin, IDbTransaction iDBTransaction = null)
        {
            return _iCore2Context.ExecuteWithTransaction(@"
                update Chats set Pin = @Pin, PinDate = GETDATE() where ID = @ChatID",
                new { ChatID = chatID, Pin = pin },
                iDBTransaction) > 0;
        }
    }
}
