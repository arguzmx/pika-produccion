using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ControlViewModel.Comunes;
using DBModelSQL.DataModel;
namespace ControlViewModel.Proyectos.Admin
{
    public class ModeloVisorPermisos
    {
        public List<ParIdTexto> Modulos { get; set; }
        public List<PermisoModulo> Permisos { get; set; }
        public List<ParIdTexto> Roles { get; set; }

    }
}
