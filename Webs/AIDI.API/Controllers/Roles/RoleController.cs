using AIDI.API.Controllers.CMSs;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Config;
using AIDI.Model.Databases.Wards;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using AIDI.Model.Databases.Roles;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace AIDI.API.Controllers.Roles
{
    public class RoleController : CMSController
    {
        private ICore2Context _iCore2Context;

        public RoleController(IHttpContextAccessor accessor, ICore2Context iCore2Context) : base(accessor)
        {
            _iCore2Context = iCore2Context;
        }

        /// <summary>
        /// Lấy danh sách nhóm quyền
        /// </summary>
        [HttpGet("GetList")]
        public IActionResult GetList()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                List<RoleModel> roles = _iCore2Context.Query<RoleModel>("EXEC SP_GetListRole", new
                {

                }).ToList();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    roles = roles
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
        /// Lấy danh sách nhóm quyền
        /// </summary>
        [HttpGet("GetListForAccount")]
        public IActionResult GetListForAccount()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                List<RoleModel> roles = _iCore2Context.Query<RoleModel>("EXEC SP_GetListRole_Account", new
                {

                }).ToList();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    roles = roles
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
