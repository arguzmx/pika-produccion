using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DBModelSQL.DataModel;
using ControlViewModel.Tasks;
using ControlViewModel.ClasesBase;
using System.Data.SqlClient;
using System.Configuration;
using ControlViewModel.Comunes;

namespace Angle.Areas.Tasks.Controllers
{
    public class bookmarksController : Controller
    {
        private ARGUZCTLEntities db = new ARGUZCTLEntities();
        // GET: Tasks/bookmarks
        public ActionResult Index(int IdExpediente)
        {
            ModeloIndiceDocumento helper = new ModeloIndiceDocumento(IdExpediente);
            ViewBag.CodigoInternoExpediente = helper.Expediente.CodigoInterno;
            return View(helper);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult _FormaIndiceExpediente(IndiceDocumento modelo, ControlDefiniciones.enums.Operacion operacion) {
            ModeloIndiceDocumento helper = new ModeloIndiceDocumento(modelo.IdExpediente);
            int IdExpediente = modelo.IdExpediente;
            switch (operacion)
            {
                case ControlDefiniciones.enums.Operacion.adicion:
                    if (ModelState.IsValid)
                    {
                        helper.addIndiceDocumento(modelo);
                        if (helper.resultado == FrontEndViewModel.Resultado.resultado_ok)
                        {
                            ModelState.Clear();
                            modelo = helper.creaNuevoIndiceDocumento(IdExpediente);
                        }
                        ViewBag.operacion = FrontEndViewModel.Operacion.adicion.ToString();
                    }
                    break;
                case ControlDefiniciones.enums.Operacion.eliminacion:
                    helper.deleteIndiceDocumento(modelo.IndiceDocumentoId);
                    if (helper.resultado == FrontEndViewModel.Resultado.resultado_ok)
                    {
                        ModelState.Clear();
                        modelo = helper.creaNuevoIndiceDocumento(IdExpediente);
                    }
                    ViewBag.operacion = FrontEndViewModel.Operacion.eliminacion.ToString();
                    break;
                case ControlDefiniciones.enums.Operacion.edicion:
                    helper.getIndiceDocumento(modelo.IndiceDocumentoId);
                    if (helper.resultado == FrontEndViewModel.Resultado.resultado_ok)
                    {
                        ModelState.Clear();
                        modelo = helper.IndiceDocumento;
                    }
                    ViewBag.operacion = FrontEndViewModel.Operacion.edicion.ToString();
                    break;
                case ControlDefiniciones.enums.Operacion.actualizacion:
                    if (ModelState.IsValid)
                    {
                        helper.updateIndiceDocumento(modelo);
                        if (helper.resultado == FrontEndViewModel.Resultado.resultado_ok)
                        {
                            ModelState.Clear();
                            modelo = helper.creaNuevoIndiceDocumento(IdExpediente);
                        }
                    }
                    ViewBag.operacion = FrontEndViewModel.Operacion.actualizacion.ToString();
                    break;
            }

            ViewBag.CodigoInternoExpediente = helper.Expediente.CodigoInterno;
            ViewBag.Resultado = helper.resultado.ToString();
            ViewBag.UltimoError = helper.UltimoError.ToString();
            return PartialView(modelo);
        }

        [HttpGet]
        public ActionResult _ListaIndiceDocumento(int IdExpediente)
        {
            ModeloIndiceDocumento helper = new ModeloIndiceDocumento(IdExpediente);
            return PartialView("_ListaIndiceDocumento", helper.ListaIndiceDocumento);
        }

        [HttpGet]
        public ActionResult ListaExpedientes() {
            var listaProyecto = db.Database.SqlQuery<Proyecto>("select * from Proyecto order by Nombre", new SqlParameter("", "")).ToList();
            ViewData["listaProyecto"] = new SelectList(listaProyecto, "IdProyecto", "Nombre");
            ViewData["PageSize"] = ConfigurationManager.AppSettings["page_size"];

            string[] valores = Request.Cookies[Models.CookieManager.LOTECOOKIENAME].Value.Split('|');
            var p = Models.CookieManager.readProyectoCookie(Request.Cookies[Models.CookieManager.PROYECTOCOOKIE].Value);

            ViewData["cookieIdProyecto"] = p.IdProyecto;
            ViewData["cookieIdTipoLote"] = valores[2];


            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ListaExpedientes(BusquedaExpedientes data, int page, int rows, string sidx, string sord)
        {
            string cookieBusqExp = data.IdProyecto + "|" + data.IdTipoLote + "|" + data.IdLote;
            Response.Cookies.Add(new HttpCookie("filtroExp", cookieBusqExp));
            JSonExpediente jExp;
            int.TryParse(ConfigurationManager.AppSettings["page_size"], out rows);
            ResultadoBusquedaExpedientes resultado = BusquedaExpedientes.Buscar(data, page, rows, sidx, sord);
            if (resultado != null)
            {
                JQGridResponse respuesta = new JQGridResponse();
                respuesta.page = page;

                foreach (var exp in resultado.Expedientes)
                {
                    jExp = new JSonExpediente(exp.IdExpediente, exp.CodigoInterno, exp.IdProyecto, exp.IdEtapaProceso);
                    respuesta.rows.Add(jExp);
                }
                respuesta.records = resultado.TotalResultados;

                if (respuesta.records == 0) { respuesta.total = 1; }
                respuesta.total = ((respuesta.records - 1) / rows) + 1;

                return Json(respuesta, JsonRequestBehavior.AllowGet);
            }

            return Json("");
        }
    }
}