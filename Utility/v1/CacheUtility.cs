using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Caching.Memory;
using System.Collections;
using System.Reflection;

namespace ClientPortal_API.Utility.v1
{
    public static class CacheUtility
    {
        public static void ClearCacheKeys(IMemoryCache memoryCache, string stringLookup)
        {
            // Clear all mem cache
            var fieldInfo = typeof(MemoryCache).GetField("_coherentState", BindingFlags.Instance | BindingFlags.NonPublic);
            var propertyInfo = fieldInfo.FieldType.GetProperty("EntriesCollection", BindingFlags.Instance | BindingFlags.NonPublic);
            var value = fieldInfo.GetValue(memoryCache);
            var dict = propertyInfo.GetValue(value) as dynamic;


            List<string> cacheCollectionKeys = new List<string>();

            foreach (var cacheItem in dict)
            {
                var cacheKey = cacheItem.GetType().GetProperty("Key").GetValue(cacheItem, null);
                if (cacheKey.Contains(stringLookup) != null)
                {
                    memoryCache.Remove(cacheKey);
                }
            }
        }
    }
}
