using ControlDefiniciones.enums;
using ControlUtil.log;
using ControlViewModel.Comunes;
using ControlViewModel.kpi.charting;
using ControlViewModel.Proyectos.Inventory;
using ControlViewModel.Proyectos.proyectos;
using DBModelSQL.DataModel;
using DBModelSQL.DataModel.Costos;
using DBModelSQL.DataModel.Inventario;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.Costos
{
    public class CostosVM
    {
        private const string ICON_CATEGORY = "folder";
        private const string ICON_TYPE = "tag";


        private ARGUZCTLEntities db;
        public CostosVM()
        {
            db = new ARGUZCTLEntities();

        }

        public Chart<WidgetIndicador> KPICurrencyResume(string IdProyecto, string IdMoneda)
        {

            ModeloProyectos model = new ModeloProyectos();
            if (string.IsNullOrEmpty(IdMoneda)) {
                IdMoneda = "MXP";
            }

            decimal costovarios = model.CostoVariosProyecto(IdProyecto, IdMoneda);
            decimal costoinv = model.CostoInventarioProyecto(IdProyecto, IdMoneda);
            decimal costonomina = model.CostoNominaProyecto(IdProyecto, false, IdMoneda);

            if (costovarios == -1) costovarios = 0;
            if (costoinv == -1) costoinv = 0;
            if (costonomina == -1) costonomina = 0;

            Moneda m = db.Monedas.Find(IdMoneda);
            string bg = "success";
            WidgetIndicador wi = new WidgetIndicador()
            {
                Backgroud = bg,
                Icon = "fa fa-dollar",
                Texto = (costovarios  + costoinv + costonomina).ToString("C2"),
                SubTexto = m.Nombre
            };

            Chart<WidgetIndicador> chart = new Chart<WidgetIndicador>();
 


            Table T = new Table();
            T.Rows.Add(new TableRow()
            {
                IsHeader = true,
                Cells = new List<TableCell>() {
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "" },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = "Total" }
                    }
            });

            T.Rows.Add(new TableRow()
            {
                IsHeader = false,
                Cells = new List<TableCell>() {
                        new TableCell() { Align = TableCell.ALIGN_LEFT, Content = "Nomina" },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = costonomina.ToString("C2") }
                    }
            });

            T.Rows.Add(new TableRow()
            {
                IsHeader = false,
                Cells = new List<TableCell>() {
                        new TableCell() { Align = TableCell.ALIGN_LEFT, Content = "Inventario" },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = costoinv.ToString("C2") }
                    }
            });

            T.Rows.Add(new TableRow()
            {
                IsHeader = false,
                Cells = new List<TableCell>() {
                        new TableCell() { Align = TableCell.ALIGN_LEFT, Content = "Varios" },
                        new TableCell() { Align = TableCell.ALIGN_CENTER, Content = costovarios.ToString("C2") }
                    }
            });

            chart.Series.Add(new Serie<WidgetIndicador>() {  data= new List<WidgetIndicador>() { wi  }  });
            chart.Table = T;

            return chart;

        }

        public void ResetCostosInventario(string IdProyecto, bool RoudUp) {
            //List<CostoInventarioProyecto> inv = db.CostosInventarioProyecto.Where(x => x.IdProyecto == IdProyecto).ToList();

            //foreach (var c in inv)
            //{
            //    if (c.PeriodoProyecto)
            //    {
            //        c.FechaInicio = c.Proyecto.FechaInicio;
            //        c.FechaFin = c.Proyecto.FechaFinalizacion;
            //        if (c.FechaInicio == null ||  c.FechaFin ==null)
            //        {
            //            throw new Exception("No ha definido los periodos del proyecto " + c.Proyecto.Nombre);
            //        }
                    
            //    }
            //    else {
            //        if (c.FechaInicio == null || c.FechaFin == null)
            //        {
            //            throw new Exception("No ha definido los periodos del activo " + c.ActivoInventario.NoSerie);
            //        }
            //    }

               
            //    int days = (int)((DateTime)c.FechaFin - (DateTime)c.FechaInicio).TotalDays;
            //    double factor = 1;
            //    double period = 1;

            //    switch (c.PeriodoPagoId)
            //    {

            //        case PeriodoPago.SinPeriodo:
            //            factor = days;
            //            break;

            //        case PeriodoPago.Semanal:
            //            factor = 7;
            //            break;

            //        case PeriodoPago.Quincenal:
            //            factor = 15;
            //            break;

            //        case PeriodoPago.Mensual:
            //            factor = 30;
            //            break;

            //        case PeriodoPago.Anual:
            //            factor = 365;
            //            break;
            //    }

            //    if (RoudUp)
            //    {
            //        period = (days / factor) != (int)(days / factor) ? (int)(days / factor) + 1 : (int)(days / factor);
            //    }
            //    else
            //    {
            //        period = (int)(days / factor);
            //    }


            //    for (int i = 0; i < period; i++)
            //    {
            //        CostoProyecto cp = new CostoProyecto()
            //        {
            //            IdProyecto = IdProyecto,
            //            Fecha = ((DateTime)c.FechaInicio).AddDays((i + 1) * factor),
            //            MonedaId = c.MonedaId,
            //            Costo = c.Costo,
            //            Descripcion = c.ActivoInventario.Marca + " " + c.ActivoInventario.Modelo + " " + c.ActivoInventario.NoSerie,
            //            Desechable = false,
            //            TipoEntrada = TipoEntradaCosto.Invetario,
            //            CostoInventarioProyectoId = c.Id
            //        };
            //        db.CostosProyecto.Add(cp);
            //    }
            //    db.SaveChanges();

            //}


        }

        public void ResetCostosRol(string IdProyecto, bool RoudUp)
        {
            //List<CostoRolProyecto> rol = db.CostoRolesProyecto.Where(x => x.IdProyecto == IdProyecto).ToList();
            
            //foreach (var c in rol)
            //{

            //    Rol r = c.Rol;

            //    string sqls = "";

            //    if (c.PeriodoProyecto)
            //    {
            //        c.FechaInicio = c.Proyecto.FechaInicio;
            //        c.FechaFin = c.Proyecto.FechaFinalizacion;
            //        if (c.FechaInicio == null || c.FechaFin == null)
            //        {
            //            throw new Exception("No ha definido los periodos del proyecto " + c.Proyecto.Nombre);
            //        }

            //    }
            //    else
            //    {
            //        if (c.FechaInicio == null || c.FechaFin == null)
            //        {
            //            throw new Exception("No ha definido los periodos del rol " + c.Rol.Nombre);
            //        }
            //    }


            //    int days = (int)((DateTime)c.FechaFin - (DateTime)c.FechaInicio).TotalDays;
            //    double factor = 1;
            //    double period = 1;
            
            //    switch (c.PeriodoPagoId)
            //    {

            //        case PeriodoPago.SinPeriodo:
            //            factor = days;
            //            break;

            //        case PeriodoPago.Semanal:
            //            factor = 7;
            //            break;

            //        case PeriodoPago.Quincenal:
            //            factor = 15;
            //            break;

            //        case PeriodoPago.Mensual:
            //            factor = 30;
            //            break;

            //        case PeriodoPago.Anual:
            //            factor = 365;
            //            break;
            //    }

            //    if (RoudUp)
            //    {
            //        period = (days / factor) != (int)(days / factor) ? (int)(days / factor) + 1 : (int)(days / factor);
            //    }
            //    else
            //    {
            //        period = (int)(days / factor);
            //    }


            //    for (int i = 0; i < period; i++)
            //    {



            //        if (c.TomarDeBitacora) {

            //            DateTime fi = (DateTime)c.FechaInicio;
            //            DateTime ff = fi.AddDays((i + 1) * factor);

            //            sqls = $@"
            //                set dateformat ymd;
	           //             select  count(distinct h.IdEmpleado) from HistorialProceso h
	           //             inner join RolEmpleado r on h.IdEmpleado=r.IdEmpleado
	           //             where h.IdProyecto ='{IdProyecto}' and h.FechaInicio between '{fi.ToString("yyyy/MM/dd 00:00:00")}' and '{ff.ToString("yyyy/MM/dd 23:59:59")}'
	           //             and r.IdRol='{c.IdRol}'
	           //             group by r.IdRol
            //            ";

            //            FileLog.Log(sqls);
            //            List<int> resp= db.Database.SqlQuery<int>(sqls, new SqlParameter("", "")).ToList();
            //            if (resp.Count > 0) {
            //                c.Cantidad = resp[0];
            //            } else
            //            {
            //                c.Cantidad = 0;
            //            }
            //        } 


            //        CostoProyecto cp = new CostoProyecto()
            //        {
            //            IdProyecto = IdProyecto,
            //            Fecha = ((DateTime)c.FechaInicio).AddDays((i + 1) * factor),
            //            MonedaId = c.MonedaId,
            //            Costo = c.Costo *  c.Cantidad, 
            //            Descripcion = $"{c.Cantidad} empleados en rol {r.Nombre}",
            //            Desechable = false,
            //            TipoEntrada = TipoEntradaCosto.Rol,
            //            IdRol = c.IdRol
            //        };
            //        db.CostosProyecto.Add(cp);
            //    }
            //    db.SaveChanges();

            //}


        }



        public bool ResetCostos(string IdProyecto, bool RoudUp) {

            //try
            //{

            //    List<CostoProyecto> cps = db.CostosProyecto.Where(x => x.IdProyecto == IdProyecto
            //    && (x.TipoEntrada == TipoEntradaCosto.Invetario || x.TipoEntrada == TipoEntradaCosto.Rol)).ToList();

            //    db.CostosProyecto.RemoveRange(cps);
            //    db.SaveChanges();


            //    ResetCostosInventario(IdProyecto, RoudUp);

            //    ResetCostosRol(IdProyecto, RoudUp);

                return true;
            //}
            //catch (Exception ex)
            //{
            //    FileLog.Log(ex.ToString());
            //    throw ex;
            //}
        
        }

        #region Costos Rol

        public Rol GetRolbyId(string id)
        {
            Rol ac = db.Rol.Find(id);
            if (ac == null)
            {
                throw new Exception("El rol no existe");
            }
            return ac;
        }

        public PaginaResultados<CostoRolTableRow> GetPaginaResultadosRol(string ProyectoId, string Buscar, StringDictionary Params,
         int page, int pagesize, string SortColumn, string SortDirection)
        {

            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "Rol";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "Asc";
            }

            PaginaResultados<CostoRolTableRow> p = new PaginaResultados<CostoRolTableRow>(SortColumn, SortDirection);


            string consultabase = $@"
             select cr.IdRol + ',' + cr.IdProyecto as Id, r.Nombre as Rol, m.Nombre as Moneda, p.Nombre as PeriodoPago , cr.Costo
            , cr.FechaInicio, cr.FechaFin , cr.Cantidad, cr.TomarDeBitacora, cr.PeriodoProyecto
            from CostoRolProyecto cr 
            inner join Moneda m on cr.MonedaId = m.Id
            inner join PeriodoPago p on cr.PeriodoPagoId = p.Id
            inner join Rol r on cr.IdRol = r.IdRol 
            where cr.IdProyecto='{ProyectoId}'
            ";

            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({consultabase}) as data ";
            string sqlCount = $"set dateformat ymd; select count(id) from ({consultabase}) as data ";

            string w = $" where (1=1) ";


            if (!string.IsNullOrEmpty(Buscar))
            {
                w = w + $" and ( Rol like '%{Buscar}%') ";
            }


            sql = sql + w;
            sqlCount = sqlCount + w;

            string sqlPage = $@"set dateformat ymd; SELECT  *
                    FROM    ( 
                    {sql}
                            ) AS RowConstrainedResult
                    WHERE   RowNum >= {((page - 1) * pagesize) + 1}
                        AND RowNum < { (((page - 1) * pagesize) + 1) + pagesize  }
                    ORDER BY RowNum";

            //FileLog.Log(sqlPage);
            try
            {
                p.Resultados = db.Database.SqlQuery<CostoRolTableRow>(sqlPage, new SqlParameter("", "")).ToList();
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



        public CostoRolProyecto GetCostoRolById(string id)
        {
            string rolid = id.Split(',')[0];
            string pid = id.Split(',')[1];
            CostoRolProyecto c = db.CostoRolesProyecto.Where(x => x.IdRol == rolid && x.IdProyecto == pid).Take(1).SingleOrDefault();
            if (c == null)
            {
                throw new Exception("El costo no existe");
            }
            return (c);
        }


        public CostoRolProyecto AddCostoRol(CostoRolProyecto c)
        {
            CostoRolProyecto tmp = db.CostoRolesProyecto.
                Where(x => x.IdProyecto == c.IdProyecto
                && x.IdRol == c.IdRol ).SingleOrDefault();
            if (tmp != null)
            {
                throw new Exception("El rol ya existe registrado como costo");
            }

            if (c.PeriodoProyecto)
            {
                c.FechaInicio = null;
                c.FechaFin = null;
            }

            db.CostoRolesProyecto.Add(c);
            db.SaveChanges();
            return c;

        }

        public CostoRolProyecto UpdateCostoRol(CostoRolProyecto c, string id)
        {
            string rolid = id.Split(',')[0];
            string pid = id.Split(',')[1];
            CostoRolProyecto tmp = db.CostoRolesProyecto.Where(x => x.IdRol == rolid && x.IdProyecto == pid).Take(1).SingleOrDefault();

            if (tmp == null)
            {
                throw new Exception("El costo para el rol no existe");
            }

            tmp.Costo = c.Costo;
            tmp.MonedaId = c.MonedaId;
            tmp.PeriodoPagoId = c.PeriodoPagoId;

            if (c.PeriodoProyecto)
            {
                tmp.FechaInicio = null;
                tmp.FechaFin = null;
            }
            else {
                if (c.FechaInicio == null)
                {
                    tmp.FechaInicio = null;
                }
                else
                {
                    tmp.FechaInicio = c.FechaInicio;
                }

                if (c.FechaFin == null)
                {
                    tmp.FechaFin = null;
                }
                else
                {
                    tmp.FechaFin = c.FechaFin;
                }
            }

           

            tmp.TomarDeBitacora = c.TomarDeBitacora;
            if (tmp.TomarDeBitacora)
            {
                tmp.Cantidad = 0;
            }
            else {
                tmp.Cantidad = c.Cantidad;
            }



            db.SaveChanges();
            return c;

        }


        public bool DeleteCostosRol(string[] ids)
        {
            foreach (string id in ids)
            {
                string rolid = id.Split(',')[0];
                string pid = id.Split(',')[1];

                CostoRolProyecto c = db.CostoRolesProyecto.Where(x => x.IdRol == rolid && x.IdProyecto == pid).Take(1).SingleOrDefault();
                if (c != null)
                {
                    db.CostoRolesProyecto.Remove(c);
                    db.SaveChanges();
                }
            }

            return true;
        }

        
        #endregion



        #region Costos inventario

        public PaginaResultados<CostoInventarioTableRow> GetPaginaResultadosInventario(string ProyectoId, string Buscar, StringDictionary Params,
         int page, int pagesize, string SortColumn, string SortDirection)
        {
          
            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "FechaInicio";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "DESC";
            }

            PaginaResultados<CostoInventarioTableRow> p = new PaginaResultados<CostoInventarioTableRow>(SortColumn, SortDirection);


            string consultabase = $@"
               select ci.Id, p.Nombre as PeriodoPago, m.Nombre as Moneda, ci.Costo, ci.FechaInicio, ci.FechaFin, ci.Activo,
                ai.Marca, ai.Modelo, ai.NoSerie, ci.PeriodoProyecto, ai.Descripcion
                from CostoInventarioProyecto ci 
                inner join ActivoInventario ai on ci.ActivoInventarioId = ai.Id
                inner join Moneda m on ci.MonedaId  = m.Id
                inner join PeriodoPago p on ci.PeriodoPagoId = p.Id
                where ci.IdProyecto='{ProyectoId}'
            ";

            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({consultabase}) as data ";
            string sqlCount = $"set dateformat ymd; select count(id) from ({consultabase}) as data ";

            string w = $" where (1=1) ";


            if (!string.IsNullOrEmpty(Buscar))
            {
                w = w + $" and (  Marca + NoSerie +  Modelo + Moneda + PeriodoPago like '%{Buscar}%') ";
            }

       
            sql = sql + w;
            sqlCount = sqlCount + w;

            string sqlPage = $@"set dateformat ymd; SELECT  *
                    FROM    ( 
                    {sql}
                            ) AS RowConstrainedResult
                    WHERE   RowNum >= {((page - 1) * pagesize) + 1}
                        AND RowNum < { (((page - 1) * pagesize) + 1) + pagesize  }
                    ORDER BY RowNum";

            FileLog.Log(sqlPage);
            try
            {
                p.Resultados = db.Database.SqlQuery<CostoInventarioTableRow>(sqlPage, new SqlParameter("", "")).ToList();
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



        public CostoInventarioProyecto GetCostoInventarioById(int id)
        {
            CostoInventarioProyecto c  = db.CostosInventarioProyecto.Find(id);
            if (c == null)
            {
                throw new Exception("El costo no existe");
            }
            return (c);
        }


        public CostoInventarioProyecto AddCostoInvetario(CostoInventarioProyecto c)
        {
            CostoInventarioProyecto tmp = db.CostosInventarioProyecto.
                Where(x => x.ActivoInventarioId == c.ActivoInventarioId
                && x.IdProyecto == c.IdProyecto).SingleOrDefault();
            if (tmp != null)
            {
                tmp.MonedaId = c.MonedaId;
                tmp.PeriodoPagoId = c.PeriodoPagoId;
                tmp.Costo = c.Costo;
                tmp.Activo = true;
            }
            else {
                if (c.PeriodoProyecto)
                {
                    c.FechaInicio = null;
                    c.FechaFin = null;
                }
                c.Activo = true;
                db.CostosInventarioProyecto.Add(c);

            }
            db.SaveChanges();
            return c;

        }

        public CostoInventarioProyecto UpdateCostoInvetario(CostoInventarioProyecto c, int id)
        {
            CostoInventarioProyecto tmp = db.CostosInventarioProyecto.Find(id);
            if (tmp == null)
            {
                throw new Exception("El costo para el activo no existe");
            }

            tmp.Costo = c.Costo;
            tmp.FechaInicio = c.FechaInicio;
            tmp.MonedaId = c.MonedaId;
            tmp.PeriodoProyecto = c.PeriodoProyecto;
            tmp.Activo = true;
            if (c.PeriodoProyecto)
            {
                tmp.FechaInicio = null;
                tmp.FechaFin = null;
            }
            else {
                if (c.FechaFin != null)
                {
                    tmp.FechaFin = c.FechaFin;
                }

                if (c.FechaInicio != null)
                {
                    tmp.FechaInicio = c.FechaInicio;
                }
            }

            
            tmp.PeriodoPagoId = c.PeriodoPagoId;

            db.SaveChanges();
            return c;

        }


        public bool DeleteCostosInventario(int[] ids)
        {
            //foreach (int id in ids)
            //{
            //    CostoInventarioProyecto c = db.CostosInventarioProyecto.Find(id);
            //    if (c != null)
            //    {
            //        List<InventarioProyecto> activos = db.InventarioProyectos.Where(x => x.IdProyecto == c.IdProyecto
            //        && x.ActivoInventarioId == c.ActivoInventarioId).ToList();

            //        List<CostoProyecto> l = db.CostosProyecto.Where(x => x.CostoInventarioProyectoId == id).ToList();
            //        if (l.Count > 0) {
            //            db.CostosProyecto.RemoveRange(l);
            //        }

            //        if (activos.Count > 0) {
            //            db.InventarioProyectos.RemoveRange(activos);
            //        }

            //        db.CostosInventarioProyecto.Remove(c);
            //        db.SaveChanges();
            //    }
            //}

            return true;
        }

        public bool UpdateInstanciasCostoInventario(int id)
        {
            return true;
        }

        public bool FinalizaCostoInventario(int id)
        {
            return true;
        }


        public List<ActivoInventario> GetInvetarioFactible(string ProyectoId)
        {
            string sqls = $@"
                select  ai.*  
                from ActivoInventario  ai
                inner join InventarioProyecto ip on ai.Id=ip.ActivoInventarioId and ip.IdProyecto ='{ProyectoId}'
                left join CostoInventarioProyecto ci on ai.Id = ci.ActivoInventarioId and ip.IdProyecto =ci.IdProyecto
                where ci.Id is null 
                ";

            return db.Database.SqlQuery<ActivoInventario>(sqls, new SqlParameter("", "")).ToList();

        }


        public ActivoInventario GetActivobyId(int id) {
            ActivoInventario ac = db.ActivosInventario.Find(id);
            if (ac == null) {
                throw new Exception("El activo no existe");
            }
            return ac;
        }

        #endregion



        #region Soporte
        public List<Rol> GetRoles()
        {
            return db.Rol.OrderBy(x => x.Nombre).ToList(); ;
        }

        public List<PeriodoPago> GetPeriodosPago()
        {
            return db.PeriodosPago.OrderBy(x => x.Nombre).ToList(); ;
        }

        public List<Proyecto> GetProyectos()
        {
            return db.Proyecto.Where(x => x.Status == 0).OrderBy(x => x.Nombre).ToList().Select(x => new Proyecto()
            {
                Nombre = x.Nombre,
                IdProyecto = x.IdProyecto
            }).ToList();
        }

        public List<Moneda> GetMonedas()
        {
            return db.Monedas.OrderBy(x => x.Nombre).ToList().Select(x => new Moneda()
            {
                Nombre = x.Nombre,
                Id = x.Id
            }).ToList();
        }

        public List<SitioLaboral> GetSitioProyecto(string Id)
        {
            return db.SitioLaboral.Where(x => x.IdProyecto == Id).OrderBy(x => x.Nombre).ToList().Select(x => new SitioLaboral()
            {
                Nombre = x.Nombre,
                IdSitioLaboral = x.IdSitioLaboral
            }).ToList();
        }


        public List<LoteProyecto> GetTipoLoteProyecto()
        {

            return db.LoteProyecto.Include("TipoLote").ToList();


        }

        #endregion

        #region Crud costos

        public PaginaResultados<CostoTableRow> GetPaginaResultados(string ProyectoId, string Buscar, StringDictionary Params,
            int page, int pagesize, string SortColumn, string SortDirection)
        {
            string fi = "";
            string ff = "";
            string tipoec = "";
            string MonedaId = "";
            string costoi = "";
            string costof = "";

            DateTime fid = DateTime.Now;
            DateTime ffd = DateTime.Now;


            if (Params != null) {
                if (Params.ContainsKey("costoi"))
                {
                    costoi = Params["costoi"];
                    if (!decimal.TryParse(costoi, out decimal d)) {
                        costoi = "";
                    }
                }

                if (Params.ContainsKey("costof"))
                {
                    costof = Params["costof"];
                    if (!decimal.TryParse(costof, out decimal d))
                    {
                        costof = "";
                    }
                }


                if (Params.ContainsKey("monedaid"))
                {
                    MonedaId = Params["monedaid"];
                }

                if (Params.ContainsKey("fechainicio"))
                {

                    fi = Params["fechainicio"];
                    try
                    {
                        fid = DateTime.Parse(fi);
                    }
                    catch (Exception)
                    {
                        fi = "";
                    }

                }

                if (Params.ContainsKey("fechafin"))
                {
                    ff = Params["fechafin"];
                    try
                    {
                        ffd = DateTime.Parse(ff);
                    }
                    catch (Exception)
                    {
                        ff = "";
                    }
                }


                if (Params.ContainsKey("tipoentradacosto"))
                {
                    tipoec = Params["tipoentradacosto"];
                    try
                    {
                        TipoEntradaCosto test = (TipoEntradaCosto)int.Parse(tipoec);
                    }
                    catch (Exception)
                    {
                        ff = "";
                    }
                }
            }


            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "Fecha";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "DESC";
            }

            PaginaResultados<CostoTableRow> p = new PaginaResultados<CostoTableRow>(SortColumn, SortDirection);


            string consultabase = $@"
               select cp.Id, cp.Descripcion,cp.Fecha, cp.Costo, cp.Desechable, cp.TipoEntrada  as TipoEntradaId, cp.IdProyecto,
                 CASE cp.TipoEntrada  
                         WHEN 0 THEN 'Sin clasificar'  
                         WHEN 1 THEN 'Inventario'  
                         WHEN 2 THEN 'Nómina empleado'  
                         WHEN 3 THEN 'Nómina rol'  
		                 WHEN 4 THEN 'Catálogo'  
                         ELSE 'Desconocida'  
                      END as TipoEntrada,  
                m.Nombre as Moneda,  m.Id as MonedaId,
                case when ai.Descripcion  is not null  then ai.Descripcion   else '' end as Activo,
                case when ai.NoSerie  is not null  then ai.NoSerie   else '' end as NoSerie,
                case when ai.Marca  is not null  then ai.Marca   else '' end as Marca,
                case when ai.Modelo  is not null  then ai.Modelo   else '' end as Modelo,
                case when emp.Nombre is not null  then emp.Nombre + ' ' + emp.Apellidos  else '' end as Empleado, 
                case when r.Nombre is not null  then r.Nombre  else '' end as Rol,
				case when cc.Nombre is not null  then cc.Nombre  else '' end as CategoriaCosto,
				case when tc.Nombre is not null  then tc.Nombre  else '' end as TipoCosto
                  from 
                CostoProyecto cp
                inner join Moneda m on cp.MonedaId = m.Id 
                left join CostoInventarioProyecto cip on cp.CostoInventarioProyectoId = cip.Id
				left join ActivoInventario ai on cip.ActivoInventarioId = ai.Id
                left join Empleado emp on cp.IdEmpleado = emp.IdEmpleado
                left join Rol r on cp.IdRol = r.IdRol
				left join CategoriaCosto cc on cp.CategoriaCostoId= cc.Id
				left join TipoCosto tc on cp.TipoCostoId= tc.Id
                where cp.IdProyecto='{ProyectoId}'
            ";

            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({consultabase}) as data ";
            string sqlCount = $"set dateformat ymd; select count(id) from ({consultabase}) as data ";

            string w = $" where (1=1) ";


            if (!string.IsNullOrEmpty(Buscar))
            {
                w = w + $" and ( Descripcion + Marca + NoSerie +  Modelo + Activo + Empleado + Rol like '%{Buscar}%') ";
            }


            if (fi != "" && ff != "")
            {
                w = w + $" and ( Fecha between '{fid.ToString("yyyy/MM/dd 00:00:00", CultureInfo.InvariantCulture)}' and '{ffd.ToString("yyyy/MM/dd 23:59:59", CultureInfo.InvariantCulture)}') ";
            }
            else {
                if (fi != "" && ff == "") {
                    w = w + $" and ( Fecha >= '{fid.ToString("yyyy/MM/dd 00:00:00", CultureInfo.InvariantCulture)}' ) ";
                }

                if (fi == "" && ff != "")
                {
                    w = w + $" and ( Fecha <= '{ffd.ToString("yyyy/MM/dd 00:00:00", CultureInfo.InvariantCulture)}' ) ";
                }

            }

            if (costoi != "" && costof != "")
            {
                w = w + $" and ( Costo between {costoi} and {costof} or Costo between {costof} and {costoi} )";
            }
            else
            {
                if (costoi != "" && costof == "")
                {
                    w = w + $" and ( Costo >= {costoi} ) ";
                }

                if (costoi == "" && costof != "")
                {
                    w = w + $" and ( Costo <= {costof} ) ";
                }

            }


            if (tipoec != "")
            {
                w = w + $" and ( TipoEntradaId={tipoec}) ";
            }

            if (MonedaId != "")
            {
                w = w + $" and ( MonedaId='{MonedaId}') ";
            }

            sql = sql + w;
            sqlCount = sqlCount + w;

            string sqlPage = $@"set dateformat ymd; SELECT  *
                    FROM    ( 
                    {sql}
                            ) AS RowConstrainedResult
                    WHERE   RowNum >= {((page - 1) * pagesize) + 1}
                        AND RowNum < { (((page - 1) * pagesize) + 1) + pagesize  }
                    ORDER BY RowNum";

           //FileLog.Log(sqlPage);
            try
            {
                p.Resultados = db.Database.SqlQuery<CostoTableRow>(sqlPage, new SqlParameter("", "")).ToList();
                p.TamanoPagina = pagesize;
                p.PaginaActual = page;
                p.ConteoTotal = db.Database.SqlQuery<int>(sqlCount, new SqlParameter("", "")).ToList()[0];

            }
            catch (Exception ex)
            {
                FileLog.Log(ex.ToString() );
                throw ex;
            }
   

            return p;
        }



        public bool DeleteCosts(int[] ids) {
            foreach (int id in ids) {
                CostoProyecto c = db.CostosProyecto.Find(id);
                if (c != null) {
                    switch (c.TipoEntrada) {

                        default:
                            break;
                    }

                    db.CostosProyecto.Remove(c);
                    db.SaveChanges();
                }
            }

            return true;
        }


        public CostoProyecto GetCostoById(int id, TipoEntradaCosto tipo) {
            CostoProyecto c = null;
            c = db.CostosProyecto.Find(id);
            if (c == null) {
                throw new Exception("El costo no existe");
            }

            switch (tipo) {


                default:
                    break;
            }

            //Creamos uan acopia para evitar referencias circulares
            return (CostoSinReferencias(c));
        }


        private CostoProyecto CostoSinReferencias(CostoProyecto c) {
            CostoProyecto cnew = new CostoProyecto();
            //{
            //     CostoInventarioProyectoId = null,
            //    CategoriaCostoId = c.CategoriaCostoId,
            //    Costo = c.Costo,
            //    Descripcion = c.Descripcion,
            //    Desechable = c.Desechable,
            //    Fecha = c.Fecha,
            //    Id = c.Id,
            //    IdEmpleado = c.IdEmpleado,
            //    IdProyecto = c.IdProyecto,
            //    IdRol = c.IdRol,
            //    TipoCostoId = c.TipoCostoId,
            //    MonedaId = c.MonedaId,
            //    TipoEntrada = c.TipoEntrada
            //};

            return cnew;
        }

        public CostoProyecto UpdateCosto(CostoProyecto c, int id)
        {
            //CostoProyecto tmp = null;
            //switch (c.TipoEntrada)
            //{
            //    case TipoEntradaCosto.CatalogoCosto:
            //        tmp = UpdateCostoCLasificado(c, id);
            //        break;

            //    case TipoEntradaCosto.Invetario:
            //        break;

            //    case TipoEntradaCosto.Rol:
            //        break;

            //    case TipoEntradaCosto.SinClasificar:
            //        tmp = UpdateCostoSinClasificar(c, id);
            //        break;

            //    case TipoEntradaCosto.Usuario:
            //        break;

            //}

            //Creamos uan acopia para evitar referencias circulares
            // return (CostoSinReferencias(tmp));
            return null;
        }

        private CostoProyecto UpdateCostoSinClasificar(CostoProyecto c, int id )
        {

            CostoProyecto tmp = db.CostosProyecto.Find(id);
            if (tmp == null)
            {
                throw new Exception("Proyecto inexistente");
            }

            tmp.Fecha = c.Fecha;
            tmp.MonedaId = c.MonedaId;
            tmp.Costo = c.Costo;
            tmp.Descripcion = c.Descripcion;
            tmp.Desechable = c.Desechable;

            db.SaveChanges();
            return tmp;
        }

        private CostoProyecto UpdateCostoCLasificado(CostoProyecto c, int id)
        {
            CostoProyecto tmp = db.CostosProyecto.Find(id);
                if (tmp == null) {
                throw new Exception("Proyecto inexistente");
            }

            tmp.Fecha = c.Fecha;
            tmp.MonedaId = c.MonedaId;
            tmp.Costo = c.Costo;
            tmp.Descripcion = c.Descripcion;
            tmp.Desechable = c.Desechable;
            
            db.SaveChanges();
            return tmp;
        }

  


        public CostoProyecto AddCosto(CostoProyecto c)
        {
            CostoProyecto tmp=null;
            //switch (c.TipoEntrada)
            //{
            //    case TipoEntradaCosto.CatalogoCosto:
            //        tmp = AddCostoCLasifiacdo(c);
            //        break;

            //    case TipoEntradaCosto.Invetario:
            //        break;

            //    case TipoEntradaCosto.Rol:
            //        break;

            //    case TipoEntradaCosto.SinClasificar:
            //        tmp=AddCostoSinClasificar(c);
            //        break;

            //    case TipoEntradaCosto.Usuario:
            //        break;

            //}

            return tmp;
        }


        private CostoProyecto AddCostoSinClasificar(CostoProyecto c) {
            CostoProyecto tmp = new CostoProyecto()
            {
                IdProyecto = c.IdProyecto,
                Fecha = c.Fecha,
                MonedaId = c.MonedaId,
                Costo = c.Costo,
                Descripcion = c.Descripcion,
                Desechable = c.Desechable,
                TipoEntrada = c.TipoEntrada
            };

            db.CostosProyecto.Add(tmp);
            db.SaveChanges();
            return tmp;
        }


        private CostoProyecto AddCostoCLasifiacdo(CostoProyecto c)
        {
            //CostoProyecto tmp = new CostoProyecto()
            //{
            //    IdProyecto = c.IdProyecto,
            //    Fecha = c.Fecha,
            //    MonedaId = c.MonedaId,
            //    Costo = c.Costo,
            //    Descripcion = c.Descripcion,
            //    Desechable = c.Desechable,
            //    TipoEntrada = c.TipoEntrada,
            //    TipoCostoId = c.TipoCostoId,
            //    CategoriaCostoId= c.CategoriaCostoId
            //};

            //db.CostosProyecto.Add(tmp);
            //db.SaveChanges();
            //return tmp;

            return null;
        }



        #endregion


        #region Tipos Costo



        public TreeNodeUI AddTipoCosto(string Nombre, string CategoriaId)
        {
            if (db.TiposCosto.Where(x => x.Nombre.ToLower() == Nombre.ToLower()
            && x.CategoriaCostoId == CategoriaId).Count() > 0)
            {
                throw new Exception("El nombre del tipo ya existe");
            }

            TipoCosto c = new TipoCosto() { Nombre = Nombre, CategoriaCostoId = CategoriaId };
            db.TiposCosto.Add(c);
            db.SaveChanges();

            return new TreeNodeUI() { id = c.Id.ToString(), text = c.Nombre, imageHtml = ICON_TYPE };
        }

        public TreeNodeUI UpdateTipoCosto(string Nombre, int Id)
        {
            TipoCosto c = db.TiposCosto.Find(Id);
            if (c == null)
            {
                throw new Exception("El tipo no existe");
            }

            if (db.TiposCosto.Where(x => x.Nombre.ToLower() == Nombre.ToLower()
            && x.CategoriaCostoId == c.CategoriaCostoId
            && x.Id != Id).Count() > 0)
            {
                throw new Exception("El nombre del tipo ya existe");
            }

            c.Nombre = Nombre;
            db.SaveChanges();

            return new TreeNodeUI() { id = c.Id.ToString(), text = c.Nombre, imageHtml = ICON_TYPE };
        }

        public bool DelTipo(int Id)
        {
            TipoCosto c = db.TiposCosto.Find(Id);
            if (c == null)
            {
                throw new Exception("El tipo no existe");
            }

            //if (c.Activos.Count > 0)
            //{
            //    throw new Exception("El tipo tiene activos asociados");
            //}

            db.TiposCosto.Remove(c);
            db.SaveChanges();

            return true;
        }

        #endregion


        #region Categorias
        public List<TreeNodeUI> GetTree()
        {
            List<TreeNodeUI> l = new List<TreeNodeUI>();

            foreach (CategoriaCosto c in db.CategoriasCosto.OrderBy(x => x.Nombre).ToList())
            {
                TreeNodeUI n = new TreeNodeUI()
                {
                    id = c.Id,
                    text = c.Nombre,
                    imageHtml = ICON_CATEGORY
                };

                foreach (TipoCosto t in db.TiposCosto.
                    Where(x => x.CategoriaCostoId == c.Id).
                    OrderBy(x => x.Nombre).ToList())
                {
                    n.children.Add(new TreeNodeUI()
                    {
                        id = t.Id.ToString(),
                        text = t.Nombre,
                        imageHtml = ICON_TYPE
                    });
                }

                l.Add(n);
            }

            return l;
        }


        public TreeNodeUI AddCategoria(string Nombre)
        {
            if (db.CategoriasCosto.Where(x => x.Nombre.ToLower() == Nombre.ToLower()).Count() > 0)
            {
                throw new Exception("El nombre de la categoría ya existe");
            }

            CategoriaCosto c = new CategoriaCosto() { Nombre = Nombre };
            db.CategoriasCosto.Add(c);
            db.SaveChanges();

            return new TreeNodeUI() { id = c.Id, text = c.Nombre, imageHtml = ICON_CATEGORY };
        }

        public TreeNodeUI UpdateCategoria(string Nombre, string Id)
        {
            CategoriaCosto c = db.CategoriasCosto.Find(Id);
            if (c == null)
            {
                throw new Exception("La categoría no existe");
            }

            if (db.CategoriasCosto.Where(x => x.Nombre.ToLower() == Nombre.ToLower()
            && x.Id != Id).Count() > 0)
            {
                throw new Exception("El nombre de la categoría ya existe");
            }

            c.Nombre = Nombre;
            db.SaveChanges();

            return new TreeNodeUI() { id = c.Id, text = c.Nombre, imageHtml = ICON_CATEGORY };
        }

        public bool DelCategoria(string Id)
        {
            CategoriaCosto c = db.CategoriasCosto.Find(Id);
            if (c == null)
            {
                throw new Exception("La categoría no existe");
            }


            if (c.Tipos.Count > 0)
            {
                throw new Exception("La categoría tiene tipos asociados");
            }

            db.TiposCosto.RemoveRange(c.Tipos);
            db.CategoriasCosto.Remove(c);
            db.SaveChanges();

            return true;
        }


        #endregion


    }
}
