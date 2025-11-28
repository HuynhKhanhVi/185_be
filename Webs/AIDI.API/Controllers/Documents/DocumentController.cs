using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.CloudCDNs;
using AIDI.Core.Extensions;
using AIDI.Core.Filters;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.DocumentService;
using AIDI.Core.Services.Folders;
using AIDI.Core.Services.Notifications;
using AIDI.Core.Services.Roles;
using AIDI.Core.Services.TaskDocumentFiles;
using AIDI.Core.Services.TaskDocumentHistories;
using AIDI.Core.Services.TaskDocuments;
using AIDI.Core.Services.Users;
using AIDI.Core.SignalR;
using AIDI.Core.Utils;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.CloudCDNs;
using AIDI.JS.Documents;
using AIDI.JS.Notifications;
using AIDI.JS.Tasks;
using AIDI.Model.Config;
using AIDI.Model.Databases.Documents;
using AIDI.Model.Databases.FileData;
using AIDI.Model.Databases.Files;
using AIDI.Model.Databases.TaskDocumentFile;
using AIDI.Model.Databases.TaskDocuments;
using AIDI.Model.Databases.TaskFiles;
using AIDI.Model.Databases.TaskHistories;
using AIDI.Model.Databases.TaskLevel;
using AIDI.Model.Databases.Tasks;
using AIDI.Model.Databases.TaskUsers;
using AIDI.Model.Databases.UrgencyLevel;
using AIDI.Model.Databases.Users;
using AIDI.Model.Systems.CloudCDNs;
using AIDI.Model.Systems.Staffs;
using AIDI.ViewModel.Staffs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Stripe.Issuing;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
namespace AIDI.API.Controllers.Tasks
{
    public class DocumentController : CMSController
    {
        private readonly ITaskDocumentService _iTaskDocumentService;
        private readonly ICore2Context _iCore2Context;
        private IFileService _iFileService;
        private readonly IRoleService _iRoleService;
        private IFileDataService _iFileDataService;
        private readonly ITaskDocumentFileService _iTaskDocumentFileService;
        private readonly ITaskDocumentHistoriesServices _iTaskDocumentHistoriesServices;
        private ICloudCDNUploadQueueService _iCloudCDNUploadQueueService;
        private ICloudCDNCreateQueueService _iCloudCDNCreateQueueService;
        private readonly IDocumentService _iDocumentService;
        private readonly IUserService _iUserService;
        private readonly ISignalRHelperService _iSignalRHelperService;
        private INotificationService _iNotificationService;
        public DocumentController(
            IHttpContextAccessor accessor,
            IUserService iUserService,
            ITaskDocumentService iTaskDocumentService,
            ICore2Context iCore2Context,
            IFileService iFileService,
            IFileDataService iFileDataService,
            ITaskDocumentHistoriesServices taskDocumentHistoriesServices,
            ICloudCDNUploadQueueService iCloudCDNUploadQueueService,
            ITaskDocumentFileService taskDocumentFileService,
            ICloudCDNCreateQueueService iCloudCDNCreateQueueService,
            IDocumentService iDocumentService,
            IRoleService roleService,
            ISignalRHelperService iSignalRHelperService,
            INotificationService iNotificationService

            ) : base(accessor)
        {
            _iTaskDocumentService = iTaskDocumentService;
            _iUserService = iUserService;
            _iCore2Context = iCore2Context;
            _iRoleService = roleService;
            _iFileService = iFileService;
            _iFileDataService = iFileDataService;
            _iCloudCDNUploadQueueService = iCloudCDNUploadQueueService;
            _iTaskDocumentFileService = taskDocumentFileService;
            _iCloudCDNCreateQueueService = iCloudCDNCreateQueueService;
            _iTaskDocumentHistoriesServices = taskDocumentHistoriesServices;
            _iDocumentService = iDocumentService;
            _iSignalRHelperService = iSignalRHelperService;
            _iNotificationService = iNotificationService;
        }

        [HttpGet("GetDocumentCategories")]
        [Authorize]
        public IActionResult GetDocumentCategories()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                IEnumerable<DispatchList> dispatchList = _iDocumentService.GetList();

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = dispatchList;

                return ResponseServerExtension.Success(this, message: "lấy data thành công", data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }


