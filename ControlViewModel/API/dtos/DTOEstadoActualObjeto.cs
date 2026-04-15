using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.API.dtos
{
    public class DTOEstadoActualObjeto
    {
        public int EstadoActualObjetoId { get; set; }

        public string IdEtapaProceso { get; set; }

        public DateTime FechaAsignacionEstado { get; set; }

        public string Etapa { get; set; }

        public short EstadoProceso { get; set; }

        public string IdEmpleado { get; set; }
    }
}
