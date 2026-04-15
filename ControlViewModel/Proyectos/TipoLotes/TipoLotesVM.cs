using ControlUtil.log;
using ControlViewModel.Comunes;
using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.TipoLotes
{
    public class TipoLotesVM
    {
        private ARGUZCTLEntities db;
        public TipoLotesVM()
        {
            db = new ARGUZCTLEntities();
        }

        #region crud tipo lote

        public TipoLote AddTipoLote(TipoLote tipolote)
        {
            if (db.TipoLote.Where(x => x.Nombre.ToLower() == tipolote.Nombre.ToLower() &&
                x.IdTipoLote != tipolote.IdTipoLote).Count() > 0)
            {
                throw new Exception("El nombre del tipo de lote ya existe");
            }

            TipoLote tmp = new TipoLote()
            {
                IdTipoLote = Guid.NewGuid().ToString(),
                Nombre = tipolote.Nombre,
                Descripcion = tipolote.Descripcion,
            };

            db.TipoLote.Add(tmp);
            db.SaveChanges();

            return tipolote;
        }

        public TipoLote UpdateTipoLote(TipoLote tipolote, string id)
        {
            TipoLote tmp = db.TipoLote.Find(id);
            if (tmp == null)
                throw new Exception("TipoLote inexistente");

            if (db.TipoLote.Where(x => x.Nombre.ToLower() == tipolote.Nombre.ToLower() &&
                x.IdTipoLote != tipolote.IdTipoLote).Count() > 0)
                throw new Exception("El nombre del tipo de lote ya existe.");

            tmp.Nombre = tipolote.Nombre;
            tmp.Descripcion = tipolote.Descripcion;

            db.SaveChanges();
            return TipoLoteSinReferencias(tmp);

        }

        public bool DeleteTipoLotes(string[] ids)
        {

         foreach (string id in ids)
                {
                    List<EtapaProceso> etapas = db.EtapaProceso.Where(x => x.IdTipoLote == id).ToList();
                    db.EtapaProceso.RemoveRange(etapas);
                    db.SaveChanges();

                    TipoLote tl = db.TipoLote.Find(id);
                    if (tl != null)
                    {
                        db.TipoLote.Remove(tl);
                        db.SaveChanges();
                    }
                }

     
           
            return true;
        }

        public TipoLote GetTipoLoteById(string id)
        {
            TipoLote e = null;
            e = db.TipoLote.Find(id);
            if (e == null)
            {
                throw new Exception("El tipo de lote no existe");
            }
            //Creamos uan acopia para evitar referencias circulares 
            return TipoLoteSinReferencias(e);
        }

        private TipoLote TipoLoteSinReferencias(TipoLote tl)
        {
            TipoLote lNew = new TipoLote()
            {
                IdTipoLote = tl.IdTipoLote,
                Nombre = tl.Nombre,
                Descripcion = tl.Descripcion,
            };

            return lNew;
        }

        public PaginaResultados<TipoLoteTableRow> GetPaginaResultados(string buscar,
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

            PaginaResultados<TipoLoteTableRow> p = new PaginaResultados<TipoLoteTableRow>(SortColumn, SortDirection);


            string bdQuery = $@"select * from TipoLote";

            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortColumn} {SortDirection} ) AS RowNum, * from ({bdQuery}) as data ";
            string sqlCount = $"set dateformat ymd; select count(IdTipoLote) from ({bdQuery}) as data ";

            string w = $" where (1=1)";

            if (!string.IsNullOrEmpty(buscar))
            {
                w += $" and (Nombre + Descripcion like '%{buscar}%')";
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

            //FileLog.Log("sql: " + sqlPage);
            p.Resultados = db.Database.SqlQuery<TipoLoteTableRow>(sqlPage, new SqlParameter("", "")).ToList();
            p.TamanoPagina = pagesize;
            p.PaginaActual = page;
            p.ConteoTotal = db.Database.SqlQuery<int>(sqlCount, new SqlParameter("", "")).ToList()[0];

            return p;
        }

        #endregion
    }
}
