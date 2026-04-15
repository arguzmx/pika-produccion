using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DBModelSQL.DataModel;
using ControlDefiniciones.enums;
using ControlViewModel.PlantillaMetadatos;
using ControlViewModel.ClasesBase;
using System.Threading.Tasks;
using Angle.Models;
using System.IO;

namespace Angle.Areas.proyectos.Controllers
{
    public class MetadatossController : Controller
    {
        private ARGUZCTLEntities db = new ARGUZCTLEntities();
        // GET: proyectos/Metadatoss
        public ActionResult Index(string IdProyecto = "")
        {
            ModeloMetadatos modelo = new ModeloMetadatos(IdProyecto);
            if (!string.IsNullOrEmpty(IdProyecto))
            {
                Proyecto p = (from o in db.Proyecto where o.IdProyecto == IdProyecto select o).First();
                ViewBag.SelectedTab = 8;
                ViewBag.SelectedProject = p;
            }
            return View(modelo);
        }

        #region Plantilla Metadatos
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult _FormaPlantillaMetadatos(PlantillaMetadatos modelo, ControlDefiniciones.enums.Operacion operacion, string IdProyecto = "")
        {
            ModeloMetadatos helper = new ModeloMetadatos();

            switch (operacion)
            {
                //case ControlDefiniciones.enums.Operacion.ninguna:
                //    break;
                case ControlDefiniciones.enums.Operacion.adicion:
                    if (ModelState.IsValid)
                    {
                        int id = helper.addPlantilla(modelo);
                        if (helper.resultado == FrontEndViewModel.Resultado.resultado_ok)
                        {
                            if (!string.IsNullOrEmpty(IdProyecto))
                            {
                                helper.vinculaProyectoPlantilla(id, IdProyecto);
                            }

                            ModelState.Clear();
                            modelo = helper.creaNuevaPlantillaMetadatos();
                        }
                    }
                    ViewBag.operacion = FrontEndViewModel.Operacion.adicion.ToString();
                    break;
                case ControlDefiniciones.enums.Operacion.eliminacion:
                    helper.deletePlantilla(modelo.IdPlantillaMetadatos);
                    if (helper.resultado == FrontEndViewModel.Resultado.resultado_ok)
                    {
                        ModelState.Clear();
                        modelo = helper.creaNuevaPlantillaMetadatos();
                    }
                    ViewBag.operacion = FrontEndViewModel.Operacion.eliminacion.ToString();
                    break;
                case ControlDefiniciones.enums.Operacion.edicion:
                    helper.getPlantillaMetadatos(modelo.IdPlantillaMetadatos);
                    if (helper.resultado == FrontEndViewModel.Resultado.resultado_ok)
                    {
                        ModelState.Clear();
                        modelo = helper.PlantillaMetadatos;
                    }
                    ViewBag.operacion = FrontEndViewModel.Operacion.edicion.ToString();
                    break;
                case ControlDefiniciones.enums.Operacion.actualizacion:
                    if (ModelState.IsValid)
                    {
                        helper.updatePlantilla(modelo);
                        if (helper.resultado == FrontEndViewModel.Resultado.resultado_ok)
                        {
                            ModelState.Clear();
                            modelo = helper.creaNuevaPlantillaMetadatos();
                        }
                    }
                    ViewBag.operacion = FrontEndViewModel.Operacion.actualizacion.ToString();
                    break;
                    //case ControlDefiniciones.enums.Operacion.anteponer:
                    //    break;
                    //case ControlDefiniciones.enums.Operacion.posponer:
                    //    break;
                    //case ControlDefiniciones.enums.Operacion.moveralinicio:
                    //    break;
                    //case ControlDefiniciones.enums.Operacion.moveralfinal:
                    //    break;
                    //default:
                    //    break;
            }

            ViewBag.Resultado = helper.resultado.ToString();
            ViewBag.UltimoError = helper.UltimoError.ToString();
            if (!string.IsNullOrEmpty(IdProyecto))
            {
                Proyecto p = db.Proyecto.Find(IdProyecto);
                ViewBag.SelectedProject = p;
            }

            return PartialView(modelo);
        }

