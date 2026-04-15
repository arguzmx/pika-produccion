using DBModelSQL.DataModel;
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
    public class DefectoEtapaLotesController : Controller
    {
        private ARGUZCTLEntities db = new ARGUZCTLEntities();

        public DefectoEtapaLotesController()
        {
        }

        public ActionResult Create(string l, string p)
        {
            base.ViewData["idlote"] = l;
            base.ViewData["idetapa"] = p;
            base.ViewData["etapa"] = (
                from x in this.db.EtapaProceso
                where x.IdEtapaProceso == p
                select x).First<EtapaProceso>();
            return base.View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "Id,Nombre,Descripcion,Severidad,IdEtapaProceso,IdTipoLote,TipoElemento")] DefectoEtapaLote defectoEtapaLote)
        {
            ActionResult action;
            if (!base.ModelState.IsValid)
            {
                base.ViewData["idlote"] = defectoEtapaLote.IdTipoLote;
                base.ViewData["idetapa"] = defectoEtapaLote.IdEtapaProceso;
                ViewDataDictionary viewData = base.ViewData;
                DbSet<EtapaProceso> etapaProceso = this.db.EtapaProceso;
                viewData["etapa"] = (
                    from x in etapaProceso
                    where x.IdEtapaProceso == defectoEtapaLote.IdEtapaProceso
                    select x).First<EtapaProceso>();
                action = base.View(defectoEtapaLote);
            }
            else
            {
                this.db.DefectosEtapaLote.Add(defectoEtapaLote);
                await this.db.SaveChangesAsync();
                action = base.RedirectToAction("Index", "DefectoEtapaLotes", new { area = "proyectos", l = defectoEtapaLote.IdTipoLote, p = defectoEtapaLote.IdEtapaProceso });
            }
            return action;
        }

        public async Task<ActionResult> Delete(int? id)
        {
            ActionResult httpStatusCodeResult;
            if (id.HasValue)
            {
                DbSet<DefectoEtapaLote> defectosEtapaLote = this.db.DefectosEtapaLote;
                object[] objArray = new object[] { id };
                DefectoEtapaLote defectoEtapaLote = await defectosEtapaLote.FindAsync(objArray);
                DefectoEtapaLote defectoEtapaLote1 = defectoEtapaLote;
                defectoEtapaLote = null;
                DbSet<HistorialDefectos> historialDefectos = this.db.HistorialDefectos;
                int num = await (
                    from x in historialDefectos
                    where x.DefectoEtapaLoteId == (int)id
                    select x).CountAsync<HistorialDefectos>();
                base.ViewData["linked"] = num;
                base.ViewData["idlote"] = defectoEtapaLote1.IdTipoLote;
                base.ViewData["idetapa"] = defectoEtapaLote1.IdEtapaProceso;
                ViewDataDictionary viewData = base.ViewData;
                DbSet<EtapaProceso> etapaProceso = this.db.EtapaProceso;
                viewData["etapa"] = (
                    from x in etapaProceso
                    where x.IdEtapaProceso == defectoEtapaLote1.IdEtapaProceso
                    select x).First<EtapaProceso>();
                if (defectoEtapaLote1 != null)
                {
                    httpStatusCodeResult = base.View(defectoEtapaLote1);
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
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            DbSet<DefectoEtapaLote> defectosEtapaLote = this.db.DefectosEtapaLote;
            object[] objArray = new object[] { id };
            DefectoEtapaLote defectoEtapaLote = await defectosEtapaLote.FindAsync(objArray);
            DefectoEtapaLote defectoEtapaLote1 = defectoEtapaLote;
            defectoEtapaLote = null;
            string idTipoLote = defectoEtapaLote1.IdTipoLote;
            string idEtapaProceso = defectoEtapaLote1.IdEtapaProceso;
            this.db.DefectosEtapaLote.Remove(defectoEtapaLote1);
            await this.db.SaveChangesAsync();
            ActionResult action = base.RedirectToAction("Index", "DefectoEtapaLotes", new { area = "proyectos", l = idTipoLote, p = idEtapaProceso });
            return action;
        }

        public async Task<ActionResult> Details(int? id)
        {
            ActionResult httpStatusCodeResult;
            if (id.HasValue)
            {
                DbSet<DefectoEtapaLote> defectosEtapaLote = this.db.DefectosEtapaLote;
                object[] objArray = new object[] { id };
                DefectoEtapaLote defectoEtapaLote = await defectosEtapaLote.FindAsync(objArray);
                DefectoEtapaLote defectoEtapaLote1 = defectoEtapaLote;
                defectoEtapaLote = null;
                if (defectoEtapaLote1 != null)
                {
                    httpStatusCodeResult = base.View(defectoEtapaLote1);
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

        public async Task<ActionResult> Edit(int? id)
        {
            ActionResult httpStatusCodeResult;
            if (id.HasValue)
            {
                DbSet<DefectoEtapaLote> defectosEtapaLote = this.db.DefectosEtapaLote;
                object[] objArray = new object[] { id };
                DefectoEtapaLote defectoEtapaLote = await defectosEtapaLote.FindAsync(objArray);
                DefectoEtapaLote defectoEtapaLote1 = defectoEtapaLote;
                defectoEtapaLote = null;
                base.ViewData["idlote"] = defectoEtapaLote1.IdTipoLote;
                base.ViewData["idetapa"] = defectoEtapaLote1.IdEtapaProceso;
                ViewDataDictionary viewData = base.ViewData;
                DbSet<EtapaProceso> etapaProceso = this.db.EtapaProceso;
                viewData["etapa"] = (
                    from x in etapaProceso
                    where x.IdEtapaProceso == defectoEtapaLote1.IdEtapaProceso
                    select x).First<EtapaProceso>();
                if (defectoEtapaLote1 != null)
                {
                    httpStatusCodeResult = base.View(defectoEtapaLote1);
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
        public async Task<ActionResult> Edit([Bind(Include = "Id,Nombre,Descripcion,Severidad,IdEtapaProceso,IdTipoLote,TipoElemento")] DefectoEtapaLote defectoEtapaLote)
        {
            ActionResult action;
            if (!base.ModelState.IsValid)
            {
                base.ViewData["idlote"] = defectoEtapaLote.IdTipoLote;
                base.ViewData["idetapa"] = defectoEtapaLote.IdEtapaProceso;
                ViewDataDictionary viewData = base.ViewData;
                DbSet<EtapaProceso> etapaProceso = this.db.EtapaProceso;
                viewData["etapa"] = (
                    from x in etapaProceso
                    where x.IdEtapaProceso == defectoEtapaLote.IdEtapaProceso
                    select x).First<EtapaProceso>();
                action = base.View(defectoEtapaLote);
            }
            else
            {
                this.db.Entry<DefectoEtapaLote>(defectoEtapaLote).State = EntityState.Modified;
                await this.db.SaveChangesAsync();
                action = base.RedirectToAction("Index", "DefectoEtapaLotes", new { area = "proyectos", l = defectoEtapaLote.IdTipoLote, p = defectoEtapaLote.IdEtapaProceso });
            }
            return action;
        }

        public async Task<ActionResult> Index(string l, string p)
        {
            DbSet<DefectoEtapaLote> defectosEtapaLote = this.db.DefectosEtapaLote;
            IQueryable<DefectoEtapaLote> idTipoLote =
                from x in defectosEtapaLote
                where x.IdTipoLote == l && x.IdEtapaProceso == p
                select x;
            IQueryable<DefectoEtapaLote> defectoEtapaLotes = idTipoLote.Include<DefectoEtapaLote, EtapaProceso>((DefectoEtapaLote d) => d.Etapa);
            IQueryable<DefectoEtapaLote> defectoEtapaLotes1 = defectoEtapaLotes.Include<DefectoEtapaLote, TipoLote>((DefectoEtapaLote d) => d.TipoLote);
            base.ViewData["idlote"] = l;
            base.ViewData["idetapa"] = p;
            ViewDataDictionary viewData = base.ViewData;
            DbSet<EtapaProceso> etapaProceso = this.db.EtapaProceso;
            viewData["etapa"] = (
                from x in etapaProceso
                where x.IdEtapaProceso == p
                select x).First<EtapaProceso>();
            return base.View(await QueryableExtensions.ToListAsync<DefectoEtapaLote>(defectoEtapaLotes1));
        }
    }
}