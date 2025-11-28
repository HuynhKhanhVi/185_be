using AIDI.Core.Caches;
using AIDI.Core.SendEmails;
using AIDI.Core.Services.LogSendEmails;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.SendEmails;
using AIDI.Model.Config;
using AIDI.Model.Databases.Templates;
using AIDI.Model.Databases.TemplateSendEmails;
using AIDI.Model.Systems.SendEmails;
using AIDI.Model.Systems.TemplateSendEmails;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.TemplateEmails
{
    public interface ITemplateSendEmailService : IEntityService<TemplateSendEmailModel>
    {
        TemplateSendEmailModel GetTemplateByKey(string key);

        string FormatTemplateContent<T>(string templateContent, T model);
        
        Task<ResponseSendEmailModel> SendShareFolder(string token, List<string> tos, ShareFolderModel shareFolderModel);

        string GenerateLinkShareFolder(string id);
    }

    public class TemplateSendEmailService : EntityService<TemplateSendEmailModel>, ITemplateSendEmailService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;
        private readonly ISendEmailQueueService _iSendEmailQueueService;
        private readonly ILogSendEmailService _iLogSendEmailService;
        private readonly IAppSettings _iAppSetting;

        public TemplateSendEmailService() { }

        public TemplateSendEmailService(IDbConnection db) : base(db) { }

        public TemplateSendEmailService(ICacheService iCacheService, ICore2Context iCore2Context, ISendEmailQueueService iSendEmailQueueService, ILogSendEmailService iLogSendEmailService, IAppSettings iAppSetting)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
            _iSendEmailQueueService = iSendEmailQueueService;
            _iLogSendEmailService = iLogSendEmailService;
            _iAppSetting = iAppSetting;
        }

        public TemplateSendEmailModel GetTemplateByKey(string key)
        {
            return _iCore2Context.Query<TemplateSendEmailModel>("SELECT * FROM TemplateSendEmails WHERE [Key] = @Key AND ISNULL(IsDeleted, 0) = 0", new
            {
                Key = key
            }).FirstOrDefault();
        }

        public string FormatTemplateContent<T>(string templateContent, T model)
        {
            string result = templateContent;

            object propertyValue = null;

            foreach (PropertyInfo propertyInfo in model.GetType().GetProperties())
            {
                propertyValue = propertyInfo.GetValue(model);

                result = result.Replace(TemplateSendEmailConstants.FormatTemplateVariable(propertyInfo.Name), propertyValue != null ? propertyValue.ToString() : "");
            }

            return result;
        }

        public async Task<ResponseSendEmailModel> SendShareFolder(string token, List<string> tos, ShareFolderModel shareFolderModel)
        {
            ResponseSendEmailModel responseSendEmail = null;

            TemplateSendEmailModel templateSendEmail = GetTemplateByKey(TemplateSendEmailConstants.Keys.ShareFolder);

            if (templateSendEmail != null)
            {
                string subject = templateSendEmail.Subject;
                string templateSendEmailShareFolder = FormatTemplateContent<ShareFolderModel>(templateSendEmail.Content, shareFolderModel);

                SendEmailJS sendEmailJS = new SendEmailJS();

                sendEmailJS.Token = token;

                sendEmailJS.Subject = subject;
                sendEmailJS.IsBodyHTML = true;
                sendEmailJS.Content = templateSendEmailShareFolder;
                sendEmailJS.Tos = tos;
                sendEmailJS.IsPostFile = false;
                sendEmailJS.TemplateSendEmailID = templateSendEmail.Key;

                responseSendEmail = await _iSendEmailQueueService.QueueSendEmailTask(sendEmailJS);
            }

            return responseSendEmail;
        }

        public string GenerateLinkShareFolder(string id)
        {
            return _iAppSetting.UrlCMS + $"/media/share-folder?id={id}";
        }
    }
}
