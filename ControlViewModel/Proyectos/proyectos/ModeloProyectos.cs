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

namespace ControlViewModel.Proyectos.proyectos
{
    public class ModeloProyectos
    {
        private string _IdProyecto;

        public string IdProyecto
        {
            get { return _IdProyecto; }
            set { _IdProyecto = value; }
        }

        private short _Status;

        public short Status
        {
            get { return _Status; }
            set { _Status = value; }
        }

        private ARGUZCTLEntities db;

        public ModeloProyectos() {
            db = new ARGUZCTLEntities();

        }

        public static List<Proyecto> obtieneProyectos(bool todos) {
            List<Proyecto> proyectos;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                if (todos)
                    proyectos = db.Proyecto.ToList();
                else// solo abiertos
                    proyectos = db.Proyecto.Where(x => x.Status == (short)StatusProyecto.Abierto).ToList();
                db.Dispose();
            }
            catch (Exception ex)
            {
                proyectos = null;
            }

            return proyectos;
        }

        public static bool cerrarProyecto(string IdProyecto) {
            bool result = false;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                Proyecto p = db.Proyecto.Find(IdProyecto);
                if (p != null)
                {
                    p.Status = (short)StatusProyecto.Cerrado;
                    db.SaveChanges();
                    result = true;
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error cerrarProyecto: " + ex.ToString());
            }
            return result;
        }

