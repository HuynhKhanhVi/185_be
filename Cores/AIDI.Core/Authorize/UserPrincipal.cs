using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Authorize
{
    public class UserPrincipal : ClaimsPrincipal
    {
        public string UserID { get; set; }
        public string RoleValue { get; set; }
        public Dictionary<string, string> LstConnect { get; set; }
        public UserPrincipal(IEnumerable<Claim> claims)
        {

            UserID = claims.FirstOrDefault(x => x.Type == "sub").Value;
            /*RoleValue = claims.FirstOrDefault(x => x.Type == JwtClaimTypes.Role).Value; */    /* Chưa cập nhật role nên tạm thời tắt*/
        }
        public UserPrincipal(IHttpContextAccessor accessor)
        {
            UserID = accessor.HttpContext?.User.FindFirst(x => x.Type == "sub")?.Value ?? "";
            /*RoleValue = claims.FirstOrDefault(x => x.Type == JwtClaimTypes.Role).Value; */    /* Chưa cập nhật role nên tạm thời tắt*/
        }

    }
}
