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
    public class DocumentoTipoLotesController : Controller
    {
        private ARGUZCTLEntities db = new ARGUZCTLEntities();

        public DocumentoTipoLotesController()
        {
        }

        public ActionResult Create()
        {
            DocumentoTipoLote documentoTipoLote = new DocumentoTipoLote()
            {
                IdDocumentoTipoLote = Guid.NewGuid().ToString()
            };
            ((dynamic)base.ViewBag).IdTipoLote = new SelectList(this.db.TipoLote, "IdTipoLote", "Nombre");
            return base.View(documentoTipoLote);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "IdDocumentoTipoLote,IdTipoLote,Nombre,Obligatorio,CSVFormatoSalida,CSVResolucion,CSVColor")] DocumentoTipoLote documentoTipoLote)
        {
            ActionResult action;
            if (!base.ModelState.IsValid)
            {
                ((dynamic)base.ViewBag).IdTipoLote = new SelectList(this.db.TipoLote, "IdTipoLote", "Nombre", documentoTipoLote.IdTipoLote);
                action = base.View(documentoTipoLote);
            }
            else
            {
                int num = 0;
                try
                {
                    DbSet<DocumentoTipoLote> documentoTipoLotes = this.db.DocumentoTipoLote;
                    IQueryable<DocumentoTipoLote> idTipoLote =
                        from o in documentoTipoLotes
                        where o.IdTipoLote == documentoTipoLote.IdTipoLote
                        select o;
                    num = (
                        from o in idTipoLote
                        select o.Indice).Max<int>() + 1;
                }
                catch (Exception exception)
                {
                    num = 1;
                }
                documentoTipoLote.Indice = num;
                this.db.DocumentoTipoLote.Add(documentoTipoLote);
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
                DbSet<DocumentoTipoLote> documentoTipoLote = this.db.DocumentoTipoLote;
                object[] objArray = new object[] { id };
                DocumentoTipoLote documentoTipoLote1 = await documentoTipoLote.FindAsync(objArray);
                DocumentoTipoLote documentoTipoLote2 = documentoTipoLote1;
                documentoTipoLote1 = null;
                if (documentoTipoLote2 != null)
                {
                    httpStatusCodeResult = base.View(documentoTipoLote2);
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
            DbSet<DocumentoTipoLote> documentoTipoLote = this.db.DocumentoTipoLote;
            object[] objArray = new object[] { id };
            DocumentoTipoLote documentoTipoLote1 = await documentoTipoLote.FindAsync(objArray);
            DocumentoTipoLote documentoTipoLote2 = documentoTipoLote1;
            documentoTipoLote1 = null;
            this.db.DocumentoTipoLote.Remove(documentoTipoLote2);
            await this.db.SaveChangesAsync();
            return base.RedirectToAction("Index");
        }

        public async Task<ActionResult> Details(string id)
        {
            ActionResult httpStatusCodeResult;
            if (id != null)
            {
                DbSet<DocumentoTipoLote> documentoTipoLote = this.db.DocumentoTipoLote;
                object[] objArray = new object[] { id };
                DocumentoTipoLote documentoTipoLote1 = await documentoTipoLote.FindAsync(objArray);
                DocumentoTipoLote documentoTipoLote2 = documentoTipoLote1;
                documentoTipoLote1 = null;
                if (documentoTipoLote2 != null)
                {
                    httpStatusCodeResult = base.View(documentoTipoLote2);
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
                DbSet<DocumentoTipoLote> documentoTipoLote = this.db.DocumentoTipoLote;
                object[] objArray = new object[] { id };
                DocumentoTipoLote documentoTipoLote1 = await documentoTipoLote.FindAsync(objArray);
                DocumentoTipoLote documentoTipoLote2 = documentoTipoLote1;
                documentoTipoLote1 = null;
                if (documentoTipoLote2 != null)
                {
                    ((dynamic)base.ViewBag).IdTipoLote = new SelectList(this.db.TipoLote, "IdTipoLote", "Nombre", documentoTipoLote2.IdTipoLote);
                    httpStatusCodeResult = base.View(documentoTipoLote2);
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
        public async Task<ActionResult> Edit([Bind(Include = "IdDocumentoTipoLote,IdTipoLote,Nombre,Obligatorio,CSVFormatoSalida,CSVResolucion,CSVColor")] DocumentoTipoLote documentoTipoLote)
        {
            ActionResult action;
            if (!base.ModelState.IsValid)
            {
                ((dynamic)base.ViewBag).IdTipoLote = new SelectList(this.db.TipoLote, "IdTipoLote", "Nombre", documentoTipoLote.IdTipoLote);
                action = base.View(documentoTipoLote);
            }
            else
            {
                this.db.Entry<DocumentoTipoLote>(documentoTipoLote).State = EntityState.Modified;
                await this.db.SaveChangesAsync();
                action = base.RedirectToAction("Index");
            }
            return action;
        }

        public async Task<ActionResult> Index()
        {
            DbSet<DocumentoTipoLote> documentoTipoLote = this.db.DocumentoTipoLote;
            IQueryable<DocumentoTipoLote> documentoTipoLotes = documentoTipoLote.Include<DocumentoTipoLote, TipoLote>((DocumentoTipoLote d) => d.TipoLote);
            IOrderedQueryable<DocumentoTipoLote> indice =
                from x in documentoTipoLotes
                orderby x.Indice
                select x;
            return base.View(await QueryableExtensions.ToListAsync<DocumentoTipoLote>(indice));
        }
    }
}