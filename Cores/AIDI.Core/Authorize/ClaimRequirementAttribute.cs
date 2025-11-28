using Microsoft.AspNetCore.Mvc;
using AIDI.Define;
using Microsoft.AspNetCore.Mvc.Filters;
using AIDI.Core.Services.Users;
using AIDI.Model.Databases.Users;
using Microsoft.AspNetCore.Http;
using System.Linq;
using AIDI.Model.Databases.Roles;
using System.Collections.Generic;
using AIDI.Core.Services.Roles;
using AIDI.Model.Databases.Permissions;
using AIDI.Core.Services.Permissions;
using AIDI.Core.Services.UserConcurrentlies;
using AIDI.Model.Databases.UserConcurrentlies;

namespace AIDI.Core.Authorize
{
    public class ClaimRequirementAttribute : TypeFilterAttribute
    {
        public ClaimRequirementAttribute(RoleConstants.Roles role = RoleConstants.Roles.None, string function = "", string action = "") : base(typeof(ClaimRequirementFilter))
        {
            Arguments = new object[] { role, function, action };
        }
    }

    public class ClaimRequirementFilter : IAuthorizationFilter
    {
        private readonly string _function;
        private readonly string _action;
        private readonly RoleConstants.Roles _role;
        private readonly IUserConcurrentlyService _iUserConcurrentlyService;

        public ClaimRequirementFilter(RoleConstants.Roles role, string function, string action, IUserConcurrentlyService iUserConcurrentlyService)
        {
            _function = function;
            _action = action;
            _role = role;
            _iUserConcurrentlyService = iUserConcurrentlyService;
        }

        public void OnAuthorization(AuthorizationFilterContext authorizationFilterContext)
        {
            bool isAuthenticated = authorizationFilterContext.HttpContext.User.Identity.IsAuthenticated;

            if (!isAuthenticated)
            {
                authorizationFilterContext.Result = new JsonResult(
                                             new { message = "Chưa đăng nhập" })
                { StatusCode = StatusCodes.Status401Unauthorized };
            }
            else
            {
                string id = authorizationFilterContext.HttpContext.User.Claims.FirstOrDefault(x => x.Type == "id").Value;

                UserModel userModel = new UserService().GetCacheUser2(id);

                if (userModel == null)
                {
                    authorizationFilterContext.Result = new JsonResult(
                                              new { message = "Chưa đăng nhập" })
                    { StatusCode = StatusCodes.Status401Unauthorized };
                }
                else if (userModel.Status == (int)UserConstants.Statuses.Disable)
                {
                    authorizationFilterContext.Result = new JsonResult(
                                              new { message = "Tài khoản bị khoá" })
                    { StatusCode = StatusCodes.Status401Unauthorized };
                }
                else if (userModel.Status == (int)UserConstants.Statuses.DisableTemporary)
                {
                    authorizationFilterContext.Result = new JsonResult(
                                              new { message = "Tài khoản bị tạm khoá" })
                    { StatusCode = StatusCodes.Status401Unauthorized };
                }

                List<UserConcurrentlyModel> userConcurrentlies = _iUserConcurrentlyService.GetRoleByUser(userModel.ID);

                if (userConcurrentlies.Any(p => p.IsAdmin == true))
                {

                }
                else
                {
                    if (_role != RoleConstants.Roles.None)
                    {
                        switch (_role)
                        {
                            case RoleConstants.Roles.Admin:
                                if (!userConcurrentlies.Any(p => p.IsAdmin == true))
                                {
                                    authorizationFilterContext.Result = new JsonResult(
                                                  new { message = "Bạn không có quyền" })
                                    { StatusCode = StatusCodes.Status403Forbidden };
                                }
                                break;
                        }
                    }
                    else if (!string.IsNullOrEmpty(_function) && !string.IsNullOrEmpty(_action))
                    {
                        bool checkHavePermission = new PermissionService().CheckHavePermissionByFuntionAction(userConcurrentlies.Select(p => p.RoleID), _function, _action);

                        if (!checkHavePermission)
                        {
                            authorizationFilterContext.Result = new JsonResult(
                                                 new { message = "Bạn không có quyền" })
                            { StatusCode = StatusCodes.Status403Forbidden };
                        }
                    }
                }
            }
        }
    }
}