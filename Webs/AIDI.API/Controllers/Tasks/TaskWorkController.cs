using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.CloudCDNs;
using AIDI.Core.Extensions;
using AIDI.Core.Filters;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Fields;
using AIDI.Core.Services.Notifications;
using AIDI.Core.Services.Roles;
using AIDI.Core.Services.Staffs;
using AIDI.Core.Services.SystemConfigs;
using AIDI.Core.Services.TaskConfirms;
using AIDI.Core.Services.TaskDepartmentService;
using AIDI.Core.Services.TaskDocumentConfirms;
using AIDI.Core.Services.TaskFiles;
using AIDI.Core.Services.TaskHistoryService;
using AIDI.Core.Services.TaskJobs;
using AIDI.Core.Services.TaskLevers;
using AIDI.Core.Services.TaskResults;
using AIDI.Core.Services.TaskUserService;
using AIDI.Core.Services.TaskWork;
using AIDI.Core.Services.Users;
using AIDI.Core.SignalR;
using AIDI.Core.Utils;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.CloudCDNs;
using AIDI.JS.Notifications;
using AIDI.JS.Tasks;
using AIDI.Model.Config;
using AIDI.Model.Databases;
using AIDI.Model.Databases.Roles;
using AIDI.Model.Databases.SystemConfigs;
using AIDI.Model.Databases.TaskConfirms;
using AIDI.Model.Databases.TaskDocumentConfirms;
using AIDI.Model.Databases.TaskFiles;
using AIDI.Model.Databases.TaskHistories;
using AIDI.Model.Databases.TaskLevel;
using AIDI.Model.Databases.Tasks;
using AIDI.Model.Databases.TaskUsers;
using AIDI.Model.Databases.TaskWorks;
using AIDI.Model.Databases.Users;
using AIDI.Model.Systems.CloudCDNs;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static AIDI.Define.ConfigConstants;

namespace AIDI.API.Controllers.Tasks
{
    public class TaskWorkController : CMSController
    {
        private readonly ILogActionService _iLogActionService;
        private readonly IUserService _iUserService;
        private readonly ITaskService _iTaskService;
        private readonly ITaskUserService _iTaskUserService;
        private readonly ITaskChatService _iTaskChatService;
        private readonly ITaskHistoryService _iTaskHistoryService;
        private readonly ISettingService _iSettingService;
        private readonly IWebHostEnvironment _iWebHostEnvironment;
        private readonly ITaskFileService _iTaskFileService;
        private readonly IRoleService _iRoleService;
        private readonly ITaskDepartmentService _iTaskDepartmentService;
        private readonly ITaskWorkService _iTaskWorkService;
        private readonly ICore2Context _iCore2Context;
        private readonly ITaskResultService _iTaskResultService;
        private readonly IStaffService _iStaffService;
        private readonly ITaskLevelServices _iTaskLevelServices;
        private readonly ISystemConfigServices _iSystemConfigServices;
        private readonly ISignalRHelperService _iSignalRHelperService;
        private readonly ITaskConfirmServices _iTaskConfirmServices;
        private ICloudCDNUploadQueueService _iCloudCDNUploadQueueService;
        private readonly ITaskJobService _iTaskJobService;
        private readonly INotificationService _iNotificationService;
        private readonly ITaskDocumentConfirmServices _iTaskDocumentConfirmServices;

