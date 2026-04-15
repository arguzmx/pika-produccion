using Angle.Models;
using Angle.webservices;
using ControlViewModel.Proyectos.Inventory;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.Mvc;

namespace Angle.Controllers
{
    public class CommonController : Controller
    {
        public CommonController()
        {
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetuserInfo()
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
                Proyecto proyecto = CookieManager.readProyectoCookie(base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value);
                string idEmpleado = cookieDatum.IdEmpleado;
                ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
                Empleado empleado = aRGUZCTLEntity.Empleado.Find(new object[] { idEmpleado });
                UIUserInfo uIUserInfo = new UIUserInfo()
                {
                    Avatar = "",
                    Name = "",
                    Role = ""
                };
                if (empleado != null)
                {
                    uIUserInfo.Name = empleado.Nombre;
                    uIUserInfo.Avatar = empleado.Foto ?? "";
                    if (proyecto != null)
                    {
                        List<Rol> list = (
                            from x in aRGUZCTLEntity.RolEmpleado.Include("Rol")
                            where x.IdProyecto == proyecto.IdProyecto
                            select x.Rol).ToList<Rol>();
                        if (list.Count > 0)
                        {
                            uIUserInfo.Role = list[0].Nombre;
                        }
                    }
                    if (empleado.AdministradorSistema)
                    {
                        uIUserInfo.Role = "Administrador";
                    }
                }
                httpStatusCodeResult = base.Json(uIUserInfo);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        public ActionResult Index()
        {
            return base.View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Projects()
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
                httpStatusCodeResult = base.Json((
                    from x in (new InventoryVM()).GetProyectos(cookieDatum.IdEmpleado)
                    select new Dupla()
                    {
                        Key = x.IdProyecto,
                        Value = x.Nombre
                    }).ToList<Dupla>());
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Types()
        {
            ActionResult httpStatusCodeResult;
            try
            {
                CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
                httpStatusCodeResult = base.Json((
                    from x in (new InventoryVM()).GetTipoLoteProyecto(cookieDatum.IdEmpleado)
                    select new Dupla()
                    {
                        Key = x.IdTipoLote,
                        Value = x.Nombre
                    }).ToList<Dupla>());
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }
    }
}