using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.CloudCDNs;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.ConfigPageSections;
using AIDI.Core.Utils;
using AIDI.Define;
using AIDI.JS.CloudCDNs;
using AIDI.JS.Websites.Configs;
using AIDI.Model.Config;
using AIDI.Model.Databases.ConfigPageSections;
using AIDI.Model.Systems.CloudCDNs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace AIDI.API.Controllers.ConfigPageSections
{
    public class ConfigPageSectionsController : CMSController
    {
        private readonly IConfigPageSectionsService _iConfigPageSectionsService;
        private ICloudCDNUploadQueueService _iCloudCDNUploadQueueService;
        public ConfigPageSectionsController(
            IHttpContextAccessor accessor,
            IConfigPageSectionsService iConfigPageSectionsService,
            ICloudCDNUploadQueueService iCloudCDNUploadQueueService
        ) : base(accessor)
        {
            _iConfigPageSectionsService = iConfigPageSectionsService;
            _iCloudCDNUploadQueueService = iCloudCDNUploadQueueService;
        }

        [HttpPost("UploadSingle")]
        [Authorize]
        public async Task<IActionResult> UploadSingleClound([FromForm] UploadConfigJS upload)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userId = CurrentUser.UserID;
                object res = null;
                List<IFormFile> files = Request.Form.Files.ToList();
                ResponseUploadFileModel responseUploadFile = null;
                UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();
                if (files.Count > 0)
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
                        else
                        {
                            string message = CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_INVALID();

                            return ResponseServerExtension.Failure(this, message: message);
                        }
                    }

                    string folder = PathConstant.Websites.File;

                    uploadFileJS.File = files[0];
                    uploadFileJS.IsPrivate = false;
                    uploadFileJS.Folder = folder;

                    responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);

                    res = new
                    {
                        responseUploadFile.Data,
                        extension = FileUtil.GetExtension(files[0])
                    };
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = res;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Calendar.UpdateSuccessfully, headerLanguage), data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpPut("Update")]
        [Authorize]
        public IActionResult UpdateSection([FromBody] ConfigPage updateJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userId = CurrentUser.UserID;

                ConfigPageSectionsModel data = _iConfigPageSectionsService.GetBySectionKey(updateJS.SectionKey);
                if (data == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.ConfigPage.NotFound, headerLanguage), data: resultJs);
                }

                bool exec = _iConfigPageSectionsService.Update(updateJS.SectionKey, updateJS.Content, updateJS.IsVisible, userId);

                if (!exec)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.ConfigPage.UpdatedFailure, headerLanguage), data: resultJs);
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.ConfigPage.UpdatedSuccessfully, headerLanguage), data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpPut("UpdateMultiple")]
        [Authorize]
        public IActionResult UpdateMultipleSection([FromBody] UpdateConfigPageJS updateJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userId = CurrentUser.UserID;

                if (updateJS.sections == null || !updateJS.sections.Any())
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.ConfigPage.SectionsEmpty, headerLanguage), data: resultJs);
                }

                var validKeys = _iConfigPageSectionsService.GetAllSectionKey();

                var invalidKeys = updateJS.sections
                        .Where(s => !validKeys.Contains(s.SectionKey))
                        .Select(s => s.SectionKey)
                        .ToList();

                if (invalidKeys.Any())
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.ConfigPage.SectionInvalid, headerLanguage), data: resultJs);
                }

                bool exec = _iConfigPageSectionsService.UpdateMultiple(updateJS.sections, userId);

                if (!exec)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.ConfigPage.UpdatedFailure, headerLanguage), data: resultJs);
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.ConfigPage.UpdatedSuccessfully, headerLanguage), data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("ListSection")]
        [Authorize(FunctionConstants.ConfigWebsite, ActionConstants.View)]
        public IActionResult ListSection()
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<ConfigPageSectionsModel> sections = _iConfigPageSectionsService.GetConfigPage();
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    sections
                };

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
