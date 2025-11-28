using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.CloudCDNs;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Websites;
using AIDI.Core.Utils;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Chats;
using AIDI.JS.CloudCDNs;
using AIDI.JS.Tasks;
using AIDI.JS.Websites.News;
using AIDI.Model.Config;
using AIDI.Model.Databases.Chat;
using AIDI.Model.Databases.ChatFiles;
using AIDI.Model.Databases.ChatLinks;
using AIDI.Model.Databases.ChatMessage;
using AIDI.Model.Databases.MenuManagements;
using AIDI.Model.Databases.News;
using AIDI.Model.Databases.NewsFile;
using AIDI.Model.Databases.WebSitePages;
using AIDI.Model.Systems.CloudCDNs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace AIDI.API.Controllersl.NewsController
{
    public class NewManagementsController : CMSController
    {
        private readonly INewManagementsService _iNewManagementsService;
        private readonly ICore2Context _iCore2Context;
        private ICloudCDNUploadQueueService _iCloudCDNUploadQueueService;
        public NewManagementsController(
            IHttpContextAccessor accessor,
            INewManagementsService iNewManagementsService,
            ICore2Context core2Context,
            ICloudCDNUploadQueueService iCloudCDNUploadQueueService
        ) : base(accessor)
        {
            _iNewManagementsService = iNewManagementsService;
            _iCore2Context = core2Context;
            _iCloudCDNUploadQueueService = iCloudCDNUploadQueueService;
        }
        /// <summary>
        /// Lấy WebSitePages
        /// </summary>
        [HttpGet("GetListWebSitePages")]
        [Authorize(FunctionConstants.NewsWebsites, ActionConstants.View)]
        public IActionResult GetListWebSitePages()
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<WebSitePagesModel> pages = _iNewManagementsService.GetListWebSitePages();

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    pages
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
        /// Tạo lọai trang web
        /// </summary>
        [HttpPost("Create")]
        [Authorize]
        public IActionResult Create([FromBody] CreateWebPagesJS createJS)
         {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userId = CurrentUser.UserID;

                string key = ToCamelCase(createJS.TitlePage);

                WebSitePagesModel payload = new WebSitePagesModel()
                {
                    TitlePage = createJS.TitlePage,
                    Key = key
                };

                bool exec = _iNewManagementsService.Create(payload);
                if (!exec)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.Menu.CreatedFailure, headerLanguage), data: resultJs);
                }
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile("Tạo loại trang web thành công", headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Tạo tin tức 
        /// </summary>
        [HttpPost("CreateNews")]
        [Authorize]
        public async Task<IActionResult> CreateNewsAsync([FromForm] CreateNewsJS createJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;
                string newId = Guid.NewGuid().ToString();


                List<IFormFile> files = Request.Form.Files.ToList();

                List<NewsFileModel> newFiles = new List<NewsFileModel>();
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

                            folder = PathConstant.News.File.Replace("{0}", newId);


                            //file = FileUtil.SaveFileImage(files[i], _iWebHostEnvironment.WebRootPath, folder);
                            uploadFileJS.File = files[i];
                            uploadFileJS.IsPrivate = false;
                            uploadFileJS.Folder = folder;
                            responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);

                            if (responseUploadFile.Status == 200)
                            {
                                newFiles.Add(new NewsFileModel
                                {
                                    ID = Guid.NewGuid().ToString(),
                                    NewsID = newId,
                                    CreatedDate = DateTime.Now,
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


                if (createJS.FilesShare?.Count() > 0)
                {
                    for (int i = 0; i < createJS.FilesShare.Count(); i++)
                    {
                        var item = createJS.FilesShare[i];
                        newFiles.Add(new NewsFileModel
                        {
                            ID = Guid.NewGuid().ToString(),
                            NewsID = newId,
                            CreatedDate = DateTime.Now,
                            File = item.File,
                            FileName = item.FileName,
                            Size = item.Size,
                            Extension = item.Extension,
                            CreatedBy = CurrentUser.UserID,
                            Type = (int)CalendarFilesConstants.CalendarFilesType.Share,
                            IsShare = true
                        });
                    }
                }


                NewModel payload = new NewModel()
                {
                    ID = newId,
                    Title = createJS.Title,
                    WebsitePageId = createJS.WebsitePageId,
                    PublicationTime = createJS.PublicationTime,
                    Location = createJS.Location,
                    Content = createJS.Content,
                    Status = createJS.Status,
                    CreatedBy = currentUserID
                };

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool insertNews = _iNewManagementsService.CreateNews(payload, iDBTransaction);
                        bool createFile = _iNewManagementsService.CreateBatch(newFiles, iDBTransaction);
                        if (insertNews && createFile)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.UpdateFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch (Exception ex)
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: ex.ToString());
                    }
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Lấy news
        /// </summary>
        [HttpGet("GetNews")]
        [Authorize(FunctionConstants.NewsWebsites, ActionConstants.View)]
        public IActionResult GetNews(string searchKey = "", int sortType = 3)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<NewModel> news = _iNewManagementsService.GetNews(searchKey, sortType);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    news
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
        /// Thay đổi trạng thái
        /// </summary>
        [HttpPatch("ChangeStatusNews")]
        [Authorize]
        public IActionResult ChangeStatus(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                NewModel checkExist = _iNewManagementsService.GetById(id);
                if (checkExist == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile("Không tim thấy tin tức", headerLanguage), data: resultJs);
                }

                bool exec = _iNewManagementsService.ChangeActive(id, checkExist.IsActive);
                if (!exec)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile("Thành công", headerLanguage), data: resultJs);
                }
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile("Thất bại", headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }


        /// <summary>
        /// Xóa menu multiple
        /// </summary>
        [HttpPost("DeleteNews")]
        [Authorize]
        public IActionResult Delete([FromBody] DeleteNewsJS newsJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                bool exec = _iNewManagementsService.DeleteMultiple(newsJS.ids);

                if (!exec)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile("Thành công", headerLanguage), data: resultJs);
                }
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile("Thất bại", headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("GetById")]
        [Authorize]
        public IActionResult GetById(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                NewModel news = _iNewManagementsService.GetDetailById(id);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    news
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
        /// Update tin tức 
        /// </summary>
        [HttpPost("UpdateNews")]
        [Authorize]
        public async Task<IActionResult> UpdateNews([FromForm] UpdateNewsJS updateJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string currentUserID = CurrentUser.UserID;

                if (string.IsNullOrWhiteSpace(updateJS.ID))
                    return ResponseServerExtension.Failure(this, message: "ID is required.");

                string newsId = updateJS.ID;

                List<IFormFile> files = Request.Form.Files?.ToList() ?? new List<IFormFile>();

                var newFiles = new List<NewsFileModel>();

                if (files.Count > 0)
                {
                    try
                    {
                        for (int i = 0; i < files.Count; i++)
                        {
                            string ext = Path.GetExtension(files[i].FileName);

                            if (Constants.EXTENSION_FILE_IMAGES.Contains(ext))
                            {
                                if (!FileUtil.CheckSizeImage(files[i]))
                                    return ResponseServerExtension.Failure(this, message: CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID());
                            }
                            else if (Constants.EXTENSION_FILE_SOUNDS.Contains(ext))
                            {
                                if (!FileUtil.CheckSizeSound(files[i]))
                                    return ResponseServerExtension.Failure(this, message: CheckDataMessageConstants.Global.FILE_SOUND_SIZE_MB_INVALID());
                            }
                            else if (Constants.EXTENSION_FILE_VIDEOS.Contains(ext))
                            {
                                if (!FileUtil.CheckSizeVideo(files[i]))
                                    return ResponseServerExtension.Failure(this, message: CheckDataMessageConstants.Global.FILE_VIDEO_SIZE_MB_INVALID());
                            }
                            else if (Constants.EXTENSION_FILE_DOCUMENTS.Contains(ext))
                            {
                                if (!FileUtil.CheckSizeDocument(files[i]))
                                    return ResponseServerExtension.Failure(this, message: CheckDataMessageConstants.Global.FILE_DOCUMENT_SIZE_MB_INVALID());
                            }
                            else
                            {
                                return ResponseServerExtension.Failure(this, message: CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_INVALID());
                            }
                        }

                        // Upload
                        UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();
                        ResponseUploadFileModel responseUploadFile = null;
                        string folder = PathConstant.News.File.Replace("{0}", newsId);

                        for (int i = 0; i < files.Count; i++)
                        {
                            uploadFileJS.File = files[i];
                            uploadFileJS.IsPrivate = false;
                            uploadFileJS.Folder = folder;

                            responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);
                            if (responseUploadFile?.Status == 200)
                            {
                                newFiles.Add(new NewsFileModel
                                {
                                    ID = Guid.NewGuid().ToString(),
                                    NewsID = newsId,
                                    CreatedDate = DateTime.Now,
                                    File = responseUploadFile.Data.Path,
                                    FileName = responseUploadFile.Data.Name,
                                    Size = FileUtil.GetSizeMB(files[i]),
                                    Extension = FileUtil.GetExtension(files[i]),
                                    CreatedBy = currentUserID,
                                    Type = (int)FileUtil.GetFileType(FileUtil.GetExtension(files[i])),
                                    IsShare = false
                                });
                            }
                            else
                            {
                                return ResponseServerExtension.Failure(this, message: responseUploadFile?.Message ?? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.UploadFileFailure, headerLanguage), data: resultJs);
                            }
                        }
                    }
                    catch
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.CreateFailure, headerLanguage), data: resultJs);
                    }
                }

                if (updateJS.FilesShare?.Count > 0)
                {
                    foreach (var item in updateJS.FilesShare)
                    {
                        if (string.IsNullOrWhiteSpace(item.ID) || item.IsChange)
                        {
                            newFiles.Add(new NewsFileModel
                            {
                                ID = Guid.NewGuid().ToString(),
                                NewsID = newsId,
                                CreatedDate = DateTime.Now,
                                File = item.File,
                                FileName = item.FileName,
                                Size = item.Size,
                                Extension = item.Extension,
                                CreatedBy = currentUserID,
                                Type = (int)CalendarFilesConstants.CalendarFilesType.Share,
                                IsShare = true
                            });
                        }
                     
                    }
                }
                List<string> listIdDeleteFile = new List<string>();
                List<string> listIdDeleteFileShare = new List<string>();

                if (!string.IsNullOrEmpty(updateJS.ListDeletedFile))
                    listIdDeleteFile = updateJS.ListDeletedFile.Split(';').Where(s => !string.IsNullOrWhiteSpace(s)).ToList();

                if (!string.IsNullOrEmpty(updateJS.ListDeletedFileShare))
                    listIdDeleteFileShare = updateJS.ListDeletedFileShare.Split(';').Where(s => !string.IsNullOrWhiteSpace(s)).ToList();

                var payload = new NewModel
                {
                    ID = updateJS.ID,
                    Title = updateJS.Title,
                    WebsitePageId = updateJS.WebsitePageId,
                    PublicationTime = updateJS.PublicationTime,
                    Location = updateJS.Location,
                    Content = updateJS.Content,
                    Status = updateJS.Status,
                    CreatedBy = currentUserID
                };

                using (IDbTransaction tran = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool UpdateNews = _iNewManagementsService.updateNews(payload, tran);

                        bool CreateFile = (newFiles == null || newFiles.Count == 0) || _iNewManagementsService.CreateBatch(newFiles, tran);

                        bool DeleteLocal = true;
                        if (listIdDeleteFile.Count > 0)
                            DeleteLocal = _iNewManagementsService.DeleteBatch(listIdDeleteFile, tran);

                        bool okDeleteShare = true;
                        if (listIdDeleteFileShare.Count > 0)
                            okDeleteShare = _iNewManagementsService.DeleteBatch(listIdDeleteFileShare, tran);

                        if (UpdateNews && CreateFile && DeleteLocal && okDeleteShare)
                        {
                            tran.Commit();
                        }
                        else
                        {
                            tran.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.UpdateFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        return ResponseServerExtension.Failure(this, message: ex.ToString());
                    }
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }


        [HttpPost("UploadMultiple")]
        [Authorize]
        public async Task<IActionResult> UploadMultipleClound([FromForm] FileNewJS upload)
        {
            try
            {
                var resultList = new List<object>();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userId = CurrentUser.UserID;
                UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();
                string folder = PathConstant.News.File;

                foreach (var item in upload.fileNews)
                {
                    var file = item.File;
                    var tempId = item.TempId;

                    if (file == null) continue;

                    string extensionFile = Path.GetExtension(file.FileName);
                    if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionFile) != null)
                    {
                        if (!FileUtil.CheckSizeImage(file))
                        {
                            string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();
                            return ResponseServerExtension.Failure(this, message: message);
                        }
                    }
                    else
                    {
                        string message = CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_INVALID();
                        return ResponseServerExtension.Failure(this, message: message);
                    }

                    uploadFileJS.File = file;
                    uploadFileJS.IsPrivate = false;
                    uploadFileJS.Folder = folder;
                    var responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);

                    resultList.Add(new
                    {
                        TempId = tempId,
                        Path = responseUploadFile.Data?.Path,
                        Extension = extensionFile
                    });
                }

                var resultJs = new ResultJs
                {
                    status = (int)ResponseServerStatusCodeConstants.Success,
                    data = resultList
                };

                return ResponseServerExtension.Success(this,
                    message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.UpdateSuccessfully, headerLanguage),
                    data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        private static string ToCamelCase(string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return string.Empty;

            str = str.Trim().ToLowerInvariant();
            str = str.Normalize(NormalizationForm.FormD);

            var sb = new StringBuilder();
            foreach (char c in str)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            str = sb.ToString().Normalize(NormalizationForm.FormC);

            str = str.Replace('đ', 'd').Replace('Đ', 'd');
            str = Regex.Replace(str, @"[^a-z0-9\s]", "");
            str = Regex.Replace(str, @"\s+([a-z0-9])", m => m.Groups[1].Value.ToUpperInvariant());

            if (str.Length > 0)
                str = char.ToLowerInvariant(str[0]) + str.Substring(1);

            return str;
        }
    }
}
