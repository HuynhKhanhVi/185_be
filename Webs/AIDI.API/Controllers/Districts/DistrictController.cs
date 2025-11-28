using AIDI.API.Controllers.CMSs;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Config;
using AIDI.Model.Databases.Provinces;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System;
using AIDI.Model.Databases.Districts;
using Microsoft.AspNetCore.Http;

namespace AIDI.API.Controllers.Districts
{
    public class DistrictController : CMSController
    {
        private ICore2Context _iCore2Context;

        public DistrictController(IHttpContextAccessor accessor, ICore2Context iCore2Context) : base(accessor)
        {
            _iCore2Context = iCore2Context;
        }

        /// <summary>
        /// Lấy danh sách quận/huyện theo quận/huyện
        /// </summary>
        [HttpGet("GetListByProvince")]
        public IActionResult GetListByProvince(string provinceId)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                List<DistrictModel> districts = _iCore2Context.Query<DistrictModel>("EXEC SP_GetListDistrictByProvince @ProvinceID", new
                {
                    ProvinceID = provinceId
                }).ToList();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    districts = districts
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
