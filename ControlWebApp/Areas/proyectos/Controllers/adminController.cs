using Angle.Helpers;
using Angle.Models;
using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlViewModel.Login;
using ControlViewModel.Proyectos.Admin;
using DBModelSQL.DataModel;
using Microsoft.CSharp.RuntimeBinder;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;


namespace Angle.Areas.proyectos
{
    public class adminController : Controller
    {
        private ARGUZCTLEntities db = new ARGUZCTLEntities();

        public adminController()
        {
        }

        [Autorizador(Id = "ADMIN-ACL", P = 'R')]
        public ActionResult Acl()
        {
            PermisosVM permisosVM = new PermisosVM();
            ((dynamic)base.ViewBag).Roles = permisosVM.GetRoles();
            ((dynamic)base.ViewBag).Modulos = permisosVM.GetModulosSistema();
            ((dynamic)base.ViewBag).P = this.GetPermisos();
            return base.View("Seguridad");
        }

        [Autorizador(Id = "ADMIN-ACL", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ClearNonAdminPerm()
        {
            return base.Json((new PermisosVM()).ClearNonAdminPerm());
        }

        [Autorizador(Id = "ADMIN-ACL", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetConfigModulo(string Id)
        {
            PermisosVM permisosVM = new PermisosVM();
            return this.PartialView("_SeguridadModulo", permisosVM.GetConfiguracionPermisosByModulo(Id));
        }

        [Autorizador(Id = "ADMIN-ACL", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetConfigRol(string Id)
        {
            PermisosVM permisosVM = new PermisosVM();
            return this.PartialView("_SeguridadRol", permisosVM.GetConfiguracionPermisosByrol(Id));
        }

        private PermisosAcceso GetPermisos()
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
            PermisosAcceso permisosAcceso = null;
            permisosAcceso = (!cookieDatum.SysAdmin ? (
                from x in UserCache.GetUser(cookieDatum.IdEmpleado).Permisos
                where (x.IdModuloSistema != "ADMIN-ACL" ? false : x.IdProyecto == value)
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult guardarPermisos(List<ModeloPermisos> permisos)
        {
            ModeloPermisos modeloPermiso = new ModeloPermisos();
            return base.Json(modeloPermiso.guardarPermisos(permisos), JsonRequestBehavior.DenyGet);
        }

        public async Task<ActionResult> MenuPermisosProyectos(string IdProyecto)
        {
            DbSet<Proyecto> proyecto = this.db.Proyecto;
            object[] idProyecto = new object[] { IdProyecto };
            Proyecto proyecto1 = await proyecto.FindAsync(idProyecto);
            Proyecto proyecto2 = proyecto1;
            proyecto1 = null;
            ((dynamic)base.ViewBag).SelectedTab = 6;
            ((dynamic)base.ViewBag).SelectedTabPermisos = 0;
            ((dynamic)base.ViewBag).SelectedProject = proyecto2;
            return base.PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult obtieneLotes(string IdProyecto = "")
        {
            List<ListaEmpleadoRol> list = null;
            string str = "";
            FileLog.Log(string.Concat("ObtieneLotes: ", IdProyecto));
            if (!string.IsNullOrEmpty(IdProyecto))
            {
                str = string.Concat("WHERE IdTipoLote in (Select IdTipoLote from LoteProyecto Where IdProyecto = '", IdProyecto, "')");
            }
            string str1 = string.Concat("SELECT IdTipoLote AS IdObjeto, Nombre AS NombreObjeto FROM TipoLote ", str);
            list = this.db.Database.SqlQuery<ListaEmpleadoRol>(str1, new object[] { new SqlParameter("", "") }).ToList<ListaEmpleadoRol>();
            FileLog.Log(string.Concat("ObtieneLotesSQL: ", str1));
            return base.Json(list, JsonRequestBehavior.DenyGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult obtieneRolesEmpleados(TipoDestinatarioPermiso tipoAcceso)
        {
            List<ListaEmpleadoRol> list = null;
            TipoDestinatarioPermiso tipoDestinatarioPermiso = tipoAcceso;
            if (tipoDestinatarioPermiso == TipoDestinatarioPermiso.empleado)
            {
                list = this.db.Database.SqlQuery<ListaEmpleadoRol>("SELECT IdEmpleado AS IdObjeto, Nombre + ' ' + Apellidos AS NombreObjeto FROM Empleado", new object[] { new SqlParameter("", "") }).ToList<ListaEmpleadoRol>();
            }
            else if (tipoDestinatarioPermiso == TipoDestinatarioPermiso.rol)
            {
                list = this.db.Database.SqlQuery<ListaEmpleadoRol>("SELECT IdRol AS IdObjeto, Nombre AS NombreObjeto FROM Rol", new object[] { new SqlParameter("", "") }).ToList<ListaEmpleadoRol>();
            }
            return base.Json(list, JsonRequestBehavior.DenyGet);
        }

        [HttpGet]
        public ActionResult Permisos(string IdProyecto = "")
        {
            Proyecto proyecto = (
                from o in this.db.Proyecto
                where o.IdProyecto == IdProyecto
                select o).FirstOrDefault<Proyecto>();
            ((dynamic)base.ViewBag).SelectedTab = 7;
            ((dynamic)base.ViewBag).SelectedTabPermisos = 0;
            ((dynamic)base.ViewBag).SelectedProject = proyecto;
            base.ViewData["tipoPermiso"] = TipoPermiso.ModuloSistema;
            return base.View();
        }

        public ActionResult PermisosProceso(string IdProyecto = "")
        {
            Proyecto proyecto = (
                from o in this.db.Proyecto
                where o.IdProyecto == IdProyecto
                select o).FirstOrDefault<Proyecto>();
            ((dynamic)base.ViewBag).SelectedTab = 7;
            ((dynamic)base.ViewBag).SelectedTabPermisos = 1;
            ((dynamic)base.ViewBag).SelectedProject = proyecto;
            base.ViewData["tipoPermiso"] = TipoPermiso.EtapaProceso;
            return base.View();
        }

        [HttpGet]
        public ActionResult tablaModuloEtapa(string IdObjeto, TipoDestinatarioPermiso tipoAcceso, TipoPermiso tipoPermiso, string IdTipoLote = "")
        {
            TablaModuloEtapa tablaModuloEtapa = new TablaModuloEtapa(IdObjeto, tipoAcceso, tipoPermiso, IdTipoLote);
            return base.PartialView(tablaModuloEtapa);
        }

        [Autorizador(Id = "ADMIN-ACL", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdatePermByModule(ModelUpdatePermRol data)
        {
            PermisosVM permisosVM = new PermisosVM();
            return base.Json(permisosVM.UpdatePermByModule(data));
        }

        [Autorizador(Id = "ADMIN-ACL", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdatePermByRole(ModelUpdatePermRol data)
        {
            PermisosVM permisosVM = new PermisosVM();
            return base.Json(permisosVM.UpdatePermByRole(data));
        }
    }
}