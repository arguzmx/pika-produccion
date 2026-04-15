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
    public class LotesVM
    {
        private ARGUZCTLEntities db;
        public LotesVM()
        {
            db = new ARGUZCTLEntities();
            ListaProyectos = new List<Proyecto>();
            ListaSitios = new List<SitioLaboral>();
            ListaTipoLote = new List<TipoLote>();
            ListaMetaProd = new List<MetaProduccion>();
        }

        #region props listas

        public List<Proyecto> ListaProyectos { get; set; }
        public List<SitioLaboral> ListaSitios{ get; set; }
        public List<TipoLote> ListaTipoLote{ get; set; }
        public List<MetaProduccion> ListaMetaProd { get; set; }

        #endregion

        #region listas para crear/Editar
        public void ObtieneListas(string IdProyecto = "") {
            string proyectoSeleccionado = "";

            ListaProyectos = db.Proyecto.ToList();
            

            if (!string.IsNullOrEmpty(IdProyecto))
                proyectoSeleccionado = IdProyecto;
            else
                proyectoSeleccionado = ListaProyectos.First().IdProyecto;

            if (ListaProyectos.Count > 0)
            {
                string query = $"select * from TipoLote where IdTipoLote in " +
                    $"(select IdTipoLote from LoteProyecto where IdProyecto = '{proyectoSeleccionado}')";

                ListaSitios = db.SitioLaboral.Where(x => x.IdProyecto == proyectoSeleccionado).OrderBy(x=>x.Nombre).ToList();
                ListaMetaProd = db.MetaProduccion.Where(x => x.IdProyecto == proyectoSeleccionado).OrderBy(x => x.Nombre).ToList();
                ListaTipoLote = db.Database.SqlQuery<TipoLote>(query, new SqlParameter("", "")).OrderBy(x => x.Nombre).ToList();
            }
            else
            {
                ListaTipoLote = db.TipoLote.ToList();
                ListaSitios = db.SitioLaboral.ToList();
            }
        }

        public int ObtieneConsecutivo(string IdProyecto)
        {
            int consecutivo = 1;
            if (!string.IsNullOrEmpty(IdProyecto))
            {
                consecutivo = (from o in db.Lote where o.IdProyecto == IdProyecto select o.Indice).Max() + 1;
            }
            return consecutivo;

        }

        public string GetNombreProyecto(string IdProyecto)
        {
            string name = "";
            name = db.Proyecto.Where(x => x.IdProyecto == IdProyecto).FirstOrDefault().Nombre;
            return name;
        }


        #endregion

        #region crud lotes


        public Lote AddLote(Lote lote)
        {
            if (lote.OrdenServicio == true)
                lote.Estado = (short)EstadoLote.captura_orden_servicio;
            else
                lote.Estado = (short)EstadoLote.listo;

            lote.FechaCreacion = DateTime.Now;

            db.Lote.Add(lote);
            db.SaveChanges();

            return lote;
        }

        public Lote UpdateLote(Lote lote, int id)
        {
            Lote tmp = db.Lote.Find(id);
            if (tmp == null)
                throw new Exception("Lote inexistente");

            if (db.Lote.Where(x => x.Nombre.ToLower() == lote.Nombre.ToLower() &&
                x.IdProyecto == lote.IdProyecto && x.IdLote != lote.IdLote).Count() > 0)
                throw new Exception("El nombre del lote ya existe.");


            tmp.IdProyecto = lote.IdProyecto;
            tmp.IdSitioLaboral = lote.IdSitioLaboral;
            tmp.IdTipoLote = lote.IdTipoLote;
            tmp.Nombre = lote.Nombre;

            if (lote.OrdenServicio == true)
                lote.Estado = (short)EstadoLote.captura_orden_servicio;
            else
                lote.Estado = (short)EstadoLote.listo;

            tmp.Estado = lote.Estado;
            tmp.OrdenServicio = lote.OrdenServicio;
            tmp.IdMetaProduccion = lote.IdMetaProduccion;

            db.SaveChanges();
            return LoteSinReferencias(tmp);

        }

        public bool DeleteLotes(int[] ids)
        {
            string errores = "";
            foreach (int id in ids)
            {
                Lote l = db.Lote.Find(id);
                if (l != null)
                {
                    errores += DeleteLote(l.IdLote);
                    if (string.IsNullOrEmpty(errores))
                    {
                        db.Lote.Remove(l);
                        db.SaveChanges();
                    }
                }
            }

            if (!string.IsNullOrEmpty(errores))
            {
                throw new Exception(errores);
            }

            return true;
        }

        private string DeleteLote(int id)
        {
            string errores = "";

            try
            {
                string sqls = $@"delete from expediente where idcaja in (
            select idcaja from caja where idlote={id}
            )";
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));

                sqls = $@"delete from LogProcesoAgente where idcaja in (
                select idcaja from caja where idlote={id}
                )";
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));


                sqls = $@"delete from HistorialProceso where IdObjetoAsociado in (
            select idcaja from caja where idlote={id}
            ) and TipoObjetoAplicable=0";
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));

                sqls = $@"delete from caja where idlote={id}";
                db.Database.ExecuteSqlCommand(sqls, new SqlParameter("", ""));
            }

            catch (Exception ex)
            {
                errores = ex.ToString();
            }


            return errores;


        }

        public Lote GetLoteById(int id)
        {
            Lote e = null;
            e = db.Lote.Find(id);
            if (e == null)
            {
                throw new Exception("El lote no existe");
            }
            //Creamos uan acopia para evitar referencias circulares 
            return LoteSinReferencias(e);
        }

        private Lote LoteSinReferencias(Lote l)
        {
            Lote lNew = new Lote()
            {
                IdLote = l.IdLote,
                IdProyecto = l.IdProyecto,
                IdSitioLaboral = l.IdSitioLaboral,
                IdTipoLote = l.IdTipoLote,
                Nombre = l.Nombre,
                FechaCreacion = l.FechaCreacion,
                Estado = l.Estado,
                Indice = l.Indice,
                IdMetaProduccion = l.IdMetaProduccion,
                OrdenServicio = l.OrdenServicio
            };

            return lNew;
        }

        public PaginaResultados<LoteTableRow> GetPaginaResultados(string IdProyecto, string buscar, StringDictionary Params,
            int page, int pagesize, string SortColumn, string SortDirection)
        {
            string fc = "";
            string Caja = "";
            string Expediente = "";
            string IdMetaProduccion = "";
            short estado = -1;
            DateTime fcd = DateTime.Now;

            if (Params != null)
            {
                if (Params.ContainsKey("IdMetaProduccion"))
                {
                    IdMetaProduccion = Params["IdMetaProduccion"];
                }

                if (Params.ContainsKey("Caja"))
                {
                    Caja = Params["Caja"];
                }

                if (Params.ContainsKey("Expediente"))
                {
                    Expediente = Params["Expediente"];
                }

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

                if (Params.ContainsKey("EstadoLote"))
                {
                    string e = Params["EstadoLote"];
                    switch (e)
                    {
                        case "0": estado = (short)EstadoLote.listo; break;
                        case "10": estado = (short)EstadoLote.captura_orden_servicio; break;
                        case "11": estado = (short)EstadoLote.llenado_orden_servicio; break;
                        default:
                            estado = -1;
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

            PaginaResultados<LoteTableRow> p = new PaginaResultados<LoteTableRow>(SortColumn, SortDirection);


            string bdQuery = $@"
                            select distinct l.IdLote, l.Nombre, l.FechaCreacion, l.Estado,
                            CASE(l.Estado) 
                            WHEN 0 then 'Listo'
                            WHEN 10 then 'Captura orden de servicio'
                            WHEN 11 then 'Llenado orden de servicio'
                            END AS EstadoString, l.Indice, l.OrdenServicio,
                            p.Nombre as Proyecto,
                            s.Nombre as SitioLaboral,
                            tl.Nombre as TipoLote,
                            mp.Nombre as MetaProduccion, mp.IdMetaProduccion
                            FROM Lote l
                            left join Proyecto p on p.IdProyecto = l.IdProyecto
                            left join SitioLaboral s on s.IdSitioLaboral = l.IdSitioLaboral
                            left join TipoLote tl on tl.IdTipoLote = l.IdTipoLote
                            left join MetaProduccion mp on mp.IdMetaProduccion = l.IdMetaProduccion
							%CAJA%
							%EXPEDIENTE%
                            WHERE l.IdProyecto = '{IdProyecto}'
							%WCAJA%
							%WEXPEDIENTE%
                            ";



            if (Expediente != "")
            {
                if (Caja != "")
                {
                    bdQuery = bdQuery.Replace("%CAJA%", $"left join Caja c on l.IdLote = c.IdLote and c.CodigoInterno like '%{Caja}%'");
                }
                else
                {
                    bdQuery = bdQuery.Replace("%CAJA%", $"left join Caja c on l.IdLote = c.IdLote ");
                }

                bdQuery = bdQuery.Replace("%EXPEDIENTE%", $"left join Expediente ex on c.IdCaja = ex.IdCaja and ex.CodigoInterno like '%{Expediente}%'");
                bdQuery = bdQuery.Replace("%WCAJA%", "and c.IdCaja is not null");
                bdQuery = bdQuery.Replace("%WEXPEDIENTE%", "and ex.IdExpediente is not null");
            }
            else
            {
                if (Caja != "")
                {
                    bdQuery = bdQuery.Replace("%CAJA%", $"left join Caja c on l.IdLote = c.IdLote and c.CodigoInterno like '%{Caja}%'");
                    bdQuery = bdQuery.Replace("%WCAJA%", "and c.IdCaja is not null");
                }
            }

            //Si no existe información de caja o expediente se eliminan los lugares
            bdQuery = bdQuery.Replace("%CAJA%", "");
            bdQuery = bdQuery.Replace("%EXPEDIENTE%", "");
            bdQuery = bdQuery.Replace("%WCAJA%", "");
            bdQuery = bdQuery.Replace("%WEXPEDIENTE%", "");


            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({bdQuery}) as data ";
            string sqlCount = $"set dateformat ymd; select count(IdLote) from ({bdQuery}) as data ";

            string w = $" where (1=1)";

            if (!string.IsNullOrEmpty(buscar))
            {
                w += $" and (Nombre + Proyecto + SitioLaboral + TipoLote like '%{buscar}%')";
            }

            if (fc != "")
            {
                w += $" and  (CONVERT(varchar(10), FechaCreacion, 111) = '{fcd.ToString("yyyy/MM/dd", System.Globalization.CultureInfo.InvariantCulture)}')";
            }

            if (estado > -1)
            {
                w += $" and (Estado = {estado})";
            }
            if (IdMetaProduccion !="")
            {
                w += $" and (IdMetaProduccion = {IdMetaProduccion})";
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

            FileLog.Log("sql: " + sqlPage);
            p.Resultados = db.Database.SqlQuery<LoteTableRow>(sqlPage, new SqlParameter("", "")).ToList();
            p.TamanoPagina = pagesize;
            p.PaginaActual = page;
            p.ConteoTotal = db.Database.SqlQuery<int>(sqlCount, new SqlParameter("", "")).ToList()[0];

            return p;
        }

        #endregion
    }
}
