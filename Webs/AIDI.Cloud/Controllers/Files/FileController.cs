using AIDI.Cloud.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Configurations;
using AIDI.Core.Extensions;
using AIDI.Core.Filters;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.FileClouds;
using AIDI.Core.Services.Staffs;
using AIDI.Core.Utils;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.CloudCDNs;
using AIDI.JS.Sign;
using AIDI.Model.Config;
using AIDI.Model.Databases.FileClouds;
using AIDI.Model.Databases.FilesGlobal;
using AIDI.Model.Databases.Staffs;
using AIDI.Model.Systems.CloudCDNs;
using AIDI.Model.Systems.Staffs;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using EllipticCurve.Utils;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using MySqlX.XDevAPI.Common;
using Newtonsoft.Json;
using Quartz.Impl.Triggers;
using Quartz.Util;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.Caching;
using System.Text;
using System.Threading.Tasks;
using Twilio.TwiML.Voice;
using static AIDI.Core.Utils.SignatureCompareUtil.SignatureMatchResult;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static Zstandard.Net.ZstandardInterop;
using SigUtil = AIDI.Core.Utils.SignatureCompareUtil;

namespace AIDI.Cloud.Controllers.Files
{
    public class FileController : CMSController
    {
        private readonly IWebHostEnvironment _iWebHostEnvironment;
        private readonly ICore2Context _iCore2Context;
        private readonly string _uploadPath;
        private readonly IFileCloudService _iFileCloudService;
        private readonly IAppSettings _iAppSettings;
        private readonly ILogActionService _iLogActionService;
        private readonly IMemoryCache _iMemoryCache;
        private readonly IStaffService _iStaffService;

        public FileController(
            IHttpContextAccessor accessor,
            ICore2Context iCore2Context,
            IOptions<UploadOptions> options,
            IWebHostEnvironment iWebHostEnvironment, IFileCloudService iFileCloudService, IAppSettings iAppSettings, ILogActionService iLogActionService, IMemoryCache iMemoryCache, IStaffService iStaffService) : base(accessor, iAppSettings)
        {
            _iWebHostEnvironment = iWebHostEnvironment;
            _iCore2Context = iCore2Context;
            _uploadPath = options.Value.PrivatePath;
            _iFileCloudService = iFileCloudService;
            _iAppSettings = iAppSettings;
            _iLogActionService = iLogActionService;
            _iMemoryCache = iMemoryCache;
            _iStaffService = iStaffService;
        }

        [HttpPost("Clone")]
        [RequestSizeLimit(ConfigConstants.File.MAX_SIZE_FILE_3D_MB * 1024 * 1024)]
        [RequestTimeout(ConfigConstants.Configs.RequestTimeoutMinute * 60 * 1000)] // 5 minutes timeout
        //[Authorize]
        public async Task<IActionResult> Clone([FromBody] CloneFileJS cloneFileJS)
        {
            try
            {
                // string userId = CurrentUser.UserID;

                string userId = "a";

                if (string.IsNullOrEmpty(userId))
                {
                    return this.Failure("User invalid");
                }

                string metaData = null;

                bool isPrivate = true;

                string aliasFolderUpload = isPrivate ? ConfigConstants.Files.FolderUploadPrivate : ConfigConstants.Files.FolderUploadPublic;

                if (string.IsNullOrEmpty(cloneFileJS.Path))
                {
                    return this.Failure("File not found");
                }

                string uploadPathFolder = isPrivate ? AppContext.BaseDirectory : _iWebHostEnvironment.WebRootPath;

                uploadPathFolder = uploadPathFolder + "/" + aliasFolderUpload;

                string filePath = System.IO.Path.Combine(uploadPathFolder, cloneFileJS.Path);

                if (!System.IO.File.Exists(filePath))
                {
                    return this.Failure("File not found");
                }

                FileInfo file = new FileInfo(filePath);

                FileCloudModel fileCloud = _iFileCloudService.GetByServerName(_iAppSettings.ServerNameFileCloud);

                if (fileCloud == null)
                {
                    return this.Failure("Server cloud not found");
                }

                if (fileCloud.Status != (int)FileCloudConstants.Statuses.Enable)
                {
                    return this.Failure("Server inactive");
                }

                long currentSizeOnDisk = fileCloud.CurrentSizeOnDisk;

                if (currentSizeOnDisk >= fileCloud.MaxSizeDisk)
                {
                    return this.Failure("Server capacity is full");
                }

                currentSizeOnDisk += file.Length;

                if (currentSizeOnDisk >= fileCloud.MaxSizeDisk)
                {
                    return this.Failure("Server capacity is full");
                }

                string fileName = file.Name;

                string folderDestination = Path.Combine(uploadPathFolder, cloneFileJS.Folder);

                if (!Directory.Exists(folderDestination))
                {
                    Directory.CreateDirectory(folderDestination);
                }

                string fileDestination = Path.Combine(folderDestination, fileName);

                System.IO.File.Copy(filePath, fileDestination, true);

                long sizeKB = Core.Utils.FileUtil.GetSizeKB(file.Length);
                string fileExtension = Path.GetExtension(file.Extension);

                string path = cloneFileJS.Folder + "/" + fileName;

                string fileUrl = $"{fileCloud.Url}/{path}";

                _iCore2Context.Execute("INSERT INTO FilesGlobal (ID, [File], [FileName], Size, Extension, UserId) VALUES (@ID, @File, @FileName, @Size, @Extension, @UserId)", new
                {
                    ID = Guid.NewGuid().ToString(),
                    File = path,
                    FileName = fileName,
                    Size = sizeKB,
                    Extension = fileExtension,
                    UserId = userId
                });

                _iFileCloudService.UploadCurrentSizeOnDisk(_iAppSettings.ServerNameFileCloud, sizeKB);

                return this.Success("Clone successfully", new
                {
                    name = fileName,
                    path = path,
                    url = fileUrl,
                    size = sizeKB,
                    thumbnail = "",
                    metaData
                });
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return this.Failure(ex.ToString());
            }
        }

