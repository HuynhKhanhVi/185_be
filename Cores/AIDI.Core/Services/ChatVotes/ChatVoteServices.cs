using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.ChatNotes;
using AIDI.Model.Databases.ChatVote;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.ChatVotes
{
    public interface IChatVoteServices
    {
        string Insert(ChatVoteModel chatVoteModel, IDbTransaction iDbTransaction = null);
        bool Delete(string voteID, IDbTransaction iDbTransaction = null);
        string GetChatIDByNoteID(string voteID);
        bool PinOrUnPinVote(string voteID, bool isPin, IDbTransaction iDbTransaction = null);
        IEnumerable<ChatVoteModel> GetByChatID(string chatID);
        bool Update(ChatVoteModel chatVoteModel, IDbTransaction iDbTransaction = null);
        string GetVoteName(string voteID);
    }
    public class ChatVoteServices : IChatVoteServices
    {
        private readonly ICore2Context _iCore2Context;
        public ChatVoteServices(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public IEnumerable<ChatVoteModel> GetByChatID(string chatID)
        {
            return _iCore2Context.Query<ChatVoteModel>(
                    @"exec SP_GetListChatVote @ChatID
        ", new { ChatID = chatID });
        }

        public string Insert(ChatVoteModel chatVoteModel, IDbTransaction iDbTransaction = null)
        {
            string ID = chatVoteModel.ID ?? Guid.NewGuid().ToString();
            int excute = _iCore2Context.ExecuteWithTransaction(
                @"insert into ChatVotes (ID, ChatID, CreatedBy,DateEnd, IsMulti, VoteName) values 
                (@ID, @ChatID, @CreatedBy, @DateEnd, @IsMulti, @VoteName)",
                new
                {
                    ID = ID,
                    ChatID = chatVoteModel.ChatID,
                    CreatedBy = chatVoteModel.CreatedBy,
                    DateEnd = chatVoteModel.DateEnd,
                    IsMulti = chatVoteModel.IsMulti,
                    VoteName = chatVoteModel.VoteName
                }, iDbTransaction);
            return excute > 0 ? ID : "";

        }

        public bool Delete(string voteID, IDbTransaction iDbTransaction = null)
        {
            return _iCore2Context.ExecuteWithTransaction(@"Update ChatVotes set IsDeleted = 1 WHERE ID = @VoteID",
                                              new { VoteID = voteID }, iDbTransaction) > 0;
        }

        public string GetChatIDByNoteID(string voteID)
        {
            return _iCore2Context.Query<string>(
                                              @"select ChatID from ChatVotes where ID = @noteID", new
                                              {
                                                  voteID
                                              }).FirstOrDefault();
        }

        public bool PinOrUnPinVote(string voteID, bool isPin, IDbTransaction iDbTransaction = null)
        {
            string query = "";

            if (isPin)
            {
                query = "update ChatVotes set IsPin = 1, PinDate = GETDATE() where ID = @voteID";
            }
            else
            {
                query = "update ChatVotes set IsPin = 0, PinDate = null where ID = @voteID";
            }

            int excute = _iCore2Context.ExecuteWithTransaction(query, new
            {
                voteID
            }, iDbTransaction);

            return excute > 0;
        }

        public bool Update(ChatVoteModel chatVoteModel, IDbTransaction iDbTransaction = null) 
        {

            return _iCore2Context.ExecuteWithTransaction(
                @"update ChatVotes set VoteName = @VoteName, DateEnd = @DateEnd, IsMulti = @IsMulti, RemindVote = @RemindVote
                where ID = @ID",
                new { 
                    ID = chatVoteModel.ID,
                    VoteName = chatVoteModel.VoteName,
                    DateEnd = chatVoteModel.DateEnd,
                    IsMulti = chatVoteModel.IsMulti,
                    RemindVote = chatVoteModel.RemindVote
                },
                iDbTransaction) > 0;
        }

        public string GetVoteName(string voteID)
        {
            return _iCore2Context.Query<string>(
                                                             @"select VoteName from ChatVotes where ID = @voteID", new
                                                             {
                                                                 voteID
                                                             }).FirstOrDefault();
        }
    }
}
