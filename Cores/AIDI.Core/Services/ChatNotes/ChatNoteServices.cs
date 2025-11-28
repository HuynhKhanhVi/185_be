using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.ChatNotes;
using Dapper;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.ChatNotes
{
    public interface IChatNoteServices
    {
        string Create(ChatNoteModel chatNoteModel, IDbTransaction iDbTransaction = null);
        IEnumerable<ChatNoteModel> GetByChatID(string chatID);
        ChatNoteModel GetDetail(string noteID);
        bool Delete(string noteID, IDbTransaction iDbTransaction = null);
        bool PinOrUnPinNote(string noteID, bool isPin, IDbTransaction iDbTransaction = null);
        string GetChatIDByNoteID(string noteID);
        bool Update(ChatNoteModel chatNoteModel, IDbTransaction iDbTransaction = null);
        bool UnPinNote(List<string> eventIDs, IDbTransaction iDBTransaction = null);
    }
    public class ChatNoteServices : IChatNoteServices
    {
        private readonly ICore2Context _iCore2Context;
        public ChatNoteServices(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public string Create(ChatNoteModel chatNoteModel, IDbTransaction iDbTransaction = null)
        {
            string ID = chatNoteModel.ID ?? Guid.NewGuid().ToString();
            bool excute = _iCore2Context.ExecuteWithTransaction(
                @"insert into ChatNotes (ID, ChatID, Note, CreatedDate, CreatedBy, IsPin) values (@ID, @ChatID, @Note, GETDATE(), @CreatedBy, @IsPin)",
                new
                {
                    ID = ID,
                    ChatID = chatNoteModel.ChatID,
                    Note = chatNoteModel.Note,
                    CreatedBy = chatNoteModel.CreatedBy,
                    IsPin = chatNoteModel.IsPinned
                }, iDbTransaction) > 0;
            return excute ? ID : null;
        }

        public bool Update(ChatNoteModel chatNoteModel, IDbTransaction iDbTransaction = null)
        {
            return _iCore2Context.ExecuteWithTransaction(
                @"update ChatNotes set Note = @Note, CreatedDate = GETDATE() where ID = @ID and CreatedBy = @CreatedBy",
                new
                {
                    ID = chatNoteModel.ID,
                    Note = chatNoteModel.Note,
                    CreatedBy = chatNoteModel.CreatedBy,
                }, iDbTransaction) > 0;
        }

        public IEnumerable<ChatNoteModel> GetByChatID(string chatID)
        {
            return _iCore2Context.Query<ChatNoteModel>(
                    @"select CN.*, U.FullName as CreatedName, SF.[File] as Avatar
                    from ChatNotes CN
                    left join Users u on U.ID = CN.CreatedBy 
					left join Staffs S on S.UserID = U.ID
					left join StaffFiles SF on SF.StaffID  = S.ID and isnull(SF.IsDeleted,0) = 0 and SF.TypeFile = 0 
                    where ChatID = @ChatID and CN.IsDeleted = 0 
                    order by CN.IsPin, CN.PinDate desc, Cn.CreatedDate desc
        ", new { ChatID = chatID });
        }

        public bool Delete(string noteID, IDbTransaction iDbTransaction = null)
        {
            return _iCore2Context.ExecuteWithTransaction(
                               @"update ChatNotes set IsDeleted = 1, PinDate = null where ID = @noteID", new
                               {
                                   noteID
                               }, iDbTransaction) > 0;
        }

        public bool PinOrUnPinNote(string noteID, bool isPin, IDbTransaction iDbTransaction = null)
        {
            string query = "";

            if (isPin)
            {
                query = "update ChatNotes set IsPin = 1, PinDate = GETDATE() where ID = @noteID";
            }
            else
            {
                query = "update ChatNotes set IsPin = 0, PinDate = null where ID = @noteID";
            }

            int excute = _iCore2Context.ExecuteWithTransaction(query, new
            {
                noteID
            }, iDbTransaction);

            return excute > 0;
        }

        public string GetChatIDByNoteID(string noteID)
        {
            return _iCore2Context.Query<string>(
                                              @"select ChatID from ChatNotes where ID = @noteID", new
                                              {
                                                  noteID
                                              }).FirstOrDefault();
        }

        public ChatNoteModel GetDetail(string noteID)
        {
            return _iCore2Context.Query<ChatNoteModel>(
                                   @"select CN.*, U.FullName as CreatedName from ChatNotes CN 
                                    left join Users U on U.ID = CN.CreatedBy
                                    where CN.ID = @noteID", new { noteID }).FirstOrDefault();
        }

        public bool UnPinNote(List<string> eventIDs, IDbTransaction iDBTransaction = null)
        {
            if (eventIDs == null || eventIDs.Count == 0) return false;

            var dp = new DynamicParameters();
            var placeholders = new List<string>();
            for (int i = 0; i < eventIDs.Count; i++)
            {
                var pName = $"@id{i}";
                placeholders.Add(pName);
                dp.Add(pName, eventIDs[i]);
            }

            string sql = $@"
                UPDATE ChatNotes
                SET IsPin = 0
                WHERE ID IN ({string.Join(", ", placeholders)});
            ";

            int exec = _iCore2Context.ExecuteWithTransaction(sql, dp, iDBTransaction);
            return exec > 0;
        }
    }
}