        [HttpPost("Create")]
        [Authorize]
        public IActionResult Create([FromBody] CreateFileCloudJS createFileCloudJS)
        {
            try
            {
                string userId = CurrentUser.UserID;

                if (string.IsNullOrEmpty(userId))
                {
                    return this.Failure("User invalid");
                }

                if (CloudConstants.validExtensions.FirstOrDefault(p => p == Path.GetExtension(createFileCloudJS.Path)) == null)
                {
                    return this.Failure("Extension invalid");
                }

                FileCloudModel fileCloud = _iFileCloudService.GetByServerName(_iAppSettings.ServerNameFileCloud);

                if (fileCloud == null)
                {
                    return this.Failure("Server cloud not found");
                }

                if (fileCloud.Status != (int)FileCloudConstants.Statuses.Enable)
                {
                    return this.Failure("Server inactive");
                }

                bool isPrivate = createFileCloudJS.IsPrivate ?? false;

                string aliasFolderUpload = isPrivate ? ConfigConstants.Files.FolderUploadPrivate : ConfigConstants.Files.FolderUploadPublic;

                string uploadPathFolder = isPrivate ? AppContext.BaseDirectory : _iWebHostEnvironment.WebRootPath;

                uploadPathFolder = uploadPathFolder + "/" + aliasFolderUpload;

                DateTime currentDateTime = DateTime.Now;

                string pathFullFile = uploadPathFolder + "/" + createFileCloudJS.Path;

                string pathFile = createFileCloudJS.Path;

                string folderPath = Path.GetDirectoryName(pathFullFile);

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                using (WordprocessingDocument wordprocessingDocument = WordprocessingDocument.Create(pathFullFile, DocumentFormat.OpenXml.WordprocessingDocumentType.Document))
                {
                    MainDocumentPart mainDocumentPart = wordprocessingDocument.AddMainDocumentPart();

                    mainDocumentPart.Document = new Document();

                    Body body = new Body();

                    mainDocumentPart.Document.Append(body);

                    mainDocumentPart.Document.Save();
                }

                return this.Success("Create successfully", new
                {
                    name = Path.GetFileName(pathFile),
                    path = pathFile
                });
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return this.Failure(ex.ToString());
            }
        }

        [HttpPost("Upload")]
        [RequestSizeLimit(ConfigConstants.File.MAX_SIZE_FILE_3D_MB * 1024 * 1024)]
        [RequestTimeout(ConfigConstants.Configs.RequestTimeoutMinute * 60 * 1000)] // 5 minutes timeout
        [Authorize]
        public async Task<IActionResult> Upload([FromForm] UploadFileJS uploadFileJS)
        {
            try
            {
                string userId = CurrentUser.UserID;

                if (string.IsNullOrEmpty(userId))
                {
                    return this.Failure("User invalid");
                }

                string metaData = null;

                bool isPrivate = uploadFileJS.IsPrivate ?? false;

                string aliasFolderUpload = isPrivate ? ConfigConstants.Files.FolderUploadPrivate : ConfigConstants.Files.FolderUploadPublic;

                IFormFile file = HttpContext.Request.Form.Files["File"];

                if (uploadFileJS.File == null || file.Length == 0)
                {
                    return this.Failure("File not found");
                }

                FileCloudModel fileCloud = _iFileCloudService.GetByServerName(_iAppSettings.ServerNameFileCloud);

                if (fileCloud == null)
                {
                    return this.Failure("Server cloud not found");
                }

                if (fileCloud.Status != (int)FileCloudConstants.Statuses.Enable)
                {
                    return this.Failure("Server inactive");
                }

                long currentSizeOnDisk = fileCloud.CurrentSizeOnDisk;

                if (currentSizeOnDisk >= fileCloud.MaxSizeDisk)
                {
                    return this.Failure("Server capacity is full");
                }

                currentSizeOnDisk += file.Length;

                if (currentSizeOnDisk >= fileCloud.MaxSizeDisk)
                {
                    return this.Failure("Server capacity is full");
                }

                string uploadPathFolder = isPrivate ? AppContext.BaseDirectory : _iWebHostEnvironment.WebRootPath;

                uploadPathFolder = uploadPathFolder + "/" + aliasFolderUpload;

                DateTime currentDateTime = DateTime.Now;

                if (string.IsNullOrEmpty(uploadFileJS.Folder))
                {
                    string pathTime = $"{currentDateTime.Year}/{currentDateTime.Month.ToString("D2")}/{currentDateTime.Day.ToString("D2")}";

                    string fodlerSaveFile = pathTime;

                    uploadFileJS.Folder = fodlerSaveFile;
                }

                long sizeKB = Core.Utils.FileUtil.GetSizeKB(file.Length);
                string fileExtension = Path.GetExtension(file.FileName);

                Tuple<int, string> resultThumbnail = null;
                string thumbnail = null;
                FileConstants.Types fileType = Core.Utils.FileUtil.GetFileType(fileExtension);

                Tuple<string, string> result = Core.Utils.FileUtil.SaveFileImage(file, uploadPathFolder, uploadFileJS.Folder);

                if (fileType == FileConstants.Types.Video)
                {
                    resultThumbnail = Core.Utils.FileUtil.GetThumbnailVideo(file, AppDomain.CurrentDomain.BaseDirectory, uploadPathFolder, uploadFileJS.Folder, _iAppSettings.PathFFMPEG).Result;

                    if (resultThumbnail != null || resultThumbnail.Item1 != 0)
                    {
                        thumbnail = resultThumbnail.Item2;
                    }
                    else
                    {
                        return this.Failure("Upload failure", new
                        {

                        });
                    }
                }

                if (uploadFileJS.Type == (int)CloudConstants.UploadTypes.Sign)
                {
                    Tuple<string, string> signEncryptResult = SignEncryptUtil.Encrypt(result.Item1, uploadPathFolder, uploadFileJS.Folder);

                    if (signEncryptResult != null)
                    {
                        metaData = JsonConvert.SerializeObject(new SignModel
                        {
                            Path = signEncryptResult.Item1,
                            Encrypted = signEncryptResult.Item2
                        });
                    }
                }

                if (uploadFileJS.Type == (int)CloudConstants.UploadTypes.Stamp)
                {
                    Tuple<string, string> stampEncryptResult = SignEncryptUtil.EncryptStamp(result.Item1, uploadPathFolder, uploadFileJS.Folder);

                    if (stampEncryptResult != null)
                    {
                        metaData = JsonConvert.SerializeObject(new StampModel
                        {
                            Path = stampEncryptResult.Item1,
                            Encrypted = stampEncryptResult.Item2
                        });
                    }
                }

                //else if (fileType == FileConstants.Types.ThreeD)
                //{
                //    string fullPathFile = Path.Combine(uploadPathFolder, result.Item1);

                //    resultThumbnail = Core.Utils.FileUtil.GetThumbnail3D(file, uploadPathFolder, uploadFileJS.Folder, fullPathFile, _iAppSettings.PathBlender, _iAppSettings.PathScriptGlbToThumbnail).Result;

                //    if (resultThumbnail != null || resultThumbnail.Item1 != 0)
                //    {
                //        thumbnail = resultThumbnail.Item2;
                //    }
                //    else
                //    {
                //        return this.Failure("Upload failure", new
                //        {

                //        });
                //    }
                //}

                if (result == null)
                {
                    return this.Failure("Upload failure");
                }

                string fileName = result.Item2;

                string fileUrl = $"{fileCloud.Url}/{result.Item1}";

                _iCore2Context.Execute("INSERT INTO FilesGlobal (ID, [File], [FileName], Size, Extension, UserId) VALUES (@ID, @File, @FileName, @Size, @Extension, @UserId)", new
                {
                    ID = Guid.NewGuid().ToString(),
                    File = fileName,
                    FileName = result.Item2,
                    Size = sizeKB,
                    Extension = fileExtension,
                    UserId = userId
                });

                _iFileCloudService.UploadCurrentSizeOnDisk(_iAppSettings.ServerNameFileCloud, sizeKB);

                return this.Success("Upload successfully", new
                {
                    name = fileName,
                    path = result.Item1,
                    url = fileUrl,
                    size = sizeKB,
                    thumbnail = thumbnail,
                    metaData
                });
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return this.Failure(ex.ToString());
            }
        }

