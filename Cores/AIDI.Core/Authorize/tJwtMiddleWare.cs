using AIDI.Dapper.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;

namespace AIDI.Core.Authorize
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;
        private static readonly ConcurrentDictionary<string, DateTime> _revokedTokens = new();

        public JwtMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public static void RevokeAccessToken(string accessToken)
        {
            _revokedTokens[accessToken] = DateTime.Now;
        }

        public async System.Threading.Tasks.Task Invoke(HttpContext context, IConfiguration configuration)
        {
            var path = context.Request.Path;
            var token = "";
            if (path.Value == "/SignalrHub")
            {
                token = context.Request.Query["access_token"];
            }
            else
            {
                token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            }

            if (!string.IsNullOrEmpty(token))
            {
                if (_revokedTokens.ContainsKey(token))
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;

                    return;
                }
            }

            if (token != null)
                attachUserToContext(context, configuration, token);
            await _next(context);
        }
        private void attachUserToContext(HttpContext context, IConfiguration configuration, string token)
        {
            try
            {
               
                var dbContext = context.RequestServices.GetService<ICore2Context>();

                JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
                var readToken = handler.ReadJwtToken(token);
                var userClaims = readToken.Claims;
                var UserID = userClaims.FirstOrDefault(x => x.Type == "sub").Value;

                var checkUser = dbContext.Query<dynamic>($"Select * from Users where Id='{UserID}' and ISNULL(IsDeleted,0) = 0");


                if (checkUser.Count() > 0)
                {
                    context.Items["UserClaims"] = userClaims;
                }
                else
                {
                    context.Items["UserClaims"] = null;
                }

                //var listGroups = dbContext.Query<SysMenu>($"exec sp_sys_LoadAllFuncsByUser '{UserID}'");

                //if (listGroups.Count() > 0)
                //{
                //    context.Items["FunctionClaims"] = listGroups;
                //}
                //else
                //{
                //    context.Items["FunctionClaims"] = null;
                //}

            }
            catch (Exception e)
            {
                // do nothing if jwt validation fails
                // user is not attached to context so request won't have access to secure routes
            }
        }
    }

}
