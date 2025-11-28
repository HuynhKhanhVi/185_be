using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using AIDI.Model;
using Newtonsoft.Json;
using System.Security.Principal;
using System.Threading.Tasks;
using System.Security.Claims;
using AIDI.Core.Services;
using AIDI.Model.Databases.Users;
using AIDI.Core.Services.Users;
using AIDI.Define;

namespace AIDI.Core.Authorize
{
    public class AuthenticateJWTAttribute : TypeFilterAttribute
    {
        public AuthenticateJWTAttribute() : base(typeof(AuthenticateJWTFilter))
        {
        }
    }

    //[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AuthenticateJWTFilter : IAuthorizationFilter
    {
        readonly string[] _claim;

        public AuthenticateJWTFilter() { }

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
            }
        }

        //public void CheckActive(AuthorizationFilterContext context, User user, bool checkChange = false)
        //{
        //    try
        //    {
        //        User tblUser;
        //        var cacheService = new CacheService();
        //        var userKey = string.Format(CacheKey.User.UserLogin, user.Id);
        //        var userCache = cacheService.Get<Dictionary<string, User>>(userKey);
        //        if (userCache != null)
        //        {
        //            tblUser = userCache.First().Value;
        //        }
        //        else
        //        {
        //            var sql = "select * from CMSUser with(nolock) where ID = @id";
        //            tblUser = new AIDIContext().Query<User>(sql, new { id = Convert.ToDecimal(user.Id) }).FirstOrDefault();
        //            userCache = new Dictionary<string, User>()
        //            {
        //                { userKey,tblUser}
        //            };
        //            cacheService.Set(userKey, userCache, CacheTimes.OneDay);
        //        }
        //    }
        //    catch { }
        //}
    }
}
