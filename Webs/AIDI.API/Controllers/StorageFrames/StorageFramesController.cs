using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.StorageFrame;
using AIDI.Define;
using AIDI.Model.Config;
using AIDI.Model.Databases.RankingAwardTitles;
using AIDI.Model.Databases.StorageFrame;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace AIDI.API.Controllers.StorageFrames
{
    public class StorageFramesController : CMSController
    {
        private readonly IStorageFrameService _iStorageFrameService;
        public StorageFramesController(IHttpContextAccessor accessor, IStorageFrameService iStorageFrameService) : base(accessor)
        {
            _iStorageFrameService = iStorageFrameService;
        }

        /// <summary>
        /// Danh sách lưu trữ khung avatar
        /// </summary>
        [HttpGet("GetList")]
        [Authorize]
        public IActionResult GetList(int page = 1, int pageSize = 10, int TypeAward = 0)
        {
            try
            {
                page = page > 1 ? page : 1;
                pageSize = pageSize > 1 ? pageSize : 10;

                ResultJs resultJs = new ResultJs();
                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Tuple<List<StorageFrameModel>, int> data = _iStorageFrameService.GetStorageFrames(page, pageSize, TypeAward);

                List<StorageFrameModel> storage = data.Item1;
                int total = data.Item2;
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                resultJs.data = new
                {
                    storage,
                    total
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