        [HttpGet("GetUrgencyLevel")]
        [Authorize]
        public IActionResult GetUrgencyLevel()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                IEnumerable<UrgencyLevelModel> urgencyLevels = _iDocumentService.GetUrgencyLevel();

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = urgencyLevels;

                return ResponseServerExtension.Success(this, message: "lấy data thành công", data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }


        /// <summary>
        /// Tạo vă bản nội bộ
        /// </summary>
        [HttpPost("Create")]
        [Authorize]
        [ValidateModel]
        public async Task<IActionResult> Create([FromForm] CreateInternalDocumentsJS createInternalDocuments)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string Id = Guid.NewGuid().ToString();

                InternalDocuments internalDocuments = new InternalDocuments
                {
                    ID = Id,
                    //DepartmentsID = createInternalDocuments.DepartmentsID,
                    FileName = createInternalDocuments.FileName,
                    DocumentId = createInternalDocuments.DocumentId,
                    DocumentNumber = createInternalDocuments.DocumentNumber,
                    Classification = createInternalDocuments.Classification,
                    UrgencyLevel = createInternalDocuments.UrgencyLevel,
                    RelatedDocuments = createInternalDocuments.RelatedDocuments,
                    ReplacedDocuments = createInternalDocuments.ReplacedDocuments,
                    Description = createInternalDocuments.Description,
                    Status = createInternalDocuments.Status


                };

                List<ProcessingDepartmentJS> processingDepartments = new List<ProcessingDepartmentJS>();

                if (!string.IsNullOrEmpty(createInternalDocuments.Departments))
                {
                    try
                    {
                        string departmentsJson = createInternalDocuments.Departments.Trim('"');
                        processingDepartments = JsonConvert.DeserializeObject<List<ProcessingDepartmentJS>>(departmentsJson);
                    }
                    catch (Exception ex)
                    {
                        return BadRequest(new { status = 400, message = "Departments không đúng định dạng", error = ex.Message });
                    }
                }

                List<IFormFile> files = Request.Form.Files.ToList();


                #region Upload file
                List<InternalDocumentsFiles> internalDocumentsFiles = new List<InternalDocumentsFiles>();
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

                            folder = PathConstant.Documents.File.Replace("{0}", Id);
                            //file = FileUtil.SaveFileImage(files[i], _iWebHostEnvironment.WebRootPath, folder);
                            uploadFileJS.File = files[i];
                            uploadFileJS.IsPrivate = true;
                            uploadFileJS.Folder = folder;
                            responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);

