using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using AIDI.Model.Config;
using AIDI.Redis;
using AIDI.Define;

namespace AIDI.Core.Authorize
{
    public class ApiProtectorAttribute : TypeFilterAttribute
    {
        public ApiProtectorAttribute(int limit, int timeMinute, int penaltyMinute) : base(typeof(ApiProtectorFilter))
        {
            Arguments = new object[] { limit, timeMinute, penaltyMinute };
        }
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class ApiProtectorFilter : Attribute, IAuthorizationFilter
    {
        private readonly int limit;
        private readonly int timeMinute;
        private readonly int penaltyMinute;
        /// <summary>
        /// limit: time 
        /// </summary>
        /// <param name="limit">number request</param>
        /// <param name="time"></param>
        public ApiProtectorFilter(int limit, int timeMinute, int penaltyMinute)
        {
            this.limit = limit;
            this.timeMinute = timeMinute;
            this.penaltyMinute = penaltyMinute;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            RedisDictionary redis = new RedisDictionary();
            List<DDoSBlackList> blackList = new List<DDoSBlackList>();
            redis.TryGetValue(CacheKeyConstants.DDoS.DDOS, CacheKeyConstants.DDoS.DDOS_IP_LOCK, out blackList);

            string method = context.HttpContext.Request.Path.Value;
            string ip = context.HttpContext?.Connection?.RemoteIpAddress?.ToString();

            if (blackList != null)
            {
                List<DDoSBlackList> blackListIndex = blackList.Where(x => x.IP == ip).ToList();
                if (blackListIndex != null)
                {
                    bool unlock = true;
                    foreach (var item in blackListIndex)
                    {
                        //Check Time Lock IP been lock
                        var timelock = (DateTime.Now - item.LockDate).TotalMinutes;
                        if (timelock <= item.LockInTime && timelock > 0)
                        {
                            unlock = false;
                            context.Result = new JsonResult(
                                                       new { message = $"lock DDoS penatily {penaltyMinute} minute" })
                            { StatusCode = StatusCodes.Status429TooManyRequests };
                        }
                    }

                    if (unlock)
                    {
                        blackList = blackList.Where(x => x.IP != ip).ToList();
                        redis.Add(CacheKeyConstants.DDoS.DDOS, CacheKeyConstants.DDoS.DDOS_IP_LOCK, blackList);
                    }
                }
            }
            else
            {
                blackList = new List<DDoSBlackList>();
            }

            var key = string.Format(CacheKeyConstants.DDoS.DDOS_IP_METHOD, ip, method);
            List<DDoS> dDoSes = new List<DDoS>();
            redis.TryGetValue(CacheKeyConstants.DDoS.DDOS, key, out dDoSes);

            var currentDate = DateTime.Now;
            if (dDoSes != null)
            {
                if (dDoSes.Count > 0)
                {
                    dDoSes = dDoSes.Where(x =>
                        (currentDate - x.RequestDate).TotalMinutes <= timeMinute
                        && (currentDate - x.RequestDate).TotalMinutes > 0)
                        .ToList();
                    if (dDoSes.Count >= limit)
                    {
                        //Add ip in blacklist of Redis
                        blackList.Add(new DDoSBlackList
                        {
                            IP = ip,
                            LockDate = currentDate,
                            LockInTime = penaltyMinute
                        });
                        redis.Add(CacheKeyConstants.DDoS.DDOS, CacheKeyConstants.DDoS.DDOS_IP_LOCK, blackList);
                        redis.Add(CacheKeyConstants.DDoS.DDOS, key, new List<DDoS>());

                        context.Result = new JsonResult(
                                                     new { message = "lock DDoS" })
                        { StatusCode = StatusCodes.Status429TooManyRequests };
                    }
                }
            }
            else
            {
                dDoSes = new List<DDoS>();

            }

            dDoSes.Add(new DDoS
            {
                IP = ip,
                Method = method,
                RequestDate = currentDate
            });
            redis.Add(CacheKeyConstants.DDoS.DDOS, key, dDoSes);
        }

        //private static string Fetch_UserIP()
        //{
        //    string VisitorsIPAddress = string.Empty;
        //    try
        //    {
        //        var ip = _accessor.HttpContext?.Connection?.RemoteIpAddress?.ToString();
        //        return new string[] { ip, "value2" };
        //        if (HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"] != null)
        //        {
        //            VisitorsIPAddress = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"].ToString();
        //        }
        //        else if (HttpContext.Current.Request.UserHostAddress.Length != 0)
        //        {
        //            VisitorsIPAddress = HttpContext.Current.Request.UserHostAddress;
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //        //Handle Exceptions  
        //    }
        //    return VisitorsIPAddress;
        //}
    }
}
