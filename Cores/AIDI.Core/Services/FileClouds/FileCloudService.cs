using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Xml.Linq;
using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.Model.Databases.FileClouds;
using AIDI.Model.Databases.FileData;
using AIDI.Model.Databases.Files;
using AIDI.Model.Databases.Folders;
using AIDI.Model.Databases.Organizations;
using AIDI.Model.Databases.Staffs;
using AIDI.Model.Systems.Permissions;
using AIDI.Model.Systems.UserConcurrentlies;
using AIDI.ViewModel.Staffs;
using Dapper;
using Google.Protobuf.WellKnownTypes;
using static AIDI.Define.ConfigConstants;

namespace AIDI.Core.Services.FileClouds
{
    public interface IFileCloudService : IEntityService<FileCloudModel>
    {
        FileCloudModel GetByServerName(string serverName);

        bool UploadCurrentSizeOnDisk(string serverName, long size);
    }
    public class FileCloudService : EntityService<FileCloudModel>, IFileCloudService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public FileCloudService() { }

        public FileCloudService(IDbConnection db) : base(db) { }

        public FileCloudService(ICacheService iCacheService, ICore2Context iCore2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
        }

        public FileCloudModel GetByServerName(string serverName)
        {
            FileCloudModel fileCloud = _connection.Query<FileCloudModel>("SELECT * FROM FileClouds WHERE ServerName = @ServerName AND ISNULL(IsDeleted, 0) = 0", new
            {
                ServerName = serverName
            }).FirstOrDefault();

            return fileCloud;
        }

        public bool UploadCurrentSizeOnDisk(string serverName, long size)
        {
            int execute = _connection.Execute("UPDATE FileClouds SET [CurrentSizeOnDisk] = [CurrentSizeOnDisk] + @Size WHERE ServerName = @ServerName", new
            {
                ServerName = serverName,
                Size = size
            });

            return execute > 0 ? true : false;
        }
    }
}
