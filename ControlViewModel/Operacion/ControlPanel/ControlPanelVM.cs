using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlViewModel.Comunes;
using DBModelSQL.DataModel;
using DBModelSQL.DataModel.Costos;
using DBModelSQL.DataModel.Inventario;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.Entity.Validation;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Operacion.ControlPanel
{
    public class ControlPanelVM
    {
        private ARGUZCTLEntities db;




        public ControlPanelVM()
        {
            db = new ARGUZCTLEntities();
        }

        public List<ListaLotesTarea> GetLotes(string IdProyecto)
        {

            string sqls = $@"
              select tl.IdTipoLote, tl.Nombre as TipoLote, l.IdLote, l.Nombre as Lote  
                from Lote  l
                inner join TipoLote tl on l.IdTipoLote = tl.IdTipoLote
                where l.IdProyecto='{IdProyecto}'
                ";

            return db.Database.SqlQuery<ListaLotesTarea>(sqls, new SqlParameter("", "")).ToList();
        }
        public List<ListaEtapasTarea> GetEtapas(string IdProyecto) {

            string sqls = $@"
                select tl.IdTipoLote, tl.Nombre as Tipo, ep.IdEtapaProceso, ep.Etapa  
                from LoteProyecto lp  
                inner join EtapaProceso ep on lp.IdTipoLote =ep.IdTipoLote and ep.Elminada=0
                inner join TipoLote tl on lp.IdTipoLote = tl.IdTipoLote
                where lp.IdProyecto ='{IdProyecto}'
                order by tl.Nombre , ep.Indice 
                ";

            return db.Database.SqlQuery<ListaEtapasTarea>(sqls, new SqlParameter("", "")).ToList();
        }



        public bool ReasignarTareaAbierta(string IdUsuarioAnterior, string IdUsuarioNuevo)
        {
            Empleado e = db.Empleado.Find(IdUsuarioNuevo);
            if (e == null)
            {
                throw new Exception("Datos incorrectos");
            }

            string sqls = $@"select *  from HistorialProceso where  and FechaFinalizacion is null and  IdEmpleado='{IdUsuarioAnterior}'";
            List<HistorialProceso> hp = db.Database.SqlQuery<HistorialProceso>(sqls, new SqlParameter("", "")).ToList();
            List<EstadoActualObjeto> ea = db.EstadoActualObjeto.Where(x => x.IdEmpleado==IdUsuarioAnterior).ToList();

            

            foreach (var h in hp)
            {
                h.IdEmpleado = IdUsuarioNuevo;
            }

            foreach (var h in ea)
            {
                h.IdEmpleado = IdUsuarioNuevo;
            }

            db.SaveChanges();

            return true;
        }

        public bool ReasignarTareaAbierta(int IdCaja, string IdUsuario, string IdEtapa) {
            Caja c = db.Caja.Find(IdCaja);
            Empleado e = db.Empleado.Find(IdUsuario);

            string sqls = $@"select *  from HistorialProceso where IdObjetoAsociado ={IdCaja} and FechaFinalizacion is null and IdEtapaProceso ='{IdEtapa}'";
            List<HistorialProceso> hp = db.Database.SqlQuery<HistorialProceso>(sqls, new SqlParameter("", "")).ToList();
            List<EstadoActualObjeto> ea = db.EstadoActualObjeto.Where(x => x.IdObjetoAsociado == IdCaja && x.IdEtapaProceso == IdEtapa).ToList();

            if (c == null || e == null) {
                throw new Exception("Datos incorrectos");
            }

            foreach (var h in hp) {
                sqls = $"update HistorialProceso set IdEmpleado='{e.IdEmpleado}' where IdHistorialProceso={h.IdHistorialProceso}";
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));
            }

            foreach (var h in ea)
            {
                sqls = $"update EstadoActualObjeto set IdEmpleado='{e.IdEmpleado}' where EstadoActualObjetoId={h.EstadoActualObjetoId}";
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));
            }


            return true;
        }


        public PaginaResultados<TaskTableRow> GetPaginaResultadosTareasPendientes(string IdProyecto, string buscar, StringDictionary Params,
    int page, int pagesize, string SortColumn, string SortDirection)
        {


         
            string FiltroEtapas = "";
            string FiltroLotes = "";
         

            if (Params != null)
            {
              

                if (Params.ContainsKey("FiltroEtapas"))
                {
                    foreach (string s in Params["FiltroEtapas"].Split('|'))
                    {
                        if (!string.IsNullOrEmpty(s))
                        {
                            FiltroEtapas += $"{s},";
                        }
                    }
                    FiltroEtapas = FiltroEtapas.TrimEnd(',');
                }


                if (Params.ContainsKey("FiltroLotes"))
                {
                    foreach (string s in Params["FiltroLotes"].Split('|'))
                    {
                        if (!string.IsNullOrEmpty(s))
                        {
                            FiltroLotes += $"{s},";
                        }
                    }
                    FiltroLotes = FiltroLotes.TrimEnd(',');
                }

          

            }

            if (FiltroEtapas == "" || FiltroEtapas.IndexOf(',')>0) {
                throw new Exception("Debe seleccioar una etapa");
            }

            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "FechaInicio";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "Desc";
            }

            PaginaResultados<TaskTableRow> p = new PaginaResultados<TaskTableRow>(SortColumn, SortDirection);
            EtapaProceso ep = db.EtapaProceso.Find(FiltroEtapas);


            string bdQuery = $@"select distinct c.IdCaja as IdObjetoAsociado, eao.TipoObjetoAplicable , 0 as IdHistorialProceso, eao.IdEtapaProceso, '-' as IdEmpleado,
                        null as FechaRegistro, null as FechaInicio, null FechaFinalizacion, 0 as Abierta, 0 as Iniciada, '' as Empleado,
                        '{ep.Etapa}' as Etapa, c.CodigoInterno as Caja, 
                        l.IdLote, l.Nombre as Lote, tl.IdTipoLote, tl.Nombre as TipoLote
                        from 
                        EstadoActualObjeto eao 
                        inner join Caja c on eao.IdObjetoAsociado = c.IdCaja
                        inner join EtapaProceso p on eao.IdEtapaProceso =p.IdEtapaProceso and p.Elminada=0
                        inner join Lote l on c.IdLote = l.IdLote
                        inner join TipoLote tl on l.IdTipoLote = tl.IdTipoLote 
                        
                        where  
                        c.IdProyecto='{IdProyecto}' and
                        eao.EstadoProceso in (10,110) and eao.IdEtapaProceso ='{ep.IdEtapaProcesoPadre}'
                        and eao.IdObjetoAsociado not in (
                               select  IdObjetoAsociado from EstadoActualObjeto eaoexlude where
                               eaoexlude.IdEtapaProceso='{ep.IdEtapaProceso}' and eaoexlude.EstadoProceso in (10,100,50)
                        )
                ";



            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({bdQuery}) as data ";
            string sqlCount = $"set dateformat dmy; select count(*) from ({bdQuery}) as data ";

            string w = $" where (1=1) ";

        

            if (FiltroLotes != "")
            {
                w += $" and ( and l.IdLote in ({ FiltroLotes }) )";
            }
         

            sql += w;
            sqlCount += w;

            string sqlPage = $@"set dateformat dmy; SELECT  *
                    FROM    ( 
                    {sql}
                            ) AS RowConstrainedResult
                    WHERE   RowNum >= {((page - 1) * pagesize) + 1}
                        AND RowNum < { (((page - 1) * pagesize) + 1) + pagesize  }
                    ORDER BY RowNum";

            //FileLog.Log(sqlPage);

            try
            {
                p.Resultados = db.Database.SqlQuery<TaskTableRow>(sqlPage, new SqlParameter("", "")).ToList();
                p.TamanoPagina = pagesize;
                p.PaginaActual = page;
                p.ConteoTotal = db.Database.SqlQuery<int>(sqlCount, new SqlParameter("", "")).ToList()[0];
            }
            catch (Exception ex)
            {
                FileLog.Log(ex.ToString());
                throw ex;
            }
            return p;
        }


        public PaginaResultados<TaskTableRow> GetPaginaResultadosTareas(string IdProyecto, string buscar, StringDictionary Params,
          int page, int pagesize, string SortColumn, string SortDirection)
        {


            int Abierta = 0;
            string FiltroEtapas = "";
            string FiltroLotes = "";
            string IdCaja = "";
            string FiltroEmpleados = "";
            DateTime FInicio = DateTime.MinValue;
            DateTime FFin = DateTime.MinValue;

            if (Params != null)
            {
                if (Params.ContainsKey("IdCaja"))
                {
                    IdCaja = Params["IdCaja"].TrimStart().TrimEnd();
                }

                if (Params.ContainsKey("FechaInicio"))
                {
                    if (!DateTime.TryParse(Params["FechaInicio"], out FInicio))
                    {
                        FInicio = DateTime.MinValue;
                    }
                    
                }

                if (Params.ContainsKey("FechaFin"))
                {
                    if (!DateTime.TryParse(Params["FechaFin"], out FFin))
                    {
                        FFin = DateTime.MinValue;
                    }
                }

                if (Params.ContainsKey("Abierta"))
                {
                   Abierta = int.Parse( Params["Abierta"]);
                } 

                if (Params.ContainsKey("FiltroEtapas"))
                {
                    foreach (string s in Params["FiltroEtapas"].Split('|')) {
                        if (!string.IsNullOrEmpty(s)) {
                            FiltroEtapas += $"'{s}',";
                        }
                    }
                    FiltroEtapas = FiltroEtapas.TrimEnd(',');
                } 


                if (Params.ContainsKey("FiltroLotes"))
                {
                    foreach (string s in Params["FiltroLotes"].Split('|')) {
                        if (!string.IsNullOrEmpty(s)) {
                            FiltroLotes += $"{s},";
                        }
                    }
                    FiltroLotes = FiltroLotes.TrimEnd(',');
                } 

                if (Params.ContainsKey("FiltroEmpleados"))
                {
                    foreach (string s in Params["FiltroEmpleados"].Split('|')) {
            
                        if (!string.IsNullOrEmpty(s)) {
                            FiltroEmpleados += $"'{s}',";
                        }
                    }
                    FiltroEmpleados = FiltroEmpleados.TrimEnd(',');
                } 


            }
 
            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "FechaInicio";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "Desc";
            }

            PaginaResultados<TaskTableRow> p = new PaginaResultados<TaskTableRow>(SortColumn, SortDirection);


 
         string bdQuery = $@"select hp.IdObjetoAsociado, hp.TipoObjetoAplicable, hp.IdHistorialProceso, hp.IdEtapaProceso, hp.IdEmpleado, 
                hp.FechaRegistro, hp.FechaInicio, hp.FechaFinalizacion, 
                case when hp.FechaFinalizacion is null  then 1 else 0 end as Abierta,
                case when hp.FechaInicio is null  then 1 else 0 end as Iniciada,
                ep.Nombre + ' ' + ep.Apellidos as Empleado, 
                p.Etapa, c.CodigoInterno as Caja, 
				l.IdLote, l.Nombre as Lote, tl.IdTipoLote, tl.Nombre as TipoLote
                from HistorialProceso hp
                inner join Empleado ep on hp.IdEmpleado = ep.IdEmpleado
                inner join Caja c on hp.IdObjetoAsociado = c.IdCaja 
                inner join EtapaProceso p on hp.IdEtapaProceso = p.IdEtapaProceso and p.Elminada=0
				inner join Lote l on c.IdLote = l.IdLote
				inner join TipoLote tl on l.IdTipoLote = tl.IdTipoLote
                where hp.IdProyecto='{IdProyecto}'
                ";



            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({bdQuery}) as data ";
            string sqlCount = $"set dateformat dmy; select count(*) from ({bdQuery}) as data ";

            string w = $" where (1=1) ";

            w += $" and (Abierta={Abierta})";

            if (FiltroLotes!= "") {
                w += $" and (IdLote in ({FiltroLotes}))";
            }

            if (FiltroEtapas != "") {
                w += $" and (IdEtapaProceso in ({FiltroEtapas}))";
            }


            if (FiltroEmpleados != "") {
                w += $" and (IdEmpleado in ({FiltroEmpleados}))";
            }
                
            if (IdCaja != "") {
                w += $" and (Caja like '%{IdCaja}%') ";
            }


            if (FInicio != DateTime.MinValue && FFin != DateTime.MinValue) {
                if (FInicio.Ticks > FFin.Ticks) {
                    DateTime tmp = FInicio;
                    FInicio = FFin;
                    FFin = tmp;
                }
                w += $@" and 
                        (
                           FechaInicio between '{FInicio.ToString("dd/MM/yyyy")} 00:00:00' and '{FFin.ToString("dd/MM/yyyy")} 23:59:59' 
                           or
                           FechaFinalizacion between '{FInicio.ToString("dd/MM/yyyy")} 00:00:00' and '{FFin.ToString("dd/MM/yyyy")} 23:59:59' 
                        )
                    ";
            }

            sql += w;
            sqlCount += w;

            string sqlPage = $@"set dateformat dmy; SELECT  *
                    FROM    ( 
                    {sql}
                            ) AS RowConstrainedResult
                    WHERE   RowNum >= {((page - 1) * pagesize) + 1}
                        AND RowNum < { (((page - 1) * pagesize) + 1) + pagesize  }
                    ORDER BY RowNum";

            FileLog.Log(sqlPage);

            try
            {
                p.Resultados = db.Database.SqlQuery<TaskTableRow>(sqlPage, new SqlParameter("", "")).ToList();
                p.TamanoPagina = pagesize;
                p.PaginaActual = page;
                p.ConteoTotal = db.Database.SqlQuery<int>(sqlCount, new SqlParameter("", "")).ToList()[0];
            }
            catch (Exception ex)
            {
                FileLog.Log(ex.ToString());
                throw ex;
            }
            return p;
        }


    }
}
