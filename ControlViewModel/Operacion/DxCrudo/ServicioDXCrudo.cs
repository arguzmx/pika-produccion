using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Operacion.DxCrudo
{



    public class ElementoDxCrudo {
        public int IdCaja { get; set; }

        public int IdLote { get; set; }

        public string Caja { get; set; }

        public bool Localizada { get; set; }

        public string Ruta { get; set; }

        public int Imagenes { get; set; }

        public int Expedientes { get; set; }

    }


    public class ResultadoBusquedaElementosCrudo {

        public ResultadoBusquedaElementosCrudo() {
            _Elementos = new List<ElementoDxCrudo>();
            _TotalPaginas = 0;
            _TotalResultados = 0;
            _Pagina =0;
            _TamanoPagina = 0;
        }

        private int _TotalResultados;

        public int TotalResultados
        {
            get { return _TotalResultados; }
            set { _TotalResultados = value; }
        }


        private int _Pagina;

        public int Pagina
        {
            get { return _Pagina; }
            set { _Pagina = value; }
        }

        private int _TamanoPagina;

        public int TamanoPagina
        {
            get { return _TamanoPagina; }
            set { _TamanoPagina = value; }
        }

        private int _TotalPaginas;

        public int TotalPaginas
        {
            get { return _TotalPaginas; }
            set { _TotalPaginas = value; }
        }

        private List<ElementoDxCrudo> _Elementos;

        public List<ElementoDxCrudo> Elementos
        {
            get { return _Elementos; }
            set { _Elementos = value; }
        }


    }

    public class ServicioDXCrudo
    {
        private ARGUZCTLEntities db;
        private string IdProyecto;
        public ServicioDXCrudo(string IdProyecto) {
            db = new ARGUZCTLEntities();
            this.IdProyecto = IdProyecto;
        }


        public List<MetaProduccion> GetMetas() {
            return db.MetaProduccion.Where(x => x.IdProyecto == this.IdProyecto).OrderBy(x => x.Nombre).ToList();
        }


        public List<Lote> GetLotes()
        {
            return db.Lote.Where(x => x.IdProyecto == this.IdProyecto).OrderBy(x => x.Nombre).ToList();
        }

        public List<Lote> GetLotesMeta(int IdMetaProduccion)
        {
            return db.Lote.Where(x => x.IdProyecto == this.IdProyecto && x.IdMetaProduccion == IdMetaProduccion).OrderBy(x=>x.Nombre).ToList();
        }


        public ResultadoBusquedaElementosCrudo ObtieneElementosDx(string Idproyecto, long IdMeta, long IdLote, int page, int pagesize) {


            try
            {
                string Wlote = "";
                string Wmeta = "";
                if (IdMeta != 0)
                {
                    Wmeta = $" and l.IdMetaProduccion={IdMeta}";
                }

                if (IdLote != 0)
                {
                    Wlote += $" and c.IdLote ={IdLote}";
                }

                page--;

                int min = (page * pagesize) + 1;
                int max = ((page + 1) * pagesize) + 1;



                string sqls = $@"select * from (
                        select ROW_NUMBER() OVER ( ORDER BY c.IdCaja ) AS RowNum, c.IdCaja,c.IdLote,CodigoInterno as Caja, [FisicoLocalizado]  as Localizada,  
                        case when [RutaFisica] is null then '' else [RutaFisica] end  as Ruta, 
                        [CantidadArchivos] as Imagenes, [ExpedientesFisicos] as Expedientes from caja c
                        inner join Lote l  on c.IdLote = l.IdLote 
                        inner join MetaProduccion m on l.IdMetaProduccion = m.IdMetaProduccion 
                        where c.IdProyecto ='{IdProyecto}' {Wmeta} {Wlote}  

                        ) as Resultados
                        where  RowNum >= {min}
                            AND RowNum < {max}
                        ORDER BY RowNum
                        ";

                ControlUtil.log.FileLog.Log(sqls);

                ResultadoBusquedaElementosCrudo resultados = new ResultadoBusquedaElementosCrudo();
                resultados.Elementos = this.db.Database.SqlQuery<ElementoDxCrudo>(sqls, new SqlParameter("", "")).ToList();

                sqls = $@" select count(*) from caja c
                    inner join Lote l  on c.IdLote = l.IdLote 
                    inner join MetaProduccion m on l.IdMetaProduccion = m.IdMetaProduccion 
                    where c.IdProyecto ='{IdProyecto}' {Wmeta} {Wlote}
                    ";

                ControlUtil.log.FileLog.Log(sqls);

                resultados.TotalResultados = this.db.Database.SqlQuery<int>(sqls, new SqlParameter("", "")).First();
                resultados.TotalPaginas = resultados.TotalResultados / pagesize;
                resultados.Pagina = page + 1;

                return resultados;
            }
            catch (Exception ex)
            {
                ControlUtil.log.FileLog.Log(ex.ToString());
                throw new Exception (ex.ToString());
            }
       
        }

    }
}
