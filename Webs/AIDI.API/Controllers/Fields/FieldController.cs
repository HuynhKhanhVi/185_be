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
using AIDI.Core.Services.Provinces;
using AIDI.Model.Databases.Fields;
using AIDI.Core.Services.Fields;
using Microsoft.AspNetCore.Http;

namespace AIDI.API.Controllers.Districts
{
    public class FieldController : CMSController
    {
        private ICore2Context _iCore2Context;
        private IFieldService _iFieldService;

        public FieldController(IHttpContextAccessor accessor, ICore2Context iCore2Context, IFieldService iFieldService) : base(accessor)
        {
            _iCore2Context = iCore2Context;
            _iFieldService = iFieldService;
        }
       

        /// <summary>
        /// Lấy danh sách lĩnh vực dropdown
        /// </summary>
        [HttpGet("GetListDropdown")]
        public IActionResult GetListDropdown()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                List<FieldModel> fields = _iFieldService.GetListDropdown();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    fields = fields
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
        /// Lấy danh sách lĩnh vực
        /// </summary>
        [HttpGet("GetList")]
        public IActionResult GetList()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                List<FieldModel> fields = _iFieldService.GetList();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    fields = fields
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
