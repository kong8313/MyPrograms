using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;

namespace Confirmit.NetCore.Cati.Framework.xUnitTests.Stubs
{
    public class MemoryCacheStub : IMemoryCache
    {
        private readonly ConcurrentDictionary<object, object> _cache = new();

        public void Dispose()
        {
            // No unmanaged resources to dispose in this stub
        }

        public bool TryGetValue(object key, out object value)
        {
            return _cache.TryGetValue(key, out value);
        }

        public ICacheEntry CreateEntry(object key)
        {
            var cacheEntry = new CacheEntryStub(key, value => _cache[key] = value);
            return cacheEntry;
        }

        public void Remove(object key)
        {
            _cache.TryRemove(key, out _);
        }
    }

    // A stub for ICacheEntry
    public class CacheEntryStub : ICacheEntry
    {
        private readonly Action<object> _setValueCallback;

        public CacheEntryStub(object key, Action<object> setValueCallback)
        {
            Key = key;
            _setValueCallback = setValueCallback;
        }

        public void Dispose()
        {
            // No unmanaged resources to dispose
        }

        public object Key { get; }

        public object Value
        {
            get => _value;
            set
            {
                _value = value;
                _setValueCallback(value);
            }
        }
        private object _value;

        public DateTimeOffset? AbsoluteExpiration { get; set; }
        public TimeSpan? AbsoluteExpirationRelativeToNow { get; set; }
        public TimeSpan? SlidingExpiration { get; set; }
        public IList<IChangeToken> ExpirationTokens { get; } = new List<IChangeToken>();
        public IList<PostEvictionCallbackRegistration> PostEvictionCallbacks { get; } = new List<PostEvictionCallbackRegistration>();
        public CacheItemPriority Priority { get; set; } = CacheItemPriority.Normal;
        public long? Size { get; set; }
    }
}