        public static bool abrirProyecto(string IdProyecto) {
            bool result = false;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
                Proyecto p = db.Proyecto.Find(IdProyecto);
                if (p != null)
                {
                    p.Status = (short)StatusProyecto.Abierto;
                    db.SaveChanges();
                    result = true;
                }
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log("Error abrirProyecto: " + ex.ToString());
            }
            return result;
        }

        public static bool proyectoAbierto(string IdProyecto) {
            bool result = false;
            try
            {
                ARGUZCTLEntities db = new ARGUZCTLEntities();
            }
            catch (Exception ex)
            {

            }
            return result;
        }



        #region Costos

        public decimal GetCostoTotalProyecto(string IdProyecto, string MonedaId) {
            decimal d = 0;
            decimal tmp = CostoVariosProyecto(IdProyecto, MonedaId);
            if (tmp != -1) d += tmp;

            tmp = CostoInventarioProyecto(IdProyecto, MonedaId);
            if(tmp!=-1) d += tmp;

            tmp = CostoNominaProyecto(IdProyecto, false, MonedaId);
            if (tmp != -1) d += tmp;

            return d;
        }


        public decimal CostoVariosProyecto(string IdProyecto, string MonedaId)
        {
            decimal Costo = 0;

            Proyecto p = db.Proyecto.Find(IdProyecto);
            List<ConversionMoneda> conversiones = db.ConversionesMoneda.ToList();

            try
            {
                if (p.FechaFinalizacion.HasValue && p.FechaInicio.HasValue)
                {
                    double days = ((DateTime)p.FechaFinalizacion - (DateTime)p.FechaInicio).TotalDays;

                    

                    PaginaResultados<CostoProyectoTableRow> Datos = this.GetPaginaResultadosCostos(IdProyecto, "",
                        new StringDictionary(), 1, 10000, null, null);

                    foreach (var item in Datos.Resultados)
                    {
                        int Periodo = int.Parse(item.PeriodoPagoId.Replace("P", ""));
                        decimal factor = 1;
                        if (MonedaId != item.MonedaId)
                        {
                            if (conversiones.Where(x => x.Origen == item.MonedaId && x.Destino == MonedaId).Count() > 0)
                            {
                                factor = conversiones.Where(x => x.Origen == item.MonedaId && x.Destino == MonedaId).First().Unitario;
                            }
                            else
                            {
                                if (conversiones.Where(x => x.Origen == MonedaId && x.Destino == item.MonedaId).Count() > 0)
                                {
                                    if (conversiones.Where(x => x.Origen == MonedaId && x.Destino == item.MonedaId).First().Unitario != 0)
                                    {
                                        factor = 1 / conversiones.Where(x => x.Origen == MonedaId && x.Destino == item.MonedaId).First().Unitario;
                                    }
                                }
                            }
                        }

                        if (Periodo != 0)
                        {
                            decimal intervalo = (decimal)days / (decimal)Periodo;
                            Costo += (intervalo * (item.Total * factor));

                        }
                        else
                        {
                            Costo += (item.Total * factor);
                        }
                    }


                    return Costo;
                }
                else
                {
                    return -1;
                }
            }
            catch (Exception ex)
            {
                return -1;
            }


        }




        public void DelCostos(int[] Ids)
        {

            foreach (int i in Ids) {
                CostoProyecto c = db.CostosProyecto.Find(i);
                if (c != null) {
                    db.CostosProyecto.Remove(c);
                }
           }

            db.SaveChanges();

        }

            public void AddUpdateCosto(CostoProyectoTableRow model, string IdEmpleado) {
            CostoProyecto c;
            if (model.Id == 0)
            {
                c = new CostoProyecto()
                {
                    Cantidad = model.Cantidad,
                    Costo = model.Costo,
                    Descripcion = model.Descripcion,
                    Desechable = model.Desechable,
                    EsRecurrente = model.EsRecurrente,
                    Fecha = DateTime.Now,
                    IdEmpleado = IdEmpleado,
                    IdProyecto = model.IdProyecto,
                    MonedaId = model.MonedaId,
                    PeriodoPagoId = model.PeriodoPagoId,
                    TipoEntrada = TipoEntradaCosto.SinClasificar
                };

                if (!c.EsRecurrente) {
                    c.PeriodoPagoId = PeriodoPago.SinPeriodo;
                }
                db.CostosProyecto.Add(c);
                db.SaveChanges();

            }
            else {
                 c = db.CostosProyecto.Find(model.Id);
                if (c != null)
                {
                    c.Costo = model.Costo;
                    c.Cantidad = model.Cantidad;
                    c.MonedaId = model.MonedaId;
                    c.PeriodoPagoId = model.PeriodoPagoId;
                    c.Descripcion = model.Descripcion;
                    c.Desechable = model.Desechable;
                    c.EsRecurrente = model.EsRecurrente;
                    c.Fecha = DateTime.Now;
                    if (!c.EsRecurrente)
                    {
                        c.PeriodoPagoId = PeriodoPago.SinPeriodo;
                    }
                    db.SaveChanges();

                }
                else
                {
                    throw new Exception("No existe el costo");
                }
            }

          

        }


        public CostoProyectoTableRow ObtieneCostoById(int Id) {
            string bdQuery = $@"
                        select cp.Id, cp.Fecha, cp.MonedaId , m.Nombre as Moneda, cp.Costo, cp.Cantidad, cp.Costo * cp.Cantidad as Total, cp.Descripcion , cp.Desechable ,  
                        case when cp.CategoriaCostoId is null  then 0 else cp.CategoriaCostoId end as CategoriaCostoId, 
                        case when c.Nombre is null  then '' else c.Nombre end as Categoria, 
                        cp.EsRecurrente , cp.PeriodoPagoId , p.Nombre as Periodo
                        from CostoProyecto  cp
                        inner join Moneda m on cp.MonedaId = m.Id
                        left join PeriodoPago p on cp.PeriodoPagoId = p.Id
                        left join CategoriaCosto c on cp.CategoriaCostoId = c.Id
                        where cp.Id={Id}
                             ";

            CostoProyectoTableRow item = db.Database.SqlQuery<CostoProyectoTableRow>(bdQuery, new SqlParameter("", ""))
                .Take(1).Single();

            return item;
        }

        public PaginaResultados<CostoProyectoTableRow> GetPaginaResultadosCostos(string IdProyecto, string buscar, StringDictionary Params,
int page, int pagesize, string SortColumn, string SortDirection)
        {


            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "Fecha";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "ASC";
            }

            PaginaResultados<CostoProyectoTableRow> p = new PaginaResultados<CostoProyectoTableRow>(SortColumn, SortDirection);


            string bdQuery = $@"
                        select cp.Id, cp.Fecha, cp.MonedaId , m.Nombre as Moneda, cp.Costo, cp.Cantidad, cp.Costo * cp.Cantidad as Total, cp.Descripcion , cp.Desechable ,   
                        case when cp.CategoriaCostoId is null  then 0 else cp.CategoriaCostoId end as CategoriaCostoId, 
                        case when c.Nombre is null  then '' else c.Nombre end as Categoria, 
                        cp.EsRecurrente , cp.PeriodoPagoId , p.Nombre as Periodo
                        from CostoProyecto  cp
                        inner join Moneda m on cp.MonedaId = m.Id
                        left join PeriodoPago p on cp.PeriodoPagoId = p.Id
                        left join CategoriaCosto c on cp.CategoriaCostoId = c.Id
                        where  cp.IdProyecto ='{IdProyecto}'
                             ";


            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({bdQuery}) as data ";
            string sqlCount = $"set dateformat ymd; select count(*) from ({bdQuery}) as data ";

            string w = $" where (1=1) ";

            sql += w;
            sqlCount += w;

            string sqlPage = $@"set dateformat ymd; SELECT  *
                    FROM    ( 
                    {sql}
                            ) AS RowConstrainedResult
                    WHERE   RowNum >= {((page - 1) * pagesize) + 1}
                        AND RowNum < { (((page - 1) * pagesize) + 1) + pagesize  }
                    ORDER BY RowNum";


            try
            {
                p.Resultados = db.Database.SqlQuery<CostoProyectoTableRow>(sqlPage, new SqlParameter("", "")).ToList();
                p.TamanoPagina = pagesize;
                p.PaginaActual = page;
                p.ConteoTotal = db.Database.SqlQuery<int>(sqlCount, new SqlParameter("", "")).ToList()[0];
            }
            catch (Exception ex)
            {

                throw ex;
            }


            return p;
        }

        #endregion

        #region Invetarios


        public decimal CostoInventarioProyecto(string IdProyecto, string MonedaId)
        {
            decimal Costo = 0;

            Proyecto p = db.Proyecto.Find(IdProyecto);
            List<ConversionMoneda> conversiones = db.ConversionesMoneda.ToList();

            try
            {
                if (p.FechaFinalizacion.HasValue && p.FechaInicio.HasValue)
                {
                    double days = ((DateTime)p.FechaFinalizacion - (DateTime)p.FechaInicio).TotalDays;

                    PaginaResultados<CostoInvetarioTableRow> Datos = this.GetPaginaResultadosInvetario(IdProyecto, "",
                        new StringDictionary(), 1, 10000, null, null);

                    foreach (var item in Datos.Resultados) {
                        int Periodo = int.Parse(item.PeriodoPagoId.Replace("P", ""));
                        decimal factor = 1;
                        if (MonedaId != item.MonedaId)
                        {
                            if (conversiones.Where(x => x.Origen == item.MonedaId && x.Destino == MonedaId).Count() > 0)
                            {
                                factor = conversiones.Where(x => x.Origen == item.MonedaId && x.Destino == MonedaId).First().Unitario;
                            }
                            else
                            {
                                if (conversiones.Where(x => x.Origen == MonedaId && x.Destino == item.MonedaId).Count() > 0)
                                {
                                    if (conversiones.Where(x => x.Origen == MonedaId && x.Destino == item.MonedaId).First().Unitario != 0)
                                    {
                                        factor = 1 / conversiones.Where(x => x.Origen == MonedaId && x.Destino == item.MonedaId).First().Unitario;
                                    }
                                }
                            }
                        }

                        if (Periodo != 0)
                        {
                            decimal intervalo = (decimal)days / (decimal)Periodo;
                            Costo += (intervalo * (item.Costo * factor));

                        }
                        else {
                            Costo += (item.Costo * factor);
                        }
                    }
                  

                    return Costo;
                }
                else
                {
                    return -1;
                }
            }
            catch (Exception ex)
            {
                return -1;
            }

            
        }


        public CostoInvetarioTableRow ObtieneInvetarioById(string ProyectoId, int id) {
            CostoInvetarioTableRow ci = new CostoInvetarioTableRow() { ActivoInventarioId = id, IdProyecto =ProyectoId };

            ActivoInventario a = db.ActivosInventario.Find(id);

            CostoInventarioProyecto costo = db.CostosInventarioProyecto.Where(x => x.ActivoInventarioId == id
                 && x.IdProyecto == ProyectoId).SingleOrDefault();

            if (costo != null)
            {
            
                ci.Costo = costo.Costo;
                ci.MonedaId = costo.MonedaId;
                ci.PeriodoPagoId = costo.PeriodoPagoId;
                if (a != null)
                {
                    ci.CategoriaInventarioId = a.CategoriaInventarioId;
                }

            }
 

            return ci;
        }


        public List<CategoriaInventario> GetCategoriasInventario() {

            string sqls = $@" select distinct ci.Id, ci.Nombre  
                         from CategoriaInventario  ci
                         inner join ActivoInventario  ai on ci.id= ai.CategoriaInventarioId
                            order by ci.Nombre  
                            ";

            return db.Database.SqlQuery<CategoriaInventario>(sqls, new SqlParameter("", "")).ToList()
                .Select(x => new CategoriaInventario() { Nombre = x.Nombre, Id = x.Id }).ToList();

        }

        public ActivoInventario GetActivoInvetarioById(int Id) {
            return db.ActivosInventario.Find(Id);
        }

        public List<ActivoInventario> ObtieneActivosCategoriaInventario(string CategoriaId, string ProyectoId) {
            string sqls = $@"
   			select *  
				from ActivoInventario ai 
			where 
			ai.CategoriaInventarioId='{CategoriaId}' and
			ai.Id not in (
				select ActivoInventarioId from InventarioProyecto where IdProyecto ='{ProyectoId}'
			)
            ";
           
            return db.Database.SqlQuery<ActivoInventario>(sqls, new SqlParameter("",""))
                .ToList().Select(x => new ActivoInventario()
                {
                    CategoriaInventarioId = x.CategoriaInventarioId,
                    CodigoBarras = x.CodigoBarras,
                    Costeable = x.Costeable,
                    Descripcion = x.Descripcion,
                    Marca = x.Marca,
                    Modelo = x.Modelo,
                    NoSerie = x.NoSerie,
                    Id = x.Id,
                    TipoActivoInventarioId = x.TipoActivoInventarioId
                }).ToList();
        }


        public bool RemoveInventario(string ProyectoId, int[] Ids) {
            foreach (int ActivoId in Ids)
            {
                CostoInventarioProyecto ci = db.CostosInventarioProyecto.Where(x => x.ActivoInventarioId == ActivoId
          && x.IdProyecto == ProyectoId).SingleOrDefault();

                InventarioProyecto activo = db.InventarioProyectos.Where(x => x.IdProyecto == ProyectoId
              && x.ActivoInventarioId == ActivoId).SingleOrDefault();

                if (ci != null) db.CostosInventarioProyecto.Remove(ci);

                if (activo != null) db.InventarioProyectos.Remove(activo);
                db.SaveChanges();
            }

            return true;
        }


        public bool AddUpdateInventario(CostoInvetarioTableRow model) {

            InventarioProyecto activo = db.InventarioProyectos.Where(x => x.IdProyecto == model.IdProyecto
            && x.ActivoInventarioId == model.ActivoInventarioId).SingleOrDefault();

            if (activo == null)
            {
                activo = new InventarioProyecto()
                {
                    ActivoInventarioId = model.ActivoInventarioId,
                    IdProyecto = model.IdProyecto
                };
                db.InventarioProyectos.Add(activo);
            }
          

            CostoInventarioProyecto ci = db.CostosInventarioProyecto.Where(x => x.ActivoInventarioId == model.ActivoInventarioId
                 && x.IdProyecto == model.IdProyecto).SingleOrDefault();

            if (ci == null)
            {
                ci = new CostoInventarioProyecto()
                {
                    PeriodoProyecto = true,
                    Activo = true,
                    ActivoInventarioId = model.ActivoInventarioId,
                    Costo = model.Costo,
                    IdProyecto = model.IdProyecto,
                    MonedaId = model.MonedaId,
                    PeriodoPagoId = model.PeriodoPagoId
                };
                db.CostosInventarioProyecto.Add(ci);
            }
            else {

                ci.PeriodoProyecto = true;
                ci.Activo = true;
                ci.ActivoInventarioId = model.ActivoInventarioId;
                ci.Costo = model.Costo;
                ci.IdProyecto = model.IdProyecto;
                ci.MonedaId = model.MonedaId;
                ci.PeriodoPagoId = model.PeriodoPagoId;
            }

            db.SaveChanges();

            return true;
        }

        public PaginaResultados<CostoInvetarioTableRow> GetPaginaResultadosInvetario(string IdProyecto, string buscar, StringDictionary Params,
    int page, int pagesize, string SortColumn, string SortDirection)
        {


            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "Marca";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "ASC";
            }

            PaginaResultados<CostoInvetarioTableRow> p = new PaginaResultados<CostoInvetarioTableRow>(SortColumn, SortDirection);


            string bdQuery = $@"
					select ip.IdProyecto,  ip.ActivoInventarioId, ai.NoSerie, ai.CodigoBarras, ai.Descripcion, ai.Marca, ai.Modelo, 
                    case  when cip.Costo is null  then 0 else cip.Costo end as Costo, 
                    case when cip.MonedaId is null then 'MXP'  else cip.MonedaId end as MonedaId, 
                    case  when cip.PeriodoPagoId is null then 'P30' else cip.PeriodoPagoId end as PeriodoPagoId,
                    case when m.Nombre is null then 'Pesos mexicanos' else m.Nombre  end as Moneda,
                    case when p.Nombre is null then 'Mensual' else p.Nombre  end as Periodo
                    from InventarioProyecto ip  
                    inner join ActivoInventario ai on ip.ActivoInventarioId = ai.Id
                    left join CostoInventarioProyecto cip on ip.ActivoInventarioId = cip.ActivoInventarioId and cip.IdProyecto='{IdProyecto}'
                    left join Moneda m on cip.MonedaId =m.Id
                    left join PeriodoPago p on cip.PeriodoPagoId =p.Id
                    where ip.IdProyecto='{IdProyecto}'
                             ";


            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({bdQuery}) as data ";
            string sqlCount = $"set dateformat ymd; select count(IdProyecto) from ({bdQuery}) as data ";

            string w = $" where (1=1) ";

            sql += w;
            sqlCount += w;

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
                p.Resultados = db.Database.SqlQuery<CostoInvetarioTableRow>(sqlPage, new SqlParameter("", "")).ToList();
                p.TamanoPagina = pagesize;
                p.PaginaActual = page;
                p.ConteoTotal = db.Database.SqlQuery<int>(sqlCount, new SqlParameter("", "")).ToList()[0];
            }
            catch (Exception ex)
            {

                throw ex;
            }


            return p;
        }

        #endregion



        #region Nomina

        public void SetNominaDefault(string IdProyecto) {

            string sqls = $@"
                         select distinct r.*  
                         from Rol r 
                         inner join RolEmpleado re on r.IdRol = re.IdRol
                         where re.IdProyecto='{IdProyecto}'
                        ";


            List<Rol> Roles = db.Database.SqlQuery<Rol>(sqls, new SqlParameter("", "")).ToList();
            foreach (Rol r in Roles) {
                CostoRolProyecto cr = db.CostoRolesProyecto.Where(x => x.IdProyecto == IdProyecto
                  && x.IdRol == r.IdRol).SingleOrDefault();
                if (cr == null)
                {
                    cr = new CostoRolProyecto()
                    {
                        IdRol = r.IdRol,
                        IdProyecto = IdProyecto,
                        PeriodoPagoId = r.PeriodoPagoId,
                        MonedaId = r.MonedaId,
                        Costo = r.Costo,
                        Cantidad = 1,
                        TomarDeBitacora = true,
                        PeriodoProyecto = true
                    };
                    db.CostoRolesProyecto.Add(cr);
                }

            }
            db.SaveChanges();

        }


        public bool SetCostoRolNomina(string IdProyecto, string IdRol, decimal Costo, string MonedaId, string PeriodoPagoId)
        {
            CostoRolProyecto cr = db.CostoRolesProyecto.Where(x => x.IdProyecto == IdProyecto
                && x.IdRol == IdRol).SingleOrDefault();
            if (cr != null)
            {
                cr.MonedaId = MonedaId;
                cr.PeriodoPagoId = PeriodoPagoId;
                cr.Costo = Costo;
                db.SaveChanges();
                return true;
            }

            return false;
        }


        public int HeadCountProyecto(string IdProyecto) {
            int h = db.RolEmpleado.Where(x=>x.IdProyecto==IdProyecto).Count();
            return h;
        }


        public decimal CostoNominaProyecto(string IdProyecto, bool DeBitacora, string MonedaId) {
            decimal Costo = 0;

            Proyecto p = db.Proyecto.Find(IdProyecto);
            List<ConversionMoneda> conversiones = db.ConversionesMoneda.ToList(); 
          
            if (!DeBitacora) {
                try
                {
                    if (p.FechaFinalizacion.HasValue && p.FechaInicio.HasValue)
                    {
                        double days = ((DateTime)p.FechaFinalizacion - (DateTime)p.FechaInicio).TotalDays;

                        string bdQuery = $@"
					 select cr.IdProyecto, cr.IdRol, r.PeriodoPagoId, cr.MonedaId, r.Nombre as Rol, 
							 count(distinct re.IdEmpleado) as Headcount, cr.Costo, cr.Costo * count(distinct re.IdEmpleado) as Total, 
							 o.Nombre as Periodo, m.Nombre as Moneda, re.FechaInicio, re.FechaFinalizacion 
							 from RolEmpleado re
							 inner join rol r on re.IdRol = r.IdRol 
							 inner join PeriodoPago o on r.PeriodoPagoId = o.Id
							 inner join CostoRolProyecto cr on re.IdRol = cr.IdRol and cr.IdProyecto='{IdProyecto}'
							 inner join Moneda m on cr.MonedaId = m.id
							 where re.IdProyecto='{IdProyecto}'
							 group by cr.IdProyecto, cr.IdRol, r.PeriodoPagoId , cr.MonedaId, r.Nombre, cr.Costo, o.Nombre , m.Nombre , re.FechaInicio, re.FechaFinalizacion  
                             ";

                        FileLog.Log($"Dias: {days}");
                        FileLog.Log("CostoNominaProyecto\r\n-----------------------------------------------------\r\n");
                        FileLog.Log(bdQuery);


                        List<NominaTableRow> Nomina = db.Database.SqlQuery<NominaTableRow>(bdQuery, new SqlParameter("", "")).ToList();
                        foreach (var item in Nomina)
                        {
                            int Periodo = int.Parse(item.PeriodoPagoId.Replace("P", ""));
                            double itemdays = days;
                            if (item.FechaInicio.HasValue && item.FechaFinalizacion.HasValue)
                            {
                                itemdays = ((DateTime)item.FechaFinalizacion - (DateTime)item.FechaInicio).TotalDays;
                            }

                            FileLog.Log($"itemdays: {itemdays}");
                            FileLog.Log($"Periodo: {Periodo}");
                            decimal factor = 1;
                            if (MonedaId != item.MonedaId)
                            {
                                if (conversiones.Where(x => x.Origen == item.MonedaId && x.Destino == MonedaId).Count() > 0)
                                {
                                    factor = conversiones.Where(x => x.Origen == item.MonedaId && x.Destino == MonedaId).First().Unitario;
                                }
                                else
                                {
                                    if (conversiones.Where(x => x.Origen == MonedaId && x.Destino == item.MonedaId).Count() > 0)
                                    {
                                        if (conversiones.Where(x => x.Origen == MonedaId && x.Destino == item.MonedaId).First().Unitario != 0)
                                        {
                                            factor = 1 / conversiones.Where(x => x.Origen == MonedaId && x.Destino == item.MonedaId).First().Unitario;
                                        }
                                    }
                                }
                            }
                            FileLog.Log($"factor: {factor}");

                            if (Periodo != 0)
                            {
                                decimal intervalo = ((decimal)days / (decimal)Periodo) *  (decimal)(itemdays/days);
                                FileLog.Log($"intervalo: {intervalo} + hc {item.Headcount}");
                                Costo += (intervalo * (item.Costo * factor)) * item.Headcount;
                            }
                            else {
                                Costo += (item.Costo * factor) * item.Headcount;
                            }
                            FileLog.Log($"Costo: {Costo}");

                        }

                        return Costo;
                    }
                    
                }
                catch (Exception ex)
                {
                   
                }
            

            }

            return -1;
        }

        public CostoRolProyecto GetCostoRolById(string IdProyecto, string IdRol) {
            CostoRolProyecto c = db.CostoRolesProyecto.Where(x => x.IdProyecto == IdProyecto && x.IdRol == IdRol).First();

            return c;
        }

        public PaginaResultados<NominaTableRow> GetPaginaResultadosCostoNomina(string IdProyecto, string buscar, StringDictionary Params,
      int page, int pagesize, string SortColumn, string SortDirection)
        {
 
   
            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "Rol";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "ASC";
            }

            PaginaResultados<NominaTableRow> p = new PaginaResultados<NominaTableRow>(SortColumn, SortDirection);


            string bdQuery = $@"
					 select cr.IdProyecto, cr.IdRol, r.PeriodoPagoId, cr.MonedaId, r.Nombre as Rol, 
							 count(distinct re.IdEmpleado) as Headcount, cr.Costo, cr.Costo * count(distinct re.IdEmpleado) as Total, 
							 o.Nombre as Periodo, m.Nombre as Moneda
							 from RolEmpleado re
							 inner join rol r on re.IdRol = r.IdRol 
							 inner join PeriodoPago o on r.PeriodoPagoId = o.Id
							 inner join CostoRolProyecto cr on re.IdRol = cr.IdRol and cr.IdProyecto='{IdProyecto}'
							 inner join Moneda m on cr.MonedaId = m.id
							 where re.IdProyecto='{IdProyecto}'
							 group by cr.IdProyecto, cr.IdRol, r.PeriodoPagoId , cr.MonedaId, r.Nombre, cr.Costo, o.Nombre , m.Nombre  
                             ";


            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({bdQuery}) as data ";
            string sqlCount = $"set dateformat ymd; select count(IdProyecto) from ({bdQuery}) as data ";

            string w = $" where (1=1) ";

            sql += w;
            sqlCount += w;

            string sqlPage = $@"set dateformat ymd; SELECT  *
                    FROM    ( 
                    {sql}
                            ) AS RowConstrainedResult
                    WHERE   RowNum >= {((page - 1) * pagesize) + 1}
                        AND RowNum < { (((page - 1) * pagesize) + 1) + pagesize  }
                    ORDER BY RowNum";


            try
            {
                p.Resultados = db.Database.SqlQuery<NominaTableRow>(sqlPage, new SqlParameter("", "")).ToList();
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


        #endregion


        #region Crud proyectos


        public Proyecto AddProyecto(Proyecto p)
        {
            Proyecto tmp = db.Proyecto.Where(x => x.Nombre == p.Nombre
                                            && x.Status == (short)StatusProyecto.Abierto).SingleOrDefault();
            if (tmp == null)
            {
                p.IdProyecto = Guid.NewGuid().ToString();
                p.Status = (short)StatusProyecto.Abierto;
                p.FechaCreacion = DateTime.Now;

                db.Proyecto.Add(p);
                db.SaveChanges();
            }
            else
            {
                throw new Exception("Ya existe un proyecto abierto con este nombre.");
            }
            return p;
        }

        public Proyecto UpdateProyecto(Proyecto p, string id)
        {
            Proyecto tmp = db.Proyecto.Find(id);
            if (tmp == null)
                throw new Exception("Proyecto inexistente");

            if (db.Proyecto.Where(x => x.Nombre.ToLower() == p.Nombre.ToLower() &&
                x.IdProyecto != p.IdProyecto).Count() > 0)
            {
                throw new Exception("El nombre del proyecto ya existe.");
            }

            tmp.Nombre = p.Nombre;
            tmp.NombreSupervisor = p.NombreSupervisor;
            tmp.Direccion = p.Direccion;
            tmp.Telefono = p.Telefono;
            tmp.Email = p.Email;
            tmp.FechaInicio = p.FechaInicio;
            tmp.FechaFinalizacion = p.FechaFinalizacion;

            db.SaveChanges();
            return ProyectoSinReferencias(tmp);

        }

        public bool DeleteProyectos(string[] ids)
        {
            foreach (string id in ids)
            {
                Proyecto p = db.Proyecto.Find(id);
                if (p != null)
                {
                    db.Proyecto.Remove(p);
                    //p.Status = (short)StatusProyecto.Cerrado;
                    db.SaveChanges();
                }
            }

            return true;
        }

        public Proyecto GetProyectoById(string id)
        {
            Proyecto e = null;
            e = db.Proyecto.Find(id);
            if (e == null)
            {
                throw new Exception("El proyecto no existe");
            }
            //Creamos uan acopia para evitar referencias circulares 
            return ProyectoSinReferencias(e);
        }

        private Proyecto ProyectoSinReferencias(Proyecto p)
        {
            Proyecto pnew = new Proyecto()
            {
                IdProyecto = p.IdProyecto,
                Nombre = p.Nombre,
                Direccion = p.Direccion,
                NombreSupervisor = p.NombreSupervisor,
                Telefono = p.Telefono,
                Email = p.Email,
                FechaInicio = p.FechaInicio,
                FechaFinalizacion = p.FechaFinalizacion,
            };

            return pnew;
        }

        public PaginaResultados<ProyectoTableRow> GetPaginaResultados(string buscar, StringDictionary Params,
            int page, int pagesize, string SortColumn, string SortDirection)
        {
            string fi = "", ff = "", fc = "";
            short status = (short)StatusProyecto.Abierto;

            DateTime fcd = DateTime.Now;
            DateTime fid = DateTime.Now;
            DateTime ffd = DateTime.Now;

            if (Params != null)
            {

                if (Params.ContainsKey("fechaCreacion"))
                {

                    fc = Params["fechaCreacion"];
                    try
                    {
                        fcd = DateTime.Parse(fc);
                    }
                    catch (Exception)
                    {
                        fc = "";
                    }

                }

                if (Params.ContainsKey("Status"))
                {
                    string e = Params["Status"];
                    switch (e)
                    {
                        case "true": status = (short)StatusProyecto.Abierto; break;
                        case "false": status = (short)StatusProyecto.Cerrado; break;
                        default:
                            status = 1;
                            break;
                    }
                }
            }



            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "Nombre";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "ASC";
            }

            PaginaResultados<ProyectoTableRow> p = new PaginaResultados<ProyectoTableRow>(SortColumn, SortDirection);


            string bdQuery = $@"select * from Proyecto";
            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({bdQuery}) as data ";
            string sqlCount = $"set dateformat ymd; select count(IdProyecto) from ({bdQuery}) as data ";

            string w = $" where (1=1) ";

            if (!string.IsNullOrEmpty(buscar))
            {
                w += $" and (Nombre + NombreSupervisor + Email like '%{buscar}%')";
            }

            if (fc != "")
            {
                w += $" and  (CONVERT(varchar(10), FechaCreacion, 111) = '{fcd.ToString("yyyy/MM/dd 00:00:00", CultureInfo.InvariantCulture)}')";
            }

            //if (fi != "" && ff != "")
            //{
            //    w = w + $" and ( Fecha between '{fid.ToString("yyyy/MM/dd 00:00:00", CultureInfo.InvariantCulture)}' and '{ffd.ToString("yyyy/MM/dd 23:59:59", CultureInfo.InvariantCulture)}') ";
            //}
            //else
            //{
            //    if (fi != "" && ff == "")
            //    {
            //        w = w + $" and ( Fecha >= '{fid.ToString("yyyy/MM/dd 00:00:00", CultureInfo.InvariantCulture)}' ) ";
            //    }

            //    if (fi == "" && ff != "")
            //    {
            //        w = w + $" and ( Fecha <= '{ffd.ToString("yyyy/MM/dd 00:00:00", CultureInfo.InvariantCulture)}' ) ";
            //    }
            //}

            w += $" and (Status = {status})";

            sql += w;
            sqlCount += w;

            string sqlPage = $@"set dateformat ymd; SELECT  *
                    FROM    ( 
                    {sql}
                            ) AS RowConstrainedResult
                    WHERE   RowNum >= {((page - 1) * pagesize) + 1}
                        AND RowNum < { (((page - 1) * pagesize) + 1) + pagesize  }
                    ORDER BY RowNum";


            try
            {
                p.Resultados = db.Database.SqlQuery<ProyectoTableRow>(sqlPage, new SqlParameter("", "")).ToList();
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


        #endregion


        #region Tipos de lote del proyetco
        public LoteProyecto AddTipoLote(string IdProyecto, string IdTipoLote)
        {
            LoteProyecto tmp = db.LoteProyecto.Where(x => x.IdProyecto == IdProyecto
            && x.IdTipoLote==IdTipoLote).Take(1).SingleOrDefault();

            if (tmp == null)
            {
                tmp = new LoteProyecto();
                tmp.IdProyecto = IdProyecto;
                tmp.IdTipoLote = IdTipoLote;
                db.LoteProyecto.Add(tmp);
                db.SaveChanges();
            }
            else {
                //Evita referncia cisrular
                tmp = new LoteProyecto();
                tmp.IdProyecto = IdProyecto;
                tmp.IdTipoLote = IdTipoLote;
            }

            return tmp;
        }

        public bool DelTipoLote(string IdProyecto, string IdTipoLote)
        {
            LoteProyecto tmp = db.LoteProyecto.Where(x => x.IdProyecto == IdProyecto
           && x.IdTipoLote == IdTipoLote).Take(1).SingleOrDefault();


            if (tmp != null)
            {
                if (db.Lote.Where(x => x.IdTipoLote == IdTipoLote && x.IdProyecto == IdProyecto).Count() > 0)
                {
                    return false;
                }

                db.LoteProyecto.Remove(tmp);
                db.SaveChanges();
            }
            return true;
        }

        public PaginaResultados<TipoLote> GetPaginaResultadosTipoLote(string IdProyecto, string buscar, StringDictionary Params,
      int page, int pagesize, string SortColumn, string SortDirection)
        {


            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "Nombre";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "ASC";
            }

            PaginaResultados<TipoLote> p = new PaginaResultados<TipoLote>(SortColumn, SortDirection);


            string bdQuery = $@"
                    select t.*  
                    from  TipoLote t 
                    inner join LoteProyecto p on t.IdTipoLote= p.IdTipoLote
                    where p.IdProyecto='{IdProyecto}'
                           ";

            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({bdQuery}) as data ";
            string sqlCount = $"set dateformat ymd; select count(*) from ({bdQuery}) as data ";

            string w = $" where (1=1) ";


            sql += w;
            sqlCount += w;

            string sqlPage = $@"set dateformat ymd; SELECT  *
                    FROM    ( 
                    {sql}
                            ) AS RowConstrainedResult
                    WHERE   RowNum >= {((page - 1) * pagesize) + 1}
                        AND RowNum < { (((page - 1) * pagesize) + 1) + pagesize  }
                    ORDER BY RowNum";


            try
            {
                p.Resultados = db.Database.SqlQuery<TipoLote>(sqlPage, new SqlParameter("", "")).ToList().
                    Select(x => new TipoLote() { IdTipoLote = x.IdTipoLote, Nombre = x.Nombre }).ToList();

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


        #endregion


        #region Horarios del proyetco
        public HorarioProyecto AddHorario(string IdProyecto, int IdHorario)
        {
            HorarioProyecto tmp = db.HorariosProyecto.Where(x => x.IdProyecto == IdProyecto
            && x.IdHorarioLaboral == IdHorario).Take(1).SingleOrDefault();

            if (tmp == null)
            {
                tmp = new HorarioProyecto();
                tmp.IdProyecto = IdProyecto;
                tmp.IdHorarioLaboral = IdHorario;
                db.HorariosProyecto.Add(tmp);
                db.SaveChanges();
            }

            return tmp;
        }

        public bool DelHorario(string IdProyecto, int IdHorario)
        {
            HorarioProyecto tmp = db.HorariosProyecto.Where(x => x.IdProyecto == IdProyecto
            && x.IdHorarioLaboral == IdHorario).Take(1).SingleOrDefault();

            if (tmp != null)
            {
                if (db.RolEmpleado.Where(x => x.IdHorarioLaboral == IdHorario && x.IdProyecto == IdProyecto).Count() > 0) {
                    return false;
                }

                db.HorariosProyecto.Remove(tmp);
                db.SaveChanges();
            }
            return true;
        }

        public PaginaResultados<HorarioLaboral> GetPaginaResultadosHorario(string IdProyecto, string buscar, StringDictionary Params,
      int page, int pagesize, string SortColumn, string SortDirection)
        {


            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "Nombre";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "ASC";
            }

            PaginaResultados<HorarioLaboral> p = new PaginaResultados<HorarioLaboral>(SortColumn, SortDirection);


            string bdQuery = $@"select hl.*  
                            from HorarioLaboral hl
                            inner join HorarioProyectoes hp on hl.IdHorarioLaboral=hp.IdHorarioLaboral
                            where hp.IdProyecto ='{IdProyecto}'";

            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({bdQuery}) as data ";
            string sqlCount = $"set dateformat ymd; select count(IdProyecto) from ({bdQuery}) as data ";

            string w = $" where (1=1) ";


            sql += w;
            sqlCount += w;

            string sqlPage = $@"set dateformat ymd; SELECT  *
                    FROM    ( 
                    {sql}
                            ) AS RowConstrainedResult
                    WHERE   RowNum >= {((page - 1) * pagesize) + 1}
                        AND RowNum < { (((page - 1) * pagesize) + 1) + pagesize  }
                    ORDER BY RowNum";


            try
            {
                p.Resultados = db.Database.SqlQuery<HorarioLaboral>(sqlPage, new SqlParameter("", "")).ToList().
                    Select(x => new HorarioLaboral() { IdHorarioLaboral = x.IdHorarioLaboral, Nombre = x.Nombre }).ToList();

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


        #endregion


        #region CRUD Sitios del proyecto

        private SitioLaboral SitiosSinReferencias(SitioLaboral p)
        {
            SitioLaboral pnew = new SitioLaboral()
            {
                IdProyecto = p.IdProyecto,
                Nombre = p.Nombre,
                Direccion = p.Direccion,
                IdSitioLaboral = p.IdSitioLaboral
            };

            return pnew;
        }

        public SitioLaboral AddSitio(SitioLaboral sitio)
        {
            SitioLaboral tmp = db.SitioLaboral.Where(x => x.Nombre == sitio.Nombre
            && x.IdProyecto == sitio.IdProyecto).Take(1).SingleOrDefault();

            if (tmp == null)
            {
                tmp = new SitioLaboral();
                tmp.IdSitioLaboral = System.Guid.NewGuid().ToString();
                tmp.IdProyecto = sitio.IdProyecto;
                tmp.Nombre = sitio.Nombre;
                tmp.Direccion = sitio.Direccion;

                db.SitioLaboral.Add(tmp);
                db.SaveChanges();
            }
            else
            {
                throw new Exception("Ya existe un sitio con este nombre.");
            }
            return SitiosSinReferencias(tmp);
        }

        public SitioLaboral UpdateSeitio(SitioLaboral p, string id)
        {
            SitioLaboral tmp = db.SitioLaboral.Find(id);
            if (tmp == null)
                throw new Exception("Sitio inexistente");

            if (db.SitioLaboral.Where(x => x.Nombre.ToLower() == p.Nombre.ToLower() &&
                x.IdProyecto != p.IdProyecto).Count() > 0)
            {
                throw new Exception("El nombre del sitio ya existe.");
            }

            tmp.Nombre = p.Nombre;
            tmp.Direccion = p.Direccion;

            db.SaveChanges();

            return SitiosSinReferencias(tmp);

        }

        public bool DeleteSitios(string[] ids)
        {
            foreach (string id in ids)
            {
                SitioLaboral p = db.SitioLaboral.Find(id);
                if (p != null)
                {
                    db.SitioLaboral.Remove(p);
                    //p.Status = (short)StatusProyecto.Cerrado;
                    db.SaveChanges();
                }
            }

            return true;
        }

        public SitioLaboral GetSitioByID(string id)
        {
            SitioLaboral e = null;
            e = db.SitioLaboral.Find(id);
            if (e == null)
            {
                throw new Exception("El sitio no existe");
            }

            return SitiosSinReferencias(e);
        }

        public PaginaResultados<SitioTableRow> GetPaginaResultadosSitios(string IdProyecto, string buscar, StringDictionary Params,
          int page, int pagesize, string SortColumn, string SortDirection)
        {


            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "Nombre";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "ASC";
            }

            PaginaResultados<SitioTableRow> p = new PaginaResultados<SitioTableRow>(SortColumn, SortDirection);


            string bdQuery = $@"select * from SitioLaboral where IdProyecto='{IdProyecto}' ";
            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({bdQuery}) as data ";
            string sqlCount = $"set dateformat ymd; select count(IdProyecto) from ({bdQuery}) as data ";

            string w = $" where (1=1) ";


            sql += w;
            sqlCount += w;

            string sqlPage = $@"set dateformat ymd; SELECT  *
                    FROM    ( 
                    {sql}
                            ) AS RowConstrainedResult
                    WHERE   RowNum >= {((page - 1) * pagesize) + 1}
                        AND RowNum < { (((page - 1) * pagesize) + 1) + pagesize  }
                    ORDER BY RowNum";


            try
            {
                p.Resultados = db.Database.SqlQuery<SitioTableRow>(sqlPage, new SqlParameter("", "")).ToList();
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


        #endregion



        #region Empleados del proyetco

        public bool AddEmpleados(ModelAddEmpleados model) {

            Proyecto p = db.Proyecto.Find(model.IdProyecto);

            if (!model.FechasProyecto) {
                if ((!p.FechaInicio.HasValue)|| (!model.FechaFinalizacion.HasValue)) {
                    throw new Exception($"Debe establecer el periodo si no se utilizan las fechas del proyecto");
                }

                    if (p.FechaInicio.HasValue && model.FechaInicio.HasValue)
                {
                    if (((DateTime)p.FechaInicio).Ticks > ((DateTime)model.FechaInicio).Ticks)
                    {
                        throw new Exception($"La fecha de inicio debe ser mayor o igual a {((DateTime)p.FechaInicio).ToString("dd/MM/yyyy")}");
                    }
                }

                if (p.FechaFinalizacion.HasValue && model.FechaFinalizacion.HasValue)
                {
                    if (((DateTime)p.FechaFinalizacion).Ticks < ((DateTime)model.FechaFinalizacion).Ticks)
                    {
                        throw new Exception($"La fecha de finalización debe ser menor o igual a {((DateTime)p.FechaFinalizacion).ToString("dd/MM/yyyy")}");
                    }
                }
            }

          

            foreach (var id in model.IdEmpleados) {
                RolEmpleado tmp = db.RolEmpleado.Where(x => x.IdProyecto == model.IdProyecto
                && x.IdEmpleado == id && x.IdSitioLaboral == model.IdSitio).Take(1).SingleOrDefault();

                if (tmp == null)
                {
                    string FechasProyecto = model.FechasProyecto ? "1" : "0";
                    string sqlinsert = "";
                    if (model.FechasProyecto)
                    {
                        sqlinsert = $@"set dateformat dmy;
	                insert into RolEmpleado (FechasProyecto, IdEmpleado, IdRol, IdProyecto, IdSitioLaboral , IdHorarioLaboral,FechaInicio,FechaFinalizacion)
					values ({FechasProyecto}, '{id}','{model.IdRol}','{model.IdProyecto}','{model.IdSitio}',{model.IdHorario}, null, null)
                    ";
                    }
                    else
                    {
                        sqlinsert = $@"set dateformat dmy;
	                insert into RolEmpleado (FechasProyecto, IdEmpleado, IdRol, IdProyecto, IdSitioLaboral , IdHorarioLaboral,FechaInicio,FechaFinalizacion)
					values ({FechasProyecto}, '{id}','{model.IdRol}','{model.IdProyecto}','{model.IdSitio}',{model.IdHorario}, '{((DateTime)model.FechaInicio).ToString("dd/MM/yyyy")} 00:00:00'
                        , '{((DateTime)model.FechaFinalizacion).ToString("dd/MM/yyyy")} 00:00:00' )
                    ";
                    }
                    db.Database.ExecuteSqlCommand(sqlinsert, new SqlParameter("", ""));

                }
                else
                {
                    tmp.IdRol = model.IdRol;
                    tmp.IdHorarioLaboral = model.IdHorario;
                    tmp.FechasProyecto = model.FechasProyecto;
                    if (model.FechasProyecto)
                    {
                        tmp.FechaInicio = null;
                        tmp.FechaFinalizacion = null;
                    }
                    else {
                        tmp.FechaInicio = model.FechaInicio;
                        tmp.FechaFinalizacion = model.FechaFinalizacion;
                    }
                    
                    db.SaveChanges();
                }
            }

            return true;
        }

        public RolEmpleado AddEmpleado(string IdProyecto, string IdEmpleado, string IdRol, string IdSitioLaboral, int IdHorario)
        {
            RolEmpleado tmp = db.RolEmpleado.Where(x => x.IdProyecto == IdProyecto
            && x.IdEmpleado == IdEmpleado).Take(1).SingleOrDefault();

            if (tmp == null)
            {
                tmp = new RolEmpleado();
                tmp.IdProyecto = IdProyecto;
                tmp.IdEmpleado = IdEmpleado;
                tmp.IdRol = IdRol;
                tmp.IdSitioLaboral = IdSitioLaboral;
                tmp.IdHorarioLaboral = IdHorario;
                db.RolEmpleado.Add(tmp);
                db.SaveChanges();
            }
            else {
                tmp.IdRol = IdRol;
                tmp.IdSitioLaboral = IdSitioLaboral;
                tmp.IdHorarioLaboral = IdHorario;
                db.SaveChanges();
            }

            return tmp;
        }

        public bool DelEmpleado(string IdProyecto, int IdRolEmpleado)
        {
            RolEmpleado tmp = db.RolEmpleado.Where(x => x.IdProyecto == IdProyecto
            && x.IdRolEmpleado == IdRolEmpleado).Take(1).SingleOrDefault();

            if (tmp != null)
            {
                db.RolEmpleado.Remove(tmp);
                db.SaveChanges();
            }
            return true;
        }

        public PaginaResultados<EmpleadoTableRow> GetPaginaResultadosEmpleado(string IdProyecto, string buscar, StringDictionary Params,
      int page, int pagesize, string SortColumn, string SortDirection)
        {
            string HorarioId = "";
            string SitioId = "";
            string RolId = "";

            if (Params != null)
            {

                if (Params.ContainsKey("horarioid"))
                {
                    if (Params["horarioid"] != "0")
                    {
                        HorarioId = Params["horarioid"];

                    }
                }

                if (Params.ContainsKey("sitioid"))
                {
                    if (Params["sitioid"] != "0")
                    {
                        SitioId = Params["sitioid"];

                    }
                }

                if (Params.ContainsKey("rolid"))
                {
                    if (Params["rolid"] != "0")
                    {
                        RolId = Params["rolid"];

                    }
                }
            }



            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "Nombre";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "ASC";
            }

            PaginaResultados<EmpleadoTableRow> p = new PaginaResultados<EmpleadoTableRow>(SortColumn, SortDirection);


            string bdQuery = $@"select re.IdRolEmpleado as Id, e.IdEmpleado, e.Nombre + ' ' + e.Apellidos as Nombre , e.IdUnico , r.Nombre as Rol, h.Nombre as Horario, s.Nombre as Sitio,
                    r.IdRol , s.IdSitioLaboral , h.IdHorarioLaboral , re.FechaInicio, re.FechaFinalizacion
                    from Empleado e
                    inner join  RolEmpleado re on e.IdEmpleado = re.IdEmpleado 
                    inner join Rol r on re.IdRol = r.IdRol 
                    inner join HorarioLaboral h on re.IdHorarioLaboral = h.IdHorarioLaboral
					inner join SitioLaboral s on re.IdSitioLaboral = s.IdSitioLaboral
                    where re.IdProyecto ='{IdProyecto}'";

            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({bdQuery}) as data ";
            string sqlCount = $"set dateformat ymd; select count(Id) from ({bdQuery}) as data ";

            string w = $" where (1=1) ";
            if (!string.IsNullOrEmpty(buscar))
            {
                w += $" and (Nombre like '%{buscar}%')";
            }


            if (!string.IsNullOrEmpty(HorarioId))
            {
                w += $" and (IdHorarioLaboral={HorarioId})";
            }

            if (!string.IsNullOrEmpty(SitioId))
            {
                w += $" and (IdSitioLaboral='{SitioId}')";
            }

            if (!string.IsNullOrEmpty(RolId))
            {
                w += $" and (IdRol='{RolId}')";
            }

            sql += w;
            sqlCount += w;

            string sqlPage = $@"set dateformat ymd; SELECT  *
                    FROM    ( 
                    {sql}
                            ) AS RowConstrainedResult
                    WHERE   RowNum >= {((page - 1) * pagesize) + 1}
                        AND RowNum < { (((page - 1) * pagesize) + 1) + pagesize  }
                    ORDER BY RowNum";



            try
            {
                p.Resultados = db.Database.SqlQuery<EmpleadoTableRow>(sqlPage, new SqlParameter("", "")).ToList();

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

        public bool DelEmpleados(string IdProyecto, int[] ids)
        {
            foreach (int i in ids) {
                RolEmpleado re = db.RolEmpleado.Where(x => x.IdRolEmpleado == i).SingleOrDefault();
                if (re != null) {
                    db.RolEmpleado.Remove(re);
                }
            }
                db.SaveChanges();
            return true;
        }

        public bool ChangePassEmpleados(string pass, string[] ids)
        {
            string p = ControlUtil.Secutity.RijndaelAlgorithm.Encrypt(pass); ;

            foreach (string i in ids)
            {
                Empleado e = db.Empleado.Where(x => x.IdEmpleado == i).SingleOrDefault();
                if (e != null)
                {
                    e.Contrasena = p;
                }
            }
            db.SaveChanges();
            return true;
        }

        #endregion

        #region Metas produccion del proyetco

        public ModeloMetaProduccion GetMetaProduccionById(string IdProyecto, int Id) {
            ModeloMetaProduccion mmp = new ModeloMetaProduccion(IdProyecto);

            MetaProduccion mp = db.MetaProduccion.Find(Id);
            if (mp != null)
            {
                mmp.Id = mp.IdMetaProduccion;
                mmp.Inicio = mp.InicioMeta;
                mmp.Fin = mp.FechaMeta;
                mmp.Nombre = mp.Nombre;
                List<ElementoMetaProdccion> emp = db.ElementoMetaProdccion.Where(x => x.IdMetaProduccion == Id).ToList();
                if (emp.Count > 0)
                {
                    mmp.Cantidad = emp[0].Cantidad;
                    mmp.TipoObjeto = emp[0].Tipo;
                }

            }
            else {
                if (Id != 0) {
                    throw new Exception("Meta de producción inexistente");
                }
            }


            return mmp;
        }

        public bool AddMetaProduccion(ModeloMetaProduccion model)
        {


            MetaProduccion mp = db.MetaProduccion.Where(x => x.IdProyecto == model.IdProyecto &&
            x.Nombre == model.Nombre).Take(1).SingleOrDefault();

            if (mp != null) {
                throw new Exception("El nombre ya se encuentra en uso");
            }

            if (model.Nombre.TrimStart().TrimEnd() == "")
            {
                throw new Exception("Nombre no válido");
            };

            if (model.Inicio.Ticks > model.Fin.Ticks) {
                throw new Exception("La fecha de finalización debe ser mayor a la de inicio");
            };

            if (model.Cantidad<=0)
            {
                throw new Exception("La cantidad debe ser mayor a cero");
            };


            mp = new MetaProduccion() { IdProyecto = model.IdProyecto, Nombre = model.Nombre, InicioMeta = model.Inicio, FechaMeta = model.Fin };
            db.MetaProduccion.Add(mp);

            ElementoMetaProdccion emp = new ElementoMetaProdccion() { Cantidad = model.Cantidad, Tipo = (short)model.TipoObjeto, IdMetaProduccion = mp.IdMetaProduccion };
            db.ElementoMetaProdccion.Add(emp);

            db.SaveChanges();

            return true;
        }


        public bool UpdateMetaProduccion(ModeloMetaProduccion model)
        {
            

            MetaProduccion mp = db.MetaProduccion.Find(model.Id);


            if (mp == null)
            {
                throw new Exception("Meta inexistente");
            }

            if (model.Nombre.TrimStart().TrimEnd() == "")
            {
                throw new Exception("Nombre no válido");
            }
            else {
                if (db.MetaProduccion.Where(x => x.IdProyecto == model.IdProyecto &&
                 x.Nombre == model.Nombre && x.IdMetaProduccion != model.Id).Count() > 0) {
                    throw new Exception("El nombre ya se encuentra en uso");
                }
            }

            if (model.Inicio.Ticks > model.Fin.Ticks)
            {
                throw new Exception("La fecha de finalización debe ser mayor a la de inicio");
            };

            if (model.Cantidad <= 0)
            {
                throw new Exception("La cantidad debe ser mayor a cero");
            };


            mp.FechaMeta = model.Fin;
            mp.InicioMeta = model.Inicio;
            mp.Nombre = model.Nombre;

            ElementoMetaProdccion emp = db.ElementoMetaProdccion.Where(x => x.IdMetaProduccion == model.Id).Take(1).SingleOrDefault();
            if (emp != null)
            {
                emp.Cantidad = model.Cantidad;
                emp.Tipo = (short)model.TipoObjeto;
            }
            else {
                emp = new ElementoMetaProdccion() { Cantidad = model.Cantidad, Tipo = (short)model.TipoObjeto, IdMetaProduccion = mp.IdMetaProduccion };
                db.ElementoMetaProdccion.Add(emp);
            }

            db.SaveChanges();

            return true;
        }

        public bool DelMetaProduccion(string IdProyecto, int IdMeta)
        {
            MetaProduccion tmp = db.MetaProduccion.Where(x => x.IdProyecto == IdProyecto
            && x.IdMetaProduccion == IdMeta).Take(1).SingleOrDefault();

            if (tmp != null)
            {
                if (db.Lote.Where(x => x.IdMetaProduccion == IdMeta).Count() > 0) {
                    throw new Exception("La meta no puede eliminarse debido a que hay lotes dependientes");
                }

                List<ElementoMetaProdccion> emps = db.ElementoMetaProdccion.Where(x => x.IdMetaProduccion == IdMeta).ToList();
                db.ElementoMetaProdccion.RemoveRange(emps);

                db.MetaProduccion.Remove(tmp);
                db.SaveChanges();
            }
            return true;
        }

        public PaginaResultados<ModeloMetaProduccion> GetPaginaResultadosMetaProduccion(string IdProyecto, string buscar, StringDictionary Params,
      int page, int pagesize, string SortColumn, string SortDirection)
        {
            string HorarioId = "";
            string SitioId = "";
            string RolId = "";

            if (Params != null)
            {

                if (Params.ContainsKey("horarioid"))
                {
                    if (Params["horarioid"] != "0")
                    {
                        HorarioId = Params["horarioid"];

                    }
                }

                if (Params.ContainsKey("sitioid"))
                {
                    if (Params["sitioid"] != "0")
                    {
                        SitioId = Params["sitioid"];

                    }
                }

                if (Params.ContainsKey("rolid"))
                {
                    if (Params["rolid"] != "0")
                    {
                        RolId = Params["rolid"];

                    }
                }
            }



            if (string.IsNullOrEmpty(SortColumn))
            {
                SortColumn = "Nombre";
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "ASC";
            }

            PaginaResultados<ModeloMetaProduccion> p = new PaginaResultados<ModeloMetaProduccion>(SortColumn, SortDirection);


            string bdQuery = $@" select mp.IdProyecto, mp.IdMetaProduccion as Id, mp.Nombre, mp.InicioMeta as Inicio, mp.FechaMeta as Fin, emp.Tipo as TipoObjeto, emp.Cantidad, 
                     case when emp.tipo=0 then 'Caja' else 'Expediente' end  as TipoObjetoNombre    from MetaProduccion mp
                     inner join ElementoMetaProdccion  emp on mp.IdMetaProduccion=emp.IdMetaProduccion
                     where mp.IdProyecto='{IdProyecto}'
                      ";



            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({bdQuery}) as data ";
            string sqlCount = $"set dateformat ymd; select count(*) from ({bdQuery}) as data ";

            string w = $" where (1=1) ";

            sql += w;
            sqlCount += w;

            string sqlPage = $@"set dateformat ymd; SELECT  *
                    FROM    ( 
                    {sql}
                            ) AS RowConstrainedResult
                    WHERE   RowNum >= {((page - 1) * pagesize) + 1}
                        AND RowNum < { (((page - 1) * pagesize) + 1) + pagesize  }
                    ORDER BY RowNum";



            try
            {
                p.Resultados = db.Database.SqlQuery<ModeloMetaProduccion>(sqlPage, new SqlParameter("", "")).ToList();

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

        public bool DeMetaProduccion(string IdProyecto, int Id)
        {

            MetaProduccion mp = db.MetaProduccion.Where(x => x.IdMetaProduccion == Id).SingleOrDefault();

            if (mp != null) {
                if (db.Lote.Where(x => x.IdMetaProduccion == Id).Count() > 0) {
                    throw new Exception("La meta no puede eliminarse debido a que hay lotes dependientes");
                }

                db.MetaProduccion.Remove(mp);
                db.SaveChanges();
            }

            return true;
        }

     
        #endregion
    }


}
