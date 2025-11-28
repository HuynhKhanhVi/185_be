using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.CloudCDNs;
using AIDI.Core.Extensions;
using AIDI.Core.Filters;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.MonumentFiles;
using AIDI.Core.Services.MonumentHistories;
using AIDI.Core.Services.Monuments;
using AIDI.Core.Services.Notifications;
using AIDI.Core.Services.Permissions;
using AIDI.Core.Services.Roles;
using AIDI.Core.Services.Users;
using AIDI.Core.SignalR;
using AIDI.Core.Utils;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.JS.CloudCDNs;
using AIDI.JS.Folders;
using AIDI.JS.Monuments;
using AIDI.JS.Notifications;
using AIDI.Model.Config;
using AIDI.Model.Databases.FileData;
using AIDI.Model.Databases.MonumentFiles;
using AIDI.Model.Databases.MonumentHistories;
using AIDI.Model.Databases.Monuments;
using AIDI.Model.Databases.MonumentSections;
using AIDI.Model.Databases.Roles;
using AIDI.Model.Databases.Users;
using AIDI.Model.Systems.CloudCDNs;
using AIDI.Model.Systems.Monuments;
using AIDI.ViewModel.Staffs;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AIDI.API.Controllers.Monuments
{
    public class MonumentController : CMSController
    {
        private readonly IUserService _iUserService;
        private readonly IMonumentService _iMonumentService;
        private readonly IMonumentFileService _iMonumentFileService;
        private readonly ICore2Context _iCore2Context;
        private readonly ILogActionService _iLogActionService;
        private readonly IWebHostEnvironment _iWebHostEnvironment;
        private readonly IMonumentHistoryService _iMonumentHistoryService;
        private readonly IRoleService _iRoleService;
        private readonly IPermissionService _iPermissionService;
        private readonly ICloudCDNUploadQueueService _iCloudCDNUploadQueueService;
        private readonly IMonumentSectionService _iMonumentSectionService;
        private readonly INotificationService _iNotificationService;
        private readonly ISignalRHelperService _iSignalRHelperService;

        public MonumentController(IHttpContextAccessor iHttpContextAccessor, IUserService iUserService, IMonumentService iMonumentService, IMonumentFileService iMonumentFileService, ICore2Context iCore2Context, ILogActionService iLogActionService, IWebHostEnvironment iWebHostEnvironment, IMonumentHistoryService iMonumentHistoryService, IRoleService iRoleService, IPermissionService iPermissionService, ICloudCDNUploadQueueService iCloudCDNUploadQueueService, IMonumentSectionService iMonumentSectionService, INotificationService iNotificationService, ISignalRHelperService iSignalRHelperService) : base(iHttpContextAccessor)
        {
            _iUserService = iUserService;
            _iMonumentService = iMonumentService;
            _iMonumentFileService = iMonumentFileService;
            _iCore2Context = iCore2Context;
            _iLogActionService = iLogActionService;
            _iWebHostEnvironment = iWebHostEnvironment;
            _iMonumentHistoryService = iMonumentHistoryService;
            _iRoleService = iRoleService;
            _iPermissionService = iPermissionService;
            _iCloudCDNUploadQueueService = iCloudCDNUploadQueueService;
            _iMonumentSectionService = iMonumentSectionService;
            _iNotificationService = iNotificationService;
            _iSignalRHelperService = iSignalRHelperService;
        }

        /// <summary>
        /// Lấy danh sách di tích
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        // [Authorize]
        [HttpGet("GetList")]
        [Authorize]
        public IActionResult GetList(int page = 0, int pageSize = PageSizeConstants.MONUMENT, int view = (int)MonumentConstants.Views.All, int? sort = null, int? type = null)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                page = page <= 0 ? 1 : page;
                pageSize = pageSize <= 0 ? PageSizeConstants.MONUMENT : pageSize;

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

               Tuple<List<MonumentModel>, int> data = _iMonumentService.GetList(page, pageSize, userId, view, sort, type);

                List<MonumentModel> monuments = data.Item1;
                int total = data.Item2;

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new 
                {
                    monuments = monuments,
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
        /// Lấy chi tiết di tích
        /// </summary>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        // [Authorize]
        [HttpGet("Get")]
        [Authorize]
        public IActionResult Get(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                MonumentModel monument = _iMonumentService.Detail(id);

                CheckPermissionMonumentModel checkPermissionMonument = _iMonumentService.CheckPermission(id, userId);

                if (!(checkPermissionMonument.IsView ?? false))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotRoleView, headerLanguage), data: resultJs);
                }

                List<MonumentSectionModel> monumentSections = new List<MonumentSectionModel>();
                List<MonumentFileModel> monumentFiles = new List<MonumentFileModel>();
                MonumentHistoryModel monumentHistoryLevel = null;
                MonumentHistoryModel monumentHistoryLast = null;

                if (monument != null)
                {
                    monumentSections = _iMonumentSectionService.GetByMonument(id);
                    monumentFiles = _iMonumentFileService.GetByMonument(id);
                    monumentHistoryLevel = _iMonumentHistoryService.GetMonumentHistoryLevel(id, userId);
                    monumentHistoryLast = _iMonumentHistoryService.GetMonumentHistoryLast(id);
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    monument = monument,
                    monumentSections = monumentSections,
                    monumentFiles = monumentFiles,
                    permission = checkPermissionMonument,
                    monumentHistoryLevel,
                    monumentHistoryLast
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
        /// Tạo lập hồ sơ di tích
        /// </summary>
        /// <param name="monumentCreateJS"></param>
        /// <returns></returns>
        [HttpPost("Create")]
        [Authorize(FunctionConstants.MonumentPrivate, ActionConstants.Add)]
        [ValidateModel]
        [RequestSizeLimit(long.MaxValue)]
        [RequestFormLimits(MultipartBodyLengthLimit = long.MaxValue)]
        public async Task<IActionResult> Create([FromForm] MonumentCreateJS monumentCreateJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                List<MonumentFileModel> monumentFileModels = new List<MonumentFileModel>();

                MonumentFileModel monumentFileModel = null;

                List<MonumentSectionModel> monumentSectionModels = new List<MonumentSectionModel>();

                MonumentSectionModel monumentSectionModel = null;

                string id = Guid.NewGuid().ToString();

                Func<string, string> NormalizeFileKey = (input) =>
                {
                    var match = Regex.Match(input, @"^([^\[]+)");

                    return match.Success ? match.Groups[1].Value : input;
                };

                if (string.IsNullOrEmpty(monumentCreateJS.Description) && monumentCreateJS.Type == (int)MonumentConstants.Types.Private)
                {
                    errors.Add("description", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.DescriptionEmpty, headerLanguage));
                }

                if (string.IsNullOrEmpty(monumentCreateJS.Rating))
                {
                    errors.Add("rating", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.RatingEmpty, headerLanguage));
                }
                else
                {
                    int rating = Convert.ToInt32(monumentCreateJS.Rating);

                    if (rating != (int)MonumentConstants.Ratings.SpecialNationalLevel && rating != (int)MonumentConstants.Ratings.NationalLevel && rating != (int)MonumentConstants.Ratings.CityLevel)
                    {
                        errors.Add("rating", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.RatingInvalid, headerLanguage));
                    }
                }

                    try
                    {
                        List<IFormFile> files = HttpContext.Request.Form.Files.ToList();

                        if (monumentCreateJS.Type == (int)MonumentConstants.Types.Public)
                        {
                            if (monumentCreateJS.Sections == null || monumentCreateJS.Sections.Count == 0)
                            {
                                errors.Add("sections", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.SectionEmpty, headerLanguage));
                            }
                            else
                            {
                                for (int i = 0; i < monumentCreateJS.Sections.Count; i++)
                                {
                                    if (string.IsNullOrEmpty(monumentCreateJS.Sections[i].Content) && (monumentCreateJS.Sections[i].Type == (int)MonumentSectionConstants.Types.ImageContent || monumentCreateJS.Sections[i].Type == (int)MonumentSectionConstants.Types.ContentImage || monumentCreateJS.Sections[i].Type == (int)MonumentSectionConstants.Types.Content))
                                    {
                                        errors.Add($"sections_${monumentCreateJS.Sections[i].ID}_content", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.SectionEmpty, headerLanguage));
                                    }

                                    if (!files.Any(p => p.Name == $"sections[{i}][file]") && (monumentCreateJS.Sections[i].Type == (int)MonumentSectionConstants.Types.ImageContent || monumentCreateJS.Sections[i].Type == (int)MonumentSectionConstants.Types.ContentImage || monumentCreateJS.Sections[i].Type == (int)MonumentSectionConstants.Types.Image))
                                    {
                                        errors.Add($"sections_${monumentCreateJS.Sections[i].ID}_content", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.SectionEmpty, headerLanguage));
                                    }
                                }
                            }

                            if (!files.Any(p => NormalizeFileKey(p.Name) == "fileAvatars"))
                            {
                                errors.Add("fileAvatars", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.FileImageAvatarEmpty, headerLanguage));
                            }

                            if (!files.Any(p => NormalizeFileKey(p.Name) == "fileModel3Ds"))
                            {
                                errors.Add("fileModel3Ds", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.FileModel3DEmpty, headerLanguage));
                            }

                            if (!files.Any(p => NormalizeFileKey(p.Name) == "fileImageObjects"))
                            {
                                errors.Add("fileImageObjects", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.FileImageObjectEmpty, headerLanguage));
                            }

                            if (!files.Any(p => NormalizeFileKey(p.Name) == "fileImageDetails"))
                            {
                                errors.Add("fileImageDetails", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.FileImageDetailEmpty, headerLanguage));
                            }

                            if (!files.Any(p => NormalizeFileKey(p.Name) == "fileVideos"))
                            {
                                errors.Add("fileVideos", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.FileVideoEmpty, headerLanguage));
                            }
                        }
                        else
                        {
                            if (!files.Any(p => NormalizeFileKey(p.Name) == "fileAvatar2s"))
                            {
                                errors.Add("fileAvatar2s", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.FileImageAvatarEmpty, headerLanguage));
                            }

                            if (!files.Any(p => NormalizeFileKey(p.Name) == "fileStructures"))
                            {
                                errors.Add("fileStructures", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.FileStructureEmpty, headerLanguage));
                            }

                            if (!files.Any(p => NormalizeFileKey(p.Name) == "fileImageTechs"))
                            {
                                errors.Add("fileImageTechs", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.FileImageTechEmpty, headerLanguage));
                            }

                            if (!files.Any(p => NormalizeFileKey(p.Name) == "fileMaps"))
                            {
                                errors.Add("fileMaps", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.FileMapEmpty, headerLanguage));
                            }
                        }

                        //if (!files.Any(p => NormalizeFileKey(p.Name) == "fileModel3Ds"))
                        //{
                        //    errors.Add("fileModel3Ds", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.FileModel3DEmpty, headerLanguage));
                        //}

                        if (errors.Count <= 0)
                        {
                            string extensionfile = "";

                            for (int i = 0; i < files.Count(); i++)
                            {
                                extensionfile = Path.GetExtension(files[i].FileName);

                                if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionfile) != null)
                                {
                                    if (!FileUtil.CheckSizeImage(files[i]))
                                    {
                                        string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                                        return ResponseServerExtension.Failure(this, message: message);
                                    }
                                }
                                else if (Constants.EXTENSION_FILE_SOUNDS.FirstOrDefault(p => p == extensionfile) != null)
                                {
                                    if (!FileUtil.CheckSizeSound(files[i]))
                                    {
                                        string message = CheckDataMessageConstants.Global.FILE_SOUND_SIZE_MB_INVALID();

                                        return ResponseServerExtension.Failure(this, message: message);
                                    }
                                }
                                else if (Constants.EXTENSION_FILE_VIDEOS.FirstOrDefault(p => p == extensionfile) != null)
                                {
                                    if (!FileUtil.CheckSizeVideo(files[i]))
                                    {
                                        string message = CheckDataMessageConstants.Global.FILE_VIDEO_SIZE_MB_INVALID();

                                        return ResponseServerExtension.Failure(this, message: message);
                                    }
                                }
                                else if (Constants.EXTENSION_FILE_DOCUMENTS.FirstOrDefault(p => p == extensionfile) != null)
                                {
                                    if (!FileUtil.CheckSizeDocument(files[i]))
                                    {
                                        string message = CheckDataMessageConstants.Global.FILE_DOCUMENT_SIZE_MB_INVALID();

                                        return ResponseServerExtension.Failure(this, message: message);
                                    }
                                }
                                else if (Constants.EXTENSION_FILE_3DS.FirstOrDefault(p => p == extensionfile) != null)
                                {
                                    if (!FileUtil.CheckSize3D(files[i]))
                                    {
                                        string message = CheckDataMessageConstants.Global.FILE_3D_SIZE_MB_INVALID();

                                        return ResponseServerExtension.Failure(this, message: message);
                                    }
                                }
                                else
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_EXTENSION_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
                                }
                            }

                            DateTime dateTimeNow = DateTime.Now;

                            int year = dateTimeNow.Year;
                            int month = dateTimeNow.Month;
                            int day = dateTimeNow.Day;
                            string folder = "";
                            Tuple<string, string> file = null;
                            int mode = -1;
                            int type = -1;

                            ResponseUploadFileModel responseUploadFile = null;

                            IList<IFormFile> listFile = files.Where(p => NormalizeFileKey(p.Name) != "sections").ToList();
                            IList<IFormFile> listFileSection = files.Where(p => NormalizeFileKey(p.Name) == "sections").ToList();
                            IFormFile listFileSectionItem = null;

                            if (monumentCreateJS.Type == (int)MonumentConstants.Types.Public)
                            {
                                for (int i = 0; i < monumentCreateJS.Sections.Count; i++)
                                {
                                    type = -1;

                                    monumentSectionModel = new MonumentSectionModel();

                                    listFileSectionItem = null;

                                    if (monumentCreateJS.Sections[i].Type == (int)MonumentSectionConstants.Types.ImageContent || monumentCreateJS.Sections[i].Type == (int)MonumentSectionConstants.Types.ContentImage || monumentCreateJS.Sections[i].Type == (int)MonumentSectionConstants.Types.Image)
                                    {
                                        listFileSectionItem = listFileSection.FirstOrDefault(p => p.Name == $"sections[{i}][file]");
                                    }

                                    if (listFileSectionItem != null)
                                    {
                                        extensionfile = Path.GetExtension(listFileSectionItem.FileName);

                                        folder = PathConstant.Monument.ImageSection.Replace("{0}", id);

                                        if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionfile) != null)
                                        {
                                            type = (int)FileConstants.Types.Image;
                                        }
                                        else if (Constants.EXTENSION_FILE_SOUNDS.FirstOrDefault(p => p == extensionfile) != null)
                                        {
                                            type = (int)FileConstants.Types.Sound;
                                        }
                                        else if (Constants.EXTENSION_FILE_VIDEOS.FirstOrDefault(p => p == extensionfile) != null)
                                        {
                                            type = (int)FileConstants.Types.Video;
                                        }
                                        else if (Constants.EXTENSION_FILE_DOCUMENTS.FirstOrDefault(p => p == extensionfile) != null)
                                        {
                                            type = (int)FileConstants.Types.Document;
                                        }
                                        else if (Constants.EXTENSION_FILE_3DS.FirstOrDefault(p => p == extensionfile) != null)
                                        {
                                            type = (int)FileConstants.Types.ThreeD;
                                        }

                                        responseUploadFile = null;
                                        UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();

                                        uploadFileJS.File = listFileSectionItem;
                                        uploadFileJS.IsPrivate = true;
                                        uploadFileJS.Folder = folder;

                                        responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);

                                        if (responseUploadFile.Status == 200)
                                        {

                                        }
                                        else
                                        {
                                            return ResponseServerExtension.Failure(this, message: responseUploadFile.Message ?? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.UploadFileFailure, headerLanguage), data: resultJs);
                                        }
                                    }

                                    monumentSectionModel.ID = Guid.NewGuid().ToString();
                                    monumentSectionModel.Content = HtmlUtils.Sanitize(monumentCreateJS.Sections[i].Content);
                                    monumentSectionModel.MonumentID = id;
                                    monumentSectionModel.CreatedDate = DateTime.Now;
                                    monumentSectionModel.CreatedBy = userId;
                                    monumentSectionModel.Type = monumentCreateJS.Sections[i].Type;
                                    monumentSectionModel.Order = monumentCreateJS.Sections[i].Order;

                                    if (listFileSectionItem != null && responseUploadFile != null)
                                    {
                                        monumentSectionModel.FileName = responseUploadFile.Data.Name;
                                        monumentSectionModel.FileSize = FileUtil.GetSizeKB(listFileSectionItem);
                                        monumentSectionModel.FileLink = responseUploadFile.Data.Path;
                                        monumentSectionModel.FileExtension = FileUtil.GetExtension(listFile[i]);
                                        monumentSectionModel.FileType = type;
                                    }

                                    monumentSectionModels.Add(monumentSectionModel);
                                }
                            }

                            for (int i = 0; i < listFile.Count(); i++)
                            {
                                type = -1;
                                mode = -1;

                                monumentFileModel = new MonumentFileModel();

                                extensionfile = Path.GetExtension(listFile[i].FileName);

                                if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionfile) != null)
                                {
                                    type = (int)FileConstants.Types.Image;
                                }
                                else if (Constants.EXTENSION_FILE_SOUNDS.FirstOrDefault(p => p == extensionfile) != null)
                                {
                                    type = (int)FileConstants.Types.Sound;
                                }
                                else if (Constants.EXTENSION_FILE_VIDEOS.FirstOrDefault(p => p == extensionfile) != null)
                                {
                                    type = (int)FileConstants.Types.Video;
                                }
                                else if (Constants.EXTENSION_FILE_DOCUMENTS.FirstOrDefault(p => p == extensionfile) != null)
                                {
                                    type = (int)FileConstants.Types.Document;
                                }
                                else if (Constants.EXTENSION_FILE_3DS.FirstOrDefault(p => p == extensionfile) != null)
                                {
                                    type = (int)FileConstants.Types.ThreeD;
                                }

                                switch (NormalizeFileKey(listFile[i].Name))
                                {
                                    case "fileAvatars":
                                        if (monumentFileModels.Any(p => p.Mode == (int)MonumentFileConstants.Modes.ImageAvatar))
                                        {
                                            continue;
                                        }
                                        folder = PathConstant.Monument.ImageAvatar.Replace("{0}", id);
                                        mode = (int)MonumentFileConstants.Modes.ImageAvatar;
                                        break;
                                    case "fileAvatar2s":
                                        if (monumentFileModels.Any(p => p.Mode == (int)MonumentFileConstants.Modes.ImageAvatar2))
                                        {
                                            continue;
                                        }
                                        folder = PathConstant.Monument.ImageAvatar2.Replace("{0}", id);
                                        mode = (int)MonumentFileConstants.Modes.ImageAvatar2;
                                        break;
                                    case "fileImageObjects":
                                        folder = PathConstant.Monument.ImageObject.Replace("{0}", id);
                                        mode = (int)MonumentFileConstants.Modes.ImageObject;
                                        break;
                                    case "fileImageDetails":
                                        folder = PathConstant.Monument.ImageDetail.Replace("{0}", id);
                                        mode = (int)MonumentFileConstants.Modes.ImageDetail;
                                        break;
                                    case "fileVideos":
                                        folder = PathConstant.Monument.FileVideo.Replace("{0}", id);
                                        mode = (int)MonumentFileConstants.Modes.FileVideo;
                                        break;
                                    case "fileModel3Ds":
                                        folder = PathConstant.Monument.FileModel3D.Replace("{0}", id);
                                        mode = (int)MonumentFileConstants.Modes.FileModel3D;
                                        break;
                                    case "fileStructures":
                                        folder = PathConstant.Monument.FileStructure.Replace("{0}", id);
                                        mode = (int)MonumentFileConstants.Modes.FileStructrue;
                                        break;
                                    case "fileImageTechs":
                                        folder = PathConstant.Monument.ImageTech.Replace("{0}", id);
                                        mode = (int)MonumentFileConstants.Modes.ImageTech;
                                        break;
                                    case "fileMaps":
                                        folder = PathConstant.Monument.FileMap.Replace("{0}", id);
                                        mode = (int)MonumentFileConstants.Modes.FileMap;
                                        break;
                                    case "fileRecognitionDecisions":
                                        folder = PathConstant.Monument.FileRecognitionDecision.Replace("{0}", id);
                                        mode = (int)MonumentFileConstants.Modes.FileRecognitionDecision;
                                        break;
                                    case "fileRatings":
                                        folder = PathConstant.Monument.FileRating.Replace("{0}", id);
                                        mode = (int)MonumentFileConstants.Modes.FileRating;
                                        break;
                                }

                                responseUploadFile = null;
                                UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();

                                uploadFileJS.File = listFile[i];
                                uploadFileJS.IsPrivate = true;
                                uploadFileJS.Folder = folder;

                                responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);

                                if (responseUploadFile.Status == 200)
                                {
                                    monumentFileModel.ID = Guid.NewGuid().ToString();
                                    monumentFileModel.MonumentID = id;
                                    monumentFileModel.FileName = responseUploadFile.Data.Name;
                                    monumentFileModel.Size = FileUtil.GetSizeKB(listFile[i]);
                                    monumentFileModel.Link = responseUploadFile.Data.Path;
                                    monumentFileModel.CreatedDate = DateTime.Now;
                                    monumentFileModel.CreatedBy = userId;
                                    monumentFileModel.Mode = mode;
                                    monumentFileModel.Extension = FileUtil.GetExtension(listFile[i]);
                                    monumentFileModel.Type = type;

                                    monumentFileModels.Add(monumentFileModel);
                                }
                                else
                                {
                                    return ResponseServerExtension.Failure(this, message: responseUploadFile.Message ?? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.UploadFileFailure, headerLanguage), data: resultJs);
                                }
                            }
                        }
                    }
                    catch
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.CreateFailure, headerLanguage), data: resultJs);
                    }

                if (errors.Count > 0)
                {
                    return ResponseServerExtension.Failure2(this, errors: errors, data: resultJs);
                }

                MonumentModel monumentModel = new MonumentModel
                {

                };

                PropertyCopier<MonumentCreateJS, MonumentModel>.Copy(monumentCreateJS, monumentModel);

                monumentCreateJS.Description = HtmlUtils.Sanitize(monumentCreateJS.Description);

                int status = (int)MonumentConstants.Statues.Draft;

                int isDirector = _iCore2Context.Query<int>($@"
                    SELECT 1 FROM UserConcurrentlies AS UC
                    LEFT JOIN Roles AS R ON R.ID = UC.RoleID 
                    WHERE UC.UserID = @UserID AND R.IsDirector = 1
                ", new
                {
                    UserID = userId,
                }).FirstOrDefault();

                if (isDirector == 1)
                {
                    status = (int)MonumentConstants.Statues.Approved;
                }

                if (monumentModel.Type == (int)MonumentConstants.Types.Public)
                {
                    int isPublic = _iCore2Context.Query<int>($@"SELECT 1 FROM [185_IDS].dbo.Users AS U            
                                  LEFT JOIN UserConcurrentlies AS UC            
                                  ON U.ID = UC.UserID            
                                  LEFT JOIN Roles AS R            
                                  ON R.ID = UC.RoleID            
                                  LEFT JOIN Permissions AS P            
                                  ON P.RoleID = R.ID            
                                  LEFT JOIN Functions AS F            
                                  ON F.ID = P.FunctionID            
                                  LEFT JOIN Actions AS A            
                                  ON A.ID = P.ActionID            
                                  WHERE F.UniqueKey = 'Monument-Public'            
                                  AND A.UniqueKey = 'IsPublic'         
                               AND U.IsEnabled = 1      
                                  AND U.ID = @UserID AND R.IsDirector != 1", new
                    {
                        UserID = userId
                    }).FirstOrDefault();

                    if (isPublic == 1)
                    {
                        status = (int)MonumentConstants.Statues.Published;
                    }
                }

                monumentModel.ID = id;
                monumentModel.CreatedDate = DateTime.Now;
                monumentModel.CreatedBy = userId;
                monumentModel.UserID = userId;
                monumentModel.Status = status;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        string executeMonument = _iMonumentService.Create(monumentModel, iDBTransaction);

                        if (!string.IsNullOrEmpty(executeMonument))
                        {
                            List<string> executeMonumentFiles = _iMonumentFileService.Create(monumentFileModels, iDBTransaction);

                            if (executeMonumentFiles != null && executeMonumentFiles.Count == monumentFileModels.Count)
                            {
                                List<string> executeMonumentSections = _iMonumentSectionService.Create(monumentSectionModels, iDBTransaction);

                                if (executeMonumentSections != null && executeMonumentSections.Count == monumentSectionModels.Count)
                                {
                                    iDBTransaction.Commit();

                                    if (isDirector == 1 && monumentModel.Type == (int)MonumentConstants.Types.Private)
                                    {
                                        _iMonumentFileService.UploadStorage(id, HttpContext.GetCloneFileModelToken());
                                    }
                                }
                            }
                            else
                            {
                                iDBTransaction.Rollback();

                                return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.CreateFailure, headerLanguage));
                            }
                        }
                        else
                        {
                            iDBTransaction.Rollback();

                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.CreateFailure, headerLanguage));
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();

                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.CreateFailure, headerLanguage));
                    }
                }

                _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.Monument, ActionConstants.Create), LogActionConstants.Content.Monument.Create(userId, id), DateTime.Now, HttpContext, id);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.CreateSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Cập nhật lập hồ sơ di tích
        /// </summary>
        /// <param name="monumentUpdateJS"></param>
        /// <returns></returns>
        [HttpPut("Update")]
        [Authorize(FunctionConstants.MonumentPrivate, ActionConstants.Edit)]
        [ValidateModel]
        [RequestSizeLimit(long.MaxValue)]
        [RequestFormLimits(MultipartBodyLengthLimit = long.MaxValue)]
        public async Task<IActionResult> Update([FromForm] MonumentUpdateJS monumentUpdateJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                List<MonumentFileModel> monumentFileModels = new List<MonumentFileModel>();

                MonumentFileModel monumentFileModel = null;

                List<MonumentSectionModel> monumentSectionInsertModels = new List<MonumentSectionModel>();
                List<MonumentSectionModel> monumentSectionUpdateModels = new List<MonumentSectionModel>();

                MonumentSectionModel monumentSectionModel = null;

                string id = monumentUpdateJS.ID;

                MonumentModel monumentModel = _iMonumentService.Get(id);

                if (monumentModel == null)
                {
                    return  ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotExist, headerLanguage), data: resultJs);
                }

                CheckPermissionMonumentModel checkPermissionMonument = _iMonumentService.CheckPermission(monumentModel.ID, userId);

                if (!(checkPermissionMonument.IsUpdate ?? false))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotRoleUpdate, headerLanguage), data: resultJs);
                }

                Func<string, string> NormalizeFileKey = (input) =>
                {
                    var match = Regex.Match(input, @"^([^\[]+)");

                    return match.Success ? match.Groups[1].Value : input;
                };

                if (monumentModel.Type == (int)MonumentConstants.Types.Private)
                {
                    errors.Add("description", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.DescriptionEmpty, headerLanguage));
                }

                if (string.IsNullOrEmpty(monumentUpdateJS.Rating))
                {
                    errors.Add("rating", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.RatingEmpty, headerLanguage));
                }
                else
                {
                    int rating = Convert.ToInt32(monumentUpdateJS.Rating);

                    if (rating != (int)MonumentConstants.Ratings.SpecialNationalLevel && rating != (int)MonumentConstants.Ratings.NationalLevel && rating != (int)MonumentConstants.Ratings.CityLevel)
                    {
                        errors.Add("rating", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.RatingInvalid, headerLanguage));
                    }
                }

                try
                {
                    List<MonumentFileModel> monumentFiles = _iMonumentFileService.GetByMonument(monumentModel.ID);
                    List<MonumentSectionModel> monumentSections = _iMonumentSectionService.GetByMonument(monumentModel.ID);

                    int countFileAvatar = monumentFiles.Count(p => p.Mode == (int)MonumentFileConstants.Modes.ImageAvatar);
                    int countFileAvatar2 = monumentFiles.Count(p => p.Mode == (int)MonumentFileConstants.Modes.ImageAvatar2);
                    int countFileImageObject = monumentFiles.Count(p => p.Mode == (int)MonumentFileConstants.Modes.ImageObject);
                    int countFileImageDetail = monumentFiles.Count(p => p.Mode == (int)MonumentFileConstants.Modes.ImageDetail);
                    int countFileVideo = monumentFiles.Count(p => p.Mode == (int)MonumentFileConstants.Modes.FileVideo);
                    int countFileModel3D = monumentFiles.Count(p => p.Mode == (int)MonumentFileConstants.Modes.FileModel3D);
                    int countFileStructure = monumentFiles.Count(p => p.Mode == (int)MonumentFileConstants.Modes.FileStructrue);
                    int countFileImageTech = monumentFiles.Count(p => p.Mode == (int)MonumentFileConstants.Modes.ImageTech);
                    int countFileMap = monumentFiles.Count(p => p.Mode == (int)MonumentFileConstants.Modes.FileMap);

                    bool isDeleteAllFileAvatar = false;
                    bool isDeleteAllFileAvatar2 = false;
                    bool isDeleteAllFileImageObject = false;
                    bool isDeleteAllFileImageDetail = false;
                    bool isDeleteAllFileVideo = false;
                    bool isDeleteAllFileModel3D = false;
                    bool isDeleteAllFileStructure = false;
                    bool isDeleteAllFileImageTech = false;
                    bool isDeleteAllFileMap = false;

                    if ((monumentUpdateJS.FileDeletes != null && monumentUpdateJS.FileDeletes.Count() > 0) && monumentModel.Type == (int)MonumentConstants.Types.Public)
                    {
                        int checkCountFileAvatar = monumentUpdateJS.FileDeletes.Where(p => p.Mode == (int)MonumentFileConstants.Modes.ImageAvatar && monumentFiles.FirstOrDefault(m => m.Mode == (int)MonumentFileConstants.Modes.ImageAvatar && m.ID == p.ID) != null).Count();

                        if (checkCountFileAvatar >= countFileAvatar)
                        {
                            isDeleteAllFileAvatar = true;
                        }

                        int checkCountFileAvatar2 = monumentUpdateJS.FileDeletes.Where(p => p.Mode == (int)MonumentFileConstants.Modes.ImageAvatar2 && monumentFiles.FirstOrDefault(m => m.Mode == (int)MonumentFileConstants.Modes.ImageAvatar2 && m.ID == p.ID) != null).Count();

                        if (checkCountFileAvatar2 >= countFileAvatar2)
                        {
                            isDeleteAllFileAvatar2 = true;
                        }

                        int checkCountFileImageObject = monumentUpdateJS.FileDeletes.Where(p => p.Mode == (int)MonumentFileConstants.Modes.ImageObject && monumentFiles.FirstOrDefault(m => m.Mode == (int)MonumentFileConstants.Modes.ImageObject && m.ID == p.ID) != null).Count();

                        if (checkCountFileImageObject >= countFileImageObject)
                        {
                            isDeleteAllFileImageObject = true;
                        }

                        int checkCountFileImageDetail = monumentUpdateJS.FileDeletes.Where(p => p.Mode == (int)MonumentFileConstants.Modes.ImageDetail && monumentFiles.FirstOrDefault(m => m.Mode == (int)MonumentFileConstants.Modes.ImageDetail && m.ID == p.ID) != null).Count();

                        if (checkCountFileImageDetail >= countFileImageDetail)
                        {
                            isDeleteAllFileImageDetail = true;
                        }

                        int checkCountFileVideo = monumentUpdateJS.FileDeletes.Where(p => p.Mode == (int)MonumentFileConstants.Modes.FileVideo && monumentFiles.FirstOrDefault(m => m.Mode == (int)MonumentFileConstants.Modes.FileVideo && m.ID == p.ID) != null).Count();

                        if (checkCountFileVideo >= countFileVideo)
                        {
                            isDeleteAllFileVideo = true;
                        }

                        int checkCountFileModel3D = monumentUpdateJS.FileDeletes.Where(p => p.Mode == (int)MonumentFileConstants.Modes.FileModel3D && monumentFiles.FirstOrDefault(m => m.Mode == (int)MonumentFileConstants.Modes.FileModel3D && m.ID == p.ID) != null).Count();

                        if (checkCountFileModel3D >= countFileModel3D)
                        {
                            isDeleteAllFileModel3D = true;
                        }

                        int checkCountFileStructure = monumentUpdateJS.FileDeletes.Where(p => p.Mode == (int)MonumentFileConstants.Modes.FileStructrue && monumentFiles.FirstOrDefault(m => m.Mode == (int)MonumentFileConstants.Modes.FileStructrue && m.ID == p.ID) != null).Count();

                        if (checkCountFileStructure >= countFileStructure)
                        {
                            isDeleteAllFileStructure = true;
                        }

                        int checkCountFileImageTech = monumentUpdateJS.FileDeletes.Where(p => p.Mode == (int)MonumentFileConstants.Modes.ImageTech && monumentFiles.FirstOrDefault(m => m.Mode == (int)MonumentFileConstants.Modes.ImageTech && m.ID == p.ID) != null).Count();

                        if (checkCountFileImageTech >= countFileImageTech)
                        {
                            isDeleteAllFileImageTech = true;
                        }

                        int checkCountFileMap = monumentUpdateJS.FileDeletes.Where(p => p.Mode == (int)MonumentFileConstants.Modes.FileMap && monumentFiles.FirstOrDefault(m => m.Mode == (int)MonumentFileConstants.Modes.FileMap && m.ID == p.ID) != null).Count();

                        if (checkCountFileMap >= countFileMap)
                        {
                            isDeleteAllFileMap = true;
                        }
                    }

                    List<IFormFile> files = HttpContext.Request.Form.Files.ToList();

                    if (monumentModel.Type == (int)MonumentConstants.Types.Public)
                    {
                        if ((monumentUpdateJS.SectionInserts == null || monumentUpdateJS.SectionInserts.Count == 0) && (monumentUpdateJS.SectionUpdates == null || monumentUpdateJS.SectionUpdates.Count == 0))
                        {
                            errors.Add("sections", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.SectionEmpty, headerLanguage));
                        }
                        else
                        {
                            if (monumentUpdateJS.SectionInserts != null && monumentModel.Type == (int)MonumentConstants.Types.Public)
                            {
                                for (int i = 0; i < monumentUpdateJS.SectionInserts.Count; i++)
                                {
                                    if (string.IsNullOrEmpty(monumentUpdateJS.SectionInserts[i].Content) && (monumentUpdateJS.SectionInserts[i].Type == (int)MonumentSectionConstants.Types.ImageContent || monumentUpdateJS.SectionInserts[i].Type == (int)MonumentSectionConstants.Types.ContentImage || monumentUpdateJS.SectionInserts[i].Type == (int)MonumentSectionConstants.Types.Content))
                                    {
                                        errors.Add($"sections_${monumentUpdateJS.SectionInserts[i].ID}_content", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.SectionEmpty, headerLanguage));
                                    }

                                    if (!files.Any(p => p.Name == $"sectionInserts[{i}][file]") && (monumentUpdateJS.SectionInserts[i].Type == (int)MonumentSectionConstants.Types.ImageContent || monumentUpdateJS.SectionInserts[i].Type == (int)MonumentSectionConstants.Types.ContentImage || monumentUpdateJS.SectionInserts[i].Type == (int)MonumentSectionConstants.Types.Image))
                                    {
                                        errors.Add($"sections_${monumentUpdateJS.SectionInserts[i].ID}_content", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.SectionEmpty, headerLanguage));
                                    }
                                }
                            }

                            if (monumentUpdateJS.SectionUpdates != null && monumentModel.Type == (int)MonumentConstants.Types.Public)
                            {
                                for (int i = 0; i < monumentUpdateJS.SectionUpdates.Count; i++)
                                {
                                    if (string.IsNullOrEmpty(monumentUpdateJS.SectionUpdates[i].Content) && (monumentUpdateJS.SectionUpdates[i].Type == (int)MonumentSectionConstants.Types.ImageContent || monumentUpdateJS.SectionUpdates[i].Type == (int)MonumentSectionConstants.Types.ContentImage || monumentUpdateJS.SectionUpdates[i].Type == (int)MonumentSectionConstants.Types.Content))
                                    {
                                        errors.Add($"sections_${monumentUpdateJS.SectionUpdates[i].ID}_content", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.SectionEmpty, headerLanguage));
                                    }


                                    if (!files.Any(p => p.Name == $"sectionUpdates[{i}][file]") && (monumentUpdateJS.SectionUpdates[i].Type == (int)MonumentSectionConstants.Types.ImageContent || monumentUpdateJS.SectionUpdates[i].Type == (int)MonumentSectionConstants.Types.ContentImage || monumentUpdateJS.SectionUpdates[i].Type == (int)MonumentSectionConstants.Types.Image))
                                    {
                                        if (monumentUpdateJS.SectionImageDeletes != null && monumentUpdateJS.SectionImageDeletes.FirstOrDefault(p => p == monumentUpdateJS.SectionUpdates[i].ID) != null)
                                        {
                                            errors.Add($"sections_${monumentUpdateJS.SectionUpdates[i].ID}_content", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.SectionEmpty, headerLanguage));
                                        }
                                    }
                                }
                            }
                        }

                        if (!files.Any(p => NormalizeFileKey(p.Name) == "fileAvatars") && (countFileAvatar == 0 || isDeleteAllFileAvatar))
                        {
                            errors.Add("fileAvatars", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.FileImageAvatarEmpty, headerLanguage));
                        }

                        if (!files.Any(p => NormalizeFileKey(p.Name) == "fileModel3Ds") && (countFileModel3D == 0 || isDeleteAllFileModel3D))
                        {
                            errors.Add("fileModel3Ds", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.FileModel3DEmpty, headerLanguage));
                        }

                        if (!files.Any(p => NormalizeFileKey(p.Name) == "fileImageObjects") && (countFileImageObject == 0 || isDeleteAllFileImageObject))
                        {
                            errors.Add("fileImageObjects", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.FileImageObjectEmpty, headerLanguage));
                        }

                        if (!files.Any(p => NormalizeFileKey(p.Name) == "fileImageDetails") && (countFileImageDetail == 0 || isDeleteAllFileImageDetail))
                        {
                            errors.Add("fileImageDetails", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.FileImageDetailEmpty, headerLanguage));
                        }

                        if (!files.Any(p => NormalizeFileKey(p.Name) == "fileVideos") && (countFileVideo == 0 || isDeleteAllFileVideo))
                        {
                            errors.Add("fileVideos", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.FileVideoEmpty, headerLanguage));
                        }
                    }
                    else
                    {
                        if (!files.Any(p => NormalizeFileKey(p.Name) == "fileAvatar2s") && (countFileAvatar2 == 0 || isDeleteAllFileAvatar2))
                        {
                            errors.Add("fileAvatar2s", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.FileImageAvatarEmpty, headerLanguage));
                        }

                        if (!files.Any(p => NormalizeFileKey(p.Name) == "fileStructures") && (countFileStructure == 0 || isDeleteAllFileStructure))
                        {
                            errors.Add("fileStructures", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.FileStructureEmpty, headerLanguage));
                        }

                        if (!files.Any(p => NormalizeFileKey(p.Name) == "fileImageTechs") && (countFileImageTech == 0 || isDeleteAllFileImageTech))
                        {
                            errors.Add("fileImageTechs", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.FileImageTechEmpty, headerLanguage));
                        }

                        if (!files.Any(p => NormalizeFileKey(p.Name) == "fileMaps") && (countFileMap == 0 || isDeleteAllFileMap))
                        {
                            errors.Add("fileMaps", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.FileMapEmpty, headerLanguage));
                        }
                    }

                    //if (!files.Any(p => NormalizeFileKey(p.Name) == "fileModel3Ds") && (countFileModel3D == 0 || isDeleteAllFileModel3D))
                    //{
                    //    errors.Add("fileModel3Ds", LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.FileModel3DEmpty, headerLanguage));
                    //}

                    if (errors.Count <= 0)
                    {
                        string extensionfile = "";

                        for (int i = 0; i < files.Count(); i++)
                        {
                            extensionfile = Path.GetExtension(files[i].FileName);

                            if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionfile) != null)
                            {
                                if (!FileUtil.CheckSizeImage(files[i]))
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
                                }
                            }
                            else if (Constants.EXTENSION_FILE_SOUNDS.FirstOrDefault(p => p == extensionfile) != null)
                            {
                                if (!FileUtil.CheckSizeSound(files[i]))
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_SOUND_SIZE_MB_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
                                }
                            }
                            else if (Constants.EXTENSION_FILE_VIDEOS.FirstOrDefault(p => p == extensionfile) != null)
                            {
                                if (!FileUtil.CheckSizeVideo(files[i]))
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_VIDEO_SIZE_MB_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
                                }
                            }
                            else if (Constants.EXTENSION_FILE_DOCUMENTS.FirstOrDefault(p => p == extensionfile) != null)
                            {
                                if (!FileUtil.CheckSizeDocument(files[i]))
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_DOCUMENT_SIZE_MB_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
                                }
                            }
                            else if (Constants.EXTENSION_FILE_3DS.FirstOrDefault(p => p == extensionfile) != null)
                            {
                                if (!FileUtil.CheckSize3D(files[i]))
                                {
                                    string message = CheckDataMessageConstants.Global.FILE_3D_SIZE_MB_INVALID();

                                    return ResponseServerExtension.Failure(this, message: message);
                                }
                            }
                            else
                            {
                                string message = CheckDataMessageConstants.Global.FILE_EXTENSION_INVALID();

                                return ResponseServerExtension.Failure(this, message: message);
                            }
                        }

                        DateTime dateTimeNow = DateTime.Now;

                        int year = dateTimeNow.Year;
                        int month = dateTimeNow.Month;
                        int day = dateTimeNow.Day;
                        string folder = "";
                        Tuple<string, string> file = null;
                        int mode = -1;
                        int type = -1;

                        ResponseUploadFileModel responseUploadFile = null;

                        IList<IFormFile> listFile = files.Where(p => NormalizeFileKey(p.Name) != "sections").ToList();
                        IList<IFormFile> listFileSection = files.Where(p => NormalizeFileKey(p.Name) == "sections" || NormalizeFileKey(p.Name) == "sectionUpdates" || NormalizeFileKey(p.Name) == "sectionInserts").ToList();
                        IFormFile listFileSectionItem = null;

                        if (monumentUpdateJS.SectionInserts != null)
                        {
                            for (int i = 0; i < monumentUpdateJS.SectionInserts.Count; i++)
                            {
                                type = -1;

                                monumentSectionModel = new MonumentSectionModel();

                                listFileSectionItem = null;

                                if (monumentUpdateJS.SectionInserts[i].Type == (int)MonumentSectionConstants.Types.ImageContent || monumentUpdateJS.SectionInserts[i].Type == (int)MonumentSectionConstants.Types.ContentImage || monumentUpdateJS.SectionInserts[i].Type == (int)MonumentSectionConstants.Types.Image)
                                {
                                    listFileSectionItem = listFileSection.FirstOrDefault(p => p.Name == $"sectionInserts[{i}][file]");
                                }

                                if (listFileSectionItem != null)
                                {
                                    extensionfile = Path.GetExtension(listFileSectionItem.FileName);

                                    folder = PathConstant.Monument.ImageSection.Replace("{0}", id);

                                    if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionfile) != null)
                                    {
                                        type = (int)FileConstants.Types.Image;
                                    }
                                    else if (Constants.EXTENSION_FILE_SOUNDS.FirstOrDefault(p => p == extensionfile) != null)
                                    {
                                        type = (int)FileConstants.Types.Sound;
                                    }
                                    else if (Constants.EXTENSION_FILE_VIDEOS.FirstOrDefault(p => p == extensionfile) != null)
                                    {
                                        type = (int)FileConstants.Types.Video;
                                    }
                                    else if (Constants.EXTENSION_FILE_DOCUMENTS.FirstOrDefault(p => p == extensionfile) != null)
                                    {
                                        type = (int)FileConstants.Types.Document;
                                    }
                                    else if (Constants.EXTENSION_FILE_3DS.FirstOrDefault(p => p == extensionfile) != null)
                                    {
                                        type = (int)FileConstants.Types.ThreeD;
                                    }

                                    responseUploadFile = null;
                                    UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();

                                    uploadFileJS.File = listFileSectionItem;
                                    uploadFileJS.IsPrivate = true;
                                    uploadFileJS.Folder = folder;

                                    responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);

                                    if (responseUploadFile.Status == 200)
                                    {

                                    }
                                    else
                                    {
                                        return ResponseServerExtension.Failure(this, message: responseUploadFile.Message ?? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.UploadFileFailure, headerLanguage), data: resultJs);
                                    }
                                }

                                monumentSectionModel.ID = Guid.NewGuid().ToString();
                                monumentSectionModel.Content = HtmlUtils.Sanitize(monumentUpdateJS. SectionInserts[i].Content);
                                monumentSectionModel.MonumentID = id;
                                monumentSectionModel.CreatedDate = DateTime.Now;
                                monumentSectionModel.CreatedBy = userId;

                                if (listFileSectionItem != null && responseUploadFile != null)
                                {
                                    monumentSectionModel.FileName = responseUploadFile.Data.Name;
                                    monumentSectionModel.FileSize = FileUtil.GetSizeKB(listFileSectionItem);
                                    monumentSectionModel.FileLink = responseUploadFile.Data.Path;
                                    monumentSectionModel.FileExtension = FileUtil.GetExtension(listFile[i]);
                                    monumentSectionModel.Type = type;
                                }

                                monumentSectionInsertModels.Add(monumentSectionModel);
                            }
                        }

                        if (monumentUpdateJS.SectionUpdates != null)
                        {
                            for (int i = 0; i < monumentUpdateJS.SectionUpdates.Count; i++)
                            {
                                type = -1;

                                listFileSectionItem = null;

                                monumentSectionModel = monumentSections.FirstOrDefault(p => p.ID == monumentUpdateJS.SectionUpdates[i].ID);

                                if (monumentSectionModel != null)
                                {
                                    if (monumentUpdateJS.SectionUpdates[i].Type == (int)MonumentSectionConstants.Types.ImageContent || monumentUpdateJS.SectionUpdates[i].Type == (int)MonumentSectionConstants.Types.ContentImage || monumentUpdateJS.SectionUpdates[i].Type == (int)MonumentSectionConstants.Types.Image)
                                    {
                                        if (monumentUpdateJS.SectionImageDeletes != null && monumentUpdateJS.SectionImageDeletes.FirstOrDefault(p => p == monumentSectionModel.ID) != null)
                                        {
                                            listFileSectionItem = listFileSection.FirstOrDefault(p => p.Name == $"sectionUpdates[{i}][file]");
                                        }
                                    }

                                    if (listFileSectionItem != null)
                                    {
                                        extensionfile = Path.GetExtension(listFileSectionItem.FileName);

                                        folder = PathConstant.Monument.ImageSection.Replace("{0}", id);

                                        if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionfile) != null)
                                        {
                                            type = (int)FileConstants.Types.Image;
                                        }
                                        else if (Constants.EXTENSION_FILE_SOUNDS.FirstOrDefault(p => p == extensionfile) != null)
                                        {
                                            type = (int)FileConstants.Types.Sound;
                                        }
                                        else if (Constants.EXTENSION_FILE_VIDEOS.FirstOrDefault(p => p == extensionfile) != null)
                                        {
                                            type = (int)FileConstants.Types.Video;
                                        }
                                        else if (Constants.EXTENSION_FILE_DOCUMENTS.FirstOrDefault(p => p == extensionfile) != null)
                                        {
                                            type = (int)FileConstants.Types.Document;
                                        }
                                        else if (Constants.EXTENSION_FILE_3DS.FirstOrDefault(p => p == extensionfile) != null)
                                        {
                                            type = (int)FileConstants.Types.ThreeD;
                                        }

                                        responseUploadFile = null;
                                        UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();

                                        uploadFileJS.File = listFileSectionItem;
                                        uploadFileJS.IsPrivate = true;
                                        uploadFileJS.Folder = folder;

                                        responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);

                                        if (responseUploadFile.Status == 200)
                                        {

                                        }
                                        else
                                        {
                                            return ResponseServerExtension.Failure(this, message: responseUploadFile.Message ?? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.UploadFileFailure, headerLanguage), data: resultJs);
                                        }
                                    }

                                    monumentSectionModel.Content = HtmlUtils.Sanitize(monumentUpdateJS.SectionUpdates[i].Content);
                                    monumentSectionModel.ModifiedDate = DateTime.Now;
                                    monumentSectionModel.ModifiedBy = userId;

                                    if (listFileSectionItem != null && responseUploadFile != null)
                                    {
                                        monumentSectionModel.FileName = responseUploadFile.Data.Name;
                                        monumentSectionModel.FileSize = FileUtil.GetSizeKB(listFileSectionItem);
                                        monumentSectionModel.FileLink = responseUploadFile.Data.Path;
                                        monumentSectionModel.FileExtension = FileUtil.GetExtension(listFile[i]);
                                        monumentSectionModel.Type = type;
                                    }

                                    monumentSectionUpdateModels.Add(monumentSectionModel);
                                }
                            }
                        }

                        for (int i = 0; i < listFile.Count(); i++)
                        {
                            type = -1;
                            mode = -1;

                            monumentFileModel = new MonumentFileModel();

                            extensionfile = Path.GetExtension(listFile[i].FileName);

                            if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionfile) != null)
                            {
                                type = (int)FileConstants.Types.Image;
                            }
                            else if (Constants.EXTENSION_FILE_SOUNDS.FirstOrDefault(p => p == extensionfile) != null)
                            {
                                type = (int)FileConstants.Types.Sound;
                            }
                            else if (Constants.EXTENSION_FILE_VIDEOS.FirstOrDefault(p => p == extensionfile) != null)
                            {
                                type = (int)FileConstants.Types.Video;
                            }
                            else if (Constants.EXTENSION_FILE_DOCUMENTS.FirstOrDefault(p => p == extensionfile) != null)
                            {
                                type = (int)FileConstants.Types.Document;
                            }
                            else if (Constants.EXTENSION_FILE_3DS.FirstOrDefault(p => p == extensionfile) != null)
                            {
                                type = (int)FileConstants.Types.ThreeD;
                            }

                            switch (NormalizeFileKey(listFile[i].Name))
                            {
                                case "fileAvatars":
                                    if (monumentFileModels.Any(p => p.Mode == (int)MonumentFileConstants.Modes.ImageAvatar))
                                    {
                                        continue;
                                    }
                                    folder = PathConstant.Monument.ImageAvatar.Replace("{0}", id);
                                    mode = (int)MonumentFileConstants.Modes.ImageAvatar;
                                    break;
                                case "fileAvatar2s":
                                    if (monumentFileModels.Any(p => p.Mode == (int)MonumentFileConstants.Modes.ImageAvatar2))
                                    {
                                        continue;
                                    }
                                    folder = PathConstant.Monument.ImageAvatar2.Replace("{0}", id);
                                    mode = (int)MonumentFileConstants.Modes.ImageAvatar2;
                                    break;
                                case "fileImageObjects":
                                    folder = PathConstant.Monument.ImageObject.Replace("{0}", id);
                                    mode = (int)MonumentFileConstants.Modes.ImageObject;
                                    break;
                                case "fileImageDetails":
                                    folder = PathConstant.Monument.ImageDetail.Replace("{0}", id);
                                    mode = (int)MonumentFileConstants.Modes.ImageDetail;
                                    break;
                                case "fileVideos":
                                    folder = PathConstant.Monument.FileVideo.Replace("{0}", id);
                                    mode = (int)MonumentFileConstants.Modes.FileVideo;
                                    break;
                                case "fileModel3Ds":
                                    folder = PathConstant.Monument.FileModel3D.Replace("{0}", id);
                                    mode = (int)MonumentFileConstants.Modes.FileModel3D;
                                    break;
                                case "fileStructures":
                                    folder = PathConstant.Monument.FileStructure.Replace("{0}", id);
                                    mode = (int)MonumentFileConstants.Modes.FileStructrue;
                                    break;
                                case "fileImageTechs":
                                    folder = PathConstant.Monument.ImageTech.Replace("{0}", id);
                                    mode = (int)MonumentFileConstants.Modes.ImageTech;
                                    break;
                                case "fileMaps":
                                    folder = PathConstant.Monument.FileMap.Replace("{0}", id);
                                    mode = (int)MonumentFileConstants.Modes.FileMap;
                                    break;
                                case "fileRecognitionDecisions":
                                    folder = PathConstant.Monument.FileRecognitionDecision.Replace("{0}", id);
                                    mode = (int)MonumentFileConstants.Modes.FileRecognitionDecision;
                                    break;
                                case "fileRatings":
                                    folder = PathConstant.Monument.FileRating.Replace("{0}", id);
                                    mode = (int)MonumentFileConstants.Modes.FileRating;
                                    break;
                            }

                            responseUploadFile = null;
                            UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();

                            uploadFileJS.File = listFile[i];
                            uploadFileJS.IsPrivate = true;
                            uploadFileJS.Folder = folder;

                            responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);

                            if (responseUploadFile.Status == 200)
                            {
                                monumentFileModel.ID = Guid.NewGuid().ToString();
                                monumentFileModel.MonumentID = id;
                                monumentFileModel.FileName = responseUploadFile.Data.Name;
                                monumentFileModel.Size = FileUtil.GetSizeKB(listFile[i]);
                                monumentFileModel.Link = responseUploadFile.Data.Path;
                                monumentFileModel.CreatedDate = DateTime.Now;
                                monumentFileModel.CreatedBy = userId;
                                monumentFileModel.Mode = mode;
                                monumentFileModel.Extension = FileUtil.GetExtension(listFile[i]);
                                monumentFileModel.Type = type;

                                monumentFileModels.Add(monumentFileModel);
                            }
                            else
                            {
                                return ResponseServerExtension.Failure(this, message: responseUploadFile.Message ?? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.UploadFileFailure, headerLanguage), data: resultJs);
                            }
                        }
                    }
                }
                catch
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.UpdateFailure, headerLanguage), data: resultJs);
                }

                if (errors.Count > 0)
                {
                    return ResponseServerExtension.Failure2(this, errors: errors, data: resultJs);
                }

                PropertyCopier<MonumentUpdateJS, MonumentModel>.Copy(monumentUpdateJS, monumentModel);

                monumentModel.Description = HtmlUtils.Sanitize(monumentModel.Description);

                monumentModel.ModifiedDate = DateTime.Now;
                monumentModel.ModifiedBy = userId;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool executeMonument = _iMonumentService.Update(monumentModel, iDBTransaction);

                        if (executeMonument)
                        {
                            if (monumentUpdateJS.FileDeletes != null && monumentUpdateJS.FileDeletes.Count() > 0)
                            {
                                _iMonumentFileService.DeleteByMonument(monumentUpdateJS.FileDeletes.Select(p => p.ID).ToList(), userId, id, iDBTransaction);
                            }

                            List<string> executeMonumentFiles = _iMonumentFileService.Create(monumentFileModels, iDBTransaction);

                            if (executeMonumentFiles != null && executeMonumentFiles.Count == monumentFileModels.Count)
                            {
                                if (monumentUpdateJS.SectionDeletes != null && monumentUpdateJS.SectionDeletes.Count() > 0)
                                {
                                    _iMonumentSectionService.DeleteByMonument(monumentUpdateJS.SectionDeletes.ToList(), userId, id, iDBTransaction);
                                }

                                int executeMonumentSection = 0;
                                List<string> executeMonumentSections = new List<string>();

                                if (monumentSectionUpdateModels.Count() > 0)
                                {
                                    executeMonumentSection = _iMonumentSectionService.Update(monumentSectionUpdateModels, iDBTransaction);
                                }

                                if (executeMonumentSection == monumentSectionUpdateModels.Count)
                                {
                                    if (monumentSectionInsertModels.Count() > 0)
                                    {
                                        executeMonumentSections = _iMonumentSectionService.Create(monumentSectionInsertModels, iDBTransaction);

                                        if (executeMonumentSections != null && executeMonumentSections.Count == monumentSectionInsertModels.Count)
                                        {
                                            iDBTransaction.Commit();
                                        }
                                    }
                                    else
                                    {
                                        iDBTransaction.Commit();
                                    }
                                }
                            }
                            else
                            {
                                iDBTransaction.Rollback();

                                return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.UpdateFailure, headerLanguage));
                            }
                        }
                        else
                        {
                            iDBTransaction.Rollback();

                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.UpdateFailure, headerLanguage));
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                    }
                }

                _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.Monument, ActionConstants.Create), LogActionConstants.Content.Monument.Create(userId, id), DateTime.Now, HttpContext, id);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.UpdateSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Xóa hồ sơ di tích
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("Delete")]
        [Authorize(FunctionConstants.MonumentPrivate, ActionConstants.Delete)]
        public IActionResult Delete(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                MonumentModel monumentModel = _iMonumentService.Get(id);

                if (monumentModel == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotExist, headerLanguage), data: resultJs);
                }

                CheckPermissionMonumentModel checkPermissionMonument = _iMonumentService.CheckPermission(monumentModel.ID, userId);

                if (!(checkPermissionMonument.IsDelete ?? false))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotRoleDelete, headerLanguage), data: resultJs);
                }

                monumentModel.DeletedBy = userId;
                monumentModel.DeletedDate = DateTime.Now;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool execute = _iMonumentService.Delete(monumentModel, iDBTransaction);

                        if (execute)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();

                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.DeleteFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();

                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.DeleteFailure, headerLanguage), data: resultJs);
                    }
                }

                _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.Monument, ActionConstants.Delete), LogActionConstants.Content.Monument.Delete(userId, id), DateTime.Now, HttpContext, id);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.DeleteSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Đẩy lên website hồ sơ di tích
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPut("Publish/{id}")]
        [Authorize]
        public IActionResult Publish(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                MonumentModel monumentModel = _iMonumentService.Get(id);

                if (monumentModel == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotExist, headerLanguage), data: resultJs);
                }

                CheckPermissionMonumentModel checkPermissionMonument = _iMonumentService.CheckPermission(id, userId);

                if (!(checkPermissionMonument.IsPublic ?? false))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotRoleApprove, headerLanguage), data: resultJs);
                }

                MonumentHistoryModel monumentHistoryLevel = _iMonumentHistoryService.GetMonumentHistoryLevel(id, userId);

                if (monumentHistoryLevel == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotRoleApprove, headerLanguage), data: resultJs);
                }

                string monumentHistoryId = Guid.NewGuid().ToString();

                MonumentHistoryModel monumentHistoryModelVerify = new MonumentHistoryModel
                {
                    ID = monumentHistoryId,
                    MonumentID = id,
                    CreatedDate = DateTime.Now,
                    CreatedBy = userId,
                    RequestedBy = userId,
                    RequestedDate = DateTime.Now,
                    ConfirmedDate = DateTime.Now,
                    ConfirmedBy = monumentModel.UserID
                };

                monumentHistoryId = _iMonumentHistoryService.Publish(monumentHistoryModelVerify);

                MonumentModel monumentModelVerify = new MonumentModel
                {
                    ID = id,
                    ModifiedBy = userId,
                    ModifiedDate = DateTime.Now
                };

                monumentHistoryLevel.ConfirmedDate = DateTime.Now;
                monumentHistoryLevel.ConfirmedBy = userId;

                if (string.IsNullOrEmpty(monumentHistoryId))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.VerifyFailure, headerLanguage), data: resultJs);
                }

                _iMonumentService.Publish(monumentModelVerify);

                _iMonumentHistoryService.Confirm(monumentHistoryLevel);

                List<NotificationCreateJS> notifications = new List<NotificationCreateJS>();
                NotificationCreateJS notificationAdd = null;

                notificationAdd = new NotificationCreateJS
                {
                    Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.Publish
                      , headerLanguage),
                    Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.PublishContent, headerLanguage).Replace("{0}", $"{monumentModel.Name}"),
                    Type = (int)NotificationsConstants.Type.Monument,
                    RefID = id,
                    Time = DateTime.Now,
                    From = CurrentUser.UserID,
                    To = monumentModel.UserID
                };

                notifications.Add(notificationAdd);

                NotificationCreateJS notification = new NotificationCreateJS
                {
                    Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.Publish
                    , headerLanguage),
                    Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.PublishContent, headerLanguage).Replace("{0}", $"{monumentModel.Name}"),
                    Type = (int)NotificationsConstants.Type.Monument,
                    RefID = id,
                    Time = DateTime.Now,
                    From = userId,
                    To = null
                };

                _iNotificationService.CreateBatch(notifications);

                _iSignalRHelperService.SendNotification(new List<string> { monumentModel.UserID }, notification);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.PublishSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Duyệt hồ sơ di tích
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPut("Verify/{id}")]
        [Authorize(FunctionConstants.MonumentPrivate, ActionConstants.Verify)]
        public IActionResult Verify(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                MonumentModel monumentModel = _iMonumentService.Get(id);

                if (monumentModel == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotExist, headerLanguage), data: resultJs);
                }

                CheckPermissionMonumentModel checkPermissionMonument = _iMonumentService.CheckPermission(id, userId);

                if (!(checkPermissionMonument.IsApprove ?? false))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotRoleApprove, headerLanguage), data: resultJs);
                }

                MonumentHistoryModel monumentHistoryLevel = _iMonumentHistoryService.GetMonumentHistoryLevel(id, userId);

                if (monumentHistoryLevel == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotRoleApprove, headerLanguage), data: resultJs);
                }

                string monumentHistoryId = Guid.NewGuid().ToString();

                MonumentHistoryModel monumentHistoryModelVerify = new MonumentHistoryModel
                {
                    ID = monumentHistoryId,
                    MonumentID = id,
                    CreatedDate = DateTime.Now,
                    CreatedBy = userId,
                    RequestedBy = userId,
                    RequestedDate = DateTime.Now
                };

                monumentHistoryId = _iMonumentHistoryService.Verify(monumentHistoryModelVerify);

                MonumentModel monumentModelVerify = new MonumentModel
                {
                    ID = id,
                    ModifiedBy = userId,
                    ModifiedDate = DateTime.Now
                };

                monumentHistoryLevel.ConfirmedDate = DateTime.Now;
                monumentHistoryLevel.ConfirmedBy = userId;

                if (string.IsNullOrEmpty(monumentHistoryId))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.VerifyFailure, headerLanguage), data: resultJs);
                }

                _iMonumentService.Verify(monumentModelVerify);

                _iMonumentHistoryService.Confirm(monumentHistoryLevel);

                List<string> userIds = new List<string>();

                if (monumentModel.Type == (int)MonumentConstants.Types.Private)
                {
                    _iMonumentFileService.UploadStorage(id, HttpContext.GetCloneFileModelToken());

                    monumentHistoryModelVerify.ConfirmedDate = DateTime.Now;
                    monumentHistoryModelVerify.ConfirmedBy = userId;

                    //List<MonumentHistoryModel> monumentHistoryModels = _iMonumentHistoryService.GetByMonument(id);

                    //userIds = monumentHistoryModels.Select(p => p.RequestedBy).Concat(monumentHistoryModels.Select(p => p.ConfirmedBy)).Distinct().ToList();
                }
                else
                {

                }

                List<NotificationCreateJS> notifications = new List<NotificationCreateJS>();
                NotificationCreateJS notificationAdd = null;
                string notiID = Guid.NewGuid().ToString();

                notificationAdd = new NotificationCreateJS
                {
                    ID = notiID,
                    Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.Verify
                      , headerLanguage),
                    Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.VerifyContent, headerLanguage).Replace("{0}", $"{monumentModel.Name}"),
                    Type = (int)NotificationsConstants.Type.Monument,
                    RefID = id,
                    Time = DateTime.Now,
                    From = CurrentUser.UserID,
                    To = monumentModel.UserID,
                    UniqueKey = FunctionConstants.MonumentVerify
                };

                notifications.Add(notificationAdd);

                NotificationCreateJS notification = new NotificationCreateJS
                {
                    ID = notiID,
                    Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.Verify
                    , headerLanguage),
                    Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.VerifyContent, headerLanguage).Replace("{0}", $"{monumentModel.Name}"),
                    Type = (int)NotificationsConstants.Type.Monument,
                    RefID = id,
                    Time = DateTime.Now,
                    From = userId,
                    To = null,
                    UniqueKey = FunctionConstants.MonumentVerify
                };

                _iNotificationService.CreateBatch(notifications);

                _iSignalRHelperService.SendSingleNotification(monumentModel.UserID, notification);

                //if (userIds.Count > 0)
                //{
                //    notifications.Clear();

                //    for (int i = 0; i < userIds.Count; i++)
                //    {
                //        notificationAdd = new NotificationCreateJS
                //        {
                //            ID = Guid.NewGuid().ToString(),
                //            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.StorageTitle
                //            , headerLanguage),
                //            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.StorageContent, headerLanguage).Replace("{0}", ""),
                //            Type = (int)NotificationsConstants.Type.Storage,
                //            RefID = "",
                //            Time = DateTime.Now,
                //            From = userId,
                //            To = userIds[i],
                //            UniqueKey = "" //FunctionConstants.MediaAudio
                //        };

                //        notifications.Add(notificationAdd);
                //    }

                //    _iNotificationService.CreateBatch(notifications);

                //    _iSignalRHelperService.SendSingleNotification(monumentModel.UserID, notification);
                //}

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.VerifySuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Trả về làm lại hồ sơ di tích
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPut("Redo")]
        [ValidateModel]
        [Authorize]
        public IActionResult Redo([FromBody] RedoMonumentJS redoMonumentJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                MonumentModel monumentModel = _iMonumentService.Get(redoMonumentJS.ID);

                if (monumentModel == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotExist, headerLanguage), data: resultJs);
                }

                CheckPermissionMonumentModel checkPermissionMonument = _iMonumentService.CheckPermission(redoMonumentJS.ID, userId);

                if (!(checkPermissionMonument.IsRedo ?? false))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotRoleApprove, headerLanguage), data: resultJs);
                }

                MonumentHistoryModel monumentHistoryLevel = _iMonumentHistoryService.GetMonumentHistoryLevel(redoMonumentJS.ID, userId);

                if (monumentHistoryLevel == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotRoleApprove, headerLanguage), data: resultJs);
                }

                string monumentHistoryId = Guid.NewGuid().ToString();

                MonumentHistoryModel monumentHistoryRedo = new MonumentHistoryModel
                {
                    ID = monumentHistoryId,
                    MonumentID = redoMonumentJS.ID,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    RequestedBy = userId,
                    RequestedDate = DateTime.Now,
                    ConfirmedBy = monumentModel.UserID,
                    ConfirmedDate = DateTime.Now,
                    Reason = redoMonumentJS.Reason
                };

                monumentHistoryId = _iMonumentHistoryService.Redo(monumentHistoryRedo);

                MonumentModel monumentModelRedo = new MonumentModel
                {
                    ID = redoMonumentJS.ID,
                    ModifiedBy = userId,
                    ModifiedDate = DateTime.Now
                };

                monumentHistoryLevel.ConfirmedDate = DateTime.Now;
                monumentHistoryLevel.ConfirmedBy = userId;

                if (string.IsNullOrEmpty(monumentHistoryId))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.RedoFailure, headerLanguage), data: resultJs);
                }

                _iMonumentService.Redo(monumentModelRedo);

                _iMonumentHistoryService.Confirm(monumentHistoryLevel);

                List<NotificationCreateJS> notifications = new List<NotificationCreateJS>();
                NotificationCreateJS notificationAdd = null;
                string notiID = Guid.NewGuid().ToString();
                notificationAdd = new NotificationCreateJS
                {
                    ID = notiID,
                    Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.Redo
                      , headerLanguage),
                    Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.RedoContent, headerLanguage).Replace("{0}", $"{monumentModel.Name}"),
                    Type = (int)NotificationsConstants.Type.Monument,
                    RefID = redoMonumentJS.ID,
                    Time = DateTime.Now,
                    From = CurrentUser.UserID,
                    To = monumentModel.UserID,
                    UniqueKey = FunctionConstants.MonumentVerify
                };

                notifications.Add(notificationAdd);

                NotificationCreateJS notification = new NotificationCreateJS
                {
                    ID = notiID,
                    Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.Redo
                    , headerLanguage),
                    Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.RedoContent, headerLanguage).Replace("{0}", $"{monumentModel.Name}"),
                    Type = (int)NotificationsConstants.Type.Monument,
                    RefID = redoMonumentJS.ID,
                    Time = DateTime.Now,
                    From = userId,
                    To = null,
                    UniqueKey = FunctionConstants.MonumentVerify
                };

                _iNotificationService.CreateBatch(notifications);

                _iSignalRHelperService.SendSingleNotification(monumentModel.UserID, notification);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.RedoSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Không duyệt hồ sơ di tích
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPut("Refuse")]
        [Authorize(FunctionConstants.MonumentPrivate, ActionConstants.Refuse)]
        public IActionResult Refuse([FromBody] RefuseMonumentJS refuseMonumentJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                MonumentModel monumentModel = _iMonumentService.Get(refuseMonumentJS.ID);

                if (monumentModel == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotExist, headerLanguage), data: resultJs);
                }

                if (string.IsNullOrEmpty(refuseMonumentJS.Reason))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.ReasonEmpty, headerLanguage), data: resultJs);
                }

                CheckPermissionMonumentModel checkPermissionMonument = _iMonumentService.CheckPermission(refuseMonumentJS.ID, userId);

                if (!(checkPermissionMonument.IsNotApprove ?? false))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotRoleApprove, headerLanguage), data: resultJs);
                }

                MonumentHistoryModel monumentHistoryLevel = _iMonumentHistoryService.GetMonumentHistoryLevel(refuseMonumentJS.ID, userId);

                if (monumentHistoryLevel == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotRoleApprove, headerLanguage), data: resultJs);
                }

                string monumentHistoryId = Guid.NewGuid().ToString();

                MonumentHistoryModel monumentHistoryRefuse = new MonumentHistoryModel
                {
                    ID = monumentHistoryId,
                    MonumentID = refuseMonumentJS.ID,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    RequestedBy = userId,
                    RequestedDate = DateTime.Now,
                    ConfirmedBy = monumentModel.UserID,
                    ConfirmedDate = DateTime.Now,
                    Reason = refuseMonumentJS.Reason
                };

                monumentHistoryId = _iMonumentHistoryService.Refuse(monumentHistoryRefuse);

                MonumentModel monumentModelRefuse = new MonumentModel
                {
                    ID = refuseMonumentJS.ID,
                    ModifiedBy = userId,
                    ModifiedDate = DateTime.Now
                };

                monumentHistoryLevel.ConfirmedDate = DateTime.Now;
                monumentHistoryLevel.ConfirmedBy = userId;

                if (string.IsNullOrEmpty(monumentHistoryId))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.RefuseFailure, headerLanguage), data: resultJs);
                }

                _iMonumentService.Refuse(monumentModelRefuse);

                _iMonumentHistoryService.Confirm(monumentHistoryLevel);

                List<NotificationCreateJS> notifications = new List<NotificationCreateJS>();
                NotificationCreateJS notificationAdd = null;
                string notiID = Guid.NewGuid().ToString();
                notificationAdd = new NotificationCreateJS
                {

                    ID = notiID,
                    Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotVerify
                      , headerLanguage),
                    Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotVerifyContent, headerLanguage).Replace("{0}", $"{monumentModel.Name}"),
                    Type = (int)NotificationsConstants.Type.Monument,
                    RefID = refuseMonumentJS.ID,
                    Time = DateTime.Now,
                    From = CurrentUser.UserID,
                    To = monumentModel.UserID,
                    UniqueKey = FunctionConstants.MonumentVerify
                };

                notifications.Add(notificationAdd);

                NotificationCreateJS notification = new NotificationCreateJS
                {
                    ID = notiID,
                    Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotVerify
                    , headerLanguage),
                    Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotVerifyContent, headerLanguage).Replace("{0}", $"{monumentModel.Name}"),
                    Type = (int)NotificationsConstants.Type.Monument,
                    RefID = refuseMonumentJS.ID,
                    Time = DateTime.Now,
                    From = userId,
                    To = null,
                    UniqueKey = FunctionConstants.MonumentVerify
                };

                _iNotificationService.CreateBatch(notifications);

                _iSignalRHelperService.SendSingleNotification(monumentModel.UserID, notification);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.RefuseSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Yêu cầu duyệt hồ sơ di tích
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPut("Request/{id}")]
        [Authorize]
        public IActionResult Request(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                MonumentModel monumentModel = _iMonumentService.Get(id);

                if (monumentModel == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotExist, headerLanguage), data: resultJs);
                }

                CheckPermissionMonumentModel checkPermissionMonument = _iMonumentService.CheckPermission(id, userId);

                if (userId != monumentModel.UserID)
                {
                    if (!(checkPermissionMonument.IsApprove ?? false))
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotRoleApprove, headerLanguage), data: resultJs);
                    }
                }
                else
                {
                    if (!(checkPermissionMonument.IsRequestApproval ?? false))
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotRoleApprove, headerLanguage), data: resultJs);
                    }
                }

                 MonumentHistoryModel monumentHistoryLevel = null;

                if (userId != monumentModel.UserID)
                {
                    monumentHistoryLevel = _iMonumentHistoryService.GetMonumentHistoryLevel(id, userId);

                    if (monumentHistoryLevel == null)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.NotRoleApprove, headerLanguage), data: resultJs);
                    }
                }

                int? levelNext = _iMonumentHistoryService.GetLevelNextRequestVerify(id, userId);

                if ((levelNext ?? 0) <= 0)
                {

                }
                else
                {
                    
                }

                List<string> userNextLevels = _iMonumentService.GetUserAtLevel(levelNext.Value);

                string monumentHistoryId = Guid.NewGuid().ToString();

                MonumentHistoryModel monumentHistoryRequest = new MonumentHistoryModel
                {
                    ID = monumentHistoryId,
                    MonumentID = id,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    RequestedBy = userId,
                    RequestedDate = DateTime.Now,
                    Level = levelNext.Value,
                };

                monumentHistoryId = _iMonumentHistoryService.Request(monumentHistoryRequest);

                MonumentModel monumentModelUpdate = new MonumentModel
                {
                    ID = id,
                    ModifiedBy = userId,
                    ModifiedDate = DateTime.Now
                };

                if (string.IsNullOrEmpty(monumentHistoryId))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.RequestFailure, headerLanguage), data: resultJs);
                }

                _iMonumentService.Request(monumentModelUpdate);

                if (monumentHistoryLevel != null)
                {
                    monumentHistoryLevel.ConfirmedBy = userId;
                    monumentHistoryLevel.ConfirmedDate = DateTime.Now;

                    _iMonumentHistoryService.Confirm(monumentHistoryLevel);
                }

                if (userNextLevels != null && userNextLevels.Count > 0)
                {
                    List<NotificationCreateJS> notifications = new List<NotificationCreateJS>();
                    NotificationCreateJS notificationAdd = null;

                    foreach (string itemUserId in userNextLevels)
                    {
                        string notiID = Guid.NewGuid().ToString();
                        notificationAdd = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.Request
                        , headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.RequestContent, headerLanguage).Replace("{0}", $"{monumentModel.Name}"),
                            Type = (int)NotificationsConstants.Type.Monument,
                            RefID = id,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = itemUserId,
                            UniqueKey = FunctionConstants.MonumentVerify
                        };

                        notifications.Add(notificationAdd);

                        NotificationCreateJS notification = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.Request
                       , headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.RequestContent, headerLanguage).Replace("{0}", $"{monumentModel.Name}"),
                            Type = (int)NotificationsConstants.Type.Monument,
                            RefID = id,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = null,
                            UniqueKey = FunctionConstants.MonumentVerify
                        };

                        _iSignalRHelperService.SendSingleNotification(itemUserId, notification);
                    }

                    _iNotificationService.CreateBatch(notifications);
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Monument.RequestSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
    }
}
