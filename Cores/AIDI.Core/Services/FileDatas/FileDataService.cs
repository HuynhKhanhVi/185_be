using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.Model.Databases.FileData;
using AIDI.Model.Databases.Files;
using AIDI.Model.Databases.Folders;
using AIDI.Model.Databases.Organizations;
using AIDI.Model.Databases.Staffs;
using AIDI.Model.Systems.Permissions;
using AIDI.Model.Systems.UserConcurrentlies;
using AIDI.ViewModel.Staffs;
using Dapper;
using Dapper.Contrib.Extensions;
using Google.Protobuf.WellKnownTypes;
using static AIDI.Define.ConfigConstants;

namespace AIDI.Core.Services.Folders
{
    public interface IFileDataService : IEntityService<FileDataModel>
    {
        List<FileDataModel> Gets(string fileId);

        FileDataModel Get(string id);

        bool Create(List<FileDataModel> fileDataModels);

        bool Deletes(List<string> ids);

        List<FileDataModel> GetByFileId(string fileId);

        List<FileDataModel> GetsByFileId(List<string> fileIds);
    }
    public class FileDataService : EntityService<FileDataModel>, IFileDataService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public FileDataService() { }

        public FileDataService(IDbConnection db) : base(db) { }

        public FileDataService(ICacheService iCacheService, ICore2Context iCore2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
        }

        public bool Create(List<FileDataModel> fileDataModels)
        {
            int count = 0;

            for (int i = 0; i < fileDataModels.Count; i++)
            {
                if (!string.IsNullOrEmpty(_iCore2Context.Insert<FileDataModel>(fileDataModels[i])))
                {
                    count++;
                }
            }

            return count == fileDataModels.Count ? true : false;
        }

        public List<FileDataModel> Gets(string fileId)
        {
            List<FileDataModel> files = _connection.Query<FileDataModel>("SELECT * FROM FileDatas WHERE FileID = @ID AND ISNULL(IsDeleted, 0) = 0", new
            {
                ID = fileId
            }).ToList();

            return files;
        }

        public FileDataModel Get(string id)
        {
            FileDataModel file = _connection.Query<FileDataModel>("SELECT * FROM FileDatas WHERE ID = @ID AND ISNULL(IsDeleted, 0) = 0", new
            {
                ID = id
            }).FirstOrDefault();

            return file;
        }

        //public bool Deletes(List<string> ids)
        //{
        //    int execute = _connection.Execute($"UPDATE FileDatas SET IsDeleted = 1 WHERE ID IN ({string.Join(',', ids.Select(p => "'" + p + "'"))})", new
        //    {

        //    });

        //    return execute == ids.Count;
        //}

        public bool Deletes(List<string> ids)
        {
            const string sql = @"UPDATE FileDatas 
                         SET IsDeleted = 1 
                         WHERE ID IN @Ids";

            int execute = _connection.Execute(sql, new { Ids = ids });
            return execute == ids.Count;
        }

        public List<FileDataModel> GetByFileId(string fileId)
        {
            List<FileDataModel> fileDataModels = _connection.Query<FileDataModel>("SELECT * FROM FileDatas WHERE FileID = @ID AND ISNULL(IsDeleted, 0) = 0", new
            {
                ID = fileId
            }).ToList();

            return fileDataModels;
        }

        public List<FileDataModel> GetsByFileId(List<string> fileIds)
        {
            List<FileDataModel> fileDataModels = _connection.Query<FileDataModel>($"SELECT * FROM FileDatas WHERE FileID IN @FileIDs AND ISNULL(IsDeleted, 0) = 0", new
            {
                FileIDs = fileIds
            }).ToList();

            return fileDataModels;
        }
    }
}
