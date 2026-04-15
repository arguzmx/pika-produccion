using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.EmpleadosModelo
{
    public class EmpleadoTableRow
    {
        public string IdEmpleado { get; set; }
        public string IdUnico { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public bool DeSistema { get; set; }
        public string Email { get; set; }
        public bool AdministradorSistema { get; set; }
        public short Estado { get; set; }
        public string GeneroString { get; set; }
        public DateTime FechaNamiento{ get; set; }
        public string Nss { get; set; }
        public string Curp { get; set; }
        public string LugarNacimiento { get; set; }
        public string EstadoCivil { get; set; }
        public string Calle { get; set; }
        public string Numero { get; set; }
        public string Colonia { get; set; }
        public string CP { get; set; }
        public string Municipio { get; set; }
        public string EstadoDireccion { get; set; }

    }
}