                            if (responseUploadFile.Status == 200)
                            {
                                internalDocumentsFiles.Add(new InternalDocumentsFiles
                                {
                                    ID = Guid.NewGuid().ToString(),
                                    InternalDocumentsID = Id,
                                    File = responseUploadFile.Data.Path,
                                    FileName = responseUploadFile.Data.Name,
                                    Size = FileUtil.GetSizeMB(files[i]),
                                    Extension = FileUtil.GetExtension(files[i]),
                                    CreatedBy = CurrentUser.UserID,
                                    Type = (int)FileUtil.GetFileType(FileUtil.GetExtension(files[i]))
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
                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        string _InternalDocumentsID = _iDocumentService.Create(internalDocuments, iDBTransaction);

                        bool execute = _iDocumentService.CreateFiles(internalDocumentsFiles, iDBTransaction);

                        bool insertDepartmentProcess = _iDocumentService.CreateBatch(processingDepartments, Id, iDBTransaction);

                        if (!string.IsNullOrEmpty(_InternalDocumentsID) && insertDepartmentProcess)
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



                return ResponseServerExtension.Success(this, message: "Thành công!", data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// </summary>
        [HttpPost("createSignature")]
        [Authorize]
        [ValidateModel]
        public async Task<IActionResult> CreateSignature([FromForm] CreateHandSignatureJS createHandSignatureJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string Id = Guid.NewGuid().ToString();

                List<IFormFile> files = Request.Form.Files.ToList();

                #region Upload file
                List<HandSignatureDocument> handSignatureDocument = new List<HandSignatureDocument>();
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
                            folder = PathConstant.Documents.File.Replace("{0}", Id);
                            uploadFileJS.File = files[i];
                            uploadFileJS.IsPrivate = false;
                            uploadFileJS.Folder = folder;
                            responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);

                            if (responseUploadFile.Status == 200)
                            {
                                handSignatureDocument.Add(new HandSignatureDocument
                                {
                                    ID = Guid.NewGuid().ToString(),
                                    SfaffID = createHandSignatureJS.StaffID,
                                    SignatureFile = responseUploadFile.Data.Path,
                                    SignatureFileName = responseUploadFile.Data.Name,
                                    Size = FileUtil.GetSizeMB(files[i]),
                                    Extension = FileUtil.GetExtension(files[i])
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

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool createSig = _iDocumentService.CreateSignature(handSignatureDocument, iDBTransaction);

                        if (createSig)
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

                return ResponseServerExtension.Success(this, message: "Thành công!", data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }


        [HttpGet("getSignature")]
        [Authorize]
        public IActionResult GetSignature()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                IEnumerable<HandSignatureDocument> dispatchList = _iDocumentService.GetListSig();

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = dispatchList;

                return ResponseServerExtension.Success(this, message: "lấy data thành công", data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("getPendingDocuments")]
        [Authorize(FunctionConstants.pendingIssuance, ActionConstants.View)]
        public IActionResult GetPendingDocuments(string tab, string searchKey, string orderBy)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                IEnumerable<TaskDocumentPendingModel> dispatchList = _iDocumentService.GetListPendingDocument(tab, searchKey, orderBy);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = dispatchList;

                return ResponseServerExtension.Success(this, message: "lấy data thành công", data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("getDocumentDetails")]
        [Authorize]
        public IActionResult GetDocumentDetails(string ID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                IEnumerable<TaskDocumentPendingModel> dispatchList = _iDocumentService.GetDocumentDetails(ID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = dispatchList;

                return ResponseServerExtension.Success(this, message: "lấy data thành công", data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpPost("saveSignedDocument")]
        [Authorize]
        public async Task<IActionResult> SaveSignedDocument([FromForm] SaveSignedDocumentJS saveSigned)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string id = !string.IsNullOrEmpty(saveSigned.ID) ? saveSigned.ID : Guid.NewGuid().ToString();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                Dictionary<string, string> errors = new Dictionary<string, string>();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                TaskDocumentModel taskDocumentModel = _iTaskDocumentService.Get(saveSigned.TaskDocumentID);

                DocumentHistories documentHistories = new DocumentHistories();

                string RoleName = _iRoleService.GetRoleName(currentUser.RoleID);

                documentHistories.TaskID = taskDocumentModel.TaskID;
                documentHistories.DocumentStatus = (int)TaskDocumentConstants.Statuses.Signed;
                documentHistories.UserID = currentUser.ID;
                documentHistories.FullName = currentUser.FullName;
                documentHistories.TaskName = "";
                documentHistories.RoleID = currentUser.RoleID;
                documentHistories.RoleName = RoleName;
                documentHistories.Type = (int)TaskHistoryContants.TypeTaskHistory.TaskCRUD;

                #region Validate
                #endregion

                #region Upload taskdocument file
                List<TaskDocumentFileModel> taskDocumentFiles = new List<TaskDocumentFileModel>();

                string signEncrypted = "";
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

                            uploadFileJS.File = files[i];
                            uploadFileJS.IsPrivate = true;
                            uploadFileJS.Folder = folder;

                            responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);

                            if (responseUploadFile.Status == 200)
                            {
                                string metaData = responseUploadFile.Data.MetaData;

                                SignModel staffSign = null;

                                if (!string.IsNullOrEmpty(metaData))
                                {
                                    try
                                    {
                                        staffSign = JsonConvert.DeserializeObject<SignModel>(metaData);

                                        signEncrypted = staffSign.Encrypted;

                                        responseUploadFile.Data.Path = staffSign.Path;
                                    }
                                    catch { }
                                }

                                taskDocumentFiles.Add(new TaskDocumentFileModel
                                {
                                    ID = Guid.NewGuid().ToString(),
                                    TaskID = saveSigned.TaskID,
                                    TaskDocumentID = saveSigned.TaskDocumentID,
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
                                return ResponseServerExtension.Failure(
                                    this,
                                    message: responseUploadFile.Message
                                        ?? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.UploadFileFailure, headerLanguage),
                                    data: resultJs
                                );
                            }
                        }
                    }
                    catch
                    {
                        return ResponseServerExtension.Failure(
                            this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.CreateFailure, headerLanguage),
                            data: resultJs
                        );
                    }
                }
                #endregion

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excuteCreateFiles = _iTaskDocumentFileService.SaveDocumentSigned(taskDocumentFiles, iDBTransaction);

                        bool updateDocument = _iDocumentService.UpdateDocument(saveSigned.TaskDocumentID, iDBTransaction);

                        string excuteCreateHistory = _iTaskDocumentHistoriesServices.CreateDocumentHistories(documentHistories, saveSigned.TaskDocumentID, iDBTransaction);

                        if (excuteCreateFiles && updateDocument)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(
                                this,
                                message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateFailure, headerLanguage)
                            );
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(
                            this,
                            message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateDocumentFailure, headerLanguage)
                        );
                    }

                    // Corrected the type of the variable to List<string> instead of using it as a type
                    List<string> UserID = _iCore2Context.Query<string>("SELECT UC.UserID FROM UserConcurrentlies UC JOIN Roles R ON UC.RoleID = R.ID AND R.IsDirector = 1", new
                    {
                        // No parameters are passed in this query
                    }).ToList();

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
                        new { ID = saveSigned.TaskDocumentID }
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
                    foreach (var item in UserID)
                    {
                        listUserID.Remove(item);
                    }
                    TaskDocumentModel taskDocument = _iTaskDocumentService.Get(saveSigned.TaskDocumentID);
                    string contentNoti = $"Giám đốc đã ký ban hành {taskDocument.Name}";

                    List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                    
                    foreach (var item in listUserID )
                    {
                        string notiID = Guid.NewGuid().ToString();
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.DocumentPendings, headerLanguage),
                            Content = contentNoti,
                            Type = (int)NotificationsConstants.Type.Documents,
                            RefID = saveSigned.TaskDocumentID,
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
                            Content = contentNoti,
                            Type = (int)NotificationsConstants.Type.Documents,
                            RefID = saveSigned.TaskDocumentID,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = FunctionConstants.pendingIssuance
                        };

                        // ✅ Gửi thông báo đến tất cả user thuộc các phòng ban xử lý
                        _iSignalRHelperService.SendSingleNotification(item, objSendNoti);
                    }
                    

