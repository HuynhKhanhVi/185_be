using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.Model.Databases.Folders;
using AIDI.Model.Databases.SendCodes;
using AIDI.Model.Databases.Staffs;
using AIDI.Model.Databases.Templates;
using AIDI.Model.Systems.Permissions;
using AIDI.Model.Systems.UserConcurrentlies;
using AIDI.ViewModel.Staffs;
using Dapper;
using static AIDI.Define.ConfigConstants;

namespace AIDI.Core.Services.Folders
{
    public interface ISendCodeService : IEntityService<SendCodeModel>
    {
        string SendCodeGmailDeleteFolder(string folderId, string userId);
    }

    public class SendCodeService : EntityService<SendCodeModel>, ISendCodeService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;
        private readonly ITemplateService _iTemplateService;

        public SendCodeService() { }

        public SendCodeService(IDbConnection db) : base(db) { }

        public SendCodeService(ICacheService iCacheService, ICore2Context iCore2Context, ITemplateService iTemplateService)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
            _iTemplateService = iTemplateService;
        }

        public string SendCodeGmailDeleteFolder(string folderId, string userId)
        {
            string id = Guid.NewGuid().ToString();

            TemplateModel template = _iTemplateService.GetTemplateByType(TemplateConstants.Types.DeleteFolder);

            string code = StringHelper.GenerateGmailCode(ConfigConstants.SendCode.LengthGmailCodeDeleteFolder);

            DateTime currentDateTime = DateTime.Now;

            int execute = _iCore2Context.Execute("INSERT INTO SendCodes (ID, Code, DataID, TemplateID, SendDate, [Type], CreatedDate, CreatedBy) VALUES (@ID, @Code, @DataID, @TemplateID, @SendDate, @Type, @CreatedDate, @CreatedBy)", new
            {
                ID = id,
                Code = code,
                TemplateID = template.ID,
                DataID = folderId,
                SendDate = currentDateTime,
                Type = SendCodeConstants.Types.DeleteFolder,
                CreatedDate = currentDateTime,
                CreatedBy = userId
            });

            if (execute == 0)
            {
                return "";
            }

            return id;
        }
    }
}
