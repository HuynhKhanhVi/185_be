using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.Model.Databases.AssetFiles;
using AIDI.Model.Databases.Assets;
using AIDI.Model.Databases.Calendars;
using AIDI.Model.Databases.Districts;
using AIDI.Model.Databases.FileData;
using AIDI.Model.Databases.Folders;
using AIDI.Model.Databases.Provinces;
using AIDI.Model.Systems.Permissions;
using AIDI.Model.Systems.UserConcurrentlies;
using Dapper;

namespace AIDI.Core.Services.Assets
{
    public interface IAssetFileService : IEntityService<AssetFileModel>
    {
        bool Create(List<AssetFileModel> assetFiles);

        bool Deletes(List<string> ids);
    }

    public class AssetFileService : EntityService<AssetFileModel>, IAssetFileService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public AssetFileService() { }

        public AssetFileService(IDbConnection db) : base(db) { }

        public AssetFileService(ICacheService iCacheService, ICore2Context iCore2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
        }

        public bool Create(List<AssetFileModel> assetFiles)
        {
            int count = 0;

            for (int i = 0; i < assetFiles.Count; i++)
            {
                if (!string.IsNullOrEmpty(_iCore2Context.Insert<AssetFileModel>(assetFiles[i])))
                {
                    count++;
                }
            }

            return count == assetFiles.Count ? true : false;
        }

        public bool Deletes(List<string> ids)
        {
            int execute = _connection.Execute($"UPDATE AssetFiles SET IsDeleted = 1 WHERE ID IN ({string.Join(", ", ids)})", new
            {
                
            });

            return execute == ids.Count ? true : false;
        }
    }
}
