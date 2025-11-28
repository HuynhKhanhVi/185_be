using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.CloudCDNs;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Services.ChatAwaitConfirms;
using AIDI.Core.Services.ChatFiles;
using AIDI.Core.Services.ChatLink;
using AIDI.Core.Services.ChatMessage;
using AIDI.Core.Services.ChatNotes;
using AIDI.Core.Services.ChatPins;
using AIDI.Core.Services.Chats;
using AIDI.Core.Services.ChatSeen;
using AIDI.Core.Services.ChatUser;
using AIDI.Core.Services.Staffs;
using AIDI.Core.Services.Users;
using AIDI.Core.SignalR;
using AIDI.Core.Utils;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Chats;
using AIDI.JS.CloudCDNs;
using AIDI.JS.Notifications;
using AIDI.Model.Config;
using AIDI.Model.Databases.Chat;
using AIDI.Model.Databases.ChatAwaitConfirms;
using AIDI.Model.Databases.ChatFiles;
using AIDI.Model.Databases.ChatLinks;
using AIDI.Model.Databases.ChatMessage;
using AIDI.Model.Databases.ChatNotes;
using AIDI.Model.Databases.ChatPins;
using AIDI.Model.Databases.ChatUser;
using AIDI.Model.Databases.Users;
using AIDI.Model.Systems.CloudCDNs;
using IdentityServer4.Test;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static AIDI.Define.PathConstant;

namespace AIDI.API.Controllers.Chats
{
    public class ChatController : CMSController
    {
        private readonly ICore2Context _iCore2Context;
        private readonly IChatService _iChatService;
        private readonly IChatSeenService _iChatSeenService;
        private readonly IChatMessageService _iChatMessageService;
        private readonly ISignalRHelperService _iSignalRHelperService;
        private readonly IChatUserService _iChatUserService;
        private ICloudCDNUploadQueueService _iCloudCDNUploadQueueService;
        private readonly IChatEventService _iChatEventService;
        private readonly IChatFileService _iChatFileService;
        private readonly IChatAwaitConfirmServices _iChatAwaitConfirmServices;
        private readonly IChatLinkServices _iChatLinkServices;
        private readonly IStaffService _iStaffService;
        private readonly IChatNoteServices _iChatNoteServices;
        private readonly IChatPinService _iChatPinService;
        private readonly IUserService _iUserService;

        public ChatController(
            IHttpContextAccessor accessor,
            ICore2Context iCore2Context,
            IChatService iChatService,
            IChatSeenService iChatSeenService,
            IChatMessageService iChatMessageService,
            ISignalRHelperService iSignalRHelperService,
            IChatUserService iChatUserService,
            ICloudCDNUploadQueueService iCloudCDNUploadQueueService,
            IChatFileService iChatFileService,
            IChatEventService iChatEventService,
            IChatAwaitConfirmServices iChatAwaitConfirmServices,
            IChatLinkServices iChatLinkServices,
            IStaffService iStaffService,
            IChatNoteServices iChatNoteServices,
            IChatPinService iChatPinService,
            IUserService iUserService
            ) : base(accessor)
        {
            _iCore2Context = iCore2Context;
            _iChatService = iChatService;
            _iChatSeenService = iChatSeenService;
            _iChatMessageService = iChatMessageService;
            _iSignalRHelperService = iSignalRHelperService;
            _iChatUserService = iChatUserService;
            _iCloudCDNUploadQueueService = iCloudCDNUploadQueueService;
            _iChatEventService = iChatEventService;
            _iChatFileService = iChatFileService;
            _iChatAwaitConfirmServices = iChatAwaitConfirmServices;
            _iChatLinkServices = iChatLinkServices;
            _iStaffService = iStaffService;
            _iChatNoteServices = iChatNoteServices;
            _iChatPinService = iChatPinService;
            _iUserService = iUserService;
        }

        /// <summary>
        /// Lấy danh sách chat theo user đăng nhập
        /// </summary>
        [HttpGet("GetList")]
        [Authorize]
        public IActionResult GetList(int type)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                IEnumerable<ChatModels> data = _iChatService.GetList(currentUserID, type);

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
        /// Lấy chi tiết chat
        /// </summary>
        [HttpGet("GetDetail")]
        [Authorize]
        public IActionResult GetDetail(string chatId, int page, int pageSize)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                if (chatId == "heritage-assistant")
                {
                    chatId = _iChatService.GetIdChatAI(CurrentUser.UserID);
                }

                ChatModels dataChat = _iChatService.GetDetal(chatId);
                IEnumerable<ChatMessageModel> dataChatMessage = _iChatMessageService.GetByChatID(chatId, page, pageSize);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    dataChat = dataChat,
                    dataChatMessage = dataChatMessage
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// search tin nhắn
        /// </summary>
        [HttpGet("GetSearchMess")]
        [Authorize]
        public IActionResult GetSearchMess(string chatId, string searchKey)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                if (chatId == "heritage-assistant")
                {
                    chatId = _iChatService.GetIdChatAI(CurrentUser.UserID);
                }

