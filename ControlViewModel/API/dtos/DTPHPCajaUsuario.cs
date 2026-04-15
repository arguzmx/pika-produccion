using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.API.dtos
{
    public class DTOHPCajaUsuario
    {
        public string Etapa { get; set; }
        public int IdCaja { get; set; }

        public string CodigoInterno { get; set; }

        public DateTime FechaRegistro { get; set; }

        public DateTime ?FechaInicio { get; set; }


        public string IdEmpleado { get; set; }


        public int IdHistorialProceso { get; set; }

        public string IdEtapaProceso { get; set; }

        public string IdEtapaProcesoPadre { get; set; }

         public DateTime ?FechaFinalizacion  { get; set; }
    }
}