        [HttpGet]
        public ActionResult _ListaPlantillaMetadatos(string IdProyecto = "")
        {
            ModeloMetadatos helper = new ModeloMetadatos(IdProyecto);
            return PartialView("_ListaPlantillaMetadatos", helper.ListaPlantillaMetadatos);
        }
        #endregion

        #region Campo Plantilla Metadatos

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult _FormaCampoMetadato(CampoPlantillaMetadatos modelo, ControlDefiniciones.enums.Operacion operacion)
        {
            ModeloMetadatos helper = new ModeloMetadatos();
            int IdCampo = 0;
            int IdPlantilla = modelo.IdPlantillaMetadatos;
            long idmodelo = 0;
            if (!string.IsNullOrEmpty(Request.Form["IdPlantillaMetadatos"]))
            {
                idmodelo = long.Parse(Request.Form["IdPlantillaMetadatos"]);
            }

            switch (operacion)
            {
                case ControlDefiniciones.enums.Operacion.adicion:
                    if (ModelState.IsValid)
                    {
                        if (modelo.TipoDato == (short)ControlDefiniciones.PantillaMetadatos.TipoDatoCampo.edad)
                        {
                            //string auxDate = Request["FechaComparacion"].ToString();
                            //if (auxDate != "01/01/01 12:00 PM")
                            //{
                            //    if (!string.IsNullOrEmpty(auxDate))
                            //    {
                            //        DateTime dateComp = DateTime.ParseExact(auxDate, "M/d/yyyy h:mm tt", CultureInfo.InvariantCulture);
                            //        modelo.FechaComparacion = dateComp;
                            //    }
                            //}
                        }
                        if (modelo.TipoDato == (short) ControlDefiniciones.PantillaMetadatos.TipoDatoCampo.lista)
                        {
                            ListaValoresCampoPlantillaMetadatos item;
                            string valores = Request.Form["ListaValores"];
                            string[] listaValores = valores.Split(',');
                            for (int i = 0; i < listaValores.Length; i++)
                            {
                                item = new ListaValoresCampoPlantillaMetadatos();
                                item.Valor = listaValores[i];
                                modelo.ListaValoresCampoPlantillaMetadatos.Add(item);
                            }
                        }
                        helper.addCampoMetadato(modelo);
                        if (helper.resultado == FrontEndViewModel.Resultado.resultado_ok)
                        {
                            ModelState.Clear();
                            modelo = helper.creaNuevoCampoMetadato();
                        }
                    }
                    ViewBag.operacion = FrontEndViewModel.Operacion.adicion.ToString();
                    break;

                case ControlDefiniciones.enums.Operacion.actualizacion:

                    if (ModelState.IsValid)
                    {
                        if (modelo.TipoDato == (short)ControlDefiniciones.PantillaMetadatos.TipoDatoCampo.lista)
                        {
                            var listaToRemove = db.ListaValoresCampoPlantillaMetadatos.Where(x => x.IdCampoPlantillaMetadatos == modelo.IdCampoPlantillaMetadatos);
                            db.ListaValoresCampoPlantillaMetadatos.RemoveRange(listaToRemove);

                            ListaValoresCampoPlantillaMetadatos item;
                            string valores = Request.Form["ListaValores"];
                            string[] listaValores = valores.Split(',');
                            for (int i = 0; i < listaValores.Length; i++)
                            {
                                item = new ListaValoresCampoPlantillaMetadatos();
                                item.Valor = listaValores[i];
                                item.IdCampoPlantillaMetadatos = modelo.IdCampoPlantillaMetadatos;
                                db.ListaValoresCampoPlantillaMetadatos.Add(item);
                            }
                            db.SaveChanges();
                            
                        }
                        helper.updateMetadatoClasificacion(modelo);
                        if (helper.resultado == FrontEndViewModel.Resultado.resultado_ok)
                        {
                            ModelState.Clear();
                            modelo = helper.creaNuevoCampoMetadato();
                        }
                    }

                    //CacheMetadatos.EliminaEntradaCache(idmodelo); ¿?
                    ViewBag.operacion = FrontEndViewModel.Operacion.actualizacion.ToString();
                    break;


                case ControlDefiniciones.enums.Operacion.eliminacion:
                    helper.delMetadatoClasificacion(modelo.IdCampoPlantillaMetadatos);
                    if (helper.resultado == FrontEndViewModel.Resultado.resultado_ok)
                    {
                        ModelState.Clear();
                        modelo = helper.creaNuevoCampoMetadato();

                    }
                    //CacheMetadatos.EliminaEntradaCache(idmodelo); ¿?
                    ViewBag.operacion = FrontEndViewModel.Operacion.eliminacion.ToString();
                    break;


                case ControlDefiniciones.enums.Operacion.edicion:
                    helper.getMetadatoClasificacion(modelo.IdCampoPlantillaMetadatos);

                    if (helper.resultado == FrontEndViewModel.Resultado.resultado_ok)
                    {
                        ModelState.Clear();
                        modelo = helper.CampoMetadato;
                    }
                    ViewBag.operacion = FrontEndViewModel.Operacion.edicion.ToString();
                    break;

                case ControlDefiniciones.enums.Operacion.anteponer:
                    helper.anteponerIndice(modelo.IdCampoPlantillaMetadatos);
                    IdCampo = modelo.IdCampoPlantillaMetadatos;

                    if (helper.resultado == FrontEndViewModel.Resultado.resultado_ok)
                    {
                        ModelState.Clear();
                        modelo = helper.creaNuevoCampoMetadato();
                        modelo.IdCampoPlantillaMetadatos = IdCampo;

                    }
                    ViewBag.operacion = ControlDefiniciones.enums.Operacion.anteponer.ToString();
                    break;

                case ControlDefiniciones.enums.Operacion.posponer:
                    helper.posponerIndice(modelo.IdCampoPlantillaMetadatos);
                    IdCampo = modelo.IdCampoPlantillaMetadatos;

                    if (helper.resultado == FrontEndViewModel.Resultado.resultado_ok)
                    {
                        ModelState.Clear();
                        modelo = helper.creaNuevoCampoMetadato();
                        modelo.IdCampoPlantillaMetadatos = IdCampo;

                    }
                    ViewBag.operacion = ControlDefiniciones.enums.Operacion.posponer.ToString();
                    break;

            }

            modelo.IdPlantillaMetadatos = IdPlantilla;
            ViewBag.Resultado = helper.resultado.ToString();
            ViewBag.UltimoError = helper.UltimoError.ToString();
            return PartialView("_FormaCampoMetadato", modelo);
        }