                    _iNotificationService.CreateBatch(notificationCreateJS);


                    resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                    resultJs.data = id;

                    return ResponseServerExtension.Success(
                        this,
                        message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateDocumentSuccessfully, headerLanguage),
                        data: resultJs
                    );
                }

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("getDocumentCount")]
        [Authorize(FunctionConstants.pendingIssuance, ActionConstants.View)]
        [Authorize]
        public IActionResult GetDocumentCount()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                IEnumerable<TotalDocument> dispatchList = _iDocumentService.GetDocumentCount();

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = dispatchList;

                return ResponseServerExtension.Success(this, message: "lấy data thành công", data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("getDocument")]
        [Authorize]
        public IActionResult GetDocument(string ID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                IEnumerable<TaskDocumentPendingModel> dispatchList = _iDocumentService.GetDocument(ID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = dispatchList;

                return ResponseServerExtension.Success(this, message: "lấy data thành công", data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpPost("payAgain")]
        [Authorize]
        public IActionResult PayAgain([FromBody] ConfirmTaskDocumentJS confirmTaskDocumentJS)
        {
            UserModel currentUser = _iUserService.GetUserCurrent2();

            TaskDocumentModel taskDocumentModel = _iTaskDocumentService.Get(confirmTaskDocumentJS.ID);

            DocumentHistories documentHistories = new DocumentHistories();

            string RoleName = _iRoleService.GetRoleName(currentUser.RoleID);

            documentHistories.TaskID = taskDocumentModel.TaskID;
            documentHistories.DocumentStatus = (int)TaskDocumentConstants.Statuses.PayAgain;
            documentHistories.UserID = currentUser.ID;
            documentHistories.FullName = currentUser.FullName;
            documentHistories.TaskName = "";
            documentHistories.RoleID = currentUser.RoleID;
            documentHistories.RoleName = RoleName;
            documentHistories.Type = (int)TaskHistoryContants.TypeTaskHistory.TaskCRUD;
            documentHistories.Reason = confirmTaskDocumentJS.Reason;

            using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
            {
                try
                {
                    ResultJs resultJs = new ResultJs();

                    string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                    Dictionary<string, string> errors = new Dictionary<string, string>();

                    bool payAgain = _iDocumentService.payAgain(confirmTaskDocumentJS.ID, iDBTransaction);

                    string excuteCreateHistory = _iTaskDocumentHistoriesServices.CreateDocumentHistories(documentHistories, confirmTaskDocumentJS.ID, iDBTransaction);
                    if (payAgain)
                    {
                        iDBTransaction.Commit();
                        return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateSuccessfully, headerLanguage));
                    }
                    else
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateFailure, headerLanguage));
                    }
                }
                catch (Exception ex)
                {
                    LogServerService.LogError(ex.ToString());
                    return ResponseServerExtension.Failure(this, message: ex.ToString());
                }

            }    
               
        }

        //[HttpPost("copy")]
        //[Authorize]
        //public IActionResult Copy(string ID)
        //{
        //    using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
        //    {
        //        try
        //        {
        //            ResultJs resultJs = new ResultJs();

        //            string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

        //            Dictionary<string, string> errors = new Dictionary<string, string>();

        //            bool payAgain = _iDocumentService.payAgain(ID, iDBTransaction);
        //            if (payAgain)
        //            {
        //                iDBTransaction.Commit();
        //                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateSuccessfully, headerLanguage));
        //            }
        //            else
        //            {
        //                iDBTransaction.Rollback();
        //                return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateFailure, headerLanguage));
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            LogServerService.LogError(ex.ToString());
        //            return ResponseServerExtension.Failure(this, message: ex.ToString());
        //        }

        //    }

        //}

        [HttpGet("getInternalDocuments")]
        [Authorize(FunctionConstants.Internal, ActionConstants.View)]
        public IActionResult GetInternalDocuments(string departmentID, string statusTypes, DateTime? fromTime, DateTime? toTime, string searchKey, string orderBy)
        {
            try
            {

                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                IEnumerable<TaskDocumentPendingModel> dispatchList = _iDocumentService.GetInternalDocuments(departmentID, statusTypes, fromTime, toTime, searchKey, orderBy);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = dispatchList;

                return ResponseServerExtension.Success(this, message: "lấy data thành công", data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("getDepartmentDocuments")]
        [Authorize(FunctionConstants.Degital, ActionConstants.View)]
        public IActionResult GetDepartmentDocuments(string departmentID, string tab, string searchKey, string orderBy)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                IEnumerable<TaskDocumentPendingModel> dispatchList = _iDocumentService.GetDepartmentDocuments(departmentID, tab, searchKey, orderBy);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = dispatchList;

                return ResponseServerExtension.Success(this, message: "lấy data thành công", data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("getDepartmentIDByUserID")]
        [Authorize]
        public IActionResult GetDepartmentIDByUserID(string staffID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                IEnumerable<StaffViewModel> dispatchList = _iDocumentService.GetDepartmentIDByUserID(staffID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = dispatchList;

                return ResponseServerExtension.Success(this, message: "lấy data thành công", data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("getTotalDocumentGoandArrives")]
        [Authorize]
        public IActionResult GetTotalDocumentGoandArrives(string departmentID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                IEnumerable<TotalDocument> dispatchList = _iDocumentService.GetTotalDocumentGoandArrives(departmentID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = dispatchList;

                return ResponseServerExtension.Success(this, message: "lấy data thành công", data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("getTotalInternalDocuments")]
        [Authorize(FunctionConstants.Internal, ActionConstants.View)]
        public IActionResult GetToTalTaskDocumentsInternal(string departmentID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                IEnumerable<TotalDocument> dispatchList = _iDocumentService.GetToTalTaskDocumentsInternal(departmentID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = dispatchList;

                return ResponseServerExtension.Success(this, message: "lấy data thành công", data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("submitted")]
        [Authorize]
        public IActionResult Submitted(string ID)
        {
            UserModel currentUser = _iUserService.GetUserCurrent2();

            TaskDocumentModel taskDocumentModel = _iTaskDocumentService.Get(ID);

            DocumentHistories documentHistories = new DocumentHistories();

            string RoleName = _iRoleService.GetRoleName(currentUser.RoleID);

           
            documentHistories.DocumentStatus = (int)TaskDocumentConstants.Statuses.Submitted;
            documentHistories.TaskID = documentHistories.TaskID ?? "";
            documentHistories.UserID = currentUser.ID ?? "";
            documentHistories.FullName = currentUser.FullName ?? "";
            documentHistories.TaskName = "";
            documentHistories.RoleID = currentUser.RoleID ?? "";
            documentHistories.RoleName = RoleName ?? "";
            documentHistories.Type = (int)TaskHistoryContants.TypeTaskHistory.TaskCRUD;

            using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
            {
                try
                {
                    ResultJs resultJs = new ResultJs();

                    string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                    Dictionary<string, string> errors = new Dictionary<string, string>();

                    bool submitted = _iDocumentService.Submitted(ID, iDBTransaction);
                    string excuteCreateHistory = _iTaskDocumentHistoriesServices.CreateDocumentHistories(documentHistories, ID, iDBTransaction);
                    if (submitted)
                    {
                        iDBTransaction.Commit();
                        return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateSuccessfully, headerLanguage));
                    }
                    else
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateFailure, headerLanguage));
                    }
                }
                catch (Exception ex)
                {
                    LogServerService.LogError(ex.ToString());
                    return ResponseServerExtension.Failure(this, message: ex.ToString());
                }

            }

        }

        [HttpGet("approval")]
        [Authorize]
        public IActionResult Approval(string ID)
        {
            UserModel currentUser = _iUserService.GetUserCurrent2();

            TaskDocumentModel taskDocumentModel = _iTaskDocumentService.Get(ID);

            DocumentHistories documentHistories = new DocumentHistories();

            string RoleName = _iRoleService.GetRoleName(currentUser.RoleID);

            documentHistories.DocumentStatus = (int)TaskDocumentConstants.Statuses.Approved;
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
                    ResultJs resultJs = new ResultJs();

                    string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                    Dictionary<string, string> errors = new Dictionary<string, string>();

                    bool approval = _iDocumentService.Approval(ID, iDBTransaction);
                    string excuteCreateHistory = _iTaskDocumentHistoriesServices.CreateDocumentHistories(documentHistories, ID, iDBTransaction);
                    if (approval)
                    {
                        iDBTransaction.Commit();
                        return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateSuccessfully, headerLanguage));
                    }
                    else
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateFailure, headerLanguage));
                    }
                }
                catch (Exception ex)
                {
                    LogServerService.LogError(ex.ToString());
                    return ResponseServerExtension.Failure(this, message: ex.ToString());
                }

            }

        }

        [HttpGet("signature")]
        [Authorize]
        public IActionResult Signature(string ID)
        {
            UserModel currentUser = _iUserService.GetUserCurrent2();

            TaskDocumentModel taskDocumentModel = _iTaskDocumentService.Get(ID);

            DocumentHistories documentHistories = new DocumentHistories();

            string RoleName = _iRoleService.GetRoleName(currentUser.RoleID);

            documentHistories.DocumentStatus = (int)TaskDocumentConstants.Statuses.AwaitingSign;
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
                    ResultJs resultJs = new ResultJs();

                    string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                    Dictionary<string, string> errors = new Dictionary<string, string>();

                    bool signature = _iDocumentService.Signature(ID, iDBTransaction);
                    string excuteCreateHistory = _iTaskDocumentHistoriesServices.CreateDocumentHistories(documentHistories, ID, iDBTransaction);
                    if (signature)
                    {
                        iDBTransaction.Commit();
                    }
                    else
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateFailure, headerLanguage));
                    }

                    List<string> listUserID = _iCore2Context.Query<string>("SELECT UC.UserID FROM UserConcurrentlies UC JOIN Roles R ON UC.RoleID = R.ID AND R.IsDirector = 1  ", new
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
                            RefID = ID,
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
                            RefID = ID,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = FunctionConstants.pendingIssuance
                        };

                        // Gửi thông báo
                        _iSignalRHelperService.SendSingleNotification(item, objSendNoti);
                    }

                    _iNotificationService.CreateBatch(notificationCreateJS);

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

        }

        [HttpGet("cancel")]
        [Authorize]
        public IActionResult Cancel(string ID)
        {
            using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
            {
                try
                {
                    ResultJs resultJs = new ResultJs();

                    string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                    Dictionary<string, string> errors = new Dictionary<string, string>();

                    bool cancel = _iDocumentService.Cancel(ID, iDBTransaction);
                    if (cancel)
                    {
                        iDBTransaction.Commit();
                        return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateSuccessfully, headerLanguage));
                    }
                    else
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateFailure, headerLanguage));
                    }
                }
                catch (Exception ex)
                {
                    LogServerService.LogError(ex.ToString());
                    return ResponseServerExtension.Failure(this, message: ex.ToString());
                }

            }

        }

        [HttpGet("getDocumentHistory")]
        [Authorize]
        public IActionResult GetDocumentHistory(string ID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                IEnumerable<DocumentHistories> documentHistories = _iDocumentService.GetDocumentHistory(ID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = documentHistories;

                return ResponseServerExtension.Success(this, message: "lấy data thành công", data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("getTaskID")]
        [Authorize]
        public IActionResult GetTaskID(string ID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                IEnumerable<TaskDocumentModel> documentHistories = _iDocumentService.GetTaskID(ID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = documentHistories;

                return ResponseServerExtension.Success(this, message: "lấy data thành công", data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("getFiles")]
        [Authorize]
        public IActionResult GetFiles(string ID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                IEnumerable<TaskDocumentFileModel> documentHistories = _iDocumentService.GetFiles(ID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = documentHistories;

                return ResponseServerExtension.Success(this, message: "lấy data thành công", data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpPost("addFileToArchive")]
        [Authorize]
        public async Task<IActionResult> AddFileToArchiveAsync(
            [FromForm] string File,
            [FromForm] string FileName,
            [FromForm] double FileSize,
            [FromForm] string folderId,
            [FromForm] string extensionFile
            )
        {
            try
            {

                string userId = CurrentUser.UserID;
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string fileId = Guid.NewGuid().ToString();
                var fileDatas = new List<FileDataModel>();
                // Validate file size and type
               
                UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();


                DateTime dateTimeNow = DateTime.Now;
                string folder = PathConstant.Storage.File
                    .Replace("{0}", dateTimeNow.Year.ToString())
                    .Replace("{1}", dateTimeNow.Month.ToString("D2"))
                    .Replace("{2}", dateTimeNow.Day.ToString("D2"))
                    .Replace("{3}", userId);

                // Save file data
                fileDatas.Add(new FileDataModel
                {
                    ID = Guid.NewGuid().ToString(),
                    FileID = fileId,
                    File = File,
                    FileName = FileName,
                    Extension = extensionFile,
                    Size = FileSize
                });

                var fileModel = new FileModel
                {
                    ID = fileId,
                    Name = FileName,
                    FolderID = folderId,
                    Type = (int)FileConstants.Types.Document,
                    Extension = extensionFile,
                    UserID = userId,
                    CreatedDate = DateTime.Now,
                    CreatedBy = userId
                };

                bool fileCreated = _iFileService.Create(fileModel);
                if (!fileCreated)
                {
                    return ResponseServerExtension.Failure(this, message: "Không thể lưu thông tin file.");
                }

                bool fileDataCreated = _iFileDataService.Create(fileDatas);
                if (!fileDataCreated)
                {
                    return ResponseServerExtension.Failure(this, message: "Không thể lưu dữ liệu file.");
                }

                //_iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.File, ActionConstants.Create), LogActionConstants.Content.File.Create(userId, fileId), DateTime.Now, HttpContext, fileId);

                return ResponseServerExtension.Success(this, message: "File đã được thêm vào kho lưu trữ thành công.");
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.Message);
            }
        }

        [HttpDelete("deleteSignatureHand")]
        [Authorize]
        public IActionResult DeleteSignatureHand(string ID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                if (string.IsNullOrWhiteSpace(ID))
                {
                    return ResponseServerExtension.Failure(this, message: "Signature ID is required");
                }

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        // Call the service method to delete signature
                        bool deleteResult = _iDocumentService.DeleteSignature(ID, iDBTransaction);

                        if (deleteResult)
                        {
                            iDBTransaction.Commit();

                            resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                            return ResponseServerExtension.Success(this, message: "Xóa chữ ký thành công", data: resultJs);
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: "Không thể xóa chữ ký");
                        }
                    }
                    catch (Exception ex)
                    {
                        iDBTransaction.Rollback();
                        LogServerService.LogError(ex.ToString());
                        return ResponseServerExtension.Failure(this, message: "Lỗi khi xóa chữ ký: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
    }

}
