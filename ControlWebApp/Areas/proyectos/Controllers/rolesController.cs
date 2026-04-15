using Angle.Helpers;
using Angle.Models;
using ControlViewModel.Comunes;
using ControlViewModel.Login;
using ControlViewModel.Proyectos.roles;
using DBModelSQL.DataModel;
using DBModelSQL.DataModel.Costos;
using Microsoft.CSharp.RuntimeBinder;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.proyectos.Controllers
{
    public class rolesController : Controller
    {
        private ARGUZCTLEntities db = new ARGUZCTLEntities();

        public rolesController()
        {
        }

        [Autorizador(Id = "ADMIN-ROLES", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddRol(Rol r)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                httpStatusCodeResult = base.Json((new RolesVM()).AddRol(r));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-ROLES", P = 'D', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteRoles(string[] ids)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                RolesVM rolesVM = new RolesVM();
                httpStatusCodeResult = base.Json(rolesVM.DeleteRoles(ids));
            }
            catch (DbUpdateException dbUpdateException1)
            {
                DbUpdateException dbUpdateException = dbUpdateException1;
                SqlException baseException = dbUpdateException.GetBaseException() as SqlException;
                if (baseException != null)
                {
                    if (baseException.Number == 547)
                    {
                        httpStatusCodeResult = new HttpStatusCodeResult(500, "El rol se encuentra en uso");
                        return httpStatusCodeResult;
                    }
                }
                httpStatusCodeResult = new HttpStatusCodeResult(500, dbUpdateException.Message);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-ROLES", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResults(string Buscar, string[] Columnas, int page, int pagesize, string SortColumn = "", string SortDirection = "")
        {
            ActionResult httpStatusCodeResult;
            try
            {
                StringDictionary stringDictionaries = new StringDictionary();
                foreach (string form in base.Request.Form)
                {
                    if (form.StartsWith("Params["))
                    {
                        stringDictionaries.Add(form.Replace("Params[", "").Replace("]", ""), base.Request.Form[form]);
                    }
                }
                RolesVM rolesVM = new RolesVM();
                PaginaResultados<RolTableRow> paginaResultados = rolesVM.GetPaginaResultados(Buscar, stringDictionaries, page, pagesize, SortColumn, SortDirection);
                paginaResultados.Columnas = Columnas.ToList<string>();
                paginaResultados.PaginaActual = page;
                httpStatusCodeResult = this.PartialView("_RolesViewer", paginaResultados);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        private PermisosAcceso GetPermisos()
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
            PermisosAcceso permisosAcceso = null;
            permisosAcceso = (!cookieDatum.SysAdmin ? (
                from x in UserCache.GetUser(cookieDatum.IdEmpleado).Permisos
                where (x.IdModuloSistema != "ADMIN-ROLES" ? false : x.IdProyecto == value)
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

        [Autorizador(Id = "ADMIN-ROLES", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetRolById(string id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                httpStatusCodeResult = base.Json((new RolesVM()).GetRolById(id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-ROLES", P = 'R')]
        public async Task<ActionResult> Index()
        {
            ((dynamic)base.ViewBag).PageSize = SystemCache.GetConfigValue("BASE-PAGE-SIZE");
            dynamic viewBag = base.ViewBag;
            DbSet<Moneda> monedas = this.db.Monedas;
            viewBag.Monedas = (
                from x in monedas
                orderby x.Nombre
                select x).ToList<Moneda>();
            dynamic list = base.ViewBag;
            DbSet<PeriodoPago> periodosPago = this.db.PeriodosPago;
            list.Periodos = (
                from x in periodosPago
                orderby x.Nombre
                select x).ToList<PeriodoPago>();
            ((dynamic)base.ViewBag).P = this.GetPermisos();
            return base.View();
        }

        [Autorizador(Id = "ADMIN-ROLES", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateRol(Rol r, string id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                RolesVM rolesVM = new RolesVM();
                httpStatusCodeResult = base.Json(rolesVM.UpdateRol(r, id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }
    }
}