        [HttpPost("UploadMultiple")]
        [RequestSizeLimit(ConfigConstants.File.MAX_SIZE_FILE_3D_MB * 1024 * 1024)]
        [RequestTimeout(ConfigConstants.Configs.RequestTimeoutMinute * 60 * 1000)] // 5 minutes timeout
        // [Authorize]
        public async Task<IActionResult> UploadMultipleFiles(List<IFormFile> files, bool isPrivate = false)
        {
            if (files == null || files.Count == 0)
                return BadRequest("Không có file nào được gửi lên.");

            var pathMode = isPrivate ? ConfigConstants.Files.FolderUploadPrivate : ConfigConstants.Files.FolderUploadPublic;
            var uploadPath = Path.Combine(_iWebHostEnvironment.ContentRootPath, pathMode);
            if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

            var result = new List<object>();

            foreach (var file in files)
            {
                if (file.Length == 0) continue;

                var fileExt = Path.GetExtension(file.FileName);
                var fileName = $"{Guid.NewGuid()}{fileExt}";
                var filePath = Path.Combine(uploadPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var fileId = Guid.NewGuid();

                // Lưu metadata vào DB
                _iCore2Context.Query<string>(
                    "INSERT INTO FilesGlobal (ID, [File], FileName, Size, Extension, UserId) VALUES (@ID, @File, @FileName, @Size, @Extension, @UserId)",
                    new
                    {
                        ID = fileId,
                        File = $"/{pathMode}/{fileName}",
                        FileName = file.FileName,
                        Size = file.Length,
                        Extension = fileExt,
                        UserId = CurrentUser.UserID
                    });

                // Trả kết quả từng file
                result.Add(new
                {
                    fileId,
                    fileName = file.FileName,
                    url = $"{Request.Scheme}://{Request.Host}/api/file/view/{fileId}?isPrivate={isPrivate}",
                    size = file.Length
                });
            }

            return Ok(result);
        }

        [HttpGet("GetPublicToken")]
        [Authorize]
        public IActionResult GetPublicToken()
        {
            try
            {
                string userId = CurrentUser.UserID;

                string publicToken = CryptUtil.EncryptXor(userId, _iAppSettings.MinuteXorCrypt, _iAppSettings.SecretXorCrypt);

                return Content(publicToken, "text/plain", Encoding.UTF8);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error generating public token {ex.Message}");
            }
        }

        [HttpGet("View")]
        public async Task<IActionResult> View([FromQuery] string pathFile, string publicToken, bool isPrivate = false)
        {
            try
            {
                string userId = null;

                string source = "";

                string referer = Request.Headers["Referer"].ToString();
                string origin = Request.Headers["Origin"].ToString();
                source = !string.IsNullOrEmpty(referer) ? referer : origin;

                if (!string.IsNullOrEmpty(source) && source[source.Length - 1] == '/')
                {
                    source = source.Substring(0, source.Length - 1);
                }

                bool check = new string[]
                {
                    "https://127.0.0.1:20001", 
                    "https://185-fe.ddns.net:60517", 
                    "https://docs.google.com", 
                    "https://185-fe.ddns.net:61000", 
                    "http://127.0.0.1:3000", 
                    "http://localhost:3000", 
                    "http://127.0.0.1", "" +
                    "http://localhost", 
                    "127.0.0.1", 
                    "localhost", 
                    "https://localhost:7088", 
                    "http://127.0.0.1:20001", 
                    "http://localhost:20001", 
                    "https://127.0.0.1:20001", 
                    "https://localhost:20001", 
                    "https://185-fe.ddns.net:60516", 
                    "http://185-fe.ddns.net:60515", 
                    "https://185-fe.ddns.net:60519",
                    "https://trungtambaoton.hongvan.online",
                    "https://trungtambaoton-cms.hongvan.online"
                }.Any(p => source.StartsWith(p, StringComparison.OrdinalIgnoreCase));

                if (check)
                {
                    
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(pathFile))
                    {
                        return BadRequest("Path file is required");
                    }

                    if (string.IsNullOrEmpty(publicToken))
                    {
                        return BadRequest("Public token is required");
                    }

                    Tuple<int, string> dataXor = CryptUtil.CheckValidXor(publicToken, _iAppSettings.MinuteXorCrypt, _iAppSettings.SecretXorCrypt);

                    if (dataXor.Item1 != 0)
                    {
                        return StatusCode(401, "Public token invalid");
                    }

                    userId = dataXor.Item2;
                }

                string origialFolder = isPrivate ? AppContext.BaseDirectory : _iWebHostEnvironment.WebRootPath;

                string rootPath = Path.Combine(origialFolder, isPrivate ? ConfigConstants.Files.FolderUploadPrivate : ConfigConstants.Files.FolderUploadPublic);

                string fullPath = Path.Combine(rootPath, pathFile.Replace("/", "\\"));

                if (!System.IO.File.Exists(fullPath))
                {
                    return NotFound("File not found");
                }

                FileStream fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);

                string contentType = GetContentType(fullPath); // optional

                string fileName = Path.GetFileName(fullPath);

                return File(fileStream, contentType, fileName);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return StatusCode(500, $"Error get file: {ex.Message}");
            }
        }

