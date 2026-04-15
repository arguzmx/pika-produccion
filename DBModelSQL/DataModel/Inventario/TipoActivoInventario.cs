using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace DBModelSQL.DataModel.Inventario
{

    [Table("TipoActivoInventario")]
    public class TipoActivoInventario
    {
        public TipoActivoInventario() {
            this.Activos = new HashSet<ActivoInventario>();
        }

        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }

        [Required]
        [MaxLength(128)]
        [Index]
        public string CategoriaInventarioId { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual CategoriaInventario CategoriaInventario { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<ActivoInventario> Activos { get; set; }

    }
}
