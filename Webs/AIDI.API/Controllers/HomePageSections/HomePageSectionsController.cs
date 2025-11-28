using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.HomePageSections;
using AIDI.Define;
using AIDI.JS.Websites.HomePages;
using AIDI.Model.Config;
using AIDI.Model.Databases.HomePageSections;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AIDI.API.Controllers.HomePageSections
{
    public class HomePageSectionsController : CMSController
    {
        private readonly IHomePageSectionsService _iHomePageSectionsService;
        public HomePageSectionsController(IHttpContextAccessor accessor, IHomePageSectionsService iHomePageSectionService) : base(accessor)
        {
            _iHomePageSectionsService = iHomePageSectionService;
        }

        [HttpPut("Update")]
        [Authorize]
        public IActionResult UpdateSection([FromBody] HomePage updateJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userId = CurrentUser.UserID;

                HomePageSectionsModel data = _iHomePageSectionsService.GetBySectionKey(updateJS.SectionKey);
                if (data == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.HomePage.NotFound, headerLanguage), data: resultJs);
                }

                bool exec = _iHomePageSectionsService.Update(updateJS.SectionKey, updateJS.Content, updateJS.IsVisible, userId);

                if (!exec)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.HomePage.UpdatedFailure, headerLanguage), data: resultJs);
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.HomePage.UpdatedSuccessfully, headerLanguage), data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpPut("UpdateMultiple")]
        [Authorize]
        public IActionResult UpdateMultipleSection([FromBody] UpdateHomePageJS updateJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userId = CurrentUser.UserID;

                if (updateJS.sections == null || !updateJS.sections.Any())
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.HomePage.SectionsEmpty, headerLanguage), data: resultJs);
                }

                var validKeys = _iHomePageSectionsService.GetAllSectionKey();

                var invalidKeys = updateJS.sections
                        .Where(s => !validKeys.Contains(s.SectionKey))
                        .Select(s => s.SectionKey)
                        .ToList();

                if (invalidKeys.Any())
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.HomePage.SectionInvalid, headerLanguage), data: resultJs);
                }

                bool exec = _iHomePageSectionsService.UpdateMultiple(updateJS.sections, userId);

                if (!exec) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.HomePage.UpdatedFailure, headerLanguage), data: resultJs);
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.HomePage.UpdatedSuccessfully, headerLanguage), data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("ListSection")]
        [Authorize(FunctionConstants.HomeWebsites, ActionConstants.View)]
        public IActionResult ListSection()
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<HomePageSectionsModel> sections = _iHomePageSectionsService.GetHomePage();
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
