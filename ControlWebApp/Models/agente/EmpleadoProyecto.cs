using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Angle.Models.agente
{
    public class EmpleadoProyecto
    {
        public string IdEmpleado { get; set; }

        public string IdUnico { get; set; }

        public string Nombre { get; set; }

        public string Apellidos { get; set; }

        public string Contrasena { get; set; }

        public bool DeSistema { get; set; }

        public short Estado { get; set; }

        public string Email { get; set; }

        public bool AdministradorSistema { get; set; }


    }
}