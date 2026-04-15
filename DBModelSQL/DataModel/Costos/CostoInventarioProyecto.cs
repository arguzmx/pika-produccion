using DBModelSQL.DataModel.Inventario;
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

    [Table("CostoInventarioProyecto")]
    public class CostoInventarioProyecto
    {
        public CostoInventarioProyecto() {
            Activo = true;
            Id = 0;
            PeriodoPagoId = "";
            MonedaId = "";
            Costo = 0;
            PeriodoProyecto = false;
        }

        public int Id { get; set; }

        [StringLength(50)]
        [ForeignKey("Proyecto")]
        [Index]
        public string IdProyecto { get; set; }

        [MaxLength(5)]
        public string PeriodoPagoId { get; set; }

        [Required]
        [StringLength(5)]
        public string MonedaId { get; set; }

        [Required]
        [Column(TypeName = "Money")]
        public decimal Costo { get; set; }

        [Required]
        public int ActivoInventarioId { get; set; }


        
        public Nullable<DateTime> FechaInicio { get; set; }


        //Al cambiar el estado del costo a inactivo se establece la fecha de cierre
        public Nullable<DateTime> FechaFin { get; set; }


        //DEtermina si el costo se encuentra activo para cobro 
        public bool Activo { get; set; }


        [Required]
        public bool PeriodoProyecto { get; set; }



        [JsonIgnore]
        [XmlIgnore]
        public virtual Moneda Moneda { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual Proyecto Proyecto { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual PeriodoPago PeriodoPago { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual ActivoInventario ActivoInventario { get; set; }
    }
}
