using Angle.Helpers;
using Angle.Models;
using ControlViewModel.Comunes;
using ControlViewModel.Login;
using ControlViewModel.Proyectos.Inventory;
using DBModelSQL.DataModel;
using DBModelSQL.DataModel.Inventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.proyectos.Controllers
{
    public class InventoryController : Controller
    {
        public InventoryController()
        {
        }

        [Autorizador(Id = "ADMIN-INVENTARIO", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddActivoInventario(ActivoInventario Activo, int Copias)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                if (base.Request["Activo[Desechable]"] == "on")
                {
                    Activo.Desechable = true;
                }
                if (base.Request["Activo[Costeable]"] == "on")
                {
                    Activo.Costeable = true;
                }
                if (base.Request["Activo[RequiereMantenimiento]"] == "on")
                {
                    Activo.RequiereMantenimiento = true;
                }
                if (base.Request["Activo[RequiereGarantia]"] == "on")
                {
                    Activo.RequiereGarantia = true;
                }
                InventoryVM inventoryVM = new InventoryVM();
                httpStatusCodeResult = base.Json(inventoryVM.AddActivoInventario(Activo, Copias));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-INVENTARIO", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddCategoria(string Nombre)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                httpStatusCodeResult = base.Json((new InventoryVM()).AddCategoria(Nombre));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-INVENTARIO", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddTipoActivo(string Nombre, string CategoriaId)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                InventoryVM inventoryVM = new InventoryVM();
                httpStatusCodeResult = base.Json(inventoryVM.AddTipoActivo(Nombre, CategoriaId));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-INVENTARIO", P = 'D', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DelCategoria(string Id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                InventoryVM inventoryVM = new InventoryVM();
                httpStatusCodeResult = base.Json(inventoryVM.DelCategoria(Id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-INVENTARIO", P = 'D', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteActivoById(int[] ids)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                InventoryVM inventoryVM = new InventoryVM();
                httpStatusCodeResult = base.Json(inventoryVM.DeleteActivoById(ids));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-INVENTARIO", P = 'D', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DelTipo(int Id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                InventoryVM inventoryVM = new InventoryVM();
                httpStatusCodeResult = base.Json(inventoryVM.DelTipo(Id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-INVENTARIO", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetActivoById(int id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                httpStatusCodeResult = base.Json((new InventoryVM()).GetActivoById(id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-INVENTARIO", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetInventory(string CategoryId, int TypeId, string Buscar, string ProyectoId, int Asignacion, int page, int pagesize, string SortColumn, string SortDirection, string[] Columnas)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                InventoryVM inventoryVM = new InventoryVM();
                SortColumn = SortColumn ?? "Descripcion";
                SortDirection = SortDirection ?? "Asc";
                PaginaResultados<InventoryTableRowUI> inventory = inventoryVM.GetInventory(CategoryId, TypeId, Buscar, ProyectoId, (InventoryVM.TipoAsignacion)Asignacion, page - 1, pagesize, SortColumn, SortDirection);
                inventory.Columnas = Columnas.ToList<string>();
                inventory.PaginaActual = page;
                httpStatusCodeResult = this.PartialView("_InventoryViewer", inventory);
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
                where (x.IdModuloSistema != "ADMIN-INVENTARIO" ? false : x.IdProyecto == value)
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

        [Autorizador(Id = "ADMIN-INVENTARIO", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetSitiosProyecto(string id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                httpStatusCodeResult = base.Json((new InventoryVM()).GetSitioProyecto(id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-INVENTARIO", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetTree()
        {
            return base.Json((new InventoryVM()).GetTree());
        }

        [Autorizador(Id = "ADMIN-INVENTARIO", P = 'R')]
        public ActionResult Index()
        {
            InventoryVM inventoryVM = new InventoryVM();
            List<Proyecto> proyectos = inventoryVM.GetProyectos();
            List<SitioLaboral> sitioLaborals = new List<SitioLaboral>();
            if (proyectos.Count > 0)
            {
                sitioLaborals = inventoryVM.GetSitioProyecto(proyectos[0].IdProyecto);
            }
            ((dynamic)base.ViewBag).Proyectos = proyectos;
            ((dynamic)base.ViewBag).Sitios = sitioLaborals;
            ((dynamic)base.ViewBag).PageSize = SystemCache.GetConfigValue("BASE-PAGE-SIZE");
            ((dynamic)base.ViewBag).P = this.GetPermisos();
            return base.View();
        }

        [Autorizador(Id = "ADMIN-INVENTARIO", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SetProjectAssets(int[] ids, string ProyectoId, bool Reemplazar)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                InventoryVM inventoryVM = new InventoryVM();
                httpStatusCodeResult = base.Json(inventoryVM.SetProjectAssets(ids, ProyectoId, Reemplazar));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-INVENTARIO", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UnSetProjectAssets(int[] ids)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                InventoryVM inventoryVM = new InventoryVM();
                httpStatusCodeResult = base.Json(inventoryVM.UnSetProjectAssets(ids));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-INVENTARIO", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateActivoInventario(int id, ActivoInventario Activo)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                if (base.Request["Activo[Desechable]"] == "on")
                {
                    Activo.Desechable = true;
                }
                if (base.Request["Activo[Costeable]"] == "on")
                {
                    Activo.Costeable = true;
                }
                if (base.Request["Activo[RequiereMantenimiento]"] == "on")
                {
                    Activo.RequiereMantenimiento = true;
                }
                if (base.Request["Activo[RequiereGarantia]"] == "on")
                {
                    Activo.RequiereGarantia = true;
                }
                InventoryVM inventoryVM = new InventoryVM();
                httpStatusCodeResult = base.Json(inventoryVM.UpdateActivoInventario(id, Activo));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-INVENTARIO", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateCategoria(string Nombre, string Id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                InventoryVM inventoryVM = new InventoryVM();
                httpStatusCodeResult = base.Json(inventoryVM.UpdateCategoria(Nombre, Id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-INVENTARIO", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateTipoActivo(string Nombre, int Id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                InventoryVM inventoryVM = new InventoryVM();
                httpStatusCodeResult = base.Json(inventoryVM.UpdateTipoActivo(Nombre, Id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }
    }
}