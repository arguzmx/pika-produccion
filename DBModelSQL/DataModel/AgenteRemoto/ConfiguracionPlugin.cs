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
    [Table("ConfiguracionPluginAgente")]
    public class ConfiguracionPluginAgente
    {

        [Key]
        [Column(Order = 1)]
        [Required]
        public int PluginAgenteRemotoId { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string PluginId { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string Propiedad { get; set; }


        [Required]
        public string Value { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public PluginAgenteRemoto PluginAgenteRemoto { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public ConfiguracionPlugin ConfiguracionPlugin { get; set; }

    }
}
