using Angle.Models;
using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlViewModel.Lotes;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Angle.Areas.Operacion.Controllers
{
    public class seleccionController : Controller
    {
        ARGUZCTLEntities db = new ARGUZCTLEntities();

        public ActionResult Index(bool mostrarCajas, bool mostrarExpedientes, string IdEtapaProceso, string IdGrupoSeleccion)
        {
            string[] valores = Request.Cookies[CookieManager.LOTECOOKIENAME].Value.Split('|');

            string IdProyecto = valores[0];
            string IdSitiolaboral = valores[1];
            string IdTipoLote = valores[2];


            SeleccionElementos model = new SeleccionElementos();
            model.etapa = Angle.Models.ProcesoDigitalizacion.obtieneEtapas().Find(x => x.IdEtapaProceso == IdEtapaProceso);
            model.CajasDisponibles = EjecutorEtapas.CajasFactibles(IdEtapaProceso, IdProyecto, IdTipoLote);
            model.MostrarCajas = mostrarCajas;
            model.MostrarExpedientes = mostrarExpedientes;
            
            if (string.IsNullOrEmpty(IdGrupoSeleccion)) {
                FileLog.Log($"Grupo de seleccion vacio");

                model.IdGrupoSeleccion = System.Guid.NewGuid().ToString();

                FileLog.Log($"Grupo de seleccion vacio {model.IdGrupoSeleccion}");
            } else {
                FileLog.Log($"Grupo de seleccion valid {model.IdGrupoSeleccion}");
                model.IdGrupoSeleccion = ViewBag.IdGrupoSeleccion;
                model.CajasSelecccionadas = model.obtieneCajasSeleccionadas(IdEtapaProceso, IdGrupoSeleccion);
                model.ExpedientesSeleccionados = model.obtienExpedientesSeleccionadas(IdEtapaProceso, IdGrupoSeleccion); 
            }


            return View(model);

        }



        //Esta funcion se llama al seleccionar una caja en la UI par obtener los expedientes seleccionados
        public ActionResult obtieneExpedientesCaja(string IdEtapaProceso, string IdGrupoSeleccion, int IdCaja) {
            SeleccionElementos model = new SeleccionElementos();
            model.ExpedientesDisponibles = model.obtienExpedienteCaja(IdCaja);
            model.ExpedientesSeleccionados = model.obtienExpedientesSeleccionadas(IdEtapaProceso, IdGrupoSeleccion, IdCaja);

            var result = model;
            return Json(result, JsonRequestBehavior.AllowGet);

            //return new JsonResult { Data = model, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }


        //Esta función sirve para obtener el estado actual de la selección
        public ActionResult _seleccionActual(string IdEtapaProceso, string IdGrupoSeleccion) {
            SeleccionElementos model = new SeleccionElementos();
            model.IdGrupoSeleccion = IdGrupoSeleccion;
            model.CajasSelecccionadas = model.obtieneCajasSeleccionadas(IdEtapaProceso, IdGrupoSeleccion);
            model.ExpedientesSeleccionados = model.obtienExpedientesSeleccionadas(IdEtapaProceso, IdGrupoSeleccion);
            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult setCajas(int [] idsCajas, string IdEtapaProceso, string IdGrupoSeleccion)
        {
            FileLog.Log($"SEting {idsCajas.Length} {IdGrupoSeleccion}");

            SeleccionElementos model = new SeleccionElementos();
            try
            {
                if (idsCajas.Length > 0)
                {
                    ARGUZCTLEntities db = new ARGUZCTLEntities();
                    List<SeleccionExpediente> sExpList;
                    SeleccionCaja sCaja;
                    string IdEmpleado = "AGENTE";
                    int IdLote = 0;


                    List<SeleccionCaja> cajas = (from o in db.SeleccionCaja where o.IdGrupoSeleccion == IdGrupoSeleccion select o).ToList();
                    List<SeleccionCaja> cajasBorrar = cajas.Where(p => !idsCajas.Any(x => x == p.IdCaja)).ToList();
                    if (cajasBorrar != null)
                    {
                        foreach (SeleccionCaja sCaja2 in cajasBorrar)
                        {
                            sExpList = (from o in db.SeleccionExpediente where o.IdGrupoSeleccion == IdGrupoSeleccion && o.IdCaja == sCaja2.IdCaja select o).ToList();
                            if (sExpList != null)
                            {
                                db.SeleccionExpediente.RemoveRange(sExpList);
                                db.SaveChanges();
                            }
                        }
                        db.SeleccionCaja.RemoveRange(cajasBorrar);
                        db.SaveChanges();
                    }

                    if (idsCajas.Length > 0)
                    {
                        for (int i = 0; i < idsCajas.Length; i++)
                        {
                            if (cajas.Where(x => x.IdCaja == idsCajas[i]).FirstOrDefault() == null)
                            {

                                IdLote = db.Database.SqlQuery<int>("select IdLote from caja where IdCaja=" + idsCajas[i]).FirstOrDefault();
                                ControlUtil.log.FileLog.Log("IdLote: " + IdLote);
                                sCaja = new SeleccionCaja();
                                sCaja.IdEtapaProceso = IdEtapaProceso;
                                sCaja.IdCaja = idsCajas[i];
                                sCaja.IdLote = IdLote;
                                sCaja.IdEmpleado = IdEmpleado;
                                sCaja.IdGrupoSeleccion = IdGrupoSeleccion;

                                db.SeleccionCaja.Add(sCaja);
                            }
                        }
                    }
                    db.SaveChanges();

                    return Json(true);
                }
                else
                {
                    FileLog.Log($"Sin Cajas");
                    return Json(false);
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error: " + ex.ToString());
                return Json(false);
            }
         
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult setExpedientes(int[] idsExpedientes, int IdCaja, string IdEtapaProceso, string IdGrupoSeleccion)
        {

            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                SeleccionExpediente sExpediente;
                
                //Por ahora vamos a utilizar este id de empleado para todas las opraciones
                string IdEmpleado = "AGENTE";


                //1. Borrar todos los expedientes de  SeleccionExpediente para la IdCaja,  IdEtapaProceso y IdGrupoSeleccion
                List<SeleccionExpediente> sExpedientesBorrar = (from o in db.SeleccionExpediente where o.IdCaja == IdCaja && o.IdEtapaProceso == IdEtapaProceso && o.IdGrupoSeleccion == IdGrupoSeleccion select o).ToList();
                db.SeleccionExpediente.RemoveRange(sExpedientesBorrar);
                db.SaveChanges();
                //2. Inserta en SeleccionExpediente cada Expediente recibod para la caja 
                if (idsExpedientes.Length > 0)
                {
                    int IdLote = 0;
                    IdLote = (int)(from o in db.Caja where o.IdCaja == IdCaja select o.IdLote).FirstOrDefault();
                    foreach (int IdExpediente in idsExpedientes)
                    {
                        sExpediente = new SeleccionExpediente();
                        sExpediente.IdEtapaProceso = IdEtapaProceso;
                        sExpediente.IdExpediente = IdExpediente;
                        sExpediente.IdCaja = IdCaja;
                        sExpediente.IdLote = IdLote;
                        sExpediente.IdEmpleado = IdEmpleado;
                        sExpediente.IdGrupoSeleccion = IdGrupoSeleccion;

                        db.SeleccionExpediente.Add(sExpediente);
                    }

                    db.SaveChanges();
                }
          


                return Json(true);

            }
            catch (Exception ex)
            {
                return Json(false);
            }

        }


    }
}