using Angle.Models;
using ControlViewModel.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Caching;
using System.Web;

namespace Angle.Helpers
{
    public static class UserCache
    {

 
        private static MemoryCache cache = MemoryCache.Default;
        private const string USER_PROFILE = "UP";
        private const string USER_MENU = "UM";

        public static void ClearUserAll(string Id) {
            ClearUser(Id);
            ClearUserMenu(Id);
        }

        #region LoginInfo

        public static void ClearUser(string IdEmpleado)
        {
            string id = USER_PROFILE + "-" + IdEmpleado;
            cache.Remove(id);
        }


        public static RespuestaLogin GetUser(string IdEmpleado)
        {
            string id = USER_PROFILE + "-" + IdEmpleado;
            if (cache.Contains(id))
            {
                return (cache.Get(id) as RespuestaLogin);
            }
            else
            {
                return null;
            }
        }

        public static void SetUser(string IdEmpleado, RespuestaLogin info)
        {
            string id = USER_PROFILE + "-" + IdEmpleado;
            if (cache.Contains(id))
            {
                ClearUser(id);
            }

            Add2CacheSliding(id, info, 3600);
        }

        #endregion




        #region UserMenu
        public static void ClearUserMenu(string IdEmpleado)
        {
            string id = USER_MENU + "-" + IdEmpleado;
            cache.Remove(id);
        }


        public static List<menu> GetUserMenu(string IdEmpleado)
        {
            string id = USER_MENU + "-" + IdEmpleado;
            if (cache.Contains(id))
            {
                return (cache.Get(id) as List<menu>);
            }
            else
            {
                return null;
            }
        }

        public static void SetUserMenu(string IdEmpleado, List<menu> info)
        {
            string id = USER_MENU + "-" + IdEmpleado;
            if (cache.Contains(id))
            {
                ClearUserMenu(id);
            }

            Add2CacheSliding(id, info, 3600);
        }

        #endregion


        private static void Add2CacheSliding(string Key, object Item, int Seconds)
        {
            var cacheItem = new CacheItem(Key, Item);
            var cacheItemPolicy = new CacheItemPolicy
            {
                SlidingExpiration = TimeSpan.FromSeconds(Seconds),

            };
            cache.Set(cacheItem, cacheItemPolicy);
        }

    }
}