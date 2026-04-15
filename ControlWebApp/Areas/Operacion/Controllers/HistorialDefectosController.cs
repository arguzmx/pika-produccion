using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.Web;
using System.Web.Mvc;
using DBModelSQL.DataModel;
using Angle.Models;
using ControlViewModel.Operacion;
using System.Configuration;
using ControlDefiniciones.enums;

namespace Angle.Areas.Operacion.Controllers
{
    public class HistorialDefectosController : Controller
    {
        private ARGUZCTLEntities db = new ARGUZCTLEntities();


        [HttpPost]
        [ValidateAntiForgeryToken]

        public PartialViewResult Buscar(string txtBuscar, int page, int pagesize, string SortColumn, string SortDirection)
        {
            page = page - 1;

            DefectosVM<DefectoUITable> listado = new DefectosVM<DefectoUITable>();
            var lista = listado.ObtienePagina(txtBuscar, 0, int.Parse(ConfigurationManager.AppSettings["base-page-size"]), SortColumn, SortDirection);

            ViewData["totalregistros"] = listado.TotalRegistros;
            ViewData["paginas"] = listado.Paginas;
            ViewData["pagina"] = page + 1;
            ViewData["SortColumn"] = SortColumn;
            ViewData["SortDirection"] = SortDirection;
            return PartialView("_ListaDefectos", lista);
        }


            // GET: Operacion/HistorialDefectos
            public async Task<ActionResult> Index()
        {
            ViewData["pagesize"] = int.Parse(ConfigurationManager.AppSettings["base-page-size"]);
            var historialDefectos = db.HistorialDefectos.Include(h => h.DefectoEtapaLote).Include(h => h.Empleado).Include(h => h.EtapaProceso).Include(h => h.Proyecto).Include(h => h.ReportadoPor).Include(h => h.SitioLaboral);
            return View(await historialDefectos.ToListAsync());
        }

        // GET: Operacion/HistorialDefectos/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            HistorialDefectos historialDefectos = await db.HistorialDefectos.FindAsync(id);
            if (historialDefectos == null)
            {
                return HttpNotFound();
            }
            return View(historialDefectos);
        }


        private string GetIdLote() {
            return "";
        }


        [HttpGet]
        public ActionResult ObtieneDefectos(string id) {
            string idlote = CookieManager.GetTipoLoteFromCookie(Request.Cookies[CookieManager.LOTECOOKIENAME]);
            return Json( db.DefectosEtapaLote.Where(x => x.IdTipoLote == idlote && x.IdEtapaProceso == id).OrderBy(x => x.Nombre).ToList(), JsonRequestBehavior.AllowGet);
        }



        private void ViewCreteSetup(string Idetapa) {
            var cookie = CookieManager.readUserCookie(Request.Cookies[CookieManager.USRCOOKIENAME].Value, false);
            string idlote = CookieManager.GetTipoLoteFromCookie(Request.Cookies[CookieManager.LOTECOOKIENAME]);
            string idproyecto = CookieManager.GetProyectoFromCookie(Request.Cookies[CookieManager.LOTECOOKIENAME]);
            string idsitio = CookieManager.GetSitioFromCookie(Request.Cookies[CookieManager.LOTECOOKIENAME]);
            string sqls = $@"select e.*  from Empleado e
                            inner join RolEmpleado re on e.IdEmpleado =re.IdEmpleado 
                            where re.IdSitioLaboral ='{idsitio}' and e.Estado=1 order by Nombre, Apellidos";
            
            List<EtapaProceso> etapas = db.EtapaProceso.Where(x => x.IdTipoLote == idlote).OrderBy(x => x.Indice).ToList();
            List<DefectoEtapaLote> defectos = new List<DefectoEtapaLote>();
            List<Empleado> empleados = db.Database.SqlQuery<Empleado>(sqls, new System.Data.SqlClient.SqlParameter("", "")).ToList();

            if (Idetapa != "")
            {
               defectos = db.DefectosEtapaLote.Where(x => x.IdTipoLote == idlote && x.IdEtapaProceso == Idetapa).OrderBy(x => x.Nombre).ToList();
            }
            else {
                if (etapas.Count > 0)
                {
                    string ide = etapas.First().IdEtapaProceso;
                    defectos = db.DefectosEtapaLote.Where(x => x.IdTipoLote == idlote && x.IdEtapaProceso == ide).OrderBy(x => x.Nombre).ToList();
                }
            }

 

            ViewBag.etapas = etapas;
            ViewBag.defectos = defectos;
            ViewBag.empleados = empleados;
            ViewBag.IdProyecto = idproyecto;
            ViewBag.IdSitioLaboral = idsitio;
            ViewBag.IdReportadoPor = cookie.IdEmpleado;
            ViewBag.IdTipoLote = idlote;

        }

