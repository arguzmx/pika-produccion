using DBModelSQL.DataModel;
using Microsoft.CSharp.RuntimeBinder;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Angle.Areas.proyectos.Controllers
{
    public class sitioslaboralesController : Controller
    {
        private ARGUZCTLEntities db = new ARGUZCTLEntities();

        public sitioslaboralesController()
        {
        }

        public ActionResult Create(string IdProyecto, int index)
        {
            SitioLaboral sitioLaboral = new SitioLaboral()
            {
                IdSitioLaboral = Guid.NewGuid().ToString()
            };
            Proyecto proyecto = (
                from o in this.db.Proyecto
                where o.IdProyecto == IdProyecto
                select o).FirstOrDefault<Proyecto>();
            ((dynamic)base.ViewBag).SelectedTab = index;
            ((dynamic)base.ViewBag).SelectedProject = proyecto;
            sitioLaboral.IdProyecto = proyecto.IdProyecto;
            return base.View(sitioLaboral);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "IdSitioLaboral,IdProyecto,Nombre,Direccion")] SitioLaboral sitioLaboral)
        {
            ActionResult action;
            if (!base.ModelState.IsValid)
            {
                action = base.View(sitioLaboral);
            }
            else
            {
                DbSet<Proyecto> proyecto = this.db.Proyecto;
                Proyecto proyecto1 = (
                    from o in proyecto
                    where o.IdProyecto == sitioLaboral.IdProyecto
                    select o).FirstOrDefault<Proyecto>();
                ((dynamic)base.ViewBag).SelectedTab = 0;
                ((dynamic)base.ViewBag).SelectedProject = proyecto1;
                this.db.SitioLaboral.Add(sitioLaboral);
                await this.db.SaveChangesAsync();
                action = base.RedirectToAction("Index", new { IdProyecto = proyecto1.IdProyecto, index = 0 });
            }
            return action;
        }

        public async Task<ActionResult> Delete(string id)
        {
            ActionResult httpStatusCodeResult;
            if (id != null)
            {
                DbSet<SitioLaboral> sitioLaboral = this.db.SitioLaboral;
                object[] objArray = new object[] { id };
                SitioLaboral sitioLaboral1 = await sitioLaboral.FindAsync(objArray);
                SitioLaboral sitioLaboral2 = sitioLaboral1;
                sitioLaboral1 = null;
                DbSet<Proyecto> proyecto = this.db.Proyecto;
                Proyecto proyecto1 = (
                    from o in proyecto
                    where o.IdProyecto == sitioLaboral2.IdProyecto
                    select o).FirstOrDefault<Proyecto>();
                ((dynamic)base.ViewBag).SelectedTab = 0;
                ((dynamic)base.ViewBag).SelectedProject = proyecto1;
                if (sitioLaboral2 != null)
                {
                    httpStatusCodeResult = base.View(sitioLaboral2);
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
            DbSet<SitioLaboral> sitioLaboral = this.db.SitioLaboral;
            object[] objArray = new object[] { id };
            SitioLaboral sitioLaboral1 = await sitioLaboral.FindAsync(objArray);
            SitioLaboral sitioLaboral2 = sitioLaboral1;
            sitioLaboral1 = null;
            DbSet<Proyecto> proyecto = this.db.Proyecto;
            Proyecto proyecto1 = (
                from o in proyecto
                where o.IdProyecto == sitioLaboral2.IdProyecto
                select o).FirstOrDefault<Proyecto>();
            ((dynamic)base.ViewBag).SelectedTab = 0;
            ((dynamic)base.ViewBag).SelectedProject = proyecto1;
            this.db.SitioLaboral.Remove(sitioLaboral2);
            await this.db.SaveChangesAsync();
            ActionResult action = base.RedirectToAction("Index", new { IdProyecto = proyecto1.IdProyecto, index = 0 });
            return action;
        }

        public async Task<ActionResult> Details(string id)
        {
            ActionResult httpStatusCodeResult;
            if (id != null)
            {
                DbSet<SitioLaboral> sitioLaboral = this.db.SitioLaboral;
                object[] objArray = new object[] { id };
                SitioLaboral sitioLaboral1 = await sitioLaboral.FindAsync(objArray);
                SitioLaboral sitioLaboral2 = sitioLaboral1;
                sitioLaboral1 = null;
                DbSet<Proyecto> proyecto = this.db.Proyecto;
                Proyecto proyecto1 = (
                    from o in proyecto
                    where o.IdProyecto == sitioLaboral2.IdProyecto
                    select o).FirstOrDefault<Proyecto>();
                ((dynamic)base.ViewBag).SelectedTab = 0;
                ((dynamic)base.ViewBag).SelectedProject = proyecto1;
                if (sitioLaboral2 != null)
                {
                    httpStatusCodeResult = base.View(sitioLaboral2);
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

        public async Task<ActionResult> Edit(string id, string IdProyecto, int index = 0)
        {
            ActionResult httpStatusCodeResult;
            if (id != null)
            {
                DbSet<Proyecto> proyecto = this.db.Proyecto;
                Proyecto proyecto1 = (
                    from o in proyecto
                    where o.IdProyecto == IdProyecto
                    select o).FirstOrDefault<Proyecto>();
                ((dynamic)base.ViewBag).SelectedTab = index;
                ((dynamic)base.ViewBag).SelectedProject = proyecto1;
                DbSet<SitioLaboral> sitioLaboral = this.db.SitioLaboral;
                object[] objArray = new object[] { id };
                SitioLaboral sitioLaboral1 = await sitioLaboral.FindAsync(objArray);
                SitioLaboral sitioLaboral2 = sitioLaboral1;
                sitioLaboral1 = null;
                if (sitioLaboral2 != null)
                {
                    httpStatusCodeResult = base.View(sitioLaboral2);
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
        public async Task<ActionResult> Edit([Bind(Include = "IdSitioLaboral,IdProyecto,Nombre,Direccion")] SitioLaboral sitioLaboral)
        {
            ActionResult action;
            if (!base.ModelState.IsValid)
            {
                ((dynamic)base.ViewBag).IdProyecto = new SelectList(this.db.Proyecto, "IdProyecto", "Nombre", sitioLaboral.IdProyecto);
                action = base.View(sitioLaboral);
            }
            else
            {
                DbSet<Proyecto> proyecto = this.db.Proyecto;
                Proyecto proyecto1 = (
                    from o in proyecto
                    where o.IdProyecto == sitioLaboral.IdProyecto
                    select o).FirstOrDefault<Proyecto>();
                ((dynamic)base.ViewBag).SelectedTab = 0;
                ((dynamic)base.ViewBag).SelectedProject = proyecto1;
                this.db.Entry<SitioLaboral>(sitioLaboral).State = EntityState.Modified;
                await this.db.SaveChangesAsync();
                action = base.RedirectToAction("Index", new { IdProyecto = proyecto1.IdProyecto, index = 0 });
            }
            return action;
        }

        public async Task<ActionResult> Index(string IdProyecto)
        {
            DbSet<Proyecto> proyecto = this.db.Proyecto;
            Proyecto proyecto1 = (
                from o in proyecto
                where o.IdProyecto == IdProyecto
                select o).First<Proyecto>();
            ((dynamic)base.ViewBag).SelectedTab = 0;
            ((dynamic)base.ViewBag).SelectedProject = proyecto1;
            DbSet<SitioLaboral> sitioLaboral = this.db.SitioLaboral;
            IQueryable<SitioLaboral> sitioLaborals = sitioLaboral.Include<SitioLaboral, Proyecto>((SitioLaboral s) => s.Proyecto);
            IQueryable<SitioLaboral> idProyecto =
                from x in sitioLaborals
                where x.IdProyecto == proyecto1.IdProyecto
                select x;
            return base.View(await QueryableExtensions.ToListAsync<SitioLaboral>(idProyecto));
        }
    }
}