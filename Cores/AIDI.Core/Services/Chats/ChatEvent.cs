using AIDI.Core.CloudCDNs;
using AIDI.Core.Services.Chats;
using AIDI.Core.Services.ChatUser;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Chats;
using AIDI.JS.CloudCDNs;
using AIDI.Model.Databases.Chat;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System;

public interface IChatEventService
{
    string CreateChat(ChatModels chat, List<ChatUserJS> chatUsers, IFormFile? avatarFile = null, string tokenFile = null);
}
public class ChatEventService : IChatEventService
{
    private readonly IChatService _iChatService;
    private readonly IChatUserService _iChatUserService;
    private readonly ICloudCDNUploadQueueService _iCloudCDNUploadQueueService;
    private readonly ICore2Context _iCore2Context;

    public ChatEventService(
        IChatService iChatService,
        IChatUserService iChatUserService,
        ICloudCDNUploadQueueService cloudCDN,
        ICore2Context core2Context)
    {
        _iChatService = iChatService;
        _iChatUserService = iChatUserService;
        _iCloudCDNUploadQueueService = cloudCDN;
        _iCore2Context = core2Context;
    }

    public string CreateChat(ChatModels chat, List<ChatUserJS> chatUsers, IFormFile? avatarFile = null, string tokenFile = null)
    {
        using var tran = _iCore2Context.BeginTransaction();
        try
        {
            // Upload avatar nếu có
            if (avatarFile != null)
            {
                UploadFileJS uploadFileJS = new UploadFileJS
                {
                    File = avatarFile,
                    IsPrivate = false,
                    Folder = PathConstant.Chat.Avatar.Replace("{0}", chat.ID),
                    Token = tokenFile
                };

                var responseUploadFile = _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS).Result;
                if (responseUploadFile.Status == 200)
                {
                    chat.Avatar = responseUploadFile.Data.Path;
                }
                else
                {
                    throw new Exception(responseUploadFile.Message ?? "Upload avatar failed");
                }
            }
            else
            {
                chat.Avatar = null;
            }

            // Insert DB
            string idChat = _iChatService.Create(chat, tran);
            bool success = _iChatUserService.CreateBatch(chatUsers, tran);

            if (string.IsNullOrEmpty(idChat) || !success)
            {
                tran.Rollback();
                throw new Exception("Create chat failed");
            }

            tran.Commit();
            return idChat;
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }
}
