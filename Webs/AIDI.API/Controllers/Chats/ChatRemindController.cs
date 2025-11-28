using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Config;
using AIDI.Model.Databases.ChatVote;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using AIDI.Core.Services.ChatRemind;
using AIDI.Model.Databases.ChatReminds;
using AIDI.JS.Chats;
using AIDI.Model.Databases.ChatVoteOptions;
using System.Data;
using AIDI.Core.Services.ChatMessage;
using AIDI.Core.Services.ChatRemindJobs;
using AIDI.Core.Services.ChatRemindUsers;
using AIDI.Model.Databases.ChatRemindUsers;
using AIDI.Core.Services.ChatUser;
using AIDI.Core.SignalR;
using System.Linq;
using AIDI.Core.Services.Users;
using AIDI.Model.Databases.Users;

namespace AIDI.API.Controllers.Chats
{
    public class ChatRemindController : CMSController
    {
        private readonly ICore2Context _iCore2Context;
        private readonly IChatRemindServices _iChatRemindServices;
        private readonly IChatMessageService _iChatMessageService;
        private readonly IChatRemindJobServices _iChatRemindJobServices;
        private readonly IChatRemindUserServices _iChatRemindUserServices;
        private readonly ISignalRHelperService _iSignalRHelperService;
        private readonly IChatUserService _iChatUserService;
        private readonly IUserService _iUserService;

