using Angle.Models;
using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlViewModel.ClasesBase;
using ControlViewModel.Operacion;
using ControlViewModel.Operacion.ordenservicio;
using ControlViewModel.PlantillaMetadatos;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.Mvc;


namespace Angle.Areas.Operacion.Controllers
{
    public class ordenservicioController : Controller
    {
        public ordenservicioController()
        {
        }

        [HttpGet]
        public ActionResult _FormaCaja(int IdLote, int IdCaja = 0)
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string idEmpleado = cookieDatum.IdEmpleado;
            string[] strArrays = base.Request.Cookies[CookieManager.LOTECOOKIENAME].Value.Split(new char[] { '|' });
            Proyecto proyecto = CookieManager.readProyectoCookie(base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value);
            string idProyecto = proyecto.IdProyecto;
            string str = strArrays[2];
            ModeloOrdenServicio modeloOrdenServicio = new ModeloOrdenServicio(idProyecto, str, idEmpleado, false, EstadoLote.listo);
            Caja caja = null;
            string nota = "";
            if (IdCaja <= 0)
            {
                caja = modeloOrdenServicio.CreaNuevaCaja(IdLote);
            }
            else
            {
                ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
                caja = modeloOrdenServicio.ObtieneCaja(IdCaja);
                NotaCaja notaCaja = modeloOrdenServicio.ObtieneNotaCaja(IdCaja);
                if (notaCaja != null)
                {
                    nota = notaCaja.Nota;
                }
                aRGUZCTLEntity.Dispose();
            }
            base.ViewData["viewNotaCaja"] = nota;
            return base.PartialView(caja);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult _FormaCaja(Caja modelo, ControlDefiniciones.enums.Operacion operacion)
        {
            ControlDefiniciones.enums.Operacion operacion1;
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string idEmpleado = cookieDatum.IdEmpleado;
            string[] strArrays = base.Request.Cookies[CookieManager.LOTECOOKIENAME].Value.Split(new char[] { '|' });
            Proyecto proyecto = CookieManager.readProyectoCookie(base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value);
            string idProyecto = proyecto.IdProyecto;
            string str = strArrays[2];
            ModeloOrdenServicio modeloOrdenServicio = new ModeloOrdenServicio(idProyecto, str, idEmpleado, false, EstadoLote.listo);
            int num = 0;
            string str1 = base.Request["NotaDeCaja"].ToString();
            base.ViewData["viewNotaCaja"] = str1;
            ControlDefiniciones.enums.Operacion operacion2 = operacion;
            if (operacion2 <= ControlDefiniciones.enums.Operacion.eliminacion)
            {
                if (operacion2 != ControlDefiniciones.enums.Operacion.adicion)
                {
                    if (operacion2 == ControlDefiniciones.enums.Operacion.eliminacion)
                    {
                        modeloOrdenServicio.DeleteCaja((long)modelo.IdCaja);
                        if (modeloOrdenServicio.resultado == FrontEndViewModel.Resultado.resultado_ok)
                        {
                            base.ModelState.Clear();
                            modelo = modeloOrdenServicio.CreaNuevaCaja();
                        }
                        operacion1 = ControlDefiniciones.enums.Operacion.eliminacion;
                        ((dynamic)base.ViewBag).operacion = operacion1.ToString();
                    }
                }
                else if (base.ModelState.IsValid)
                {
                    num = modeloOrdenServicio.AddCaja(modelo, str1, true);
                    if (modeloOrdenServicio.resultado == FrontEndViewModel.Resultado.resultado_ok)
                    {
                        base.ModelState.Clear();
                        modelo = modeloOrdenServicio.CreaNuevaCaja();
                    }
                    operacion1 = ControlDefiniciones.enums.Operacion.adicion;
                    ((dynamic)base.ViewBag).operacion = operacion1.ToString();
                }
            }
            else if (operacion2 == ControlDefiniciones.enums.Operacion.edicion)
            {
                modeloOrdenServicio.ObtieneCaja(modelo.IdCaja);
                if (modeloOrdenServicio.resultado == FrontEndViewModel.Resultado.resultado_ok)
                {
                    base.ModelState.Clear();
                    modelo = modeloOrdenServicio.Caja;
                }
                operacion1 = ControlDefiniciones.enums.Operacion.edicion;
                ((dynamic)base.ViewBag).operacion = operacion1.ToString();
            }
            else if (operacion2 == ControlDefiniciones.enums.Operacion.actualizacion)
            {
                if (base.ModelState.IsValid)
                {
                    modeloOrdenServicio.UpdateCaja(modelo, str1);
                    if (modeloOrdenServicio.resultado == FrontEndViewModel.Resultado.resultado_ok)
                    {
                        base.ModelState.Clear();
                        modelo = modeloOrdenServicio.CreaNuevaCaja();
                    }
                }
                operacion1 = ControlDefiniciones.enums.Operacion.actualizacion;
                ((dynamic)base.ViewBag).operacion = operacion1.ToString();
            }
            dynamic viewBag = base.ViewBag;
            FrontEndViewModel.Resultado resultado = modeloOrdenServicio.resultado;
            viewBag.Resultado = resultado.ToString();
            ((dynamic)base.ViewBag).UltimoError = modeloOrdenServicio.UltimoError.ToString();
            return base.PartialView(modelo);
        }

