using AIDI.Dapper.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.ChatSeen
{
    public interface IChatSeenService
    {
        bool InsertSeenChat(string chatID, string UserID);
    }
    public class ChatSeenService : IChatSeenService
    {
        private readonly ICore2Context _iCore2Context;
        public ChatSeenService(ICore2Context iCore2Context) { _iCore2Context = iCore2Context; }

        public bool InsertSeenChat(string chatID, string UserID)
        {
            return _iCore2Context.Execute(@"
                insert into ChatSeen (UserID, ChatMessageID) values
                   (@UserID, @ChatMessageID)",
                               new { UserID = UserID, ChatMessageID = chatID }) > 0;
        }
    }
}
