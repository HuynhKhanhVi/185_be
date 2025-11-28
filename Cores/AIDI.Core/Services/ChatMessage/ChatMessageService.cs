using AIDI.Dapper.Interfaces;
using AIDI.JS.Chats;
using AIDI.Model.Databases.Chat;
using AIDI.Model.Databases.ChatMessage;
using AIDI.Model.Databases.TaskFiles;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.ChatMessage
{
    public interface IChatMessageService
    {
        bool Insert(ChatMessageCreateJS chatMessage, IDbTransaction iDBTransaction = null);
        IEnumerable<ChatMessageModel> GetByChatID(string chatID, int page, int pageSize);
        IEnumerable<ChatMessageModel> GetSearchMess(string chatID, string searchkey);
        bool UnsendMessage(string messageID, string userID, IDbTransaction iDBTransaction = null);
        bool PinMessage(string messageID, string userID, IDbTransaction iDBTransaction = null);
        bool CreateBatch(List<ChatMessageCreateJS> chatMessage, IDbTransaction iDBTransaction = null);
        IEnumerable<ChatMessageModel> GetMessPin(string chatID);
        bool UnPinMess(List<string> messageID, IDbTransaction iDBTransaction = null);
        ChatModels GetChatModelsByID(string messageID);
    }
    public class ChatMessageService : IChatMessageService
    {
        private readonly ICore2Context _iCore2Context;
        public ChatMessageService(ICore2Context iCore2Context) { _iCore2Context = iCore2Context; }

        public bool Insert(ChatMessageCreateJS chatMessage, IDbTransaction iDBTransaction = null)
        {

            string ID = !string.IsNullOrWhiteSpace(chatMessage.ID) ? chatMessage.ID : Guid.NewGuid().ToString();
            return _iCore2Context.ExecuteWithTransaction(
                @"insert into ChatMessages (ID,SenderID, MessageType, ReplyToID, Content, ChatID, EventID, EventType, ListUserJoinRemind) values (@ID, @SenderID, @MessageType, @ReplyToID, @Content, @ChatID, @EventID, @EventType, @ListUserJoinRemind)", new
                {
                    ID = ID,
                    SenderID = chatMessage.SenderID,
                    MessageType = chatMessage.MessageType,
                    ReplyToID = chatMessage.ReplyToID,
                    Content = chatMessage.Content,
                    ChatID = chatMessage.ChatID,
                    EventID = chatMessage.EventID,
                    EventType = chatMessage.EventType,
                    ListUserJoinRemind = chatMessage.ListUserJoinRemind
                }, iDBTransaction) > 0;
        }

        public bool CreateBatch(List<ChatMessageCreateJS> chatMessage, IDbTransaction iDBTransaction = null)
        {
            if (chatMessage  == null || !chatMessage.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("SenderID", typeof(string));
            dt.Columns.Add("MessageType", typeof(int));
            dt.Columns.Add("ReplyToID", typeof(string));
            dt.Columns.Add("Content", typeof(string));
            dt.Columns.Add("ChatID", typeof(string));

            foreach (var mess in chatMessage)
            {
                dt.Rows.Add(
                    Guid.NewGuid().ToString(),
                    mess.SenderID ?? (object)DBNull.Value,
                    mess.MessageType,
                    mess.ReplyToID ?? (object)DBNull.Value,
                    mess.Content ?? (object)DBNull.Value,
                    mess.ChatID
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@ChatMessages", dt.AsTableValuedParameter("dbo.ChatMessageType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction("dbo.SP_InsertChatMessage", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }

        public IEnumerable<ChatMessageModel> GetByChatID(string chatID, int page, int pageSize)
        {
            return _iCore2Context.Query<ChatMessageModel>(
                               @"exec SP_GetListChatMessage @ChatID", 
                               new { ChatID = chatID });
        }

        public IEnumerable<ChatMessageModel> GetSearchMess(string chatID, string searchKey)
        {
            return _iCore2Context.Query<ChatMessageModel>(
                               @"exec SP_GetSearchMess @ChatID, @Search",
                               new { ChatID = chatID, Search = searchKey});
        }

        public bool UnsendMessage(string messageID, string userID, IDbTransaction iDBTransaction = null)
        {
            return _iCore2Context.ExecuteWithTransaction(
                               @"update ChatMessages set IsUnsend = 1 where ID = @messageID and SenderID = @userID", new
                               {
                                   messageID,
                                   userID
                               }, iDBTransaction) > 0;
        }
        public bool PinMessage(string messageID, string userID, IDbTransaction iDBTransaction = null)
        {
            return _iCore2Context.ExecuteWithTransaction(
                               @"update ChatMessages set IsPin = 1 where ID = @messageID", new
                               {
                                   messageID,
                                   userID
                               }, iDBTransaction) > 0;
        }

        public IEnumerable<ChatMessageModel> GetMessPin(string chatID)
        {
            return _iCore2Context.Query<ChatMessageModel>(
                               @"exec SP_GetListChatMessagePin @ChatID",
                               new { ChatID = chatID });
        }

        //public bool UnPinMess(List<string> messageIDs, IDbTransaction iDBTransaction = null)
        //{
        //    if (messageIDs == null || messageIDs.Count == 0) return false;

        //    var dp = new DynamicParameters();
        //    var placeholders = new List<string>();
        //    for (int i = 0; i < messageIDs.Count; i++)
        //    {
        //        var pName = $"@id{i}";
        //        placeholders.Add(pName);
        //        dp.Add(pName, messageIDs[i]);
        //    }

        //    string sql = $@"
        //        UPDATE ChatMessages
        //        SET IsPin = 0
        //        WHERE ID IN ({string.Join(", ", placeholders)});
        //    ";

        //    int exec = _iCore2Context.ExecuteWithTransaction(sql, dp, iDBTransaction);
        //    return exec > 0;
        //}

        public bool UnPinMess(List<string> messageIDs, IDbTransaction iDBTransaction = null)
        {
            if (messageIDs == null || messageIDs.Count == 0)
                return false;

            string sql = @"
                UPDATE ChatMessages
                SET IsPin = 0
                WHERE ID IN @Ids;
            ";

            int exec = _iCore2Context.ExecuteWithTransaction(sql, new { Ids = messageIDs }, iDBTransaction);
            return exec > 0;
        }

        public ChatModels GetChatModelsByID(string messageID)
        {
            return _iCore2Context.Query<ChatModels>(
                                              @"select * from Chats where ID = (select chatID from ChatMessages where ID = @messageID)",
                                                                            new { messageID }).FirstOrDefault();
        }
    }
}
