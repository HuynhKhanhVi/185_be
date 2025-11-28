using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.SendEmails;
using AIDI.Core.Services.Departments;
using AIDI.Core.Services.Folders;
using AIDI.Core.Services.Staffs;
using AIDI.Core.Services.TemplateEmails;
using AIDI.Core.Services.UserConcurrentlies;
using AIDI.Core.Services.Users;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Config;
using AIDI.Model.Databases.Departments;
using AIDI.Model.Systems.Folders;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace AIDI.API.Controllers.Departments
{
    public class DepartmentController : CMSController
    {
        private readonly IDepartmentService _iDepartmentService;

        public DepartmentController(IHttpContextAccessor accessor, IDepartmentService iDepartmentService) : base(accessor)
        {
            _iDepartmentService = iDepartmentService;
        }

        /// <summary>
        /// Lấy danh sách phòng ban để hiển thị bộ lọc thư mục
        /// </summary>
        [HttpGet("GetListDropdown_FilterFolder")]
        [Authorize]
        public IActionResult GetListDropdown_FilterFolder()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<DepartmentModel> departments = _iDepartmentService.GetListDropdown_FilterFolder();

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    departments = departments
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