        public TaskWorkController(
            IHttpContextAccessor accessor,
            ILogActionService iLogActionService,
            IUserService iUserService,
            ITaskService iTaskService,
            ITaskUserService iTaskUserService,
            ITaskChatService iTaskChatService,
            ITaskHistoryService iTaskHistoryService,
            ISettingService iSettingService,
            IWebHostEnvironment iWebHostEnvironment,
            ITaskFileService iTaskFileService,
            ITaskHistoryService taskHistoryService,
            IRoleService roleService,
            ITaskDepartmentService taskDepartmentService,
            ITaskWorkService iTaskWorkService,
            ICore2Context iCore2Context,
            ITaskResultService iTaskResultService,
            IStaffService iStaffService,
            ITaskLevelServices iTaskLevelServices,
            ISystemConfigServices iSystemConfigServices,
            ISignalRHelperService iSignalRHelperService,
            ITaskConfirmServices taskConfirmServices,
            ICloudCDNUploadQueueService iCloudCDNUploadQueueService,
            ITaskJobService iTaskJobService,
            INotificationService iNotificationService,
            ITaskDocumentConfirmServices iTaskDocumentConfirmServices
            ) : base(accessor)
        {
            _iLogActionService = iLogActionService;
            _iUserService = iUserService;
            _iTaskService = iTaskService;
            _iTaskUserService = iTaskUserService;
            _iTaskChatService = iTaskChatService;
            _iTaskHistoryService = iTaskHistoryService;
            _iSettingService = iSettingService;
            _iWebHostEnvironment = iWebHostEnvironment;
            _iTaskFileService = iTaskFileService;
            _iRoleService = roleService;
            _iTaskDepartmentService = taskDepartmentService;
            _iTaskWorkService = iTaskWorkService;
            _iCore2Context = iCore2Context;
            _iTaskResultService = iTaskResultService;
            _iStaffService = iStaffService;
            _iTaskLevelServices = iTaskLevelServices;
            _iSystemConfigServices = iSystemConfigServices;
            _iSignalRHelperService = iSignalRHelperService;
            _iTaskConfirmServices = taskConfirmServices;
            _iCloudCDNUploadQueueService = iCloudCDNUploadQueueService;
            _iTaskJobService = iTaskJobService;
            _iNotificationService = iNotificationService;
            _iTaskDocumentConfirmServices = iTaskDocumentConfirmServices;
        }

        public class ObjgetInfoRole
        {
            public string UserID = null;
            public int Level = 0;
            public bool IsViceDirector = false;
        };

        [HttpPost("CreateTaskwork")]
        [Authorize(FunctionConstants.Task, ActionConstants.Add)]
        [ValidateModel]
        public async Task<IActionResult> Create([FromForm] CreateTaskWorkJS createTaskJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string taskWorkModelId = Guid.NewGuid().ToString();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                TaskModel task = _iTaskService.Get(createTaskJS.TaskID);

                #region Validate

                if (task == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }

                int distanceFromTimeToTimeTaskMinute = _iSettingService.GetDistanceFromTimeToTimeCalendarMinute();

                int distanceFromTimeCurrentTimeTaskMinute = _iSettingService.GetDistanceFromTimeCurrentTimeCalendarMinute();

                if ((createTaskJS.FromTime - DateTime.Now).TotalMinutes < distanceFromTimeCurrentTimeTaskMinute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.SmallCurrentTime, headerLanguage).Replace("{0}", distanceFromTimeCurrentTimeTaskMinute.ToString()), data: resultJs);
                }

