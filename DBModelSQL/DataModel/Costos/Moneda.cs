using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBModelSQL.DataModel.Costos
{
    [Table("Moneda")]
    public class Moneda
    {

        public const string MXP= "MXP";
        public const string USD = "USD";


        [MaxLength(5)]
        public string Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }

    }
}
