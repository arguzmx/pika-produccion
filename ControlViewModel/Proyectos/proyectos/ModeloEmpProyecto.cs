using DBModelSQL.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.proyectos
{
    public class ModeloEmpProyecto
    {

        public ModeloEmpProyecto() {
            IdRolEmpleado = 0;
            NombreEmpleado = "";
        }

        public string IdProyecto { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime FechaFinalizacion { get; set; }

        public List<Rol> Roles { get; set; }
        public List<SitioLaboral> Sitios { get; set; }

        public List<HorarioLaboral> Horarios { get; set; }

        public string NombreEmpleado { get; set; }

        public int IdRolEmpleado { get; set; }

        public RolEmpleado RolEmpleado { get; set; }

        public bool FechasProyecto { get; set; }

    }
}
