using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Operacion
{
    public class ListaUI<T>
    {

        ARGUZCTLEntities db = new ARGUZCTLEntities();

        private string DefaultSortCol;
        private string BaseQuery;
        private string TextSearchableColumns;
        private int _TotalRegistros;

        public int TotalRegistros
        {
            get { return _TotalRegistros; }
            set { _TotalRegistros = value; }
        }


        private int _Paginas;

        public int Paginas
        {
            get { return _Paginas; }
            set { _Paginas = value; }
        }


        public ListaUI(string DefaultSortCol, string BaseQuery, string TextSearchableColumns) {
            this.DefaultSortCol = DefaultSortCol;
            this.BaseQuery = BaseQuery;
            this.TextSearchableColumns = TextSearchableColumns;
        }

        public List<T> ObtienePagina(string texto, int Page, int PageSize, string SortCol, string SortDirection)
        {
            var _Lista = new List<T>();

            if (string.IsNullOrEmpty(SortCol))
            {
                SortCol = this.DefaultSortCol;
            }

            if (string.IsNullOrEmpty(SortDirection))
            {
                SortDirection = "ASC";
            }

            string sql = $"select ROW_NUMBER() OVER ( ORDER BY {SortCol} {SortDirection} ) AS RowNum, * from ({this.BaseQuery}) as data ";
            string sqlCount = $"select count(*) from ({this.BaseQuery}) as data ";

            string w = $" where (1=1) ";
            
            if (texto != "")
            {
                if (TextSearchableColumns != "") {
                    w = w + $" and ( {TextSearchableColumns} like '%{texto}%' ) ";
                }
               
            }

            try
            {
                sql = sql + w;
                sqlCount = sqlCount + w;

                string sqlPage = $@"SELECT  *
                    FROM    ( 
                    {sql}
                            ) AS RowConstrainedResult
                    WHERE   RowNum >= {(Page * PageSize) + 1}
                        AND RowNum < { ((Page * PageSize) + 1) + PageSize  }
                    ORDER BY RowNum";

            
                _Lista = db.Database.SqlQuery<T>(sqlPage, new System.Data.SqlClient.SqlParameter("", "")).ToList();
                _TotalRegistros = db.Database.SqlQuery<int>(sqlCount, new SqlParameter("", "")).ToList()[0];
                _Paginas = (int)Math.Ceiling(((decimal)TotalRegistros / (decimal)PageSize));


            }
            catch (Exception ex)
            {
               ControlUtil.log.FileLog.Log("Error busqueda: " + ex.ToString());
            }

            return _Lista;
        }

    }
}
