using System;

namespace EmployeeManagement_ADO.Caching
{
    public interface ICacheService
    {
        T Cached<T>(string key, Func<T> getData);      
        T CachedLong<T>(string key, Func<T> getData);  
    }
}
