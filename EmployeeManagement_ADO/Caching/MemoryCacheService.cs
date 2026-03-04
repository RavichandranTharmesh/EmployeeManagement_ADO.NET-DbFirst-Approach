using System;
using System.Runtime.Caching;

namespace EmployeeManagement_ADO.Caching
{
    public class MemoryCacheService
    {
        private ObjectCache cache = MemoryCache.Default;

        public T Cached<T>(string key, Func<T> func)
        {
            if (cache.Contains(key))
                return (T)cache[key];

            var data = func();
            cache.Add(key, data, DateTime.Now.AddMinutes(5));
            return data;
        }

        public T CachedLong<T>(string key, Func<T> func)
        {
            if (cache.Contains(key))
                return (T)cache[key];

            var data = func();
            cache.Add(key, data, DateTime.Now.AddHours(5));
            return data;
        }

        public void Remove(string key)
        {
            if (cache.Contains(key))
                cache.Remove(key);
        }
    }
}
