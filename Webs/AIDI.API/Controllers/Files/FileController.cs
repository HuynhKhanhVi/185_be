using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.CloudCDNs;
using AIDI.Core.Extensions;
using AIDI.Core.Filters;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Folders;
using AIDI.Core.Services.Users;
using AIDI.Core.Utils;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.JS.CloudCDNs;
using AIDI.JS.Files;
using AIDI.JS.Folders;
using AIDI.JS.Staffs;
using AIDI.Model.Config;
using AIDI.Model.Databases.Districts;
using AIDI.Model.Databases.Fields;
using AIDI.Model.Databases.FileData;
using AIDI.Model.Databases.Files;
using AIDI.Model.Databases.FileShares;
using AIDI.Model.Databases.Folders;
using AIDI.Model.Databases.Users;
using AIDI.Model.Databases.Wards;
using AIDI.Model.Systems.CloudCDNs;
using AIDI.ViewModel.Staffs;
using IdentityServer4.Extensions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySqlX.XDevAPI.Common;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static AIDI.Define.ConfigConstants;
using static AIDI.Define.LanguageConstants;

namespace AIDI.API.Controllers.Wards
{
    public class FileController : CMSController
    {
        private ICore2Context _iCore2Context;
        private IUserService _iUserService;
        private ILogActionService _iLogActionService;
        private IFileService _iFileService;
        private IFolderService _iFolderService;
        private IWebHostEnvironment _iWebHostEnvironment;
        private IFileDataService _iFileDataService;
        private IFileShareService _iFileShareService;
        private ICloudCDNService _iCloudCDNService;
        private ICloudCDNUploadQueueService _iCloudCDNUploadQueueService;

        public FileController(IHttpContextAccessor accessor, ICore2Context iCore2Context, IUserService iUserService, ILogActionService iLogActionService, IFileService iFileService, IFolderService iFolderService, IWebHostEnvironment iWebHostEnvironment, IFileDataService iFileDataService, IFileShareService iFileShareService, ICloudCDNService iCloudCDNService, ICloudCDNUploadQueueService iCloudCDNUploadQueueService) : base(accessor)
        {
            _iCore2Context = iCore2Context;
            _iUserService = iUserService;
            _iLogActionService = iLogActionService;
            _iFileService = iFileService;
            _iFolderService = iFolderService;
            _iWebHostEnvironment = iWebHostEnvironment;
            _iFileDataService = iFileDataService;
            _iFileShareService = iFileShareService;
            _iCloudCDNService = iCloudCDNService;
            _iCloudCDNUploadQueueService = iCloudCDNUploadQueueService;
        }

        [HttpPost("Test")]
        [Authorize]
        public async Task<IActionResult> Test(IFormFile file)
        {
            UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();

            uploadFileJS.File = file;
            uploadFileJS.IsPrivate = false;

            ResponseUploadFileModel responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);

            return Ok(responseUploadFile);
        }