        [HttpGet]
        public ActionResult _FormaExpediente(int IdLote, int IdCaja = 0, int IdExpediente = 0)
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            ModeloOrdenServicio modeloOrdenServicio = new ModeloOrdenServicio(cookieDatum.IdEmpleado, false);
            Expediente expediente = null;
            string nota = "";
            if (IdExpediente <= 0)
            {
                expediente = modeloOrdenServicio.CreaNuevoExpediente(IdLote, IdCaja);
            }
            else
            {
                ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
                expediente = modeloOrdenServicio.ObtieneExpediente(IdExpediente);
                NotaExpediente notaExpediente = modeloOrdenServicio.ObtieneNotaExpediente(IdExpediente);
                if (notaExpediente != null)
                {
                    nota = notaExpediente.Nota;
                }
                aRGUZCTLEntity.Dispose();
            }
            base.ViewData["viewNotaExp"] = nota;
            return base.PartialView(expediente);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult _FormaExpediente(Expediente modelo, ControlDefiniciones.enums.Operacion operacion)
        {
            ControlDefiniciones.enums.Operacion operacion1;
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            ModeloOrdenServicio modeloOrdenServicio = new ModeloOrdenServicio(cookieDatum.IdEmpleado, false);
            int num = 0;
            string str = base.Request["NotaDeExpediente"].ToString();
            base.ViewData["viewNotaExp"] = str;
            ControlDefiniciones.enums.Operacion operacion2 = operacion;
            if (operacion2 <= ControlDefiniciones.enums.Operacion.eliminacion)
            {
                if (operacion2 != ControlDefiniciones.enums.Operacion.adicion)
                {
                    if (operacion2 == ControlDefiniciones.enums.Operacion.eliminacion)
                    {
                        modeloOrdenServicio.DeleteExpediente(modelo.IdExpediente);
                        if (modeloOrdenServicio.resultado == FrontEndViewModel.Resultado.resultado_ok)
                        {
                            base.ModelState.Clear();
                            modelo = modeloOrdenServicio.CreaNuevoExpediente();
                        }
                        operacion1 = ControlDefiniciones.enums.Operacion.eliminacion;
                        ((dynamic)base.ViewBag).operacion = operacion1.ToString();
                    }
                }
                else if (base.ModelState.IsValid)
                {
                    num = modeloOrdenServicio.AddExpediente(modelo, str);
                    Expediente expediente = new Expediente();
                    if (modeloOrdenServicio.resultado == FrontEndViewModel.Resultado.resultado_ok)
                    {
                        base.ModelState.Clear();
                        modelo = modeloOrdenServicio.CreaNuevoExpediente();
                    }
                    operacion1 = ControlDefiniciones.enums.Operacion.adicion;
                    ((dynamic)base.ViewBag).operacion = operacion1.ToString();
                }
            }
            else if (operacion2 == ControlDefiniciones.enums.Operacion.edicion)
            {
                modeloOrdenServicio.ObtieneExpediente(modelo.IdExpediente);
                if (modeloOrdenServicio.resultado == FrontEndViewModel.Resultado.resultado_ok)
                {
                    base.ModelState.Clear();
                    modelo = modeloOrdenServicio.Expediente;
                }
                operacion1 = ControlDefiniciones.enums.Operacion.edicion;
                ((dynamic)base.ViewBag).operacion = operacion1.ToString();
            }
            else if (operacion2 == ControlDefiniciones.enums.Operacion.actualizacion)
            {
                if (base.ModelState.IsValid)
                {
                    modeloOrdenServicio.UpdateExpediente(modelo, str);
                    if (modeloOrdenServicio.resultado == FrontEndViewModel.Resultado.resultado_ok)
                    {
                        base.ModelState.Clear();
                        modelo = modeloOrdenServicio.CreaNuevoExpediente();
                    }
                }
                operacion1 = ControlDefiniciones.enums.Operacion.actualizacion;
                ((dynamic)base.ViewBag).operacion = operacion1.ToString();
            }
            dynamic viewBag = base.ViewBag;
            FrontEndViewModel.Resultado resultado = modeloOrdenServicio.resultado;
            viewBag.Resultado = resultado.ToString();
            ((dynamic)base.ViewBag).UltimoError = modeloOrdenServicio.UltimoError.ToString();
            return base.PartialView(modelo);
        }

