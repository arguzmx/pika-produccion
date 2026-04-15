using ControlDefiniciones.enums;
using DBModelSQL.DataModel;
using DBModelSQL.DataModel.AgenteRemoto;
using DBModelSQL.DataModel.WF.Plugin;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.AgentesRemotos
{
    public class VMAgentesRemotos
    {
        ARGUZCTLEntities db = new ARGUZCTLEntities();


        #region Agentes Remotos

        public AgenteRemoto ObtieneAgentePorClave(string Clave) {

            return db.AgentesRemoto.Where(x => x.FingerPrint == Clave).Take(1).SingleOrDefault();

        }

        public ConfiguracionAgenteRemoto ObtieneConfiguracionInstanciaAgente(string Id) {
            AgenteRemoto ag = db.AgentesRemoto.Where(x => x.FingerPrint == Id).SingleOrDefault();
            if (ag == null) {
                throw new Exception("Agente no válido");
            }

            ConfiguracionAgenteRemoto config = new ConfiguracionAgenteRemoto() { Fecha = DateTime.Now, IdActivacion = Id, Nombre = ag.Nombre };

            config.Plugins = db.PluginsAgenteRemoto.Where(x => x.AgenteRemotoId == ag.Id).ToList();
            foreach (PluginAgenteRemoto p in config.Plugins) {
                config.ConfiguracionPlugins.AddRange(db.ConfiguracionPluginAgentesRemoto.Where(x => x.PluginAgenteRemotoId == p.Id).ToList()); 
            }

            return config;
        }

        #endregion


        #region CRUD Plugin Agentes


        public bool AsignaConfiguracionPlugin(int IdPluginAgente, StringDictionary data) {

            PluginAgenteRemoto p = db.PluginsAgenteRemoto.Find(IdPluginAgente);
            List<ConfiguracionPlugin> configuraciones = db.ConfiguracionesPlugin.Where(x => x.PluginId == p.PluginId).ToList();
            List<ConfiguracionPluginAgente> valoresconfiguracion = db.ConfiguracionPluginAgentesRemoto.Where(x => x.PluginAgenteRemotoId == p.Id).ToList();

            foreach (ConfiguracionPlugin c in configuraciones) {
                ConfiguracionPluginAgente cpa = valoresconfiguracion.Where(x => x.Propiedad == c.Propiedad).SingleOrDefault();
                bool isnew = false;
                if (cpa==null) {
                    cpa = new ConfiguracionPluginAgente()
                    {
                        PluginAgenteRemotoId = IdPluginAgente,
                        Propiedad = c.Propiedad,
                        PluginId = p.PluginId,
                        Value = ""
                    };
                    isnew = true;
                }

                if (data.ContainsKey(c.Propiedad.ToLower()))
                {
                    cpa.Value = data[c.Propiedad.ToLower()];
                }
                else {
                    cpa.Value = "";
                }

                if (isnew) db.ConfiguracionPluginAgentesRemoto.Add(cpa);
                db.SaveChanges();
            }

            return true;

        }

        public List<ConfiguracionPluginValor> ObtieneConfiguracionPlugin(int IdPluginAgente) {
            PluginAgenteRemoto p = db.PluginsAgenteRemoto.Find(IdPluginAgente);
            if (p != null)
            {
                EtapaProceso ep = db.EtapaProceso.Where(x => x.Elminada == false && x.IdEtapaProceso == p.IdEtapaProceso).First();
                if (ep != null) {
                    List<ConfiguracionPlugin> configuraciones = db.ConfiguracionesPlugin.Where(x => x.PluginId == p.PluginId).ToList();
                    List<ConfiguracionPluginAgente> valoresconfiguracion = db.ConfiguracionPluginAgentesRemoto.Where(x => x.PluginAgenteRemotoId == p.Id).ToList();
                    List<ConfiguracionPluginValor> lista = new List<ConfiguracionPluginValor>();
                    foreach (ConfiguracionPlugin cp in configuraciones) {
                        ConfiguracionPluginValor valor = new ConfiguracionPluginValor(cp);

                        ConfiguracionPluginAgente v = valoresconfiguracion.Where(x => x.PluginId == p.PluginId && x.Propiedad == cp.Propiedad).Take(1).SingleOrDefault();
                        if (v != null) {
                            valor.Valor = v.Value;
                        }

                        lista.Add(valor);
                    }

                    return lista;
                }
                else
                {

                    throw new Exception("Etapa de Plugin no válida");
                }

            }
            else {

                throw new Exception("Plugin no válido");
            }

        }

        public PluginAgenteRemoto CreaPluginAgente(int AgenteRemotoId, string IdProyecto,
            string IdEtapaProceso, string IdTipoLote, string IdEmpleado)
        {
            EtapaProceso e = db.EtapaProceso.Where(x => x.Elminada == false && x.IdEtapaProceso == IdEtapaProceso).First();
            PluginAgenteRemoto p;
            if (e != null)
            {
                p = db.PluginsAgenteRemoto.Where(x => 
                x.AgenteRemotoId ==AgenteRemotoId && x.IdProyecto == IdProyecto 
                && x.IdEtapaProceso == IdEtapaProceso).SingleOrDefault();

                if (p == null)
                {
                    p = new PluginAgenteRemoto()
                    {
                        AgenteRemotoId = AgenteRemotoId,
                        IdProyecto = IdProyecto,
                        IdEtapaProceso = IdEtapaProceso,
                        IdTipoLote = IdTipoLote,
                        IdEmpleado = IdEmpleado,
                        PluginId = e.PluginId
                    };

                    db.PluginsAgenteRemoto.Add(p);
                    db.SaveChanges();

                    return p;
                }
                else {
                    throw new Exception("La confugiracion del plugin ya existe");
                }

              
            }
            else
            {
                throw new Exception("Etapa inexistente");
            }



        }


        public PluginAgenteRemoto ActualizaPluginAgente(int id, int AgenteRemotoId, string IdProyecto,
       string IdEtapaProceso, string IdTipoLote, string IdEmpleado)
        {
            PluginAgenteRemoto p;
            p = db.PluginsAgenteRemoto.Find(id);
            if (p != null)
            {
                EtapaProceso e = db.EtapaProceso.Where(x => x.Elminada == false && x.IdEtapaProceso == IdEtapaProceso).First();

                if (e != null)
                {

                    p.AgenteRemotoId = AgenteRemotoId;
                    p.IdProyecto = IdProyecto;
                    p.IdEtapaProceso = IdEtapaProceso;
                    p.IdTipoLote = IdTipoLote;
                    p.IdEmpleado = IdEmpleado;
                    p.PluginId = e.PluginId;


                    db.SaveChanges();

                    return p;

                }
                else
                {
                    throw new Exception("Etapa inexistente");
                }

            }
            else
            {
                throw new Exception("Configuración inexistente");
            }

        }



        public bool EliminarPluginAgente(int id)
        {
            PluginAgenteRemoto a = db.PluginsAgenteRemoto.Find(id);
            if (a != null)
            {
                string sqls;

                sqls = $@"delete from ConfiguracionPluginAgente where PluginAgenteRemotoId={id}";
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));

                
                db.PluginsAgenteRemoto.Remove(a);

                db.SaveChanges();

                return true;
            }
            else
            {
                throw new Exception("Agente inexistente");
            }
        }


        public ItemTablaPluginAgenteRemoto PluginAgenteRemotoById(int id)
        {


            PluginAgenteRemoto p = db.PluginsAgenteRemoto.Find(id);
            if (p != null)
            {
                ItemTablaPluginAgenteRemoto i = new ItemTablaPluginAgenteRemoto()
                {
                    Id = p.Id,
                    PluginId = p.PluginId,
                    AgenteRemotoId = p.AgenteRemotoId,
                    IdProyecto = p.IdProyecto,
                    IdEtapaProceso = p.IdEtapaProceso,
                    IdTipoLote = p.IdTipoLote,
                    IdEmpleado = p.IdEmpleado
                };

                try
                {
                    Empleado emp = db.Empleado.Where(x => x.IdEmpleado == i.IdEmpleado).Take(1).First();
                    EtapaProceso ap = db.EtapaProceso.Where(x => x.IdEtapaProceso == i.IdEtapaProceso && x.Elminada==false ).Take(1).First();
                    Proyecto pr = db.Proyecto.Where(x => x.IdProyecto == i.IdProyecto).Take(1).First();
                    TipoLote tl = db.TipoLote.Where(x => x.IdTipoLote == i.IdTipoLote).Take(1).First();

                    i.LEmpleado = emp.Nombre + ' ' + emp.Apellidos;
                    i.LEtapaProceso = ap.Etapa;
                    i.LProyecto = pr.Nombre;
                    i.LTipoLote = tl.Nombre;

                }
                catch (Exception ex)
                {
                    i.LEmpleado = "Desconocido";
                    i.LEtapaProceso = "Desconocido";
                    i.LProyecto = "Desconocido";
                    i.LTipoLote = "Desconocido";

                }

                return i;

            }
            else {
                throw new Exception("Configuración inexistente");
            }

            

        }


        public List<ItemTablaPluginAgenteRemoto> GetPluginAgente(int id)
        {
            List<ItemTablaPluginAgenteRemoto> plugins = new List<ItemTablaPluginAgenteRemoto>();

            List <PluginAgenteRemoto> lista = db.PluginsAgenteRemoto.Where(x=>x.AgenteRemotoId==id).OrderBy(x => x.Id).ToList();
            foreach (PluginAgenteRemoto p in lista) {
                ItemTablaPluginAgenteRemoto i = new ItemTablaPluginAgenteRemoto()
                {
                    Id = p.Id,
                    PluginId = p.PluginId,
                    AgenteRemotoId = p.AgenteRemotoId,
                    IdProyecto = p.IdProyecto,
                    IdEtapaProceso = p.IdEtapaProceso,
                    IdTipoLote = p.IdTipoLote,
                    IdEmpleado = p.IdEmpleado
                };

                try
                {
                    Empleado emp = db.Empleado.Where(x => x.IdEmpleado == i.IdEmpleado).Take(1).First();
                    EtapaProceso ap = db.EtapaProceso.Where(x => x.IdEtapaProceso == i.IdEtapaProceso && x.Elminada == false).Take(1).First();
                    Proyecto pr = db.Proyecto.Where(x => x.IdProyecto == i.IdProyecto).Take(1).First();
                    TipoLote tl = db.TipoLote.Where(x => x.IdTipoLote == i.IdTipoLote).Take(1).First();

                    i.LEmpleado = emp.Nombre + ' ' + emp.Apellidos;
                    i.LEtapaProceso = ap.Etapa;
                    i.LProyecto = pr.Nombre;
                    i.LTipoLote = tl.Nombre;

                }
                catch (Exception ex)
                {
                    i.LEmpleado = "Desconocido";
                    i.LEtapaProceso = "Desconocido";
                    i.LProyecto = "Desconocido";
                    i.LTipoLote = "Desconocido";

                }

                plugins.Add(i);

            }

            return plugins;
        }


        

        #endregion


        #region Crud agentes
        public List<AgenteRemoto> GetAgentesRemotos()
        {
            return db.AgentesRemoto.OrderBy(x => x.Nombre).ToList();
        }


        public AgenteRemoto AgentePorId(int id)
        {

            AgenteRemoto a = db.AgentesRemoto.Find(id);

            if (a != null)
            {
                return a;
            }
            else
            {
                throw new Exception("El agente no existe");
            }

        }

        public bool EliminarAgente(int id)
        {
            AgenteRemoto a = db.AgentesRemoto.Find(id);
            if (a != null)
            {
                string sqls;

                sqls = $@"delete from ConfiguracionPluginAgente where PluginAgenteRemotoId in (
                    select Id from PluginAgenteRemoto where AgenteRemotoId={id}
                    )";
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));

                sqls = $"delete from PluginAgenteRemoto where AgenteRemotoId={id}";
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));


                db.AgentesRemoto.Remove(a);

                db.SaveChanges();

                return true;
            }
            else
            {
                throw new Exception("Agente inexistente");
            }
        }


        public AgenteRemoto ActualizaAgente(int id, string name, bool activo)
        {

            AgenteRemoto a = db.AgentesRemoto.Find(id);
            if (a != null)
            {
                int tmp = db.AgentesRemoto.Where(x => x.Nombre.ToLower() == name.ToLower() && x.Id != id).Count();
                if (tmp == 0)
                {
                    a.Nombre = name;
                    a.Activo = activo;
                    db.SaveChanges();
                    return a;
                }
                else
                {
                    throw new Exception("El nombre del agente ya se encuentra en uso");
                }


            }
            else
            {
                throw new Exception("Agente inexistente");
            }



        }
        public AgenteRemoto CreaAgente(string name, bool activo)
        {

            AgenteRemoto a = new AgenteRemoto()
            {
                Activo = activo,
                FingerPrint = System.Guid.NewGuid().ToString(),
                Nombre = name
            };

            if (db.AgentesRemoto.Where(x => x.Nombre.ToLower() == name.ToLower()).Count() > 0)
            {
                throw new Exception("El nombre del agente ya se encuentra en uso");
            }

            db.AgentesRemoto.Add(a);
            db.SaveChanges();

            return a;

        }


        #endregion

        #region Generales




        public List<Empleado> GetEmpleados(string query)
        {
            return db.Empleado.Where(x => x.Nombre.Contains(query) || x.Nombre.Contains(query) || x.IdUnico.Contains(query))
                .OrderBy(x => x.Nombre).ThenBy(x => x.Apellidos).ToList();
        }

        public List<Proyecto> GetProyectos()
        {
            return db.Proyecto.Where(x => x.Status == (short)StatusProyecto.Abierto)
                .OrderBy(x => x.Nombre).ToList();
        }

        public List<EtapaProceso> GetEtapas(string idtipo)
        {
            return db.EtapaProceso.Where(x => x.IdTipoLote == idtipo && x.Elminada ==false)
                .OrderBy(x => x.Indice).ToList();
        }


        public List<TipoLote> GetTiposLote()
        {
            return db.TipoLote.OrderBy(x => x.Nombre).ToList();
        }
        #endregion



    }
}
