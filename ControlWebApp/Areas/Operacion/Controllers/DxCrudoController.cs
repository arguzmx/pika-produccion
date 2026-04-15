using Angle.Models;
using ControlViewModel.Comunes;
using ControlViewModel.Operacion.DxCrudo;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.Operacion.Controllers
{
    public class DxCrudoController : Controller
    {


        private ServicioDXCrudo Servicio;
        private string IdEmpleado = "";
        private string IdProyecto = "";
        public DxCrudoController()
        {

          

        }


        private void Inicializa() {
            var cookie = CookieManager.readUserCookie(Request.Cookies[CookieManager.USRCOOKIENAME].Value, false);
            var p = CookieManager.readProyectoCookie(Request.Cookies[CookieManager.PROYECTOCOOKIE].Value);
            this.IdEmpleado = cookie.IdEmpleado;
            this.IdProyecto = p.IdProyecto;
            Servicio = new ServicioDXCrudo(this.IdProyecto);
        }

        // GET: Operacion/DxCrudo
        public ActionResult Index()
        {

            Inicializa();

            ViewBag.metas = Servicio.GetMetas();
            ViewBag.lotes = Servicio.GetLotes();
            ViewBag.idproyecto = this.IdProyecto;
            ViewBag.idmeta = "0";
            ViewBag.idlote = "0";
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult Consulta(string IdProyecto, long IdMeta, long IdLote, int Estado, int page, int rows) {
            Inicializa();
            ResultadoBusquedaElementosCrudo r = Servicio.ObtieneElementosDx(IdProyecto, IdMeta, IdLote, page, rows);

            JQGridResponse respuesta = new JQGridResponse();
            respuesta.page = page;

            foreach (var caja in r.Elementos)
            {
                respuesta.rows.Add(caja);
            }

            respuesta.records = r.TotalResultados;
            if (respuesta.records == 0) { respuesta.total = 1; }
            respuesta.total = ((respuesta.records - 1) / rows) + 1;

            return Json(respuesta, JsonRequestBehavior.AllowGet);

        }


    }
}