        [HttpPost("Download")]
        [RequestSizeLimit(ConfigConstants.File.MAX_SIZE_FILE_3D_MB * 1024 * 1024)]
        [RequestTimeout(ConfigConstants.Configs.RequestTimeoutMinute * 60 * 1000)] // 5 minutes timeout
        [Authorize]
        public async Task<IActionResult> Download([FromBody] DownloadFileJS downloadFileJS)
        {
            try
            {
                string userId = CurrentUser.UserID;

                if (string.IsNullOrWhiteSpace(downloadFileJS.PathFile))
                {
                    return BadRequest("Path file is required");
                }

                string origialFolder = (downloadFileJS.IsPrivate ?? false) ? AppContext.BaseDirectory : _iWebHostEnvironment.WebRootPath;

                string rootPath = Path.Combine(origialFolder, (downloadFileJS.IsPrivate ?? false) ? ConfigConstants.Files.FolderUploadPrivate : ConfigConstants.Files.FolderUploadPublic);

                string fullPath = Path.Combine(rootPath, downloadFileJS.PathFile.Replace("/", "\\"));

                if (!System.IO.File.Exists(fullPath))
                {
                    return NotFound("File not found");
                }

                //FileStream fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);

                string contentType = GetContentType(fullPath); // optional

                string fileName = Path.GetFileName(fullPath);

                return PhysicalFile(fullPath, contentType, fileName);

                //  return File(fileStream, contentType, fileName);

                //return new FileStreamResult(fileStream, "video/mp4"); // Đảm bảo trả về video/mp4 đúng Content-Type
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return StatusCode(500, $"Error download file: {ex.Message}");
            }
        }

        [HttpPost("DownloadChunk")]
        [RequestSizeLimit(ConfigConstants.File.MAX_SIZE_FILE_3D_MB * 1024 * 1024)]
        [RequestTimeout(ConfigConstants.Configs.RequestTimeoutMinute * 60 * 1000)] // 5 minutes timeout
                                                                                   // [Authorize]
        public async Task<IActionResult> DownloadChunk([FromBody] DownloadFileJS downloadFileJS)
        {
            try
            {
                Console.WriteLine("a");

                string userId = CurrentUser.UserID;
                long fileLength = 0;
                string contentType = "";
                string fileName = "";
                string fullPath = "";
                byte[] zipFileBytes = null;

                if (!string.IsNullOrEmpty(downloadFileJS.ZipId))
                {
                    if (!_iMemoryCache.TryGetValue(downloadFileJS.ZipId, out zipFileBytes) || zipFileBytes == null)
                    {
                        return BadRequest("Zip data not found in memory");
                    }

                    fullPath = downloadFileJS.ZipId + ".zip";

                    contentType = GetContentType(fullPath) ?? "application/octet-stream"; // optional

                    fileName = Path.GetFileName(fullPath);

                    fileLength = zipFileBytes.Length;
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(downloadFileJS.PathFile))
                    {
                        return BadRequest("Path file is required");
                    }

                    string origialFolder = (downloadFileJS.IsPrivate ?? false) ? AppContext.BaseDirectory : _iWebHostEnvironment.WebRootPath;

                    string rootPath = Path.Combine(origialFolder, (downloadFileJS.IsPrivate ?? false) ? ConfigConstants.Files.FolderUploadPrivate : ConfigConstants.Files.FolderUploadPublic);

                    fullPath = Path.Combine(rootPath, downloadFileJS.PathFile.Replace("/", "\\"));

                    if (!System.IO.File.Exists(fullPath))
                    {
                        return NotFound("File not found");
                    }

                    contentType = GetContentType(fullPath) ?? "application/octet-stream"; // optional

                    fileName = Path.GetFileName(fullPath);

                    FileInfo fileInfo = new FileInfo(fullPath);

                    Response.Headers.Add("Last-Modified", fileInfo.LastWriteTimeUtc.ToString("R"));
                    Response.Headers.Add("ETag", $"\"{fileInfo.LastWriteTimeUtc.Ticks:x}\"");

                    fileLength = fileInfo.Length;
                }

                Response.Headers.Add("Accept-Ranges", "bytes");

                // Luôn trả về File-Size trong header
                Response.Headers.Add("File-Size", fileLength.ToString());
                Response.Headers.Add("Access-Control-Expose-Headers", "File-Size");

                string rangeHeader = Request.Headers["Content-Range"].ToString();

                if (!string.IsNullOrEmpty(rangeHeader))
                {
                    var range = Core.Utils.FileUtil.ParseRangeHeader(rangeHeader, fileLength);

                    long contentLength = range.Value.End - range.Value.Start + 1;

                    if (contentLength <= 0 || range.Value.Start >= fileLength || range.Value.End >= fileLength)
                    {
                        Response.StatusCode = StatusCodes.Status200OK;

                        Response.Headers.Add("Content-Range", $"bytes */{fileLength}");

                        return Content(null);
                    }

                    // Thử cách khác: đọc chính xác số bytes cần thiết
                    byte[] buffer = new byte[contentLength];

                    if (!string.IsNullOrEmpty(downloadFileJS.ZipId))
                    {
                        Array.Copy(zipFileBytes, range.Value.Start, buffer, 0, contentLength);
                    }
                    else
                    {
                        using (FileStream fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                        {
                            fileStream.Seek(range.Value.Start, SeekOrigin.Begin);

                            int bytesRead = await fileStream.ReadAsync(buffer, 0, (int)contentLength);
                        }
                    }

                    Response.StatusCode = StatusCodes.Status206PartialContent; // Partial content

                    Response.ContentLength = contentLength;

                    Response.Headers.Add("Content-Range", $"bytes {range.Value.Start}-{range.Value.End}/{fileLength}");

                    Response.Headers.Add("Content-Disposition", $"attachment; filename=\"{fileName}\"");

                    Response.ContentType = contentType;

                    return File(buffer, contentType, fileName);
                }

                // Return full file for non-range requests
                Response.Headers.Add("Content-Disposition", $"attachment; filename=\"{fileName}\"");

                return PhysicalFile(fullPath, contentType, fileName);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return StatusCode(500, $"Error download file: {ex.Message}");
            }
        }

