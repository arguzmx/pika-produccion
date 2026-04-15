using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlViewModel.qa;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Lotes
{
    public static class EjecutorEtapas
    {

        private static List<EtapaProceso> CacheEtapas=null;
        private static List<ProyectoQAEstapa> EtapasParaQA = null;
        private static List<ProyectoQAInfo> ProyectosQAInfo = null;

        #region Listados de cajas




        public static List<Caja> CajasFactibles(string IdEtapa, string IdProyecto, string IdTipoLote)
        {
            ValidaCache();
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            List<Caja> cajas = new List<Caja>();
            EtapaProceso etapa = CacheEtapas.Find(x => x.IdEtapaProceso == IdEtapa);
            short TipoCaja = (short)TipoObjetoEtapa.caja;
            string EstadosEnProceso = ((short)EstadoProcesamiento.en_proceso).ToString() + "," + ((short)EstadoProcesamiento.error).ToString() + "," + ((short)EstadoProcesamiento.cerrado).ToString();
            string EstadosFactibles = ((short)EstadoProcesamiento.cerrado).ToString() + "," + ((short)EstadoProcesamiento.proceso_paralelo).ToString();
            ControlUtil.log.FileLog.Log("CajasFactibles ----------------------------");

            if (etapa.IdEtapaProcesoPadre != null)
            {
                string sqls;


                sqls = "select *  from caja where idcaja in (" +
                   "select IdObjetoAsociado from EstadoActualObjeto where TipoObjetoAplicable=" + ((short)TipoObjetoEtapa.caja).ToString() +
                   " and IdEtapaProceso='" + etapa.IdEtapaProcesoPadre +
                   "' and EstadoProceso in (" + EstadosFactibles + ")" +
                   ") and idcaja not in (" +
                   "select IdObjetoAsociado from EstadoActualObjeto where TipoObjetoAplicable= " + TipoCaja.ToString() +
                   " and EstadoProceso in (" + EstadosEnProceso + ") and IdEtapaProceso ='" + etapa.IdEtapaProceso + "'" +
                   ") and IdProyecto = '"+IdProyecto+ "' and IdLote in (select IdLote from Lote where IdTipoLote = '" + IdTipoLote + "') order by codigointerno";

                ControlUtil.log.FileLog.Log(sqls);
                cajas = db.Database.SqlQuery<Caja>(sqls, new SqlParameter("", "")).ToList();
            }
           
            db = null;
            return cajas;
        }



        public static List<Caja> CajasFactibles(string IdEtapa, string IdProyecto, string IdTipoLote, long IdLote)
        {
            ValidaCache();
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            List<Caja> cajas = new List<Caja>();
            EtapaProceso etapa = CacheEtapas.Find(x => x.IdEtapaProceso == IdEtapa);
            short TipoCaja = (short)TipoObjetoEtapa.caja;
            string EstadosEnProceso = ((short)EstadoProcesamiento.en_proceso).ToString() + "," + ((short)EstadoProcesamiento.error).ToString() + "," + ((short)EstadoProcesamiento.cerrado).ToString();
            string EstadosFactibles = ((short)EstadoProcesamiento.cerrado).ToString() + "," + ((short)EstadoProcesamiento.proceso_paralelo).ToString();
            ControlUtil.log.FileLog.Log("CajasFactibles ----------------------------");

            if (etapa.IdEtapaProcesoPadre != null)
            {
                string sqls;


                sqls = "select *  from caja where idcaja in (" +
                   "select IdObjetoAsociado from EstadoActualObjeto where TipoObjetoAplicable=" + ((short)TipoObjetoEtapa.caja).ToString() +
                   " and IdEtapaProceso='" + etapa.IdEtapaProcesoPadre +
                   "' and EstadoProceso in (" + EstadosFactibles + ")" +
                   ") and idcaja not in (" +
                   "select IdObjetoAsociado from EstadoActualObjeto where TipoObjetoAplicable= " + TipoCaja.ToString() +
                   " and EstadoProceso in (" + EstadosEnProceso + ") and IdEtapaProceso ='" + etapa.IdEtapaProceso + "'" +
                   ") and IdProyecto = '" + IdProyecto + "' and IdLote=" + IdLote.ToString() + " order by codigointerno";

                ControlUtil.log.FileLog.Log(sqls);
                cajas = db.Database.SqlQuery<Caja>(sqls, new SqlParameter("", "")).ToList();
            }

            db = null;
            return cajas;
        }


        public static List<Caja> CajasEnProceso(string IdEtapa, string IdProyecto, string IdTipoLote)
        {
            //ControlUtil.log.FileLog.Log("CajasEnProceso");
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            List<Caja> cajas = new List<Caja>();


            string sqls = "select *  from caja where idcaja in (" +
                    "select IdObjetoAsociado from EstadoActualObjeto where TipoObjetoAplicable=" + ((short)TipoObjetoEtapa.caja).ToString() +
                    " and IdEtapaProceso='" + IdEtapa + "' and EstadoProceso=" + ((short)EstadoProcesamiento.en_proceso).ToString() +
                    ") and IdProyecto = '"+IdProyecto+ "' and IdLote in (select IdLote from Lote where IdTipoLote = '" + IdTipoLote + "') order by codigointerno";

            //ControlUtil.log.FileLog.Log(sqls);
            cajas = db.Database.SqlQuery<Caja>(sqls, new SqlParameter("", "")).ToList();

            db = null;
            return cajas;
        }

      public static List<Caja> CajasEnProcesoEmpleado(string IdEtapa, string IdProyecto, string IdEmpleado)
        {
            //ControlUtil.log.FileLog.Log("CajasEnProceso");
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            List<Caja> cajas = new List<Caja>();


            string sqls = $@"select * from caja where IdCaja in (
                            select idobjetoasociado from estadoactualobjeto where EstadoProceso in (100, 110) 
                            and idempleado = '{IdEmpleado}' and IdEtapaProceso = '{IdEtapa}'
                            ) and idproyecto = '{IdProyecto}'";

            ControlUtil.log.FileLog.Log(sqls);

            //ControlUtil.log.FileLog.Log(sqls);
            cajas = db.Database.SqlQuery<Caja>(sqls, new SqlParameter("", "")).ToList();

            db = null;
            return cajas;
        }


        public static List<EstadoActualObjeto> EmpleadosCajasEnProceso(string IdEtapa)
        {
            
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            List<EstadoActualObjeto> estados = new List<EstadoActualObjeto>();


            string sqls = "select * from EstadoActualObjeto where IdEtapaProceso='" + IdEtapa + "' and idobjetoasociado in ( select idcaja  from caja where idcaja in (" +
                    "select IdObjetoAsociado from EstadoActualObjeto where TipoObjetoAplicable=" + ((short)TipoObjetoEtapa.caja).ToString() +
                    " and IdEtapaProceso='" + IdEtapa + "' and EstadoProceso=" + ((short)EstadoProcesamiento.en_proceso).ToString() +
                    "))";

            estados = db.Database.SqlQuery<EstadoActualObjeto>(sqls, new SqlParameter("", "")).ToList();

            db = null;
            return estados;
        }

        public static List<Caja> CajasFinalizadas(string IdEtapa, string IdProyecto, string IdTipoLote)
        {
            //ControlUtil.log.FileLog.Log("CajasFinalizadas");
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            List<Caja> cajas = new List<Caja>();


            string sqls = "select *  from caja where idcaja in (" +
                    "select IdObjetoAsociado from EstadoActualObjeto where TipoObjetoAplicable=" + ((short)TipoObjetoEtapa.caja).ToString() +
                    " and IdEtapaProceso='" + IdEtapa + "' and EstadoProceso=" + ((short)EstadoProcesamiento.cerrado).ToString() +
                    ") and IdProyecto = '"+IdProyecto+ "' and IdLote in (select IdLote from Lote where IdTipoLote = '" + IdTipoLote + "') order by codigointerno";

            //ControlUtil.log.FileLog.Log(sqls);
            cajas = db.Database.SqlQuery<Caja>(sqls, new SqlParameter("", "")).ToList();

            db = null;
            return cajas;
        }


        public static StringDictionary listaErroresCajas(List<Caja> cajas_error)
        {
            StringDictionary listaErrores = new StringDictionary();
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            string sqls;

            foreach (Caja c in cajas_error)
            {
                sqls = "select top 1 *  from LogProcesoAgente where IdCaja=" + c.IdCaja.ToString() + " order by IdLogProcesoAgente desc";
                LogProcesoAgente log = db.Database.SqlQuery<LogProcesoAgente>(sqls, new SqlParameter("", "")).SingleOrDefault();
                if (log != null)
                {
                    if (!listaErrores.ContainsKey(c.IdCaja.ToString()))
                    {
                        StringBuilder sb = new StringBuilder();
                        foreach (string s in log.Bitacora.Split('\r').ToList())
                        {
                            string tmp = s.TrimEnd().TrimStart();
                            if (tmp != "")
                            {
                                try
                                {
                                    if (tmp.Split('\t')[2] == "10")
                                    {
                                        sb.Append(tmp.Split('\t')[1] + "<br/>");
                                    }
                                }
                                catch (Exception ex)
                                {

                                }
                            }

                        }
                        listaErrores.Add(c.IdCaja.ToString(), sb.ToString());
                    }
                }
            }


            return listaErrores;
        }


        public static List<Caja> CajasConError(string IdEtapa, string IdProyecto, string IdTipoLote)
        {
            //ControlUtil.log.FileLog.Log("CajasConError");

            ARGUZCTLEntities db = new ARGUZCTLEntities();
            List<Caja> cajas = new List<Caja>();
            EtapaProceso etapa = CacheEtapas.Find(x => x.IdEtapaProceso == IdEtapa);

            string sqls = "select *  from caja where idcaja in (" +
                   "select IdObjetoAsociado from EstadoActualObjeto where TipoObjetoAplicable=" + ((short)TipoObjetoEtapa.caja).ToString() +
                   " and IdEtapaProceso='" + IdEtapa + "' and EstadoProceso=" + ((short)EstadoProcesamiento.error).ToString() +
                   ") and IdProyecto = '"+IdProyecto+ "' and IdLote in (select IdLote from Lote where IdTipoLote = '" + IdTipoLote + "') order by codigointerno";

            //ControlUtil.log.FileLog.Log(sqls);
            cajas = db.Database.SqlQuery<Caja>(sqls, new SqlParameter("", "")).ToList();

            db = null;
            return cajas;
        }


        #region Listado de Cajas Paginado

        public static bool CajaFactibleEstado(string IdEtapa, string IdProyecto,  string Codigo)
        {
            ValidaCache();
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            List<Caja> cajas = new List<Caja>();
            EtapaProceso etapa = CacheEtapas.Find(x => x.IdEtapaProceso == IdEtapa);
            short TipoCaja = (short)TipoObjetoEtapa.caja;
            string EstadosEnProceso = ((short)EstadoProcesamiento.en_proceso).ToString() + "," + ((short)EstadoProcesamiento.error).ToString() + "," + ((short)EstadoProcesamiento.cerrado).ToString();
            string EstadosFactibles = ((short)EstadoProcesamiento.cerrado).ToString() + "," + ((short)EstadoProcesamiento.proceso_paralelo).ToString();
            //ControlUtil.log.FileLog.Log("CajasFactiblesP");

            if (etapa.IdEtapaProcesoPadre != null)
            {
                string sqls;


                sqls = "select  *  from caja where codigointerno='" +  Codigo + "' and idcaja in (" +
                   "select IdObjetoAsociado from EstadoActualObjeto where TipoObjetoAplicable=" + ((short)TipoObjetoEtapa.caja).ToString() +
                   " and IdEtapaProceso='" + etapa.IdEtapaProcesoPadre +
                   "' and EstadoProceso in (" + EstadosFactibles + ")" +
                   ") and idcaja not in (" +
                   "select IdObjetoAsociado from EstadoActualObjeto where TipoObjetoAplicable= " + TipoCaja.ToString() +
                   " and EstadoProceso in (" + EstadosEnProceso + ") and IdEtapaProceso ='" + etapa.IdEtapaProceso + "'" +
                   ") and IdProyecto = '" + IdProyecto + "'";

                ControlUtil.log.FileLog.Log("::" + sqls + "::");
                cajas = db.Database.SqlQuery<Caja>(sqls, new SqlParameter("", "")).ToList();
            }

            db = null;

            if (cajas.Count > 0)
            {
                return true;
            }
            else {
                return false;
            }
        }
        

        public static List<Caja> CajasFactiblesPaging(string IdEtapa, int skip, int pageSize, string IdProyecto, string IdTipoLote, int IdLote, string itemcode="")
        {
            FileLog.Log("CajasFactiblesPaging");
            ValidaCache();
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            List<Caja> cajas = new List<Caja>();
            EtapaProceso etapa = CacheEtapas.Find(x => x.IdEtapaProceso == IdEtapa);
            short TipoCaja = (short)TipoObjetoEtapa.caja;
            string EstadosEnProceso = ((short)EstadoProcesamiento.en_proceso).ToString() + "," + ((short)EstadoProcesamiento.error).ToString() + "," + ((short)EstadoProcesamiento.cerrado).ToString();
            string EstadosFactibles = ((short)EstadoProcesamiento.cerrado).ToString() + "," + ((short)EstadoProcesamiento.proceso_paralelo).ToString();
            //ControlUtil.log.FileLog.Log("CajasFactiblesP");

            if (etapa.IdEtapaProcesoPadre != null)
            {
                string sqls;
                string filtroLote = IdLote==0? "" : " and (IdLote=" + IdLote.ToString() + ") ";
                string filtercode = itemcode == "" ? "" : $" (codigointerno like '%{itemcode}%') and ";

                sqls = "select ROW_NUMBER() OVER (Order by  IdCaja) as RowNumber, *  from caja where " + filtercode + " idcaja in (" +
                   "select IdObjetoAsociado from EstadoActualObjeto where TipoObjetoAplicable=" + ((short)TipoObjetoEtapa.caja).ToString() +
                   " and IdEtapaProceso='" + etapa.IdEtapaProcesoPadre +
                   "' and EstadoProceso in (" + EstadosFactibles + ")" +
                   ") and idcaja not in (" +
                   "select IdObjetoAsociado from EstadoActualObjeto where TipoObjetoAplicable= " + TipoCaja.ToString() +
                   " and EstadoProceso in (" + EstadosEnProceso + ") and IdEtapaProceso ='" + etapa.IdEtapaProceso + "'" +
                   ") and IdProyecto = '"+IdProyecto+ "' and IdLote in (select IdLote from Lote where IdTipoLote = '" + IdTipoLote + "'" + filtroLote +  ") order by codigointerno OFFSET " + skip + " ROWS FETCH NEXT " + pageSize + " ROWS ONLY";


                ControlUtil.log.FileLog.Log("::" + sqls + "::"); 
                cajas = db.Database.SqlQuery<Caja>(sqls, new SqlParameter("", "")).ToList();
            }

            db = null;
            return cajas;
        }
        public static List<Caja> CajasEnProcesoPaging(string IdEtapa, int skip, int pageSize, string IdProyecto, string IdTipoLote, int IdLote, string itemcode = "")
        {
            //ControlUtil.log.FileLog.Log("CajasEnProceso");
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            List<Caja> cajas = new List<Caja>();
            string filtroLote = IdLote == 0 ? "" : " and (IdLote=" + IdLote.ToString() + ") ";
            string filtercode = itemcode == "" ? "" : $" (codigointerno like '%{itemcode}%') and ";

            string sqls = "select ROW_NUMBER() OVER (Order by IdCaja) as RowNumber, *  from caja where " + filtercode + " idcaja in (" +
                    "select IdObjetoAsociado from EstadoActualObjeto where TipoObjetoAplicable=" + ((short)TipoObjetoEtapa.caja).ToString() +
                    " and IdEtapaProceso='" + IdEtapa + "' and EstadoProceso=" + ((short)EstadoProcesamiento.en_proceso).ToString() +
                    ") and IdProyecto = '" + IdProyecto + "' and IdLote in (select IdLote from Lote where IdTipoLote = '" + IdTipoLote + "'" + filtroLote + ") order by codigointerno OFFSET " + skip + " ROWS FETCH NEXT " + pageSize + " ROWS ONLY";

            ControlUtil.log.FileLog.Log(sqls);
            cajas = db.Database.SqlQuery<Caja>(sqls, new SqlParameter("", "")).ToList();

            db = null;
            return cajas;
        }
        public static List<Caja> CajasConErrorPaging(string IdEtapa, int skip, int pageSize, string IdProyecto, string IdTipoLote, int IdLote, string itemcode = "")
        {
            //ControlUtil.log.FileLog.Log("CajasConError");

            ARGUZCTLEntities db = new ARGUZCTLEntities();
            List<Caja> cajas = new List<Caja>();
            EtapaProceso etapa = CacheEtapas.Find(x => x.IdEtapaProceso == IdEtapa);
            string filtroLote = IdLote == 0 ? "" : " and (IdLote=" + IdLote.ToString() + ") ";
            string filtercode = itemcode == "" ? "" : $" (codigointerno like '%{itemcode}%') and ";

            string sqls = "select ROW_NUMBER() OVER (Order by IdCaja) as RowNumber, *  from caja where " + filtercode  + " idcaja in (" +
                   "select IdObjetoAsociado from EstadoActualObjeto where TipoObjetoAplicable=" + ((short)TipoObjetoEtapa.caja).ToString() +
                   " and IdEtapaProceso='" + IdEtapa + "' and EstadoProceso=" + ((short)EstadoProcesamiento.error).ToString() +
                   ") and IdProyecto ='" + IdProyecto + "' and IdLote in (select IdLote from Lote where IdTipoLote = '" + IdTipoLote + "'" + filtroLote + ") order by codigointerno OFFSET " + skip + " ROWS FETCH NEXT " + pageSize + " ROWS ONLY";

            ControlUtil.log.FileLog.Log(sqls);
            cajas = db.Database.SqlQuery<Caja>(sqls, new SqlParameter("", "")).ToList();
            FileLog.Log($"cjs={cajas.Count}");
            db = null;
            return cajas;
        }
        public static List<Caja> CajasFinalizadasPaging(string IdEtapa, int skip, int pageSize, string IdProyecto, string IdTipoLote, int IdLote, string itemcode = "")
        {
            //ControlUtil.log.FileLog.Log("CajasFinalizadas");
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            List<Caja> cajas = new List<Caja>();
            string filtroLote = IdLote == 0 ? "" : " and (IdLote=" + IdLote.ToString() + ") ";
            string filtercode = itemcode == "" ? "" : $" (codigointerno like '%{itemcode}%') and ";

            string sqls = "select ROW_NUMBER() OVER (Order by IdCaja), *  from caja where " + filtercode + " idcaja in (" +
                    "select IdObjetoAsociado from EstadoActualObjeto where TipoObjetoAplicable=" + ((short)TipoObjetoEtapa.caja).ToString() +
                    " and IdEtapaProceso='" + IdEtapa + "' and EstadoProceso=" + ((short)EstadoProcesamiento.cerrado).ToString() +
                    ") and IdProyecto = '"+IdProyecto+ "' and IdLote in (select IdLote from Lote where IdTipoLote = '" + IdTipoLote + "'" + filtroLote + ") order by codigointerno OFFSET " + skip + " ROWS FETCH NEXT " + pageSize + " ROWS ONLY";

            ControlUtil.log.FileLog.Log(sqls);
            cajas = db.Database.SqlQuery<Caja>(sqls, new SqlParameter("", "")).ToList();

            db = null;
            return cajas;
        }

        public static int CajasFactiblesCount(string IdEtapa, string IdProyecto, string IdTipoLote, int IdLote, string itemcode="")
        {
            ValidaCache();
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            int total = 0;
            EtapaProceso etapa = CacheEtapas.Find(x => x.IdEtapaProceso == IdEtapa);
            short TipoCaja = (short)TipoObjetoEtapa.caja;
            string EstadosEnProceso = ((short)EstadoProcesamiento.en_proceso).ToString() + "," + ((short)EstadoProcesamiento.error).ToString() + "," + ((short)EstadoProcesamiento.cerrado).ToString();
            string EstadosFactibles = ((short)EstadoProcesamiento.cerrado).ToString() + "," + ((short)EstadoProcesamiento.proceso_paralelo).ToString();
            string filtercode = itemcode == "" ? "" : $" (codigointerno like '%{itemcode}%') and ";

            //ControlUtil.log.FileLog.Log("CajasFactibles");

            if (etapa.IdEtapaProcesoPadre != null)
            {
                string sqls;
                string filtroLote = IdLote == 0 ? "" : " and (IdLote=" + IdLote.ToString() + ") ";


                sqls = "select COUNT(*) OVER () as Total from caja  where " + filtercode + " idcaja in (" +
                   "select IdObjetoAsociado from EstadoActualObjeto where TipoObjetoAplicable=" + ((short)TipoObjetoEtapa.caja).ToString() +
                   " and IdEtapaProceso='" + etapa.IdEtapaProcesoPadre +
                   "' and EstadoProceso in (" + EstadosFactibles + ")" +
                   ") and idcaja not in (" +
                   "select IdObjetoAsociado from EstadoActualObjeto where TipoObjetoAplicable= " + TipoCaja.ToString() +
                   " and EstadoProceso in (" + EstadosEnProceso + ") and IdEtapaProceso ='" + etapa.IdEtapaProceso + "'" +
                   ") and IdProyecto = '"+IdProyecto+ "' and IdLote in (select IdLote from Lote where IdTipoLote = '" + IdTipoLote + "'" + filtroLote.ToString() + ") order by codigointerno";

                ControlUtil.log.FileLog.Log(sqls);
                total = db.Database.SqlQuery<int>(sqls, new SqlParameter("", "")).FirstOrDefault();
            }

            db = null;
            return total;
        }
        public static int CajasEnProcesoCount(string IdEtapa, string IdProyecto, string IdTipoLote, int IdLote, string itemcode="")
        {
            //ControlUtil.log.FileLog.Log("CajasEnProceso");
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            int total = 0;

            string filtroLote = IdLote == 0 ? "" : " and (IdLote=" + IdLote.ToString() + ") ";
            string filtercode = itemcode == "" ? "" : $" (codigointerno like '%{itemcode}%') and ";

            string sqls = "select COUNT(*) OVER () as Total from caja where " + filtercode + " idcaja in (" +
                    "select IdObjetoAsociado from EstadoActualObjeto where TipoObjetoAplicable=" + ((short)TipoObjetoEtapa.caja).ToString() +
                    " and IdEtapaProceso='" + IdEtapa + "' and EstadoProceso=" + ((short)EstadoProcesamiento.en_proceso).ToString() +
                    ") and IdProyecto = '"+IdProyecto+ "' and IdLote in (select IdLote from Lote where IdTipoLote = '" + IdTipoLote + "'" + filtroLote + ")  order by codigointerno";

            ControlUtil.log.FileLog.Log(sqls);
            total = db.Database.SqlQuery<int>(sqls, new SqlParameter("", "")).FirstOrDefault();

            db = null;
            return total;
        }
        public static int CajasConErrorCount(string IdEtapa, string IdProyecto, string IdTipoLote, int IdLote, string itemcode="")
        {
            //ControlUtil.log.FileLog.Log("CajasConError");

            ARGUZCTLEntities db = new ARGUZCTLEntities();
            int total = 0;
            EtapaProceso etapa = CacheEtapas.Find(x => x.IdEtapaProceso == IdEtapa);

            string filtroLote = IdLote == 0 ? "" : " and (IdLote=" + IdLote.ToString() + ") ";
            string filtercode = itemcode == "" ? "" : $" (codigointerno like '%{itemcode}%') and ";

            string sqls = "select COUNT(*) OVER () as Total from caja where " + filtercode + " idcaja in (" +
                   "select IdObjetoAsociado from EstadoActualObjeto where TipoObjetoAplicable=" + ((short)TipoObjetoEtapa.caja).ToString() +
                   " and IdEtapaProceso='" + IdEtapa + "' and EstadoProceso=" + ((short)EstadoProcesamiento.error).ToString() +
                   ") and IdProyecto = '"+IdProyecto+ "' and IdLote in (select IdLote from Lote where IdTipoLote = '" + IdTipoLote + "'" + filtroLote + ") order by codigointerno";

            ControlUtil.log.FileLog.Log(sqls);
            total = db.Database.SqlQuery<int>(sqls, new SqlParameter("", "")).FirstOrDefault();

            db = null;
            return total;
        }

        public static bool AsignaErrorProceso(int Idcaja, string IdEtapaProceso, string Errror, string IdEmpleado) {
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            string sqls = $@"update EstadoActualObjeto set EstadoProceso={(short)EstadoProcesamiento.error}
                    where IdObjetoAsociado={Idcaja} and IdEtapaProceso='{IdEtapaProceso}' and IdEmpleado='{IdEmpleado}'" ;
            File.AppendAllText(@"c:\logs\t.txt", $"\r\n {sqls}");
            db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));

            sqls = $@"update HistorialProceso set EstadoProceso={(short)EstadoProcesamiento.error}
                    where IdObjetoAsociado={Idcaja} and IdEtapaProceso='{IdEtapaProceso}' and IdEmpleado='{IdEmpleado}'";

            File.AppendAllText(@"c:\logs\t.txt", $"\r\n {sqls}");
            db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));


            return true;
        }

        public static int CajasFinalizadasCount(string IdEtapa, string IdProyecto, string IdTipoLote, int IdLote, string itemcode="")
        {
            //ControlUtil.log.FileLog.Log("CajasFinalizadas");
            int total = 0;
            ARGUZCTLEntities db = new ARGUZCTLEntities();

            string filtroLote = IdLote == 0 ? "" : " and (IdLote=" + IdLote.ToString() + ") ";
            string filtercode = itemcode == "" ? "" : $" (codigointerno like '%{itemcode}%') and ";

            string sqls = "select COUNT(*) OVER () As Total  from caja where " + filtercode  + " idcaja in (" +
                    "select IdObjetoAsociado from EstadoActualObjeto where TipoObjetoAplicable=" + ((short)TipoObjetoEtapa.caja).ToString() +
                    " and IdEtapaProceso='" + IdEtapa + "' and EstadoProceso=" + ((short)EstadoProcesamiento.cerrado).ToString() +
                    ") and IdProyecto = '"+IdProyecto+ "' and IdLote in (select IdLote from Lote where IdTipoLote = '" + IdTipoLote + "'" + filtroLote + ") order by codigointerno";

            ControlUtil.log.FileLog.Log(sqls);
            total = db.Database.SqlQuery<int>(sqls, new SqlParameter("", "")).FirstOrDefault();

            db = null;
            return total;
        }

        #endregion

        #endregion


        #region control cajas


        public static AsignacionPlugin AsignarCajaPlugin(int IdCaja, string CodigoInterno, string empleado, string supervisor, string IdEtapaProceso, bool bypass)
        {
            FileLog.Log("++++++");
            AsignacionPlugin asignacion = new AsignacionPlugin();

            EstadoAsignacion estado = EstadoAsignacion.asignada;
            ValidaCache();
            ARGUZCTLEntities db = new ARGUZCTLEntities();

            Caja c = (from o in db.Caja where o.IdCaja == IdCaja select o).First();
            EtapaProceso etapa = CacheEtapas.Find(x => x.IdEtapaProceso == IdEtapaProceso);

            FileLog.Log("++++++");

            if (!bypass)
            {
                if (CodigoInterno != c.CodigoInterno)
                {
                    asignacion.Estado= EstadoAsignacion.caja_invalida;
                    return asignacion;
                }
            }


            FileLog.Log("++++++");


            Empleado emp = null;
            HistorialProceso hp = null;

            emp = (from o in db.Empleado where o.IdUnico == empleado || o.IdEmpleado == empleado select o).Take(1).SingleOrDefault();
            if (emp == null)
            {
                asignacion.Estado= EstadoAsignacion.empelado_inexistente;
                return asignacion;
            }

            string sqls = "select *  from HistorialProceso where IdEmpleado='" + emp.IdEmpleado + "' and FechaFinalizacion is null";
            hp = db.Database.SqlQuery<HistorialProceso>(sqls, new SqlParameter("", "")).Take(1).SingleOrDefault();
            if (!bypass)
            {
                if (hp != null)
                {
                    asignacion.Estado = EstadoAsignacion.empleado_actividad_actual;
                    return asignacion;
                }
            }

            int Asignado = 0;
            if (etapa.Paralela)
            {
                if (etapa.IdEtapaProcesoPadre != null)
                {
                    Asignado = EstableceEstadoObjetoPlugin((int)TipoObjetoEtapa.caja, c.IdCaja, etapa.IdEtapaProcesoPadre, EstadoProcesamiento.proceso_paralelo, false, emp.IdEmpleado);
                }
                Asignado = EstableceEstadoObjetoPlugin((int)TipoObjetoEtapa.caja, c.IdCaja, IdEtapaProceso, EstadoProcesamiento.en_proceso, false, emp.IdEmpleado);
            }
            else
            {
                Asignado = EstableceEstadoObjetoPlugin((int)TipoObjetoEtapa.caja, c.IdCaja, IdEtapaProceso, EstadoProcesamiento.en_proceso, true, emp.IdEmpleado);
            }

            if (Asignado==0)
            {
                asignacion.Estado = EstadoAsignacion.en_uso;
                return asignacion;
            }

            

            sqls = "select top 1 *  from HistorialProceso where IdEmpleado='" + emp.IdEmpleado + "' and FechaFinalizacion is null and IdEtapaProceso='" + IdEtapaProceso + "' and IdObjetoAsociado=" + c.IdCaja.ToString();
            FileLog.Log(sqls);

            hp = db.Database.SqlQuery<HistorialProceso>(sqls, new SqlParameter("", "")).SingleOrDefault();
            FileLog.Log(sqls);
            if (hp == null)
            {
                hp = new HistorialProceso();
                hp.IdProyecto = c.IdProyecto;
                hp.IdSitioLaboral = c.IdSitioLaboral;
                hp.IdEmpleado = emp.IdEmpleado;
                hp.IdEtapaProceso = IdEtapaProceso;
                hp.FechaRegistro = DateTime.Now;
                hp.FechaInicio = DateTime.Now;
                hp.TipoObjetoAplicable = (short)TipoObjetoEtapa.caja;
                hp.IdObjetoAsociado = c.IdCaja;
                hp.IdEmpleadosAdicionales = "";
                db.HistorialProceso.Add(hp);
                db.SaveChanges();
            }
            

            c.ProcesoFinalizado = false;
            c.FechaAsignacion = DateTime.Now;
            c.IdEmpleado = emp.IdEmpleado;
            db.SaveChanges();

            asignacion.IdEstadoActual = Asignado;
            asignacion.IdHistorialProceso = hp.IdHistorialProceso;
            asignacion.Estado = EstadoAsignacion.asignada;

            db = null;
            return asignacion;
        }


        public static EstadoAsignacion AsignarCaja(int IdCaja, string CodigoInterno, string empleado,  string IdEtapaProceso, bool bypass)
        {
           


            EstadoAsignacion estado = EstadoAsignacion.asignada;
            ValidaCache();
            ARGUZCTLEntities db = new ARGUZCTLEntities();

            Caja c = (from o in db.Caja where o.IdCaja == IdCaja select o).First();
            EtapaProceso etapa = CacheEtapas.Find(x => x.IdEtapaProceso == IdEtapaProceso);

            

            if (!bypass) {
                if (CodigoInterno != c.CodigoInterno)
                {
                    return EstadoAsignacion.caja_invalida;
                }
            }
            

 

            Empleado emp = null;
            HistorialProceso hp = null;

            emp = (from o in db.Empleado where o.IdUnico == empleado || o.IdEmpleado==empleado select o).Take(1).SingleOrDefault();
            if (emp == null)
            {
                return EstadoAsignacion.empelado_inexistente;
            }

            string sqls = "select *  from HistorialProceso where IdEmpleado='" + emp.IdEmpleado + "' and FechaFinalizacion is null";
            hp = db.Database.SqlQuery<HistorialProceso>(sqls, new SqlParameter("", "")).Take(1).SingleOrDefault();
            if (!bypass) {
                if (hp != null)
                {
                    return EstadoAsignacion.empleado_actividad_actual;
                }
            }

            bool Asignado = false;
            if (etapa.Paralela)
            {
                if (etapa.IdEtapaProcesoPadre != null)
                {
                    Asignado=EstableceEstadoObjeto((int)TipoObjetoEtapa.caja, c.IdCaja, etapa.IdEtapaProcesoPadre, EstadoProcesamiento.proceso_paralelo, false, emp.IdEmpleado);
                }
                Asignado = EstableceEstadoObjeto((int)TipoObjetoEtapa.caja, c.IdCaja, IdEtapaProceso, EstadoProcesamiento.en_proceso, false, emp.IdEmpleado);
            }
            else
            {
                Asignado = EstableceEstadoObjeto((int)TipoObjetoEtapa.caja, c.IdCaja, IdEtapaProceso, EstadoProcesamiento.en_proceso, true, emp.IdEmpleado);
            }

            if (!Asignado) {
                return EstadoAsignacion.en_uso;
            }
              
            sqls = "select top 1 *  from HistorialProceso where IdEmpleado='" + emp.IdEmpleado + "' and FechaFinalizacion is null and IdEtapaProceso='" + IdEtapaProceso + "' and IdObjetoAsociado=" + c.IdCaja.ToString() ;
            FileLog.Log(sqls);

            hp = db.Database.SqlQuery<HistorialProceso>(sqls, new SqlParameter("", "")).SingleOrDefault();
            FileLog.Log(sqls);
            if (hp == null) {
                hp = new HistorialProceso();
                hp.IdProyecto = c.IdProyecto;
                hp.IdSitioLaboral = c.IdSitioLaboral;
                hp.IdEmpleado = emp.IdEmpleado;
                hp.IdEtapaProceso = IdEtapaProceso;
                hp.FechaRegistro = DateTime.Now;
                hp.FechaInicio = DateTime.Now;
                hp.TipoObjetoAplicable = (short)TipoObjetoEtapa.caja;
                hp.IdObjetoAsociado = c.IdCaja;
                hp.IdEmpleadosAdicionales = "";
                db.HistorialProceso.Add(hp);
                db.SaveChanges();
            }


            c.ProcesoFinalizado = false;
            c.FechaAsignacion = DateTime.Now;
            c.IdEmpleado = emp.IdEmpleado;
            db.SaveChanges();

            db = null;
            return estado;
        }

        public static EstadoFinalizacion FinalizarCaja(long IdCaja, string caja,
            string empleado, string supervisor, string IdEtapaProceso, bool bypass=false) {


           

            ValidaCache();
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            string sqlu = "update expediente set ConteoArchivos=0 where ConteoArchivos is null";

            db.Database.ExecuteSqlCommand(sqlu, new SqlParameter("", ""));

            EstadoFinalizacion respuesta = EstadoFinalizacion.finalizado;


            Caja c = (from o in db.Caja where o.IdCaja == IdCaja select o).First();
            EtapaProceso etapa = CacheEtapas.Find(x => x.IdEtapaProceso == IdEtapaProceso);
            int TipoCaja = (int)TipoObjetoEtapa.caja;

            if (!bypass) {
                if (caja != c.CodigoInterno)
                {
                    return EstadoFinalizacion.caja_invalida;

                }
            }
          

            Empleado emp = null;
            HistorialProceso hp = null;

            emp = (from o in db.Empleado where o.IdUnico == empleado || o.IdEmpleado==empleado select o).Take(1).SingleOrDefault();
            if (emp == null)
            {
                return EstadoFinalizacion.empelado_inexistente;
            }

            List<HistorialProceso> historiales;
            historiales = db.HistorialProceso.Where(x => x.IdEmpleado == emp.IdEmpleado
             && x.IdObjetoAsociado == c.IdCaja
             && x.IdEtapaProceso == IdEtapaProceso).OrderByDescending(x=>x.IdHistorialProceso).ToList();

            if (historiales.Count == 0)
            {
                //NO hay historial para el empleado
                historiales = db.HistorialProceso.Where(x=>x.IdObjetoAsociado == c.IdCaja
                 && x.IdEtapaProceso == IdEtapaProceso).OrderByDescending(x => x.IdHistorialProceso).ToList();
                if (historiales.Count > 0) {

                    //Pero hay historial de otro empleado
                    return EstadoFinalizacion.caja_novalida_empleado;
                }
            }
            else {

                hp = historiales[0];
                //Hay varias entradas de historial para el empleado, debe dejarse la última
                if (historiales.Count > 1)
                {
                    string ids = "";
                    for (int i = 1; i < historiales.Count; i++)
                    {
                        //Remueve los de un rango de 24 horas
                        if (Math.Abs((hp.FechaRegistro - historiales[i].FechaRegistro).TotalMinutes) < 1440)
                        {
                            db.HistorialProceso.Remove(historiales[i]);
                            db.SaveChanges();
                        }
                        else {
                            if (historiales[i].FechaFinalizacion == null) {
                                ids += historiales[i].IdHistorialProceso.ToString() + ",";
                            }
                        }
                    }


                    //Si hay historiales previos sin cerrar los actualiza
                    ids = ids.TrimEnd(',');
                    if (ids != "") {
                        string sqls = $"update HistorialProceso set FechaFinalizacion=getdate() where IdHistorialProceso in ({ids})";
                        db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", "")); 
                    }

                    
                }
            }

            //string sql = $"select *  from HistorialProceso where IdEtapaProceso='{IdEtapaProceso}' and IdObjetoAsociado={c.IdCaja} and FechaFinalizacion is null order by FechaInicio desc";
            //FileLog.Log(sql);
            //historiales= db.Database.SqlQuery<HistorialProceso>(sql, new SqlParameter("", "")).ToList();
            //if (historiales.Count > 0)
            //{
            //    hp = historiales[0];
            //}
            //else {
                
            //    hp = (from o in db.HistorialProceso where o.IdEtapaProceso == IdEtapaProceso && o.IdObjetoAsociado == c.IdCaja orderby o.FechaInicio descending select o).Take(1).SingleOrDefault();
            //}

            
            if (hp == null) {
                hp = new HistorialProceso();
                hp.IdProyecto = c.IdProyecto;
                hp.IdSitioLaboral = c.IdSitioLaboral;
                hp.IdEmpleado = emp.IdEmpleado;
                hp.IdEtapaProceso = IdEtapaProceso;
                hp.FechaRegistro = DateTime.Now;
                hp.FechaInicio = DateTime.Now;
                hp.FechaFinalizacion = DateTime.Now;
                hp.TipoObjetoAplicable = (short)TipoObjetoEtapa.caja;
                hp.IdObjetoAsociado = c.IdCaja;
                hp.IdEmpleadosAdicionales = "";
                hp.EstadoProceso = (short)EstadoProcesamiento.cerrado;
                db.HistorialProceso.Add(hp);
                db.SaveChanges();
            }

            if (hp.IdEmpleado != emp.IdEmpleado)
            {
                return EstadoFinalizacion.caja_novalida_empleado;
            }
            else
            {
                hp = db.HistorialProceso.Find(hp.IdHistorialProceso);
                hp.FechaFinalizacion = DateTime.Now;
                hp.IdEmpleadosAdicionales = "-";
                db.SaveChanges();

                int expcount = 0;
                try
                {
                    expcount= db.Expediente.Where(x => x.IdCaja == c.IdCaja).Count();
                }
                catch (Exception ex )
                {

                    expcount = 0;
                }

                int pagecount = 0;
                try
                {
                    pagecount=(int)db.Expediente.Where(x => x.IdCaja == c.IdCaja).Sum(p => p.ConteoArchivos);
                }
                catch (Exception ex)
                {

                    pagecount = 0;
                }
                   

                c.ExpedientesFisicos = expcount;
                c.ConteoExpedientes = expcount;
                if (pagecount > 0) {
                    c.CantidadArchivos = pagecount;
                }
                c.ProcesoFinalizado = true;
                c.IdEtapaProceso = IdEtapaProceso;
                c.FechaAsignacion = DateTime.Now;
                c.IdEmpleado = null;
                db.SaveChanges();


                EstableceEstadoObjeto(TipoCaja, c.IdCaja, IdEtapaProceso, EstadoProcesamiento.cerrado, false, emp.IdEmpleado);

                //LOcaliza etapas hermanas
                List<EtapaProceso> etapas = (from o in db.EtapaProceso
                                             where o.IdEtapaProcesoPadre == etapa.IdEtapaProcesoPadre && o.Elminada ==false
                                             select o).ToList();

                FileLog.Log(etapas.Count.ToString() + "=ecaou");
                Boolean paraleloFinalizado = true;
                foreach (EtapaProceso ep in etapas)
                {
                    EstadoActualObjeto eactual = (from o in db.EstadoActualObjeto
                                                  where o.TipoObjetoAplicable == TipoCaja && o.IdObjetoAsociado == c.IdCaja
                  && o.IdEtapaProceso == ep.IdEtapaProceso && o.EstadoProceso == (short)EstadoProcesamiento.cerrado
                                                  select o).Take(1).SingleOrDefault();

                    if (eactual == null)
                    {
                        paraleloFinalizado = false;
                        break;
                    }
                
                }


                
                EstableceEstadoObjeto(TipoCaja, c.IdCaja, IdEtapaProceso, EstadoProcesamiento.cerrado, false, emp.IdEmpleado);


                etapas = (from o in db.EtapaProceso where o.Elminada== false && o.Estado == (short)TipoEtapa.fin && o.IdEtapaProcesoPadre == IdEtapaProceso select o).ToList();

                if (etapas.Count > 0) {
                    FileLog.Log(etapas.Count.ToString() + "=Nuevo h");
                    foreach (EtapaProceso ep in etapas) {
                        hp = new HistorialProceso();
                        hp.IdProyecto = c.IdProyecto;
                        hp.IdSitioLaboral = c.IdSitioLaboral;
                        hp.IdEmpleado = emp.IdEmpleado;
                        hp.IdEtapaProceso = ep.IdEtapaProceso;
                        hp.FechaRegistro = DateTime.Now;
                        hp.FechaInicio = DateTime.Now;
                        hp.FechaFinalizacion = DateTime.Now;
                        hp.TipoObjetoAplicable = (short)TipoObjetoEtapa.caja;
                        hp.IdObjetoAsociado = c.IdCaja;
                        hp.IdEmpleadosAdicionales = "";
                        hp.EstadoProceso = (short)EstadoProcesamiento.cerrado;
                        db.HistorialProceso.Add(hp);
                        db.SaveChanges();


                        EstableceEstadoObjeto(TipoCaja, c.IdCaja, ep.IdEtapaProceso, EstadoProcesamiento.cerrado, true, emp.IdEmpleado);
                    }
                }


                string sqls = "update Expediente set IdEtapaProceso='" + IdEtapaProceso + "' where IdCaja=" + c.IdCaja.ToString();
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));
            }

            VerificaProcesoQAObjeto(IdCaja, TipoObjetoEtapa.caja, IdEtapaProceso);

            db = null;
            return respuesta;
        }

        public static EstadoFinalizacion FinalizarCajaBypass(long IdCaja, string IdEtapaProceso)
        {


            ValidaCache();
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            string sqlu = "update expediente set ConteoArchivos=0 where ConteoArchivos is null";

            db.Database.ExecuteSqlCommand(sqlu, new SqlParameter("", ""));

            EstadoFinalizacion respuesta = EstadoFinalizacion.finalizado;


            Caja c = (from o in db.Caja where o.IdCaja == IdCaja select o).First();
            EtapaProceso etapa = CacheEtapas.Find(x => x.IdEtapaProceso == IdEtapaProceso);
            int TipoCaja = (int)TipoObjetoEtapa.caja;
            Empleado emp = null;

            FileLog.Log($"Etapa {etapa.IdEtapaProceso} {etapa.Etapa}");

            List<HistorialProceso> historiales;
         
          

            historiales = db.HistorialProceso.Where(x => x.IdObjetoAsociado == c.IdCaja
               && x.IdEtapaProceso == IdEtapaProceso).OrderByDescending(x => x.IdHistorialProceso).ToList();
            bool primera = true;
            foreach (HistorialProceso hp in historiales) {
                
                if (hp.FechaFinalizacion == null) {
                    if (primera)
                    {
                        FileLog.Log($"Emp {hp.IdEmpleado}");
                        emp = db.Empleado.Find(hp.IdEmpleado);
                        FileLog.Log($"Emp {emp.Nombre}");
                        primera = false;
                    }
                    hp.FechaFinalizacion = DateTime.Now;
                    hp.IdEmpleadosAdicionales = "-";
                    db.SaveChanges();
                }
            }




            if (emp != null)
            {


                int expcount = 0;
                try
                {
                    expcount = db.Expediente.Where(x => x.IdCaja == c.IdCaja).Count();
                }
                catch (Exception ex)
                {

                    expcount = 0;
                }

                int pagecount = 0;
                try
                {
                    pagecount = (int)db.Expediente.Where(x => x.IdCaja == c.IdCaja).Sum(p => p.ConteoArchivos);
                }
                catch (Exception ex)
                {

                    pagecount = 0;
                }


                c.ExpedientesFisicos = expcount;
                c.ConteoExpedientes = expcount;
                if (pagecount > 0)
                {
                    c.CantidadArchivos = pagecount;
                }
                c.ProcesoFinalizado = true;
                c.IdEtapaProceso = IdEtapaProceso;
                c.FechaAsignacion = DateTime.Now;
                c.IdEmpleado = null;
                db.SaveChanges();

                FileLog.Log($"Fin de caja actualizada");

                EstableceEstadoObjeto(TipoCaja, c.IdCaja, IdEtapaProceso, EstadoProcesamiento.cerrado, false, emp.IdEmpleado);
                
                //LOcaliza etapas hermanas
                List<EtapaProceso> etapas = (from o in db.EtapaProceso
                                             where o.IdEtapaProcesoPadre == etapa.IdEtapaProcesoPadre && o.Elminada ==false
                                             select o).ToList();


                FileLog.Log(etapas.Count.ToString() + "=ecaou");
                Boolean paraleloFinalizado = true;
                foreach (EtapaProceso ep in etapas)
                {
                    EstadoActualObjeto eactual = (from o in db.EstadoActualObjeto
                                                  where o.TipoObjetoAplicable == TipoCaja && o.IdObjetoAsociado == c.IdCaja
                  && o.IdEtapaProceso == ep.IdEtapaProceso && o.EstadoProceso == (short)EstadoProcesamiento.cerrado
                                                  select o).Take(1).SingleOrDefault();

                    if (eactual == null)
                    {
                        paraleloFinalizado = false;
                        break;
                    }

                }



                EstableceEstadoObjeto(TipoCaja, c.IdCaja, IdEtapaProceso, EstadoProcesamiento.cerrado, false, emp.IdEmpleado);

                //revisa las etapas para determinar si el siguiente hijo es el punto final
                etapas = (from o in db.EtapaProceso where o.Elminada==false && o.Estado == (short)TipoEtapa.fin && o.IdEtapaProcesoPadre == IdEtapaProceso select o).ToList();

                if (etapas.Count > 0)
                {
                    FileLog.Log(etapas.Count.ToString() + "=Nuevo h");
                    foreach (EtapaProceso ep in etapas)
                    {
                        HistorialProceso hp = new HistorialProceso();
                        hp.IdProyecto = c.IdProyecto;
                        hp.IdSitioLaboral = c.IdSitioLaboral;
                        hp.IdEmpleado = emp.IdEmpleado;
                        hp.IdEtapaProceso = ep.IdEtapaProceso;
                        hp.FechaRegistro = DateTime.Now;
                        hp.FechaInicio = DateTime.Now;
                        hp.FechaFinalizacion = DateTime.Now;
                        hp.TipoObjetoAplicable = (short)TipoObjetoEtapa.caja;
                        hp.IdObjetoAsociado = c.IdCaja;
                        hp.IdEmpleadosAdicionales = "";
                        hp.EstadoProceso = (short)EstadoProcesamiento.cerrado;
                        db.HistorialProceso.Add(hp);
                        db.SaveChanges();


                        EstableceEstadoObjeto(TipoCaja, c.IdCaja, ep.IdEtapaProceso, EstadoProcesamiento.cerrado, true, emp.IdEmpleado);
                    }
                }


                string sqls = "update Expediente set IdEtapaProceso='" + IdEtapaProceso + "' where IdCaja=" + c.IdCaja.ToString();
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));

                VerificaProcesoQAObjeto(IdCaja, TipoObjetoEtapa.caja, IdEtapaProceso);


            }
            else {
                respuesta = EstadoFinalizacion.empelado_inexistente;
            }


            db = null;
            return respuesta;
        }

        public static EstadoFinalizacion FinalizarCajaPorExpediente(int idExpediente, string empleado)
        {

            FileLog.Log($@"Finalizando por expediente");

            ValidaCache();
            ARGUZCTLEntities db = new ARGUZCTLEntities();

            EstadoFinalizacion respuesta = EstadoFinalizacion.finalizado;

            Expediente exp = db.Expediente.Find(idExpediente);
             
            Caja c = (from o in db.Caja where o.IdCaja == exp.IdCaja select o).First();
            string IdEtapaProceso = c.IdEtapaProceso;
            EtapaProceso etapa = CacheEtapas.Find(x => x.IdEtapaProceso == c.IdEtapaProceso);
            int TipoCaja = (int)TipoObjetoEtapa.caja;

            FileLog.Log($@"Etapa  {etapa.Etapa} " );

            Empleado emp = null;
            HistorialProceso hp = null;

            emp = (from o in db.Empleado where o.IdUnico == empleado select o).SingleOrDefault();


            FileLog.Log($@"Emp {emp.Nombre} ");


            List<HistorialProceso> historiales = (from o in db.HistorialProceso where o.IdEtapaProceso == IdEtapaProceso && o.IdObjetoAsociado == c.IdCaja orderby o.FechaInicio descending select o).ToList();
            if (historiales.Count > 1) {
                for (int i = 1; i < historiales.Count; i++) {
                    db.HistorialProceso.Remove(historiales[i]);
                    db.SaveChanges();
                }
            }


            hp = (from o in db.HistorialProceso where o.IdEtapaProceso == IdEtapaProceso && o.IdObjetoAsociado == c.IdCaja orderby o.FechaInicio descending select o).Take(1).SingleOrDefault();
            if (hp == null)
            {
                FileLog.Log($@"HP IS NULL ");
                hp = new HistorialProceso();
                hp.IdProyecto = c.IdProyecto;
                hp.IdSitioLaboral = c.IdSitioLaboral;
                hp.IdEmpleado = emp.IdEmpleado;
                hp.IdEtapaProceso = IdEtapaProceso;
                hp.FechaRegistro = DateTime.Now;
                hp.FechaInicio = DateTime.Now;
                hp.FechaFinalizacion = DateTime.Now;
                hp.TipoObjetoAplicable = (short)TipoObjetoEtapa.caja;
                hp.IdObjetoAsociado = c.IdCaja;
                hp.IdEmpleadosAdicionales = "";
                hp.EstadoProceso = (short)EstadoProcesamiento.cerrado;
                db.HistorialProceso.Add(hp);
                db.SaveChanges();
            }
            else {

                FileLog.Log($@"HP {hp.IdHistorialProceso}");
            }

       
                hp.FechaFinalizacion = DateTime.Now;
                db.SaveChanges();

            FileLog.Log($@">> {IdEtapaProceso}");

            c.ProcesoFinalizado = true;
                c.IdEtapaProceso = IdEtapaProceso;
                c.FechaAsignacion = DateTime.Now;
                c.IdEmpleado = null;
                db.SaveChanges();


                EstableceEstadoObjeto(TipoCaja, c.IdCaja, IdEtapaProceso, EstadoProcesamiento.cerrado, false, emp.IdEmpleado);

                List<EtapaProceso> etapas = (from o in db.EtapaProceso 
                                             where o.IdEtapaProcesoPadre == etapa.IdEtapaProcesoPadre && o.Elminada ==false 
                                             select o).ToList();
            List<EtapaProceso> etapashijas = new List<EtapaProceso>();
            List<EtapaProceso> etapashemanas = new List<EtapaProceso>();

            FileLog.Log($@"2>> {etapas.Count}");
            Boolean paraleloFinalizado = true;
                foreach (EtapaProceso ep in etapas)
                {

                FileLog.Log($@"3>> {ep.Etapa}");

                etapashemanas.Add(ep);
                etapashijas.AddRange((from o in db.EtapaProceso
                                      where o.IdEtapaProcesoPadre == ep.IdEtapaProceso && o.Elminada ==false
                                      select o).ToList());

                //adicona etapas faltantes
                hp = (from o in db.HistorialProceso where o.IdEtapaProceso == ep.IdEtapaProceso && o.IdObjetoAsociado == c.IdCaja orderby o.FechaInicio descending select o).Take(1).SingleOrDefault();
                if (hp == null)
                {
                    FileLog.Log($@"HP2 IS NULL ");
                    hp = new HistorialProceso();
                    hp.IdProyecto = c.IdProyecto;
                    hp.IdSitioLaboral = c.IdSitioLaboral;
                    hp.IdEmpleado = emp.IdEmpleado;
                    hp.IdEtapaProceso = ep.IdEtapaProceso;
                    hp.FechaRegistro = DateTime.Now;
                    hp.FechaInicio = DateTime.Now;
                    hp.FechaFinalizacion = DateTime.Now;
                    hp.TipoObjetoAplicable = (short)TipoObjetoEtapa.caja;
                    hp.IdObjetoAsociado = c.IdCaja;
                    hp.IdEmpleadosAdicionales = "";
                    hp.EstadoProceso = (short)EstadoProcesamiento.cerrado;
                    db.HistorialProceso.Add(hp);
                    db.SaveChanges();
                }
                else
                {

                    FileLog.Log($@"HP2 {hp.IdHistorialProceso}");
                }




                EstadoActualObjeto eactual = (from o in db.EstadoActualObjeto
                                                  where o.TipoObjetoAplicable == TipoCaja && o.IdObjetoAsociado == c.IdCaja
                  && o.IdEtapaProceso == ep.IdEtapaProceso && o.EstadoProceso == (short)EstadoProcesamiento.cerrado
                                                  select o).Take(1).SingleOrDefault();

                    if (eactual == null)
                    {
                        paraleloFinalizado = false;
                        break;
                    }

                }



                EstableceEstadoObjeto(TipoCaja, c.IdCaja, IdEtapaProceso, EstadoProcesamiento.cerrado, false, emp.IdEmpleado);


            etapas = etapashijas;

            

            FileLog.Log($@"4>> {etapas.Count}");
            if (etapas.Count > 0)
            {
                foreach (EtapaProceso ep in etapas)
                {
                    if (ep.Estado == (short)TipoEtapa.fin)
                    {
                        FileLog.Log($@"5>> {ep.Etapa}");
                        hp = new HistorialProceso();
                        hp.IdProyecto = c.IdProyecto;
                        hp.IdSitioLaboral = c.IdSitioLaboral;
                        hp.IdEmpleado = emp.IdEmpleado;
                        hp.IdEtapaProceso = ep.IdEtapaProceso;
                        hp.FechaRegistro = DateTime.Now;
                        hp.FechaInicio = DateTime.Now;
                        hp.FechaFinalizacion = DateTime.Now;
                        hp.TipoObjetoAplicable = (short)TipoObjetoEtapa.caja;
                        hp.IdObjetoAsociado = c.IdCaja;
                        hp.IdEmpleadosAdicionales = "";
                        hp.EstadoProceso = (short)EstadoProcesamiento.cerrado;
                        db.HistorialProceso.Add(hp);
                        db.SaveChanges();
                    }
                   }
            }


            foreach (EtapaProceso ep in etapashemanas) {
                if (etapashijas.Where(x => x.IdEtapaProcesoPadre == ep.IdEtapaProceso).Count()>0) {

                    FileLog.Log($@"Estado>> {ep.Etapa + ":" + ep.IdEtapaProceso}");
                    EstableceEstadoObjeto(TipoCaja, c.IdCaja, ep.IdEtapaProceso, EstadoProcesamiento.proceso_paralelo, true, emp.IdEmpleado);
                    break;
                }
            }





            //etapas = (from o in db.EtapaProceso where o.Estado == (short)TipoEtapa.fin && 
            //              o.IdEtapaProcesoPadre == IdEtapaProceso select o).ToList();



            string sqls = "update Expediente set IdEtapaProceso='" + IdEtapaProceso + "' where IdCaja=" + c.IdCaja.ToString();
            FileLog.Log(sqls);
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));

            VerificaProcesoQAObjeto(c.IdCaja, TipoObjetoEtapa.caja, IdEtapaProceso);

            db = null;
            return respuesta;
        }



        public static bool ForzarEstadoCaja(int IdObjeto, string IdEtapaProceso, EstadoProcesamiento Estado, string IdEmpleado)
        {

            ControlUtil.log.FileLog.Log($"ForzarEstadoCaja");

            ARGUZCTLEntities db = new ARGUZCTLEntities();

            short TipoCaja = (short)TipoObjetoEtapa.caja;


            EtapaProceso ep = db.EtapaProceso.Where(x=>x.IdEtapaProceso== IdEtapaProceso && x.Elminada == false).Take(1).SingleOrDefault();
            if (ep != null)
            {

                List<EstadoActualObjeto> enproceso = (from o in db.EstadoActualObjeto
                                                      where o.TipoObjetoAplicable == TipoCaja
                                                        && o.IdObjetoAsociado == IdObjeto 
                                                      select o).ToList();

                List<HistorialProceso> enprocesoh = db.HistorialProceso.Where(o => o.TipoObjetoAplicable == TipoCaja
                                                        && o.IdObjetoAsociado == IdObjeto && o.IdEtapaProceso == IdEtapaProceso
                                                        ).ToList();

                db.EstadoActualObjeto.RemoveRange(enproceso);

                foreach (HistorialProceso h in enprocesoh) {
                    if (h.FechaFinalizacion == null) {
                        h.FechaFinalizacion = DateTime.Now;
                    }
                }


                EstadoActualObjeto ea = null;
                ea = new EstadoActualObjeto()
                {
                    TipoObjetoAplicable = TipoCaja,
                    IdObjetoAsociado = IdObjeto,
                    IdEtapaProceso = IdEtapaProceso,
                    FechaAsignacionEstado = DateTime.Now,
                    EstadoProceso = (short)Estado,
                    IdEmpleado = IdEmpleado
                };

                switch (Estado) {
                    case EstadoProcesamiento.en_proceso:
                    case EstadoProcesamiento.proceso_paralelo:
                    case EstadoProcesamiento.abierto:
                        break;

                    case EstadoProcesamiento.cerrado:
                        break;

                    case EstadoProcesamiento.error:
                        break;
                   
                }


                if (ea != null) {
                    db.EstadoActualObjeto.Add(ea);
                }

                db.SaveChanges();



                return true;
            }
            else {
                return false;
            }

        
        }

        #endregion region





        #region Control de estados

        public static bool EliminarEstadoObjeto(int TipoObjeto, int IdObjeto, string IdEstado)
        {
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            EstadoActualObjeto estado = (from o in db.EstadoActualObjeto
                                         where o.TipoObjetoAplicable == TipoObjeto && o.IdObjetoAsociado == IdObjeto
                                            && o.IdEtapaProceso == IdEstado
                                         select o).Take(1).SingleOrDefault();

            if (estado != null)
            {
                db.EstadoActualObjeto.Remove(estado);
                db.SaveChanges();
            }


            db = null;

            return true;
        }


        public static bool EstableceEstadoObjeto(int TipoObjeto, int IdObjeto, string IdEstado,
            EstadoProcesamiento EstadoProceso, bool EliminarAnteriores, string IdEmpleado)
        {

            string sqls = "";
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            EstadoActualObjeto estado=null;

            ControlUtil.log.FileLog.Log($"EstableceEstadoObjeto {IdObjeto} {IdEstado}");
            int tomado = (from o in db.EstadoActualObjeto where o.TipoObjetoAplicable == TipoObjeto 
                           && o.IdObjetoAsociado == IdObjeto && o.IdEtapaProceso == IdEstado 
                           && o.IdEmpleado != IdEmpleado select o).Count();



            ControlUtil.log.FileLog.Log($"Tomado {tomado}");
            if (tomado > 0) {
                return false;
            }

            ControlUtil.log.FileLog.Log($"Eliminar anteriores {EliminarAnteriores}");
            if (EliminarAnteriores)
            {

                sqls = "delete from EstadoActualObjeto where TipoObjetoAplicable=" + TipoObjeto.ToString() +
                       " and IdObjetoAsociado=" + IdObjeto.ToString();


                ControlUtil.log.FileLog.Log($"{sqls}");
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));
            }

            List<EstadoActualObjeto> ListaEstados = (from o in db.EstadoActualObjeto
                                                     where o.IdEtapaProceso == IdEstado
                                                     && o.IdObjetoAsociado == IdObjeto
                                                     && o.TipoObjetoAplicable == TipoObjeto
                                                     select o).OrderByDescending(x=>x.EstadoActualObjetoId).ToList();
            ControlUtil.log.FileLog.Log($"Estados previos {ListaEstados.Count}");
            if (ListaEstados.Count > 0) {
                estado = ListaEstados[0]; 
                if (ListaEstados.Count > 1)
                {
                    ControlUtil.log.FileLog.Log($"Eliminando estados repetidos {ListaEstados.Count -1}");
                    for (int i = 1; i < ListaEstados.Count; i++)
                    {
                        db.EstadoActualObjeto.Remove(ListaEstados[i]);
                        db.SaveChanges();
                    }
                }
            }


            

           //estado = (from o in db.EstadoActualObjeto
           //                              where o.IdEtapaProceso == IdEstado 
           //                              && o.IdObjetoAsociado == IdObjeto
           //                              && o.TipoObjetoAplicable == TipoObjeto
           //                              select o).Take(1).SingleOrDefault();

            if (estado == null)
            {
                ControlUtil.log.FileLog.Log($"Creando estado");
                estado = new EstadoActualObjeto()
                {
                    IdEtapaProceso = IdEstado,
                    IdObjetoAsociado = IdObjeto,
                    TipoObjetoAplicable = TipoObjeto,
                    EstadoProceso = (short)EstadoProceso,
                    IdEmpleado = IdEmpleado,
                    FechaAsignacionEstado = DateTime.Now

                };
                db.EstadoActualObjeto.Add(estado);
            }
            else
            {
                ControlUtil.log.FileLog.Log($"Actualizando estado");
                estado.IdEmpleado = IdEmpleado;
                estado.EstadoProceso = (short)EstadoProceso;
                estado.FechaAsignacionEstado = DateTime.Now;
            }

            ControlUtil.log.FileLog.Log($"estado actualizado para {IdObjeto}");

            db.SaveChanges();

            db = null;

            return true;
        }



        public static int EstableceEstadoObjetoPlugin(int TipoObjeto, int IdObjeto, string IdEstado,
           EstadoProcesamiento EstadoProceso, bool EliminarAnteriores, string IdEmpleado)
        {

            string sqls = "";
            ARGUZCTLEntities db = new ARGUZCTLEntities();
            EstadoActualObjeto estado = null;

            ControlUtil.log.FileLog.Log($"EstableceEstadoObjeto");
            int tomado = (from o in db.EstadoActualObjeto
                          where o.TipoObjetoAplicable == TipoObjeto
&& o.IdObjetoAsociado == IdObjeto && o.IdEtapaProceso == IdEstado
&& o.IdEmpleado != IdEmpleado
                          select o).Count();



            ControlUtil.log.FileLog.Log($"Tomado {tomado}");
            if (tomado > 0)
            {
                return 0;
            }

            ControlUtil.log.FileLog.Log($"Eliminar anteriores {EliminarAnteriores}");
            if (EliminarAnteriores)
            {

                sqls = "delete from EstadoActualObjeto where TipoObjetoAplicable=" + TipoObjeto.ToString() +
                       " and IdObjetoAsociado=" + IdObjeto.ToString();


                ControlUtil.log.FileLog.Log($"{sqls}");
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));
            }

            List<EstadoActualObjeto> ListaEstados = (from o in db.EstadoActualObjeto
                                                     where o.IdEtapaProceso == IdEstado
                                                     && o.IdObjetoAsociado == IdObjeto
                                                     && o.TipoObjetoAplicable == TipoObjeto
                                                     select o).OrderByDescending(x => x.EstadoActualObjetoId).ToList();

            if (ListaEstados.Count > 0)
            {
                estado = ListaEstados[0];
                if (ListaEstados.Count > 1)
                {
                    for (int i = 1; i < ListaEstados.Count; i++)
                    {
                        db.EstadoActualObjeto.Remove(ListaEstados[i]);
                        db.SaveChanges();
                    }
                }
            }




            //estado = (from o in db.EstadoActualObjeto
            //                              where o.IdEtapaProceso == IdEstado 
            //                              && o.IdObjetoAsociado == IdObjeto
            //                              && o.TipoObjetoAplicable == TipoObjeto
            //                              select o).Take(1).SingleOrDefault();

            if (estado == null)
            {
                estado = new EstadoActualObjeto()
                {
                    IdEtapaProceso = IdEstado,
                    IdObjetoAsociado = IdObjeto,
                    TipoObjetoAplicable = TipoObjeto,
                    EstadoProceso = (short)EstadoProceso,
                    IdEmpleado = IdEmpleado,
                    FechaAsignacionEstado = DateTime.Now

                };
                db.EstadoActualObjeto.Add(estado);
            }
            else
            {
                estado.IdEmpleado = IdEmpleado;
                estado.EstadoProceso = (short)EstadoProceso;
                estado.FechaAsignacionEstado = DateTime.Now;
            }

            ControlUtil.log.FileLog.Log($"estado actualizado para {IdObjeto}");

            db.SaveChanges();

            db = null;

            return estado.EstadoActualObjetoId;
        }
        #endregion

        #region Control de cache

        private static void ValidaCache()
        {
            bool crearcache = false;
            if (CacheEtapas == null)
            {
                crearcache = true;
            }

            if (crearcache) CreaCache();
        }

        private static void CreaCache()
        {

            ARGUZCTLEntities db = new ARGUZCTLEntities();
            CacheEtapas = db.EtapaProceso.Where(x=>x.Elminada==false).ToList();
            db = null;
        }

        #endregion



        #region Programación de Muestras QA

        public static void VerificaProcesoQAObjeto(long IdObjeto, TipoObjetoEtapa TipoObjeto, string IdEtapa)
        {
            FileLog.Log($"VerificaProcesoQAObjeto {IdObjeto} {TipoObjeto} {IdEtapa}");

            ARGUZCTLEntities db = new ARGUZCTLEntities();
            try
            {
                
                if (EtapasParaQA == null)
                {
                    EtapasParaQA = db.ProyectosQAEstapas.ToList();
                }

                if (ProyectosQAInfo == null)
                {
                    ProyectosQAInfo = db.ProyectosQAInfo.ToList();
                }

                FileLog.Log($"EtapasParaQA {EtapasParaQA.Count} ProyectosQAInfo {ProyectosQAInfo.Count}");

                ProyectoQAEstapa etapa = EtapasParaQA.Where(x => x.IdEtapaProceso == IdEtapa).Take(1).SingleOrDefault();
                if (etapa != null)
                {
                    FileLog.Log("QA REQUERIDO");
                    //La etapa requier de QA
                    ProyectoQAInfo info = ProyectosQAInfo.Where(x => x.IdProyecto == etapa.IdProyecto).Take(1).SingleOrDefault();
                    if (info != null)
                    {
                        FileLog.Log("Existe información de QA");
                        if (info.HabilitarQA == 1)
                        {
                            FileLog.Log("QA Hablitado");
                            switch (TipoObjeto)
                            {



                                case TipoObjetoEtapa.caja:

                                    FileLog.Log("TIpo = CAJA");

                                    Caja c = db.Caja.Where(x => x.IdCaja == IdObjeto).First();
                                    int Cajas = db.Caja.Where(x => x.IdLote == c.IdLote).Count();
                                    int Cantidad = (int)(Math.Round((((decimal)Cajas * info.PorcentajeMuestreo) / 100), 0));

                                    if (Cantidad == 0 && Cajas > 0)
                                    {
                                        Cantidad = 1;
                                    }

                                    FileLog.Log($"{c.CodigoInterno} = {Cajas} % {Cantidad}");

                                    if ((Cantidad >= 1) && (Cajas > 0))
                                    {
                                        FileLog.Log("Estadisticas OK");

                                        QAViewModel m = new QAViewModel(c.IdProyecto);
                                        Lote lote = c.Lote;
                                        EtapaProceso proceso = CacheEtapas.Where(x => x.IdEtapaProceso == IdEtapa).First();
                                        SeleccionQA seleccion = db.SeleccionesQA.Where(x => x.IdProyecto == c.IdProyecto
                                        && x.IdLote == c.IdLote && x.IdEtapaProceso == IdEtapa && x.ProgramadaAutomatica == true).Take(1).SingleOrDefault();
                                        if (seleccion == null)
                                        {
                                            FileLog.Log("Seleccion NUla");
                                            SeleccionQA model = new SeleccionQA();
                                            model.Nombre = $"Seleción automática QA [{proceso.Etapa}] Lote [{lote.Nombre}]";
                                            model.FechaCreacion = DateTime.Now;
                                            model.FechaCierre = DateTime.Now;
                                            model.Estado = EstadoProcesamiento.abierto;
                                            model.TipoElemento = TipoObjetoEtapa.caja;
                                            model.Total = Cajas;
                                            model.Muestra = Cantidad;
                                            model.NivelConfianza = 0;
                                            model.ErrorEsperado = (decimal)0.1;
                                            model.ExitoEsperado = (decimal)0.9;
                                            model.Precision = (decimal)0.05;
                                            model.IdEtapaProceso = IdEtapa;
                                            model.IdLote = (int)c.IdLote;
                                            model.IdEmpleado = "admin";
                                            model.IdProyecto = c.IdProyecto;
                                            model.LimiteError = (decimal)0.1;
                                            model.ProgramadaAutomatica = true;



                                            model = m.CreaSeleccionCaja(model, true);
                                        }
                                        else
                                        {
                                            FileLog.Log("Seleccion existente");
                                            m.ActualizaSeleccionCaja(seleccion.Id, Cantidad, Cajas, true);
                                        }

                                    }
                                    else {

                                        FileLog.Log("Estadisticas NO OK");
                                    }



                                    break;


                            }




                        }
                        else {
                            FileLog.Log("QA NO Hablitado");
                        }
                    }
                    else {

                        FileLog.Log("NO Existe información de QA");
                    }

                }
                else {

                    FileLog.Log("QA NO REQUERIDO");
                }

                
            }
            catch (Exception ex)
            {

                FileLog.Log("VerificaProcesoQAObjeto\r\n---------------------------\r\n" +  ex.ToString());
                
            }
            db = null;
        }


  


        public static void ResetDatosQAEtapas()
        {
            if (EtapasParaQA != null) {
                EtapasParaQA.Clear();
            }

            if (ProyectosQAInfo != null)
            {
                ProyectosQAInfo.Clear();
            }
            EtapasParaQA = null;
            ProyectosQAInfo = null;
        }

        #endregion

    }
}
