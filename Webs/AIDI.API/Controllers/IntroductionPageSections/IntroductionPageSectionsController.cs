using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.IntroductionPageSections;
using AIDI.Define;
using AIDI.JS.Websites.IntroductionPages;
using AIDI.Model.Config;
using AIDI.Model.Databases.IntroductionPageSections;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AIDI.API.Controllers.IntroductionPageSections
{
    public class IntroductionPageSectionsController : CMSController
    {
        private readonly IIntroductionPageSectionService _iIntroductionPageSectionService;

        public IntroductionPageSectionsController(
            IHttpContextAccessor accessor,
            IIntroductionPageSectionService iIntroductionPageSectionService
        ) : base(accessor)
        {
            _iIntroductionPageSectionService = iIntroductionPageSectionService;
        }

        [HttpPut("Update")]
        [Authorize]
        public IActionResult UpdateSection([FromBody] IntroPage updateJs)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                string userId = CurrentUser.UserID;

                IntroductionPageSectionsModel data = _iIntroductionPageSectionService.GetIntroductionBySectionKey(updateJs.SectionKey);

                if (data == null) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.IntroductionPage.NotFound, headerLanguage), data: resultJs);
                }
                bool exec = _iIntroductionPageSectionService.Update(updateJs.SectionKey, updateJs.Content, updateJs.IsVisible, userId);

                if (!exec) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.IntroductionPage.UpdatedFailure, headerLanguage), data: resultJs);
                }
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.IntroductionPage.UpdatedSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("ListSection")]
        [Authorize]
        public IActionResult ListSection()
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<IntroductionPageSectionsModel> sections = _iIntroductionPageSectionService.GetIntroduction();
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

        [HttpPut("UpdateMultiple")]
        [Authorize]
        public IActionResult UpdateMultipleSection([FromBody] UpdateIntroPageJS updateJS)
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

                var validKeys = _iIntroductionPageSectionService.GetAllSectionKey();

                var invalidKeys = updateJS.sections
                        .Where(s => !validKeys.Contains(s.SectionKey))
                        .Select(s => s.SectionKey)
                        .ToList();

                if (invalidKeys.Any())
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.IntroductionPage.SectionInvalid, headerLanguage), data: resultJs);
                }

                bool exec = _iIntroductionPageSectionService.UpdateMultiple(updateJS.sections, userId);

                if (!exec)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.IntroductionPage.UpdatedFailure, headerLanguage), data: resultJs);
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.IntroductionPage.UpdatedSuccessfully, headerLanguage), data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
    }
}
