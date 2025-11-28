using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.CloudCDNs;
using AIDI.Core.Extensions;
using AIDI.Core.Filters;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Emails;
using AIDI.Core.Services.Folders;
using AIDI.Core.Services.Staffs;
using AIDI.Core.Services.Users;
using AIDI.Core.Utils;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.JS.CloudCDNs;
using AIDI.JS.Emails;
using AIDI.JS.Files;
using AIDI.JS.Tasks;
using AIDI.Model.Config;
using AIDI.Model.Databases.EmailFiles;
using AIDI.Model.Databases.Emails;
using AIDI.Model.Databases.EmailSignatures;
using AIDI.Model.Databases.FileData;
using AIDI.Model.Databases.Files;
using AIDI.Model.Databases.Staffs;
using AIDI.Model.Databases.Tasks;
using AIDI.Model.Databases.Users;
using AIDI.Model.Systems.CloudCDNs;
using AIDI.ViewModel.Staffs;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static AIDI.Define.ConfigConstants;


namespace AIDI.API.Controllers.Emails
{
    /// <summary>
    /// Controller for handling email-related operations.
    /// </summary>
    public class EmailsController : CMSController
    {
        private readonly ICore2Context _iCore2Context;
        private readonly IUserService _iUserService;
        private IFileService _iFileService;
        private readonly EmailsService _emailsService;
        private readonly IEmailsService _iEmailService;
        private IFileDataService _iFileDataService;
        private readonly IWebHostEnvironment _iWebHostEnvironment;
        private ICloudCDNUploadQueueService _iCloudCDNUploadQueueService;
        private readonly ILogActionService _iLogActionService;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailsController"/> class.
        /// </summary>
        /// <param name="accessor">The HTTP context accessor.</param>
        /// <param name="iCore2Context">The database context.</param>
        /// <param name="iUserService"></param>
        public EmailsController(IHttpContextAccessor accessor, IEmailsService iEmailsService, ICore2Context iCore2Context, IUserService iUserService, IWebHostEnvironment iWebHostEnvironment, ICloudCDNUploadQueueService iCloudCDNUploadQueueService, IFileService iFileService, IFileDataService iFileDataService, ILogActionService iLogActionService) : base(accessor)
        {
            _iCore2Context = iCore2Context;
            _iFileService = iFileService;
            _iUserService = iUserService;
            _iFileDataService = iFileDataService;
            _iWebHostEnvironment = iWebHostEnvironment;
            _emailsService = new EmailsService(null, _iCore2Context);
            _iCloudCDNUploadQueueService = iCloudCDNUploadQueueService;
            _iLogActionService = iLogActionService;
            _iEmailService = iEmailsService;
        }

        [HttpPost("send")]
        [Authorize]
        public async Task<IActionResult> SendEmailWithAttachments([FromForm] string email, bool isPrivate = true)
        {
            // 1. Parse Email từ JSON
            Email emailObj = null;
            try
            {
                emailObj = JsonConvert.DeserializeObject<Email>(email);
            }
            catch
            {
                return BadRequest("Dữ liệu email không hợp lệ!");
            }
            if (emailObj == null) return BadRequest("Thiếu thông tin email.");

            var files = new List<IFormFile>();

            if (Request.Form.Files != null && Request.Form.Files.Count > 0)
            {
                files = Request.Form.Files.ToList();
                string validateMessage = FileUtil.CheckValidateAllFile(files);
                if (validateMessage != "Sucess")
                    return ResponseServerExtension.Failure(this, message: validateMessage);
            }

            using (var transaction = _iCore2Context.BeginTransaction())
            {
                try
                {
                    string userId = CurrentUser.UserID;

                    string emailId = _emailsService.SendMail(emailObj, transaction, userId);
                    if (string.IsNullOrEmpty(emailId))
                    {
                        transaction.Rollback();
                        return StatusCode(500, new { success = false, message = "Không lưu được email!" });
                    }

                    var emailFileModels = new List<EmailFilesModel>();
                    ResponseUploadFileModel responseUploadFile = null;
                    UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();
                    foreach (var formFile in files)
                    {
                        if (formFile.Length > 0)
                        {
                            DateTime dateTimeNow = DateTime.Now;

                            int year = dateTimeNow.Year;
                            int month = dateTimeNow.Month;
                            int day = dateTimeNow.Day;
                            string folder = "";
                            folder = PathConstant.Emails.filesEmail.Replace("{0}", year.ToString()).Replace("{1}", month.ToString("D2")).Replace("{2}", day.ToString("D2")).Replace("{3}", userId);

                            uploadFileJS.File = formFile;
                            uploadFileJS.IsPrivate = true;
                            uploadFileJS.Folder = folder;

                            // Upload CDN
                            responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);

                            if (responseUploadFile == null || responseUploadFile.Status != 200)
                            {
                                transaction.Rollback();
                                return ResponseServerExtension.Failure(this, message: responseUploadFile?.Message ?? "Upload to CDN failed");
                            }

                            emailFileModels.Add(new EmailFilesModel
                            {
                                Id = Guid.NewGuid().ToString(),
                                EmailId = emailId,
                                FilePath = responseUploadFile.Data.Path,
                                FileName = responseUploadFile.Data.Name,
                                fileSize = formFile.Length,
                                Extension = Path.GetExtension(formFile.FileName),
                                CreatedDate = DateTime.Now
                            });
                        }
                    }

                    if (emailFileModels.Count > 0)
                    {
                        var success = _emailsService.AttachmentsMail(emailFileModels, transaction);
                        if (!success)
                        {
                            transaction.Rollback();
                            return StatusCode(500, "Không lưu được file đính kèm.");
                        }
                    }

                    transaction.Commit();
                    return Ok(new { success = true, message = "Gửi email và đính kèm thành công!" });
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return StatusCode(500, new { success = false, message = ex.Message });
                }
            }
        }

