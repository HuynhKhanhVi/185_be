using AIDI.API.Controllers.CMSs;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Users;
using AIDI.Model.Config;
using AIDI.Model.Databases.Provinces;
using AIDI.Model.Databases.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AIDI.API.Controllers.Provinces
{
    public class ProvinceController : CMSController
    {
        private ICore2Context _iCore2Context;

        public ProvinceController(IHttpContextAccessor accessor, ICore2Context iCore2Context) : base(accessor)
        {
            _iCore2Context = iCore2Context;
        }

        /// <summary>
        /// Lấy danh sách tỉnh/thành
        /// </summary>
        [HttpGet("GetList")]
        public IActionResult GetList()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                List<ProvinceModel> provinces = _iCore2Context.Query<ProvinceModel>("EXEC SP_GetListProvince").ToList();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new 
                { 
                    provinces = provinces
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
