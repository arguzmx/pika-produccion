using Angle.webservices;
using ControlViewModel.Proyectos.AgentesRemotos;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.proyectos.Controllers
{
    public class RemoteAgentController : Controller
    {
        public RemoteAgentController()
        {
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddAgent(string name, bool active)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                VMAgentesRemotos vMAgentesRemoto = new VMAgentesRemotos();
                httpStatusCodeResult = base.Json(vMAgentesRemoto.CreaAgente(name, active));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddPluginAgent(int AgenteRemotoId, string IdProyecto, string IdEtapaProceso, string IdTipoLote, string IdEmpleado)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                VMAgentesRemotos vMAgentesRemoto = new VMAgentesRemotos();
                httpStatusCodeResult = base.Json(vMAgentesRemoto.CreaPluginAgente(AgenteRemotoId, IdProyecto, IdEtapaProceso, IdTipoLote, IdEmpleado));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AgentePorId(int id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                httpStatusCodeResult = base.Json((new VMAgentesRemotos()).AgentePorId(id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EliminarAgente(int id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                VMAgentesRemotos vMAgentesRemoto = new VMAgentesRemotos();
                httpStatusCodeResult = base.Json(vMAgentesRemoto.EliminarAgente(id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EliminarPluginAgente(int id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                VMAgentesRemotos vMAgentesRemoto = new VMAgentesRemotos();
                httpStatusCodeResult = base.Json(vMAgentesRemoto.EliminarPluginAgente(id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetEtapas(string id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                httpStatusCodeResult = base.Json((
                    from x in (new VMAgentesRemotos()).GetEtapas(id)
                    select new Dupla()
                    {
                        Key = x.IdEtapaProceso,
                        Value = x.Etapa
                    }).ToList<Dupla>());
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetPluginConfig(int id)
        {
            VMAgentesRemotos vMAgentesRemoto = new VMAgentesRemotos();
            ((dynamic)base.ViewBag).id = id;
            return this.PartialView("_PluginSettings", vMAgentesRemoto.ObtieneConfiguracionPlugin(id));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetRemoteAgents()
        {
            return this.PartialView("_TablaAgentes", (new VMAgentesRemotos()).GetAgentesRemotos());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GetRPluginsAgente(int id)
        {
            VMAgentesRemotos vMAgentesRemoto = new VMAgentesRemotos();
            return this.PartialView("_TablaPlugins", vMAgentesRemoto.GetPluginAgente(id));
        }

        public ActionResult Index()
        {
            VMAgentesRemotos vMAgentesRemoto = new VMAgentesRemotos();
            ((dynamic)base.ViewBag).Proyectos = vMAgentesRemoto.GetProyectos();
            List<TipoLote> tiposLote = vMAgentesRemoto.GetTiposLote();
            if (tiposLote.Count <= 0)
            {
                ((dynamic)base.ViewBag).TiposLote = new List<TipoLote>();
                ((dynamic)base.ViewBag).EtapasProceso = new List<EtapaProceso>();
            }
            else
            {
                ((dynamic)base.ViewBag).TiposLote = tiposLote;
                ((dynamic)base.ViewBag).EtapasProceso = vMAgentesRemoto.GetEtapas(tiposLote[0].IdTipoLote);
            }
            return base.View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PluginAgentePorId(int id)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                httpStatusCodeResult = base.Json((new VMAgentesRemotos()).PluginAgenteRemotoById(id));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpGet]
        public ActionResult searchempleado(string search)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                List<Dupla> list = (
                    from x in (new VMAgentesRemotos()).GetEmpleados(search)
                    select new Dupla()
                    {
                        Key = x.IdEmpleado,
                        Value = string.Concat(x.Nombre, " ", x.Apellidos)
                    }).ToList<Dupla>();
                httpStatusCodeResult = base.Json(list, JsonRequestBehavior.AllowGet);
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SetPluginsAgente(int id)
        {
            StringDictionary stringDictionaries = new StringDictionary();
            string[] allKeys = base.Request.Form.AllKeys;
            for (int i = 0; i < (int)allKeys.Length; i++)
            {
                string str = allKeys[i];
                if (str.StartsWith("prop-"))
                {
                    stringDictionaries.Add(str.Replace("prop-", ""), base.Request.Form[str]);
                }
            }
            VMAgentesRemotos vMAgentesRemoto = new VMAgentesRemotos();
            ActionResult actionResult = base.Json(vMAgentesRemoto.AsignaConfiguracionPlugin(id, stringDictionaries));
            return actionResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateAgent(int id, string name, bool active)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                VMAgentesRemotos vMAgentesRemoto = new VMAgentesRemotos();
                httpStatusCodeResult = base.Json(vMAgentesRemoto.ActualizaAgente(id, name, active));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdatePluginAgent(int id, int AgenteRemotoId, string IdProyecto, string IdEtapaProceso, string IdTipoLote, string IdEmpleado)
        {
            ActionResult httpStatusCodeResult;
            try
            {
                VMAgentesRemotos vMAgentesRemoto = new VMAgentesRemotos();
                httpStatusCodeResult = base.Json(vMAgentesRemoto.ActualizaPluginAgente(id, AgenteRemotoId, IdProyecto, IdEtapaProceso, IdTipoLote, IdEmpleado));
            }
            catch (Exception exception)
            {
                httpStatusCodeResult = new HttpStatusCodeResult(500, exception.Message);
            }
            return httpStatusCodeResult;
        }
    }
}