        [HttpGet]
        public ActionResult _FormaExpedientesVarios(int IdLote, int IdCaja)
        {
            ActionResult actionResult;
            Proyecto proyecto = CookieManager.readProyectoCookie(base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value);
            ModeloMetadatos modeloMetadato = new ModeloMetadatos(proyecto.IdProyecto);
            PlantillaMetadatos plantillaMetadato = modeloMetadato.ListaPlantillaMetadatos.FirstOrDefault<PlantillaMetadatos>();
            int count = modeloMetadato.ListaPlantillaMetadatos.Count;
            FileLog.Log(string.Concat("pr: ", count.ToString()));
            base.ViewData["selectIdPlantilla"] = new SelectList(modeloMetadato.ListaPlantillaMetadatos, "IdPlantillaMetadatos", "Nombre");
            base.ViewData["vdIdLote"] = IdLote;
            base.ViewData["vdIdCaja"] = IdCaja;
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            PlantillaMetadatos plantillaMetadato1 = null;
            if (plantillaMetadato != null)
            {
                plantillaMetadato1 = aRGUZCTLEntity.PlantillaMetadatos.Find(new object[] { plantillaMetadato.IdPlantillaMetadatos });
            }
            if (plantillaMetadato1 == null)
            {
                plantillaMetadato1 = null;
                actionResult = base.PartialView(plantillaMetadato1);
            }
            else
            {
                actionResult = base.PartialView(plantillaMetadato1);
            }
            return actionResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult _FormaExpedientesVarios(int IdLote, int IdCaja, string listado, int IdPlantillaMetadatos = 0)
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            Proyecto proyecto = CookieManager.readProyectoCookie(base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value);
            string idEmpleado = cookieDatum.IdEmpleado;
            ModeloOrdenServicio modeloOrdenServicio = new ModeloOrdenServicio(idEmpleado, false);
            if (base.ModelState.IsValid)
            {
                modeloOrdenServicio.AddVariosExpedientes(IdLote, IdCaja, IdPlantillaMetadatos, idEmpleado, listado);
                if (modeloOrdenServicio.resultado == FrontEndViewModel.Resultado.resultado_ok)
                {
                    base.ModelState.Clear();
                }
            }
            ModeloMetadatos modeloMetadato = new ModeloMetadatos(proyecto.IdProyecto);
            FileLog.Log(string.Concat("Pr: ", proyecto.Nombre));
            PlantillaMetadatos plantillaMetadato = modeloMetadato.ListaPlantillaMetadatos.FirstOrDefault<PlantillaMetadatos>();
            base.ViewData["selectIdPlantilla"] = new SelectList(modeloMetadato.ListaPlantillaMetadatos, "IdPlantillaMetadatos", "Nombre");
            base.ViewData["vdIdLote"] = IdLote;
            base.ViewData["vdIdCaja"] = IdCaja;
            PlantillaMetadatos plantillaMetadato1 = (new ARGUZCTLEntities()).PlantillaMetadatos.Find(new object[] { plantillaMetadato.IdPlantillaMetadatos });
            base.ModelState.AddModelError("", modeloOrdenServicio.UltimoError);
            ControlDefiniciones.enums.Operacion operacion = ControlDefiniciones.enums.Operacion.adicionvarios;
            ((dynamic)base.ViewBag).operacion = operacion.ToString();
            dynamic viewBag = base.ViewBag;
            FrontEndViewModel.Resultado resultado = modeloOrdenServicio.resultado;
            viewBag.Resultado = resultado.ToString();
            ((dynamic)base.ViewBag).UltimoError = modeloOrdenServicio.UltimoError.ToString();
            return base.PartialView(plantillaMetadato1);
        }

