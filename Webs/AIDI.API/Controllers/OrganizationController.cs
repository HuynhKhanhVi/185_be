using AIDI.API.Controllers.CMSs;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Config;
using AIDI.Model.Databases.Districts;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using AIDI.Model.Databases.Jobs;
using System.Linq;
using AIDI.Model.Databases.Departments;
using AIDI.Model.Databases.Organizations;
using Microsoft.AspNetCore.Http;

namespace AIDI.API.Controllers
{
    public class OrganizationController : CMSController
    {
        private ICore2Context _iCore2Context;

        public OrganizationController(IHttpContextAccessor accessor, ICore2Context iCore2Context) : base(accessor)
        {
            _iCore2Context = iCore2Context;
        }

        /// <summary>
        /// Lấy danh sách tổ chức
        /// </summary>
        [HttpGet("GetList")]
        public IActionResult GetList()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                List<OrganizationModel> organizations = _iCore2Context.Query<OrganizationModel>("EXEC SP_GetListOrganization", new
                {

                }).ToList();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    organizations = organizations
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
