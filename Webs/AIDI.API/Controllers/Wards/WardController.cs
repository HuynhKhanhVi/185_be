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
using AIDI.Model.Databases.Wards;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace AIDI.API.Controllers.Wards
{
    public class WardController : CMSController
    {
        private ICore2Context _iCore2Context;

        public WardController(IHttpContextAccessor accessor, ICore2Context iCore2Context) : base(accessor)
        {
            _iCore2Context = iCore2Context;
        }

        /// <summary>
        /// Lấy danh sách quận/huyện theo phường/xã
        /// </summary>
        [HttpGet("GetListByDistrict")]
        public IActionResult GetListByDistrict(string districtId)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                List<WardModel> wards = _iCore2Context.Query<WardModel>("EXEC SP_GetListWardByDistrict @DistrictID", new
                {
                    DistrictID = districtId
                }).ToList();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    wards = wards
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
