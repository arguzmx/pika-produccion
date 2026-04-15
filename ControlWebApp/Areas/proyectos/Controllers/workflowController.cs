using ControlViewModel.Proyectos.workflow;
using DBModelSQL.DataModel;
using DBModelSQL.DataModel.WF.Plugin;
using Microsoft.CSharp.RuntimeBinder;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Angle.Areas.proyectos.Controllers
{
    public class workflowController : Controller
    {
        private ARGUZCTLEntities db = new ARGUZCTLEntities();

        public workflowController()
        {
        }

        [HttpGet]
        public ActionResult Create(string id)
        {
            ((dynamic)base.ViewBag).listaEtapas = (
                from x in this.db.EtapaProceso.ToList<EtapaProceso>()
                where x.IdTipoLote == id
                select x).ToList<EtapaProceso>();
            ((dynamic)base.ViewBag).IdTipoLote = id;
            dynamic viewBag = base.ViewBag;
            DbSet<Plugin> wFPlugins = this.db.WFPlugins;
            viewBag.Plugins = (
                from x in wFPlugins
                orderby x.Name
                select x).ToList<Plugin>();
            return base.PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(EtapaProceso etapaProceso)
        {
            ActionResult actionResult;
            if (!base.ModelState.IsValid)
            {
                dynamic viewBag = base.ViewBag;
                DbSet<Plugin> wFPlugins = this.db.WFPlugins;
                viewBag.Plugins = (
                    from x in wFPlugins
                    orderby x.Name
                    select x).ToList<Plugin>();
                ((dynamic)base.ViewBag).listaEtapas = this.db.EtapaProceso.ToList<EtapaProceso>();
                ((dynamic)base.ViewBag).IdTipoLote = etapaProceso.IdTipoLote;
                actionResult = base.PartialView(etapaProceso);
            }
            else
            {
                string str = await (new ModeloEtapaProceso()).crearEtapa(etapaProceso);
                string str1 = str;
                str = null;
                actionResult = base.Content(str1);
            }
            return actionResult;
        }

        public async Task<ActionResult> Delete(string id)
        {
            EtapaProceso etapaProceso = await (new ModeloEtapaProceso()).obtieneEtapa(id);
            EtapaProceso etapaProceso1 = etapaProceso;
            etapaProceso = null;
            return base.View(etapaProceso1);
        }

        [HttpGet]
        public async Task<ActionResult> Edit(string id, string wfid)
        {
            EtapaProceso etapaProceso = await (new ModeloEtapaProceso()).obtieneEtapa(id);
            EtapaProceso etapaProceso1 = etapaProceso;
            etapaProceso = null;
            ((dynamic)base.ViewBag).listaEtapas = (
                from x in this.db.EtapaProceso.ToList<EtapaProceso>()
                where (x.IdTipoLote != etapaProceso1.IdTipoLote ? false : !x.Elminada)
                select x).ToList<EtapaProceso>();
            ((dynamic)base.ViewBag).IdTipoLote = new SelectList(this.db.TipoLote, "IdTipoLote", "Nombre", etapaProceso1.IdTipoLote);
            ((dynamic)base.ViewBag).wfid = wfid;
            dynamic viewBag = base.ViewBag;
            DbSet<Plugin> wFPlugins = this.db.WFPlugins;
            viewBag.Plugins = (
                from x in wFPlugins
                orderby x.Name
                select x).ToList<Plugin>();
            return base.PartialView(etapaProceso1);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(EtapaProceso etapaProceso)
        {
            ActionResult actionResult;
            if (!base.ModelState.IsValid)
            {
                dynamic viewBag = base.ViewBag;
                DbSet<Plugin> wFPlugins = this.db.WFPlugins;
                viewBag.Plugins = (
                    from x in wFPlugins
                    orderby x.Name
                    select x).ToList<Plugin>();
                ((dynamic)base.ViewBag).listaEtapas = this.db.EtapaProceso.ToList<EtapaProceso>();
                ((dynamic)base.ViewBag).IdTipoLote = new SelectList(this.db.TipoLote, "IdTipoLote", "Nombre", etapaProceso.IdTipoLote);
                actionResult = base.PartialView(etapaProceso);
            }
            else
            {
                string str = await (new ModeloEtapaProceso()).editarEtapa(etapaProceso);
                string str1 = str;
                str = null;
                actionResult = base.Content(str1);
            }
            return actionResult;
        }

        public async Task<ActionResult> Index(string id)
        {
            DbSet<EtapaProceso> etapaProceso = this.db.EtapaProceso;
            IQueryable<EtapaProceso> idTipoLote =
                from x in etapaProceso
                where x.IdTipoLote == id && !x.Elminada
                select x;
            IQueryable<EtapaProceso> etapaProcesos = idTipoLote.Include<EtapaProceso, EtapaProceso>((EtapaProceso e) => e.EtapaProceso2);
            IQueryable<EtapaProceso> etapaProcesos1 = etapaProcesos.Include<EtapaProceso, TipoLote>((EtapaProceso e) => e.TipoLote);
            IQueryable<EtapaProceso> etapaProcesos2 = etapaProcesos1.Include<EtapaProceso, Plugin>((EtapaProceso e) => e.Plugin);
            IOrderedQueryable<EtapaProceso> indice =
                from o in etapaProcesos2
                orderby o.Indice
                select o;
            List<EtapaProceso> listAsync = await QueryableExtensions.ToListAsync<EtapaProceso>(indice);
            List<EtapaProceso> list = listAsync;
            listAsync = null;
            List<EtapaProceso> etapaProcesos3 = list;
            list = (
                from x in etapaProcesos3
                orderby x.IdTipoLote
                select x).ToList<EtapaProceso>();
            ((dynamic)base.ViewBag).wfid = id;
            return base.View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> TaskDelete(string id)
        {
            string str = await (new ModeloEtapaProceso()).EliminarEtapa(id);
            string str1 = str;
            str = null;
            return base.Json(str1);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> TaskReorder(string id, int oldidx, int newidx)
        {
            ModeloEtapaProceso modeloEtapaProceso = new ModeloEtapaProceso();
            bool flag = await modeloEtapaProceso.ReordenarEtapa(id, oldidx, newidx);
            return base.Json(flag);
        }
    }
}