        [HttpGet]
        public ActionResult _FormaMultiplesCajas(int IdLote)
        {
            base.ViewData["vdIdLote"] = IdLote;
            return base.PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult _FormaMultiplesCajas(int IdLote, string listado)
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string idEmpleado = cookieDatum.IdEmpleado;
            ModeloOrdenServicio modeloOrdenServicio = new ModeloOrdenServicio(idEmpleado, false);
            if (base.ModelState.IsValid)
            {
                modeloOrdenServicio.AddMultiplesCajas(IdLote, idEmpleado, listado);
                if (modeloOrdenServicio.resultado == FrontEndViewModel.Resultado.resultado_ok)
                {
                    base.ModelState.Clear();
                }
            }
            base.ViewData["vdIdLote"] = IdLote;
            base.ModelState.AddModelError("", modeloOrdenServicio.UltimoError);
            ControlDefiniciones.enums.Operacion operacion = ControlDefiniciones.enums.Operacion.adicionvarios;
            ((dynamic)base.ViewBag).operacion = operacion.ToString();
            dynamic viewBag = base.ViewBag;
            FrontEndViewModel.Resultado resultado = modeloOrdenServicio.resultado;
            viewBag.Resultado = resultado.ToString();
            ((dynamic)base.ViewBag).UltimoError = modeloOrdenServicio.UltimoError.ToString();
            return base.PartialView();
        }

        [HttpGet]
        public ActionResult _ListaCajasPrecarga(int IdLote)
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string idEmpleado = cookieDatum.IdEmpleado;
            string[] strArrays = base.Request.Cookies[CookieManager.LOTECOOKIENAME].Value.Split(new char[] { '|' });
            Proyecto proyecto = CookieManager.readProyectoCookie(base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value);
            string idProyecto = proyecto.IdProyecto;
            string str = strArrays[2];
            ModeloOrdenServicio modeloOrdenServicio = new ModeloOrdenServicio(idProyecto, str, idEmpleado, false, EstadoLote.listo);
            modeloOrdenServicio.ObtieneListaCajas(IdLote);
            return base.PartialView(modeloOrdenServicio.ListaCajas);
        }

        [HttpGet]
        public ActionResult _ListaExpedientes(int IdCaja)
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            ModeloOrdenServicio modeloOrdenServicio = new ModeloOrdenServicio(cookieDatum.IdEmpleado, false);
            return base.PartialView(modeloOrdenServicio.obtieneListaExpedientes(IdCaja));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CambiarEstadoLote(int IdLote, EstadoLote estado)
        {
            ModeloOrdenServicio modeloOrdenServicio = new ModeloOrdenServicio();
            EstadoLote estadoLote = estado;
            if (estadoLote == EstadoLote.listo)
            {
                modeloOrdenServicio.FinalizarLote(IdLote);
            }
            else if (estadoLote == EstadoLote.captura_orden_servicio)
            {
                modeloOrdenServicio.CapturarLote(IdLote);
            }
            else if (estadoLote == EstadoLote.llenado_orden_servicio)
            {
                modeloOrdenServicio.LlenarLote(IdLote);
            }
            FrontEndViewModel.Resultado resultado = modeloOrdenServicio.resultado;
            string str = string.Concat(resultado.ToString(), "|", modeloOrdenServicio.UltimoError);
            return base.Content(str);
        }

        [HttpGet]
        public ActionResult DescargarExpedientes(string fileName, int IdCaja)
        {
            ActionResult actionResult;
            if (string.IsNullOrEmpty(fileName))
            {
                actionResult = base.Content("NotDocument");
            }
            else
            {
                Caja caja = (new ARGUZCTLEntities()).Caja.Find(new object[] { IdCaja });
                string str = Path.Combine(Path.GetTempPath(), fileName);
                if (!System.IO.File.Exists(str))
                {
                    actionResult = base.Content("NotDocument");
                }
                else
                {
                    actionResult = this.File(str, "text/csv", string.Concat("Caja-", caja.CodigoInterno, ".csv"));
                }
            }
            return actionResult;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GeneraCsvExpedientes(int IdCaja)
        {
            ActionResult actionResult;
            string str = (new ModeloOrdenServicio()).generaDocumentoExpedientes(IdCaja);
            actionResult = (string.IsNullOrEmpty(str) ? base.Content("Error") : base.Content(str));
            return actionResult;
        }

        public ActionResult Index()
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string idEmpleado = cookieDatum.IdEmpleado;
            string[] strArrays = base.Request.Cookies[CookieManager.LOTECOOKIENAME].Value.Split(new char[] { '|' });
            Proyecto proyecto = CookieManager.readProyectoCookie(base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value);
            string idProyecto = proyecto.IdProyecto;
            string str = strArrays[2];
            ModeloOrdenServicio modeloOrdenServicio = new ModeloOrdenServicio(idProyecto, str, idEmpleado, true, EstadoLote.llenado_orden_servicio);
            base.ViewData["selectLote"] = new SelectList(modeloOrdenServicio.ListaLotes, "IdLote", "Nombre");
            base.ViewData["selectCajas"] = new SelectList(modeloOrdenServicio.ListaCajas, "IdCaja", "CodigoInterno");
            return base.View(modeloOrdenServicio);
        }

