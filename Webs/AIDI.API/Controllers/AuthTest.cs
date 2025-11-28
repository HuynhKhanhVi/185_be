using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace AIDI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthTestController : CMSController
    {
        public AuthTestController(IHttpContextAccessor accessor) : base(accessor)
        {
        }
        [HttpGet("check")]
        public IActionResult CheckAuth()
        {
            var authHeader = HttpContext.Request.Headers["Authorization"].ToString();
            var token = authHeader.Replace("Bearer ", "");

            return Ok(new
            {
                AuthHeader = authHeader,
                Token = token,
                IsAuthenticated = User.Identity.IsAuthenticated,
                Claims = User.Claims.Select(c => new { c.Type, c.Value }).ToList()
            });
        }
    }
}
