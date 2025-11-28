using AIDI.API.Controllers.CMSs;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Folders;
using AIDI.Core.Services.Users;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Config;
using AIDI.Model.Databases.Users;
using Microsoft.AspNetCore.Mvc;
using System;
using Microsoft.AspNetCore.Http;

namespace AIDI.API.Controllers.SendCodes
{
    public class SendCodeController : CMSController
    {
        private ICore2Context _iCore2Context;
        private IUserService _iUserService;
        private IFolderService _iFolderService;
        private ILogActionService _iLogActionService;

        public SendCodeController(IHttpContextAccessor accessor, ICore2Context iCore2Context, IUserService iUserService, IFolderService iFolderService, ILogActionService iLogActionService) : base(accessor)
        {
            _iCore2Context = iCore2Context;
            _iUserService = iUserService;
            _iFolderService = iFolderService;
            _iLogActionService = iLogActionService;
        }

        /// <summary>
        /// Gửi code gmail xóa Folder
        /// </summary>
        [HttpGet("SendCodeGmailDeleteFolder")]
        public IActionResult SendCodeGmailDeleteFolder(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.PinSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
    }
}
