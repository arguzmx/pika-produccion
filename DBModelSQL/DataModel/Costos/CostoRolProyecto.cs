using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace DBModelSQL.DataModel.Costos
{

    [Table("CostoRolProyecto")]
    public class CostoRolProyecto
    {
        public CostoRolProyecto() {
            this.Costo = 0;
            IdRol = "";
            IdProyecto = "";
            PeriodoPagoId = "";
            MonedaId = "";
            Costo = 0;
            Cantidad = 0;
            TomarDeBitacora = true;
            PeriodoProyecto = false;
        }


        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        [ForeignKey("Rol")]
        public string IdRol { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        [ForeignKey("Proyecto")]
        public string IdProyecto { get; set; }

        [MaxLength(5)]
        public string PeriodoPagoId { get; set; }

        public Nullable<DateTime> FechaInicio { get; set; }

        public Nullable<DateTime> FechaFin { get; set; }


        public int Cantidad { get; set; }

        public bool TomarDeBitacora { get; set; }

        [Required]
        public bool PeriodoProyecto { get; set; }

        [Required]
        [StringLength(5)]
        public string MonedaId { get; set; }

        [Required]
        [Column(TypeName = "Money")]
        public decimal Costo { get; set; }
        
        [JsonIgnore]
        [XmlIgnore]
        public virtual Rol Rol { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual Proyecto Proyecto { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual Moneda Moneda { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual PeriodoPago PeriodoPago { get; set; }

    }
}
