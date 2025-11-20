using System.Runtime.Caching;

namespace GitHubEnhanceWeb.Services
{
    public class SettingsProvider
    {
        #region Variable・Const
        private static MemoryCache Cache = new MemoryCache(nameof(SettingsProvider));
        private static TimeSpan Expiry = TimeSpan.FromSeconds(60);
        private static string apiurl;
        private static string pat;
        private static string organization;
        private static string mock_mode;
        #endregion

        #region Constructor
        public SettingsProvider() : base() { }
        #endregion

        #region Method
        public static string GetString(string key)
        {
            return Environment.GetEnvironmentVariable(key);
        }

        public static string APIURL
        {
            get
            {
                apiurl = GetOrAddCacheMemory("APIURL");
                return apiurl;
            }
        }

        public static string PAT
        {
            get
            {
                pat = GetOrAddCacheMemory("PAT");
                return pat;
            }
        }

        public static string ORGANIZATION
        {
            get
            {
                organization = GetOrAddCacheMemory("ORGANIZATION");
                return organization;
            }
        }

        public static string MOCK_MODE
        {
            get
            {
                mock_mode = GetOrAddCacheMemory("MOCK_MODE");
                return mock_mode;
            }
        }

        private static string GetOrAddCacheMemory(string env_name)
        {
            string retValue = string.Empty;

            if (Cache.Contains(env_name))
            {
                var cacheItem = Cache.Get(env_name);
                if (cacheItem != null)
                {
                    return cacheItem.ToString();
                }
            }
            else
            {
                retValue = Environment.GetEnvironmentVariable(env_name);
            }

            if (retValue != null)
                Cache.Add(env_name, retValue, new CacheItemPolicy
                {
                    AbsoluteExpiration = DateTime.Now + Expiry
                });

            return retValue;
        }
        #endregion
    }

}
