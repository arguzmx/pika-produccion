using ControlViewModel.kpi.Queries;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.kpi.Tables
{
    public class PageQuery
    {
        public PageQuery() {
            IsSearch = false;
            Params = new StringDictionary();
        }

        /// <summary>
        /// Pagina solicitada
        /// </summary>
        public int Page { get; set; }

        
        /// <summary>
        /// renglones a solicitar
        /// </summary>
        public int Rows { get; set; }


        /// <summary>
        /// Determina si hay un búsquea en proceso
        /// </summary>
        public bool IsSearch { get; set; }

        /// <summary>
        /// Lista de parámetros para búsqueda
        /// </summary>
        public StringDictionary Params { get; set; }


        /// <summary>
        /// Campo ordenamiento
        /// </summary>
        public string Sidx { get; set; }

        /// <summary>
        /// Dirección de ordenamiento asc|desc
        /// </summary>
        public string Sord { get; set; }


        /// <summary>
        /// Filtro de operaciones  de b´squeudas
        /// </summary>
        public RulesFilter Filter { get; set; }

    }
}
