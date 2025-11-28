using AIDI.Core.Caches;
using AIDI.Core.CloudCDNs;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Services.Folders;
using AIDI.Core.Services.Monuments;
using AIDI.Core.Utils;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.CloudCDNs;
using AIDI.JS.Folders;
using AIDI.Model.Config;
using AIDI.Model.Databases.FileData;
using AIDI.Model.Databases.Files;
using AIDI.Model.Databases.Folders;
using AIDI.Model.Databases.MonumentFiles;
using AIDI.Model.Databases.Monuments;
using AIDI.Model.Databases.MonumentSections;
using AIDI.Model.Systems.CloudCDNs;
using Dapper;
using Google.Type;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.MonumentFiles
{
    public interface IMonumentFileService : IEntityService<MonumentFileModel>
    {
        List<string> Create(List<MonumentFileModel> monumentFileModels, IDbTransaction iDBTransaction = null);

        bool DeleteByMonument(string monumentId, IDbTransaction iDBTransaction = null);

        bool DeleteByMonument(List<string> ids, string userId, string monumentId, IDbTransaction iDBTransaction = null);

        List<MonumentFileModel> GetByMonument(string id);

        bool UploadStorage(string monumentId, CloneFileJS cloneFileJS);

        bool UploadStorageFile(List<MonumentFileModel> monumentFileModels, FolderModel folderModel, CloneFileJS cloneFileJS, List<FileModel> fileModels, List<FileDataModel> fileDataModels);
    }

    public class MonumentFileService : EntityService<MonumentFileModel>, IMonumentFileService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;
        private readonly IMonumentService _iMonumentService;
        private readonly IFolderService _iFolderService;
        private readonly ICloudCDNUploadQueueService _iCloudCDNUploadQueueService;
        private readonly IFileService _iFileService;
        private readonly IFileDataService _iFileDataService;

        public MonumentFileService() { }

        public MonumentFileService(IDbConnection db) : base(db) { }

        public MonumentFileService(ICacheService iCacheService, ICore2Context iCore2Context, IMonumentService iMonumentService, IFolderService iFolderService, IFileService iFileService, IFileDataService iFileDataService, ICloudCDNUploadQueueService iCloudCDNUploadQueueService)
        {
            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
            _iMonumentService = iMonumentService;
            _iFolderService = iFolderService;
            _iFileService = iFileService;
            _iFileDataService = iFileDataService;
            _iCloudCDNUploadQueueService = iCloudCDNUploadQueueService;
        }

        public List<string> Create(List<MonumentFileModel> monumentFileModels, IDbTransaction iDBTransaction = null)
        {
            List<string> ids = new List<string>();

            for (int i = 0; i < monumentFileModels.Count; i++)
            {
                monumentFileModels[i].ID = string.IsNullOrEmpty(monumentFileModels[i].ID) ? Guid.NewGuid().ToString() : monumentFileModels[i].ID;

                ids.Add(monumentFileModels[i].ID);
            }

            int execute = _iCore2Context.ExecuteWithTransaction("INSERT INTO MonumentFiles (ID, [FileName], Link, [Type], Size, Mode, MonumentID, CreatedDate, CreatedBy, Extension) SELECT ID, [FileName], Link, [Type], Size, Mode, MonumentID,  CAST(CreatedDate AS DATETIME) AS CreatedDate, CreatedBy, Extension FROM OPENJSON(@Json) WITH (ID VARCHAR(50), [FileName] NVARCHAR(500), Link NVARCHAR(MAX), [Type] INT, Size FLOAT, Mode INT, MonumentID VARCHAR(50), CreatedDate DATETIMEOFFSET, CreatedBy VARCHAR(50), Extension VARCHAR(50));", new
            {
                Json = JsonConvert.SerializeObject(monumentFileModels)
            }, iDBTransaction);

            if (execute != ids.Count)
            {
                return null;
            }

            return ids;
        }

        public bool DeleteByMonument(string monumentId, IDbTransaction iDBTransaction = null)
        {
            _iCore2Context.ExecuteWithTransaction("UPDATE MonumentFiles SET IsDeleted = 1 WHERE MonumentID = @MonumentID", new
            {
                MonumentID = monumentId
            }, iDBTransaction);

            return true;
        }

        public bool DeleteByMonument(List<string> ids, string userId, string monumentId, IDbTransaction iDBTransaction = null)
        {
            _iCore2Context.ExecuteWithTransaction("UPDATE MonumentFiles SET IsDeleted = 1, DeletedBy = @UserID, DeletedDate = GETDATE() WHERE MonumentID = @MonumentID AND ID IN @IDs", new
            {
                MonumentID = monumentId,
                IDs = ids,
                UserID = userId
            }, iDBTransaction);

            return true;
        }

        public List<MonumentFileModel> GetByMonument(string id)
        {
            List<MonumentFileModel> monumentFiles = _iCore2Context.Query<MonumentFileModel>("SELECT * FROM MonumentFiles WHERE MonumentID = @MonumentID AND ISNULL(IsDeleted, 0) = 0", new
            {
                MonumentID = id
            }).ToList();

            return monumentFiles;
        }

        public bool UploadStorageFile(List<MonumentFileModel> monumentFileModels, FolderModel folderModel, CloneFileJS cloneFileJS, List<FileModel> fileModels, List<FileDataModel> fileDataModels)
        {
            System.DateTime now = System.DateTime.Now;
            int year = now.Year;
            int month = now.Month;
            int day = now.Day;
            FileModel fileModel = null;
            FileDataModel fileDataModel = null;
            ResponseCloneFileModel responseCloneFile = null;

            for (int i = 0; i < monumentFileModels.Count; i++)
            {
                fileModel = new FileModel
                {
                    ID = Guid.NewGuid().ToString(),
                    Name = Path.GetFileNameWithoutExtension(monumentFileModels[i].FileName),
                    Type = folderModel.Type,
                    FolderID = folderModel.ID,
                    Extension = monumentFileModels[i].Extension,
                    Code = "",
                    UserID = folderModel.UserID,
                    CreatedDate = now,
                    CreatedBy = folderModel.UserID,
                    RefID = folderModel.RefID,
                    RefType = folderModel.RefType
                };

                fileDataModel = new FileDataModel
                {
                    ID = Guid.NewGuid().ToString(),
                    FileID = fileModel.ID,
                    FileName = monumentFileModels[i].FileName,
                    Size = monumentFileModels[i].Size,
                    Extension = monumentFileModels[i].Extension
                };

                cloneFileJS.Path = monumentFileModels[i].Link;
                cloneFileJS.Folder = PathConstant.Storage.File.Replace("{0}", year.ToString()).Replace("{1}", month.ToString("D2")).Replace("{2}", day.ToString("D2")).Replace("{3}", fileModel.UserID);

                responseCloneFile = _iCloudCDNUploadQueueService.QueueCloneTask(cloneFileJS).Result;

                if (responseCloneFile != null && responseCloneFile.Status == 200)
                {
                    fileDataModel.File = responseCloneFile.Data.Path;

                    fileModels.Add(fileModel);
                    fileDataModels.Add(fileDataModel);
                }
            }

            return true;
        }

        public bool UploadStorage(string monumentId, CloneFileJS cloneFileJS)
        {
            MonumentModel monument = _iMonumentService.Get(monumentId);

            List<MonumentFileModel> monumentFiles = GetByMonument(monumentId);

            cloneFileJS.UserID = monument.UserID;

            FolderModel folderModel = null;
            FolderModel folderModelChildren = null;
            List<FileModel> fileModels = new List<FileModel>();
            List<FileDataModel> fileDataModels = new List<FileDataModel>();
            FileModel fileModel = null;
            FileDataModel fileDataModel = null;
            ResponseCloneFileModel responseCloneFile = null;

            List<MonumentFileModel> checkHaveFolderImage = monumentFiles.Where(p => p.Type == (int)FileConstants.Types.Image).ToList();
            List<MonumentFileModel> checkHaveFolderDocument = monumentFiles.Where(p => p.Type == (int)FileConstants.Types.Document).ToList();
            List<MonumentFileModel> checkHaveFolderModel3D = monumentFiles.Where(p => p.Mode == (int)MonumentFileConstants.Modes.FileModel3D).ToList();

            List<MonumentFileModel> checkHaveFolderAvatar = monumentFiles.Where(p => p.Mode == (int)MonumentFileConstants.Modes.ImageAvatar2).ToList();
            List<MonumentFileModel> checkHaveFolderFileImageStructure = monumentFiles.Where(p => p.Type == (int)FileConstants.Types.Image && p.Mode == (int)MonumentFileConstants.Modes.FileStructrue).ToList();
            List<MonumentFileModel> checkHaveFolderFileDocumentStructure = monumentFiles.Where(p => p.Type == (int)FileConstants.Types.Document && p.Mode == (int)MonumentFileConstants.Modes.FileStructrue).ToList();
            List<MonumentFileModel> checkHaveFolderFileImageTech = monumentFiles.Where(p => p.Type == (int)FileConstants.Types.Image && p.Mode == (int)MonumentFileConstants.Modes.ImageTech).ToList();
            List<MonumentFileModel> checkHaveFolderFileImageMap = monumentFiles.Where(p => p.Type == (int)FileConstants.Types.Image && p.Mode == (int)MonumentFileConstants.Modes.FileMap).ToList();
            List<MonumentFileModel> checkHaveFolderFileDocumentMap = monumentFiles.Where(p => p.Type == (int)FileConstants.Types.Document && p.Mode == (int)MonumentFileConstants.Modes.FileMap).ToList();
            List<MonumentFileModel> checkHaveFolderFileDocumentRecognitionDecision = monumentFiles.Where(p => p.Mode == (int)MonumentFileConstants.Modes.FileRecognitionDecision && p.Type == (int)FileConstants.Types.Document).ToList();
            List<MonumentFileModel> checkHaveFolderFileImageRecognitionDecision = monumentFiles.Where(p => p.Mode == (int)MonumentFileConstants.Modes.FileRecognitionDecision && p.Type == (int)FileConstants.Types.Image).ToList();
            List<MonumentFileModel> checkHaveFolderFileDocumentRating = monumentFiles.Where(p => p.Mode == (int)MonumentFileConstants.Modes.FileRating && p.Type == (int)FileConstants.Types.Document).ToList();
            List<MonumentFileModel> checkHaveFolderFileImageRating = monumentFiles.Where(p => p.Mode == (int)MonumentFileConstants.Modes.FileRating && p.Type == (int)FileConstants.Types.Image).ToList();

            folderModel = new FolderModel
            {
                Name = monument.Name,
                UserID = monument.UserID,
                CreatedBy = monument.UserID,
                CreatedDate = System.DateTime.Now,
                Level = 0,
                RefID = monumentId,
                RefType = (int)FolderConstants.RefTypes.MonumentPrivate
            };

            folderModelChildren = new FolderModel
            {
                UserID = monument.UserID,
                CreatedBy = monument.UserID,
                CreatedDate = System.DateTime.Now,
                Level = 0,
                RefID = monumentId,
                RefType = (int)FolderConstants.RefTypes.MonumentPrivate
            };

            if (checkHaveFolderImage.Count > 0)
            {
                folderModel.ID = Guid.NewGuid().ToString();
                folderModel.Type = (int)FolderConstants.Types.Image;

                _iFolderService.Create(folderModel);

                if (checkHaveFolderAvatar.Count > 0)
                {
                    folderModelChildren.ID = Guid.NewGuid().ToString();
                    folderModelChildren.Type = folderModel.Type;
                    folderModelChildren.ParentID = folderModel.ID;
                    folderModelChildren.Name = "Hình đại diện";

                    _iFolderService.Create(folderModelChildren);

                    UploadStorageFile(checkHaveFolderAvatar, folderModelChildren, cloneFileJS, fileModels, fileDataModels);
                }

                if (checkHaveFolderFileImageStructure.Count > 0)
                {
                    folderModelChildren.ID = Guid.NewGuid().ToString();
                    folderModelChildren.Type = folderModel.Type;
                    folderModelChildren.ParentID = folderModel.ID;
                    folderModelChildren.Name = "Kiến trúc";

                    _iFolderService.Create(folderModelChildren);

                    UploadStorageFile(checkHaveFolderFileImageStructure, folderModelChildren, cloneFileJS, fileModels, fileDataModels);
                }

                if (checkHaveFolderFileImageTech.Count > 0)
                {
                    folderModelChildren.ID = Guid.NewGuid().ToString();
                    folderModelChildren.Type = folderModel.Type;
                    folderModelChildren.ParentID = folderModel.ID;
                    folderModelChildren.Name = "Bản vẽ kỹ thuật";

                    _iFolderService.Create(folderModelChildren);

                    UploadStorageFile(checkHaveFolderFileImageTech, folderModelChildren, cloneFileJS, fileModels, fileDataModels);
                }

                if (checkHaveFolderFileDocumentMap.Count > 0)
                {
                    folderModelChildren.ID = Guid.NewGuid().ToString();
                    folderModelChildren.Type = folderModel.Type;
                    folderModelChildren.ParentID = folderModel.ID;
                    folderModelChildren.Name = "Bản đồ khoanh vùng";

                    _iFolderService.Create(folderModelChildren);

                    UploadStorageFile(checkHaveFolderFileDocumentMap, folderModelChildren, cloneFileJS, fileModels, fileDataModels);
                }

                if (checkHaveFolderFileImageRecognitionDecision.Count > 0)
                {
                    folderModelChildren.ID = Guid.NewGuid().ToString();
                    folderModelChildren.Type = folderModel.Type;
                    folderModelChildren.ParentID = folderModel.ID;
                    folderModelChildren.Name = "Quyết định công nhận";

                    _iFolderService.Create(folderModelChildren);

                    UploadStorageFile(checkHaveFolderFileImageRecognitionDecision, folderModelChildren, cloneFileJS, fileModels, fileDataModels);
                } 

                if (checkHaveFolderFileImageRating.Count > 0)
                {
                    folderModelChildren.ID = Guid.NewGuid().ToString();
                    folderModelChildren.Type = folderModel.Type;
                    folderModelChildren.ParentID = folderModel.ID;
                    folderModelChildren.Name = "Xếp hạng";

                    _iFolderService.Create(folderModelChildren);

                    UploadStorageFile(checkHaveFolderFileImageRating, folderModelChildren, cloneFileJS, fileModels, fileDataModels);
                }
            }

            if (checkHaveFolderDocument.Count > 0)
            {
                folderModel.ID = Guid.NewGuid().ToString();
                folderModel.Type = (int)FolderConstants.Types.Document;

                _iFolderService.Create(folderModel);

                if (checkHaveFolderFileDocumentStructure.Count > 0)
                {
                    folderModelChildren.ID = Guid.NewGuid().ToString();
                    folderModelChildren.Type = folderModel.Type;
                    folderModelChildren.ParentID = folderModel.ID;
                    folderModelChildren.Name = "Kiến trúc";

                    _iFolderService.Create(folderModelChildren);

                    UploadStorageFile(checkHaveFolderFileDocumentStructure, folderModelChildren, cloneFileJS, fileModels, fileDataModels);
                }

                if (checkHaveFolderFileDocumentMap.Count > 0)
                {
                    folderModelChildren.ID = Guid.NewGuid().ToString();
                    folderModelChildren.Type = folderModel.Type;
                    folderModelChildren.ParentID = folderModel.ID;
                    folderModelChildren.Name = "Bản đồ khoanh vùng";

                    _iFolderService.Create(folderModelChildren);

                    UploadStorageFile(checkHaveFolderFileDocumentMap, folderModelChildren, cloneFileJS, fileModels, fileDataModels);
                }

                if (checkHaveFolderFileDocumentRecognitionDecision.Count > 0)
                {
                    folderModelChildren.ID = Guid.NewGuid().ToString();
                    folderModelChildren.Type = folderModel.Type;
                    folderModelChildren.ParentID = folderModel.ID;
                    folderModelChildren.Name = "Quyết định công nhận";

                    _iFolderService.Create(folderModelChildren);

                    UploadStorageFile(checkHaveFolderFileDocumentRecognitionDecision, folderModelChildren, cloneFileJS, fileModels, fileDataModels);
                }

                if (checkHaveFolderFileDocumentRating.Count > 0)
                {
                    folderModelChildren.ID = Guid.NewGuid().ToString();
                    folderModelChildren.Type = folderModel.Type;
                    folderModelChildren.ParentID = folderModel.ID;
                    folderModelChildren.Name = "Xếp hạng";

                    _iFolderService.Create(folderModelChildren);

                    UploadStorageFile(checkHaveFolderFileDocumentRating, folderModelChildren, cloneFileJS, fileModels, fileDataModels);
                }
            }

            if (checkHaveFolderModel3D.Count > 0)
            {
                folderModel.ID = Guid.NewGuid().ToString();
                folderModel.Type = (int)FolderConstants.Types._3D;

                _iFolderService.Create(folderModel);

                UploadStorageFile(checkHaveFolderModel3D, folderModel, cloneFileJS, fileModels, fileDataModels);
            }

            if (fileModels.Count > 0)
            {
                _iFileService.Creates(fileModels);
            }

            if (fileDataModels.Count > 0)
            {
                _iFileDataService.Create(fileDataModels);
            }

            return true;
        }
    }
}
