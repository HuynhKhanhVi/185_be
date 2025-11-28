using AIDI.Core.Authorize;
using AIDI.Model.Config;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AIDI.Cloud.Controllers.CMSs
{
    [Route("api/[controller]")]
    [EnableCors("CoreCorsPolicy")]
    [Produces("application/json")]
    [ApiController]
    public abstract class CMSController : Controller
    {
        private readonly IHttpContextAccessor _accessor;
        private readonly IAppSettings _iAppSettings;
        private readonly List<string> _allowOrigins;

        public CMSController(IHttpContextAccessor accessor, IAppSettings iAppSettings)
        {
            _accessor = accessor;
            _iAppSettings = iAppSettings;

            _allowOrigins = _iAppSettings.DomainOrIPWhitelists;
        }

        protected bool IsAllowedOrigin()
        {
            string source = "";

            try
            {
                string referer = Request.Headers["Referer"].ToString();
                string origin = Request.Headers["Origin"].ToString();
                source = !string.IsNullOrEmpty(referer) ? referer : origin;

                if (!string.IsNullOrEmpty(source) && source[source.Length - 1] == '/')
                {
                    source = source.Substring(0, source.Length - 1);
                }

                using (StreamWriter streamWriter = System.IO.File.AppendText("a.txt"))
                {
                    streamWriter.WriteLine(source);

                    streamWriter.Close();
                }

                if (_allowOrigins != null && _allowOrigins.Count > 0)
                {
                    bool check = _allowOrigins.Any(p => source.StartsWith(p, StringComparison.OrdinalIgnoreCase));

                    using (StreamWriter streamWriter = System.IO.File.AppendText("b.txt"))
                    {
                        streamWriter.WriteLine($"{source}-{check.ToString()}");

                        streamWriter.Close();
                    }

                    // return _allowOrigins.Contains(source, StringComparer.OrdinalIgnoreCase);

                    return check;
                }

                return true;
            }
            catch (Exception ex)
            {
                using (StreamWriter streamWriter = System.IO.File.AppendText("c.txt"))
                {
                    streamWriter.WriteLine(source + "-" + ex.ToString());

                    streamWriter.Close();
                }

                return false;
            }
        }

        protected UserPrincipal CurrentUser => new UserPrincipal(_accessor);
    }
}