        [HttpGet]
        public JsonResult ObtieneCajas(int IdLote)
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string idEmpleado = cookieDatum.IdEmpleado;
            List<Caja> cajas = (new ModeloOrdenServicio(idEmpleado, false)).ObtieneListaCajas(IdLote);
            List<JSONObject> jSONObjects = new List<JSONObject>();
            foreach (Caja caja in cajas)
            {
                int idCaja = caja.IdCaja;
                jSONObjects.Add(new JSONObject(idCaja.ToString(), caja.CodigoInterno, 0));
            }
            return base.Json(jSONObjects, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult ObtieneLotes(EstadoLote estado)
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string idEmpleado = cookieDatum.IdEmpleado;
            string[] strArrays = base.Request.Cookies[CookieManager.LOTECOOKIENAME].Value.Split(new char[] { '|' });
            Proyecto proyecto = CookieManager.readProyectoCookie(base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value);
            string idProyecto = proyecto.IdProyecto;
            string str = strArrays[2];
            ModeloOrdenServicio modeloOrdenServicio = new ModeloOrdenServicio(idProyecto, str, idEmpleado, true, estado);
            List<Lote> listaLotes = modeloOrdenServicio.ListaLotes;
            List<JSONObject> jSONObjects = new List<JSONObject>();
            foreach (Lote listaLote in listaLotes)
            {
                int idLote = listaLote.IdLote;
                jSONObjects.Add(new JSONObject(idLote.ToString(), listaLote.Nombre, 0));
            }
            return base.Json(jSONObjects, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult ObtieneSitios(string IdProyecto)
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string idEmpleado = cookieDatum.IdEmpleado;
            List<SitioLaboral> sitioLaborals = (new ModeloOrdenServicio(idEmpleado, false)).obtieneSitios(IdProyecto);
            List<JSONObject> jSONObjects = new List<JSONObject>();
            foreach (SitioLaboral sitioLaboral in sitioLaborals)
            {
                jSONObjects.Add(new JSONObject(sitioLaboral.IdSitioLaboral, sitioLaboral.Nombre, 0));
            }
            return base.Json(jSONObjects, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult ObtieneTiposLote(string IdProyecto)
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string idEmpleado = cookieDatum.IdEmpleado;
            List<TipoLote> tipoLotes = (new ModeloOrdenServicio(idEmpleado, false)).obtieneTiposLote(idEmpleado, IdProyecto);
            List<JSONObject> jSONObjects = new List<JSONObject>();
            foreach (TipoLote tipoLote in tipoLotes)
            {
                jSONObjects.Add(new JSONObject(tipoLote.IdTipoLote, tipoLote.Nombre, 0));
            }
            return base.Json(jSONObjects, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Precarga()
        {
            CookieData cookieDatum = CookieManager.readUserCookie(base.Request.Cookies[CookieManager.USRCOOKIENAME].Value, true);
            string idEmpleado = cookieDatum.IdEmpleado;
            string[] strArrays = base.Request.Cookies[CookieManager.LOTECOOKIENAME].Value.Split(new char[] { '|' });
            Proyecto proyecto = CookieManager.readProyectoCookie(base.Request.Cookies[CookieManager.PROYECTOCOOKIE].Value);
            string idProyecto = proyecto.IdProyecto;
            string str = strArrays[2];
            ModeloOrdenServicio modeloOrdenServicio = new ModeloOrdenServicio(idProyecto, str, idEmpleado, true, EstadoLote.captura_orden_servicio);
            base.ViewData["selectLote"] = new SelectList(modeloOrdenServicio.ListaLotes, "IdLote", "Nombre");
            base.ViewData["selectCajas"] = new SelectList(modeloOrdenServicio.ListaCajas, "IdCaja", "CodigoInterno");
            return base.View(modeloOrdenServicio);
        }
    }
}