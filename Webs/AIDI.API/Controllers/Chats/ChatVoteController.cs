using AIDI.API.Controllers.CMSs;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Define;
using AIDI.Model.Config;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using AIDI.Core.Authorize;
using System.Data;
using AIDI.Dapper.Interfaces;
using AIDI.Core.Services.ChatMessage;
using AIDI.JS.Chats;
using AIDI.Model.Databases.ChatVote;
using AIDI.Core.Services.ChatVotes;
using AIDI.Model.Databases.ChatVoteOptions;
using AIDI.Core.Services.ChatVoteOptions;
using AIDI.Model.Databases.ChatVoteResults;
using AIDI.Core.Services.ChatVoteResult;
using AIDI.Model.Databases.ChatNotes;
using AIDI.Core.SignalR;
using AIDI.Model.Databases.ChatMessage;
using Newtonsoft.Json;
using AIDI.Core.Services.ChatUser;
using System.Linq;
using AIDI.Core.Services.Users;
using AIDI.Model.Databases.Users;

namespace AIDI.API.Controllers.Chats
{
    public class ChatVoteController : CMSController
    {
        private readonly ICore2Context _iCore2Context;
        private readonly IChatVoteServices _iChatVoteServices;
        private readonly IChatVoteOptionServices _iChatVoteOptionServices;
        private readonly IChatMessageService _iChatMessageService;
        private readonly IChatVoteResultServices _iChatVoteResultServices;
        private readonly ISignalRHelperService _iSignalRHelperService;
        private readonly IChatUserService _iChatUserService;
        private readonly IUserService _iUserService;
        public ChatVoteController(
            IHttpContextAccessor accessor,
            ICore2Context iCore2Context,
            IChatVoteServices iChatVoteServices,
            IChatVoteOptionServices iChatVoteOptionServices,
            IChatMessageService iChatMessageService,
            IChatVoteResultServices iChatVoteResultServices,
            ISignalRHelperService iSignalRHelperService,
            IChatUserService iChatUserService,
            IUserService iUserService
            ) : base(accessor)
        {
            _iCore2Context = iCore2Context;
            _iChatVoteServices = iChatVoteServices;
            _iChatVoteOptionServices = iChatVoteOptionServices;
            _iChatMessageService = iChatMessageService;
            _iChatVoteResultServices = iChatVoteResultServices;
            _iSignalRHelperService = iSignalRHelperService;
            _iChatUserService = iChatUserService;
            _iUserService = iUserService;
        }

        /// <summary>
        /// Lấy danh sách note theo chatID
        /// </summary>
        [HttpGet("GetList")]
        [Authorize]
        public IActionResult GetList(string chatID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                IEnumerable<ChatVoteModel> data = _iChatVoteServices.GetByChatID(chatID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = data;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Tạo bình chọn mới
        /// </summary>
        [HttpPost("CreateVote")]
        [Authorize]
        public IActionResult CreateVote(ChatVoteCreateJS chatVoteCreateJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string currentUserID = CurrentUser.UserID;

                string idChatVote = Guid.NewGuid().ToString();

                ChatVoteModel chatVoteModel = new ChatVoteModel();
                chatVoteModel.ID = idChatVote;
                chatVoteModel.ChatID = chatVoteCreateJS.ChatID;
                chatVoteModel.VoteName = chatVoteCreateJS.VoteName;
                chatVoteModel.DateEnd = chatVoteCreateJS.DateEnd;
                chatVoteModel.IsMulti = chatVoteCreateJS.IsMulti;
                chatVoteModel.CreatedBy = currentUserID;
                chatVoteModel.RemindVote = chatVoteModel.RemindVote;

                ChatMessageCreateJS chatMessageCreateJS = new ChatMessageCreateJS();
                chatMessageCreateJS.ID = Guid.NewGuid().ToString();
                chatMessageCreateJS.ChatID = chatVoteModel.ChatID;
                chatMessageCreateJS.MessageType = (int)ChatMessageConstants.MessageType.Event;
                chatMessageCreateJS.Content = currentUser.FullName + " đã tạo bình chọn mới";
                chatMessageCreateJS.SenderID = currentUserID;
                chatMessageCreateJS.EventType = (int)ChatMessageConstants.EventType.Vote;
                chatMessageCreateJS.EventID = idChatVote;

                var options = chatVoteCreateJS.Options;
                List<ChatVoteOptionModel> listOptions = new List<ChatVoteOptionModel>();

                if (options.Count > 0)
                {
                    foreach (var item in options)
                    {
                        listOptions.Add(new ChatVoteOptionModel
                        {
                            ID = Guid.NewGuid().ToString(),
                            VoteID = idChatVote,
                            OptionName = item.OptionName,
                            CreatedBy = currentUserID,
                            ChatID = chatVoteCreateJS.ChatID
                        });
                    }
                }

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        string createVoteID = _iChatVoteServices.Insert(chatVoteModel, iDBTransaction);
                        bool excucteInsertEvent = _iChatMessageService.Insert(chatMessageCreateJS, iDBTransaction);
                        bool excuteInsertOptions = _iChatVoteOptionServices.CreateBatch(listOptions, iDBTransaction);

                        if (!string.IsNullOrEmpty(createVoteID) && excucteInsertEvent && excuteInsertOptions)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.UpdateFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch (Exception ex)
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: ex.ToString());
                    }
                }

