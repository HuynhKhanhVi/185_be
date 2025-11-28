using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.JS.Folders;
using AIDI.Model.Databases.Files;
using AIDI.Model.Databases.Folders;
using AIDI.Model.Databases.Staffs;
using AIDI.Model.Systems.Folders;
using AIDI.Model.Systems.Permissions;
using AIDI.Model.Systems.UserConcurrentlies;
using AIDI.ViewModel.Staffs;
using Dapper;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Printing;
using System.Linq;
using static AIDI.Define.ConfigConstants;

namespace AIDI.Core.Services.Folders
{
    public interface IFolderService : IEntityService<FolderModel>
    {
        List<FolderModel> GetByFolderTrees(List<string> ids);
        bool CheckExistNameWithinUserID(string name, string userId, int? type, bool? isShare, string excludeId = null);

        bool CheckExistNameWithinUserIDParentFolder(string name, string userId, string parentId, int? type, bool? isShare, string excludeId = null);

        bool CheckExistNameWithinUserIDParentFolderWithoutID(string id, string name, string userId, string parentId);

        bool Update(FolderModel folderModel);

        bool Delete(string id, string userId);

        bool Deletes(List<string> ids, string userId);

        bool Trashs(List<string> ids, string userId);

        string Create(FolderModel folderModel);

        bool CheckExist(string id);

        bool Creates(List<FolderModel> folderModels);

        Tuple<List<FolderModel>, int> GetList(int page, int pageSize, string parentId, string keyword, int?
            type, int typeShare, string userId, int? sort, GetListFileFilterJS getListFileFilter = null);

        List<FolderModel> GetListDropdownNoShare(string parentId, int type, string userId);

        bool Pin(string id, bool isPin);

        FolderModel Get(string id);

        string SuggestName(string name);

        string SuggestRestoreName();

        List<FolderModel> Gets(List<string> ids);

        List<FolderModel> GetWithinTrashs(List<string> ids);

        List<FolderModel> GetChildrens(List<string> ids);

        bool Transfer(string id, string parentId, int level);

        List<FolderModel> GetPrevious(string id);

        FolderModel Detail(string id);

        List<FolderModel> GetListShareDropdown(string userId, int type, string parentId);

        bool CheckExistShare(string id, string userId);

        bool CheckHaveFileTrees(List<string> ids);

        bool CheckHaveFileTree(string id);

        FolderCountModel GetFolderCount(string userId);

        bool CheckHasPermissionShareInFolder(string folderId, string userId);

        bool CheckHasPermissionShareInFolders(List<string> folderIds, string userId);
    }
    public class FolderService : EntityService<FolderModel>, IFolderService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public FolderService() { }

        public FolderService(IDbConnection db) : base(db) { }

        public FolderService(ICacheService iCacheService, ICore2Context iCore2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
        }

        public bool CheckExistNameWithinUserID(string name, string userId, int? type, bool? isShare, string excludeId = null)
        {
            name = name.ToLower();

            int execute = _iCore2Context.Query<int>("SELECT COUNT(1) FROM Folders WHERE LOWER([Name]) = @Name AND ISNULL(IsDeleted, 0) = 0 AND ISNULL(IsTrashed, 0) = 0 AND ISNULL(UserID, '') = ISNULL(@UserID, '') AND ISNULL(ParentID, '') = '' AND [Type] = @Type AND ISNULL(IsShare, 0) = ISNULL(@IsShare, 0) AND ID != ISNULL(@ExcludeId, '') ", new
            {
                Name = name,
                UserID = userId,
                Type = type,
                IsShare = isShare,
                ExcludeId = excludeId
            }).FirstOrDefault();

            return execute > 0 ? true : false;
        }

        public bool CheckExist(string id)
        {
            int execute = _iCore2Context.Query<int>("SELECT COUNT(1) FROM Folders WHERE ISNULL(IsDeleted, 0) = 0 AND ID = @ID", new
            {
                ID = id,
            }).FirstOrDefault();

            return execute > 0 ? true : false;
        }

