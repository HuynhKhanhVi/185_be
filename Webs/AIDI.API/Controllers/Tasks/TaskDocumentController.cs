using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.CloudCDNs;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Fields;
using AIDI.Core.Services.Notifications;
using AIDI.Core.Services.Roles;
using AIDI.Core.Services.TaskDepartmentService;
using AIDI.Core.Services.TaskDocumentConfirms;
using AIDI.Core.Services.TaskDocumentFiles;
using AIDI.Core.Services.TaskDocumentHistories;
using AIDI.Core.Services.TaskDocuments;
using AIDI.Core.Services.TaskLevers;
using AIDI.Core.Services.TaskUserChecks;
using AIDI.Core.Services.TaskUserService;
using AIDI.Core.Services.TaskWork;
using AIDI.Core.Services.Users;
using AIDI.Core.SignalR;
using AIDI.Core.Utils;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.JS.CloudCDNs;
using AIDI.JS.Documents;
using AIDI.JS.Notifications;
using AIDI.JS.Tasks;
using AIDI.Model.Config;
using AIDI.Model.Databases;
using AIDI.Model.Databases.Documents;
using AIDI.Model.Databases.TaskDocumentConfirms;
using AIDI.Model.Databases.TaskDocumentFile;
using AIDI.Model.Databases.TaskDocumentHistories;
using AIDI.Model.Databases.TaskDocuments;
using AIDI.Model.Databases.TaskLevel;
using AIDI.Model.Databases.Tasks;
using AIDI.Model.Databases.TaskUserChecks;
using AIDI.Model.Databases.TaskUsers;
using AIDI.Model.Databases.TaskWorks;
using AIDI.Model.Databases.Users;
using AIDI.Model.Systems.CloudCDNs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySqlX.XDevAPI.Common;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static AIDI.Define.PathConstant;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace AIDI.API.Controllers.Tasks
{
    public class TaskDocumentController : CMSController
    {
        private readonly ITaskDocumentService _iTaskDocumentService;
        private readonly ICore2Context _iCore2Context;
        private readonly IUserService _iUserService;
        private readonly IRoleService _iRoleService;
        private readonly ITaskDocumentFileService _iTaskDocumentFileService;
        private readonly ITaskDocumentHistoriesServices _iTaskDocumentHistoriesServices;
        private ICloudCDNUploadQueueService _iCloudCDNUploadQueueService;
        private ICloudCDNCreateQueueService _iCloudCDNCreateQueueService;
        private readonly ITaskDepartmentService _iTaskDepartmentService;
        private readonly ITaskUserService _iTaskUserService;
        private readonly ITaskDocumentConfirmServices _iTaskDocumentConfirmServices;
        private readonly ITaskLevelServices _iTaskLevelServices;
        private readonly ITaskWorkService _iTaskWorkService;
        private readonly ITaskService _iTaskService;
        private readonly ITaskUserCheckServices _iTaskUserCheckServices;
        private readonly ISignalRHelperService _iSignalRHelperService;
        private INotificationService _iNotificationService;

        public TaskDocumentController(
            IHttpContextAccessor accessor,
            ITaskDocumentService iTaskDocumentService,
            ICore2Context iCore2Context,
            ITaskDocumentHistoriesServices taskDocumentHistoriesServices,
            ICloudCDNUploadQueueService iCloudCDNUploadQueueService,
            ITaskDocumentFileService taskDocumentFileService,
            ICloudCDNCreateQueueService iCloudCDNCreateQueueService,
            IUserService iUserService,
            IRoleService roleService,
            ITaskDepartmentService taskDepartmentService,
            ITaskUserService iTaskUserService,
            ITaskDocumentConfirmServices iTaskDocumentConfirmServices,
            ITaskLevelServices taskLevelServices,
            ITaskWorkService iTaskWorkService,
            ITaskService taskService,
            ITaskUserCheckServices iTaskUserCheckServices,
            ISignalRHelperService iSignalRHelperService,
            INotificationService iNotificationService

        ) : base(accessor)
        {
            _iTaskDocumentService = iTaskDocumentService;
            _iCore2Context = iCore2Context;
            _iUserService = iUserService;
            _iRoleService = roleService;
            _iCloudCDNUploadQueueService = iCloudCDNUploadQueueService;
            _iTaskDocumentFileService = taskDocumentFileService;
            _iCloudCDNCreateQueueService = iCloudCDNCreateQueueService;
            _iTaskDocumentHistoriesServices = taskDocumentHistoriesServices;
            _iTaskDepartmentService = taskDepartmentService;
            _iTaskUserService = iTaskUserService;
            _iTaskDocumentConfirmServices = iTaskDocumentConfirmServices;
            _iTaskLevelServices = taskLevelServices;
            _iTaskWorkService = iTaskWorkService;
            _iTaskService = taskService;
            _iTaskUserCheckServices = iTaskUserCheckServices;
            _iSignalRHelperService = iSignalRHelperService;
            _iNotificationService = iNotificationService;
        }

        [HttpGet("GetList")]
        [Authorize]
        public IActionResult GetList(string taskID, bool isTaskWork = false)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                IEnumerable<TaskDocumentModel> taskDocumentModels = _iTaskDocumentService.GetList(taskID, isTaskWork);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = taskDocumentModels;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateDocumentSuccessfully, headerLanguage), data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("GetDetail")]
        [Authorize]
        public IActionResult GetDetail(string id, string taskID, bool isTaskWork = false)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                TaskDocumentModel taskDocumentModels = _iTaskDocumentService.GetDetail(id, taskID, isTaskWork, CurrentUser.UserID);

                IEnumerable<TaskDocumentFileModel> taskDocumentFileModels = Enumerable.Empty<TaskDocumentFileModel>();

                if (taskDocumentModels != null)
                {
                    taskDocumentFileModels = _iTaskDocumentFileService.Getlist(id, taskID);
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    taskDocumentModels = taskDocumentModels,
                    taskDocumentFileModels = taskDocumentFileModels
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateDocumentSuccessfully, headerLanguage), data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpPost("Create")]
        [Authorize]
        public async Task<IActionResult> Create([FromForm] CreateTaskDocumentJS createData)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string id = !string.IsNullOrEmpty(createData.ID) ? createData.ID : Guid.NewGuid().ToString();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                var processingDepartments = new List<ProcessingDepartmentJS>();
                if (!string.IsNullOrWhiteSpace(createData.Departments))
                {

                    try
                    {
                        // Chuẩn hoá: loại khoảng trắng + dấu " bọc ngoài (nếu có)
                        var raw = createData.Departments.Trim().Trim('"');

                        // Parse về JArray, nếu [] hoặc null thì arr.Count == 0 → bỏ qua
                        var arr = JsonConvert.DeserializeObject<JArray>(raw);

                        if (arr != null && arr.Count > 0)
                        {

                            processingDepartments = arr.ToObject<List<ProcessingDepartmentJS>>()
                                                    ?? new List<ProcessingDepartmentJS>();
                        }
                        // else: [] → bỏ qua không làm gì
                    }
                    catch (Exception ex)
                    {
                        return BadRequest(new { status = 400, message = "Departments không đúng định dạng", error = ex.Message });
                    }
                }

                #region Validate
                #endregion

                #region Upload taskdocument file
                List<TaskDocumentFileModel> taskDocumentFiles = new List<TaskDocumentFileModel>();

                List<IFormFile> files = Request.Form.Files.ToList();
                if (files.Count() > 0)
                {
                    try
                    {
                        string extensionFile = "";

                        for (int i = 0; i < files.Count(); i++)
                        {
                            extensionFile = Path.GetExtension(files[i].FileName);

                            if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionFile) != null)
                            {
                                if (!FileUtil.CheckSizeImage(files[i]))
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
                                }
                            }
                            else if (Constants.EXTENSION_FILE_SOUNDS.FirstOrDefault(p => p == extensionFile) != null)
                            {
                                if (!FileUtil.CheckSizeSound(files[i]))
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_SOUND_SIZE_MB_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
                                }
                            }
                            else if (Constants.EXTENSION_FILE_VIDEOS.FirstOrDefault(p => p == extensionFile) != null)
                            {
                                if (!FileUtil.CheckSizeVideo(files[i]))
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_VIDEO_SIZE_MB_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
                                }
                            }
                            else if (Constants.EXTENSION_FILE_DOCUMENTS.FirstOrDefault(p => p == extensionFile) != null)
                            {
                                if (!FileUtil.CheckSizeDocument(files[i]))
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_DOCUMENT_SIZE_MB_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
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

                        ResponseUploadFileModel responseUploadFile = null;
                        UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();

                        for (int i = 0; i < files.Count(); i++)
                        {

                            folder = PathConstant.TaskDocument.File.Replace("{0}", id);

                            //file = FileUtil.SaveFileImage(files[i], _iWebHostEnvironment.WebRootPath, folder);
                            uploadFileJS.File = files[i];
                            uploadFileJS.IsPrivate = true;
                            uploadFileJS.Folder = folder;
                            responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);

                            if (responseUploadFile.Status == 200)
                            {
                                taskDocumentFiles.Add(new TaskDocumentFileModel
                                {
                                    ID = Guid.NewGuid().ToString(),
                                    TaskID = createData.TaskID,
                                    TaskDocumentID = id,
                                    File = responseUploadFile.Data.Path,
                                    FileName = responseUploadFile.Data.Name,
                                    Size = FileUtil.GetSizeMB(files[i]),
                                    Extension = FileUtil.GetExtension(files[i]),
                                    CreatedBy = CurrentUser.UserID,
                                    Type = (int)FileUtil.GetFileType(FileUtil.GetExtension(files[i])),
                                    TypeFile = (int)TaskDocumentConstants.TypeFile.Local,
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
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.CreateFailure, headerLanguage), data: resultJs);
                    }
                }

                if (createData.FilesShare?.Count() > 0)
                {
                    for (int i = 0; i < createData.FilesShare.Count(); i++)
                    {
                        var item = createData.FilesShare[i];
                        taskDocumentFiles.Add(new TaskDocumentFileModel
                        {
                            ID = Guid.NewGuid().ToString(),
                            TaskID = createData.TaskID,
                            TaskDocumentID = id,
                            File = item.filePath,
                            FileName = item.name,
                            Size = item.size,
                            Extension = item.extension,
                            CreatedBy = CurrentUser.UserID,
                            Type = (int)CalendarFilesConstants.CalendarFilesType.Share,
                            TypeFile = (int)TaskDocumentConstants.TypeFile.Shared,
                        });
                    }
                }

                if (!string.IsNullOrEmpty(createData.FileCreate))
                {

                    taskDocumentFiles.Add(new TaskDocumentFileModel
                    {
                        ID = Guid.NewGuid().ToString(),
                        TaskID = createData.TaskID,
                        TaskDocumentID = id,
                        File = createData.FileCreate,
                        FileName = Path.GetFileName(createData.FileCreate),
                        Size = 0,
                        Extension = Path.GetExtension(createData.FileCreate),
                        CreatedBy = CurrentUser.UserID,
                        Type = (int)CalendarFilesConstants.CalendarFilesType.Share,
                        TypeFile = (int)TaskDocumentConstants.TypeFile.OnlyOffice,
                    });
                }

                #endregion

                DocumentHistories documentHistories = new DocumentHistories();

                string RoleName = _iRoleService.GetRoleName(currentUser.RoleID);

                documentHistories.TaskID = "";
                documentHistories.DocumentStatus = (int)TaskDocumentConstants.Statuses.Draft;
                documentHistories.UserID = currentUser.ID;
                documentHistories.FullName = currentUser.FullName;
                documentHistories.TaskName = "";
                documentHistories.RoleID = currentUser.RoleID;
                documentHistories.RoleName = RoleName;
                documentHistories.Type = (int)TaskHistoryContants.TypeTaskHistory.TaskCRUD;

                createData.CreatedBy = CurrentUser.UserID;
                createData.ID = id;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        string excuteTaskDocument = _iTaskDocumentService.Create(createData, iDBTransaction);

                        bool insertDepartmentProcess = _iTaskDocumentService.CreateBatch(processingDepartments, excuteTaskDocument, iDBTransaction);

                        bool excuteCreateFiles = _iTaskDocumentFileService.CreateBatch(taskDocumentFiles, iDBTransaction);

                        string excuteCreateHistory = _iTaskDocumentHistoriesServices.CreateDocumentHistories(documentHistories, excuteTaskDocument, iDBTransaction);

                        if (!string.IsNullOrEmpty(excuteTaskDocument) && excuteCreateFiles && !string.IsNullOrEmpty(excuteCreateHistory))
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateFailure, headerLanguage));
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateDocumentFailure, headerLanguage));
                    }


                    if (createData.IsInternal)
                    {
                        UserModel user = _iCore2Context.Query<UserModel>("SELECT * FROM Users WHERE ID = @ID", new
                        {
                            ID = CurrentUser.UserID
                        }).FirstOrDefault();
                        var departments = JsonConvert.DeserializeObject<List<ProcessingDepartmentJS>>(createData.Departments);

                        var deptIDs = departments.Select(d => d.DepartmentID).ToList();
                        List<string> listUserID = _iCore2Context.Query<string>("" +
                            "select * from Users U LEFT JOIN UserConcurrentlies UC on UC.UserID = U.ID LEFT JOIN Departments D on D.ID = UC.DepartmentID WHERE D.ID = @DeptID AND ISNULL(U.IsDeleted, 0) = 0 AND U.Status = 1", new
                            {
                                DeptID = deptIDs
                            }).ToList();

                        string contentNoti = $"{user.FullName} đã tạo mới tài liệu trong công văn nội bộ.";

                        List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();

                        foreach (var item in listUserID)
                        {
                            string notiID = Guid.NewGuid().ToString();
                            NotificationCreateJS objNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.DocumentPendings, headerLanguage),
                                Content = contentNoti,
                                Type = (int)NotificationsConstants.Type.Documents,
                                RefID = createData.ID,
                                Time = DateTime.Now,
                                From = CurrentUser.UserID,
                                To = item,
                                UniqueKey = FunctionConstants.Internal
                            };
                            notificationCreateJS.Add(objNoti);

                            NotificationCreateJS objSendNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.DocumentPendings, headerLanguage),
                                Content = contentNoti,
                                Type = (int)NotificationsConstants.Type.Documents,
                                RefID = createData.ID,
                                Time = DateTime.Now,
                                From = CurrentUser.UserID,
                                To = null,
                                UniqueKey = FunctionConstants.Internal
                            };

                            // Gửi thông báo
                            _iSignalRHelperService.SendSingleNotification(item, objSendNoti);
                        }

                        _iNotificationService.CreateBatch(notificationCreateJS);
                    }

                    resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                    resultJs.data = null;

                    return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateDocumentSuccessfully, headerLanguage), data: resultJs);
                }
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpPost("Update")]
        [Authorize]
        public async Task<IActionResult> Update([FromForm] UpdateTaskDocumentJS updateData)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string id = updateData.ID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                #region Validate
                #endregion

                #region Upload taskdocument file
                List<TaskDocumentFileModel> taskDocumentFiles = new List<TaskDocumentFileModel>();

                List<IFormFile> files = Request.Form.Files.ToList();
                if (files.Count() > 0)
                {
                    try
                    {
                        string extensionFile = "";

                        for (int i = 0; i < files.Count(); i++)
                        {
                            extensionFile = Path.GetExtension(files[i].FileName);

                            if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionFile) != null)
                            {
                                if (!FileUtil.CheckSizeImage(files[i]))
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
                                }
                            }
                            else if (Constants.EXTENSION_FILE_SOUNDS.FirstOrDefault(p => p == extensionFile) != null)
                            {
                                if (!FileUtil.CheckSizeSound(files[i]))
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_SOUND_SIZE_MB_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
                                }
                            }
                            else if (Constants.EXTENSION_FILE_VIDEOS.FirstOrDefault(p => p == extensionFile) != null)
                            {
                                if (!FileUtil.CheckSizeVideo(files[i]))
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_VIDEO_SIZE_MB_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
                                }
                            }
                            else if (Constants.EXTENSION_FILE_DOCUMENTS.FirstOrDefault(p => p == extensionFile) != null)
                            {
                                if (!FileUtil.CheckSizeDocument(files[i]))
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_DOCUMENT_SIZE_MB_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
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

                        ResponseUploadFileModel responseUploadFile = null;
                        UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();

                        for (int i = 0; i < files.Count(); i++)
                        {

                            folder = PathConstant.TaskDocument.File.Replace("{0}", id);

                            //file = FileUtil.SaveFileImage(files[i], _iWebHostEnvironment.WebRootPath, folder);
                            uploadFileJS.File = files[i];
                            uploadFileJS.IsPrivate = true;
                            uploadFileJS.Folder = folder;
                            responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);

                            if (responseUploadFile.Status == 200)
                            {
                                taskDocumentFiles.Add(new TaskDocumentFileModel
                                {
                                    ID = Guid.NewGuid().ToString(),
                                    TaskID = updateData.TaskID,
                                    TaskDocumentID = id,
                                    File = responseUploadFile.Data.Path,
                                    FileName = responseUploadFile.Data.Name,
                                    Size = FileUtil.GetSizeMB(files[i]),
                                    Extension = FileUtil.GetExtension(files[i]),
                                    CreatedBy = CurrentUser.UserID,
                                    Type = (int)FileUtil.GetFileType(FileUtil.GetExtension(files[i])),
                                    TypeFile = (int)TaskDocumentConstants.TypeFile.Local,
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
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.CreateFailure, headerLanguage), data: resultJs);
                    }
                }

                if (updateData.FilesShare?.Count() > 0)
                {
                    for (int i = 0; i < updateData.FilesShare.Count(); i++)
                    {
                        var item = updateData.FilesShare[i];
                        taskDocumentFiles.Add(new TaskDocumentFileModel
                        {
                            ID = Guid.NewGuid().ToString(),
                            TaskID = updateData.TaskID,
                            TaskDocumentID = id,
                            File = item.filePath,
                            FileName = item.name,
                            Size = item.size,
                            Extension = item.extension,
                            CreatedBy = CurrentUser.UserID,
                            Type = (int)CalendarFilesConstants.CalendarFilesType.Share,
                            TypeFile = (int)TaskDocumentConstants.TypeFile.Shared,
                        });
                    }
                }

                if (!string.IsNullOrEmpty(updateData.FileCreate))
                {

                    taskDocumentFiles.Add(new TaskDocumentFileModel
                    {
                        ID = Guid.NewGuid().ToString(),
                        TaskID = updateData.TaskID,
                        TaskDocumentID = id,
                        File = updateData.FileCreate,
                        FileName = Path.GetFileName(updateData.FileCreate),
                        Size = 0,
                        Extension = Path.GetExtension(updateData.FileCreate),
                        CreatedBy = CurrentUser.UserID,
                        Type = (int)CalendarFilesConstants.CalendarFilesType.Share,
                        TypeFile = (int)TaskDocumentConstants.TypeFile.OnlyOffice,
                    });
                }



                #endregion

                List<string> listIdDeleteFile = new List<string>();
                List<string> listIdDeleteFileShare = new List<string>();

                if (!string.IsNullOrEmpty(updateData.ListDeletedFile))
                    listIdDeleteFile = updateData.ListDeletedFile.Split(';').Where(s => !string.IsNullOrWhiteSpace(s)).ToList();

                if (!string.IsNullOrEmpty(updateData.ListDeletedFileShare))
                    listIdDeleteFileShare = updateData.ListDeletedFileShare.Split(';').Where(s => !string.IsNullOrWhiteSpace(s)).ToList();

                updateData.CreatedBy = CurrentUser.UserID;


                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excuteTaskDocument = _iTaskDocumentService.Update(updateData, iDBTransaction);

                        bool excuteCreateFiles = (taskDocumentFiles.Count == 0 || taskDocumentFiles == null) || _iTaskDocumentFileService.CreateBatch(taskDocumentFiles, iDBTransaction);

                        bool executeDeleteFile = true;
                        bool executeDeleteFileShare = true;
                        if (listIdDeleteFile.Count() > 0)
                        {
                            executeDeleteFile = _iTaskDocumentService.DeleteBatch(listIdDeleteFile, iDBTransaction);
                        }

                        if (listIdDeleteFileShare.Count() > 0)
                        {
                            executeDeleteFileShare = _iTaskDocumentService.DeleteBatch(listIdDeleteFileShare, iDBTransaction);
                        }

                        if (excuteTaskDocument && excuteCreateFiles)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateFailure, headerLanguage));
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateDocumentFailure, headerLanguage));
                    }

                    resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                    resultJs.data = id;

                    return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateDocumentSuccessfully, headerLanguage), data: resultJs);
                }
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("CreateFile")]
        [Authorize]
        public async Task<IActionResult> CreateFile(string fileName)
        {
            try
            {
                if (string.IsNullOrEmpty(fileName))
                {
                    return ResponseServerExtension.Failure(this, message: "Vui lòng nhập tên file");
                }

                string newFileName = StringHelper.RemoveSign4VietnameseString(fileName).ToLower().Trim();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                string docID = Guid.NewGuid().ToString();

                CreateFileCloudJS createFileCloudJS = new CreateFileCloudJS();

                createFileCloudJS.Path = PathConstant.TaskDocument.File.Replace("{0}", docID) + "/" + newFileName + ".docx";
                createFileCloudJS.IsPrivate = true;
                createFileCloudJS.Token = HttpContext.GetCreateFileModelToken().Token;

                ResponseCreateFileModel data = await _iCloudCDNCreateQueueService.QueueCreateTask(createFileCloudJS);

                object res = new
                {
                    data = data.Data,
                    id = docID
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateDocumentSuccessfully, headerLanguage), data: res);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("Submitted")]
        [Authorize]
        public IActionResult Submitted(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                UserModel currentUser = _iUserService.GetUserCurrent2();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                TaskDocumentModel taskDocumentModel = _iTaskDocumentService.Get(id);

                DocumentHistories documentHistories = new DocumentHistories();

                TaskModel taskModel = _iTaskService.Get(taskDocumentModel.TaskID);

                string RoleName = _iRoleService.GetRoleName(currentUser.RoleID);

                documentHistories.TaskID = taskDocumentModel.TaskID;
                documentHistories.DocumentStatus = (int)TaskDocumentConstants.Statuses.Submitted;
                documentHistories.UserID = currentUser.ID;
                documentHistories.FullName = currentUser.FullName;
                documentHistories.TaskName = "";
                documentHistories.RoleID = currentUser.RoleID;
                documentHistories.RoleName = RoleName;
                documentHistories.Type = (int)TaskHistoryContants.TypeTaskHistory.TaskCRUD;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excuteUpdateStatus = _iTaskDocumentService.UpdateStatus(id, (int)TaskDocumentConstants.Statuses.Submitted, iDBTransaction);
                        string excuteCreateHistory = _iTaskDocumentHistoriesServices.CreateDocumentHistories(documentHistories, id, iDBTransaction);
                        if (excuteUpdateStatus)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateDocumentFailure, headerLanguage));
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateDocumentFailure, headerLanguage));
                    }
                }

                #region Push Notifications
                string roleName = _iRoleService.GetRoleNameByUserID(CurrentUser.UserID);

                //Type 1: Giao việc, 2: Nhận việc, 3: Kiểm duyệt
                var metaData = new
                {
                    Status = _iCore2Context.Query<string>(@"select [Status] from tasks where ID = @ID", new { ID = taskDocumentModel.TaskID }).FirstOrDefault(),
                    Type = 1
                };

                List<TaskUserModel> taskUsers = _iTaskUserService.GetByTaskId(taskDocumentModel.TaskID, false).ToList();

                List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();

                List<string> listDepartmentIDs = taskUsers.Where(t => !t.Type).Select(t => t.DepartmentID).Distinct().ToList();

                List<string> listUserIDs = taskUsers.Where(t => t.Type).Select(t => t.UserID).Distinct().ToList();

                List<string> listUser = new List<string>();

                TaskUserCheckModel taskUserCheckModel = _iTaskUserCheckServices.GetByTaskID(taskDocumentModel.TaskID);


                foreach (var item in listDepartmentIDs)
                {
                    List<string> userIds = _iTaskDepartmentService.GetListIDLeadOfDepartment(item);

                    foreach (var x in userIds)
                    {
                        listUser.Add(x);
                    }
                }

                foreach (var item in listUserIDs)
                {
                    if (item != CurrentUser.UserID)
                    { listUser.Add(item); }
                }

                listUser.Add(taskModel.CreatedBy);

                //foreach (var item in taskUsers)
                //{
                //    if (item.UserID != null)
                //    {
                //        listUser.Add(item.UserID);
                //    }
                //}

                //string nameStatus = confirmTask.Status == (int)TaskResultConstants.Statuses.Return ? "Trả lại" : confirmTask.Status == (int)TaskResultConstants.Statuses.Completed ? "Duyệt" : "Không duyệt";

                if (listUser.Count > 0)
                {
                    foreach (var item in listUser)
                    {
                        string notiID = Guid.NewGuid().ToString();
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskDocumentSubmittedTitle, headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskDocumentSubmitted, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{currentUser.FullName}").Replace("{2}", taskDocumentModel.Name).Replace("{3}", $"{taskModel.Name}"),
                            Type = (int)NotificationsConstants.Type.Task,
                            RefID = taskDocumentModel.TaskID,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = item,
                            UniqueKey = FunctionConstants.Task,
                            MetaData = JsonConvert.SerializeObject(metaData)
                        };

                        notificationCreateJS.Add(objNoti);

                        _iSignalRHelperService.SendSingleNotification(item, objNoti);
                    }
                }

                if (taskUserCheckModel != null)
                {
                    var metaDataCheck = new
                    {
                        Status = _iCore2Context.Query<string>(@"select [Status] from tasks where ID = @ID", new { ID = taskDocumentModel.TaskID }).FirstOrDefault(),
                        Type = 3
                    };

                    string notiID = Guid.NewGuid().ToString();
                    NotificationCreateJS objNoti = new NotificationCreateJS
                    {
                        ID = notiID,
                        Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskDocumentSubmittedTitle, headerLanguage),
                        Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskDocumentSubmitted, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{currentUser.FullName}").Replace("{2}", taskDocumentModel.Name).Replace("{3}", $"{taskModel.Name}"),
                        Type = (int)NotificationsConstants.Type.Task,
                        RefID = taskDocumentModel.TaskID,
                        Time = DateTime.Now,
                        From = CurrentUser.UserID,
                        To = taskUserCheckModel.UserID,
                        UniqueKey = FunctionConstants.Task,
                        MetaData = JsonConvert.SerializeObject(metaDataCheck)
                    };

                    _iSignalRHelperService.SendSingleNotification(taskUserCheckModel.UserID, objNoti);
                    notificationCreateJS.Add(objNoti);
                }

                _iNotificationService.CreateBatch(notificationCreateJS);


                #endregion

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateDocumentSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("Cancel")]
        [Authorize]
        public IActionResult Cancel(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                TaskDocumentModel taskDocumentModel = _iTaskDocumentService.Get(id);

                DocumentHistories documentHistories = new DocumentHistories();

                string RoleName = _iRoleService.GetRoleName(currentUser.RoleID);

                documentHistories.TaskID = taskDocumentModel.TaskID;
                documentHistories.DocumentStatus = (int)TaskDocumentConstants.Statuses.Cancelled;
                documentHistories.UserID = currentUser.ID;
                documentHistories.FullName = currentUser.FullName;
                documentHistories.TaskName = "";
                documentHistories.RoleID = currentUser.RoleID;
                documentHistories.RoleName = RoleName;
                documentHistories.Type = (int)TaskHistoryContants.TypeTaskHistory.TaskCRUD;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excuteUpdateStatus = _iTaskDocumentService.UpdateStatus(id, (int)TaskDocumentConstants.Statuses.Cancelled, iDBTransaction);
                        string excuteCreateHistory = _iTaskDocumentHistoriesServices.CreateDocumentHistories(documentHistories, id, iDBTransaction);
                        if (excuteUpdateStatus)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateDocumentFailure, headerLanguage));
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateDocumentFailure, headerLanguage));
                    }

                    // Lấy thông tin user hiện tại
                    UserModel user = _iCore2Context.Query<UserModel>(
                        "SELECT * FROM Users WHERE ID = @ID",
                        new { ID = CurrentUser.UserID }
                    ).FirstOrDefault();

                    // ✅ Lấy danh sách phòng ban xử lý từ TaskDocuments
                    string jsonDept = _iCore2Context.Query<string>(
                        @"SELECT DISTINCT PD.DepartmentID
                          FROM TaskDocuments TD
                          LEFT JOIN ProcessingDepartment PD ON PD.TaskDocumentID = TD.ID
                          LEFT JOIN Departments D ON D.ID = PD.DepartmentID
                          LEFT JOIN UserConcurrentlies UC ON UC.DepartmentID = PD.DepartmentID
                          LEFT JOIN Users U ON U.ID = UC.UserID
                          WHERE TD.ID = @ID
                                AND ISNULL(U.IsDeleted, 0) = 0 
                                AND U.Status = 1 
                                AND ISNULL(TD.IsDeleted, 0) = 0
                          FOR JSON PATH;",
                        new { ID = id }
                    ).FirstOrDefault();

                    // ✅ Deserialize JSON → List<Department>
                    var departments = JsonConvert.DeserializeObject<List<ProcessingDepartmentJS>>(jsonDept ?? "[]");

                    // Lấy danh sách DepartmentID
                    var deptIDs = departments.Select(d => d.DepartmentID).Distinct().ToList();

                    // ✅ Query lấy user trong tất cả phòng ban
                    List<string> listUserID = _iCore2Context.Query<string>(
                      @"SELECT DISTINCT U.ID
                          FROM Users U
                          LEFT JOIN UserConcurrentlies UC ON UC.UserID = U.ID
                          LEFT JOIN Departments D ON D.ID = UC.DepartmentID
                          WHERE D.ID IN @DeptIDs 
                                AND ISNULL(U.IsDeleted, 0) = 0 
                                AND U.Status = 1",
                        new { DeptIDs = deptIDs }
                    ).ToList();

                    TaskDocumentModel taskDocument = _iTaskDocumentService.Get(id);
                    string contentNoti = $"{user.FullName} đã hủy {taskDocument.Name}";

                    List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                    foreach (var item in listUserID)
                    {
                        string notiID = Guid.NewGuid().ToString();
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.DocumentPendings, headerLanguage),
                            Content = contentNoti,
                            Type = (int)NotificationsConstants.Type.Documents,
                            RefID = id,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = item,
                            UniqueKey = FunctionConstants.Degital
                        };

                        notificationCreateJS.Add(objNoti);

                        NotificationCreateJS objSendNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.DocumentPendings, headerLanguage),
                            Content = contentNoti,
                            Type = (int)NotificationsConstants.Type.Documents,
                            RefID = id,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = FunctionConstants.Degital
                        };

                        // ✅ Gửi thông báo đến tất cả user thuộc các phòng ban xử lý
                        _iSignalRHelperService.SendSingleNotification(item, objSendNoti);
                    }


                    _iNotificationService.CreateBatch(notificationCreateJS);


                    resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                    resultJs.data = null;

                    return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateDocumentSuccessfully, headerLanguage), data: resultJs);
                }


            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpPost("Confirmed")]
        [Authorize]
        public IActionResult Confirmed([FromBody] ConfirmTaskDocumentJS confirmTaskDocumentJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                TaskDocumentModel taskDocumentModel = _iTaskDocumentService.Get(confirmTaskDocumentJS.ID);

                DocumentHistories documentHistories = new DocumentHistories();

                TaskModel task = _iTaskService.Get(confirmTaskDocumentJS.TaskID);

                string RoleName = _iRoleService.GetRoleName(currentUser.RoleID);

                bool isReturn = confirmTaskDocumentJS.Type == (int)TaskDocumentConstants.TypeConfirm.Return;

                int status = isReturn ? (int)TaskDocumentConstants.Statuses.Draft :
                            (confirmTaskDocumentJS.Type == (int)TaskDocumentConstants.TypeConfirm.Sign ?
                            (int)TaskDocumentConstants.Statuses.AwaitingSign :
                            (int)TaskDocumentConstants.Statuses.Approved);

                bool isSign = confirmTaskDocumentJS.Type == (int)TaskDocumentConstants.TypeConfirm.Sign;

                #region Create TaskDocumentHistory
                documentHistories.TaskID = taskDocumentModel.TaskID;
                documentHistories.DocumentStatus = status;
                documentHistories.UserID = currentUser.ID;
                documentHistories.FullName = currentUser.FullName;
                documentHistories.TaskName = "";
                documentHistories.RoleID = currentUser.RoleID;
                documentHistories.RoleName = RoleName;
                documentHistories.Type = (int)TaskHistoryContants.TypeTaskHistory.TaskCRUD;
                documentHistories.Reason = confirmTaskDocumentJS.Reason;

                TaskDocumentHistoriesModel taskDocumentHistoriesModel = new TaskDocumentHistoriesModel
                {
                    ID = Guid.NewGuid().ToString(),
                    TaskDocumentID = confirmTaskDocumentJS.ID,
                    Reason = confirmTaskDocumentJS.Reason,
                    Status = status,
                };
                #endregion

                Obj_UserRoleDepartmentID objUserRole = _iCore2Context.Query<Obj_UserRoleDepartmentID>(
                                                @"SELECT * from dbo.FN_GetUserRoleForTask(@UserID, @TaskID, @TaskWorkID)", new
                                                {
                                                    TaskID = confirmTaskDocumentJS.TaskID,
                                                    UserID = currentUser.ID,
                                                    TaskWorkID = confirmTaskDocumentJS.TaskWorkID
                                                }
                                    ).FirstOrDefault();

                //bool isPOAD = objUserRole != null ? _iTaskDepartmentService.CheckIsPOAD(objUserRole.DepartmentID) : false;
                //TaskUserModel taskUser = new TaskUserModel();
                //bool checkAllUsersSeekApproval = true;

                //if (objUserRole.UserRole == 1)
                //{
                //    taskUser = _iTaskUserService.GetTaskUserFromDepartment(confirmTaskDocumentJS.TaskID, objUserRole.DepartmentID);
                //    checkAllUsersSeekApproval = _iCore2Context.Query<int>(@"
                //    select count(1) from TaskUsers where Status != 2 and TaskID = @TaskID and ID != @ID "
                //,
                //    new { TaskID = confirmTaskDocumentJS.TaskID, ID = taskUser.ID }).FirstOrDefault() > 0;

                //}
                //else if (objUserRole.UserRole == 2 && isPOAD)
                //{
                //    taskUser = _iTaskUserService.GetTaskUserFromDepartment(confirmTaskDocumentJS.TaskID, objUserRole.DepartmentID);
                //    checkAllUsersSeekApproval = _iCore2Context.Query<int>(@"
                //    select count(1) from TaskUsers where Status != 2 and TaskID = @TaskID and ID != @ID "
                //,
                //    new { TaskID = confirmTaskDocumentJS.TaskID, ID = taskUser.ID }).FirstOrDefault() > 0;
                //}
                //else if (objUserRole.UserRole == 3)
                //{
                //    taskUser = _iTaskUserService.GetByTaskId_UserID(confirmTaskDocumentJS.TaskID, CurrentUser.UserID, confirmTaskDocumentJS.TaskWorkID);
                //    checkAllUsersSeekApproval = _iCore2Context.Query<int>(@"
                //    select count(1) from TaskUsers where Status != 2 and TaskID = @TaskID and ID != @ID "
                //,
                //    new { TaskID = confirmTaskDocumentJS.TaskID, ID = taskUser.ID }).FirstOrDefault() > 0;
                //}

                #region Create TaskConfirm
                TaskDocumentConfirmModel taskDocumentConfirmModel = new TaskDocumentConfirmModel();

                taskDocumentConfirmModel = new TaskDocumentConfirmModel
                {
                    ID = Guid.NewGuid().ToString(),
                    TaskID = confirmTaskDocumentJS.TaskID,
                    TaskWorkID = confirmTaskDocumentJS.TaskWorkID,
                    TaskDocumentID = confirmTaskDocumentJS.ID,
                    ConfirmContent = confirmTaskDocumentJS.Reason,
                    ConfirmDate = DateTime.Now,
                    ConfirmBy = currentUser.ID,
                    Status = confirmTaskDocumentJS.Type == (int)TaskDocumentConstants.TypeConfirm.Return ?
                    (int)TaskResultConstants.Statuses.Return :
                    (int)TaskResultConstants.Statuses.Completed
                };

                bool isAssignor = _iCore2Context.Query<string>(@"select CreatedBy from Tasks where ID = @ID", new { ID = taskDocumentModel.TaskID }).FirstOrDefault() == currentUser.ID;

                TaskLevelModel currentLevel = _iTaskLevelServices.GetCurrentLevel(confirmTaskDocumentJS.TaskID);

                int? currentLevelConfirm = null;

                if (isReturn)
                {
                    currentLevelConfirm = null;
                }

                bool isDirectorCreate = _iTaskDepartmentService.CheckIsDirect(task.CreatedBy);
                bool isHadUserCheck = _iCore2Context.Query<int>(@"select 1 from TaskUserChecks where TaskID = @TaskID", new { TaskID = task.ID }).FirstOrDefault() > 0;
                bool isUserCheck = _iTaskUserCheckServices.CheckExists(task.ID, currentUser.ID);

                #endregion

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        // bool excuteUpdateStatus = _iTaskDocumentService.UpdateStatus(confirmTaskDocumentJS.ID, status, iDBTransaction);

                        // bool excuteUpdateStatus = (objUserRole.UserRole == 1 || (objUserRole.UserRole == 2 && isPOAD)) ? (_iTaskDocumentService.UpdateStatus(confirmTaskDocumentJS.ID, status, iDBTransaction)) : true;

                        bool excuteUpdateStatus = !(!isDirectorCreate && isHadUserCheck) ?
                            (!(isAssignor || isReturn) || _iTaskDocumentService.UpdateStatus(confirmTaskDocumentJS.ID, status, iDBTransaction)) :
                            (!isUserCheck || _iTaskDocumentService.UpdateStatus(confirmTaskDocumentJS.ID, status, iDBTransaction));

                        bool excuteSign = !isSign || _iTaskDocumentService.AwaitSign(confirmTaskDocumentJS.ID, iDBTransaction);

                        string excuteCreateTaskDocumentConfirm = _iTaskDocumentConfirmServices.Create(taskDocumentConfirmModel, iDBTransaction);

                        //bool excuteReturnTaskWork = !isReturn || _iTaskWorkService.UpdateStatusSingle(confirmTaskDocumentJS.TaskWorkID, (int)TaskResultConstants.Statuses.Return, currentLevelConfirm, iDBTransaction);

                        //string excuteCreateHistory = _iTaskDocumentHistoriesServices.Create(taskDocumentHistoriesModel, iDBTransaction);
                        string excuteCreateHistory = _iTaskDocumentHistoriesServices.CreateDocumentHistories(documentHistories, confirmTaskDocumentJS.ID, iDBTransaction);

                        bool excuteReturn = !isReturn || _iTaskDocumentService.UpdateStatus(confirmTaskDocumentJS.ID, status, iDBTransaction);

                        if (excuteUpdateStatus && excuteSign && excuteReturn)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateDocumentFailure, headerLanguage));
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateDocumentFailure, headerLanguage));
                    }
                    if (confirmTaskDocumentJS.Type == (int)TaskDocumentConstants.Statuses.Submitted)
                    {
                        // Lấy thông tin user hiện tại
                        UserModel user = _iCore2Context.Query<UserModel>(
                            "SELECT * FROM Users WHERE ID = @ID",
                            new { ID = CurrentUser.UserID }
                        ).FirstOrDefault();

                        // ✅ Lấy danh sách phòng ban xử lý từ TaskDocuments
                        string jsonDept = _iCore2Context.Query<string>(
                            @"SELECT DISTINCT PD.DepartmentID
                          FROM TaskDocuments TD
                          LEFT JOIN ProcessingDepartment PD ON PD.TaskDocumentID = TD.ID
                          LEFT JOIN Departments D ON D.ID = PD.DepartmentID
                          LEFT JOIN UserConcurrentlies UC ON UC.DepartmentID = PD.DepartmentID
                          LEFT JOIN Users U ON U.ID = UC.UserID
                          WHERE TD.ID = @ID
                                AND ISNULL(U.IsDeleted, 0) = 0 
                                AND U.Status = 1 
                                AND ISNULL(TD.IsDeleted, 0) = 0
                          FOR JSON PATH;",
                            new { ID = confirmTaskDocumentJS.ID }
                        ).FirstOrDefault();

                        // ✅ Deserialize JSON → List<Department>
                        var departments = JsonConvert.DeserializeObject<List<ProcessingDepartmentJS>>(jsonDept ?? "[]");

                        // Lấy danh sách DepartmentID
                        var deptIDs = departments.Select(d => d.DepartmentID).Distinct().ToList();

                        // ✅ Query lấy user trong tất cả phòng ban
                        List<string> listUserID = _iCore2Context.Query<string>(
                          @"SELECT DISTINCT U.ID
                          FROM Users U
                          LEFT JOIN UserConcurrentlies UC ON UC.UserID = U.ID
                          LEFT JOIN Departments D ON D.ID = UC.DepartmentID
                          WHERE D.ID IN @DeptIDs 
                                AND ISNULL(U.IsDeleted, 0) = 0 
                                AND U.Status = 1",
                            new { DeptIDs = deptIDs }
                        ).ToList();

                        TaskDocumentModel taskDocument = _iTaskDocumentService.Get(confirmTaskDocumentJS.ID);
                        string contentNoti = $"{user.FullName} đã duyệt {taskDocument.Name}";

                        List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                        foreach (var item in listUserID)
                        {
                            string notiID = Guid.NewGuid().ToString();
                            NotificationCreateJS objNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.DocumentPendings, headerLanguage),
                                Content = contentNoti,
                                Type = (int)NotificationsConstants.Type.Calendar,
                                RefID = confirmTaskDocumentJS.ID,
                                Time = DateTime.Now,
                                From = CurrentUser.UserID,
                                To = item,
                                UniqueKey = FunctionConstants.Degital
                            };

                            notificationCreateJS.Add(objNoti);

                            NotificationCreateJS objSendNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.DocumentPendings, headerLanguage),
                                Content = contentNoti,
                                Type = (int)NotificationsConstants.Type.Documents,
                                RefID = confirmTaskDocumentJS.ID,
                                Time = DateTime.Now,
                                From = CurrentUser.UserID,
                                To = null,
                                UniqueKey = FunctionConstants.Degital
                            };

                            // ✅ Gửi thông báo đến tất cả user thuộc các phòng ban xử lý
                            _iSignalRHelperService.SendSingleNotification(item, objSendNoti);
                        }


                        _iNotificationService.CreateBatch(notificationCreateJS);
                    }

                    if (isReturn)
                    {
                        // Lấy thông tin user hiện tại
                        UserModel user = _iCore2Context.Query<UserModel>(
                            "SELECT * FROM Users WHERE ID = @ID",
                            new { ID = CurrentUser.UserID }
                        ).FirstOrDefault();

                        // ✅ Lấy danh sách phòng ban xử lý từ TaskDocuments
                        string jsonDept = _iCore2Context.Query<string>(
                            @"SELECT DISTINCT PD.DepartmentID
                          FROM TaskDocuments TD
                          LEFT JOIN ProcessingDepartment PD ON PD.TaskDocumentID = TD.ID
                          LEFT JOIN Departments D ON D.ID = PD.DepartmentID
                          LEFT JOIN UserConcurrentlies UC ON UC.DepartmentID = PD.DepartmentID
                          LEFT JOIN Users U ON U.ID = UC.UserID
                          WHERE TD.ID = @ID
                                AND ISNULL(U.IsDeleted, 0) = 0 
                                AND U.Status = 1 
                                AND ISNULL(TD.IsDeleted, 0) = 0
                          FOR JSON PATH;",
                            new { ID = confirmTaskDocumentJS.ID }
                        ).FirstOrDefault();

                        // ✅ Deserialize JSON → List<Department>
                        var departments = JsonConvert.DeserializeObject<List<ProcessingDepartmentJS>>(jsonDept ?? "[]");

                        // Lấy danh sách DepartmentID
                        var deptIDs = departments.Select(d => d.DepartmentID).Distinct().ToList();

                        // ✅ Query lấy user trong tất cả phòng ban
                        List<string> listUserID = _iCore2Context.Query<string>(
                          @"SELECT DISTINCT U.ID
                          FROM Users U
                          LEFT JOIN UserConcurrentlies UC ON UC.UserID = U.ID
                          LEFT JOIN Departments D ON D.ID = UC.DepartmentID
                          WHERE D.ID IN @DeptIDs 
                                AND ISNULL(U.IsDeleted, 0) = 0 
                                AND U.Status = 1",
                            new { DeptIDs = deptIDs }
                        ).ToList();

                        TaskDocumentModel taskDocument = _iTaskDocumentService.Get(confirmTaskDocumentJS.ID);
                        string contentNoti = $"{user.FullName} đã trả lại {taskDocument.Name}";

                        List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                        foreach (var item in listUserID)
                        {
                            string notiID = Guid.NewGuid().ToString();
                            NotificationCreateJS objNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.DocumentPendings, headerLanguage),
                                Content = contentNoti,
                                Type = (int)NotificationsConstants.Type.Calendar,
                                RefID = confirmTaskDocumentJS.ID,
                                Time = DateTime.Now,
                                From = CurrentUser.UserID,
                                To = item,
                                UniqueKey = FunctionConstants.Degital
                            };

                            notificationCreateJS.Add(objNoti);

                            NotificationCreateJS objSendNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.DocumentPendings, headerLanguage),
                                Content = contentNoti,
                                Type = (int)NotificationsConstants.Type.Documents,
                                RefID = confirmTaskDocumentJS.ID,
                                Time = DateTime.Now,
                                From = CurrentUser.UserID,
                                To = null,
                                UniqueKey = FunctionConstants.Degital
                            };

                            // ✅ Gửi thông báo đến tất cả user thuộc các phòng ban xử lý
                            _iSignalRHelperService.SendSingleNotification(item, objSendNoti);
                        }


                        _iNotificationService.CreateBatch(notificationCreateJS);
                    }



                    if (confirmTaskDocumentJS.Type == (int)TaskDocumentConstants.Statuses.Signed)
                    {
                        List<string> listUserID = _iCore2Context.Query<string>("SELECT UC.UserID FROM UserConcurrentlies UC JOIN Roles R ON UC.RoleID = R.ID WHERE R.IsDirector = 1  ", new
                        {

                        }).ToList();

                        List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();

                        foreach (var item in listUserID)
                        {
                            string notiID = Guid.NewGuid().ToString();
                            NotificationCreateJS objNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.DocumentPendings, headerLanguage),
                                Content = "Bạn có công văn đang chờ ban hành",
                                Type = (int)NotificationsConstants.Type.Documents,
                                RefID = confirmTaskDocumentJS.ID,
                                Time = DateTime.Now,
                                From = CurrentUser.UserID,
                                To = item,
                                UniqueKey = FunctionConstants.pendingIssuance
                            };
                            notificationCreateJS.Add(objNoti);

                            NotificationCreateJS objSendNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.DocumentPendings, headerLanguage),
                                Content = "Bạn có công văn đang chờ ban hành",
                                Type = (int)NotificationsConstants.Type.Documents,
                                RefID = confirmTaskDocumentJS.ID,
                                Time = DateTime.Now,
                                From = CurrentUser.UserID,
                                To = null,
                                UniqueKey = FunctionConstants.pendingIssuance
                            };

                            // Gửi thông báo
                            _iSignalRHelperService.SendSingleNotification(item, objSendNoti);
                        }
                        _iNotificationService.CreateBatch(notificationCreateJS);
                    }


                }

                //#region Push Notifications
                //string roleName = _iRoleService.GetRoleNameByUserID(CurrentUser.UserID);

                ////Type 1: Giao việc, 2: Nhận việc, 3: Kiểm duyệt
                //var metaData = new
                //{
                //    Status = _iCore2Context.Query<string>(@"select [Status] from tasks where ID = @ID", new { ID = task.ID }).FirstOrDefault(),
                //    Type = 2
                //};

                //List<TaskUserModel> taskUsers = _iTaskUserService.GetByTaskId(task.ID, false).ToList();

                //List<NotificationCreateJS> notificationCreateJS1 = new List<NotificationCreateJS>();

                //TaskUserCheckModel taskUserCheckModel = _iTaskUserCheckServices.GetByTaskID(task.ID);

                //List<string> listDepartmentIDs = taskUsers.Where(t => !t.Type).Select(t => t.DepartmentID).Distinct().ToList();

                //List<string> listUser = new List<string>();

                //foreach (var item in listDepartmentIDs)
                //{
                //    List<string> userIds = _iTaskDepartmentService.GetListIDLeadOfDepartment(item);

                //    foreach (var x in userIds)
                //    {
                //        listUser.Add(x);
                //    }
                //}

                //foreach (var item in taskUsers)
                //{
                //    if (item.UserID != null)
                //    {
                //        listUser.Add(item.UserID);
                //    }
                //}

                //string nameStatus = confirmTaskDocumentJS.Type == (int)TaskResultConstants.Statuses.Return ? "Trả lại" : confirmTaskDocumentJS.Type == (int)TaskResultConstants.Statuses.Completed ? "Duyệt" : "Không duyệt";

                //if (listUser.Count > 0)
                //{
                //    foreach (var item in listUser)
                //    {
                //        string notiID = Guid.NewGuid().ToString();
                //        NotificationCreateJS objNoti = new NotificationCreateJS
                //        {
                //            ID = notiID,
                //            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskConfirmTitle, headerLanguage),
                //            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskConfirm, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{currentUser.FullName}").Replace("{2}", $"{nameStatus}").Replace("{3}", $"{task.Name}"),
                //            Type = (int)NotificationsConstants.Type.Task,
                //            RefID = task.ID,
                //            Time = DateTime.Now,
                //            From = CurrentUser.UserID,
                //            To = item,
                //            UniqueKey = FunctionConstants.Task,
                //            MetaData = JsonConvert.SerializeObject(metaData)
                //        };

                //        notificationCreateJS1.Add(objNoti);

                //        object objSendNoti = new NotificationCreateJS
                //        {
                //            ID = notiID,
                //            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskDocumentConfirmTitle, headerLanguage),
                //            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskDocumentConfirm, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{currentUser.FullName}").Replace("{2}", $"{nameStatus}").Replace("{3}", $"{task.Name}"),
                //            Type = (int)NotificationsConstants.Type.Task,
                //            RefID = task.ID,
                //            Time = DateTime.Now,
                //            From = CurrentUser.UserID,
                //            To = item,
                //            UniqueKey = FunctionConstants.Task,
                //            MetaData = JsonConvert.SerializeObject(metaData)
                //        };

                //        _iSignalRHelperService.SendSingleNotification(item, objSendNoti);
                //    }
                //}

                //if (taskUserCheckModel != null)
                //{
                //    var metaDataCheck = new
                //    {
                //        Status = _iCore2Context.Query<string>(@"select [Status] from tasks where ID = @ID", new { ID = task.ID }).FirstOrDefault(),
                //        Type = 3
                //    };

                //    string notiID = Guid.NewGuid().ToString();
                //    NotificationCreateJS objNoti = new NotificationCreateJS
                //    {
                //        ID = notiID,
                //        Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskDocumentConfirmTitle, headerLanguage),
                //        Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskDocumentConfirm, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{currentUser.FullName}").Replace("{2}", $"{nameStatus}").Replace("{3}", $"{taskDocumentModel.Name}").Replace("{4}", $"{task.Name}"),
                //        Type = (int)NotificationsConstants.Type.Task,
                //        RefID = task.ID,
                //        Time = DateTime.Now,
                //        From = CurrentUser.UserID,
                //        To = taskUserCheckModel.UserID,
                //        UniqueKey = FunctionConstants.Task,
                //        MetaData = JsonConvert.SerializeObject(metaDataCheck)
                //    };

                //    _iSignalRHelperService.SendSingleNotification(taskUserCheckModel.UserID, objNoti);
                //    notificationCreateJS1.Add(objNoti);
                //}

                //_iNotificationService.CreateBatch(notificationCreateJS1);


                //#endregion

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateDocumentSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("Dropdown")]
        [Authorize]
        public IActionResult DropDown()
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                List<TaskDocumentModel> tasks = _iTaskDocumentService.GetDropDown();
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = tasks;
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