        /// <summary>
        /// Chia sẻ tệp tin
        /// </summary>
        [HttpPut("Share")]
        [ValidateModel]
        [Authorize]
        public IActionResult Share([FromBody] ShareFileJS shareFileJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<FileModel> files = _iFileService.Gets(shareFileJS.IDs);

                if (files.Count != shareFileJS.IDs.Count)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.NotExist, headerLanguage), data: resultJs);
                }

                bool checkUserRole = files.Any(p => p.UserID != currentUser.ID);

                if (checkUserRole)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.UserNotRole, headerLanguage), data: resultJs);
                }

                bool checkExistFolder = _iFolderService.CheckExistShare(shareFileJS.FolderID, currentUser.ID);

                if (!checkExistFolder)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.FolderEmpty, headerLanguage), data: resultJs);
                }

                List<FileShareModel> fileShares = new List<FileShareModel>();

                for (int i = 0; i < shareFileJS.IDs.Count; i++)
                {
                    fileShares.Add(new FileShareModel
                    {
                        FileID = shareFileJS.IDs[i],
                        FolderID = shareFileJS.FolderID,
                        CreatedBy = currentUser.ID,
                        CreatedDate = DateTime.Now,
                        ID = Guid.NewGuid().ToString()
                    });
                }

                bool execute = _iFileShareService.Create(fileShares);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.ShareFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.File, ActionConstants.File.Share), LogActionConstants.Content.File.Share(currentUser.ID, string.Join("|", shareFileJS.IDs)), DateTime.Now, HttpContext, string.Join("|", shareFileJS.IDs));

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.ShareSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Download tệp tin
        /// </summary>
        [HttpGet("Download")]
        public IActionResult Download([FromQuery] string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                if (string.IsNullOrEmpty(id))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.DataInvalid, headerLanguage), data: resultJs);
                }

                FileDataModel fileData = _iFileDataService.Get(id);

                if (fileData == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.NotExistFile, headerLanguage), data: resultJs);
                }

                string filePath = Path.Combine(_iWebHostEnvironment.WebRootPath, fileData.File);

                if (!System.IO.File.Exists(filePath))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.NotExistFile, headerLanguage), data: resultJs);
                }

                byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);

                string contentType = FileUtil.GetContentType(filePath);

                // Đặt Content-Disposition để trình duyệt tải xuống ngay lập tức
                Response.Headers["Content-Disposition"] = $"attachment; filename={fileData.FileName}";

                return File(fileBytes, contentType, fileData.FileName);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Lấy chi tiết tệp tin
        /// </summary>
        [HttpGet("Detail")]
        [Authorize]
        public IActionResult Detail(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                FileModel file = _iFileService.Detail(id);

                List<FileDataModel> fileDatas = _iFileDataService.Gets(id);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    file = file,
                    fileDatas = fileDatas
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Đổi tên tệp tin
        /// </summary>
        [HttpPut("Rename")]
        [ValidateModel]
        public IActionResult Rename([FromBody] RenameFileJS renameFileJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string suggestName = "";

                FileModel file = _iFileService.Get(renameFileJS.ID);

                if (file == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.NotExist, headerLanguage), data: resultJs);
                }

                if (file.UserID != currentUser.ID)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.UserNotRole, headerLanguage), data: resultJs);
                }

                bool checkExistName = _iFileService.CheckExistNameWithinUserIDFolder(renameFileJS.Name, currentUser.ID, file.FolderID);

                if (checkExistName)
                {
                    suggestName = _iFileService.SuggestName(renameFileJS.Name);

                    errors.Add(FileModel.Instance.NameOf_Name, LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.NameExist, headerLanguage));
                }

                if (errors.Count > 0)
                {
                    resultJs.data = new
                    {
                        suggestName = suggestName
                    };

                    return ResponseServerExtension.Failure2(this, message: null, data: resultJs, errors: errors);
                }

                FileModel fileModel = new FileModel
                {
                    ID = renameFileJS.ID,
                    Name = renameFileJS.Name,
                    ModifiedBy = currentUser.ID,
                    ModifiedDate = DateTime.Now
                };

                bool execute = _iFileService.Rename(fileModel);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.RenameFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.File, ActionConstants.File.Rename), LogActionConstants.Content.File.Rename(currentUser.ID, renameFileJS.ID), DateTime.Now, HttpContext, renameFileJS.ID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {

                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.RenameSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Pin tệp tin
        /// </summary>
        [HttpPut("Pin")]
        [Authorize]
        public IActionResult Pin([FromBody] PinFileJS pinFileJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                FileModel file = _iFileService.Get(pinFileJS.ID);

                if (file == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.NotExist, headerLanguage), data: resultJs);
                }

                if (file.UserID != currentUser.ID)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.UserNotRole, headerLanguage), data: resultJs);
                }

                bool execute = _iFileService.Pin(pinFileJS.ID, pinFileJS.IsPin);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.PinFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.File, ActionConstants.File.Pin), LogActionConstants.Content.File.Pin(currentUser.ID, pinFileJS.ID), DateTime.Now, HttpContext, pinFileJS.ID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.PinSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Nhân bản tệp tin
        /// </summary>
        /// <param name="copyFileJS"></param>
        /// <returns></returns>
        [HttpPut("Copy")]
        [ValidateModel]
        [Authorize]
        public IActionResult Copy([FromBody] CopyFileJS copyFileJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                FileModel file = _iFileService.Get(copyFileJS.ID);

                if (file == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.NotExist, headerLanguage), data: resultJs);
                }

                if ((file.IsTrashed ?? false))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.Trashed, headerLanguage), data: resultJs);
                }

                FolderModel folderOrginal = _iFolderService.Get(file.FolderID);

                if (folderOrginal == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NotExist, headerLanguage), data: resultJs);
                }

                if ((folderOrginal.IsTrashed ?? false))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.Trashed, headerLanguage), data: resultJs);
                }

                if (folderOrginal.UserID != userId)
                {
                    bool checkHasPermission = _iFolderService.CheckHasPermissionShareInFolder(folderOrginal.ID, userId);

                    if (!checkHasPermission)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.UserNotRole, headerLanguage), data: resultJs);
                    }
                }

                if (!string.IsNullOrEmpty(copyFileJS.FolderID))
                {
                    FolderModel folder = _iFolderService.Get(copyFileJS.FolderID);

                    if (folder == null)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NotExist, headerLanguage), data: resultJs);
                    }

                    if ((folder.IsTrashed ?? false))
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.Trashed, headerLanguage), data: resultJs);
                    }

                    if (((folderOrginal.IsShare ?? false) && (folder.IsShare ?? false)))
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.AcceptCopyShareToPersonal, headerLanguage), data: resultJs);
                    }
                }

                List<FileDataModel> fileDataModels = _iFileDataService.GetByFileId(copyFileJS.ID);

                FileModel fileClone = new FileModel();
                List<FileDataModel> fileDataClones = new List<FileDataModel>();
                FileDataModel fileDataCloneTemp = new FileDataModel();

                string id = Guid.NewGuid().ToString();

                PropertyCopier<FileModel, FileModel>.Copy(file, fileClone);

                fileClone.ID = id;
                fileClone.CreatedBy = userId;
                fileClone.CreatedDate = DateTime.Now;
                fileClone.ModifiedDate = null;
                fileClone.ModifiedBy = null;
                fileClone.Name = _iFileService.SuggestCopyName(file.Name);

                if (!string.IsNullOrEmpty(copyFileJS.FolderID))
                {
                    fileClone.FolderID = copyFileJS.FolderID;
                }

                for (int j = 0; j < fileDataModels.Count; j++)
                {
                    fileDataCloneTemp = new FileDataModel();

                    PropertyCopier<FileDataModel, FileDataModel>.Copy(fileDataModels[j], fileDataCloneTemp);

                    fileDataCloneTemp.ID = Guid.NewGuid().ToString();
                    fileDataCloneTemp.FileID = id;

                    fileDataClones.Add(fileDataCloneTemp);
                }

                bool execute = _iFileService.Create(fileClone);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.CopyFileFailure, headerLanguage), data: resultJs);
                }

                execute = _iFileDataService.Create(fileDataClones);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.CopyFileFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.File, ActionConstants.File.CopyFile), LogActionConstants.Content.File.CopyFile(userId, file.ID, id), DateTime.Now, HttpContext, JsonConvert.SerializeObject(new
                {
                    data1 = file.ID,
                    data2 = id
                }));

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.CopyFileSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Thêm tệp tin vào thư mục chia s
        /// </summary>
        [HttpPost("AddFileToShareFolder")]
        [ValidateModel]
        [Authorize]
        public IActionResult AddFileToShareFolder([FromBody] AddFileToShareFolderJS addFileToShareFolderJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<FileModel> files = _iFileService.Gets(addFileToShareFolderJS.IDs);

                if (files.Count <= 0)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.NotExist, headerLanguage), data: resultJs);
                }

                FolderModel folder = _iFolderService.Get(addFileToShareFolderJS.FolderID);

                if (folder == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NotExist, headerLanguage), data: resultJs);
                }

                List<FileModel> fileInFolders = _iFileService.GetByFolder(addFileToShareFolderJS.FolderID);

                List<FileDataModel> fileDatas = _iFileDataService.GetsByFileId(addFileToShareFolderJS.IDs);

                string id = "";

                FileModel fileCloneTemp = new FileModel();
                List<FileDataModel> fileDataCloneTemps = null;
                FileDataModel fileDataCloneTemp = new FileDataModel();

                List<FileModel> fileClones = new List<FileModel>();
                List<FileDataModel> fileDataClones = new List<FileDataModel>();

                for (int i = 0; i < files.Count; i++)
                {
                    fileCloneTemp = new FileModel();

                    id = Guid.NewGuid().ToString();

                    PropertyCopier<FileModel, FileModel>.Copy(files[i], fileCloneTemp);

                    fileCloneTemp.ID = id;
                    fileCloneTemp.CreatedBy = userId;
                    fileCloneTemp.CreatedDate = DateTime.Now;
                    fileCloneTemp.ModifiedDate = null;
                    fileCloneTemp.ModifiedBy = null;
                    fileCloneTemp.FolderID = addFileToShareFolderJS.FolderID;

                    if (fileInFolders.FirstOrDefault(p => p.Name == fileCloneTemp.Name) != null) {
                        fileCloneTemp.Name = _iFileService.SuggestName(fileCloneTemp.Name);
                    }

                    fileClones.Add(fileCloneTemp);

                    fileDataCloneTemps = fileDatas.Where(p => p.FileID == files[i].ID).ToList();

                    for (int j = 0; j < fileDataCloneTemps.Count; j++)
                    {
                        fileDataCloneTemp = new FileDataModel();

                        PropertyCopier<FileDataModel, FileDataModel>.Copy(fileDataCloneTemps[j], fileDataCloneTemp);

                        fileDataCloneTemp.ID = Guid.NewGuid().ToString();
                        fileDataCloneTemp.FileID = id;

                        fileDataClones.Add(fileDataCloneTemp);
                    }
                }
                
                bool execute = _iFileService.Creates(fileClones);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.AddFileToShareFolderFailure, headerLanguage), data: resultJs);
                }

                execute = _iFileDataService.Create(fileDataClones);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.AddFileToShareFolderFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.File, ActionConstants.File.AddFileToShareFolder), LogActionConstants.Content.File.AddFileToShareFolder(userId, string.Join(", ", addFileToShareFolderJS.IDs), addFileToShareFolderJS.FolderID), DateTime.Now, HttpContext, JsonConvert.SerializeObject(new
                {
                    data1 = string.Join(", ", addFileToShareFolderJS.IDs),
                    data2 = addFileToShareFolderJS.FolderID
                }));

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.AddFileToShareFolderSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }


        /// <summary>
        /// Tạo tệp tin
        /// </summary>
        [HttpPost("Create")]
        [RequestSizeLimit(ConfigConstants.File.MAX_SIZE_FILE_3D_MB * 1024 * 1024)]
        [ValidateModel]  
        [Authorize]
        public async Task<IActionResult> Create([FromForm] CreateFileJS createFileJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                bool checkExistFolder = _iFolderService.CheckExist(createFileJS.FolderID);

                if (!checkExistFolder)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.NotExistFolder, headerLanguage), data: resultJs);
                }

                FolderModel folderModel = _iFolderService.Get(createFileJS.FolderID);

                if (folderModel == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.NotExistFolder, headerLanguage), data: resultJs);
                }

                bool checkExistStorageNumber = _iFileService.CheckExistStorageNumber(createFileJS.StorageNumber.Trim());

                if (checkExistStorageNumber)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.StorageNumberExist, headerLanguage), data: resultJs);
                }

                if (createFileJS.RiskRecovery == true && string.IsNullOrEmpty(createFileJS.RiskRecoveryStatus))
                {
                    errors.Add("riskRecoveryStatus", LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.RiskRecoveryStatusEmpty, headerLanguage));
                }

                //_iFileService.CheckExistNameWithinUserIDFolder(createFileJS.Name, userId, );

                for (int i = 0; i < createFileJS.Topics.Count; i++)
                {
                    if (string.IsNullOrEmpty(createFileJS.Topics[i]))
                    {
                        errors.Add(FileModel.Instance.NameOf_Topics, LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.TopicEmpty, headerLanguage));

                        return ResponseServerExtension.Failure2(this, errors: errors);
                    }
                }

                List<FileDataModel> fileDatas = new List<FileDataModel>();

                FileModel fileModel = null;

                List<FileModel> fileModels = new List<FileModel>();

                try
                {
                    List<IFormFile> files = Request.Form.Files.ToList();

                    if (files == null || files.Count <= 0)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.FileEmpty, headerLanguage), data: resultJs);
                    }

                    string extensionFile = "";
                    string fileId = "";

                    for (int i = 0; i < files.Count(); i++)
                    {
                        fileModel = new FileModel
                        {

                        };

                        PropertyCopier<CreateFileJS, FileModel>.Copy(createFileJS, fileModel);

                        fileModel.Topics = string.Join("|", createFileJS.Topics);

                        // fileModel.ID = fileId;
                        fileModel.UserID = userId;
                        fileModel.CreatedDate = DateTime.Now;
                        fileModel.CreatedBy = userId;

                        fileId = Guid.NewGuid().ToString();

                        fileModel.ID = fileId;

                        extensionFile = Path.GetExtension(files[i].FileName).ToLower();

                        if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionFile) != null)
                        {
                            if (!FileUtil.CheckSizeImage(files[i]))
                            {
                                string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                                return ResponseServerExtension.Failure(this, message: message);
                            }

                            fileModel.Type = (int)FileConstants.Types.Image;

                            fileModel.Extension = FileUtil.GetExtension(files[i]);

                            fileModel.Code = _iFileService.GenerateCode(FileConstants.Types.Image);

                            if (createFileJS.Time != null && createFileJS.Time > DateTime.Now)
                            {
                                errors.Add(FileModel.Instance.NameOf_Time, LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.TimeImageSmall, headerLanguage));

                                return ResponseServerExtension.Failure2(this, errors: errors);
                            }
                        }
                        else if (Constants.EXTENSION_FILE_SOUNDS.FirstOrDefault(p => p == extensionFile) != null)
                        {
                            if (!FileUtil.CheckSizeSound(files[i]))
                            {
                                string message = CheckDataMessageConstants.Global.FILE_SOUND_SIZE_MB_INVALID();

                                return ResponseServerExtension.Failure(this, message: message);
                            }

                            fileModel.Type = (int)FileConstants.Types.Sound;

                            fileModel.Extension = FileUtil.GetExtension(files[i]);

                            fileModel.Code = _iFileService.GenerateCode(FileConstants.Types.Sound);

                            if (createFileJS.Time != null && createFileJS.Time > DateTime.Now)
                            {
                                errors.Add(FileModel.Instance.NameOf_Time, LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.TimeAudioSmall, headerLanguage));

                                return ResponseServerExtension.Failure2(this, errors: errors);
                            }
                        }
                        else if (Constants.EXTENSION_FILE_VIDEOS.FirstOrDefault(p => p == extensionFile) != null)
                        {
                            if (!FileUtil.CheckSizeVideo(files[i]))
                            {
                                string message = CheckDataMessageConstants.Global.FILE_VIDEO_SIZE_MB_INVALID();

                                return ResponseServerExtension.Failure(this, message: message);
                            }

                            fileModel.Type = (int)FileConstants.Types.Video;

                            fileModel.Extension = FileUtil.GetExtension(files[i]);

                            fileModel.Code = _iFileService.GenerateCode(FileConstants.Types.Video);

                            if (createFileJS.Time != null && createFileJS.Time > DateTime.Now)
                            {
                                errors.Add(FileModel.Instance.NameOf_Time, LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.TimeVideoSmall, headerLanguage));

                                return ResponseServerExtension.Failure2(this, errors: errors);
                            }
                        }
                        else if (Constants.EXTENSION_FILE_DOCUMENTS.FirstOrDefault(p => p == extensionFile) != null)
                        {
                            if (!FileUtil.CheckSizeDocument(files[i]))
                            {
                                string message = CheckDataMessageConstants.Global.FILE_DOCUMENT_SIZE_MB_INVALID();

                                return ResponseServerExtension.Failure(this, message: message);
                            }

                            fileModel.Type = (int)FileConstants.Types.Document;

                            fileModel.Extension = FileUtil.GetExtension(files[i]);

                            fileModel.Code = _iFileService.GenerateCode(FileConstants.Types.Document);

                            if (createFileJS.Time != null && createFileJS.Time > DateTime.Now)
                            {
                                errors.Add(FileModel.Instance.NameOf_Time, LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.TimeDocumentSmall, headerLanguage));

                                return ResponseServerExtension.Failure2(this, errors: errors);
                            }
                        }
                        else if (Constants.EXTENSION_FILE_3DS.FirstOrDefault(p => p == extensionFile) != null)
                        {
                            if (!FileUtil.CheckSize3D(files[i]))
                            {
                                string message = CheckDataMessageConstants.Global.FILE_3D_SIZE_MB_INVALID();

                                return ResponseServerExtension.Failure(this, message: message);
                            }

                            fileModel.Type = (int)FileConstants.Types.ThreeD;

                            fileModel.Extension = FileUtil.GetExtension(files[i]);

                            fileModel.Code = _iFileService.GenerateCode(FileConstants.Types.ThreeD);

                            if (createFileJS.Time != null && createFileJS.Time > DateTime.Now)
                            {
                                errors.Add(FileModel.Instance.NameOf_Time, LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.TimeThreeDSmall, headerLanguage));

                                return ResponseServerExtension.Failure2(this, errors: errors);
                            }
                        }
                        else
                        {
                            string message = CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_INVALID();

                            return ResponseServerExtension.Failure(this, message: message);
                        }

                        fileModels.Add(fileModel);
                    }

                    DateTime dateTimeNow = DateTime.Now;

                    int year = dateTimeNow.Year;
                    int month = dateTimeNow.Month;
                    int day = dateTimeNow.Day;
                    string folder = "";
                    Tuple<string, string> file = null;
                    Tuple<int, string> thumbnail = null;
                    string thumbnailFile2 = "";

                    ResponseUploadFileModel responseUploadFile = null;
                    UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();

                    for (int i = 0; i < fileModels.Count(); i++)
                    {
                        folder = PathConstant.Storage.File.Replace("{0}", year.ToString()).Replace("{1}", month.ToString("D2")).Replace("{2}", day.ToString("D2")).Replace("{3}", userId);

                        uploadFileJS.File = files[i];
                        uploadFileJS.IsPrivate = true;
                        uploadFileJS.Folder = folder;

                        responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);

                        if (responseUploadFile.Status == 200)
                        {
                            fileDatas.Add(new FileDataModel
                            {
                                ID = Guid.NewGuid().ToString(),
                                FileID = fileModels[i].ID,
                                File = responseUploadFile.Data.Path,
                                FileName = responseUploadFile.Data.Name,
                                Extension = FileUtil.GetExtension(files[i]),
                                Size = FileUtil.GetSizeKB(files[i]),
                                File2 = responseUploadFile.Data.Thumbnail
                            });
                        }
                        else
                        {
                            return ResponseServerExtension.Failure(this, message: responseUploadFile.Message ?? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.UploadFileFailure, headerLanguage), data: resultJs);
                        }
                    }
                }
                catch
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.CreateFailure, headerLanguage), data: resultJs);
                }

                bool execute = _iFileService.Creates(fileModels);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.CreateFailure, headerLanguage), data: resultJs);
                }

                execute = _iFileDataService.Create(fileDatas);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.CreateFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.File, ActionConstants.Create), LogActionConstants.Content.File.Create(userId, string.Join("|", fileModels.Select(p => p.ID))), DateTime.Now, HttpContext, string.Join("|", fileModels.Select(p => p.ID)));

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.CreateSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Sửa tệp tin
        /// </summary>
        [HttpPut("Update")]
        [RequestSizeLimit(ConfigConstants.File.MAX_SIZE_FILE_3D_MB * 1024 * 1024)] 
        [ValidateModel]  
        [Authorize]
        public async Task<IActionResult> Update([FromForm] UpdateFileJS updateFileJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                FileModel fileModel = _iFileService.Get(updateFileJS.ID);

                if (fileModel == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.NotExist, headerLanguage), data: resultJs);
                }

                bool checkExistFolder = _iFolderService.CheckExist(updateFileJS.FolderID);

                if (!checkExistFolder)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.NotExistFolder, headerLanguage), data: resultJs);
                }

                bool checkExistStorageNumber = _iFileService.CheckExistStorageNumberWithoutID(updateFileJS.StorageNumber.Trim(), updateFileJS.ID);

                if (checkExistStorageNumber)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.StorageNumberExist, headerLanguage), data: resultJs);
                }

                if (updateFileJS.RiskRecovery == true && string.IsNullOrEmpty(updateFileJS.RiskRecoveryStatus))
                {
                    errors.Add("riskRecoveryStatus", LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.RiskRecoveryStatusEmpty, headerLanguage));
                }

                for (int i = 0; i < updateFileJS.Topics.Count; i++)
                {
                    if (string.IsNullOrEmpty(updateFileJS.Topics[i]))
                    {
                        errors.Add(FileModel.Instance.NameOf_Topics, LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.TopicEmpty, headerLanguage));

                        return ResponseServerExtension.Failure2(this, errors: errors);
                    }
                }

                string fileId = updateFileJS.ID;

                List<FileDataModel> fileDatas = new List<FileDataModel>();

                PropertyCopier<UpdateFileJS, FileModel>.Copy(updateFileJS, fileModel);

                fileModel.Topics = string.Join("|", updateFileJS.Topics);

                List<FileDataModel> fileDataOlds = _iFileDataService.GetByFileId(updateFileJS.ID);

                try
                {
                    List<IFormFile> files = Request.Form.Files.ToList();

                    if ((files == null || files.Count <= 0) && updateFileJS.FileDataDeleteIds != null && fileDataOlds.Count == updateFileJS.FileDataDeleteIds.Count)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.FileEmpty, headerLanguage), data: resultJs);
                    }

                    string extensionFile = "";

                    for (int i = 0; i < files.Count(); i++)
                    {
                        extensionFile = Path.GetExtension(files[i].FileName).ToLower();

                        if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionFile) != null)
                        {
                            if (!FileUtil.CheckSizeImage(files[i]))
                            {
                                string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                                return ResponseServerExtension.Failure(this, message: message);
                            }

                            fileModel.Type = (int)FileConstants.Types.Image;

                            fileModel.Extension = FileUtil.GetExtension(files[i]);

                            fileModel.Code = _iFileService.GenerateCode(FileConstants.Types.Image);

                            if (updateFileJS.Time != null && updateFileJS.Time > DateTime.Now)
                            {
                                errors.Add(FileModel.Instance.NameOf_Time, LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.TimeImageSmall, headerLanguage));

                                return ResponseServerExtension.Failure2(this, errors: errors);
                            }
                        }
                        else if (Constants.EXTENSION_FILE_SOUNDS.FirstOrDefault(p => p == extensionFile) != null)
                        {
                            if (!FileUtil.CheckSizeSound(files[i]))
                            {
                                string message = CheckDataMessageConstants.Global.FILE_SOUND_SIZE_MB_INVALID();

                                return ResponseServerExtension.Failure(this, message: message);
                            }

                            fileModel.Type = (int)FileConstants.Types.Sound;

                            fileModel.Extension = FileUtil.GetExtension(files[i]);

                            fileModel.Code = _iFileService.GenerateCode(FileConstants.Types.Sound);

                            if (updateFileJS.Time != null && updateFileJS.Time > DateTime.Now)
                            {
                                errors.Add(FileModel.Instance.NameOf_Time, LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.TimeAudioSmall, headerLanguage));

                                return ResponseServerExtension.Failure2(this, errors: errors);
                            }
                        }
                        else if (Constants.EXTENSION_FILE_VIDEOS.FirstOrDefault(p => p == extensionFile) != null)
                        {
                            if (!FileUtil.CheckSizeVideo(files[i]))
                            {
                                string message = CheckDataMessageConstants.Global.FILE_VIDEO_SIZE_MB_INVALID();

                                return ResponseServerExtension.Failure(this, message: message);
                            }

                            fileModel.Type = (int)FileConstants.Types.Video;

                            fileModel.Extension = FileUtil.GetExtension(files[i]);

                            fileModel.Code = _iFileService.GenerateCode(FileConstants.Types.Video);

                            if (updateFileJS.Time != null && updateFileJS.Time > DateTime.Now)
                            {
                                errors.Add(FileModel.Instance.NameOf_Time, LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.TimeVideoSmall, headerLanguage));

                                return ResponseServerExtension.Failure2(this, errors: errors);
                            }
                        }
                        else if (Constants.EXTENSION_FILE_DOCUMENTS.FirstOrDefault(p => p == extensionFile) != null)
                        {
                            if (!FileUtil.CheckSizeDocument(files[i]))
                            {
                                string message = CheckDataMessageConstants.Global.FILE_DOCUMENT_SIZE_MB_INVALID();

                                return ResponseServerExtension.Failure(this, message: message);
                            }

                            fileModel.Type = (int)FileConstants.Types.Document;

                            fileModel.Extension = FileUtil.GetExtension(files[i]);

                            fileModel.Code = _iFileService.GenerateCode(FileConstants.Types.Document);

                            if (updateFileJS.Time != null && updateFileJS.Time > DateTime.Now)
                            {
                                errors.Add(FileModel.Instance.NameOf_Time, LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.TimeDocumentSmall, headerLanguage));

                                return ResponseServerExtension.Failure2(this, errors: errors);
                            }
                        }
                        else if (Constants.EXTENSION_FILE_3DS.FirstOrDefault(p => p == extensionFile) != null)
                        {
                            if (!FileUtil.CheckSize3D(files[i]))
                            {
                                string message = CheckDataMessageConstants.Global.FILE_3D_SIZE_MB_INVALID();

                                return ResponseServerExtension.Failure(this, message: message);
                            }

                            fileModel.Type = (int)FileConstants.Types.ThreeD;

                            fileModel.Extension = FileUtil.GetExtension(files[i]);

                            fileModel.Code = _iFileService.GenerateCode(FileConstants.Types.ThreeD);

                            if (updateFileJS.Time != null && updateFileJS.Time > DateTime.Now)
                            {
                                errors.Add(FileModel.Instance.NameOf_Time, LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.TimeThreeDSmall, headerLanguage));

                                return ResponseServerExtension.Failure2(this, errors: errors);
                            }
                        }
                        else
                        {
                            string message = CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_INVALID();

                            return ResponseServerExtension.Failure(this, message: message);
                        }
                    }

                    DateTime dateTimeNow = DateTime.Now;

                    int year = dateTimeNow.Year;
                    int month = dateTimeNow.Month;
                    int day = dateTimeNow.Day;
                    string folder = "";
                    Tuple<string, string> file = null;

                    ResponseUploadFileModel responseUploadFile = null;
                    UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();

                    for (int i = 0; i < files.Count(); i++)
                    {
                        folder = PathConstant.Storage.File.Replace("{0}", year.ToString()).Replace("{1}", month.ToString("D2")).Replace("{2}", day.ToString("D2")).Replace("{3}", userId);

                        uploadFileJS.File = files[i];
                        uploadFileJS.IsPrivate = true;
                        uploadFileJS.Folder = folder;

                        responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);

                        // file = FileUtil.SaveFileImage(files[i], _iWebHostEnvironment.WebRootPath, folder);

                        if (responseUploadFile.Status == 200)
                        {
                            //if (fileModel.Type == (int)FileConstants.Types.Video)
                            //{
                            //    thumbnail = FileUtil.GetThumbnailVideo(files[i], AppDomain.CurrentDomain.BaseDirectory, _iWebHostEnvironment.WebRootPath, folder).Result;

                            //    if (thumbnail != null || thumbnail.Item1 != 0)
                            //    {
                            //        thumbnailFile2 = thumbnail.Item2;
                            //    }
                            //    else
                            //    {
                            //        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.UploadFileFailure, headerLanguage), data: resultJs);
                            //    }
                            //} 
                            //else if (fileModel.Type == (int)FileConstants.Types.Document)
                            //{

                            //}

                            fileDatas.Add(new FileDataModel
                            {
                                ID = Guid.NewGuid().ToString(),
                                FileID = fileId,
                                File = responseUploadFile.Data.Path,
                                FileName = responseUploadFile.Data.Name,
                                Extension = FileUtil.GetExtension(files[i]),
                                Size = FileUtil.GetSizeKB(files[i]),
                                File2 = responseUploadFile.Data.Thumbnail
                            });
                        }
                        else
                        {
                            return ResponseServerExtension.Failure(this, message: responseUploadFile.Message ?? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.UploadFileFailure, headerLanguage), data: resultJs);
                        }
                    }
                }
                catch
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.UpdateFailure, headerLanguage), data: resultJs);
                }

                fileModel.ID = fileId;
                fileModel.UserID = userId;
                fileModel.ModifiedDate = DateTime.Now;
                fileModel.ModifiedBy = userId;

                bool execute = _iFileService.Update(fileModel);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.UpdateFailure, headerLanguage), data: resultJs);
                }

                if (updateFileJS.FileDataDeleteIds != null && updateFileJS.FileDataDeleteIds.Count > 0)
                {
                    execute = _iFileDataService.Deletes(updateFileJS.FileDataDeleteIds);
                }

                if (fileDatas != null && fileDatas.Count > 0)
                {
                    execute = _iFileDataService.Create(fileDatas);
                }

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.UpdateFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.File, ActionConstants.Update), LogActionConstants.Content.File.Update(userId, fileId), DateTime.Now, HttpContext, fileId);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.UpdateSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Tải tệp tin
        /// </summary>
        [HttpPost("Upload")]
        [ValidateModel]  
        public IActionResult Upload([FromForm] CreateUploadFileJS createUploadFileJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                string fileId = Guid.NewGuid().ToString();

                List<FileDataModel> fileDatas = new List<FileDataModel>();

                FileModel fileModel = new FileModel
                {

                };

                string fileName = "";
                string fileExtension = "";

                try
                {
                    IFormFileCollection files = Request.Form.Files;

                    if (files == null || files.Count <= 0)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.FileEmpty, headerLanguage), data: resultJs);
                    }

                    IFormFile file = files[0];

                    if (file == null)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.FileEmpty, headerLanguage), data: resultJs);
                    }

                    string extensionFile = Path.GetExtension(file.FileName);

                    if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionFile) != null)
                    {
                        if (!FileUtil.CheckSizeImage(file))
                        {
                            string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                            return ResponseServerExtension.Failure(this, message: message);
                        }

                        fileModel.Type = (int)FileConstants.Types.Image;
                    }
                    else if (Constants.EXTENSION_FILE_SOUNDS.FirstOrDefault(p => p == extensionFile) != null)
                    {
                        if (!FileUtil.CheckSizeSound(file))
                        {
                            string message = CheckDataMessageConstants.Global.FILE_SOUND_SIZE_MB_INVALID();

                            return ResponseServerExtension.Failure(this, message: message);
                        }

                        fileModel.Type = (int)FileConstants.Types.Sound;
                    }
                    else if (Constants.EXTENSION_FILE_VIDEOS.FirstOrDefault(p => p == extensionFile) != null)
                    {
                        if (!FileUtil.CheckSizeVideo(file))
                        {
                            string message = CheckDataMessageConstants.Global.FILE_VIDEO_SIZE_MB_INVALID();

                            return ResponseServerExtension.Failure(this, message: message);
                        }

                        fileModel.Type = (int)FileConstants.Types.Video;
                    }
                    else if (Constants.EXTENSION_FILE_DOCUMENTS.FirstOrDefault(p => p == extensionFile) != null)
                    {
                        if (!FileUtil.CheckSizeDocument(file))
                        {
                            string message = CheckDataMessageConstants.Global.FILE_DOCUMENT_SIZE_MB_INVALID();

                            return ResponseServerExtension.Failure(this, message: message);
                        }

                        fileModel.Type = (int)FileConstants.Types.Document;
                    }
                    else
                    {
                        string message = CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_INVALID();

                        return ResponseServerExtension.Failure(this, message: message);
                    }

                    DateTime dateTimeNow = DateTime.Now;

                    int year = dateTimeNow.Year;
                    int month = dateTimeNow.Month;
                    int day = dateTimeNow.Day;
                    string folder = "";
                    Tuple<string, string> fileItem = null;

                    folder = PathConstant.Storage.File.Replace("{0}", year.ToString()).Replace("{1}", month.ToString()).Replace("{2}", day.ToString()).Replace("{3}", currentUser.ID);

                    fileItem = FileUtil.SaveFileImage(file, _iWebHostEnvironment.WebRootPath, folder);

                    if (fileItem != null)
                    {
                        fileDatas.Add(new FileDataModel
                        {
                            ID = Guid.NewGuid().ToString(),
                            FileID = fileId,
                            File = fileItem.Item1,
                            FileName = fileItem.Item2,
                            Extension = FileUtil.GetExtension(file)                                     ,
                            Size = FileUtil.GetSizeMB(file)
                        });

                        fileName = Path.GetFileNameWithoutExtension(fileItem.Item2);

                        fileExtension = Path.GetExtension(fileItem.Item2);
                    }
                    else
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.CreateFailure, headerLanguage), data: resultJs);
                    }
                }
                catch
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.CreateFailure, headerLanguage), data: resultJs);
                }

                fileModel.ID = fileId;
                fileModel.Name = fileName;
                fileModel.UserID = currentUser.ID;
                fileModel.CreatedDate = DateTime.Now;
                fileModel.CreatedBy = currentUser.ID;
                fileModel.IsOther = true;
                fileModel.FolderID = createUploadFileJS.FolderID;
                fileModel.Extension = fileExtension.Replace(".", "");

                bool execute = _iFileService.Create(fileModel);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.CreateFailure, headerLanguage), data: resultJs);
                }

                execute = _iFileDataService.Create(fileDatas);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.CreateFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.File, ActionConstants.Create), LogActionConstants.Content.File.Create(currentUser.ID, fileId), DateTime.Now, HttpContext, fileId);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.CreateSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Di chuyển tệp tin
        /// </summary>
        [HttpPut("Transfer")]
        [ValidateModel]
        [Authorize]
        public IActionResult Transfer([FromBody] TransferFileJS transferFileJS)
        {   
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                FileModel file = _iFileService.Get(transferFileJS.ID);

                if (file == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.NotExist, headerLanguage), data: resultJs);
                }

                if (file.UserID != userId)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.UserNotRole, headerLanguage), data: resultJs);
                }

                bool checkFileInFolder = false;

                if (!string.IsNullOrEmpty(transferFileJS.FolderID))
                {
                    bool checkExistFolder = _iFolderService.CheckExist(transferFileJS.FolderID);

                    if (!checkExistFolder)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NotExist, headerLanguage), data: resultJs);
                    }

                    checkFileInFolder = _iFileService.CheckExistNameWithinUserIDFolder(transferFileJS.ID, userId, transferFileJS.FolderID);
                }
                else
                {
                    checkFileInFolder = _iFileService.CheckExistNameWithinUserID(transferFileJS.ID, userId);
                }

                //if (checkFileInFolder)
                //{
                //    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.FileInFolder, headerLanguage), data: resultJs);
                //}

                bool execute = _iFileService.Transfer(transferFileJS.ID, transferFileJS.FolderID);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.DeleteFailure, headerLanguage), data: resultJs);
                }

                if (checkFileInFolder)
                {
                    string fileName = _iFileService.SuggestName(file.Name);

                    bool executeUpdate = _iFileService.Rename(new FileModel
                    {
                        ID = transferFileJS.ID,
                        Name = fileName,
                        ModifiedDate = DateTime.Now,
                        ModifiedBy = userId
                    });

                    if (!executeUpdate)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.TransferFailure, headerLanguage), data: resultJs);
                    }
                }

                _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.File, ActionConstants.File.Transfer), LogActionConstants.Content.File.Transfer(userId, transferFileJS.ID), DateTime.Now, HttpContext, transferFileJS.ID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.TransferSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Lấy danh sách tệp tin thùng rác
        /// </summary>
        [HttpGet("GetListTrash")]
        [Authorize]
        public IActionResult GetListTrash(int type, int page = 1, int pageSize = PageSizeConstants.FILE, string keyword = "", int sort = 0)
        {
            try
            {
                page = page < 1 ? 1 : page;
                pageSize = pageSize < 1 ? PageSizeConstants.FILE : pageSize;

                string userId = CurrentUser.UserID;

                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Tuple<List<FileModel>, int> data = _iFileService.GetListTrash(type, page, pageSize, keyword, userId, sort);

                List<FileModel> files = data.Item1;
                int total = data.Item2;

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    files = files,
                    total = total
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Lấy danh sách tệp tin của folder
        /// </summary>
        [HttpGet("GetList")]
        public IActionResult GetList(string folderId, int page = 1, int pageSize = PageSizeConstants.FILE, string keyword = "", int? sort = null)
        {
            try
            {
                page = page < 1 ? 1 : page;
                pageSize = pageSize < 1 ? PageSizeConstants.FILE : pageSize;

                UserModel currentUser = _iUserService.GetUserCurrent2();

                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Tuple<List<FileModel>, int> data = _iFileService.GetList(page, pageSize, folderId, keyword, currentUser.ID, sort);

                List<FileModel> files = data.Item1;
                int total = data.Item2;

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    files = files,
                    total = total
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Khôi phục tệp tin
        /// </summary>
        [HttpPut("Restore")]
        [Authorize]
        public IActionResult Restore([FromBody] RestoreFileJS restoreFileJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<FileModel> files = _iFileService.GetOnlyTrasheds(restoreFileJS.IDs);

                if (files.Count != restoreFileJS.IDs.Count)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.NotExist, headerLanguage), data: resultJs);
                }

                if (files.Any(p => p.UserID != userId))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.UserNotRole, headerLanguage), data: resultJs);
                }

                List<FolderModel> folders = _iFolderService.GetWithinTrashs(files.Select(p => p.FolderID).Distinct().ToList());

                FolderModel newFolder = null;
                string newFolderId = null;
                List<FileModel> fileLostFolders = new List<FileModel>();
                List<FileModel> fileHaveFolders = new List<FileModel>();
                FileModel file = new FileModel();

                for (int i = 0; i < files.Count; i++)
                {
                    file = new FileModel();

                    PropertyCopier<FileModel, FileModel>.Copy(files[i], file);

                    file.RestoredBy = userId;
                    file.RestoredDate = DateTime.Now;
                    file.Name = _iFileService.SuggestRestoreName(file.Name);

                    if (folders.FirstOrDefault(p => p.ID == files[i].FolderID) == null)
                    {
                        if (newFolder == null)
                        {
                            newFolderId = Guid.NewGuid().ToString();

                            newFolder = new FolderModel
                            {
                                ID = newFolderId,
                                Name = _iFolderService.SuggestRestoreName(),
                                UserID = userId,
                                CreatedBy = userId,
                                CreatedDate = DateTime.Now,
                                Type = file.Type,
                                Level = 0
                            };
                        }

                        file.FolderID = newFolder.ID;

                        fileLostFolders.Add(file);
                    }
                    else if (folders.FirstOrDefault(p => p.ID == files[i].FolderID) != null)
                    {
                        fileHaveFolders.Add(file);
                    }
                }

                if (newFolder != null)
                {
                    newFolderId = _iFolderService.Create(newFolder);

                    if (string.IsNullOrEmpty(newFolderId))
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.RestoreFailure, headerLanguage), data: resultJs);
                    }
                }

                List<FileModel> fileRestores = fileHaveFolders.Concat(fileLostFolders).ToList();

                bool execute = _iFileService.Restores(fileRestores);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.RestoreFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.File, ActionConstants.File.Restore), LogActionConstants.Content.File.Restore(userId, string.Join("|", fileRestores.Select(p => p))), DateTime.Now, HttpContext, string.Join("|", fileRestores.Select(p => p)));

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.RestoreSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Xóa tệp tin từ thùng rác
        /// </summary>
        [HttpDelete("Delete")]
        [ValidateModel]
        [Authorize]
        public async Task<IActionResult> Delete([FromBody] AIDI.JS.Files.DeleteFileJS deleteFileJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                if (deleteFileJS.IDs.Count <= 0)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.DataInvalid, headerLanguage), data: resultJs);
                }

                List<FileModel> files = _iFileService.GetOnlyTrasheds(deleteFileJS.IDs);

                if (files.Count != deleteFileJS.IDs.Count)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.NotExist, headerLanguage), data: resultJs);
                }

                if (string.IsNullOrEmpty(deleteFileJS.Password))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.PasswordEmpty, headerLanguage), data: resultJs);
                }

                bool isValidPassword = await _iUserService.CheckPassword(userId, deleteFileJS.Password);

                if (!isValidPassword)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.IncorrectUserPassword, headerLanguage), data: resultJs);
                }

                bool execute = _iFileService.Deletes(deleteFileJS.IDs, userId);

                _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.File, ActionConstants.Delete), LogActionConstants.Content.File.Delete(userId, string.Join("|", deleteFileJS.IDs.Select(p => p))), DateTime.Now, HttpContext, string.Join("|", deleteFileJS.IDs.Select(p => p)));

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.DeleteSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
    }
}
