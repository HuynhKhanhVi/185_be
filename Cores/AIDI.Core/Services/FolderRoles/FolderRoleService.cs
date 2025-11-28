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
using AIDI.Model.Databases.FolderRoles;
using AIDI.Model.Databases.Folders;
using AIDI.Model.Databases.Organizations;
using AIDI.Model.Databases.Staffs;
using AIDI.Model.Systems.Permissions;
using AIDI.Model.Systems.UserConcurrentlies;
using AIDI.ViewModel.Staffs;
using Dapper;
using Google.Protobuf.WellKnownTypes;
using static AIDI.Define.ConfigConstants;

namespace AIDI.Core.Services.Folders
{
    public interface IFolderRoleService : IEntityService<FolderRoleModel>
    {
        bool Create(List<FolderRoleModel> folderRoleModels);

        List<FolderRoleModel> GetByFolder(string folderId);

        void DeleteByFolderID(string id);
    }
    public class FolderRoleService : EntityService<FolderRoleModel>, IFolderRoleService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public FolderRoleService() { }

        public FolderRoleService(IDbConnection db) : base(db) { }

        public FolderRoleService(ICacheService iCacheService, ICore2Context iCore2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
        }

        public bool Create(List<FolderRoleModel> folderRoleModels)
        {
            int count = 0;

            for (int i = 0; i < folderRoleModels.Count; i++)
            {
                if (!string.IsNullOrEmpty(_iCore2Context.Insert<FolderRoleModel>(folderRoleModels[i])))
                {
                    count++;
                }
            }

            return count == folderRoleModels.Count ? true : false;
        }

        public void DeleteByFolderID(string folderId)
        {
            _iCore2Context.Execute("DELETE FolderRoles WHERE FolderID = @FolderID", new
            {
                FolderID = folderId
            });
        }

        public List<FolderRoleModel> GetByFolder(string folderId)
        {
            List<FolderRoleModel> folderRoles = _connection.Query<FolderRoleModel>("SELECT FR.*, D.[Name] AS DepartmentName, (SELECT TOP 1 SF.[File] FROM StaffFiles AS SF WHERE SF.StaffID = S.ID AND SF.TypeFile = 0) AS UserAvatar, S.FirstName + ' ' + S.LastName AS UserFullName FROM FolderRoles AS FR LEFT JOIN Staffs AS S ON S.UserID = FR.UserID LEFT JOIN Departments AS D ON D.ID = FR.DepartmentID WHERE FR.FolderID = @FolderID", new
            {
                FolderID = folderId
            }).ToList();

            return folderRoles;
        }
    }
}
