using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace DBModelSQL.DataModel.WF.Plugin
{

    [Table("ConfiguracionWFPlugin")]
    public class ConfiguracionPlugin
    {
        public ConfiguracionPlugin() {
            ValorDefault = "";
        }

        [Key]
        [Column(Order =1)]
        [StringLength(50)]
        public string PluginId { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string Propiedad { get; set; }

        [Required]
        public string Descripcion { get; set; }

        [Required]
        public string Instrucciones { get; set; }

        public string ValorDefault { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public Plugin Plugin { get; set; }
    }
}
