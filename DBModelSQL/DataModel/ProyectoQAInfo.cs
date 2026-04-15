using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBModelSQL.DataModel
{

    [Table("ProyectoQAInfo")]
    public class ProyectoQAInfo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string IdProyecto { get; set; }

        public int HabilitarQA { get; set; }

        public int PorcentajeMuestreo { get; set; }

        public virtual Proyecto Proyecto { get; set; }

    }
}