        public ChatRemindController(
            IHttpContextAccessor accessor,
            ICore2Context iCore2Context,
            IChatRemindServices iChatRemindServices,
            IChatMessageService iChatMessageService,
            IChatRemindJobServices iChatRemindJobServices,
            IChatRemindUserServices iChatRemindUserServices,
            ISignalRHelperService iSignalRHelperService,
            IChatUserService iChatUserService,
            IUserService iUserService
            ) : base(accessor)
        {
            _iCore2Context = iCore2Context;
            _iChatRemindServices = iChatRemindServices;
            _iChatMessageService = iChatMessageService;
            _iChatRemindJobServices = iChatRemindJobServices;
            _iChatRemindUserServices = iChatRemindUserServices;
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

                IEnumerable<ChatRemindModel> data = _iChatRemindServices.GetByChatID(chatID);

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
        /// Chi tiết nhắc hẹn
        /// </summary>
        [HttpGet("GetDetail")]
        [Authorize]
        public IActionResult GetDetail(string chatRemindID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                ChatRemindModel data = _iChatRemindServices.GetDetail(chatRemindID);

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
        /// Tạo nhắc hẹn mới
        /// </summary>
        [HttpPost("CreateRemind")]
        [Authorize]
        public IActionResult CreateRemind(ChatRemindModel chatRemindModel)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string idChatRemind = Guid.NewGuid().ToString();

                chatRemindModel.ID = idChatRemind;
                chatRemindModel.CreatedBy = currentUserID;

                ChatMessageCreateJS chatMessageCreateJS = new ChatMessageCreateJS();
                chatMessageCreateJS.ID = Guid.NewGuid().ToString();
                chatMessageCreateJS.ChatID = chatRemindModel.ChatID;
                chatMessageCreateJS.MessageType = (int)ChatMessageConstants.MessageType.Event;
                chatMessageCreateJS.Content = currentUser.FullName + " đã tạo nhắc hẹn mới";
                chatMessageCreateJS.SenderID = currentUserID;
                chatMessageCreateJS.EventType = (int)ChatMessageConstants.EventType.Remind;
                chatMessageCreateJS.EventID = idChatRemind;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        string createRemindID = _iChatRemindServices.Create(chatRemindModel, iDBTransaction);
                        bool excucteInsertEvent = _iChatMessageService.Insert(chatMessageCreateJS, iDBTransaction);

                        if (!string.IsNullOrEmpty(createRemindID) && excucteInsertEvent)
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

                _iChatRemindJobServices.RemindCalculation(chatRemindModel.ID, chatRemindModel.RemindTime, chatRemindModel.ChatID, chatRemindModel.RepeatType);

                List<string> listUserID = _iChatUserService.GetUserIDByChatID(chatMessageCreateJS.ChatID).ToList();

                _iSignalRHelperService.SendChatToList(listUserID, chatMessageCreateJS);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = idChatRemind;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Chỉnh sửa nhắc hẹn
        /// </summary>
        [HttpPost("UpdateRemind")]
        [Authorize]
        public IActionResult UpdateRemind(ChatRemindModel chatRemindModel)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string currentUserID = CurrentUser.UserID;

                string idChatRemind = chatRemindModel.ID;

                ChatRemindModel chatRemind = _iChatRemindServices.GetDetail(idChatRemind);

                bool isChangeJob = false;

                if (chatRemind.RemindTime != chatRemindModel.RemindTime || chatRemind.RepeatType != chatRemindModel.RepeatType)
                {
                    isChangeJob = true;
                }

                ChatMessageCreateJS chatMessageCreateJS = new ChatMessageCreateJS();
                chatMessageCreateJS.ID = Guid.NewGuid().ToString();
                chatMessageCreateJS.ChatID = chatRemindModel.ChatID;
                chatMessageCreateJS.MessageType = (int)ChatMessageConstants.MessageType.Event;
                chatMessageCreateJS.Content = currentUser.FullName + " đã chỉnh sửa nhắc hẹn";
                chatMessageCreateJS.SenderID = currentUserID;
                chatMessageCreateJS.EventType = (int)ChatMessageConstants.EventType.Remind;
                chatMessageCreateJS.EventID = idChatRemind;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool updateRemind = _iChatRemindServices.Update(chatRemindModel, iDBTransaction);
                        bool excucteInsertEvent = _iChatMessageService.Insert(chatMessageCreateJS, iDBTransaction);

                        if (updateRemind && excucteInsertEvent)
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

                if (isChangeJob)
                {
                    _iChatRemindJobServices.RemindCalculation(chatRemindModel.ID, chatRemindModel.RemindTime, chatRemindModel.ChatID, chatRemindModel.RepeatType, isChangeJob);
                }

                List<string> listUserID = _iChatUserService.GetUserIDByChatID(chatMessageCreateJS.ChatID).ToList();

                _iSignalRHelperService.SendChatToList(listUserID, chatMessageCreateJS);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = idChatRemind;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Xác nhận tham gia nhắc hẹn
        /// </summary>
        [HttpGet("UserJoinChatRemind")]
        [Authorize]
        public IActionResult UserJoinChatRemind(string idChatRemind, bool type)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string currentUserID = CurrentUser.UserID;

                ChatRemindModel chatRemind = _iChatRemindServices.GetDetail(idChatRemind);

                ChatRemindUserModel existChatRemindUser = _iChatRemindUserServices.GetByUserID_RemindID(currentUserID, idChatRemind);

                ChatRemindUserModel chatRemindUserModel = new ChatRemindUserModel();

                if (existChatRemindUser == null)
                {
                    chatRemindUserModel.ID = Guid.NewGuid().ToString();
                    chatRemindUserModel.ChatID = chatRemind.ChatID;
                    chatRemindUserModel.ChatRemindID = idChatRemind;
                    chatRemindUserModel.UserID = currentUserID;
                    chatRemindUserModel.Type = type;
                    chatRemindUserModel.CreatedBy = currentUserID;
                }

                ChatMessageCreateJS chatMessageCreateJS = new ChatMessageCreateJS();
                chatMessageCreateJS.ID = Guid.NewGuid().ToString();
                chatMessageCreateJS.ChatID = chatRemind.ChatID;
                chatMessageCreateJS.MessageType = (int)ChatMessageConstants.MessageType.Event;
                chatMessageCreateJS.Content = currentUser.FullName + " xác nhận: " + (type ? "Tham gia " : "Không tham gia ") + chatRemind.RemindContent;
                chatMessageCreateJS.SenderID = currentUserID;
                chatMessageCreateJS.EventType = (int)ChatMessageConstants.EventType.Remind;
                chatMessageCreateJS.EventID = idChatRemind;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        string createUserRemind = null;
                        bool excuteUpdateUserRemind = false;

                        if (existChatRemindUser == null)
                        {
                            createUserRemind = _iChatRemindUserServices.Create(chatRemindUserModel, iDBTransaction);
                        }
                        else
                        {
                            excuteUpdateUserRemind = _iChatRemindUserServices.Update(existChatRemindUser.ID, type, iDBTransaction);
                        }

                        bool excucteInsertEvent = _iChatMessageService.Insert(chatMessageCreateJS, iDBTransaction);

                        if ((!string.IsNullOrEmpty(createUserRemind) || excuteUpdateUserRemind) && excucteInsertEvent)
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

                resultJs.data = idChatRemind;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

    }
}
