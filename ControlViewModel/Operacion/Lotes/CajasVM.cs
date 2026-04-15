using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlViewModel.Comunes;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Operacion.Lotes
{
    public class CajasVM
    {
        private ARGUZCTLEntities db;

        public CajasVM()
        {
            db = new ARGUZCTLEntities();
        }

        #region crud cajas


        public string AddCajas(Lote tmplote, string IdEmpleado, string IdEtapaProceso, string listado, string inicial, string final, string prefix = "")
        {
            string errores = "";
            int IdLote = tmplote.IdLote;
            List<string> cajas = new List<string>();
            int padding = 6;
            if (string.IsNullOrEmpty(listado))
            {
                if (!string.IsNullOrEmpty(inicial) && !string.IsNullOrEmpty(final))
                {
                    if (int.TryParse(inicial, out int i))
                    {
                        if (int.TryParse(final, out int o))
                        {
                            for (int x = i; i <= o; i++)
                            {
                                cajas.Add(i.ToString().PadLeft(padding, '0'));
                            }
                        }
                    }
                }
            }
            else
            {
                cajas = listado.Split('\n').ToList();
            }


            //FileLog.Log(cajas.Count().ToString());
            //FileLog.Log(IdLote.ToString());

            //Lote tmplote = (from o in db.Lote where o.IdLote == IdLote select o).First();

            //if (tmplote == null)
            //{
            //    FileLog.Log("TMPLLOTE NULL");

            //}
            //else
            //{
            //    FileLog.Log("TMPLLOTE OK");
            //}


            int repetidas = 0;
            foreach (string s in cajas)
            {
                string ss = prefix + s.TrimEnd().TrimStart();

                FileLog.Log("+" + ss);

                Caja tempc = (from o in db.Caja where o.IdLote == IdLote && o.CodigoInterno == ss select o).SingleOrDefault();
                if (tempc == null)
                {

                    FileLog.Log("Not found " + ss);
                    int consecutivo = 1;

                    try
                    {
                        consecutivo = (from o in db.Caja where o.IdLote == IdLote select o.Indice).Max() + 1;
                    }
                    catch (Exception ex)
                    {


                    }

                    FileLog.Log("Consecutivo " + consecutivo);
                    tempc = new Caja();
                    tempc.IdProyecto = tmplote.IdProyecto;
                    tempc.IdSitioLaboral = tmplote.IdSitioLaboral;
                    tempc.IdLote = tmplote.IdLote;
                    tempc.IdEtapaProceso = IdEtapaProceso;
                    tempc.CodigoInterno = ss;
                    tempc.CodigoExterno = ss;
                    tempc.Indice = consecutivo;
                    tempc.ProcesoFinalizado = true;
                    tempc.Ruta = "";
                    tempc.RutaFisica = "";
                    db.Caja.Add(tempc);
                    db.SaveChanges();
                    FileLog.Log("SAVec caja ");
                    HistorialProceso hp = new HistorialProceso()
                    {
                        IdProyecto = tmplote.IdProyecto,
                        IdSitioLaboral = tmplote.IdSitioLaboral,
                        IdEmpleado = IdEmpleado,
                        IdEtapaProceso = IdEtapaProceso,
                        FechaRegistro = DateTime.Now,
                        FechaInicio = DateTime.Now,
                        FechaFinalizacion = DateTime.Now,
                        TipoObjetoAplicable = (int)TipoObjetoEtapa.caja,
                        IdEmpleadosAdicionales = "",
                        IdObjetoAsociado = tempc.IdCaja,
                        EstadoProceso = (short)EstadoProcesamiento.cerrado
                    };

                    db.HistorialProceso.Add(hp);
                    db.SaveChanges();

                    EstadoActualObjeto estado = new EstadoActualObjeto()
                    {
                        IdEtapaProceso = IdEtapaProceso,
                        IdObjetoAsociado = tempc.IdCaja,
                        FechaAsignacionEstado = DateTime.Now,
                        TipoObjetoAplicable = ((short)TipoObjetoEtapa.caja),
                        EstadoProceso = (short)EstadoProcesamiento.cerrado
                    };
                    db.EstadoActualObjeto.Add(estado);
                    db.SaveChanges();


                }
                else
                {
                    errores += "La caja " + tempc.CodigoInterno + " ya existe. \n";
                    repetidas++;
                }
            }


            return errores;



        }

        public Caja UpdateCaja(Caja caja, int id)
        {
            Caja tmp = db.Caja.Find(id);
            if (tmp == null)
                throw new Exception("Caja inexistente");

            if (db.Caja.Where(x => x.CodigoInterno == caja.CodigoInterno &&
                x.IdLote == caja.IdLote && x.IdCaja != caja.IdCaja).Count() > 0)
                throw new Exception("Ya existe esta caja en el lote");

            tmp.CodigoInterno = caja.CodigoInterno;
            tmp.CodigoExterno = caja.CodigoInterno;

            db.SaveChanges();

            return CajaSinReferencias(tmp);

        }

        public bool DeleteCajas(int[] ids)
        {
            foreach (int id in ids)
            {
                Caja c = db.Caja.Find(id);
                if (c != null)
                {
                    db.Expediente.RemoveRange(db.Expediente.Where(x => x.IdCaja == c.IdCaja).ToList());
                    db.HistorialMuestreo.RemoveRange(db.HistorialMuestreo.Where(x => x.IdObjetoAsociado == c.IdCaja).ToList());
                    db.HistorialProceso.RemoveRange(db.HistorialProceso.Where(x => x.IdObjetoAsociado == c.IdCaja).ToList());
                    db.HistorialProceso.RemoveRange(db.HistorialProceso.Where(x => x.IdObjetoAsociado == c.IdCaja).ToList());
                    db.EstadoActualObjeto.RemoveRange(db.EstadoActualObjeto.Where(x => x.IdObjetoAsociado == c.IdCaja).ToList());
                    db.Caja.Remove(c);
                    db.SaveChanges();
                }
            }

            return true;
        }

        public Caja GetCajaById(int id)
        {
            Caja e = null;
            e = db.Caja.Find(id);
            if (e == null)
            {
                throw new Exception("La caja no existe");
            }
            //Creamos uan acopia para evitar referencias circulares 
            return CajaSinReferencias(e);
        }

        private Caja CajaSinReferencias(Caja c)
        {
            Caja cNew = new Caja()
            {
                IdLote = c.IdLote,
                IdCaja = c.IdCaja,
                CodigoInterno = c.CodigoInterno
            };

            return cNew;
        }

        public string GetExportElementosLote(int IdLote)
        {
            string csv = "Caja\tIndice\tExpediente\r\n";

            if (IdLote > 0)
            {
                string sqls = "select *  from VistaResumenLote where IdLote=" + IdLote.ToString() + " order by [IndiceCaja], [IndiceExpediente]";
                List<VistaResumenLote> resumen = db.Database.SqlQuery<VistaResumenLote>(sqls, new SqlParameter("", "")).ToList();
                foreach (VistaResumenLote v in resumen)
                {
                    csv += v.CICaja + "\t" + v.IndiceExpediente.ToString() + "\t" + v.CIExpediente + "\r\n";
                }
            }
            else
            {
                throw new Exception("Caja inexistente");
            }

            return csv;
        }


        public PaginaResultados<CajaTableRow> GetPaginaResultados(int IdLote,
            int page, int pagesize, string SortColumn, string SortDirection, StringDictionary Params)
        {
            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "CodigoInterno";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "ASC";
            }


            string FiltroCaja = "";
            string FiltroExpediente = "";
            if (Params != null)
            {
                if (Params.ContainsKey("FiltroCaja"))
                {
                    FiltroCaja = Params["FiltroCaja"];
                }

                if (Params.ContainsKey("FiltroExpediente"))
                {
                    FiltroExpediente = Params["FiltroExpediente"];
                }
            }

                PaginaResultados<CajaTableRow> p = new PaginaResultados<CajaTableRow>(SortColumn, SortDirection);


 
            string bdQuery = $@"
                select distinct c.IdCaja, c.CodigoInterno from caja c
                %EXPEDIENTE%
                where IdLote={IdLote}
                %WCAJA%
                %WEXPEDIENTE%
                ";


            if (FiltroCaja != "") {
                bdQuery = bdQuery.Replace("%WCAJA%", $"and c.CodigoInterno like '%{FiltroCaja}%'");
            }


            if (FiltroExpediente != "") {
                bdQuery = bdQuery.Replace("%EXPEDIENTE%", $"left join Expediente e on c.IdCaja = e.IdCaja and e.CodigoInterno like '%{FiltroExpediente}%'");
                bdQuery = bdQuery.Replace("%WEXPEDIENTE%", $"and e.IdExpediente is not null");
            }

            //Si no existe información de caja o expediente se eliminan los lugares
            bdQuery = bdQuery.Replace("%WCAJA%", "");
            bdQuery = bdQuery.Replace("%WEXPEDIENTE%", "");
            bdQuery = bdQuery.Replace("%EXPEDIENTE%", "");

            FileLog.Log(bdQuery);


            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({bdQuery}) as data ";
            string sqlCount = $"set dateformat ymd; select count(IdCaja) from ({bdQuery}) as data ";



            string w = $" where (1=1)";

            sql += w;
            sqlCount += w;

            string sqlPage = $@"set dateformat ymd; SELECT  *
                    FROM    ( 
                    {sql}
                            ) AS RowConstrainedResult
                    WHERE   RowNum >= {((page - 1) * pagesize) + 1}
                        AND RowNum < { (((page - 1) * pagesize) + 1) + pagesize  }
                    ORDER BY RowNum";


            if (FiltroCaja != "" || FiltroExpediente != "")
            {
                p.Resultados = db.Database.SqlQuery<CajaTableRow>(sqlPage, new SqlParameter("", "")).ToList()
                    .Select(x => new CajaTableRow() { CodigoInterno = x.CodigoInterno, Filtered = true, IdCaja = x.IdCaja }).ToList() ;

            }
            else {
                p.Resultados = db.Database.SqlQuery<CajaTableRow>(sqlPage, new SqlParameter("", "")).ToList();
            }


            p.TamanoPagina = pagesize;
            p.PaginaActual = page;
            p.ConteoTotal = db.Database.SqlQuery<int>(sqlCount, new SqlParameter("", "")).ToList()[0];
            return p;
        }

        #endregion


        #region Historial caja
        public PaginaResultados<HistorialCajaTableRow> GetPaginaResultadosHistorialCaja(int IdCaja,
           int page, int pagesize, string SortColumn, string SortDirection)
        {
            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "FechaInicio";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "ASC";
            }

            PaginaResultados<HistorialCajaTableRow> p = new PaginaResultados<HistorialCajaTableRow>(SortColumn, SortDirection);


            string bdQuery = $@"select hp.IdHistorialProceso,hp.FechaInicio,
                                case when hp.FechaFinalizacion is null then 'En proceso' else hp.FechaFinalizacion
                                end as FechaFinalizacion,
                                ep.Etapa, e.Nombre + ' ' + e.Apellidos as Empleado
                                from caja c
                                inner
                                join HistorialProceso hp on c.IdCaja = hp.IdObjetoAsociado
                                inner
                                join EtapaProceso ep on hp.IdEtapaProceso = ep.IdEtapaProceso and ep.Elminada=0
                                inner
                                join Empleado e on hp.IdEmpleado = e.IdEmpleado
                                where c.IdCaja = {IdCaja}";

            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({bdQuery}) as data ";
            string sqlCount = $"set dateformat ymd; select count(FechaInicio) from ({bdQuery}) as data ";

            string w = $" where (1=1)";

            sql += w;
            sqlCount += w;

            string sqlPage = $@"set dateformat ymd; SELECT  *
                    FROM    ( 
                    {sql}
                            ) AS RowConstrainedResult
                    WHERE   RowNum >= {((page - 1) * pagesize) + 1}
                        AND RowNum < { (((page - 1) * pagesize) + 1) + pagesize  }
                    ORDER BY RowNum";

            //FileLog.Log(sqlPage);
            p.Resultados = db.Database.SqlQuery<HistorialCajaTableRow>(sqlPage, new SqlParameter("", "")).ToList();
            p.TamanoPagina = pagesize;
            p.PaginaActual = page;
            p.ConteoTotal = db.Database.SqlQuery<int>(sqlCount, new SqlParameter("", "")).ToList()[0];

            return p;
        }


        #endregion
    }
}
