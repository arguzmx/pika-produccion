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

    [Table("ActivoInventario")]
    public class ActivoInventario
    {
        public ActivoInventario() {
            Desechable = false;
            Costeable = false;
            RequiereGarantia = false;
            RequiereMantenimiento = false;
        }

        public int Id { get; set; }

        [Required]
        [MaxLength(128)]
        public string CategoriaInventarioId { get; set; }

        public Nullable<int> TipoActivoInventarioId { get; set; }

        [MaxLength(100)]
        public string Marca { get; set; }


        [MaxLength(100)]
        public string Modelo { get; set; }


        [MaxLength(50)]
        public string NoSerie { get; set; }

        [MaxLength(50)]
        public string CodigoBarras { get; set; }

        [MaxLength(50)]
        public string Descripcion { get; set; }

        [Required]
        public bool Desechable { get; set; }

        [Required]
        public bool Costeable { get; set; }

        [Required]
        public bool RequiereGarantia { get; set; }

        [Required]
        public bool RequiereMantenimiento { get; set; }


        [JsonIgnore]
        [XmlIgnore]
        public virtual CategoriaInventario CategoriaInventario { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual TipoActivoInventario TipoActivoInventario { get; set; }


 
    }
}
