using AIDI.Core.Caches;
using AIDI.Core.Services.Maintenances;
using AIDI.Core.Services.Users;
using AIDI.Core.SignalR;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Config;
using AIDI.Model.Databases.Maintenances;
using AIDI.Model.Databases.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OfficeOpenXml.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static AIDI.Define.LanguageConstants.KeyFiles;

namespace AIDI.Core.Authorize
{
    //[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AuthorizeAttribute : TypeFilterAttribute
    {
        public AuthorizeAttribute(string FunctionID = "", string Action = "") : base(typeof(AuthorizeTaskAttributeFilter))
        {
            Arguments = new object[] { FunctionID, Action };
        }
    }

    public class AuthorizeTaskAttributeFilter : IAuthorizationFilter
    {
        private readonly string? _functionId;
        private readonly string _action;
        private readonly ICore2Context _core2Context;
        private readonly ICacheService _cacheService;
        private readonly IMaintenanceSessionsService _maintenanceSessionsService;
        private readonly IMaintenanceAllowdUsersService _maintenanceAllowdUsersService;
        private readonly ISignalRHelperService _iSignalRHelperService;


        public AuthorizeTaskAttributeFilter(
            ICore2Context core2Context,
            ICacheService cacheService,
            IMaintenanceAllowdUsersService maintenanceAllowdUsersService,
            IMaintenanceSessionsService maintenanceSessionsService,
            ISignalRHelperService iSignalRHelperService,
            string FunctionID = null,
                string Action = "")
        {
            _cacheService = cacheService;
            _core2Context = core2Context;
            _functionId = FunctionID;
            _action = Action;
            _maintenanceAllowdUsersService = maintenanceAllowdUsersService;
            _maintenanceSessionsService = maintenanceSessionsService;
            _iSignalRHelperService = iSignalRHelperService;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            bool hasAllowAnonymous = false;
            //try
            //{
            hasAllowAnonymous = context.ActionDescriptor.EndpointMetadata
                      .Any(em => em.GetType() == typeof(AllowAnonymousAttribute));
            //}
            //catch (Exception ex)
            //{

            //}


            if (hasAllowAnonymous) return;

            bool IsAuthenticated = context.HttpContext.User.Identity.IsAuthenticated;


            if (!IsAuthenticated)
            {
                context.Result = new JsonResult(
                                             new { message = "UnMicrosoft.AspNetCore.Authorization.Authorized" })
                { StatusCode = StatusCodes.Status401Unauthorized };
                return;
            }

            //bool isAuthenticated = context.HttpContext.User.Identity.IsAuthenticated;

            if (!IsAuthenticated)
            {
                context.Result = new JsonResult(
                                             new { message = "Chưa đăng nhập" })
                { StatusCode = StatusCodes.Status401Unauthorized };
            }

            var userId = context.HttpContext.User.FindFirst(x => x.Type == "sub")?.Value;

            MaintenanceSessionsModel checkMaintenanceActive = _maintenanceSessionsService.GetMaintenanceActive();

            if (checkMaintenanceActive != null)
            {
                bool checkUserAllowed = _maintenanceAllowdUsersService.AllowedUserMaintenanceById(userId);

                if (!checkUserAllowed)
                {
                    //List<string> userIds = new List<string>()
                    //    {
                    //        userId
                    //    };
                    //_iSignalRHelperService.SendMaintenance(userIds, new
                    //{
                    //    active = 1,
                    //    countdown = true,
                    //    notAllowed = true,
                    //});
                    context.Result = new JsonResult(new
                    {
                        message = "Hệ thống đang bảo trì"
                    })
                    {
                        StatusCode = 800
                    };
                }
            }

            //else
            //{
            //    string id = context.HttpContext.User.Claims.FirstOrDefault(x => x.Type == "id").Value;

            //    UserModel userModel = new UserService().GetCacheUser2(id);

            //    if (userModel == null)
            //    {
            //        context.Result = new JsonResult(
            //                                  new { message = "Chưa đăng nhập" })
            //        { StatusCode = StatusCodes.Status401Unauthorized };
            //    }
            //    else if (userModel.Status == (int)UserConstants.Statuses.Disable)
            //    {
            //        context.Result = new JsonResult(
            //                                  new { message = "Tài khoản bị khoá" })
            //        { StatusCode = StatusCodes.Status401Unauthorized };
            //    }
            //    else if (userModel.Status == (int)UserConstants.Statuses.DisableTemporary)
            //    {
            //        context.Result = new JsonResult(
            //                                  new { message = "Tài khoản bị tạm khoá" })
            //        { StatusCode = StatusCodes.Status401Unauthorized };
            //    }
            //} 

            if (!string.IsNullOrWhiteSpace(_action) && !string.IsNullOrWhiteSpace(_functionId))
            {

                List<PermissionsConfig> functionClaims = _cacheService.GetOrSet(string.Format("function.Claims.{0}.", userId),
                    () => _core2Context.Query<PermissionsConfig>($"exec SP_GetPermissions_By_UserID '{userId}'").ToList(),
                    CacheTimes.FiveMinute);

                if (functionClaims == null || functionClaims.Count() == 0)
                {
                    context.Result = new JsonResult(new
                    {
                        message = "Không có quyền"
                    })
                    {
                        StatusCode = StatusCodes.Status403Forbidden
                    };

                }
                else
                {
                    bool? checkFun = false;

                    for (int i = 0; i < functionClaims.Count(); i++)
                    {
                        if (functionClaims[i].UniqueKey.ToString() == _functionId)
                        {
                            if (functionClaims[i].ActionNames.Trim() == _action.Trim())
                            {
                                checkFun = true;
                            }
                            //string[] actionList = functionClaims[i].ActionNames.Split(',');

                            //for (int j = 0; i < actionList.Count(); i++)
                            //{
                            //    if (actionList[j] == _action)
                            //    {
                            //        checkFun = true;
                            //    }
                            //}
                        }
                    }

                    if (checkFun == false)
                    {
                        context.Result = new JsonResult(new
                        {
                            message = "Access denied"
                        })
                        {
                            StatusCode = StatusCodes.Status403Forbidden
                        };
                    }

                }

            }
        }
    }
}
