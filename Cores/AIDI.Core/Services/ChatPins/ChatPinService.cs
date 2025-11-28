using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.ChatPins;
using System;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.ChatPins
{
    public interface IChatPinService
    {
        bool Create(string chatID, string userID, IDbTransaction iDBTransaction = null);
        ChatPinModel GetChatPinByUserID(string chatID, string userID);
        bool Delete(string chatPinID, IDbTransaction iDBTransaction = null);
    }
    public class ChatPinService : IChatPinService
    {
        private readonly ICore2Context _iCore2Context;
        public ChatPinService(ICore2Context core2Context)
        {
            _iCore2Context = core2Context;
        }
        public ChatPinModel GetChatPinByUserID(string chatID, string userID)
        {
            return _iCore2Context.Query<ChatPinModel>(@"
                select * from ChatPin (nolock)
                where ChatID = @chatID and UserID = @userID",
                               new { chatID, userID }).FirstOrDefault();
        }
        public bool Create(string chatID, string userID, IDbTransaction iDBTransaction = null)
        {
            string ID = Guid.NewGuid().ToString();
            bool excute = _iCore2Context.ExecuteWithTransaction(@"
                    insert into ChatPin (ID, ChatID, UserID) values (@ID, @ChatID, @UserID)",
                                       new { ID, ChatID = chatID, UserID = userID }, iDBTransaction) > 0;

            return excute;
        }
        public bool Delete(string chatPinID, IDbTransaction iDBTransaction = null)
        {
            bool excute = _iCore2Context.ExecuteWithTransaction(@"
                    delete ChatPin where ID = @chatPinID",
                                       new { chatPinID }, iDBTransaction) > 0;
            return excute;
        }
    }
}
