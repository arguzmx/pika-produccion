using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.proyectos
{
    public class ModelAddEmpleados
    {
        public DateTime? FechaInicio { get; set; }

        public DateTime? FechaFinalizacion { get; set; }
        public string IdProyecto { get; set; }

        public string[] IdEmpleados { get; set; }

        public int IdHorario { get; set; }

        public string IdSitio { get; set; }
        public string IdRol { get; set; }

        public bool FechasProyecto { get; set; }

    }
}