                ChatModels dataChat = _iChatService.GetDetal(chatId);
                IEnumerable<ChatMessageModel> dataChatMessage = _iChatMessageService.GetSearchMess(chatId, searchKey);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    dataChat = dataChat,
                    dataChatMessage = dataChatMessage
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Lấy file, link, doc trong chat
        /// </summary>
        [HttpGet("GetAttack")]
        [Authorize]
        public IActionResult GetAttack(string chatId, int messageType)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                IEnumerable<ChatAttackModel> data = _iChatService.GetChatAttack(chatId, messageType);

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
        /// Lấy danh sách user theo chatid
        /// </summary>
        [HttpGet("GetUserByChatID")]
        [Authorize]
        public IActionResult GetUserByChatID(string chatID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                IEnumerable<ChatUserModels> data = _iChatUserService.GetUserByChatID(chatID);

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
        /// Chat
        /// </summary>
        [HttpPost("SendChat")]
        [Authorize]
        public async Task<IActionResult> SendChat([FromForm] ChatMessageCreateJS chatMessageModel)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                string newIDChatMessage = Guid.NewGuid().ToString();

                chatMessageModel.ID = newIDChatMessage;
                chatMessageModel.Avatar = _iStaffService.GetAvatarByUserID(currentUserID);
                chatMessageModel.CreatedDate = DateTime.Now;
                #region Upload chat user and create chat
                if (string.IsNullOrEmpty(chatMessageModel.ChatID))
                {
                    string newChatID = Guid.NewGuid().ToString();

                    string tokenFile = HttpContext.GetUploadFileModelToken().Token;

                    ChatModels chat = new ChatModels();
                    chat.ID = newChatID;
                    chat.Type = (int)ChatConstants.Type.Private;
                    chat.CreatedBy = currentUserID;
                    chat.IsAI = chatMessageModel.IsAI;

                    List<ChatUserJS> lstChatUser = new List<ChatUserJS>();
                    if (!string.IsNullOrEmpty(chatMessageModel.ChatUsers))
                    {
                        try
                        {
                            lstChatUser = JsonConvert.DeserializeObject<List<ChatUserJS>>(chatMessageModel.ChatUsers);
                        }
                        catch (Exception ex)
                        {
                            return BadRequest(new { status = 400, message = "Users không đúng định dạng", error = ex.Message });
                        }
                    }

                    if (lstChatUser == null || lstChatUser.Count <= 0)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.UserEmpty, headerLanguage), data: resultJs);
                    }

                    foreach (var item in lstChatUser)
                    {
                        item.ID = Guid.NewGuid().ToString();
                        item.AddBy = currentUserID;
                        item.ChatID = newChatID;
                        item.Role = (int)ChatUserConstants.Role.Member;
                    }

                    // Thêm người tạo vào danh sách chat
                    lstChatUser.Add(new ChatUserJS
                    {
                        ID = Guid.NewGuid().ToString(),
                        UserID = currentUserID,
                        Role = (int)ChatUserConstants.Role.Leader,
                        AddBy = currentUserID,
                        ChatID = newChatID
                    });

