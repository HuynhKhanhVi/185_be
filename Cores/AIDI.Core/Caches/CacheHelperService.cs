using AIDI.Model.Systems.Caches;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Caches
{
    public interface ICacheHelperService
    {
        CacheHelperModel<T> Get<T>(string cacheKey);
    }

    public class CacheHelperService : ICacheHelperService
    {
        private readonly ICacheService _cacheService;

        public CacheHelperService(ICacheService cacheService)
        {
            _cacheService = cacheService;
        }

        public CacheHelperModel<T> Get<T>(string cacheKey)
        {
            T value = _cacheService.Get<T>(cacheKey);

            if (value != null)
            {
                return new CacheHelperModel<T> { Value = value, IsCache = true };
            }
            else
            {
                return new CacheHelperModel<T> { Value = default(T), IsCache = false };
            }
        }
    }
}
