using DBModelSQL.DataModel.AgenteRemoto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.AgentesRemotos
{
    public class ItemTablaPluginAgenteRemoto: PluginAgenteRemoto
    {
        public string LProyecto   { get; set; }
        public string LEmpleado { get; set; }
        public string LTipoLote { get; set; }
        public string LEtapaProceso { get; set; }
    }
}