        // GET: Operacion/HistorialDefectos/Create
        public ActionResult Create()
        {
            HistorialDefectos historialDefectos = new HistorialDefectos();
            historialDefectos.IdEtapaProceso = "";

            ViewCreteSetup("");

            return View(historialDefectos);
        }

        // POST: Operacion/HistorialDefectos/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "Id,Fecha,DefectoEtapaLoteId,IdEmpleado,IdReportadoPor,IdProyecto,IdSitioLaboral,IdEtapaProceso,IdObjetoAsociado,CodigoExterno")] HistorialDefectos historialDefectos)
        {
 
            historialDefectos.Fecha = DateTime.Now;
            string idproyecto = CookieManager.GetProyectoFromCookie(Request.Cookies[CookieManager.LOTECOOKIENAME]);

            if (ModelState.IsValid)
            {
                DefectoEtapaLote d= db.DefectosEtapaLote.Find(historialDefectos.DefectoEtapaLoteId);
                int idobjeto = 0;
                string idempleado = "";
                int tipo = d.TipoElemento.GetHashCode();
                switch (d.TipoElemento) {
                    case TipoObjetoEtapa.caja:
                        Caja c = db.Caja.Where(x => x.CodigoExterno == historialDefectos.CodigoExterno && x.IdProyecto == idproyecto).SingleOrDefault();
                        if (c != null)
                        {
                            idobjeto = c.IdCaja;

                            List<HistorialProceso > hps= db.HistorialProceso.Where(x => x.IdObjetoAsociado == idobjeto
                            && x.IdEtapaProceso == historialDefectos.IdEtapaProceso
                            && x.TipoObjetoAplicable== tipo).OrderByDescending(x => x.IdHistorialProceso).ToList();
                            if (hps.Count > 0) {
                                idempleado = hps[0].IdEmpleado;
                            }

                        }
                        else {
                            ModelState.AddModelError("CodigoExterno", $"No existe una caja {historialDefectos.CodigoExterno}");
                        }
                        break;

                    case TipoObjetoEtapa.expediente:
                        Expediente e = db.Expediente.Where(x => x.CodigoExterno == historialDefectos.CodigoExterno && x.IdProyecto == idproyecto).SingleOrDefault();
                        if (e != null)
                        {
                            idobjeto = e.IdExpediente;
                            List<HistorialProceso> hps = db.HistorialProceso.Where(x => x.IdObjetoAsociado == idobjeto
                            && x.IdEtapaProceso == historialDefectos.IdEtapaProceso
                            && x.TipoObjetoAplicable == tipo).OrderByDescending(x => x.IdHistorialProceso).ToList();
                            if (hps.Count > 0)
                            {
                                idempleado = hps[0].IdEmpleado;
                            }
                        }
                        else
                        {
                            ModelState.AddModelError("CodigoExterno", $"No existe un expediente {historialDefectos.CodigoExterno}");
                        }
                        break;

                    case TipoObjetoEtapa.documento:
                        Documento doc = db.Documento.Where(x => x.CodigoExterno == historialDefectos.CodigoExterno && x.IdProyecto == idproyecto).SingleOrDefault();
                        if (doc != null)
                        {
                            idobjeto = doc.IdDocumento;
                            List<HistorialProceso> hps = db.HistorialProceso.Where(x => x.IdObjetoAsociado == idobjeto
                   && x.IdEtapaProceso == historialDefectos.IdEtapaProceso
                   && x.TipoObjetoAplicable == tipo).OrderByDescending(x => x.IdHistorialProceso).ToList();
                            if (hps.Count > 0)
                            {
                                idempleado = hps[0].IdEmpleado;
                            }
                        }
                        else
                        {
                            ModelState.AddModelError("CodigoExterno", $"No existe un documento {historialDefectos.CodigoExterno}");
                        }
                        break;
                }

                if ((historialDefectos.IdEmpleado == "0") && (idempleado == ""))
                {
                    ModelState.AddModelError("",$"No hay un empleado asignado en esta etapa para {historialDefectos.CodigoExterno}");
                    ViewCreteSetup(historialDefectos.IdEtapaProceso);
                    return View(historialDefectos);
                }
            
                if (idobjeto > 0)
                {
                    DefectoEtapaLote def = db.DefectosEtapaLote.Find(historialDefectos.DefectoEtapaLoteId);
                    historialDefectos.TipoElemento = def.TipoElemento;
                    if (historialDefectos.IdEmpleado == "0") {
                        historialDefectos.IdEmpleado = idempleado;
                    }
                    db.HistorialDefectos.Add(historialDefectos);
                    await db.SaveChangesAsync();
                    return RedirectToAction("Index");
                }
 
              
            }

            ViewCreteSetup(historialDefectos.IdEtapaProceso);
            return View(historialDefectos);
        }