        [HttpGet("GetListStaff")]
        [Authorize]
        public IActionResult GetList()
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                List<StaffModel> staffs = _iCore2Context.Query<StaffModel>("EXEC spGetListStaff", new { }).ToList();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    staffs
                };
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpPost("archive")]
        [Authorize]
        public async Task<IActionResult> AddFileToArchiveAsync([FromForm] IFormFile file, [FromForm] string mimeType, [FromForm] string messageId, [FromForm] string filePath, [FromForm] string originalFilename, [FromForm] string fileSize, [FromForm] string folderId)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return ResponseServerExtension.Failure(this, message: "File không hợp lệ.");
                }

                string userId = CurrentUser.UserID;
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string fileId = Guid.NewGuid().ToString();
                var fileDatas = new List<FileDataModel>();

                // Validate file size and type
                string extensionFile = Path.GetExtension(originalFilename);
                if (Constants.EXTENSION_FILE_IMAGES.FirstOrDefault(p => p == extensionFile) != null)
                {
                    if (!FileUtil.CheckSizeImage(file))
                    {
                        string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                        return ResponseServerExtension.Failure(this, message: message);
                    }
                }
                else if (Constants.EXTENSION_FILE_SOUNDS.FirstOrDefault(p => p == extensionFile) != null)
                {
                    if (!FileUtil.CheckSizeSound(file))
                    {
                        string message = CheckDataMessageConstants.Global.FILE_SOUND_SIZE_MB_INVALID();

                        return ResponseServerExtension.Failure(this, message: message);
                    }
                }
                else if (Constants.EXTENSION_FILE_VIDEOS.FirstOrDefault(p => p == extensionFile) != null)
                {
                    if (!FileUtil.CheckSizeVideo(file))
                    {
                        string message = CheckDataMessageConstants.Global.FILE_VIDEO_SIZE_MB_INVALID();

                        return ResponseServerExtension.Failure(this, message: message);
                    }
                }
                else if (Constants.EXTENSION_FILE_DOCUMENTS.FirstOrDefault(p => p == extensionFile) != null)
                {
                    if (!FileUtil.CheckSizeDocument(file))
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

                UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();
                if (!FileUtil.CheckSizeDocument(file))
                {
                    return ResponseServerExtension.Failure(this, message: "Kích thước file vượt quá giới hạn cho phép.");
                }

                DateTime dateTimeNow = DateTime.Now;
                string folder = PathConstant.Storage.File
                    .Replace("{0}", dateTimeNow.Year.ToString())
                    .Replace("{1}", dateTimeNow.Month.ToString("D2"))
                    .Replace("{2}", dateTimeNow.Day.ToString("D2"))
                    .Replace("{3}", userId);

                // Upload file to CDN
                uploadFileJS.File = file;
                uploadFileJS.IsPrivate = true;
                uploadFileJS.Folder = folder;


                var responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);
                if (responseUploadFile == null || responseUploadFile.Status != 200)
                {
                    return ResponseServerExtension.Failure(this, message: responseUploadFile?.Message ?? "Upload file thất bại.");
                }

                // Save file data
                fileDatas.Add(new FileDataModel
                {
                    ID = Guid.NewGuid().ToString(),
                    FileID = fileId,
                    File = responseUploadFile.Data.Path,
                    FileName = responseUploadFile.Data.Name,
                    Extension = extensionFile,
                    Size = double.Parse(fileSize),
                    File2 = responseUploadFile.Data.Thumbnail
                });

                var fileModel = new FileModel
                {
                    ID = fileId,
                    Name = originalFilename,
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

                _iLogActionService.SaveLog(userId, LogActionConstants.GenerateType(FunctionConstants.File, ActionConstants.Create), LogActionConstants.Content.File.Create(userId, fileId), DateTime.Now, HttpContext, fileId);

                return ResponseServerExtension.Success(this, message: "File đã được thêm vào kho lưu trữ thành công.");
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.Message);
            }
        }

        /// <summary>
        /// Adds email signatures.
        /// </summary>
        /// <param name="createSignatureJS">The email signature model.</param>
        /// <returns>An IActionResult indicating the result of the operation.</returns>
        [HttpPost("addEmailSignatures")]
        [ValidateModel]
        public IActionResult AddEmailSignatures([FromForm] CreateSignatureJS createSignatureJS)
        {
            using (var transaction = _iCore2Context.BeginTransaction())
            {
                try
                {
                    ResultJs resultJs = new ResultJs();

                    Dictionary<string, string> errors = new Dictionary<string, string>();

                    string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                    string Id = Guid.NewGuid().ToString();

                    List<IFormFile> files = Request.Form.Files.ToList();

                    EmailSignaturesModel emailSignatures = new EmailSignaturesModel
                    {
                        ID = Id,
                        UserEmail = createSignatureJS.UserEmail,
                        SignatureName = createSignatureJS.SignatureName,
                        SignatureContent = createSignatureJS.SignatureContent,
                        IsDefault = createSignatureJS.IsDefault,
                        CreatedAt = createSignatureJS.CreatedAt,
                        UpdatedAt = createSignatureJS.UpdatedAt,
                        IsDeleted = createSignatureJS.IsDeleted,
                        IsReplyAndForward = createSignatureJS.IsReplyAndForward
                    };

                    // Assuming some logic here to save the email signature
                    bool success = _emailsService.AddEmailSignatures(emailSignatures, transaction);
                    if (success)
                    {
                        transaction.Commit();
                        return StatusCode(200, "Lưu chữ ký email thành công.");
                    } else
                    {
                         transaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.CreateFailure, headerLanguage), data: resultJs);
                    }

                }
                catch (Exception ex)
                {
                    LogServerService.LogError(ex.ToString());
                    return ResponseServerExtension.Failure(this, message: ex.Message);
                }
            }
                
        }

        [HttpGet("getEmailSignatures")]
        [Authorize]
        public IActionResult GetDetail(string userEmail)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                List<EmailSignaturesModel> emailsig = _iCore2Context.Query<EmailSignaturesModel>("EXEC spGetEmailSignatures @UserEmail", new { UserEmail = userEmail }).ToList();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    emailsig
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
        /// Deletes an email signature.
        /// </summary>
        /// <param name="signatureId">The ID of the signature to delete.</param>
        /// <returns>An IActionResult indicating the result of the operation.</returns>
        [HttpDelete("deleteEmailSignature")]
        [Authorize]
        public IActionResult DeleteEmailSignatureDelete(string signatureId)
        {
            try
            {
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                ResultJs resultJs = new ResultJs();

                bool execute = _iEmailService.Delete(signatureId);
                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.DeleteFailure, headerLanguage), data: resultJs);
                }

                return ResponseServerExtension.Success(this, message: "Email signature deleted successfully.");
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }


        [HttpPut("updateEmailSignature")]
        [Authorize]
        public IActionResult UpdateEmailSignature([FromForm] UpdateSignatureJS UpEmailsig)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string Id = Guid.NewGuid().ToString();

                List<IFormFile> files = Request.Form.Files.ToList();

                EmailSignaturesModel emailSignatures = new EmailSignaturesModel
                {
                    ID = UpEmailsig.ID,
                    UserEmail = UpEmailsig.UserEmail,
                    SignatureName = UpEmailsig.SignatureName,
                    SignatureContent = UpEmailsig.SignatureContent,
                    IsDefault = UpEmailsig.IsDefault,
                    CreatedAt = UpEmailsig.CreatedAt,
                    UpdatedAt = UpEmailsig.UpdatedAt,
                    IsDeleted = UpEmailsig.IsDeleted,
                    IsReplyAndForward = UpEmailsig.IsReplyAndForward
                };

                // Assuming some logic here to save the email signature
                bool success = _emailsService.Updates(emailSignatures);
                if (success)
                {
                    return StatusCode(200, "Update email thành công.");
                }
                else
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.CreateFailure, headerLanguage), data: resultJs);
                }

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.Message);
            }
        }


        [HttpPut("setDefaultSignature")]
        [Authorize]
        public IActionResult SetDefaultSignature(string signatureId)
        {
            try
            {
                bool success = _emailsService.SetDefaultSignal(signatureId);
                if (!success)
                {
                    return ResponseServerExtension.Failure(this, message: "Không set được chữ ký mặc định.");
                }
                return ResponseServerExtension.Success(this, message: "Set chữ ký mặc định email thành công.");
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.Message);
            }
        }

        [HttpPut("setSignatureReplyAndForWard")]
        [Authorize]
        public IActionResult SetSignatureReplyAndForWard(string signatureId)
        {
            try
            {
                bool success = _emailsService.SetSignalReplyAndForWard(signatureId);
                if (!success)
                {
                    return ResponseServerExtension.Failure(this);
                }
                return ResponseServerExtension.Success(this);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.Message);
            }
        }

    }

}