        [HttpGet]
        public ActionResult _ListaCamposPlantilla(int IdPlantilla)
        {
            ModeloMetadatos helper = new ModeloMetadatos();
            helper.generaListadoCampoPlantilla(IdPlantilla);
            return PartialView("_ListaCamposPlantilla", helper.ListadoCampoMetadatos);
        }

        #endregion

        #region Captura de Datos

        public async  Task<ActionResult> DataUpload(int id = 0, string IdProyecto = "", string IdTipoLote = "", int IdLote = 0) {
            PlantillaMetadatos plantilla;
            if (id > 0) plantilla = await db.PlantillaMetadatos.FindAsync(id);
            else plantilla = new PlantillaMetadatos();
            var cookie = Models.CookieManager.readUserCookie(Request.Cookies[Models.CookieManager.USRCOOKIENAME].Value, false);
            string IdEmpleado = cookie.IdEmpleado;
            var proyectos = MenuManager.getListaProyectos(IdEmpleado);
            var TiposLote = MenuManager.getListaTipoLote(IdEmpleado, IdProyecto != "" ? IdProyecto : proyectos.FirstOrDefault().IdProyecto);
            ViewData["listaProyectos"] = new SelectList(proyectos, "IdProyecto", "Nombre");
            ViewData["listaTiposLote"] = new SelectList(TiposLote, "IdTipoLote", "Nombre");

            ViewData["vbIdProyecto"] = IdProyecto != "" ? IdProyecto : "";
            ViewData["vbIdPlantilla"] = id > 0  ? id : 0;
            ViewData["vbIdTipoLote"] = IdTipoLote != "" ? IdTipoLote : "";
            ViewData["vbIdLote"] = IdLote > 0 ? IdLote : 0;

           
            //ViewData["cookieIdProyecto2"] = valores[0];
            //ViewData["cookieIdTipoLote2"] = valores[2];

            return View(plantilla);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DataUpload([Bind(Include = "IdPlantillaMetadatos,listado")] int IdPlantillaMetadatos, string listado, int IdLote = 0) {
            PlantillaMetadatos plantilla;
            string IdProyecto = "";
            string IdTipoLote = "";
            if (IdPlantillaMetadatos > 0)
            {
                plantilla = await db.PlantillaMetadatos.FindAsync(IdPlantillaMetadatos);
                string[] valores = Request.Cookies[CookieManager.LOTECOOKIENAME].Value.Split('|');
                IdProyecto = valores[0];
                IdTipoLote = valores[1];

                ModeloMetadatos helper = new ModeloMetadatos();
                string errores = helper.addListaMetadatos(IdPlantillaMetadatos, listado, IdProyecto, IdTipoLote, IdLote);
                if (helper.resultado == FrontEndViewModel.Resultado.resultado_ok)
                {
                    errores = "exito";
                }
                else
                {
                    if (!string.IsNullOrEmpty(errores))
                    {
                        ModelState.AddModelError("", errores);
                    }
                }
                ViewData["vbIdProyecto"] = IdProyecto;
                ViewData["vbIdPlantilla"] = IdPlantillaMetadatos;
                ViewData["vbIdTipoLote"] = IdTipoLote;
                ViewData["vbIdLote"] = IdLote > 0 ? IdLote : 0;

                ViewBag.LineasConError = errores.ToString();
                ViewBag.Resultado = helper.resultado.ToString();
                ViewBag.UltimoError = helper.UltimoError.ToString();
            }
            else
            {
                plantilla = new PlantillaMetadatos();
                ModelState.AddModelError("","Seleccione una plantilla");
            }
            return View(plantilla);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult GeneraCsvPlantilla(int IdPlantilla) {
            ModeloMetadatos m = new ModeloMetadatos();
            string nombreDoc = m.generaDocumentoPlantilla(IdPlantilla);

            if (!string.IsNullOrEmpty(nombreDoc))
            {
                return Content(nombreDoc);
            }
            else
            {
                return Content("Error");
            }
        }

        [HttpGet]
        public ActionResult DescargarFormatoPlantilla(string nombreDoc, string nombrePlantilla) {
            if (!string.IsNullOrEmpty(nombreDoc))
            {
                String pathFile = Path.Combine(Path.GetTempPath(), nombreDoc);
                if (System.IO.File.Exists(pathFile)) return File(pathFile, "text/csv", nombrePlantilla + "Formato.csv");
                return Content("NotDocument");
            }
            return Content("NotDocument");

        }

        #endregion

        #region Get Plantillas


        [HttpGet]
        public JsonResult obtienePlantillas(string IdProyecto)
        {
            string sql = "select * from PlantillaMetadatos where IdPlantillaMetadatos in (select IdPlantillaMetadatos from ProyectoPlantillaMetadatos where IdProyecto ='" + IdProyecto + "')";

            List<PlantillaMetadatos> plantillasProyecto = db.Database.SqlQuery<PlantillaMetadatos>(sql).ToList();
     
            List<JSONObject> plantillasJson = new List<JSONObject>();
            foreach (PlantillaMetadatos p in plantillasProyecto)
            {
                plantillasJson.Add(new JSONObject(p.IdPlantillaMetadatos.ToString(), p.Nombre, 0));
            }

            return Json(plantillasJson, JsonRequestBehavior.AllowGet);
        }

        #endregion

    }
}