                    chatMessageModel.ChatID = _iChatEventService.CreateChat(chat, lstChatUser, null, tokenFile);

                }
                else
                {
                    ChatModels chatModels = _iChatService.GetDetal(chatMessageModel.ChatID);
                    chatMessageModel.ChatType = chatModels.Type;
                    chatMessageModel.SenderName = chatModels.LastMessageSender;

                    if (chatModels != null && string.IsNullOrEmpty(chatModels.LinkId) && !string.IsNullOrEmpty(chatMessageModel.LinkId) && chatMessageModel.LinkId != "null" && chatMessageModel.LinkId != "undefined")
                    {
                        _iChatService.UpdateLinkChat(chatModels.ID, chatMessageModel.LinkId);
                    }
                }
                #endregion

                #region Upload chat file
                List<IFormFile> files = Request.Form.Files.ToList();
                List<ChatFileModel> chatFiles = new List<ChatFileModel>();

                if (files.Count() > 0)
                {
                    try
                    {
                        string extensionFile = "";

                        for (int i = 0; i < files.Count(); i++)
                        {
                            extensionFile = Path.GetExtension(files[i].FileName);

                            if (chatMessageModel.MessageType != (int)ChatMessageConstants.MessageType.File)
                            {
                                if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionFile) != null)
                                {
                                    if (!FileUtil.CheckSizeImage(files[i]))
                                    {
                                        string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                                        return ResponseServerExtension.Failure(this, message: message);
                                    }
                                }
                                else if (Constants.EXTENSION_FILE_SOUNDS.FirstOrDefault(p => p == extensionFile) != null)
                                {
                                    if (!FileUtil.CheckSizeSound(files[i]))
                                    {
                                        string message = CheckDataMessageConstants.Global.FILE_SOUND_SIZE_MB_INVALID();

                                        return ResponseServerExtension.Failure(this, message: message);
                                    }
                                }
                                else if (Constants.EXTENSION_FILE_VIDEOS.FirstOrDefault(p => p == extensionFile) != null)
                                {
                                    if (!FileUtil.CheckSizeVideo(files[i]))
                                    {
                                        string message = CheckDataMessageConstants.Global.FILE_VIDEO_SIZE_MB_INVALID();

                                        return ResponseServerExtension.Failure(this, message: message);
                                    }
                                }
                                else if (Constants.EXTENSION_FILE_DOCUMENTS.FirstOrDefault(p => p == extensionFile) != null)
                                {
                                    if (!FileUtil.CheckSizeDocument(files[i]))
                                    {
                                        string message = CheckDataMessageConstants.Global.FILE_DOCUMENT_SIZE_MB_INVALID();

                                        return ResponseServerExtension.Failure(this, message: message);
                                    }
                                }
                                else
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
                                }
                            }

                        }

                        DateTime dateTimeNow = DateTime.Now;

                        int year = dateTimeNow.Year;
                        int month = dateTimeNow.Month;
                        int day = dateTimeNow.Day;
                        string folder = "";

                        ResponseUploadFileModel responseUploadFile = null;
                        UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();

                        for (int i = 0; i < files.Count(); i++)
                        {
                            folder = PathConstant.Chat.File.Replace("{0}", chatMessageModel.ChatID);

                            uploadFileJS.File = files[i];
                            uploadFileJS.IsPrivate = true;
                            uploadFileJS.Folder = folder;
                            responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);

                            if (responseUploadFile.Status == 200)
                            {
                                chatFiles.Add(new ChatFileModel
                                {
                                    ID = Guid.NewGuid().ToString(),
                                    ChatID = chatMessageModel.ChatID,
                                    MessageID = newIDChatMessage,
                                    File = responseUploadFile.Data.Path,
                                    FileName = responseUploadFile.Data.Name,
                                    Size = FileUtil.GetSizeMB(files[i]),
                                    Extension = FileUtil.GetExtension(files[i]),
                                    CreatedDate = DateTime.Now,
                                    CreatedBy = currentUserID,
                                });
                            }
                            else
                            {
                                return ResponseServerExtension.Failure(this, message: responseUploadFile.Message ?? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.UploadFileFailure, headerLanguage), data: resultJs);
                            }
                        }
                    }
                    catch
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.CreateFailure, headerLanguage), data: resultJs);
                    }
                }


                #endregion

                #region Upload chat link
                List<ChatLinkModel> lstChatLink = new List<ChatLinkModel>();

                if (!string.IsNullOrEmpty(chatMessageModel.ChatLinks))
                {
                    List<string> lstLink = new List<string>();
                    try
                    {
                        lstLink = JsonConvert.DeserializeObject<List<string>>(chatMessageModel.ChatLinks);
                    }
                    catch (Exception ex)
                    {
                        return BadRequest(new { status = 400, message = "Link không đúng định dạng", error = ex.Message });
                    }

                    if (lstLink == null || lstLink.Count <= 0)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.UserEmpty, headerLanguage), data: resultJs);
                    }

                    foreach (var item in lstLink)
                    {
                        lstChatLink.Add(new ChatLinkModel
                        {
                            ID = Guid.NewGuid().ToString(),
                            ChatID = chatMessageModel.ChatID,
                            MessageID = newIDChatMessage,
                            Link = item,
                            CreatedDate = DateTime.Now,
                            CreatedBy = currentUserID,
                        });
                    }
                }
                #endregion

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excuteChatMessage = _iChatMessageService.Insert(chatMessageModel, iDBTransaction);
                        bool excuteChatFile = chatFiles.Count() == 0 || _iChatFileService.CreateBatch(chatFiles, iDBTransaction);
                        bool excuteChatLink = lstChatLink.Count() == 0 || _iChatLinkServices.CreateBatch(lstChatLink, iDBTransaction);

                        if (excuteChatMessage && excuteChatFile && excuteChatLink)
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

                List<string> listUserID = _iChatUserService.GetUserIDByChatID(chatMessageModel.ChatID).ToList();
                if (chatFiles.Count() > 0)
                {
                    chatMessageModel.ChatFiles = JsonConvert.SerializeObject(chatFiles);
                }

                _iSignalRHelperService.SendChatToList(listUserID, chatMessageModel);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = chatMessageModel.ChatID;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Xem tin nhắn
        /// </summary>
        [HttpGet("SeenChat")]
        [Authorize]
        public IActionResult SeenChat(string chatId)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string currentUserID = CurrentUser.UserID;

                bool data = _iChatSeenService.InsertSeenChat(chatId, currentUserID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                if (!data)
                {
                    return ResponseServerExtension.Failure(this, message: null);
                }
                resultJs.data = null;


                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Tạo đoạn chat mới
        /// </summary>
        [HttpPost("CreateChat")]
        [Authorize]
        public async Task<IActionResult> CreateChat([FromForm] ChatCreateJS chatCreateJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                ChatModels chat = new ChatModels();
                ChatUserModels chatUserModels = new ChatUserModels();

                string chatID = Guid.NewGuid().ToString();
                string currentUserID = CurrentUser.UserID;

                chat.ID = chatID;
                chat.Name = chatCreateJS.Name;
                chat.Type = chatCreateJS.Type;
                chat.CreatedBy = currentUserID;

                List<ChatUserJS> lstChatUser = new List<ChatUserJS>();

                if (!string.IsNullOrEmpty(chatCreateJS.ChatUsers))
                {
                    try
                    {
                        lstChatUser = JsonConvert.DeserializeObject<List<ChatUserJS>>(chatCreateJS.ChatUsers);
                    }
                    catch (Exception ex)
                    {
                        return BadRequest(new { status = 400, message = "Users không đúng định dạng", error = ex.Message });
                    }
                }

                if (lstChatUser == null || lstChatUser.Count <= 0)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.UserEmpty, headerLanguage), data: resultJs);
                }


                foreach (var item in lstChatUser)
                {
                    item.ID = Guid.NewGuid().ToString();
                    item.AddBy = currentUserID;
                    item.ChatID = chatID;
                    item.Role = (int)ChatUserConstants.Role.Member;
                }

                // Thêm người tạo vào danh sách chat
                lstChatUser.Add(new ChatUserJS
                {
                    ID = Guid.NewGuid().ToString(),
                    UserID = currentUserID,
                    Role = (int)ChatUserConstants.Role.Leader,
                    AddBy = currentUserID,
                    ChatID = chatID
                });
                IFormFile avatarFile = Request.Form.Files["avatar"];

                string tokenFile = HttpContext.GetUploadFileModelToken().Token;

                _iChatEventService.CreateChat(chat, lstChatUser, avatarFile, tokenFile);
                List<string> listUserID = _iChatUserService.GetUserIDByChatID(chatID).ToList();
                listUserID.Remove(currentUserID);
                if (chatCreateJS.Type == (int)ChatConstants.Type.Group)
                {
                    string content = $"Bạn đã được thêm vào nhóm {chat.Name}";
                    NotificationCreateJS objSendNoti = new NotificationCreateJS
                    {
                        Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.ChatGroupAddMember, headerLanguage),
                        Content = content,
                        Type = (int)NotificationsConstants.Type.Chats,
                        RefID = chatID,
                        Time = DateTime.Now,
                        From = CurrentUser.UserID,
                        To = null
                    };
                    // Gửi thông báo
                    _iSignalRHelperService.SendPushNotification(listUserID, objSendNoti);
                }

                //try
                //{
                //    ResponseUploadFileModel responseUploadFile = null;
                //    UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();

                //    IFormFile avatarFile = Request.Form.Files["avatar"];

                //    if (avatarFile != null)
                //    {

                //        if (!FileUtil.CheckSizeImage(avatarFile))
                //        {
                //            string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                //            return ResponseServerExtension.Failure(this, message: message);
                //        }

                //        if (!FileUtil.CheckValidImage(avatarFile))
                //        {
                //            string message = CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_INVALID();

                //            return ResponseServerExtension.Failure(this, message: message);
                //        }

                //        string folder = PathConstant.Chat.Avatar.Replace("{0}", chatID);

                //        uploadFileJS.File = avatarFile;
                //        uploadFileJS.IsPrivate = false;
                //        uploadFileJS.Folder = folder;

                //        responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);

                //        if (responseUploadFile.Status == 200)
                //        {
                //            //staffFiles.Add
                //            //(
                //            //new StaffFileModel
                //            //{
                //            //    ID = Guid.NewGuid().ToString(),
                //            //    StaffID = staffId,
                //            //    File = responseUploadFile.Data.Path,
                //            //    FileName = responseUploadFile.Data.Name,
                //            //    Size = FileUtil.GetSizeMB(avatarFile),
                //            //    Extension = FileUtil.GetExtension(avatarFile),
                //            //    CreatedBy = CurrentUser.UserID,
                //            //    Type = (int)FileUtil.GetFileType(FileUtil.GetExtension(avatarFile)),
                //            //    TypeFile = (int)StaffConstants.TypeFile.Avatar
                //            //});

                //            chat.Avatar = responseUploadFile.Data.Path;
                //        }
                //        else
                //        {
                //            return ResponseServerExtension.Failure(this, message: responseUploadFile.Message ?? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.UploadFileFailure, headerLanguage), data: resultJs);
                //        }
                //    }
                //}
                //catch
                //{
                //    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyAvatarFile, headerLanguage));
                //}


                //using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                //{
                //    try
                //    {
                //        string idChat = _iChatService.Create(chat, iDBTransaction);
                //        bool excuteChatUser = _iChatUserService.CreateBatch(lstChatUser, iDBTransaction);

                //        if (!string.IsNullOrEmpty(idChat) && excuteChatUser)
                //        {
                //            iDBTransaction.Commit();
                //        }
                //        else
                //        {
                //            iDBTransaction.Rollback();
                //            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.UpdateFailure, headerLanguage), data: resultJs);
                //        }
                //    }
                //    catch (Exception ex)
                //    {
                //        iDBTransaction.Rollback();
                //        return ResponseServerExtension.Failure(this, message: ex.ToString());
                //    }
                //}

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = chatID;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Sửa tên nhóm
        /// </summary>
        [HttpGet("UpdateChatName")]
        [Authorize]
        public IActionResult UpdateChatName(string chatID, string newName)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string currentUserID = CurrentUser.UserID;

                ChatMessageCreateJS chatMessageCreateJS = new ChatMessageCreateJS();
                chatMessageCreateJS.ID = Guid.NewGuid().ToString();
                chatMessageCreateJS.ChatID = chatID;
                chatMessageCreateJS.MessageType = (int)ChatMessageConstants.MessageType.Event;
                chatMessageCreateJS.Content = currentUser.FullName + " đã đổi tên nhóm thành " + newName;
                chatMessageCreateJS.SenderID = currentUserID;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool update = _iChatService.UpdateChatName(chatID, newName, iDBTransaction);

                        bool excucteInsertEvent = _iChatMessageService.Insert(chatMessageCreateJS, iDBTransaction);

                        if (update && excucteInsertEvent)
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
                string fullName = _iUserService.Get(currentUserID).FullName;
                string content = $" {fullName} Đã đổi tên nhóm thành {newName}";
                NotificationCreateJS objSendNoti = new NotificationCreateJS
                {
                    Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.ChatGroupAddMember, headerLanguage),
                    Content = content,
                    Type = (int)NotificationsConstants.Type.Chats,
                    RefID = chatID,
                    Time = DateTime.Now,
                    From = CurrentUser.UserID,
                    To = null
                };
                // Gửi thông báo
                _iSignalRHelperService.SendPushNotification(listUserID, objSendNoti);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;


                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Thêm thành viên vào nhóm
        /// </summary>
        [HttpPost("InsertMember")]
        [Authorize]
        public IActionResult InsertMember([FromForm] InsertMemberJS insertMemberJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<ChatAwaitConfirmModel> lstChatAwaitConfirm = new List<ChatAwaitConfirmModel>();

                string currentUserID = CurrentUser.UserID;

                ChatUserModels chatUserModels = _iChatUserService.GetDetailByChatIDUserID(insertMemberJS.chatID, currentUserID);

                bool isNotMember = chatUserModels == null || chatUserModels.Role != (int)ChatUserConstants.Role.Member;

                List<ChatUserJS> chatUserJs = new List<ChatUserJS>();
                List<ChatMessageCreateJS> lstChatMessageCreateJS = new List<ChatMessageCreateJS>();

                List<string> listUserID = _iChatUserService.GetUserIDByChatID(insertMemberJS.chatID).ToList();

                if (isNotMember)
                {
                    foreach (var item in insertMemberJS.userIDs)
                    {
                        chatUserJs.Add(new ChatUserJS
                        {
                            ID = Guid.NewGuid().ToString(),
                            UserID = item,
                            Role = (int)ChatUserConstants.Role.Member,
                            AddBy = CurrentUser.UserID,
                            ChatID = insertMemberJS.chatID
                        });

                        listUserID.Add(item);
                        listUserID.Remove(currentUserID);
                        lstChatMessageCreateJS.Add(new ChatMessageCreateJS
                        {
                            ID = Guid.NewGuid().ToString(),
                            SenderID = currentUserID,
                            MessageType = (int)ChatMessageConstants.MessageType.Event,
                            Content = "{" + item + "}" + " đã được thêm vào nhóm",
                            ChatID = insertMemberJS.chatID
                        });
                        UserModel users = _iChatService.GetUserName(item);
                        string content = $"{users.FullName} đã được thêm vào nhóm";
                        NotificationCreateJS objSendNoti = new NotificationCreateJS
                        {
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.ChatGroupAddMember, headerLanguage),
                            Content = content,
                            Type = (int)NotificationsConstants.Type.Chats,
                            RefID = insertMemberJS.chatID,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null
                        };

                        // Gửi thông báo
                        _iSignalRHelperService.SendPushNotification(listUserID, objSendNoti);
                    }

                    _iSignalRHelperService.SendChatToList(listUserID, lstChatMessageCreateJS);


                }
                else
                {
                    foreach (var item in insertMemberJS.userIDs)
                    {
                        lstChatAwaitConfirm.Add(new ChatAwaitConfirmModel
                        {
                            ChatID = insertMemberJS.chatID,
                            Status = (int)ChatAwaitConfirmConstants.Status.Waiting,
                            CreatedBy = currentUserID,
                            UserID = item
                        });
                        ChatMessageCreateJS chatMessageCreateJS = new ChatMessageCreateJS();
                        chatMessageCreateJS.ID = Guid.NewGuid().ToString();
                        chatMessageCreateJS.MessageType = (int)ChatMessageConstants.MessageType.Event;
                        chatMessageCreateJS.SenderID = currentUserID;
                        _iSignalRHelperService.SendChatToList(listUserID, chatMessageCreateJS);
                    }
                }
                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excute = isNotMember || _iChatAwaitConfirmServices.CreateBatch(lstChatAwaitConfirm, iDBTransaction);
                        bool excuteChatUser = chatUserJs.Count() == 0 || _iChatUserService.CreateBatch(chatUserJs, iDBTransaction);
                        bool excuteCreateMessage = lstChatMessageCreateJS.Count() == 0 || _iChatMessageService.CreateBatch(lstChatMessageCreateJS, iDBTransaction);

                        if (excute && excuteChatUser && excuteCreateMessage)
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

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Danh sách thành viên chờ duyệt
        /// </summary>
        [HttpGet("ListUserWaitConfirm")]
        [Authorize]
        public IActionResult ListUserWaitConfirm(string chatID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                IEnumerable<ChatAwaitConfirmModel> lstChatAwaitConfirm = _iChatAwaitConfirmServices.GetAwaitConfirmByChatId(chatID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = lstChatAwaitConfirm;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Duyệt thành viên vào nhóm
        /// </summary>
        [HttpGet("ConfirmUserJoinGroup")]
        [Authorize]
        public IActionResult ConfirmUserJoinGroup(string chatAwaitConfrimID, int status)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                List<ChatUserJS> chatUserJs = new List<ChatUserJS>();

                ChatAwaitConfirmModel chatAwaitConfirmModel = _iChatAwaitConfirmServices.GetDetail(chatAwaitConfrimID);

                ChatMessageCreateJS chatMessageCreateJS = new ChatMessageCreateJS();


                if (status == (int)ChatAwaitConfirmConstants.Status.Accepted)
                {
                    chatUserJs.Add(new ChatUserJS
                    {
                        ID = Guid.NewGuid().ToString(),
                        UserID = chatAwaitConfirmModel.UserID,
                        Role = (int)ChatUserConstants.Role.Member,
                        AddBy = CurrentUser.UserID,
                        ChatID = chatAwaitConfirmModel.ChatID
                    });

                    chatMessageCreateJS.ID = Guid.NewGuid().ToString();
                    chatMessageCreateJS.ChatID = chatAwaitConfirmModel.ChatID;
                    chatMessageCreateJS.MessageType = (int)ChatMessageConstants.MessageType.Event;
                    chatMessageCreateJS.Content = "{" + chatAwaitConfirmModel.UserID + "}" + " đã được thêm vào nhóm";
                    chatMessageCreateJS.SenderID = currentUserID;

                }

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excuteChatAwaitConfirm = _iChatAwaitConfirmServices.ConfirmJoinGroup(chatAwaitConfrimID, status, iDBTransaction);

                        bool excuteChatUser = chatUserJs.Count() == 0 || _iChatUserService.CreateBatch(chatUserJs, iDBTransaction);

                        bool excucteInsertEvent = _iChatMessageService.Insert(chatMessageCreateJS, iDBTransaction);

                        if (excuteChatAwaitConfirm && excuteChatUser && excucteInsertEvent)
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
                UserModel users = _iChatService.GetUserName(chatAwaitConfirmModel.UserID);
                ChatModels chatModels = _iChatService.GetChatName(chatAwaitConfirmModel.ChatID);
                List<string> listUserID = _iChatUserService.GetUserIDByChatID(chatMessageCreateJS.ChatID).ToList();
                listUserID.Add(chatAwaitConfirmModel.UserID);
                listUserID.Remove(currentUserID);
                _iSignalRHelperService.SendChatToList(listUserID, chatMessageCreateJS);
                string content = $"{users.FullName} đã được thêm vào nhóm {chatModels.Name}";
                NotificationCreateJS objSendNoti = new NotificationCreateJS
                {
                    Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.ChatGroupAddMember, headerLanguage),
                    Content = content,
                    Type = (int)NotificationsConstants.Type.Chats,
                    RefID = chatAwaitConfirmModel.ChatID,
                    Time = DateTime.Now,
                    From = CurrentUser.UserID,
                    To = null
                };

                // Gửi thông báo
                _iSignalRHelperService.SendPushNotification(listUserID, objSendNoti);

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
        /// Chọn phó nhóm
        /// </summary>
        [HttpGet("ChooseSubLeader")]
        [Authorize]
        public IActionResult ChooseSubLeader(string chatID, string userID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string currentUserID = CurrentUser.UserID;

                ChatMessageCreateJS chatMessageCreate_LeaderJS = new ChatMessageCreateJS();
                chatMessageCreate_LeaderJS.ID = Guid.NewGuid().ToString();
                chatMessageCreate_LeaderJS.ChatID = chatID;
                chatMessageCreate_LeaderJS.MessageType = (int)ChatMessageConstants.MessageType.Event;
                chatMessageCreate_LeaderJS.Content = currentUser.FullName + " đã bổ nhiệm" + "{" + userID + "}" + " thành phó nhóm";
                chatMessageCreate_LeaderJS.SenderID = currentUserID;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool update = _iChatUserService.ChooseRoleGroup(chatID, userID, (int)ChatUserConstants.Role.ViceLeader, iDBTransaction);
                        bool excucteInsertEvent_Leader = _iChatMessageService.Insert(chatMessageCreate_LeaderJS, iDBTransaction);

                        if (update && excucteInsertEvent_Leader)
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

                List<string> listUserID = _iChatUserService.GetUserIDByChatID(chatMessageCreate_LeaderJS.ChatID).ToList();

                _iSignalRHelperService.SendChatToList(listUserID, chatMessageCreate_LeaderJS);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Chọn trưởng nhóm
        /// </summary>
        [HttpGet("ChooseLeader")]
        [Authorize]
        public IActionResult ChooseLeader(string chatID, string userID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string currentUserID = CurrentUser.UserID;

                ChatMessageCreateJS chatMessageCreate_LeaderJS = new ChatMessageCreateJS();
                chatMessageCreate_LeaderJS.ID = Guid.NewGuid().ToString();
                chatMessageCreate_LeaderJS.ChatID = chatID;
                chatMessageCreate_LeaderJS.MessageType = (int)ChatMessageConstants.MessageType.Event;
                chatMessageCreate_LeaderJS.Content = currentUser.FullName + " đã bổ nhiệm" + "{" + userID + "}" + " thành trưởng nhóm mới";
                chatMessageCreate_LeaderJS.SenderID = currentUserID;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool update = _iChatUserService.ChooseRoleGroup(chatID, userID, (int)ChatUserConstants.Role.Leader, iDBTransaction);
                        bool excucteInsertEvent_Leader = _iChatMessageService.Insert(chatMessageCreate_LeaderJS, iDBTransaction);

                        if (update && excucteInsertEvent_Leader)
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

                List<string> listUserID = _iChatUserService.GetUserIDByChatID(chatMessageCreate_LeaderJS.ChatID).ToList();

                _iSignalRHelperService.SendChatToList(listUserID, chatMessageCreate_LeaderJS);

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
        /// Rời nhóm
        /// </summary>
        [HttpGet("LeaveGroup")]
        [Authorize]
        public IActionResult LeaveGroup(string chatID, string userID = null)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                ChatUserModels chatUserModels = _iChatUserService.GetDetailByChatIDUserID(chatID, currentUserID);

                UserModel currentUser = _iUserService.GetUserCurrent2();

                bool isLeader = chatUserModels != null && chatUserModels.Role == (int)ChatUserConstants.Role.Leader;

                ChatMessageCreateJS chatMessageCreateJS = new ChatMessageCreateJS();
                chatMessageCreateJS.ID = Guid.NewGuid().ToString();
                chatMessageCreateJS.ChatID = chatID;
                chatMessageCreateJS.MessageType = (int)ChatMessageConstants.MessageType.Event;
                chatMessageCreateJS.Content = currentUser.FullName + " đã rời nhóm";
                chatMessageCreateJS.SenderID = currentUserID;

                ChatMessageCreateJS chatMessageCreate_LeaderJS = new ChatMessageCreateJS();
                if (isLeader)
                {
                    chatMessageCreate_LeaderJS.ID = Guid.NewGuid().ToString();
                    chatMessageCreate_LeaderJS.ChatID = chatID;
                    chatMessageCreate_LeaderJS.MessageType = (int)ChatMessageConstants.MessageType.Event;
                    chatMessageCreate_LeaderJS.Content = currentUser.FullName + " đã bổ nhiệm" + "{" + userID + "}" + " thành trưởng nhóm mới";
                    chatMessageCreate_LeaderJS.SenderID = currentUserID;
                }

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excuteLeaveGroup = _iChatUserService.LeaveGroup(chatID, currentUserID, iDBTransaction);
                        bool excuteChooseLeader = !isLeader || _iChatUserService.ChooseRoleGroup(chatID, userID, (int)ChatUserConstants.Role.Leader, iDBTransaction);
                        bool excucteInsertEvent = _iChatMessageService.Insert(chatMessageCreateJS, iDBTransaction);
                        bool excucteInsertEvent_Leader = !isLeader || _iChatMessageService.Insert(chatMessageCreate_LeaderJS, iDBTransaction);

                        if (excuteLeaveGroup && excuteChooseLeader && excucteInsertEvent && excucteInsertEvent_Leader)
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

                if (isLeader)
                {
                    _iSignalRHelperService.SendChatToList(listUserID, chatMessageCreate_LeaderJS);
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
        /// Xóa khỏi nhóm
        /// </summary>
        [HttpGet("RemoveFromGroup")]
        [Authorize]
        public IActionResult RemoveFromGroup(string chatID, string userID = null)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string currentUserID = CurrentUser.UserID;

                ChatMessageCreateJS chatMessageCreateJS = new ChatMessageCreateJS();
                chatMessageCreateJS.ID = Guid.NewGuid().ToString();
                chatMessageCreateJS.ChatID = chatID;
                chatMessageCreateJS.MessageType = (int)ChatMessageConstants.MessageType.Event;
                chatMessageCreateJS.Content = currentUser.FullName + " đã xoá" + "{" + userID + "}" + " khỏi nhóm";
                chatMessageCreateJS.SenderID = currentUserID;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excuteRemoveFromGroup = _iChatUserService.LeaveGroup(chatID, userID, iDBTransaction);
                        bool excucteInsertEvent = _iChatMessageService.Insert(chatMessageCreateJS, iDBTransaction);

                        if (excuteRemoveFromGroup && excucteInsertEvent)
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
        /// Thu hồi tin nhắn
        /// </summary>
        [HttpGet("UnSend")]
        [Authorize]
        public IActionResult UnSend(string messageID)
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
                        bool excuteUnsend = _iChatMessageService.UnsendMessage(messageID, currentUserID, iDBTransaction);

                        if (excuteUnsend)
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

                ChatMessageCreateJS chatMessageCreateJS = new ChatMessageCreateJS();

                ChatModels chatModels = _iChatMessageService.GetChatModelsByID(messageID);

                chatMessageCreateJS.MessageType = (int)ChatMessageConstants.MessageType.Unsend;
                chatMessageCreateJS.ID = messageID;
                chatMessageCreateJS.ChatID = chatModels.ID;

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
        /// Ghim tin nhắn
        /// </summary>
        [HttpGet("PinMess")]
        [Authorize]
        public IActionResult Pin(string messageID)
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
                        bool excuteUnsend = _iChatMessageService.PinMessage(messageID, currentUserID, iDBTransaction);

                        if (excuteUnsend)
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
                ChatMessageCreateJS chatMessageCreateJS = new ChatMessageCreateJS();

                ChatModels chatModels = _iChatMessageService.GetChatModelsByID(messageID);

                chatMessageCreateJS.MessageType = (int)ChatMessageConstants.MessageType.Pin;
                chatMessageCreateJS.ID = messageID;
                chatMessageCreateJS.ChatID = chatModels.ID;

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
        /// Giải tán nhóm
        /// </summary>
        [HttpGet("RemoveGroup")]
        [Authorize]
        public IActionResult RemoveGroup(string chatID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string currentUserID = CurrentUser.UserID;

                ChatMessageCreateJS chatMessageCreateJS = new ChatMessageCreateJS();
                chatMessageCreateJS.ID = Guid.NewGuid().ToString();
                chatMessageCreateJS.ChatID = chatID;
                chatMessageCreateJS.MessageType = (int)ChatMessageConstants.MessageType.Event;
                chatMessageCreateJS.Content = currentUser.FullName + " đã giải tán nhóm";
                chatMessageCreateJS.SenderID = currentUserID;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excuteRemoveGroup = _iChatService.RemoveGroup(chatID, iDBTransaction);
                        bool excucteInsertEvent = _iChatMessageService.Insert(chatMessageCreateJS, iDBTransaction);

                        if (excuteRemoveGroup && excucteInsertEvent)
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
                ChatModels chats = _iChatService.GetChatName(chatID);
                List<string> listUserID = _iChatUserService.GetUserIDByChatID(chatMessageCreateJS.ChatID).ToList();
                listUserID.Remove(currentUserID);
                string content = $"Trưởng nhóm đã giải tán nhóm {chats.Name}";
                NotificationCreateJS objSendNoti = new NotificationCreateJS
                {
                    Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.ChatGroupAddMember, headerLanguage),
                    Content = content,
                    Type = (int)NotificationsConstants.Type.Chats,
                    RefID = chatID,
                    Time = DateTime.Now,
                    From = CurrentUser.UserID,
                    To = null
                };

                // Gửi thông báo
                _iSignalRHelperService.SendPushNotification(listUserID, objSendNoti);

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
        /// Lấy tin nhắn ghim
        /// </summary>
        [HttpGet("GetMessPin")]
        [Authorize]
        public IActionResult GetMessPin(string chatId)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                ChatModels dataChat = _iChatService.GetDetal(chatId);
                IEnumerable<ChatMessageModel> dataChatMessage = _iChatMessageService.GetMessPin(chatId);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    dataChat = dataChat,
                    dataChatMessage = dataChatMessage
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Bỏ Ghim tin nhắn
        /// </summary>
        [HttpPost("UnpinMess")]
        [Authorize]
        public IActionResult UnPin([FromBody] UnPinMess unpin)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                // ✅ Lấy chatID để gửi SignalR sau này
                string chatID = null;
                if (unpin.messageID?.Any() == true)
                {
                    ChatModels chatModels = _iChatMessageService.GetChatModelsByID(unpin.messageID.First());
                    chatID = chatModels?.ID;
                }

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excuteUnsend = _iChatMessageService.UnPinMess(unpin.messageID, iDBTransaction);
                        bool excuteUnsendNote = _iChatNoteServices.UnPinNote(unpin.eventID, iDBTransaction);

                        if (excuteUnsend || excuteUnsendNote)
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

                // ✅ Thêm SignalR để thông báo cho tất cả user trong chat
                if (!string.IsNullOrEmpty(chatID))
                {
                    List<string> listUserID = _iChatUserService.GetUserIDByChatID(chatID).ToList();
                    string fullName = _iUserService.Get(currentUserID).FullName;
                    // Tạo message object để gửi qua SignalR
                    ChatMessageCreateJS chatMessageCreateJS = new ChatMessageCreateJS
                    {
                        MessageType = (int)ChatMessageConstants.MessageType.Unpin,
                        ChatID = chatID,
                        SenderID = currentUserID,
                        Content = fullName + " đã bỏ ghim tin nhắn ",
                        ID = unpin.messageID?.FirstOrDefault() ?? unpin.eventID?.FirstOrDefault()
                    };

                    // Gửi thông báo qua SignalR
                    _iSignalRHelperService.SendChatToList(listUserID, chatMessageCreateJS);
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
        /// Ghim hoặc bỏ ghim hội thoại
        /// </summary>
        [HttpGet("PinOrUnPinChat")]
        [Authorize]
        public IActionResult PinOrUnPinChat(string chatID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                ChatPinModel chatPinModel = _iChatPinService.GetChatPinByUserID(chatID, currentUserID);

                bool isNewPin = chatPinModel == null;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excutePinChat = !isNewPin || _iChatPinService.Create(chatID, currentUserID, iDBTransaction);

                        bool excuteUnPinChat = isNewPin || _iChatPinService.Delete(chatPinModel.ID, iDBTransaction);

                        if (excutePinChat && excuteUnPinChat)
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

        [HttpGet("GetUserIDAdmin")]
        [Authorize]
        public IActionResult GetUserIDAdmin()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                string adminID = _iUserService.GetUserIdAdmin();

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = adminID;


                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
    }
}
