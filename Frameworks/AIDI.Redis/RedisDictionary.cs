using Newtonsoft.Json;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace AIDI.Redis
{
    public class RedisDictionary //<TKey, TValue> : IDictionary<TKey, TValue>
    {
        private static ConnectionMultiplexer _cnn;

        // private string _redisKey;

        private IDatabase _getRedisDb;

        public RedisDictionary()
        {
            // _redisKey = redisKey;

            _cnn = ConnectionMultiplexer.Connect(ConfigRedis.ConnectionString + ",allowAdmin=true");

            _getRedisDb = _cnn.GetDatabase();
        }

        private IDatabase GetRedisDb()
        {
            _getRedisDb = _cnn.GetDatabase();

            return _getRedisDb;
        }

        private string Serialize(object obj)
        {
            return JsonConvert.SerializeObject(obj);
        }

        private T Deserialize<T>(string serialized)
        {
            return JsonConvert.DeserializeObject<T>(serialized);
        }

        public void Add<TKey, TValue>(string _redisKey, TKey key, TValue value)
        {
            _getRedisDb.HashSet(_redisKey, Serialize(key), Serialize(value));
        }

        public bool ContainsKey<TKey, TValue>(string _redisKey, TKey key)
        {
            return _getRedisDb.HashExists(_redisKey, Serialize(key));
        }

        public bool Remove<TKey>(string _redisKey, TKey key)
        {
            return _getRedisDb.HashDelete(_redisKey, Serialize(key));
        }

        public bool TryGetValue<TKey, TValue>(string _redisKey, TKey key, out TValue value)
        {
            var redisValue = GetRedisDb().HashGet(_redisKey, Serialize(key));

            if (redisValue.IsNull)
            {
                value = default(TValue);

                return false;
            }

            value = Deserialize<TValue>(redisValue.ToString());

            return true;
        }

        //public ICollection<TValue> Values<TValue>
        //{
        //    get { return new Collection<TValue>(GetRedisDb().HashValues(_redisKey).Select(h => Deserialize<TValue>(h.ToString())).ToList()); }
        //}
        //public ICollection<TKey> Keys
        //{
        //    get { return new Collection<TKey>(GetRedisDb().HashKeys(_redisKey).Select(h => Deserialize<TKey>(h.ToString())).ToList()); }
        //}
        //public TValue this[TKey key]
        //{
        //    get
        //    {
        //        var redisValue = GetRedisDb().HashGet(_redisKey, Serialize(key));
        //        return redisValue.IsNull ? default(TValue) : Deserialize<TValue>(redisValue.ToString());
        //    }
        //    set
        //    {
        //        Add(key, value);
        //    }
        //}

        public void Add<TKey, TValue>(string _redisKey, KeyValuePair<TKey, TValue> item)
        {
            Add(_redisKey, item.Key, item.Value);
        }

        public void Clear(string _redisKey)
        {
            _getRedisDb.KeyDelete(_redisKey);
        }

        public bool Contains<TKey, TValue>(string _redisKey, KeyValuePair<TKey, TValue> item)
        {
            return _getRedisDb.HashExists(_redisKey, Serialize(item.Key));
        }

        public void CopyTo<TKey, TValue>(string _redisKey, KeyValuePair<TKey, TValue>[] array, int arrayIndex)
        {
            _getRedisDb.HashGetAll(_redisKey).CopyTo(array, arrayIndex);
        }

        public int Count(string _redisKey)
        {
            return (int)_getRedisDb.HashLength(_redisKey);
        }

        public bool IsReadOnly
        {
            get { return false; }
        }

        public bool Remove<TKey, TValue>(string _redisKey, KeyValuePair<TKey, TValue> item)
        {
            return Remove(_redisKey, item.Key);
        }

        //public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        //{
        //    var db = GetRedisDb();
        //    foreach (var hashKey in db.HashKeys(_redisKey))
        //    {
        //        var redisValue = db.HashGet(_redisKey, hashKey);
        //        yield return new KeyValuePair<TKey, TValue>(Deserialize<TKey>(hashKey.ToString()), Deserialize<TValue>(redisValue.ToString()));
        //    }
        //}
        //System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        //{
        //    yield return GetEnumerator();
        //}
        //public void AddMultiple(IEnumerable<KeyValuePair<TKey, TValue>> items)
        //{
        //    GetRedisDb()
        //        .HashSet(_redisKey, items.Select(i => new HashEntry(Serialize(i.Key), Serialize(i.Value))).ToArray());
        //}
    }
}
