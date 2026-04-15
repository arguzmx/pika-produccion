using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.Admin
{
    public class ModelUpdatePermRol
    {
        public string RolId { get; set; }
        public List<PermisoRol> Permisos { get; set; }

    }


    public class PermisoRol {
        public string IdModulo { get; set; }

        public string IdPermiso { get; set; }
    }
}
