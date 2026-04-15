using Angle.Helpers;
using Angle.Models;
using ControlDefiniciones.enums;
using ControlViewModel.Login;
using ControlViewModel.qa;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.Operacion.Controllers
{
    public class MuestreoQAController : Controller
    {
        private string IdProyecto;

        private string IdEmpleado;

        public MuestreoQAController()
        {
        }

        [Autorizador(Id = "OPERACION-QALOTE", P = 'R', IsAjax = true)]
        [HttpGet]
        public PartialViewResult _ListaSeleccionQA(int IdLote)
        {
            this.LeeSesion();
            QAViewModel qAViewModel = new QAViewModel(this.IdProyecto);
            List<SeleccionQA> seleccionQAs = qAViewModel.ObtieneSelecciones(10000, 0, this.IdProyecto, IdLote);
            ((dynamic)base.ViewBag).P = this.GetPermisos();
            return base.PartialView(seleccionQAs);
        }

        [Autorizador(Id = "OPERACION-QALOTE", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult CreaMuestra(SeleccionQA model, bool Auto, bool Exclude)
        {
            this.LeeSesion();
            model.FechaCreacion = DateTime.Now;
            model.FechaCierre = DateTime.Now;
            model.Estado = EstadoProcesamiento.abierto;
            model.TipoElemento = TipoObjetoEtapa.expediente;
            model.IdEmpleado = this.IdEmpleado;
            model.IdProyecto = this.IdProyecto;
            QAViewModel qAViewModel = new QAViewModel(this.IdProyecto);
            model = qAViewModel.CreaSeleccion(model, Auto, Exclude);
            return base.Json(model);
        }

        [Autorizador(Id = "OPERACION-QALOTE", P = 'D', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult EliminaMuestra(int Id)
        {
            this.LeeSesion();
            (new QAViewModel(this.IdProyecto)).EliminaSeleccion(Id);
            return base.Json(true);
        }

        private PermisosAcceso GetPermisos()
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
            PermisosAcceso permisosAcceso = null;
            permisosAcceso = (!cookieDatum.SysAdmin ? (
                from x in UserCache.GetUser(cookieDatum.IdEmpleado).Permisos
                where (x.IdModuloSistema != "OPERACION-QALOTE" ? false : x.IdProyecto == value)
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

        [Autorizador(Id = "OPERACION-QALOTE", P = 'R')]
        public ActionResult Index()
        {
            this.LeeSesion();
            QAViewModel qAViewModel = new QAViewModel(this.IdProyecto);
            ((dynamic)base.ViewBag).Lotes = qAViewModel.ObtieneLotes();
            ((dynamic)base.ViewBag).Seleccion = new List<SeleccionQA>();
            ((dynamic)base.ViewBag).P = this.GetPermisos();
            return base.View(qAViewModel);
        }

        private void LeeSesion()
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            Proyecto proyecto = CookieManager.readProyectoCookie(base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value);
            this.IdProyecto = proyecto.IdProyecto;
            this.IdEmpleado = cookieDatum.IdEmpleado;
        }

        [Autorizador(Id = "OPERACION-QALOTE", P = 'R', IsAjax = true)]
        [HttpGet]
        public JsonResult ObtieneEtapasLote(int LoteId)
        {
            this.LeeSesion();
            QAViewModel qAViewModel = new QAViewModel(this.IdProyecto);
            return base.Json(qAViewModel.ObtieneEtapasLote(LoteId), JsonRequestBehavior.AllowGet);
        }

        [Autorizador(Id = "OPERACION-QALOTE", P = 'R', IsAjax = true)]
        [HttpGet]
        public JsonResult ObtieneResumenLoteEtapa(int LoteId, string EtapaId)
        {
            this.LeeSesion();
            QAViewModel qAViewModel = new QAViewModel(this.IdProyecto);
            JsonResult jsonResult = base.Json(qAViewModel.ObtieneConteo(LoteId, EtapaId), JsonRequestBehavior.AllowGet);
            return jsonResult;
        }
    }
}