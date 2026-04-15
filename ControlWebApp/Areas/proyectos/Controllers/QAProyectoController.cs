using ControlViewModel.Lotes;
using ControlViewModel.qa;
using DBModelSQL.DataModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.proyectos.Controllers
{
    public class QAProyectoController : Controller
    {
        private ARGUZCTLEntities db = new ARGUZCTLEntities();

        public QAProyectoController()
        {
        }

        public ActionResult Index(string IdProyecto)
        {
            VMConfiguracionQA vMConfiguracionQA = new VMConfiguracionQA(IdProyecto, true);
            Proyecto proyecto = (
                from o in this.db.Proyecto
                where o.IdProyecto == IdProyecto
                select o).First<Proyecto>();
            ((dynamic)base.ViewBag).SelectedTab = 9;
            ((dynamic)base.ViewBag).SelectedProject = proyecto;
            return base.View(vMConfiguracionQA);
        }

        [HttpGet]
        public PartialViewResult ListaEtapasLote(string IdProyecto, string IdTipoLote)
        {
            VMConfiguracionQA vMConfiguracionQA = new VMConfiguracionQA(IdProyecto, false);
            ((dynamic)base.ViewBag).Habilitados = vMConfiguracionQA.ObtieneQAEstapasProceso(IdTipoLote, IdProyecto);
            return base.PartialView(vMConfiguracionQA.ObtieneEstapasProceso(IdTipoLote));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateQAEtapas(string IdProyecto, string IdTipoLote)
        {
            ActionResult actionResult;
            try
            {
                VMConfiguracionQA vMConfiguracionQA = new VMConfiguracionQA(IdProyecto, false);
                List<string> strs = new List<string>();
                foreach (string form in base.Request.Form)
                {
                    if (form.StartsWith("HVAL"))
                    {
                        strs.Add(form.Replace("HVAL", ""));
                    }
                }
                EjecutorEtapas.ResetDatosQAEtapas();
                actionResult = base.Json(vMConfiguracionQA.ActualizaEtapasQA(IdProyecto, IdTipoLote, strs));
            }
            catch (Exception exception)
            {
                actionResult = base.Json(exception.Message);
            }
            return actionResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateQAInfo(string IdProyecto, int Porcentaje, string Habilitar = "")
        {
            ActionResult actionResult;
            try
            {
                VMConfiguracionQA vMConfiguracionQA = new VMConfiguracionQA(IdProyecto, false);
                ProyectoQAInfo proyectoQAInfo = new ProyectoQAInfo();
                if (Habilitar != "")
                {
                    proyectoQAInfo.HabilitarQA = 1;
                }
                else
                {
                    proyectoQAInfo.HabilitarQA = 0;
                }
                proyectoQAInfo.IdProyecto = IdProyecto;
                proyectoQAInfo.PorcentajeMuestreo = Porcentaje;
                EjecutorEtapas.ResetDatosQAEtapas();
                actionResult = base.Json(vMConfiguracionQA.ActualizarQaInfo(proyectoQAInfo));
            }
            catch (Exception exception)
            {
                actionResult = base.Json(exception.Message);
            }
            return actionResult;
        }
    }
}