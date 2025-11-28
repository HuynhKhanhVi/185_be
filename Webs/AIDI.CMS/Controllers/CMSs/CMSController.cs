using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace AIDI.CMS.Controllers.CMSs
{
    [Route("api/[controller]")]
    [EnableCors("CoreCorsPolicy")]
    [Produces("application/json")]
    [ApiController]
    public class CMSController : Controller
    {

    }
}
