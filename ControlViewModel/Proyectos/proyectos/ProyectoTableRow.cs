using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.proyectos
{
    public class ProyectoTableRow
    {
        public string IdProyecto { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string NombreSupervisor { get; set; }
        public string  Telefono { get; set; }
        public string Email { get; set; }
        public string Direccion { get; set; }
        public short Status { get; set; }
        public DateTime ? FechaInicio { get; set; }
        public DateTime ? FechaFinalizacion { get; set; }
    }
}
