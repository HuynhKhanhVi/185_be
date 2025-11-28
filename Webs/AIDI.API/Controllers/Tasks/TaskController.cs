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
using AIDI.Core.Services.Settings;
using AIDI.Core.Services.Staffs;
using AIDI.Core.Services.SystemConfigs;
using AIDI.Core.Services.TaskConfirms;
using AIDI.Core.Services.TaskDepartmentService;
using AIDI.Core.Services.TaskExtend;
using AIDI.Core.Services.TaskFiles;
using AIDI.Core.Services.TaskHistoryService;
using AIDI.Core.Services.TaskJobs;
using AIDI.Core.Services.TaskLevers;
using AIDI.Core.Services.TaskResults;
using AIDI.Core.Services.TaskUserChecks;
using AIDI.Core.Services.TaskUserService;
using AIDI.Core.Services.TaskWork;
using AIDI.Core.Services.Users;
using AIDI.Core.SignalR;
using AIDI.Core.Utils;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Calendars;
using AIDI.JS.CloudCDNs;
using AIDI.JS.Notifications;
using AIDI.JS.Tasks;
using AIDI.Model.Config;
using AIDI.Model.Databases;
using AIDI.Model.Databases.Departments;
using AIDI.Model.Databases.Roles;
using AIDI.Model.Databases.Settings;
using AIDI.Model.Databases.SystemConfigs;
using AIDI.Model.Databases.TaskChats;
using AIDI.Model.Databases.TaskConfirms;
using AIDI.Model.Databases.TaskExtend;
using AIDI.Model.Databases.TaskFiles;
using AIDI.Model.Databases.TaskHistories;
using AIDI.Model.Databases.TaskLevel;
using AIDI.Model.Databases.Tasks;
using AIDI.Model.Databases.TaskUserChecks;
using AIDI.Model.Databases.TaskUsers;
using AIDI.Model.Databases.TaskWorks;
using AIDI.Model.Databases.Users;
using AIDI.Model.Systems.CloudCDNs;
using AIDI.ViewModel.Staffs;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySqlX.XDevAPI.Common;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.API.Controllers.Tasks
{
    public class TaskController : CMSController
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
        private readonly ICore2Context _iCore2Context;
        private readonly ITaskWorkService _iTaskWorkService;
        private readonly ITaskExtendService _iTaskExtendService;
        private readonly ITaskResultService _itaskResultService;
        private readonly ISystemConfigServices _iSystemConfigServices;
        private readonly ISignalRHelperService _iSignalRHelperService;
        private readonly IStaffService _iStaffService;
        private readonly ITaskJobService _iTaskJobService;
        private readonly INotificationService _iNotificationService;
        private readonly ITaskLevelServices _iTaskLevelServices;
        private ICloudCDNUploadQueueService _iCloudCDNUploadQueueService;
        private readonly ITaskUserCheckServices _iTaskUserCheckServices;
        private readonly ITaskConfirmServices _iTaskConfirmServices;
        private readonly ISettingNotificationService _iSettingNotificationService;

        public TaskController(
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
            IRoleService roleService,
            ITaskDepartmentService taskDepartmentService,
            ICore2Context core2Context,
            ITaskWorkService iTaskWorkService,
            ITaskExtendService iTaskExtendService,
            ITaskResultService iTaskResultService,
            ISystemConfigServices iSystemConfigServices,
            ISignalRHelperService iSignalRHelperService,
            IStaffService iStaffService,
            ITaskJobService iTaskJobService,
            INotificationService iNotificationService,
            ICloudCDNUploadQueueService iCloudCDNUploadQueueService,
            ITaskLevelServices iTaskLeverServices,
            ITaskUserCheckServices iTaskUserCheckServices,
            ITaskConfirmServices taskConfirmServices,
            ISettingNotificationService iSettingNotificationService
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
            _iCore2Context = core2Context;
            _iTaskWorkService = iTaskWorkService;
            _iTaskExtendService = iTaskExtendService;
            _itaskResultService = iTaskResultService;
            _iSystemConfigServices = iSystemConfigServices;
            _iSignalRHelperService = iSignalRHelperService;
            _iStaffService = iStaffService;
            _iTaskJobService = iTaskJobService;
            _iNotificationService = iNotificationService;
            _iCloudCDNUploadQueueService = iCloudCDNUploadQueueService;
            _iTaskLevelServices = iTaskLeverServices;
            _iTaskUserCheckServices = iTaskUserCheckServices;
            _iTaskConfirmServices = taskConfirmServices;
            _iSettingNotificationService = iSettingNotificationService;
        }


        /// <summary>
        /// Lấy danh sách công việc
        /// </summary>
        [HttpPost("GetList")]
        [ValidateModel]
        [Authorize(FunctionConstants.Task, ActionConstants.View)]
        public IActionResult GetList([FromBody] TaskLoad taskLoad)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                taskLoad.Page = taskLoad.Page - 1;
                taskLoad.PageSize = taskLoad.PageSize < 1 ? PageSizeConstants.TASK : taskLoad.PageSize;

                Dictionary<string, string> errors = new Dictionary<string, string>();

                TaskServiceResult tasks = _iTaskService.GetList(taskLoad, CurrentUser.UserID);

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    tasks = tasks.Tasks,
                    count = tasks.CountByStatus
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
        /// Lấy chi tiết công việc
        /// </summary>
        [HttpGet("Detail")]
        [Authorize(FunctionConstants.Task, ActionConstants.View)]
        public IActionResult Detail(string id, bool isTaskWork = false)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                TaskModel task = new TaskModel();

                TaskWorkModel taskWorkModel = new TaskWorkModel();

                if (isTaskWork)
                {
                    taskWorkModel = _iTaskWorkService.Get(id, CurrentUser.UserID);
                }
                else
                {
                    task = _iTaskService.Get(id, CurrentUser.UserID);
                }

                var data = isTaskWork ? (object)taskWorkModel : task;

                IEnumerable<TaskUserModel> taskUserModels = Enumerable.Empty<TaskUserModel>();
                //IEnumerable<TaskChatModel> taskChatModels = Enumerable.Empty<TaskChatModel>();
                IEnumerable<TaskHistoryModel> taskHistoryModels = Enumerable.Empty<TaskHistoryModel>();
                IEnumerable<TaskFileModel> taskFileModels = Enumerable.Empty<TaskFileModel>();
                IEnumerable<TaskWorkModel> taskWorkModels = Enumerable.Empty<TaskWorkModel>();
                IEnumerable<TaskResult> taskResults = Enumerable.Empty<TaskResult>();
                TaskConfirmModel taskConfirmModel = null;

                StaffViewModel createdBy = null;

                if (task != null)
                {
                    taskUserModels = _iTaskUserService.GetByTaskId(id, isTaskWork);

                    //taskChatModels = !isTaskWork ? _iTaskChatService.GetByTaskId(id) : [];

                    taskHistoryModels = _iTaskHistoryService.GetByTaskId(id, isTaskWork);

                    taskFileModels = _iTaskFileService.GetByTaskId(id, isTaskWork);

                    taskWorkModels = !isTaskWork ? _iTaskWorkService.GetByTaskID(id) : [];

                    taskResults = _itaskResultService.GetByTaskId(id, isTaskWork);

                    taskConfirmModel = isTaskWork ? null : _iTaskConfirmServices.GetByCreator(id, task.CreatedBy);
                }

                resultJs.data = new
                {
                    createdBy = createdBy,
                    task = data,
                    taskUserModels = taskUserModels,
                    //taskChatModels = taskChatModels,
                    taskHistoryModels = taskHistoryModels,
                    taskFileModels = taskFileModels,
                    taskWorkModels = taskWorkModels,
                    taskResults = taskResults,
                    taskConfirmModel = taskConfirmModel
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

        /// <summary>
        /// Lấy danh sách chat
        /// </summary>
        [HttpGet("ListTaskChat")]
        [Authorize(FunctionConstants.Task, ActionConstants.View)]
        public IActionResult ListTaskChat(string taskID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                IEnumerable<TaskChatModel> taskChatModels = _iTaskChatService.GetByTaskId(taskID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = taskChatModels;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Lấy lịch sử
        /// </summary>
        [HttpGet("ListTaskHistories")]
        [Authorize(FunctionConstants.Task, ActionConstants.View)]
        public IActionResult ListTaskHistories(string taskID, bool isTaskWork = false)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                IEnumerable<TaskHistoryModel> taskHistoryModels = _iTaskHistoryService.GetByTaskId(taskID, isTaskWork);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = taskHistoryModels;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Tạo công việc
        /// </summary>
        [HttpPost("Create")]
        [Authorize(FunctionConstants.Task, ActionConstants.Add)]
        [ValidateModel]
        public async Task<IActionResult> Create([FromForm] CreateTaskJS createTaskJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string taskId = Guid.NewGuid().ToString();

                #region Validate

                SettingsNotification settingTaskMinStartTimeFromNow = _iSettingNotificationService.GetSettingByKey(SettingsNotificationConstants.Keys.TaskMinStartTimeFromNow);
                SettingsNotification settingTaskMinEventDurationMinutes = _iSettingNotificationService.GetSettingByKey(SettingsNotificationConstants.Keys.TaskMinEventDurationMinutes);

                //int distanceFromTimeToTimeTaskMinute = _iSettingService.GetDistanceFromTimeToTimeCalendarMinute();

                //int distanceFromTimeCurrentTimeTaskMinute = _iSettingService.GetDistanceFromTimeCurrentTimeCalendarMinute();

                if (settingTaskMinStartTimeFromNow != null)
                {
                    int settingMinStartTime = int.Parse(settingTaskMinStartTimeFromNow.Value);

                    // setting
                    if ((createTaskJS.FromTime - DateTime.Now).TotalMinutes < settingMinStartTime)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.FromTimeSmallCurrentTime, headerLanguage).Replace("{0}", settingMinStartTime.ToString()), data: resultJs);
                    }
                }

                //if ((createTaskJS.FromTime - DateTime.Now).TotalMinutes < distanceFromTimeCurrentTimeTaskMinute)
                //{
                //    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.SmallCurrentTime, headerLanguage).Replace("{0}", distanceFromTimeCurrentTimeTaskMinute.ToString()), data: resultJs);
                //}

                if (settingTaskMinEventDurationMinutes != null)
                {
                    int settingMinEventDurationMinutes = int.Parse(settingTaskMinEventDurationMinutes.Value);
                    // setting
                    if ((createTaskJS.ToTime - createTaskJS.FromTime).TotalMinutes < settingMinEventDurationMinutes)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.ToTimeSmallFromTime, headerLanguage).Replace("{0}", settingMinEventDurationMinutes.ToString()), data: resultJs);
                    }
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

                if (userList == null || userList.Count <= 0)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.UserEmpty, headerLanguage), data: resultJs);
                }

                //List<UserCheckTaskJS> userCheckList = new List<UserCheckTaskJS>();
                //if (!string.IsNullOrEmpty(createTaskJS.UserChecks))
                //{
                //    try
                //    {
                //        userCheckList = JsonConvert.DeserializeObject<List<UserCheckTaskJS>>(createTaskJS.UserChecks);
                //    }
                //    catch (Exception ex)
                //    {
                //        return BadRequest(new { status = 400, message = "Users không đúng định dạng", error = ex.Message });
                //    }
                //}

                //if (userCheckList == null || userCheckList.Count <= 0)
                //{
                //    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.UserEmpty, headerLanguage), data: resultJs);
                //}



                //Tạm thời đóng để xử lý sau
                //string validateFiles = FileUtil.CheckValidateAllFile(files);

                //if (validateFiles != "Sucess")
                //{
                //    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(validateFiles, headerLanguage), data: resultJs);
                //}

                #endregion

                #region Create Task

                string datePart = DateTime.Now.ToString("yyyyMMddHHmm"); // Lấy ngày hiện tại theo định dạng YYYYMMDD
                string randomPart = new Random().Next(1000, 9999).ToString();
                string taskCode = "CV" + DateTime.Now.ToString("yyyyMMddHHmmss") + DateTime.Now.Ticks.ToString().Substring(10); // 4-5 số cuối


                TaskModel taskModel = new TaskModel
                {
                    ID = taskId,
                    Name = createTaskJS.Name,
                    FromTime = createTaskJS.FromTime,
                    ToTime = createTaskJS.ToTime,
                    Content = createTaskJS.Content,
                    Status = createTaskJS.IsOnlyCreate ? (int)TaskConstants.Statuses.Creating : (int)TaskConstants.Statuses.NotReceived,
                    CreatedDate = DateTime.Now,
                    CreatedBy = currentUser.ID,
                    TaskCode = taskCode

                };


                #endregion

                #region Upload task file
                List<IFormFile> files = Request.Form.Files.ToList();

                List<TaskFileModel> taskFiles = new List<TaskFileModel>();
                if (files.Count() > 0)
                {

                    try
                    {
                        string extensionFile = "";

                        //for (int i = 0; i < files.Count(); i++)
                        //{
                        //    extensionFile = Path.GetExtension(files[i].FileName);

                        //    if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionFile) != null)
                        //    {
                        //        if (!FileUtil.CheckSizeImage(files[i]))
                        //        {
                        //            string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                        //            return ResponseServerExtension.Failure(this, message: message);
                        //        }
                        //    }
                        //    else if (Constants.EXTENSION_FILE_SOUNDS.FirstOrDefault(p => p == extensionFile) != null)
                        //    {
                        //        if (!FileUtil.CheckSizeSound(files[i]))
                        //        {
                        //            string message = CheckDataMessageConstants.Global.FILE_SOUND_SIZE_MB_INVALID();

                        //            return ResponseServerExtension.Failure(this, message: message);
                        //        }
                        //    }
                        //    else if (Constants.EXTENSION_FILE_VIDEOS.FirstOrDefault(p => p == extensionFile) != null)
                        //    {
                        //        if (!FileUtil.CheckSizeVideo(files[i]))
                        //        {
                        //            string message = CheckDataMessageConstants.Global.FILE_VIDEO_SIZE_MB_INVALID();

                        //            return ResponseServerExtension.Failure(this, message: message);
                        //        }
                        //    }
                        //    else if (Constants.EXTENSION_FILE_DOCUMENTS.FirstOrDefault(p => p == extensionFile) != null)
                        //    {
                        //        if (!FileUtil.CheckSizeDocument(files[i]))
                        //        {
                        //            string message = CheckDataMessageConstants.Global.FILE_DOCUMENT_SIZE_MB_INVALID();

                        //            return ResponseServerExtension.Failure(this, message: message);
                        //        }
                        //    }
                        //    else
                        //    {
                        //        string message = CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_INVALID();

                        //        return ResponseServerExtension.Failure(this, message: message);
                        //    }
                        //}

                        DateTime dateTimeNow = DateTime.Now;

                        int year = dateTimeNow.Year;
                        int month = dateTimeNow.Month;
                        int day = dateTimeNow.Day;
                        string folder = "";

                        ResponseUploadFileModel responseUploadFile = null;
                        UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();

                        for (int i = 0; i < files.Count(); i++)
                        {

                            folder = PathConstant.Task.File.Replace("{0}", taskId);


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
                                    TaskID = taskId,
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
                            TaskID = taskId,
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

                #region Create TaskLever
                Role roleInfo = _iStaffService.GetRoleInfoByUserID(CurrentUser.UserID);
                List<TaskLevelModel> taskLevels = new List<TaskLevelModel>();

                taskLevels.Add(new TaskLevelModel
                {
                    ID = Guid.NewGuid().ToString(),
                    TaskID = taskId,
                    TaskWorkID = null, // Chưa có TaskWorkID
                    Level = 1,
                    CreatorLevel = roleInfo.Level,
                    CreatedBy = currentUser.ID,
                    DepartmentID = null
                });


                // List<UserTaskJS> usersWithNullID = userList.Where(u => u.UserID == null).ToList();

                // if (usersWithNullID.Count > 0)
                // {
                //     for (int i = 0; i < usersWithNullID.Count; i++)
                //     {
                //         ObjgetInfoRole objgetInfoRole = _iCore2Context.Query<ObjgetInfoRole>(@"select A.UserID, R.[Level] from UserConcurrentlies A join Roles R on R.ID = A.RoleID 
                //             where A.DepartmentID = @DepartmentID and R.IsViceDirector = 1", new
                //         {
                //             DepartmentID = usersWithNullID[i].DepartmentID
                //         }).FirstOrDefault();

                //         taskLevels.Add(new TaskLevelModel
                //         {
                //             ID = Guid.NewGuid().ToString(),
                //             TaskID = taskId,
                //             TaskWorkID = null, // Chưa có TaskWorkID
                //             Level = 2,
                //             CreatedBy = objgetInfoRole.UserID,
                //             CreatorLevel = objgetInfoRole.Level,
                //         });
                //     }
                // }

                #endregion

                #region Create TaskUserCheck
                List<UserCheckTaskJS> userCheckList = new List<UserCheckTaskJS>();
                UserCheckTaskJS userCheckTaskJS = new UserCheckTaskJS();

                if (createTaskJS.IsUserCheck)
                {
                    userCheckTaskJS = _iCore2Context.Query<UserCheckTaskJS>(@"
                                select u.ID as UserID, d.ID as DepartmentID from UserConcurrentlies uc 
                                left join Users u on u.ID = uc.UserID
                                left join Departments d on d.id = uc.DepartmentID
                                left join Roles r on r.ID = uc.RoleID
                                where isnull(u.IsDeleted, 0) = 0  and d.IsPOAD = 1 and r.CanAssignTask = 1"
                                        ).FirstOrDefault();
                    userCheckTaskJS.IsForDepartment = true;
                    userCheckList.Add(userCheckTaskJS);
                }
                else if (userList.Count > 0)
                {
                    List<string> departmentID = userList
                                            .Select(x => x.DepartmentID)
                                            .ToList();

                    DepartmentModel departmentModel = _iTaskDepartmentService.GetDepartment_IsPOAD(departmentID);

                    if (departmentModel != null && departmentID.Count > 1)
                    {
                        string userIDCheck = userList.Where(u => u.DepartmentID == departmentModel?.ID)?.FirstOrDefault()?.UserID;

                        if (userIDCheck == null)
                        {
                            userCheckTaskJS = _iCore2Context.Query<UserCheckTaskJS>(@"
                                select UC.DepartmentID, UC.UserID from UserConcurrentlies UC
                                join Roles R on R.id = UC.RoleID
                                join Users U on U.ID = UC.UserID
                                where UC.DepartmentID = @DepartmentID
	                                and R.CanAssignTask = 1 
	                                and Isnull(U.IsDeleted,0) = 0",
                                        new
                                        {
                                            DepartmentID = departmentModel.ID
                                        }).FirstOrDefault();
                            userCheckTaskJS.IsForDepartment = true;

                            userList = userList.Where(u => u.DepartmentID != departmentModel.ID).ToList();
                        }
                        else
                        {
                            userCheckTaskJS.DepartmentID = departmentModel.ID;
                            userCheckTaskJS.UserID = userIDCheck;
                            userCheckTaskJS.IsForDepartment = false;

                            userList = userList.Where(u => u.DepartmentID != departmentModel.ID && u.UserID != userIDCheck).ToList();
                        }
                        userCheckList.Add(userCheckTaskJS);
                    }
                }
                #endregion

                #region Create History

                TaskHistoryModel taskHistoryModel = new TaskHistoryModel();

                string RoleName = _iRoleService.GetRoleNameByUserID(currentUser.ID);

                taskHistoryModel.TaskID = taskId;
                taskHistoryModel.Status = (int)TaskHistoryContants.StatusTaskHistory.Task;
                taskHistoryModel.UserID = currentUser.ID;
                taskHistoryModel.FullName = currentUser.FullName;
                taskHistoryModel.StatusDetail = createTaskJS.IsOnlyCreate ? (int)TaskConstants.Statuses.Creating : (int)TaskConstants.Statuses.NotReceived;
                taskHistoryModel.TaskName = createTaskJS.Name;
                taskHistoryModel.RoleID = _iRoleService.GetRoleIDByUserID(currentUser.ID);
                taskHistoryModel.RoleName = RoleName;
                taskHistoryModel.Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.TaskHistories.ContentCreate, headerLanguage);
                taskHistoryModel.Type = (int)TaskHistoryContants.TypeTaskHistory.TaskCRUD;
                #endregion

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        string _taskId = _iTaskService.Create(taskModel, iDBTransaction);

                        bool execute = taskFiles.Count == 0 || _iTaskFileService.CreateBatch(taskFiles, iDBTransaction);

                        bool _resultTaskUser = _iTaskUserService.CreateBatch(userList, taskId, null, iDBTransaction);

                        bool excuteTaskUserCheck = userCheckList.Count == 0 || _iTaskUserCheckServices.CreateBatch(userCheckList, taskId, iDBTransaction);

                        string executeTaskHistory = _iTaskHistoryService.Create(taskHistoryModel, iDBTransaction);

                        bool excuteTaskLever = _iTaskLevelServices.CreateBatch(taskLevels, iDBTransaction);

                        if (createTaskJS.IsForDegital)
                        {
                            //bool updateTaskDocument = _iTaskService.UpdateTaskDocument(taskId, createTaskJS.TaskDocumentID, iDBTransaction);
                        }

                        if (_resultTaskUser && !string.IsNullOrEmpty(executeTaskHistory) && !string.IsNullOrEmpty(_taskId) && excuteTaskLever && excuteTaskUserCheck && execute)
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

                _iTaskJobService.ScheduleDeadlineWarning(taskId, taskModel.FromTime, taskModel.ToTime, false);

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.Task, ActionConstants.Create), LogActionConstants.Content.Task.Create(currentUser.ID, taskId), DateTime.Now, HttpContext, taskId);

                if (!createTaskJS.IsOnlyCreate)
                {
                    #region Push Notifications
                    string roleName = _iRoleService.GetRoleNameByUserID(CurrentUser.UserID);

                    List<TaskUserModel> taskUsers = _iTaskUserService.GetByTaskId(taskId, false).ToList();
                    List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                    List<string> listUser = new List<string>();
                    List<string> listHeadUser = new List<string>();

                    var metaData = new
                    {
                        Status = _iCore2Context.Query<string>(@"select [Status] from tasks where ID = @ID", new { ID = taskId }).FirstOrDefault(),
                        Type = 2
                    };

                    // Giao cho nhân viên
                    foreach (var item in taskUsers)
                    {
                        if (item.UserID == null)
                        {
                            List<string> userIds = _iTaskDepartmentService.GetListIDLeadOfDepartment(item.DepartmentID);
                            foreach (var x in userIds)
                            {
                                string notiID = Guid.NewGuid().ToString();



                                NotificationCreateJS objNoti = new NotificationCreateJS
                                {
                                    ID = notiID,
                                    Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignTitle, headerLanguage),
                                    Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignDepartment, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{createTaskJS.Name}"),
                                    Type = (int)NotificationsConstants.Type.Task,
                                    RefID = taskId,
                                    Time = DateTime.Now,
                                    From = CurrentUser.UserID,
                                    To = x,
                                    UniqueKey = FunctionConstants.Task,
                                    MetaData = JsonConvert.SerializeObject(metaData)
                                };

                                notificationCreateJS.Add(objNoti);

                                object objSendNotiDepartment = new NotificationCreateJS
                                {
                                    ID = notiID,
                                    Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignTitle, headerLanguage),
                                    Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignDepartment, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{createTaskJS.Name}"),
                                    Type = (int)NotificationsConstants.Type.Task,
                                    RefID = taskId,
                                    Time = DateTime.Now,
                                    From = CurrentUser.UserID,
                                    To = null,
                                    UniqueKey = FunctionConstants.Task,
                                    MetaData = JsonConvert.SerializeObject(metaData)
                                };

                                _iSignalRHelperService.SendSingleNotification(x, objSendNotiDepartment);
                            }
                        }
                        else
                        {
                            string notiID = Guid.NewGuid().ToString();
                            NotificationCreateJS objNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignTitle, headerLanguage),
                                Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssign, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{createTaskJS.Name}"),
                                Type = (int)NotificationsConstants.Type.Task,
                                RefID = taskId,
                                Time = DateTime.Now,
                                From = CurrentUser.UserID,
                                To = item.UserID,
                                UniqueKey = FunctionConstants.Task,
                                MetaData = JsonConvert.SerializeObject(metaData)
                            };

                            notificationCreateJS.Add(objNoti);

                            object objSendNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignTitle, headerLanguage),
                                Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssign, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{createTaskJS.Name}"),
                                Type = (int)NotificationsConstants.Type.Task,
                                RefID = taskId,
                                Time = DateTime.Now,
                                From = CurrentUser.UserID,
                                To = null,
                                UniqueKey = FunctionConstants.Task,
                                MetaData = JsonConvert.SerializeObject(metaData)
                            };
                            _iSignalRHelperService.SendSingleNotification(item.UserID, objSendNoti);
                        }
                    }

                    if (userCheckList.Count > 0)
                    {
                        var metaDataCheck = new
                        {
                            Status = _iCore2Context.Query<string>(@"select [Status] from tasks where ID = @ID", new { ID = taskId }).FirstOrDefault(),
                            Type = 3
                        };

                        string notiID = Guid.NewGuid().ToString();

                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignCheckTitle, headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignCheck, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{createTaskJS.Name}"),
                            Type = (int)NotificationsConstants.Type.Task,
                            RefID = taskId,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = userCheckList[0].UserID,
                            UniqueKey = FunctionConstants.Task,
                            MetaData = JsonConvert.SerializeObject(metaDataCheck)
                        };


                        _iSignalRHelperService.SendSingleNotification(userCheckList[0].UserID, objNoti);
                        notificationCreateJS.Add(objNoti);
                    }


                    _iNotificationService.CreateBatch(notificationCreateJS);

                    #endregion
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = taskId;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Sửa công việc
        /// </summary>
        [HttpPut("Update")]
        [Authorize(FunctionConstants.Task, ActionConstants.Edit)]
        [ValidateModel]
        public async Task<IActionResult> Update([FromForm] UpdateTaskJS updateTaskJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string taskId = updateTaskJS.ID;

                TaskModel task = _iTaskService.Get(taskId);

                #region Validate

                if (taskId == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.TaskNotExist, headerLanguage), data: resultJs);
                }

                int distanceFromTimeToTimeTaskMinute = _iSettingService.GetDistanceFromTimeToTimeCalendarMinute();

                if ((updateTaskJS.ToTime - updateTaskJS.FromTime).TotalMinutes < distanceFromTimeToTimeTaskMinute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.SmallFromTime, headerLanguage).Replace("{0}", distanceFromTimeToTimeTaskMinute.ToString()), data: resultJs);
                }

                List<IFormFile> files = Request.Form.Files.ToList();

                //string validateFiles = FileUtil.CheckValidateAllFile(files);

                //if (validateFiles != "Sucess")
                //{
                //    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(validateFiles, headerLanguage), data: resultJs);
                //}

                List<UserTaskJS> userList = new List<UserTaskJS>();

                List<UserTaskJS> toInsertUsers = new List<UserTaskJS>();

                if (!string.IsNullOrEmpty(updateTaskJS.Users))
                {
                    try
                    {
                        IEnumerable<TaskUserModel> check = _iTaskUserService.GetByTaskId(taskId, false);
                        userList = JsonConvert.DeserializeObject<List<UserTaskJS>>(updateTaskJS.Users);

                        toInsertUsers = userList
                            .Where(newUser => !check.Any(existing =>
                                existing.UserID == newUser.UserID &&
                                existing.DepartmentID == newUser.DepartmentID &&
                                existing.Type == newUser.Type
                            ))
                            .ToList();
                    }
                    catch (Exception ex)
                    {
                        return BadRequest(new { status = 400, message = "Users không đúng định dạng", error = ex.Message });
                    }
                }

                if (userList == null || userList.Count <= 0)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.UserEmpty, headerLanguage), data: resultJs);
                }

                #endregion

                #region Update Task

                TaskModel taskModel = new TaskModel
                {
                    ID = taskId,
                    Name = updateTaskJS.Name,
                    FromTime = updateTaskJS.FromTime,
                    ToTime = updateTaskJS.ToTime,
                    Content = updateTaskJS.Content,
                };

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

                            //if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionFile) != null)
                            //{
                            //    if (!FileUtil.CheckSizeImage(files[i]))
                            //    {
                            //        string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                            //        return ResponseServerExtension.Failure(this, message: message);
                            //    }
                            //}
                            //else if (Constants.EXTENSION_FILE_SOUNDS.FirstOrDefault(p => p == extensionFile) != null)
                            //{
                            //    if (!FileUtil.CheckSizeSound(files[i]))
                            //    {
                            //        string message = CheckDataMessageConstants.Global.FILE_SOUND_SIZE_MB_INVALID();

                            //        return ResponseServerExtension.Failure(this, message: message);
                            //    }
                            //}
                            //else if (Constants.EXTENSION_FILE_VIDEOS.FirstOrDefault(p => p == extensionFile) != null)
                            //{
                            //    if (!FileUtil.CheckSizeVideo(files[i]))
                            //    {
                            //        string message = CheckDataMessageConstants.Global.FILE_VIDEO_SIZE_MB_INVALID();

                            //        return ResponseServerExtension.Failure(this, message: message);
                            //    }
                            //}
                            //else if (Constants.EXTENSION_FILE_DOCUMENTS.FirstOrDefault(p => p == extensionFile) != null)
                            //{
                            //    if (!FileUtil.CheckSizeDocument(files[i]))
                            //    {
                            //        string message = CheckDataMessageConstants.Global.FILE_DOCUMENT_SIZE_MB_INVALID();

                            //        return ResponseServerExtension.Failure(this, message: message);
                            //    }
                            //}
                            //else
                            //{
                            //    string message = CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_INVALID();

                            //    return ResponseServerExtension.Failure(this, message: message);
                            //}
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

                            folder = PathConstant.Task.File.Replace("{0}", taskId);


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
                                    TaskID = taskId,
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


                if (updateTaskJS?.FilesShare?.Count() > 0)
                {
                    for (int i = 0; i < updateTaskJS.FilesShare.Count(); i++)
                    {
                        var item = updateTaskJS.FilesShare[i];
                        taskFiles.Add(new TaskFileModel
                        {
                            ID = Guid.NewGuid().ToString(),
                            TaskID = taskId,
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


                List<string> listIdDeleteFile = [];
                List<string> listIdDeleteFileShare = [];
                List<string> listIdDeleteUser = [];

                if (!string.IsNullOrEmpty(updateTaskJS.ListDeletedFile))
                {
                    listIdDeleteFile = updateTaskJS.ListDeletedFile?.Split(';').ToList();

                }

                if (!string.IsNullOrEmpty(updateTaskJS.ListDeletedFileShare))
                {
                    listIdDeleteFileShare = updateTaskJS.ListDeletedFileShare?.Split(';').ToList();

                }
                #endregion

                #region Update TaskUsers

                if (!string.IsNullOrEmpty(updateTaskJS.ListDeletedUser))
                {
                    listIdDeleteUser = updateTaskJS.ListDeletedUser?.Split(';').ToList();
                }

                #endregion

                #region Create TaskUserCheck
                List<UserCheckTaskJS> userCheckList = new List<UserCheckTaskJS>();
                UserCheckTaskJS userCheckTaskJS = new UserCheckTaskJS();

                if (updateTaskJS.IsUserCheck)
                {
                    userCheckTaskJS = _iCore2Context.Query<UserCheckTaskJS>(@"
                                select u.ID as UserID, d.ID as DepartmentID from UserConcurrentlies uc 
                                left join Users u on u.ID = uc.UserID
                                left join Departments d on d.id = uc.DepartmentID
                                left join Roles r on r.ID = uc.RoleID
                                where isnull(u.IsDeleted, 0) = 0  and d.IsPOAD = 1 and r.CanAssignTask = 1"
                                        ).FirstOrDefault();
                    userCheckTaskJS.IsForDepartment = true;
                    userCheckList.Add(userCheckTaskJS);
                }
                else if (userList.Count > 0)
                {
                    List<string> departmentID = userList
                                            .Select(x => x.DepartmentID)
                                            .ToList();

                    DepartmentModel departmentModel = _iTaskDepartmentService.GetDepartment_IsPOAD(departmentID);

                    if (departmentModel != null && departmentID.Count > 1)
                    {
                        string userIDCheck = userList.Where(u => u.DepartmentID == departmentModel?.ID)?.FirstOrDefault()?.UserID;

                        if (userIDCheck == null)
                        {
                            userCheckTaskJS = _iCore2Context.Query<UserCheckTaskJS>(@"
                                select UC.DepartmentID, UC.UserID from UserConcurrentlies UC
                                join Roles R on R.id = UC.RoleID
                                join Users U on U.ID = UC.UserID
                                where UC.DepartmentID = @DepartmentID
	                                and R.CanAssignTask = 1 
	                                and Isnull(U.IsDeleted,0) = 0",
                                        new
                                        {
                                            DepartmentID = departmentModel.ID
                                        }).FirstOrDefault();
                            userCheckTaskJS.IsForDepartment = true;

                            userList = userList.Where(u => u.DepartmentID != departmentModel.ID).ToList();
                        }
                        else
                        {
                            userCheckTaskJS.DepartmentID = departmentModel.ID;
                            userCheckTaskJS.UserID = userIDCheck;
                            userCheckTaskJS.IsForDepartment = false;

                            userList = userList.Where(u => u.DepartmentID != departmentModel.ID && u.UserID != userIDCheck).ToList();
                        }
                        userCheckList.Add(userCheckTaskJS);
                    }
                }

                string userIdTaskUserCheck = _iTaskUserCheckServices.GetIDUserCheckByTaskID(taskId);

                bool isCreateTaskUserCheck = string.IsNullOrEmpty(userIdTaskUserCheck);

                #endregion

                #region Create History

                TaskHistoryModel taskHistoryModel = new TaskHistoryModel();

                taskHistoryModel.TaskID = taskId;
                taskHistoryModel.Status = (int)TaskHistoryContants.StatusTaskHistory.Task;
                taskHistoryModel.UserID = currentUser.ID;
                taskHistoryModel.FullName = currentUser.FullName;
                taskHistoryModel.StatusDetail = task.Status;
                taskHistoryModel.TaskName = updateTaskJS.Name;
                taskHistoryModel.RoleID = _iRoleService.GetRoleIDByUserID(currentUser.ID);
                taskHistoryModel.RoleName = _iRoleService.GetRoleNameByUserID(currentUser.ID);
                taskHistoryModel.Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.TaskHistories.ContentUpdate, headerLanguage);
                #endregion

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        string _taskId = _iTaskService.Update(taskModel, iDBTransaction);

                        bool executeFile = (taskFiles.Count() == 0 || taskFiles == null) || _iTaskFileService.CreateBatch(taskFiles, iDBTransaction);

                        bool executeDeleteFile = true;
                        bool executeDeleteFileShare = true;
                        bool executeDeleteUser = true;

                        if (listIdDeleteFile.Count() > 0)
                        {
                            executeDeleteFile = _iTaskFileService.DeleteBatch(listIdDeleteFile, iDBTransaction);
                        }

                        if (listIdDeleteFileShare.Count() > 0)
                        {
                            executeDeleteFileShare = _iTaskFileService.DeleteBatch(listIdDeleteFileShare, iDBTransaction);
                        }

                        bool _resultTaskUser = toInsertUsers.Count() <= 0 || _iTaskUserService.CreateBatch(toInsertUsers, taskId, null, iDBTransaction);

                        if (listIdDeleteUser.Count() > 0)
                        {
                            executeDeleteUser = _iTaskUserService.DeleteBatch(listIdDeleteUser, iDBTransaction);
                        }

                        string executeTaskHistory = _iTaskHistoryService.Create(taskHistoryModel, iDBTransaction);

                        bool excuteCreateTaskUserCheck = !(userCheckList.Count > 0 && isCreateTaskUserCheck) || _iTaskUserCheckServices.CreateBatch(userCheckList, taskId, iDBTransaction);

                        bool excuteUpdateTaskUserCheck = isCreateTaskUserCheck || _iTaskUserCheckServices.AssignedReview(taskId, userCheckList[0].UserID, iDBTransaction);

                        if (!string.IsNullOrEmpty(_taskId) && executeFile && _resultTaskUser && !string.IsNullOrEmpty(executeTaskHistory) && executeDeleteFile && executeDeleteUser && excuteCreateTaskUserCheck && excuteUpdateTaskUserCheck)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.UpdateFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.UpdateFailure, headerLanguage), data: resultJs);
                    }
                }

                _iTaskJobService.ScheduleDeadlineWarning(taskId, taskModel.FromTime, taskModel.ToTime);

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.Task, ActionConstants.Update), LogActionConstants.Content.Task.Update(currentUser.ID, taskId), DateTime.Now, HttpContext, taskId);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.UpdateSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Hủy công việc
        /// </summary>
        [HttpGet("Abort")]
        [Authorize]
        public IActionResult Abort(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                TaskModel task = _iTaskService.Get(id);

                if (task == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }

                //if (task.Status != (int)TaskConstants.Statuses.Creating)
                //{
                //    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.AbortFailure, headerLanguage), data: resultJs);
                //}


                #region Create History

                TaskHistoryModel taskHistoryModel = new TaskHistoryModel();

                taskHistoryModel.TaskID = task.ID;
                taskHistoryModel.Status = (int)TaskHistoryContants.StatusTaskHistory.Task;
                taskHistoryModel.UserID = currentUser.ID;
                taskHistoryModel.FullName = currentUser.FullName;
                taskHistoryModel.StatusDetail = (int)TaskConstants.Statuses.Cancelled;
                taskHistoryModel.TaskName = task.Name;
                taskHistoryModel.RoleID = _iRoleService.GetRoleIDByUserID(currentUser.ID);
                taskHistoryModel.RoleName = _iRoleService.GetRoleNameByUserID(currentUser.ID);
                taskHistoryModel.Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.TaskHistories.ContentAbort, headerLanguage);

                #endregion

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool execute = _iTaskService.Abort(id, iDBTransaction);
                        string executeTaskHistory = _iTaskHistoryService.Create(taskHistoryModel, iDBTransaction);

                        if (!string.IsNullOrEmpty(executeTaskHistory) && execute)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.AbortFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.AbortFailure, headerLanguage), data: resultJs);
                    }
                }

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.Task, ActionConstants.Task.Abort), LogActionConstants.Content.Task.Abort(currentUser.ID, id), DateTime.Now, HttpContext, id);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.AbortSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Tạm ngừng công việc
        /// </summary>
        [HttpGet("Suspended")]
        [Authorize]
        public IActionResult Suspended(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                TaskModel task = _iTaskService.Get(id);

                if (task == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }

                #region Create History

                TaskHistoryModel taskHistoryModel = new TaskHistoryModel();

                taskHistoryModel.TaskID = task.ID;
                taskHistoryModel.Status = (int)TaskHistoryContants.StatusTaskHistory.Task;
                taskHistoryModel.UserID = currentUser.ID;
                taskHistoryModel.FullName = currentUser.FullName;
                taskHistoryModel.StatusDetail = (int)TaskConstants.Statuses.Suspended;
                taskHistoryModel.TaskName = task.Name;
                taskHistoryModel.RoleID = _iRoleService.GetRoleIDByUserID(currentUser.ID);
                taskHistoryModel.RoleName = _iRoleService.GetRoleNameByUserID(currentUser.ID);
                taskHistoryModel.Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.TaskHistories.ContentSuspended, headerLanguage);

                #endregion

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool execute = _iTaskService.Abort(id, iDBTransaction);
                        string executeTaskHistory = _iTaskHistoryService.Create(taskHistoryModel, iDBTransaction);

                        if (!string.IsNullOrEmpty(executeTaskHistory) && execute)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.SuspendedFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.SuspendedFailure, headerLanguage), data: resultJs);
                    }
                }

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.Task, ActionConstants.Task.Abort), LogActionConstants.Content.Task.Abort(currentUser.ID, id), DateTime.Now, HttpContext, id);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.SuspendedSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Thu hồi công việc
        /// </summary>
        [HttpGet("Revoke")]
        [Authorize]
        public IActionResult Revoke(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                TaskModel task = _iTaskService.Get(id);

                if (task == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }

                #region Create History

                TaskHistoryModel taskHistoryModel = new TaskHistoryModel();

                taskHistoryModel.TaskID = task.ID;
                taskHistoryModel.Status = (int)TaskHistoryContants.StatusTaskHistory.Task;
                taskHistoryModel.UserID = currentUser.ID;
                taskHistoryModel.FullName = currentUser.FullName;
                taskHistoryModel.StatusDetail = (int)TaskConstants.Statuses.Revoke;
                taskHistoryModel.TaskName = task.Name;
                taskHistoryModel.RoleID = _iRoleService.GetRoleIDByUserID(currentUser.ID);
                taskHistoryModel.RoleName = _iRoleService.GetRoleNameByUserID(currentUser.ID);
                taskHistoryModel.Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.TaskHistories.ContentRevoke, headerLanguage);

                #endregion

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool execute = _iTaskService.Revoke(id, iDBTransaction);
                        string executeTaskHistory = _iTaskHistoryService.Create(taskHistoryModel, iDBTransaction);

                        if (!string.IsNullOrEmpty(executeTaskHistory) && execute)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.RevokeFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.RevokeFailure, headerLanguage), data: resultJs);
                    }
                }

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.Task, ActionConstants.Task.Abort), LogActionConstants.Content.Task.Abort(currentUser.ID, id), DateTime.Now, HttpContext, id);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.RevokeSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Xóa công việc
        /// </summary>
        [HttpDelete("Delete")]
        [Authorize(FunctionConstants.Task, ActionConstants.Delete)]
        public IActionResult Delete(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                TaskModel task = _iTaskService.Get(id);

                if (task == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }

                if (task.CreatedBy != currentUser.ID)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotRoleDelete, headerLanguage), data: resultJs);
                }

                if (task.Status != (int)TaskConstants.Statuses.Creating)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotDelete, headerLanguage), data: resultJs);
                }



                #region Create History

                TaskHistoryModel taskHistoryModel = new TaskHistoryModel();

                taskHistoryModel.TaskID = task.ID;
                taskHistoryModel.Status = (int)TaskHistoryContants.StatusTaskHistory.Task;
                taskHistoryModel.UserID = currentUser.ID;
                taskHistoryModel.FullName = currentUser.FullName;
                taskHistoryModel.StatusDetail = task.Status;
                taskHistoryModel.TaskName = task.Name;
                taskHistoryModel.RoleID = _iRoleService.GetRoleIDByUserID(currentUser.ID);
                taskHistoryModel.RoleName = _iRoleService.GetRoleNameByUserID(currentUser.ID);
                taskHistoryModel.Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.TaskHistories.ContentDelete, headerLanguage);


                #endregion

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool execute = _iTaskService.Delete(id, iDBTransaction);
                        string executeTaskHistory = _iTaskHistoryService.Create(taskHistoryModel, iDBTransaction);

                        if (!string.IsNullOrEmpty(executeTaskHistory) && execute)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.DeleteFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.DeleteFailure, headerLanguage), data: resultJs);
                    }
                }

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.Task, ActionConstants.Delete), LogActionConstants.Content.Task.Delete(currentUser.ID, id), DateTime.Now, HttpContext, id);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.DeleteSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Giao việc
        /// </summary>
        [HttpGet("AssignTask")]
        [Authorize(FunctionConstants.Task, ActionConstants.View)]
        public IActionResult AssignTask(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                //Làm trước trường hợp giao đích danh nhận việc
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                TaskModel task = _iTaskService.Get(id);

                if (task == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }


                #region Create History

                TaskHistoryModel taskHistoryModel = new TaskHistoryModel();

                taskHistoryModel.TaskID = task.ID;
                taskHistoryModel.Status = (int)TaskConstants.Statuses.NotReceived;
                taskHistoryModel.UserID = currentUser.ID;
                taskHistoryModel.FullName = currentUser.FullName;
                taskHistoryModel.StatusDetail = task.Status;
                taskHistoryModel.TaskName = task.Name;
                taskHistoryModel.RoleID = _iRoleService.GetRoleIDByUserID(currentUser.ID);
                taskHistoryModel.RoleName = _iRoleService.GetRoleNameByUserID(currentUser.ID);
                taskHistoryModel.Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.TaskHistories.ContentAcceptTask, headerLanguage);

                #endregion

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool executeTask = _iTaskService.Assign(id, iDBTransaction);
                        string executeTaskHistory = _iTaskHistoryService.Create(taskHistoryModel, iDBTransaction);

                        if (!string.IsNullOrEmpty(executeTaskHistory) && executeTask)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.AssignTaskFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.AssignTaskFailure, headerLanguage), data: resultJs);
                    }
                }

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.Task, ActionConstants.Assign), LogActionConstants.Content.Task.Delete(currentUser.ID, id), DateTime.Now, HttpContext, id);

                #region Push Notifications
                string roleName = _iRoleService.GetRoleNameByUserID(CurrentUser.UserID);

                List<TaskUserModel> taskUsers = _iTaskUserService.GetByTaskId(task.ID, false).ToList();
                List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                TaskUserCheckModel taskUserCheckModel = _iTaskUserCheckServices.GetByTaskID(task.ID);

                List<string> listUser = new List<string>();
                List<string> listHeadUser = new List<string>();

                var metaData = new
                {
                    Status = _iCore2Context.Query<string>(@"select [Status] from tasks where ID = @ID", new { ID = task.ID }).FirstOrDefault(),
                    Type = 2
                };

                // Giao cho nhân viên
                foreach (var item in taskUsers)
                {
                    if (item.UserID == null)
                    {
                        List<string> userIds = _iTaskDepartmentService.GetListIDLeadOfDepartment(item.DepartmentID);
                        foreach (var x in userIds)
                        {
                            string notiID = Guid.NewGuid().ToString();



                            NotificationCreateJS objNoti = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignTitle, headerLanguage),
                                Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignDepartment, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{task.Name}"),
                                Type = (int)NotificationsConstants.Type.Task,
                                RefID = task.ID,
                                Time = DateTime.Now,
                                From = CurrentUser.UserID,
                                To = x,
                                UniqueKey = FunctionConstants.Task,
                                MetaData = JsonConvert.SerializeObject(metaData)
                            };

                            notificationCreateJS.Add(objNoti);

                            object objSendNotiDepartment = new NotificationCreateJS
                            {
                                ID = notiID,
                                Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignTitle, headerLanguage),
                                Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignDepartment, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{task.Name}"),
                                Type = (int)NotificationsConstants.Type.Task,
                                RefID = task.ID,
                                Time = DateTime.Now,
                                From = CurrentUser.UserID,
                                To = null,
                                UniqueKey = FunctionConstants.Task,
                                MetaData = JsonConvert.SerializeObject(metaData)
                            };

                            _iSignalRHelperService.SendSingleNotification(x, objSendNotiDepartment);
                        }
                    }
                    else
                    {
                        string notiID = Guid.NewGuid().ToString();
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignTitle, headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssign, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{task.Name}"),
                            Type = (int)NotificationsConstants.Type.Task,
                            RefID = task.ID,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = item.UserID,
                            UniqueKey = FunctionConstants.Task,
                            MetaData = JsonConvert.SerializeObject(metaData)
                        };

                        notificationCreateJS.Add(objNoti);

                        object objSendNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignTitle, headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssign, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{task.Name}"),
                            Type = (int)NotificationsConstants.Type.Task,
                            RefID = task.ID,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = FunctionConstants.Task,
                            MetaData = JsonConvert.SerializeObject(metaData)
                        };
                        _iSignalRHelperService.SendSingleNotification(item.UserID, objSendNoti);
                    }
                }

                if (taskUserCheckModel != null)
                {
                    var metaDataCheck = new
                    {
                        Status = _iCore2Context.Query<string>(@"select [Status] from tasks where ID = @ID", new { ID = task.ID }).FirstOrDefault(),
                        Type = 3
                    };

                    string notiID = Guid.NewGuid().ToString();

                    NotificationCreateJS objNoti = new NotificationCreateJS
                    {
                        ID = notiID,
                        Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignCheckTitle, headerLanguage),
                        Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignCheck, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{task.Name}"),
                        Type = (int)NotificationsConstants.Type.Task,
                        RefID = task.ID,
                        Time = DateTime.Now,
                        From = CurrentUser.UserID,
                        To = taskUserCheckModel.ID,
                        UniqueKey = FunctionConstants.Task,
                        MetaData = JsonConvert.SerializeObject(metaDataCheck)
                    };


                    _iSignalRHelperService.SendSingleNotification(taskUserCheckModel.ID, objNoti);
                    notificationCreateJS.Add(objNoti);
                }


                _iNotificationService.CreateBatch(notificationCreateJS);

                #endregion

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.AssignTaskSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Nhận công việc
        /// </summary>
        [HttpGet("AcceptTask")]
        [Authorize(FunctionConstants.Task, ActionConstants.View)]
        public IActionResult AcceptTask(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                //Làm trước trường hợp giao đích danh nhận việc
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                TaskModel task = _iTaskService.Get(id);

                bool checkHasAcceptTask = _iTaskUserService.CheckHasAcceptTask(id, CurrentUser.UserID);

                if (task == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }

                if (checkHasAcceptTask)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }



                Obj_UserRoleDepartmentID objUserRole = _iCore2Context.Query<Obj_UserRoleDepartmentID>(
                                @"SELECT * from dbo.FN_GetUserRoleForTask(@UserID, @TaskID, null)", new
                                {
                                    TaskID = id,
                                    UserID = currentUser.ID
                                }
                    ).FirstOrDefault();

                bool isPOAD = string.IsNullOrEmpty(objUserRole?.DepartmentID) ? false : _iTaskDepartmentService.CheckIsPOAD(objUserRole.DepartmentID);

                TaskUserModel taskUser = new TaskUserModel();
                if (objUserRole?.UserRole == 1 || objUserRole?.UserRole == 2)
                {
                    taskUser = _iCore2Context.Query<TaskUserModel>(@"
                    select * 
                    from TaskUsers where DepartmentID = @DepartmentID and TaskID = @TaskID",
                    new { DepartmentID = objUserRole.DepartmentID, TaskID = id }).FirstOrDefault();
                }

                #region Create History

                TaskHistoryModel taskHistoryModel = new TaskHistoryModel();

                taskHistoryModel.TaskID = task.ID;
                taskHistoryModel.Status = (int)TaskConstants.Statuses.InProgress;
                taskHistoryModel.UserID = currentUser.ID;
                taskHistoryModel.FullName = currentUser.FullName;
                taskHistoryModel.StatusDetail = (!isPOAD && ((objUserRole?.UserRole == 1 && !taskUser.IsHeadDepartmentReceived) || (objUserRole != null && objUserRole.UserRole == 2 && !taskUser.IsViceDirectReceived))) ? null : (int)TaskConstants.Statuses.InProgress;
                taskHistoryModel.TaskName = task.Name;
                taskHistoryModel.RoleID = _iRoleService.GetRoleIDByUserID(currentUser.ID);
                taskHistoryModel.RoleName = _iRoleService.GetRoleNameByUserID(currentUser.ID);
                taskHistoryModel.Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.TaskHistories.ContentAcceptTask, headerLanguage);

                #endregion

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool executeTask = (!isPOAD && ((objUserRole?.UserRole == 1 && !taskUser.IsHeadDepartmentReceived) || (objUserRole != null && objUserRole.UserRole == 2 && !taskUser.IsViceDirectReceived))) || _iTaskService.AcceptTask(id, iDBTransaction);
                        bool executeTaskUser = _iTaskUserService.AcceptTask(id, currentUser.ID, iDBTransaction, objUserRole.UserRole, objUserRole.DepartmentID);

                        bool executeAcceptTaskUsers_IsPOAD = !isPOAD || _iTaskUserService.AcceptTask_IsPOAD(id, objUserRole.DepartmentID, iDBTransaction);

                        string executeTaskHistory = _iTaskHistoryService.Create(taskHistoryModel, iDBTransaction);

                        if (!string.IsNullOrEmpty(executeTaskHistory) && executeTask && executeTaskUser && executeAcceptTaskUsers_IsPOAD)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.AcceptTaskFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.AcceptTaskFailure, headerLanguage), data: resultJs);
                    }
                }

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.Task, ActionConstants.AcceptTask), LogActionConstants.Content.Task.Delete(currentUser.ID, id), DateTime.Now, HttpContext, id);

                taskUser = _iCore2Context.Query<TaskUserModel>(@"
                            select * 
                            from TaskUsers where DepartmentID = @DepartmentID and TaskID = @TaskID",
                            new { DepartmentID = objUserRole.DepartmentID, TaskID = id }).FirstOrDefault();
                string content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignReceive, headerLanguage);
                string title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskReceive, headerLanguage);
                List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                List<string> listUser = new List<string>();


                //Type 1: Giao việc, 2: Nhận việc, 3: Kiểm duyệt
                var metaData = new
                {
                    Status = _iCore2Context.Query<string>(@"select [Status] from tasks where ID = @ID", new { ID = id }).FirstOrDefault(),
                    Type = 1
                };
                string RoleName = _iRoleService.GetRoleNameByUserID(currentUser.ID);

                if (objUserRole?.UserRole == 1)
                {
                    string userTPId = _iCore2Context.Query<string>($@"
                       select U.ID from UserConcurrentlies UC
                    left join Roles R on UC.RoleID = R.ID
                    left join Users U on UC.UserID = u.ID
                    where R.CanAssignTask = 1 and R.IsViceDirector != 1
                    and UC.DepartmentID  = @DepartmentID
                    and Isnull(R.IsDeleted,0) = 0
                    and isnull(u.IsDeleted, 0) = 0
                    ", new
                    {
                        DepartmentID = objUserRole.DepartmentID,
                    }).FirstOrDefault();
                    if (taskUser.IsHeadDepartmentReceived)
                    {
                        string notiId = Guid.NewGuid().ToString();
                        string notiCreateById = Guid.NewGuid().ToString();
                        // báo tới trưởng phòng
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiId,
                            Title = title,
                            Content = content.Replace("{0}", $"{RoleName} {currentUser.FullName}").Replace("{2}", task.Name),
                            Type = (int)NotificationsConstants.Type.Task,
                            RefID = id,
                            Time = DateTime.Now,
                            From = currentUser.ID,
                            To = userTPId,
                            UniqueKey = FunctionConstants.Task,
                            MetaData = JsonConvert.SerializeObject(metaData)
                        };

                        notificationCreateJS.Add(objNoti);

                        // báo tới người giao
                        NotificationCreateJS objNotiCreateBy = new NotificationCreateJS
                        {
                            ID = notiCreateById,
                            Title = title,
                            Content = content.Replace("{0}", $"{RoleName} {currentUser.FullName}").Replace("{2}", task.Name),
                            Type = (int)NotificationsConstants.Type.Task,
                            RefID = id,
                            Time = DateTime.Now,
                            From = currentUser.ID,
                            To = task.CreatedBy,
                            UniqueKey = FunctionConstants.Task,
                            MetaData = JsonConvert.SerializeObject(metaData)
                        };
                        notificationCreateJS.Add(objNotiCreateBy);

                        object objSendNoti = new NotificationCreateJS
                        {
                            ID = notiId,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignTitle, headerLanguage),
                            Content = content.Replace("{0}", $"{RoleName} {currentUser.FullName}").Replace("{2}", task.Name),
                            Type = (int)NotificationsConstants.Type.Task,
                            RefID = id,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = FunctionConstants.Task
                        };

                        object objSendNotiCreateBy = new NotificationCreateJS
                        {
                            ID = notiCreateById,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignTitle, headerLanguage),
                            Content = content.Replace("{0}", $"{RoleName} {currentUser.FullName}").Replace("{2}", task.Name),
                            Type = (int)NotificationsConstants.Type.Task,
                            RefID = id,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = FunctionConstants.Task,
                            MetaData = JsonConvert.SerializeObject(metaData)
                        };
                        // Gửi thông báo
                        _iSignalRHelperService.SendSingleNotification(userTPId, objSendNoti);
                        _iSignalRHelperService.SendSingleNotification(task.CreatedBy, objSendNotiCreateBy);
                    }
                    else
                    {
                        string notiId = Guid.NewGuid().ToString();
                        // báo tới trưởng phòng
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiId,
                            Title = title,
                            Content = content.Replace("{0}", $"{RoleName} {currentUser.FullName}").Replace("{2}", task.Name),
                            Type = (int)NotificationsConstants.Type.Task,
                            RefID = id,
                            Time = DateTime.Now,
                            From = currentUser.ID,
                            To = userTPId,
                            UniqueKey = FunctionConstants.Task,
                            MetaData = JsonConvert.SerializeObject(metaData)
                        };

                        notificationCreateJS.Add(objNoti);

                        object objSendNoti = new NotificationCreateJS
                        {
                            ID = notiId,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignTitle, headerLanguage),
                            Content = content.Replace("{0}", $"{RoleName} {currentUser.FullName}").Replace("{2}", task.Name),
                            Type = (int)NotificationsConstants.Type.Task,
                            RefID = id,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = FunctionConstants.Task,
                            MetaData = JsonConvert.SerializeObject(metaData)
                        };

                        _iSignalRHelperService.SendSingleNotification(userTPId, objSendNoti);
                    }
                }
                else if (isPOAD && objUserRole?.UserRole == 2)
                {
                    string notiId = Guid.NewGuid().ToString();
                    // thông báo tời người giao việc
                    NotificationCreateJS objNotiCreateBy = new NotificationCreateJS
                    {
                        ID = notiId,
                        Title = title,
                        Content = content.Replace("{0}", $"{RoleName} {currentUser.FullName}").Replace("{2}", task.Name),
                        Type = (int)NotificationsConstants.Type.Task,
                        RefID = id,
                        Time = DateTime.Now,
                        From = currentUser.ID,
                        To = task.CreatedBy,
                        UniqueKey = FunctionConstants.Task,
                        MetaData = JsonConvert.SerializeObject(metaData)
                    };
                    notificationCreateJS.Add(objNotiCreateBy);

                    object objSendNoti = new NotificationCreateJS
                    {
                        ID = notiId,
                        Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignTitle, headerLanguage),
                        Content = content.Replace("{0}", $"{RoleName} {currentUser.FullName}").Replace("{2}", task.Name),
                        Type = (int)NotificationsConstants.Type.Task,
                        RefID = id,
                        Time = DateTime.Now,
                        From = CurrentUser.UserID,
                        To = null,
                        UniqueKey = FunctionConstants.Task,
                        MetaData = JsonConvert.SerializeObject(metaData)
                    };

                    _iSignalRHelperService.SendSingleNotification(task.CreatedBy, objSendNoti);
                }
                else if (objUserRole?.UserRole == 2)
                {
                    string userPGDId = _iCore2Context.Query<string>($@"
                        select U.ID from UserConcurrentlies UC
                        left join Roles R on UC.RoleID = R.ID
                        left join Users U on UC.UserID = u.ID
                        where R.CanAssignTask = 1 and R.IsViceDirector = 1
                        and UC.DepartmentID  = @DepartmentID
                        and Isnull(R.IsDeleted,0) = 0
                        and isnull(u.IsDeleted, 0) = 0
                    ", new
                    {
                        DepartmentID = objUserRole.DepartmentID,
                    }).FirstOrDefault();
                    if (taskUser.IsViceDirectReceived)
                    {
                        string notiId = Guid.NewGuid().ToString();
                        string notiCreateById = Guid.NewGuid().ToString();
                        // báo tới PGD
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiId,
                            Title = title,
                            Content = content.Replace("{0}", $"{RoleName} {currentUser.FullName}").Replace("{2}", task.Name),
                            Type = (int)NotificationsConstants.Type.Task,
                            RefID = id,
                            Time = DateTime.Now,
                            From = currentUser.ID,
                            To = userPGDId,
                            UniqueKey = FunctionConstants.Task,
                            MetaData = JsonConvert.SerializeObject(metaData)
                        };

                        notificationCreateJS.Add(objNoti);

                        // báo tới người giao
                        NotificationCreateJS objNotiCreateBy = new NotificationCreateJS
                        {
                            ID = notiCreateById,
                            Title = title,
                            Content = content.Replace("{0}", $"{RoleName} {currentUser.FullName}").Replace("{2}", task.Name),
                            Type = (int)NotificationsConstants.Type.Task,
                            RefID = id,
                            Time = DateTime.Now,
                            From = currentUser.ID,
                            To = task.CreatedBy,
                            UniqueKey = FunctionConstants.Task,
                            MetaData = JsonConvert.SerializeObject(metaData)
                        };
                        notificationCreateJS.Add(objNotiCreateBy);

                        object objSendNoti = new NotificationCreateJS
                        {
                            ID = notiId,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignTitle, headerLanguage),
                            Content = content.Replace("{0}", $"{RoleName} {currentUser.FullName}").Replace("{2}", task.Name),
                            Type = (int)NotificationsConstants.Type.Task,
                            RefID = id,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = FunctionConstants.Task,
                            MetaData = JsonConvert.SerializeObject(metaData)
                        };

                        object objSendNotiCreateBy = new NotificationCreateJS
                        {
                            ID = notiCreateById,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignTitle, headerLanguage),
                            Content = content.Replace("{0}", $"{RoleName} {currentUser.FullName}").Replace("{2}", task.Name),
                            Type = (int)NotificationsConstants.Type.Task,
                            RefID = id,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = FunctionConstants.Task,
                            MetaData = JsonConvert.SerializeObject(metaData)
                        };
                        // Gửi thông báo
                        _iSignalRHelperService.SendSingleNotification(userPGDId, objSendNoti);
                        _iSignalRHelperService.SendSingleNotification(task.CreatedBy, objSendNotiCreateBy);
                    }
                    else
                    {
                        string notiID = Guid.NewGuid().ToString();
                        // báo tới phó giám đốc
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = title,
                            Content = content.Replace("{0}", $"{RoleName} {currentUser.FullName}").Replace("{2}", task.Name),
                            Type = (int)NotificationsConstants.Type.Task,
                            RefID = id,
                            Time = DateTime.Now,
                            From = currentUser.ID,
                            To = userPGDId,
                            UniqueKey = FunctionConstants.Task,
                            MetaData = JsonConvert.SerializeObject(metaData)
                        };

                        notificationCreateJS.Add(objNoti);

                        object objSendNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignTitle, headerLanguage),
                            Content = content.Replace("{0}", $"{RoleName} {currentUser.FullName}").Replace("{2}", task.Name),
                            Type = (int)NotificationsConstants.Type.Task,
                            RefID = id,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = FunctionConstants.Task,
                            MetaData = JsonConvert.SerializeObject(metaData)
                        };
                        _iSignalRHelperService.SendSingleNotification(userPGDId, objSendNoti);
                    }
                }
                else
                {
                    string notiID = Guid.NewGuid().ToString();
                    // thông báo tời người giao việc
                    NotificationCreateJS objNotiCreateBy = new NotificationCreateJS
                    {
                        ID = notiID,
                        Title = title,
                        Content = content.Replace("{0}", $"{RoleName} {currentUser.FullName}").Replace("{2}", task.Name),
                        Type = (int)NotificationsConstants.Type.Task,
                        RefID = id,
                        Time = DateTime.Now,
                        From = currentUser.ID,
                        To = task.CreatedBy,
                        UniqueKey = FunctionConstants.Task,
                        MetaData = JsonConvert.SerializeObject(metaData)
                    };
                    notificationCreateJS.Add(objNotiCreateBy);
                    object objSendNoti = new NotificationCreateJS
                    {
                        ID = notiID,
                        Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignTitle, headerLanguage),
                        Content = content.Replace("{0}", $"{RoleName} {currentUser.FullName}").Replace("{2}", task.Name),
                        Type = (int)NotificationsConstants.Type.Task,
                        RefID = id,
                        Time = DateTime.Now,
                        From = CurrentUser.UserID,
                        To = null,
                        UniqueKey = FunctionConstants.Task,
                        MetaData = JsonConvert.SerializeObject(metaData)
                    };
                    _iSignalRHelperService.SendSingleNotification(task.CreatedBy, objSendNoti);
                }

                //object objSendNoti = new NotificationCreateJS
                //{
                //    Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignTitle, headerLanguage),
                //    Content = content,
                //    Type = (int)NotificationsConstants.Type.TaskWork,
                //    RefID = id,
                //    Time = DateTime.Now,
                //    From = CurrentUser.UserID,
                //    To = null
                //};

                _iNotificationService.CreateBatch(notificationCreateJS);


                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.AcceptTaskSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Xin gia hạn
        /// </summary>
        [HttpPost("ExtendTask")]
        [Authorize(FunctionConstants.Task, ActionConstants.View)]
        public IActionResult ExtendTask(CreateTaskExtendJS createTaskExtendJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                UserModel currentUser = _iUserService.GetUserCurrent2();

                TaskModel task = _iTaskService.Get(createTaskExtendJS.TaskID, CurrentUser.UserID);

                TaskWorkModel taskWorkModel = new TaskWorkModel();

                bool isTaskWork = !string.IsNullOrEmpty(createTaskExtendJS.TaskWorkID);

                if (isTaskWork)
                {
                    taskWorkModel = _iTaskWorkService.Get(createTaskExtendJS.TaskWorkID);
                }

                #region Validate

                if (taskWorkModel == null && isTaskWork)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }

                if (task == null && !isTaskWork)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }

                bool isExist = _iTaskExtendService.checkExist(isTaskWork ? createTaskExtendJS.TaskWorkID : createTaskExtendJS.TaskID, isTaskWork);

                if (isExist)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.ExtendTaskExist, headerLanguage), data: resultJs);
                }

                int distanceFromTimeCurrentTimeTaskMinute = _iSettingService.GetDistanceFromTimeCurrentTimeCalendarMinute();

                if (createTaskExtendJS.TimeExtend <= DateTime.Now)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.SmallCurrentTime, headerLanguage).Replace("{0}", distanceFromTimeCurrentTimeTaskMinute.ToString()), data: resultJs);
                }

                if (!(task.Status == (int)TaskConstants.Statuses.InProgress || task.Status == (int)TaskConstants.Statuses.NotReceived))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }

                //if (isTaskWork && task.FromTime < createTaskExtendJS.TimeExtend)
                //{
                //    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                //}

                #endregion

                #region Create History

                TaskHistoryModel taskHistoryModel = new TaskHistoryModel();

                taskHistoryModel.TaskID = task.ID;
                taskHistoryModel.Status = task.Status;
                taskHistoryModel.UserID = currentUser.ID;
                taskHistoryModel.FullName = currentUser.FullName;
                taskHistoryModel.StatusDetail = taskWorkModel.Status;
                taskHistoryModel.TaskName = task.Name;
                taskHistoryModel.RoleID = _iRoleService.GetRoleIDByUserID(currentUser.ID);
                taskHistoryModel.RoleName = _iRoleService.GetRoleNameByUserID(currentUser.ID);
                taskHistoryModel.Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.TaskHistories.ContentExtendTask, headerLanguage);

                #endregion

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        string id = Guid.NewGuid().ToString();

                        createTaskExtendJS.UserExtend = CurrentUser.UserID;
                        createTaskExtendJS.ID = id;
                        string taskExtendId = _iTaskExtendService.Create(createTaskExtendJS, iDBTransaction);
                        string executeTaskHistory = _iTaskHistoryService.Create(taskHistoryModel, iDBTransaction);

                        if (!string.IsNullOrEmpty(executeTaskHistory) && !string.IsNullOrEmpty(taskExtendId))
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.ExtendTaskFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.ExtendTaskFailure, headerLanguage), data: resultJs);
                    }
                }

                #region Notifications
                string roleName = _iRoleService.GetRoleNameByUserID(CurrentUser.UserID);

                //Type 1: Giao việc, 2: Nhận việc, 3: Kiểm duyệt
                var metaData = new
                {
                    Status = 8,
                    Type = 1
                };

                string notiId = Guid.NewGuid().ToString();

                List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();

                NotificationCreateJS objNoti = new NotificationCreateJS
                {
                    ID = notiId,
                    Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskExtendTitle, headerLanguage),
                    Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskTaskExtend, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{currentUser.FullName}").Replace("{2}", $"{task.Name}"),
                    Type = (int)NotificationsConstants.Type.Task,
                    RefID = task.ID,
                    Time = DateTime.Now,
                    From = CurrentUser.UserID,
                    To = task.CreatedBy,
                    UniqueKey = FunctionConstants.Task,
                    MetaData = JsonConvert.SerializeObject(metaData)
                };

                notificationCreateJS.Add(objNoti);

                _iSignalRHelperService.SendSingleNotification(task.CreatedBy, objNoti);

                _iNotificationService.CreateBatch(notificationCreateJS);

                #endregion

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.Task, ActionConstants.Extend), LogActionConstants.Content.Task.Delete(currentUser.ID, task.ID), DateTime.Now, HttpContext, task.ID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.ExtendTaskSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Duyệt gia hạn
        /// </summary>
        [HttpPost("ConfirmExtendTask")]
        [Authorize(FunctionConstants.Task, ActionConstants.View)]
        public IActionResult ConfirmExtendTask(ConfirmTaskExtentJS confirmExtendTaskJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                UserModel currentUser = _iUserService.GetUserCurrent2();

                TaskModel task = new TaskModel();

                TaskWorkModel taskWorkModel = new TaskWorkModel();

                TaskExtendModel taskExtend = _iTaskExtendService.GetExtendNotConfirm(confirmExtendTaskJS.IsTaskWork ? confirmExtendTaskJS.TaskWorkID : confirmExtendTaskJS.TaskID, confirmExtendTaskJS.IsTaskWork);

                if (confirmExtendTaskJS.IsTaskWork)
                {
                    taskWorkModel = _iTaskWorkService.Get(confirmExtendTaskJS.TaskWorkID);
                }
                else
                {
                    task = _iTaskService.Get(confirmExtendTaskJS.TaskID, CurrentUser.UserID);
                }

                #region Validate

                if (taskWorkModel == null && confirmExtendTaskJS.IsTaskWork)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }

                if (task == null && !confirmExtendTaskJS.IsTaskWork)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }

                if (taskExtend == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }

                #endregion

                #region Create History

                TaskHistoryModel taskHistoryModel = new TaskHistoryModel();

                taskHistoryModel.TaskID = task.ID;
                taskHistoryModel.Status = task.Status;
                taskHistoryModel.UserID = currentUser.ID;
                taskHistoryModel.FullName = currentUser.FullName;
                taskHistoryModel.StatusDetail = taskWorkModel.Status;
                taskHistoryModel.TaskName = task.Name;
                taskHistoryModel.RoleID = _iRoleService.GetRoleIDByUserID(currentUser.ID);
                taskHistoryModel.RoleName = _iRoleService.GetRoleNameByUserID(currentUser.ID);
                taskHistoryModel.Content = LanguageService.TranslateFile(confirmExtendTaskJS.IsResult ? LanguageConstants.KeyFiles.TaskHistories.ContentConfirmExtendTaskOK : LanguageConstants.KeyFiles.TaskHistories.ContentConfirmExtendTaskNotOK, headerLanguage);

                #endregion

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        confirmExtendTaskJS.UserConfirm = CurrentUser.UserID;

                        DateTime? timeExtend = (!string.IsNullOrEmpty(confirmExtendTaskJS.TimeConfirm.ToString()) && !confirmExtendTaskJS.IsResult) ? confirmExtendTaskJS.TimeConfirm : taskExtend.TimeExtend;

                        confirmExtendTaskJS.TimeConfirm = timeExtend;

                        bool executeConfirmExtend = _iTaskExtendService.ConfirmExtend(confirmExtendTaskJS, iDBTransaction);
                        string executeTaskHistory = _iTaskHistoryService.Create(taskHistoryModel, iDBTransaction);
                        bool excuteTask = _iTaskService.UpdateAfterConfirmExtend(confirmExtendTaskJS.IsTaskWork ? taskWorkModel.ID : task.ID, timeExtend, confirmExtendTaskJS.IsTaskWork, iDBTransaction);

                        if (!string.IsNullOrEmpty(executeTaskHistory) && executeConfirmExtend && excuteTask)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.ConfirmExtendTaskFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.ConfirmExtendTaskFailure, headerLanguage), data: resultJs);
                    }
                }

                #region Notifications
                string roleName = _iRoleService.GetRoleNameByUserID(CurrentUser.UserID);

                //Type 1: Giao việc, 2: Nhận việc, 3: Kiểm duyệt
                var metaData = new
                {
                    Status = _iCore2Context.Query<string>(@"select [Status] from tasks where ID = @ID", new { ID = confirmExtendTaskJS.TaskID }).FirstOrDefault(),
                    Type = 2
                };

                string notiId = Guid.NewGuid().ToString();

                List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();

                NotificationCreateJS objNoti = new NotificationCreateJS
                {
                    ID = notiId,
                    Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskExtendConfirmTitle, headerLanguage),
                    Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskExtendConfirm, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{currentUser.FullName}").Replace("{2}", $"{task.Name}"),
                    Type = (int)NotificationsConstants.Type.Task,
                    RefID = task.ID,
                    Time = DateTime.Now,
                    From = CurrentUser.UserID,
                    To = task.CreatedBy,
                    UniqueKey = FunctionConstants.Task,
                    MetaData = JsonConvert.SerializeObject(metaData)
                };

                notificationCreateJS.Add(objNoti);

                _iSignalRHelperService.SendSingleNotification(task.CreatedBy, objNoti);

                _iNotificationService.CreateBatch(notificationCreateJS);

                #endregion

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.Task, ActionConstants.Extend), LogActionConstants.Content.Task.Delete(currentUser.ID, task.ID), DateTime.Now, HttpContext, task.ID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.ConfirmExtendTaskSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Xin duyệt công việc
        /// </summary>
        [HttpPost("SeekApproval")]
        [Authorize(FunctionConstants.Task, ActionConstants.View)]
        [ValidateModel]
        public async Task<IActionResult> SeekApproval([FromForm] CreateTaskResult taskResult)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                TaskModel taskModel = new TaskModel();

                TaskUserModel taskUserModel = new TaskUserModel();

                TaskWorkModel taskWorkModel = new TaskWorkModel();

                TaskLevelModel taskLevelModel = _iTaskLevelServices.GetCurrentLevel(taskResult.TaskID);

                bool isTaskWork = !string.IsNullOrEmpty(taskResult.TaskWorkID);

                //if (isTaskWork)
                //{
                //    taskWorkModel = _iTaskWorkService.Get(taskResult.TaskWorkID);
                //    taskUserModel = _iTaskUserService.GetByTaskId_UserID(taskResult.TaskID, currentUser.ID, taskResult.TaskWorkID);
                //}
                //else
                //{
                //    taskModel = _iTaskService.Get(taskResult.TaskID);
                //    taskUserModel = _iTaskUserService.GetByTaskId_UserID(taskResult.TaskID, currentUser.ID);
                //}

                taskModel = _iTaskService.Get(taskResult.TaskID);
                taskWorkModel = _iTaskWorkService.Get(taskResult.TaskWorkID);
                taskUserModel = _iTaskUserService.GetByTaskId_UserID(taskResult.TaskID, currentUser.ID, isTaskWork ? taskResult.TaskWorkID : null);

                taskResult.TaskUserID = taskUserModel.ID;

                #region Validate

                if (taskWorkModel == null && isTaskWork)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }

                if (taskModel == null && !isTaskWork)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }

                if (!isTaskWork && (taskModel.Status == (int)TaskConstants.Statuses.Completed || taskModel.Status == (int)TaskConstants.Statuses.PendingApproval))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }

                #endregion

                #region Upload task file
                List<IFormFile> files = Request.Form.Files.ToList();

                List<TaskFileModel> taskFiles = new List<TaskFileModel>();
                //if (files.Count() > 0)
                //{
                //    DateTime dateTimeNow = DateTime.Now;

                //    int year = dateTimeNow.Year;
                //    int month = dateTimeNow.Month;
                //    int day = dateTimeNow.Day;
                //    string folder = "";
                //    Tuple<string, string> file = null;

                //    for (int i = 0; i < files.Count(); i++)
                //    {
                //        folder = PathConstant.Task.File.Replace("{0}", taskWorkModel.TaskID);

                //        file = FileUtil.SaveFileImage(files[i], _iWebHostEnvironment.WebRootPath, folder);

                //        if (file != null)
                //        {
                //            taskFiles.Add(new TaskFileModel
                //            {
                //                ID = Guid.NewGuid().ToString(),
                //                TaskID = taskResult.TaskID,
                //                TaskWorkID = taskWorkModel.ID,
                //                File = file.Item1,
                //                FileName = file.Item2,
                //                Size = FileUtil.GetSizeMB(files[i]),
                //                Extension = FileUtil.GetExtension(files[i]),
                //                IsResult = true,
                //                CreatedBy = CurrentUser.UserID,

                //            });
                //        }
                //    }

                if (files.Count() > 0)
                {

                    try
                    {
                        //string extensionFile = "";

                        //for (int i = 0; i < files.Count(); i++)
                        //{
                        //    extensionFile = Path.GetExtension(files[i].FileName);

                        //    if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionFile) != null)
                        //    {
                        //        if (!FileUtil.CheckSizeImage(files[i]))
                        //        {
                        //            string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                        //            return ResponseServerExtension.Failure(this, message: message);
                        //        }
                        //    }
                        //    else if (Constants.EXTENSION_FILE_SOUNDS.FirstOrDefault(p => p == extensionFile) != null)
                        //    {
                        //        if (!FileUtil.CheckSizeSound(files[i]))
                        //        {
                        //            string message = CheckDataMessageConstants.Global.FILE_SOUND_SIZE_MB_INVALID();

                        //            return ResponseServerExtension.Failure(this, message: message);
                        //        }
                        //    }
                        //    else if (Constants.EXTENSION_FILE_VIDEOS.FirstOrDefault(p => p == extensionFile) != null)
                        //    {
                        //        if (!FileUtil.CheckSizeVideo(files[i]))
                        //        {
                        //            string message = CheckDataMessageConstants.Global.FILE_VIDEO_SIZE_MB_INVALID();

                        //            return ResponseServerExtension.Failure(this, message: message);
                        //        }
                        //    }
                        //    else if (Constants.EXTENSION_FILE_DOCUMENTS.FirstOrDefault(p => p == extensionFile) != null)
                        //    {
                        //        if (!FileUtil.CheckSizeDocument(files[i]))
                        //        {
                        //            string message = CheckDataMessageConstants.Global.FILE_DOCUMENT_SIZE_MB_INVALID();

                        //            return ResponseServerExtension.Failure(this, message: message);
                        //        }
                        //    }
                        //    else
                        //    {
                        //        string message = CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_INVALID();

                        //        return ResponseServerExtension.Failure(this, message: message);
                        //    }
                        //}

                        DateTime dateTimeNow = DateTime.Now;

                        int year = dateTimeNow.Year;
                        int month = dateTimeNow.Month;
                        int day = dateTimeNow.Day;
                        string folder = "";

                        ResponseUploadFileModel responseUploadFile = null;
                        UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();

                        for (int i = 0; i < files.Count(); i++)
                        {

                            folder = PathConstant.Task.File.Replace("{0}", taskModel.ID);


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
                                    TaskID = taskModel.ID,
                                    TaskWorkID = isTaskWork ? taskWorkModel?.ID : null,
                                    File = responseUploadFile.Data.Path,
                                    FileName = responseUploadFile.Data.Name,
                                    Size = FileUtil.GetSizeMB(files[i]),
                                    Extension = FileUtil.GetExtension(files[i]),
                                    CreatedBy = CurrentUser.UserID,
                                    Type = (int)FileUtil.GetFileType(FileUtil.GetExtension(files[i])),
                                    IsShare = false,
                                    IsResult = true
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


                #endregion


                int checkCountTaskWork = isTaskWork ? 0 : _iCore2Context.Query<int>(@"select count(id) from TaskWorks where ISNULL(IsDeleted,0)= 0 and TaskID = @TaskID ",
                    new { TaskID = taskResult.TaskID }).FirstOrDefault();

                int CountTaskWorkFromDepartment = _iCore2Context.Query<int>(@"select count(1) from TaskUsers where TaskID = @TaskID and FromDepartment = 1 and ID != @ID and DepartmentID = @DepartmentID ", new
                {
                    TaskID = taskResult.TaskID,
                    ID = taskUserModel.ID,
                    DepartmentID = taskUserModel.DepartmentID

                }).FirstOrDefault();

                bool checkUserCompleteTaskWork = !isTaskWork || _iCore2Context.Query<int>(@"
                    select count(1) from TaskUsers where [Status] != 2 and TaskID = @TaskID and TaskWorkID = @TaskWorkID and UserID != @UserID ", new
                {
                    TaskID = taskResult.TaskID,
                    UserID = currentUser.ID,
                    TaskWorkID = taskResult.TaskWorkID
                }).FirstOrDefault() > 0;

                bool checkCountTaskWorkFromDepartment = isTaskWork ? (CountTaskWorkFromDepartment == 0 || _iCore2Context.Query<int>(@"select count(1) from TaskUsers where [Status] != 2 and TaskID = @TaskID and FromDepartment = 1 and ID != @ID and DepartmentID = @DepartmentID ", new
                {
                    TaskID = taskResult.TaskID,
                    ID = taskUserModel.ID,
                    DepartmentID = taskUserModel.DepartmentID
                }).FirstOrDefault() > 0) : true;

                bool checkCompleteTaskWork = (isTaskWork && checkCountTaskWork != 0) || _iCore2Context.Execute(@"
                    select 1 from TaskWorks A
                    join TaskUsers B on B.TaskWorkID = A.ID 
                    where 
                    A.TaskID = @TaskID 
                    and A.Status = 4 
                    and B.UserID = @UserID", new { TaskID = taskModel.ID, UserID = currentUser.ID }) > 0;

                //bool checkAllUsersSeekApproval = isTaskWork || _iCore2Context.Query<int>(@"
                //    select count(1) from TaskUsers where Status != 2 and TaskID = @TaskID and UserID is not null and TaskWorkID is null and UserID != @UserID ", new { TaskID = taskModel.ID, UserID = currentUser.ID }).FirstOrDefault() > 0;

                bool checkAllUsersSeekApproval = _iCore2Context.Query<int>(@"
                    select count(1) from TaskUsers where Status != 2 and TaskID = @TaskID and ID != @ID ",
                    new { TaskID = taskModel.ID, ID = taskUserModel.ID }).FirstOrDefault() > 0;

                bool isHadUserCheck = _iCore2Context.Query<int>(@"select 1 from TaskUserChecks where TaskID = @TaskID", new { TaskID = taskModel.ID }).FirstOrDefault() > 0;

                //Kiểm tra người giao có phải giám đốc k
                bool isDirectorCreate = _iTaskDepartmentService.CheckIsDirect(taskModel.CreatedBy);

                #region Create History

                TaskHistoryModel taskHistoryModel = new TaskHistoryModel();

                string RoleName = _iRoleService.GetRoleNameByUserID(currentUser.ID);

                taskHistoryModel.TaskID = taskModel.ID;
                taskHistoryModel.Status = (int)TaskConstants.Statuses.PendingApproval;
                taskHistoryModel.TaskName = !isTaskWork ? taskModel.Name : null;
                taskHistoryModel.UserID = currentUser.ID;
                taskHistoryModel.FullName = currentUser.FullName;
                taskHistoryModel.StatusDetail = isTaskWork ? (!checkUserCompleteTaskWork ? (int)TaskConstants.Statuses.PendingApproval : null) : (!checkAllUsersSeekApproval ? (int)TaskConstants.Statuses.PendingApproval : null);
                taskHistoryModel.TaskWorkName = isTaskWork ? taskWorkModel.Name : null;
                taskHistoryModel.TaskWorkID = isTaskWork ? taskWorkModel.ID : null;
                taskHistoryModel.RoleID = _iRoleService.GetRoleIDByUserID(currentUser.ID);
                taskHistoryModel.RoleName = RoleName;
                taskHistoryModel.Content = LanguageService.TranslateFile(isTaskWork ? LanguageConstants.KeyFiles.TaskHistories.ContentSeekApprovelTaskWork : LanguageConstants.KeyFiles.TaskHistories.ContentSeekApprovelTask, headerLanguage);


                #endregion

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        taskResult.CreatedBy = currentUser.ID;

                        taskResult.IsLate = DateTime.Now > (isTaskWork ? taskWorkModel.ToTime : taskModel.ToTime) ? true : false;

                        string executeTaskResult = _itaskResultService.Create(taskResult, iDBTransaction);

                        string executeTaskHistory = _iTaskHistoryService.Create(taskHistoryModel, iDBTransaction);

                        bool executeTaskFile = files.Count() > 0 ? _iTaskFileService.CreateBatch(taskFiles, iDBTransaction, executeTaskResult) : true;

                        bool executeTaskWork = checkUserCompleteTaskWork || _iTaskWorkService.SeekApprove(taskWorkModel.ID, currentUser.ID, taskWorkModel.IsCreateForMe ? (int)TaskConstants.Statuses.Completed : (int)TaskConstants.Statuses.PendingApproval, taskLevelModel.Level, iDBTransaction);

                        //bool excuteUpdateTaskUserFromDepartment = checkCountTaskWorkFromDepartment || _iTaskUserService.UpdateTaskUserFromDepartment(taskUserModel.DepartmentID, taskModel.ID, iDBTransaction);

                        bool executeUpdateTaskUserStatus = checkCompleteTaskWork || _iTaskUserService.SeekApproval(taskUserModel.ID, iDBTransaction);

                        //bool executeUpdateTaskStatus = !(!isDirectorCreate && isHadUserCheck) ? (checkAllUsersSeekApproval || _iTaskService.UpdateTaskStatus(taskModel.ID, (int)TaskConstants.Statuses.PendingApproval, iDBTransaction)) : true;

                        bool executeUpdateTaskStatus = (checkAllUsersSeekApproval || _iTaskService.UpdateTaskStatus(taskModel.ID, (int)TaskConstants.Statuses.PendingApproval, iDBTransaction));

                        if (executeUpdateTaskUserStatus && executeTaskFile && !string.IsNullOrEmpty(executeTaskHistory) && !string.IsNullOrEmpty(executeTaskResult) /*&& excuteUpdateTaskUserFromDepartment*/)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.SeekApprovalFailure, headerLanguage));
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.SeekApprovalFailure, headerLanguage));
                    }
                }

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.Task, ActionConstants.Create), LogActionConstants.Content.Task.Create(currentUser.ID, taskModel.ID), DateTime.Now, HttpContext, null);

                #region Push Notifications
                string roleName = _iRoleService.GetRoleNameByUserID(CurrentUser.UserID);

                //Type 1: Giao việc, 2: Nhận việc, 3: Kiểm duyệt
                var metaData = new
                {
                    Status = _iCore2Context.Query<string>(@"select [Status] from tasks where ID = @ID", new { ID = taskResult.TaskID }).FirstOrDefault(),
                    Type = 1
                };

                List<TaskUserModel> taskUsers = _iTaskUserService.GetByTaskId(taskResult.TaskID, isTaskWork).ToList();

                List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();

                List<string> listDepartmentIDs = taskUsers.Where(t => !t.Type).Select(t => t.DepartmentID).Distinct().ToList();

                List<string> listUserIDs = taskUsers.Where(t => t.Type).Select(t => t.UserID).Distinct().ToList();

                List<string> listUser = new List<string>();

                TaskUserCheckModel taskUserCheckModel = _iTaskUserCheckServices.GetByTaskID(taskResult.TaskID);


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
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskSeekApprovalTitle, headerLanguage).Replace("{0}", isTaskWork ? "đầu việc" : "công việc"),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskSeekApproval, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{currentUser.FullName}").Replace("{2}", isTaskWork ? "đầu việc" : "công việc").Replace("{3}", isTaskWork ? $"{taskWorkModel.Name}" : $"{taskModel.Name}"),
                            Type = (int)NotificationsConstants.Type.Task,
                            RefID = taskModel.ID,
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
                        Status = _iCore2Context.Query<string>(@"select [Status] from tasks where ID = @ID", new { ID = taskResult.TaskID }).FirstOrDefault(),
                        Type = 3
                    };

                    string notiID = Guid.NewGuid().ToString();
                    NotificationCreateJS objNoti = new NotificationCreateJS
                    {
                        ID = notiID,
                        Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskSeekApprovalTitle, headerLanguage).Replace("{0}", isTaskWork ? "đầu việc" : "công việc"),
                        Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskSeekApproval, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{currentUser.FullName}").Replace("{2}", isTaskWork ? "đầu việc" : "công việc").Replace("{3}", isTaskWork ? $"{taskWorkModel.Name}" : $"{taskModel.Name}"),
                        Type = (int)NotificationsConstants.Type.Task,
                        RefID = taskModel.ID,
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

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.SeekApprovalSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Duyệt công việc
        /// </summary>
        [HttpPost("ConfirmTask")]
        [Authorize(FunctionConstants.Task, ActionConstants.View)]
        public IActionResult ConfirmTask(ConfirmTask confirmTask)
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

                IEnumerable<TaskWorkModel> taskWork = _iTaskWorkService.GetByTaskID(confirmTask.TaskID);

                List<TaskResult> taskResult = _itaskResultService.GetPendingByTaskId(confirmTask.TaskID, false).ToList();

                SystemConfigModel systemConfig = _iSystemConfigServices.Get();

                if (task == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }

                // if (task.Status != (int)TaskConstants.Statuses.PendingApproval)
                // {
                //     return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                // }

                if (systemConfig.IsPercentReturnTask && confirmTask.Status == (int)TaskResultConstants.Statuses.Return)
                {
                    float checkPercentTask = _iSystemConfigServices.GetPercentTask(confirmTask.TaskID);
                    if (checkPercentTask < systemConfig.PercentReturnTask)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CheckPercentTimeTask, headerLanguage), data: resultJs);
                    }
                }

                var sqlGetTaskWorkReturn = new StringBuilder(@"select TaskWorkID from TaskResult where TaskID = @TaskID and TaskWorkID is not null and ").AppendLine(@" ID IN (" +
                string.Join(",", confirmTask.TaskRejects.Select(t => $"'{t.ID}'")) + ");");

                var sqlGetTaskUsersReturn = new StringBuilder(@"select TaskUserID from TaskResult where TaskID = @TaskID and ").AppendLine(@" ID IN (" +
                string.Join(",", confirmTask.TaskRejects.Select(t => $"'{t.ID}'")) + ");");

                //var sqlGetTaskUsersReturn = new StringBuilder(
                //    "select distinct UserID from TaskUsers where UserID in (select distinct CreatedBy from TaskResult where ").AppendLine(@" ID IN (" + string.Join(",", confirmTask.TaskRejects.Select(t => $"'{t.ID}'")) + ") )");

                IEnumerable<string> lstTaskWorkID = Enumerable.Empty<string>();
                List<string> lstUserID = new List<string>();

                List<string> listTaskWorkIDReject = new List<string>();

                if (confirmTask.TaskRejects.Count() > 0)
                {
                    lstTaskWorkID = _iCore2Context.Query<string>(sqlGetTaskWorkReturn.ToString(), new { TaskID = confirmTask.TaskID });

                    lstUserID = _iCore2Context.Query<string>(sqlGetTaskUsersReturn.ToString(), new { TaskID = confirmTask.TaskID }).ToList();

                    var rejectIds = confirmTask.TaskRejects.Select(x => x.ID).Distinct().ToList();

                    if (rejectIds.Count > 0)
                    {
                        var sql = @"
                            SELECT tu.ID
                            FROM TaskUsers AS tu
                            WHERE tu.[Type] = 0
                              AND tu.TaskID = @TaskID
                              AND ISNULL(tu.IsDeleted, 0) = 0
                              AND EXISTS (
                                  SELECT 1
                                  FROM TaskUsers AS tu2
                                  INNER JOIN TaskResult AS tr
                                      ON tr.TaskUserID = tu2.ID
                                  WHERE tu2.DepartmentID = tu.DepartmentID
                                    AND tr.ID IN @RejectIds
                                    AND tu2.FromDepartment = 1
                                    AND ISNULL(tu2.IsDeleted, 0) = 0
                              );
                        ";

                        var moreUserIds = _iCore2Context.Query<string>(sql, new
                        {
                            RejectIds = rejectIds,
                            TaskID = confirmTask.TaskID
                        }).ToList();

                        if (moreUserIds.Count > 0)
                        {
                            lstUserID.AddRange(moreUserIds);
                        }

                        listTaskWorkIDReject = _iCore2Context.Query<string>(
                            @"select TaskWorkID from TaskResult where TaskID = @TaskID and ID in @RejectIds",
                             new
                             {
                                 RejectIds = rejectIds,
                                 TaskID = confirmTask.TaskID
                             }).ToList();

                    }
                }

                bool isUpdateTaskResultExist = false;

                int countResultNeedConfirm = _iCore2Context.Query<int>(@"select count(1) from TaskResult where status = 0 and TaskID = @TaskID", new { TaskID = confirmTask.TaskID }).FirstOrDefault();

                if (confirmTask.TaskRejects.Count() == countResultNeedConfirm)
                {
                    isUpdateTaskResultExist = false;
                }
                else
                {
                    isUpdateTaskResultExist = true;
                }

                bool isCheckTaskWork = lstTaskWorkID.Count() > 0;

                bool isTaskForDepartment = _iCore2Context.Query<int>(@"select 1 from TaskUsers where FromDepartment = 1 and TaskID = @TaskID", new { TaskID = confirmTask.TaskID }).FirstOrDefault() > 0;

                #region Create Task Confirm

                List<TaskConfirmModel> taskConfirmModel = new List<TaskConfirmModel>();

                if (taskResult.Select(tr => tr.Status == (int)TaskResultConstants.Statuses.Pending).Count() > 0)
                {
                    for (int i = 0; i < taskResult.Count(); i++)
                    {
                        // Kiểm tra xem TaskResult có phải là TaskRejects không
                        var taskReject = confirmTask.TaskRejects.FirstOrDefault(reject => reject.ID == taskResult.ToList()[i].ID && taskResult.ToList()[i].Status == 0);
                        bool isRejected = taskReject != null;

                        // Nếu bị reject, lấy ConfirmContent từ reason của TaskReject
                        taskConfirmModel.Add(new TaskConfirmModel
                        {
                            ID = Guid.NewGuid().ToString(),
                            TaskID = confirmTask.TaskID,
                            TaskWorkID = null,
                            TaskResultID = taskResult.ToList()[i].ID,
                            ConfirmContent = isRejected ? taskReject.Reason : confirmTask.ConfirmContent, // Nếu bị reject, dùng reason làm ConfirmContent
                            ConfirmDate = DateTime.Now,
                            ConfirmBy = currentUser.ID,
                            Status = isRejected ? (int)TaskResultConstants.Statuses.Return : (confirmTask.TaskRejects.Count() > 0 ? (int)TaskResultConstants.Statuses.Completed : confirmTask.Status)
                        });
                    }
                }

                #endregion



                //Kiểm tra xem có kiểm duyệt không
                bool isHadUserCheck = _iCore2Context.Query<int>(@"select 1 from TaskUserChecks where TaskID = @TaskID", new { TaskID = task.ID }).FirstOrDefault() > 0;
                //Kiểm tra xem user login có phải người kiểm duyệt không
                bool isUserCheck = _iTaskUserCheckServices.CheckExists(confirmTask.TaskID, currentUser.ID);

                bool checkAllUserCheckHasCheck = _iCore2Context.Query<int>(@"
                    select count(1) from TaskUserChecks where TaskID = @TaskID and UserID != @UserID and Status = 0",
                     new { TaskID = confirmTask.TaskID, UserID = currentUser.ID }).FirstOrDefault() > 0;

                //Kiểm tra người giao có phải giám đốc k
                bool isDirectorCreate = _iTaskDepartmentService.CheckIsDirect(task.CreatedBy);

                int newStatus = confirmTask.Status == (int)TaskResultConstants.Statuses.Return
                            ? (int)TaskConstants.Statuses.InProgress
                            : (int)TaskConstants.Statuses.Completed;
                #region Create History

                TaskHistoryModel taskHistoryModel = new TaskHistoryModel();

                taskHistoryModel.TaskID = task.ID;
                taskHistoryModel.Status = (confirmTask.Status == (int)TaskResultConstants.Statuses.Return) ? (int)TaskConstants.Statuses.InProgress : (int)TaskConstants.Statuses.Completed;
                taskHistoryModel.UserID = currentUser.ID;
                taskHistoryModel.FullName = currentUser.FullName;
                taskHistoryModel.StatusDetail = newStatus;
                taskHistoryModel.TaskName = task.Name;
                taskHistoryModel.RoleID = _iRoleService.GetRoleIDByUserID(currentUser.ID);
                taskHistoryModel.RoleName = _iRoleService.GetRoleNameByUserID(currentUser.ID);
                taskHistoryModel.Content = LanguageService.TranslateFile((confirmTask.Status == (int)TaskResultConstants.Statuses.Return) ? LanguageConstants.KeyFiles.TaskHistories.ContentConfirmTaskReturn : (confirmTask.Status == (int)TaskResultConstants.Statuses.Completed) ? LanguageConstants.KeyFiles.TaskHistories.ContentConfirmTaskOK : LanguageConstants.KeyFiles.TaskHistories.ContentConfirmTaskNotOK, headerLanguage);

                #endregion

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        confirmTask.ConfirmBy = currentUser.ID;

                        bool executeUpdateTaskUserCheck = !isUserCheck || _iTaskUserCheckServices.UpdateStatus(confirmTask.TaskID, currentUser.ID, confirmTask.Status, iDBTransaction);

                        bool executeReturnTaskResult = confirmTask?.Status != (int)TaskResultConstants.Statuses.Return || _itaskResultService.ReturnTaskResult(confirmTask, iDBTransaction);

                        bool notNeedUpdateTaskResult = ((!isDirectorCreate && isHadUserCheck && !isUserCheck) || (isDirectorCreate && isHadUserCheck && isUserCheck)) || !isUpdateTaskResultExist;

                        bool executeTaskResult = notNeedUpdateTaskResult || _itaskResultService.UpdateTaskResult(confirmTask, iDBTransaction);

                        bool executeTaskWork = isCheckTaskWork ? _iTaskWorkService.UpdateAfterReturn(lstTaskWorkID, confirmTask.TaskID, iDBTransaction) :
                            taskWork.Count() > 0 ?
                            _iTaskWorkService.UpdateStatus(confirmTask.TaskID, confirmTask.Status == (int)TaskResultConstants.Statuses.Return ? (int)TaskConstants.Statuses.InProgress : (int)TaskConstants.Statuses.Completed, iDBTransaction) : true;

                        bool executeTaskConfirm = _iTaskConfirmServices.CreateBatch(taskConfirmModel, iDBTransaction);

                        bool executeTask = (!isDirectorCreate && isHadUserCheck)
                            ? (!isUserCheck
                                || _iTaskService.UpdateTaskStatus(task.ID, newStatus, iDBTransaction))
                            : (isUserCheck
                               || _iTaskService.UpdateTaskStatus(task.ID, newStatus, iDBTransaction));

                        bool excuteUpdateCurrentLevelConfirm = false;

                        if (listTaskWorkIDReject.Count > 0)
                        {
                            foreach (var item in listTaskWorkIDReject)
                            {
                                // Nếu trả lại thì cập nhật level của taskwork về null
                                excuteUpdateCurrentLevelConfirm = _iTaskWorkService.UpdateCurrentconfirm(item, null, iDBTransaction);
                            }
                        }

                        bool excuteTask_UserCheck = (isUserCheck && (isDirectorCreate || isTaskForDepartment)) ? (checkAllUserCheckHasCheck || _iTaskService.UpdateTaskStatus(confirmTask.TaskID, (int)TaskConstants.Statuses.PendingApproval, iDBTransaction)) : true;

                        bool excuteTaskUser = !(confirmTask.Status == (int)TaskResultConstants.Statuses.Return) || _iTaskUserService.UpdateAfterReturn(task.ID, lstUserID, iDBTransaction);

                        string executeTaskHistory = _iTaskHistoryService.Create(taskHistoryModel, iDBTransaction);

                        bool executeTaskReturn = !(confirmTask.Status == (int)TaskResultConstants.Statuses.Return && task.Status == (int)TaskConstants.Statuses.PendingApproval) || _iTaskService.UpdateTaskStatus(task.ID, (int)TaskConstants.Statuses.InProgress, iDBTransaction);

                        if (!string.IsNullOrEmpty(executeTaskHistory) && executeTask && executeReturnTaskResult && executeTaskResult && excuteTaskUser && executeTaskWork && executeTaskConfirm && excuteTask_UserCheck && executeTaskReturn)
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

                #region Push Notifications
                string roleName = _iRoleService.GetRoleNameByUserID(CurrentUser.UserID);

                //Type 1: Giao việc, 2: Nhận việc, 3: Kiểm duyệt
                var metaData = new
                {
                    Status = _iCore2Context.Query<string>(@"select [Status] from tasks where ID = @ID", new { ID = confirmTask.TaskID }).FirstOrDefault(),
                    Type = 2
                };

                List<TaskUserModel> taskUsers = _iTaskUserService.GetByTaskId(confirmTask.TaskID, false).ToList();

                List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();

                TaskUserCheckModel taskUserCheckModel = _iTaskUserCheckServices.GetByTaskID(confirmTask.TaskID);

                List<string> listDepartmentIDs = taskUsers.Where(t => !t.Type).Select(t => t.DepartmentID).Distinct().ToList();

                List<string> listUser = new List<string>();

                foreach (var item in listDepartmentIDs)
                {
                    List<string> userIds = _iTaskDepartmentService.GetListIDLeadOfDepartment(item);

                    foreach (var x in userIds)
                    {
                        listUser.Add(x);
                    }
                }

                foreach (var item in taskUsers)
                {
                    if (item.UserID != null)
                    {
                        listUser.Add(item.UserID);
                    }
                }

                string nameStatus = confirmTask.Status == (int)TaskResultConstants.Statuses.Return ? "Trả lại" : confirmTask.Status == (int)TaskResultConstants.Statuses.Completed ? "Duyệt" : "Không duyệt";

                if (listUser.Count > 0)
                {
                    foreach (var item in listUser)
                    {
                        string notiID = Guid.NewGuid().ToString();
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskConfirmTitle, headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskConfirm, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{currentUser.FullName}").Replace("{2}", $"{nameStatus}").Replace("{3}", $"{task.Name}"),
                            Type = (int)NotificationsConstants.Type.Task,
                            RefID = confirmTask.TaskID,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = item,
                            UniqueKey = FunctionConstants.Task,
                            MetaData = JsonConvert.SerializeObject(metaData)
                        };

                        notificationCreateJS.Add(objNoti);

                        object objSendNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskConfirmTitle, headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskConfirm, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{currentUser.FullName}").Replace("{2}", $"{nameStatus}").Replace("{3}", $"{task.Name}"),
                            Type = (int)NotificationsConstants.Type.Task,
                            RefID = confirmTask.TaskID,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = item,
                            UniqueKey = FunctionConstants.Task,
                            MetaData = JsonConvert.SerializeObject(metaData)
                        };

                        _iSignalRHelperService.SendSingleNotification(item, objSendNoti);
                    }
                }

                if (taskUserCheckModel != null)
                {
                    var metaDataCheck = new
                    {
                        Status = _iCore2Context.Query<string>(@"select [Status] from tasks where ID = @ID", new { ID = task.ID }).FirstOrDefault(),
                        Type = 3
                    };

                    string notiID = Guid.NewGuid().ToString();
                    NotificationCreateJS objNoti = new NotificationCreateJS
                    {
                        ID = notiID,
                        Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskConfirmTitle, headerLanguage),
                        Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskConfirm, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{currentUser.FullName}").Replace("{2}", $"{nameStatus}").Replace("{3}", $"{task.Name}"),
                        Type = (int)NotificationsConstants.Type.Task,
                        RefID = confirmTask.TaskID,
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

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.ConfirmTaskSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Chat công việc
        /// </summary>
        [HttpPost("ChatTask")]
        [Authorize(FunctionConstants.Task, ActionConstants.View)]
        public IActionResult ChatTask(TaskChatJS taskChatJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();


                //Làm trước trường hợp giao đích danh nhận việc
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                //TaskResult taskResult = _itaskResultService.Get(confirmTask.ID);

                TaskModel task = _iTaskService.Get(taskChatJS.TaskID);

                if (task == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }

                string userID = CurrentUser.UserID;

                TaskChatModel taskChat = new TaskChatModel
                {
                    ID = Guid.NewGuid().ToString(),
                    TaskID = taskChatJS.TaskID,
                    Content = taskChatJS.Content,
                    FromUserID = userID,
                    ToUserID = taskChatJS.ReplyToID,
                    ReplyToID = taskChatJS.ReplyToID,
                    CreatedDate = DateTime.Now,

                };

                taskChat.Avatar = _iStaffService.GetAvatarByUserID(userID);
                taskChat.FullName = _iUserService.Get(userID).FullName;
                taskChat.RoleName = _iRoleService.GetRoleNameByUserID(userID);

                string executeTaskChat = _iTaskChatService.Create(taskChat);

                if (!string.IsNullOrEmpty(executeTaskChat))
                {
                    List<string> listUserID = _iTaskUserService.GetUserIDByTaskID(taskChat.TaskID).ToList();

                    listUserID.Add(task.CreatedBy);

                    if (!listUserID.Contains(userID))
                    {
                        listUserID.Add(userID);
                    }
                    // Gửi thông báo đến người nhận chat
                    _iSignalRHelperService.SendMessageToList(listUserID, taskChat);
                }
                else
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.ChatTaskFailure, headerLanguage), data: resultJs);
                }


                //using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                //{
                //    try
                //    {


                //        if (!string.IsNullOrEmpty(executeTaskChat))
                //        {
                //            iDBTransaction.Commit();
                //        }
                //        else
                //        {
                //            iDBTransaction.Rollback();
                //            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.ConfirmTaskFailure, headerLanguage), data: resultJs);
                //        }
                //    }
                //    catch
                //    {
                //        iDBTransaction.Rollback();
                //        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.ConfirmTaskFailure, headerLanguage), data: resultJs);
                //    }
                //}

                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.Task, ActionConstants.Confirm), LogActionConstants.Content.Task.Delete(userID, task.ID), DateTime.Now, HttpContext, null);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.ChatTaskSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Xem chat công việc
        /// </summary>
        [HttpGet("SeenTaskChat")]
        [Authorize(FunctionConstants.Task, ActionConstants.View)]
        public IActionResult SeenTaskChat(string chatID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();


                //Làm trước trường hợp giao đích danh nhận việc
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                //TaskResult taskResult = _itaskResultService.Get(confirmTask.ID);

                TaskChatModel taskChatModel = _iTaskChatService.Get(chatID);

                if (taskChatModel == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }

                string userID = CurrentUser.UserID;

                List<SeenChatModel> seenBy = new List<SeenChatModel>();

                if (!string.IsNullOrEmpty(taskChatModel.SeenBy))
                    seenBy = JsonConvert.DeserializeObject<List<SeenChatModel>>(taskChatModel.SeenBy);

                SeenChatModel seenChatModel = new SeenChatModel
                {
                    UserID = userID,
                    Avatar = _iStaffService.GetAvatarByUserID(userID),
                    FullName = _iUserService.Get(userID).FullName,
                };


                if (!seenBy.Any(x => x.UserID == seenChatModel.UserID))
                {
                    seenBy.Add(seenChatModel);
                }
                else
                {
                    resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                    return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.SeenChatTaskSuccessfully, headerLanguage), data: resultJs);
                }


                taskChatModel.SeenBy = JsonConvert.SerializeObject(seenBy);

                bool executeSeenChat = _iTaskChatService.SeenChat(chatID, taskChatModel.SeenBy);

                if (executeSeenChat)
                {
                    List<string> listUserID = _iTaskUserService.GetUserIDByTaskID(taskChatModel.TaskID).ToList();

                    listUserID.Add(CurrentUser.UserID);

                    // Gửi thông báo đến người nhận chat
                    _iSignalRHelperService.SendMessageToList(listUserID, taskChatModel);
                }
                else
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.SeenChatTaskFailure, headerLanguage), data: resultJs);
                }


                _iLogActionService.SaveLog(userID, LogActionConstants.GenerateType(FunctionConstants.Task, ActionConstants.Confirm), LogActionConstants.Content.Task.Delete(userID, taskChatModel.TaskID), DateTime.Now, HttpContext, null);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.SeenChatTaskSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Xem lịch sử công việc
        /// </summary>
        [HttpGet("SeenTaskHistories")]
        [Authorize(FunctionConstants.Task, ActionConstants.View)]
        public IActionResult SeenTaskHistories(string historyID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();


                //Làm trước trường hợp giao đích danh nhận việc
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                //TaskResult taskResult = _itaskResultService.Get(confirmTask.ID);

                TaskHistoryModel taskHistoryModel = _iTaskHistoryService.Get(historyID);

                if (taskHistoryModel == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.NotExist, headerLanguage), data: resultJs);
                }

                string userID = CurrentUser.UserID;

                List<SeenChatModel> seenBy = new List<SeenChatModel>();

                if (!string.IsNullOrEmpty(taskHistoryModel.SeenBy))
                    seenBy = JsonConvert.DeserializeObject<List<SeenChatModel>>(taskHistoryModel.SeenBy);

                SeenChatModel seenChatModel = new SeenChatModel
                {
                    UserID = userID,
                    Avatar = _iStaffService.GetAvatarByUserID(userID),
                    FullName = _iUserService.Get(userID).FullName,
                };

                if (!seenBy.Any(x => x.UserID == seenChatModel.UserID))
                {
                    seenBy.Add(seenChatModel);
                }
                else
                {
                    resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                    return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.SeenTaskHistorySuccessfully, headerLanguage), data: resultJs);
                }

                taskHistoryModel.SeenBy = JsonConvert.SerializeObject(seenBy);

                bool executeSeenHistory = _iTaskHistoryService.SeenHistoty(historyID, taskHistoryModel.SeenBy);

                if (executeSeenHistory)
                {
                    List<string> listUserID = _iTaskUserService.GetUserIDByTaskID(taskHistoryModel.TaskID).ToList();

                    listUserID.Add(CurrentUser.UserID);

                    _iSignalRHelperService.SendHistoryToList(listUserID, taskHistoryModel);
                }
                else
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.SeenTaskHistoryFailure, headerLanguage), data: resultJs);
                }


                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.SeenChatTaskSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Xem chat công việc
        /// </summary>
        [HttpGet("GetUserInTask")]
        [Authorize(FunctionConstants.Task, ActionConstants.Add)]
        public IActionResult GetUserInTask(string taskID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                dynamic users = _iCore2Context.Query<dynamic>(@"select distinct UserID,DepartmentID 
                                                                            from TaskUsers
                                                                            where TaskID = @TaskID
                                                                            and isnull(IsDeleted,0) = 0 and [Type] = 1 and (FromDepartment != 1 OR FromDepartment is null)", new { TaskID = taskID });

                IEnumerable<string> departments = _iCore2Context.Query<string>(@"select distinct DepartmentID from TaskUsers
                                                                                where TaskID = @TaskID
                                                                                and isnull(IsDeleted,0) = 0 and [Type] = 0", new { TaskID = taskID });

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    users = users,
                    departments = departments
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
        /// Giao duyệt công việc
        /// </summary>
        [HttpGet("AssignedReview")]
        [Authorize(FunctionConstants.Task, ActionConstants.View)]
        public IActionResult AssignedReview(string taskID, string userID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                TaskModel task = _iTaskService.Get(taskID);

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excuteAssignedReview = _iTaskUserCheckServices.AssignedReview(taskID, userID, iDBTransaction);

                        if (excuteAssignedReview)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.ExtendTaskFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.ExtendTaskFailure, headerLanguage), data: resultJs);
                    }
                }

                #region Notifications

                string roleName = _iRoleService.GetRoleNameByUserID(CurrentUser.UserID);

                var metaDataCheck = new
                {
                    Status = _iCore2Context.Query<string>(@"select [Status] from tasks where ID = @ID", new { ID = task.ID }).FirstOrDefault(),
                    Type = 3
                };

                string notiID = Guid.NewGuid().ToString();
                List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                NotificationCreateJS objNoti = new NotificationCreateJS
                {
                    ID = notiID,
                    Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignCheckTitle, headerLanguage),
                    Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.TaskAssignCheck, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{task.Name}"),
                    Type = (int)NotificationsConstants.Type.Task,
                    RefID = task.ID,
                    Time = DateTime.Now,
                    From = CurrentUser.UserID,
                    To = userID,
                    UniqueKey = FunctionConstants.Task,
                    MetaData = JsonConvert.SerializeObject(metaDataCheck)
                };


                _iSignalRHelperService.SendSingleNotification(userID, objNoti);
                notificationCreateJS.Add(objNoti);

                _iNotificationService.CreateBatch(notificationCreateJS);

                #endregion

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.ExtendTaskSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
    }
}