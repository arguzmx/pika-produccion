using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Operacion.ControlPanel
{

 

    public class TaskTableRow
    {

        public int IdLote { get; set; }
        public string Lote { get; set; }
        public string IdTipoLote { get; set; }
        public string TipoLote { get; set; }

        public int IdObjetoAsociado { get; set; }
        public int TipoObjetoAplicable { get; set; }
        public int IdHistorialProceso { get; set; }

        public string IdEtapaProceso { get; set; }

        public string IdEmpleado { get; set; }

        public DateTime? FechaRegistro { get; set; }

        public DateTime? FechaInicio { get; set; }

        public DateTime? FechaFinalizacion { get; set; }

        public int Abierta { get; set; }

        public int Iniciada { get; set; }

        public string Empleado { get; set; }

        public string Etapa { get; set; }

        public string Caja { get; set; }


    }
}
