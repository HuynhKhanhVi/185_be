using AIDI.API.Controllers.CMSs;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Define;
using AIDI.Model.Config;
using AIDI.ViewModel.Staffs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using AIDI.Core.Authorize;
using AIDI.Core.Services.Permissions;
using AIDI.Model.Databases.Permissions;
using AIDI.Core.Caches;

namespace AIDI.API.Controllers
{
    public class PermissionsController : CMSController
    {
        private readonly IPermissionService _iPermissionService;
        private readonly ICacheService _iCacheService;

        public PermissionsController(
            IHttpContextAccessor accessor,
            IPermissionService iPermissionService,
            ICacheService iCacheService
            ) : base(accessor)
        {
            _iPermissionService = iPermissionService;
            _iCacheService = iCacheService;
        }

        [HttpGet("Get")]
        //[Authorize(FunctionConstants.Permissions, ActionConstants.View)]
        public IActionResult GetList(string departmentID, string roleID)
        {
            try
            {
                List<PermissionsList> permissions = new List<PermissionsList>();

                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                permissions = _iPermissionService.GetListPermissionByRoleAndDepartment(roleID, departmentID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    data = permissions
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("GetByUserID")]
        [Authorize]
        public IActionResult GetByUserID()
        {
            try
            {
                List<PermissionsConfig> permissions = new List<PermissionsConfig>();

                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                permissions = _iPermissionService.GetPermissionsByUserId(CurrentUser.UserID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    data = permissions
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("Update")]
        [Authorize]
        //[Authorize(FunctionConstants.Permissions, ActionConstants.View)]
        public IActionResult Update(string departmentID, string roleID, string action, string functionID)
        {
            try
            {
                string userID = CurrentUser.UserID;

                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                bool check = _iPermissionService.UpdatePermission(departmentID, roleID, action, functionID, userID);

                if (check)
                {
                    resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                    _iCacheService.Clear();
                }
                else
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
                }

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("Clone")]
        [Authorize]
        public IActionResult Clone(string newDepartmentID, string newRoleID, string oldDepartmentID, string oldRoleID)
        {
            try
            {
                string userID = CurrentUser.UserID;

                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                bool check = _iPermissionService.ClonePermission(newDepartmentID, newRoleID, oldDepartmentID, oldRoleID, userID);

                if (check)
                {
                    resultJs.status = (int)ResponseServerStatusCodeConstants.Success;
                    _iCacheService.Clear();
                }
                else
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
                }

                resultJs.data = null;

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
