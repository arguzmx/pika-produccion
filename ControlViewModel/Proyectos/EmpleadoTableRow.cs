using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos
{
    public class EmpleadoTableRow
    {

        public int Id { get; set; }

        public string IdEmpleado { get; set; }
        public string IdUnico { get; set; }

        public string Nombre { get; set; }

        public string Rol{ get; set; }

        public string Horario { get; set; }

        public string Sitio { get; set; }

        public DateTime? FechaInicio { get; set; }

        public DateTime? FechaFinalizacion { get; set; }

    }
}
