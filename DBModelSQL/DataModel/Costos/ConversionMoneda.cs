using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBModelSQL.DataModel.Costos
{
    public class ConversionMoneda
    {
        [Key]
        [Column(Order = 0)]
        [MaxLength(5)]
        public string Origen { get; set; }

        [Key]
        [Column(Order = 1)]
        [MaxLength(5)]
        public string Destino { get; set; }

        [Required]
        [DefaultValue(1)]
        public decimal Unitario { get; set; }

        [ForeignKey("Origen")]
        public Moneda MonedaOrigen { get; set; }

        [ForeignKey("Destino")]
        public Moneda MonedaDestino { get; set; }
    }
}
