using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace DBModelSQL.DataModel.AgenteRemoto
{
    [Table("AgenteRemoto")]
    public class AgenteRemoto
    {

        public AgenteRemoto() {
            Plugins = new HashSet<PluginAgenteRemoto>();
        }

        public int Id { get; set; }

        [Required]
        [MaxLength(128)]
        public string FingerPrint { get; set; }

        [Required]
        [MaxLength(50)]
        public string Nombre { get; set; }

        [Required]
        [DefaultValue(true)]
        public bool Activo { get; set; }

        public ICollection<PluginAgenteRemoto> Plugins { get; set; }


    }
}