        // GET: Operacion/HistorialDefectos/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            HistorialDefectos historialDefectos = await db.HistorialDefectos.FindAsync(id);
            if (historialDefectos == null)
            {
                return HttpNotFound();
            }
            ViewBag.DefectoEtapaLoteId = new SelectList(db.DefectosEtapaLote.Where(x=>x.IdTipoLote=="").ToList() ,  "Id", "Nombre", historialDefectos.DefectoEtapaLoteId);
            ViewBag.IdEmpleado = new SelectList(db.Empleado, "IdEmpleado", "IdUnico", historialDefectos.IdEmpleado);
            ViewBag.IdEtapaProceso = new SelectList(db.EtapaProceso, "IdEtapaProceso", "IdEtapaProcesoPadre", historialDefectos.IdEtapaProceso);
            ViewBag.IdProyecto = new SelectList(db.Proyecto, "IdProyecto", "Nombre", historialDefectos.IdProyecto);
            ViewBag.IdReportadoPor = new SelectList(db.Empleado, "IdEmpleado", "IdUnico", historialDefectos.IdReportadoPor);
            ViewBag.IdSitioLaboral = new SelectList(db.SitioLaboral, "IdSitioLaboral", "IdProyecto", historialDefectos.IdSitioLaboral);
            return View(historialDefectos);
        }

        // POST: Operacion/HistorialDefectos/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "Id,Fecha,DefectoEtapaLoteId,IdEmpleado,IdReportadoPor,IdProyecto,IdSitioLaboral,IdEtapaProceso,IdObjetoAsociado")] HistorialDefectos historialDefectos)
        {
            if (ModelState.IsValid)
            {
                db.Entry(historialDefectos).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.DefectoEtapaLoteId = new SelectList(db.DefectosEtapaLote, "Id", "Nombre", historialDefectos.DefectoEtapaLoteId);
            ViewBag.IdEmpleado = new SelectList(db.Empleado, "IdEmpleado", "IdUnico", historialDefectos.IdEmpleado);
            ViewBag.IdEtapaProceso = new SelectList(db.EtapaProceso, "IdEtapaProceso", "IdEtapaProcesoPadre", historialDefectos.IdEtapaProceso);
            ViewBag.IdProyecto = new SelectList(db.Proyecto, "IdProyecto", "Nombre", historialDefectos.IdProyecto);
            ViewBag.IdReportadoPor = new SelectList(db.Empleado, "IdEmpleado", "IdUnico", historialDefectos.IdReportadoPor);
            ViewBag.IdSitioLaboral = new SelectList(db.SitioLaboral, "IdSitioLaboral", "IdProyecto", historialDefectos.IdSitioLaboral);
            return View(historialDefectos);
        }

        // GET: Operacion/HistorialDefectos/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            HistorialDefectos historialDefectos = await db.HistorialDefectos.FindAsync(id);
            if (historialDefectos == null)
            {
                return HttpNotFound();
            }
            return View(historialDefectos);
        }

        // POST: Operacion/HistorialDefectos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            HistorialDefectos historialDefectos = await db.HistorialDefectos.FindAsync(id);
            db.HistorialDefectos.Remove(historialDefectos);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
