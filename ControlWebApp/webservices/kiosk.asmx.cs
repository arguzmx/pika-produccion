using Angle.Models;
using Angle.Models.agente;
using Angle.webservices.plugins;
using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlUtil.Secutity;
using ControlViewModel.Comunes;
using ControlViewModel.Login;
using ControlViewModel.Lotes;
using ControlViewModel.Operacion;
using ControlViewModel.Operacion.ControlPanel;
using ControlViewModel.Proyectos.AgentesRemotos;
using DBModelSQL.DataModel;
using DBModelSQL.DataModel.AgenteRemoto;
using DBModelSQL.DataModel.WF.Plugin;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Web.Services;

namespace Angle.webservices
{
    [ToolboxItem(false)]
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class kiosk : WebService
    {
        public const string INVALID_SESSION = "Invalid sesssion";

        public kiosk()
        {
        }

        [WebMethod]
        public bool ActualizaConteoCaja(string Token, int IdCaja, int ConteoImagenes, int ConteoExpedientes, string Ruta)
        {
            if (SesionesAgente.GetSessionById(Token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            Caja conteoExpedientes = aRGUZCTLEntity.Caja.Find(new object[] { IdCaja });
            if (conteoExpedientes == null)
            {
                throw new Exception("Caja no válida");
            }
            conteoExpedientes.ConteoExpedientes = ConteoExpedientes;
            conteoExpedientes.RutaFisica = Ruta;
            conteoExpedientes.CantidadArchivos = ConteoImagenes;
            conteoExpedientes.FisicoLocalizado = true;
            aRGUZCTLEntity.SaveChanges();
            return true;
        }

        [WebMethod]
        public PluginCapturaMetadatos.EstadoCaptura ActualizaExpedienteBulk(List<ActualizacionExpediente> expedientes, bool conteo, bool idimportacion, bool path, string Token)
        {
            FileLog.Log(string.Format("Server Actualizando\t{0} expedientes", expedientes.Count));
            if (SesionesAgente.GetSessionById(Token) == null)
            {
                FileLog.Log("NO TOKEN");
                throw new Exception("Invalid session");
            }
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            int num = 0;
            foreach (ActualizacionExpediente expediente in expedientes)
            {
                Expediente nullable = (
                    from x in aRGUZCTLEntity.Expediente
                    where (long)x.IdExpediente == expediente.IdExpediente
                    select x).Take<Expediente>(1).SingleOrDefault<Expediente>();
                if (nullable != null)
                {
                    num++;
                    if (conteo)
                    {
                        nullable.ConteoArchivos = new int?(expediente.filecount);
                    }
                    if (idimportacion)
                    {
                        nullable.IdImportacion = expediente.Localizacion;
                    }
                    if (path)
                    {
                        nullable.Ruta = expediente.Path;
                    }
                }
            }
            if (num > 0)
            {
                aRGUZCTLEntity.SaveChanges();
            }
            return PluginCapturaMetadatos.EstadoCaptura.Finalizada;
        }

        [WebMethod]
        public PluginCapturaMetadatos.EstadoCaptura ActualizaIndiceExpedienteBulk(List<ActualizacionExpediente> expedientes, int IdCaja, int IdHistorial, int IdEstadoActual, string Plugin, int IdPlugin, string Token)
        {
            FileLog.Log(string.Format("Server Actualizando\t{0} expedientes {1}", expedientes.Count, IdPlugin));
            if (SesionesAgente.GetSessionById(Token) == null)
            {
                FileLog.Log("NO TOKEN");
                throw new Exception("Invalid session");
            }
            if (Plugin != "pikacapturadatosexpedientes")
            {
                FileLog.Log("Invalid plugin");
                throw new Exception("Invalid plugin");
            }
            List<Expediente> list = (
                from x in (new ARGUZCTLEntities()).Expediente
                where x.IdCaja == IdCaja
                orderby x.Indice
                select x).ToList<Expediente>();
            List<DuplaKiosko> duplaKioskos = new List<DuplaKiosko>();
            PluginCapturaMetadatos pluginCapturaMetadato = new PluginCapturaMetadatos();
            foreach (Expediente expediente in list)
            {
                ActualizacionExpediente actualizacionExpediente = (
                    from x in expedientes
                    where x.IdExpediente == (long)expediente.IdExpediente
                    select x).Take<ActualizacionExpediente>(1).SingleOrDefault<ActualizacionExpediente>() ?? (
                    from x in expedientes
                    where x.Indice == expediente.Indice
                    select x).Take<ActualizacionExpediente>(1).SingleOrDefault<ActualizacionExpediente>();
                if (actualizacionExpediente != null)
                {
                    duplaKioskos.Add(new DuplaKiosko()
                    {
                        Id = expediente.IdExpediente.ToString(),
                        Name = string.Concat(actualizacionExpediente.Codigo, "|", actualizacionExpediente.Localizacion)
                    });
                }
            }
            FileLog.Log("Server previo a la actualizacion");
            return pluginCapturaMetadato.ActualizarCaptura(IdPlugin, IdCaja, duplaKioskos);
        }

        [WebMethod]
        public AsignacionPlugin AsignacionActual(int IdCaja, string idempleado, string IdEtapaProceso, bool bypass, string PluginId, string token)
        {
            AsignacionPlugin asignacionPlugin;
            try
            {
                if (this.SessionPorToken(token) == null)
                {
                    throw new Exception("Invalid sesssion");
                }
                AsignacionPlugin pluginId = new AsignacionPlugin();
                if (PluginId == "pikacapturadatosexpedientes")
                {
                    ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
                    List<HistorialProceso> list = (
                        from x in aRGUZCTLEntity.HistorialProceso
                        where x.IdEmpleado == idempleado && x.IdEtapaProceso == IdEtapaProceso && x.IdObjetoAsociado == IdCaja
                        orderby x.IdHistorialProceso descending
                        select x).ToList<HistorialProceso>();
                    bool flag = false;
                    bool flag1 = false;
                    foreach (HistorialProceso historialProceso in list)
                    {
                        if (!historialProceso.FechaFinalizacion.HasValue)
                        {
                            flag = true;
                            VerificacionCaptura verificacionCaptura = (
                                from x in aRGUZCTLEntity.VerificacionCaptura
                                where x.IdHistorialProceso == historialProceso.IdHistorialProceso
                                select x).Take<VerificacionCaptura>(1).SingleOrDefault<VerificacionCaptura>();
                            if (verificacionCaptura == null)
                            {
                                pluginId = this.AsignarProcesoPlugin(IdCaja, idempleado, IdEtapaProceso, bypass, PluginId, token);
                                flag1 = true;
                            }
                            else
                            {
                                flag1 = true;
                                pluginId.IdPlugin = PluginId;
                                pluginId.IdInstanciaPlugin = verificacionCaptura.Id;
                                pluginId.IdHistorialProceso = historialProceso.IdHistorialProceso;
                                pluginId.IdEstadoActual = 0;
                                break;
                            }
                        }
                    }
                    if (!flag)
                    {
                        throw new Exception("Proceso inexistente");
                    }
                    if (!flag1)
                    {
                        throw new Exception("Verificación inexistente");
                    }
                }
                asignacionPlugin = pluginId;
            }
            catch (Exception exception)
            {
                FileLog.Log(exception.ToString());
                throw;
            }
            return asignacionPlugin;
        }

        [WebMethod]
        public bool AsignaErrorEstadoActual(int IdCaja, string idempleado, string idetapa, string token, string Error)
        {
            if (this.SessionPorToken(token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            List<EstadoActualObjeto> list = (
                from x in aRGUZCTLEntity.EstadoActualObjeto
                where x.IdObjetoAsociado == IdCaja && x.IdEtapaProceso == idetapa && x.IdEmpleado == idempleado
                select x).ToList<EstadoActualObjeto>();
            foreach (EstadoActualObjeto error in list)
            {
                error.EstadoProceso = 50;
                error.Error = Error;
            }
            aRGUZCTLEntity.SaveChanges();
            return true;
        }

        [WebMethod]
        public bool AsignaErrorProceso(int Idcaja, string IdEtapaProceso, string Errror, string IdEmpleado, string Token)
        {
            if (this.SessionPorToken(Token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            return EjecutorEtapas.AsignaErrorProceso(Idcaja, IdEtapaProceso, Errror, IdEmpleado);
        }

        [WebMethod]
        public bool AsignarEstado(string Token, int IdCaja, string IdEtapaProceso)
        {
            if (SesionesAgente.GetSessionById(Token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            EtapaProceso etapaProceso = (
                from x in aRGUZCTLEntity.EtapaProceso
                where !x.Elminada && x.IdEtapaProceso == IdEtapaProceso
                select x).SingleOrDefault<EtapaProceso>();
            if (etapaProceso.IdEtapaProcesoPadre == null)
            {
                throw new Exception("No hay un estado válido para asignar");
            }
            string str = string.Format("update historialproceso set fechafinalizacion=getdate() where \r\n                                fechafinalizacion is null and idobjetoasociado ={0}", IdCaja);
            aRGUZCTLEntity.Database.ExecuteSqlCommand(str, new object[] { new SqlParameter("", "") });
            str = string.Format("delete from EstadoActualObjeto where idobjetoasociado ={0}", IdCaja);
            aRGUZCTLEntity.Database.ExecuteSqlCommand(str, new object[] { new SqlParameter("", "") });
            EstadoActualObjeto estadoActualObjeto = new EstadoActualObjeto()
            {
                TipoObjetoAplicable = 0,
                IdObjetoAsociado = IdCaja,
                IdEtapaProceso = etapaProceso.IdEtapaProcesoPadre,
                FechaAsignacionEstado = DateTime.Now,
                EstadoProceso = 10
            };
            aRGUZCTLEntity.EstadoActualObjeto.Add(estadoActualObjeto);
            aRGUZCTLEntity.SaveChanges();
            return true;
        }

        [WebMethod]
        public bool AsignarEstadoPrevio(string Token, int IdCaja, string IdEtapaProceso)
        {
            string idEtapaProceso = IdEtapaProceso;
            if (SesionesAgente.GetSessionById(Token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            EtapaProceso etapaProceso = (
                from x in aRGUZCTLEntity.EtapaProceso
                where !x.Elminada && x.IdEtapaProceso == idEtapaProceso
                select x).SingleOrDefault<EtapaProceso>();
            if (etapaProceso.IdEtapaProcesoPadre == null)
            {
                throw new Exception("No hay un estado previo para asignar");
            }
            idEtapaProceso = etapaProceso.IdEtapaProcesoPadre;
            etapaProceso = (
                from x in aRGUZCTLEntity.EtapaProceso
                where !x.Elminada && x.IdEtapaProceso == idEtapaProceso
                select x).SingleOrDefault<EtapaProceso>();
            if (etapaProceso.IdEtapaProcesoPadre == null)
            {
                throw new Exception("No hay un estado válido para asignar");
            }
            string str = string.Format("update historialproceso set fechafinalizacion=getdate() where \r\n                                fechafinalizacion is null and idobjetoasociado ={0}", IdCaja);
            aRGUZCTLEntity.Database.ExecuteSqlCommand(str, new object[] { new SqlParameter("", "") });
            str = string.Format("delete from EstadoActualObjeto where idobjetoasociado ={0}", IdCaja);
            aRGUZCTLEntity.Database.ExecuteSqlCommand(str, new object[] { new SqlParameter("", "") });
            EstadoActualObjeto estadoActualObjeto = new EstadoActualObjeto()
            {
                TipoObjetoAplicable = 0,
                IdObjetoAsociado = IdCaja,
                IdEtapaProceso = etapaProceso.IdEtapaProcesoPadre,
                FechaAsignacionEstado = DateTime.Now,
                EstadoProceso = 10
            };
            aRGUZCTLEntity.EstadoActualObjeto.Add(estadoActualObjeto);
            aRGUZCTLEntity.SaveChanges();
            return true;
        }

        [WebMethod]
        public EstadoAsignacion AsignarProceso(int IdCaja, string idempleado, string IdEtapaProceso, bool bypass, string PluginId, string token)
        {
            EstadoAsignacion estadoAsignacion;
            bool flag;
            FileLog.Log(string.Format("AsignarProceso IdCaja:{0} idempleado:{1} IdEtapaProceso:{2}", IdCaja, idempleado, IdEtapaProceso));
            try
            {
                if (this.SessionPorToken(token) == null)
                {
                    throw new Exception("Invalid sesssion");
                }
                if (PluginId == "pikacapturadatosexpedientes")
                {
                    FileLog.Log("Plugin captura");
                    PluginCapturaMetadatos.DisponibilidadCaptura estadoCaptura = (new PluginCapturaMetadatos()).GetEstadoCaptura(IdCaja, "");
                    if (estadoCaptura != PluginCapturaMetadatos.DisponibilidadCaptura.EnEjecucionNoDisponible)
                    {
                        if (estadoCaptura == PluginCapturaMetadatos.DisponibilidadCaptura.Finalizada)
                        {
                            flag = FileLog.Log("No disponible");
                            estadoAsignacion = EstadoAsignacion.ejecucion_no_disponible;
                            return estadoAsignacion;
                        }
                        goto Label1;
                    }
                    flag = FileLog.Log("No disponible");
                    estadoAsignacion = EstadoAsignacion.ejecucion_no_disponible;
                    return estadoAsignacion;
                }
            Label1:
                ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
                ProcesoDigitalizacion.obtieneEtapas().Find((EtapaProceso x) => x.IdEtapaProceso == IdEtapaProceso);
                EstadoAsignacion estadoAsignacion1 = EjecutorEtapas.AsignarCaja(IdCaja, "", idempleado, IdEtapaProceso, bypass);
                FileLog.Log(string.Format("estado asigngacion = {0}", estadoAsignacion1));
                if (estadoAsignacion1 == EstadoAsignacion.asignada)
                {
                    if (PluginId == "pikacapturadatosexpedientes")
                    {
                        FileLog.Log("Plugin captura");
                        HistorialProceso historialProceso = (
                            from x in aRGUZCTLEntity.HistorialProceso
                            where x.IdEmpleado == idempleado && x.IdEtapaProceso == IdEtapaProceso && x.IdObjetoAsociado == IdCaja
                            orderby x.FechaRegistro descending
                            select x).Take<HistorialProceso>(1).SingleOrDefault<HistorialProceso>();
                        if (historialProceso != null)
                        {
                            FileLog.Log(string.Format("Historial {0}", historialProceso.IdHistorialProceso));
                            PluginCapturaMetadatos pluginCapturaMetadato = new PluginCapturaMetadatos();
                            pluginCapturaMetadato.CrearCaptura(IdCaja, historialProceso.IdHistorialProceso, "");
                        }
                    }
                }
                estadoAsignacion = estadoAsignacion1;
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log(exception.ToString());
                throw new Exception(exception.ToString());
            }
            return estadoAsignacion;
        }

        [WebMethod]
        public AsignacionPlugin AsignarProcesoPlugin(int IdCaja, string idempleado, string IdEtapaProceso, bool bypass, string PluginId, string token)
        {
            AsignacionPlugin asignacionPlugin;
            bool flag;
            AsignacionPlugin idCaptura = new AsignacionPlugin();
            FileLog.Log(string.Format("AsignarProcesoPlugin IdCaja:{0} idempleado:{1} IdEtapaProceso:{2}", IdCaja, idempleado, IdEtapaProceso));
            try
            {
                if (this.SessionPorToken(token) == null)
                {
                    throw new Exception("Invalid sesssion");
                }
                if (PluginId == "pikacapturadatosexpedientes")
                {
                    FileLog.Log("Plugin captura");
                    PluginCapturaMetadatos.DisponibilidadCaptura estadoCaptura = (new PluginCapturaMetadatos()).GetEstadoCaptura(IdCaja, "");
                    if (estadoCaptura != PluginCapturaMetadatos.DisponibilidadCaptura.EnEjecucionNoDisponible)
                    {
                        if (estadoCaptura == PluginCapturaMetadatos.DisponibilidadCaptura.Finalizada)
                        {
                            flag = FileLog.Log("No disponible");
                            idCaptura.Estado = EstadoAsignacion.ejecucion_no_disponible;
                            asignacionPlugin = idCaptura;
                            return asignacionPlugin;
                        }
                        goto Label1;
                    }
                    flag = FileLog.Log("No disponible");
                    idCaptura.Estado = EstadoAsignacion.ejecucion_no_disponible;
                    asignacionPlugin = idCaptura;
                    return asignacionPlugin;
                }
            Label1:
                ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
                ProcesoDigitalizacion.obtieneEtapas().Find((EtapaProceso x) => x.IdEtapaProceso == IdEtapaProceso);
                idCaptura = EjecutorEtapas.AsignarCajaPlugin(IdCaja, "", idempleado, "", IdEtapaProceso, bypass);
                FileLog.Log(string.Format("estado asigngacion = {0} ={1} ={2}", idCaptura.Estado, idCaptura.IdEstadoActual, idCaptura.IdHistorialProceso));
                if (idCaptura.Estado == EstadoAsignacion.asignada)
                {
                    if (PluginId == "pikacapturadatosexpedientes")
                    {
                        FileLog.Log("Plugin captura");
                        HistorialProceso historialProceso = (
                            from x in aRGUZCTLEntity.HistorialProceso
                            where x.IdEmpleado == idempleado && x.IdEtapaProceso == IdEtapaProceso && x.IdObjetoAsociado == IdCaja
                            orderby x.IdHistorialProceso descending
                            select x).Take<HistorialProceso>(1).SingleOrDefault<HistorialProceso>();
                        if (historialProceso != null)
                        {
                            FileLog.Log(string.Format("Historial {0}", historialProceso.IdHistorialProceso));
                            PluginCapturaMetadatos pluginCapturaMetadato = new PluginCapturaMetadatos();
                            pluginCapturaMetadato.CrearCaptura(IdCaja, historialProceso.IdHistorialProceso, "");
                            idCaptura.IdInstanciaPlugin = pluginCapturaMetadato.IdCaptura;
                            idCaptura.IdPlugin = PluginId;
                        }
                    }
                }
                FileLog.Log(string.Format("estado asigngacion = {0} IdEstadoActual={1} IdHistorialProceso={2}  IdInstanciaPlugin={3}", new object[] { idCaptura.Estado, idCaptura.IdEstadoActual, idCaptura.IdHistorialProceso, idCaptura.IdInstanciaPlugin }));
                asignacionPlugin = idCaptura;
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log(exception.ToString());
                throw new Exception(exception.ToString());
            }
            return asignacionPlugin;
        }

        [WebMethod]
        public bool CajaFactibleEstado(string IdEtapa, string IdProyecto, string Codigo)
        {
            return BusquedaElementosEtapa.CajaFactibleEstado(IdEtapa, IdProyecto, Codigo);
        }

        [WebMethod]
        public List<DuplaKiosko> CapturasMetadatos(string Token, int IdCaja)
        {
            if (SesionesAgente.GetSessionById(Token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            return (new PluginCapturaMetadatos()).ObtieneCapturas(IdCaja);
        }

        [WebMethod]
        public RespuestaAPI CreaExpedientesCaja(int IdCaja, int TotalExpedientes, bool MedioAlterno, string token)
        {
            RespuestaAPI respuestaAPI = new RespuestaAPI();
            DateTime utcNow = DateTime.UtcNow;
            if (this.SessionPorToken(token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            try
            {
                ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
                Caja totalExpedientes = (
                    from o in aRGUZCTLEntity.Caja
                    where o.IdCaja == IdCaja
                    select o).First<Caja>();
                if (TotalExpedientes <= 0)
                {
                    respuestaAPI.TieneErrores = true;
                    respuestaAPI.Errores.Add("El número de expedientes debe ser mayor a 0");
                }
                else
                {
                    Lote lote = (
                        from x in aRGUZCTLEntity.Lote
                        where (int?)x.IdLote == totalExpedientes.IdLote
                        select x).Take<Lote>(1).SingleOrDefault<Lote>();
                    (
                        from x in aRGUZCTLEntity.Expediente
                        where x.IdCaja == totalExpedientes.IdCaja
                        select x).ToList<Expediente>();
                    List<Expediente> expedientes = new List<Expediente>();
                    int num = 1;
                    string str = string.Format("delete from expediente where IdCaja={0}", totalExpedientes.IdCaja);
                    aRGUZCTLEntity.Database.ExecuteSqlCommand(str, new object[] { new SqlParameter("", "") });
                    for (int i = 0; i < TotalExpedientes; i++)
                    {
                        string str1 = string.Concat(totalExpedientes.CodigoInterno, "-", num.ToString().PadLeft(3, '0'));
                        expedientes.Add(new Expediente()
                        {
                            CodigoExterno = str1,
                            CodigoInterno = str1,
                            IdProyecto = totalExpedientes.IdProyecto,
                            IdSitioLaboral = totalExpedientes.IdSitioLaboral,
                            IdCaja = totalExpedientes.IdCaja,
                            IdEtapaProceso = ProcesoDigitalizacion.obtieneEtapaInicialCaja(lote.IdTipoLote).IdEtapaProceso,
                            Indice = num,
                            Estado = 0,
                            Contenido = "",
                            Error = "",
                            Ruta = "",
                            IdImportacion = "",
                            ConteoArchivos = new int?(0),
                            RevisadoQA = false
                        });
                        num++;
                    }
                    aRGUZCTLEntity.Expediente.AddRange(expedientes);
                    totalExpedientes.ConteoExpedientes = TotalExpedientes;
                    totalExpedientes.ExpedientesFisicos = TotalExpedientes;
                    totalExpedientes.DigitalizacionAlterna = MedioAlterno;
                    aRGUZCTLEntity.SaveChanges();
                    respuestaAPI.TieneErrores = false;
                }
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log(string.Concat("CreaExpedientesCaja ", exception.ToString()));
                respuestaAPI.TieneErrores = true;
                respuestaAPI.Errores.Add(exception.Message);
            }
            respuestaAPI.Tiempo = (DateTime.Now - utcNow).TotalMilliseconds;
            return respuestaAPI;
        }

        [WebMethod]
        public PluginCapturaMetadatos.EstadoCaptura Demo(int IdCaja)
        {
            return (new PluginCapturaMetadatos()).AnalizaCapturaFinalizada(IdCaja, "");
        }

        [WebMethod]
        public bool EliminaErrorEstadoActual(int IdCaja, string idempleado, string idetapa, string token, string Error)
        {
            if (this.SessionPorToken(token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            List<EstadoActualObjeto> list = (
                from x in aRGUZCTLEntity.EstadoActualObjeto
                where x.IdObjetoAsociado == IdCaja && x.IdEtapaProceso == idetapa && x.IdEmpleado == idempleado
                select x).ToList<EstadoActualObjeto>();
            foreach (EstadoActualObjeto error in list)
            {
                error.EstadoProceso = 50;
                error.Error = Error;
            }
            aRGUZCTLEntity.SaveChanges();
            return true;
        }

        [WebMethod]
        public List<DuplaKiosko> EliminarExpedientesCaja(int IdCaja, int TotalExpedientes, string token)
        {
            if (this.SessionPorToken(token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            try
            {
                ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
                Caja conteoExpedientes = (
                    from o in aRGUZCTLEntity.Caja
                    where o.IdCaja == IdCaja
                    select o).First<Caja>();
                List<Expediente> list = (
                    from x in aRGUZCTLEntity.Expediente
                    where x.IdCaja == IdCaja
                    orderby x.Indice descending
                    select x).ToList<Expediente>();
                if (list.Count > TotalExpedientes)
                {
                    foreach (Expediente expediente in list)
                    {
                        aRGUZCTLEntity.Expediente.Remove(expediente);
                        TotalExpedientes--;
                        if (TotalExpedientes == 0)
                        {
                            break;
                        }
                    }
                    conteoExpedientes.ConteoExpedientes = conteoExpedientes.ConteoExpedientes - TotalExpedientes;
                    conteoExpedientes.ExpedientesFisicos = conteoExpedientes.ConteoExpedientes - TotalExpedientes;
                    aRGUZCTLEntity.SaveChanges();
                }
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log(string.Concat("CreaExpedientesCaja ", exception.ToString()));
                throw new Exception(exception.Message);
            }
            return this.ObtieneExpedientes(IdCaja, token);
        }

        [WebMethod]
        public bool EnrollClient(string name, string fingerprint, string token)
        {
            return false;
        }

        [WebMethod]
        public bool EstableceMedioAlterno(int IdCaja, bool MedioAlterno, string token)
        {
            bool flag;
            try
            {
                if (this.SessionPorToken(token) == null)
                {
                    throw new Exception("Invalid sesssion");
                }
                string.Format("select * from Expediente\r\n                            where IdCaja = {0} order by Indice ", IdCaja);
                ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
                aRGUZCTLEntity.Caja.Find(new object[] { IdCaja }).DigitalizacionAlterna = MedioAlterno;
                aRGUZCTLEntity.SaveChanges();
                flag = true;
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log(exception.ToString());
                throw new Exception(exception.Message);
            }
            return flag;
        }

        [WebMethod]
        public bool EstablecEstadoCaja(string Token, int IdCaja, short estado)
        {
            SessionAgente sessionById = SesionesAgente.GetSessionById(Token);
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            if (sessionById == null)
            {
                throw new Exception("Invalid sesssion");
            }
            Caja caja = (
                from x in aRGUZCTLEntity.Caja
                where x.IdCaja == IdCaja
                select x).SingleOrDefault<Caja>();
            caja.EstadoCaja = estado;
            aRGUZCTLEntity.SaveChanges();
            return true;
        }

        [WebMethod]
        public bool EstablecRutaCaja(string Token, int IdCaja, string Ruta)
        {
            SessionAgente sessionById = SesionesAgente.GetSessionById(Token);
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            if (sessionById == null)
            {
                throw new Exception("Invalid sesssion");
            }
            Caja ruta = (
                from x in aRGUZCTLEntity.Caja
                where x.IdCaja == IdCaja
                select x).SingleOrDefault<Caja>();
            ruta.Ruta = Ruta;
            aRGUZCTLEntity.SaveChanges();
            return true;
        }

        [WebMethod]
        public EstadoFinalizacion FinalizarProceso(int IdCaja, string idempleado, string IdEtapaProceso, bool bypass, string PluginId, string token)
        {
            FileLog.Log(string.Concat("FinalizarProceso", string.Format("{0} {1}", IdCaja, IdEtapaProceso)));
            if (this.SessionPorToken(token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            (
                from o in (new ARGUZCTLEntities()).Caja
                where o.IdCaja == IdCaja
                select o).First<Caja>();
            ProcesoDigitalizacion.obtieneEtapas().Find((EtapaProceso x) => x.IdEtapaProceso == IdEtapaProceso);
            return EjecutorEtapas.FinalizarCajaBypass((long)IdCaja, IdEtapaProceso);
        }

        [WebMethod]
        public EstadoFinalizacion FinalizarProcesoPlugin(int IdCaja, string idempleado, string IdEtapaProceso, bool bypass, string PluginId, int PluginInstaceId, int HistorialProcesoId, int EstadoActualId, string token)
        {
            FileLog.Log(string.Concat("FinalizarProceso", string.Format(" {0} {1} {2}", IdCaja, IdEtapaProceso, PluginId)));
            if (PluginId != "pikacapturadatosexpedientes")
            {
                throw new Exception("Invalid plugin");
            }
            FileLog.Log(string.Concat("Validando secion", string.Format(" {0} {1} {2}", IdCaja, IdEtapaProceso, PluginId)));
            if (this.SessionPorToken(token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            FileLog.Log(string.Concat("Seson valida", string.Format(" {0} {1} {2}", IdCaja, IdEtapaProceso, PluginId)));
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            (
                from o in aRGUZCTLEntity.Caja
                where o.IdCaja == IdCaja
                select o).First<Caja>();
            EtapaProceso etapaProceso = ProcesoDigitalizacion.obtieneEtapas().Find((EtapaProceso x) => x.IdEtapaProceso == IdEtapaProceso);
            EstadoFinalizacion estadoFinalizacion = EjecutorEtapas.FinalizarCajaBypass((long)IdCaja, IdEtapaProceso);
            if (estadoFinalizacion == EstadoFinalizacion.finalizado)
            {
                PluginCapturaMetadatos.EstadoCaptura estadoCaptura = PluginCapturaMetadatos.EstadoCaptura.Inexistente;
                if (PluginId != "pikacapturadatosexpedientes")
                {
                    throw new Exception("Invalid plugin");
                }
                FileLog.Log("Plugin captura multipñe");
                PluginCapturaMetadatos pluginCapturaMetadato = new PluginCapturaMetadatos();
                VerificacionCaptura verificacionCaptura = null;
                verificacionCaptura = aRGUZCTLEntity.VerificacionCaptura.Find(new object[] { PluginInstaceId });
                verificacionCaptura.EnEjecucion = false;
                aRGUZCTLEntity.SaveChanges();
                estadoCaptura = (ConfigurationManager.AppSettings["forzar-captura-multiple"] != "1" ? pluginCapturaMetadato.ActualizCapturaFinalizada(verificacionCaptura.Id, "") : pluginCapturaMetadato.AnalizaCapturaFinalizada(IdCaja, ""));
                FileLog.Log(string.Format("Plugin captura multipñe {0}", estadoCaptura));
                if (estadoCaptura != PluginCapturaMetadatos.EstadoCaptura.Finalizada)
                {
                    if (etapaProceso.IdEtapaProceso != null)
                    {
                        EjecutorEtapas.ForzarEstadoCaja(IdCaja, etapaProceso.IdEtapaProcesoPadre, EstadoProcesamiento.cerrado, idempleado);
                    }
                }
            }
            return estadoFinalizacion;
        }

        [WebMethod]
        public List<Caja> GetCajasEmplieado(string idempleado, string idetapa, string code, string token)
        {
            List<Caja> list;
            try
            {
                if (this.SessionPorToken(token) == null)
                {
                    throw new Exception("Invalid sesssion");
                }
                string str = (string.IsNullOrEmpty(code) ? "" : string.Concat("  (c.codigointerno like '%", code, "%') and "));
                ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
                string str1 = string.Concat(new string[] { "select *  from Caja c\r\n                inner join HistorialProceso h on c.IdCaja = h.IdObjetoAsociado \r\n                where  ", str, " h.IdEmpleado ='", idempleado, "' \r\n                and h.IdEtapaProceso='", idetapa, "'\r\n                and h.FechaFinalizacion is null\r\n                order by c.IdCaja " });
                FileLog.Log(str1);
                list = (
                    from x in aRGUZCTLEntity.Database.SqlQuery<Caja>(str1, new object[] { new SqlParameter("", "") }).ToList<Caja>()
                    select new Caja()
                    {
                        CantidadArchivos = x.CantidadArchivos,
                        CodigoExterno = x.CodigoExterno,
                        CodigoInterno = x.CodigoInterno,
                        ConteoExpedientes = x.ConteoExpedientes,
                        EstadoCaja = x.EstadoCaja,
                        FechaAsignacion = x.FechaAsignacion,
                        FisicoLocalizado = x.FisicoLocalizado,
                        IdCaja = x.IdCaja,
                        IdEmpleado = x.IdEmpleado,
                        IdEtapaProceso = x.IdEtapaProceso,
                        IdLote = x.IdLote,
                        IdProyecto = x.IdProyecto,
                        IdSitioLaboral = x.IdSitioLaboral,
                        IdTipoLote = x.IdTipoLote,
                        Indice = x.Indice
                    }).ToList<Caja>();
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log(exception.ToString());
                throw new Exception(exception.Message);
            }
            return list;
        }

        [WebMethod]
        public List<CajaAgente> GetCajasPlugin(string idproyecto, string idtipolote, int idlote, string idempleado, string idetapa, string token, int rows)
        {
            if (this.SessionPorToken(token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            List<Caja> cajasEmplieado = this.GetCajasEmplieado(idempleado, idetapa, "", token);
            TipoConsulta tipoConsultum = TipoConsulta.pendientes;
            ResultadoBusquedaElementoEtapa elementoDisponibles = this.GetElementoDisponibles(idproyecto, idtipolote, idetapa, tipoConsultum.GetHashCode(), idlote, token, "", rows);
            cajasEmplieado.Add(new Caja()
            {
                IdCaja = 0
            });
            cajasEmplieado.AddRange(elementoDisponibles.ElementosEtapa);
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            List<CajaAgente> cajaAgentes = new List<CajaAgente>();
            foreach (Caja caja in cajasEmplieado)
            {
                CajaAgente cajaAgente = new CajaAgente(caja)
                {
                    EnEjecucion = true,
                    Expedientes = new List<ExpedienteAgente>()
                };
                cajaAgentes.Add(cajaAgente);
            }
            FileLog.Log(string.Format("{0} ---", cajaAgentes.Count));
            return cajaAgentes;
        }

        [WebMethod]
        public ResultadoBusquedaElementoEtapa GetElementoDisponibles(string IdProyecto, string IdTipoLote, string IdEtapaProceso, int Estado, int IdLote, string token, string itemcode, int rows)
        {
            if (this.SessionPorToken(token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            FileLog.Log("00000");
            ResultadoBusquedaElementoEtapa resultadoBusquedaElementoEtapa = (new BusquedaElementosEtapa()
            {
                Estado = Estado,
                IdEtapaProceso = IdEtapaProceso,
                IdLote = IdLote,
                IdProyecto = IdProyecto,
                IdTipoLote = IdTipoLote
            }).BuscarKiosco(rows, itemcode);
            List<Caja> list = (
                from x in resultadoBusquedaElementoEtapa.ElementosEtapa.ToList<Caja>()
                select new Caja()
                {
                    IdCaja = x.IdCaja,
                    CodigoInterno = x.CodigoInterno,
                    IdProyecto = x.IdProyecto,
                    IdLote = x.IdLote
                }).ToList<Caja>();
            resultadoBusquedaElementoEtapa.ElementosEtapa = list;
            return resultadoBusquedaElementoEtapa;
        }

        [WebMethod]
        public EmpleadoProyecto GetEmpleadoBySession(string Token)
        {
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            SessionAgente sessionById = SesionesAgente.GetSessionById(Token);
            if (sessionById == null)
            {
                throw new Exception("Invalid sesssion");
            }
            Empleado empleado = (
                from e in aRGUZCTLEntity.Empleado
                where e.IdEmpleado == sessionById.IdUsuario
                select e).Take<Empleado>(1).SingleOrDefault<Empleado>();
            if (empleado == null)
            {
                throw new Exception("Invalid sesssion");
            }
            return new EmpleadoProyecto()
            {
                IdEmpleado = empleado.IdEmpleado,
                Nombre = empleado.Nombre,
                Apellidos = empleado.Apellidos,
                Email = empleado.Email,
                DeSistema = empleado.DeSistema,
                IdUnico = empleado.IdUnico,
                Contrasena = ""
            };
        }

        [WebMethod]
        public List<EmpleadoProyecto> GetEmpleados(string IdProyecto, string token)
        {
            if (this.SessionPorToken(token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            string str = string.Concat("\r\n                    select e.*  from Empleado e \r\n                    inner join RolEmpleado r on e.IdEmpleado = r.IdEmpleado\r\n                    where r.IdProyecto ='", IdProyecto, "' \r\n                    ");
            FileLog.Log(str);
            List<EmpleadoProyecto> list = (
                from x in aRGUZCTLEntity.Database.SqlQuery<Empleado>(str, new object[] { new SqlParameter("", "") }).ToList<Empleado>()
                select new EmpleadoProyecto()
                {
                    IdEmpleado = x.IdEmpleado,
                    Nombre = x.Nombre,
                    Apellidos = x.Apellidos,
                    Email = x.Email,
                    DeSistema = x.DeSistema,
                    IdUnico = x.IdUnico,
                    Contrasena = RijndaelAlgorithm.Decrypt(x.Contrasena)
                }).ToList<EmpleadoProyecto>();
            return list;
        }

        [WebMethod]
        public List<EtapaProceso> GetEtapasLote(string token, string id)
        {
            if (this.SessionPorToken(token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            List<EtapaProceso> list = (
                from x in (
                    from x in (new ARGUZCTLEntities()).EtapaProceso
                    where x.IdTipoLote == id && !x.Elminada
                    select x).ToList<EtapaProceso>()
                select new EtapaProceso()
                {
                    Etapa = x.Etapa,
                    IdEtapaProceso = x.IdEtapaProceso,
                    AgenteEjecucionId = x.AgenteEjecucionId,
                    Descripcion = x.Descripcion,
                    Estado = x.Estado,
                    EtiquetaReporteo = x.EtiquetaReporteo,
                    IdEtapaProcesoPadre = x.IdEtapaProcesoPadre,
                    IdTipoLote = x.IdTipoLote,
                    Indice = x.Indice,
                    Paralela = x.Paralela,
                    ProcesoId = x.ProcesoId,
                    RamaComplecion = x.RamaComplecion,
                    RequiereRuta = x.RequiereRuta,
                    RequiereValidacionSupervidor = x.RequiereValidacionSupervidor,
                    TareaAgenteEjecucionId = x.TareaAgenteEjecucionId,
                    TipoActorEtapaProceso = x.TipoActorEtapaProceso,
                    TipoEjecucion = x.TipoEjecucion,
                    TipoEtapa = x.TipoEtapa,
                    TipoEtapaProceso = x.TipoEtapaProceso,
                    TipoObjetoAplicable = x.TipoObjetoAplicable,
                    TipoObjetoSistemaId = x.TipoObjetoSistemaId,
                    TipoProcesoEtapaId = x.TipoProcesoEtapaId,
                    TipoSeleccion = x.TipoSeleccion,
                    VotoComplecion = x.VotoComplecion,
                    PluginId = x.PluginId
                }).ToList<EtapaProceso>();
            return list;
        }

        [WebMethod]
        public List<ExpedienteAgente> GetExpedientesCajasPlugin(int idcaja, string token)
        {
            if (this.SessionPorToken(token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            List<ExpedienteAgente> list = (
                from e in (
                    from x in (new ARGUZCTLEntities()).Expediente
                    where x.IdCaja == idcaja
                    orderby x.IdExpediente
                    select x).ToList<Expediente>()
                select new ExpedienteAgente(e)).ToList<ExpedienteAgente>();
            return list;
        }

        [WebMethod]
        public HistorialCaJa GetHistorialCaja(int IdCaja, string token)
        {
            HistorialCaJa historialCaJa;
            if (this.SessionPorToken(token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            try
            {
                ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
                Caja caja = (
                    from o in aRGUZCTLEntity.Caja
                    where o.IdCaja == IdCaja
                    select o).First<Caja>();
                HistorialCaJa list = new HistorialCaJa()
                {
                    CantidadExpedientes = caja.ConteoExpedientes,
                    CantidadPaginas = caja.CantidadArchivos,
                    Id = caja.IdCaja,
                    CodigoInterno = caja.CodigoInterno
                };
                string str = string.Format("select  hp.FechaInicio as FechaInicio, hp.FechaFinalizacion as FechaCierre, ep.Etapa as Etapa,\r\n            e.Nombre + ' ' + e.Apellidos as Empleado  from Caja c\r\n            inner join HistorialProceso hp on c.IdCaja = hp.IdObjetoAsociado \r\n            inner join Empleado e on hp.IdEmpleado = e.IdEmpleado \r\n            inner join EtapaProceso ep on hp.IdEtapaProceso = ep.IdEtapaProceso and ep.Elminada=0\r\n            where IdCaja ={0}", IdCaja);
                FileLog.Log(str);
                list.Historial = aRGUZCTLEntity.Database.SqlQuery<ElementoHistorial>(str, new object[] { new SqlParameter("", "") }).ToList<ElementoHistorial>();
                historialCaJa = list;
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log(exception.ToString());
                throw new Exception(exception.Message);
            }
            return historialCaJa;
        }

        [WebMethod]
        public List<DuplaKiosko> GetLotes(string tipolote, string token)
        {
            if (this.SessionPorToken(token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            List<DuplaKiosko> list = (
                from x in (
                    from x in (new ARGUZCTLEntities()).Lote
                    where x.IdTipoLote == tipolote
                    orderby x.IdLote
                    select x).ToList<Lote>()
                select new DuplaKiosko()
                {
                    Id = x.IdLote.ToString(),
                    Name = x.Nombre
                }).ToList<DuplaKiosko>();
            return list;
        }

        [WebMethod]
        public List<DuplaKiosko> GetLotesProyecto(string tipolote, string Idproyecto, string token)
        {
            if (this.SessionPorToken(token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            List<DuplaKiosko> list = (
                from x in (
                    from x in (new ARGUZCTLEntities()).Lote
                    where x.IdTipoLote == tipolote && x.IdProyecto == Idproyecto
                    orderby x.IdLote
                    select x).ToList<Lote>()
                select new DuplaKiosko()
                {
                    Id = x.IdLote.ToString(),
                    Name = x.Nombre
                }).ToList<DuplaKiosko>();
            return list;
        }

        [WebMethod]
        public PaginaResultados<TaskTableRow> GetPageResultsTAsks(string token, string IdProyecto, int Status, string Buscar, string[] Columnas, int page, int pagesize, string[] Parameters, string SortColumn = "", string SortDirection = "")
        {
            PaginaResultados<TaskTableRow> paginaResultado;
            if (this.SessionPorToken(token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            try
            {
                FileLog.Log("GetPageResultsTAsks");
                StringDictionary stringDictionaries = new StringDictionary();
                string[] parameters = Parameters;
                for (int i = 0; i < (int)parameters.Length; i++)
                {
                    string str = parameters[i];
                    stringDictionaries.Add(str.Split(new char[] { ',' })[0], str.Split(new char[] { ',' })[1]);
                }
                ControlPanelVM controlPanelVM = new ControlPanelVM();
                PaginaResultados<TaskTableRow> paginaResultadosTareas = null;
                if (Status != 0)
                {
                    FileLog.Log("No Pendientes");
                    paginaResultadosTareas = controlPanelVM.GetPaginaResultadosTareas(IdProyecto, Buscar, stringDictionaries, page, pagesize, SortColumn, SortDirection);
                }
                else
                {
                    FileLog.Log("Pendientes");
                    paginaResultadosTareas = controlPanelVM.GetPaginaResultadosTareasPendientes(IdProyecto, Buscar, stringDictionaries, page, pagesize, SortColumn, SortDirection);
                }
                paginaResultadosTareas.Columnas = Columnas.ToList<string>();
                paginaResultadosTareas.PaginaActual = page;
                paginaResultado = paginaResultadosTareas;
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log(exception.ToString() ?? "");
                throw exception;
            }
            return paginaResultado;
        }

        [WebMethod]
        public List<Plugin> getPlugins(string token)
        {
            if (this.SessionPorToken(token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            return (new ARGUZCTLEntities()).WFPlugins.ToList<Plugin>();
        }

        [WebMethod]
        public List<Proyecto> GetProyectos(string token)
        {
            SessionAgente sessionAgente = this.SessionPorToken(token);
            if (sessionAgente == null)
            {
                throw new Exception("Invalid sesssion");
            }
            string str = "";
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            str = (!(
                from x in aRGUZCTLEntity.Empleado
                where x.IdEmpleado == sessionAgente.IdUsuario
                select x).First<Empleado>().AdministradorSistema ? string.Concat("select p.*  from  RolEmpleado re\r\n                    inner join Proyecto p on re.IdProyecto = p.IdProyecto\r\n                    where re.IdEmpleado ='", sessionAgente.IdUsuario, "'\r\n                    order by p.Nombre\r\n                    ") : "select *  from Proyecto order by Nombre");
            List<Proyecto> list = (
                from x in aRGUZCTLEntity.Database.SqlQuery<Proyecto>(str, new object[] { new SqlParameter("", "") })
                select new Proyecto()
                {
                    IdProyecto = x.IdProyecto,
                    Nombre = x.Nombre
                }).ToList<Proyecto>();
            return list;
        }

        [WebMethod]
        public List<DuplaKiosko> GetProyectosUsuario(string IdEmpleado, string Token)
        {
            List<DuplaKiosko> duplaKioskos = new List<DuplaKiosko>();
            if (SesionesAgente.GetSessionById(Token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            Empleado empleado = (
                from x in aRGUZCTLEntity.Empleado
                where x.IdEmpleado == IdEmpleado
                select x).First<Empleado>();
            List<string> list = (
                from o in aRGUZCTLEntity.RolEmpleado
                where o.IdEmpleado == empleado.IdEmpleado
                select o.IdProyecto).ToList<string>();
            List<DuplaKiosko> list1 = (
                from o in aRGUZCTLEntity.Proyecto
                select new DuplaKiosko()
                {
                    Id = o.IdProyecto,
                    Name = o.Nombre
                }).ToList<DuplaKiosko>();
            foreach (DuplaKiosko duplaKiosko in list1)
            {
                if (empleado.AdministradorSistema)
                {
                    duplaKioskos.Add(duplaKiosko);
                }
                else if (list.IndexOf(duplaKiosko.Id) >= 0)
                {
                    duplaKioskos.Add(duplaKiosko);
                }
            }
            return duplaKioskos;
        }



        [WebMethod]
        public List<ListaDuplas> GetTipoLotesConPluginz(string IdPlugin, string Token)
        {
           
            List<ListaDuplas> listaDuplas = new List<ListaDuplas>();
            if (SesionesAgente.GetSessionById(Token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            List<TipoLote> list = (
                from x in aRGUZCTLEntity.TipoLote
                orderby x.Nombre
                select x).ToList<TipoLote>();
            foreach (TipoLote tipoLote in list)
            {
                List<EtapaProceso> etapaProcesos = (
                    from x in aRGUZCTLEntity.EtapaProceso
                    where x.IdTipoLote == tipoLote.IdTipoLote && x.PluginId == IdPlugin && !x.Elminada
                    select x).ToList<EtapaProceso>();
                if (etapaProcesos.Count > 0)
                {
                    ListaDuplas listaDupla = new ListaDuplas()
                    {
                        Id = tipoLote.IdTipoLote,
                        Name = tipoLote.Nombre,
                        Items = (
                            from x in etapaProcesos
                            select new DuplaKiosko()
                            {
                                Id = x.IdEtapaProceso,
                                Name = x.Etapa
                            }).ToList<DuplaKiosko>()
                    };
                    listaDuplas.Add(listaDupla);
                }
            }
            return listaDuplas;
        }

        [WebMethod]
        public List<TipoLote> GetTiposLote(string token)
        {
            SessionAgente sessionAgente = this.SessionPorToken(token);
            if (sessionAgente == null)
            {
                throw new Exception("Invalid sesssion");
            }
            FileLog.Log(sessionAgente.Token);
            List<TipoLote> list = (
                from x in (
                    from x in (new ARGUZCTLEntities()).TipoLote
                    orderby x.Nombre
                    select x).ToList<TipoLote>()
                select new TipoLote()
                {
                    IdTipoLote = x.IdTipoLote,
                    Nombre = x.Nombre,
                    Descripcion = x.Descripcion
                }).ToList<TipoLote>();
            return list;
        }

        [WebMethod]
        public List<TipoLote> GetTiposLoteProyecto(string IdProyecto, string PluingId, string token)
        {
            if (this.SessionPorToken(token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            string str = string.Concat("select distinct tl.*  from TipoLote tl\r\n                                inner join LoteProyecto lp on lp.IdTipoLote = tl.IdTipoLote\r\n                                inner join Etapaproceso ep on ep.IdTipoLote=tl.IdTipoLote\r\n                                where lp.IdProyecto ='", IdProyecto, "' \r\n                                ");
            if (!string.IsNullOrEmpty(PluingId))
            {
                str = string.Concat(str, "and ep.PluginId='", PluingId, "'");
            }
            FileLog.Log(str);
            List<TipoLote> list = (
                from x in (
                    from x in (new ARGUZCTLEntities()).Database.SqlQuery<TipoLote>(str, new object[] { new SqlParameter("", "") }).ToList<TipoLote>()
                    orderby x.Nombre
                    select x).ToList<TipoLote>()
                select new TipoLote()
                {
                    IdTipoLote = x.IdTipoLote,
                    Nombre = x.Nombre,
                    Descripcion = x.Descripcion
                }).ToList<TipoLote>();
            int num = list.Count<TipoLote>();
            FileLog.Log(num.ToString());
            return list;
        }

        [WebMethod]
        public string GetUserAvatar(string id, string token)
        {
            FileLog.Log(string.Concat("Avatar = ", id));
            SessionAgente sessionAgente = this.SessionPorToken(token);
            if (sessionAgente == null)
            {
                throw new Exception("Invalid sesssion");
            }
            FileLog.Log(string.Concat("Valid session = ", id));
            FileLog.Log(sessionAgente.Token);
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            string foto = "";
            Empleado empleado = aRGUZCTLEntity.Empleado.Find(new object[] { id });
            if (empleado != null)
            {
                FileLog.Log(string.Concat("emp ", empleado.IdUnico));
                if (!string.IsNullOrEmpty(empleado.Foto))
                {
                    foto = empleado.Foto;
                    FileLog.Log(string.Concat("fot ", foto));
                }
            }
            FileLog.Log(string.Concat("::: ", foto));
            return foto;
        }

        [WebMethod]
        public List<DuplaKiosko> InsertarExpedientesCaja(int IdCaja, int TotalExpedientes, string token)
        {
            if (this.SessionPorToken(token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            try
            {
                ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
                Caja conteoExpedientes = (
                    from o in aRGUZCTLEntity.Caja
                    where o.IdCaja == IdCaja
                    select o).First<Caja>();
                int item = 1;
                string str = string.Format("select max(indice) from Expediente where idcaja={0}", IdCaja);
                try
                {
                    item = aRGUZCTLEntity.Database.SqlQuery<int>(str, new object[] { new SqlParameter("", "") }).ToList<int>()[0] + 1;
                }
                catch (Exception exception)
                {
                    item = 1;
                }
                if (TotalExpedientes > 0)
                {
                    Lote lote = (
                        from x in aRGUZCTLEntity.Lote
                        where (int?)x.IdLote == conteoExpedientes.IdLote
                        select x).Take<Lote>(1).SingleOrDefault<Lote>();
                    (
                        from x in aRGUZCTLEntity.Expediente
                        where x.IdCaja == conteoExpedientes.IdCaja
                        select x).ToList<Expediente>();
                    List<Expediente> expedientes = new List<Expediente>();
                    for (int i = 0; i < TotalExpedientes; i++)
                    {
                        string str1 = string.Concat(conteoExpedientes.CodigoInterno, "-", item.ToString().PadLeft(3, '0'));
                        expedientes.Add(new Expediente()
                        {
                            CodigoExterno = str1,
                            CodigoInterno = str1,
                            IdProyecto = conteoExpedientes.IdProyecto,
                            IdSitioLaboral = conteoExpedientes.IdSitioLaboral,
                            IdCaja = conteoExpedientes.IdCaja,
                            IdEtapaProceso = ProcesoDigitalizacion.obtieneEtapaInicialCaja(lote.IdTipoLote).IdEtapaProceso,
                            Indice = item,
                            Estado = 0,
                            Contenido = "",
                            Error = "",
                            Ruta = "",
                            IdImportacion = "",
                            ConteoArchivos = new int?(0),
                            RevisadoQA = false
                        });
                        item++;
                    }
                    aRGUZCTLEntity.Expediente.AddRange(expedientes);
                    conteoExpedientes.ConteoExpedientes = conteoExpedientes.ConteoExpedientes + TotalExpedientes;
                    conteoExpedientes.ExpedientesFisicos = conteoExpedientes.ConteoExpedientes + TotalExpedientes;
                    aRGUZCTLEntity.SaveChanges();
                }
            }
            catch (Exception exception2)
            {
                Exception exception1 = exception2;
                FileLog.Log(string.Concat("CreaExpedientesCaja ", exception1.ToString()));
                throw new Exception(exception1.Message);
            }
            return this.ObtieneExpedientes(IdCaja, token);
        }

        [WebMethod]
        public string Login(string idempleado, string contrasena)
        {
            string str = "";
            string str1 = "";
            try
            {
                FileLog.Log("Login");
                ModeloLogin modeloLogin = new ModeloLogin();
                FileLog.Log(string.Concat(idempleado, " ", contrasena));
                str1 = modeloLogin.BuscaEmpleado(idempleado, contrasena);
                FileLog.Log(str1);
                if (str1 != "")
                {
                    str = Guid.NewGuid().ToString();
                    SesionesAgente.AddSession(str1, str);
                }
            }
            catch (Exception exception)
            {
                FileLog.Log(exception.ToString());
            }
            return str;
        }

        [WebMethod]
        public string LoginAgente(string ActivationKey)
        {
            string str = "";
            try
            {
                AgenteRemoto agenteRemoto = (new VMAgentesRemotos()).ObtieneAgentePorClave(ActivationKey);
                if (agenteRemoto != null)
                {
                    str = Guid.NewGuid().ToString();
                    SesionesAgente.AddSession(agenteRemoto.FingerPrint, str);
                }
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log(string.Concat("LoginAgente ", exception.ToString()));
            }
            return str;
        }

        [WebMethod]
        public List<DuplaKiosko> LotesProyecto(string IdTipoLote, string IdProyecto, string Token)
        {
            if (SesionesAgente.GetSessionById(Token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            List<DuplaKiosko> list = (
                from x in (new ARGUZCTLEntities()).Lote
                where x.IdProyecto == IdProyecto && x.IdTipoLote == IdTipoLote
                orderby x.Nombre
                select new DuplaKiosko()
                {
                    Id = x.IdLote.ToString(),
                    Name = x.Nombre
                }).ToList<DuplaKiosko>();
            return list;
        }

        [WebMethod]
        public ConfiguracionAgenteRemoto ObtieneConfiguracionInstanciaAgente(string Id)
        {
            if (SesionesAgente.GetSessionagenteRemoto(Id) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            return (new VMAgentesRemotos()).ObtieneConfiguracionInstanciaAgente(Id);
        }

        [WebMethod]
        public List<DuplaKiosko> ObtieneExpedientes(int IdCaja, string token)
        {
            List<DuplaKiosko> list;
            try
            {
                FileLog.Log(IdCaja.ToString());
                if (this.SessionPorToken(token) == null)
                {
                    throw new Exception("Invalid sesssion");
                }
                string str = string.Format("select * from Expediente\r\n                            where IdCaja = {0} order by Indice ", IdCaja);
                list = (
                    from x in (new ARGUZCTLEntities()).Database.SqlQuery<Expediente>(str, new object[] { new SqlParameter("", "") }).ToList<Expediente>()
                    select new DuplaKiosko()
                    {
                        Id = x.Indice.ToString(),
                        Name = x.CodigoExterno
                    }).ToList<DuplaKiosko>();
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log(exception.ToString());
                throw new Exception(exception.Message);
            }
            return list;
        }

        [WebMethod]
        public bool ReportaReitentoAgente(string Token, string IdEmpleado, int IdCaja, int IdHistorialProceso, int IdEstadoActual, DateTime SiguienteIntento, string[] Errores)
        {
            if (SesionesAgente.GetSessionById(Token) == null)
            {
                throw new Exception("Invalid sesssion");
            }
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            if (aRGUZCTLEntity.Caja.Find(new object[] { IdCaja }) == null)
            {
                throw new Exception("Caja inexistente");
            }
            EstadoActualObjeto nullable = aRGUZCTLEntity.EstadoActualObjeto.Find(new object[] { IdEstadoActual });
            if (nullable != null)
            {
                EstadoActualObjeto reintentos = nullable;
                reintentos.Reintentos = reintentos.Reintentos + 1;
                nullable.EsperaReintento = true;
                nullable.UltimoIntento = new DateTime?(DateTime.Now);
                nullable.SiguienteIntento = new DateTime?(SiguienteIntento.ToLocalTime());
                aRGUZCTLEntity.SaveChanges();
            }
            if (aRGUZCTLEntity.HistorialProceso.Find(new object[] { IdHistorialProceso }) != null)
            {
                List<string> strs = new List<string>();
                string[] errores = Errores;
                for (int i = 0; i < (int)errores.Length; i++)
                {
                    string str = errores[i];
                    if (strs.IndexOf(str) < 0)
                    {
                        aRGUZCTLEntity.ErroresProceso.Add(new ErrorProceso()
                        {
                            Error = str,
                            Fecha = DateTime.Now,
                            IdEmpleado = IdEmpleado,
                            HistorialProcesoId = IdHistorialProceso
                        });
                        strs.Add(str);
                    }
                }
                aRGUZCTLEntity.SaveChanges();
            }
            return true;
        }

        public SessionAgente SessionPorToken(string token)
        {
            return SesionesAgente.GetSessionById(token);
        }

        [WebMethod]
        public bool ValidToken(string token)
        {
            bool flag;
            flag = (SesionesAgente.GetSessionById(token) == null ? false : true);
            return flag;
        }
    }
}