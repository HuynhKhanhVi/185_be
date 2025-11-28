using AIDI.API.Controllers.CMSs;
using AIDI.Core.Extensions;
using AIDI.Core.Filters;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.TaskExtend;
using AIDI.Define;
using AIDI.Model.Config;
using AIDI.Model.Databases.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using AIDI.Core.Authorize;

namespace AIDI.API.Controllers.Tasks
{
    public class TaskExtendController : CMSController
    {
        private readonly ITaskExtendService _iTaskExtendService;
        public TaskExtendController(IHttpContextAccessor accessor, ITaskExtendService taskExtendService): base(accessor)
        {
            _iTaskExtendService = taskExtendService;
        }

        /// <summary>
        /// Lấy danh sách xin gia hạn
        /// </summary>
        [HttpGet("GetList")]
        [Authorize]
        public IActionResult GetList(string TaskID, bool isTaskWork)
        {
            try
            {
                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);
                Dictionary<string, string> errors = new Dictionary<string, string>();

                var data = _iTaskExtendService.GetList(TaskID, isTaskWork);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = data;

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
