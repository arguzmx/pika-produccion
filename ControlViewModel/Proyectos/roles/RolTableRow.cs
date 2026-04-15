using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.roles
{
    public class RolTableRow
    {
        public string IdRol { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public bool EsSupervisor { get; set; }

        public string Moneda { get; set; }
        public string Periodo { get; set; }
        public decimal Costo { get; set; }


    }
}
