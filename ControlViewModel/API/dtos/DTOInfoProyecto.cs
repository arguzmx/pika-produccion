using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.API.dtos
{
    public class DTOInfoProyecto
    {
        public List<DTOEtapaProceso> Etapas { get; set; }
        public List<DTOTipoLote> TiposLote { get; set; }
        public List<DTOEmpleado> Empleados { get; set; }

        public List<DTODefectoEtapaLote> Defectos { get; set; }
    }
}
