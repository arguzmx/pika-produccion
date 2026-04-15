using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Angle.Models
{
    public class CambioContrasena
    {
         public string IdEmpleado { get; set; }
        public string IdProyecto { get; set; }
        public string NombreEmpleado { get; set; }
        public string Contrasena { get; set; }
        public string Confirmacion { get; set; }
    }
}