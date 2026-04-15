using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Operacion.Lotes
{
    public class HistorialCajaTableRow
    {
        public int IdHistorialProceso { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFinalizacion { get; set; }
        public string Etapa { get; set; }
        public string Empleado { get; set; }

    }
}
