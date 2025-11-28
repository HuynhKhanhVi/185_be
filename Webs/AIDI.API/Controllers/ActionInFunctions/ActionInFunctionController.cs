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
using System.Linq;
using System;
using AIDI.Model.Databases.ActionInFunctions;
using AIDI.Model.Databases.Actions;
using Microsoft.AspNetCore.Authorization;
using AIDI.Core.Authorize;
using Microsoft.AspNetCore.Http;

namespace AIDI.API.Controllers.ActionInFunctions
{
    public class ActionInFunctionController : CMSController
    {
        private ICore2Context _iCore2Context;

        public ActionInFunctionController(IHttpContextAccessor accessor, ICore2Context iCore2Context) : base(accessor)
        {
            _iCore2Context = iCore2Context;
        }

        /// <summary>
        /// Lấy danh sách chức năng theo màn hình - Màn hình Phân quyền
        /// </summary>
        [AuthenticateJWT]
        [ClaimRequirement(function: FunctionConstants.Role, action: ActionConstants.Get)]
        [HttpGet("GetForScreenRole")]
        public IActionResult GetForScreenRole()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                List<ActionModel> actions = _iCore2Context.Query<ActionModel>("EXEC SP_GetListAction", new
                {

                }).ToList();

                List<FunctionModel> functions = _iCore2Context.Query<FunctionModel>("EXEC SP_GetListFunction", new
                {

                }).ToList();

                List<ActionInFunctionModel> actionInFunctions = _iCore2Context.Query<ActionInFunctionModel>("EXEC SP_GetListActionInFunction", new
                {

                }).ToList();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    actionInFunctions = actionInFunctions,
                    actions = actions,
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

        /// <summary>
        /// Lấy danh sách chức năng theo màn hình
        /// </summary>
        [HttpGet("GetList")]
        public IActionResult GetList()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                List<ActionInFunctionModel> actionInFunctions = _iCore2Context.Query<ActionInFunctionModel>("EXEC SP_GetListActionInFunction", new
                {

                }).ToList();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    actionInFunctions = actionInFunctions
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
