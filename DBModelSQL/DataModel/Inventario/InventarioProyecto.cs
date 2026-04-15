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

    [Table("InventarioProyecto")]
    public class InventarioProyecto
    {
        [Key]
        [Column(Order =0)]
        [StringLength(50)]
        [ForeignKey("Proyecto")]
        [Index]
        public string IdProyecto { get; set; }

        [Key]
        [Column(Order = 1)]
        public int ActivoInventarioId { get; set; }


        [JsonIgnore]
        [XmlIgnore]
        public virtual Proyecto Proyecto { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual ActivoInventario ActivoInventario { get; set; }

    }
}
