using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;

public static class Cache
{
    static int cacheExpireTime = 5;
    static bool cacheEnable = true;

    public static async Task<T> GetOrSet<T>(this System.Web.Caching.Cache cache, string key, Func<Task<T>> funcData, CacheMode mode = CacheMode.Expire, int minute = 0)
    {
        var result = cache[key];
        if (result == null)
        {
            var data = await funcData();
            InsertCache(cache, key, data, mode, minute);
            return data;
        }
        else
        {
            return (T)result;
        }

    }

    public static T GetOrSet<T>(this System.Web.Caching.Cache cache, string key, Func<T> funcData, CacheMode mode = CacheMode.Expire, int minute = 0)
    {
        var result = cache[key];
        if (result == null)
        {
            var data = funcData();
            if (data != null)
            {
                InsertCache(cache, key, data, mode, minute);
            }
            return data;
        }
        else
        {
            return (T)result;
        }
    }

    public static async Task Add<T>(this System.Web.Caching.Cache cache, string key, Func<Task<T>> funcData, CacheMode mode = CacheMode.Expire, int minute = 0)
    {
        var data = await funcData();
        if (data != null)
        {
            InsertCache(cache, key, data, mode, minute);
        }
    }

    public static void Add<T>(this System.Web.Caching.Cache cache, string key, Func<T> funcData, CacheMode mode = CacheMode.Expire, int minute = 0)
    {
        var data = funcData();
        if (data != null)
        {
            InsertCache(cache, key, data, mode, minute);
        }
    }

    private static void InsertCache(System.Web.Caching.Cache cache, string key, object data, CacheMode mode, int minute)
    {
        if (data != null && cacheEnable)
        {
            if (minute == 0)
            {
                minute = cacheExpireTime;
            }

            if (mode == CacheMode.Expire)
            {
                cache.Insert(key, data, null, DateTime.Now.AddMinutes(minute), System.Web.Caching.Cache.NoSlidingExpiration);
            }
            else
            {
                cache.Insert(key, data, null, System.Web.Caching.Cache.NoAbsoluteExpiration, TimeSpan.FromMinutes(minute));
            }
        }
    }

    public static T Get<T>(this System.Web.Caching.Cache cache, string key)
    {
        if (key != null)
        {
            return (T)(cache[key]);
        }
        else
        {
            return default(T);
        }

    }

    public static object Get(this System.Web.Caching.Cache cache, string key)
    {
        if (key != null)
        {
            return cache[key];
        }
        else
        {
            return null;
        }

    }

    public static void Remove(this System.Web.Caching.Cache cache, string key)
    {
        cache.Remove(key);
    }

    public static void RemoveWithPrefix(this System.Web.Caching.Cache cache, string key)
    {
        var enumerator = cache.GetEnumerator();
        while (enumerator.MoveNext())
        {
            if (enumerator.Key.ToString().StartsWith(key))
            {
                cache.Remove(enumerator.Key.ToString());
            }
        }


    }

    public static void RemoveAll(this System.Web.Caching.Cache cache)
    {
        System.Collections.IDictionaryEnumerator enumerator = cache.GetEnumerator();
        while (enumerator.MoveNext())
        {
            cache.Remove(enumerator.Key.ToString());
        }
    }
}

public enum CacheMode
{
    NoAccess,
    Expire
}

