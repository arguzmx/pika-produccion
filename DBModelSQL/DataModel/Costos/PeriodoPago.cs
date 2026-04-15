using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBModelSQL.DataModel.Costos
{

    [Table("PeriodoPago")]
    public class PeriodoPago
    {


        public const string SinPeriodo = "P0";
        public const string Semanal = "P7";
        public const string Quincenal = "P15";
        public const string Mensual = "P30";
        public const string Anual = "P365";
 



        [MaxLength(5)]
        public string Id { get; set; }


        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }
    }
}
