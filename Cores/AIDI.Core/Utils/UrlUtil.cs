using AIDI.Model.Config;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Utils
{
    public interface IUrlUtil
    {
        string GetCurrentDomain();
    }

    public class UrlUtil : IUrlUtil
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UrlUtil(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetCurrentDomain()
        {
            return _httpContextAccessor.HttpContext.Request.Scheme + "://" + _httpContextAccessor.HttpContext.Request.Host.Value;
        }
    }
}
