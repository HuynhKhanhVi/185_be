using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Websites;
using AIDI.Define;
using AIDI.JS.Websites.Contacts;
using AIDI.JS.Websites.Menu;
using AIDI.Model.Config;
using AIDI.Model.Databases.ContactManagements;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace AIDI.API.Controllers.ContactManagements
{
    public class ContactMangementsController : CMSController
    {
        private readonly IContactManagementsService _iContactManagementsService;
        public ContactMangementsController(
            IHttpContextAccessor accessor,
            IContactManagementsService iContactManagementsService
        ) : base(accessor)
        {
            _iContactManagementsService = iContactManagementsService;
        }

        /// <summary>
        /// Danh sách liên hệ
        /// </summary>
        [HttpPost("Lists")]
        [Authorize(FunctionConstants.ContactWebsites, ActionConstants.View)]
        public IActionResult ViewAll([FromBody] FilterMenuJS payload)
        {
            try
            {
                payload.page = payload.page > 1 ? payload.page : 1;
                payload.pageSize = payload.pageSize > 1 ? payload.pageSize : PageSizeConstants.RATING;

                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Tuple<List<ContactManagementsModel>, int> data = _iContactManagementsService.GetList(
                    payload.page, payload.pageSize, payload.searchKey, payload.fromTime, payload.toTime, payload.statusList, payload.sortType
                );

                List<ContactManagementsModel> contacts = data.Item1;
                int total = data.Item2;

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    contacts,
                    total
                };
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);

            }
            catch(Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Xóa contact multiple
        /// </summary>
        [HttpPost("Delete")]
        [Authorize]
        public IActionResult Delete([FromBody] DeleteMenuJS menuJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                bool exec = _iContactManagementsService.DeleteMultiple(menuJS.ids);

                if (!exec)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.Contact.DeleteFailure, headerLanguage), data: resultJs);
                }
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.Contact.DeleteSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Lấy chi tiết
        /// </summary>
        [HttpGet("GetById")]
        [Authorize]
        public IActionResult GetById(string id) 
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                ContactManagementsModel contact = _iContactManagementsService.GetById(id);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    contact
                };
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpPost("ChangeStatusSuccess")]
        [Authorize]
        public IActionResult ChangeStatusSuccess([FromBody] ChangeStatusSuccessJS successJs)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                ContactManagementsModel contact = _iContactManagementsService.GetById(successJs.ID);
                if (contact == null) 
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.Contact.NotFound, headerLanguage), data: resultJs);
                }

                bool exec = _iContactManagementsService.ChangeStatusSuccess(successJs.ID, successJs.Solution, CurrentUser.UserID);

                if (!exec)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.Contact.SolutionFailure, headerLanguage), data: resultJs);
                }
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.Contact.SolutionSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex) 
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpPost("ChangeSpam")]
        [Authorize]
        public IActionResult ChangeSpam([FromBody] ChangeStatusSpamJS spamJs)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                ContactManagementsModel contact = _iContactManagementsService.GetById(spamJs.ID);
                if (contact == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.Contact.NotFound, headerLanguage), data: resultJs);
                }

                bool exec = _iContactManagementsService.ChangeStatusSpam(spamJs.ID, CurrentUser.UserID);

                if (!exec)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.Contact.SpamFailure, headerLanguage), data: resultJs);
                }
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Websites.Contact.SpamSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
    }
}
