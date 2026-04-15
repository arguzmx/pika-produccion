using DBModelSQL.DataModel.AgenteRemoto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlViewModel.Proyectos.AgentesRemotos
{
    public class ConfiguracionAgenteRemoto
    {

        public ConfiguracionAgenteRemoto() {
            this.Plugins = new List<PluginAgenteRemoto>();
            this.ConfiguracionPlugins = new List<ConfiguracionPluginAgente>();

        }

        public DateTime Fecha { get; set; }

        public string IdActivacion { get; set; }

        public string Nombre { get; set; }

        public List<PluginAgenteRemoto> Plugins { get; set; }

        public List<ConfiguracionPluginAgente> ConfiguracionPlugins { get; set; }

    }
}
