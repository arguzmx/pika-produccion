using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBModelSQL.DataModel
{

    [Table("VerificacionCapturaItem")]
    public class VerificacionCapturaItem
    {

        [Key]
        [Column(Order = 1)]
        public int VerificacionCapturaId { get; set; }

        [Key]
        [Column(Order = 2)]
        public string IdCampo { get; set; }

        [DefaultValue(false)]
        public bool Updated { get; set; }

        public string Value { get; set; }

        public string Props { get; set; }

        public VerificacionCaptura VerificacionCaptura { get; set; }

    }
}
