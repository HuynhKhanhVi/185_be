using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Services.Notifications;
using AIDI.Core.SignalR;
using AIDI.Define;
using AIDI.JS.Notifications;
using AIDI.Model.Config;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace AIDI.API.Controllers.Notifications
{
    public class NotificationsController : CMSController
    {
        private readonly INotificationService _iNotificationService;
        private readonly ISignalRHelperService _iSignalRService;
        public NotificationsController(
            IHttpContextAccessor accessor,
            INotificationService iNotificationService,
            ISignalRHelperService iSignalRService
            ) : base(accessor)
        {
            _iNotificationService = iNotificationService;
            _iSignalRService = iSignalRService;
        }

        [HttpPost("GetList")]
        [Authorize]
        public IActionResult GetList([FromBody] NotificationJS notificationJS)
        {
            ResultJs resultJs = new ResultJs();
            Dictionary<string, string> errors = new Dictionary<string, string>();
            string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

            notificationJS.To = !string.IsNullOrEmpty(notificationJS.To) ? notificationJS.To : CurrentUser.UserID;

            var result = _iNotificationService.GetList(notificationJS);

            resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
            resultJs.data = result;


            return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
        }

        [HttpGet("Read")]
        [Authorize]
        public IActionResult Read(string notiId)
        {
            ResultJs resultJs = new ResultJs();
            Dictionary<string, string> errors = new Dictionary<string, string>();
            string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
            string userId = CurrentUser.UserID;

            var result = _iNotificationService.Read(notiId);

            resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
            resultJs.data = new
            {
                userId,
                result
            };

            _iSignalRService.SendReloadNotification(userId, resultJs.data);

            return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
        }

        [HttpGet("ReadAll")]
        [Authorize]
        public IActionResult ReadAll()
        {
            ResultJs resultJs = new ResultJs();
            Dictionary<string, string> errors = new Dictionary<string, string>();
            string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
            string userId = CurrentUser.UserID;
            var result = _iNotificationService.ReadAll(CurrentUser.UserID);

            resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
            resultJs.data = new
            {
                userId,
                result
            };

            _iSignalRService.SendReloadNotification(userId, resultJs.data);

            return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
        }

        [HttpPatch("ReadByRefId")]
        [Authorize]
        public IActionResult ReadByRefId(string refId)
        {
            ResultJs resultJs = new ResultJs();

            string userId = CurrentUser.UserID;

            Dictionary<string, string> errors = new Dictionary<string, string>();

            string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

            var result = _iNotificationService.ReadByRefId(refId, userId);

            resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

            resultJs.data = result;

            return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
        }

        [HttpGet("Get")]
        [Authorize]
        public IActionResult Get(string id)
        {
            ResultJs resultJs = new ResultJs();

            string userId = CurrentUser.UserID;

            Dictionary<string, string> errors = new Dictionary<string, string>();

            string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

            var result = _iNotificationService.Get(id);

            resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

            resultJs.data = result;

            return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
        }
    }
}
