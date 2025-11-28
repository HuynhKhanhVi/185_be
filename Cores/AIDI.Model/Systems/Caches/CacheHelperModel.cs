using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Systems.Caches
{
    public class CacheHelperModel<T>
    {
        public T Value { get; set; }

        public bool IsCache { get; set; }
    }
}
