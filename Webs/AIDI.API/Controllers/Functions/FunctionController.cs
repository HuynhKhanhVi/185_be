using AIDI.API.Controllers.CMSs;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Config;
using AIDI.Model.Databases.Roles;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System;
using AIDI.Model.Databases.Functions;
using Microsoft.AspNetCore.Http;

namespace AIDI.API.Controllers.Functions
{
    public class FunctionController : CMSController
    {
        private ICore2Context _iCore2Context;

        public FunctionController(IHttpContextAccessor accessor, ICore2Context iCore2Context) : base(accessor)
        {
            _iCore2Context = iCore2Context;
        }

        /// <summary>
        /// Lấy danh sách màn hình
        /// </summary>
        [HttpGet("GetList")]
        public IActionResult GetList()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                List<FunctionModel> functions = _iCore2Context.Query<FunctionModel>("EXEC SP_GetListFunction", new
                {

                }).ToList();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    functions = functions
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
