using Angle.Helpers;
using Angle.Models;
using ControlViewModel.Comunes;
using ControlViewModel.Login;
using ControlViewModel.Proyectos.TipoLotes;
using DBModelSQL.DataModel;
using Microsoft.CSharp.RuntimeBinder;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.proyectos.Controllers
{
    public class TipoLotesController : Controller
    {
        private ARGUZCTLEntities db = new ARGUZCTLEntities();

        public TipoLotesController()
        {
        }

        [Autorizador(Id = "ADMIN-LOTES", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddTipoLote(TipoLote tl)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                httpStatusCodeResult = base.Json((new TipoLotesVM()).AddTipoLote(tl));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        public ActionResult Create()
        {
            TipoLote tipoLote = new TipoLote()
            {
                IdTipoLote = Guid.NewGuid().ToString()
            };
            return base.View(tipoLote);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "IdTipoLote,Nombre,Descripcion")] TipoLote tipoLote)
        {
            ActionResult action;
            if (!base.ModelState.IsValid)
            {
                action = base.View(tipoLote);
            }
            else
            {
                this.db.TipoLote.Add(tipoLote);
                await this.db.SaveChangesAsync();
                action = base.RedirectToAction("Index");
            }
            return action;
        }

        public async Task<ActionResult> Delete(string id)
        {
            ActionResult httpStatusCodeResult;
            if (id != null)
            {
                DbSet<TipoLote> tipoLote = this.db.TipoLote;
                object[] objArray = new object[] { id };
                TipoLote tipoLote1 = await tipoLote.FindAsync(objArray);
                TipoLote tipoLote2 = tipoLote1;
                tipoLote1 = null;
                if (tipoLote2 != null)
                {
                    httpStatusCodeResult = base.View(tipoLote2);
                }
                else
                {
                    httpStatusCodeResult = base.HttpNotFound();
                }
            }
            else
            {
                httpStatusCodeResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            return httpStatusCodeResult;
        }

        [ActionName("Delete")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(string id)
        {
            DbSet<TipoLote> tipoLote = this.db.TipoLote;
            object[] objArray = new object[] { id };
            TipoLote tipoLote1 = await tipoLote.FindAsync(objArray);
            TipoLote tipoLote2 = tipoLote1;
            tipoLote1 = null;
            this.db.TipoLote.Remove(tipoLote2);
            await this.db.SaveChangesAsync();
            return base.RedirectToAction("Index");
        }

        [Autorizador(Id = "ADMIN-LOTES", P = 'D', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteTipoLote(string[] ids)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                TipoLotesVM tipoLotesVM = new TipoLotesVM();
                httpStatusCodeResult = base.Json(tipoLotesVM.DeleteTipoLotes(ids));
            }
            catch (DbUpdateException dbUpdateException1)
            {
                DbUpdateException dbUpdateException = dbUpdateException1;
                SqlException baseException = dbUpdateException.GetBaseException() as SqlException;
                if (baseException != null)
                {
                    if (baseException.Number == 547)
                    {
                        httpStatusCodeResult = new HttpStatusCodeResult(500, "El tipo de lote se encuentra en uso");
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

        public async Task<ActionResult> Details(string id)
        {
            ActionResult httpStatusCodeResult;
            if (id != null)
            {
                DbSet<TipoLote> tipoLote = this.db.TipoLote;
                object[] objArray = new object[] { id };
                TipoLote tipoLote1 = await tipoLote.FindAsync(objArray);
                TipoLote tipoLote2 = tipoLote1;
                tipoLote1 = null;
                if (tipoLote2 != null)
                {
                    httpStatusCodeResult = base.View(tipoLote2);
                }
                else
                {
                    httpStatusCodeResult = base.HttpNotFound();
                }
            }
            else
            {
                httpStatusCodeResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            return httpStatusCodeResult;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.db.Dispose();
            }
            base.Dispose(disposing);
        }

        public async Task<ActionResult> Edit(string id)
        {
            ActionResult httpStatusCodeResult;
            if (id != null)
            {
                DbSet<TipoLote> tipoLote = this.db.TipoLote;
                object[] objArray = new object[] { id };
                TipoLote tipoLote1 = await tipoLote.FindAsync(objArray);
                TipoLote tipoLote2 = tipoLote1;
                tipoLote1 = null;
                if (tipoLote2 != null)
                {
                    httpStatusCodeResult = base.View(tipoLote2);
                }
                else
                {
                    httpStatusCodeResult = base.HttpNotFound();
                }
            }
            else
            {
                httpStatusCodeResult = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "IdTipoLote,Nombre,Descripcion")] TipoLote tipoLote)
        {
            ActionResult action;
            if (!base.ModelState.IsValid)
            {
                action = base.View(tipoLote);
            }
            else
            {
                this.db.Entry<TipoLote>(tipoLote).State = EntityState.Modified;
                await this.db.SaveChangesAsync();
                action = base.RedirectToAction("Index");
            }
            return action;
        }

        [Autorizador(Id = "ADMIN-LOTES", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPageResults(string Buscar, string[] Columnas, int page, int pagesize, string SortColumn = "", string SortDirection = "")
        {
            ActionResult httpStatusCodeResult;
            try
            {
                TipoLotesVM tipoLotesVM = new TipoLotesVM();
                PaginaResultados<TipoLoteTableRow> paginaResultados = tipoLotesVM.GetPaginaResultados(Buscar, page, pagesize, SortColumn, SortDirection);
                paginaResultados.Columnas = Columnas.ToList<string>();
                paginaResultados.PaginaActual = page;
                httpStatusCodeResult = this.PartialView("_TipoLoteViewer", paginaResultados);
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
                where (x.IdModuloSistema != "ADMIN-LOTES" ? false : x.IdProyecto == value)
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

        [Autorizador(Id = "ADMIN-LOTES", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetTipoLoteById(string id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                httpStatusCodeResult = base.Json((new TipoLotesVM()).GetTipoLoteById(id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [Autorizador(Id = "ADMIN-LOTES", P = 'R')]
        public async Task<ActionResult> Index()
        {
            ((dynamic)base.ViewBag).PageSize = SystemCache.GetConfigValue("BASE-PAGE-SIZE");
            ((dynamic)base.ViewBag).P = this.GetPermisos();
            List<TipoLote> listAsync = await QueryableExtensions.ToListAsync<TipoLote>(this.db.TipoLote);
            return base.View(listAsync);
        }

        public ActionResult TipoLotesProyecto(string id)
        {
            Proyecto proyecto = (
                from o in this.db.Proyecto
                where o.IdProyecto == id
                select o).First<Proyecto>();
            ((dynamic)base.ViewBag).SelectedTab = 0;
            ((dynamic)base.ViewBag).SelectedProject = proyecto;
            return base.View();
        }

        [Autorizador(Id = "ADMIN-LOTES", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateTipoLote(TipoLote tl, string id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                TipoLotesVM tipoLotesVM = new TipoLotesVM();
                httpStatusCodeResult = base.Json(tipoLotesVM.UpdateTipoLote(tl, id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }
    }
}