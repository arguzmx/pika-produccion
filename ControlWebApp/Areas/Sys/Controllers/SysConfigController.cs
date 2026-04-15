using Angle.Helpers;
using Angle.Models;
using ControlUtil.log;
using ControlViewModel.Configuracion;
using ControlViewModel.Login;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.Sys.Controllers
{
    public class SysConfigController : Controller
    {
        public SysConfigController()
        {
        }

        private PermisosAcceso GetPermisos()
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
            PermisosAcceso permisosAcceso = null;
            permisosAcceso = (!cookieDatum.SysAdmin ? (
                from x in UserCache.GetUser(cookieDatum.IdEmpleado).Permisos
                where x.IdModuloSistema == "ADMIN-SYS-CONFIG"
                select x).First<PermisosAcceso>() : new PermisosAcceso()
                {
                    Administrar = true,
                    Eliminacion = true,
                    Escritura = true,
                    Lectura = true,
                    IdProyecto = "*",
                    IdModuloSistema = "*"
                });
            return permisosAcceso;
        }

        [Autorizador(Id = "ADMIN-SYS-CONFIG", P = 'R')]
        public ActionResult Index()
        {
            FileLog.Log("Ahora");
            List<ConfiguracionSistema> config = SystemCache.GetConfig();
            ((dynamic)base.ViewBag).P = this.GetPermisos();
            return base.View(config);
        }

        [Autorizador(Id = "ADMIN-SYS-CONFIG", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateProps(KeyValuePair<string, string>[] properties)
        {
            List<KeyValuePair<string, string>> keyValuePairs = new List<KeyValuePair<string, string>>();
            int num = 0;
            string[] allKeys = base.Request.Form.AllKeys;
            for (int i = 0; i < (int)allKeys.Length; i++)
            {
                if (allKeys[i].StartsWith("properties["))
                {
                    num++;
                }
            }
            for (int j = 0; j < num; j++)
            {
                string str = string.Format("properties[{0}][Key]", j);
                string str1 = string.Format("properties[{0}][Value]", j);
                keyValuePairs.Add(new KeyValuePair<string, string>(base.Request.Form[str], base.Request.Form[str1]));
            }
            VmSysConfig vmSysConfig = new VmSysConfig();
            List<KeyValuePair<string, string>> keyValuePairs1 = vmSysConfig.UpdateConfig(keyValuePairs, Path.Combine(base.Server.MapPath("~"), "log.txt"));
            SystemCache.ReloadCache();
            return base.Json(keyValuePairs1);
        }
    }
}