                List<string> listUserID = _iChatUserService.GetUserIDByChatID(chatMessageCreateJS.ChatID).ToList();
                

                _iSignalRHelperService.SendChatToList(listUserID, chatMessageCreateJS);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = idChatVote;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Xoá vote
        /// </summary>
        [HttpPost("DeleteVote")]
        [Authorize]
        public IActionResult Delete(string noteID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string currentUserID = CurrentUser.UserID;

                string chatID = _iChatVoteServices.GetChatIDByNoteID(noteID);

                ChatMessageCreateJS chatMessageCreateJS = new ChatMessageCreateJS();
                chatMessageCreateJS.ID = Guid.NewGuid().ToString();
                chatMessageCreateJS.ChatID = chatID;
                chatMessageCreateJS.MessageType = (int)ChatMessageConstants.MessageType.Event;
                chatMessageCreateJS.Content = currentUser.FullName + " đã xoá bình chọn";
                chatMessageCreateJS.SenderID = currentUserID;
                chatMessageCreateJS.EventType = (int)ChatMessageConstants.EventType.Vote;
                chatMessageCreateJS.EventID = noteID;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excuteDelete = _iChatVoteServices.Delete(noteID, iDBTransaction);
                        bool excucteInsertEvent = _iChatMessageService.Insert(chatMessageCreateJS, iDBTransaction);

                        if (excuteDelete && excucteInsertEvent)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.UpdateFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch (Exception ex)
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: ex.ToString());
                    }
                }

                List<string> listUserID = _iChatUserService.GetUserIDByChatID(chatMessageCreateJS.ChatID).ToList();


                _iSignalRHelperService.SendChatToList(listUserID, chatMessageCreateJS);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = null;


                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Ghim hoặc bỏ ghim vote
        /// </summary>
        [HttpPost("PinOrUnpin")]
        [Authorize]
        public IActionResult PinOrUnpin(string voteID, bool isPin)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excutePin = _iChatVoteServices.PinOrUnPinVote(voteID, isPin, iDBTransaction);

                        if (excutePin)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.UpdateFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch (Exception ex)
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: ex.ToString());
                    }
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = null;


                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Bình chọn
        /// </summary>
        [HttpPost("Vote")]
        [Authorize]
        public IActionResult Vote(VoteJS voteJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                #region Delete old vote
                _iChatVoteResultServices.DeleteVoteResult(currentUserID);
                #endregion

                #region Created Vote
                List<ChatVoteResultModel> listVoteResults = new List<ChatVoteResultModel>();
                foreach (var item in voteJS.OptionIDs)
                {
                    listVoteResults.Add(new ChatVoteResultModel
                    {
                        ID = Guid.NewGuid().ToString(),
                        VoteID = voteJS.VoteID,
                        OptionID = item,
                        CreatedBy = currentUserID,
                        ChatID = voteJS.ChatID,
                        UserID = currentUserID
                    });
                }

                #endregion

                string voteName = _iChatVoteServices.GetVoteName(voteJS.VoteID);
                string fullName = _iUserService.Get(currentUserID).FullName;

                ChatMessageCreateJS chatMessageCreateJS = new ChatMessageCreateJS();
                chatMessageCreateJS.ID = Guid.NewGuid().ToString();
                chatMessageCreateJS.ChatID = voteJS.ChatID;
                chatMessageCreateJS.MessageType = (int)ChatMessageConstants.MessageType.Event;
                chatMessageCreateJS.Content = fullName + " đã tham gia bình chọn "+ voteName + "";
                chatMessageCreateJS.SenderID = currentUserID;
                chatMessageCreateJS.EventType = (int)ChatMessageConstants.EventType.Vote;
                chatMessageCreateJS.EventID = voteJS.VoteID;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excuteCreateResult = _iChatVoteResultServices.CreateBatch(listVoteResults, iDBTransaction);
                        bool excucteInsertEvent = _iChatMessageService.Insert(chatMessageCreateJS, iDBTransaction);

                        if (excuteCreateResult && excucteInsertEvent)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.UpdateFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch (Exception ex)
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: ex.ToString());
                    }
                }

                List<string> listUserID = _iChatUserService.GetUserIDByChatID(chatMessageCreateJS.ChatID).ToList();


                _iSignalRHelperService.SendChatToList(listUserID, chatMessageCreateJS);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = null;


                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Lấy kết quả vote
        /// </summary>
        [HttpGet("GetVoteResult")]
        [Authorize]
        public IActionResult GetVoteResult(string voteID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                dynamic data = _iChatVoteResultServices.GetByVoteID(voteID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = data;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Tạo bình optins mới
        /// </summary>
        [HttpPost("CreateOptions")]
        [Authorize]
        public IActionResult CreateOptions(ChatVoteCreateJS chatVoteCreateJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string currentUserID = CurrentUser.UserID;

                string idChatVote = Guid.NewGuid().ToString();

                ChatVoteModel chatVoteModel = new ChatVoteModel();
                chatVoteModel.ID = idChatVote;
                chatVoteModel.ChatID = chatVoteCreateJS.ChatID;
                chatVoteModel.VoteName = chatVoteCreateJS.VoteName;
                chatVoteModel.DateEnd = chatVoteCreateJS.DateEnd;
                chatVoteModel.IsMulti = chatVoteCreateJS.IsMulti;
                chatVoteModel.CreatedBy = currentUserID;
                chatVoteModel.RemindVote = chatVoteModel.RemindVote;

                ChatMessageCreateJS chatMessageCreateJS = new ChatMessageCreateJS();
                chatMessageCreateJS.ID = Guid.NewGuid().ToString();
                chatMessageCreateJS.ChatID = chatVoteModel.ChatID;
                chatMessageCreateJS.MessageType = (int)ChatMessageConstants.MessageType.Event;
                chatMessageCreateJS.Content = currentUser.FullName + " đã thêm bình chọn mới";
                chatMessageCreateJS.SenderID = currentUserID;
                chatMessageCreateJS.EventType = (int)ChatMessageConstants.EventType.Vote;
                chatMessageCreateJS.EventID = idChatVote;

                var options = chatVoteCreateJS.Options;
                List<ChatVoteOptionModel> listOptions = new List<ChatVoteOptionModel>();

                if (options.Count > 0)
                {
                    foreach (var item in options)
                    {
                        listOptions.Add(new ChatVoteOptionModel
                        {
                            ID = Guid.NewGuid().ToString(),
                            VoteID = chatVoteCreateJS.ID,
                            OptionName = item.OptionName,
                            CreatedBy = currentUserID,
                            ChatID = chatVoteCreateJS.ChatID
                        });
                    }
                }

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excuteInsertOptions = _iChatVoteOptionServices.CreateBatch(listOptions, iDBTransaction);

                        if (excuteInsertOptions)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.UpdateFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch (Exception ex)
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: ex.ToString());
                    }
                }
                List<string> listUserID = _iChatUserService.GetUserIDByChatID(chatMessageCreateJS.ChatID).ToList();


                _iSignalRHelperService.SendChatToList(listUserID, chatMessageCreateJS);
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = idChatVote;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
    }
}
