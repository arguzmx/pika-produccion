using Angle.Helpers;
using Angle.Models;
using ControlViewModel.bpm;
using ControlViewModel.bpm.model;
using ControlViewModel.Login;
using DBModelSQL.DataModel;
using DBModelSQL.DataModel.WF.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.proyectos.Controllers
{
    public class bpmController : Controller
    {
        public bpmController()
        {
        }

        [Autorizador(Id = "ADMIN-LOTES", P = 'R', IsAjax = true)]
        [HttpGet]
        public ActionResult Diagram(string Id)
        {
            ((dynamic)base.ViewBag).Id = Id;
            return base.View("_Diagram");
        }

        [Autorizador(Id = "ADMIN-LOTES", P = 'R', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetEtapaProcesoById(string Id)
        {
            ActionResult actionResult;
            if (Id.StartsWith("T"))
            {
                Id = Id.TrimStart(new char[] { 'T' });
            }
            EtapaProceso etapaProcesoById = (new BpmVM()).GetEtapaProcesoById(Id);
            if (etapaProcesoById != null)
            {
                actionResult = base.Json(etapaProcesoById);
            }
            else
            {
                actionResult = base.HttpNotFound();
            }
            return actionResult;
        }

        [Autorizador(Id = "ADMIN-LOTES", P = 'R', IsAjax = true)]
        [HttpGet]
        public ActionResult GetEtapasActivas(string Id)
        {
            BpmVM bpmVM = new BpmVM();
            return base.Json(bpmVM.GetEtapasActivas(Id), JsonRequestBehavior.AllowGet);
        }

        private PermisosAcceso GetPermisos()
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string value = base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value;
            PermisosAcceso permisosAcceso = null;
            permisosAcceso = (!cookieDatum.SysAdmin ? (
                from x in UserCache.GetUser(cookieDatum.IdEmpleado).Permisos
                where (x.IdModuloSistema != "ADMIN-LOTES" ? false : x.IdProyecto == value)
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

        [Autorizador(Id = "ADMIN-LOTES", P = 'R', IsAjax = true)]
        [HttpGet]
        public ActionResult GetXMLdiagram(string Id)
        {
            return base.Content((new BpmVM()).GetDiagramForId(Id));
        }

        [Autorizador(Id = "ADMIN-LOTES", P = 'W')]
        public ActionResult Index(string Id)
        {
            BpmVM bpmVM = new BpmVM();
            TipoLote tipoLote = bpmVM.GetTipoLote(Id);
            ((dynamic)base.ViewBag).Plugins = bpmVM.GetPlugins();
            ((dynamic)base.ViewBag).P = this.GetPermisos();
            return base.View(tipoLote);
        }

        [Autorizador(Id = "ADMIN-LOTES", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveDiagram(string Id, string Diagram, DetalleEtapa[] Detail)
        {
            BpmVM bpmVM = new BpmVM();
            byte[] numArray = Convert.FromBase64String(Diagram);
            string str = Encoding.Default.GetString(numArray);
            ActionResult actionResult = base.Json(bpmVM.UpdateDiagrama(Id, str, Detail));
            return actionResult;
        }

        [Autorizador(Id = "ADMIN-LOTES", P = 'W', IsAjax = true)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateEtapaProceso(string Id, string Descripcion, string PluginId, short TipoObjeto)
        {
            if (Id.StartsWith("T"))
            {
                Id = Id.TrimStart(new char[] { 'T' });
            }
            (new BpmVM()).UpdateEtapaProceso(Id, Descripcion, PluginId, TipoObjeto);
            return base.Json(true);
        }
    }
}