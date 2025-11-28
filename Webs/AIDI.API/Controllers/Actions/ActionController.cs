using AIDI.API.Controllers.CMSs;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Config;
using AIDI.Model.Databases.Functions;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using AIDI.Model.Databases.Actions;
using System.Linq;
using AIDI.Core.Authorize;
using Microsoft.AspNetCore.Http;

namespace AIDI.API.Controllers.Actions
{
    public class ActionController : CMSController
    {
        private ICore2Context _iCore2Context;

        public ActionController(IHttpContextAccessor accessor, ICore2Context iCore2Context) : base(accessor)
        {
            _iCore2Context = iCore2Context;
        }

        /// <summary>
        /// Lấy danh sách chức năng
        /// </summary>
        [HttpGet("GetList")]
        [Authorize]
        public IActionResult GetList()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                List<ActionModel> actions = _iCore2Context.Query<ActionModel>("EXEC SP_GetListAction", new
                {

                }).ToList();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    actions = actions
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
