using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace DBModelSQL.DataModel
{

    [Table("ErrorProceso")]
    public class ErrorProceso
    {

        public int Id { get; set; }

        [Required]
        [ForeignKey("HistorialProceso")]
        public int HistorialProcesoId { get; set; }


        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        [MaxLength(50)]
        public string IdEmpleado{ get; set; }

        [Required]
        public string Error { get; set; }


        [JsonIgnore]
        [XmlIgnore]
        public HistorialProceso HistorialProceso { get; set; }

    }
}
