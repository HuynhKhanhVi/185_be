using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Printing;
using System.Linq;
using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.Model.Databases.FileData;
using AIDI.Model.Databases.FileShares;
using AIDI.Model.Databases.Folders;
using AIDI.Model.Databases.Staffs;
using AIDI.Model.Systems.Permissions;
using AIDI.Model.Systems.UserConcurrentlies;
using AIDI.ViewModel.Staffs;
using Dapper;
using static AIDI.Define.ConfigConstants;

namespace AIDI.Core.Services.Folders
{
    public interface IFileShareService : IEntityService<FileShareModel>
    {
        bool Create(List<FileShareModel> fileShares);
    }
    public class FileShareService : EntityService<FileShareModel>, IFileShareService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public FileShareService() { }

        public FileShareService(IDbConnection db) : base(db) { }

        public FileShareService(ICacheService iCacheService, ICore2Context iCore2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
        }

        public bool Create(List<FileShareModel> fileShares)
        {
            int count = 0;

            for (int i = 0; i < fileShares.Count; i++)
            {
                if (!string.IsNullOrEmpty(_iCore2Context.Insert<FileShareModel>(fileShares[i])))
                {
                    count++;
                }
            }

            return count == fileShares.Count ? true : false;
        }
    }
}
