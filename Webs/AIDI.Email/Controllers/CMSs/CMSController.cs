using AIDI.Core.Authorize;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AIDI.Email.Controllers.CMSs
{
    [Route("api/[controller]")]
    [EnableCors("CoreCorsPolicy")]
    [Produces("application/json")]
    [ApiController]
    public abstract class CMSController : Controller
    {
        private readonly IHttpContextAccessor _accessor;

        public CMSController(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }

        protected UserPrincipal CurrentUser => new UserPrincipal(_accessor);
    }
}
