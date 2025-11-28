using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.ChatReminds;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.ChatRemind
{
    public interface IChatRemindServices
    {
        IEnumerable<ChatRemindModel> GetByChatID(string chatID);
        string Create(ChatRemindModel chatRemindModel, IDbTransaction iDbTransaction);
        bool Update(ChatRemindModel chatRemindModel, IDbTransaction iDbTransaction);
        ChatRemindModel GetDetail(string remindID);
    }
    public class ChatRemindServices : IChatRemindServices
    {
        private readonly ICore2Context _iCore2Context;
        public ChatRemindServices(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public IEnumerable<ChatRemindModel> GetByChatID(string chatID)
        {
            return _iCore2Context.Query<ChatRemindModel>(
                               @"exec SP_GetListChatRemind @ChatID",
                                              new { ChatID = chatID });
        }

        public ChatRemindModel GetDetail (string remindID)
        {
            return _iCore2Context.Query<ChatRemindModel>(
                                              @"exec SP_GetDetailRemind @RemindID",
                                                                   new { RemindID = remindID }).FirstOrDefault();
        }

        public string Create(ChatRemindModel chatRemindModel, IDbTransaction iDbTransaction)
        {
            string ID = chatRemindModel.ID ?? Guid.NewGuid().ToString();
            bool excute = _iCore2Context.ExecuteWithTransaction(
                               @"INSERT INTO ChatRemind	(ID, RemindName, RemindContent, ChatID, RemindTime, RepeatType, CreatedBy) 
                VALUES (@ID, @RemindName, @RemindContent, @ChatID, @RemindTime, @RepeatType, @CreatedBy)",
                                              new
                                              {
                                                  ID = ID,
                                                  RemindName = chatRemindModel.RemindName,
                                                  RemindContent = chatRemindModel.RemindContent,
                                                  ChatID = chatRemindModel.ChatID,
                                                  RemindTime = chatRemindModel.RemindTime,
                                                  RepeatType = chatRemindModel.RepeatType,
                                                  CreatedDate = chatRemindModel.CreatedDate,
                                                  CreatedBy = chatRemindModel.CreatedBy
                                              }, iDbTransaction) > 0;
            return excute ? ID : "";
        }

        public bool Update(ChatRemindModel chatRemindModel, IDbTransaction iDbTransaction)
        {
            bool excute = _iCore2Context.ExecuteWithTransaction(
                               @"update ChatRemind set RemindName = @RemindName,
					                RemindContent = @RemindContent,
					                RemindTime = @RemindTime,
					                RepeatType = @RepeatType,
					                ModifiedDate = GETDATE()
	                                where ID = @ID",
                                              new
                                              {
                                                  ID = chatRemindModel.ID,
                                                  RemindName = chatRemindModel.RemindName,
                                                  RemindContent = chatRemindModel.RemindContent,
                                                  RemindTime = chatRemindModel.RemindTime,
                                                  RepeatType = chatRemindModel.RepeatType,
                                              }, iDbTransaction) > 0;
            return excute;
        }
    }
}
