using AIDI.Define;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;
using System.Threading.Tasks;

namespace AIDI.Core.Caches
{
    public partial interface ICacheService
    {
        T Get<T>(string key);

        /// <summary>
        /// Cache objects for a specified amount of time
        /// </summary>
        /// <param name="key">The cache key</param>
        /// <param name="data">Object / Data to cache</param>
        /// <param name="minutesToCache">How many minutes to cache them for</param>
        void Set(string key, object data, CacheTimes minutesToCache);

        bool IsSet(string key);

        void Invalidate(string key);

        void Clear();

        void ClearStartsWith(string keyStartsWith);

        void ClearStartsWith(List<string> keysStartsWith);

        T GetOrSet<T>(string cacheKey, Func<T> getItemCallback, CacheTimes minutesToCache) where T : class;
        Task<T> GetOrSet<T>(string cacheKey, Func<Task<T>> getItemCallback, CacheTimes minutesToCache) where T : class;


    }
    public partial class CacheService : ICacheService
    {
        #region Long Cache

        private static ObjectCache Cache => MemoryCache.Default;

        private static IDictionaryEnumerator GetCacheToEnumerate()
        {
            return (IDictionaryEnumerator)((IEnumerable)Cache).GetEnumerator();
        }

        public T Get<T>(string key)
        {
            var objectToReturn = Cache[key];

            if (objectToReturn != null)
            {
                if (objectToReturn is T)
                {
                    return (T)objectToReturn;
                }
                try
                {
                    return (T)Convert.ChangeType(objectToReturn, typeof(T));
                }
                catch (InvalidCastException)
                {
                    return default;
                }
            }

            return default;
        }

        /// <summary>
        ///     Cache objects for a specified amount of time
        /// </summary>
        /// <param name="key">The cache key</param>
        /// <param name="data">Object / Data to cache</param>
        /// <param name="minutesToCache">How many minutes to cache them for</param>
        public void Set(string key, object data, CacheTimes minutesToCache)
        {
            if (data != null)
            {
                var policy = new CacheItemPolicy
                {
                    AbsoluteExpiration = DateTime.UtcNow + TimeSpan.FromMinutes((int)minutesToCache)
                };

                Cache.Add(new CacheItem(key, data), policy);
            }
        }

        public bool IsSet(string key)
        {
            return Cache[key] != null;
        }

        public void Invalidate(string key)
        {
            Cache.Remove(key);
        }

        public void Clear()
        {
            var keys = new List<string>();

            var enumerator = GetCacheToEnumerate();

            while (enumerator.MoveNext())
            {
                keys.Add(enumerator.Key.ToString());
            }

            foreach (var t in keys)
            {
                Cache.Remove(t);
            }
        }

        public void ClearStartsWith(string keyStartsWith)
        {
            var keys = new List<string>();

            var enumerator = GetCacheToEnumerate();

            while (enumerator.MoveNext())
            {
                keys.Add(enumerator.Key.ToString());
            }

            foreach (var t in keys.Where(x => x.StartsWith(keyStartsWith)))
            {
                Cache.Remove(t);
            }
        }

        public void ClearStartsWith(List<string> keysStartsWith)
        {
            var keys = new List<string>();

            var enumerator = GetCacheToEnumerate();

            while (enumerator.MoveNext())
            {
                keys.Add(enumerator.Key.ToString());
            }

            foreach (var keyStartsWith in keysStartsWith)
            {
                var startsWith = keyStartsWith;

                foreach (var t in keys.Where(x => x.StartsWith(startsWith)))
                {
                    Cache.Remove(t);
                }
            }
        }

        public async Task<T> GetOrSet<T>(string cacheKey, Func<Task<T>> getItemCallback, CacheTimes minutesToCache) where T : class
        {
            T item = Get<T>(cacheKey);
            if (item == null)
            {
                item = await getItemCallback();

                Set(cacheKey, item, minutesToCache);
            }
            return item;
        }

        public T GetOrSet<T>(string cacheKey, Func<T> getItemCallback, CacheTimes minutesToCache) where T : class
        {
            T item = Get<T>(cacheKey);
            if (item == null)
            {
                item = getItemCallback();

                Set(cacheKey, item, minutesToCache);
            }
            return item;
        }

        #endregion
    }
}
