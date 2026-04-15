using DBModelSQL.DataModel;
using System;
using System.Collections;
using System.Web;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using ControlDefiniciones.enums;
using System.Data.Entity.Validation;
using ControlUtil.log;
using System.Data.SqlClient;

namespace ControlViewModel.Proyectos.workflow
{
    public class ModeloEtapaProceso
    {
        private ARGUZCTLEntities db = new ARGUZCTLEntities();

        public ModeloEtapaProceso() { }

        #region CRUD
        public async Task<string> EliminarEtapa(string id) {
            string resp = "success";
            try
            {
                EtapaProceso ep = await db.EtapaProceso.FindAsync(id);

                string sqls = $"select count(IdEtapaProceso) from HistorialProceso where IdEtapaProceso='{id}'";
                int c = db.Database.SqlQuery<int>(sqls, new SqlParameter("", "")).ToList()[0];
                if (c > 0) {
                    return $"Existen procesos activos para la etapa {ep.Etapa}";
                }

                ep.Elminada = true;

            }
            catch (Exception ex)
            {

                resp = ex.Message;
            }
        


            return resp;
        }


        public async Task<bool> ReordenarEtapa(string id, int oldidx, int newidx)
        {
            List<EtapaProceso> etapas = db.EtapaProceso.Where(x => x.IdTipoLote == id && x.Elminada ==false).ToList();

       

            oldidx++;
            newidx++;
            FileLog.Log($"Etapas {etapas.Count} {oldidx} -> {newidx}");
            for (int i = 0; i < etapas.Count; i++) {
                int a = 0;
                int p = 0;
                //posponer el elemento
                if (oldidx < newidx)
                {
                    a = etapas[i].Indice;

                    int k = etapas[i].Indice;

                    if ((k < oldidx) || (k > newidx))
                    {
                        //do notihing
                    }
                    else {
                        if (k == oldidx)
                        {
                            etapas[i].Indice = newidx;
                        }
                        else {
                            etapas[i].Indice--;
                        }
                    }

                    p = etapas[i].Indice;

                    

                }
                else {
                    //anteponer el elemento
                    a = etapas[i].Indice;
                    int k = etapas[i].Indice;

                    if ((k > oldidx) || (k < newidx))
                    {
                        //do notihing
                    }
                    else
                    {
                        if (k == oldidx)
                        {
                            etapas[i].Indice = newidx;
                        }
                        else
                        {
                            etapas[i].Indice++;
                        }
                    }


                    p = etapas[i].Indice;
                    FileLog.Log($"{a} -> {p}");

                }


            }

            db.SaveChanges();
            FileLog.Log($"Saved");

            etapas = db.EtapaProceso.Where(x => x.IdTipoLote == id && x.Elminada ==false).OrderBy(x => x.Indice).ToList();
            for (int i = 0; i < etapas.Count; i++)
            {
                if (i == 0)
                {
                    etapas[i].TipoEtapa = (short)TipoEtapa.inicio.GetHashCode();
                    etapas[i].Estado = (short)TipoEtapa.inicio.GetHashCode();
                    etapas[i].IdEtapaProcesoPadre = null;
                }
                else
                {
                    if (i == etapas.Count - 1)
                    {
                        //Solo la marca como final si no es la primera de la lita
                        if (i > 0)
                        {
                            etapas[i].TipoEtapa = (short)TipoEtapa.fin.GetHashCode();
                            etapas[i].Estado = (short)TipoEtapa.fin.GetHashCode();
                            etapas[i].IdEtapaProcesoPadre = etapas[i - 1].IdEtapaProceso;
                        }
                    }
                    else
                    {
                        etapas[i].TipoEtapa = (short)TipoEtapa.intermedio.GetHashCode();
                        etapas[i].Estado = (short)TipoEtapa.intermedio.GetHashCode();
                        etapas[i].IdEtapaProcesoPadre = etapas[i - 1].IdEtapaProceso;
                    }
                }
            }

            await db.SaveChangesAsync();

            return true;
        }
            public async Task<string> crearEtapa(EtapaProceso etapa) {
            string result = "";
            try
            {
                int max = 1;
                try
                {
                    max = db.EtapaProceso.Where(x => x.IdTipoLote == etapa.IdTipoLote).Max(x => x.Indice) + 1;

                }
                catch (Exception ex)
                {


                }
                etapa.Indice = max;
                db.EtapaProceso.Add(etapa);
                await db.SaveChangesAsync();


                List<EtapaProceso> etapas = db.EtapaProceso.Where(x => x.IdTipoLote == etapa.IdTipoLote && x.Elminada ==false).OrderBy(x=>x.Indice).ToList();
                for (int i = 0; i < etapas.Count; i++) {
                    if (i == 0)
                    {
                        etapas[i].TipoEtapa = (short)TipoEtapa.inicio.GetHashCode();
                        etapas[i].Estado = (short)TipoEtapa.inicio.GetHashCode();
                        etapas[i].IdEtapaProcesoPadre = null;
                    }
                    else {
                        if (i == etapas.Count - 1)
                        {
                            //Solo la marca como final si no es la primera de la lita
                            if (i > 0) {
                                etapas[i].TipoEtapa = (short)TipoEtapa.fin.GetHashCode();
                                etapas[i].Estado = (short)TipoEtapa.fin.GetHashCode();
                                etapas[i].IdEtapaProcesoPadre = etapas[i - 1].IdEtapaProceso;
                            }
                        }
                        else {
                            etapas[i].TipoEtapa = (short)TipoEtapa.intermedio.GetHashCode();
                            etapas[i].Estado = (short)TipoEtapa.intermedio.GetHashCode();
                            etapas[i].IdEtapaProcesoPadre = etapas[i - 1].IdEtapaProceso;
                        }
                    }
                }


                db.SaveChanges();


                result = "success";
            }
            catch (DbEntityValidationException e)
            {
                foreach (var eve in e.EntityValidationErrors)
                {


                    FileLog.Log($"Entity of type \"{eve.Entry.Entity.GetType().Name}\" in state \"{eve.Entry.State}\" has the following validation errors:");
                    foreach (var ve in eve.ValidationErrors)
                    {
                        FileLog.Log($"- Property: \"{ve.PropertyName}\", Error: \"{ve.ErrorMessage}\"");
                    }
                }
                throw;
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error CrearEtapa: "+ex.ToString());
                result = "error";
            }
            return result;
        }

