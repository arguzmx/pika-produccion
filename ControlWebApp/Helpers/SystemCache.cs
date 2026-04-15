using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;
using System.Web;

namespace Angle.Helpers
{
    public static class SystemCache
    {
        private const string SYSCONFIG = "SYSCONFIG";

        private const string SYSCONFIGVALUES = "SYSCONFIGVAL";

        private static MemoryCache cache;

        static SystemCache()
        {
            SystemCache.cache = MemoryCache.Default;
        }

        private static void Add2CacheSliding(string Key, object Item, int Seconds)
        {
            CacheItem cacheItem = new CacheItem(Key, Item);
            CacheItemPolicy cacheItemPolicy = new CacheItemPolicy()
            {
                SlidingExpiration = TimeSpan.FromSeconds((double)Seconds)
            };
            SystemCache.cache.Set(cacheItem, cacheItemPolicy);
        }

        public static List<ConfiguracionSistema> GetConfig()
        {
            List<ConfiguracionSistema> configuracionSistemas = new List<ConfiguracionSistema>();
            if (!SystemCache.cache.Contains("SYSCONFIG", null))
            {
                ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
                configuracionSistemas = aRGUZCTLEntity.ConfiguracionSistema.ToList<ConfiguracionSistema>();
                SystemCache.Add2CacheSliding("SYSCONFIG", configuracionSistemas, 86400);
                SystemCache.Add2CacheSliding("SYSCONFIGVAL", (
                    from x in configuracionSistemas
                    select new KeyValuePair<string, string>(x.Clave, x.Valor)).ToList<KeyValuePair<string, string>>(), 86400);
                aRGUZCTLEntity.Dispose();
            }
            else
            {
                configuracionSistemas = SystemCache.cache.Get("SYSCONFIG", null) as List<ConfiguracionSistema>;
            }
            return configuracionSistemas;
        }

        public static string GetConfigValue(string Key)
        {
            List<ConfiguracionSistema> configuracionSistemas = new List<ConfiguracionSistema>();
            if (!SystemCache.cache.Contains("SYSCONFIG", null))
            {
                ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
                configuracionSistemas = aRGUZCTLEntity.ConfiguracionSistema.ToList<ConfiguracionSistema>();
                SystemCache.Add2CacheSliding("SYSCONFIG", configuracionSistemas, 86400);
                SystemCache.Add2CacheSliding("SYSCONFIGVAL", (
                    from x in configuracionSistemas
                    select new KeyValuePair<string, string>(x.Clave, x.Valor)).ToList<KeyValuePair<string, string>>(), 86400);
                aRGUZCTLEntity.Dispose();
            }
            else
            {
                configuracionSistemas = SystemCache.cache.Get("SYSCONFIG", null) as List<ConfiguracionSistema>;
            }
            ConfiguracionSistema configuracionSistema = (
                from x in configuracionSistemas
                where x.Clave == Key
                select x).SingleOrDefault<ConfiguracionSistema>();
            return (configuracionSistema == null ? "" : configuracionSistema.Valor);
        }

        public static void ReloadCache()
        {
            if (SystemCache.cache.Contains("SYSCONFIG", null))
            {
                SystemCache.cache.Remove("SYSCONFIG", null);
            }
            if (SystemCache.cache.Contains("SYSCONFIG", null))
            {
                SystemCache.cache.Remove("SYSCONFIGVAL", null);
            }
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            SystemCache.Add2CacheSliding("SYSCONFIG", aRGUZCTLEntity.ConfiguracionSistema.ToList<ConfiguracionSistema>(), 86400);
            SystemCache.Add2CacheSliding("SYSCONFIGVAL", (
                from x in aRGUZCTLEntity.ConfiguracionSistema.ToList<ConfiguracionSistema>()
                select new KeyValuePair<string, string>(x.Clave, x.Valor)).ToList<KeyValuePair<string, string>>(), 86400);
            aRGUZCTLEntity.Dispose();
        }
    }
}