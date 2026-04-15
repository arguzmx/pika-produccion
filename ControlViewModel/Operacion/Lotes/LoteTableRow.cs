using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Operacion.Lotes
{
    public class LoteTableRow
    {
        public int IdLote { get; set; }
        public string Proyecto { get; set; }
        public string SitioLaboral { get; set; }
        public string TipoLote { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string EstadoString { get; set; }
        public int Indice { get; set; }
        public string MetaProduccion { get; set; }

        public int IdMetaProduccion { get; set; }

        //public bool OrdenServicio { get; set; }

    }
}
