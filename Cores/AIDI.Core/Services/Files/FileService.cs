using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.JS.Folders;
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
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using static AIDI.Define.ConfigConstants;
using static AIDI.Define.FileConstants;

namespace AIDI.Core.Services.Folders
{
    public interface IFileService : IEntityService<FileModel>
    {
        Tuple<List<FileModel>, int> GetList(int page, int pageSize, string folderId, string keyword, string userId, int? sort);

        Tuple<List<FileModel>, int> GetListTrash(int type, int page, int pageSize, string keyword, string userId, int sort);

        bool Delete(string id, string userId);

        bool Deletes(List<string> ids, string userId);

        bool Trashs(List<string> ids, string userId);

        bool Transfer(string id, string folderId);

        bool CheckExist(string id);

        bool CheckExistNameWithinUserID(string id, string userId);

        bool CheckExistNameWithinUserIDFolder(string name, string userId, string folderId);

        bool Pin(string id, bool isPin);

        FileModel Detail(string id);

        List<FileDataModel> GetFileByFolderUser(string folderId, string userId);

        bool Create(FileModel fileModel);

        bool Creates(List<FileModel> fileModels);

        bool Update(FileModel fileModel);

        bool CheckHaveFileInTreeFolder(string folderId);

        FileModel Get(string id);

        FileModel GetWithInDeleted(string id);

        bool Restores(List<FileModel> files);

        List<FileModel> GetWithInDeleteds(List<string> ids);

        List<FileModel> GetOnlyTrasheds(List<string> ids);

        string SuggestName(string name);

        string SuggestRestoreName(string name);

        string SuggestGmailName(string name);

        bool Rename(FileModel file);

        List<FileModel> Gets(List<string> ids);

        List<FileModel> GetByFolder(string folderId);

        List<FileModel> GetByFolderTrees(List<string> folderIds);

        string GenerateCode(FileConstants.Types type);

        string SuggestCopyName(string name);

        bool CheckExistStorageNumber(string storageNumber);

        bool CheckExistStorageNumberWithoutID(string id, string storageNumber);
    }

    public class FileService : EntityService<FileModel>, IFileService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;

        public FileService() { }

        public FileService(IDbConnection db) : base(db) { }

