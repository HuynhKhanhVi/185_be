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
using AIDI.Core.Services.ChatNotes;
using AIDI.Model.Databases.ChatNotes;
using System.Data;
using AIDI.Dapper.Interfaces;
using AIDI.Core.Services.ChatMessage;
using AIDI.JS.Chats;
using AIDI.Core.Services.ChatUser;
using AIDI.Core.SignalR;
using AIDI.Model.Databases.ChatMessage;
using Newtonsoft.Json;
using System.Linq;
using AIDI.Model.Databases.Chat;
using AIDI.Core.Services.Chats;
using AIDI.Model.Databases.Users;
using AIDI.Core.Services.Users;

namespace AIDI.API.Controllers.Chats
{
    public class ChatNoteController : CMSController
    {
        private readonly ICore2Context _iCore2Context;
        private readonly IChatNoteServices _iChatNoteServices;
        private readonly IChatMessageService _iChatMessageService;
        private readonly ISignalRHelperService _iSignalRHelperService;
        private readonly IChatUserService _iChatUserService;
        private readonly IChatService _iChatService;
        private readonly IUserService _iUserService;
        public ChatNoteController(
            IHttpContextAccessor accessor,
            ICore2Context iCore2Context,
            IChatNoteServices iChatNoteServices,
            IChatMessageService iChatMessageService,
            ISignalRHelperService iSignalRHelperService,
            IChatUserService iChatUserService,
            IChatService iChatService,
            IUserService iUserService
            ) : base(accessor)
        {
            _iCore2Context = iCore2Context;
            _iChatNoteServices = iChatNoteServices;
            _iChatMessageService = iChatMessageService;
            _iSignalRHelperService = iSignalRHelperService;
            _iChatUserService = iChatUserService;
            _iChatService = iChatService;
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

                IEnumerable<ChatNoteModel> data = _iChatNoteServices.GetByChatID(chatID);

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
        /// Lấy chi tiết note ID
        /// </summary>
        [HttpGet("GetDetail")]
        [Authorize]
        public IActionResult GetDetail(string noteID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                ChatNoteModel data = _iChatNoteServices.GetDetail(noteID);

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
        /// Tạo note mới
        /// </summary>
        [HttpPost("CreateNote")]
        [Authorize]
        public IActionResult CreateNote(ChatNoteModel chatNoteModel)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string currentUserID = CurrentUser.UserID;

                string idChatNote = Guid.NewGuid().ToString();

                chatNoteModel.ID = idChatNote;
                chatNoteModel.CreatedBy = currentUserID;

                ChatMessageCreateJS chatMessageCreateJS = new ChatMessageCreateJS();
                chatMessageCreateJS.ID = Guid.NewGuid().ToString();
                chatMessageCreateJS.ChatID = chatNoteModel.ChatID;
                chatMessageCreateJS.MessageType = (int)ChatMessageConstants.MessageType.Event;
                chatMessageCreateJS.Content = currentUser.FullName + " đã tạo ghi chú mới";
                chatMessageCreateJS.SenderID = currentUserID;
                chatMessageCreateJS.EventType = (int)ChatMessageConstants.EventType.Note;
                chatMessageCreateJS.EventID = idChatNote;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        string createNoteID = _iChatNoteServices.Create(chatNoteModel, iDBTransaction);
                        bool excucteInsertEvent = _iChatMessageService.Insert(chatMessageCreateJS, iDBTransaction);

                        if (!string.IsNullOrEmpty(createNoteID) && excucteInsertEvent)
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

                resultJs.data = idChatNote;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Sửa note
        /// </summary>
        [HttpPost("UpdateNote")]
        [Authorize]
        public IActionResult UpdateNote(ChatNoteModel chatNoteModel)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string currentUserID = CurrentUser.UserID;

                string idChatNote = chatNoteModel.ID;
                string chatsID = _iChatNoteServices.GetChatIDByNoteID(idChatNote);
                chatNoteModel.CreatedBy = currentUserID;

                ChatMessageCreateJS chatMessageCreateJS = new ChatMessageCreateJS();
                chatMessageCreateJS.ID = Guid.NewGuid().ToString();
                chatMessageCreateJS.ChatID = chatsID;
                chatMessageCreateJS.MessageType = (int)ChatMessageConstants.MessageType.Event;
                chatMessageCreateJS.Content = currentUser.FullName + " đã cập nhật ghi chú";
                chatMessageCreateJS.SenderID = currentUserID;
                chatMessageCreateJS.EventType = (int)ChatMessageConstants.EventType.Note;
                chatMessageCreateJS.EventID = idChatNote;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool updateNoteID = _iChatNoteServices.Update(chatNoteModel, iDBTransaction);
                        bool excucteInsertEvent = _iChatMessageService.Insert(chatMessageCreateJS, iDBTransaction);

                        if (updateNoteID && excucteInsertEvent)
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

                resultJs.data = idChatNote;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Xoá note
        /// </summary>
        [HttpPost("DeleteNote")]
        [Authorize]
        public IActionResult Delete(string noteID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string currentUserID = CurrentUser.UserID;

                string chatID = _iChatNoteServices.GetChatIDByNoteID(noteID);

                ChatMessageCreateJS chatMessageCreateJS = new ChatMessageCreateJS();
                chatMessageCreateJS.ID = Guid.NewGuid().ToString();
                chatMessageCreateJS.ChatID = chatID;
                chatMessageCreateJS.MessageType = (int)ChatMessageConstants.MessageType.Event;
                chatMessageCreateJS.Content = currentUser.FullName + " đã xoá ghi chú";
                chatMessageCreateJS.SenderID = currentUserID;
                chatMessageCreateJS.EventType = (int)ChatMessageConstants.EventType.Note;
                chatMessageCreateJS.EventID = noteID;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excuteDelete = _iChatNoteServices.Delete(noteID, iDBTransaction);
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
        /// Ghim hoặc bỏ ghim note
        /// </summary>
        [HttpPost("PinOrUnpin")]
        [Authorize]
        public IActionResult PinOrUnpin(string noteID, bool isPin)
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
                        bool excutePin = _iChatNoteServices.PinOrUnPinNote(noteID, isPin, iDBTransaction);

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
    }
}