                if ((createTaskJS.ToTime - createTaskJS.FromTime).TotalMinutes < distanceFromTimeToTimeTaskMinute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.SmallFromTime, headerLanguage).Replace("{0}", distanceFromTimeToTimeTaskMinute.ToString()), data: resultJs);
                }

                List<UserTaskJS> userList = new List<UserTaskJS>();

                if (!string.IsNullOrEmpty(createTaskJS.Users))
                {
                    try
                    {
                        userList = JsonConvert.DeserializeObject<List<UserTaskJS>>(createTaskJS.Users);
                    }
                    catch (Exception ex)
                    {
                        return BadRequest(new { status = 400, message = "Users không đúng định dạng", error = ex.Message });
                    }
                }

                bool isTaskWorkForDepartment = _iCore2Context.Query<int>(@"
                             SELECT 1  
		                    FROM UserConcurrentlies UC   
		                    JOIN Roles R ON R.ID = UC.RoleID  
			                    WHERE R.CanAssignTask = 1 
			                    AND UC.UserID = @UserID 
			                    AND DepartmentID IN 
				                    (
					                    SELECT DepartmentID FROM TaskUsers
					                    WHERE [Type] = 0 
						                    AND TaskID = @TaskID 
						                    AND UserID IS NULL
						                    AND [Status] = 1
				                    )
			                    
                ", new { TaskID = createTaskJS.TaskID, UserID = CurrentUser.UserID }).FirstOrDefault() > 0;

                if (userList == null || userList.Count <= 0)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.UserEmpty, headerLanguage), data: resultJs);
                }

                List<IFormFile> files = Request.Form.Files.ToList();

                //Tạm thời đóng để xử lý sau
                //string validateFiles = FileUtil.CheckValidateAllFile(files);

                //if (validateFiles != "Sucess")
                //{
                //    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(validateFiles, headerLanguage), data: resultJs);
                //}

                #endregion

                #region Create TaskWork

                string taskCode = "";

                IEnumerable<TaskWorkModel> taskWork = _iTaskWorkService.GetByTaskID(task.ID);

                if (taskWork != null)
                {
                    int count = taskWork.Count() + 1;
                    taskCode = task.TaskCode + "-" + count.ToString("D3");
                }


                TaskWorkModel taskWorkModel = new TaskWorkModel
                {
                    ID = taskWorkModelId,
                    Name = createTaskJS.Name,
                    FromTime = createTaskJS.FromTime,
                    ToTime = createTaskJS.ToTime,
                    Content = createTaskJS.Content,
                    Status = (int)TaskConstants.Statuses.InProgress,
                    CreatedDate = DateTime.Now,
                    CreatedBy = currentUser.ID,
                    TaskCode = taskCode,
                    TaskID = createTaskJS.TaskID,
                    IsCreateForMe = (userList.Count == 1 && userList[0].UserID == CurrentUser.UserID) ? true : false
                };

                //string _taskWorkId = _iTaskWorkService.Create(taskWorkModel);


                #endregion

                #region Upload task file

                List<TaskFileModel> taskFiles = new List<TaskFileModel>();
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

                            folder = PathConstant.Task.File.Replace("{0}", createTaskJS.TaskID);


                            //file = FileUtil.SaveFileImage(files[i], _iWebHostEnvironment.WebRootPath, folder);
                            uploadFileJS.File = files[i];
                            uploadFileJS.IsPrivate = true;
                            uploadFileJS.Folder = folder;
                            responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);

                            if (responseUploadFile.Status == 200)
                            {
                                taskFiles.Add(new TaskFileModel
                                {
                                    ID = Guid.NewGuid().ToString(),
                                    TaskID = createTaskJS.TaskID,
                                    TaskWorkID = taskWorkModelId,
                                    File = responseUploadFile.Data.Path,
                                    FileName = responseUploadFile.Data.Name,
                                    Size = FileUtil.GetSizeMB(files[i]),
                                    Extension = FileUtil.GetExtension(files[i]),
                                    CreatedBy = CurrentUser.UserID,
                                    Type = (int)FileUtil.GetFileType(FileUtil.GetExtension(files[i])),
                                    IsShare = false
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


                if (createTaskJS.FilesShare?.Count() > 0)
                {
                    for (int i = 0; i < createTaskJS.FilesShare.Count(); i++)
                    {
                        var item = createTaskJS.FilesShare[i];
                        taskFiles.Add(new TaskFileModel
                        {
                            ID = Guid.NewGuid().ToString(),
                            TaskID = createTaskJS.TaskID,
                            TaskWorkID = taskWorkModelId,
                            File = item.filePath,
                            FileName = item.name,
                            Size = item.size,
                            Extension = item.extension,
                            CreatedBy = CurrentUser.UserID,
                            Type = (int)CalendarFilesConstants.CalendarFilesType.Share,
                            IsShare = true
                        });
                    }
                }


                #endregion

                #region Create TaskUsers



                #endregion

                #region Create TaskLever

                Role roleInfo = _iStaffService.GetRoleInfoByUserID(CurrentUser.UserID);
                //TaskLevelModel currentLevel = _iTaskLevelServices.GetCurrentLevel(createTaskJS.TaskID, userList[0].DepartmentID);

                int? level = null;
                List<TaskLevelModel> taskLevels = new List<TaskLevelModel>();

                //Lấy thông tin người dùng có quyền giao việc trong phòng ban
                if (roleInfo.IsDirector)
                {
                    taskLevels.Add(new TaskLevelModel
                    {
                        ID = Guid.NewGuid().ToString(),
                        TaskID = createTaskJS.TaskID,
                        TaskWorkID = taskWorkModelId,
                        Level = null,
                        CreatedBy = CurrentUser.UserID,
                        CreatorLevel = 1,
                        DepartmentID = null
                    });
                }
                else if (roleInfo.CanAssignTask)
                {
                    List<ObjgetInfoRole> objgetInfoRole = _iCore2Context.Query<ObjgetInfoRole>(@"
                            select A.UserID, R.[Level], R.IsViceDirector 
                            from UserConcurrentlies A 
                            join Roles R on R.ID = A.RoleID
                            join Users u on u.ID = A.UserID
                            where A.DepartmentID = @DepartmentID and R.CanAssignTask = 1 and ISNULL(u.IsDeleted,0) = 0 and u.[Status] = 1", new
                    {
                        DepartmentID = userList[0].DepartmentID
                    }).ToList();

                    bool isPOAD = _iTaskDepartmentService.CheckIsPOAD(userList[0].DepartmentID);

                    if (objgetInfoRole.Count > 0)
                    {
                        for (int i = 0; i < objgetInfoRole.Count; i++)
                        {
                            taskLevels.Add(new TaskLevelModel
                            {
                                ID = Guid.NewGuid().ToString(),
                                TaskID = createTaskJS.TaskID,
                                TaskWorkID = taskWorkModelId,
                                Level = isPOAD ? 2 : objgetInfoRole[i].IsViceDirector ? 2 : 3,
                                CreatedBy = objgetInfoRole[i].UserID,
                                CreatorLevel = objgetInfoRole[i].Level,
                                DepartmentID = userList[0].DepartmentID
                            });
                        }
                    }
                }
                else
                {
                    // Trường hợp giao cho chính mình
                    level = null;

                    taskLevels.Add(new TaskLevelModel
                    {
                        ID = Guid.NewGuid().ToString(),
                        TaskID = createTaskJS.TaskID,
                        TaskWorkID = taskWorkModelId,
                        Level = level,
                        CreatedBy = currentUser.ID,
                        CreatorLevel = roleInfo.Level,
                    });
                }

                #endregion



                //                SELECT
                //    TW.ID, TW.[Name], TW.[Status], 
                //    '[' + STRING_AGG(
                //        '{"Avatar":"' + S.Avatar + '","FullName":"' + U.FullName + '"}',
                //        ','
                //    ) + ']' AS UserInfos,
                //    count(tf.ID) as CountTaskWorkFile
                //FROM TaskWorks TW
                //left JOIN TaskUsers TU ON TW.ID = TU.TaskWorkID
                //left JOIN Users U ON U.ID = TU.UserID
                //left JOIN Staffs S ON S.UserID = TU.UserID
                //left join TaskFiles TF on TF.TaskWorkID = tw.ID
                //where isnull(tw.IsDeleted,0) = 0 AND TW.TaskID = @TaskID
                //GROUP BY TW.ID, TW.[Name], TW.[Status]


                //Kiểm tra xem có TaskWorkID nào là null không, nếu không có thì sẽ tạo mới TaskWork cho User đó
                //if (userList.Count > 0)
                //{

                //    bool checkHasTaskWork = _iCore2Context.Query<int>("select 1 from TaskUsers where UserID = '' and isnull(IsDeleted, 0) = 0 and TaskWorkID is null and TaskID = @TaskID", new
                //    {
                //        TaskID = createTaskJS.TaskID
                //    }).FirstOrDefault() > 0;
                //}

                #region Create History

                TaskHistoryModel taskHistoryModel = new TaskHistoryModel();

                string RoleName = _iRoleService.GetRoleNameByUserID(CurrentUser.UserID);

                taskHistoryModel.TaskID = task.ID;
                taskHistoryModel.Status = null;
                taskHistoryModel.UserID = currentUser.ID;
                taskHistoryModel.FullName = currentUser.FullName;
                taskHistoryModel.StatusDetail = (int)TaskConstants.Statuses.InProgress;
                taskHistoryModel.TaskWorkName = createTaskJS.Name;
                taskHistoryModel.RoleID = _iRoleService.GetRoleIDByUserID(CurrentUser.UserID);
                taskHistoryModel.RoleName = RoleName;
                taskHistoryModel.Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.TaskHistories.ContentCreateTaskWork, headerLanguage);
                taskHistoryModel.TaskWorkID = taskWorkModel.ID;
                #endregion

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool execute = taskFiles.Count == 0 || _iTaskFileService.CreateBatch(taskFiles, iDBTransaction);

                        string executeTaskWord = _iTaskWorkService.Create(taskWorkModel, iDBTransaction);

                        bool _resultTaskUser = _iTaskUserService.CreateBatch(userList, task.ID, taskWorkModelId, iDBTransaction, isTaskWorkForDepartment);

                        string executeTaskHistory = _iTaskHistoryService.Create(taskHistoryModel, iDBTransaction);

                        bool excuteTaskLever = _iTaskLevelServices.CreateBatch(taskLevels, iDBTransaction);

                        if (_resultTaskUser && !string.IsNullOrEmpty(executeTaskHistory) && !string.IsNullOrEmpty(executeTaskWord) && excuteTaskLever && execute)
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
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateFailure, headerLanguage));
                    }
                }

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.Task, ActionConstants.Create), LogActionConstants.Content.Task.Create(currentUser.ID, task.ID), DateTime.Now, HttpContext, null);

                _iTaskJobService.ScheduleDeadlineWarning(taskWorkModelId, createTaskJS.FromTime, createTaskJS.ToTime, true);

                #region Push Notifications
                string roleName = _iRoleService.GetRoleNameByUserID(CurrentUser.UserID);

                List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                List<string> listUser = new List<string>();

                foreach (var item in userList)
                {
                    string notiID = Guid.NewGuid().ToString();
                    NotificationCreateJS objNoti = new NotificationCreateJS
                    {
                        ID = notiID,
                        Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignTitle, headerLanguage),
                        Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssign, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{createTaskJS.Name}").Replace("{2}", $"{task.Name}"),
                        Type = (int)NotificationsConstants.Type.Task,
                        RefID = taskWorkModelId,
                        Time = DateTime.Now,
                        From = CurrentUser.UserID,
                        To = item.UserID,
                        UniqueKey = FunctionConstants.Task
                    };

                    notificationCreateJS.Add(objNoti);

                    object objSendNoti = new NotificationCreateJS
                    {
                        ID = notiID,
                        Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignTitle, headerLanguage),
                        Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssign, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{createTaskJS.Name}").Replace("{2}", $"{task.Name}"),
                        Type = (int)NotificationsConstants.Type.Task,
                        RefID = taskWorkModelId,
                        Time = DateTime.Now,
                        From = CurrentUser.UserID,
                        To = null,
                        UniqueKey = FunctionConstants.Task
                    };

                    // Gửi thông báo
                    _iSignalRHelperService.SendSingleNotification(item.UserID, objSendNoti);
                }

                _iNotificationService.CreateBatch(notificationCreateJS);

                #endregion

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Duyệt công việc con
        /// </summary>
        [HttpPost("ConfirmTaskwork")]
        [Authorize(FunctionConstants.Task, ActionConstants.View)]
        public IActionResult ConfirmTask(ConfirmTaskWork confirmTask)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                //Làm trước trường hợp giao đích danh nhận việc
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                //TaskResult taskResult = _itaskResultService.Get(confirmTask.ID);

                TaskModel task = _iTaskService.Get(confirmTask.TaskID);

                TaskWorkModel taskWork = _iTaskWorkService.Get(confirmTask.TaskWorkID);

                List<TaskResult> taskResult = _iTaskResultService.GetByTaskId(confirmTask.TaskWorkID, true).ToList();

                //SystemConfigModel systemConfig = _iSystemConfigServices.Get();

                //if (taskResult == null)
                //{
                //    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                //}

                if (task == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }

                //if (task.Status != (int)TaskConstants.Statuses.PendingApproval)
                //{
                //    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                //}

                //if (systemConfig.IsPercentReturnTask && confirmTask.Status == (int)TaskResultConstants.Statuses.Return)
                //{
                //    float checkPercentTask = _iSystemConfigServices.GetPercentTask(confirmTask.TaskID);
                //    if (checkPercentTask < systemConfig.PercentReturnTask)
                //    {
                //        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CheckPercentTimeTask, headerLanguage), data: resultJs);
                //    }
                //}

                TaskLevelModel currentLevel = _iTaskLevelServices.GetCurrentLevel(confirmTask.TaskID);

                int? currentLevelConfirm = null;

                if (confirmTask.Status == (int)TaskResultConstants.Statuses.Return)
                {
                    currentLevelConfirm = null;
                }
                else if (taskWork.CurrentLevelConfirm != null && confirmTask.Status != (int)TaskResultConstants.Statuses.Return)
                {
                    currentLevelConfirm = taskWork.CurrentLevelConfirm - 1;
                }
                else
                {
                    currentLevelConfirm = currentLevel.Level - 1;
                }

                Obj_UserRoleDepartmentID objUserRole = _iCore2Context.Query<Obj_UserRoleDepartmentID>(
                                @"SELECT * from dbo.FN_GetUserRoleForTask(@UserID, @TaskID, @TaskWorkID)", new
                                {
                                    TaskID = taskWork.TaskID,
                                    UserID = currentUser.ID,
                                    TaskWorkID = taskWork.ID
                                }
                    ).FirstOrDefault();

                List<string> lstUserID = new List<string>();

                var sqlGetTaskUsersReturn = new StringBuilder(@"select TaskUserID from TaskResult where TaskWorkID = @TaskWorkID and ").AppendLine(@" ID IN (" +
                string.Join(",", confirmTask.TaskRejects.Select(t => $"'{t.ID}'")) + ");");

                if (confirmTask.TaskRejects.Count() > 0)
                {
                    //lstTaskWorkID = _iCore2Context.Query<string>(sqlGetTaskWorkReturn.ToString(), new { TaskID = confirmTask.TaskID });

                    lstUserID = _iCore2Context.Query<string>(sqlGetTaskUsersReturn.ToString(), new { TaskWorkID = confirmTask.TaskWorkID }).ToList();

                    string idParentTaskUser = _iCore2Context.Query<string>(@"
                    select * from TaskUsers
                        where DepartmentID = @DepartmentID
                        and [Type] = 0 
                        and TaskID = @TaskID
                        and ISNULL(IsDeleted,0) = 0",
                        new
                        {
                            DepartmentID = objUserRole.DepartmentID,
                            TaskID = confirmTask.TaskID
                        }).FirstOrDefault();

                    if (!string.IsNullOrEmpty(idParentTaskUser))
                    {
                        lstUserID.Add(idParentTaskUser);
                    }
                }

                bool isPOAD = _iTaskDepartmentService.CheckIsPOAD(objUserRole.DepartmentID);

                bool isUpdateTaskResultExist = false;

                int countResultNeedConfirm = _iCore2Context.Query<int>(@"select count(1) from TaskResult where status = 0 and TaskID = @TaskID and TaskWorkID = @TaskWorkID ",
                    new
                    {
                        TaskID = confirmTask.TaskID,
                        TaskWorkID = confirmTask.TaskWorkID
                    }).FirstOrDefault();

                if (confirmTask.TaskRejects.Count() == countResultNeedConfirm)
                {
                    isUpdateTaskResultExist = false;
                }
                else { isUpdateTaskResultExist = true; }

                bool isReTurn = confirmTask.TaskRejects.Count() > 0;

                bool isHadUserCheck = _iCore2Context.Query<int>(@"
                    select count(ID) from TaskUserChecks where TaskID = @TaskID and isnull(IsDeleted, 0) = 0", new
                {
                    TaskID = confirmTask.TaskID
                }).FirstOrDefault() > 0;

                TaskUserModel taskUser = new TaskUserModel();
                bool checkAllUsersSeekApproval = true;

                if (objUserRole.UserRole == 1)
                {
                    taskUser = _iTaskUserService.GetTaskUserFromDepartment(confirmTask.TaskID, objUserRole.DepartmentID);
                    checkAllUsersSeekApproval = _iCore2Context.Query<int>(@"
                    select count(1) from TaskUsers where Status != 2 and TaskID = @TaskID and ID != @ID "
                ,
                    new { TaskID = confirmTask.TaskID, ID = taskUser.ID }).FirstOrDefault() > 0;

                }
                else if (objUserRole.UserRole == 2 && isPOAD)
                {
                    taskUser = _iTaskUserService.GetTaskUserFromDepartment(confirmTask.TaskID, objUserRole.DepartmentID);
                    checkAllUsersSeekApproval = _iCore2Context.Query<int>(@"
                    select count(1) from TaskUsers where Status != 2 and TaskID = @TaskID and ID != @ID "
                ,
                    new { TaskID = confirmTask.TaskID, ID = taskUser.ID }).FirstOrDefault() > 0;
                }
                else if (objUserRole.UserRole == 3)
                {
                    taskUser = _iTaskUserService.GetByTaskId_UserID(confirmTask.TaskID, CurrentUser.UserID, confirmTask.TaskWorkID);
                    checkAllUsersSeekApproval = _iCore2Context.Query<int>(@"
                    select count(1) from TaskUsers where Status != 2 and TaskID = @TaskID and ID != @ID "
                ,
                    new { TaskID = confirmTask.TaskID, ID = taskUser.ID }).FirstOrDefault() > 0;
                }

                bool isHasTaskworkNotCompleted = _iCore2Context.Query<int>(@"
                    select count(id) from TaskWorks where taskid = @TaskID and Status != 4 and ID != @ID", new
                {
                    TaskID = confirmTask.TaskID,
                    ID = confirmTask.TaskWorkID
                }).FirstOrDefault() == 0;



                #region Create TaskConfirm
                List<TaskConfirmModel> taskConfirmModel = new List<TaskConfirmModel>();

                for (int i = 0; i < taskResult.Count(); i++)
                {
                    if (taskResult.ToList()[i].Status == (int)TaskResultConstants.Statuses.Pending)
                    {
                        // Kiểm tra xem TaskResult có phải là TaskRejects không
                        var taskReject = confirmTask.TaskRejects.FirstOrDefault(reject => reject.ID == taskResult.ToList()[i].ID);
                        bool isRejected = taskReject != null;

                        // Nếu bị reject, lấy ConfirmContent từ reason của TaskReject
                        taskConfirmModel.Add(new TaskConfirmModel
                        {
                            ID = Guid.NewGuid().ToString(),
                            TaskID = confirmTask.TaskID,
                            TaskWorkID = confirmTask.TaskWorkID,
                            TaskResultID = taskResult.ToList()[i].ID, // Lấy ID từ taskResult
                            ConfirmContent = isRejected ? taskReject.Reason : confirmTask.ConfirmContent, // Nếu bị reject, dùng reason làm ConfirmContent
                            ConfirmDate = DateTime.Now,
                            ConfirmBy = currentUser.ID,
                            Status = isRejected ? (int)TaskResultConstants.Statuses.Return : confirmTask.Status // Nếu bị reject thì Status = Return, còn lại = confirmTask.Status
                        });
                    }
                }


                #endregion

                #region Create History

                TaskHistoryModel taskHistoryModel = new TaskHistoryModel();

                taskHistoryModel.TaskID = task.ID;
                taskHistoryModel.Status = (confirmTask.Status == (int)TaskResultConstants.Statuses.Return) ? (int)TaskConstants.Statuses.InProgress : (int)TaskConstants.Statuses.Completed;
                taskHistoryModel.UserID = currentUser.ID;
                taskHistoryModel.FullName = currentUser.FullName;
                taskHistoryModel.StatusDetail = isReTurn ? (int)TaskConstants.Statuses.InProgress : (objUserRole.UserRole == 1 || (objUserRole.UserRole == 2 && isPOAD)) ? (int)TaskConstants.Statuses.Completed : null;
                taskHistoryModel.TaskName = taskWork.Name;
                taskHistoryModel.RoleID = _iRoleService.GetRoleIDByUserID(CurrentUser.UserID);
                taskHistoryModel.RoleName = _iRoleService.GetRoleNameByUserID(CurrentUser.UserID);
                taskHistoryModel.TaskWorkID = taskWork.ID;
                taskHistoryModel.Content = LanguageService.TranslateFile(
                    (confirmTask.Status == (int)TaskResultConstants.Statuses.Return) ?
                    LanguageConstants.KeyFiles.TaskHistories.ContentConfirmTaskWorkReturn :
                    (confirmTask.Status == (int)TaskResultConstants.Statuses.Completed) ?
                    LanguageConstants.KeyFiles.TaskHistories.ContentConfirmTaskWorkOK :
                    LanguageConstants.KeyFiles.TaskHistories.ContentConfirmTaskWorkNotOK,
                    headerLanguage);

                TaskHistoryModel taskHistoryModel_Task = new TaskHistoryModel();
                if (!(checkAllUsersSeekApproval || !isHasTaskworkNotCompleted))
                {
                    taskHistoryModel_Task.TaskID = task.ID;
                    taskHistoryModel_Task.Status = null;
                    taskHistoryModel_Task.UserID = currentUser.ID;
                    taskHistoryModel_Task.FullName = currentUser.FullName;
                    taskHistoryModel_Task.StatusDetail = (int)TaskConstants.Statuses.PendingApproval;
                    taskHistoryModel_Task.TaskName = null;
                    taskHistoryModel.RoleID = _iRoleService.GetRoleIDByUserID(CurrentUser.UserID);
                    taskHistoryModel.RoleName = _iRoleService.GetRoleNameByUserID(CurrentUser.UserID);
                    taskHistoryModel_Task.Content = null;
                }

                #endregion

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        confirmTask.ConfirmBy = currentUser.ID;

                        bool executeReturnTaskResult = confirmTask?.Status != (int)TaskResultConstants.Statuses.Return || _iTaskResultService.ReturnTaskWorkResult(confirmTask, iDBTransaction);

                        //bool executeTaskResult = objUserRole.UserRole == 1 ? (!isUpdateTaskResultExist || _iTaskResultService.UpdateTaskWorkResult(confirmTask, iDBTransaction)) : true;

                        bool executeTaskWork = (objUserRole.UserRole == 1 || (objUserRole.UserRole == 2 && isPOAD)) ? (
                            _iTaskWorkService.UpdateStatusSingle(confirmTask.TaskWorkID,
                            confirmTask.Status == (int)TaskResultConstants.Statuses.Return ?
                            (int)TaskConstants.Statuses.InProgress : (int)TaskConstants.Statuses.Completed, currentLevelConfirm, iDBTransaction)) : true;

                        bool excuteReturnTaskWork = !isReTurn || _iTaskWorkService.UpdateStatusSingle(confirmTask.TaskWorkID, (int)TaskResultConstants.Statuses.Return, currentLevelConfirm, iDBTransaction);

                        bool excuteUpdateCurrentLevelConfirm = _iTaskWorkService.UpdateCurrentconfirm(confirmTask.TaskWorkID, currentLevelConfirm, iDBTransaction);

                        bool excuteTaskUser = !(confirmTask.Status == (int)TaskResultConstants.Statuses.Return) || _iTaskUserService.UpdateAfterReturn(task.ID, lstUserID, iDBTransaction);

                        bool executeTaskConfirm = _iTaskConfirmServices.CreateBatch(taskConfirmModel, iDBTransaction);

                        string executeTaskHistory = _iTaskHistoryService.Create(taskHistoryModel, iDBTransaction);

                        bool excuteUpdateTaskUserFromDepartment = !((objUserRole.UserRole == 1 || (objUserRole.UserRole == 2 && isPOAD)) && confirmTask.Status != (int)TaskResultConstants.Statuses.Return) || _iTaskUserService.UpdateTaskUserFromDepartment(objUserRole.DepartmentID, confirmTask.TaskID, iDBTransaction);

                        //bool executeUpdateTaskStatus = (checkAllUsersSeekApproval || !isHadUserCheck || !isHasTaskworkNotCompleted) || _iTaskService.UpdateTaskStatus(confirmTask.TaskID, (int)TaskConstants.Statuses.PendingApproval, iDBTransaction);
                        // Bỏ kiểm tra isHadUserCheck cho rule GD giao cho phòng ban k có HC và GD giao trực tiếp cho phòng HC


                        bool executeUpdateTaskStatus = true;

                        if (confirmTask.Status != (int)TaskResultConstants.Statuses.Return)
                        {
                            executeUpdateTaskStatus = (checkAllUsersSeekApproval || !isHasTaskworkNotCompleted) || _iTaskService.UpdateTaskStatus(confirmTask.TaskID, (int)TaskConstants.Statuses.PendingApproval, iDBTransaction);
                        }


                        //string executeTaskHistory_Task = !(checkAllUsersSeekApproval || !isHadUserCheck || !isHasTaskworkNotCompleted) ? _iTaskHistoryService.Create(taskHistoryModel_Task, iDBTransaction) : "OK";

                        string executeTaskHistory_Task = !(checkAllUsersSeekApproval || !isHasTaskworkNotCompleted) ? _iTaskHistoryService.Create(taskHistoryModel_Task, iDBTransaction) : "OK";

                        if (!string.IsNullOrEmpty(executeTaskHistory) && !string.IsNullOrEmpty(executeTaskHistory_Task) && excuteTaskUser && executeTaskWork && executeTaskConfirm && excuteUpdateCurrentLevelConfirm && excuteReturnTaskWork && excuteUpdateTaskUserFromDepartment)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.ConfirmTaskFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.ConfirmTaskFailure, headerLanguage), data: resultJs);
                    }
                }

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.Task, ActionConstants.Confirm), LogActionConstants.Content.Task.Delete(currentUser.ID, task.ID), DateTime.Now, HttpContext, task.ID);

                // Duyệt

                // trả lại

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.ConfirmTaskSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("GetListTaskConfirm")]
        public IActionResult GetListTaskConfirm(string taskResultID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                IEnumerable<TaskConfirmModel> taskConfirms = _iTaskConfirmServices.GetListByTaskResultID(taskResultID);

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = taskConfirms;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("GetListTaskDocumentConfirm")]
        public IActionResult GetListTaskDocumentConfirm(string taskDocumentID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                IEnumerable<TaskDocumentConfirmModel> taskDocumentConfirm = _iTaskDocumentConfirmServices.GetListByTaskDocumentID(taskDocumentID);

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = taskDocumentConfirm;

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