        public async Task<EtapaProceso> obtieneEtapa(string id)
        {
            try
            {
                if (id == null)
                {
                    return null;
                }
                EtapaProceso etapaProceso = await db.EtapaProceso.FindAsync(id);
                if (etapaProceso == null)
                {
                    return null;
                }
                return etapaProceso;

            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error ObtieneEtapa: " + ex.ToString());
                return null;
            }
        }

        public async Task<string> editarEtapa(EtapaProceso etapa)
        {
            string result = "";
            try
            {
                db.Entry(etapa).State = EntityState.Modified;
                await db.SaveChangesAsync();
                result = "success";
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error EditarEtapa: " + ex.ToString());
                result = "error";
            }
            return result;
        }

  
        #endregion
        #region ListasEnums
        public static Dictionary<short,string> obtieneTipoEtapas() {
            Dictionary<short, string> dicTipoEtapas = new Dictionary<short, string>();
            var values = Enum.GetValues(typeof(TipoEtapaProceso)).Cast<TipoEtapaProceso>();
            foreach (TipoEtapaProceso t in values)
            {
                switch (t)
                {
                    case TipoEtapaProceso.ejecucion_manual:
                        dicTipoEtapas.Add((short)t, "Ejecución manual");
                        break;
                    case TipoEtapaProceso.carga_laserfiche:
                        dicTipoEtapas.Add((short)t, "Carga laserfiche");
                        break;
                    case TipoEtapaProceso.decision_manual:
                        dicTipoEtapas.Add((short)t, "Decisión manual");
                        break;
                    case TipoEtapaProceso.muestreo_manual:
                        dicTipoEtapas.Add((short)t, "Muestreo manual");
                        break;
                    case TipoEtapaProceso.muestreo_automatico:
                        dicTipoEtapas.Add((short)t, "Muestreo automático");
                        break;
                }
            }

            return dicTipoEtapas;
        }

        public static Dictionary<short, string> obtieneTipoSeleccion() {
            Dictionary<short, string> dicTipoSeleccion = new Dictionary<short, string>();
            var values = Enum.GetValues(typeof(TipoSeleccion)).Cast<TipoSeleccion>();
            foreach (TipoSeleccion t in values)
            {
                switch (t)
                {
                    case TipoSeleccion.primera:
                        dicTipoSeleccion.Add((short)t, "Primera");
                        break;
                    case TipoSeleccion.cualquiera:
                        dicTipoSeleccion.Add((short)t, "Cualquiera");
                        break;
                    case TipoSeleccion.ultima:
                        dicTipoSeleccion.Add((short)t, "Última");
                        break;
                }
            }
            return dicTipoSeleccion;
        }

        public static Dictionary<short, string> obtieneTipoEjecucion()
        {
            Dictionary<short, string> dicTipoSeleccion = new Dictionary<short, string>();
            var values = Enum.GetValues(typeof(TipoEjecucion)).Cast<TipoEjecucion>();
            foreach (TipoEjecucion t in values)
            {
                switch (t)
                {
                    case TipoEjecucion.manual:
                        dicTipoSeleccion.Add((short)t, "Manual");
                        break;
                    case TipoEjecucion.automatica_agente:
                        dicTipoSeleccion.Add((short)t, "Automática agente");
                        break;
                    case TipoEjecucion.sin_ejecucion:
                        dicTipoSeleccion.Add((short)t, "Sin ejecución");
                        break;

                }
            }
            return dicTipoSeleccion;
        }

        #endregion

    }
}
