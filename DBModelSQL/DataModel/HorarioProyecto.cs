using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace DBModelSQL.DataModel
{

    public class HorarioProyecto
    {
        [Key]
        [Column(Order =0)]
        public int IdHorarioLaboral { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IdProyecto { get; set; }

        [StringLength(50)]
        [Column(Order = 2)]
        public string IdSitioLaboral { get; set; }

    }
}