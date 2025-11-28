using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using AIDI.Define;

namespace AIDI.Core.Extensions
{
   public static class IdentityExtension
    {
        public static string GetSpecificClaim(this ClaimsIdentity claimsIdentity, string claimType)
        {
            var claim = claimsIdentity.Claims.FirstOrDefault(x => x.Type == claimType);

            return (claim != null) ? claim.Value : string.Empty;
        }

        public static string GetUserId(this ClaimsPrincipal claimsPrincipal)
        {
            var claim = ((ClaimsIdentity)claimsPrincipal.Identity).Claims.Single(x => x.Type == ConfigConstants.UserClaim.Id);

            return claim.Value;
        }

        public static bool IsAdmin(this ClaimsPrincipal User)
        {
            var claim = User.Claims.First(c => c.Type == "Roles").Value.ToLower();

            return claim.Split(';').Contains("admin", StringComparer.OrdinalIgnoreCase);
        }
    }
}
