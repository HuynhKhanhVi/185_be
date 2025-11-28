using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Filters;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.SendEmails;
using AIDI.Core.Services.Folders;
using AIDI.Core.Services.Notifications;
using AIDI.Core.Services.PushNotifications;
using AIDI.Core.Services.Staffs;
using AIDI.Core.Services.TemplateEmails;
using AIDI.Core.Services.UserConcurrentlies;
using AIDI.Core.Services.Users;
using AIDI.Core.SignalR;
using AIDI.Core.Utils;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.JS.Calendars;
using AIDI.JS.CloudCDNs;
using AIDI.JS.Files;
using AIDI.JS.Folders;
using AIDI.JS.Notifications;
using AIDI.JS.SendEmails;
using AIDI.JS.Staffs;
using AIDI.Model.Config;
using AIDI.Model.Databases.CalendarJoins;
using AIDI.Model.Databases.Districts;
using AIDI.Model.Databases.Files;
using AIDI.Model.Databases.FolderRoles;
using AIDI.Model.Databases.Folders;
using AIDI.Model.Databases.TemplateSendEmails;
using AIDI.Model.Databases.Users;
using AIDI.Model.Databases.Wards;
using AIDI.Model.Systems.Folders;
using AIDI.ViewModel.Staffs;
using Google.Protobuf.WellKnownTypes;
using IdentityServer4.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Stripe;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static AIDI.Define.ConfigConstants;
using static AIDI.Define.FolderConstants;
using static AIDI.Define.LanguageConstants;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AIDI.API.Controllers.Wards
{
    public class FolderController : CMSController
    {
        private ICore2Context _iCore2Context;
        private IUserService _iUserService;
        private IFolderService _iFolderService;
        private ILogActionService _iLogActionService;
        private IFileService _iFileService;
        private IFolderRoleService _iFolderRoleService;
        private IAppSettings _iAppSetting;
        private IUserConcurrentlyService _iUserConcurrentlyService;
        private IStaffService _iStaffService;
        private ISendEmailQueueService _iSendEmailQueueService;
        private ITemplateSendEmailService _iTemplateSendEmailService;
        private ISignalRHelperService _iSignalRHelperService;
        private INotificationService _iNotificationService;

        public FolderController(IHttpContextAccessor accessor, ICore2Context iCore2Context, IUserService iUserService, IFolderService iFolderService, ILogActionService iLogActionService, IFileService iFileService, IFolderRoleService iFolderRoleService, IAppSettings iAppSetting, IUserConcurrentlyService iUserConcurrentlyService, IStaffService iStaffService, ISendEmailQueueService iSendEmailQueueService, ITemplateSendEmailService iTemplateSendEmailService, ISignalRHelperService iSignalRHelperService, INotificationService iNotificationService) : base(accessor)
        {
            _iCore2Context = iCore2Context;
            _iUserService = iUserService;
            _iFolderService = iFolderService;
            _iLogActionService = iLogActionService;
            _iFileService = iFileService;
            _iFolderRoleService = iFolderRoleService;
            _iAppSetting = iAppSetting;
            _iUserConcurrentlyService = iUserConcurrentlyService;
            _iStaffService = iStaffService;
            _iTemplateSendEmailService = iTemplateSendEmailService;
            _iSendEmailQueueService = iSendEmailQueueService;
            _iSignalRHelperService = iSignalRHelperService;
            _iNotificationService = iNotificationService;
        }

        /// <summary>
        /// Lấy số lượng thư mục từng loại
        /// </summary>
        [HttpGet("GetFolderCount")]
        [Authorize]
        public IActionResult GetFolderCount()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                FolderCountModel folderCount = _iFolderService.GetFolderCount(userId);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    folderCount = folderCount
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
        /// Lấy danh sách thư mục chia sẻ của mình dropdown
        /// </summary>
        [HttpGet("GetListDropdownShare")]
        [Authorize]
        public IActionResult GetListDropdownShare(int type, string parentId = "")
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<FolderModel> folders = _iFolderService.GetListShareDropdown(currentUser.ID, type, parentId);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new 
                {
                    folders = folders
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
        /// Ghim folder
        /// </summary>
        [HttpPut("Pin")]
        [ValidateModel]
        [Authorize]
        public IActionResult Pin([FromBody] PinFolderJS pinFolderJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                FolderModel folder = _iFolderService.Get(pinFolderJS.ID);

                if (folder == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NotExist, headerLanguage), data: resultJs);
                }

                if (folder.UserID != userId)
                {
                    bool check = _iFolderService.CheckHasPermissionShareInFolder(folder.ID, userId);

                    if (!check)
                    {
                        return ResponseServerExtension.Failure(this, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.UserNotRole, headerLanguage), resultJs);
                    }
                }

                bool execute = _iFolderService.Pin(pinFolderJS.ID, pinFolderJS.IsPin);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.PinFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.Folder, ActionConstants.Folder.Pin), LogActionConstants.Content.Folder.Pin(userId, pinFolderJS.ID), DateTime.Now, HttpContext, pinFolderJS.ID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.PinSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Lấy danh sách folder dropdown no share
        /// </summary>
        [HttpGet("GetListDropdownNoShare")]
        [Authorize]
        public IActionResult GetListDropdownNoShare(int type, string parentId = "")
        {
            try
            {     
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                 
                List<FolderModel> folders = _iFolderService.GetListDropdownNoShare(parentId, type, userId);

                List<FolderModel> folderPrevious = new List<FolderModel>();

                if (!string.IsNullOrEmpty(parentId))
                {
                    folderPrevious = _iFolderService.GetPrevious(parentId);
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    folders = folders,
                    folderPrevious = folderPrevious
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
        /// Kiểm tra xem có đúng mật khẩu để truy cập được folder hay không
        /// </summary>
        [HttpPatch("CheckPassword")]
        [Authorize]
        [ValidateModel]
        public IActionResult CheckPassword([FromBody] CheckPasswordFolderJS checkPasswordFolderJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                FolderModel folder = _iFolderService.Get(checkPasswordFolderJS.ID);

                if (folder != null && folder.IsShare == true && folder.ShareStatus == (int)ShareStatuses.Enable)
                {
                    if (!string.IsNullOrEmpty(folder.PasswordHash))
                    {
                        Dictionary<string, string> errors = new Dictionary<string, string>();

                        if (string.IsNullOrEmpty(checkPasswordFolderJS.Password))
                        {
                            errors.Add("password", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.AccessFolderPasswordEmpty, headerLanguage));

                            return ResponseServerExtension.Failure2(this, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.AccessFolderPasswordEmpty, headerLanguage), resultJs, errors);
                        }

                        if (PasswordUtil.DecryptAES2(folder.PasswordHash, _iAppSetting.SecretKeyAES2) != checkPasswordFolderJS.Password)
                        {
                            errors.Add("password", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.IncorrectAccessFolderPassword, headerLanguage));

                            return ResponseServerExtension.Failure2(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.IncorrectAccessFolderPassword, headerLanguage), data: resultJs, errors);
                        }
                    }
                }

                resultJs.status = 200;

                resultJs.data = new
                {
                    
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
        /// Kiểm tra xem folder có cần nhập mật khẩu hay không
        /// </summary>
        [HttpGet("CheckNeedPassword")]
        [Authorize]
        public IActionResult CheckNeedPassword(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                bool isNeedPassword = false;

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                FolderModel folder = _iFolderService.Get(id);

                if (folder != null && folder.UserID != userId && folder.IsShare == true && folder.ShareStatus == (int)ShareStatuses.Enable)
                {
                    if (!string.IsNullOrEmpty(folder.PasswordHash))
                    {
                        isNeedPassword = true;
                    }
                }

                resultJs.status = 200;

                resultJs.data = new
                {
                    isNeedPassword = isNeedPassword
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
        /// Kiểm tra folder có hợp lệ
        /// </summary>
        [HttpGet("Check")]
        [Authorize]
        public IActionResult Check(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                bool isNeedPassword = false;
                bool isExpiredTime = false;

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                FolderModel folder = _iFolderService.Get(id);

                if (folder != null && folder.IsShare == true && folder.ShareStatus == (int)ShareStatuses.Enable)
                {
                    if ((folder.IsLimitTimeShare ?? false))
                    {
                        if (folder.TimeShareFrom != null && folder.TimeShareTo != null)
                        {
                            DateTime currentDateTime = DateTime.Now;

                            DateTime timeShareTo = folder.TimeShareTo.Value;

                            if ((currentDateTime - timeShareTo).TotalSeconds > 0)
                            {
                                isExpiredTime = true;
                            }
                        }
                        else
                        {
                            isExpiredTime = true;
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(folder.PasswordHash))
                        {
                            isNeedPassword = true;
                        }
                    }
                }

                resultJs.status = 200;

                resultJs.data = new
                {
                    isNeedPassword = isNeedPassword,
                    isExpiredTime = isExpiredTime
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("GetPassword")]
        [Authorize]
        public IActionResult GetPassword(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string password = "";

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                FolderModel folder = _iFolderService.Get(id);

                if (folder == null)
                {
                    return ResponseServerExtension.Failure(this, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NotExist, headerLanguage), resultJs);
                }

                if (folder.UserID != userId)
                {
                    bool check = _iFolderService.CheckHasPermissionShareInFolder(folder.ID, userId);

                    if (!check)
                    {
                        return ResponseServerExtension.Failure(this, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.UserNotRole, headerLanguage), resultJs);
                    }
                }

                if (!string.IsNullOrEmpty(folder.PasswordHash))
                {
                    try
                    {
                        password = PasswordUtil.DecryptAES2(folder.PasswordHash, _iAppSetting.SecretKeyAES2);
                    }
                    catch 
                    {
                        return ResponseServerExtension.Failure(this, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataFailure, headerLanguage), resultJs);
                    }
                }

                resultJs.status = 200;

                resultJs.data = new
                {
                    password = password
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
        /// Lấy danh sách folder
        /// </summary>
        [HttpPost("GetList")]
        [Authorize]
        public IActionResult GetList(GetListFolderJS getListFolderJS)
        {
            try
                {
                // int page = 1, int pageSize = PageSizeConstants.FOLDER, int typeShare = 0, string parentId = "", string keyword = "", int? sort = null, int? type = null, string password = ""

                int page = getListFolderJS.Page;
                int pageSize = getListFolderJS.PageSize;
                int typeShare = getListFolderJS.TypeShare;
                string parentId = getListFolderJS.ParentID ?? "";
                string keyword = getListFolderJS.Keyword ?? "";
                int? sort = getListFolderJS.Sort;
                int? type = getListFolderJS.Type;
                string password = getListFolderJS.Password ?? "";
                GetListFileFilterJS getListFileFilter = getListFolderJS.Filters;

                page = page < 1 ? 1 : page;
                pageSize = pageSize < 1 ? PageSizeConstants.STAFF : pageSize;

                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                FolderModel folder = null;
                List<FolderRoleModel> folderRoles = new List<FolderRoleModel>();

                if (!string.IsNullOrEmpty(parentId))
                {
                    folder = _iFolderService.Get(parentId);

                    if (folder != null && folder.IsShare == true && folder.ShareStatus == (int)ShareStatuses.Enable && folder.UserID != userId)
                    {
                        if ((folder.IsLimitTimeShare ?? false))
                        {
                            if (folder.TimeShareFrom != null && folder.TimeShareTo != null)
                            {
                                DateTime currentDateTime = DateTime.Now;

                                DateTime timeShareTo = folder.TimeShareTo.Value;

                                if ((currentDateTime - timeShareTo).TotalSeconds > 0)
                                {
                                    return ResponseServerExtension.Failure(this, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.ExpiredFolder, headerLanguage), resultJs);
                                }
                            }
                            else
                            {
                                return ResponseServerExtension.Failure(this, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.ExpiredFolder, headerLanguage), resultJs);
                            }
                        }

                        if (!string.IsNullOrEmpty(folder.PasswordHash) && folder.UserID != userId)
                        {
                            Dictionary<string, string> errors = new Dictionary<string, string>();

                            if (string.IsNullOrEmpty(password))
                            {
                                errors.Add("password", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.AccessFolderPasswordEmpty, headerLanguage));

                                return ResponseServerExtension.Failure2(this, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.AccessFolderPasswordEmpty, headerLanguage),  resultJs, errors);
                            }
                            
                            try
                            {
                                if (PasswordUtil.DecryptAES2(folder.PasswordHash, _iAppSetting.SecretKeyAES2) != password)
                                {
                                    errors.Add("password", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.IncorrectAccessFolderPassword, headerLanguage));

                                    return ResponseServerExtension.Failure2(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.IncorrectAccessFolderPassword, headerLanguage), data: resultJs, errors);
                                }
                            }
                            catch
                            {
                                errors.Add("password", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.IncorrectAccessFolderPassword, headerLanguage));

                                return ResponseServerExtension.Failure2(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.IncorrectAccessFolderPassword, headerLanguage), data: resultJs, errors);
                            }
                        }

                        folderRoles = _iFolderRoleService.GetByFolder(parentId);
                    }
                }

                Tuple<List<FolderModel>, int> dataFolder = new Tuple<List<FolderModel>, int>(new List<FolderModel>(), 0);

                Tuple<List<FileModel>, int> dataFile = new Tuple<List<FileModel>, int>(new List<FileModel>(), 0);

                List<FolderModel> folderPrevious = new List<FolderModel>();

                if (getListFileFilter != null)
                {
                    if (getListFileFilter.TypeFolder == 0)
                    {
                        dataFolder = _iFolderService.GetList(page, pageSize, parentId, keyword, type, typeShare, userId, sort, getListFileFilter);
                    }
                    else if (getListFileFilter.TypeFolder == 1)
                    {
                        dataFile = _iFileService.GetList(page, pageSize, parentId, keyword, userId, sort);
                    }
                    else
                    {
                        dataFolder = _iFolderService.GetList(page, pageSize, parentId, keyword, type, typeShare, userId, sort, getListFileFilter);
                        dataFile = _iFileService.GetList(page, pageSize, parentId, keyword, userId, sort);
                    }
                }
                else
                {
                    dataFolder = _iFolderService.GetList(page, pageSize, parentId, keyword, type, typeShare, userId, sort, getListFileFilter);

                    dataFile = _iFileService.GetList(page, pageSize, parentId, keyword, userId, sort);
                }

                if (!string.IsNullOrEmpty(parentId))
                {
                    folderPrevious = _iFolderService.GetPrevious(parentId);
                }

                List<FolderModel> folders = dataFolder.Item1;
                int totalFolder = dataFolder.Item2;

                List<FileModel> files = dataFile.Item1;
                int totalFile = dataFile.Item2;

                if (folder != null)
                {
                    folder.PasswordHash = "";
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    folders = folders,
                    totalFolder = totalFolder,
                    files = files,
                    totalFile = totalFile,
                    folderPrevious = folderPrevious,
                    folder = folder,
                    folderRoles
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
        /// Chuyển thư mục hoặc tệp tin vào thùng rác
        /// </summary>
        [HttpDelete("Trash")]
        [ValidateModel]
        [Authorize]
        public async Task<IActionResult> Trash([FromBody] TrashFolderJS trashFolderJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                trashFolderJS.IDs = trashFolderJS.IDs != null ? trashFolderJS.IDs : new List<string>();
                trashFolderJS.FileIDs = trashFolderJS.FileIDs != null ? trashFolderJS.FileIDs : new List<string>();

                if (trashFolderJS.IDs.Count <= 0 && trashFolderJS.FileIDs.Count <= 0)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.DataInvalid, headerLanguage), data: resultJs);
                }

                List<FolderModel> folders = new List<FolderModel>();

                if (trashFolderJS.IDs.Count > 0)
                {
                    folders = _iFolderService.Gets(trashFolderJS.IDs);
                }

                if (folders.Count != trashFolderJS.IDs.Count)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NotExist, headerLanguage), data: resultJs);
                }

                bool checkHasPermission = _iFolderService.CheckHasPermissionShareInFolders(folders.Select(p => p.ID).ToList(), userId);

                if (!checkHasPermission) 
                {
                    return ResponseServerExtension.Failure(this, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.UserNotRole, headerLanguage), resultJs);
                }

                List<FileModel> files = new List<FileModel>();

                if (trashFolderJS.FileIDs.Count > 0)
                {
                    files = _iFileService.Gets(trashFolderJS.FileIDs);
                }

                if (files.Count != trashFolderJS.FileIDs.Count)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.NotExist, headerLanguage), data: resultJs);
                }

                checkHasPermission = _iFolderService.CheckHasPermissionShareInFolders(files.Select(p => p.FolderID).ToList(), userId);

                if (!checkHasPermission)
                {
                    return ResponseServerExtension.Failure(this, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.UserNotRole, headerLanguage), resultJs);
                }

                bool checkHaveFileMultiChildren = _iFolderService.CheckHaveFileTrees(trashFolderJS.IDs);

                bool isPassword = false;

                if (checkHaveFileMultiChildren || (trashFolderJS.FileIDs.Count > 1))
                {
                    isPassword = true;
                }

                if (isPassword && string.IsNullOrEmpty(trashFolderJS.Password))
                {
                    resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                    resultJs.data = new
                    {
                        isNeedPassword = true
                    };

                    return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NeedRequirePassword, headerLanguage), data: resultJs);
                }
                else if (isPassword && !string.IsNullOrEmpty(trashFolderJS.Password))
                {
                    bool isValidPassword = await _iUserService.CheckPassword(userId, trashFolderJS.Password);

                    if (!isValidPassword)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.IncorrectUserPassword, headerLanguage), data: resultJs);
                    }
                }

                List<FileModel> fileInFolders = new List<FileModel>();

                if (checkHaveFileMultiChildren)
                {
                    fileInFolders = _iFileService.GetByFolderTrees(trashFolderJS.IDs);
                }

                bool execute = false;

                if (trashFolderJS.IDs.Count > 0)
                {
                    execute = _iFolderService.Trashs(trashFolderJS.IDs, userId);
                }

                if (fileInFolders.Count > 0)
                {
                    execute = _iFileService.Trashs(fileInFolders.Select(p => p.ID).ToList(), userId);
                }

                if (trashFolderJS.FileIDs.Count > 0)
                {
                    execute = _iFileService.Trashs(trashFolderJS.FileIDs, userId);
                }

                if (trashFolderJS.IDs.Count > 0)
                {
                    _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.Folder, ActionConstants.Folder.Trash), LogActionConstants.Content.Folder.Trash(userId, string.Join("|", trashFolderJS.IDs.Select(p => p))), DateTime.Now, HttpContext, string.Join("|", trashFolderJS.IDs.Select(p => p)));
                }

                if (fileInFolders.Count > 0)
                {
                    _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.File, ActionConstants.File.Trash), LogActionConstants.Content.File.Trash(userId, string.Join("|", fileInFolders.Select(p => p))), DateTime.Now, HttpContext, string.Join("|", fileInFolders.Select(p => p)));
                }

                if (trashFolderJS.FileIDs.Count > 0)
                {
                    _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.File, ActionConstants.File.Trash), LogActionConstants.Content.File.Trash(userId, string.Join("|", trashFolderJS.FileIDs.Select(p => p))), DateTime.Now, HttpContext, string.Join("|", trashFolderJS.FileIDs.Select(p => p)));
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.TransferSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Xóa hẳn thư mục hoặc tệp tin
        /// </summary>
        [HttpDelete("Delete")]
        [ValidateModel]
        [Authorize]
        public async Task<IActionResult> Delete([FromBody] DeleteFolderJS deleteFolderJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                if (deleteFolderJS.IDs.Count <= 0 && deleteFolderJS.FileIDs.Count <= 0)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.DataInvalid, headerLanguage), data: resultJs);
                }

                List<FolderModel> folders = new List<FolderModel>();

                if (deleteFolderJS.IDs.Count > 0)
                {
                    folders = _iFolderService.Gets(deleteFolderJS.IDs);
                }

                if (folders.Count != deleteFolderJS.IDs.Count)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NotExist, headerLanguage), data: resultJs);
                }

                List<FileModel> files = new List<FileModel>();

                if (deleteFolderJS.FileIDs.Count > 0)
                {
                    files = _iFileService.Gets(deleteFolderJS.FileIDs);
                }

                if (files.Count != deleteFolderJS.FileIDs.Count)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.NotExist, headerLanguage), data: resultJs);
                }

                bool checkHasPermission = files.Any(p => p.UserID != userId);

                if (!checkHasPermission)
                {
                    return ResponseServerExtension.Failure(this, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.UserNotRole, headerLanguage), resultJs);
                }

                bool checkHaveFileMultiChildren = _iFolderService.CheckHaveFileTrees(deleteFolderJS.IDs);

                bool isPassword = false;

                if (checkHaveFileMultiChildren || (deleteFolderJS.FileIDs.Count > 1))
                {
                    isPassword = true;
                }

                if (isPassword && string.IsNullOrEmpty(deleteFolderJS.Password))
                {
                    resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                    resultJs.data = new
                    {
                        isNeedPassword = true
                    };

                    return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NeedRequirePassword, headerLanguage), data: resultJs);
                }
                else if (isPassword && !string.IsNullOrEmpty(deleteFolderJS.Password))
                {
                    bool isValidPassword = await _iUserService.CheckPassword(userId, deleteFolderJS.Password);

                    if (!isValidPassword)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.IncorrectUserPassword, headerLanguage), data: resultJs);
                    }
                }

                List<FileModel> fileInFolders = new List<FileModel>();

                if (checkHaveFileMultiChildren)
                {
                    fileInFolders = _iFileService.GetByFolderTrees(deleteFolderJS.IDs);
                }

                bool execute = false;

                if (deleteFolderJS.IDs.Count > 0)
                {
                    execute = _iFolderService.Deletes(deleteFolderJS.IDs, userId);
                }

                if (fileInFolders.Count > 0)
                {
                    execute = _iFileService.Deletes(fileInFolders.Select(p => p.ID).ToList(), userId);
                }

                if (deleteFolderJS.FileIDs.Count > 0)
                {
                    execute = _iFileService.Deletes(deleteFolderJS.FileIDs, userId);
                }

                if (deleteFolderJS.IDs.Count > 0)
                {
                    _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.Folder, ActionConstants.Folder.Trash), LogActionConstants.Content.Folder.Trash(userId, string.Join("|", deleteFolderJS.IDs.Select(p => p))), DateTime.Now, HttpContext, string.Join("|", deleteFolderJS.IDs.Select(p => p)));
                }

                if (fileInFolders.Count > 0)
                {
                    _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.File, ActionConstants.File.Trash), LogActionConstants.Content.File.Trash(userId, string.Join("|", fileInFolders.Select(p => p))), DateTime.Now, HttpContext, string.Join("|", fileInFolders.Select(p => p)));
                }

                if (deleteFolderJS.FileIDs.Count > 0)
                {
                    _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.File, ActionConstants.File.Trash), LogActionConstants.Content.File.Trash(userId, string.Join("|", deleteFolderJS.FileIDs.Select(p => p))), DateTime.Now, HttpContext, string.Join("|", deleteFolderJS.FileIDs.Select(p => p)));
                }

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

        /// <summary>
        /// Tạo folder
        /// </summary>
        [HttpPost("Create")]
        [ValidateModel]
        [Authorize]
        public IActionResult Create([FromBody] CraeteFolderJS craeteFolderJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                bool checkExistName = false;

                int level = 0;

                if (!string.IsNullOrEmpty(craeteFolderJS.ParentID) && craeteFolderJS.IsShare != true)
                {
                    FolderModel folderParent = _iFolderService.Get(craeteFolderJS.ParentID);

                    if (folderParent == null)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NotExist, headerLanguage), data: resultJs);
                    }

                    bool checkHasPermission = _iFolderService.CheckHasPermissionShareInFolder(folderParent.ID, userId);

                    if (!checkHasPermission)
                    {
                        return ResponseServerExtension.Failure(this, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.UserNotRole, headerLanguage), resultJs);
                    }

                    level = (folderParent.Level ?? 0) + 1;

                    checkExistName = _iFolderService.CheckExistNameWithinUserIDParentFolder(craeteFolderJS.Name, folderParent.UserID, craeteFolderJS.ParentID, craeteFolderJS.Type, craeteFolderJS.IsShare);
                }
                else
                {
                    checkExistName = _iFolderService.CheckExistNameWithinUserID(craeteFolderJS.Name, userId, craeteFolderJS.Type, craeteFolderJS.IsShare);
                }

                string folderId = Guid.NewGuid().ToString();

                string suggestName = "";

                if (checkExistName)
                {
                    suggestName = _iFolderService.SuggestName(craeteFolderJS.Name);

                    craeteFolderJS.Name = suggestName;

                    //errors.Add(FolderModel.NameOf_Name, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NameExist, headerLanguage));
                }

                List<FolderRoleModel> folderRoles = new List<FolderRoleModel>();

                List<string> gmails = new List<string>();
                List<string> userIds = new List<string>();
                List<string> departmentIds = new List<string>();

                if (craeteFolderJS.IsShare == true)
                {
                    if (!string.IsNullOrEmpty(craeteFolderJS.TimeShareFromString))
                    {
                        DateTime timeShareFrom;

                        if (DateTime.TryParseExact(craeteFolderJS.TimeShareFromString, "yyyy-MM-dd HH:mm", null, System.Globalization.DateTimeStyles.None, out timeShareFrom))
                        {
                            craeteFolderJS.TimeShareFrom = timeShareFrom;
                        }
                    }

                    if (!string.IsNullOrEmpty(craeteFolderJS.TimeShareToString))
                    {
                        DateTime timeShareTo;

                        if (DateTime.TryParseExact(craeteFolderJS.TimeShareToString, "yyyy-MM-dd HH:mm", null, System.Globalization.DateTimeStyles.None, out timeShareTo))
                        {
                            craeteFolderJS.TimeShareTo = timeShareTo;
                        }
                    }

                    if ((craeteFolderJS.IsLimitTimeShare ?? false) == true)
                    {
                        if (craeteFolderJS.TimeShareFrom == null)
                        {
                            errors.Add(FolderModel.NameOf_TimeShareFrom, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.TimeShareFromEmpty, headerLanguage));
                        }
                        else if (craeteFolderJS.TimeShareFrom < DateTime.Now)
                        {
                            errors.Add(FolderModel.NameOf_TimeShareFrom, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.TimeShareFromSmall, headerLanguage));
                        }

                        if (craeteFolderJS.TimeShareTo == null)
                        {
                            errors.Add(FolderModel.NameOf_TimeShareFrom, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.TimeShareToEmpty, headerLanguage));
                        }
                        else if (craeteFolderJS.TimeShareTo < DateTime.Now)
                        {
                            errors.Add(FolderModel.NameOf_TimeShareFrom, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.TimeShareToSmall, headerLanguage));
                        }
                        else if (craeteFolderJS.TimeShareTo < craeteFolderJS.TimeShareFrom)
                        {
                            errors.Add(FolderModel.NameOf_TimeShareFrom, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.TimeShareToSmallFrom, headerLanguage));
                        }
                    }

                    if (craeteFolderJS.TypeRoleShare != (int)FolderConstants.TypeRoleShares.All && craeteFolderJS.TypeRoleShare != (int)FolderConstants.TypeRoleShares.Object)
                    {
                        errors.Add(FolderModel.NameOf_TimeShareFrom, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.TypeRoleShareInvalid, headerLanguage));
                    }
                    else if (craeteFolderJS.TypeRoleShare == (int)FolderConstants.TypeRoleShares.Object)
                    {
                        if (craeteFolderJS.DepartmentIDs == null || craeteFolderJS.UserIDs == null)
                        {
                            errors.Add(CraeteFolderJS.NameOf_Users, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.RoleEmpty, headerLanguage));
                        }
                        else if ((craeteFolderJS.DepartmentIDs != null && craeteFolderJS.DepartmentIDs.Count <= 0) && (craeteFolderJS.UserIDs != null && craeteFolderJS.UserIDs.Count <= 0))
                        {
                            errors.Add(CraeteFolderJS.NameOf_Users, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.RoleEmpty, headerLanguage));
                        }
                        else
                        {
                            for (int i = 0; i < craeteFolderJS.DepartmentIDs.Count; i++)
                            {
                                folderRoles.Add(new FolderRoleModel
                                {
                                    ID = Guid.NewGuid().ToString(),
                                    DepartmentID = craeteFolderJS.DepartmentIDs[i],
                                    FolderID = folderId,
                                    Type = (int)FolderRoleConstants.Types.Department
                                });

                                if (departmentIds.FirstOrDefault(p => p == craeteFolderJS.DepartmentIDs[i]) == null) 
                                {
                                    departmentIds.Add(craeteFolderJS.DepartmentIDs[i]);
                                }
                            }

                            for (int i = 0; i < craeteFolderJS.UserIDs.Count; i++)
                            {
                                folderRoles.Add(new FolderRoleModel
                                {
                                    ID = Guid.NewGuid().ToString(),
                                    UserID = craeteFolderJS.UserIDs[i].UserID,
                                    FolderID = folderId,
                                    DepartmentID = craeteFolderJS.UserIDs[i].DepartmentID,
                                    Type = (int)FolderRoleConstants.Types.User
                                });

                                if (userIds.FirstOrDefault(p => p == craeteFolderJS.UserIDs[i].UserID) == null)
                                {
                                    userIds.Add(craeteFolderJS.UserIDs[i].UserID);
                                }
                            }

                            List<string> userIdsFromDepartmentIds = _iUserConcurrentlyService.GetUsersByDepartmentIDs(departmentIds);

                            userIds.AddRange(userIdsFromDepartmentIds);

                            userIds = userIds.Distinct().ToList();

                            gmails = _iStaffService.GetGmailsByUserIDs(userIds);
                        }
                    }
                    else
                    {
                        userIds = _iStaffService.GetUserIDs();

                        gmails = _iStaffService.GetGmailsByUserIDs(userIds);
                    }

                    userIds = userIds.Where(p => p != userId).ToList();

                    if (!string.IsNullOrEmpty(craeteFolderJS.PasswordHash))
                    {
                        if (!PasswordUtil.CheckValid(craeteFolderJS.PasswordHash))
                        {
                            errors.Add(CraeteFolderJS.NameOf_PasswordHash, CheckDataMessageConstants.Global.PASSWORD_INVALID());
                        }
                        else
                        {
                            craeteFolderJS.PasswordHash = PasswordUtil.EncryptAES2(craeteFolderJS.PasswordHash, _iAppSetting.SecretKeyAES2);
                        }
                    }
                }

                if (errors.Count > 0)
                {
                    resultJs.data = new
                    {
                        suggestName = suggestName
                    };

                    return ResponseServerExtension.Failure2(this, errors: errors, data: resultJs);
                }

                FolderModel folderModel = new FolderModel
                {
                    ID = folderId,
                    Name = craeteFolderJS.Name,
                    UserID = userId,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    ParentID = craeteFolderJS.ParentID,
                    IsShare = craeteFolderJS.IsShare,
                    ShareStatus = craeteFolderJS.ShareStatus,
                    IsLimitTimeShare = craeteFolderJS.IsLimitTimeShare,
                    TimeShareTo = craeteFolderJS.TimeShareTo,
                    TimeShareFrom = craeteFolderJS.TimeShareFrom,
                    TypeRoleShare = craeteFolderJS.TypeRoleShare,
                    IsAcceptWebsiteUseData = craeteFolderJS.IsAcceptWebsiteUseData,
                    Type = craeteFolderJS.Type,
                    PasswordHash = craeteFolderJS.PasswordHash,
                    Level = level
                };

                folderId = _iFolderService.Create(folderModel);

                if (string.IsNullOrEmpty(folderId))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.CreateFailure, headerLanguage), data: resultJs);
                }

                if (craeteFolderJS.IsShare == true)
                {
                    bool execute = _iFolderRoleService.Create(folderRoles);

                    if (!execute)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.CreateFailure, headerLanguage), data: resultJs);
                    }
                }

                if (gmails.Count > 0)
                {
                    StaffViewModel staff = _iStaffService.GetDetailByUser(userId);

                    if (staff != null)
                    {
                        _iTemplateSendEmailService.SendShareFolder(HttpContext.Token(), gmails, new Model.Systems.TemplateSendEmails.ShareFolderModel
                        {
                            FullName = $"{staff.FullName} ({staff.Email})",
                            FullName2 = staff.FullName,
                            FolderName = craeteFolderJS.Name,
                            FolderName2 = craeteFolderJS.Name,
                            Link = _iTemplateSendEmailService.GenerateLinkShareFolder(folderId)
                        });
                    }
                }

                string key = FunctionConstants.MediaShareFoler;

                if (userIds != null && userIds.Count > 0)
                {
                    List<NotificationCreateJS> notifications = new List<NotificationCreateJS>();
                    NotificationCreateJS notificationAdd = null;

                    foreach (string itemUserId in userIds)
                    {
                        string notiID = Guid.NewGuid().ToString();
                        notificationAdd = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.StorageShareTitle
                        , headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.StorageShareContent, headerLanguage).Replace("{0}", $"{craeteFolderJS.Name}"),
                            Type = (int)NotificationsConstants.Type.Storage,
                            RefID = folderId,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = itemUserId,
                            UniqueKey = key
                        };

                        notifications.Add(notificationAdd);

                        NotificationCreateJS notification = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.StorageShareTitle
                        , headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.StorageShareContent, headerLanguage).Replace("{0}", $"{craeteFolderJS.Name}"),
                            Type = (int)NotificationsConstants.Type.Storage,
                            RefID = folderId,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = key
                        };

                        _iSignalRHelperService.SendSingleNotification(itemUserId, notification);
                    }

                    _iNotificationService.CreateBatch(notifications);
                }

                _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.Folder, ActionConstants.Create), LogActionConstants.Content.Folder.Create(userId, folderId), DateTime.Now, HttpContext, folderId);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {

                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.CreateSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Sửa folder
        /// </summary>
        [HttpPut("Update")]
        [ValidateModel]
        [Authorize]
        public IActionResult Update([FromBody] UpdateFolderJS updateFolderJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                FolderModel folder = _iFolderService.Get(updateFolderJS.ID);

                if (folder == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NotExist, headerLanguage), data: resultJs);
                }

                if (folder.UserID != userId)
                {
                    bool check = _iFolderService.CheckHasPermissionShareInFolder(folder.ID, userId);

                    if (!check)
                    {
                        return ResponseServerExtension.Failure(this, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.UserNotRole, headerLanguage), resultJs);
                    }
                }

                bool checkExistName = false;

                int level = 0;

                if (!string.IsNullOrEmpty(updateFolderJS.ParentID) && updateFolderJS.IsShare != true)
                {
                    FolderModel folderParent = _iFolderService.Get(updateFolderJS.ParentID);

                    if (folderParent == null)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NotExist, headerLanguage), data: resultJs);
                    }

                    level = (folderParent.Level ?? 0) + 1;

                    checkExistName = _iFolderService.CheckExistNameWithinUserIDParentFolder(updateFolderJS.Name, folderParent.UserID, updateFolderJS.ParentID, updateFolderJS.Type, updateFolderJS.IsShare, folder.ID);
                }
                else
                {
                    checkExistName = _iFolderService.CheckExistNameWithinUserID(updateFolderJS.Name, userId, updateFolderJS.Type, updateFolderJS.IsShare, folder.ID);
                }

                string folderId = updateFolderJS.ID;

                string suggestName = "";

                if (checkExistName)
                {
                    suggestName = _iFolderService.SuggestName(updateFolderJS.Name);

                    errors.Add(FolderModel.NameOf_Name, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NameExist, headerLanguage));
                }

                List<FolderRoleModel> folderRoles = new List<FolderRoleModel>();
                List<string> departmentIds = new List<string>();
                List<string> userIds = new List<string>();
                List<string> gmails = new List<string>();

                if (updateFolderJS.IsShare == true)
                {
                    if (!string.IsNullOrEmpty(updateFolderJS.TimeShareFromString))
                    {
                        DateTime timeShareFrom;

                        if (DateTime.TryParseExact(updateFolderJS.TimeShareFromString, "yyyy-MM-dd HH:mm", null, System.Globalization.DateTimeStyles.None, out timeShareFrom))
                        {
                            updateFolderJS.TimeShareFrom = timeShareFrom;
                        }
                    }

                    if (!string.IsNullOrEmpty(updateFolderJS.TimeShareToString))
                    {
                        DateTime timeShareTo;

                        if (DateTime.TryParseExact(updateFolderJS.TimeShareToString, "yyyy-MM-dd HH:mm", null, System.Globalization.DateTimeStyles.None, out timeShareTo))
                        {
                            updateFolderJS.TimeShareTo = timeShareTo;
                        }
                    }

                    if ((updateFolderJS.IsLimitTimeShare ?? false) == true)
                    {
                        if (updateFolderJS.TimeShareFrom == null)
                        {
                            errors.Add(FolderModel.NameOf_TimeShareFrom, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.TimeShareFromEmpty, headerLanguage));
                        }
                        else if (updateFolderJS.TimeShareFrom < DateTime.Now)
                        {
                            errors.Add(FolderModel.NameOf_TimeShareFrom, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.TimeShareFromSmall, headerLanguage));
                        }

                        if (updateFolderJS.TimeShareTo == null)
                        {
                            errors.Add(FolderModel.NameOf_TimeShareFrom, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.TimeShareToEmpty, headerLanguage));
                        }
                        else if (updateFolderJS.TimeShareTo < DateTime.Now)
                        {
                            errors.Add(FolderModel.NameOf_TimeShareFrom, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.TimeShareToSmall, headerLanguage));
                        }
                        else if (updateFolderJS.TimeShareTo < updateFolderJS.TimeShareFrom)
                        {
                            errors.Add(FolderModel.NameOf_TimeShareFrom, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.TimeShareToSmallFrom, headerLanguage));
                        }
                    }

                    if (updateFolderJS.TypeRoleShare != (int)FolderConstants.TypeRoleShares.All && updateFolderJS.TypeRoleShare != (int)FolderConstants.TypeRoleShares.Object)
                    {
                        errors.Add(FolderModel.NameOf_TypeRoleShare, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.TypeRoleShareInvalid, headerLanguage));
                    }
                    else if (updateFolderJS.TypeRoleShare == (int)FolderConstants.TypeRoleShares.Object)
                    {
                        if (updateFolderJS.DepartmentIDs == null && updateFolderJS.UserIDs == null)
                        {
                            errors.Add(FolderModel.NameOf_TypeRoleShare, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.RoleEmpty, headerLanguage));
                        }
                        else if ((updateFolderJS.DepartmentIDs != null && updateFolderJS.DepartmentIDs.Count <= 0) && (updateFolderJS.UserIDs != null && updateFolderJS.UserIDs.Count <= 0))
                        {
                            errors.Add(FolderModel.NameOf_TypeRoleShare, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.RoleEmpty, headerLanguage));
                        }
                        else
                        {
                            for (int i = 0; i < updateFolderJS.DepartmentIDs.Count; i++)
                            {
                                folderRoles.Add(new FolderRoleModel
                                {
                                    ID = Guid.NewGuid().ToString(),
                                    DepartmentID = updateFolderJS.DepartmentIDs[i],
                                    FolderID = folderId,
                                    Type = (int)FolderRoleConstants.Types.Department
                                });

                                if (departmentIds.FirstOrDefault(p => p == updateFolderJS.DepartmentIDs[i]) == null)
                                {
                                    departmentIds.Add(updateFolderJS.DepartmentIDs[i]);
                                }
                            }

                            for (int i = 0; i < updateFolderJS.UserIDs.Count; i++)
                            {
                                folderRoles.Add(new FolderRoleModel
                                {
                                    ID = Guid.NewGuid().ToString(),
                                    UserID = updateFolderJS.UserIDs[i].UserID,
                                    FolderID = folderId,
                                    DepartmentID = updateFolderJS.UserIDs[i].DepartmentID,
                                    Type = (int)FolderRoleConstants.Types.User
                                });

                                if (userIds.FirstOrDefault(p => p == updateFolderJS.UserIDs[i].UserID) == null)
                                {
                                    userIds.Add(updateFolderJS.UserIDs[i].UserID);
                                }
                            }

                            List<string> userIdsFromDepartmentIds = _iUserConcurrentlyService.GetUsersByDepartmentIDs(departmentIds);

                            userIds.AddRange(userIdsFromDepartmentIds);

                            userIds = userIds.Distinct().ToList();

                            gmails = _iStaffService.GetGmailsByUserIDs(userIds);
                        }
                    }
                    else
                    {
                        userIds = _iStaffService.GetUserIDs();

                        gmails = _iStaffService.GetGmailsByUserIDs(userIds);
                    }

                    userIds = userIds.Where(p => p != userId).ToList();

                    if (!string.IsNullOrEmpty(updateFolderJS.PasswordHash))
                    {
                        if (!PasswordUtil.CheckValid(updateFolderJS.PasswordHash))
                        {
                            errors.Add(CraeteFolderJS.NameOf_PasswordHash, CheckDataMessageConstants.Global.PASSWORD_INVALID());
                        }
                        else
                        {
                            updateFolderJS.PasswordHash = PasswordUtil.EncryptAES2(updateFolderJS.PasswordHash, _iAppSetting.SecretKeyAES2);
                        }
                    }
                }

                if (errors.Count > 0)
                {
                    resultJs.data = new
                    {
                        suggestName = suggestName
                    };

                    return ResponseServerExtension.Failure2(this, errors: errors, data: resultJs);
                }

                PropertyCopier<UpdateFolderJS, FolderModel>.Copy(updateFolderJS, folder);

                folder.ModifiedBy = userId;
                folder.ModifiedDate = DateTime.Now;
                folder.UserID = userId;
                folder.Level = level;

                bool execute = _iFolderService.Update(folder);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.UpdateFailure, headerLanguage), data: resultJs);
                }

                if (updateFolderJS.IsShare == true)
                {
                    _iFolderRoleService.DeleteByFolderID(folder.ID);   

                    execute = _iFolderRoleService.Create(folderRoles);

                    if (!execute)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.UpdateFailure, headerLanguage), data: resultJs);
                    }
                }

                if (gmails.Count > 0)
                {
                    TemplateSendEmailModel templateSendEmail = _iTemplateSendEmailService.GetTemplateByKey(TemplateSendEmailConstants.Keys.ShareFolder);

                    if (templateSendEmail != null)
                    {
                        string subject = templateSendEmail.Subject;
                        string templateSendEmailShareFolder = templateSendEmail.Content;

                        SendEmailJS sendEmailJS = HttpContext.GetSendEmailModelToken();

                        sendEmailJS.Subject = subject;
                        sendEmailJS.IsBodyHTML = true;
                        sendEmailJS.Content = templateSendEmailShareFolder;
                        sendEmailJS.Tos = gmails;
                        sendEmailJS.IsPostFile = false;

                        _iSendEmailQueueService.QueueSendEmailTask(sendEmailJS);
                    }
                }

                if (userIds != null && userIds.Count > 0)
                {
                    List<NotificationCreateJS> notifications = new List<NotificationCreateJS>();
                    NotificationCreateJS notificationAdd = null;
                    string key = FunctionConstants.MediaShareFoler;
                    foreach (string itemUserId in userIds)
                    {
                        string notiID = Guid.NewGuid().ToString();
                        notificationAdd = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.StorageShareTitle
                        , headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.StorageShareContent, headerLanguage).Replace("{0}", $"{updateFolderJS.Name}"),
                            Type = (int)NotificationsConstants.Type.Storage,
                            RefID = folderId,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = itemUserId,
                            UniqueKey = key,
                        };

                        notifications.Add(notificationAdd);

                        NotificationCreateJS notification = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.StorageShareTitle
                        , headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.StorageShareContent, headerLanguage).Replace("{0}", $"{updateFolderJS.Name}"),
                            Type = (int)NotificationsConstants.Type.Storage,
                            RefID = folderId,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = key,
                        };

                        _iSignalRHelperService.SendSingleNotification(itemUserId, notification);
                    }


                    _iNotificationService.CreateBatch(notifications);
                }

                _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.Folder, ActionConstants.Update), LogActionConstants.Content.Folder.Update(userId, folderId), DateTime.Now, HttpContext, folderId);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {

                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.UpdateSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Đổi tên folder
        /// </summary>
        [HttpPut("Rename")]
        [Authorize]
        public IActionResult Rename([FromBody] RenameFolderJS renameFolderJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                Dictionary<string, string> errors = new Dictionary<string, string>();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                if (renameFolderJS == null)
                {
                    errors.Add(FolderModel.NameOf_Name, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.DataInvalid, headerLanguage));
                }

                if (string.IsNullOrEmpty(renameFolderJS.ID))
                {
                    errors.Add(FolderModel.NameOf_Name, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NotExist, headerLanguage));
                }

                string suggestName = "";

                if (string.IsNullOrEmpty(renameFolderJS.Name))
                {
                    errors.Add(FolderModel.NameOf_Name, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NameEmpty, headerLanguage));
                }
                else
                {
                    FolderModel folder = _iFolderService.Get(renameFolderJS.ID);

                    if (folder == null)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NotExist, headerLanguage), data: resultJs);
                    }

                    if (folder.UserID != userId)
                    {
                        bool check = _iFolderService.CheckHasPermissionShareInFolder(folder.ID, userId);

                        if (!check)
                        {
                            return ResponseServerExtension.Failure(this, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.UserNotRole, headerLanguage), resultJs);
                        }
                    }

                    bool checkExistName = _iFolderService.CheckExistNameWithinUserIDParentFolderWithoutID(folder.ID, renameFolderJS.Name, folder.UserID, folder.ParentID);

                    if (checkExistName)
                    {
                        suggestName = _iFolderService.SuggestName(renameFolderJS.Name);

                        errors.Add(FolderModel.NameOf_Name, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NameExist, headerLanguage));
                    }
                }

                if (errors.Count > 0)
                {
                    resultJs.data = new
                    {
                        suggestName = suggestName
                    };

                    return ResponseServerExtension.Failure2(this, message: null, data: resultJs, errors: errors);
                }

                FolderModel folderModel = new FolderModel
                {
                    ID = renameFolderJS.ID,
                    Name = renameFolderJS.Name,
                    ModifiedBy = userId,
                    ModifiedDate = DateTime.Now
                };

                bool execute = _iFolderService.Update(folderModel);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.RenameFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.Folder, ActionConstants.Folder.Rename), LogActionConstants.Content.Folder.Rename(userId, renameFolderJS.ID), DateTime.Now, HttpContext, renameFolderJS.ID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.RenameSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Di chuyển thư mục
        /// </summary>
        [HttpPut("Transfer")]
        [ValidateModel]
        [Authorize]
        public IActionResult Transfer([FromBody] TransferFolderJS transferFolderJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                FolderModel folder = _iFolderService.Get(transferFolderJS.ID);

                if (folder.UserID != userId)
                {
                    bool check = _iFolderService.CheckHasPermissionShareInFolder(folder.ID, userId);

                    if (!check)
                    {
                        return ResponseServerExtension.Failure(this, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.UserNotRole, headerLanguage), resultJs);
                    }
                }

                if (folder == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NotExist, headerLanguage), data: resultJs);
                }

                if (folder.ParentID == transferFolderJS.ParentID)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NotChangeParent, headerLanguage), data: resultJs);
                }

                FolderModel parentFolder = _iFolderService.Get(transferFolderJS.ParentID);

                int level = 0;

                if (parentFolder != null)
                {
                    level = (parentFolder.Level ?? 0) + 1;
                }

                bool checkExistName = false;

                if (parentFolder != null)
                {
                    bool checkExistParent = _iFolderService.CheckExist(transferFolderJS.ParentID);

                    if (!checkExistParent)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NotExist, headerLanguage), data: resultJs);
                    }

                    checkExistName = _iFolderService.CheckExistNameWithinUserIDParentFolder(folder.Name, parentFolder.UserID, transferFolderJS.ParentID, parentFolder.Type, folder.IsShare);
                }
                else
                {
                    checkExistName = _iFolderService.CheckExistNameWithinUserID(folder.Name, userId, folder.Type, folder.IsShare);
                }

                bool execute = _iFolderService.Transfer(transferFolderJS.ID, transferFolderJS.ParentID, level);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.TransferFailure, headerLanguage), data: resultJs);
                }

                if (checkExistName)
                {
                    string folderName = _iFolderService.SuggestName(folder.Name);

                    bool executeUpdate = _iFolderService.Update(new FolderModel
                    {
                        ID = transferFolderJS.ID,
                        Name = folderName,
                        ModifiedDate = DateTime.Now,
                        ModifiedBy = userId
                    });

                    if (!executeUpdate)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.TransferFailure, headerLanguage), data: resultJs);
                    }
                }

                _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.Folder, ActionConstants.Folder.Transfer), LogActionConstants.Content.Folder.Transfer(userId, transferFolderJS.ID), DateTime.Now, HttpContext, transferFolderJS.ID);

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
        /// Lấy chi tiết thư mục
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

                FolderModel folder = _iFolderService.Detail(id);
                List<FolderRoleModel> folderRoles = new List<FolderRoleModel>();

                if (folder != null)
                {
                    folderRoles = _iFolderRoleService.GetByFolder(folder.ID);
                }

                if (folder.UserID != userId)
                {
                    bool check = _iFolderService.CheckHasPermissionShareInFolder(folder.ID, userId);

                    if (!check)
                    {
                        return ResponseServerExtension.Failure(this, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.UserNotRole, headerLanguage), resultJs);
                    }
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                if (folder != null)
                {
                    folder.PasswordHash = "";
                }

                resultJs.data = new
                {
                    folder = folder,
                    folderRoles = folderRoles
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
        /// Lấy cấu trúc download multi
        /// </summary>
        [HttpPost("GetStructureDownloadMulti")]
        [Authorize]
        [ValidateModel]
        public IActionResult GetStuctureDownloadMulti([FromBody] GetStructureDownloadMultiJS getStructureDownloadMultiJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<FolderModel> folders = new List<FolderModel>();
                List<FileModel> files = new List<FileModel>();

                List<ZipItemJS> zipItems = new List<ZipItemJS>();

                if (getStructureDownloadMultiJS.Folders != null && getStructureDownloadMultiJS.Folders.Count > 0)
                {
                    folders = _iFolderService.Gets(getStructureDownloadMultiJS.Folders);
                }

                if (getStructureDownloadMultiJS.Files != null && getStructureDownloadMultiJS.Files.Count > 0)
                {
                    files = _iFileService.Gets(getStructureDownloadMultiJS.Files);
                }

                if (files != null && files.Count > 0)
                {
                    zipItems.Add(new ZipItemJS
                    {
                        Folder = "",
                        Files = files.Select(p => new ZipItemFileJS
                        {
                            Path = p.Path,
                            IsPrivate = true
                        }).ToList()
                    });
                }

                if (folders != null && folders.Count > 0)
                {
                   folders = _iFolderService.GetByFolderTrees(folders.Select(p => p.ID).ToList());

                    List<FileModel> fileChildrens = _iFileService.GetByFolderTrees(folders.Select(p => p.ID).ToList());

                    files.AddRange(fileChildrens);
                }

                ZipItemJS zipItem = null;
                FolderModel folder = null;
                List<FileModel> filesInFolder = null;

                Func<FolderModel, List<FolderModel>, string> getFolderNameTree = (folder, folders) =>
                {
                    var names = new Stack<string>();

                    while (folder != null)
                    {
                        names.Push(folder.Name);

                        folder = folders.FirstOrDefault(p => p.ID == folder.ParentID);
                    }

                    return string.Join("/", names);
                };

                for (int i = 0; i < folders.Count; i++)
                {
                    folder = folders[i];

                    zipItem = new ZipItemJS
                    {
                        Folder = getFolderNameTree(folder, folders),
                        Files = new List<ZipItemFileJS>()
                    };

                    filesInFolder = files.Where(p => p.FolderID == folder.ID).ToList();

                    if (filesInFolder != null && filesInFolder.Count > 0)
                    {
                        zipItem.Files.AddRange(filesInFolder.Select(p => new ZipItemFileJS
                        {
                            Path = p.Path,
                            IsPrivate = true
                        }));
                    }

                    zipItems.Add(zipItem);
                }

                resultJs.data = new
                {
                    zip = zipItems
                };

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
    }
}
 