using Angle.Helpers;
using ControlDefiniciones.DTO;
using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlViewModel.Lotes;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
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
    public class agente : WebService
    {
        public agente()
        {
        }

        [WebMethod]
        public bool ActualizarMetrica(int IdMetaProduccion, int tipo, int idobjeto, double cantidad)
        {
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            ElementoMetaProdccion elementoMetaProdccion = (
                from o in aRGUZCTLEntity.ElementoMetaProdccion
                where o.IdMetaProduccion == (int?)IdMetaProduccion && (int)o.Tipo == tipo
                select o).Take<ElementoMetaProdccion>(1).SingleOrDefault<ElementoMetaProdccion>();
            if (elementoMetaProdccion != null)
            {
                if ((
                    from o in aRGUZCTLEntity.ContribucionIndicadorMetaProduccion
                    where o.IdObjeto == idobjeto && o.TipoObjeto == tipo && o.IdElementoMetaProdccion == (int?)elementoMetaProdccion.IdElementoMetaProdccion
                    select o).SingleOrDefault<ContribucionIndicadorMetaProduccion>() == null)
                {
                    ContribucionIndicadorMetaProduccion contribucionIndicadorMetaProduccion = new ContribucionIndicadorMetaProduccion()
                    {
                        TipoObjeto = tipo,
                        IdObjeto = idobjeto,
                        IdElementoMetaProdccion = new int?(elementoMetaProdccion.IdElementoMetaProdccion)
                    };
                    aRGUZCTLEntity.ContribucionIndicadorMetaProduccion.Add(contribucionIndicadorMetaProduccion);
                    aRGUZCTLEntity.SaveChanges();
                    IndicadorMetaProduccion indicadorMetaProduccion = (
                        from o in aRGUZCTLEntity.IndicadorMetaProduccion
                        where (int?)o.IdMetaProduccion == elementoMetaProdccion.IdMetaProduccion && o.IdElementoMetaProdccion == elementoMetaProdccion.IdElementoMetaProdccion
                        select o).SingleOrDefault<IndicadorMetaProduccion>();
                    if (indicadorMetaProduccion != null)
                    {
                        IndicadorMetaProduccion valorActual = indicadorMetaProduccion;
                        valorActual.ValorActual = valorActual.ValorActual + cantidad;
                        aRGUZCTLEntity.SaveChanges();
                    }
                    else
                    {
                        indicadorMetaProduccion = new IndicadorMetaProduccion()
                        {
                            IdMetaProduccion = elementoMetaProdccion.IdMetaProduccion.Value,
                            IdElementoMetaProdccion = elementoMetaProdccion.IdElementoMetaProdccion,
                            IdProyecto = elementoMetaProdccion.MetaProduccion.IdProyecto,
                            ValorActual = cantidad,
                            ValorMeta = elementoMetaProdccion.Cantidad
                        };
                        aRGUZCTLEntity.IndicadorMetaProduccion.Add(indicadorMetaProduccion);
                        aRGUZCTLEntity.SaveChanges();
                    }
                }
            }
            return true;
        }

        private bool CajaTerminadaExpediente(int idexpediente)
        {
            bool flag = false;
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            EstadoProcesamiento estadoProcesamiento = EstadoProcesamiento.cerrado;
            string str = string.Format("\r\n                select count(*)  from Expediente where IdCaja in (\r\n                select idcaja from expediente where idexpediente={0}\r\n                ) and estado<>{1}", idexpediente, estadoProcesamiento.GetHashCode());
            int item = aRGUZCTLEntity.Database.SqlQuery<int>(str, new object[] { new SqlParameter("", "") }).ToList<int>()[0];
            if (item == 0)
            {
                flag = true;
            }
            FileLog.Log(string.Format("Expedientes pendienstes {0} terminado {1}", item, flag));
            aRGUZCTLEntity.Dispose();
            return flag;
        }

        [WebMethod]
        public bool FinalizarCajaAgente(int IdCaja, string IdAgente, short EstadoCaja, string IdEtapaProceso, string Bitacora)
        {
            bool flag = true;
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            Caja caja = (
                from o in aRGUZCTLEntity.Caja
                where o.IdCaja == IdCaja
                select o).First<Caja>();
            string configValue = SystemCache.GetConfigValue("EMPLEADO-AGENTE");
            EstadoFinalizacion estadoFinalizacion = EjecutorEtapas.FinalizarCaja((long)IdCaja, caja.CodigoInterno, configValue, "", IdEtapaProceso, false);
            LogProcesoAgente logProcesoAgente = new LogProcesoAgente()
            {
                Bitacora = Bitacora,
                IdAgente = IdAgente,
                IdCaja = IdCaja,
                Fecha = DateTime.Now
            };
            aRGUZCTLEntity.LogProcesoAgente.Add(logProcesoAgente);
            aRGUZCTLEntity.SaveChanges();
            ColaProcesamientoAgente colaProcesamientoAgente = (
                from o in aRGUZCTLEntity.ColaProcesamientoAgente
                where o.IdAgente == IdAgente && o.IdCaja == IdCaja
                select o).Take<ColaProcesamientoAgente>(1).SingleOrDefault<ColaProcesamientoAgente>();
            if (colaProcesamientoAgente != null)
            {
                if (EstadoCaja != 0)
                {
                    colaProcesamientoAgente.Estado = 50;
                }
                else
                {
                    colaProcesamientoAgente.Estado = 10;
                }
            }
            aRGUZCTLEntity.SaveChanges();
            return flag;
        }

        private int GetMetaProcuccionExpediente(int idexpediente)
        {
            int item = 0;
            try
            {
                ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
                item = aRGUZCTLEntity.Database.SqlQuery<int>(string.Format("select IdMetaProduccion  from metaproduccion where idproyecto in (\r\n                select IdProyecto  from lote where IdLote in (\r\n                select idlote from caja where idcaja in (\r\n                select idcaja from expediente where idexpediente={0}\r\n                )))", idexpediente), new object[] { new SqlParameter("", "") }).ToList<int>()[0];
                aRGUZCTLEntity.Dispose();
            }
            catch (Exception exception)
            {
            }
            return item;
        }

        [WebMethod]
        public UnidadTrabajoProcesamiento ObtieneCajaSiguienteParaAgente(string IdAgente)
        {
            UnidadTrabajoProcesamiento unidadTrabajoProcesamiento = new UnidadTrabajoProcesamiento();
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            int num = 0;
            FileLog.Log("ObtieneCajaSiguienteParaAgente");
            try
            {
                string str = string.Concat("select ep.IdEtapaProceso, ea.IdObjetoAsociado, ea.TipoObjetoAplicable ,\r\n                                ep.TipoEtapa as TipoProceso , \r\n                                l.IdLote, l.Nombre as NombreLote , l.IdMetaProduccion\r\n                                from EstadoActualObjeto ea, EtapaProceso ep ,  caja c, Lote l where \r\n                                ea.TipoObjetoAplicable=0 and  ea.IdObjetoAsociado = c.IdCaja  and ep.Eliminada=0 and \r\n\t\t\t\t\t\t\t\tc.IdLote = l.IdLote and\r\n                                ea.IdEtapaproceso in (select IdEtapaProcesoPadre  from EtapaProceso where TipoEjecucion=1)\r\n                                and ea.IdObjetoasociado not in (\r\n\t                                select IdObjetoasociado from EstadoActualObjeto where IdEtapaproceso in \r\n                                    (select IdEtapaProceso  from EtapaProceso where TipoEjecucion=1 and Eliminada=0)\r\n                                ) and ea.idetapaproceso= ep.IdEtapaProcesoPadre and ep.TipoEjecucion=1 and  c.IdLote in (", ConfigurationManager.AppSettings["LotesRevisado"], ")");
                FileLog.Log(str);
                unidadTrabajoProcesamiento = aRGUZCTLEntity.Database.SqlQuery<UnidadTrabajoProcesamiento>(str, new object[] { new SqlParameter("", "") }).First<UnidadTrabajoProcesamiento>();
                string configValue = SystemCache.GetConfigValue("EMPLEADO-AGENTE");
                Caja caja = (
                    from o in aRGUZCTLEntity.Caja
                    where o.IdCaja == unidadTrabajoProcesamiento.IdObjetoAsociado
                    select o).First<Caja>();
                EstadoAsignacion estadoAsignacion = EjecutorEtapas.AsignarCaja(caja.IdCaja, caja.CodigoInterno, configValue, unidadTrabajoProcesamiento.IdEtapaProceso, false);
                EstadoAsignacion estadoAsignacion1 = estadoAsignacion;
                if (estadoAsignacion1 != EstadoAsignacion.asignada)
                {
                    if (estadoAsignacion1 != EstadoAsignacion.en_uso)
                    {
                        switch (estadoAsignacion1)
                        {
                            case EstadoAsignacion.sin_empleado:
                                {
                                    unidadTrabajoProcesamiento.Mensaje = "Debe proporcionar un código de empleado";
                                    break;
                                }
                            case EstadoAsignacion.caja_invalida:
                                {
                                    unidadTrabajoProcesamiento.Mensaje = "El código de caja no es válido";
                                    break;
                                }
                            case EstadoAsignacion.empleado_actividad_actual:
                                {
                                    unidadTrabajoProcesamiento.Mensaje = "El empleado aún tiene una caja en proceso";
                                    break;
                                }
                            case EstadoAsignacion.empelado_inexistente:
                                {
                                    unidadTrabajoProcesamiento.Mensaje = "El empleado no existe";
                                    break;
                                }
                        }
                    }
                }
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                FileLog.Log(string.Concat(">ERR ObtieneCajaSiguienteParaAgente ", exception.ToString()));
            }
            FileLog.Log(string.Concat(">ObtieneCajaSiguienteParaAgente=", num.ToString()));
            aRGUZCTLEntity.Dispose();
            return unidadTrabajoProcesamiento;
        }

        [WebMethod]
        public List<VistaResumenCajas> obtieneCajasPorEstado(string IdEtapaProceso, int IdLote, string IdProyecto, string IdSitioLaboral, string IdTipoLote)
        {
            List<VistaResumenCajas> vistaResumenCajas = new List<VistaResumenCajas>();
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            vistaResumenCajas = (
                from o in aRGUZCTLEntity.VistaResumenCajas
                where o.EtapaCaja == IdEtapaProceso && o.IdProyecto == IdProyecto
                orderby o.IdLote, o.IndiceCaja
                select o).ToList<VistaResumenCajas>();
            aRGUZCTLEntity.Dispose();
            return vistaResumenCajas;
        }

        [WebMethod]
        public List<DTODocumentoTipoLote> ObtieneDocumentosLote()
        {
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            aRGUZCTLEntity.Configuration.LazyLoadingEnabled = true;
            List<DTODocumentoTipoLote> list = aRGUZCTLEntity.Database.SqlQuery<DTODocumentoTipoLote>("select IdDocumentoTipoLote  , IdTipoLote  , Nombre  , Obligatorio  , CSVFormatoSalida  , CSVResolucion  , CSVColor  , Indice   from DocumentoTipoLote  order by Indice", new object[] { new SqlParameter("", "") }).ToList<DTODocumentoTipoLote>();
            aRGUZCTLEntity.Dispose();
            return list;
        }

        [WebMethod]
        public List<VistaResumenLote> ObtieneExpedientesCaja(int IdCaja)
        {
            List<VistaResumenLote> vistaResumenLotes = new List<VistaResumenLote>();
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            vistaResumenLotes = aRGUZCTLEntity.Database.SqlQuery<VistaResumenLote>(string.Concat("select  *  from VistaResumenLote where IdCaja=", IdCaja.ToString()), new object[] { new SqlParameter("", "") }).ToList<VistaResumenLote>();
            aRGUZCTLEntity.Dispose();
            return vistaResumenLotes;
        }

        [WebMethod]
        public List<ExpedienteProceso> obtieneExpedientesProceso(int IdLote, int count, string IdEtapaproceso, int IdEstado)
        {
            FileLog.Log("---------------");
            List<ExpedienteProceso> expedienteProcesos = new List<ExpedienteProceso>();
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            string str = string.Format("\r\n                select  distinct c.idcaja, e.estado,  e.indice ,  l.Nombre as lote, l.idmetaproduccion, \r\n                e.idexpediente, e.CodigoInterno as ciexpediente, c.codigointerno as cicaja , '' as ruta\r\n                from Caja c\r\n                inner join lote l on c.IdLote = l.idlote \r\n                inner join expediente e on c.idcaja=e.idcaja\r\n                left join EstadoActualObjeto h on c.idcaja = h.IdObjetoAsociado and h.IdEtapaProceso='{0}'\r\n                left join Empleado m on h.IdEmpleado=m.IdEmpleado\r\n                where  c.IdLote={1} and h.EstadoProceso={2}\r\n                ", IdEtapaproceso, IdLote, IdEstado);
            string str1 = str;
            FileLog.Log(str1);
            expedienteProcesos = aRGUZCTLEntity.Database.SqlQuery<ExpedienteProceso>(str1, new object[] { new SqlParameter("", "") }).Take<ExpedienteProceso>(count).ToList<ExpedienteProceso>();
            aRGUZCTLEntity.Dispose();
            return expedienteProcesos;
        }

        [WebMethod]
        public List<ExpedienteProceso> ObtieneExpedientesProcesoByQuery(string query, int count)
        {
            List<ExpedienteProceso> expedienteProcesos = new List<ExpedienteProceso>();
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            expedienteProcesos = aRGUZCTLEntity.Database.SqlQuery<ExpedienteProceso>(query, new object[] { new SqlParameter("", "") }).Take<ExpedienteProceso>(count).ToList<ExpedienteProceso>();
            aRGUZCTLEntity.Dispose();
            return expedienteProcesos;
        }

        [WebMethod]
        public List<metadato> ObtieneMetadatodExpediente(int IdCaja, int ConsecutivoExpediente)
        {
            List<metadato> metadatos = new List<metadato>();
            Expediente expediente = (
                from o in (new ARGUZCTLEntities()).Expediente
                where o.IdCaja == IdCaja && o.Indice == ConsecutivoExpediente
                select o).First<Expediente>();
            string str = expediente.CodigoInterno.Split(new char[] { '-' })[0];
            return metadatos;
        }

        [WebMethod]
        public List<RutaRedLocal> obtieneRutasCopiaDigitalizado()
        {
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            Database database = aRGUZCTLEntity.Database;
            short num = 1;
            List<RutaRedLocal> list = database.SqlQuery<RutaRedLocal>(string.Concat("select IdRutaRed,Nombre,Ruta,Usuario,Contrasena, Dominio  from RutaRed where TipoRuta=", num.ToString()), new object[] { new SqlParameter("", "") }).ToList<RutaRedLocal>();
            aRGUZCTLEntity.Dispose();
            return list;
        }

        [WebMethod]
        public List<RutaRedLocal> obtieneRutasDigitalizado()
        {
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            Database database = aRGUZCTLEntity.Database;
            short num = 0;
            List<RutaRedLocal> list = database.SqlQuery<RutaRedLocal>(string.Concat("select IdRutaRed,Nombre,Ruta,Usuario,Contrasena, Dominio  from RutaRed where TipoRuta=", num.ToString()), new object[] { new SqlParameter("", "") }).ToList<RutaRedLocal>();
            aRGUZCTLEntity.Dispose();
            return list;
        }

        [WebMethod]
        public bool UpdateExpedienteProceso(int IdExpediente, int IdEstado)
        {
            bool flag = true;
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            string str = string.Concat("update Expediente set estado=", IdEstado.ToString(), " where IdExpediente=", IdExpediente.ToString());
            aRGUZCTLEntity.Database.ExecuteSqlCommand(str, new object[0]);
            if (IdEstado == EstadoProcesamiento.cerrado.GetHashCode())
            {
                int metaProcuccionExpediente = this.GetMetaProcuccionExpediente(IdExpediente);
                if (metaProcuccionExpediente != 0)
                {
                    this.ActualizarMetrica(metaProcuccionExpediente, 1, IdExpediente, 1);
                }
                if (this.CajaTerminadaExpediente(IdExpediente))
                {
                    EjecutorEtapas.FinalizarCajaPorExpediente(IdExpediente, SystemCache.GetConfigValue("EMPLEADO-AGENTE"));
                }
            }
            aRGUZCTLEntity.Dispose();
            return flag;
        }

        [WebMethod]
        public bool UpdateExpedienteProcesoRutaID(int IdExpediente, int IdEstado, string Ruta, int IdImportacion, int Conteo)
        {
            ARGUZCTLEntities aRGUZCTLEntity = new ARGUZCTLEntities();
            FileLog.Log(string.Format("{0} : {1} {2}", IdExpediente, IdEstado, Ruta));
            bool flag = true;
            string str = string.Concat(new string[] { "update Expediente set estado=", IdEstado.ToString(), ", Ruta='", Ruta, "', IdImportacion='", IdImportacion.ToString(), "', ConteoArchivos=", Conteo.ToString(), " where  IdExpediente=", IdExpediente.ToString() });
            aRGUZCTLEntity.Database.ExecuteSqlCommand(str, new object[0]);
            FileLog.Log(str);
            if (IdEstado == agente.estadoImportacion.sin_error.GetHashCode())
            {
                FileLog.Log("Importado ok");
                int metaProcuccionExpediente = this.GetMetaProcuccionExpediente(IdExpediente);
                if (metaProcuccionExpediente != 0)
                {
                    this.ActualizarMetrica(metaProcuccionExpediente, 1, IdExpediente, 1);
                }
                if (this.CajaTerminadaExpediente(IdExpediente))
                {
                    EjecutorEtapas.FinalizarCajaPorExpediente(IdExpediente, SystemCache.GetConfigValue("EMPLEADO-AGENTE"));
                }
            }
            aRGUZCTLEntity.Dispose();
            return flag;
        }

        public enum estadoImportacion
        {
            sin_ruta = 1,
            sin_archivos = 2,
            sin_acceso_repositorio = 3,
            error_crear_documento = 5,
            sin_error = 10
        }
    }



public class DTODocumentoTipoLote
    {
         

        public string IdDocumentoTipoLote { get; set; }
        public string IdTipoLote { get; set; }
        public string Nombre { get; set; }
        public bool Obligatorio { get; set; }
        public string CSVFormatoSalida { get; set; }
        public string CSVResolucion { get; set; }
        public string CSVColor { get; set; }
        public int Indice { get; set; }

    }


    public class metadato {
        private string _Valor;

        public string Valor
        {
            get { return _Valor; }
            set { _Valor = value; }
        }


        private int _Indice;

        public int Indice
        {
            get { return _Indice; }
            set { _Indice = value; }
        }


        private string _Nombre;

        public string Nombre
        {
            get { return _Nombre; }
            set { _Nombre = value; }
        }


    }

    public class RutaRedLocal{
        public string IdRutaRed { get; set; }
        public string Nombre { get; set; }
        public string Ruta { get; set; }
        public string Usuario { get; set; }
        public string Contrasena { get; set; }
        public string Dominio { get; set; }
    }
}
