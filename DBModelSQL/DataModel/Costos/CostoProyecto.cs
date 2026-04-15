using ControlDefiniciones.enums;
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

    [Table("CostoProyecto")]
    public class CostoProyecto
    {
        public CostoProyecto()
        {
            Fecha = DateTime.Now;
            Costo = 0;
            TipoEntrada = TipoEntradaCosto.SinClasificar;
            EsRecurrente = false;
            Cantidad = 1;
        }

        public int Id { get; set; }

        [StringLength(50)]
        [ForeignKey("Proyecto")]
        [Index]
        public string IdProyecto { get; set; }


        [Required]
        [Index]
        public DateTime Fecha { get; set; }

        [Required]
        [StringLength(5)]
        public string MonedaId { get; set; }

        [Required]
        [Column(TypeName = "Money")]
        public decimal Costo { get; set; }


        public decimal Cantidad { get; set; }

        [Required]
        public string Descripcion { get; set; }


        public bool Desechable { get; set; }

        [Required]
        [Index]
        public TipoEntradaCosto TipoEntrada { get; set; }

        [MaxLength(128)]
        public string CategoriaCostoId { get; set; }


        [StringLength(50)]
        public string IdRol { get; set; }

        [StringLength(50)]
        public string IdEmpleado { get; set; }


        public bool EsRecurrente { get; set; }

        [ForeignKey("PeriodoPago")]
        public string PeriodoPagoId { get; set; }


        [JsonIgnore]
        [XmlIgnore]
        public virtual Moneda Moneda { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual Proyecto Proyecto { get; set; }

        [JsonIgnore]
        [XmlIgnore]
        public virtual PeriodoPago PeriodoPago { get; set; }



    }
}