        public bool Update(FolderModel folderModel)
        {
            int execute = 0;

            if (folderModel.IsShare == true)
            {
                execute = _connection.Execute("UPDATE Folders SET [Name] = @Name, ShareStatus = @ShareStatus, IsLimitTimeShare = @IsLimitTimeShare, TimeShareFrom = @TimeShareFrom, TimeShareTo = @TimeShareTo, TypeRoleShare = @TypeRoleShare, IsAcceptWebsiteUseData = @IsAcceptWebsiteUseData, [Level] = @Level, PasswordHash = @PasswordHash WHERE ID = @ID", new
                {
                    ID = folderModel.ID,
                    Name = folderModel.Name,
                    ShareStatus = folderModel.ShareStatus,
                    IsLimitTimeShare = folderModel.IsLimitTimeShare,
                    TimeShareFrom = folderModel.TimeShareFrom,
                    TimeShareTo = folderModel.TimeShareTo,
                    TypeRoleShare = folderModel.TypeRoleShare,
                    IsAcceptWebsiteUseData = folderModel.IsAcceptWebsiteUseData,
                    Level = folderModel.Level,
                    PasswordHash = folderModel.PasswordHash
                });
            }
            else
            {
                execute = _connection.Execute("UPDATE Folders SET [Name] = @Name, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy, [Level] = @Level WHERE ID = @ID", new
                {
                    ID = folderModel.ID,
                    Name = folderModel.Name,
                    ModifiedDate = folderModel.ModifiedDate,
                    ModifiedBy = folderModel.ModifiedBy,
                    Level = folderModel.Level
                });
            }

            return execute > 0 ? true : false;
        }

        public bool Delete(string id, string userId)
        {
            int execute = _connection.Execute("UPDATE Folders SET IsDeleted = 1, DeletedDate = @DeletedDate, DeletedBy = @DeletedBy WHERE ID = @ID", new
            {
                ID = id,
                DeletedDate = DateTime.Now,
                DeletedBy = userId
            });

            return execute > 0 ? true : false;
        }