        public FileService(ICacheService iCacheService, ICore2Context iCore2Context)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
        }

        public string SuggestName(string name)
        {
            return $"{name} {DateTime.Now.ToString("yyyyMMddHHmmss")}";
        }

        public bool CheckExistNameWithinUserID(string id, string userId)
        {
            int count = _iCore2Context.Query<int>("SELECT COUNT(1) FROM Files WHERE ID = @ID AND UserID = @UserID AND ISNULL(FolderID, NULL) IS NULL AND ISNULL(IsDeleted, 0) = 0 AND ISNULL(IsTrashed, 0) = 0", new
            {
                ID = id,
                UserID = userId
            }).FirstOrDefault();

            return count > 0 ? true : false;
        }

        public bool CheckExistNameWithinUserIDFolder(string name, string userId, string folderId)
        {
            name = name.ToLower();

            int execute = _iCore2Context.Query<int>("SELECT COUNT(1) FROM Files WHERE LOWER([Name]) = @Name AND ISNULL(IsDeleted, 0) = 0 AND ISNULL(IsTrashed, 0) = 0 AND ISNULL(UserID, '') = ISNULL(@UserID, '') AND ISNULL(FolderID, '') = ISNULL(@FolderID, '')", new
            {
                Name = name,
                UserID = userId,
                FolderID = folderId
            }).FirstOrDefault();

            return execute > 0 ? true : false;
        }

        public bool Delete(string id, string userId)
        {
            int execute = _connection.Execute("UPDATE Files SET IsDeleted = 1, DeletedDate = @DeletedDate, DeletedBy = @DeletedBy WHERE ID = @ID", new
            {
                ID = id,
                DeletedDate = DateTime.Now,
                DeletedBy = userId
            });

            return execute > 0 ? true : false;
        }

        //public bool Deletes(List<string> ids, string userId)
        //{
        //    int executes = _connection.Execute($"UPDATE Files SET IsDeleted = 1, DeletedDate = @DeletedDate, DeletedBy = @DeletedBy WHERE ID IN ({string.Join(", ", ids.Select(p => "'" + p + "'"))})", new
        //    {
        //        DeletedDate = DateTime.Now,
        //        DeletedBy = userId
        //    });

        //    return executes == ids.Count ? true : false;
        //}

        public bool Deletes(List<string> ids, string userId)
        {
            string sql = @"
                UPDATE Files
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


        public Tuple<List<FileModel>, int> GetList(int page, int pageSize, string folderId, string keyword, string userId, int? sort)
        {
            string newKeyword = StringHelper.RemoveSign4VietnameseString(keyword).ToLower().Trim();

            int total = _connection.Query<int>($"DECLARE @Result INT; EXEC SP_GetCountFile @FolderID, @Keyword, @UserID, @Result OUTPUT; SELECT @Result;", new
            {
                Keyword = newKeyword,
                FolderID = folderId,
                UserID = userId
            }).FirstOrDefault();

            List<FileModel> files = _connection.Query<FileModel>($"EXEC SP_GetListFile @Page, @PageSize, @FolderID, @Keyword, @UserID, @Sort", new
            {
                Page = page,
                PageSize = pageSize,
                Keyword = newKeyword,
                FolderID = folderId,
                UserID = userId,
                Sort = sort
            }).ToList();

            return new Tuple<List<FileModel>, int>(files, total);
        }

        public bool Transfer(string id, string folderId)
        {
            int execute = _iCore2Context.Execute("UPDATE Files SET FolderID = @FolderID WHERE ID = @ID", new
            {
                ID = id,
                FolderID = folderId
            });

            return execute > 0 ? true : false;
        }

        public bool Pin(string id, bool isPin)
        {
            DateTime? pinDated = isPin ? DateTime.Now : null;

            int execute = _connection.Execute("UPDATE Files SET PinDated = @PinDated WHERE ID = @ID", new
            {
                ID = id,
                Pindated = pinDated
            });

            return execute > 0 ? true : false;
        }

        public FileModel Detail(string id)
        {
            FileModel file = _connection.Query<FileModel>("SELECT F.*, (SELECT U.FullName FROM Users AS U WHERE U.ID = F.UserID) AS FullName, (SELECT F1.[Name] FROM Fields AS F1 WHERE F1.ID = F.FieldID) AS FieldName, (SELECT F2.[Name] FROM Folders AS F2 WHERE F2.ID = F.FolderID) AS FolderName FROM Files AS F WHERE F.ID = @ID AND ISNULL(IsDeleted, 0) = 0", new
            {
                ID = id
            }).FirstOrDefault();

            return file;
        }

        public List<FileDataModel> GetFileByFolderUser(string folderId, string userId)
        {
            List<FileDataModel> files = _connection.Query<FileDataModel>("SELECT * FROM FileDatas AS FD JOIN Files AS F ON F.ID = FD.FileID WHERE F.UserID = @UserID AND F.FolderID = @FolderID AND ISNULL(F.IsDeleted, 0) = 0", new
            {
                FolderID = folderId,
                UserID = userId
            }).ToList();

            return files;
        }

        public bool Create(FileModel fileModel)
        {
            int execute = _connection.Execute("INSERT INTO Files (ID, [Name], StorageNumber, InformationSympol, EventName, FieldID, Author, Location, Time, Language, UsageMode, Quality, PhysicalStatus, Note, Hashtag, UserID, FolderID, CreatedDate, CreatedBy, OrganizationCode, Topics, IsOther, Extension, Color, [Type]) VALUES (@ID, @Name, @StorageNumber, @InformationSympol, @EventName, @FieldID, @Author, @Location, @Time, @Language, @UsageMode, @Quality, @PhysicalStatus, @Note, @Hashtag, @UserID, @FolderID, @CreatedDate, @CreatedBy, @OrganizationCode, @Topics, @IsOther, @Extension, @Color, @Type)", new
            {
                ID = fileModel.ID,
                Name = fileModel.Name,
                StorageNumber = fileModel.StorageNumber,
                InformationSympol = fileModel.InformationSympol,
                EventName = fileModel.EventName,
                FieldID = fileModel.FieldID,
                Author = fileModel.Author,
                Location = fileModel.Location,
                Time = fileModel.Time,
                Language = fileModel.Language,
                UsageMode = fileModel.UsageMode,
                Quality = fileModel.Quality,
                PhysicalStatus = fileModel.PhysicalStatus,
                Note = fileModel.Note,
                Hashtag = fileModel.HashTag,
                UserID = fileModel.UserID,
                FolderID = fileModel.FolderID,
                CreatedDate = fileModel.CreatedDate,
                CreatedBy = fileModel.CreatedBy,
                OrganizationCode = fileModel.OrganizationCode,
                Topics = fileModel.Topics,
                IsOther = fileModel.IsOther,
                Extension = fileModel.Extension,
                Color = fileModel.Color,
                Type = fileModel.Type
            });

            return execute == 1 ? true : false;
        }

        public bool CheckHaveFileInTreeFolder(string folderId)
        {
            int count = _connection.Query<int>("SELECT [dbo].[FN_GetRecursiveCountFileChildrens](@FolderID)", new
            {
                FolderID = folderId
            }).FirstOrDefault();

            return count > 0 ? true : false;
        }

        public FileModel Get(string id)
        {
            FileModel file = _connection.Query<FileModel>("SELECT * FROM Files WHERE ID = @ID AND ISNULL(IsDeleted, 0) = 0", new
            {
                ID = id
            }).FirstOrDefault();

            return file;
        }

        public FileModel GetWithInDeleted(string id)
        {
            FileModel file = _connection.Query<FileModel>("SELECT * FROM Files WHERE ID = @ID", new
            {
                ID = id
            }).FirstOrDefault();

            return file;
        }

        public bool CheckExist(string id)
        {
            int count = _connection.Query<int>("SELECT COUNT(ID) FROM Files WHERE ID = @ID AND ISNULL(IsDeleted, 0) = 0", new
            {
                ID = id
            }).FirstOrDefault();

            return count > 0 ? true : false;
        }

        //public bool Restore(List<string> ids, string folderId)
        //{
        //    int execute = _connection.Execute($"UPDATE Files SET FolderID = @FolderID, IsDeleted = 0 WHERE ID IN ({string.Join(", ", ids.Select(p => "'" + p + "'"))}) AND ISNULL(IsDeleted, 0) = 1", new
        //    {
        //        FolderID = folderId
        //    });

        //    return execute == ids.Count ? true : false;
        //}

        //public List<FileModel> GetWithInDeleteds(List<string> ids)
        //{
        //    List<FileModel> files = _connection.Query<FileModel>($"SELECT * FROM Files WHERE ID IN ({string.Join(", ", ids.Select(p => "'" + p + "'"))})").ToList();

        //    return files;
        //}

        public bool Restore(List<string> ids, string folderId)
        {
            string sql = @"
                UPDATE Files
                SET 
                    FolderID = @FolderID,
                    IsDeleted = 0
                WHERE 
                    ID IN @Ids
                    AND ISNULL(IsDeleted, 0) = 1;
            ";

                    int execute = _connection.Execute(sql, new
                    {
                        FolderID = folderId,
                        Ids = ids  // ✅ Dapper tự expand (@Ids1, @Ids2, @Ids3, ...)
                    });

                    return execute == ids.Count;
                }

        public List<FileModel> GetWithInDeleteds(List<string> ids)
        {
            string sql = @"
                SELECT *
                FROM Files
                WHERE ID IN @Ids;
            ";

                    List<FileModel> files = _connection.Query<FileModel>(sql, new
                    {
                        Ids = ids
                    }).ToList();

                    return files;
        }


        public List<FileModel> Gets(List<string> ids)
        {
            List<FileModel> files = _connection.Query<FileModel>($"SELECT F.*, (SELECT TOP 1 FD.[File] FROM FileDatas AS FD WHERE FD.FileID = F.ID) AS [Path] FROM Files AS F WHERE F.ID IN @IDs AND ISNULL(F.IsDeleted, 0) = 0", new
            {
                IDs = ids
            }).ToList();

            return files;
        }

        public bool Restores(List<FileModel> files)
        {
            int count = 0;

            for (int i = 0; i < files.Count; i++)
            {
                count += _connection.Execute("UPDATE Files SET IsTrashed = 0, FolderID = @FolderID, RestoredDate = @RestoredDate, RestoredBy = @RestoredBy, [Name] = @Name WHERE ID = @ID AND ISNULL(IsTrashed, 0) = 1", new
                {
                    ID = files[i].ID,
                    FolderID = files[i].FolderID,
                    RestoredDate = files[i].RestoredDate,
                    RestoredBy = files[i].RestoredBy,
                    Name = files[i].Name
                });
            }

            return count == files.Count ? true : false;
        }

        //public List<FileModel> GetOnlyTrasheds(List<string> ids)
        //{
        //    List<FileModel> files = _connection.Query<FileModel>($"SELECT * FROM Files WHERE ID IN ({string.Join(", ", ids.Select(p => "'" + p + "'"))}) AND ISNULL(IsDeleted, 0) = 0 AND ISNULL(IsTrashed, 0) = 1").ToList();

        //    return files;
        //}

        public List<FileModel> GetOnlyTrasheds(List<string> ids)
        {
            string sql = @"
                SELECT *
                FROM Files
                WHERE 
                    ID IN @Ids
                    AND ISNULL(IsDeleted, 0) = 0
                    AND ISNULL(IsTrashed, 0) = 1;
            ";

                    List<FileModel> files = _connection.Query<FileModel>(sql, new
                    {
                        Ids = ids  // ✅ Dapper tự expand (@Ids1, @Ids2, ...)
                    }).ToList();

                    return files;
        }


        public bool Rename(FileModel file)
        {
            int execute = _connection.Execute("UPDATE Files SET [Name] = @Name, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy WHERE ID = @ID", new
            {
                ID = file.ID,
                Name = file.Name,
                ModifiedBy = file.ModifiedBy,
                ModifiedDate = file.ModifiedDate
            });

            return execute > 0 ? true : false;
        }

        public bool Update(FileModel fileModel)
        {
            int execute = _connection.Execute("UPDATE Files SET [Name] = @Name, StorageNumber = @StorageNumber, InformationSympol = @InformationSympol, EventName = @EventName, FieldID = @FieldID, Author = @Author, Location = @Location, Time = @Time, Language = @Language, UsageMode = @UsageMode, Quality = @Quality, PhysicalStatus = @PhysicalStatus, Note = @Note, Hashtag = @Hashtag, UserID = @UserID, FolderID = @FolderID, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy, OrganizationCode = @OrganizationCode, Topics = @Topics, IsOther = @IsOther, Extension = @Extension, Color = @Color, IsAcceptEditShare = @IsAcceptEditShare, RiskRecoveryStatus = @RiskRecoveryStatus, RiskRecovery = @RiskRecovery WHERE ID = @ID; ", new
            {
                ID = fileModel.ID,
                Name = fileModel.Name,
                StorageNumber = fileModel.StorageNumber,
                InformationSympol = fileModel.InformationSympol,
                EventName = fileModel.EventName,
                FieldID = fileModel.FieldID,
                Author = fileModel.Author,
                Location = fileModel.Location,
                Time = fileModel.Time,
                Language = fileModel.Language,
                UsageMode = fileModel.UsageMode,
                Quality = fileModel.Quality,
                PhysicalStatus = fileModel.PhysicalStatus,
                Note = fileModel.Note,
                Hashtag = fileModel.HashTag,
                UserID = fileModel.UserID,
                FolderID = fileModel.FolderID,
                ModifiedDate = fileModel.ModifiedDate,
                ModifiedBy = fileModel.ModifiedBy,
                OrganizationCode = fileModel.OrganizationCode,
                Topics = fileModel.Topics,
                IsOther = fileModel.IsOther,
                Extension = fileModel.Extension,
                Color = fileModel.Color,
                IsAcceptEditShare = fileModel.IsAcceptEditShare,
                RiskRecoveryStatus = fileModel.RiskRecoveryStatus,
                RiskRecovery = fileModel.RiskRecovery
            });

            return execute >= 1 ? true : false;
        }

        public List<FileModel> GetByFolder(string folderId)
        {
            List<FileModel> files = _connection.Query<FileModel>("SELECT * FROM Files AS F WHERE F.FolderID = @FolderID AND ISNULL(F.IsDeleted, 0) = 0", new
            {
                FolderID = folderId
            }).ToList();

            return files;
        }

        public bool Creates(List<FileModel> fileModels)
        {
            int count = 0;

            for (int i = 0; i < fileModels.Count; i++)
            {
                if (!string.IsNullOrEmpty(_iCore2Context.Insert<FileModel>(fileModels[i])))
                {
                    count++;
                }
            }

            return count == fileModels.Count ? true : false;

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

        public bool Trashs(List<string> ids, string userId)
        {
            int executes = _connection.Execute($"UPDATE Files SET IsTrashed = 1, TrashDated = @TrashDated, TrashedBy = @TrashedBy WHERE ID IN @IDs", new
            {
                TrashDated = DateTime.Now,
                TrashedBy = userId,
                IDs = ids
            });

            return executes == ids.Count ? true : false;
        }

        public Tuple<List<FileModel>, int> GetListTrash(int type, int page, int pageSize, string keyword, string userId, int sort)
        {
            string newKeyword = StringHelper.RemoveSign4VietnameseString(keyword).ToLower().Trim();

            int total = _connection.Query<int>($"DECLARE @Result INT; EXEC SP_GetCountFileTrash @Type, @Keyword, @UserID, @Result OUTPUT; SELECT @Result;", new
            {
                Type = type,
                Keyword = newKeyword,
                UserID = userId
            }).FirstOrDefault();

            List<FileModel> files = _connection.Query<FileModel>($"EXEC SP_GetListFileTrash @Page, @PageSize, @Keyword, @UserID, @Sort, @Type", new
            {
                Type = type,
                Page = page,
                PageSize = pageSize,
                Keyword = newKeyword,
                UserID = userId,
                Sort = sort
            }).ToList();

            return new Tuple<List<FileModel>, int>(files, total);
        }

        public string SuggestRestoreName(string name)
        {
            return $"{name} (Khôi phục {DateTime.Now.ToString("yyyyMMddHHmmss")})";
        }

        public List<FileModel> GetByFolderTrees(List<string> folderIds)
        {
            List<FileModel> files = _iCore2Context.Query<FileModel>("EXEC PROC_GetFileMultiChildrens @IDs", new
            {
                IDs = string.Join(",", folderIds)
            }).ToList();

            return files;
        }

        public string SuggestGmailName(string name)
        {
            return $"{name} (Từ gmail {DateTime.Now.ToString("yyyyMMddHHmmss")})";
        }

        public string GenerateCode(FileConstants.Types type)
        {
            string code = "";

            DateTime now = DateTime.Now;

            string nowString = now.ToString("yyyyMMddHHmmss");
            string tickString = now.Ticks.ToString().Substring(10);

            switch (type)
            {
                case FileConstants.Types.Sound:
                    code += "AT";
                    break;
                case FileConstants.Types.Image:
                    code += "HA";
                    break;
                case FileConstants.Types.Video:
                    code += "PA";
                    break;
                case FileConstants.Types.Document:
                    code += "TL";
                    break;
                case FileConstants.Types.ThreeD:
                    code += "3D";
                    break;
            }

            code += nowString + tickString;

            return code;
        }

        public string SuggestCopyName(string name)
        {
            return "Bản sao của " + name;
        }

        public bool CheckExistStorageNumber(string storageNumber)
        {
            int checkExist = _iCore2Context.Query<int>("SELECT COUNT(ID) FROM Files WHERE StorageNumber = @StorageNumber", new
            {
                StorageNumber = storageNumber
            }).FirstOrDefault();

            return checkExist > 0 ? true : false;
        }

        public bool CheckExistStorageNumberWithoutID(string storageNumber, string id)
        {
            int checkExist = _iCore2Context.Query<int>("SELECT COUNT(ID) FROM Files WHERE StorageNumber = @StorageNumber AND ID != @ID", new
            {
                StorageNumber = storageNumber,
                ID = id
            }).FirstOrDefault();

            return checkExist > 0 ? true : false;
        }
    }
}
