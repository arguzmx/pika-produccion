using Angle.Helpers;
using Angle.Models;
using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlViewModel.Comunes;
using ControlViewModel.Lotes;
using ControlViewModel.Operacion;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.Operacion.Controllers
{
    public class ElementosEtapaController : Controller
    {
        private ARGUZCTLEntities db = new ARGUZCTLEntities();

        public ElementosEtapaController()
        {
        }

        public ActionResult AsignarCaja(int id, string idetapa, string origin = "")
        {
            Caja caja = (
                from o in this.db.Caja
                where o.IdCaja == id
                select o).First<Caja>();
            EtapaProceso etapaProceso = ProcesoDigitalizacion.obtieneEtapas().Find((EtapaProceso x) => x.IdEtapaProceso == idetapa);
            ((dynamic)base.ViewBag).etapa = etapaProceso;
            ((dynamic)base.ViewBag).origin = origin;
            return base.View(caja);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AsignarCaja(int IdCaja, string caja, string empleado, string supervisor, string IdEtapaProceso, string origin = "")
        {
            ActionResult action;
            bool flag = true;
            if (caja == "")
            {
                base.ModelState.AddModelError("", "Debe proporcionar un código de caja");
                flag = false;
            }
            if (empleado == "")
            {
                base.ModelState.AddModelError("", "Debe proporcionar un código de empleado");
                flag = false;
            }
            Caja caja1 = (
                from o in this.db.Caja
                where o.IdCaja == IdCaja
                select o).First<Caja>();
            EtapaProceso etapaProceso = ProcesoDigitalizacion.obtieneEtapas().Find((EtapaProceso x) => x.IdEtapaProceso == IdEtapaProceso);
            ((dynamic)base.ViewBag).etapa = etapaProceso;
            if (flag)
            {
                EstadoAsignacion estadoAsignacion = EjecutorEtapas.AsignarCaja(IdCaja, caja, empleado, IdEtapaProceso, true);
                EstadoAsignacion estadoAsignacion1 = estadoAsignacion;
                if (estadoAsignacion1 != EstadoAsignacion.asignada)
                {
                    if (estadoAsignacion1 != EstadoAsignacion.en_uso)
                    {
                        switch (estadoAsignacion1)
                        {
                            case EstadoAsignacion.sin_empleado:
                                {
                                    base.ModelState.AddModelError("", "Debe proporcionar un código de empleado");
                                    break;
                                }
                            case EstadoAsignacion.caja_invalida:
                                {
                                    base.ModelState.AddModelError("", "El código de caja no es válido");
                                    break;
                                }
                            case EstadoAsignacion.empleado_actividad_actual:
                                {
                                    base.ModelState.AddModelError("", "El empleado aún tiene una caja en proceso");
                                    break;
                                }
                            case EstadoAsignacion.empelado_inexistente:
                                {
                                    base.ModelState.AddModelError("", "El empleado no existe");
                                    break;
                                }
                        }
                    }
                    action = base.View(caja1);
                    return action;
                }
                return RedirectToAction("Consulta");
            }
            action = base.View(caja1);
            return action;
        }

        public ActionResult Consulta()
        {
            string[] strArrays = base.Request.Cookies[CookieManager.LOTECOOKIENAME].Value.Split(new char[] { '|' });
            base.ViewData["cookieIdProyecto"] = strArrays[0];
            base.ViewData["cookieIdTipoLote"] = strArrays[2];
            base.ViewData["PageSize"] = SystemCache.GetConfigValue("PAGE-SIZE");
            FileLog.Log(strArrays[0] ?? "");
            FileLog.Log(strArrays[1] ?? "");
            return base.View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult Consulta(BusquedaElementosEtapa data, int page, int rows, string sidx, string sord)
        {
            JsonResult jsonResult;
            string[] idProyecto = new string[] { data.IdProyecto, "|", data.IdTipoLote.ToString(), "|", data.IdEtapaProceso, "|", null };
            idProyecto[6] = data.Estado.ToString();
            string str = string.Concat(idProyecto);
            base.Response.Cookies.Add(new HttpCookie("filtroe", str));
            FileLog.Log(string.Format("consulta {0} {1} {2}", data.IdEtapaProceso, data.IdProyecto, data.IdLote));
            BusquedaElementosEtapa busquedaElementosEtapa = new BusquedaElementosEtapa();
            int.TryParse(SystemCache.GetConfigValue("PAGE-SIZE"), out rows);
            ResultadoBusquedaElementoEtapa resultadoBusquedaElementoEtapa = BusquedaElementosEtapa.Buscar(data, page, rows, sidx, sord);
            if (resultadoBusquedaElementoEtapa == null)
            {
                jsonResult = base.Json("");
            }
            else
            {
                JQGridResponse jQGridResponse = new JQGridResponse()
                {
                    page = page
                };
                foreach (Caja elementosEtapa in resultadoBusquedaElementoEtapa.ElementosEtapa)
                {
                    jQGridResponse.rows.Add(elementosEtapa);
                }
                jQGridResponse.records = resultadoBusquedaElementoEtapa.TotalResultados;
                if (jQGridResponse.records == 0)
                {
                    jQGridResponse.total = 1;
                }
                jQGridResponse.total = (jQGridResponse.records - 1) / rows + 1;
                jsonResult = base.Json(jQGridResponse);
            }
            return jsonResult;
        }

        public ActionResult FinalizarCaja(int id, string idetapa, string origin = "")
        {
            Caja caja = (
                from o in this.db.Caja
                where o.IdCaja == id
                select o).First<Caja>();
            EtapaProceso etapaProceso = ProcesoDigitalizacion.obtieneEtapas().Find((EtapaProceso x) => x.IdEtapaProceso == idetapa);
            ((dynamic)base.ViewBag).etapa = etapaProceso;
            return base.View(caja);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult FinalizarCaja(int IdCaja, string caja, string empleado, string supervisor, string IdEtapaProceso, string origin = "")
        {
            EstadoFinalizacion estadoFinalizacion;
            ActionResult action;
            bool flag = true;
            if (caja == "")
            {
                base.ModelState.AddModelError("", "Debe proporcionar un código de caja");
                flag = false;
            }
            if (empleado == "")
            {
                flag = false;
                base.ModelState.AddModelError("", "Debe proporcionar un ID de empleado");
            }
            Caja caja1 = (
                from o in this.db.Caja
                where o.IdCaja == IdCaja
                select o).First<Caja>();
            EtapaProceso etapaProceso = ProcesoDigitalizacion.obtieneEtapas().Find((EtapaProceso x) => x.IdEtapaProceso == IdEtapaProceso);
            ((dynamic)base.ViewBag).etapa = etapaProceso;
            if (flag)
            {
                EstadoFinalizacion estadoFinalizacion1 = EjecutorEtapas.FinalizarCaja((long)IdCaja, caja, empleado, supervisor, IdEtapaProceso, false);
                estadoFinalizacion = estadoFinalizacion1;
                if (estadoFinalizacion != EstadoFinalizacion.finalizado)
                {
                    goto Label1;
                }
                return RedirectToAction("Consulta");
            }
            action = base.View(caja1);
            return action;
        Label1:
            switch (estadoFinalizacion)
            {
                case EstadoFinalizacion.caja_invalida:
                    {
                        base.ModelState.AddModelError("", "Debe proporcionar un código de empleado");
                        action = base.View(caja1);
                        return action;
                    }
                case (EstadoFinalizacion)12:
                    {
                        action = base.View(caja1);
                        return action;
                    }
                case EstadoFinalizacion.empelado_inexistente:
                    {
                        base.ModelState.AddModelError("", "El empleado no existe");
                        action = base.View(caja1);
                        return action;
                    }
                case EstadoFinalizacion.caja_novalida_empleado:
                    {
                        base.ModelState.AddModelError("", "La caja no pertenece al empleado");
                        action = base.View(caja1);
                        return action;
                    }
                default:
                    {
                        action = base.View(caja1);
                        return action;
                    }
            }
        }

        public ActionResult Index(string id)
        {
            EtapaProceso etapaProceso = ProcesoDigitalizacion.obtieneEtapas().Find((EtapaProceso x) => x.IdEtapaProceso == id);
            string[] strArrays = base.Request.Cookies[CookieManager.LOTECOOKIENAME].Value.Split(new char[] { '|' });
            string str = strArrays[0];
            string str1 = strArrays[1];
            string str2 = strArrays[2];
            List<Caja> cajas = new List<Caja>();
            List<Caja> cajas1 = new List<Caja>();
            List<Caja> cajas2 = new List<Caja>();
            List<EstadoActualObjeto> estadoActualObjetos = new List<EstadoActualObjeto>();
            TipoEtapa estado = (TipoEtapa)etapaProceso.Estado;
            if (estado <= TipoEtapa.intermedio)
            {
                cajas = EjecutorEtapas.CajasEnProceso(id, str, str2);
                cajas1 = EjecutorEtapas.CajasFactibles(id, str, str2);
                cajas2 = EjecutorEtapas.CajasConError(id, str, str2);
                estadoActualObjetos = EjecutorEtapas.EmpleadosCajasEnProceso(id);
            }
            else if (estado == TipoEtapa.fin)
            {
                cajas1 = EjecutorEtapas.CajasFinalizadas(id, str, str2);
            }
            ((dynamic)base.ViewBag).EmpleadosProceso = estadoActualObjetos;
            ((dynamic)base.ViewBag).listaErrores = EjecutorEtapas.listaErroresCajas(cajas2);
            ((dynamic)base.ViewBag).TipoEjecucion = etapaProceso.TipoEjecucion;
            ((dynamic)base.ViewBag).etapa = etapaProceso;
            ((dynamic)base.ViewBag).cajas_prod = cajas;
            ((dynamic)base.ViewBag).cajas_error = cajas2;
            return base.View(cajas1);
        }

        [HttpGet]
        public JsonResult obtieneEtapas(string IdTipoLote)
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string idEmpleado = cookieDatum.IdEmpleado;
            Empleado empleado = this.db.Empleado.Find(new object[] { idEmpleado });
            List<EtapaProceso> etapaProcesos = new List<EtapaProceso>();
            etapaProcesos = (!empleado.AdministradorSistema ? MenuManager.getPermisosEtapa(idEmpleado, this.db) : ProcesoDigitalizacion.obtieneEtapas());
            etapaProcesos = etapaProcesos.FindAll((EtapaProceso x) => x.IdTipoLote == IdTipoLote).ToList<EtapaProceso>();
            List<JSONObject> jSONObjects = new List<JSONObject>();
            foreach (EtapaProceso etapaProceso in etapaProcesos)
            {
                jSONObjects.Add(new JSONObject(etapaProceso.IdEtapaProceso, etapaProceso.Etapa, 0));
            }
            return base.Json(jSONObjects, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult obtieneLotes(string IdProyecto)
        {
            List<TipoLote> tipoLotes = new List<TipoLote>();
            List<string> list = (
                from o in this.db.LoteProyecto
                where o.IdProyecto == IdProyecto
                select o.IdTipoLote).ToList<string>();
            if (list != null)
            {
                tipoLotes = (
                    from o in this.db.TipoLote
                    where list.Any<string>((string l) => o.IdTipoLote.Contains(l))
                    select o).ToList<TipoLote>();
            }
            List<JSONObject> jSONObjects = new List<JSONObject>();
            foreach (TipoLote tipoLote in tipoLotes)
            {
                jSONObjects.Add(new JSONObject(tipoLote.IdTipoLote, tipoLote.Nombre, 0));
            }
            return base.Json(jSONObjects, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult obtieneLotesDelTipo(string IdTipoLote)
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string idEmpleado = cookieDatum.IdEmpleado;
            this.db.Empleado.Find(new object[] { idEmpleado });
            List<Lote> lotes = ProcesoDigitalizacion.obtieneLotes(IdTipoLote);
            List<JSONObject> jSONObjects = new List<JSONObject>();
            foreach (Lote lote in lotes)
            {
                int idLote = lote.IdLote;
                jSONObjects.Add(new JSONObject(idLote.ToString(), lote.Nombre, 0));
            }
            return base.Json(jSONObjects, JsonRequestBehavior.AllowGet);
        }

        public ActionResult PartialAsignarCaja(int id, string idetapa, string IdProyecto, string origin = "")
        {
            Caja caja = (
                from o in this.db.Caja
                where o.IdCaja == id
                select o).First<Caja>();
            EtapaProceso etapaProceso = ProcesoDigitalizacion.obtieneEtapas().Find((EtapaProceso x) => x.IdEtapaProceso == idetapa);
            base.ViewData["empleadosProyecto"] = ProcesoDigitalizacion.obtieneEmpleados(IdProyecto);
            ((dynamic)base.ViewBag).etapa = etapaProceso;
            ((dynamic)base.ViewBag).origin = origin;
            return base.PartialView(caja);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PartialAsignarCaja(int IdCaja, string caja, string empleado, string supervisor, string IdEtapaProceso, string origin = "")
        {
            ActionResult actionResult;
            bool flag = true;
            if (caja == "")
            {
                base.ModelState.AddModelError("", "Debe proporcionar un código de caja");
                flag = false;
            }
            if (empleado == "")
            {
                base.ModelState.AddModelError("", "Debe proporcionar un código de empleado");
                flag = false;
            }
            Caja caja1 = (
                from o in this.db.Caja
                where o.IdCaja == IdCaja
                select o).First<Caja>();
            EtapaProceso etapaProceso = ProcesoDigitalizacion.obtieneEtapas().Find((EtapaProceso x) => x.IdEtapaProceso == IdEtapaProceso);
            ((dynamic)base.ViewBag).etapa = etapaProceso;
            if (flag)
            {
                EstadoAsignacion estadoAsignacion = EjecutorEtapas.AsignarCaja(IdCaja, caja, empleado, IdEtapaProceso, true);
                EstadoAsignacion estadoAsignacion1 = estadoAsignacion;
                if (estadoAsignacion1 != EstadoAsignacion.asignada)
                {
                    if (estadoAsignacion1 != EstadoAsignacion.en_uso)
                    {
                        switch (estadoAsignacion1)
                        {
                            case EstadoAsignacion.sin_empleado:
                                {
                                    base.ModelState.AddModelError("", "Debe proporcionar un código de empleado");
                                    break;
                                }
                            case EstadoAsignacion.caja_invalida:
                                {
                                    base.ModelState.AddModelError("", "El código de caja no es válido");
                                    break;
                                }
                            case EstadoAsignacion.empleado_actividad_actual:
                                {
                                    base.ModelState.AddModelError("", "El empleado aún tiene una caja en proceso");
                                    break;
                                }
                            case EstadoAsignacion.empelado_inexistente:
                                {
                                    base.ModelState.AddModelError("", "El empleado no existe");
                                    break;
                                }
                        }
                    }
                    base.ViewData["empleadosProyecto"] = ProcesoDigitalizacion.obtieneEmpleados("");
                    actionResult = base.PartialView(caja1);
                    return actionResult;
                }
                actionResult = base.Content("Asignada");
                return actionResult;
            }
            base.ViewData["empleadosProyecto"] = ProcesoDigitalizacion.obtieneEmpleados("");
            actionResult = base.PartialView(caja1);
            return actionResult;
        }

        public ActionResult PartialFinalizarCaja(int id, string idetapa, string origin = "")
        {
            Caja caja = (from o in db.Caja where o.IdCaja == id select o).First();
            EtapaProceso etapa = Angle.Models.ProcesoDigitalizacion.obtieneEtapas().Find(x => x.IdEtapaProceso == idetapa);
            List<EstadoActualObjeto> ops = db.EstadoActualObjeto.Where(x => x.IdObjetoAsociado == id && x.IdEtapaProceso == idetapa).OrderByDescending(x => x.FechaAsignacionEstado).ToList();

            caja.Empleado = null;

            foreach (EstadoActualObjeto eo in ops)
            {
                switch ((EstadoProcesamiento)eo.EstadoProceso)
                {
                    case EstadoProcesamiento.en_proceso:
                    case EstadoProcesamiento.proceso_paralelo:
                    case EstadoProcesamiento.abierto:
                        caja.Empleado = db.Empleado.Find(eo.IdEmpleado);
                        break;
                    case EstadoProcesamiento.error:
                        break;
                }
            }

            ViewBag.etapa = etapa;
            return PartialView(caja);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PartialFinalizarCaja(int IdCaja, string caja, string empleado, string supervisor, string IdEtapaProceso, string origin = "")
        {
            ActionResult actionResult;
            try
            {
                bool flag = true;
                if (caja == "")
                {
                    base.ModelState.AddModelError("", "Debe proporcionar un código de caja");
                    flag = false;
                }
                if (empleado == "")
                {
                    flag = false;
                    base.ModelState.AddModelError("", "Debe proporcionar un ID de empleado");
                }
                Caja caja1 = (
                    from o in this.db.Caja
                    where o.IdCaja == IdCaja
                    select o).First<Caja>();
                EtapaProceso etapaProceso = ProcesoDigitalizacion.obtieneEtapas().Find((EtapaProceso x) => x.IdEtapaProceso == IdEtapaProceso);
                ((dynamic)base.ViewBag).etapa = etapaProceso;
                if (flag)
                {
                    EstadoFinalizacion estadoFinalizacion = EjecutorEtapas.FinalizarCaja((long)IdCaja, caja, empleado, supervisor, IdEtapaProceso, false);
                    EstadoFinalizacion estadoFinalizacion1 = estadoFinalizacion;
                    if (estadoFinalizacion1 == EstadoFinalizacion.finalizado)
                    {
                        actionResult = base.Content("Finalizada");
                        return actionResult;
                    }
                    else
                    {
                        switch (EjecutorEtapas.FinalizarCaja(IdCaja, caja, empleado, supervisor, IdEtapaProceso))
                        {
                            case EstadoFinalizacion.finalizado:
                                return Content("Finalizada");
                                break;

                            case EstadoFinalizacion.caja_novalida_empleado:
                                ModelState.AddModelError("", "La caja no pertenece al empleado");
                                break;

                            case EstadoFinalizacion.empelado_inexistente:
                                ModelState.AddModelError("", "El empleado no existe");
                                break;

                            case EstadoFinalizacion.caja_invalida:
                                ModelState.AddModelError("", "Debe proporcionar un código de empleado");
                                break;

                        }
                    }
                }
                actionResult = base.PartialView(caja1);
            }
            catch (Exception exception)
            {
                FileLog.Log(exception.ToString());
                throw;
            }
            return actionResult;
        }
    }
}