        public string Create(FolderModel folderModel)
        {
            string id = string.IsNullOrEmpty(folderModel.ID) ? Guid.NewGuid().ToString() : folderModel.ID;

            int execute = 0;

            if (folderModel.IsShare == true) 
            {
                execute = _connection.Execute("INSERT INTO Folders (ID, [Name], UserID, CreatedDate, CreatedBy, IsShare, ShareStatus, IsLimitTimeShare, TimeShareFrom, TimeShareTo, TypeRoleShare, IsAcceptWebsiteUseData, [Type], Level, PasswordHash, RefID, RefType) VALUES (@ID, @Name, @UserID, @CreatedDate, @CreatedBy, @IsShare, @ShareStatus, @IsLimitTimeShare, @TimeShareFrom, @TimeShareTo, @TypeRoleShare, @IsAcceptWebsiteUseData, @Type, @Level, @PasswordHash, @RefID, @RefType)", new
                {
                    ID = id,
                    Name = folderModel.Name,
                    UserID = folderModel.UserID,
                    CreatedDate = folderModel.CreatedDate,
                    CreatedBy = folderModel.CreatedBy,
                    IsShare = folderModel.IsShare,
                    ShareStatus = folderModel.ShareStatus,
                    IsLimitTimeShare = folderModel.IsLimitTimeShare,
                    TimeShareFrom = folderModel.TimeShareFrom,
                    TimeShareTo = folderModel.TimeShareTo,
                    TypeRoleShare = folderModel.TypeRoleShare,
                    IsAcceptWebsiteUseData = folderModel.IsAcceptWebsiteUseData,
                    Type = folderModel.Type,
                    Level = folderModel.Level,
                    PasswordHash = folderModel.PasswordHash,
                    RefID = folderModel.RefID,
                    RefType = folderModel.RefType
                });
            }
            else
            {
                execute = _connection.Execute("INSERT INTO Folders (ID, [Name], UserID, CreatedDate, CreatedBy, ParentID, [Type], Level, RefID, RefType) VALUES (@ID, @Name, @UserID, @CreatedDate, @CreatedBy, @ParentID, @Type, @Level, @RefID, @RefType)", new
                {
                    ID = id,
                    Name = folderModel.Name,
                    UserID = folderModel.UserID,
                    CreatedDate = folderModel.CreatedDate,
                    CreatedBy = folderModel.CreatedBy,
                    ParentID = folderModel.ParentID,
                    Type = folderModel.Type,
                    Level = folderModel.Level,
                    RefID = folderModel.RefID,
                    RefType = folderModel.RefType
                });
            }

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public List<FolderModel> GetListDropdownNoShare(string parentId, int type, string userId)
        {
            List<FolderModel> folders = _connection.Query<FolderModel>($"EXEC SP_GetListFolderDropdownNoShare @ParentID, @Type, @UserID", new
            {
                ParentID = parentId,
                Type = type,
                UserID = userId
            }).ToList();

            return folders;
        }

        public Tuple<List<FolderModel>, int> GetList(int page, int pageSize, string parentId, string keyword, int? type, int typeShare, string userId, int? sort, GetListFileFilterJS getListFileFilter = null)
        {
            string newKeyword = StringHelper.RemoveSign4VietnameseString(keyword).ToLower().Trim();

            int total = _connection.Query<int>($"DECLARE @Result INT; EXEC SP_GetCountFolder @ParentID, @Keyword, @Type, @UserID, @TypeShare,  @FilterType, @FilterTypeShare, @FilterFromDate, @FilterToDate, @FilterUserIDs, @FilterDepartmentIDs, @Result OUTPUT; SELECT @Result;", new
            {
                Keyword = newKeyword,
                ParentID = parentId,
                Type = type,
                TypeShare = typeShare,
                UserID = userId,
                FilterTypeShare = getListFileFilter?.TypeShare,
                FilterType = getListFileFilter?.Type,
                FilterFromDate = getListFileFilter?.FromDate ?? null,
                FilterToDate = getListFileFilter?.ToDate ?? null,
                FilterUserIDs = getListFileFilter != null ? string.Join("|", getListFileFilter?.Users) : null,
                FilterDepartmentIDs = getListFileFilter != null ? string.Join("|", getListFileFilter?.Departments) : null
            }).FirstOrDefault();

            List<FolderModel> folders = _connection.Query<FolderModel>($"EXEC SP_GetListFolder @Page, @PageSize, @ParentID, @Keyword, @Type, @UserID, @TypeShare, @Sort, @FilterType, @FilterTypeShare, @FilterFromDate, @FilterToDate, @FilterUserIDs, @FilterDepartmentIDs", new
            {
                Page = page,
                PageSize = pageSize,
                Keyword = newKeyword,
                ParentID = parentId,
                Type = type,
                TypeShare = typeShare,
                UserID = userId,
                Sort = sort,
                FilterTypeShare = getListFileFilter?.TypeShare,
                FilterType = getListFileFilter?.Type,
                FilterFromDate = getListFileFilter?.FromDate ?? null,
                FilterToDate = getListFileFilter?.ToDate ?? null,
                FilterUserIDs = getListFileFilter != null ? string.Join("|", getListFileFilter?.Users) : null,
                FilterDepartmentIDs = getListFileFilter != null ? string.Join("|", getListFileFilter?.Departments) : null
            }).ToList();

            return new Tuple<List<FolderModel>, int>(folders, total);
        }

        public bool Pin(string id, bool isPin)
        {
            DateTime? pinDated = isPin ? DateTime.Now : null;

            int execute = _connection.Execute("UPDATE Folders SET PinDated = @PinDated WHERE ID = @ID", new
            {
                ID = id,
                Pindated = pinDated
            });

            return execute > 0 ? true : false;
        }

        public string SuggestName(string name)
        {
            return $"{name} {DateTime.Now.ToString("yyyyMMddHHmmss")}";
        }

        //public bool Deletes(List<string> ids, string userId)
        //{
        //    int executes = _connection.Execute($"UPDATE Folders SET IsDeleted = 1, DeletedDate = @DeletedDate, DeletedBy = @DeletedBy WHERE ID IN ({string.Join(", ", ids.Select(p => "'" + p + "'"))})", new
        //    {
        //        DeletedDate = DateTime.Now,
        //        DeletedBy = userId
        //    });

        //    return executes == ids.Count ? true : false;
        //}

        //public List<FolderModel> GetChildrens(List<string> ids)
        //{
        //    List<FolderModel> folders = _connection.Query<FolderModel>($"SELECT F.ID, F.[Name], F.ParentID FROM Folders AS F WHERE F.ParentID IN ({string.Join(", ", ids.Select(p => "'" + p + "'"))}) AND ISNULL(F.IsDeleted, 0) = 0 AND ISNULL(F.IsTrashed, 0) = 0").ToList();

        //    return folders;
        //}

        //public List<FolderModel> Gets(List<string> ids)
        //{
        //    List<FolderModel> folders = _connection.Query<FolderModel>($"SELECT * FROM Folders AS F WHERE F.ID IN ({string.Join(", ", ids.Select(p => "'" + p + "'"))}) AND ISNULL(F.IsDeleted, 0) = 0").ToList();

        //    return folders;
        //}

        //public List<FolderModel> GetWithinTrashs(List<string> ids)
        //{
        //    List<FolderModel> folders = _connection.Query<FolderModel>($"SELECT * FROM Folders AS F WHERE F.ID IN ({string.Join(", ", ids.Select(p => "'" + p + "'"))}) AND ISNULL(F.IsDeleted, 0) = 0 AND ISNULL(F.IsTrashed, 0) = 0").ToList();

        //    return folders;
        //}

        public bool Deletes(List<string> ids, string userId)
        {
            string sql = $@"
                UPDATE Folders
                SET 
                    IsDeleted = 1,
                    DeletedDate = @DeletedDate,
                    DeletedBy = @DeletedBy
                WHERE ID IN @Ids;
            ";

            int executes = _connection.Execute(sql, new
            {
                DeletedDate = DateTime.Now,
                DeletedBy = userId,
                Ids = ids
            });

            return executes == ids.Count;
        }

        public List<FolderModel> GetChildrens(List<string> ids)
        {
            string sql = $@"
                SELECT F.ID, F.[Name], F.ParentID
                FROM Folders AS F
                WHERE 
                    F.ParentID IN @Ids
                    AND ISNULL(F.IsDeleted, 0) = 0
                    AND ISNULL(F.IsTrashed, 0) = 0;
            ";

            return _connection.Query<FolderModel>(sql, new { Ids = ids }).ToList();
        }

        public List<FolderModel> Gets(List<string> ids)
        {
            string sql = $@"
                SELECT *
                FROM Folders AS F
                WHERE 
                    F.ID IN @Ids
                    AND ISNULL(F.IsDeleted, 0) = 0;
            ";

            return _connection.Query<FolderModel>(sql, new { Ids = ids }).ToList();
        }

        public List<FolderModel> GetWithinTrashs(List<string> ids)
        {
            string sql = $@"
                SELECT *
                FROM Folders AS F
                WHERE 
                    F.ID IN @Ids
                    AND ISNULL(F.IsDeleted, 0) = 0
                    AND ISNULL(F.IsTrashed, 0) = 0;
            ";

            return _connection.Query<FolderModel>(sql, new { Ids = ids }).ToList();
        }


        public bool CheckExistNameWithinUserIDParentFolder(string name, string userId, string parentId, int? type, bool? isShare, string excludeId = null)
        {
            name = name.ToLower();

            int execute = _iCore2Context.Query<int>("SELECT COUNT(1) FROM Folders WHERE LOWER([Name]) = @Name AND ISNULL(IsDeleted, 0) = 0 AND ISNULL(UserID, '') = ISNULL(@UserID, '') AND ISNULL(ParentID, '') = ISNULL(@ParentID, '') AND [Type] = @Type AND ISNULL(IsTrashed, 0) = 0 AND ISNULL(IsShare, 0) = ISNULL(@IsShare, 0) AND ID != ISNULL(@ExcludeId, '') ", new
            {
                Name = name,
                UserID = userId,
                ParentID = parentId,
                Type = type,
                IsShare = isShare,
                ExcludeId = excludeId
            }).FirstOrDefault();

            return execute > 0 ? true : false;
        }

        public bool CheckExistNameWithinUserIDParentFolderWithoutID(string id, string name, string userId, string parentId)
        {
            name = name.ToLower();

            int execute = _iCore2Context.Query<int>("SELECT COUNT(1) FROM Folders WHERE LOWER([Name]) = @Name AND ISNULL(IsDeleted, 0) = 0 AND ISNULL(UserID, '') = ISNULL(@UserID, '') AND ISNULL(ParentID, '') = ISNULL(@ParentID, '') AND ID != @ID AND ISNULL(IsTrashed, 0) = 0", new
            {
                Name = name,
                UserID = userId,
                ParentID = parentId,
                ID = id
            }).FirstOrDefault();

            return execute > 0 ? true : false;
        }

        public FolderModel Get(string id)
        {
            FolderModel folder = _connection.Query<FolderModel>("SELECT *, (CASE WHEN PasswordHash IS NOT NULL AND PasswordHash != '' THEN 1 ELSE 0 END) AS IsHasPassword FROM Folders WHERE ID = @ID AND ISNULL(IsDeleted, 0) = 0", new
            {
                ID = id
            }).FirstOrDefault();

            return folder;
        }

        public bool Transfer(string id, string parentId, int level)
        {
            int execute = _connection.Execute("UPDATE Folders SET ParentID = @ParentID, Level = @Level WHERE ID = @ID", new
            {
                ID = id,
                ParentID = parentId,
                Level = level
            });

            return execute > 0 ? true : false;
        }

        public List<FolderModel> GetPrevious(string id)
        {
            List<FolderModel> folders = _connection.Query<FolderModel>("EXEC SP_GetPrevious @ID", new
            {
                ID = id
            }).ToList();

            return folders;
        }

        public FolderModel Detail(string id)
        {
            FolderModel folder = _connection.Query<FolderModel>("SELECT F.*, (SELECT F1.[Name] FROM Folders AS F1 WHERE F1.ID = F.ParentID) AS FolderName, (S1.FirstName + ' ' + S1.LastName) AS UserFullname, (S2.FirstName + ' ' + S2.LastName) AS UserModifyFullName, (SELECT TOP 1 SF.[File] FROM StaffFiles AS SF WHERE SF.StaffID = S1.ID AND SF.[TypeFile] = 0) AS UserAvatar, (SELECT TOP 1 SF.[File] FROM StaffFiles AS SF WHERE SF.StaffID = S2.ID AND SF.[TypeFile] = 0) AS UserModifyAvatar FROM Folders AS F LEFT JOIN Staffs AS S1 ON S1.UserID = F.UserID LEFT JOIN Staffs AS S2 ON S2.UserID = F.ModifiedBy WHERE F.ID = @ID", new
            {
                ID = id
            }).FirstOrDefault();

            return folder;
        }

        public List<FolderModel> GetListShareDropdown(string userId, int type, string parentId)
        {
            List<FolderModel> folders = _connection.Query<FolderModel>("SELECT ID, [Name] FROM Folders WHERE ISNULL(IsDeleted, 0) = 0 AND UserID = @UserID AND IsShare = 1 AND ISNULL(IsTrashed, 0) = 0 AND ISNULL(ParentID, '') = ISNULL(@ParentID, '') AND [Type] = @Type", new
            {
                UserID = userId,
                ParentID = parentId,
                Type = type
            }).ToList();

            return folders;
        }

        public bool CheckExistShare(string id, string userId)
        {
            int execute = _iCore2Context.Query<int>("SELECT COUNT(1) FROM Folders WHERE ISNULL(IsDeleted, 0) = 0 AND ID = @ID AND IsShare = 1 AND ISNULL(IsTrashed, 0) = 0", new
            {
                ID = id,
                UserID = userId
            }).FirstOrDefault();

            return execute > 0 ? true : false;
        }

        public bool CheckHaveFileTrees(List<string> ids)
        {
            int count = _iCore2Context.Query<int>("SELECT dbo.FN_CheckHaveFileTreeMultiChildrens(@IDs)", new
            {
                IDs = string.Join(",", ids)
            }).FirstOrDefault();

            return count > 0;
        }

        public bool CheckHaveFileTree(string id)
        {
            int count = _iCore2Context.Query<int>("SELECT dbo.FN_CheckHaveTreeFileChildrens(@ID)", new
            {
                ID = id
            }).FirstOrDefault();

            return count > 0;
        }

        public bool Trashs(List<string> ids, string userId)
        {
            int executes = _connection.Execute($"UPDATE Folders SET IsTrashed = 1, TrashDated = @TrashDated, TrashedBy = @TrashedBy WHERE ID IN @IDs", new
            {
                TrashDated = DateTime.Now,
                TrashedBy = userId,
                IDs = ids
            });

            return executes == ids.Count ? true : false;
        }

        public string SuggestRestoreName()
        {
            return $"(Khôi phục {DateTime.Now.ToString("yyyyMMddHHmmss")})";
        }

        public FolderCountModel GetFolderCount(string userId)
        {
            FolderCountModel folderCount = _iCore2Context.Query<FolderCountModel>("EXEC PROC_GetFolderCount @UserID", new
            {
                UserID = userId
            }).FirstOrDefault();

            return folderCount;
        }

        public bool CheckHasPermissionShareInFolder(string folderId, string userId)
        {
            bool check = _iCore2Context.Query<bool>("SELECT dbo.FN_CheckHasPermissionShareInFolder(@FolderID, @UserID)", new
            {
                FolderID = folderId,
                UserID = userId
            }).FirstOrDefault();

            return check;
        }

        public List<FolderModel> GetByFolderTrees(List<string> folderIds)
        {
            List<FolderModel> folders = _iCore2Context.Query<FolderModel>("SELECT * FROM FN_GetFolderMultiChildrens(@IDs)", new
            {
                IDs = string.Join(",", folderIds)
            }).ToList();

            return folders;
        }

        public bool CheckHasPermissionShareInFolders(List<string> folderIds, string userId)
        {
            bool check = true;

            for (int i = 0; i < folderIds.Count; i++)
            {
                check = _iCore2Context.Query<bool>("SELECT dbo.FN_CheckHasPermissionShareInFolder(@FolderID, @UserID)", new
                {
                    FolderID = folderIds[i],
                    UserID = userId
                }).FirstOrDefault();

                if (!check)
                {
                    break;
                }
            }

            return check;
        }

        public bool Creates(List<FolderModel> folderModels)
        {
            int count = 0;

            for (int i = 0; i < folderModels.Count; i++)
            {
                if (!string.IsNullOrEmpty(_iCore2Context.Insert<FolderModel>(folderModels[i])))
                {
                    count++;
                }
            }

            return count == folderModels.Count ? true : false;

            //string json = JsonConvert.SerializeObject(fileModels);

            //string query = @"
            //    INSERT INTO Files (ID, Name, StorageNumber, InformationSympol, EventName, FieldID, Author, Location, Time, Language, UsageMode, Quality, PhysicalStatus, Note, Hashtag, Type, IsDeleted, UserID, FolderID, CreatedDate, CreatedBy, ModifiedDate, ModifiedBy, OrganizationCode, Topics, PinDated, DeletedDate, DeletedBy, RestoredDate, RestoredBy, IsOther, Extension, Color, IsTrashed, TrashDated, TrashedBy, [Code])
            //    SELECT 
            //        JSON_VALUE(value, '$.ID') AS ID,
            //        JSON_VALUE(value, '$.Name') AS Name,
            //        JSON_VALUE(value, '$.StorageNumber') AS StorageNumber,
            //        JSON_VALUE(value, '$.InformationSympol') AS InformationSympol,
            //        JSON_VALUE(value, '$.EventName') AS EventName,
            //        JSON_VALUE(value, '$.FieldID') AS FieldID,
            //        JSON_VALUE(value, '$.Author') AS Author,
            //        JSON_VALUE(value, '$.Topics') AS Topics,
            //        JSON_VALUE(value, '$.Location') AS Location,
            //        JSON_VALUE(value, '$.Time') AS Time,
            //        JSON_VALUE(value, '$.Language') AS Language,
            //        JSON_VALUE(value, '$.UsageMode') AS UsageMode,
            //        JSON_VALUE(value, '$.Quality') AS Quality,
            //        JSON_VALUE(value, '$.PhysicalStatus') AS PhysicalStatus,
            //        JSON_VALUE(value, '$.Note') AS Note,
            //        JSON_VALUE(value, '$.Hashtag') AS Hashtag,
            //        JSON_VALUE(value, '$.Type') AS Type,
            //        JSON_VALUE(value, '$.IsDeleted') AS IsDeleted,
            //        JSON_VALUE(value, '$.UserID') AS UserID,
            //        JSON_VALUE(value, '$.FolderID') AS FolderID,
            //        JSON_VALUE(value, '$.CreatedDate') AS CreatedDate,
            //        JSON_VALUE(value, '$.CreatedBy') AS CreatedBy,
            //        JSON_VALUE(value, '$.ModifiedDate') AS ModifiedDate,
            //        JSON_VALUE(value, '$.ModifiedBy') AS ModifiedBy,
            //        JSON_VALUE(value, '$.OrganizationCode') AS OrganizationCode,
            //        JSON_VALUE(value, '$.PinDated') AS PinDated,
            //        JSON_VALUE(value, '$.DeletedDate') AS DeletedDate,
            //        JSON_VALUE(value, '$.DeletedBy') AS DeletedBy,
            //        JSON_VALUE(value, '$.RestoredDate') AS RestoredDate,
            //        JSON_VALUE(value, '$.RestoredBy') AS RestoredBy,
            //        JSON_VALUE(value, '$.IsOther') AS IsOther,
            //        JSON_VALUE(value, '$.Extension') AS Extension,
            //        JSON_VALUE(value, '$.Color') AS Color,
            //        JSON_VALUE(value, '$.IsTrashed') AS IsTrashed,
            //        JSON_VALUE(value, '$.TrashDated') AS TrashDated,
            //        JSON_VALUE(value, '$.TrashedBy') AS TrashedBy,
            //        JSON_VALUE(value, '$.Code') AS Code
            //        FROM OPENJSON(@List);
            //            ";

            //int execute = _iCore2Context.Execute(query, new
            //{
            //    List = json
            //});

            // return execute == fileModels.Count;
        }
    }
}
