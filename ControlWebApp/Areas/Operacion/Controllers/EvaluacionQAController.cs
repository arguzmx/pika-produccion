using Angle.Helpers;
using Angle.Models;
using ControlUtil.log;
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
    public class EvaluacionQAController : Controller
    {
        private string IdProyecto;

        private string IdEmpleado;

        public EvaluacionQAController()
        {
        }

        [Autorizador(Id = "OPERACION-QALOTE", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult ActualizaEvaluacion(POSTSeleccionQA[] items, int IdEvaluacion, bool Finalizar, bool Rechazar)
        {
            int length = (int)items.Length;
            FileLog.Log(length.ToString());
            this.LeeSesion();
            QAViewModel qAViewModel = new QAViewModel(this.IdProyecto);
            JsonResult jsonResult = base.Json(qAViewModel.ActualizaSeleccion(items, IdEvaluacion, Finalizar, Rechazar, this.IdEmpleado));
            return jsonResult;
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
        public ActionResult Index(int Id)
        {
            ActionResult action;
            this.LeeSesion();
            QAViewModel qAViewModel = new QAViewModel(this.IdProyecto);
            SeleccionQA seleccionQA = qAViewModel.ObtieneSeleccion(Id);
            ((dynamic)base.ViewBag).Items = qAViewModel.ObtieneEvaluacion(Id, seleccionQA.TipoElemento);
            ((dynamic)base.ViewBag).Defectos = qAViewModel.ObtieneDefetcosEtapa(seleccionQA.IdEtapaProceso, seleccionQA.TipoElemento);
            if (seleccionQA != null)
            {
                ((dynamic)base.ViewBag).P = this.GetPermisos();
                action = base.View(seleccionQA);
            }
            else
            {
                action = base.RedirectToAction("MuestreoQA");
            }
            return action;
        }

        private void LeeSesion()
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            Proyecto proyecto = CookieManager.readProyectoCookie(base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value);
            this.IdProyecto = proyecto.IdProyecto;
            this.IdEmpleado = cookieDatum.IdEmpleado;
        }
    }
}