using DBModelSQL.DataModel.WF;
using DBModelSQL.DataModel.WF.Plugin;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace DBModelSQL.DataModel.AgenteRemoto
{

    [Table("PluginAgenteRemoto")]
    public class PluginAgenteRemoto
    {

        public PluginAgenteRemoto() {
            this.Configuracion = new HashSet<ConfiguracionPluginAgente>();
        }

        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string PluginId { get; set; }

        [Required]
        public int AgenteRemotoId { get; set; }

        [Required]
        [StringLength(50)]
        public string IdProyecto { get; set; }

        [Required]
        [StringLength(50)]
        public string IdEtapaProceso { get; set; }

        [Required]
        [StringLength(50)]
        public string IdTipoLote { get; set; }

        [Required]
        [StringLength(50)]
        public string IdEmpleado { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public ICollection<ConfiguracionPluginAgente> Configuracion { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public Plugin Plugin { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public AgenteRemoto AgenteRemoto { get; set; }
    }
}
