using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.API.dtos
{
    public class DTOHistorialProceso
    {
        public int IdHistorialProceso { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFinalizacion { get; set; }

        public short EstadoProceso { get; set; }

        public string Empleado { get; set; }

        public string IdEmpleado { get; set; }

        public string IdEtapaProceso { get; set; }

        public string Etapa { get; set; }
    }
}
