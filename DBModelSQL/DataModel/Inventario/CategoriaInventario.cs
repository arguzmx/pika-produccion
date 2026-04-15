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

    [Table("CategoriaInventario")]
    public class CategoriaInventario
    {

        public CategoriaInventario() {
            Id = System.Guid.NewGuid().ToString();
            this.Activos = new HashSet<ActivoInventario>();
            this.Tipos = new HashSet<TipoActivoInventario>();       
        }

        [MaxLength(128)]
        public string Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<ActivoInventario> Activos { get; set; }


        [JsonIgnore]
        [XmlIgnore]
        public virtual ICollection<TipoActivoInventario> Tipos { get; set; }
    }
}