        [HttpDelete("Delete")]
        [Authorize]
        public async Task<IActionResult> Delete([FromBody] DeleteFileJS deleteFileJS)
        {
            try
            {
                string userId = CurrentUser.UserID;

                if (string.IsNullOrEmpty(userId))
                {
                    return this.Failure("Data invalid");
                }

                if (deleteFileJS == null)
                {
                    return this.Failure("Data invalid");
                }

                if (deleteFileJS.PathFiles == null || deleteFileJS.PathFiles.Count <= 0)
                {
                    return this.Failure("Path file is required");
                }

                string origialFolder = "";

                string rootPath = "";

                string fullPath = "";

                List<string> pathFileDeleteSuccesses = new List<string>();
                List<string> pathFileDeleteFailures = new List<string>();

                DeleteFileItemJs deleteFileItem = null;

                for (int i = 0; i < deleteFileJS.PathFiles.Count; i++)
                {
                    deleteFileItem = deleteFileJS.PathFiles[i];

                    origialFolder = (deleteFileItem.IsPrivate ?? false) ? AppContext.BaseDirectory : _iWebHostEnvironment.WebRootPath;

                    rootPath = Path.Combine(origialFolder, (deleteFileItem.IsPrivate ?? false) ? ConfigConstants.Files.FolderUploadPrivate : ConfigConstants.Files.FolderUploadPublic);

                    fullPath = Path.Combine(rootPath, deleteFileItem.PathFile.Replace("/", "\\"));

                    if (System.IO.File.Exists(fullPath))
                    {
                        try
                        {
                            System.IO.File.Delete(fullPath);

                            pathFileDeleteSuccesses.Add(deleteFileItem.PathFile);

                            _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.FileGlobal, ActionConstants.Delete), LogActionConstants.Content.FileGlobal.Delete(userId, deleteFileItem.PathFile), DateTime.Now, HttpContext, deleteFileItem.PathFile, true);
                        }
                        catch
                        {
                            pathFileDeleteFailures.Add(deleteFileItem.PathFile);

                            _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.FileGlobal, ActionConstants.Delete), LogActionConstants.Content.FileGlobal.Delete(userId, deleteFileItem.PathFile), DateTime.Now, HttpContext, deleteFileItem.PathFile, false);
                        }
                    }
                }

                return this.Success("Delete successfully", new
                {
                    pathFileDeleteSuccesses,
                    pathFileDeleteFailures
                });
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return this.Failure(ex.ToString());
            }
        }

        [HttpPost("GetSize")]
        [RequestSizeLimit(ConfigConstants.File.MAX_SIZE_FILE_3D_MB * 1024 * 1024)]
        [RequestTimeout(ConfigConstants.Configs.RequestTimeoutMinute * 60 * 1000)] // 5 minutes timeout
                                                                                   // [Authorize]
        public async Task<IActionResult> GetSize([FromBody] GetSizeJS getSizeJS)
        {
            try
            {
                string userId = CurrentUser.UserID;
                long fileSize = 0;

                if (getSizeJS.Type == CloudConstants.DownloadTypes.Zip)
                {
                    if (getSizeJS.Zip == null)
                    {
                        return this.Failure("Data invalid");
                    }

                    if (string.IsNullOrEmpty(getSizeJS.Zip.ZipId))
                    {
                        return this.Failure("Data invalid");
                    }

                    if (getSizeJS.Zip.Items == null || getSizeJS.Zip.Items.Count <= 0)
                    {
                        return this.Failure("Data invalid");
                    }

                    //bool checkEmptyFile = getSizeJS.Zip.Items.Any(p => p.Files.Any(p => string.IsNullOrEmpty(p.Path)));

                    //if (checkEmptyFile)
                    //{
                    //    return this.Failure("Data invalid");
                    //}

                    TimeSpan expiredZip = TimeSpan.FromMinutes(60);

                    string pathPrivate = Path.Combine(AppContext.BaseDirectory, ConfigConstants.Files.FolderUploadPrivate);
                    string pathPublic = Path.Combine(_iWebHostEnvironment.WebRootPath, ConfigConstants.Files.FolderUploadPublic);

                    string pathFile = "";
                    string zipEntryPath = "";

                    using MemoryStream memoryStream = new MemoryStream();

                    using (ZipArchive zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, leaveOpen: true))
                    {
                        foreach (ZipItemJS zipItem in getSizeJS.Zip.Items)
                        {
                            if (zipItem.Files != null && zipItem.Files.Count > 0)
                            {
                                foreach (ZipItemFileJS zipItemFile in zipItem.Files)
                                {
                                    if (string.IsNullOrEmpty(zipItemFile.Path))
                                    {
                                        zipEntryPath = zipItem.Folder.Replace("\\", "/").TrimEnd('/') + "/";

                                        zipArchive.CreateEntry(zipEntryPath);

                                        continue;
                                    }

                                    if ((zipItemFile.IsPrivate ?? false))
                                    {
                                        pathFile = Path.Combine(pathPrivate, zipItemFile.Path);
                                    }
                                    else
                                    {
                                        pathFile = Path.Combine(pathPublic, zipItemFile.Path);
                                    }

                                    if (!System.IO.File.Exists(pathFile))
                                    {
                                        zipEntryPath = zipItem.Folder.Replace("\\", "/").TrimEnd('/') + "/";

                                        zipArchive.CreateEntry(zipEntryPath);

                                        continue;
                                    }

                                    if (string.IsNullOrEmpty(zipItem.Folder))
                                    {
                                        zipEntryPath = Path.GetFileName(pathFile).Replace("\\", "/");
                                    }
                                    else
                                    {
                                        zipEntryPath = Path.Combine(zipItem.Folder, Path.GetFileName(pathFile)).Replace("\\", "/");
                                    }

                                    zipArchive.CreateEntryFromFile(pathFile, zipEntryPath, CompressionLevel.Optimal);
                                }
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(zipItem.Folder))
                                {
                                    zipEntryPath = zipItem.Folder.Replace("\\", "/").TrimEnd('/') + "/";

                                    zipArchive.CreateEntry(zipEntryPath);
                                }
                            }
                        }
                    }

                    memoryStream.Position = 0;

                    fileSize = memoryStream.Length;

                    _iMemoryCache.Set(getSizeJS.Zip.ZipId, memoryStream.ToArray(), expiredZip);
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(getSizeJS.PathFile))
                    {
                        return this.Failure("Path file is required");
                    }

                    string origialFolder = (getSizeJS.IsPrivate ?? false) ? AppContext.BaseDirectory : _iWebHostEnvironment.WebRootPath;

                    string rootPath = Path.Combine(origialFolder, (getSizeJS.IsPrivate ?? false) ? ConfigConstants.Files.FolderUploadPrivate : ConfigConstants.Files.FolderUploadPublic);

                    string fullPath = Path.Combine(rootPath, getSizeJS.PathFile.Replace("/", "\\"));

                    if (!System.IO.File.Exists(fullPath))
                    {
                        return this.Failure("File not found");
                    }

                    fileSize = new FileInfo(fullPath).Length;
                }

                return this.Success("Get size file successfully", new
                {
                    size = fileSize
                });
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return StatusCode(500, $"Error get size file: {ex.Message}");
            }
        }

        //[HttpGet("view2/{fileId}")]
        //[Authorize]
        //public async Task<IActionResult> View(Guid fileId, bool isPrivate = false)
        //{
        //    var pathMode = isPrivate ? "UploadsPrivate" : "uploads";
        //    //var userId = CurrentUser.UserID;

        //    var fileRecord = _iCore2Context.Query<FilesGlobalModel>("select * from FilesGlobal where isnull(isdeleted,0) = 0 and id = @ID",new { ID= fileId }).FirstOrDefault();
        //    if (fileRecord == null)
        //        return NotFound();

        //    var safeFileName = fileRecord.File.TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        //    var filePath = Path.Combine(_uploadPath, safeFileName);

        //    if (!System.IO.File.Exists(filePath))
        //        return NotFound();

        //    var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        //    var contentType = GetContentType(fileRecord.FileName);
        //    return File(stream, contentType, fileRecord.FileName);
        //}

        private string GetContentType(string fileName)
        {
            FileExtensionContentTypeProvider fileExtensionContentTypeProvider = new FileExtensionContentTypeProvider();

            fileExtensionContentTypeProvider.Mappings[".glb"] = "model/gltf-binary";

            if (!fileExtensionContentTypeProvider.TryGetContentType(fileName, out var contentType))
            {
                contentType = "application/octet-stream";
            }

            return contentType;
        }

        [HttpGet("CompareSignStaff")]
        [Authorize]
        public async Task<IActionResult> CompareSignStaff([FromQuery] string pathFile, string staffId, bool isPrivate = false)
        {
            try
            {
                bool isPass = false;

                if (string.IsNullOrWhiteSpace(pathFile))
                {
                    return BadRequest("Path file is required");
                }

                if (string.IsNullOrWhiteSpace(staffId))
                {
                    return BadRequest("StaffId is required");
                }

                StaffModel staff = _iCore2Context.Query<StaffModel>("SELECT S.SignEncrypted FROM Staffs AS S JOIN Users AS U ON U.ID = S.UserID WHERE U.[Status] = 1 AND ISNULL(U.IsDeleted, 0) = 0 AND S.ID = @ID ", new
                {
                    ID = staffId
                }).FirstOrDefault();

                if (staff == null)
                {
                    return BadRequest("Staff not exist");
                }

                string signEncrypted = staff.SignEncrypted;

                string origialFolder = isPrivate ? AppContext.BaseDirectory : _iWebHostEnvironment.WebRootPath;

                string rootPath = Path.Combine(origialFolder, isPrivate ? ConfigConstants.Files.FolderUploadPrivate : ConfigConstants.Files.FolderUploadPublic);

                string fullPath = Path.Combine(rootPath, pathFile.Replace("/", "\\"));

                if (!System.IO.File.Exists(fullPath))
                {
                    return NotFound("File not found");
                }

                isPass = SignEncryptUtil.Compare(fullPath, signEncrypted);

                return this.Success("Compare sign successfully", new
                {
                    isPass
                });
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return StatusCode(500, $"Error get file: {ex.Message}");
            }
        }

        [HttpGet("CompareStampStaff")]
        [Authorize]
        public async Task<IActionResult> CompareStampStaff([FromQuery] string pathFile, string staffId, bool isPrivate = false)
        {
            try
            {
                bool isPass = false;

                if (string.IsNullOrWhiteSpace(pathFile))
                {
                    return BadRequest("Path file is required");
                }

                if (string.IsNullOrWhiteSpace(staffId))
                {
                    return BadRequest("StaffId is required");
                }

                StaffModel staff = _iCore2Context.Query<StaffModel>("SELECT S.StampEncrypted FROM Staffs AS S JOIN Users AS U ON U.ID = S.UserID WHERE U.[Status] = 1 AND ISNULL(U.IsDeleted, 0) = 0 AND S.ID = @ID ", new
                {
                    ID = staffId
                }).FirstOrDefault();

                if (staff == null)
                {
                    return BadRequest("Staff not exist");
                }

                string stampEncrypted = staff.StampEncrypted;

                string origialFolder = isPrivate ? AppContext.BaseDirectory : _iWebHostEnvironment.WebRootPath;

                string rootPath = Path.Combine(origialFolder, isPrivate ? ConfigConstants.Files.FolderUploadPrivate : ConfigConstants.Files.FolderUploadPublic);

                string fullPath = Path.Combine(rootPath, pathFile.Replace("/", "\\"));

                if (!System.IO.File.Exists(fullPath))
                {
                    return NotFound("File not found");
                }

                isPass = SignEncryptUtil.Compare(fullPath, stampEncrypted);

                return this.Success("Compare sign successfully", new
                {
                    isPass
                });
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return StatusCode(500, $"Error get file: {ex.Message}");
            }
        }

        [HttpGet("CompareWithStaff")]
        [Authorize]
        public async Task<IActionResult> CompareWithStaff([FromQuery] string pathFile, string staffId, bool isPrivate)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(pathFile)) return BadRequest("Path file is required");
                if (string.IsNullOrWhiteSpace(staffId)) return BadRequest("Staff ID is required");

                var staffData = _iCore2Context.Query<dynamic>(@"
                    SELECT S.SignEncrypted, SF.[File] as SignFile
                    FROM Staffs S 
                    LEFT JOIN StaffFiles SF ON SF.StaffID = S.ID AND SF.TypeFile = @SignTypeFile AND ISNULL(SF.IsDeleted, 0) = 0
                    JOIN Users U ON U.ID = S.UserID 
                    WHERE U.Status = 1 AND ISNULL(U.IsDeleted, 0) = 0 AND S.ID = @StaffId",
                    new { StaffId = staffId, SignTypeFile = (int)StaffConstants.TypeFile.Sign }
                ).FirstOrDefault();

                if (staffData == null) return BadRequest("Staff not found or inactive");

                string baseFolder = isPrivate ? AppContext.BaseDirectory : _iWebHostEnvironment.WebRootPath;
                string rootPath = Path.Combine(baseFolder, isPrivate ? ConfigConstants.Files.FolderUploadPrivate : ConfigConstants.Files.FolderUploadPublic);
                string fullPathInput = Path.Combine(rootPath, pathFile.Replace("/", Path.DirectorySeparatorChar.ToString()));
                if (!System.IO.File.Exists(fullPathInput)) return NotFound($"Input file not found: {pathFile}");

                var response = new CompareWithStaffResponse
                {
                    StaffId = staffId,
                    InputPath = pathFile,
                    LegacyMatch = false
                };

                if (!string.IsNullOrEmpty(staffData.SignFile))
                {
                    string fullPathStaffSign = Path.Combine(rootPath, ((string)staffData.SignFile).Replace("/", Path.DirectorySeparatorChar.ToString()));
                    if (System.IO.File.Exists(fullPathStaffSign))
                    {
                        // Options: ưu tiên Euclidean + AutoTolerance
                        var options = new SigUtil.SignatureCompareOptions
                        {
                            AlignMode = SignatureCompareUtil.AlignMode.Affine, // căn tốt hơn nếu có nghiêng/éo nhẹ
                            AutoTolerance = false,
                            ToleranceRadius = 7,          // thử 6–8 cho nét mảnh
                            ScoreMode = SignatureCompareUtil.PrimaryScoreMode.TolerantDice,
                            Threshold = 0.55,             // 0.55–0.60 tuỳ độ chặt
                            UseMetricGates = false,       // hoặc để true nhưng nới ngưỡng
                            SaveOverlay = true
                        };

                        string overlayAbs = Path.Combine(rootPath, "temp", "overlays", $"{Guid.NewGuid():N}.png");

                        var advancedResult = SigUtil.CompareFiles(
                            fullPathStaffSign,
                            fullPathInput,
                            options,
                            overlayAbs
                        );

                        if (!string.IsNullOrWhiteSpace(advancedResult.OverlayPath))
                        {
                            advancedResult.OverlayPath = Path
                                .GetRelativePath(rootPath, advancedResult.OverlayPath!)
                                .Replace(Path.DirectorySeparatorChar, '/');
                        }

                        // map đầy đủ để dễ debug
                        response.AdvancedMatch = new SigUtil.SignatureMatchResult
                        {
                            Pass = advancedResult.Pass,
                            Threshold = advancedResult.Threshold,
                            ToleranceRadius = advancedResult.ToleranceRadius,
                            CoverA = advancedResult.CoverA,
                            CoverB = advancedResult.CoverB,
                            Score = advancedResult.Score,
                            SSIM = advancedResult.SSIM,
                            Dice = advancedResult.Dice,
                            IoU = advancedResult.IoU,
                            Chamfer = advancedResult.Chamfer,
                            MatchShapes = advancedResult.MatchShapes,
                            DiceGateOk = advancedResult.DiceGateOk,
                            ChamferGateOk = advancedResult.ChamferGateOk,
                            MatchShapesGateOk = advancedResult.MatchShapesGateOk,
                            OverlayPath = advancedResult.OverlayPath
                        };
                    }
                }

                return this.Success("Compare signature with staff successfully", response);
            }
            catch (Exception ex)
            {
                LogServerService.LogError($"CompareWithStaff error: {ex}");
                return StatusCode(500, $"Error comparing signature with staff: {ex.Message}");
            }
        }

        //[HttpGet("CompareWithStaff")]
        //[Authorize]
        //public async Task<IActionResult> CompareWithStaff([FromQuery] string pathFile, string staffId, bool isPrivate)
        //{
        //    try
        //    {
        //        if (string.IsNullOrWhiteSpace(pathFile)) return BadRequest("Path file is required");
        //        if (string.IsNullOrWhiteSpace(staffId)) return BadRequest("Staff ID is required");

        //        var staffData = _iCore2Context.Query<dynamic>(@"
        //            SELECT S.SignEncrypted, SF.[File] as SignFile
        //            FROM Staffs S 
        //            LEFT JOIN StaffFiles SF ON SF.StaffID = S.ID AND SF.TypeFile = @SignTypeFile AND ISNULL(SF.IsDeleted, 0) = 0
        //            JOIN Users U ON U.ID = S.UserID 
        //            WHERE U.Status = 1 AND ISNULL(U.IsDeleted, 0) = 0 AND S.ID = @StaffId",
        //            new { StaffId = staffId, SignTypeFile = (int)StaffConstants.TypeFile.Sign }
        //        ).FirstOrDefault();

        //        if (staffData == null) return BadRequest("Staff not found or inactive");

        //        string baseFolder = isPrivate ? AppContext.BaseDirectory : _iWebHostEnvironment.WebRootPath;
        //        string rootPath = Path.Combine(baseFolder, isPrivate ? ConfigConstants.Files.FolderUploadPrivate : ConfigConstants.Files.FolderUploadPublic);
        //        string fullPathInput = Path.Combine(rootPath, pathFile.Replace("/", Path.DirectorySeparatorChar.ToString()));
        //        if (!System.IO.File.Exists(fullPathInput)) return NotFound($"Input file not found: {pathFile}");

        //        if (!string.IsNullOrEmpty(staffData.SignFile))
        //        {
        //            string fullPathStaffSign = Path.Combine(rootPath, ((string)staffData.SignFile).Replace("/", Path.DirectorySeparatorChar.ToString()));
        //            if (System.IO.File.Exists(fullPathStaffSign))
        //            {
        //                double advancedResult = SignEncryptUtil.CompareVision(
        //                    fullPathStaffSign,
        //                    fullPathInput
        //                );

        //                return this.Success("Compare sign successfully", new
        //                {
        //                    advancedResult
        //                });
        //            }
        //        }

        //        return this.Failure("Staff signature file not found or comparison failed.");
        //    }
        //    catch (Exception ex)
        //    {
        //        LogServerService.LogError($"CompareWithStaff error: {ex}");
        //        return StatusCode(500, $"Error comparing signature with staff: {ex.Message}");
        //    }
        //}

        public enum FileCollisionStrategy { Overwrite, Skip, AutoRename }

        public class CopyOneFileJS
        {
            public string Source { get; set; }  // ví dụ: "uploadPrivates/forms/{id}/files/bao cao cv edit.docx"
            public string Dest { get; set; }  // ví dụ: "uploadPrivates/formhanddings/{id}/files/bao cao cv edit.docx"
        }

        [HttpPost("CopyFile")]
        [RequestTimeout(ConfigConstants.Configs.RequestTimeoutMinute * 60 * 1000)]
        [Authorize]
        public async Task<IActionResult> CopyFile([FromBody] CopyOneFileJS req)
        {
            try
            {
                string userId = CurrentUser.UserID;
                if (string.IsNullOrEmpty(userId))
                    return this.Failure("User invalid");

                if (req == null || string.IsNullOrWhiteSpace(req.Source) || string.IsNullOrWhiteSpace(req.Dest))
                    return this.Failure("Source/Dest is required");

                // Root for private files (same as your Upload for private)
                string root = AppContext.BaseDirectory;

                // Normalize & combine to absolute paths
                string normSrc = req.Source.Replace('\\', '/');
                string normDest = req.Dest.Replace('\\', '/');

                string srcFull = Path.GetFullPath(Path.Combine(root, normSrc));
                string destFull = Path.GetFullPath(Path.Combine(root, normDest));

                // Security: prevent path traversal outside root
                if (!srcFull.StartsWith(root, StringComparison.OrdinalIgnoreCase) ||
                    !destFull.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                {
                    return this.Failure("Invalid path");
                }

                if (!System.IO.File.Exists(srcFull))
                    return this.Failure("Source file not found");

                // Ensure destination directory exists
                string? destDir = Path.GetDirectoryName(destFull);
                if (string.IsNullOrEmpty(destDir))
                    return this.Failure("Destination path invalid");
                Directory.CreateDirectory(destDir);

                // Copy (overwrite = true)
                System.IO.File.Copy(srcFull, destFull, overwrite: true);

                // (Optional) preserve timestamps
                var ctime = System.IO.File.GetCreationTime(srcFull);
                var mtime = System.IO.File.GetLastWriteTime(srcFull);
                System.IO.File.SetCreationTime(destFull, ctime);
                System.IO.File.SetLastWriteTime(destFull, mtime);

                long sizeBytes = new FileInfo(destFull).Length;
                long sizeKB = Core.Utils.FileUtil.GetSizeKB(sizeBytes);

                return this.Success("Copy successfully", new
                {
                    source = req.Source,
                    dest = req.Dest,
                    size = sizeKB,
                    fileName = Path.GetFileName(destFull)
                });
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return this.Failure(ex.ToString());
            }
        }

        public sealed class CompareWithStaffResponse
        {
            public string StaffId { get; init; } = default!;
            public string InputPath { get; init; } = default!;
            public bool LegacyMatch { get; init; } = false;

            // dùng đúng nested type để tránh CS0246/CS0029
            public SigUtil.SignatureMatchResult? AdvancedMatch { get; set; }
        }
    }
}
