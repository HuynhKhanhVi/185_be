using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Redis;

namespace AIDI.Core.Providers
{
    public interface IDDoSProvider
    {
        bool CheckLockUser(string userName);

        bool OpenLockUser(string username);
    }
    public class DDoSProvider : IDDoSProvider
    {
        private readonly IAIDIContext _AIDIContext;
        public DDoSProvider(IAIDIContext AIDIContext)
        {
            _AIDIContext = AIDIContext;
        }

        public bool CheckLockUser(string userName)
        {
            RedisDictionary redis = new RedisDictionary();
            int? count = 0;
            redis.TryGetValue(CacheKeyConstants.DDoS.DDOS, string.Format(CacheKeyConstants.DDoS.DDOS_USERNAME, userName),
                out count);

            count = (count ?? 0) + 1;
            if (count >= 5)
            {
                redis.Add(CacheKeyConstants.DDoS.DDOS, string.Format(CacheKeyConstants.DDoS.DDOS_USERNAME, userName), 0);
                return true;
            }
            else
            {
                redis.Add(CacheKeyConstants.DDoS.DDOS, string.Format(CacheKeyConstants.DDoS.DDOS_USERNAME, userName), count);
                return false;
            }
        }

        public bool OpenLockUser(string username)
        {
            RedisDictionary redisDictionry = new RedisDictionary();

            return redisDictionry.Remove(CacheKeyConstants.DDoS.DDOS, string.Format(CacheKeyConstants.DDoS.DDOS_USERNAME, username));
        }
    }
}
