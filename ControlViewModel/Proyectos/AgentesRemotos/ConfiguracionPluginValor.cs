using DBModelSQL.DataModel.WF.Plugin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.AgentesRemotos
{
    public class ConfiguracionPluginValor: ConfiguracionPlugin
    {

        public ConfiguracionPluginValor(ConfiguracionPlugin c) {
            this.Descripcion = c.Descripcion;
            this.Instrucciones = c.Instrucciones;
            this.PluginId = c.PluginId;
            this.Propiedad = c.Propiedad;
            this.Valor = "";
        }

        public string Valor { get; set; }

    }
}
