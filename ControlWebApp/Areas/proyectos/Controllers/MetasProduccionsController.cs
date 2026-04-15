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
using System.Data.SqlClient;

namespace Angle.Areas.proyectos.Controllers
{
    public class MetasProduccionsController : Controller
    {
        private ARGUZCTLEntities db = new ARGUZCTLEntities();

        // GET: proyectos/MetasProduccions
        public async Task<ActionResult> Index(string IdProyecto)
        {
            Proyecto p = (from o in db.Proyecto where o.IdProyecto == IdProyecto select o).First();
            ViewBag.SelectedTab = 5;
            ViewBag.SelectedProject = p;

            ViewBag.proyectoid = IdProyecto;
            var metaProduccion = db.MetaProduccion.Where(x=>x.IdProyecto==IdProyecto).Include(m => m.Proyecto);
            string sqls = "select *  from ElementoMetaProdccion where IdMetaProduccion in (select IdMetaProduccion from MetaProduccion where IdProyecto='" + IdProyecto + "')";
            ViewBag.proyecto = db.Proyecto.Find(IdProyecto);
            ViewBag.elementos = db.Database.SqlQuery<ElementoMetaProdccion>(sqls, new SqlParameter("", "")).ToList();
            return View(await metaProduccion.ToListAsync());
        }

        // GET: proyectos/MetasProduccions/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            MetaProduccion metaProduccion = await db.MetaProduccion.FindAsync(id);
            if (metaProduccion == null)
            {
                return HttpNotFound();
            }
            return View(metaProduccion);
        }

        // GET: proyectos/MetasProduccions/Create
        public ActionResult Create(string Id)
        {
            Proyecto p = (from o in db.Proyecto where o.IdProyecto == Id select o).First();
            ViewBag.SelectedTab = 5;
            ViewBag.SelectedProject = p;

            ViewData["proyectoid"] = Id;
            ViewBag.proyectoid = Id;
            ViewBag.IdProyecto = new SelectList(db.Proyecto.Where(x=>x.IdProyecto== Id), "IdProyecto", "Nombre");
            return View();
        }

        // POST: proyectos/MetasProduccions/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "IdMetaProduccion,IdProyecto,Nombre,FechaMeta, InicioMeta")] MetaProduccion metaProduccion, short ProductoMeta, int CantidadMeta)
        {
            ViewData["proyectoid"] = metaProduccion.IdProyecto;
            if (ModelState.IsValid && !string.IsNullOrEmpty(metaProduccion.Nombre))
            {
                db.MetaProduccion.Add(metaProduccion);
                await db.SaveChangesAsync();

                ElementoMetaProdccion em = new ElementoMetaProdccion()
                {
                    Cantidad = CantidadMeta,
                    IdMetaProduccion = metaProduccion.IdMetaProduccion,
                    Tipo = ProductoMeta
                };
                db.ElementoMetaProdccion.Add(em);
                db.SaveChanges();

                return RedirectToAction("Index", new { IdProyecto = metaProduccion.IdProyecto });
            }
            else
            {
                ModelState.AddModelError("", "Ingrese todos los campos");
            }

            ViewBag.IdProyecto = new SelectList(db.Proyecto, "IdProyecto", "Nombre", metaProduccion.IdProyecto);
            return View(metaProduccion);
        }

        // GET: proyectos/MetasProduccions/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            MetaProduccion metaProduccion = await db.MetaProduccion.FindAsync(id);
            if (metaProduccion == null)
            {
                return HttpNotFound();
            }

            string IdProyecto = metaProduccion.IdProyecto;
            Proyecto p = (from o in db.Proyecto where o.IdProyecto == IdProyecto select o).First();
            ViewBag.SelectedTab = 5;
            ViewBag.SelectedProject = p;

            ViewData["proyectoid"] = IdProyecto;
            ViewBag.proyectoid = IdProyecto;

            ElementoMetaProdccion em = (from o in db.ElementoMetaProdccion where o.IdMetaProduccion == metaProduccion.IdMetaProduccion select o).Take(1).SingleOrDefault();

            ViewBag.ElementoMetaProdccion = em;
            //ViewBag.IdProyecto = new SelectList(db.Proyecto, "IdProyecto", "Nombre", metaProduccion.IdProyecto);
            return View(metaProduccion);
        }

        // POST: proyectos/MetasProduccions/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "IdMetaProduccion,IdProyecto,Nombre,FechaMeta, InicioMeta")] MetaProduccion metaProduccion, short ProductoMeta, int CantidadMeta, int IdElementoMetaProdccion)
        {
            ViewData["proyectoid"] = metaProduccion.IdProyecto;
            if (ModelState.IsValid && !string.IsNullOrEmpty(metaProduccion.Nombre))
            {
                db.Entry(metaProduccion).State = EntityState.Modified;
                await db.SaveChangesAsync();

                ElementoMetaProdccion em = db.ElementoMetaProdccion.Find(IdElementoMetaProdccion);
                em.Cantidad = CantidadMeta;
                em.Tipo = ProductoMeta;
                db.SaveChanges();

                return RedirectToAction("Index" ,new { IdProyecto = metaProduccion.IdProyecto } );
            }
            else
            {
                ModelState.AddModelError("", "Ingrese todos los campos");
            }
            ViewBag.IdProyecto = new SelectList(db.Proyecto, "IdProyecto", "Nombre", metaProduccion.IdProyecto);
            return View(metaProduccion);
        }

        // GET: proyectos/MetasProduccions/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            MetaProduccion metaProduccion = await db.MetaProduccion.FindAsync(id);
            if (metaProduccion == null)
            {
                return HttpNotFound();
            }
            return View(metaProduccion);
        }

        // POST: proyectos/MetasProduccions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            List<ElementoMetaProdccion> ems = db.ElementoMetaProdccion.Where(x => x.IdMetaProduccion == id).ToList();
            db.ElementoMetaProdccion.RemoveRange(ems);
            db.SaveChanges();


            MetaProduccion metaProduccion = await db.MetaProduccion.FindAsync(id);
            string idp = metaProduccion.IdProyecto;
            db.MetaProduccion.Remove(metaProduccion);
            await db.SaveChangesAsync();

            return RedirectToAction("Index", new { IdProyecto = idp });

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
