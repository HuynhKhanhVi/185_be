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
    public interface ITemplateService : IEntityService<TemplateModel>
    {
        TemplateModel GetTemplateByType(string typr);
    }

    public class TemplateService : EntityService<TemplateModel>, ITemplateService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public TemplateService() { }

        public TemplateService(IDbConnection db) : base(db) { }

        public TemplateService(ICacheService iCacheService, ICore2Context iCore2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
        }

        public TemplateModel GetTemplateByType(string type)
        {
            return _iCore2Context.Query<TemplateModel>("SELECT ID, [Content] FROM Templates WHERE [Type] = @Type AND ISNULL(IsDeleted, 0) = 0", new
            {
                Type = type
            }).FirstOrDefault();
        }
    }
}
